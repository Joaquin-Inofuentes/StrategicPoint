using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using SP.Presentation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SP.EditorTools
{
    // Fase Coherencia P3.9: mide Tutorial, Nivel 1 y Nivel 2 con los auditores existentes, antes y despues del parche de
    // runtime (aplicado en memoria: NO guarda ninguna escena) y escribe Docs/FASE_COHERENCIA/LIMPIEZA_NIVELES.md.
    //   -batchmode -nographics -quit -executeMethod SP.EditorTools.LimpiezaCoherencia.MedirDesdeCli
    public static class LimpiezaCoherencia
    {
        public const string Salida = "Docs/FASE_COHERENCIA/LIMPIEZA_NIVELES.md";

        static readonly string[][] Conjuntos =
        {
            new[] { "SC_Tutorial" },
            new[] { "SC_Gameplay" },
            new[] { "SC_Operacion", "SC_Operacion_Cuarteles", "SC_Operacion_Ruta", "SC_Operacion_Ciudad" },
        };

        [MenuItem("Strategic Point/Fase Coherencia/Medir limpieza de niveles")]
        public static void MedirDesdeCli()
        {
            var sb = new StringBuilder("# Limpieza de niveles (P3.9)\n\nMedido por `LimpiezaCoherencia.MedirDesdeCli` sin guardar escenas. A/B duplicados, coplanares = pares de caras, D interpenetracion, E props dentro de edificios, F flotantes o enterrados.\n");
            foreach (var conjunto in Conjuntos)
            {
                var rutas = conjunto.Select(Ruta).Where(r => r != null).ToList();
                if (rutas.Count == 0) { sb.AppendLine($"\n## {conjunto[0]}\n\nNo se encontro la escena."); continue; }
                for (int i = 0; i < rutas.Count; i++) EditorSceneManager.OpenScene(rutas[i], i == 0 ? OpenSceneMode.Single : OpenSceneMode.Additive);
                var antes = Contar();
                var raices = new List<GameObject>();
                for (int i = 0; i < SceneManager.sceneCount; i++) raices.AddRange(SceneManager.GetSceneAt(i).GetRootGameObjects());
                var informe = AjustesDeNivelCoherencia.Aplicar(raices);
                var despues = Contar();
                sb.AppendLine($"\n## {conjunto[0]}\n\n| Categoria | Antes | Despues |\n|---|---|---|");
                foreach (var k in antes.Keys) sb.AppendLine($"| {k} | {antes[k]} | {despues[k]} |");
                sb.AppendLine($"\nParche: {informe}");
            }
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);   // descarta los cambios en memoria
            Directory.CreateDirectory(Path.GetDirectoryName(Salida));
            File.WriteAllText(Salida, sb.ToString());
            Debug.Log("[LimpiezaCoherencia] " + Salida);
        }

        static string Ruta(string nombre) => AssetDatabase.FindAssets(nombre + " t:Scene").Select(AssetDatabase.GUIDToAssetPath)
            .FirstOrDefault(p => Path.GetFileNameWithoutExtension(p) == nombre);

        static SortedDictionary<string, int> Contar()
        {
            var escenas = new Scene[SceneManager.sceneCount];
            for (int i = 0; i < escenas.Length; i++) escenas[i] = SceneManager.GetSceneAt(i);
            var dup = AuditoriaDeSolapesR13.DuplicadosAyB();
            var caras = DetectorCarasSolapadas.Caras(escenas, out _, out _);
            return new SortedDictionary<string, int>
            {
                // Los ya apagados no se ven: solo cuentan las copias encendidas.
                { "A/B duplicados", dup.Count(h => h.renderer != null && h.renderer.enabled) },
                { "Coplanares", DetectorCarasSolapadas.Pares(caras).Count },
                { "D interpenetracion", AuditoriaDeSolapesR13.InterpenetracionesD(5000).Count },
                { "E dentro de edificios", AuditoriaDeSolapesR13.PropsEnEdificiosE(5000).Count },
                { "F flotantes/enterrados", AuditoriaDeSolapesR13.FlotantesYEnterradosF(5000).Count },
            };
        }
    }
}
