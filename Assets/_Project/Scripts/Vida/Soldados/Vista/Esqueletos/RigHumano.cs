using System.Collections.Generic;
using UnityEngine;
using SP.Actors;

namespace SP.Vida.Tropa
{
    // El esqueleto humanoide de un soldado anfitrion: huesos, medidas, proporciones propias del tipo y aplicacion de poses.
    // No decide nada: recibe una PoseSoldado y la pone sobre lo que dejo el Animator. No asigna memoria al posar.
    public sealed class RigHumano
    {
        public readonly Transform Raiz;                 // transform del soldado (pivote a PivoteSobrePiso del piso)
        public readonly Animator Anim;
        public readonly Transform Cadera, Columna, Pecho, Cuello, Cabeza;
        public readonly Transform HombroD, HombroI, BrazoD, BrazoI, AnteD, AnteI, ManoD, ManoI;
        public readonly Transform MusloD, MusloI, PiernaD, PiernaI, PieD, PieI;
        public float Alto { get; private set; } = 1.8f;
        public float AlturaDeTobillo { get; private set; } = 0.08f;
        public bool Valido { get; private set; }

        public readonly List<Transform> Huesos = new List<Transform>(24);
        public readonly List<Transform> Apoyos = new List<Transform>(2);

        public float Piso => Raiz.position.y - SoldierMotor.PivoteSobrePiso;

        public RigHumano(Transform raiz, Animator anim)
        {
            Raiz = raiz; Anim = anim;
            if (anim == null || !anim.isHuman) return;
            Transform B(HumanBodyBones h) => anim.GetBoneTransform(h);
            Cadera = B(HumanBodyBones.Hips); Columna = B(HumanBodyBones.Spine);
            Pecho = B(HumanBodyBones.UpperChest); if (Pecho == null) Pecho = B(HumanBodyBones.Chest); if (Pecho == null) Pecho = Columna;
            Cabeza = B(HumanBodyBones.Head); Cuello = B(HumanBodyBones.Neck); if (Cuello == null) Cuello = Cabeza;
            BrazoD = B(HumanBodyBones.RightUpperArm); BrazoI = B(HumanBodyBones.LeftUpperArm);
            HombroD = B(HumanBodyBones.RightShoulder); HombroI = B(HumanBodyBones.LeftShoulder);
            AnteD = B(HumanBodyBones.RightLowerArm); AnteI = B(HumanBodyBones.LeftLowerArm);
            ManoD = B(HumanBodyBones.RightHand); ManoI = B(HumanBodyBones.LeftHand);
            MusloD = B(HumanBodyBones.RightUpperLeg); MusloI = B(HumanBodyBones.LeftUpperLeg);
            PiernaD = B(HumanBodyBones.RightLowerLeg); PiernaI = B(HumanBodyBones.LeftLowerLeg);
            PieD = B(HumanBodyBones.RightFoot); PieI = B(HumanBodyBones.LeftFoot);
            Valido = Cadera && Columna && Cabeza && BrazoD && BrazoI && AnteD && AnteI && ManoD && ManoI && MusloD && MusloI && PiernaD && PiernaI && PieD && PieI;
            if (!Valido) return;
            foreach (var t in new[] { Cadera, Columna, Pecho, Cuello, Cabeza, BrazoD, AnteD, ManoD, BrazoI, AnteI, ManoI, MusloD, PiernaD, PieD, MusloI, PiernaI, PieI })
                if (!Huesos.Contains(t)) Huesos.Add(t);
            Apoyos.Add(PieD); Apoyos.Add(PieI);
            Medir();
        }

        public void Medir()
        {
            float tobillo = Mathf.Min(PieD.position.y, PieI.position.y);
            // El tobillo queda ~7,5 cm sobre la suela. No se mide contra el piso: al armar el cuerpo el juego todavia no lo apoyo.
            AlturaDeTobillo = 0.075f;
            // La coronilla queda aprox. 0,13 m (escalado) sobre el hueso de la cabeza.
            Alto = Mathf.Max(1f, Cabeza.position.y + 0.14f * Cabeza.lossyScale.y - (tobillo - AlturaDeTobillo));
        }

        // Proporciones del tipo como multiplicadores sobre el cuerpo base (1 = igual). Se llama UNA vez, con el rig en reposo.
        public void Proporcionar(FichaDeSoldado f)
        {
            if (!Valido) return;
            float pierna = f.P(Prop.Pierna) / CuerpoBase.Valor(Prop.Pierna), torso = f.P(Prop.Torso) / CuerpoBase.Valor(Prop.Torso);
            float brazo = f.P(Prop.Brazo) / CuerpoBase.Valor(Prop.Brazo), cuello = f.P(Prop.Cuello) / CuerpoBase.Valor(Prop.Cuello);
            float cabeza = f.P(Prop.Cabeza) / CuerpoBase.Valor(Prop.Cabeza), hombros = f.P(Prop.Hombros) / CuerpoBase.Valor(Prop.Hombros);
            float cadera = f.P(Prop.Cadera) / CuerpoBase.Valor(Prop.Cadera);
            Escalar(MusloD, pierna); Escalar(MusloI, pierna);
            Escalar(Columna, torso);
            Separar(MusloD, cadera); Separar(MusloI, cadera);
            // Ancho de hombros: se separan las raices de los brazos (o la clavicula) sin deformar mallas con escalas no uniformes.
            var hd = HombroD != null ? HombroD : BrazoD; var hi = HombroI != null ? HombroI : BrazoI;
            Escalar(hd, hombros / torso); Escalar(hi, hombros / torso);
            Escalar(BrazoD, brazo / hombros); Escalar(BrazoI, brazo / hombros);
            if (Cuello != Cabeza) { Escalar(Cuello, cuello / torso); Escalar(Cabeza, cabeza / cuello); }
            else Escalar(Cabeza, cabeza / torso);
            Medir();
        }

        static void Escalar(Transform t, float k) { if (t != null) t.localScale *= k; }
        static void Separar(Transform t, float k) { if (t != null) t.localPosition = new Vector3(t.localPosition.x * k, t.localPosition.y * k, t.localPosition.z * k); }

        // ------------------------------------------------------------------ aplicar
        public void Aplicar(in PoseSoldado p, float peso)
        {
            if (!Valido || peso <= 0.001f) return;
            float h = Alto;
            var der = Raiz.right; var arr = Vector3.up; var ade = Raiz.forward;
            var suelo = new Vector3(Raiz.position.x, Piso, Raiz.position.z);

            Vector3 pD = PieD.position, pI = PieI.position;
            Quaternion rD = PieD.rotation, rI = PieI.rotation;
            bool moverCadera = p.caida != 0f || p.lado != 0f || p.avance != 0f;
            if (moverCadera) Cadera.position += (der * p.lado - arr * p.caida + ade * p.avance) * (h * peso);

            bool entero = p.cabeceo != 0f || p.giro != 0f || p.rolido != 0f;
            if (entero)
            {
                var q = Quaternion.AngleAxis(p.giro * peso, arr) * Quaternion.AngleAxis(p.cabeceo * peso, der) * Quaternion.AngleAxis(p.rolido * peso, -ade);
                Cadera.position = suelo + (Quaternion.AngleAxis(p.giro * peso, arr) * (Cadera.position - suelo));
                Cadera.rotation = q * Cadera.rotation;
                // Tumbado: la cadera baja hasta apoyar (si no, el cuerpo quedaria flotando a la altura de parado).
                float tumbado = Mathf.Clamp01(Mathf.Max(Mathf.Abs(p.cabeceo), Mathf.Abs(p.rolido)) * peso / 90f);
                if (tumbado > 0f)
                {
                    var c = Cadera.position;
                    c.y = Mathf.Lerp(c.y, Piso + 0.085f * h, tumbado);
                    Cadera.position = c;
                }
            }

            var piernaLibre = entero && Mathf.Max(Mathf.Abs(p.cabeceo), Mathf.Abs(p.rolido)) > 45f;
            if (p.torsoX != 0f || p.torsoY != 0f || p.torsoZ != 0f)
            {
                var q = Quaternion.AngleAxis(p.torsoY * 0.5f * peso, arr) * Quaternion.AngleAxis(p.torsoX * 0.5f * peso, der) * Quaternion.AngleAxis(p.torsoZ * 0.5f * peso, -ade);
                Columna.rotation = q * Columna.rotation;
                if (Pecho != Columna) Pecho.rotation = q * Pecho.rotation; else Columna.rotation = q * Columna.rotation;
            }
            if (p.cabezaX != 0f || p.cabezaY != 0f)
                Cabeza.rotation = Quaternion.AngleAxis(p.cabezaY * peso, arr) * Quaternion.AngleAxis(p.cabezaX * peso, der) * Cabeza.rotation;

            if (p.manoD.peso > 0f || p.manoI.peso > 0f)
            {
                var pecho = (BrazoD.position + BrazoI.position) * 0.5f;
                var marco = Quaternion.LookRotation(ade, arr) * Quaternion.Euler(p.torsoX, p.torsoY, -p.torsoZ);
                if (entero) marco = Quaternion.AngleAxis(p.giro, arr) * Quaternion.AngleAxis(p.cabeceo, der) * Quaternion.AngleAxis(p.rolido, -ade) * marco;
                if (p.manoD.peso > 0f) Ik(BrazoD, AnteD, ManoD, pecho + marco * (p.manoD.pos * h), marco * new Vector3(0.9f, -0.6f, -0.3f), p.manoD.peso * peso);
                if (p.manoI.peso > 0f) Ik(BrazoI, AnteI, ManoI, pecho + marco * (p.manoI.pos * h), marco * new Vector3(-0.9f, -0.6f, -0.3f), p.manoI.peso * peso);
            }

            if (piernaLibre) return;
            var giroPies = Quaternion.AngleAxis(p.giro * peso, arr);
            var rodillaD = giroPies * (ade + der * 0.15f); var rodillaI = giroPies * (ade - der * 0.15f);
            if (p.pieD.peso > 0f) pD = Vector3.Lerp(pD, suelo + Raiz.rotation * (p.pieD.pos * h) + arr * AlturaDeTobillo, p.pieD.peso * peso);
            if (p.pieI.peso > 0f) pI = Vector3.Lerp(pI, suelo + Raiz.rotation * (p.pieI.pos * h) + arr * AlturaDeTobillo, p.pieI.peso * peso);
            if (moverCadera || entero || p.pieD.peso > 0f) { Ik(MusloD, PiernaD, PieD, pD, rodillaD, 1f); PieD.rotation = giroPies * rD; }
            if (moverCadera || entero || p.pieI.peso > 0f) { Ik(MusloI, PiernaI, PieI, pI, rodillaI, 1f); PieI.rotation = giroPies * rI; }
        }

        // IK de dos huesos: lleva 'punta' al objetivo doblando la articulacion media hacia 'codoHacia'.
        public static void Ik(Transform raiz, Transform medio, Transform punta, Vector3 objetivo, Vector3 codoHacia, float peso)
        {
            Vector3 a = raiz.position;
            float l1 = Vector3.Distance(a, medio.position), l2 = Vector3.Distance(medio.position, punta.position);
            if (l1 < 0.01f || l2 < 0.01f) return;
            Vector3 d = objetivo - a;
            float dist = Mathf.Clamp(d.magnitude, Mathf.Abs(l1 - l2) + 0.02f * (l1 + l2), (l1 + l2) * 0.999f);
            Vector3 n = d.sqrMagnitude > 1e-6f ? d.normalized : -Vector3.up;
            float x = (l1 * l1 - l2 * l2 + dist * dist) / (2f * dist);
            float alto = Mathf.Sqrt(Mathf.Max(0f, l1 * l1 - x * x));
            Vector3 lado = Vector3.ProjectOnPlane(codoHacia, n);
            if (lado.sqrMagnitude < 1e-6f) lado = Vector3.ProjectOnPlane(Vector3.right, n);
            Vector3 codo = a + n * x + lado.normalized * alto;
            var q1 = Quaternion.FromToRotation(medio.position - a, codo - a) * raiz.rotation;
            raiz.rotation = Quaternion.Slerp(raiz.rotation, q1, peso);
            var q2 = Quaternion.FromToRotation(punta.position - medio.position, a + n * dist - medio.position) * medio.rotation;
            medio.rotation = Quaternion.Slerp(medio.rotation, q2, peso);
        }
    }
}
