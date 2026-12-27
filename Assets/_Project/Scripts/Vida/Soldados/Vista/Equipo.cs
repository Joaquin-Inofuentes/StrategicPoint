using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using SP.Enemigos;

namespace SP.Vida.Tropa
{
    public enum Hueso { Cabeza, Pecho, Columna, Cadera, HombroD, HombroI, BrazoD, BrazoI, AnteD, AnteI, ManoD, ManoI, MusloD, MusloI, PiernaD, PiernaI, PieD, PieI, Piso }

    // Colores del equipo: celdas de una paleta. Todo el equipo de todos los tipos usa un solo material (mas uno emisivo).
    public enum Tinta { Oliva, OlivaOscuro, Desierto, Caqui, Gris, GrisOscuro, Negro, Metal, Madera, Cuero, Blanco, Rojo, Naranja, Amarillo, Verde, Azul, Celeste, Lona, Nieve, Goma, Piel, Laton, Violeta, Marron }

    // Constructor del equipo que cambia la silueta. Las medidas van en fracciones del alto del cuerpo (H) y en el espacio del
    // soldado (x derecha, y arriba, z adelante) respecto del hueso, medidas con el cuerpo en la pose de referencia (parado).
    // Las piezas de un mismo hueso y prop se unen en una sola malla.
    public sealed class Equipo
    {
        sealed class Lote
        {
            public readonly List<Vector3> v = new List<Vector3>(); public readonly List<Vector3> n = new List<Vector3>();
            public readonly List<Vector2> uv = new List<Vector2>(); public readonly List<int> t = new List<int>();
        }

        readonly RigHumano rig;
        readonly string clave;
        readonly Dictionary<(Hueso, int, bool), Lote> lotes = new Dictionary<(Hueso, int, bool), Lote>();
        int prop;                        // 0 = siempre visible; 1..31 = prop que la pose muestra con (mostrar & 1<<prop)
        public bool OcultaArmaDelJuego;  // el tipo lleva su propia arma modelada
        public int Triangulos { get; private set; }
        public float H => rig.Alto;

        public readonly List<(GameObject go, int prop, Mesh malla)> Partes = new List<(GameObject, int, Mesh)>();

        public Equipo(RigHumano rig, string clave) { this.rig = rig; this.clave = clave; }

        // Lo que se agregue entre Prop(n) y SinProp() solo se ve cuando la pose prende el bit n.
        public void Prop(int bit) => prop = bit;
        public void SinProp() => prop = 0;

        public Transform HuesoDe(Hueso h)
        {
            switch (h)
            {
                case Hueso.Cabeza: return rig.Cabeza; case Hueso.Pecho: return rig.Pecho; case Hueso.Columna: return rig.Columna; case Hueso.Cadera: return rig.Cadera;
                case Hueso.HombroD: return rig.HombroD != null ? rig.HombroD : rig.BrazoD; case Hueso.HombroI: return rig.HombroI != null ? rig.HombroI : rig.BrazoI;
                case Hueso.BrazoD: return rig.BrazoD; case Hueso.BrazoI: return rig.BrazoI; case Hueso.AnteD: return rig.AnteD; case Hueso.AnteI: return rig.AnteI;
                case Hueso.ManoD: return rig.ManoD; case Hueso.ManoI: return rig.ManoI; case Hueso.MusloD: return rig.MusloD; case Hueso.MusloI: return rig.MusloI;
                case Hueso.PiernaD: return rig.PiernaD; case Hueso.PiernaI: return rig.PiernaI; case Hueso.PieD: return rig.PieD; case Hueso.PieI: return rig.PieI;
                default: return rig.Raiz;
            }
        }

        // ---------------------------------------------------------------- formas (medidas en H)
        public void Caja(Hueso h, float x, float y, float z, Vector3 pos, Tinta c, Vector3 giro = default, float bisel = 0.006f, bool brilla = false)
            => Pieza(h, MallaProcedural.Caja(new Vector3(x, y, z) * H, bisel * H), pos, giro, c, brilla);

        // Cilindro con el eje en Y (usar 'giro' para acostarlo: (90,0,0) lo deja apuntando adelante).
        public void Cilindro(Hueso h, float radio, float largo, Vector3 pos, Tinta c, Vector3 giro = default, int lados = 8, bool brilla = false)
            => Pieza(h, MallaProcedural.Cilindro(radio * H, largo * H, lados), pos, giro, c, brilla);

        public void Cono(Hueso h, float radioBase, float radioTope, float alto, Vector3 pos, Tinta c, Vector3 giro = default, int lados = 8, bool brilla = false)
            => Pieza(h, MallaProcedural.TroncoDeCono(radioBase * H, radioTope * H, alto * H, lados), pos, giro, c, brilla);

        // Solido de revolucion: perfil (radio, altura) en H, de abajo hacia arriba.
        public void Torno(Hueso h, int lados, Vector3 pos, Tinta c, Vector3 giro, params Vector2[] perfil)
        {
            var p = new Vector2[perfil.Length];
            for (int i = 0; i < p.Length; i++) p[i] = perfil[i] * H;
            Pieza(h, MallaProcedural.Revolucion(lados, p), pos, giro, c, false);
        }

        public void Esfera(Hueso h, float radio, Vector3 pos, Tinta c, bool brilla = false)
        {
            float r = radio;
            Torno(h, 8, pos, c, Vector3.zero, new Vector2(0f, -r), new Vector2(r * 0.72f, -r * 0.7f), new Vector2(r, 0f), new Vector2(r * 0.72f, r * 0.7f), new Vector2(0f, r));
        }

        // Barra entre dos puntos relativos al hueso (patas de tripode, antenas, cables, correas).
        public void Barra(Hueso h, Vector3 a, Vector3 b, float grosor, Tinta c, int lados = 6)
        {
            var d = b - a; float largo = d.magnitude;
            if (largo < 0.001f) return;
            var giro = Quaternion.FromToRotation(Vector3.up, d / largo).eulerAngles;
            Cilindro(h, grosor, largo, (a + b) * 0.5f, c, giro, lados);
        }

        // ---------------------------------------------------------------- nucleo
        void Pieza(Hueso h, Mesh malla, Vector3 pos, Vector3 giro, Tinta c, bool brilla)
        {
            var hueso = HuesoDe(h);
            if (hueso == null || malla == null) return;
            var origen = h == Hueso.Piso ? new Vector3(rig.Raiz.position.x, rig.Piso, rig.Raiz.position.z) : hueso.position;
            var mundo = Matrix4x4.TRS(origen + rig.Raiz.rotation * (pos * H), rig.Raiz.rotation * Quaternion.Euler(giro), Vector3.one);
            var aHueso = hueso.worldToLocalMatrix * mundo;
            var claveDeLote = (h, prop, brilla);
            if (!lotes.TryGetValue(claveDeLote, out var l)) lotes[claveDeLote] = l = new Lote();
            var v = malla.vertices; var n = malla.normals; var t = malla.triangles;
            int b = l.v.Count;
            var uv = Paleta.Uv(c);
            var normal = aHueso.inverse.transpose;
            for (int i = 0; i < v.Length; i++)
            {
                l.v.Add(aHueso.MultiplyPoint3x4(v[i]));
                l.n.Add(normal.MultiplyVector(n[i]).normalized);
                l.uv.Add(uv);
            }
            bool espejo = aHueso.determinant < 0f;
            for (int i = 0; i < t.Length; i += 3)
            {
                l.t.Add(b + t[i]); l.t.Add(b + t[espejo ? i + 2 : i + 1]); l.t.Add(b + t[espejo ? i + 1 : i + 2]);
            }
            Triangulos += t.Length / 3;
        }

        static readonly Dictionary<string, Mesh> mallas = new Dictionary<string, Mesh>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => mallas.Clear();

        // Crea los objetos (uno por hueso, prop y material). Se llama una vez al terminar de equipar.
        public void Cerrar()
        {
            foreach (var par in lotes)
            {
                var (h, p, brilla) = par.Key; var l = par.Value;
                string id = clave + "/" + h + "/" + p + (brilla ? "/e" : "");
                if (!mallas.TryGetValue(id, out var m) || m == null)
                {
                    m = new Mesh { name = id };
                    m.SetVertices(l.v); m.SetNormals(l.n); m.SetUVs(0, l.uv); m.SetTriangles(l.t, 0); m.RecalculateBounds();
                    mallas[id] = m;
                }
                var go = new GameObject("Equipo_" + h + (p > 0 ? "_" + p : ""));
                go.transform.SetParent(HuesoDe(h), false);
                go.AddComponent<MeshFilter>().sharedMesh = m;
                var r = go.AddComponent<MeshRenderer>();
                r.sharedMaterial = brilla ? Paleta.Emisivo : Paleta.Mate;
                if (brilla) r.shadowCastingMode = ShadowCastingMode.Off;
                if (p > 0) go.SetActive(false);
                Partes.Add((go, p, m));
            }
            lotes.Clear();
        }

        public void Mostrar(uint mascara)
        {
            for (int i = 0; i < Partes.Count; i++)
            {
                var (go, p, _) = Partes[i];
                if (p == 0 || go == null) continue;
                bool ver = (mascara & (1u << p)) != 0;
                if (go.activeSelf != ver) go.SetActive(ver);
            }
        }

        public void Destruir()
        {
            foreach (var (go, _, _) in Partes)
                if (go != null) { if (Application.isPlaying) Object.Destroy(go); else Object.DestroyImmediate(go); }
            Partes.Clear();
        }
    }

    // La paleta compartida: una textura de una fila y dos materiales para todo el equipo de la tropa.
    public static class Paleta
    {
        static readonly Color32[] colores =
        {
            new Color32(84, 92, 52, 255), new Color32(48, 54, 32, 255), new Color32(196, 170, 120, 255), new Color32(150, 130, 90, 255),
            new Color32(120, 124, 130, 255), new Color32(62, 66, 72, 255), new Color32(22, 22, 24, 255), new Color32(150, 158, 170, 255),
            new Color32(122, 82, 46, 255), new Color32(96, 60, 36, 255), new Color32(232, 232, 228, 255), new Color32(190, 38, 30, 255),
            new Color32(236, 118, 24, 255), new Color32(240, 200, 36, 255), new Color32(60, 140, 58, 255), new Color32(44, 84, 160, 255),
            new Color32(96, 190, 220, 255), new Color32(110, 116, 88, 255), new Color32(214, 226, 236, 255), new Color32(34, 34, 38, 255),
            new Color32(214, 160, 124, 255), new Color32(198, 154, 58, 255), new Color32(130, 70, 190, 255), new Color32(84, 58, 40, 255),
        };

        static Texture2D textura;
        static Material mate, emisivo;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { textura = null; mate = null; emisivo = null; }

        public static Vector2 Uv(Tinta t) => new Vector2(((int)t + 0.5f) / colores.Length, 0.5f);

        static Texture2D Textura()
        {
            if (textura != null) return textura;
            textura = new Texture2D(colores.Length, 1, TextureFormat.RGBA32, false) { name = "TropaPaleta", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            textura.SetPixels32(colores);
            textura.Apply();
            return textura;
        }

        static Material Nuevo(string shader, string nombre)
        {
            var s = Shader.Find(shader); if (s == null) s = Shader.Find("Universal Render Pipeline/Lit"); if (s == null) s = Shader.Find("Standard");
            var m = new Material(s) { name = nombre };
            if (m.HasProperty("_BaseMap")) m.SetTexture("_BaseMap", Textura());
            m.mainTexture = Textura();
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", 0.18f);
            m.enableInstancing = true;
            return m;
        }

        public static Material Mate => mate != null ? mate : (mate = Nuevo("Universal Render Pipeline/Lit", "MAT_Tropa_Equipo"));
        public static Material Emisivo => emisivo != null ? emisivo : (emisivo = Nuevo("Universal Render Pipeline/Unlit", "MAT_Tropa_Luces"));
    }
}
