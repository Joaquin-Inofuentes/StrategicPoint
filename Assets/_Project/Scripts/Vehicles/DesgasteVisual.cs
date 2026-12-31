using System;
using UnityEngine;
using UnityEngine.Rendering;
using SP.Presentation;

namespace SP.Vehicles
{
    // Desgaste visible y progresivo de un vehiculo (propio, aliado o enemigo): manchas, humo, chispas y fuego segun la vida que le queda.
    // Todo son piezas opacas con materiales compartidos, creadas una sola vez la primera vez que el vehiculo se daña: sano no cuesta nada
    // y dañado mueve unas pocas transformaciones por cuadro, sin basura (WebGL). Las piezas no tienen colisionador.
    public sealed class DesgasteVisual : MonoBehaviour
    {
        public const string Prefijo = "Desgaste";
        // Fraccion de vida por debajo de la cual aparece cada tramo.
        public const float UmbralManchas = 0.75f, UmbralHumo = 0.55f, UmbralChispas = 0.35f, UmbralFuego = 0.2f;
        public const int Manchas = 10, Humos = 5, Chispas = 4, Llamas = 4;
        const float DistanciaDeAnimacion = 140f;

        public static int TramoDe(float f) => f >= UmbralManchas ? 0 : f >= UmbralHumo ? 1 : f >= UmbralChispas ? 2 : f >= UmbralFuego ? 3 : 4;

        // De donde sale la vida (0..1) si nadie llama a Poner: el vehiculo del juego clasico.
        public Func<float> Fuente;
        public int Tramo { get; private set; }
        public float Fraccion { get; private set; } = 1f;

        bool armado, propio;
        Bounds caja;                 // del vehiculo, en su espacio local
        Transform raiz;
        readonly GameObject[] manchas = new GameObject[Manchas];
        readonly Transform[] humos = new Transform[Humos], chispas = new Transform[Chispas], llamas = new Transform[Llamas];
        float reloj, proximaLectura, escala = 1f, destruidoHace;

        static Mesh cubo, bola;
        static Material matMancha, matHumo, matChispa, matFuego, matFuegoClaro;

        public static DesgasteVisual De(Transform t, bool propio = false)
        {
            if (t == null) return null;
            var d = t.GetComponent<DesgasteVisual>();
            if (d == null) { d = t.gameObject.AddComponent<DesgasteVisual>(); d.propio = propio; }
            return d;
        }

        public bool Armado => armado;

        // Crea durante la carga las piezas (apagadas), mallas y materiales: en la partida el daño solo las prende, sin tiron al
        // primer golpe. Llamarla con el vehiculo ya modelado; repetirla no cuesta nada.
        public static DesgasteVisual Precargar(Transform t, bool propio = false)
        {
            var d = De(t, propio);
            if (d != null) d.Armar();
            return d;
        }

        public void Poner(float fraccion)
        {
            Fraccion = Mathf.Clamp01(fraccion);
            int tramo = TramoDe(Fraccion);
            if (tramo == Tramo) return;
            Tramo = tramo;
            if (tramo > 0) Armar();
            if (!armado) return;
            int m = tramo == 0 ? 0 : tramo == 1 ? Manchas / 3 : tramo == 2 ? Manchas * 2 / 3 : Manchas;
            for (int i = 0; i < Manchas; i++) if (manchas[i] != null) manchas[i].SetActive(i < m);
            Encender(humos, tramo < 2 ? 0 : tramo == 2 ? 3 : Humos);
            Encender(chispas, tramo < 3 ? 0 : Chispas);
            Encender(llamas, tramo < 4 ? 0 : Llamas);
            Animar(0f);
        }

        static void Encender(Transform[] ts, int n) { for (int i = 0; i < ts.Length; i++) ts[i].gameObject.SetActive(i < n); }

        public int Activos(string clase)
        {
            if (!armado) return 0;
            int n = 0;
            if (clase == "manchas") { foreach (var m in manchas) if (m != null && m.activeSelf) n++; return n; }
            foreach (var t in clase == "humo" ? humos : clase == "chispas" ? chispas : llamas) if (t.gameObject.activeSelf) n++;
            return n;
        }

        static Mesh Primitiva(PrimitiveType tipo)
        {
            var go = GameObject.CreatePrimitive(tipo);
            var m = go.GetComponent<MeshFilter>().sharedMesh;
            if (Application.isPlaying) Destroy(go); else DestroyImmediate(go);
            return m;
        }

        static void Materiales()
        {
            if (cubo == null) cubo = Primitiva(PrimitiveType.Cube);
            if (bola == null) bola = Primitiva(PrimitiveType.Sphere);
            if (matMancha == null) matMancha = SafeMaterial.Create(new Color(0.06f, 0.05f, 0.045f));
            if (matHumo == null) matHumo = SafeMaterial.Create(new Color(0.24f, 0.22f, 0.21f));
            if (matChispa == null) matChispa = SafeMaterial.Create(new Color(1f, 0.93f, 0.45f));
            if (matFuego == null) matFuego = SafeMaterial.Create(new Color(1f, 0.38f, 0.04f));
            if (matFuegoClaro == null) matFuegoClaro = SafeMaterial.Create(new Color(1f, 0.72f, 0.1f));
        }

        static Transform Pieza(Transform padre, string nombre, Mesh malla, Material m)
        {
            var go = new GameObject(Prefijo + nombre, typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(padre, false);
            go.GetComponent<MeshFilter>().sharedMesh = malla;
            var r = go.GetComponent<MeshRenderer>();
            r.sharedMaterial = m; r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false;
            go.SetActive(false);
            return go.transform;
        }

        static Vector3 Inversa(Vector3 v) => new Vector3(1f / Mathf.Max(1e-4f, Mathf.Abs(v.x)), 1f / Mathf.Max(1e-4f, Mathf.Abs(v.y)), 1f / Mathf.Max(1e-4f, Mathf.Abs(v.z)));

        bool EsMarcador(Transform t)
        {
            for (; t != null && t != transform; t = t.parent)
                if (t.name.StartsWith("Rombo", StringComparison.Ordinal) || t.name.Contains("Barra") || t.name.Contains("Minimap") || t.name.Contains("Locator")) return true;
            return false;
        }

        void Armar()
        {
            if (armado) return;
            armado = true;
            Materiales();
            // Las piezas mas grandes del vehiculo (en mundo) llevan las manchas; su union da la caja donde salen humo y fuego.
            var piezas = new System.Collections.Generic.List<(MeshFilter f, float volumen)>();
            bool hay = false;
            caja = new Bounds(Vector3.zero, Vector3.one);
            foreach (var f in GetComponentsInChildren<MeshFilter>(false))
            {
                var r = f.GetComponent<MeshRenderer>();
                if (r == null || !r.enabled || f.sharedMesh == null || f.name.StartsWith(Prefijo, StringComparison.Ordinal)) continue;
                var b = f.sharedMesh.bounds;
                var s = f.transform.lossyScale;
                var tam = Vector3.Scale(b.size, new Vector3(Mathf.Abs(s.x), Mathf.Abs(s.y), Mathf.Abs(s.z)));
                if (Mathf.Max(tam.x, tam.y, tam.z) > 30f || EsMarcador(f.transform)) continue;
                piezas.Add((f, tam.x * tam.y + tam.y * tam.z + tam.x * tam.z));
            }
            // La caja sale solo del cuerpo: antenas, marcadores y carteles chicos que flotan la estiraban y el fuego salia en el aire.
            float mayor = 0f;
            foreach (var p in piezas) mayor = Mathf.Max(mayor, p.volumen);
            piezas.RemoveAll(p => p.volumen < mayor * 0.08f);
            foreach (var (f, _) in piezas)
            {
                var b = f.sharedMesh.bounds;
                for (int i = 0; i < 8; i++)
                {
                    var esquina = b.center + Vector3.Scale(b.extents, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
                    var p = transform.InverseTransformPoint(f.transform.TransformPoint(esquina));
                    if (!hay) { caja = new Bounds(p, Vector3.zero); hay = true; } else caja.Encapsulate(p);
                }
            }
            piezas.Sort((a, b) => b.volumen.CompareTo(a.volumen));
            var esc = transform.lossyScale;
            var enMundo = Vector3.Scale(caja.size, new Vector3(Mathf.Abs(esc.x), Mathf.Abs(esc.y), Mathf.Abs(esc.z)));
            escala = Mathf.Clamp((enMundo.x + enMundo.z) * 0.16f, 0.35f, 1.8f) * (propio ? 0.6f : 1f);

            var azar = new System.Random(name.Length * 397 + 11);
            float A() => (float)azar.NextDouble() * 1.4f - 0.7f;
            int conManchas = Mathf.Min(4, piezas.Count);
            for (int i = 0; i < Manchas && conManchas > 0; i++)
            {
                var f = piezas[i % conManchas].f;
                var b = f.sharedMesh.bounds;
                var inv = Inversa(f.transform.lossyScale);
                var t = Pieza(f.transform, "Mancha", bola, matMancha);
                // Cara de arriba, izquierda, derecha y trasera, en ronda: se ve desde cualquier lado.
                int cara = (i + i / 4) % 4;
                var pos = b.center + Vector3.Scale(b.extents, new Vector3(cara == 1 ? -1f : cara == 2 ? 1f : A(), cara == 0 ? 1f : A(), cara == 3 ? -1f : A()));
                var lado = Vector3.Scale(b.size, f.transform.lossyScale);
                float d = Mathf.Clamp(Mathf.Max(Mathf.Abs(lado.x), Mathf.Abs(lado.z)) * (0.16f + 0.12f * (float)azar.NextDouble()), 0.12f, 0.9f);
                var tam = new Vector3(cara == 1 || cara == 2 ? 0.05f : d, cara == 0 ? 0.05f : d * 0.75f, cara == 3 ? 0.05f : d);
                t.localPosition = pos;
                t.localScale = Vector3.Scale(tam, inv);
                manchas[i] = t.gameObject;
            }
            raiz = new GameObject(Prefijo + "Efectos").transform;
            raiz.SetParent(transform, false);
            for (int i = 0; i < Humos; i++) humos[i] = Pieza(raiz, "Humo", bola, matHumo);
            for (int i = 0; i < Chispas; i++) chispas[i] = Pieza(raiz, "Chispa", cubo, matChispa);
            for (int i = 0; i < Llamas; i++) llamas[i] = Pieza(raiz, "Llama", bola, i % 2 == 0 ? matFuego : matFuegoClaro);
        }

        // Punto sobre el techo del vehiculo (kx, kz en -1..1).
        Vector3 Techo(float kx, float kz) => transform.TransformPoint(caja.center + Vector3.Scale(caja.extents, new Vector3(kx, propio ? 0.25f : 0.8f, kz)));

        static void Poner(Transform t, Vector3 pos, Vector3 tamEnMundo)
        {
            t.position = pos;
            var p = t.parent.lossyScale;
            t.localScale = new Vector3(tamEnMundo.x / Mathf.Max(1e-4f, Mathf.Abs(p.x)), tamEnMundo.y / Mathf.Max(1e-4f, Mathf.Abs(p.y)), tamEnMundo.z / Mathf.Max(1e-4f, Mathf.Abs(p.z)));
        }

        // La carcasa arde un rato y despues queda humeando.
        public const float SegundosDeFuegoDestruido = 8f;

        public void Animar(float dt)
        {
            if (armado && Fraccion <= 0f && destruidoHace < SegundosDeFuegoDestruido && (destruidoHace += dt) >= SegundosDeFuegoDestruido)
            {
                Encender(llamas, 0); Encender(chispas, 0);
            }
            if (Fraccion > 0f) destruidoHace = 0f;
            if (!armado || Tramo < 2) return;
            reloj += dt;
            for (int i = 0; i < Humos; i++)
            {
                if (!humos[i].gameObject.activeSelf) continue;
                float k = Mathf.Repeat(reloj * 0.6f + i / (float)Humos, 1f);
                float d = escala * (0.25f + 0.65f * k) * (1f - k * k * k);
                Poner(humos[i], Techo(-0.15f + 0.1f * (i % 3), -0.45f) + new Vector3(Mathf.Sin(i * 2.1f + reloj) * 0.25f * k, k * 2.4f * escala, 0f), Vector3.one * d);
            }
            for (int i = 0; i < Llamas; i++)
            {
                if (!llamas[i].gameObject.activeSelf) continue;
                float late = 0.75f + 0.25f * Mathf.Sin(reloj * (13f + i * 3f) + i);
                float d = escala * (i % 2 == 0 ? 0.55f : 0.36f) * late;
                Poner(llamas[i], Techo(i < 2 ? -0.35f : 0.35f, i % 2 == 0 ? -0.5f : 0.1f) + Vector3.up * (d * 0.5f), new Vector3(d * 0.75f, d * 1.5f, d * 0.75f));
            }
            for (int i = 0; i < Chispas; i++)
            {
                if (!chispas[i].gameObject.activeSelf) continue;
                float k = Mathf.Repeat(reloj * 1.7f + i * 0.31f, 1f);
                float a = i * 1.9f + Mathf.Floor(reloj * 1.7f + i * 0.31f) * 2.4f;
                var vuelo = new Vector3(Mathf.Cos(a) * k, k * (1.6f - 2.2f * k), Mathf.Sin(a) * k) * (escala * 1.4f);
                Poner(chispas[i], Techo(0.3f * Mathf.Cos(a), 0.3f * Mathf.Sin(a)) + vuelo, Vector3.one * (k < 0.7f ? 0.09f * escala : 0f));
            }
        }

        void Update()
        {
            if (Fuente != null && Time.time >= proximaLectura) { proximaLectura = Time.time + 0.2f; Poner(Fuente()); }
            if (Tramo < 2) return;
            var cam = SP.Core.CamaraPrincipal.Actual;
            if (cam != null && (cam.transform.position - transform.position).sqrMagnitude > DistanciaDeAnimacion * DistanciaDeAnimacion) return;
            Animar(Time.deltaTime);
        }
    }
}
