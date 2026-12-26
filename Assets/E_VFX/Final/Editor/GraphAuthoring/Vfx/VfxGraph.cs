// VFXFinal · WP-P3 · contrato v2-SP
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.VFX;
using UnityEngine;
using UnityEngine.VFX;

namespace DaVinci.VFXFinal.GraphAuthoring
{
    /// <summary>
    /// Grafo de VFX en construcción (Anexo B 11.3). Se crea con <see cref="Vfx.NewGraph"/>; <see cref="Save"/> valida
    /// (todo sistema dentro de un grupo numerado, nombres de propiedades y eventos), acomoda, escribe el .vfx,
    /// lo reimporta (compila) y devuelve un <see cref="VfxReport"/>. Si el asset ya existía, se reemplaza su contenido
    /// y se conserva el .meta (GUID). Lo que cambia entre VFX Graph 14.0.8 y 17.6 está en <see cref="VfxCompat"/>.
    /// </summary>
    public sealed class VfxGraph
    {
        internal const float ColumnWidth = 560f;
        internal const float ParameterOffset = 300f;

        internal readonly string AssetPath;
        internal readonly VisualEffectResource Resource;
        internal readonly VFXGraph Inner;
        internal readonly List<VfxSystem> Systems = new List<VfxSystem>();
        internal readonly List<VfxProperty> Properties = new List<VfxProperty>();
        internal readonly List<VfxEvent> EventList = new List<VfxEvent>();
        internal readonly List<(string title, VfxSystem[] systems)> GroupList = new List<(string, VfxSystem[])>();
        internal readonly List<(string title, string body, VfxSystem near)> StickyList = new List<(string, string, VfxSystem)>();
        internal readonly HashSet<string> ShaderGraphPaths = new HashSet<string>();
        bool saved;

        internal VfxGraph(string assetPath)
        {
            AssetPath = assetPath;
            EnsureFolder(Path.GetDirectoryName(assetPath)?.Replace('\\', '/'));
            Resource = VisualEffectResource.GetResourceAtPath(assetPath);
            if (Resource == null)
            {
                VisualEffectAssetEditorUtility.CreateNewAsset(assetPath);
                Resource = VisualEffectResource.GetResourceAtPath(assetPath);
            }
            if (Resource == null) throw new InvalidOperationException("No se pudo crear el VFX " + assetPath);
            Inner = VfxCompat.NewGraph(Resource);
            Inner.UIInfos.groupInfos = new VFXUI.GroupInfo[0];
            Inner.UIInfos.stickyNoteInfos = new VFXUI.StickyNoteInfo[0];
        }

        /// <summary>Propiedad expuesta (Blackboard). <paramref name="name"/> en PascalCase sin espacios ("FuerzaViento"):
        /// es el nombre que usa el código (<c>VisualEffect.SetFloat("FuerzaViento", ...)</c>).</summary>
        public VfxProperty Exposed(string name, VfxType type, object defaultValue, string tooltip)
        {
            if (Properties.Any(p => p.Name == name)) throw new InvalidOperationException("Propiedad repetida: " + name);
            var p = VfxInternals.CreateParameter(type, name, defaultValue, tooltip);
            Inner.AddChild(p);
            var prop = new VfxProperty(this, p, name, type);
            Properties.Add(prop);
            return prop;
        }

        /// <summary>Evento de entrada ("Disparar"). PascalCase sin espacios.</summary>
        public VfxEvent Event(string name)
        {
            var existing = EventList.FirstOrDefault(e => e.Name == name);
            if (existing != null) return existing;
            var ev = ScriptableObject.CreateInstance<VFXBasicEvent>();
            ev.SetSettingValue("eventName", name);
            Inner.AddChild(ev);
            var wrapped = new VfxEvent(ev, name);
            EventList.Add(wrapped);
            return wrapped;
        }

        /// <summary>Sistema de partículas: Initialize + Update enlazados (el Spawn se crea con SpawnBurst/SpawnRate).
        /// Bounds automáticos (simula aunque no se vea; usar <see cref="VfxSystem.Bounds"/> para fijarlos).</summary>
        public VfxSystem System(string name, int capacity, VfxSpace space)
        {
            if (Systems.Any(s => s.Name == name)) throw new InvalidOperationException("Sistema repetido: " + name);
            var s = new VfxSystem(this, name, capacity, space);
            Systems.Add(s);
            return s;
        }

        /// <summary>Grupo con título numerado ("1 · Chispas"). Los grupos se acomodan de izquierda a derecha en el orden declarado.</summary>
        public void Group(string numberedTitle, params VfxSystem[] systems)
        {
            GroupList.Add((numberedTitle, systems ?? new VfxSystem[0]));
        }

        /// <summary>Nota (sticky) encima del grupo que contiene a <paramref name="near"/>.</summary>
        public void Sticky(string title, string body, VfxSystem near)
        {
            StickyList.Add((title, body, near));
        }

        // ------------------------------------------------------------------ validación
        static readonly Regex Pascal = new Regex("^[A-Z][A-Za-z0-9]{2,31}$");

        internal List<string> Validate()
        {
            var problems = new List<string>();
            foreach (var p in Properties)
                if (!Pascal.IsMatch(p.Name)) problems.Add("Propiedad \"" + p.Name + "\": debe ser PascalCase sin espacios, 3–32 caracteres (ej. FuerzaViento).");
            foreach (var e in EventList)
                if (!Pascal.IsMatch(e.Name)) problems.Add("Evento \"" + e.Name + "\": debe ser PascalCase sin espacios (ej. Disparar).");
            foreach (var (title, systems) in GroupList)
            {
                var err = SgNaming.CheckGroupTitle(title);
                if (err != null) problems.Add("Grupo \"" + title + "\": " + err);
                if (systems.Length == 0) problems.Add("Grupo \"" + title + "\" vacío.");
            }
            foreach (var s in Systems)
            {
                int n = GroupList.Count(g => g.systems.Contains(s));
                if (n == 0) problems.Add("El sistema \"" + s.Name + "\" no está en ningún grupo (Group(\"1 · ...\", sistema)).");
                if (n > 1) problems.Add("El sistema \"" + s.Name + "\" está en más de un grupo.");
                if (s.Spawner == null) problems.Add("El sistema \"" + s.Name + "\" no tiene spawn (SpawnBurst o SpawnRate).");
                if (s.Outputs.Count == 0) problems.Add("El sistema \"" + s.Name + "\" no tiene salida (OutputQuad u OutputMesh).");
            }
            foreach (var (title, body, near) in StickyList)
            {
                if (near == null || !Systems.Contains(near)) problems.Add("Nota \"" + title + "\": falta el sistema de referencia.");
                if (string.IsNullOrWhiteSpace(body) || body.Trim().Length < SgInspector.MinNoteChars)
                    problems.Add("Nota \"" + title + "\": el texto debe tener al menos " + SgInspector.MinNoteChars + " caracteres.");
            }
            foreach (var p in Properties)
                if (!p.Inner.outputSlots[0].HasLink(true)) problems.Add("La propiedad \"" + p.Name + "\" no está conectada a nada.");
            return problems;
        }

        // ------------------------------------------------------------------ guardado
        /// <summary>Valida, acomoda, escribe, compila y devuelve el reporte. Lanza si la validación falla (sin escribir).</summary>
        public VfxReport Save()
        {
            if (saved) throw new InvalidOperationException("Save() ya se llamó para " + AssetPath);
            var problems = Validate();
            if (problems.Count > 0)
                throw new InvalidOperationException("VfxGraph.Save(" + AssetPath + ") rechazado:\n- " + string.Join("\n- ", problems));
            saved = true;

            VfxLayout.Apply(this);

            var logErrors = new List<string>();
            var logWarnings = new List<string>();
            void OnLog(string message, string stack, LogType type)
            {
                if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert) logErrors.Add(message);
                else if (type == LogType.Warning && message.IndexOf("vfx", StringComparison.OrdinalIgnoreCase) >= 0) logWarnings.Add(message);
            }

            Application.logMessageReceived += OnLog;
            try
            {
                Inner.SanitizeGraph();
                Inner.UpdateSubAssets();
                Inner.SetExpressionGraphDirty();
                // INT-3: sin cámara que dibuje cada cuadro (batch, estaciones fuera de cuadro en "ver todos", cámaras que
                // se dibujan a mano con Render()) un VFX con el culling por defecto queda "culled" y no simula: los
                // eventos se pierden y la captura sale vacía (visto con PS-04 y con la muestra DSL_Chispas). Las ráfagas
                // del showcase son cortas: se simulan siempre.
                Resource.cullingFlags = VFXCullingFlags.CullNone;
                VfxCompat.DisableInstancing(Resource); // G1 (C-10): en 17.6, sin instancing (ver VfxCompat)
                Resource.WriteAsset();
                VfxCompat.ImportCompiled(AssetPath);
            }
            finally
            {
                Application.logMessageReceived -= OnLog;
            }

            var report = VfxInspector.Build(AssetPath);
            report.ErrorMessages = report.ErrorMessages.Concat(logErrors).Distinct().ToArray();
            report.WarningMessages = report.WarningMessages.Concat(logWarnings).Distinct().ToArray();
            report.Errors = report.ErrorMessages.Length;
            report.Warnings = report.WarningMessages.Length;
            return report;
        }

        static void EnsureFolder(string folder)
        {
            if (string.IsNullOrEmpty(folder) || AssetDatabase.IsValidFolder(folder)) return;
            var parent = Path.GetDirectoryName(folder)?.Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(folder));
        }
    }
}
