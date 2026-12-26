// VFXFinal · WP-17 · contrato v2-SP
// Escribe en Meshes/ las siete mallas F2. Idempotente: una malla que ya existe se rellena en el mismo objeto (conserva el
// GUID) y la forja no toca nada fuera de esas siete rutas.
using System;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Editor.Shared;
using UnityEditor;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.F2
{
    public static class F2Assets
    {
        /// <summary>Misma carpeta que las mallas de Fase 1 (Assets/E_VFX/Final/Meshes).</summary>
        public const string MeshFolder = SharedAssets.MeshFolder;

        /// <summary>Ruta del asset de una malla F2 por nombre.</summary>
        public static string PathOf(string name)
        {
            return MeshFolder + "/" + name + ".asset";
        }

        /// <summary>Malla F2 ya generada, o null si todavía no existe.</summary>
        public static Mesh LoadMesh(string name)
        {
            return AssetDatabase.LoadAssetAtPath<Mesh>(PathOf(name));
        }

        /// <summary>Genera (o actualiza en el lugar) las siete mallas. Lanza si alguna no es válida.</summary>
        public static void BuildMeshes(ILog log)
        {
            if (log == null)
            {
                throw new ArgumentNullException(nameof(log));
            }

            EnsureFolder(MeshFolder);
            int created = 0;
            int updated = 0;
            var all = F2MeshForge.BuildAll();
            for (int i = 0; i < all.Count; i++)
            {
                RawMesh raw = all[i];
                string problem = raw.Validate();
                if (problem != null)
                {
                    throw new InvalidOperationException("F2Assets: la malla '" + raw.Name + "' no es válida: " + problem);
                }

                string path = PathOf(raw.Name);
                var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
                if (existing != null)
                {
                    MeshForge.Fill(existing, raw);
                    EditorUtility.SetDirty(existing);
                    updated++;
                }
                else
                {
                    var mesh = new Mesh();
                    MeshForge.Fill(mesh, raw);
                    AssetDatabase.CreateAsset(mesh, path);
                    created++;
                }
            }

            AssetDatabase.SaveAssets();
            log.Info("F2Assets: mallas " + all.Count + " (nuevas " + created + ", actualizadas " + updated + ").");
        }

        private static void EnsureFolder(string assetPath)
        {
            if (AssetDatabase.IsValidFolder(assetPath))
            {
                return;
            }

            int slash = assetPath.LastIndexOf('/');
            string parent = assetPath.Substring(0, slash);
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, assetPath.Substring(slash + 1));
        }
    }
}
