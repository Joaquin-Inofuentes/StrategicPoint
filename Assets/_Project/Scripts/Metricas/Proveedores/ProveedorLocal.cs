using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace SP.Metricas
{
    // Registro local, para poder ver que sale sin entrar al panel de Unity. En escritorio y en el Editor: una linea JSON
    // por evento en <datos persistentes>/metricas/metricas.jsonl. En el navegador no hay archivos: va a la consola
    // ("[Metricas] {...}") y los ultimos N quedan en PlayerPrefs (metricas.ultimos). En los dos casos los ultimos N quedan
    // en memoria (Ultimos). Son eventos sueltos (nunca por cuadro), asi que escribir de a uno no pesa.
    public sealed class ProveedorLocal : IProveedorDeMetricas
    {
        public const string ClaveDeUltimos = "metricas.ultimos";
        public static string CarpetaForzada;   // las pruebas escriben en otra carpeta

        static readonly List<string> ultimos = new List<string>();
        public static IReadOnlyList<string> Ultimos => ultimos;
        public static string Archivo => Path.Combine(CarpetaForzada ?? Path.Combine(Application.persistentDataPath, "metricas"), "metricas.jsonl");

        int cuantos = 50;
        bool activo = true, conArchivo;

        public string Nombre => "local";
        public bool Listo => true;
        public bool NecesitaRed => false;

        public void Iniciar(ConfiguracionDeMetricas configuracion)
        {
            if (configuracion != null) cuantos = Mathf.Max(1, configuracion.local_ultimos);
            ultimos.Clear();
#if UNITY_WEBGL && !UNITY_EDITOR
            conArchivo = false;
#else
            conArchivo = true;
            Directory.CreateDirectory(Path.GetDirectoryName(Archivo));
#endif
        }

        public void Consentimiento(bool si)
        {
            activo = si;
            if (si) return;
            ultimos.Clear();
            if (!conArchivo && PlayerPrefs.HasKey(ClaveDeUltimos)) { PlayerPrefs.DeleteKey(ClaveDeUltimos); PlayerPrefs.Save(); }
        }

        public void Enviar(EventoDeMetricas evento)
        {
            if (!activo) return;
            string linea = evento.AJson();
            ultimos.Add(linea);
            while (ultimos.Count > cuantos) ultimos.RemoveAt(0);
            if (conArchivo) File.AppendAllText(Archivo, linea + "\n");
            else
            {
                Debug.Log("[Metricas] " + linea);
                PlayerPrefs.SetString(ClaveDeUltimos, string.Join("\n", ultimos));
            }
        }

        public void Vaciar() { if (!conArchivo) PlayerPrefs.Save(); }
    }
}
