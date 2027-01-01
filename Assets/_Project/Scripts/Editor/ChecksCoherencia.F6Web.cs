using System.Collections.Generic;
using UnityEngine;
using SP.UI;

namespace SP.EditorTools
{
    public static partial class ChecksCoherencia
    {
        [Coherencia("F6-WEB-PANTALLA: al cambiar el tamano de la pantalla en el navegador el pipeline se rearma una sola vez, cuando el tamano ya se asento")]
        static List<string> F6PantallaWeb()
        {
            var f = new List<string>();
            var go = new GameObject("F6PantallaWeb");
            try
            {
                var v = go.AddComponent<VigiaDePantallaWeb>();
                int Veces(int cuadros, int w, int h) { int n = 0; for (int i = 0; i < cuadros; i++) if (v.Avanzar(w, h)) n++; return n; }
                if (Veces(20, 1280, 720) != 0) f.Add("rearma sin que cambie el tamano");
                if (Veces(VigiaDePantallaWeb.CuadrosQuieto, 1600, 720) != 0) f.Add("rearma antes de que el tamano se asiente");
                if (Veces(20, 1600, 720) != 1) f.Add("no rearma exactamente una vez tras el cambio");
                int durante = 0;
                for (int i = 0; i < 20; i++) if (v.Avanzar(1000 + i, 720)) durante++;
                if (durante != 0) f.Add("rearma mientras el tamano sigue cambiando");
            }
            finally { Object.DestroyImmediate(go); }
            return f;
        }
    }
}
