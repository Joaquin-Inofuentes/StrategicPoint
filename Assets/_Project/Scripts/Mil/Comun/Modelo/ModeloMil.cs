using System.Collections.Generic;
namespace SP.Mil
{
    public interface IFichaMil
    {
        string Id { get; }                        // "<familia>-<nn>", único
        string Familia { get; }
        int Semilla { get; }
        string Firma { get; }                     // solo parámetros estructurales; sin color, escala ni nombre
        IReadOnlyList<string> Etiquetas { get; }
    }
    public interface ICatalogo<TFicha> where TFicha : class, IFichaMil
    {
        IReadOnlyList<TFicha> Todos { get; }
        IReadOnlyList<string> Familias { get; }
        TFicha Buscar(string id);                 // null si no existe
        IReadOnlyList<TFicha> Familia(string nombre);
        int Distintos { get; }                    // medido; lo escribe MIL-<CAT>-CONTEO
        bool EsVariante(string id);
    }
    [System.AttributeUsage(System.AttributeTargets.Class)]
    public sealed class FamiliaMilAttribute : System.Attribute
    {
        public readonly string Nombre, Grupo;
        public FamiliaMilAttribute(string nombre, string grupo) { Nombre = nombre; Grupo = grupo; }
    }
}
