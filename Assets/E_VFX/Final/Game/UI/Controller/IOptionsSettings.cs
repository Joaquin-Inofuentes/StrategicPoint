// VFXFinal · WP-26 · contrato v2-SP
using System;
using UnityEngine;

namespace DaVinci.VFXFinal.Game.UI
{
    /// <summary>
    /// Lectura y escritura de los ajustes por id de fila. Lo implementa <see cref="SettingsServiceOptions"/> sobre el
    /// servicio de ajustes (WP-14); las pruebas del controller usan uno falso.
    /// </summary>
    public interface IOptionsSettings
    {
        /// <summary>Cambió cualquier ajuste (también por una acción de la propia lista o un cambio de calidad automático).</summary>
        event Action Changed;

        bool GetBool(string id);

        void SetBool(string id, bool value);

        float GetFloat(string id);

        void SetFloat(string id, float value);

        /// <summary>Opción elegida; -1 si el valor guardado no es ninguna de las opciones.</summary>
        int GetChoice(string id);

        void SetChoice(string id, int index);

        /// <summary>Color que muestra una fila de color.</summary>
        Color GetSwatch(string id);

        /// <summary>true si la intensidad elegida está limitada por "reducir destellos".</summary>
        bool IsCapped(string effectCode);

        /// <summary>Ejecuta una acción (restablecer todo, un efecto, todos los efectos, reiniciar logros).</summary>
        void Invoke(string id);
    }
}
