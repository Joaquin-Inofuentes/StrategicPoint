using SP.Mensajeria;
using System.Collections.Generic;
using SP.Core;
using SP.Presentation;
using UnityEngine;
using UnityEngine.Rendering;

namespace SP.Efectos
{
    // CB-29: la guerra en el horizonte: resplandor de incendios, columnas de humo, rafagas antiaereas y fogonazos con su
    // trueno tarde. Va en un anillo centrado en el ojo (nunca se alcanza) y sin niebla (shader SP/Horizonte). Sin
    // influencia en el juego.
    public sealed class CB29_FrenteLejano : EfectoDeCampo
    {
        public const float RadioMaximo = 420f, VelocidadDelSonidoAparente = 340f;

        sealed class CB29Elemento
        {
            public Transform Objeto;
            public MeshRenderer Render;
            public Color Color;
            public float Azimut, Ancho, Alto, Base, Fase, Resta, Dura;   // Dura 0: permanente
        }

        static readonly int ColorBase = Shader.PropertyToID("_BaseColor"), ColorViejo = Shader.PropertyToID("_Color"), Semilla = Shader.PropertyToID("_Semilla");
        static readonly Material[] materiales = new Material[3];
        static Mesh quad;

        readonly List<CB29Elemento> elementos = new List<CB29Elemento>(12);
        readonly List<(float resta, float azimut, float volumen, float tono)> truenos = new List<(float, float, float, float)>(4);
        readonly System.Random azar = new System.Random(2901);
        MaterialPropertyBlock bloque;
        ParticleSystem trazadoras;
        Vector3 centro;
        float reloj, hastaFogonazo, hastaRafaga, hastaBala, radio, azimutDeRafaga, inclinacion;
        int balas;
        Color colorDeRafaga;

        public override string Codigo => "CB-29";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(250, 12, 600f);
        public override int Instancias => elementos.Count;
        public bool Automatica { get; set; } = true;
        public int Fogonazos { get; private set; }
        public int RafagasAntiaereas { get; private set; }
        public int TruenosSonados { get; private set; }
        public int Trazadoras => trazadoras != null ? trazadoras.particleCount : 0;

        protected override void AlIniciar()
        {
            bloque = new MaterialPropertyBlock();
            reloj = hastaBala = 0f;
            balas = 0;
            Automatica = true;
            Fogonazos = RafagasAntiaereas = TruenosSonados = 0;
            hastaFogonazo = Entre(3f, 8f);
            hastaRafaga = Entre(4f, 10f);
            radio = RadioMaximo * 0.7f;
            trazadoras = FabricaDeParticulas.Crear(Raiz, new RecetaDeParticulas
            {
                Nombre = "Antiaereas", Maximo = Tope.Particulas, Bucle = true, VidaMin = 1.2f, VidaMax = 2.2f, TamanoMin = 0.8f, TamanoMax = 1.4f,
                Aditivo = true, Estirada = true, AlfaFinal = 0f, Textura = EmisorDeVehiculo.Disco
            });
            trazadoras.GetComponent<ParticleSystemRenderer>().sharedMaterial = MaterialDe(1);
            trazadoras.Play();

            // Que se ve segun el bioma: la ciudad arde, la ruta tiene antiaereas, el bosque apenas un resplandor.
            var bioma = Contexto.BiomaBase;
            int incendios = bioma == BiomaDeCampo.Ciudad ? 4 : bioma == BiomaDeCampo.Industrial ? 3 : 2;
            int columnas = bioma == BiomaDeCampo.Ciudad || bioma == BiomaDeCampo.Industrial ? 3 : 2;
            float inicio = Entre(0f, 360f);
            for (int i = 0; i < incendios; i++)
            {
                float az = inicio + i * (360f / incendios) + Entre(-30f, 30f);
                var color = bioma == BiomaDeCampo.Industrial ? new Color(0.9f, 0.34f, 0.12f) : new Color(1f, Entre(0.4f, 0.55f), 0.14f);
                color.a = bioma == BiomaDeCampo.Bosque ? 0.22f : 0.38f;
                Sumar(0, color, az, Entre(90f, 160f), Entre(30f, 55f), 4f, 0f);
                if (i < columnas)
                    Sumar(2, new Color(0.1f, 0.09f, 0.09f, Entre(0.5f, 0.75f)), az + Entre(-4f, 4f), Entre(24f, 44f), Entre(80f, 150f), 0f, 0f);
            }
        }

        CB29Elemento Sumar(int modo, Color color, float azimut, float ancho, float alto, float baseY, float dura)
        {
            if (elementos.Count >= Tope.Instancias) return null;
            var go = new GameObject("SP_Horizonte");
            go.transform.SetParent(Raiz, false);
            go.AddComponent<MeshFilter>().sharedMesh = Quad();
            var r = go.AddComponent<MeshRenderer>();
            r.sharedMaterial = MaterialDe(modo);
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;
            var e = new CB29Elemento { Objeto = go.transform, Render = r, Color = color, Azimut = azimut, Ancho = ancho, Alto = alto, Base = baseY, Fase = Entre(0f, 50f), Resta = dura, Dura = dura };
            elementos.Add(e);
            return e;
        }

        // Fogonazo en el horizonte; el trueno llega despues, mas tarde cuanto mas lejos.
        public void Fogonear()
        {
            float azimut = Entre(0f, 360f), lejania = Entre(400f, 900f);
            var color = azar.Next(3) == 0 ? new Color(0.95f, 0.6f, 0.3f, 0.8f) : new Color(1f, 0.82f, 0.55f, 0.7f);
            float ancho = Entre(40f, 110f);
            if (Sumar(0, color, azimut, ancho, ancho * 0.5f, 6f, Entre(0.18f, 0.45f)) == null) return;
            if (truenos.Count < 4) truenos.Add((lejania / VelocidadDelSonidoAparente, azimut, Mathf.Lerp(0.35f, 0.12f, (lejania - 400f) / 500f), Entre(0.7f, 0.95f)));
            Fogonazos++;
            ContarDisparo();
        }

        // Rafaga antiaerea: trazadoras que suben en abanico desde un punto del horizonte.
        public void Disparar()
        {
            azimutDeRafaga = Entre(0f, 360f);
            inclinacion = Entre(-25f, 25f);
            colorDeRafaga = azar.Next(3) == 0 ? PaletaDeCampo.Enemigo : PaletaDeCampo.Objetivo;
            balas = azar.Next(8, 22);
            hastaBala = 0f;
            RafagasAntiaereas++;
            ContarDisparo();
        }

        protected override void AlTick(float dt)
        {
            reloj += dt;
            bool hayOjo = CB2630Ojo.En(out var ojo);
            var camara = CamaraPrincipal.Actual;
            radio = camara != null ? Mathf.Min(RadioMaximo, camara.farClipPlane * 0.85f) : RadioMaximo * 0.7f;
            centro = hayOjo ? new Vector3(ojo.x, 0f, ojo.z) : Vector3.zero;
            float escala = radio / RadioMaximo;

            hastaFogonazo -= dt;
            if (Automatica && hastaFogonazo <= 0f)
            {
                hastaFogonazo = Entre(3f, 12f);
                Fogonear();
            }
            hastaRafaga -= dt;
            if (Automatica && hastaRafaga <= 0f)
            {
                hastaRafaga = Entre(6f, 18f);
                Disparar();
            }
            Balas(dt, escala);

            for (int i = elementos.Count - 1; i >= 0; i--)
            {
                var e = elementos[i];
                float alfa = e.Color.a;
                if (e.Dura > 0f)
                {
                    e.Resta -= dt;
                    if (e.Resta <= 0f)
                    {
                        Destruir(e.Objeto.gameObject);
                        elementos.RemoveAt(i);
                        continue;
                    }
                    alfa *= e.Resta / e.Dura;
                }
                else alfa *= 0.75f + 0.25f * Mathf.PerlinNoise(reloj * 1.3f, e.Fase);
                var dir = Direccion(e.Azimut);
                float alto = e.Alto * escala;
                e.Objeto.SetPositionAndRotation(centro + dir * radio + Vector3.up * (e.Base * escala + alto * 0.45f), Quaternion.LookRotation(dir));
                e.Objeto.localScale = new Vector3(e.Ancho * escala, alto, 1f);
                var c = e.Color;
                c.a = Mathf.Clamp01(alfa * Intensidad);
                bloque.SetColor(ColorBase, c);
                bloque.SetColor(ColorViejo, c);
                bloque.SetFloat(Semilla, e.Fase);
                e.Render.SetPropertyBlock(bloque);
            }

            for (int i = truenos.Count - 1; i >= 0; i--)
            {
                var t = truenos[i];
                t.resta -= dt;
                if (t.resta > 0f) { truenos[i] = t; continue; }
                truenos.RemoveAt(i);
                TruenosSonados++;
                Suena.En(SfxKind.Trueno, (hayOjo ? ojo : centro) + Direccion(t.azimut) * 40f, t.volumen, 0.2f, PerfilEspacial.Para(SfxKind.Trueno), t.tono);
            }
        }

        void Balas(float dt, float escala)
        {
            if (balas <= 0) return;
            hastaBala -= dt;
            while (balas > 0 && hastaBala <= 0f)
            {
                hastaBala += 0.09f;
                balas--;
                if (PresupuestoDeEfectos.Conceder(1) == 0) continue;
                var dir = Direccion(azimutDeRafaga);
                var lado = new Vector3(dir.z, 0f, -dir.x);
                var sube = Quaternion.AngleAxis(inclinacion + Entre(-6f, 6f), dir) * Vector3.up;
                var p = new ParticleSystem.EmitParams
                {
                    position = centro + dir * (radio * 0.97f) + lado * Entre(-4f, 4f),
                    velocity = sube * Entre(55f, 80f) * escala,
                    startColor = colorDeRafaga,
                    applyShapeToPosition = false
                };
                trazadoras.Emit(p, 1);
            }
        }

        static Vector3 Direccion(float azimut) => Quaternion.Euler(0f, azimut, 0f) * Vector3.forward;

        // 0: resplandor (aditivo), 1: trazadoras (aditivo), 2: columna de humo (alfa).
        static Material MaterialDe(int modo)
        {
            if (materiales[modo] != null) return materiales[modo];
            var shader = RecursosCache.Cargar<Shader>("Shaders/SP_Horizonte");
            if (shader == null || !shader.isSupported) return materiales[modo] = FabricaDeParticulas.Material(modo != 2, EmisorDeVehiculo.Disco);
            var m = new Material(shader) { name = "SP_Horizonte_" + modo, hideFlags = HideFlags.HideAndDontSave };
            m.SetInt("_DstBlend", (int)(modo == 2 ? BlendMode.OneMinusSrcAlpha : BlendMode.One));
            m.SetFloat("_Modo", modo == 2 ? 1f : 0f);
            m.renderQueue = (int)RenderQueue.Transparent - (modo == 2 ? 100 : 90);
            return materiales[modo] = m;
        }

        static Mesh Quad()
        {
            if (quad != null) return quad;
            quad = new Mesh
            {
                name = "SP_QuadDeHorizonte",
                hideFlags = HideFlags.HideAndDontSave,
                vertices = new[] { new Vector3(-0.5f, -0.5f), new Vector3(0.5f, -0.5f), new Vector3(0.5f, 0.5f), new Vector3(-0.5f, 0.5f) },
                uv = new[] { Vector2.zero, Vector2.right, Vector2.one, Vector2.up },
                colors = new[] { Color.white, Color.white, Color.white, Color.white },
                triangles = new[] { 0, 1, 2, 0, 2, 3, 0, 2, 1, 0, 3, 2 }
            };
            quad.RecalculateBounds();
            return quad;
        }

        protected override void AlApagar()
        {
            elementos.Clear();   // los objetos caen con la raiz
            truenos.Clear();
            balas = 0;
            PresupuestoDeEfectos.Olvidar(trazadoras);
            trazadoras = null;
        }

        float Entre(float a, float b) => a + (float)azar.NextDouble() * (b - a);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar()
        {
            for (int i = 0; i < materiales.Length; i++) materiales[i] = null;
        }
    }
}
