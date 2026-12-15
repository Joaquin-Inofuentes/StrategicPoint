using System.IO;
using System.Text.RegularExpressions;
using UnityEngine;
using SP.Core;
using SP.Presentation;

namespace SP.EditorTools
{
    // H1 (2026-12-15, bugs #79 y #80): "se traba mucho" con muchas explosiones + enemigos trabados. Checks permanentes de las salvaguardas:
    //   - tope GLOBAL de escombros fisicos (Fragmentador.Cupo) y presupuesto por frame de roturas y de efectos de explosion;
    //   - la pasada de dificultad y el barrido de soldados no recorren toda la escena a cada rato (se lee el codigo fuente: es la regresion que causaba los tirones);
    //   - la red de seguridad contra enemigos atascados (VigilanteDeAtascos) decide bien.
    public static partial class HeadlessTestRunner
    {
        static string FuenteH1(string relativa)
        {
            var ruta = Path.Combine(Application.dataPath, "_Project/Scripts", relativa);
            return File.Exists(ruta) ? File.ReadAllText(ruta) : "";
        }

        static void ChecksH1()
        {
            TestLog.Phase("FASE H1 - sobrecarga de explosiones y enemigos atascados (#79, #80)");
            Check($"H1: tope global de escombros fisicos (Fragmentador.Cupo={Fragmentador.Cupo}, DebrisPool.Budget={DebrisPool.Budget})", Fragmentador.Cupo > 0 && Fragmentador.Cupo <= 256 && DebrisPool.Budget <= 160);
            Check($"H1: presupuesto de roturas por frame ({Fragmentador.MaxPiezasPorFrame}) acotado por el cupo ({Fragmentador.Cupo})", Fragmentador.MaxPiezasPorFrame > 0 && Fragmentador.MaxPiezasPorFrame <= Fragmentador.Cupo);
            Check($"H1: presupuesto de efectos de explosion por frame ({SP.Combat.Projectile.MaxExplosionesVisualesPorFrame}) y cola ({SP.Combat.Projectile.MaxColaDeEfectos}) acotados", SP.Combat.Projectile.MaxExplosionesVisualesPorFrame >= 1 && SP.Combat.Projectile.MaxExplosionesVisualesPorFrame <= 6 && SP.Combat.Projectile.MaxColaDeEfectos <= 32);

            // Regresion de rendimiento: estos barridos de TODA la escena corrian cada 0,5 s y costaban hasta ~100 ms por pasada.
            string dif = FuenteH1("Core/Dificultad.cs");
            Check("H1: Dificultad.AjustarTodo usa el registro de vehiculos (sin FindObjectsByType<Vehicle>)", dif.Length > 0 && !Regex.IsMatch(dif, @"FindObjectsByType<SP\.Vehicles\.Vehicle>"));
            Check($"H1: la pasada de dificultad corre cada >= 1 s (hoy {SP.Core.DificultadVigilante.Segundos:0.0} s)", SP.Core.DificultadVigilante.Segundos >= 1f);
            string reg = FuenteH1("Core/ActorRegistry.cs");
            var m = Regex.Match(reg, @"const float IntervaloDeBarrido = ([0-9.]+)f");
            Check($"H1: el barrido de soldados inactivos corre cada >= 1,5 s (hoy {(m.Success ? m.Groups[1].Value : "?")} s)", m.Success && float.Parse(m.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture) >= 1.5f);
            string nov = FuenteH1("Presentation/AjustesDeNivelNov08.cs");
            var m2 = Regex.Match(nov, @"SegundosDeRespaldo = ([0-9.]+)f");
            Check($"H1: el respaldo del vigilante de Transforms es >= 30 s (hoy {(m2.Success ? m2.Groups[1].Value : "?")} s)", m2.Success && float.Parse(m2.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture) >= 30f);

            // Enemigos atascados (#79): la regla pura.
            var V = SP.Ai.VigilanteDeAtascos.Accion.Nada;
            Check("H1: un enemigo quieto 9 s persiguiendo a un blanco a 30 m se libera", SP.Ai.VigilanteDeAtascos.Evaluar(9f, 30f, false, false) == SP.Ai.VigilanteDeAtascos.Accion.Liberar);
            Check("H1: ya liberado y quieto 31 s fuera de la vista del jugador se retira", SP.Ai.VigilanteDeAtascos.Evaluar(31f, 30f, true, false) == SP.Ai.VigilanteDeAtascos.Accion.Retirar);
            Check("H1: si el jugador lo esta viendo no se lo retira", SP.Ai.VigilanteDeAtascos.Evaluar(31f, 30f, true, true) == V);
            Check("H1: quieto pero a tiro (<= 12 m del blanco) es normal: no se toca", SP.Ai.VigilanteDeAtascos.Evaluar(60f, 8f, true, false) == V);
            Check("H1: quieto solo 3 s no se toca", SP.Ai.VigilanteDeAtascos.Evaluar(3f, 40f, false, false) == V);
        }
    }
}
