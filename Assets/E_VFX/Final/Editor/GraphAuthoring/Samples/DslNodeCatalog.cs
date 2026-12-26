// VFXFinal · WP-16 · contrato v1
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor.ShaderGraph;
using UnityEngine;

namespace DaVinci.VFXFinal.GraphAuthoring.Samples
{
    /// <summary>Vuelca todas las clases de nodo de Shader Graph con sus puertos y campos configurables (fuente de la tabla de DSL_GRAFOS.md).</summary>
    public static class DslNodeCatalog
    {
        [Serializable]
        public sealed class NodeInfo
        {
            public string ClassName;
            public string DisplayName;
            public string[] Inputs;
            public string[] Outputs;
            public string[] Settable;
            public string Error;
        }

        [Serializable]
        sealed class Catalog { public List<NodeInfo> Nodes = new List<NodeInfo>(); }

        public static void Dump(string path)
        {
            var cat = new Catalog();
            foreach (var t in SgInternals.AllNodeTypes().OrderBy(t => t.Name))
            {
                var info = new NodeInfo { ClassName = t.Name };
                try
                {
                    var node = (AbstractMaterialNode)Activator.CreateInstance(t);
                    info.DisplayName = node.name;
                    var ins = new List<MaterialSlot>();
                    var outs = new List<MaterialSlot>();
                    node.GetInputSlots(ins);
                    node.GetOutputSlots(outs);
                    info.Inputs = ins.Select(Describe).ToArray();
                    info.Outputs = outs.Select(Describe).ToArray();
                    info.Settable = SgInternals.SettableMembers(t).ToArray();
                }
                catch (Exception e)
                {
                    info.Error = e.GetType().Name + ": " + e.Message;
                }
                cat.Nodes.Add(info);
            }
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(path, JsonUtility.ToJson(cat, true));
            Debug.Log("[DSL] catálogo de nodos: " + cat.Nodes.Count + " -> " + path);
        }

        static string Describe(MaterialSlot s)
        {
            return s.RawDisplayName() + ":" + s.concreteValueType + (s.hidden ? " (oculto)" : "");
        }
    }
}
