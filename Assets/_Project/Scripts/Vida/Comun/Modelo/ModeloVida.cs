using System.Collections.Generic;
namespace SP.Vida
{
    public enum Esqueleto { Bipedo, Cuadrupedo, Ave, Pez, Cadena, Artropodo, Radial }
    public enum Estimulo { Disparo, Explosion, Amenaza, Dano, Llamado }
    public static class Clips
    {
        public const string Quieto = "quieto", Caminar = "caminar", Correr = "correr", Atacar = "atacar", Dano = "dano", Morir = "morir";
        public static readonly string[] Base = { Quieto, Caminar, Correr, Atacar, Dano, Morir };
    }
    public interface IFichaVida
    {
        string Id { get; }                         // "<familia>-<nn>", único
        string Codigo { get; }                     // código visible único: ANI-001, CIV-001, SOL-01, ZOM-01
        string Nombre { get; }
        string Familia { get; }
        Esqueleto Esqueleto { get; }
        int Semilla { get; }
        string Firma { get; }                      // casillas de conducta separadas por '+'; sin color, escala ni nombre
        IReadOnlyList<float> Proporciones { get; } // largos relativos al alto, en el orden que fija cada esqueleto
        string ClipPropio { get; }                 // animación característica; nunca uno de Clips.Base
        IReadOnlyList<string> Etiquetas { get; }
    }
    public interface ICatalogoVida<TFicha> where TFicha : class, IFichaVida
    {
        IReadOnlyList<TFicha> Todos { get; }
        IReadOnlyList<string> Familias { get; }
        TFicha Buscar(string id);                  // null si no existe
        IReadOnlyList<TFicha> Familia(string nombre);
        int Distintos { get; }                     // pasan distinción y calidad en edición
        int Verificados { get; }                   // además pasaron la prueba en Play: el único número que cuenta
        bool EsVariante(string id);
    }
    [System.AttributeUsage(System.AttributeTargets.Class)]
    public sealed class FamiliaVidaAttribute : System.Attribute
    {
        public readonly string Nombre, Grupo;
        public FamiliaVidaAttribute(string nombre, string grupo) { Nombre = nombre; Grupo = grupo; }
    }
}
