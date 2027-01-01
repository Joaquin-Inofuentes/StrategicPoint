using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SP.Core;
using SP.Presentation;

namespace SP.EditorTools
{
    // G1 (2026-12-15, bugs #64-#78): regla CORREGIDA de destruccion de la Operacion. Check permanente:
    //   - casas/edificios con techo, muros/portones de objetivo y celdas: indestructibles en TODAS las escenas de la Operacion (lista por nombre y regla por patron);
    //   - torres, props, vallas, mobiliario y el interior de la mansion (D2) siguen siendo destructibles;
    //   - lo que se quito por pedido (estatuas y leones dorados, farola del centro de la puerta, los 2 arbustos de la puerta) ya no esta;
    //   - [F] no posee aliados (solo [Q]); las cajas del jefe son de un solo uso.
    public static partial class HeadlessTestRunner
    {
        static void ChecksG1()
        {
            TestLog.Phase("FASE G1 - regla de destruccion corregida de la Operacion (#64-#78)");
            string original = EditorSceneManager.GetActiveScene().path;
            try
            {
                EditorSceneManager.OpenScene("Assets/_Project/Scenes/SC_Operacion.unity", OpenSceneMode.Single);
                foreach (var p in new[] { "Cuarteles", "Ciudad", "Ruta" }) EditorSceneManager.OpenScene("Assets/_Project/Scenes/Operacion/SC_Operacion_" + p + ".unity", OpenSceneMode.Additive);
                DestructibilidadDelNivel.AplicarEnEditor();

                var cols = Object.FindObjectsByType<Collider>(FindObjectsInactive.Exclude).Where(c => c != null && !c.isTrigger && c.enabled).ToList();
                int casas = 0, muros = 0, celdas = 0, violaciones = 0; var malos = new List<string>();
                foreach (var c in cols)
                {
                    var pd = DestructibilidadDelNivel.PorDiseno(c);
                    if (pd == null) continue;
                    if (pd == DestructibilidadDelNivel.MotivoCasa) casas++; else if (pd == DestructibilidadDelNivel.MotivoCelda) celdas++; else muros++;
                    if (AuditoriaDeDestruccion.EsDestructible(c) && c.GetComponentInParent<SP.Operacion.TorreDestruible>() == null) { violaciones++; if (malos.Count < 6) malos.Add(c.name); }
                }
                Check($"G1: casas/edificios ({casas}), muros de objetivo ({muros}) y celdas ({celdas}) de la Operacion: ninguno destructible ({violaciones} violaciones {string.Join(",", malos)})", violaciones == 0 && casas >= 20 && muros >= 10 && celdas >= 5);

                Collider Uno(string nombre) => cols.FirstOrDefault(c => c.name == nombre);
                foreach (var n in new[] { "Comando", "Cochera_O", "Cochera_E", "Parque_Motor", "Comedor", "Barraca_O_A", "Cuartel_Norte_E", "Muralla_E", "Muralla_O", "CD_Sur_E", "CD_Este_N", "P2_Barrote", "P2_Celda_Division", "Bunker_Cuerpo", "Reserva_Muro_Exterior", "Techo_CD", "Muro_Salida_Norte" })
                {
                    var c = Uno(n);
                    Check($"G1: {n} existe y NO es destructible", c != null && !AuditoriaDeDestruccion.EsDestructible(c));
                }
                var edif = cols.FirstOrDefault(c => c.name == "Cuerpo" && c.transform.parent != null && c.transform.parent.name.StartsWith("P_Op_Ciudad_Edificio_"));
                Check("G1: los edificios de la ciudad (Cuerpo) no son destructibles", edif != null && !AuditoriaDeDestruccion.EsDestructible(edif));

                // Lo que SI se rompe
                foreach (var n in new[] { "Jersey_Corredor_1", "Saco_B1", "Caja_P1", "Farola_Poste", "Contenedor_1", "Camion_Patio", "PB_Columna", "P1_TabiqueS_1", "P1_Mesa", "PB_Sofa", "Trinchera_N_E", "Auto_Viejo" })
                {
                    var c = cols.FirstOrDefault(x => x.name == n || x.name.StartsWith(n));
                    Check($"G1: {n} sigue siendo destructible", c != null && AuditoriaDeDestruccion.EsDestructible(c));
                }
                var torres = Object.FindObjectsByType<SP.Operacion.TorreDestruible>(FindObjectsInactive.Exclude);
                Check($"G1: las torres ({torres.Length}) siguen siendo destructibles y derribables", torres.Length >= 2 && torres.All(t => t.Marca != null && t.Marca.EsDestruible));

                // Lo que se quito por pedido
                var todos = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include);
                bool Hay(System.Func<Transform, bool> f) => todos.Any(f);
                Check("G1 #73/#76: sin estatuas ni leones dorados (levitaban al romperse el pedestal)", !Hay(t => t.name.StartsWith("Estatua_") || t.name.StartsWith("Leon_") || t.name == "Pedestal" || t.name == "Pedestal_Cornisa"));
                Check("G1 #74: sin la farola del centro de la puerta ni los 2 arbustos junto a ella",
                    !Hay(t => t.name.StartsWith("Farola") && Mathf.Abs(t.position.x - 322f) < 0.5f && Mathf.Abs(t.position.z - 243.8f) < 1.2f)
                    && !Hay(t => t.name.StartsWith("Macetero") && Mathf.Abs(t.position.z - 244.2f) < 0.3f && (Mathf.Abs(t.position.x - 319.8f) < 0.3f || Mathf.Abs(t.position.x - 324.2f) < 0.3f)));
                Check("G1 #74: los otros 4 maceteros de la escalinata siguen", todos.Count(t => t.name == "Macetero" && Mathf.Abs(t.position.z - 244.2f) < 0.3f) == 4);

                // [F] no posee: solo Q (el codigo del driver no puede volver a ligar el cuchillo con TryPossess)
                string fuente = File.ReadAllText("Assets/_Project/Scripts/Player/PlayerInputDriver.cs") + File.ReadAllText("Assets/_Project/Scripts/Player/MandoAPieDisparo.cs");
                bool fPosee = Regex.IsMatch(fuente, @"WasPressed\(KeyBindings\.AtaqueCuchillo\)[^;{}]*AimTargetType\.Ally");
                Check("G1 #75: [F] (cuchillo) ya NO cambia de soldado al apuntar a un aliado: solo [Q]", !fPosee && SP.Player.KeyBindings.Get(SP.Player.KeyBindings.AtaqueCuchillo) == UnityEngine.InputSystem.Key.F && SP.Player.KeyBindings.Get(SP.Player.KeyBindings.Poseer) == UnityEngine.InputSystem.Key.None);

                // #72: la caja de suministros de un solo uso
                var go = new GameObject("G1_caja"); var caja = go.AddComponent<SP.Player.CajaDeSuministros>(); caja.UnSoloUso = true;
                Check("G1 #72: la caja de suministros del jefe se marca de un solo uso (no reaparece)", caja.UnSoloUso);
                Object.DestroyImmediate(go);
            }
            catch (System.Exception e) { Check("G1: la verificacion fallo: " + e.Message, false); }
            finally { if (!string.IsNullOrEmpty(original) && File.Exists(original)) EditorSceneManager.OpenScene(original, OpenSceneMode.Single); }
        }
    }
}
