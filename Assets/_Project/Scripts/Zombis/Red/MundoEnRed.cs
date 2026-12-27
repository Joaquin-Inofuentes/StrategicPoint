using System;
using System.Collections.Generic;

namespace SP.Zombis
{
    // Lo que JuegoEnRed necesita de un capitulo o una arena. Capturar la hace la autoridad; Replicar la aplica un cliente, que no simula.
    public interface IMundoEnRed
    {
        IReadOnlyList<SupervivienteZombi> Equipo { get; }
        EstadoDeRed Capturar();
        void Replicar(EstadoDeRed estado);
        void PasoDeCliente(float dt);                 // animaciones que no viajan (puertas)
        event Action<string> AlAvisar;
        event Action<string> AlSonar;
    }
}
