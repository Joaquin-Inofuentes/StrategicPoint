using System.Collections.Generic;
using System.IO;
using UnityEditor.SceneManagement;
using UnityEngine;
using SP.Zombis;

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

        // Jugado: a los 15 s el lider (j0) muere. Con el bot-persona que recibe si es lider, alguien lo trae de vuelta desde el punto de
        // rescate o el capitulo termina; con el 'false' fijo de antes, a los 400 s sigue muerto y el capitulo sin terminar.
        static (bool volvio, bool termino, float segundos) CapituloConLiderMuerto(bool personaManda)
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            bool volvio = false, termino = false; float segundos = 0f;
            EnCapitulo<string>(2, (juego, n) =>
            {
                GuardadoZombi.RutaDePrueba = "Temp/partida_zombi_red.json";
                BotZombi piloto = null;
                bool muerto = false;
                CorrerEnRed(n, 2, Buena, 7,
                    s => (piloto ??= new BotZombi(n, s, 500) { SinAtajos = true, Demora = Buena.Latencia * 2f + 0.07f }).Comando(DtTotal, personaManda && n.Lider() == s),
                    () => { n.Automatico = true; n.Empezar(); },
                    () =>
                    {
                        n.Paso(DtTotal);
                        var j0 = n.Supervivientes[0];
                        if (!muerto && n.Tiempo >= 15f)
                        {
                            muerto = true;
                            j0.Replicar(EstadoDeSuperviviente.Muerto, 0, j0.Balas, j0.Reserva, j0.Botiquines, 0f, 0f, 0f, 0f, null);
                        }
                        else if (muerto && !volvio && j0.Vivo) { volvio = true; segundos = n.Tiempo; }
                    },
                    () => n.Fase == FaseDelNivel.Completado || volvio || n.Tiempo >= 400f || n.Derrotas >= 1,
                    () => n.Tiempo,
                    () => "",
                    () => $"{n.Fase}, derrotas {n.Derrotas}, bajas {n.Bajas}");
                termino = n.Fase == FaseDelNivel.Completado;
                if (!volvio) segundos = n.Tiempo;
                return null;
            });
            return (volvio, termino, segundos);
        }

        [Coherencia("TOT-RED-LIDER-JUGADO si el lider muere, la persona simulada lo trae de vuelta; con el mando fijo en 'no' nadie lo hace")]
        static List<string> RedLiderMuertoJugado()
        {
            var f = new List<string>();
            var con = CapituloConLiderMuerto(true);
            var sin = CapituloConLiderMuerto(false);
            Debug.Log($"[RedTotal] lider muerto a los 15 s: con mando volvio={con.volvio} termino={con.termino} a los {con.segundos:0}s; sin mando volvio={sin.volvio} termino={sin.termino} a los {sin.segundos:0}s");
            if (!con.volvio && !con.termino) f.Add($"con la persona al mando el lider no vuelve ni termina el capitulo ({con.segundos:0} s)");
            if (sin.volvio || sin.termino) f.Add("la referencia cambio: con el mando fijo en 'no' el lider vuelve igual; revisar que la prueba siga midiendo algo");
            return f;
        }
    }
}
