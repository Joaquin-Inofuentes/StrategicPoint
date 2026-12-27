using System.Collections.Generic;
using System.Reflection;
using SP.Presentation;
using UnityEngine;

namespace SP.EditorTools
{
    public static partial class ChecksCoherencia
    {
        // COH-MAT-01: cachear y repintar el color de un obstaculo o vehiculo con un shader sin _Color no tira errores (daban 7 al cargar la Operacion).
        [Coherencia("COH-MAT-01")]
        public static List<string> Mat01_ShadersSinColor()
        {
            var f = new List<string>();
            Application.LogCallback oyente = (msg, pila, tipo) => { if (tipo != LogType.Log && tipo != LogType.Warning) f.Add(msg); };
            foreach (var nombre in new[] { "VFXFinal/SH-TR-02_VidrioRoto", "VFXFinal/SH-OP-04_SangreEscurrida" })
            {
                var shader = Shader.Find(nombre);
                if (shader == null) { f.Add("falta el shader " + nombre); continue; }
                var mat = new Material(shader);
                if (mat.HasProperty("_Color") || mat.HasProperty("_BaseColor")) f.Add(nombre + " ya tiene color: la prueba no cubre nada");
                var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
                go.GetComponent<Renderer>().sharedMaterial = mat;
                Application.logMessageReceived += oyente;
                try
                {
                    var obstaculo = go.AddComponent<ObstacleMarker>();
                    typeof(ObstacleMarker).GetMethod("CacheIfNeeded", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(obstaculo, null);
                    var vehiculo = go.AddComponent<SP.Vehicles.Vehicle>();
                    vehiculo.RefreshOccupancyColor();
                    go.AddComponent<VehicleFxReactor>().Bootstrap();
                }
                finally
                {
                    Application.logMessageReceived -= oyente;
                    Object.DestroyImmediate(go);
                    Object.DestroyImmediate(mat);
                }
            }
            return f;
        }
    }
}
