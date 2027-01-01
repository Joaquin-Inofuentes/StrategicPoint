using System.Collections.Generic;
using UnityEngine;

namespace SP.Presentation
{
    // Ronda 12: "quiero fisicas... que las cosas se destruyan de a piezas reales, que se fragmente". Antes un obstaculo que
    // colapsaba soltaba cubitos de 0,2 m sin colision que volaban por una formula propia y desaparecian. Ahora el bloque se
    // PARTE de verdad: se corta su volumen en trozos irregulares (corte recursivo por el eje mas largo), cada trozo es un
    // cuerpo rigido con su colision, masa proporcional a su volumen y velocidad que sale del punto del impacto. Los trozos
    // caen, rebotan contra el suelo y contra los otros, se apilan y se van hundiendo al final de su vida.
    // Los trozos usan el material del propio obstaculo (el del arte si lo tiene) y un mesh de caras rotas (cubo con los
    // vertices corridos), asi no se leen como cajas perfectas. Cupo fijo: el mas viejo se recicla.
    public class Fragmento : MonoBehaviour
    {
        public float Edad, Vida, Escala0;
        public Rigidbody Cuerpo;
        public Vector3 Tam;
        public bool EnUso;
        public bool Asentado;

        // Bug #155: el trozo cae, rebota y se apila con colision; cuando se queda quieto pasa a ser puro decorado (sin colision) para que los
        // soldados (y el tanque) caminen por encima del escombro en vez de trabarse en cada piedra.
        static readonly int S_Asentar = SP.Core.PerfSec.Id("Frag.Asentar(#)"), S_Liberar = SP.Core.PerfSec.Id("Frag.Liberar(#)");
        void Asentar()
        {
            long ta = SP.Core.PerfSec.T();
            try { AsentarInterno(); } finally { SP.Core.PerfSec.F(S_Asentar, ta); }
        }
        void AsentarInterno()
        {
            Asentado = true;
            if (Cuerpo != null) { Cuerpo.linearVelocity = Vector3.zero; Cuerpo.angularVelocity = Vector3.zero; Cuerpo.isKinematic = true; }
            var c = GetComponent<Collider>();
            if (c != null) c.enabled = false;
        }

        static readonly int S_FragUpd = SP.Core.PerfSec.Id("Frag.Update(todos)");
        void Update()
        {
            if (!EnUso) return;
            long tu = SP.Core.PerfSec.T();
            try { UpdateInterno(); } finally { SP.Core.PerfSec.F(S_FragUpd, tu); }
        }
        void UpdateInterno()
        {
            Edad += Time.deltaTime;
            if (!Asentado && Edad > Fragmentador.SegundosParaAsentar && Cuerpo != null && (Cuerpo.linearVelocity.sqrMagnitude < 1.5f || Edad > Fragmentador.SegundosMaximosActivo)) Asentar();
            if (transform.position.y < -30f) { Liberar(); return; }
            float resto = Vida - Edad;
            if (resto <= Fragmentador.SegundosDeHundido)
            {
                float k = Mathf.Clamp01(resto / Fragmentador.SegundosDeHundido);
                transform.localScale = Tam * k;
                if (resto <= 0f) Liberar();
            }
        }

        // Solo para el banco determinista (PerfExplosiones.Banco): Update de un frame con un dt dado, sin depender del bucle del Editor.
        public void EmularFrame(float dt)
        {
            if (!EnUso) return;
            Edad += dt;
            if (!Asentado && Edad > Fragmentador.SegundosParaAsentar && Cuerpo != null && (Cuerpo.linearVelocity.sqrMagnitude < 1.5f || Edad > Fragmentador.SegundosMaximosActivo)) Asentar();
            float resto = Vida - Edad;
            if (resto <= 0f) Liberar();
        }

        public void Liberar()
        {
            long tl = SP.Core.PerfSec.T();
            try { LiberarInterno(); } finally { SP.Core.PerfSec.F(S_Liberar, tl); }
        }
        void LiberarInterno()
        {
            EnUso = false;
            Asentado = false;
            // Un trozo ya asentado es kinematico (Asentar): Unity avisa por cada velocidad que se le asigna y el aviso salia en cada
            // trozo liberado. Su velocidad ya es cero; al volver a lanzarlo se le saca lo kinematico antes de darle la suya.
            if (Cuerpo != null && !Cuerpo.isKinematic) { Cuerpo.linearVelocity = Vector3.zero; Cuerpo.angularVelocity = Vector3.zero; }
            gameObject.SetActive(false);
        }
    }

    public static class Fragmentador
    {
        // #60/#62/#63 -- POLITICA UNICA DE ESCOMBROS ("los trozos los mas pequenos posibles, siempre, en todos los casos"): ningun trozo de rotura supera
        // MaxLadoDePieza por su lado mas largo (muros, arboles, matorrales, edificios, vehiculos y props pasan todos por Romper). Si para llegar a ese
        // tamano harian falta mas de MaxPiezasPorRotura, se lanza una muestra al azar de ese tamano (el resto del volumen se vuelve polvo): el
        // presupuesto de cuerpos rigidos queda acotado (Cupo; el mas viejo se recicla) y nunca aparece un bloque enorme.
        public const float MaxLadoDePieza = 0.4f;
        public const int MaxPiezasPorRotura = 64;
        public static int Cupo = 256;   // modificable solo por el banco de pruebas (PerfExplosiones): 320 era el valor anterior
        // 2026-12-15 (bug #80 "se traba mucho con muchas explosiones"): tope GLOBAL de piezas que se ponen en juego por frame. Una rotura grande
        // activaba hasta 64 colliders + cuerpos rigidos de golpe (el broadphase de PhysX tardaba ~90 ms) y varias roturas en el mismo frame sumaban
        // cientos. Lo que no entra en el frame se lanza en los siguientes (2-4 frames = ~50 ms): no se nota, y el frame no se traba.
        public static int MaxPiezasPorFrame = 256;   // = Cupo: nunca se arman mas piezas por frame de las que el pool puede sostener (medido: 64 por frame dejaba un pico de fisica de ~100 ms en el primer paso)
        public static int IteracionesDeSolver = 3;          // antes: 6 (valor por defecto de Unity)
        public static float UmbralDeSueno = 0.25f;           // antes: 0,005 (valor por defecto)
        public static bool TrozosConSombra = false;          // antes: true
        public const float SegundosDeHundido = 0.6f;
        // Pedido "picos con muchos cohetes": cada trozo cuesta fisica solo mientras esta vivo y activo. Se asienta (pasa a decorado sin colision) antes:
        // a los 0,9 s si ya va lento, y a los 2,2 s pase lo que pase (antes 1,2 s / 3 s).
        public const float SegundosParaAsentar = 0.9f, SegundosMaximosActivo = 2.2f;
        public const int LayerSinRayos = 2;   // "Ignore Raycast": los rayos por defecto (apuntar, camara, vision) no los ven

        static readonly List<Fragmento> pool = new List<Fragmento>();
        static readonly Queue<Lote> pendientes = new Queue<Lote>();
        static readonly Dictionary<Mesh, Vector2[]> uvPorMalla = new Dictionary<Mesh, Vector2[]>();
        static int cursor, frameDelPresupuesto = -1, lanzadasEnElFrame;
        public static int PendientesDeLanzar { get { int n = 0; foreach (var l in pendientes) n += l.Cajas.Count - l.Siguiente; return n; } }
        public static int MaxLanzadasEnUnFrame { get; private set; }
        public static int PiezasDescartadasPorCupo { get; private set; }
        static Transform root;
        static Mesh[] mallas;
        public static int Lanzados { get; private set; }
        public static int Activos { get { int n = 0; for (int i = 0; i < pool.Count; i++) if (pool[i] != null && pool[i].EnUso) n++; return n; } }
        public static IReadOnlyList<Fragmento> Piezas => pool;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { pool.Clear(); pendientes.Clear(); uvPorMalla.Clear(); cursor = 0; frameDelPresupuesto = -1; lanzadasEnElFrame = 0; MaxLanzadasEnUnFrame = 0; PiezasDescartadasPorCupo = 0; root = null; Lanzados = 0; }

        public static void LimpiarTodo()
        {
            foreach (var f in pool) if (f != null) { if (Application.isPlaying) Object.Destroy(f.gameObject); else Object.DestroyImmediate(f.gameObject); }
            pool.Clear(); pendientes.Clear(); cursor = 0;
            if (root != null) { if (Application.isPlaying) Object.Destroy(root.gameObject); else Object.DestroyImmediate(root.gameObject); root = null; }
        }

        // Cubo unitario de caras planas con cada vertice corrido hasta un 14 % hacia adentro/afuera: 6 variantes.
        static Mesh[] Mallas()
        {
            if (mallas != null && mallas.Length > 0 && mallas[0] != null) return mallas;
            mallas = new Mesh[6];
            var rnd = new System.Random(20240912);
            Vector3[] esquinas = new Vector3[8];
            for (int i = 0; i < 6; i++)
            {
                for (int c = 0; c < 8; c++)
                {
                    var b = new Vector3((c & 1) == 0 ? -0.5f : 0.5f, (c & 2) == 0 ? -0.5f : 0.5f, (c & 4) == 0 ? -0.5f : 0.5f);
                    esquinas[c] = b + new Vector3(J(rnd), J(rnd), J(rnd));
                }
                mallas[i] = ConstruirCubo(esquinas);
            }
            return mallas;
        }
        static float J(System.Random r) => ((float)r.NextDouble() * 2f - 1f) * 0.14f;

        static Mesh ConstruirCubo(Vector3[] e)
        {
            // Caras como cuadrilateros (indices de esquinas, sentido antihorario visto desde afuera).
            int[][] caras =
            {
                new[] { 0, 2, 3, 1 }, // -z... el orden se valida abajo con la normal
                new[] { 4, 5, 7, 6 },
                new[] { 0, 1, 5, 4 },
                new[] { 2, 6, 7, 3 },
                new[] { 0, 4, 6, 2 },
                new[] { 1, 3, 7, 5 },
            };
            var v = new List<Vector3>(); var uv = new List<Vector2>(); var t = new List<int>();
            Vector3 centro = Vector3.zero;
            for (int i = 0; i < 8; i++) centro += e[i];
            centro /= 8f;
            foreach (var cara in caras)
            {
                var a = e[cara[0]]; var b = e[cara[1]]; var c = e[cara[2]]; var d = e[cara[3]];
                var n = Vector3.Cross(b - a, c - a);
                bool haciaAfuera = Vector3.Dot(n, (a + b + c + d) * 0.25f - centro) > 0f;
                int i0 = v.Count;
                if (haciaAfuera) { v.Add(a); v.Add(b); v.Add(c); v.Add(d); }
                else { v.Add(a); v.Add(d); v.Add(c); v.Add(b); }
                uv.Add(new Vector2(0.5f, 0.5f)); uv.Add(new Vector2(0.5f, 0.5f)); uv.Add(new Vector2(0.5f, 0.5f)); uv.Add(new Vector2(0.5f, 0.5f));
                t.Add(i0); t.Add(i0 + 1); t.Add(i0 + 2); t.Add(i0); t.Add(i0 + 2); t.Add(i0 + 3);
            }
            var m = new Mesh { name = "FragmentoMalla", hideFlags = HideFlags.DontSaveInEditor | HideFlags.DontSaveInBuild };
            m.SetVertices(v); m.SetUVs(0, uv); m.SetTriangles(t, 0);
            m.RecalculateNormals(); m.RecalculateBounds();
            return m;
        }

        // Bug #052: se crean todos los trozos al cargar el nivel (inactivos) en vez de en el frame del primer derrumbe.
        public static void Precalentar()
        {
            if (!Application.isPlaying) return;
            Tomar();
            while (pool.Count < Cupo) Crear();
        }

        static Fragmento Tomar()
        {
            if (root == null)
            {
                pool.Clear();
                root = new GameObject("FragmentosPool").transform;   // muere con la escena (Tomar lo rehace)
            }
            int total = pool.Count;
            // Busqueda circular desde el ultimo libre usado (antes: RemoveAll con closure + barrido desde 0 por CADA pieza = basura y O(n^2) por rotura).
            for (int k = 0; k < total; k++)
            {
                int i = (cursor + k) % total;
                var f = pool[i];
                if (f == null) { pool.RemoveAt(i); cursor = 0; return Tomar(); }   // raro: objeto destruido por una recarga de escena
                if (!f.EnUso) { cursor = (i + 1) % Mathf.Max(1, total); return f; }
            }
            if (total >= Cupo)
            {
                Fragmento viejo = pool[0];
                for (int i = 1; i < total; i++) if (pool[i].Edad > viejo.Edad) viejo = pool[i];
                return viejo;
            }
            return Crear();
        }

        static Fragmento Crear()
        {
            var go = new GameObject("Fragmento") { hideFlags = HideFlags.DontSaveInEditor | HideFlags.DontSaveInBuild, layer = LayerSinRayos };
            go.transform.SetParent(root, false);
            go.AddComponent<MeshFilter>();
            var mr = go.AddComponent<MeshRenderer>();
            // Trozos de <= 0,4 m: su sombra no se distingue y 256 casters pesaban en el mapa de sombras (Setup Additional/MainLightShadow).
            mr.shadowCastingMode = TrozosConSombra ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off;
            mr.receiveShadows = true;
            go.AddComponent<BoxCollider>();
            var rb = go.AddComponent<Rigidbody>();
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode.Discrete;
            rb.solverIterations = IteracionesDeSolver; rb.solverVelocityIterations = 1;   // trozos chicos: con menos iteraciones apilan igual y el solver cuesta la mitad
            rb.sleepThreshold = UmbralDeSueno;
            var f = go.AddComponent<Fragmento>();
            f.Cuerpo = rb;
            pool.Add(f);
            return f;
        }

        // Caja orientada del objeto: (centro mundial, tamano mundial, rotacion).
        static bool CajaDe(Transform o, out Vector3 centro, out Vector3 tam, out Quaternion rot)
        {
            var bc = o.GetComponent<BoxCollider>();
            if (bc != null)
            {
                centro = o.TransformPoint(bc.center);
                tam = Vector3.Scale(bc.size, o.lossyScale);
                tam = new Vector3(Mathf.Abs(tam.x), Mathf.Abs(tam.y), Mathf.Abs(tam.z));
                rot = o.rotation;
                return true;
            }
            o.GetComponentsInChildren(true, bufferRend);
            Bounds b = default; bool hay = false;
            foreach (var r in bufferRend) { if (!hay) { b = r.bounds; hay = true; } else b.Encapsulate(r.bounds); }
            centro = b.center; tam = b.size; rot = Quaternion.identity;
            return hay;
        }

        // Colores del arte: los modulos usan una paleta/atlas, asi que un trozo con UV de cubo mostraria pixeles sueltos.
        // Cada trozo toma UN punto de la textura del arte (centro de un triangulo al azar) y lo muestra plano: sale de la paleta real.
        static readonly List<Vector2> puntosUv = new List<Vector2>();
        static readonly MaterialPropertyBlock bloque = new MaterialPropertyBlock();
        static void JuntarUv(Transform o)
        {
            puntosUv.Clear();
            o.GetComponentsInChildren(true, bufferMf);
            foreach (var mf in bufferMf)
            {
                if (mf.transform == o || EsAdjunto(mf.transform, o)) continue;
                var m = mf.sharedMesh;
                if (m == null || !m.isReadable) continue;
                // m.uv y m.triangles COPIAN el arreglo entero en cada llamada: por rotura eran decenas de KB de basura por modulo.
                // Los 40 puntos de muestra se calculan una sola vez por malla y se reutilizan.
                if (!uvPorMalla.TryGetValue(m, out var muestras))
                {
                    var uvs = m.uv; var tri = m.triangles;
                    if (uvs == null || uvs.Length == 0 || tri.Length < 3) muestras = System.Array.Empty<Vector2>();
                    else
                    {
                        muestras = new Vector2[40];
                        for (int k = 0; k < 40; k++)
                        {
                            int t = Random.Range(0, tri.Length / 3) * 3;
                            muestras[k] = (uvs[tri[t]] + uvs[tri[t + 1]] + uvs[tri[t + 2]]) / 3f;
                        }
                    }
                    uvPorMalla[m] = muestras;
                }
                for (int k = 0; k < muestras.Length; k++) puntosUv.Add(muestras[k]);
            }
        }

        // Bug #314: LEDs, tapa y cables del rack viven en un hijo "Adjuntos" (para que caigan con el); no deben dar el material de los trozos.
        // Antes caminaba hacia arriba comparando t.name (un string nuevo por nodo y por renderer). "Adjuntos" siempre es hijo DIRECTO del objeto que cae
        // (se ubica una vez por rotura, entre los hijos directos) y alcanza con preguntar si el renderer cuelga de ese hijo.
        static Transform adjuntosActual;
        static bool EsAdjunto(Transform r, Transform raiz) => adjuntosActual != null && r != raiz && r.IsChildOf(adjuntosActual);
        static readonly List<MeshFilter> bufferMf = new List<MeshFilter>(16);
        static readonly List<MeshRenderer> bufferMr = new List<MeshRenderer>(16);
        static readonly List<Renderer> bufferRend = new List<Renderer>(16);

        // Material que se ve en el objeto: el del arte hijo (con textura) o, si no lo hay, el del propio cubo con su tinte.
        static Material MaterialDe(Transform o, out Color tinte, out bool usarTinte)
        {
            tinte = Color.white; usarTinte = false;
            o.GetComponentsInChildren(true, bufferMr);
            foreach (var r in bufferMr)
                if (r.enabled && r.sharedMaterial != null && r.transform != o && !EsAdjunto(r.transform, o)) return r.sharedMaterial;
            var propio = o.GetComponent<MeshRenderer>();
            if (propio != null && propio.sharedMaterial != null)
            {
                tinte = CubeFxReactor.ReadTint(propio); usarTinte = true;
                return propio.sharedMaterial;
            }
            return SafeMaterial.CreateShared();
        }

        sealed class Lote
        {
            public List<(Vector3 c, Vector3 s)> Cajas; public int Siguiente;
            public Vector3 Centro, Tam, Origen; public Quaternion Rot; public float Fuerza;
            public Material Material; public Color Tinte; public bool UsarTinte; public Vector2[] Uvs;
        }

        static bool HayPresupuesto()
        {
            if (Time.frameCount != frameDelPresupuesto) { frameDelPresupuesto = Time.frameCount; lanzadasEnElFrame = 0; }
            return lanzadasEnElFrame < MaxPiezasPorFrame;
        }

        // Se llama una vez por frame (WorldSimulationDriver.Step): lanza lo que quedo pendiente de roturas anteriores.
        static readonly int S_FragLanzar = SP.Core.PerfSec.Id("Frag.LanzarPiezas"), S_FragRomper = SP.Core.PerfSec.Id("Frag.Romper(corte+UV)"), S_FragPolvo = SP.Core.PerfSec.Id("Frag.Polvo"), S_FragBombear = SP.Core.PerfSec.Id("Frag.Bombear");
        public static void Bombear()
        {
            long tb = SP.Core.PerfSec.T();
            try { BombearInterno(); } finally { SP.Core.PerfSec.F(S_FragBombear, tb); }
        }
        static void BombearInterno()
        {
            while (pendientes.Count > 0)
            {
                var l = pendientes.Peek();
                LanzarDelLote(l);
                if (l.Siguiente >= l.Cajas.Count) { pendientes.Dequeue(); libres.Push(l.Cajas); } else break;
            }
        }

        // Una granada en el bosque rompe cientos de objetos en un cuadro: cada uno armaba su lista de hasta 400 cajas y pedia 7 MB
        // (medido en Operacion). Se corta sobre buffers fijos y la lista del lote (hasta 64) vuelve al monton cuando se lanzo entero.
        const int MaxCortes = 400;
        static readonly List<(Vector3 c, Vector3 s)> bufferCorte = new List<(Vector3 c, Vector3 s)>(MaxCortes);
        static readonly float[] ladosDeCorte = new float[MaxCortes];
        static readonly Stack<List<(Vector3 c, Vector3 s)>> libres = new Stack<List<(Vector3 c, Vector3 s)>>();

        static void LanzarDelLote(Lote L)
        {
            long tl = SP.Core.PerfSec.T();
            try { LanzarDelLoteInterno(L); } finally { SP.Core.PerfSec.F(S_FragLanzar, tl); }
        }
        static void LanzarDelLoteInterno(Lote L)
        {
            var mallasFrag = Mallas();
            var cajas = L.Cajas; var centro = L.Centro; var rot = L.Rot; var tam = L.Tam; var origen = L.Origen; var fuerza = L.Fuerza;
            int lanzadas = 0;
            while (L.Siguiente < cajas.Count && HayPresupuesto())
            {
                var (c, s) = cajas[L.Siguiente++];
                lanzadasEnElFrame++; lanzadas++;
                var f = Tomar();
                f.EnUso = true; f.Edad = 0f; f.Vida = Random.Range(5.5f, 8f);
                f.gameObject.SetActive(false);
                var pos = centro + rot * c;
                f.transform.SetPositionAndRotation(pos, rot);
                var tamPieza = new Vector3(Mathf.Max(0.05f, Mathf.Min(s.x, MaxLadoDePieza) * 0.98f), Mathf.Max(0.05f, Mathf.Min(s.y, MaxLadoDePieza) * 0.98f), Mathf.Max(0.05f, Mathf.Min(s.z, MaxLadoDePieza) * 0.98f));
                f.Tam = tamPieza;
                f.transform.localScale = tamPieza;
                f.GetComponent<MeshFilter>().sharedMesh = mallasFrag[Random.Range(0, mallasFrag.Length)];
                var mr = f.GetComponent<MeshRenderer>();
                mr.sharedMaterial = L.Material;
                if (L.UsarTinte) CubeFxReactor.WriteTint(mr, L.Tinte);
                else if (L.Uvs != null && L.Uvs.Length > 0)
                {
                    var uvp = L.Uvs[Random.Range(0, L.Uvs.Length)];
                    bloque.Clear();
                    bloque.SetVector("_BaseMap_ST", new Vector4(0f, 0f, uvp.x, uvp.y));
                    bloque.SetVector("_MainTex_ST", new Vector4(0f, 0f, uvp.x, uvp.y));
                    mr.SetPropertyBlock(bloque);
                }
                else mr.SetPropertyBlock(null);
                var bc = f.GetComponent<BoxCollider>();
                bc.size = Vector3.one; bc.center = Vector3.zero;
                bc.enabled = true; f.Asentado = false;
                var rb = f.Cuerpo;
                rb.isKinematic = false;
                rb.mass = Mathf.Clamp(tamPieza.x * tamPieza.y * tamPieza.z * 250f, 2f, 400f);
                rb.linearDamping = 0.05f; rb.angularDamping = 0.25f;
                f.gameObject.SetActive(true);
                var dir = pos - origen; float dist = dir.magnitude;
                dir = dist > 0.01f ? dir / dist : Random.onUnitSphere;
                // Bug #201 ("deberian saltar los pedazos para adelante y para atras"): la mitad de los trozos sale hacia el lado del golpe y la otra
                // mitad hacia el lado opuesto del muro (eje fino), en vez de que todos se vayan para el mismo lado y queden apilados.
                var lateral = rot * (c.normalized);
                var normalMuro = rot * (tam.x <= tam.y && tam.x <= tam.z ? Vector3.right : (tam.y <= tam.z ? Vector3.up : Vector3.forward));
                if (Random.value < 0.5f) normalMuro = -normalMuro;
                dir = (normalMuro * 0.85f + lateral * 0.35f + dir * 0.25f + Vector3.up * 0.6f + Random.insideUnitSphere * 0.25f).normalized;
                float v = fuerza * 1.6f * Random.Range(0.65f, 1.3f) / (1f + dist * 0.08f);
                rb.linearVelocity = dir * v;
                rb.angularVelocity = Random.insideUnitSphere * (v * 1.6f);
            }
            Lanzados += lanzadas;
            if (lanzadasEnElFrame > MaxLanzadasEnUnFrame) MaxLanzadasEnUnFrame = lanzadasEnElFrame;
        }

        // Parte el objeto en trozos y los lanza. origen = punto del golpe/explosion; fuerza ~ m/s del trozo mas cercano.
        public static int Romper(Transform objeto, Vector3 origen, float fuerza, int piezas = 0)
        {
            if (!Application.isPlaying || objeto == null) return 0;
            long tr = SP.Core.PerfSec.T();
            adjuntosActual = null;
            for (int ic = 0; ic < objeto.childCount; ic++) { var hijo = objeto.GetChild(ic); if (hijo.name == "Adjuntos") { adjuntosActual = hijo; break; } }   // solo los hijos directos (pocos), una vez por rotura
            if (!CajaDe(objeto, out var centro, out var tam, out var rot)) return 0;
            var material = MaterialDe(objeto, out var tinte, out bool usarTinte);
            JuntarUv(objeto);
            // Politica unica (ver MaxLadoDePieza): el parametro "piezas" solo acota la muestra maxima de la rotura; el tamano lo manda el corte.
            int maxPiezas = piezas > 0 ? Mathf.Clamp(piezas * 2, 12, MaxPiezasPorRotura) : MaxPiezasPorRotura;

            // Corte recursivo en espacio local de la caja: siempre se parte el trozo mas grande por su eje mas largo, hasta que ninguno pase de MaxLadoDePieza.
            var corte = bufferCorte; var lados = ladosDeCorte;
            corte.Clear(); corte.Add((Vector3.zero, tam)); lados[0] = Mathf.Max(tam.x, tam.y, tam.z);
            int guardia = 0;
            while (corte.Count < MaxCortes && guardia++ < 800)
            {
                int mayor = 0; float lado = -1f;
                for (int i = 0, total = corte.Count; i < total; i++) if (lados[i] > lado) { lado = lados[i]; mayor = i; }
                if (lado <= MaxLadoDePieza) break;
                var (c, s) = corte[mayor];
                int eje = s.x >= s.y && s.x >= s.z ? 0 : (s.y >= s.z ? 1 : 2);
                float t = Random.Range(0.38f, 0.62f);
                float largo = s[eje];
                var s1 = s; s1[eje] = largo * t;
                var s2 = s; s2[eje] = largo * (1f - t);
                var c1 = c; c1[eje] = c[eje] - largo * 0.5f + s1[eje] * 0.5f;
                var c2 = c; c2[eje] = c[eje] + largo * 0.5f - s2[eje] * 0.5f;
                lados[mayor] = Mathf.Max(s1.x, s1.y, s1.z); lados[corte.Count] = Mathf.Max(s2.x, s2.y, s2.z);
                corte[mayor] = (c1, s1); corte.Add((c2, s2));
            }
            if (corte.Count > maxPiezas)
                for (int i = 0; i < maxPiezas; i++) { int j = Random.Range(i, corte.Count); var tmp = corte[i]; corte[i] = corte[j]; corte[j] = tmp; }
            var cajas = libres.Count > 0 ? libres.Pop() : new List<(Vector3 c, Vector3 s)>(MaxPiezasPorRotura);
            cajas.Clear();
            for (int i = 0, total = Mathf.Min(corte.Count, maxPiezas); i < total; i++) cajas.Add(corte[i]);

            float diametro = Mathf.Max(tam.x, Mathf.Max(tam.y, tam.z));
            var lote = new Lote
            {
                Cajas = cajas, Centro = centro, Tam = tam, Rot = rot, Origen = origen, Fuerza = fuerza,
                Material = material, Tinte = tinte, UsarTinte = usarTinte,
                Uvs = (!usarTinte && puntosUv.Count > 0) ? puntosUv.ToArray() : null,
            };
            int n = cajas.Count;
            SP.Core.PerfSec.F(S_FragRomper, tr);
            LanzarDelLote(lote);
            long tpo = SP.Core.PerfSec.T();
            if (lote.Siguiente < cajas.Count)
            {
                pendientes.Enqueue(lote);   // el resto sale en los proximos frames (Bombear)
                // Si lo pendiente ya supera el cupo, las piezas mas viejas de la cola se reciclarian apenas se lancen: se descartan (ya son polvo).
                while (pendientes.Count > 1 && PendientesDeLanzar > Cupo)
                { var viejo = pendientes.Dequeue(); PiezasDescartadasPorCupo += viejo.Cajas.Count - viejo.Siguiente; libres.Push(viejo.Cajas); }
            }

            // Polvo del derrumbe: una nube en el centro y dos voluta en la base.
            float pol = Mathf.Clamp(diametro * 0.9f, 0.8f, 3.5f);
            var polvo = new Color(0.62f, 0.58f, 0.52f, 0.7f);
            SP.Mensajeria.Dibuja.Sprites.Lanzar("smoke_04", centro, polvo, pol * 0.5f, pol * 1.7f, 1.4f, Random.Range(-25f, 25f), Vector3.up * 0.6f, 0.5f, 1);
            SP.Mensajeria.Dibuja.Sprites.Lanzar("smoke_02", centro + Vector3.down * tam.y * 0.4f, polvo, pol * 0.4f, pol * 1.4f, 1.1f, Random.Range(-25f, 25f), Vector3.up * 0.3f, 0.5f, 1);
            SP.Core.PerfSec.F(S_FragPolvo, tpo);
            if (lote.Siguiente >= cajas.Count) libres.Push(cajas);
            return n;
        }
    }
}
