using System;
using UnityEngine;

namespace SP.Mil.Juego
{
    // Los dos interruptores de los catalogos Mil dentro del juego (Configuraciones > CONTENIDO). Encendidos de fabrica.
    // Argumentos (para medir y grabar; ganan sobre la opcion guardada): -vfxmil si|no, -decoradomil si|no.
    public static class ContenidoMil
    {
        public const string ClaveEfectos = "vfx.mil", ClaveDecorado = "mil.decorado";
        public const bool EfectosDeFabrica = true, DecoradoDeFabrica = true;

        public static bool Efectos
        {
            get => Leer("-vfxmil", ClaveEfectos, EfectosDeFabrica);
            set
            {
                PlayerPrefs.SetInt(ClaveEfectos, value ? 1 : 0);
                SP.Mil.Fx.Controlador.EnganchesMil.Activar(value);
                if (value && Application.isPlaying) PrecargaMil.Precargar();
            }
        }

        public static bool Decorado
        {
            get => Leer("-decoradomil", ClaveDecorado, DecoradoDeFabrica);
            set
            {
                PlayerPrefs.SetInt(ClaveDecorado, value ? 1 : 0);
                VestidoDeNivel.Aplicar(value);
            }
        }

        static bool Leer(string argumento, string clave, bool deFabrica) =>
            DeArgumento(Environment.GetCommandLineArgs(), argumento) ?? PlayerPrefs.GetInt(clave, deFabrica ? 1 : 0) == 1;

        // "-x" y "-x si" encienden; "-x no" apaga; sin el argumento no opina.
        public static bool? DeArgumento(string[] args, string argumento)
        {
            int i = Array.IndexOf(args, argumento);
            if (i < 0) return null;
            return i + 1 >= args.Length || args[i + 1] != "no";
        }
    }
}
