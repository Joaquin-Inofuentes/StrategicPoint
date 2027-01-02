using UnityEngine;
using SP.Core;

// Catalogo de lo que el jugador hace en el RTS. Lo escucha el tutorial; en una partida normal no hay nadie y no cuesta nada.
namespace SP.Mensajeria
{
    public readonly struct SeleccionEnRts
    {
        public readonly int Unidades;
        public SeleccionEnRts(int unidades) { Unidades = unidades; }
    }

    // Ataque: la orden cayo sobre algo del rival. Si no, es moverse (tambien "mover atacando").
    public readonly struct OrdenEnRts
    {
        public readonly Vector3 Punto; public readonly bool Ataque;
        public OrdenEnRts(Vector3 punto, bool ataque) { Punto = punto; Ataque = ataque; }
    }

    public static class InformaRts
    {
        public static void Seleccion(int unidades) => EventBus.Instance.Publish(new SeleccionEnRts(unidades));
        public static void Orden(Vector3 punto, bool ataque) => EventBus.Instance.Publish(new OrdenEnRts(punto, ataque));
    }
}
