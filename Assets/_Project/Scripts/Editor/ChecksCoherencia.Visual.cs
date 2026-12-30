using System.Collections.Generic;
using System.Linq;
using SP.Efectos;
using UnityEditor;
using UnityEngine;

namespace SP.EditorTools
{
    // COH-VIS: hallazgos visuales de la auditoria que no deben volver.
    public static partial class ChecksCoherencia
    {
        [Coherencia("COH-VIS-01")]
        public static List<string> MaterialesTransparentesEnSuCola()
        {
            // A1: un material transparente copiado con cola opaca se ve como un cuadrado oscuro.
            var fallas = new List<string>();
            var carpetas = new[] { "Assets/E_VFX/Final/Data/Game/Bridge/Materials" };
            foreach (var guid in AssetDatabase.FindAssets("t:Material", carpetas))
            {
                var ruta = AssetDatabase.GUIDToAssetPath(guid);
                if (!ruta.Contains("MarcadorImpacto")) continue;
                var m = AssetDatabase.LoadAssetAtPath<Material>(ruta);
                if (m.renderQueue < 2500) fallas.Add($"{ruta}: cola {m.renderQueue}");
            }
            return fallas;
        }

        [Coherencia("COH-VIS-02")]
        public static List<string> ElClimaYaInfluye()
        {
            var fallas = new List<string>();
            bool antes = InfluenciaDeCampo.Activa;
            try
            {
                InfluenciaDeCampo.Activa = true;
                float oido = InfluenciaDeCampo.OidoEfectivo;
                InfluenciaDeCampo.Lluvia = true;
                if (!Mathf.Approximately(InfluenciaDeCampo.OidoEfectivo, oido * InfluenciaDeCampo.OidoConLluvia)) fallas.Add("la lluvia no baja el oido");
            }
            finally { InfluenciaDeCampo.Lluvia = false; InfluenciaDeCampo.Activa = antes; }
            return fallas;
        }

        [Coherencia("COH-VIS-03")]
        public static List<string> NivelesClasicosSinCajasNiVacio()
        {
            var fallas = new List<string>();
            foreach (var escena in new[] { "SC_Tutorial", "SC_Gameplay", "SC_Operacion" })
            {
                var deps = AssetDatabase.GetDependencies($"Assets/_Project/Scenes/{escena}.unity", false);
                foreach (var parte in new[] { "_bloques.asset", "_lomas.asset" })
                    if (!deps.Any(d => d.EndsWith(escena + parte))) fallas.Add($"{escena}: falta {parte} (correr SuavizadoDeClasicos.Correr)");
            }
            return fallas;
        }

        [Coherencia("COH-VIS-04")]
        public static List<string> CadaNivelTieneFondoDeMinimapa()
        {
            var fallas = new List<string>();
            foreach (var escena in MinimapaHorneado.Escenas)
                if (Resources.Load<GameObject>(SP.Presentation.FondoDeMinimapa.Carpeta + escena) == null) fallas.Add(escena + ": sin fondo (correr MinimapaHorneado.Correr)");
            return fallas;
        }

        [Coherencia("COH-VIS-07")]
        public static List<string> ElSueloNoSeAchaflana()
        {
            // Un piso achaflanado hunde su cara de arriba y deja ver la capa oscura de abajo (franjas negras en la Operacion).
            var fallas = new List<string>();
            foreach (var guid in AssetDatabase.FindAssets("_bloques t:Mesh", new[] { "Assets/_Project/Art/Suavizado" }))
            {
                var ruta = AssetDatabase.GUIDToAssetPath(guid);
                foreach (var m in AssetDatabase.LoadAllAssetsAtPath(ruta).OfType<Mesh>())
                {
                    var p = m.name.Split('_');   // b_x_y_z_variante, medidas en quintos de metro
                    if (p.Length == 5 && SuavizadoDeClasicos.EsLosa(new Vector3(int.Parse(p[1]), int.Parse(p[2]), int.Parse(p[3])) / 5f))
                        fallas.Add($"{ruta}: {m.name} es un piso (correr SuavizadoDeClasicos.Correr)");
                }
            }
            return fallas.Distinct().ToList();
        }
    }
}
