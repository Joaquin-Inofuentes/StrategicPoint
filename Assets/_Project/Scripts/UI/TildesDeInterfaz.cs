using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SP.UI
{
    // Los rotulos de la pausa y de CONFIGURACIONES se escribieron sin tildes (vienen guardados asi en las escenas y en el prefab
    // comun, y son las claves de la tabla de idioma). Esta pasada los muestra bien escritos en espanol sin rehacer escenas: la
    // tabla de idioma compara sin tildes, asi que la traduccion al ingles y la vuelta al espanol siguen andando.
    public static class TildesDeInterfaz
    {
        static readonly Dictionary<string, string> Correcciones = new Dictionary<string, string>
        {
            { "VOLVER AL MENU", "VOLVER AL MENÚ" }, { "Musica", "Música" }, { "Efectos de camara", "Efectos de cámara" },
            { "RESOLUCION", "RESOLUCIÓN" }, { "ILUMINACION", "ILUMINACIÓN" }, { "GRAFICOS", "GRÁFICOS" },
            { "SUBTITULOS", "SUBTÍTULOS" }, { "TAMANO SUBTITULOS", "TAMAÑO SUBTÍTULOS" }, { "ABANDONAR MISION", "ABANDONAR MISIÓN" },
            { "REINICIAR CAPITULO", "REINICIAR CAPÍTULO" },
        };

        public static string De(string texto) => texto != null && Correcciones.TryGetValue(texto.Trim(), out var bien) ? bien : texto;

        public static void Poner(Transform raiz)
        {
            if (raiz == null || SP.Core.Loc.Actual != SP.Core.Idioma.Es) return;
            foreach (var t in raiz.GetComponentsInChildren<Text>(true))
            {
                if (string.IsNullOrEmpty(t.text)) continue;
                string bien = De(t.text);
                if (!ReferenceEquals(bien, t.text) && bien != t.text) t.text = bien;
            }
        }
    }
}
