using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SP.Ai.Goap
{
    // Visor de depuracion ([F9]): panel con meta y plan de cada unidad GOAP, cartel sobre la cabeza y linea al destino.
    public sealed class VisorGoap : MonoBehaviour
    {
        public bool visible;

        sealed class Ficha
        {
            public int version = -1;
            public string corta = "", larga = "";
            public LineRenderer linea;
        }

        readonly Dictionary<AgenteGoap, Ficha> fichas = new Dictionary<AgenteGoap, Ficha>(64);
        readonly StringBuilder sb = new StringBuilder(256);
        Material material;

        void Update()
        {
            var k = Keyboard.current;
            if (k != null && k.f9Key.wasPressedThisFrame) visible = !visible;
            var lista = ServicioGoap.Agentes;
            foreach (var f in fichas.Values) if (f.linea != null) f.linea.enabled = false;
            for (int i = 0; i < lista.Count; i++)
            {
                var a = lista[i];
                if (a == null || a.Soldado == null) continue;
                if (!fichas.TryGetValue(a, out var f)) fichas[a] = f = new Ficha { linea = CrearLinea() };
                if (f.version != a.Version) Redactar(a, f);
                if (visible && a.TieneDestino && a.Soldado.Health.IsAlive)
                {
                    f.linea.enabled = true;
                    f.linea.SetPosition(0, a.transform.position);
                    f.linea.SetPosition(1, a.Destino);
                }
            }
        }

        LineRenderer CrearLinea()
        {
            var go = new GameObject("LineaGoap");
            go.transform.SetParent(transform, false);
            var l = go.AddComponent<LineRenderer>();
            if (material == null)
            {
                var sh = Shader.Find("Universal Render Pipeline/Unlit");
                material = sh != null ? new Material(sh) { color = new Color(1f, 0.8f, 0.2f) } : null;
            }
            l.sharedMaterial = material;
            l.widthMultiplier = 0.08f;
            l.positionCount = 2;
            l.enabled = false;
            return l;
        }

        void Redactar(AgenteGoap a, Ficha f)
        {
            f.version = a.Version;
            var acciones = ServicioGoap.Acciones;
            sb.Clear();
            f.corta = a.TienePlan ? acciones[(int)a.ActoDelPlan(a.PasoActual)].Nombre : "-";
            sb.Append(a.Soldado.DisplayName).Append(" | ").Append(DominioDeSoldado.Metas[(int)a.Meta].Nombre).Append(" | ");
            for (int i = 0; i < a.LargoDelPlan; i++)
            {
                if (i > 0) sb.Append(" > ");
                if (i == a.PasoActual) sb.Append('[');
                sb.Append(acciones[(int)a.ActoDelPlan(i)].Nombre);
                if (i == a.PasoActual) sb.Append(']');
            }
            sb.Append("  {").Append(Hechos.Describir(a.HechosActuales)).Append('}');
            f.larga = sb.ToString();
        }

        void OnGUI()
        {
            if (!visible) return;
            var lista = ServicioGoap.Agentes;
            var cam = SP.Core.CamaraPrincipal.Actual;
            GUI.Box(new Rect(8, 8, 760, 24 + 18 * lista.Count), "GOAP  [F9]");
            for (int i = 0; i < lista.Count; i++)
            {
                if (lista[i] == null || !fichas.TryGetValue(lista[i], out var f)) continue;
                GUI.Label(new Rect(14, 28 + 18 * i, 750, 20), f.larga);
                if (cam == null) continue;
                var p = cam.WorldToScreenPoint(lista[i].transform.position + Vector3.up * 1.6f);
                if (p.z > 0f) GUI.Label(new Rect(p.x - 50, Screen.height - p.y, 140, 20), f.corta);
            }
        }
    }
}
