using System.Collections.Generic;
using SP.Zombis;
using SP.Zombis.Olas;
using UnityEngine;
using UnityEngine.AI;

namespace SP.Bestiario
{
    // Red de seguridad de la supervivencia con bestiario (A05-01): si quedan pocos enemigos y durante 15 s nadie lastima a nadie, el que
    // falta se trae a la vista de la escuadra; si tras tres intentos sigue igual, se lo retira. Ninguna ola queda sin terminar.
    public static class AntiTrabas
    {
        public const float Segundos = 15f;
        public const int Intentos = 3, PocosQueQuedan = 3;
        public static int Rescates { get; private set; }
        public static int Retiros { get; private set; }

        static ArenaDeOlas arena;
        static float quieto;
        static int sumaPrevia, vueltas;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Reiniciar() { arena = null; quieto = 0f; vueltas = Rescates = Retiros = 0; }

        // La arena lo llama durante la ola, cuando ya no falta nadie por salir.
        public static void Paso(ArenaDeOlas a, float dt)
        {
            if (arena != a) { arena = a; quieto = 0f; vueltas = 0; }
            var vivos = Infectado.Vivos;
            int cuantos = 0, suma = 0;
            for (int i = 0; i < vivos.Count; i++) if (vivos[i].Salud.IsAlive) { cuantos++; suma += vivos[i].Salud.Current * 31; }
            foreach (var s in a.Supervivientes) suma += s.Salud.Current;
            // Cambio de vida de cualquiera (tiro que entra, golpe, cura): la ola no esta trabada.
            if (cuantos == 0 || cuantos > PocosQueQuedan || suma != sumaPrevia) { sumaPrevia = suma; quieto = 0f; if (cuantos == 0) vueltas = 0; return; }
            quieto += dt;
            if (quieto < Segundos) return;
            quieto = 0f; vueltas++;
            for (int i = vivos.Count - 1; i >= 0; i--)
            {
                var z = vivos[i];
                if (!z.Salud.IsAlive) continue;
                if (vueltas > Intentos) { z.Salud.TakeDamage(z.Salud.Current, -1); Retiros++; }
                else if (ALaVista(a, out var p)) { if (z is InfectadoDeBestiario b) b.Destrabar(p); else { z.transform.position = p; z.Alerta = true; } Rescates++; }
            }
        }

        // Un punto del piso de la arena a 5-9 m de alguien en pie, con linea de vista.
        static bool ALaVista(ArenaDeOlas a, out Vector3 punto)
        {
            punto = default;
            foreach (var s in a.Supervivientes)
            {
                if (!s.EnPie) continue;
                for (int k = 0; k < 16; k++)
                {
                    float ang = k * Mathf.PI / 4f, r = k < 8 ? 7f : 5f;
                    var p = s.transform.position + new Vector3(Mathf.Cos(ang) * r, -1f, Mathf.Sin(ang) * r);
                    if (!NavMesh.SamplePosition(p, out var h, 1.5f, NavMesh.AllAreas)) continue;
                    if (!Vision.Libre(s.transform.position + Vector3.up * SupervivienteZombi.AlturaDeOjos, h.position + Vector3.up)) continue;
                    punto = h.position;
                    return true;
                }
            }
            return false;
        }
    }
}
