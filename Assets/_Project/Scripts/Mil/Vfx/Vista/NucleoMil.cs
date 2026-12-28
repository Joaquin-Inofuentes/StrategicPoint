using System.Collections.Generic;
using SP.Efectos;
using UnityEngine;
using UnityEngine.Rendering;

namespace SP.Mil.Fx.Vista
{
    // Primitivas nuevas en pools propios: capas de particulas (con gravedad y arrastre), cintas, mallas que crecen y sellos.
    // Comparte el presupuesto global de SP.Efectos.
    public sealed class NucleoMil : MonoBehaviour
    {
        public const int MaxMallas = 64, MaxCintas = 48, MaxSellos = 64, MaxSistemas = 96;

        sealed class Cinta_ { public LineRenderer L; public Vector3[] P; public int N; public float Edad, Vida, Ancho, Revelado; public Color C; }
        sealed class Malla_ { public GameObject Go; public MeshFilter F; public MeshRenderer R; public float Edad, Vida, Subida; public Vector3 Desde, Ini, Fin; public Color C; }
        sealed class Sello_ { public GameObject Go; public MeshRenderer R; public float Edad, Vida; public Color C; }

        static NucleoMil actual;
        public static NucleoMil Actual => actual != null ? actual : (actual = new GameObject("SP_VfxMil").AddComponent<NucleoMil>().Armar());
        public static bool Existe => actual != null;

        readonly Dictionary<(string, int, int), ParticleSystem> sistemas = new Dictionary<(string, int, int), ParticleSystem>();
        public IEnumerable<ParticleSystem> Sistemas => sistemas.Values;
        readonly Dictionary<ParticleSystem, float> frenos = new Dictionary<ParticleSystem, float>();
        static ParticleSystem.Particle[] bufer = new ParticleSystem.Particle[600];
        static readonly Dictionary<string, Texture2D> texturas = new Dictionary<string, Texture2D>();
        static readonly Dictionary<string, Mesh> mallas = new Dictionary<string, Mesh>();
        static Mesh quad;
        PoolDeCampo<Cinta_> cintas;
        PoolDeCampo<Malla_> formas;
        PoolDeCampo<Sello_> sellos;
        MaterialPropertyBlock bloque;

        public int CintasActivas => cintas.Activos;
        public int MallasActivas => formas.Activos;
        public int SellosActivos => sellos.Activos;
        public int ParticulasVivas { get { int n = 0; foreach (var s in sistemas.Values) if (s != null) n += s.particleCount; return n; } }

        NucleoMil Armar()
        {
            actual = this;
            bloque = new MaterialPropertyBlock();
            cintas = new PoolDeCampo<Cinta_>(MaxCintas, CrearCinta, c => c.L.enabled = true, c => c.L.enabled = false);
            formas = new PoolDeCampo<Malla_>(MaxMallas, CrearForma, m => m.Go.SetActive(true), m => m.Go.SetActive(false));
            sellos = new PoolDeCampo<Sello_>(MaxSellos, CrearSello, s => s.Go.SetActive(true), s => s.Go.SetActive(false));
            return this;
        }

        public static Texture2D Textura(string nombre)
        {
            if (texturas.TryGetValue(nombre, out var t) && t != null) return t;
            const int n = 64;
            t = new Texture2D(n, n, TextureFormat.RGBA32, false) { name = "SP_Mil_" + nombre, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
            var px = new Color32[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                    px[y * n + x] = new Color32(255, 255, 255, (byte)(FormulasDeTextura.Alfa(nombre, (x + 0.5f) / n * 2f - 1f, (y + 0.5f) / n * 2f - 1f) * 255f));
            t.SetPixels32(px);
            t.Apply();
            return texturas[nombre] = t;
        }

        static Mesh MallaDe(string nombre)
        {
            if (mallas.TryGetValue(nombre, out var m) && m != null) return m;
            var d = FormulasDeMalla.De(nombre);
            var v = new List<Vector3>(d.V);
            var c = new List<Color>(v.Count);
            foreach (var a in d.A) c.Add(new Color(1f, 1f, 1f, a));
            var t = new List<int>(d.T);
            int n = v.Count, nt = t.Count;
            for (int i = 0; i < n; i++) { v.Add(v[i]); c.Add(c[i]); }           // doble cara
            for (int i = 0; i < nt; i += 3) { t.Add(t[i] + n); t.Add(t[i + 2] + n); t.Add(t[i + 1] + n); }
            m = new Mesh { name = "SP_Mil_" + nombre, hideFlags = HideFlags.HideAndDontSave };
            m.SetVertices(v);
            m.SetColors(c);
            m.SetUVs(0, new Vector2[v.Count]);
            m.SetTriangles(t, 0);
            m.RecalculateBounds();
            return mallas[nombre] = m;
        }

        // ---------- particulas ----------

        // Crea de antemano el sistema base de cada capa (con su textura), las mallas, los materiales de sello y los
        // pools, para que nada de eso se cree en el primer efecto en plena partida.
        public void Precalentar()
        {
            foreach (var capa in CapasFx.Nombres) Sistema(capa, 0, 0);
            foreach (var forma in FormulasDeMalla.Nombres) MallaDe(forma);
            foreach (var textura in FormulasDeTextura.Nombres) FabricaDeParticulas.Material(false, Textura(textura), (int)RenderQueue.Transparent - 50);
            Llenar(cintas);
            Llenar(formas);
            Llenar(sellos);
        }

        static void Llenar<T>(PoolDeCampo<T> pool) where T : class
        {
            if (pool.Activos > 0) return;
            while (pool.Creados < pool.Tope && pool.Pedir() != null) { }
            pool.DevolverTodos();
        }

        ParticleSystem Sistema(string nombre, int g, int k)
        {
            var clave = (nombre, g, k);
            if (sistemas.TryGetValue(clave, out var ps) && ps != null) return ps;
            if (sistemas.Count >= MaxSistemas && (g != 0 || k != 0)) return Sistema(nombre, 0, 0);
            var capa = CapasFx.De(nombre);
            var r = new RecetaDeParticulas
            {
                Nombre = "Mil_" + nombre + "_" + g + "_" + k, Maximo = 600, Bucle = true, Gravedad = capa.Gravedad + g * 0.25f, EnMundo = true,
                Aditivo = capa.Aditiva, Estirada = capa.Estirada, CrecimientoFinal = capa.Crece,
                Textura = capa.Textura.Length > 0 ? Textura(capa.Textura) : TexturaBase(nombre),
            };
            ps = FabricaDeParticulas.Crear(transform, r);
            var emision = ps.emission;
            emision.enabled = false;
            var main = ps.main;
            main.cullingMode = ParticleSystemCullingMode.AlwaysSimulate;
            var color = ps.colorOverLifetime;
            var grad = new Gradient();
            grad.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.08f), new GradientAlphaKey(1f, 0.5f), new GradientAlphaKey(0f, 1f) });
            color.color = grad;
            if (k > 0) frenos[ps] = k * 0.25f * 6f;
            ps.GetComponent<ParticleSystemRenderer>().maxParticleSize = capa.MaxEnPantalla;
            if (Application.isPlaying) ps.Play(); else ps.Simulate(0f, false, true, false);
            return sistemas[clave] = ps;
        }

        // Las capas base con gravedad o arrastre propios reusan la textura de su material en VfxNucleo.
        static Texture2D TexturaBase(string nombre)
        {
            if (!System.Enum.TryParse(nombre, out SP.Vfx.Capa c)) return Textura("disco");
            return SP.Vfx.VfxNucleo.Actual.Capas[(int)c].GetComponent<ParticleSystemRenderer>().sharedMaterial.mainTexture as Texture2D;
        }

        public void Emitir(string capa, Vector3 pos, Vector3 vel, float tamano, float vida, Color color, float gravedad, float arrastre)
        {
            if (!SP.Vfx.VfxNucleo.Valido(pos) || !SP.Vfx.VfxNucleo.Valido(vel) || !(tamano > 0f) || !(vida > 0f)) return;
            if (PresupuestoDeEfectos.Conceder(1) == 0) return;
            int g = Mathf.Clamp(Mathf.RoundToInt(gravedad * 4f), -8, 8), k = Mathf.Clamp(Mathf.RoundToInt(arrastre * 4f), 0, 4);
            var e = new ParticleSystem.EmitParams
            {
                position = pos, velocity = vel, startSize = Mathf.Min(tamano, 6f), startLifetime = Mathf.Min(vida, 12f), startColor = color,
                rotation = capa == "Cuadro" || capa == "Triangulo" || capa == "Pluma" || capa == "Barro" ? (pos.x * 977f + pos.z * 431f) % 360f : 0f,
            };
            Sistema(capa, g, k).Emit(e, 1);
        }

        // ---------- cintas, mallas y sellos ----------

        Cinta_ CrearCinta()
        {
            var go = new GameObject("SP_Mil_Cinta");
            go.transform.SetParent(transform, false);
            var l = go.AddComponent<LineRenderer>();
            l.sharedMaterial = FabricaDeParticulas.Material(true, null, (int)RenderQueue.Transparent + 1);
            l.shadowCastingMode = ShadowCastingMode.Off;
            l.receiveShadows = false;
            l.useWorldSpace = true;
            return new Cinta_ { L = l, P = new Vector3[24] };   // 24: el largo de las cintas de las familias
        }

        Malla_ CrearForma()
        {
            var go = new GameObject("SP_Mil_Malla");
            go.transform.SetParent(transform, false);
            var m = new Malla_ { Go = go, F = go.AddComponent<MeshFilter>(), R = go.AddComponent<MeshRenderer>() };
            m.R.sharedMaterial = FabricaDeParticulas.Material(false, null, (int)RenderQueue.Transparent - 1);
            m.R.shadowCastingMode = ShadowCastingMode.Off;
            m.R.receiveShadows = false;
            return m;
        }

        Sello_ CrearSello()
        {
            if (quad == null)
            {
                quad = new Mesh { name = "SP_Mil_Quad", hideFlags = HideFlags.HideAndDontSave };
                quad.SetVertices(new[] { new Vector3(-0.5f, 0f, -0.5f), new Vector3(-0.5f, 0f, 0.5f), new Vector3(0.5f, 0f, 0.5f), new Vector3(0.5f, 0f, -0.5f) });
                quad.SetColors(new[] { Color.white, Color.white, Color.white, Color.white });
                quad.SetUVs(0, new[] { new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(1f, 0f) });
                quad.SetTriangles(new[] { 0, 1, 2, 0, 2, 3 }, 0);
                quad.RecalculateBounds();
            }
            var go = new GameObject("SP_Mil_Sello");
            go.transform.SetParent(transform, false);
            go.AddComponent<MeshFilter>().sharedMesh = quad;
            var s = new Sello_ { Go = go, R = go.AddComponent<MeshRenderer>() };
            s.R.shadowCastingMode = ShadowCastingMode.Off;
            s.R.receiveShadows = false;
            return s;
        }

        public void Cinta(Vector3[] puntos, Color color, float ancho, float vida, float revelado)
        {
            var c = cintas.Pedir();
            if (c == null) return;
            if (c.P == null || c.P.Length < puntos.Length) c.P = new Vector3[puntos.Length];
            System.Array.Copy(puntos, c.P, puntos.Length); c.N = puntos.Length; c.C = color; c.Ancho = Mathf.Clamp(ancho, 0.005f, 0.8f); c.Vida = Mathf.Max(0.02f, vida); c.Revelado = revelado; c.Edad = 0f;
            Aplicar(c);
        }

        void Aplicar(Cinta_ c)
        {
            float k = Mathf.Clamp01(c.Edad / c.Vida), visto = c.Revelado <= 0f ? 1f : Mathf.Clamp01(c.Edad / c.Revelado);
            int n = Mathf.Clamp(Mathf.CeilToInt(visto * (c.N - 1)) + 1, 2, c.N);
            c.L.positionCount = n;
            for (int i = 0; i < n; i++) c.L.SetPosition(i, c.P[i]);
            var col = c.C;
            col.a *= Mathf.Clamp01((1f - k) * 2f);
            c.L.endWidth = c.Ancho;
            c.L.startWidth = c.Ancho * 0.25f;
            c.L.startColor = c.L.endColor = col;
        }

        public void Malla(string forma, Vector3 pos, float giro, float inclinacion, Vector3 escalaIni, Vector3 escalaFin, float vida, Color color, float subida)
        {
            if (!SP.Vfx.VfxNucleo.Valido(pos) || !(vida > 0f)) return;
            var m = formas.Pedir();
            if (m == null) return;
            m.F.sharedMesh = MallaDe(forma);
            m.Desde = pos; m.Ini = escalaIni; m.Fin = escalaFin; m.Vida = vida; m.Edad = 0f; m.Subida = subida;
            color.a = Mathf.Min(color.a, 0.5f);    // ninguna malla tapa del todo
            m.C = color;
            m.Go.transform.rotation = Quaternion.Euler(0f, giro, 0f) * Quaternion.Euler(inclinacion, 0f, 0f);
            Aplicar(m);
        }

        void Aplicar(Malla_ m)
        {
            float k = Mathf.Clamp01(m.Edad / m.Vida);
            var e = Vector3.Lerp(m.Ini, m.Fin, 1f - (1f - k) * (1f - k));
            m.Go.transform.localScale = Vector3.Max(e, Vector3.one * 0.005f);
            m.Go.transform.position = m.Desde + Vector3.up * (m.Subida * m.Edad);
            Pintar(m.R, m.C, Mathf.Clamp01((1f - k) * 2.5f));
        }

        void Pintar(Renderer r, Color c, float alfa)
        {
            c.a *= alfa;
            bloque.SetColor("_BaseColor", c);
            bloque.SetColor("_Color", c);
            r.SetPropertyBlock(bloque);
        }

        public void Sello(string textura, Vector3 pos, Vector3 normal, float tamano, float giro, float vida, Color color)
        {
            if (!SP.Vfx.VfxNucleo.Valido(pos) || !(vida > 0f) || !(tamano > 0f)) return;
            var s = sellos.Pedir();
            if (s == null) return;
            s.R.sharedMaterial = FabricaDeParticulas.Material(false, Textura(textura), (int)RenderQueue.Transparent - 50);
            var arriba = normal.sqrMagnitude > 1e-4f ? normal.normalized : Vector3.up;
            s.Go.transform.SetPositionAndRotation(pos + arriba * 0.02f, Quaternion.FromToRotation(Vector3.up, arriba) * Quaternion.Euler(0f, giro, 0f));
            s.Go.transform.localScale = new Vector3(tamano, 1f, tamano);
            s.C = color; s.Vida = vida; s.Edad = 0f;
            Pintar(s.R, s.C, 1f);
        }

        // ---------- reloj ----------

        public void Tick(float dt)
        {
            if (!(dt > 0f)) return;
            // Freno lineal (v *= e^-kt), el mismo que usa LienzoCpu. El modulo de arrastre de Unity es cuadratico.
            foreach (var par in frenos)
            {
                if (par.Key == null || par.Key.particleCount == 0) continue;
                int n = par.Key.GetParticles(bufer);
                float queda = Mathf.Exp(-par.Value * dt);
                for (int i = 0; i < n; i++) bufer[i].velocity *= queda;
                par.Key.SetParticles(bufer, n);
            }
            for (var c = cintas.Primero(); c != null;)
            {
                var s = cintas.Siguiente(c);
                c.Edad += dt;
                if (c.Edad >= c.Vida) cintas.Devolver(c); else Aplicar(c);
                c = s;
            }
            for (var m = formas.Primero(); m != null;)
            {
                var s = formas.Siguiente(m);
                m.Edad += dt;
                if (m.Edad >= m.Vida) formas.Devolver(m); else Aplicar(m);
                m = s;
            }
            for (var e = sellos.Primero(); e != null;)
            {
                var s = sellos.Siguiente(e);
                e.Edad += dt;
                if (e.Edad >= e.Vida) sellos.Devolver(e); else Pintar(e.R, e.C, Mathf.Clamp01((1f - e.Edad / e.Vida) * 3f));
                e = s;
            }
        }

        void Update() { if (Application.isPlaying) Tick(Time.deltaTime); }

        // Solo capturas y comprobaciones sin modo Play.
        public void Simular(float segundos, float paso = 0.02f)
        {
            for (float t = 0f; t < segundos - 1e-4f; t += paso)
            {
                Tick(paso);
                foreach (var ps in sistemas.Values) ps.Simulate(paso, false, false, false);
            }
        }

        public void Limpiar()
        {
            foreach (var ps in sistemas.Values)
            {
                ps.Clear();
                if (!Application.isPlaying) ps.Simulate(0f, false, true, false);
            }
            cintas.DevolverTodos();
            formas.DevolverTodos();
            sellos.DevolverTodos();
        }

        void OnDestroy()
        {
            foreach (var ps in sistemas.Values) if (ps != null) PresupuestoDeEfectos.Olvidar(ps);
            if (actual == this) actual = null;
        }
    }
}
