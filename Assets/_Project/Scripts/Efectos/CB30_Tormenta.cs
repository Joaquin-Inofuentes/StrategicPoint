using SP.Mensajeria;
using System.Collections.Generic;
using SP.Presentation;
using UnityEngine;

namespace SP.Efectos
{
    // CB-30: tormenta del bosque y del valle: relampagos que alumbran la escena (zona de luz de 0,4 s que revela), trueno
    // tardio que tapa el ruido 2 s, lluvia en rafagas, salpicaduras y goteo de aleros.
    public sealed class CB30_Tormenta : EfectoDeCampo
    {
        public const float SegundosDeRevelado = 0.4f, SegundosDeTrueno = 2f, FactorDeOidoConTrueno = 0.35f, RadioDeRevelado = 80f;
        const float RadioDeLluvia = 14f, AlturaDeLluvia = 11f;
        const int MaximoDeAleros = 12;

        sealed class CB30Rayo
        {
            public float Edad, Trueno, Volumen, Tono, Azimut;
            public int Variante;
            public bool Sono;
        }

        static readonly List<Vector3> alerosAnotados = new List<Vector3>(8);

        readonly List<CB30Rayo> rayos = new List<CB30Rayo>(4);
        readonly List<Vector3> aleros = new List<Vector3>(MaximoDeAleros);
        readonly System.Random azar = new System.Random(3001);
        ParticleSystem lluvia, salpicaduras, goteo;
        Light luz;
        float reloj, hastaRayo, hastaBioma, hastaAlero, gotas, salpicar, gotear, tapado;
        bool llueve;
        int alero;

        public override string Codigo => "CB-30";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(900, 4, 80f);
        public override int Instancias => rayos.Count;
        public bool Automatica { get; set; } = true;
        public bool? Clima { get; set; }   // quien fija el tiempo (las misiones de la libreta); null = segun el bioma
        public bool Lloviendo => llueve;
        public int Relampagos { get; private set; }
        public int Truenos { get; private set; }
        public float BrilloActual => luz != null && luz.enabled ? luz.intensity : 0f;
        public int Gotas => (lluvia != null ? lluvia.particleCount : 0) + (salpicaduras != null ? salpicaduras.particleCount : 0) + (goteo != null ? goteo.particleCount : 0);

        // Puntos de goteo de guion (bordes de techos).
        public static void RegistrarAlero(Vector3 punto) => alerosAnotados.Add(punto);

        protected override void AlIniciar()
        {
            reloj = hastaBioma = hastaAlero = gotas = salpicar = gotear = tapado = 0f;
            Automatica = true;
            llueve = false;
            alero = 0;
            Relampagos = Truenos = 0;
            hastaRayo = Entre(8f, 20f);
            int max = Tope.Particulas;
            lluvia = Sistema(new RecetaDeParticulas { Nombre = "LluviaRacheada", Maximo = max * 2 / 3, VidaMin = 0.6f, VidaMax = 0.8f, TamanoMin = 0.025f, TamanoMax = 0.045f, Estirada = true, Color = new Color(0.45f, 0.53f, 0.62f, 0.45f), AlfaFinal = 0.3f });
            salpicaduras = Sistema(new RecetaDeParticulas { Nombre = "Salpicaduras", Maximo = max / 4, VidaMin = 0.15f, VidaMax = 0.3f, TamanoMin = 0.03f, TamanoMax = 0.07f, Gravedad = 1f, Color = new Color(0.5f, 0.58f, 0.66f, 0.6f), Textura = EmisorDeVehiculo.Disco });
            goteo = Sistema(new RecetaDeParticulas { Nombre = "GoteoDeAlero", Maximo = max / 12, VidaMin = 0.5f, VidaMax = 0.8f, TamanoMin = 0.04f, TamanoMax = 0.07f, Gravedad = 1f, Estirada = true, Color = new Color(0.5f, 0.6f, 0.7f, 0.7f), AlfaFinal = 0.4f });
            lluvia.GetComponent<ParticleSystemRenderer>().maxParticleSize = 0.004f;
            var go = new GameObject("SP_Relampago");
            go.transform.SetParent(Raiz, false);
            luz = go.AddComponent<Light>();
            luz.type = LightType.Directional;
            luz.shadows = LightShadows.None;
            luz.color = new Color(0.68f, 0.76f, 0.92f);
            luz.intensity = 0f;
            luz.enabled = false;
        }

        ParticleSystem Sistema(RecetaDeParticulas receta)
        {
            receta.Bucle = true;
            var ps = FabricaDeParticulas.Crear(Raiz, receta);
            ps.Play();
            return ps;
        }

        // Variantes: 0 rayo cercano (doble golpe fuerte), 1 triple tembloroso, 2 resplandor lejano.
        public void Relampaguear(int variante = -1)
        {
            if (rayos.Count >= Tope.Instancias) return;
            if (variante < 0) variante = azar.Next(3);
            variante %= 3;
            float demora = variante == 0 ? Entre(0.5f, 1f) : variante == 1 ? Entre(1f, 2f) : Entre(2f, 3.5f);
            var r = new CB30Rayo { Variante = variante, Trueno = demora, Volumen = variante == 0 ? 0.9f : variante == 1 ? 0.65f : 0.4f, Tono = Entre(0.8f, 1.1f), Azimut = Entre(0f, 360f) };
            rayos.Add(r);
            luz.transform.rotation = Quaternion.Euler(Entre(30f, 65f), r.Azimut, 0f);
            CB2630Ojo.En(out var ojo);
            InfluenciaDeCampo.Agregar(TipoDeInfluencia.Luz, new Vector3(ojo.x, 0f, ojo.z), RadioDeRevelado, SegundosDeRevelado);
            Relampagos++;
            ContarDisparo();
        }

        // Curva de luz de cada variante: destellos cortos, no un encendido parejo.
        public static float Brillo(int variante, float t)
        {
            if (t < 0f || t >= SegundosDeRevelado) return 0f;
            if (variante == 0) return t < 0.08f ? 1.6f : t < 0.16f ? 0.2f : 1.3f * (1f - (t - 0.16f) / (SegundosDeRevelado - 0.16f));
            if (variante == 1) return Mathf.Repeat(t, 0.13f) < 0.06f ? 1f - t : 0.1f;
            return 0.55f * Mathf.Sin(Mathf.PI * t / SegundosDeRevelado);
        }

        protected override void AlTick(float dt)
        {
            reloj += dt;
            bool hayOjo = CB2630Ojo.En(out var ojo);
            hastaBioma -= dt;
            if (hastaBioma <= 0f)
            {
                hastaBioma = 1f;
                llueve = Clima ?? (hayOjo ? Contexto.BiomaEn(new Vector3(ojo.x, 0f, ojo.z)) : Contexto.BiomaBase) == BiomaDeCampo.Bosque;
            }
            if (llueve && Automatica)
            {
                hastaRayo -= dt;
                if (hastaRayo <= 0f)
                {
                    hastaRayo = Entre(9f, 26f);
                    Relampaguear();
                }
            }
            Rayos(dt, ojo);
            InfluenciaDeCampo.Lluvia = llueve && hayOjo;
            if (llueve && hayOjo) Llover(dt, ojo);
        }

        void Rayos(float dt, Vector3 ojo)
        {
            float brillo = 0f;
            for (int i = rayos.Count - 1; i >= 0; i--)
            {
                var r = rayos[i];
                r.Edad += dt;
                brillo = Mathf.Max(brillo, Brillo(r.Variante, r.Edad));
                if (!r.Sono && r.Edad >= r.Trueno)
                {
                    r.Sono = true;
                    Truenos++;
                    Suena.En(SfxKind.Trueno, ojo + Quaternion.Euler(0f, r.Azimut, 0f) * Vector3.forward * 30f, r.Volumen, 0.5f, PerfilEspacial.Para(SfxKind.Trueno), r.Tono);
                    Tapar();
                }
                if (r.Sono && r.Edad >= r.Trueno + SegundosDeTrueno) rayos.RemoveAt(i);
            }
            if (luz != null)
            {
                luz.intensity = brillo * Intensidad;
                luz.enabled = brillo > 0f;
            }
            if (tapado > 0f)
            {
                tapado -= dt;
                if (tapado <= 0f) Destapar();
            }
        }

        // El trueno baja el oido de todos; dos seguidos no se acumulan.
        void Tapar()
        {
            if (!InfluenciaDeCampo.Activa) return;
            if (tapado <= 0f) InfluenciaDeCampo.FactorDeOido = InfluenciaDeCampo.FactorDeOido * FactorDeOidoConTrueno;
            tapado = SegundosDeTrueno;
        }

        void Destapar()
        {
            tapado = 0f;
            if (InfluenciaDeCampo.Activa) InfluenciaDeCampo.FactorDeOido = InfluenciaDeCampo.FactorDeOido / FactorDeOidoConTrueno;
        }

        void Llover(float dt, Vector3 ojo)
        {
            // Rachas: la intensidad sube y baja sin cortarse del todo.
            float racha = 0.35f + Mathf.PerlinNoise(reloj * 0.18f, 3.1f);
            var viento = Contexto.Viento;
            // Una sola lluvia a la vez: si el clima del nivel ya esta dibujando gotas, aca quedan salpicaduras, aleros y rayos.
            if (!DaVinci.VFXFinal.View.Effects.Ex06_ClimaView.AnyRaining) gotas += dt * 420f * racha * Intensidad;
            var caida = new Vector3(viento.x * 1.8f, -16f, viento.z * 1.8f);
            while (gotas >= 1f)
            {
                gotas -= 1f;
                var lado = new Vector2(Entre(-RadioDeLluvia, RadioDeLluvia), Entre(-RadioDeLluvia, RadioDeLluvia));
                if (lado.sqrMagnitude < 4f) lado = lado.sqrMagnitude > 0.01f ? lado.normalized * 2f : new Vector2(2f, 0f);   // nada a menos de 2 m de la camara
                var p = ojo + new Vector3(lado.x, Entre(AlturaDeLluvia * 0.4f, AlturaDeLluvia), lado.y);
                p -= new Vector3(viento.x, 0f, viento.z);
                Emitir(lluvia, p, caida * Entre(0.9f, 1.15f));
            }

            salpicar += dt * 45f * racha * Intensidad;
            while (salpicar >= 1f)
            {
                salpicar -= 1f;
                var desde = new Vector3(ojo.x + Entre(-9f, 9f), ojo.y + 8f, ojo.z + Entre(-9f, 9f));
                var p = Contexto.Piso(desde, 40f, out var golpe) ? golpe.point : new Vector3(desde.x, 0f, desde.z);
                for (int k = 0; k < 3; k++) Emitir(salpicaduras, p + Vector3.up * 0.03f, new Vector3(Entre(-0.7f, 0.7f), Entre(0.6f, 1.5f), Entre(-0.7f, 0.7f)));
            }

            hastaAlero -= dt;
            if (hastaAlero <= 0f)
            {
                hastaAlero = 0.25f;
                BuscarAlero(ojo);
            }
            int total = aleros.Count + alerosAnotados.Count;
            gotear += dt * Mathf.Min(total, 8) * 3f;
            while (total > 0 && gotear >= 1f)
            {
                gotear -= 1f;
                int i = azar.Next(total);
                Emitir(goteo, i < aleros.Count ? aleros[i] : alerosAnotados[i - aleros.Count], Vector3.down * Entre(0.2f, 0.8f));
            }
        }

        // Alero = un techo (piso alto) con caida libre a 40 cm. Un rayo por vez, se van juntando.
        void BuscarAlero(Vector3 ojo)
        {
            var desde = new Vector3(ojo.x + Entre(-10f, 10f), ojo.y + 8f, ojo.z + Entre(-10f, 10f));
            if (!Contexto.Piso(desde, 30f, out var techo) || techo.point.y < 1.8f) return;
            float ang = Entre(0f, Mathf.PI * 2f);
            var lado = new Vector3(Mathf.Cos(ang), 0f, Mathf.Sin(ang)) * 0.4f;
            var afuera = techo.point + lado + Vector3.up * 0.3f;
            if (Contexto.Piso(afuera, 30f, out var abajo) && abajo.point.y > techo.point.y - 1f) return;
            var punto = techo.point + lado * 0.6f - Vector3.up * 0.08f;
            if (aleros.Count < MaximoDeAleros) aleros.Add(punto);
            else aleros[alero++ % MaximoDeAleros] = punto;
        }

        void Emitir(ParticleSystem ps, Vector3 punto, Vector3 velocidad)
        {
            if (Gotas >= Tope.Particulas || PresupuestoDeEfectos.Conceder(1) == 0) return;
            ps.Emit(new ParticleSystem.EmitParams { position = punto, velocity = velocidad, applyShapeToPosition = false }, 1);
        }

        protected override void AlApagar()
        {
            InfluenciaDeCampo.Lluvia = false;
            if (tapado > 0f) Destapar();
            rayos.Clear();
            aleros.Clear();
            PresupuestoDeEfectos.Olvidar(lluvia);
            PresupuestoDeEfectos.Olvidar(salpicaduras);
            PresupuestoDeEfectos.Olvidar(goteo);
            lluvia = salpicaduras = goteo = null;
            luz = null;
        }

        float Entre(float a, float b) => a + (float)azar.NextDouble() * (b - a);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => alerosAnotados.Clear();
    }
}
