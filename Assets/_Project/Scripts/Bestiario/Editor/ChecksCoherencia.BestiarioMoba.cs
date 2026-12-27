using SP.Bestiario;
using UnityEngine;

namespace SP.EditorTools
{
    public static partial class ChecksCoherencia
    {
        [Coherencia("COH-BES-20 bestiario en el MOBA: apagado no cambia nada; prendido da neutrales del catalogo, deterministas y con cuerpo")]
        static string BestiasEnMoba()
        {
            var antes = SP.Moba.NeutralesMoba.Proveedor; var cuerpo = SP.Moba.VistaMoba.CuerpoDeNeutral;
            try
            {
                NeutralesDelMoba.Registrar();
                if (SP.Moba.NeutralesMoba.Para(0, 0).Id != "chatarrero") return "apagado deberia salir el chatarrero";
                NeutralesDeBestiario.Activo = true;
                for (int p = 0; p < 2; p++)
                    for (int a = 0; a < 4; a++)
                    {
                        var n = SP.Moba.NeutralesMoba.Para(p, a);
                        if (CatalogoDeEnemigos.Todos.Count == 0 || n.Id == "chatarrero") return "no salio del bestiario";
                        if (n.Id != SP.Moba.NeutralesMoba.Para(p, a).Id) return "no es determinista";
                        var nodo = new GameObject("n").transform;
                        if (!SP.Moba.VistaMoba.CuerpoDeNeutral(nodo, n) || nodo.childCount == 0) return "sin cuerpo " + n.Id;
                        Object.DestroyImmediate(nodo.gameObject);
                    }
                return null;
            }
            finally { NeutralesDeBestiario.Activo = false; SP.Moba.NeutralesMoba.Proveedor = antes; SP.Moba.VistaMoba.CuerpoDeNeutral = cuerpo; }
        }
    }
}
