using System.Collections.Generic;
using System.IO;

namespace SP.EditorTools
{
    // En las pruebas de red la persona remota la maneja un bot. Si el lider cae o muere, NivelZombi.Lider() pasa a ser esa persona, y un
    // bot fijo en "no soy lider" se quedaba quieto para siempre: nadie iba al punto de rescate ni cerraba el refugio y la partida llegaba
    // al tope sin terminar (TOT-RED-SIMULADA-ENTRADA, capitulo 2, parada 1350 s en "Refugiarse" con el lider muerto).
    // La conducta se mide en TOT-RED-SIMULADA-*; esta comprobacion cuida que ninguna de las tres pruebas vuelva al 'false' fijo.
    public static partial class ChecksCoherencia
    {
        [Coherencia("TOT-RED-LIDER la persona simulada toma el mando cuando el lider cae")]
        static List<string> RedPersonaTomaElMando()
        {
            var f = new List<string>();
            var archivos = new (string ruta, string debe)[]
            {
                ("Assets/_Project/Scripts/Zombis/Red/Editor/ChecksCoherencia.RedTotal.cs", ".Comando(DtTotal, n.Lider() == s)"),
                ("Assets/_Project/Scripts/Zombis/Red/Editor/ChecksCoherencia.RedVuelta3.cs", ".Comando(DtTotal, n.Lider() == s)"),
                ("Assets/_Project/Scripts/Zombis/Red/PruebaEnDosProcesos.cs", ".Comando(dt, n.Lider() == n.Supervivientes[Sesion.JugadorLocal])"),
            };
            foreach (var (ruta, debe) in archivos)
            {
                string codigo = File.ReadAllText(ruta);
                if (!codigo.Contains(debe)) f.Add($"{Path.GetFileName(ruta)}: el bot que hace de persona no recibe si es el lider ({debe})");
                foreach (string linea in codigo.Split('\n'))
                    if (linea.Contains("new BotZombi(") && linea.Contains("SinAtajos = true") && linea.Contains("false)"))
                        f.Add($"{Path.GetFileName(ruta)}: un bot que hace de persona tiene fijo que no es lider");
            }
            return f;
        }
    }
}
