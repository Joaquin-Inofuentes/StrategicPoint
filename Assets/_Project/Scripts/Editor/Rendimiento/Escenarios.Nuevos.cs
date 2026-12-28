using System.Collections.Generic;
using System.Linq;
using SP.Campana;
using SP.Zombis;

namespace SP.EditorTools
{
    // Escenarios que nombran codigo posterior al commit base: no se copian a ese arbol.
    public sealed partial class Escenario
    {
        static partial void Sumar(List<Escenario> l)
        {
            // Sal Negra corre con el director de la campana: los mismos capitulos, con su bot.
            foreach (var e in l.Where(x => x.Nombre.StartsWith("zombi_n")))
            {
                e.Vivos = () => SalNegraDirector.Activo.Nivel.Horda.CuantosVivos();
                e.Preparar = () =>
                {
                    SalNegraDirector.Automatica = true;
                    if (SalNegraDirector.Activo.Cine.Activa) SalNegraDirector.Activo.Cine.Cerrar();
                    return null;
                };
            }
            // La Libreta poblada: una mision del ultimo acto por mapa (la primera de cada uno).
            foreach (var m in Libreta.Misiones.Where(x => x.Campana.Acto.Numero == Libreta.Actos.Count()).GroupBy(x => x.Mapa).Select(g => g.First()))
                l.Add(Mision(m));
        }

        static Escenario Mision(MisionDeActo m) => new Escenario
        {
            Nombre = "libreta_" + m.Id, CuadrosDeAdelanto = 600, PasoDeAdelanto = 0.05f,
            Ruta = UnityEditor.AssetDatabase.FindAssets(m.Mapa + " t:Scene").Select(UnityEditor.AssetDatabase.GUIDToAssetPath)
                .First(p => System.IO.Path.GetFileNameWithoutExtension(p) == m.Mapa),
            Preparar = () =>
            {
                // La escena con la que arranca Play no avisa que se cargo: se entra como desde el menu.
                MisionActiva.Elegir(m);
                SP.Core.SceneLoader.CargarDirecto(m.Mapa);
                int cuadro = 0;
                return () => { if (++cuadro == 60) PlantarEscuadra(); };
            }
        };
    }
}
