using System.Collections.Generic;
using SP.Actors;
using SP.Core;
using SP.Operacion;
using UnityEngine;

namespace SP.Efectos
{
    // CB-27: polillas alrededor de las lamparas y luciernagas en el bosque tranquilo. Las luciernagas se apagan con
    // disparos, explosiones o ruidos cercanos y vuelven de a poco: si no brillan, hubo combate.
    public sealed class CB27_Insectos : EfectoDeCampo
    {
        public const float RadioDeSusto = 30f, SegundosApagadas = 9f, SegundosDeRegreso = 4f;
        const float IntervaloDeBusqueda = 2f;
        const int PolillasPorLampara = 9, LuciernagasPorGrupo = 14;

        sealed class CB27Grupo
        {
            public Transform Lampara;     // null en las luciernagas
            public Light Luz;
            public Vector3 Centro;
            public bool Luciernagas;
            public float Apagadas;        // segundos que faltan de oscuridad total (menos el regreso)
            public int Ruido, Cuantos, Variante;
        }

        static readonly List<Transform> lamparasAnotadas = new List<Transform>(8);
        static readonly List<Vector3> claros = new List<Vector3>(8);

        readonly List<CB27Grupo> grupos = new List<CB27Grupo>(16);
        readonly List<Light> halladas = new List<Light>(16);
        readonly System.Random azar = new System.Random(2701);
        ParticleSystem bichos;
        ParticleSystem.Particle[] particulas;
        float hastaBuscar, reloj;

        public override string Codigo => "CB-27";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(150, 16, 35f);
        public override int Instancias => grupos.Count;
        public int Insectos => bichos != null ? bichos.particleCount : 0;
        public int LuciernagasEncendidas { get; private set; }

        public static void RegistrarLampara(Transform lampara)
        {
            if (lampara != null && !lamparasAnotadas.Contains(lampara)) lamparasAnotadas.Add(lampara);
        }

        public static void RegistrarClaro(Vector3 punto) => claros.Add(punto);

        public static void QuitarAnotados()
        {
            lamparasAnotadas.Clear();
            claros.Clear();
        }

        protected override void AlIniciar()
        {
            hastaBuscar = reloj = 0f;
            bichos = FabricaDeParticulas.Crear(Raiz, new RecetaDeParticulas
            {
                Nombre = "Insectos", Maximo = Tope.Particulas, Bucle = true, VidaMin = 1000f, VidaMax = 1000f, VelocidadMax = 0f,
                Textura = EmisorDeVehiculo.Disco, Aditivo = true, AlfaFinal = 1f
            });
            bichos.Play();
            particulas = new ParticleSystem.Particle[Tope.Particulas];
            Escuchar<ShotFiredEvent>(e =>
            {
                var s = ActorRegistry.FindById(e.ShooterId);
                if (s != null) Asustar(s.transform.position);
            });
            Escuchar<GrenadeExplodedEvent>(e => Asustar(e.Position));
            Escuchar<VehicleDestroyedEvent>(e => { if (e.Vehicle != null) Asustar(e.Vehicle.transform.position); });
        }

        // Ruido de combate en 'punto': las luciernagas cercanas se apagan.
        public void Asustar(Vector3 punto)
        {
            foreach (var g in grupos)
                if (g.Luciernagas && (g.Centro - punto).sqrMagnitude <= RadioDeSusto * RadioDeSusto) Apagarlas(g);
        }

        void Apagarlas(CB27Grupo g) => g.Apagadas = SegundosApagadas + SegundosDeRegreso;

        protected override void AlTick(float dt)
        {
            reloj += dt;
            hastaBuscar -= dt;
            if (hastaBuscar <= 0f)
            {
                hastaBuscar = IntervaloDeBusqueda;
                Buscar();
            }
            int n = 0;
            LuciernagasEncendidas = 0;
            for (int i = grupos.Count - 1; i >= 0; i--)
            {
                var g = grupos[i];
                bool apagadaLaLampara = !g.Luciernagas && (g.Lampara == null || !g.Lampara.gameObject.activeInHierarchy || (g.Luz != null && !g.Luz.enabled));
                if (apagadaLaLampara || !EnRango(g.Centro)) { grupos.RemoveAt(i); continue; }
                if (!g.Luciernagas) g.Centro = g.Lampara.position;
                else
                {
                    g.Apagadas = Mathf.Max(0f, g.Apagadas - dt);
                    if (InfluenciaDeCampo.RuidoNuevo(g.Centro, g.Ruido, out _, out int id))
                    {
                        g.Ruido = id;
                        Apagarlas(g);
                    }
                }
                n = Volar(g, i, n);
            }
            bichos.SetParticles(particulas, n);
        }

        // Posiciones como funcion del tiempo (sin estado por insecto): aleteo de polilla o deriva de luciernaga.
        int Volar(CB27Grupo g, int grupo, int n)
        {
            float regreso = g.Apagadas <= 0f ? 1f : Mathf.Clamp01(1f - g.Apagadas / SegundosDeRegreso);
            for (int k = 0; k < g.Cuantos && n < particulas.Length; k++)
            {
                float f = grupo * 31.7f + k * 5.3f;
                Vector3 p;
                Color color;
                float tamano;
                if (g.Luciernagas)
                {
                    float t = reloj * 0.12f;
                    p = g.Centro + new Vector3((Mathf.PerlinNoise(f, t) - 0.5f) * 9f, 0.25f + Mathf.PerlinNoise(t, f) * 1.6f, (Mathf.PerlinNoise(f + 40f, t) - 0.5f) * 9f);
                    float titila = Mathf.Clamp01(Mathf.Sin(reloj * (1.1f + k % 4 * 0.35f) + f) * 1.6f);
                    color = g.Variante == 0 ? new Color(0.75f, 0.8f, 0.3f) : new Color(0.9f, 0.68f, 0.25f);
                    color.a = titila * regreso * Intensidad;
                    tamano = 0.09f;
                    if (color.a > 0.05f) LuciernagasEncendidas++;
                }
                else
                {
                    float v = (k % 2 == 0 ? 1f : -1f) * (2.4f + k % 3 * 1.1f);
                    float radio = 0.25f + 0.55f * Mathf.PerlinNoise(f, reloj * 0.8f);
                    p = g.Centro + new Vector3(Mathf.Cos(reloj * v + f) * radio, Mathf.Sin(reloj * v * 1.7f + f) * 0.3f, Mathf.Sin(reloj * v + f) * radio);
                    color = g.Variante == 0 ? new Color(0.55f, 0.5f, 0.4f, 0.55f) : new Color(0.45f, 0.42f, 0.38f, 0.5f);
                    tamano = g.Variante == 0 ? 0.06f : 0.045f;
                }
                particulas[n++] = new ParticleSystem.Particle { position = p, startColor = color, startSize = tamano, startLifetime = 1000f, remainingLifetime = 999f };
            }
            return n;
        }

        void Buscar()
        {
            for (int i = lamparasAnotadas.Count - 1; i >= 0; i--)
            {
                var l = lamparasAnotadas[i];
                if (l == null) lamparasAnotadas.RemoveAt(i);
                else SumarLampara(l, l.GetComponent<Light>());
            }
            var vigias = ReflectorVigia.Todos;
            for (int i = 0; i < vigias.Count; i++)
                if (vigias[i] != null && !vigias[i].EstaRoto && vigias[i].Luz != null) SumarLampara(vigias[i].Luz.transform, vigias[i].Luz);
            if (CB2630Ojo.En(out var ojo))
            {
                halladas.Clear();
                CB2630Lamparas.Buscar(ojo, Tope.Distancia, halladas);
                foreach (var luz in halladas) SumarLampara(luz.transform, luz);
            }
            foreach (var p in claros) SumarClaro(p);
            var sitios = Contexto.Vestido.Sitios;
            for (int i = 0; i < sitios.Count; i++)
                if (sitios[i].Tipo == TipoDeSitio.Niebla && Contexto.BiomaEn(sitios[i].Centro) == BiomaDeCampo.Bosque) SumarClaro(sitios[i].Centro);
        }

        void SumarLampara(Transform lampara, Light luz)
        {
            if (grupos.Count >= Tope.Instancias || (luz != null && !luz.enabled) || !lampara.gameObject.activeInHierarchy || !EnRango(lampara.position)) return;
            foreach (var g in grupos)
                if (g.Lampara == lampara) return;
            Sumar(new CB27Grupo { Lampara = lampara, Luz = luz, Centro = lampara.position, Cuantos = PolillasPorLampara - azar.Next(4) });
        }

        void SumarClaro(Vector3 punto)
        {
            if (grupos.Count >= Tope.Instancias || !EnRango(punto)) return;
            foreach (var g in grupos)
                if (g.Luciernagas && (g.Centro - punto).sqrMagnitude < 4f) return;
            var grupo = new CB27Grupo { Luciernagas = true, Centro = punto, Cuantos = LuciernagasPorGrupo - azar.Next(5) };
            // Los ruidos anteriores a la aparicion no asustan.
            InfluenciaDeCampo.RuidoNuevo(punto, 0, out _, out grupo.Ruido);
            Sumar(grupo);
        }

        void Sumar(CB27Grupo g)
        {
            g.Variante = azar.Next(2);
            grupos.Add(g);
            ContarDisparo();
        }

        protected override void AlApagar()
        {
            grupos.Clear();
            LuciernagasEncendidas = 0;
            PresupuestoDeEfectos.Olvidar(bichos);
            bichos = null;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => QuitarAnotados();
    }
}
