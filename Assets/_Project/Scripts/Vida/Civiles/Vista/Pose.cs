using UnityEngine;

namespace SP.Vida.Gente
{
    // Descripcion de una postura. Los clips escriben aca y CuerpoCivil.Aplicar resuelve huesos e IK.
    // Espacio del cuerpo: origen en el piso entre los pies, +Z al frente, +X a la derecha. Las posiciones (manos, objeto, pies) van en
    // FRACCION DEL ALTO del civil: (0, 0.5, 0.2) es a la altura de la cadera, 20 % del alto hacia adelante. Los angulos en grados.
    public sealed class Pose
    {
        // cadera
        public float bajar;          // 0..1 del largo de pierna: cuanto desciende la cadera (0.45 = en cuclillas)
        public float caderaX, caderaZ;   // fraccion del alto
        public float caderaGiro;
        // tronco y cabeza
        public float inclinar;       // + hacia adelante
        public float ladear;         // + hacia la derecha
        public float girar;          // + hacia la derecha
        public float cabezaX;        // + mira hacia abajo
        public float cabezaY;        // + mira a la derecha
        // pies: desplazamiento desde la posicion neutra (x lateral, y elevacion, z avance), en fraccion del alto
        public Vector3 pieI, pieD;
        // brazos. Si ik es false se usan angulos: adelante (+ sube hacia el frente, 90 = horizontal, 180 = arriba),
        // abrir (+ separa del cuerpo) y codo (+ flexion). Si ik es true la mano va al punto 'mano' (fraccion del alto, espacio del cuerpo).
        public bool ikI, ikD;
        public Vector3 manoI, manoD;
        public float adelanteI, adelanteD, abrirI = 6f, abrirD = 6f, codoI = 8f, codoD = 8f;
        public Vector3 poloI = new Vector3(-0.6f, -0.4f, -1f), poloD = new Vector3(0.6f, -0.4f, -1f);   // hacia donde sale el codo (IK)
        // objeto de oficio (hueso extra)
        public bool objeto = true;       // false = no tocar: queda donde dice 'porte'
        public Vector3 objetoPos;        // origen del objeto (punto de agarre principal), fraccion del alto
        public Vector3 objetoGiro;       // euler en espacio del cuerpo
        public bool objetoEnManoD, objetoEnManoI;   // el objeto sigue a la mano (despues del brazo); objetoPos = desplazamiento en la mano
        public bool agarraI, agarraD;    // la mano va por IK al agarre del objeto (CuerpoCivil.AgarreI / AgarreD)
        public float recto;              // 0..1: cuanto se endereza el encorvado (acostado)
        public bool libre;                // manos libres aunque el porte pida agarrar
        public float suelta;             // lo usan las reacciones: cuanto ya cayo el objeto al piso
        // puesto de trabajo (yunque, mesa, pozo...): solo visible mientras un clip lo pida
        public bool puesto;
        // cuerpo entero (tirarse, caer): giro alrededor de los pies y altura extra en metros/alto
        public float cuerpoX, cuerpoZ, cuerpoY, cuerpoAvance;

        public void Reiniciar()
        {
            bajar = caderaX = caderaZ = caderaGiro = inclinar = ladear = girar = cabezaX = cabezaY = 0f;
            pieI = pieD = manoI = manoD = objetoPos = objetoGiro = Vector3.zero;
            ikI = ikD = false; adelanteI = adelanteD = 0f; abrirI = abrirD = 6f; codoI = codoD = 8f;
            poloI = new Vector3(-0.6f, -0.4f, -1f); poloD = new Vector3(0.6f, -0.4f, -1f);
            objeto = false; objetoEnManoD = objetoEnManoI = agarraI = agarraD = puesto = false;
            cuerpoX = cuerpoZ = cuerpoY = cuerpoAvance = suelta = recto = 0f; libre = false;
        }

        // -------- ayudas para escribir rutinas
        // Onda 0..1..0 suave de periodo 'T' segundos.
        public static float Vaiven(float t, float T, float fase = 0f) => 0.5f - 0.5f * Mathf.Cos((t / T + fase) * Mathf.PI * 2f);
        // Seno -1..1 de periodo T.
        public static float Onda(float t, float T, float fase = 0f) => Mathf.Sin((t / T + fase) * Mathf.PI * 2f);
        // Rampa suave de 0 a 1 entre a y b (en segundos o en fraccion de ciclo).
        public static float Rampa(float x, float a, float b) { float k = Mathf.Clamp01((x - a) / Mathf.Max(1e-4f, b - a)); return k * k * (3f - 2f * k); }
        // Posicion dentro del ciclo de periodo T, 0..1.
        public static float Ciclo(float t, float T) => Mathf.Repeat(t / T, 1f);

        public void ManoI(float x, float y, float z) { ikI = true; manoI = new Vector3(x, y, z); }
        public void ManoD(float x, float y, float z) { ikD = true; manoD = new Vector3(x, y, z); }
        public void Objeto(Vector3 pos, Vector3 giro) { objeto = true; objetoPos = pos; objetoGiro = giro; }
        // Sentado sobre un asiento a 'alto' (fraccion del alto) con las piernas al frente.
        public void Sentado(float bajada = 0.45f, float piesAdelante = 0.18f) { bajar = bajada; pieI.z += piesAdelante; pieD.z += piesAdelante; caderaZ -= 0.02f; }
        // Rodilla derecha al piso.
        public void Arrodillado() { bajar = 0.45f; pieD.z -= 0.2f; pieD.y += 0.03f; pieI.z += 0.12f; }
    }
}
