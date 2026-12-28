using System;
using UnityEngine;
using SP.Actors;
using SP.Core;
using SP.Enemigos;

namespace SP.Tropa
{
    // Los nodos que mueve quien anima por codigo (CuerpoBipedo, Fogonero, Mortero). Cadera null = cuelga del torso.
    public struct NodosDePose
    {
        public Transform Raiz, Cadera, Torso, Cabeza;
        public PataDeDosHuesos PiernaI, PiernaD, BrazoI, BrazoD;

        public static NodosDePose De(CuerpoBipedo c) => new NodosDePose
        {
            Raiz = c.Raiz, Cadera = c.Cadera, Torso = c.Torso, Cabeza = c.Cabeza, PiernaI = c.Patas[0], PiernaD = c.Patas[1], BrazoI = c.Brazos[0], BrazoD = c.Brazos[1],
        };
    }

    // Adaptador: pone el soldado original (esqueleto, malla y trimsheet de siempre) sobre un cuerpo animado por codigo. Las poses las sigue
    // decidiendo quien las decidia; el equipo colgado de sus nodos queda donde estaba.
    public sealed class PielDeSoldado : MonoBehaviour
    {
        public const string Ruta = "Soldados/P_CuerpoDeSoldado";
        const float AlturaDeLaCadera = CuerpoBipedo.AlturaDeCadera;

        sealed class Miembro
        {
            public Transform A, B, C;
            public Quaternion A0, B0, C0;       // pose de referencia (local)
            public PataDeDosHuesos Guia;
            public Transform Piso;              // piernas: la raiz, cuyo plano es el piso
            public float Tobillo;               // alto del tobillo con la suela apoyada
            public Vector3 Punta;               // piernas: hacia donde mira el pie, visto desde su hueso (cero en los brazos)

            public Miembro(Transform a, Transform b, Transform c, PataDeDosHuesos guia)
            { A = a; B = b; C = c; Guia = guia; A0 = a.localRotation; B0 = b.localRotation; C0 = c.localRotation; }

            // La punta va a la punta de la guia y el codo o la rodilla, hacia la suya. Siempre desde la referencia: no acumula giro.
            public void Seguir()
            {
                if (Guia == null) return;
                A.localRotation = A0; B.localRotation = B0; C.localRotation = C0;
                Vector3 o = A.position, meta = Guia.Pie.position;
                float alto = Piso != null ? Piso.InverseTransformPoint(meta).y : 0f;
                if (Piso != null && alto < Tobillo) meta += Piso.up * (Tobillo - alto);   // el tobillo del modelo es mas alto que el de caja
                float ab = Vector3.Distance(o, B.position), bc = Vector3.Distance(B.position, C.position);
                var eje = meta - o;
                float d = Mathf.Clamp(eje.magnitude, Mathf.Abs(ab - bc) + 0.001f, ab + bc - 0.001f);
                if (eje.sqrMagnitude < 1e-6f) return;
                eje.Normalize();
                var lado = Vector3.ProjectOnPlane(Guia.Rodilla.position - Vector3.Lerp(Guia.Cadera.position, meta, 0.5f), eje);
                if (lado.sqrMagnitude < 1e-6f) lado = Vector3.ProjectOnPlane(-Guia.Cadera.forward, eje);
                float x = (ab * ab - bc * bc + d * d) / (2f * d);
                var codo = o + eje * x + lado.normalized * Mathf.Sqrt(Mathf.Max(0f, ab * ab - x * x));
                A.rotation = Quaternion.FromToRotation(B.position - A.position, codo - A.position) * A.rotation;
                B.rotation = Quaternion.FromToRotation(C.position - B.position, o + eje * d - B.position) * B.rotation;
                if (Punta == Vector3.zero) return;
                // Arrodillado la canilla va acostada: el pie se estira con ella en vez de clavarse en el piso.
                var canilla = (C.position - B.position).normalized;
                float acostada = Mathf.InverseLerp(-0.6f, -0.1f, canilla.y);
                var mira = C.rotation * Punta;
                if (acostada <= 0f)
                {
                    // Apoyado: la suela va plana aunque la canilla se incline; al levantar el pie, vuelve a acompanarla.
                    if (Piso == null) return;
                    float apoyo = Mathf.InverseLerp(Tobillo + 0.14f, Tobillo + 0.02f, alto);
                    var plana = Vector3.ProjectOnPlane(mira, Piso.up);
                    if (apoyo > 0f && plana.sqrMagnitude > 0.01f) C.rotation = Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(mira, plana), apoyo) * C.rotation;
                    return;
                }
                C.rotation = Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(mira, canilla), acostada) * C.rotation;
            }
        }

        NodosDePose nodos;
        Transform cadera, columna, cabeza;
        Quaternion caderaDe, columnaDe, cabezaDe;   // giro del hueso visto desde su nodo
        Miembro[] miembros;
        public SkinnedMeshRenderer Malla { get; private set; }

        // tapar: piezas de caja que hacian de cuerpo y ya no se ven.
        public static PielDeSoldado Vestir(NodosDePose nodos, ClaseDeTropa clase, Material material, params string[] tapar)
        {
            var prefab = RecursosCache.Cargar<GameObject>(Ruta);
            var ficha = CatalogoDeTropa.De(clase);
            var malla = RecursosCache.Cargar<Mesh>("Soldados/Mesh_" + ficha.Malla);
            if (prefab == null || malla == null || nodos.Torso == null) return null;
            var go = Instantiate(prefab, nodos.Raiz, false);
            go.name = "PielDeSoldado";
            var piel = go.AddComponent<PielDeSoldado>();
            if (!piel.Atar(nodos, malla, material)) { if (Application.isPlaying) Destroy(go); else DestroyImmediate(go); return null; }
            foreach (var r in nodos.Raiz.GetComponentsInChildren<MeshRenderer>(true))
                if (Array.IndexOf(PiezasDeCuerpo, r.name) >= 0 || Array.IndexOf(tapar, r.name) >= 0) r.enabled = false;
            piel.Seguir();
            return piel;
        }

        static readonly string[] PiezasDeCuerpo = { "Muslo", "Canilla", "Bota", "Hombro", "Antebrazo", "Mano", "Brazo", "Pierna" };

        bool Atar(NodosDePose n, Mesh malla, Material material)
        {
            var anim = GetComponentInChildren<Animator>(true);
            Malla = GetComponentInChildren<SkinnedMeshRenderer>(true);
            if (anim == null || Malla == null || !anim.isHuman) return false;
            nodos = n;
            Transform H(HumanBodyBones b) => anim.GetBoneTransform(b);
            cadera = H(HumanBodyBones.Hips); columna = H(HumanBodyBones.Spine); cabeza = H(HumanBodyBones.Head);
            // Misma altura de cadera que el cuerpo por codigo: los pies caen en el piso y el equipo en su lugar.
            float alto = transform.InverseTransformPoint(cadera.position).y;
            if (alto > 0.1f) transform.localScale = Vector3.one * (AlturaDeLaCadera / alto);
            var frente = Quaternion.Inverse(transform.rotation);
            caderaDe = frente * cadera.rotation; columnaDe = frente * columna.rotation; cabezaDe = frente * cabeza.rotation;
            miembros = new[]
            {
                new Miembro(H(HumanBodyBones.LeftUpperLeg), H(HumanBodyBones.LeftLowerLeg), H(HumanBodyBones.LeftFoot), n.PiernaI),
                new Miembro(H(HumanBodyBones.RightUpperLeg), H(HumanBodyBones.RightLowerLeg), H(HumanBodyBones.RightFoot), n.PiernaD),
                new Miembro(H(HumanBodyBones.LeftUpperArm), H(HumanBodyBones.LeftLowerArm), H(HumanBodyBones.LeftHand), n.BrazoI),
                new Miembro(H(HumanBodyBones.RightUpperArm), H(HumanBodyBones.RightLowerArm), H(HumanBodyBones.RightHand), n.BrazoD),
            };
            for (int i = 0; i < 2; i++)
            {
                miembros[i].Punta = Quaternion.Inverse(miembros[i].C.rotation) * transform.forward;
                miembros[i].Piso = n.Raiz;
                miembros[i].Tobillo = n.Raiz.InverseTransformPoint(miembros[i].C.position).y;
            }
            Malla.sharedMesh = malla;
            if (material != null) Malla.sharedMaterial = material;
            Malla.localBounds = malla.bounds;
            Malla.updateWhenOffscreen = false;
            anim.enabled = false;   // manda la pose por codigo
            return true;
        }

        // Falso si va sentado o colgado: ahi el plano de la raiz no es el piso.
        public bool Pisa { set { for (int i = 0; i < 2; i++) miembros[i].Piso = value ? nodos.Raiz : null; } }

        void LateUpdate() => Seguir();

        public void Seguir()
        {
            if (miembros == null || nodos.Torso == null) return;
            var pelvis = nodos.Cadera != null ? nodos.Cadera : nodos.Torso;
            cadera.SetPositionAndRotation(pelvis.position, pelvis.rotation * caderaDe);
            columna.rotation = nodos.Torso.rotation * columnaDe;
            if (nodos.Cabeza != null) cabeza.rotation = nodos.Cabeza.rotation * cabezaDe;
            for (int i = 0; i < miembros.Length; i++) miembros[i].Seguir();
        }
    }
}
