using System.Collections.Generic;
using UnityEngine;
using SP.Presentation;
using SP.Sonido;

namespace SP.EditorTools
{
    // Una sola idea de "bajo techo": el entorno sonoro pregunta al indice de interiores por los techos que su rayo no ve.
    public static partial class ChecksCoherencia
    {
        [Coherencia("COH-INT-SONIDO")]
        static List<string> InterioresSonido()
        {
            var f = new List<string>();
            var techo = GameObject.CreatePrimitive(PrimitiveType.Cube);
            var previo = EntornoSonoro.TechoExterno;
            var logica = new Interiores();
            try
            {
                // Una chapa de 6 x 6 m a 3 m del piso, SIN colisionador (como los techos de decorado de los niveles de zombis), lejos de todo.
                Object.DestroyImmediate(techo.GetComponent<Collider>());
                techo.name = "Techo_de_prueba";
                techo.transform.position = new Vector3(700f, 303f, 700f); techo.transform.localScale = new Vector3(6f, 0.1f, 6f);
                Physics.SyncTransforms();
                logica.Indexar(new[] { techo.GetComponent<MeshRenderer>() });
                Vector3 debajo = new Vector3(700f, 300.9f, 700f), afuera = new Vector3(706f, 300.9f, 700f), encima = new Vector3(700f, 304f, 700f);
                if (!logica.HayTechoSobre(debajo)) f.Add("el indice no ve la chapa sin colisionador desde abajo");
                if (logica.HayTechoSobre(afuera)) f.Add("el indice da techo a 6 m de la chapa, a cielo abierto");
                if (logica.HayTechoSobre(encima)) f.Add("parado sobre la chapa el indice dice que hay techo");
                EntornoSonoro.TechoExterno = null; EntornoSonoro.Olvidar();
                if (EntornoSonoro.BajoTecho(debajo)) f.Add("sin el enchufe, el rayo del sonido ve una chapa que no tiene colisionador (la prueba no mide nada)");
                EntornoSonoro.TechoExterno = logica.HayTechoSobre; EntornoSonoro.Olvidar();
                if (!EntornoSonoro.BajoTecho(debajo)) f.Add("con el enchufe conectado el sonido no se entera de que esta bajo techo");
                if (EntornoSonoro.BajoTecho(afuera)) f.Add("con el enchufe conectado el sonido da techo a cielo abierto");
                string codigo = System.IO.File.ReadAllText("Assets/_Project/Scripts/Presentation/Interiores/ControladorDeInteriores.cs");
                if (!codigo.Contains("EntornoSonoro.TechoExterno = Logica.HayTechoSobre")) f.Add("el controlador de interiores no conecta el enchufe del sonido");
            }
            finally
            {
                EntornoSonoro.TechoExterno = previo; EntornoSonoro.Olvidar();
                logica.Vaciar();
                Object.DestroyImmediate(techo);
            }
            return f;
        }
    }
}
