using System.Collections.Generic;

namespace SP.Vida.Tropa
{
    // Orden de las 8 proporciones del bipedo (plan §3).
    public enum Prop { Pierna, Torso, Brazo, Cuello, Cabeza, Hombros, Cadera, Encorvado }

    // Las cinco casillas de la firma del soldado (plan §4): arma o equipo + distancia + tactica + habilidad + debilidad.
    public enum Casilla { Arma, Distancia, Tactica, Habilidad, Debilidad }

    // Ficha inmutable de un tipo de soldado. Se lee del texto Resources/Vida/Soldados/fichas/<familia>.txt.
    public sealed class FichaDeSoldado : IFichaVida
    {
        public const int CantidadDeProporciones = 8;

        public string Id { get; }
        public string Codigo { get; }
        public string Nombre { get; }
        public string Indicativo { get; }
        public string Familia { get; }
        public Esqueleto Esqueleto => Esqueleto.Bipedo;
        public int Semilla { get; }
        public string Firma { get; }
        public IReadOnlyList<float> Proporciones { get; }
        public string ClipPropio { get; }
        public IReadOnlyList<string> Etiquetas { get; }

        public readonly string[] Casillas;   // indices de Casilla
        public readonly int Vida;
        public readonly float Alcance;       // m a los que pelea
        public readonly float Aviso;         // s de anticipacion del ataque
        public readonly uint Color;          // 0xRRGGBB: marca sobre la cabeza (no cuenta para distinguir)
        public readonly string Rasgo;        // rasgo propio escrito
        public readonly string Contra;       // como se le gana
        public readonly string Malla;        // Resources/Soldados/Mesh_<Malla>

        public FichaDeSoldado(string id, string codigo, string nombre, string indicativo, string familia, int semilla, string[] casillas,
            float[] proporciones, string clipPropio, int vida, float alcance, float aviso, uint color, string malla, string rasgo,
            string contra, string[] etiquetas)
        {
            Id = id; Codigo = codigo; Nombre = nombre; Indicativo = indicativo; Familia = familia; Semilla = semilla;
            Casillas = casillas; Firma = string.Join("+", casillas);
            Proporciones = proporciones; ClipPropio = clipPropio; Vida = vida; Alcance = alcance; Aviso = aviso; Color = color;
            Malla = malla; Rasgo = rasgo; Contra = contra; Etiquetas = etiquetas;
        }

        // "SOL-07 CENTELLA": lo que se ve en el HUD y en el minimapa.
        public string Rotulo => Codigo + " " + Indicativo;
        public float P(Prop p) => Proporciones[(int)p];
    }
}
