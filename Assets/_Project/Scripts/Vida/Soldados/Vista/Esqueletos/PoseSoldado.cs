using UnityEngine;

namespace SP.Vida.Tropa
{
    // Ajuste de pose sobre lo que puso el Animator. Todo en el espacio del soldado (x derecha, y arriba, z adelante), las
    // distancias en fracciones del alto del cuerpo (H) y los angulos en grados. El valor por omision (todo 0) no cambia nada.
    public struct PoseSoldado
    {
        public float caida;                       // baja la cadera (los pies quedan plantados por IK)
        public float lado, avance;                // corre la cadera
        public float cabeceo, giro, rolido;       // cuerpo entero alrededor del apoyo (cuerpo a tierra: cabeceo 90)
        public float torsoX, torsoY, torsoZ;      // torso: inclinar adelante, girar, ladear
        public float cabezaX, cabezaY;
        public Mano manoD, manoI;
        public Pie pieD, pieI;
        public uint mostrar;                      // bits de props que se ven en esta pose

        public struct Mano
        {
            public Vector3 pos;                   // desde el centro del pecho, girado con el torso, en H
            public float peso;
            public void Poner(float x, float y, float z, float w = 1f) { pos = new Vector3(x, y, z); peso = w; }
        }

        public struct Pie
        {
            public Vector3 pos;                   // desde el punto del piso bajo el soldado, en H (y = altura del tobillo sobre el piso)
            public float peso;
            public void Poner(float x, float y, float z, float w = 1f) { pos = new Vector3(x, y, z); peso = w; }
        }

        // Mezcla lineal hacia otra pose (para encadenar fases de un clip).
        public static PoseSoldado Mezcla(in PoseSoldado a, in PoseSoldado b, float k)
        {
            k = Mathf.Clamp01(k);
            var r = new PoseSoldado
            {
                caida = Mathf.Lerp(a.caida, b.caida, k), lado = Mathf.Lerp(a.lado, b.lado, k), avance = Mathf.Lerp(a.avance, b.avance, k),
                cabeceo = Mathf.LerpAngle(a.cabeceo, b.cabeceo, k), giro = Mathf.LerpAngle(a.giro, b.giro, k), rolido = Mathf.LerpAngle(a.rolido, b.rolido, k),
                torsoX = Mathf.Lerp(a.torsoX, b.torsoX, k), torsoY = Mathf.Lerp(a.torsoY, b.torsoY, k), torsoZ = Mathf.Lerp(a.torsoZ, b.torsoZ, k),
                cabezaX = Mathf.Lerp(a.cabezaX, b.cabezaX, k), cabezaY = Mathf.Lerp(a.cabezaY, b.cabezaY, k),
                mostrar = k < 0.5f ? a.mostrar : b.mostrar,
            };
            r.manoD = Mano2(a.manoD, b.manoD, k); r.manoI = Mano2(a.manoI, b.manoI, k);
            r.pieD = Pie2(a.pieD, b.pieD, k); r.pieI = Pie2(a.pieI, b.pieI, k);
            return r;
        }

        static Mano Mano2(Mano a, Mano b, float k)
        {
            var pa = a.peso > 0f ? a.pos : b.pos; var pb = b.peso > 0f ? b.pos : a.pos;
            return new Mano { pos = Vector3.Lerp(pa, pb, k), peso = Mathf.Lerp(a.peso, b.peso, k) };
        }

        static Pie Pie2(Pie a, Pie b, float k)
        {
            var pa = a.peso > 0f ? a.pos : b.pos; var pb = b.peso > 0f ? b.pos : a.pos;
            return new Pie { pos = Vector3.Lerp(pa, pb, k), peso = Mathf.Lerp(a.peso, b.peso, k) };
        }

        // Curvas de uso comun al escribir clips.
        public static float Suave(float k) { k = Mathf.Clamp01(k); return k * k * (3f - 2f * k); }
        public static float Onda(float t, float hz) => Mathf.Sin(t * hz * Mathf.PI * 2f);
        public static float Onda01(float t, float hz) => 0.5f - 0.5f * Mathf.Cos(t * hz * Mathf.PI * 2f);
        // Tramo [a,b] de una fase 0..1, ya suavizado.
        public static float Tramo(float u, float a, float b) => Suave((u - a) / Mathf.Max(1e-4f, b - a));
    }
}
