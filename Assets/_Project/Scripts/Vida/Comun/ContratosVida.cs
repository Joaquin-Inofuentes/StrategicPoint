using System.Collections.Generic;
using UnityEngine;
namespace SP.Vida
{
    public interface ICuerpoVida                   // Vista: origen en los apoyos, frente +Z
    {
        Transform Raiz { get; }
        IReadOnlyList<Transform> Huesos { get; }
        IReadOnlyList<Transform> Apoyos { get; }   // pies, patas o vientre: lo que toca el piso
        float Alto { get; }
        float Radio { get; }
        IReadOnlyList<string> Clips { get; }       // los 6 de Clips.Base + el propio + los que sume
        float Duracion(string clip);               // 0 = cíclico
        void Posar(string clip, float t, float metros);   // puro: misma entrada, misma pose; t en s desde que empezó; metros recorridos
        void Mezclar(string clip, float t, float metros, float peso);   // 0..1 sobre la pose actual
    }
    public interface IVistaVida<TFicha> where TFicha : class, IFichaVida
    {
        ICuerpoVida Armar(TFicha ficha, Transform padre, int lod = 0);
    }
    public interface IFabricaVida<TFicha> where TFicha : class, IFichaVida
    {
        ICatalogoVida<TFicha> Catalogo { get; }
        GameObject Crear(string id, Vector3 posicion, Quaternion giro, Transform padre = null);
        void Devolver(GameObject instancia);
    }
    public interface IConductaVida                 // Controlador
    {
        string Estado { get; }                     // nombre del estado actual: lo lee la prueba en Play
        void Paso(float dt);
        void Estimular(Estimulo que, Vector3 origen, float intensidad);
    }
    public interface IMedible { void Medir(IDictionary<string, float> salida); }   // hechos que cada tipo declara y la prueba compara
}
