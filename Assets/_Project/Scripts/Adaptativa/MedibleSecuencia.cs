using UnityEngine;
using SP.Secuencias;

namespace SP.Adaptativa
{
    // Misiones en vehiculo: lo que el medidor lee de una Secuencia (vida, caidas, dano recibido). Las palancas las consulta ella.
    public sealed class MedibleSecuencia : IPartidaMedible
    {
        readonly Secuencia mision;
        MedibleSecuencia(Secuencia mision) => this.mision = mision;
        public static void Enganchar(Secuencia mision) => MedidorDeDesempeno.Anotar(new MedibleSecuencia(mision));

        public string Modo => "vehiculo";

        public bool Leer(out Lectura l)
        {
            l = default;
            if (mision == null || mision.Fase != FaseDeSecuencia.Jugando) return false;
            l = new Lectura { Vida = Mathf.Clamp01(mision.Vida / 100f), Recursos = -1f, Caidas = mision.Caidas, DanoRecibido = mision.DanoRecibido / 100f };
            return true;
        }
    }
}
