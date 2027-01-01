using System.IO;
using System.Text.RegularExpressions;
using UnityEngine;
using SP.Core;
using SP.Presentation;

namespace SP.EditorTools
{
    // H2 (2026-12-15, "picos de ms con muchos cohetes"): checks permanentes de las salvaguardas que suavizan una rafaga de derrumbes y explosiones.
    // Se lee el codigo fuente donde la regresion seria volver a recorrer toda la escena por derrumbe (era 20-55 ms POR derrumbe en la build).
    public static partial class HeadlessTestRunner
    {
        static void ChecksH2()
        {
            TestLog.Phase("FASE H2 - picos de ms con rafagas de cohetes y derrumbes");
            string om = FuenteH1("Presentation/ObstacleMarker.cs");
            int barridos = Regex.Matches(om, @"FindObjectsByType<Renderer>").Count;
            Check($"H2: un derrumbe no recorre toda la escena de renderers (solo la ruta legacy del check la usa: {barridos} aparicion/es, max 1)", om.Length > 0 && barridos <= 1 && om.Contains("IndiceDeAdornos.Candidatos"));
            Check("H2: la comprobacion de apoyo no asigna arreglos por llamada (OverlapBoxNonAlloc)", om.Contains("Physics.OverlapBoxNonAlloc(centro, mitad, bufferApoyo") && !om.Contains("foreach (var c in Physics.OverlapBox("));
            string pr = FuenteH1("Combat/ProjectileExplosion.cs");
            Check("H2: la explosion de area no llena su buffer con los trozos en vuelo (mascara sin la capa de fragmentos)", Regex.IsMatch(pr, @"OverlapSphereNonAlloc\(point, radius, bufferExplosion, ~\(1 << SP\.Presentation\.Fragmentador\.LayerSinRayos\)"));
            string fr = FuenteH1("Presentation/Fragmentador.cs");
            Check("H2: EsAdjunto no compara strings por nodo (sin t.name en el camino de rotura)", fr.Length > 0 && !Regex.IsMatch(fr, @"if \(t\.name == ""Adjuntos""\)"));
            Check($"H2: los trozos dejan de costar fisica pronto (asentar a {Fragmentador.SegundosParaAsentar:0.0} s, tope {Fragmentador.SegundosMaximosActivo:0.0} s)", Fragmentador.SegundosParaAsentar <= 1f && Fragmentador.SegundosMaximosActivo <= 2.5f);
            Check($"H2: el rehorneo del NavMesh en rafaga espera >= 2x el normal ({NavMeshViva.IntervaloEnRafaga:0.0} s vs {NavMeshViva.IntervaloMinimo:0.0} s)", NavMeshViva.IntervaloEnRafaga >= NavMeshViva.IntervaloMinimo * 2f);
            Check($"H2: Time.maximumDeltaTime acotado a {AjusteDeTiempoFisico.MaximoDeltaTime:0.00} s (sin espiral de pasos de fisica)", AjusteDeTiempoFisico.MaximoDeltaTime <= 0.1f);
            string ca = FuenteH1("Presentation/CascadaDeApoyos.cs");
            Check("H2: EsDintel no crea un string por collider (cache por instancia)", ca.Contains("esDintelCache"));
        }
    }
}
