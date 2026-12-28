using System.Collections.Generic;
using UnityEngine;
using SP.Core;
using SP.Enemigos;

namespace SP.Tropa
{
    public enum PoseHorneada { Quieto, Paso0, Paso1, Paso2, Paso3, Paso4, Paso5, Golpe, Sentado, Apuntando }

    // El soldado original congelado en unas pocas poses, como malla comun y compartida: sirve donde hay muchos y chicos (tropa del MOBA) o
    // quietos (tripulantes). Se hornea una vez por clase y pose.
    public static class HornoDeSoldados
    {
        public const int Pasos = 6;
        static readonly Dictionary<(ClaseDeTropa, PoseHorneada), Mesh> mallas = new Dictionary<(ClaseDeTropa, PoseHorneada), Mesh>();
        static readonly Dictionary<Color, Material> materiales = new Dictionary<Color, Material>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { mallas.Clear(); materiales.Clear(); }

        // El trimsheet de siempre con el color de bando que pida el modo.
        public static Material Uniforme(Color tinte)
        {
            if (materiales.TryGetValue(tinte, out var m) && m != null) return m;
            var origen = RecursosCache.Cargar<Material>("Soldados/MAT_Trimsheet_Aliado");
            if (origen == null) return KitDeEnemigo.Material("uniforme_" + ColorUtility.ToHtmlStringRGB(tinte), tinte);
            m = new Material(origen) { name = "MAT_Uniforme_" + ColorUtility.ToHtmlStringRGB(tinte) };
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", tinte);
            if (m.HasProperty("_Color")) m.SetColor("_Color", tinte);
            return materiales[tinte] = m;
        }

        // Pies en el origen, frente +Z, 1,8 m. Null si falta el modelo.
        public static Mesh Malla(ClaseDeTropa clase, PoseHorneada pose)
        {
            if (mallas.TryGetValue((clase, pose), out var ya) && ya != null) return ya;
            var raiz = new GameObject("Horno").transform;
            try
            {
                var c = new CuerpoBipedo(raiz, KitDeEnemigo.Oliva, KitDeEnemigo.Oliva, KitDeEnemigo.Oliva, KitDeEnemigo.Oliva, 0.15f);
                Posar(c, pose);
                var piel = PielDeSoldado.Vestir(NodosDePose.De(c), clase, null);
                if (piel == null) return null;
                piel.Pisa = pose != PoseHorneada.Sentado;
                piel.Seguir();
                var m = new Mesh { name = "Horneada_" + clase + "_" + pose, hideFlags = HideFlags.HideAndDontSave };
                piel.Malla.BakeMesh(m, true);
                var t = raiz.worldToLocalMatrix * piel.Malla.transform.localToWorldMatrix;
                var v = m.vertices; var n = m.normals;
                for (int i = 0; i < v.Length; i++) v[i] = t.MultiplyPoint3x4(v[i]);
                for (int i = 0; i < n.Length; i++) n[i] = t.MultiplyVector(n[i]).normalized;
                m.vertices = v; m.normals = n;
                m.RecalculateBounds();
                return mallas[(clase, pose)] = m;
            }
            finally { if (Application.isPlaying) { raiz.gameObject.SetActive(false); Object.Destroy(raiz.gameObject); } else Object.DestroyImmediate(raiz.gameObject); }
        }

        static void Posar(CuerpoBipedo c, PoseHorneada pose)
        {
            c.Brazos[1].Pose(-55f, -60f); c.Brazos[0].Pose(-75f, -35f);   // arma cruzada al frente
            if (pose == PoseHorneada.Sentado)
            {
                c.Cadera.localPosition = new Vector3(0f, 0.1f, 0f);
                for (int i = 0; i < 2; i++) c.Patas[i].Pose(-85f, 80f);
                return;
            }
            if (pose == PoseHorneada.Golpe) { c.Torso.localRotation = Quaternion.Euler(18f, -12f, 0f); c.Brazos[1].Pose(-95f, -8f); c.Brazos[0].Pose(-85f, -30f); }
            if (pose == PoseHorneada.Apuntando) { c.Brazos[1].Pose(-80f, -35f); c.Brazos[0].Pose(-92f, -12f); }
            if (pose < PoseHorneada.Paso0 || pose > PoseHorneada.Paso5) return;
            float fase = (pose - PoseHorneada.Paso0) / (float)Pasos;
            float alto = CuerpoBipedo.AlturaDeCadera - Mathf.Abs(Mathf.Sin(fase * Mathf.PI * 2f)) * 0.04f;
            c.Cadera.localPosition = new Vector3(0f, alto, 0f);
            for (int i = 0; i < 2; i++)
            {
                var p = AnimacionProcedural.Paso(fase + i * 0.5f, CuerpoBipedo.Zancada, 0.16f);
                c.Patas[i].Apoyar(p.x, -(alto - 0.05f) + p.y);
            }
        }
    }
}
