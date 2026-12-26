// VFXFinal · WP-19 · contrato v1
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Editor.Catalog;
using DaVinci.VFXFinal.GraphAuthoring;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.Pipeline
{
    /// <summary>
    /// Capturas de los grafos (anexo D, sección 5): la única tarea que necesita el Editor con ventana. Hoy
    /// <see cref="BatchEntry.CaptureGraphsInteractive"/> sólo escribe <c>PENDIENTES.md</c> (<see cref="WritePending"/>);
    /// <see cref="GraphShotSession"/> deja armada la máquina de estados para capturar con ventana. No se usa en batch.
    /// </summary>
    public static class GraphShots
    {
        public const string PendingFileName = "PENDIENTES.md";

        /// <summary>Lo que hay que capturar de un grafo.</summary>
        public sealed class Shot
        {
            public string AssetPath = string.Empty;
            public string BaseName = string.Empty;    // nombre del archivo sin extensión
            public string Kind = string.Empty;
            public int Groups = -1;                   // -1: no se pudo inspeccionar

            public string Complete => BaseName + "_completo.png";

            public string Properties => BaseName + "_propiedades.png";

            public string Group(int index)
            {
                return BaseName + "_grupo" + (index + 1).ToString("00") + ".png";
            }
        }

        /// <summary>Todos los grafos bajo la raíz, con su cantidad de grupos (si el DSL puede inspeccionarlos).</summary>
        public static List<Shot> Plan(PipelinePaths paths)
        {
            var plan = new List<Shot>();
            List<string> graphs = GraphValidator.FindGraphs(paths);
            for (int i = 0; i < graphs.Count; i++)
            {
                var shot = new Shot
                {
                    AssetPath = graphs[i],
                    BaseName = Path.GetFileNameWithoutExtension(graphs[i]),
                    Kind = GraphValidator.KindOf(graphs[i]),
                };

                try
                {
                    shot.Groups = shot.Kind == GraphValidator.KindVfx ? Vfx.Inspect(graphs[i]).Groups : Sg.Inspect(graphs[i]).Groups;
                }
                catch (Exception)
                {
                    shot.Groups = -1;
                }

                plan.Add(shot);
            }

            return plan;
        }

        /// <summary>Escribe <c>&lt;carpeta&gt;\PENDIENTES.md</c>: la lista de capturas a hacer, con el esquema de nombres.</summary>
        public static string WritePending(string outputFolder, IReadOnlyList<Shot> plan, ILog log)
        {
            var text = new StringBuilder();
            text.AppendLine("# Capturas de grafos pendientes");
            text.AppendLine();
            text.AppendLine("Generado por `BatchEntry.CaptureGraphsInteractive` (" + ReportWriter.UtcNow() + "). Anexo D, sección 5.");
            text.AppendLine();
            text.AppendLine("Cómo: abrir cada grafo (doble clic), maximizar la ventana, encuadrar todo (tecla A) y capturar;");
            text.AppendLine("después encuadrar cada grupo y capturarlo; por último, con el blackboard y el inspector del grafo");
            text.AppendLine("visibles, capturar las propiedades. Cada PNG mide al menos 1280 x 720.");
            text.AppendLine();
            text.AppendLine("Esquema de nombres (en esta carpeta):");
            text.AppendLine();
            text.AppendLine("- `<grafo>_completo.png`: el grafo entero");
            text.AppendLine("- `<grafo>_grupoNN.png`: un grupo por captura, `NN` = 01, 02... en el orden de los títulos numerados");
            text.AppendLine("- `<grafo>_propiedades.png`: blackboard + inspector del grafo");
            text.AppendLine();
            text.AppendLine("| # | Grafo | Tipo | Grupos | Archivos |");
            text.AppendLine("|---|---|---|---|---|");
            for (int i = 0; i < plan.Count; i++)
            {
                Shot shot = plan[i];
                string groups = shot.Groups < 0 ? "?" : shot.Groups.ToString();
                string files = "`" + shot.Complete + "`, "
                    + (shot.Groups > 0 ? "`" + shot.Group(0) + "` a `" + shot.Group(shot.Groups - 1) + "`, " : (shot.Groups < 0 ? "`" + shot.BaseName + "_grupoNN.png`, " : string.Empty))
                    + "`" + shot.Properties + "`";
                text.Append("| ").Append(i + 1).Append(" | `").Append(shot.AssetPath).Append("` | ").Append(shot.Kind)
                    .Append(" | ").Append(groups).Append(" | ").Append(files).AppendLine(" |");
            }

            if (plan.Count == 0)
            {
                text.AppendLine("| - | (todavía no hay grafos generados) | | | |");
            }

            string path = ReportWriter.WriteText(outputFolder, PendingFileName, text.ToString());
            log.Info("Lista de capturas de grafos: " + plan.Count + " grafos en " + path);
            return path;
        }
    }

    /// <summary>
    /// Máquina de estados de la captura con ventana (anexo D, sección 5), sobre <c>EditorApplication.update</c>: abre
    /// cada grafo, espera unos cuadros, captura la ventana enfocada completa y la cierra. Encuadrar cada grupo necesita
    /// la API interna de la vista del grafo: esas tomas quedan en <c>PENDIENTES.md</c>. Al terminar llama
    /// <paramref name="onFinished"/> (con la cantidad de capturas fallidas).
    /// </summary>
    public sealed class GraphShotSession
    {
        private const int FramesToSettle = 90;
        private const int MinWidth = 1280;
        private const int MinHeight = 720;

        private enum State { Open, Settle, Capture, Close, Done }

        private readonly IReadOnlyList<GraphShots.Shot> _plan;
        private readonly string _outputFolder;
        private readonly ILog _log;
        private readonly Action<int> _onFinished;
        private State _state;
        private int _index;
        private int _frames;
        private int _failures;
        private EditorWindow _window;

        public GraphShotSession(IReadOnlyList<GraphShots.Shot> plan, string outputFolder, ILog log, Action<int> onFinished)
        {
            _plan = plan ?? throw new ArgumentNullException(nameof(plan));
            _outputFolder = outputFolder;
            _log = log;
            _onFinished = onFinished;
        }

        public void Start()
        {
            Directory.CreateDirectory(_outputFolder);
            _index = 0;
            _state = _plan.Count > 0 ? State.Open : State.Done;
            EditorApplication.update += Tick;
        }

        private void Tick()
        {
            switch (_state)
            {
                case State.Open:
                    AssetDatabase.OpenAsset(AssetDatabase.LoadMainAssetAtPath(_plan[_index].AssetPath));
                    _frames = 0;
                    _state = State.Settle;
                    break;

                case State.Settle:
                    _frames++;
                    if (_frames == 2)
                    {
                        _window = EditorWindow.focusedWindow;
                        if (_window != null)
                        {
                            _window.maximized = true;
                        }
                    }

                    if (_frames >= FramesToSettle)
                    {
                        _state = State.Capture;
                    }

                    break;

                case State.Capture:
                    if (!CaptureWindow(_window, Path.Combine(_outputFolder, _plan[_index].Complete)))
                    {
                        _failures++;
                    }

                    _state = State.Close;
                    break;

                case State.Close:
                    if (_window != null)
                    {
                        _window.Close();
                        _window = null;
                    }

                    _index++;
                    _state = _index < _plan.Count ? State.Open : State.Done;
                    break;

                default:
                    EditorApplication.update -= Tick;
                    _log.Info("Capturas de grafos: " + _plan.Count + " grafos, " + _failures + " fallidas.");
                    _onFinished?.Invoke(_failures);
                    break;
            }
        }

        private bool CaptureWindow(EditorWindow window, string path)
        {
            if (window == null)
            {
                _log.Warn("No hay ventana enfocada para " + path);
                return false;
            }

            Rect rect = window.position;
            int width = (int)rect.width;
            int height = (int)rect.height;
            if (width < MinWidth || height < MinHeight)
            {
                _log.Warn("La ventana mide " + width + "x" + height + " (mínimo " + MinWidth + "x" + MinHeight + "): " + path);
            }

            Color[] pixels = InternalEditorUtility.ReadScreenPixel(rect.position, width, height);
            var texture = new Texture2D(width, height, TextureFormat.RGB24, false);
            try
            {
                texture.SetPixels(pixels);
                texture.Apply();
                File.WriteAllBytes(path, texture.EncodeToPNG());
                return true;
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(texture);
            }
        }
    }
}
