using System;
using System.Collections.Generic;
using SP.Efectos;
using SP.Presentation;
using UnityEngine;
using UnityEngine.Rendering;

namespace SP.Vfx
{
    public enum Capa { Brillo, Chispa, Fuego, Humo, Polvo, Esquirla, Gota, Copo, Hoja, Estrella, Cruz, Burbuja }
    public enum Forma { Anillo, Disco, Sector, Linea, Cupula }

    // Un solo objeto por escena con TODO lo que dibuja SP.Vfx: un ParticleSystem por capa (agrupado: un draw por capa),
    // figuras de piso, rayos, luces y textos en pools. Nada se crea por disparo una vez calientes los pools.
    // Usar siempre la fachada Vfx; esto es el motor.
    public sealed class VfxNucleo : MonoBehaviour
    {
        public const int MaxParticulas = 3500, MaxFiguras = 48, MaxRayos = 24, MaxLuces = 4, MaxTextos = 24, MaxSeguidos = 64;
        public const float DistanciaDeLuz = 22f, LuzMaxima = 4f, AlfaMaximoDeBrillo = 0.7f, DistanciaDeVista = 110f;

        struct DatosDeCapa { public bool Aditiva, Estirada; public float Gravedad, Crece, MaxEnPantalla; public Texture2D Textura; public int Maximo; }

        static VfxNucleo actual;
        public static VfxNucleo Actual => actual != null ? actual : (actual = new GameObject("SP_Vfx").AddComponent<VfxNucleo>().Armar());
        public static bool Existe => actual != null;

        public readonly ParticleSystem[] Capas = new ParticleSystem[Enum.GetValues(typeof(Capa)).Length];
        public System.Random Azar = new System.Random(73);
        public VfxSeguidos Seguidos;

        class Figura { public GameObject Go; public MeshFilter Malla; public MeshRenderer Render; public float Edad, Vida, RadioIni, RadioFin, Largo; public Color Color; public Forma Forma; public bool Parpadea; public Transform Sigue; }
        class Rayo { public LineRenderer Linea; public float Edad, Vida, Ancho, Quiebre; public Vector3 A, B; public Color Color; public float Resto; }
        class Luz { public Light L; public float Edad, Vida, Pico; }
        class Texto { public TextMesh T; public float Edad, Vida, Tamano; public Vector3 Desde; }

        PoolDeCampo<Figura> figuras;
        PoolDeCampo<Rayo> rayos;
        PoolDeCampo<Luz> luces;
        PoolDeCampo<Texto> textos;
        MaterialPropertyBlock bloque;
        static Material matFigura, matRayo;
        int concedidas;
        float hastaContar;

        public int FigurasActivas => figuras.Activos;
        public int RayosActivos => rayos.Activos;
        public int LucesActivas => luces.Activos;
        public int TextosActivos => textos.Activos;
        public static int TopeDeParticulas => Mathf.RoundToInt(MaxParticulas * PresupuestoDeEfectos.Factor);
        // Tope declarado de cada capa (R6); ademas todo cuenta contra el presupuesto global de SP.Efectos.
        public static TopeDeEfecto TopeDe(Capa capa) => new TopeDeEfecto(Datos(capa).Maximo, 1, DistanciaDeVista).Escalado(PresupuestoDeEfectos.Factor);
        public int ParticulasVivas
        {
            get { int n = 0; foreach (var ps in Capas) if (ps != null) n += ps.particleCount; return n; }
        }

        static DatosDeCapa Datos(Capa c)
        {
            var d = new DatosDeCapa { Crece = 1f, MaxEnPantalla = 0.25f, Textura = VfxTexturas.Disco, Maximo = 400 };
            switch (c)
            {
                case Capa.Brillo: d.Aditiva = true; d.MaxEnPantalla = 0.14f; d.Crece = 0.6f; d.Maximo = 300; break;
                case Capa.Chispa: d.Aditiva = true; d.Estirada = true; d.Gravedad = 0.8f; d.Maximo = 800; break;
                case Capa.Fuego: d.Textura = VfxTexturas.Nube; d.Gravedad = -0.12f; d.Crece = 1.7f; d.MaxEnPantalla = 0.2f; break;
                case Capa.Humo: d.Textura = VfxTexturas.Nube; d.Gravedad = -0.04f; d.Crece = 2.4f; d.MaxEnPantalla = 0.2f; d.Maximo = 600; break;
                case Capa.Polvo: d.Textura = VfxTexturas.Nube; d.Gravedad = 0.05f; d.Crece = 2.2f; d.MaxEnPantalla = 0.18f; d.Maximo = 600; break;
                case Capa.Esquirla: d.Textura = VfxTexturas.Esquirla; d.Gravedad = 1.2f; d.Maximo = 600; break;
                case Capa.Gota: d.Estirada = true; d.Gravedad = 1f; d.Maximo = 900; break;
                case Capa.Copo: d.Textura = VfxTexturas.Copo; d.Maximo = 900; break;
                case Capa.Hoja: d.Textura = VfxTexturas.Hoja; d.Gravedad = 0.06f; d.Maximo = 300; break;
                case Capa.Estrella: d.Textura = VfxTexturas.Estrella; d.Aditiva = true; d.MaxEnPantalla = 0.08f; d.Maximo = 300; break;
                case Capa.Cruz: d.Textura = VfxTexturas.Cruz; d.MaxEnPantalla = 0.06f; d.Maximo = 200; break;
                case Capa.Burbuja: d.Textura = VfxTexturas.Burbuja; d.Gravedad = -0.1f; d.MaxEnPantalla = 0.08f; d.Maximo = 300; break;
            }
            return d;
        }

        VfxNucleo Armar()
        {
            actual = this;
            bloque = new MaterialPropertyBlock();
            Seguidos = new VfxSeguidos(this);
            for (int i = 0; i < Capas.Length; i++) Capas[i] = CrearCapa((Capa)i);
            figuras = new PoolDeCampo<Figura>(MaxFiguras, CrearFigura, f => f.Go.SetActive(true), f => { f.Go.SetActive(false); f.Sigue = null; });
            rayos = new PoolDeCampo<Rayo>(MaxRayos, CrearRayo, r => r.Linea.enabled = true, r => r.Linea.enabled = false);
            luces = new PoolDeCampo<Luz>(MaxLuces, CrearLuz, l => l.L.enabled = true, l => l.L.enabled = false);
            textos = new PoolDeCampo<Texto>(MaxTextos, CrearTexto, t => t.T.gameObject.SetActive(true), t => t.T.gameObject.SetActive(false));
            return this;
        }

        // Al cargar el nivel: los cuatro pools llenos (figuras, rayos, luces y textos). Sin esto cada uno crecia con el primer efecto que
        // lo usaba, en plena pelea.
        public void Precalentar()
        {
            Llenar(figuras); Llenar(rayos); Llenar(luces); Llenar(textos);
        }

        static void Llenar<T>(PoolDeCampo<T> pool) where T : class
        {
            if (pool.Activos > 0 || pool.Creados >= pool.Tope) return;
            while (pool.Creados < pool.Tope && pool.Pedir() != null) { }
            pool.DevolverTodos();
        }

        ParticleSystem CrearCapa(Capa capa)
        {
            var d = Datos(capa);
            var go = new GameObject("SP_Vfx_" + capa);
            go.transform.SetParent(transform, false);
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main;
            main.playOnAwake = false;
            main.loop = true;
            main.maxParticles = TopeDe(capa).Particulas;
            main.startSpeed = 0f;
            main.gravityModifier = d.Gravedad;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.cullingMode = ParticleSystemCullingMode.AlwaysSimulate;
            var emision = ps.emission;
            emision.enabled = false;
            var forma = ps.shape;
            forma.enabled = false;
            var color = ps.colorOverLifetime;
            color.enabled = true;
            var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.08f), new GradientAlphaKey(1f, 0.5f), new GradientAlphaKey(0f, 1f) });
            color.color = g;
            if (!Mathf.Approximately(d.Crece, 1f))
            {
                var t = ps.sizeOverLifetime;
                t.enabled = true;
                float tope = Mathf.Max(1f, d.Crece);
                t.size = new ParticleSystem.MinMaxCurve(tope, AnimationCurve.Linear(0f, 1f / tope, 1f, d.Crece / tope));
            }
            var render = go.GetComponent<ParticleSystemRenderer>();
            render.sharedMaterial = FabricaDeParticulas.Material(d.Aditiva, d.Textura);
            render.shadowCastingMode = ShadowCastingMode.Off;
            render.receiveShadows = false;
            render.maxParticleSize = d.MaxEnPantalla;   // nada tapa mas que esta fraccion de la pantalla
            if (d.Estirada)
            {
                render.renderMode = ParticleSystemRenderMode.Stretch;
                render.velocityScale = 0.035f;
                render.lengthScale = 1.5f;
            }
            Cebar(ps);
            PresupuestoDeEfectos.Registrar(ps);
            return ps;
        }

        // Un sistema detenido descarta lo emitido en su primer Simulate: se deja corriendo (en juego) o en pausa (capturas).
        static void Cebar(ParticleSystem ps)
        {
            if (Application.isPlaying) ps.Play();
            else ps.Simulate(0f, false, true, false);
        }

        // ---------- emision ----------

        public static bool Valido(float f) => !float.IsNaN(f) && !float.IsInfinity(f);
        public static bool Valido(Vector3 v) => Valido(v.x) && Valido(v.y) && Valido(v.z) && v.sqrMagnitude < 1e12f;

        public float Entre(float a, float b) => a + (float)Azar.NextDouble() * (b - a);
        public Vector3 EnEsfera()
        {
            var v = new Vector3(Entre(-1f, 1f), Entre(-1f, 1f), Entre(-1f, 1f));
            return v.sqrMagnitude > 1f ? v.normalized * Entre(0.3f, 1f) : v;
        }

        public bool EnRango(Vector3 p) => Valido(p) && PresupuestoDeEfectos.EnRango(p, DistanciaDeVista);

        // Devuelve false si el presupuesto esta agotado o algun dato no es un numero.
        public bool Emitir(Capa capa, Vector3 pos, Vector3 vel, float tamano, float vida, Color color)
        {
            if (!Valido(pos) || !Valido(vel) || !(tamano > 0f) || !(vida > 0f) || !Valido(tamano) || !Valido(vida) || !Valido(color.r + color.g + color.b + color.a)) return false;
            if (concedidas >= TopeDeParticulas || PresupuestoDeEfectos.Conceder(1) == 0) return false;
            concedidas++;
            color.r = Mathf.Clamp01(color.r); color.g = Mathf.Clamp01(color.g); color.b = Mathf.Clamp01(color.b); color.a = Mathf.Clamp01(color.a);
            if (capa == Capa.Brillo) color.a = Mathf.Min(color.a, AlfaMaximoDeBrillo);
            var e = new ParticleSystem.EmitParams
            {
                position = pos, velocity = vel, startSize = Mathf.Min(tamano, 6f), startLifetime = Mathf.Min(vida, 12f),
                startColor = color,
                rotation = capa == Capa.Cruz || capa == Capa.Burbuja || capa == Capa.Estrella ? 0f : Entre(0f, 360f),
                angularVelocity = capa == Capa.Esquirla || capa == Capa.Hoja ? Entre(-400f, 400f) : 0f,
            };
            Capas[(int)capa].Emit(e, 1);
            return true;
        }

        // ---------- figuras, rayos, luces, textos ----------

        static Material MatFigura => matFigura != null ? matFigura : (matFigura = FabricaDeParticulas.Material(false, null, (int)RenderQueue.Transparent - 1));
        static Material MatRayo => matRayo != null ? matRayo : (matRayo = FabricaDeParticulas.Material(true, null, (int)RenderQueue.Transparent + 1));

        Figura CrearFigura()
        {
            var go = new GameObject("SP_Vfx_Figura");
            go.transform.SetParent(transform, false);
            var f = new Figura { Go = go, Malla = go.AddComponent<MeshFilter>(), Render = go.AddComponent<MeshRenderer>() };
            f.Render.sharedMaterial = MatFigura;
            f.Render.shadowCastingMode = ShadowCastingMode.Off;
            f.Render.receiveShadows = false;
            return f;
        }

        // Figura plana (o cupula) que crece de radioIni a radioFin y se desvanece. giro: hacia donde mira (sector, linea).
        public void Figurar(Forma forma, Vector3 pos, Vector3 giro, float radioIni, float radioFin, float vida, Color color, float angulo = 60f, float largo = 4f, bool parpadea = false, Transform sigue = null)
        {
            if (!EnRango(pos) || !(vida > 0f) || !Valido(radioIni + radioFin + vida)) return;
            var f = figuras.Pedir();
            if (f == null) return;
            f.Forma = forma;
            f.Malla.sharedMesh = VfxMallas.De(forma, angulo);
            f.Edad = 0f; f.Vida = vida; f.RadioIni = radioIni; f.RadioFin = radioFin; f.Largo = largo;
            f.Color = color; f.Parpadea = parpadea; f.Sigue = sigue;
            var plano = Vector3.ProjectOnPlane(Valido(giro) ? giro : Vector3.forward, Vector3.up);
            f.Go.transform.SetPositionAndRotation(pos + Vector3.up * 0.06f, plano.sqrMagnitude > 1e-4f ? Quaternion.LookRotation(plano) : Quaternion.identity);
            Aplicar(f);
        }

        void Aplicar(Figura f)
        {
            float k = Mathf.Clamp01(f.Edad / f.Vida);
            float r = Mathf.Max(0.01f, Mathf.Lerp(f.RadioIni, f.RadioFin, 1f - (1f - k) * (1f - k)));
            f.Go.transform.localScale = f.Forma == Forma.Linea ? new Vector3(r, 1f, f.Largo) : new Vector3(r, r, r);
            var c = f.Color;
            c.a *= Mathf.Clamp01((1f - k) * 3f) * (f.Parpadea ? 0.65f + 0.35f * Mathf.Sin(f.Edad * 12f) : 1f);
            bloque.SetColor("_BaseColor", c);
            bloque.SetColor("_Color", c);
            f.Render.SetPropertyBlock(bloque);
        }

        Rayo CrearRayo()
        {
            var go = new GameObject("SP_Vfx_Rayo");
            go.transform.SetParent(transform, false);
            var l = go.AddComponent<LineRenderer>();
            l.sharedMaterial = MatRayo;
            l.shadowCastingMode = ShadowCastingMode.Off;
            l.receiveShadows = false;
            l.useWorldSpace = true;
            return new Rayo { Linea = l };
        }

        // Trazo entre dos puntos; quiebre > 0 lo vuelve un rayo electrico que se redibuja.
        public void Trazar(Vector3 a, Vector3 b, Color color, float ancho, float vida, float quiebre = 0f)
        {
            if (!Valido(a) || !Valido(b) || !(vida > 0f) || !(EnRango(a) || EnRango(b))) return;
            var r = rayos.Pedir();
            if (r == null) return;
            r.A = a; r.B = b; r.Color = color; r.Ancho = Mathf.Clamp(ancho, 0.005f, 0.6f); r.Vida = vida; r.Edad = 0f; r.Quiebre = quiebre; r.Resto = 0f;
            Dibujar(r);
            Aplicar(r);
        }

        void Dibujar(Rayo r)
        {
            int n = r.Quiebre > 0f ? 10 : 2;
            r.Linea.positionCount = n;
            for (int i = 0; i < n; i++)
            {
                var p = Vector3.Lerp(r.A, r.B, i / (float)(n - 1));
                if (i > 0 && i < n - 1) p += EnEsfera() * r.Quiebre;
                r.Linea.SetPosition(i, p);
            }
        }

        void Aplicar(Rayo r)
        {
            float k = 1f - Mathf.Clamp01(r.Edad / r.Vida);
            var c = r.Color;
            c.a *= k;
            r.Linea.startWidth = r.Linea.endWidth = r.Ancho * (0.4f + 0.6f * k);
            r.Linea.startColor = r.Linea.endColor = c;
        }

        Luz CrearLuz()
        {
            var go = new GameObject("SP_Vfx_Luz");
            go.transform.SetParent(transform, false);
            var l = go.AddComponent<Light>();
            l.type = LightType.Point;
            l.shadows = LightShadows.None;
            return new Luz { L = l };
        }

        public void Alumbrar(Vector3 pos, Color color, float intensidad, float rango, float vida)
        {
            if (!EnRango(pos) || !(vida > 0f) || !Valido(intensidad + rango)) return;
            // Cada luz puntual casi duplica los triangulos del cuadro (medido en el MOBA): solo de cerca, donde se nota.
            if (!PresupuestoDeEfectos.EnRango(pos, DistanciaDeLuz)) return;
            var l = luces.Pedir();
            if (l == null) return;
            l.Edad = 0f; l.Vida = vida; l.Pico = Mathf.Clamp(intensidad, 0f, LuzMaxima);
            l.L.color = color;
            l.L.range = Mathf.Clamp(rango, 0.5f, 14f);
            l.L.intensity = l.Pico;
            l.L.transform.position = pos + Vector3.up * 0.5f;
        }

        Texto CrearTexto()
        {
            var go = new GameObject("SP_Vfx_Texto");
            go.transform.SetParent(transform, false);
            var t = go.AddComponent<TextMesh>();
            var fuente = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            t.font = fuente;
            go.GetComponent<MeshRenderer>().sharedMaterial = fuente.material;
            t.anchor = TextAnchor.MiddleCenter;
            t.fontSize = 64;
            t.fontStyle = FontStyle.Bold;
            return new Texto { T = t };
        }

        public void Escribir(Vector3 pos, string texto, Color color, float tamano = 1f, float vida = 0.9f)
        {
            if (!EnRango(pos) || string.IsNullOrEmpty(texto)) return;
            var t = textos.Pedir();
            if (t == null) return;
            t.Edad = 0f; t.Vida = vida; t.Tamano = Mathf.Clamp(tamano, 0.3f, 3f);
            t.Desde = pos + new Vector3(Entre(-0.3f, 0.3f), 0f, Entre(-0.3f, 0.3f));
            t.T.text = texto;
            t.T.color = color;
            Aplicar(t);
        }

        void Aplicar(Texto t)
        {
            float k = Mathf.Clamp01(t.Edad / t.Vida);
            var tr = t.T.transform;
            tr.position = t.Desde + Vector3.up * (1.2f * k);
            var cam = CamaraDeVista != null ? CamaraDeVista : SP.Core.CamaraPrincipal.Actual;
            float dist = 10f;
            if (cam != null)
            {
                tr.rotation = cam.transform.rotation;
                dist = Vector3.Distance(cam.transform.position, tr.position);
            }
            t.T.characterSize = 0.05f * t.Tamano * Mathf.Clamp(dist / 14f, 0.5f, 2.5f);
            var c = t.T.color;
            c.a = Mathf.Clamp01((1f - k) * 2.5f);
            t.T.color = c;
        }

        public Camera CamaraDeVista;   // solo capturas: hacia donde miran los textos

        // ---------- reloj ----------

        public void Tick(float dt)
        {
            if (!(dt > 0f)) return;
            hastaContar -= dt;
            if (hastaContar <= 0f) { hastaContar = 0.2f; concedidas = ParticulasVivas; PresupuestoDeEfectos.Contar(); }
            Seguidos.Tick(dt);
            for (var f = figuras.Primero(); f != null;)
            {
                var s = figuras.Siguiente(f);
                f.Edad += dt;
                if (f.Edad >= f.Vida) figuras.Devolver(f);
                else
                {
                    if (f.Sigue != null) f.Go.transform.position = f.Sigue.position + Vector3.up * 0.06f;
                    Aplicar(f);
                }
                f = s;
            }
            for (var r = rayos.Primero(); r != null;)
            {
                var s = rayos.Siguiente(r);
                r.Edad += dt;
                if (r.Edad >= r.Vida) rayos.Devolver(r);
                else
                {
                    r.Resto += dt;
                    if (r.Quiebre > 0f && r.Resto > 0.05f) { r.Resto = 0f; Dibujar(r); }
                    Aplicar(r);
                }
                r = s;
            }
            for (var l = luces.Primero(); l != null;)
            {
                var s = luces.Siguiente(l);
                l.Edad += dt;
                if (l.Edad >= l.Vida) luces.Devolver(l);
                else l.L.intensity = l.Pico * (1f - l.Edad / l.Vida);
                l = s;
            }
            for (var t = textos.Primero(); t != null;)
            {
                var s = textos.Siguiente(t);
                t.Edad += dt;
                if (t.Edad >= t.Vida) textos.Devolver(t);
                else Aplicar(t);
                t = s;
            }
        }

        // Solo capturas y comprobaciones sin modo Play: avanza tambien las particulas a mano.
        public void Simular(float segundos, float paso = 0.02f)
        {
            for (float t = 0f; t < segundos - 1e-4f; t += paso)
            {
                Tick(paso);
                foreach (var ps in Capas) ps.Simulate(paso, false, false, false);
            }
        }

        public void Limpiar()
        {
            Seguidos.Limpiar();
            figuras.DevolverTodos();
            rayos.DevolverTodos();
            luces.DevolverTodos();
            textos.DevolverTodos();
            foreach (var ps in Capas) { ps.Clear(); Cebar(ps); }
            concedidas = 0;
            PresupuestoDeEfectos.Contar();
        }

        void Update() => Tick(Time.deltaTime);

        void OnDestroy()
        {
            foreach (var ps in Capas) PresupuestoDeEfectos.Olvidar(ps);
            PresupuestoDeEfectos.Contar();
            if (actual == this) actual = null;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { actual = null; matFigura = matRayo = null; }
    }
}
