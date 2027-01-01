using UnityEngine;
using G = SP.Operacion.MansionGeometria;

namespace SP.Operacion
{
    // Pedido 2026-11-07: "en la parte de celdas falta una computadora para interactuar, con su rombo bien notorio y claro, con emissive para que resalte
    // entre todo, y las otras luces mas apagadas". La terminal se arma en runtime al entrar al 2.o piso (junto a la puerta de las celdas); las celdas se
    // abren con [E] parado frente a ella (antes se abrian desde 9 m de la puerta, sin ningun objeto que lo explicara).
    public partial class OperacionDirector
    {
        public const float AlcanceDeLaTerminalDeCeldas = 3.6f, FactorDeLucesDelPiso = 0.55f;
        readonly TerminalDeLasCeldas celdas = new TerminalDeLasCeldas();
        public Transform TerminalDeCeldas => celdas.TerminalDeCeldas;
        public int LucesApagadasDelPiso => celdas.LucesApagadasDelPiso;
        public Vector3 PosTerminalDeCeldas => celdas.PosTerminalDeCeldas;
        public Vector3 PosDeUsoDeLaTerminal => celdas.PosDeUsoDeLaTerminal;
        public Vector3 PosDelRomboDeLaTerminal => celdas.PosDelRomboDeLaTerminal;
        public bool TerminalEnPared => celdas.TerminalEnPared;
        public string DiagnosticoDeParedes => celdas.DiagnosticoDeParedes;
        void CrearTerminalDeCeldas() => celdas.CrearTerminalDeCeldas();
    }
}
