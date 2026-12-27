using UnityEngine;
namespace SP.Mil
{
    public interface IVistaMil<TFicha> where TFicha : class, IFichaMil
    {
        GameObject Armar(TFicha ficha, Transform padre, int lod = 0);   // Geo y Piezas
    }
    public interface IFabricaMil<TFicha> where TFicha : class, IFichaMil
    {
        ICatalogo<TFicha> Catalogo { get; }
        GameObject Crear(string id, Vector3 posicion, Quaternion giro, Transform padre = null);
        void Devolver(GameObject instancia);
    }
}
