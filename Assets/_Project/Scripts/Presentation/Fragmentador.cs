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
        void Asentar()
        {
            Asentado = true;
            if (Cuerpo != null) { Cuerpo.linearVelocity = Vector3.zero; Cuerpo.angularVelocity = Vector3.zero; Cuerpo.isKinematic = true; }
            var c = GetComponent<Collider>();
            if (c != null) c.enabled = false;
        }

        void Update()
        {
            if (!EnUso) return;
            Edad += Time.deltaTime;
            if (!Asentado && Edad > 1.2f && Cuerpo != null && (Cuerpo.linearVelocity.sqrMagnitude < 0.8f || Edad > 3f)) Asentar();
            if (transform.position.y < -30f) { Liberar(); return; }
            float resto = Vida - Edad;
            if (resto <= Fragmentador.SegundosDeHundido)
            {
                float k = Mathf.Clamp01(resto / Fragmentador.SegundosDeHundido);
                transform.localScale = Tam * k;
                if (resto <= 0f) Liberar();
            }
        }

        public void Liberar()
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
        public const int Cupo = 320;
        public const float SegundosDeHundido = 0.6f;
        public const int LayerSinRayos = 2;   // "Ignore Raycast": los rayos por defecto (apuntar, camara, vision) no los ven

        static readonly List<Fragmento> pool = new List<Fragmento>();
        static Transform root;
        static Mesh[] mallas;
        public static int Lanzados { get; private set; }
        public static int Activos { get { int n = 0; for (int i = 0; i < pool.Count; i++) if (pool[i] != null && pool[i].EnUso) n++; return n; } }
        public static IReadOnlyList<Fragmento> Piezas => pool;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { pool.Clear(); root = null; Lanzados = 0; }

        public static void LimpiarTodo()
        {
            foreach (var f in pool) if (f != null) { if (Application.isPlaying) Object.Destroy(f.gameObject); else Object.DestroyImmediate(f.gameObject); }
            pool.Clear();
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
                root = new GameObject("FragmentosPool") { hideFlags = HideFlags.DontSaveInEditor | HideFlags.DontSaveInBuild }.transform;
            }
            pool.RemoveAll(x => x == null);
            for (int i = 0; i < pool.Count; i++) if (!pool[i].EnUso) return pool[i];
            if (pool.Count >= Cupo)
            {
                Fragmento viejo = pool[0];
                for (int i = 1; i < pool.Count; i++) if (pool[i].Edad > viejo.Edad) viejo = pool[i];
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
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            go.AddComponent<BoxCollider>();
            var rb = go.AddComponent<Rigidbody>();
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode.Discrete;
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
            var rends = o.GetComponentsInChildren<Renderer>(true);
            Bounds b = default; bool hay = false;
            foreach (var r in rends) { if (!hay) { b = r.bounds; hay = true; } else b.Encapsulate(r.bounds); }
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
            foreach (var mf in o.GetComponentsInChildren<MeshFilter>(true))
            {
                if (mf.transform == o || EsAdjunto(mf.transform, o)) continue;
                var m = mf.sharedMesh;
                if (m == null || !m.isReadable) continue;
                var uvs = m.uv; var tri = m.triangles;
                if (uvs == null || uvs.Length == 0 || tri.Length < 3) continue;
                for (int k = 0; k < 40; k++)
                {
                    int t = Random.Range(0, tri.Length / 3) * 3;
                    puntosUv.Add((uvs[tri[t]] + uvs[tri[t + 1]] + uvs[tri[t + 2]]) / 3f);
                }
            }
        }

        // Bug #314: LEDs, tapa y cables del rack viven en un hijo "Adjuntos" (para que caigan con el); no deben dar el material de los trozos.
        static bool EsAdjunto(Transform r, Transform raiz)
        {
            for (var t = r; t != null && t != raiz; t = t.parent) if (t.name == "Adjuntos") return true;
            return false;
        }

        // Material que se ve en el objeto: el del arte hijo (con textura) o, si no lo hay, el del propio cubo con su tinte.
        static Material MaterialDe(Transform o, out Color tinte, out bool usarTinte)
        {
            tinte = Color.white; usarTinte = false;
            var rends = o.GetComponentsInChildren<MeshRenderer>(true);
            foreach (var r in rends)
                if (r.enabled && r.sharedMaterial != null && r.transform != o && !EsAdjunto(r.transform, o)) return r.sharedMaterial;
            var propio = o.GetComponent<MeshRenderer>();
            if (propio != null && propio.sharedMaterial != null)
            {
                tinte = CubeFxReactor.ReadTint(propio); usarTinte = true;
                return propio.sharedMaterial;
            }
            return SafeMaterial.CreateShared();
        }

        // Parte el objeto en trozos y los lanza. origen = punto del golpe/explosion; fuerza ~ m/s del trozo mas cercano.
        public static int Romper(Transform objeto, Vector3 origen, float fuerza, int piezas = 0)
        {
            if (!Application.isPlaying || objeto == null) return 0;
            if (!CajaDe(objeto, out var centro, out var tam, out var rot)) return 0;
            var material = MaterialDe(objeto, out var tinte, out bool usarTinte);
            var mallasFrag = Mallas();
            JuntarUv(objeto);
            // Politica unica (ver MaxLadoDePieza): el parametro "piezas" solo acota la muestra maxima de la rotura; el tamano lo manda el corte.
            int maxPiezas = piezas > 0 ? Mathf.Clamp(piezas * 2, 12, MaxPiezasPorRotura) : MaxPiezasPorRotura;

            // Corte recursivo en espacio local de la caja: siempre se parte el trozo mas grande por su eje mas largo, hasta que ninguno pase de MaxLadoDePieza.
            var cajas = new List<(Vector3 c, Vector3 s)> { (Vector3.zero, tam) };
            int guardia = 0;
            while (cajas.Count < 400 && guardia++ < 800)
            {
                int mayor = 0; float lado = -1f;
                for (int i = 0; i < cajas.Count; i++) { float m = Mathf.Max(cajas[i].s.x, cajas[i].s.y, cajas[i].s.z); if (m > lado) { lado = m; mayor = i; } }
                if (lado <= MaxLadoDePieza) break;
                var (c, s) = cajas[mayor];
                int eje = s.x >= s.y && s.x >= s.z ? 0 : (s.y >= s.z ? 1 : 2);
                float t = Random.Range(0.38f, 0.62f);
                float largo = s[eje];
                var s1 = s; s1[eje] = largo * t;
                var s2 = s; s2[eje] = largo * (1f - t);
                var c1 = c; c1[eje] = c[eje] - largo * 0.5f + s1[eje] * 0.5f;
                var c2 = c; c2[eje] = c[eje] + largo * 0.5f - s2[eje] * 0.5f;
                cajas[mayor] = (c1, s1); cajas.Add((c2, s2));
            }
            if (cajas.Count > maxPiezas)
            {
                for (int i = 0; i < maxPiezas; i++) { int j = Random.Range(i, cajas.Count); var tmp = cajas[i]; cajas[i] = cajas[j]; cajas[j] = tmp; }
                cajas.RemoveRange(maxPiezas, cajas.Count - maxPiezas);
            }

            int n = 0;
            float diametro = Mathf.Max(tam.x, Mathf.Max(tam.y, tam.z));
            foreach (var (c, s) in cajas)
            {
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
                mr.sharedMaterial = material;
                if (usarTinte) CubeFxReactor.WriteTint(mr, tinte);
                else if (puntosUv.Count > 0)
                {
                    var uvp = puntosUv[Random.Range(0, puntosUv.Count)];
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
                n++;
            }
            Lanzados += n;

            // Polvo del derrumbe: una nube en el centro y dos voluta en la base.
            float pol = Mathf.Clamp(diametro * 0.9f, 0.8f, 3.5f);
            var polvo = new Color(0.62f, 0.58f, 0.52f, 0.7f);
            SpriteFx.Lanzar("smoke_04", centro, polvo, pol * 0.5f, pol * 1.7f, 1.4f, Random.Range(-25f, 25f), Vector3.up * 0.6f, 0.5f, 1);
            SpriteFx.Lanzar("smoke_02", centro + Vector3.down * tam.y * 0.4f, polvo, pol * 0.4f, pol * 1.4f, 1.1f, Random.Range(-25f, 25f), Vector3.up * 0.3f, 0.5f, 1);
            return n;
        }
    }
}
