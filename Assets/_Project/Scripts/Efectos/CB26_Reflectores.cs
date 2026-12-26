using System.Collections.Generic;
using SP.Core;
using SP.Operacion;
using SP.Presentation;
using UnityEngine;
using UnityEngine.Rendering;

namespace SP.Efectos
{
    // Comun a CB-26..CB-30: desde donde se mira (la camara principal; las comprobaciones sin camara fijan 'Prueba').
    public static class CB2630Ojo
    {
        public static Vector3? Prueba;

        public static bool En(out Vector3 posicion)
        {
            if (Prueba.HasValue) { posicion = Prueba.Value; return true; }
            var camara = CamaraPrincipal.Actual;
            posicion = camara != null ? camara.transform.position : Vector3.zero;
            return camara != null;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => Prueba = null;
    }

    // Lamparas rompibles cercanas: consulta de fisica acotada alrededor del ojo, nada de busquedas globales.
    internal static class CB2630Lamparas
    {
        static readonly Collider[] golpes = new Collider[512];

        internal static void Buscar(Vector3 centro, float radio, List<Light> salida)
        {
            int n = Physics.OverlapSphereNonAlloc(centro, radio, golpes, ~0, QueryTriggerInteraction.Collide);
            for (int i = 0; i < n; i++)
            {
                var lampara = golpes[i].GetComponentInParent<Luminaria>();
                if (lampara == null || lampara.Rota || !lampara.TryGetComponent<Light>(out var luz) || !luz.enabled) continue;
                if (!salida.Contains(luz)) salida.Add(luz);
            }
        }
    }

    // CB-26: haz volumetrico (dos conos aditivos) con motas de polvo sobre ReflectorVigia y focos, y destello cuando
    // apunta a la camara. El haz que sigue a alguien pasa a rojo de alarma (lectura de la deteccion, D2).
    public sealed class CB26_Reflectores : EfectoDeCampo
    {
        const float IntervaloDeBusqueda = 1f, LargoPorDefecto = 30f, MotasPorSegundo = 9f;

        sealed class CB26Haz
        {
            public GameObject Raiz, Brillo;
            public MeshRenderer Exterior, Interior, Destello;
            public Light Luz;
            public ReflectorVigia Vigia;
            public float Motas, Fase;
            public int Variante;
            public bool Alumbra, Deslumbra;
        }

        // Variantes: sodio calido, luna palida y ambar polvoriento (con parpadeo).
        static readonly Color[] Tintes = { new Color(0.95f, 0.85f, 0.6f), new Color(0.72f, 0.8f, 0.85f), new Color(0.9f, 0.68f, 0.35f) };
        static readonly int ColorBase = Shader.PropertyToID("_BaseColor"), ColorViejo = Shader.PropertyToID("_Color");
        static readonly List<Light> anotadas = new List<Light>(8);
        static Mesh cono, placa;

        readonly List<CB26Haz> haces = new List<CB26Haz>(16);
        readonly List<Light> halladas = new List<Light>(16);
        readonly System.Random azar = new System.Random(2601);
        MaterialPropertyBlock bloque;
        ParticleSystem motas;
        float hastaBuscar, reloj;

        public override string Codigo => "CB-26";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(200, 16, 120f);
        public override int Instancias => haces.Count;
        public int Motas => motas != null ? motas.particleCount : 0;
        public int Destellos { get; private set; }

        // Focos de guion (spot) que no son ReflectorVigia ni Luminaria.
        public static void Registrar(Light foco)
        {
            if (foco != null && !anotadas.Contains(foco)) anotadas.Add(foco);
        }

        public static void Olvidar(Light foco) => anotadas.Remove(foco);

        protected override void AlIniciar()
        {
            bloque = new MaterialPropertyBlock();
            hastaBuscar = reloj = 0f;
            Destellos = 0;
            motas = FabricaDeParticulas.Crear(Raiz, new RecetaDeParticulas
            {
                Nombre = "MotasDeHaz", Maximo = Tope.Particulas, Bucle = true, VidaMin = 1.2f, VidaMax = 2.6f,
                TamanoMin = 0.03f, TamanoMax = 0.08f, Aditivo = true, Textura = EmisorDeVehiculo.Disco, Color = new Color(0.9f, 0.85f, 0.7f, 0.7f)
            });
            motas.Play();
        }

        protected override void AlTick(float dt)
        {
            reloj += dt;
            hastaBuscar -= dt;
            if (hastaBuscar <= 0f)
            {
                hastaBuscar = IntervaloDeBusqueda;
                Buscar();
            }
            bool hayOjo = CB2630Ojo.En(out var ojo);
            for (int i = haces.Count - 1; i >= 0; i--)
            {
                var h = haces[i];
                if (h.Luz == null || !h.Luz.enabled || !h.Luz.gameObject.activeInHierarchy || (h.Vigia != null && h.Vigia.EstaRoto)) { Cerrar(i); continue; }
                Mover(h, dt, hayOjo, ojo);
            }
        }

        void Buscar()
        {
            var vigias = ReflectorVigia.Todos;
            for (int i = 0; i < vigias.Count; i++)
                if (vigias[i] != null && !vigias[i].EstaRoto) Sumar(vigias[i].Luz, vigias[i]);
            for (int i = anotadas.Count - 1; i >= 0; i--)
            {
                if (anotadas[i] == null) anotadas.RemoveAt(i);
                else Sumar(anotadas[i], null);
            }
            if (!CB2630Ojo.En(out var ojo)) return;
            halladas.Clear();
            CB2630Lamparas.Buscar(ojo, Mathf.Min(Tope.Distancia, 45f), halladas);
            foreach (var luz in halladas)
                if (luz.type == LightType.Spot) Sumar(luz, null);
        }

        void Sumar(Light luz, ReflectorVigia vigia)
        {
            if (luz == null || !luz.enabled || haces.Count >= Tope.Instancias || !EnRango(luz.transform.position)) return;
            foreach (var x in haces)
                if (x.Luz == luz) return;
            var h = new CB26Haz { Luz = luz, Vigia = vigia, Variante = azar.Next(Tintes.Length), Fase = (float)azar.NextDouble() * 20f };
            h.Raiz = new GameObject("SP_HazVolumetrico");
            h.Raiz.transform.SetParent(Raiz, false);
            h.Exterior = Malla(h.Raiz.transform, "Exterior", Cono(), Vector3.one, null);
            h.Interior = Malla(h.Raiz.transform, "Interior", Cono(), new Vector3(0.45f, 0.45f, 0.85f), null);
            h.Brillo = new GameObject("SP_DestelloDeHaz");
            h.Brillo.transform.SetParent(Raiz, false);
            h.Destello = Malla(h.Brillo.transform, "Placa", Placa(), Vector3.one, EmisorDeVehiculo.Disco);
            h.Brillo.SetActive(false);
            haces.Add(h);
            ContarDisparo();
        }

        void Mover(CB26Haz h, float dt, bool hayOjo, Vector3 ojo)
        {
            var t = h.Luz.transform;
            float largo = h.Vigia != null ? h.Vigia.LargoActualDelHaz : Mathf.Min(h.Luz.range, LargoPorDefecto);
            float tangente = Mathf.Tan(Mathf.Clamp(h.Luz.spotAngle, 5f, 90f) * 0.5f * Mathf.Deg2Rad);
            h.Raiz.transform.SetPositionAndRotation(t.position, t.rotation);
            h.Raiz.transform.localScale = new Vector3(largo * tangente, largo * tangente, largo);

            bool alarma = h.Vigia != null && h.Vigia.Siguiendo;
            var tinte = alarma ? Color.Lerp(PaletaDeCampo.Enemigo, Tintes[0], 0.3f) : Tintes[h.Variante];
            float pulso = h.Variante == 2 ? 0.7f + 0.3f * Mathf.PerlinNoise(reloj * 9f, h.Fase) : 0.9f + 0.1f * Mathf.Sin(reloj * 1.7f + h.Fase);
            if (alarma) pulso = 1.2f;
            Pintar(h.Exterior, tinte, 0.07f * pulso * Intensidad);
            Pintar(h.Interior, tinte, 0.1f * pulso * Intensidad);

            h.Motas += dt * MotasPorSegundo * Intensidad;
            while (h.Motas >= 1f)
            {
                h.Motas -= 1f;
                if (motas.particleCount >= Tope.Particulas || PresupuestoDeEfectos.Conceder(1) == 0) break;
                float k = Entre(0.08f, 0.85f), radio = largo * k * tangente * 0.8f;
                float ang = Entre(0f, Mathf.PI * 2f), r = radio * Mathf.Sqrt(Entre(0f, 1f));
                var punto = t.position + t.forward * (largo * k) + t.right * (Mathf.Cos(ang) * r) + t.up * (Mathf.Sin(ang) * r);
                var deriva = Contexto.Viento * 0.25f + new Vector3(Entre(-0.15f, 0.15f), Entre(-0.1f, 0.15f), Entre(-0.15f, 0.15f));
                motas.Emit(new ParticleSystem.EmitParams { position = punto, velocity = deriva, applyShapeToPosition = false }, 1);
            }

            // Destello: el ojo esta dentro del haz. Mas fuerte cuanto mas de frente.
            float alineado = 0f;
            var haciaOjo = ojo - t.position;
            if (hayOjo && haciaOjo.magnitude <= largo * 1.2f && haciaOjo.sqrMagnitude > 1f)
                alineado = Mathf.Clamp01(1f - Vector3.Angle(t.forward, haciaOjo) / (h.Luz.spotAngle * 0.5f + 8f));
            bool deslumbra = alineado > 0f;
            if (deslumbra != h.Deslumbra)
            {
                h.Deslumbra = deslumbra;
                h.Brillo.SetActive(deslumbra);
                if (deslumbra) Destellos++;
            }
            if (!deslumbra) return;
            h.Brillo.transform.SetPositionAndRotation(t.position + haciaOjo.normalized * 0.6f, Quaternion.LookRotation(haciaOjo.normalized));
            float tamano = Mathf.Lerp(1.2f, 4.5f, alineado);
            h.Brillo.transform.localScale = new Vector3(tamano * (h.Variante == 1 ? 1.8f : 1f), tamano * (h.Variante == 1 ? 0.45f : 1f), 1f);
            Pintar(h.Destello, tinte, 0.75f * alineado * Intensidad);
        }

        void Pintar(Renderer r, Color color, float alfa)
        {
            color.a = Mathf.Clamp01(alfa);
            bloque.SetColor(ColorBase, color);
            bloque.SetColor(ColorViejo, color);
            r.SetPropertyBlock(bloque);
        }

        static MeshRenderer Malla(Transform padre, string nombre, Mesh malla, Vector3 escala, Texture2D textura)
        {
            var go = new GameObject("SP_" + nombre);
            go.transform.SetParent(padre, false);
            go.transform.localScale = escala;
            go.AddComponent<MeshFilter>().sharedMesh = malla;
            var r = go.AddComponent<MeshRenderer>();
            r.sharedMaterial = FabricaDeParticulas.Material(true, textura);
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;
            return r;
        }

        // Cono unitario (largo 1 en +Z, radio 1 en la punta), dos caras, opaco en la lampara y desvanecido al final.
        static Mesh Cono()
        {
            if (cono != null) return cono;
            const int lados = 20;
            var v = new Vector3[lados + 1];
            var c = new Color[lados + 1];
            var t = new int[lados * 6];
            c[0] = Color.white;
            for (int i = 0; i < lados; i++)
            {
                float a = i / (float)lados * Mathf.PI * 2f;
                v[i + 1] = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 1f);
                c[i + 1] = new Color(1f, 1f, 1f, 0f);
                int j = (i + 1) % lados + 1, k = i * 6;
                t[k] = 0; t[k + 1] = i + 1; t[k + 2] = j;
                t[k + 3] = 0; t[k + 4] = j; t[k + 5] = i + 1;
            }
            cono = new Mesh { name = "SP_ConoDeHaz", hideFlags = HideFlags.HideAndDontSave, vertices = v, colors = c, triangles = t };
            cono.RecalculateBounds();
            return cono;
        }

        static Mesh Placa()
        {
            if (placa != null) return placa;
            placa = new Mesh
            {
                name = "SP_PlacaDeDestello",
                hideFlags = HideFlags.HideAndDontSave,
                vertices = new[] { new Vector3(-0.5f, -0.5f), new Vector3(0.5f, -0.5f), new Vector3(0.5f, 0.5f), new Vector3(-0.5f, 0.5f) },
                uv = new[] { Vector2.zero, Vector2.right, Vector2.one, Vector2.up },
                colors = new[] { Color.white, Color.white, Color.white, Color.white },
                triangles = new[] { 0, 1, 2, 0, 2, 3, 0, 2, 1, 0, 3, 2 }
            };
            placa.RecalculateBounds();
            return placa;
        }

        void Cerrar(int i)
        {
            if (haces[i].Raiz != null) Destruir(haces[i].Raiz);
            if (haces[i].Brillo != null) Destruir(haces[i].Brillo);
            haces.RemoveAt(i);
        }

        protected override void AlApagar()
        {
            while (haces.Count > 0) Cerrar(haces.Count - 1);
            PresupuestoDeEfectos.Olvidar(motas);
            motas = null;
        }

        float Entre(float a, float b) => a + (float)azar.NextDouble() * (b - a);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => anotadas.Clear();
    }
}
