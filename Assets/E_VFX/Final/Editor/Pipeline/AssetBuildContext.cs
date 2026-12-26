// VFXFinal · WP-19 · contrato v1
using System;
using System.Collections.Generic;
using System.IO;
using DaVinci.VFXFinal.Catalog;
using DaVinci.VFXFinal.Composition;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Editor.Catalog;
using DaVinci.VFXFinal.Editor.Shared;
using DaVinci.VFXFinal.Editor.Showcase;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DaVinci.VFXFinal.Editor.Pipeline
{
    /// <summary>
    /// <see cref="IAssetBuildContext"/> del pipeline. Todo es "cargar o crear": nunca borra un asset (el GUID y las
    /// referencias se conservan). Valida que cada ruta caiga en una carpeta generada y anota en el
    /// <see cref="Ledger"/> qué creó o actualizó el builder en curso.
    /// </summary>
    public sealed class AssetBuildContext : IAssetBuildContext
    {
        private readonly PipelinePaths _paths;
        private readonly SeedSet _seeds;
        private readonly AssetLedger _ledger = new AssetLedger();
        private readonly List<StationBuilder> _stations = new List<StationBuilder>();

        /// <param name="seeds">seeds ya importados (para <see cref="Station"/> y <see cref="Definition"/>); puede ser null</param>
        public AssetBuildContext(PipelinePaths paths, SeedSet seeds, ILog log)
        {
            _paths = paths ?? throw new ArgumentNullException(nameof(paths));
            _seeds = seeds;
            Log = log ?? throw new ArgumentNullException(nameof(log));
        }

        public ILog Log { get; }

        public AssetLedger Ledger => _ledger;

        // ------------------------------------------------------------------ IAssetBuildContext

        public UnityEngine.Material Material(string relativePath, string shaderGraphRelativePath, Action<UnityEngine.Material> setup)
        {
            string assetPath = _paths.Generated(relativePath, ".mat");
            if (string.IsNullOrEmpty(shaderGraphRelativePath))
            {
                throw new ArgumentException("Material(" + relativePath + "): falta la ruta del grafo del shader.", nameof(shaderGraphRelativePath));
            }

            string shaderPath = _paths.ToAssetPath(shaderGraphRelativePath);
            var shader = AssetDatabase.LoadAssetAtPath<Shader>(shaderPath);
            if (shader == null)
            {
                throw new InvalidOperationException("Material(" + relativePath + "): no hay shader importado en " + shaderPath
                    + " (¿el grafo no se generó o tiene errores?).");
            }

            var material = AssetDatabase.LoadAssetAtPath<UnityEngine.Material>(assetPath);
            bool created = material == null;
            if (created)
            {
                RejectForeignAsset(assetPath, typeof(UnityEngine.Material));
                AssetFolders.EnsureFor(assetPath);
                material = new UnityEngine.Material(shader) { name = Path.GetFileNameWithoutExtension(assetPath) };
                AssetDatabase.CreateAsset(material, assetPath);
            }
            else if (material.shader != shader)
            {
                material.shader = shader;
            }

            setup?.Invoke(material);
            EditorUtility.SetDirty(material);
            _ledger.Record(assetPath, created);
            return material;
        }

        public T Data<T>(string relativePath, Action<T> setup) where T : ScriptableObject
        {
            string assetPath = _paths.Generated(relativePath, ".asset");
            T data = LoadOrCreate<T>(assetPath, typeof(T), out bool created);
            setup?.Invoke(data);
            EditorUtility.SetDirty(data);
            _ledger.Record(assetPath, created);
            return data;
        }

        public GameObject Prefab(string relativePath, Func<GameObject> build)
        {
            if (build == null)
            {
                throw new ArgumentNullException(nameof(build));
            }

            string assetPath = _paths.Generated(relativePath, ".prefab");
            bool created = AssetDatabase.LoadMainAssetAtPath(assetPath) == null;
            if (created)
            {
                RejectForeignAsset(assetPath, typeof(GameObject));
            }

            AssetFolders.EnsureFor(assetPath);
            GameObject temporary = null;
            try
            {
                temporary = build();
                if (temporary == null)
                {
                    throw new InvalidOperationException("Prefab(" + relativePath + "): la función de armado devolvió null.");
                }

                GameObject saved = PrefabUtility.SaveAsPrefabAsset(temporary, assetPath, out bool success);
                if (!success || saved == null)
                {
                    throw new InvalidOperationException("Prefab(" + relativePath + "): SaveAsPrefabAsset falló.");
                }

                _ledger.Record(assetPath, created);
                return saved;
            }
            finally
            {
                if (temporary != null)
                {
                    Object.DestroyImmediate(temporary);
                }
            }
        }

        public UnityEngine.Mesh Mesh(string name)
        {
            UnityEngine.Mesh mesh = SharedAssets.LoadMesh(name);
            if (mesh == null)
            {
                throw new InvalidOperationException("Mesh(\"" + name + "\"): la forja compartida no tiene esa malla (Meshes/"
                    + name + ".asset; la genera SharedAssets, WP-16c).");
            }

            return mesh;
        }

        public Texture2D Texture(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Texture: falta el nombre.", nameof(name));
            }

            string folder = _paths.Root + "/Textures";
            if (AssetDatabase.IsValidFolder(folder))
            {
                string[] guids = AssetDatabase.FindAssets(name + " t:Texture2D", new[] { folder });
                for (int i = 0; i < guids.Length; i++)
                {
                    string path = AssetDatabase.GUIDToAssetPath(guids[i]);
                    if (string.Equals(Path.GetFileNameWithoutExtension(path), name, StringComparison.Ordinal))
                    {
                        var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                        if (texture != null)
                        {
                            return texture;
                        }
                    }
                }
            }

            throw new InvalidOperationException("Texture(\"" + name + "\"): no hay una textura con ese nombre en " + folder + ".");
        }

        public AudioClip Audio(string name)
        {
            AudioClip clip = SharedAssets.LoadAudio(name);
            if (clip == null)
            {
                throw new InvalidOperationException("Audio(\"" + name + "\"): la forja compartida no tiene ese audio (Audio/"
                    + name + ".wav; lo genera SharedAssets, WP-16c).");
            }

            return clip;
        }

        public T Load<T>(string relativePath) where T : Object
        {
            string assetPath = _paths.ToAssetPath(relativePath);
            var asset = AssetDatabase.LoadAssetAtPath<T>(assetPath);
            if (asset == null)
            {
                throw new InvalidOperationException("Load<" + typeof(T).Name + ">(" + relativePath + "): no existe " + assetPath
                    + " (o no es de ese tipo).");
            }

            return asset;
        }

        public StationBuilder Station(string effectCode)
        {
            SeedDto seed = RequireSeed(effectCode, "Station");
            EffectDefinition definition = Definition(effectCode);
            if (definition == null)
            {
                // Antes del primer paso de catálogo: la definición se crea en su ruta final (Data/Catalog/<C>_<S>.asset)
                // desde el seed, con el mismo GUID que después completa CatalogBuilder. Así la referencia que guarde el
                // prefab de la estación no queda rota (una instancia temporal no se puede serializar en un prefab).
                definition = CatalogBuilder.LoadOrCreateDefinition(_paths, seed, out bool created);
                _ledger.Record(_paths.DefinitionAsset(seed.code, seed.slug), created);
            }

            string prefabPath = _paths.StationPrefab(seed.code, seed.slug);
            AssetFolders.EnsureFor(prefabPath);
            bool existed = AssetDatabase.LoadMainAssetAtPath(prefabPath) != null;
            var station = new StationBuilder(definition, prefabPath, Log);
            _stations.Add(station);
            _ledger.Record(prefabPath, !existed);
            return station;
        }

        public T ModelInstaller<T>() where T : ModelInstallerAsset
        {
            return InstallerAt<T>(ModelInstallerAssets.ModelPath(_paths, typeof(T)));
        }

        public T SharedInstaller<T>() where T : InstallerAsset
        {
            return InstallerAt<T>(ModelInstallerAssets.SharedPath(_paths, typeof(T)));
        }

        public EffectDefinition Definition(string effectCode)
        {
            if (string.IsNullOrEmpty(effectCode))
            {
                return null;
            }

            SeedDto seed = _seeds != null ? _seeds.Find(effectCode) : null;
            if (seed != null)
            {
                var byPath = AssetDatabase.LoadAssetAtPath<EffectDefinition>(_paths.DefinitionAsset(seed.code, seed.slug));
                if (byPath != null)
                {
                    return byPath;
                }
            }

            var catalog = AssetDatabase.LoadAssetAtPath<EffectCatalog>(_paths.CatalogAsset);
            return catalog != null ? catalog.Find(effectCode) : null;
        }

        // ------------------------------------------------------------------ ciclo por builder

        /// <summary>Empieza un builder: limpia lo anotado.</summary>
        public void BeginBuilder()
        {
            _ledger.Clear();
            _stations.Clear();
        }

        /// <summary>INT-3 (<c>-vfxContinue</c>): el builder lanzó; descarta las estaciones a medio armar sin lanzar.</summary>
        public void AbandonBuilder()
        {
            for (int i = 0; i < _stations.Count; i++)
            {
                try
                {
                    if (_stations[i].Root != null)
                    {
                        _stations[i].Discard();
                    }
                }
                catch (Exception exception)
                {
                    Log.Warn("No se pudo descartar la estación de " + _stations[i].EffectCode + ": " + exception.Message);
                }
            }

            _stations.Clear();
        }

        /// <summary>
        /// Termina un builder: si pidió una estación y no la guardó (<c>Save()</c>), destruye el temporal y lanza (el
        /// prefab de la estación no existiría o quedaría viejo).
        /// </summary>
        public void EndBuilder(string builderName)
        {
            var unsaved = new List<string>();
            for (int i = 0; i < _stations.Count; i++)
            {
                GameObject root = _stations[i].Root;
                if (root != null)
                {
                    unsaved.Add(_stations[i].EffectCode);
                    Object.DestroyImmediate(root);
                }
            }

            _stations.Clear();
            if (unsaved.Count > 0)
            {
                throw new InvalidOperationException(builderName + " armó la estación de " + string.Join(", ", unsaved)
                    + " pero no llamó Save().");
            }
        }

        // ------------------------------------------------------------------ ayudas

        private T InstallerAt<T>(string assetPath) where T : ScriptableObject
        {
            T installer = LoadOrCreate<T>(assetPath, typeof(T), out bool created);
            if (created)
            {
                _ledger.Record(assetPath, true);
            }

            return installer;
        }

        /// <summary>Carga el asset de tipo <typeparamref name="T"/> o crea uno de <paramref name="concreteType"/>.</summary>
        internal static T LoadOrCreate<T>(string assetPath, Type concreteType, out bool created) where T : ScriptableObject
        {
            var existing = AssetDatabase.LoadAssetAtPath<T>(assetPath);
            if (existing != null)
            {
                created = false;
                return existing;
            }

            if (concreteType.IsAbstract)
            {
                throw new InvalidOperationException("No se puede crear " + assetPath + ": " + concreteType.FullName + " es abstracto.");
            }

            RejectForeignAsset(assetPath, concreteType);
            AssetFolders.EnsureFor(assetPath);
            var instance = (T)ScriptableObject.CreateInstance(concreteType);
            if (instance == null)
            {
                throw new InvalidOperationException("ScriptableObject.CreateInstance(" + concreteType.FullName + ") devolvió null"
                    + " (¿el archivo no se llama como la clase?).");
            }

            instance.name = Path.GetFileNameWithoutExtension(assetPath);
            AssetDatabase.CreateAsset(instance, assetPath);
            created = true;
            return instance;
        }

        /// <summary>Si en la ruta hay un asset de otro tipo, lanza: nunca se borra para recrearlo.</summary>
        internal static void RejectForeignAsset(string assetPath, Type expected)
        {
            Object other = AssetDatabase.LoadMainAssetAtPath(assetPath);
            if (other != null)
            {
                throw new InvalidOperationException("En " + assetPath + " ya hay un " + other.GetType().Name + " y se esperaba "
                    + expected.Name + ". No se borra (perdería el GUID): corregir la ruta o mover el asset a mano.");
            }
        }

        private SeedDto RequireSeed(string effectCode, string operation)
        {
            SeedDto seed = _seeds != null ? _seeds.Find(effectCode) : null;
            if (seed == null)
            {
                throw new InvalidOperationException(operation + "(\"" + effectCode + "\"): no hay seed con ese código en "
                    + _paths.Seeds + ".");
            }

            return seed;
        }
    }
}
