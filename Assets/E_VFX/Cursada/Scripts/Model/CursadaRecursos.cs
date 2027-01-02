using System;
using UnityEngine;

namespace DaVinci.VFXFinal.Cursada
{
    /// <summary>Recursos de la cursada: de <c>Resources</c> y, si el build los dejó afuera (web), de quien ponga <see cref="Fuera"/>.</summary>
    public static class CursadaRecursos
    {
        public static Func<string, UnityEngine.Object> Fuera;

        public static T Cargar<T>(string nombre) where T : UnityEngine.Object
        {
            T r = Resources.Load<T>(nombre);
            return r != null || Fuera == null ? r : Fuera(nombre) as T;
        }
    }
}
