// VFXFinal · WP-12 · contrato v2-SP
namespace DaVinci.VFXFinal.Bridge
{
    /// <summary>
    /// Peso de una palabra de la tabla de superficies. Cuando un nombre tiene varias palabras conocidas, gana la de
    /// nivel más alto; si empatan, la última (los prefabs del juego van de lo general a lo particular:
    /// <c>P_Op_Ciudad_Edificio_14</c>, <c>P_Esc_Barricada_Sacos</c>).
    /// </summary>
    public enum SurfaceRuleTier
    {
        /// <summary>Un lugar: calle, autopista, plaza, suelo, sector.</summary>
        Place = 0,

        /// <summary>Una construcción: muro, losa, edificio, búnker.</summary>
        Structure = 1,

        /// <summary>Un objeto: poste, barril, contenedor, árbol, auto.</summary>
        Object = 2,

        /// <summary>Un material dicho con todas las letras: vidrio, madera, concreto, sacos.</summary>
        Detail = 3,
    }
}
