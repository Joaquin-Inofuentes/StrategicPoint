// VFXFinal · WP-25 · contrato v2-SP
using System.Collections.Generic;
using DaVinci.VFXFinal.Bridge.Levels;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DaVinci.VFXFinal.Integration.SP.Effects
{
    /// <summary>
    /// Recorre las escenas integradas (la principal y los sectores cargados) por sus raíces, sin <c>Find*</c>: lo que
    /// usan el registro, el enlace de vistas dirigidas y el intercambio de materiales al cargarse un sector.
    /// </summary>
    public static class SpLoadedScenes
    {
        /// <summary>La principal y los sectores de la Operación que estén cargados.</summary>
        public static void CollectIntegrated(Scene main, List<Scene> into)
        {
            into.Clear();
            if (main.IsValid() && main.isLoaded)
            {
                into.Add(main);
            }

            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                Scene scene = SceneManager.GetSceneAt(i);
                if (scene.isLoaded && scene != main && SegmentMasks.FromSectorScene(scene.name) != SegmentMask.None)
                {
                    into.Add(scene);
                }
            }
        }

        /// <summary>Componentes T de toda la escena (también los inactivos), agregados a <paramref name="into"/>.</summary>
        public static void Collect<T>(Scene scene, List<T> into, List<GameObject> roots, List<T> scratch) where T : Component
        {
            if (!scene.IsValid() || !scene.isLoaded)
            {
                return;
            }

            roots.Clear();
            scene.GetRootGameObjects(roots);
            for (int i = 0; i < roots.Count; i++)
            {
                scratch.Clear();
                roots[i].GetComponentsInChildren(true, scratch);
                into.AddRange(scratch);
            }

            scratch.Clear();
            roots.Clear();
        }

        /// <summary>Tramo de una escena de sector (None para la principal).</summary>
        public static SegmentMask SegmentOf(Scene scene)
        {
            return SegmentMasks.FromSectorScene(scene.name);
        }
    }
}
