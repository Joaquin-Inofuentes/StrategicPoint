using System;
using UnityEngine;
using SP.Core;

namespace SP.Metricas
{
    // Lo que se puede cambiar sin tocar codigo: Assets/_Project/Resources/Metricas/metricas_config.json.
    // El id del proyecto de Unity NO va aca: lo lee el SDK de ProjectSettings (cloudProjectId).
    [Serializable]
    public sealed class ConfiguracionDeMetricas
    {
        public const string Ruta = "Metricas/metricas_config";

        public string[] proveedores = { "local" };              // en el juego publicado: unity, local, ninguno
        public string[] proveedores_en_editor = { "local" };    // en el Editor (pruebas, recorridos): nunca a la nube
        public string entorno = "production";                   // entorno de Unity Services
        public int cola_maxima = 200;                           // eventos en espera por proveedor (sin red o sin iniciar)
        public int local_ultimos = 50;                          // cuantos guarda en memoria el registro local
        public string[] escenas_sin_partida = { "SC_MainMenu", "SC_Loading" };   // menus y carga: ahi no hay partida
        public string[] escenas_de_carga = { "SC_Loading" };

        public static ConfiguracionDeMetricas Cargar()
        {
            var c = new ConfiguracionDeMetricas();
            try
            {
                var texto = RecursosCache.Cargar<TextAsset>(Ruta);
                if (texto != null) JsonUtility.FromJsonOverwrite(texto.text, c);
            }
            catch (Exception e) { Debug.LogWarning("[Metricas] configuracion ilegible, se usa la de fabrica: " + e.Message); }
            if (c.cola_maxima < 1) c.cola_maxima = 1;
            if (c.local_ultimos < 1) c.local_ultimos = 1;
            return c;
        }

        public bool EsSinPartida(string escena) => Esta(escenas_sin_partida, escena);
        public bool EsDeCarga(string escena) => Esta(escenas_de_carga, escena);

        static bool Esta(string[] lista, string s)
        {
            if (lista == null || s == null) return false;
            for (int i = 0; i < lista.Length; i++) if (lista[i] == s) return true;
            return false;
        }
    }
}
