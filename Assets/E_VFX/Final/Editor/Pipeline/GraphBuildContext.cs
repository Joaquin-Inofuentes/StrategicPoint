// VFXFinal · WP-19 · contrato v1
using System;
using System.Collections.Generic;
using System.IO;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.GraphAuthoring;

namespace DaVinci.VFXFinal.Editor.Pipeline
{
    /// <summary>
    /// <see cref="IGraphBuildContext"/> del pipeline: valida rutas (sólo <c>Shaders/</c> y <c>VFXGraphs/</c>, con la
    /// extensión correcta), crea la carpeta, anota qué grafos pidió cada builder y delega en el DSL (<c>Sg</c>, <c>Vfx</c>).
    /// Después de cada builder, <see cref="EndBuilder"/> verifica que cada grafo pedido exista en disco (que el builder
    /// haya llamado <c>Save()</c>).
    /// </summary>
    public sealed class GraphBuildContext : IGraphBuildContext
    {
        private readonly PipelinePaths _paths;
        private readonly List<string> _requested = new List<string>();
        private readonly List<string> _allGraphs = new List<string>();
        private readonly AssetLedger _ledger = new AssetLedger();

        public GraphBuildContext(PipelinePaths paths, ILog log)
        {
            _paths = paths ?? throw new ArgumentNullException(nameof(paths));
            Log = log ?? throw new ArgumentNullException(nameof(log));
        }

        public ILog Log { get; }

        /// <summary>Lo que anotó el builder en curso.</summary>
        public AssetLedger Ledger => _ledger;

        /// <summary>Todos los grafos (rutas completas) pedidos en la corrida, en orden.</summary>
        public IReadOnlyList<string> AllGraphs => _allGraphs;

        public SgGraph ShaderGraph(string relativePath, SgTarget target)
        {
            if (target == null)
            {
                throw new ArgumentNullException(nameof(target), "ShaderGraph(" + relativePath + "): falta el target (SgTarget.UrpLit, ...).");
            }

            string assetPath = Prepare(relativePath, "Shaders", ".shadergraph");
            return Sg.NewGraph(assetPath, target);
        }

        public SgGraph SubGraph(string relativePath)
        {
            string assetPath = Prepare(relativePath, "Shaders", ".shadersubgraph");
            return Sg.NewSubGraph(assetPath);
        }

        public VfxGraph VfxGraph(string relativePath)
        {
            string assetPath = Prepare(relativePath, "VFXGraphs", ".vfx");
            return Vfx.NewGraph(assetPath);
        }

        public string SharedSubGraph(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("SharedSubGraph: falta el nombre (\"SGS_RampaCalor\", \"VFXS_DireccionCono\").", nameof(name));
            }

            string bare = Path.GetFileNameWithoutExtension(name.Trim());
            var candidates = new List<string>();
            if (bare.StartsWith("VFXS_", StringComparison.Ordinal))
            {
                candidates.Add(_paths.Root + "/VFXGraphs/SubGraphs/" + bare + ".vfxblock");
                candidates.Add(_paths.Root + "/VFXGraphs/SubGraphs/" + bare + ".vfxoperator");
            }
            else
            {
                candidates.Add(_paths.Root + "/Shaders/SubGraphs/" + bare + ".shadersubgraph");
            }

            for (int i = 0; i < candidates.Count; i++)
            {
                if (File.Exists(PipelinePaths.ToFileSystem(candidates[i])))
                {
                    return candidates[i];
                }
            }

            throw new InvalidOperationException("Falta el subgraph compartido " + bare + " (se buscó en "
                + string.Join(" y ", candidates) + "). Lo genera SharedSubGraphs (WP-16c) o la rebanada dueña "
                + "(por ejemplo SGS_CapaSangre la crea SH-OP-04); revisar el orden de los builders.");
        }

        /// <summary>Empieza un builder: limpia lo anotado.</summary>
        public void BeginBuilder()
        {
            _requested.Clear();
            _ledger.Clear();
        }

        /// <summary>Termina un builder: lanza si algún grafo pedido no quedó escrito en disco.</summary>
        public void EndBuilder(string builderName)
        {
            var missing = new List<string>();
            for (int i = 0; i < _requested.Count; i++)
            {
                if (!File.Exists(PipelinePaths.ToFileSystem(_requested[i])))
                {
                    missing.Add(_requested[i]);
                }
            }

            if (missing.Count > 0)
            {
                throw new InvalidOperationException(builderName + " pidió grafos que no quedaron escritos (¿falta Save()?): "
                    + string.Join(", ", missing));
            }
        }

        private string Prepare(string relativePath, string folder, string extension)
        {
            string assetPath = _paths.Generated(relativePath, extension);
            string relative = _paths.ToRelative(assetPath);
            if (!relative.StartsWith(folder + "/", StringComparison.Ordinal))
            {
                throw new ArgumentException("La ruta " + relativePath + " debe estar bajo " + folder + "/ (los "
                    + extension + " sólo van ahí).", nameof(relativePath));
            }

            AssetFolders.EnsureFor(assetPath);
            bool existed = File.Exists(PipelinePaths.ToFileSystem(assetPath));
            _ledger.Record(assetPath, !existed);
            _requested.Add(assetPath);
            if (!_allGraphs.Contains(assetPath))
            {
                _allGraphs.Add(assetPath);
            }

            return assetPath;
        }
    }
}
