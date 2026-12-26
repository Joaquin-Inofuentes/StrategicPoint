// VFXFinal · WP-16c · contrato v1
// Punto de entrada del pipeline para las forjas compartidas: genera las mallas (Meshes/*.asset), el JSON de las piezas del muro
// prefracturado y los audios (Audio/*.wav). Es idempotente: una malla que ya existe se rellena en el mismo objeto (conserva el
// GUID) y un .wav con el mismo contenido no se reescribe.
using System;
using System.IO;
using System.Text;
using DaVinci.VFXFinal.Core;
using UnityEditor;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.Shared
{
    public static class SharedAssets
    {
        public const string MeshFolder = "Assets/E_VFX/Final/Meshes";
        public const string AudioFolder = "Assets/E_VFX/Final/Audio";

        /// <summary>Nombre (sin carpeta) del JSON con centro, tamaño y etapa de cada pieza del muro prefracturado.</summary>
        public const string WallDataFileName = "M_Muro_Prefracturado_Piezas.json";

        /// <summary>Genera todas las mallas, el JSON del muro y los audios. Las excepciones suben al pipeline.</summary>
        public static void BuildAll(ILog log)
        {
            EnsureFolder(MeshFolder);
            EnsureFolder(AudioFolder);
            BuildMeshes(log);
            BuildWallData(log);
            BuildAudio(log);
            AssetDatabase.SaveAssets();
        }

        /// <summary>Malla del catálogo ya generada (Meshes/&lt;name&gt;.asset), o null si todavía no existe.</summary>
        public static Mesh LoadMesh(string name)
        {
            return AssetDatabase.LoadAssetAtPath<Mesh>(MeshFolder + "/" + name + ".asset");
        }

        /// <summary>Audio ya generado (Audio/&lt;name&gt;.wav), o null si todavía no existe.</summary>
        public static AudioClip LoadAudio(string name)
        {
            return AssetDatabase.LoadAssetAtPath<AudioClip>(AudioFolder + "/" + name + ".wav");
        }

        // ------------------------------------------------------------------ mallas

        private static void BuildMeshes(ILog log)
        {
            int created = 0;
            int updated = 0;
            System.Collections.Generic.List<RawMesh> all = MeshForge.BuildAll();
            for (int i = 0; i < all.Count; i++)
            {
                RawMesh raw = all[i];
                string problem = raw.Validate();
                if (problem != null)
                {
                    throw new InvalidOperationException("SharedAssets: la malla '" + raw.Name + "' no es válida: " + problem);
                }

                string path = MeshFolder + "/" + raw.Name + ".asset";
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

            log.Info("SharedAssets: mallas " + all.Count + " (nuevas " + created + ", actualizadas " + updated + ").");
        }

        private static void BuildWallData(ILog log)
        {
            string assetPath = MeshFolder + "/" + WallDataFileName;
            string json = MeshForge.WallPiecesJson();
            string full = FullPath(assetPath);
            if (File.Exists(full) && File.ReadAllText(full, new UTF8Encoding(false)) == json)
            {
                return;
            }

            File.WriteAllText(full, json, new UTF8Encoding(false));
            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceSynchronousImport);
            log.Info("SharedAssets: datos del muro prefracturado escritos en " + assetPath + ".");
        }

        // ------------------------------------------------------------------ audio

        private static void BuildAudio(ILog log)
        {
            int written = 0;
            int configured = 0;
            System.Collections.Generic.IReadOnlyList<string> names = AudioForge.AllNames();
            for (int i = 0; i < names.Count; i++)
            {
                string name = names[i];
                string assetPath = AudioFolder + "/" + name + ".wav";
                string full = FullPath(assetPath);
                byte[] bytes = AudioForge.SynthesizeWav(name);
                if (!File.Exists(full) || !SameBytes(File.ReadAllBytes(full), bytes))
                {
                    File.WriteAllBytes(full, bytes);
                    written++;
                }

                AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceSynchronousImport);
                var importer = AssetImporter.GetAtPath(assetPath) as AudioImporter;
                if (importer == null)
                {
                    throw new InvalidOperationException("SharedAssets: Unity no importó '" + assetPath + "' como audio.");
                }

                if (ConfigureImporter(importer, name))
                {
                    importer.SaveAndReimport();
                    configured++;
                }
            }

            log.Info("SharedAssets: audios " + names.Count + " (escritos " + written + ", importador ajustado " + configured + ").");
        }

        /// <summary>Mono; los de bucle y los cortos en PCM que se descomprime al cargar; los largos sin bucle en Vorbis. Devuelve true si cambió algo.</summary>
        private static bool ConfigureImporter(AudioImporter importer, string name)
        {
            bool changed = false;
            if (!importer.forceToMono)
            {
                importer.forceToMono = true;
                changed = true;
            }

            if (importer.loadInBackground)
            {
                importer.loadInBackground = false;
                changed = true;
            }

            bool vorbis = !AudioNames.IsLoop(name) && AudioForge.DurationSeconds(name) > 2.5;
            var desired = new AudioImporterSampleSettings
            {
                loadType = vorbis ? AudioClipLoadType.CompressedInMemory : AudioClipLoadType.DecompressOnLoad,
                compressionFormat = vorbis ? AudioCompressionFormat.Vorbis : AudioCompressionFormat.PCM,
                quality = 0.7f,
                sampleRateSetting = AudioSampleRateSetting.PreserveSampleRate,
                sampleRateOverride = 0,
            };

            AudioImporterSampleSettings current = importer.defaultSampleSettings;
            bool same = current.loadType == desired.loadType
                && current.compressionFormat == desired.compressionFormat
                && current.sampleRateSetting == desired.sampleRateSetting
                && (!vorbis || Mathf.Abs(current.quality - desired.quality) < 1e-4f);
            if (!same)
            {
                importer.defaultSampleSettings = desired;
                changed = true;
            }

            return changed;
        }

        // ------------------------------------------------------------------ ayudas

        private static bool SameBytes(byte[] a, byte[] b)
        {
            if (a.Length != b.Length)
            {
                return false;
            }

            for (int i = 0; i < a.Length; i++)
            {
                if (a[i] != b[i])
                {
                    return false;
                }
            }

            return true;
        }

        private static string FullPath(string assetPath)
        {
            string projectRoot = Path.GetDirectoryName(Application.dataPath);
            return Path.GetFullPath(Path.Combine(projectRoot, assetPath));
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
