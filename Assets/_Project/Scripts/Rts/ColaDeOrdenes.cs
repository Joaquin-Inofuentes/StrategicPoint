using System.Collections.Generic;
using UnityEngine;

namespace SP.Rts
{
    public struct PasoDeOrden
    {
        public Orden Orden;
        public Vector3 Punto;
        public RtsEntidad Objetivo;   // solo en Atacar

        public static PasoDeOrden Ir(Orden o, Vector3 p) => new PasoDeOrden { Orden = o, Punto = p };
        public static PasoDeOrden Atacar(RtsEntidad o) => new PasoDeOrden { Orden = Orden.Atacar, Punto = o.Posicion, Objetivo = o };
    }

    // Secuencia de ordenes de una unidad (como en Red Alert 2). Sin escena. Ciclica: es una ruta de patrulla.
    public sealed class ColaDeOrdenes
    {
        readonly List<PasoDeOrden> pasos = new List<PasoDeOrden>();
        int actual;
        public bool Ciclica { get; private set; }
        public IReadOnlyList<PasoDeOrden> Pasos => pasos;
        public int Indice => actual;
        public bool Vacia => pasos.Count == 0;
        public PasoDeOrden Actual => pasos[actual];

        public ColaDeOrdenes(bool ciclica = false) { Ciclica = ciclica; }

        public void Sumar(PasoDeOrden p) => pasos.Add(p);

        // Solo para armar una ruta: el primer punto es de donde sale y ya esta cumplido.
        public void EmpezarEn(int indice) => actual = Mathf.Clamp(indice, 0, Mathf.Max(0, pasos.Count - 1));

        // Pasa al siguiente; false si no queda ninguno.
        public bool Avanzar()
        {
            if (pasos.Count == 0) return false;
            if (Ciclica) { actual = (actual + 1) % pasos.Count; return true; }
            pasos.RemoveAt(0);
            return pasos.Count > 0;
        }
    }
}
