using System.Collections.Generic;
using SP.Actors;
using SP.Combat;
using SP.Core;
using UnityEngine;
using UnityEngine.UI;

namespace SP.Efectos
{
    // CB-19: balas que pasan o pegan a menos de 1,5 m de una unidad cubierta: polvo y astillas en el borde del cubierto,
    // medidor de supresion (zona Supresion pegada a la unidad: -30 % de precision y cadencia, ambos bandos) y, si es el
    // jugador, polvo en los bordes de la pantalla. P3.7.
    public sealed class CB19_Supresion : EfectoDeCampo
    {
        public const float Distancia = 1.5f, Entra = 0.5f, Sale = 0.25f, PorBala = 0.25f;
        const float Calma = 0.6f, Caida = 0.4f, RadioDeZona = 0.7f, RadioDeCubierto = 1.2f;

        public override string Codigo => "CB-19";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(200, 24, 60f);
        public override int Instancias => medidores.Count;

        sealed class Medidor
        {
            public Soldier Soldado;
            public float Nivel, Quieto;
            public int Zona, UltimaBala;
        }

        readonly List<Medidor> medidores = new List<Medidor>(24);
        Dictionary<int, Vector3> balas = new Dictionary<int, Vector3>(64), otras = new Dictionary<int, Vector3>(64);
        readonly Collider[] cercanos = new Collider[12];
        readonly System.Random azar = new System.Random(1901);
        EmisorDeVehiculo polvo, astillas;
        RawImage borde;
        static Texture2D manchas;

        // Suma supresion a las unidades cubiertas del otro bando cerca de 'punto' (rebotes, metralla, mortero).
        public static void Castigar(Vector3 punto, TeamId? tirador, float cantidad = PorBala) =>
            DirectorDeEfectos.Efecto<CB19_Supresion>()?.EnPunto(punto, tirador, cantidad, 0);

        public float NivelDe(Soldier s)
        {
            foreach (var m in medidores)
                if (m.Soldado == s) return m.Nivel;
            return 0f;
        }

        protected override void AlIniciar()
        {
            polvo = new EmisorDeVehiculo(Raiz, new RecetaDeParticulas { Nombre = "PolvoDeCubierto", Maximo = 130, VidaMin = 0.35f, VidaMax = 0.9f, TamanoMin = 0.18f, TamanoMax = 0.45f, CrecimientoFinal = 2.2f, Color = Color.white, Textura = EmisorDeVehiculo.Disco });
            astillas = new EmisorDeVehiculo(Raiz, new RecetaDeParticulas { Nombre = "AstillasDeCubierto", Maximo = 70, VidaMin = 0.3f, VidaMax = 0.7f, TamanoMin = 0.03f, TamanoMax = 0.09f, Color = Color.white, Gravedad = 1.2f });
            Propio(new CB18_GanchoDeImpacto((p, n, d, c, bando) => Impacto(p, n, bando)));
        }

        protected override void AlApagar()
        {
            while (medidores.Count > 0) Soltar(medidores.Count - 1);
            balas.Clear();
            otras.Clear();
            borde = null;
        }

        public void Impacto(Vector3 punto, Vector3 normal, TeamId tirador)
        {
            if (!EnRango(punto) || !EnPunto(punto, tirador, PorBala, 0)) return;
            Salpicar(punto, normal);
        }

        bool EnPunto(Vector3 punto, TeamId? tirador, float cantidad, int bala)
        {
            bool alguno = false;
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (!Vale(s, tirador) || (s.transform.position - punto).sqrMagnitude > Distancia * Distancia || !Cubierto(s, out _)) continue;
                Sumar(s, cantidad, bala);
                alguno = true;
            }
            return alguno;
        }

        static bool Vale(Soldier s, TeamId? tirador) =>
            s != null && s.gameObject.activeInHierarchy && s.Health != null && s.Health.IsAlive && (!tirador.HasValue || s.Team != tirador.Value);

        // Cubierto: la IA tomo cobertura, esta agachado o tiene algo solido pegado. 'borde' es donde salta el polvo.
        bool Cubierto(Soldier s, out Vector3 borde)
        {
            var p = s.transform.position;
            borde = p;
            int n = Physics.OverlapSphereNonAlloc(p, RadioDeCubierto, cercanos, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++)
            {
                var c = cercanos[i];
                if (c is TerrainCollider || c.transform.IsChildOf(s.transform) || !NavService.BlocksMovement(c)) continue;
                var b = c.bounds;
                if (b.max.y < p.y - 0.3f || b.size.y < Coberturas.AlturaMinima || Mathf.Max(b.size.x, b.size.z) > Coberturas.LadoMaximo) continue;
                var cerca = b.ClosestPoint(p);
                borde = new Vector3(cerca.x, Mathf.Min(b.max.y, p.y + 0.6f), cerca.z);
                return true;
            }
            return (s.Brain != null && s.Brain.EnCobertura) || (s.Motor != null && s.Motor.IsCrouching);
        }

        void Sumar(Soldier s, float cantidad, int bala)
        {
            Medidor m = null;
            foreach (var x in medidores)
                if (x.Soldado == s) { m = x; break; }
            if (m == null)
            {
                if (medidores.Count >= Tope.Instancias) Soltar(0);
                medidores.Add(m = new Medidor { Soldado = s });
            }
            if (bala != 0 && m.UltimaBala == bala) return;
            m.UltimaBala = bala;
            m.Nivel = Mathf.Min(1f, m.Nivel + cantidad);
            m.Quieto = 0f;
            ContarDisparo();
            if (m.Zona == 0 && m.Nivel >= Entra)
            {
                m.Zona = InfluenciaDeCampo.Agregar(TipoDeInfluencia.Supresion, s.transform.position, RadioDeZona, 0f);
                if (s.Brain != null) s.Brain.RecibirSupresion(2.5f);
            }
        }

        void Salpicar(Vector3 punto, Vector3 normal)
        {
            var color = PaletaDeCampo.DeSuperficie(Contexto.SuperficieEn(punto)); color.a = 0.55f;
            int n = Mathf.RoundToInt(Entre(3f, 7f) * Intensidad);
            for (int i = 0; i < n; i++)
                polvo.Emitir(punto, (normal + Azar() * 0.7f) * Entre(0.4f, 1.6f) + Contexto.Viento * 0.3f, 1, color);
            var oscuro = color * 0.6f; oscuro.a = 1f;
            for (int i = 0; i < n; i++)
                astillas.Emitir(punto, (normal + Azar()) * Entre(1f, 3.5f) + Vector3.up * 1.5f, 1, oscuro);
        }

        protected override void AlTick(float dt)
        {
            Rastrear(dt);
            for (int i = medidores.Count - 1; i >= 0; i--)
            {
                var m = medidores[i];
                if (!Vale(m.Soldado, null)) { Soltar(i); continue; }
                m.Quieto += dt;
                if (m.Quieto > Calma) m.Nivel -= Caida * dt;
                if (m.Nivel <= 0f) { Soltar(i); continue; }
                if (m.Zona == 0) continue;
                if (m.Nivel < Sale) { InfluenciaDeCampo.Quitar(m.Zona); m.Zona = 0; }
                else InfluenciaDeCampo.Mover(m.Zona, m.Soldado.transform.position, RadioDeZona);
            }
            PintarBorde(dt);
        }

        // Las que pasan de largo: el tramo que cada bala recorrio desde el cuadro anterior.
        void Rastrear(float dt)
        {
            var vuelo = Projectile.ActiveInstances;
            otras.Clear();
            for (int i = 0; i < vuelo.Count; i++)
            {
                var p = vuelo[i];
                if (p == null || p.RadioDeExplosion > 0f) continue;
                var pos = p.transform.position;
                if (!balas.TryGetValue(p.InstanciaId, out var antes)) antes = pos - p.Velocity * dt;
                otras[p.InstanciaId] = pos;
                if (EnRango(pos)) PasoDeBala(antes, pos, p.InstanciaId, p.BandoDelDueno);
            }
            var cambio = balas; balas = otras; otras = cambio;
        }

        public void PasoDeBala(Vector3 desde, Vector3 hasta, int bala, TeamId tirador)
        {
            var d = hasta - desde;
            float largo2 = d.sqrMagnitude;
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (!Vale(s, tirador)) continue;
                float t = largo2 > 0f ? Mathf.Clamp01(Vector3.Dot(s.transform.position - desde, d) / largo2) : 0f;
                var cerca = desde + d * t;
                if ((s.transform.position - cerca).sqrMagnitude > Distancia * Distancia || !Cubierto(s, out var filo)) continue;
                float antes = NivelDe(s);
                Sumar(s, PorBala, bala);
                if (NivelDe(s) > antes) Salpicar(filo, Vector3.up);
            }
        }

        void Soltar(int i)
        {
            if (medidores[i].Zona != 0) InfluenciaDeCampo.Quitar(medidores[i].Zona);
            medidores.RemoveAt(i);
        }

        void PintarBorde(float dt)
        {
            var director = SP.Presentation.KillFeedbackDirector.Instance;
            var jugador = director != null && director.Brain != null ? director.Brain.Current : null;
            float nivel = jugador != null ? NivelDe(jugador) : 0f;
            if (borde == null)
            {
                if (nivel <= 0f) return;
                borde = CrearBorde();
            }
            var c = borde.color;
            float alfa = Mathf.MoveTowards(c.a, nivel * 0.8f * Intensidad, dt * 2.5f);
            borde.color = new Color(c.r, c.g, c.b, alfa);
            borde.enabled = alfa > 0.01f;
        }

        RawImage CrearBorde()
        {
            var lienzo = new GameObject("SP_PolvoDeBorde", typeof(Canvas));
            lienzo.transform.SetParent(Raiz, false);
            var canvas = lienzo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = -5;   // debajo del HUD
            var imagen = new GameObject("SP_Polvo").AddComponent<RawImage>();
            imagen.transform.SetParent(lienzo.transform, false);
            var r = imagen.rectTransform;
            r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = r.offsetMax = Vector2.zero;
            imagen.texture = Manchas();
            imagen.raycastTarget = false;
            var polvoso = PaletaDeCampo.Polvo; polvoso.a = 0f;
            imagen.color = polvoso;
            return imagen;
        }

        // Grumos de polvo solo en los bordes (el centro queda limpio), generados por codigo.
        static Texture2D Manchas()
        {
            if (manchas != null) return manchas;
            const int lado = 96;
            manchas = new Texture2D(lado, lado, TextureFormat.RGBA32, false) { name = "SP_PolvoDeBorde", wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
            var px = new Color32[lado * lado];
            for (int y = 0; y < lado; y++)
                for (int x = 0; x < lado; x++)
                {
                    float dx = (x + 0.5f) / lado * 2f - 1f, dy = (y + 0.5f) / lado * 2f - 1f;
                    float orilla = Mathf.Clamp01((Mathf.Max(Mathf.Abs(dx), Mathf.Abs(dy)) * 0.6f + Mathf.Sqrt(dx * dx + dy * dy) * 0.4f - 0.62f) * 2.6f);
                    float grumo = 0.45f + 0.9f * Mathf.PerlinNoise(x * 0.11f, y * 0.11f) * Mathf.PerlinNoise(x * 0.31f + 7f, y * 0.31f);
                    px[y * lado + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(orilla * grumo) * 255f));
                }
            manchas.SetPixels32(px);
            manchas.Apply();
            return manchas;
        }

        Vector3 Azar() => new Vector3(Entre(-1f, 1f), Entre(-0.4f, 1f), Entre(-1f, 1f));
        float Entre(float a, float b) => a + (float)azar.NextDouble() * (b - a);
    }
}
