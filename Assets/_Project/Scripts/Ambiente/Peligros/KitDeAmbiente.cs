using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using SP.Presentation;
using SP.Enemigos;

namespace SP.Ambiente
{
    // Materiales, particulas, sonidos sintetizados (originales) y sacudida de camara de las mecanicas de ambiente.
    public static class KitDeAmbiente
    {
        static Texture2D punto;
        static readonly Dictionary<string, Material> materiales = new Dictionary<string, Material>();
        static readonly Dictionary<string, AudioClip> sonidos = new Dictionary<string, AudioClip>();

        public static Material Solido(string clave, Color color, float suavidad = 0.25f, float metalico = 0f, Color? emision = null)
            => KitDeEnemigo.Material("amb_" + clave, color, suavidad, metalico, emision);

        public static Texture2D Punto
        {
            get
            {
                if (punto != null) return punto;
                const int n = 64;
                punto = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = "amb_punto" };
                for (int y = 0; y < n; y++)
                    for (int x = 0; x < n; x++)
                    {
                        float d = new Vector2(x - n * 0.5f + 0.5f, y - n * 0.5f + 0.5f).magnitude / (n * 0.5f);
                        float a = Mathf.Clamp01(1f - d); a *= a * (3f - 2f * a);
                        punto.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                    }
                punto.Apply();
                return punto;
            }
        }

        public static Material Particula(Color c)
        {
            string k = "p" + ColorUtility.ToHtmlStringRGBA(c);
            if (materiales.TryGetValue(k, out var m) && m != null) return m;
            m = ParticleMaterialFactory.CreateTransparent(c, Punto);
            materiales[k] = m;
            return m;
        }

        public static Material Sombreado(string nombre, Color color)
        {
            var m = new Material(SP.Core.RecursosCache.Cargar<Shader>("Ambiente/" + nombre)) { name = "amb_" + nombre };
            m.SetColor("_Color", color);
            return m;
        }

        // Sistema de particulas en bucle con desvanecido; el que llama ajusta forma y velocidad.
        public static ParticleSystem Particulas(Transform padre, string nombre, Color color, int tope, float porSegundo, float vida, float tamano, float velocidad = 0f)
        {
            var go = new GameObject(nombre);
            go.transform.SetParent(padre, false);
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main;
            main.loop = true; main.playOnAwake = true; main.maxParticles = tope; main.startLifetime = vida;
            main.startSize = new ParticleSystem.MinMaxCurve(tamano * 0.6f, tamano * 1.4f); main.startSpeed = velocidad;
            main.startColor = color; main.simulationSpace = ParticleSystemSimulationSpace.World;
            var e = ps.emission; e.rateOverTime = porSegundo;
            var col = ps.colorOverLifetime; col.enabled = true;
            var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.15f), new GradientAlphaKey(0.8f, 0.7f), new GradientAlphaKey(0f, 1f) });
            col.color = g;
            var r = go.GetComponent<ParticleSystemRenderer>();
            r.sharedMaterial = Particula(Color.white);
            r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false;
            ps.Play();
            return ps;
        }

        // Estallido de una vez (impactos, explosiones): sale de un grupo fijo que se reutiliza (tope de 24 a la vez).
        public const int TopeDeEstallidos = 24;
        static readonly ParticleSystem[] estallidos = new ParticleSystem[TopeDeEstallidos];
        static int proximoEstallido;

        // El grupo entero se arma con el nivel y no en la primera explosion de cada uno.
        public static void PrepararEstallidos()
        {
            if (!Application.isPlaying) return;
            for (int i = 0; i < TopeDeEstallidos; i++)
                if (estallidos[i] == null) estallidos[i] = Particulas(null, "Estallido", Color.white, 128, 0f, 1f, 1f);
        }

        public static void Estallido(Vector3 donde, Color color, int cuantas, float velocidad, float tamano, float vida)
        {
            if (!Application.isPlaying) return;
            int i = proximoEstallido; proximoEstallido = (i + 1) % TopeDeEstallidos;
            var ps = estallidos[i];
            if (ps == null) ps = estallidos[i] = Particulas(null, "Estallido", color, 128, 0f, vida, tamano, velocidad);
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            ps.transform.position = donde;
            var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Sphere; sh.radius = tamano * 0.3f;
            var main = ps.main;
            main.startColor = color; main.startLifetime = vida; main.startSize = new ParticleSystem.MinMaxCurve(tamano * 0.6f, tamano * 1.4f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(velocidad * 0.3f, velocidad);
            ps.Play();
            ps.Emit(cuantas);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { materiales.Clear(); sonidos.Clear(); System.Array.Clear(estallidos, 0, TopeDeEstallidos); proximoEstallido = 0; System.Array.Clear(fuentes, 0, TopeDeSonidos); proximaFuente = 0; }

        public static GameObject Caja(Transform padre, string nombre, Vector3 pos, Vector3 tam, Material m, bool solida, Vector3? giro = null)
        {
            var r = KitDeEnemigo.Pieza(padre, nombre, MallaProcedural.Caja(tam, Mathf.Min(0.08f, Mathf.Min(tam.x, Mathf.Min(tam.y, tam.z)) * 0.15f)), m, pos, giro);
            if (solida) r.gameObject.AddComponent<BoxCollider>().size = tam;
            return r.gameObject;
        }

        // Une las mallas hijas (sin colliders propios) en una por material: menos dibujos.
        public static void Combinar(Transform raiz)
        {
            var porMaterial = new Dictionary<Material, List<CombineInstance>>();
            var borrar = new List<GameObject>();
            foreach (var mf in raiz.GetComponentsInChildren<MeshFilter>())
            {
                if (mf.GetComponent<Collider>() != null || mf.transform == raiz) continue;
                var m = mf.GetComponent<MeshRenderer>().sharedMaterial;
                if (!porMaterial.TryGetValue(m, out var l)) porMaterial[m] = l = new List<CombineInstance>();
                l.Add(new CombineInstance { mesh = mf.sharedMesh, transform = raiz.worldToLocalMatrix * mf.transform.localToWorldMatrix });
                borrar.Add(mf.gameObject);
            }
            foreach (var par in porMaterial)
            {
                var malla = new Mesh { indexFormat = IndexFormat.UInt32 };
                malla.CombineMeshes(par.Value.ToArray(), true, true);
                KitDeEnemigo.Pieza(raiz, "Unida", malla, par.Key, Vector3.zero);
            }
            foreach (var g in borrar) Borrar(g);
        }

        public static void Borrar(UnityEngine.Object o)
        {
            if (o == null) return;
            if (Application.isPlaying) UnityEngine.Object.Destroy(o); else UnityEngine.Object.DestroyImmediate(o);
        }

        // ------------------------------------------------------------ sonido
        public static float Volumen => AudioDirector.GainFor(SfxChannel.Sfx);

        public static AudioSource Fuente(Transform t, string id, bool bucle, float alcance, float volumen = 1f)
        {
            var a = t.gameObject.AddComponent<AudioSource>();
            a.clip = Sonido(id); a.loop = bucle; a.playOnAwake = false; a.spatialBlend = 1f;
            a.rolloffMode = AudioRolloffMode.Linear; a.minDistance = alcance * 0.15f; a.maxDistance = alcance;
            a.volume = volumen * Volumen;
            if (bucle && Application.isPlaying) a.Play();
            return a;
        }

        // Sonidos puntuales: salen de un grupo fijo de fuentes que se reutiliza (tope de 12 a la vez).
        // No PlayClipAtPoint: su caida logaritmica desde 1 m deja un aviso a 25 m en un 4 % de volumen.
        public const int TopeDeSonidos = 12;
        static readonly AudioSource[] fuentes = new AudioSource[TopeDeSonidos];
        static int proximaFuente;

        // El grupo de fuentes entero se arma con el nivel, no al primer sonido de cada una.
        public static void PrepararFuentes()
        {
            if (!Application.isPlaying) return;
            for (int i = 0; i < TopeDeSonidos; i++)
                if (fuentes[i] == null) fuentes[i] = Fuente(new GameObject("son_ambiente").transform, "disparo", false, 140f);
        }

        public static void SonarEn(string id, Vector3 donde, float volumen = 1f)
        {
            if (!Application.isPlaying) return;
            int i = proximaFuente; proximaFuente = (i + 1) % TopeDeSonidos;
            var a = fuentes[i];
            if (a == null) a = fuentes[i] = Fuente(new GameObject("son_ambiente").transform, id, false, 140f);
            a.Stop();
            a.transform.position = donde; a.clip = Sonido(id); a.volume = volumen * Volumen;
            a.Play();
        }

        public static AudioClip Sonido(string id)
        {
            if (sonidos.TryGetValue(id, out var c) && c != null) return c;
            return Sintetizar(id);
        }

        // Aparte: las variables capturadas por las ondas pedian memoria en cada llamada, aun con el clip ya hecho.
        static AudioClip Sintetizar(string id)
        {
            const int hz = 22050;
            var azar = new System.Random(id.Length * 7919 + id[0]);
            float R() => (float)azar.NextDouble() * 2f - 1f;
            float S(float f, float t) => Mathf.Sin(2f * Mathf.PI * f * t);
            float grave = 0f;
            float Grave(float k) { grave += (R() - grave) * k; return grave; }
            Func<float, float> fn; float seg;
            switch (id)
            {
                case "bocina": seg = 2.4f; fn = t => (S(233f, t) + S(277f, t) + S(349f, t)) * 0.22f * Mathf.Clamp01(t * 8f) * Mathf.Clamp01((2.4f - t) * 3f) * (t > 1.1f && t < 1.35f ? 0f : 1f); break;
                case "campana": seg = 1f; fn = t => (S(880f, t % 0.5f) + 0.5f * S(1320f, t % 0.5f)) * 0.3f * Mathf.Exp(-6f * (t % 0.5f)); break;
                case "tren": seg = 2f; fn = t => Grave(0.12f) * 1.6f * (0.6f + 0.4f * Mathf.Abs(S(4f, t))) + 0.2f * S(55f, t); break;
                case "viento": seg = 4f; fn = t => Grave(0.05f) * (1.6f + 0.8f * S(0.5f, t)); break;
                case "tornado": seg = 4f; fn = t => Grave(0.025f) * 3f + 0.12f * S(48f + 6f * S(0.75f, t), t); break;
                case "rotor": seg = 1f; fn = t => Grave(0.18f) * 2f * Mathf.Pow(Mathf.Abs(S(6f, t)), 3f) + 0.15f * S(70f, t); break;
                case "disparo": seg = 0.16f; fn = t => (R() * 0.7f + S(120f, t) * 0.4f) * Mathf.Exp(-22f * t); break;
                case "trueno": seg = 2.5f; fn = t => Grave(0.06f) * 3.5f * Mathf.Exp(-1.6f * t) * Mathf.Clamp01(t * 20f); break;
                case "explosion": seg = 1.4f; fn = t => (Grave(0.2f) * 2f + 0.5f * S(50f - 20f * t, t)) * Mathf.Exp(-3f * t); break;
                case "alerta": seg = 0.7f; fn = t => S(t % 0.14f < 0.07f ? 1250f : 950f, t) * 0.3f; break;
                default: seg = 0.1f; fn = t => R() * 0.4f * (1f - t * 10f); break;
            }
            var datos = new float[(int)(seg * hz)];
            float pico = 0.85f;   // nunca mas de -1,4 dBFS: se escala, no se recorta (rotor y tornado saturaban)
            for (int i = 0; i < datos.Length; i++) { datos[i] = fn(i / (float)hz); pico = Mathf.Max(pico, Mathf.Abs(datos[i])); }
            for (int i = 0; i < datos.Length; i++) datos[i] *= 0.85f / pico;
            var c = AudioClip.Create("amb_" + id, datos.Length, 1, hz, false);
            c.SetData(datos, 0);
            sonidos[id] = c;
            return c;
        }
    }

    // Sacudida pedida por trenes, truenos y explosiones; la camara la lee y la aplica.
    public static class Sacudida
    {
        static float fuerza;
        public static Vector3 Oyente;

        public static void Sumar(Vector3 donde, float cuanta, float radio)
        {
            float d = Vector3.Distance(donde, Oyente);
            if (d < radio) fuerza = Mathf.Min(1f, Mathf.Max(fuerza, cuanta * (1f - d / radio)));
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { fuerza = 0f; Oyente = Vector3.zero; }

        public static float Tomar(float dt) { float f = fuerza; fuerza = Mathf.MoveTowards(fuerza, 0f, dt * 1.6f); return f; }
    }
}
