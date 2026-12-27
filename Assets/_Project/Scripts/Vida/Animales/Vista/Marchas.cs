using UnityEngine;

namespace SP.Vida.Fauna
{
    // Zancada sin patinaje e IK de dos huesos, comunes a todos los esqueletos.
    public static class Marchas
    {
        public const float CadenciaMaxima = 1.5f;   // ciclos por segundo: mas rapido se ve a saltos a 30 cps

        // Ciclo (metros), recorrido del pie apoyado (metros) y fraccion de apoyo para una velocidad dada.
        public static void Ciclo(float largoPata, float velocidad, float apoyoBase, float pasoBase, out float ciclo, out float recorrido, out float apoyo)
        {
            ciclo = Mathf.Max(largoPata * pasoBase / apoyoBase, velocidad / CadenciaMaxima);
            recorrido = Mathf.Min(apoyoBase * ciclo, largoPata * 0.55f);
            ciclo = Mathf.Max(ciclo, 0.001f);
            apoyo = recorrido / ciclo;
        }

        // Posicion del pie (z adelante, y arriba, en metros) en la fase 0..1; devuelve true si esta apoyado.
        public static bool Pie(float fase, float recorrido, float apoyo, float altura, out float z, out float y)
        {
            float k = Mathf.Repeat(fase, 1f);
            if (k < apoyo) { z = recorrido * (0.5f - k / apoyo); y = 0f; return true; }
            float u = (k - apoyo) / (1f - apoyo), s = u * u * (3f - 2f * u);
            z = Mathf.Lerp(-recorrido * 0.5f, recorrido * 0.5f, s); y = Mathf.Sin(u * Mathf.PI) * altura;
            return false;
        }

        // Dos huesos que cuelgan hacia -Y en reposo: lleva la punta del segundo a 'destino' (mundo); 'polo' (mundo) dice hacia donde sale la rodilla.
        public static void Resolver(Transform uno, Transform dos, float a, float b, Vector3 destino, Vector3 polo, Quaternion cuerpo)
        {
            var origen = uno.position;
            var d = destino - origen;
            float escala = uno.lossyScale.y; if (escala < 1e-4f) escala = 1f;
            float aa = a * escala, bb = b * escala;
            float largo = Mathf.Clamp(d.magnitude, Mathf.Max(Mathf.Abs(aa - bb), (aa + bb) * 0.42f), (aa + bb) * 0.985f);
            var dir = d.sqrMagnitude > 1e-10f ? d.normalized : -(cuerpo * Vector3.up);
            // plano fijo de la pata (lo dan el cuerpo y el polo, no el destino): la rodilla no cambia de lado aunque la pata quede horizontal
            var plano = Vector3.Cross(cuerpo * Vector3.down, polo.normalized);
            if (plano.sqrMagnitude < 1e-6f) plano = cuerpo * Vector3.right;
            plano.Normalize();
            var lado = Vector3.Cross(plano, dir);
            if (lado.sqrMagnitude < 1e-8f) lado = polo;
            lado.Normalize();
            float cos = Mathf.Clamp((aa * aa + largo * largo - bb * bb) / (2f * aa * largo), -1f, 1f);
            var rodilla = origen + (dir * cos + lado * Mathf.Sqrt(1f - cos * cos)) * aa;
            // Giro estable: el eje X del hueso es la normal del plano de la pata (no salta cuando el hueso apunta hacia arriba).
            var normal = Vector3.Dot(plano, cuerpo * Vector3.right) < -0.3f ? -plano : plano;
            EnPlano(uno, rodilla - origen, normal);
            EnPlano(dos, origen + dir * largo - dos.position, normal);
        }

        static void EnPlano(Transform hueso, Vector3 hacia, Vector3 normal)
        {
            if (hacia.sqrMagnitude < 1e-12f) return;
            var arriba = -hacia.normalized;
            var frente = Vector3.Cross(normal, arriba);
            if (frente.sqrMagnitude < 1e-8f) return;
            hueso.rotation = Quaternion.LookRotation(frente, arriba);
        }

        // Hace que el -Y del hueso apunte segun 'hacia', con la torsion del cuerpo.
        public static void Apuntar(Transform hueso, Vector3 hacia, Quaternion cuerpo)
        {
            if (hacia.sqrMagnitude < 1e-12f) return;
            hueso.rotation = Quaternion.FromToRotation(cuerpo * Vector3.down, hacia.normalized) * cuerpo;
        }

        // Hace que el -Z del hueso (eslabon hacia atras) apunte segun 'hacia'.
        public static void Eslabon(Transform hueso, Vector3 hacia, Vector3 arriba)
        {
            if (hacia.sqrMagnitude < 1e-12f) return;
            hueso.rotation = Quaternion.LookRotation(-hacia.normalized, arriba);
        }

        // Curva de anticipacion (0..0.8 s), golpe (0.8..1.05) y recuperacion (1.05..1.5): prep sube 0..1, golpe 0..1.
        public static void Ataque(float t, out float prep, out float golpe)
        {
            const float aviso = CuerpoAnimal.SegundosDeAviso, fin = CuerpoAnimal.SegundosDeAtaque;
            if (t < aviso) { prep = Mathf.SmoothStep(0f, 1f, t / aviso); golpe = 0f; }
            else if (t < aviso + 0.25f) { float k = (t - aviso) / 0.25f; prep = 1f - k; golpe = Mathf.Sin(k * Mathf.PI * 0.5f); }
            else { prep = 0f; golpe = Mathf.SmoothStep(1f, 0f, (t - aviso - 0.25f) / (fin - aviso - 0.25f)); }
        }

        // Sacudida amortiguada del golpe recibido (forma de Resorte): -1..1.
        public static float Sacudida(float t) => t >= CuerpoAnimal.SegundosDeDano ? 0f : Mathf.Exp(-6f * t) * Mathf.Sin(t * 22f);

        public static float Seno(float ciclos) => Mathf.Sin(ciclos * Mathf.PI * 2f);
    }
}
