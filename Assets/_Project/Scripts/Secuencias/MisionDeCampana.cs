using System;
using UnityEngine;
using SP.Core;

namespace SP.Secuencias
{
    // Entrada unica para la historia: lanza una mision en vehiculo sin pasar por su menu y avisa como termino.
    //   MisionDeCampana.Lanzar("moto", gano => ...);   // ids: "moto", "lancha", "artillero"
    // gano = true al pulsar CONTINUAR en la pantalla final; false si se abandona desde la pausa (morir vuelve al punto de control).
    // El aviso llega con la mision todavia cargada: quien llama decide que escena cargar despues.
    public static class MisionDeCampana
    {
        static string mision;
        static Action<bool> alTerminar;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => Cancelar();

        public static bool Es(string id) => mision != null && mision == id;

        public static int Indice(string id) => Array.FindIndex(Catalogo.Tipos, t => string.Equals(t.Name, "Mision" + id, StringComparison.OrdinalIgnoreCase));

        public static void Lanzar(string id, Action<bool> terminar)
        {
            int i = Preparar(id, terminar);
            GameLog.Line("[Secuencia] mision de campana " + id);
            SceneLoader.Cargar(Catalogo.Escenas[i]);
        }

        // Deja anotado a quien avisar sin cargar la escena (lo usan Lanzar y las pruebas).
        public static int Preparar(string id, Action<bool> terminar)
        {
            int i = Indice(id);
            if (i < 0) throw new ArgumentException("no existe la mision " + id);
            mision = id;
            alTerminar = terminar;
            return i;
        }

        public static void Cancelar() { mision = null; alTerminar = null; }

        public static void Terminar(bool gano)
        {
            var avisar = alTerminar;
            Cancelar();
            avisar?.Invoke(gano);
        }
    }
}
