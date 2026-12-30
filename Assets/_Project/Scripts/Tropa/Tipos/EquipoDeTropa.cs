using System;
using System.Collections.Generic;
using UnityEngine;
using SP.Core;
using SP.Enemigos;

namespace SP.Tropa.Tipos
{
    // Huesos del soldado original de los que cuelga equipo.
    public enum Hueso { Cabeza, Pecho, Cadera }

    // Colores del equipo: celdas de una paleta. El equipo de todos los tipos usa un solo material.
    public enum Tinta { Oliva, OlivaOscuro, Desierto, Caqui, Gris, GrisOscuro, Negro, Metal, Madera, Cuero, Blanco, Rojo, Naranja, Amarillo, Verde, Azul, Celeste, Lona, Nieve, Goma, Piel, Laton, Violeta, Marron }

    // Arma las mallas del equipo de un tipo (una por hueso). Medidas en fracciones del alto del cuerpo y en el espacio del soldado
    // (x derecha, y arriba, z adelante) respecto del hueso, con el cuerpo parado: esa pose esta guardada en Resources/Tropa/pose_de_referencia.
    public sealed class ConstructorDeEquipo
    {
        sealed class Lote
        {
            public readonly List<Vector3> V = new List<Vector3>(), N = new List<Vector3>();
            public readonly List<Vector2> Uv = new List<Vector2>(); public readonly List<int> T = new List<int>();
        }
        readonly Lote[] lotes = { new Lote(), new Lote(), new Lote() };
        float H => PoseDeReferencia.Alto;

        public void Caja(Hueso h, float x, float y, float z, Vector3 pos, Tinta c, Vector3 giro = default, float bisel = 0.006f)
            => Pieza(h, MallaProcedural.Caja(new Vector3(x, y, z) * H, bisel * H), pos, giro, c);

        // Eje en Y: (90,0,0) lo deja apuntando adelante.
        public void Cilindro(Hueso h, float radio, float largo, Vector3 pos, Tinta c, Vector3 giro = default, int lados = 8)
            => Pieza(h, MallaProcedural.Cilindro(radio * H, largo * H, lados), pos, giro, c);

        public void Cono(Hueso h, float radioBase, float radioTope, float alto, Vector3 pos, Tinta c, Vector3 giro = default, int lados = 8)
            => Pieza(h, MallaProcedural.TroncoDeCono(radioBase * H, radioTope * H, alto * H, lados), pos, giro, c);

        public void Esfera(Hueso h, float radio, Vector3 pos, Tinta c)
        {
            float r = radio * H;
            Pieza(h, MallaProcedural.Revolucion(8, new[] { new Vector2(0f, -r), new Vector2(r * 0.72f, -r * 0.7f), new Vector2(r, 0f), new Vector2(r * 0.72f, r * 0.7f), new Vector2(0f, r) }), pos, default, c);
        }

        // Barra entre dos puntos relativos al hueso.
        public void Barra(Hueso h, Vector3 a, Vector3 b, float grosor, Tinta c, int lados = 6)
        {
            var d = b - a; float largo = d.magnitude;
            Cilindro(h, grosor, largo, (a + b) * 0.5f, c, Quaternion.FromToRotation(Vector3.up, d / largo).eulerAngles, lados);
        }

        void Pieza(Hueso h, Mesh malla, Vector3 pos, Vector3 giro, Tinta c)
        {
            var aHueso = PoseDeReferencia.DeCuerpoAHueso(h) * Matrix4x4.TRS(pos * H, Quaternion.Euler(giro), Vector3.one);
            var l = lotes[(int)h];
            var v = malla.vertices; var n = malla.normals; var t = malla.triangles;
            int b = l.V.Count; var uv = Paleta.Uv(c); var normal = aHueso.inverse.transpose;
            for (int i = 0; i < v.Length; i++) { l.V.Add(aHueso.MultiplyPoint3x4(v[i])); l.N.Add(normal.MultiplyVector(n[i]).normalized); l.Uv.Add(uv); }
            bool espejo = aHueso.determinant < 0f;
            for (int i = 0; i < t.Length; i += 3) { l.T.Add(b + t[i]); l.T.Add(b + t[espejo ? i + 2 : i + 1]); l.T.Add(b + t[espejo ? i + 1 : i + 2]); }
        }

        internal Mesh[] Terminar(string nombre)
        {
            var salida = new Mesh[lotes.Length];
            for (int i = 0; i < lotes.Length; i++)
            {
                var l = lotes[i];
                if (l.V.Count == 0) continue;
                var m = new Mesh { name = "Equipo_" + nombre + "_" + (Hueso)i };
                m.SetVertices(l.V); m.SetNormals(l.N); m.SetUVs(0, l.Uv); m.SetTriangles(l.T, 0); m.RecalculateBounds();
                salida[i] = m;
            }
            return salida;
        }
    }

    // El equipo puesto en un cuerpo: hasta tres dibujos (uno por hueso) que se reusan; cambiar de tipo es cambiar la malla.
    public sealed class EquipoDeTropa
    {
        static readonly Dictionary<ClaseDeTropa, Mesh[]> mallas = new Dictionary<ClaseDeTropa, Mesh[]>();
        static readonly int huesos = Enum.GetValues(typeof(Hueso)).Length;

        readonly Transform[] cuelga = new Transform[huesos];
        readonly MeshFilter[] filtro = new MeshFilter[huesos];
        readonly MeshRenderer[] dibujo = new MeshRenderer[huesos];
        public ClaseDeTropa Vestido { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => mallas.Clear();

        public EquipoDeTropa(Animator anim)
        {
            if (anim != null && anim.isHuman) for (int i = 0; i < huesos; i++) cuelga[i] = HuesoDe(anim, (Hueso)i);
        }

        public static Transform HuesoDe(Animator anim, Hueso h)
        {
            if (h == Hueso.Cabeza) return anim.GetBoneTransform(HumanBodyBones.Head);
            if (h == Hueso.Cadera) return anim.GetBoneTransform(HumanBodyBones.Hips);
            var pecho = anim.GetBoneTransform(HumanBodyBones.UpperChest);
            if (pecho == null) pecho = anim.GetBoneTransform(HumanBodyBones.Chest);
            return pecho != null ? pecho : anim.GetBoneTransform(HumanBodyBones.Spine);
        }

        // Una vez por tipo; los modos lo piden en la carga para no armarlas en plena partida.
        public static Mesh[] MallasDe(ClaseDeTropa clase)
        {
            if (mallas.TryGetValue(clase, out var m) && Array.TrueForAll(m, x => ReferenceEquals(x, null) || x != null)) return m;
            var e = new ConstructorDeEquipo();
            PiezasDeEquipo.Armar(clase, e);
            return mallas[clase] = e.Terminar(clase.ToString());
        }

        public static void Precalentar() { foreach (var f in CatalogoDeTropa.Todas) if (f.Tipo != null) MallasDe(f.Clase); }

        public void Vestir(ClaseDeTropa clase)
        {
            Vestido = clase;
            var m = clase == ClaseDeTropa.SinDefinir ? null : MallasDe(clase);
            for (int i = 0; i < huesos; i++)
            {
                bool lleva = m != null && !ReferenceEquals(m[i], null) && cuelga[i] != null;
                if (!lleva) { if (dibujo[i] != null) dibujo[i].enabled = false; continue; }
                if (dibujo[i] == null)
                {
                    var go = new GameObject("EquipoDeTipo", typeof(MeshFilter), typeof(MeshRenderer));
                    go.transform.SetParent(cuelga[i], false);
                    go.layer = cuelga[i].gameObject.layer;
                    filtro[i] = go.GetComponent<MeshFilter>(); dibujo[i] = go.GetComponent<MeshRenderer>();
                }
                filtro[i].sharedMesh = m[i];
                dibujo[i].sharedMaterial = Paleta.Mate;   // al deshacerse un cadaver se le cambian los materiales
                dibujo[i].enabled = true;
            }
        }
    }

    // El cuerpo original parado: alto y giro de los huesos que llevan equipo. Lo escribe HornearPoseDeReferencia (editor); una prueba cuida
    // que siga igual al prefab.
    public static class PoseDeReferencia
    {
        public const string Recurso = "Tropa/pose_de_referencia";
        static Matrix4x4[] matrices;
        static float alto;
        public static float Alto { get { Leer(); return alto; } }
        public static Matrix4x4 DeCuerpoAHueso(Hueso h) { Leer(); return matrices[(int)h]; }

        static void Leer()
        {
            if (matrices != null) return;
            var texto = RecursosCache.Cargar<TextAsset>(Recurso);
            if (texto == null) throw new InvalidOperationException("falta Resources/" + Recurso);
            Interpretar(texto.text, out alto, out matrices);
        }

        public static void Interpretar(string texto, out float alto, out Matrix4x4[] matrices)
        {
            var filas = texto.Trim().Split('\n');
            alto = Numero(filas[0]);
            matrices = new Matrix4x4[filas.Length - 1];
            for (int i = 1; i < filas.Length; i++)
            {
                var c = filas[i].Trim().Split(' ');
                var m = Matrix4x4.identity;
                for (int k = 0; k < 9; k++) m[k / 3, k % 3] = Numero(c[k]);
                matrices[i - 1] = m;
            }
        }
        static float Numero(string s) => float.Parse(s, System.Globalization.CultureInfo.InvariantCulture);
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

        public static Material Mate => mate != null ? mate : (mate = Nuevo("Universal Render Pipeline/Lit", "MAT_EquipoDeTropa"));
        public static Material Emisivo => emisivo != null ? emisivo : (emisivo = Nuevo("Universal Render Pipeline/Unlit", "MAT_Tropa_Luces"));
    }
}
