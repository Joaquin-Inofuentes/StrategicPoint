using System;
using UnityEngine;
using UnityEngine.UI;

namespace SP.Ai.Goap
{
    // Interruptor de GOAP en los modos: argumento -goapoff (manda) u opcion de Configuraciones (PlayerPrefs "sp_goap", por defecto encendido).
    public static class InterruptorGoap
    {
        public const string Argumento = "-goapoff", Preferencia = "sp_goap", Nombre = "IaTactica";

        // Solo para pruebas: null = lo que digan el argumento y la opcion.
        public static bool? Forzado;
        static bool? porArgumento;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { Forzado = null; porArgumento = null; }

        public static bool ApagadoPorArgumento(string[] args) => Array.IndexOf(args, Argumento) >= 0;

        public static bool Activo
        {
            get
            {
                if (Forzado.HasValue) return Forzado.Value;
                if (!porArgumento.HasValue) porArgumento = ApagadoPorArgumento(Environment.GetCommandLineArgs());
                return !porArgumento.Value && Opcion;
            }
        }

        public static bool Opcion
        {
            get => PlayerPrefs.GetInt(Preferencia, 1) == 1;
            set => PlayerPrefs.SetInt(Preferencia, value ? 1 : 0);
        }

        // Agrega el interruptor en Configuraciones copiando el de efectos de camara (LayoutDeAjustes lo acomoda por nombre).
        public static Toggle ConectarOpcion(GameObject panel)
        {
            if (panel == null) return null;
            var ya = SP.Core.BuscarHijo.Ruta(panel.transform, Nombre + "_Toggle");
            var modelo = SP.Core.BuscarHijo.Ruta(panel.transform, "EfectosDeCamara_Toggle");
            if (ya == null && modelo == null) return null;
            if (ya == null)
            {
                var copia = UnityEngine.Object.Instantiate(modelo.gameObject, panel.transform, false);
                copia.name = Nombre + "_Toggle";
                var etiqueta = SP.Core.BuscarHijo.Ruta(copia.transform, "EfectosDeCamara_Label");
                if (etiqueta != null)
                {
                    etiqueta.name = Nombre + "_Label";
                    var texto = etiqueta.GetComponent<Text>();
                    if (texto != null) texto.text = "IA tactica de oficiales";
                }
                ya = copia.transform;
            }
            var t = ya.GetComponent<Toggle>();
            if (t == null) return null;
            t.onValueChanged = new Toggle.ToggleEvent();   // la copia no debe arrastrar lo conectado al original
            t.SetIsOnWithoutNotify(Opcion);
            t.onValueChanged.AddListener(v => Opcion = v);
            return t;
        }
    }
}
