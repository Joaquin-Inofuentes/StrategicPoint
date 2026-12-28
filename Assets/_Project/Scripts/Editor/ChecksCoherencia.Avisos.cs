using System.Collections.Generic;
using System.Reflection;
using SP.Combat;
using UnityEditor;
using UnityEngine;

namespace SP.EditorTools
{
    // Avisos vistos en los logs de juego (SC_RTS y SC_Operacion).
    public static partial class ChecksCoherencia
    {
        // AddComponent<ProjectilePool>() + Configure (RTS): Awake corre sin prefab y no tiene que avisar.
        [Coherencia("COH-AVI-01")]
        public static List<string> Avi01_PoolPorCodigoSinAviso()
        {
            var f = new List<string>();
            var avisos = new List<string>();
            void Anotar(string m, string pila, LogType tipo) { if (m.Contains("[ProjectilePool]")) avisos.Add(m); }
            var previo = ProjectilePool.Activo;
            var g = new GameObject("PoolCoh");
            Application.logMessageReceived += Anotar;
            try
            {
                var pool = g.AddComponent<ProjectilePool>();
                typeof(ProjectilePool).GetMethod("Awake", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(pool, null);
                if (avisos.Count > 0) f.Add("Awake avisa antes de que Configure entregue el prefab: " + avisos[0]);
            }
            finally
            {
                Application.logMessageReceived -= Anotar;
                Object.DestroyImmediate(g);
                ProjectilePool.ReiniciarActivo();
                if (previo != null) previo.Registrar();
            }
            return f;
        }

        // Las hojas y jambas van con su BoxCollider en el prefab: agregarlo en runtime sobre una malla con batching estatico avisa
        // ("cannot determine their initial size from combined Static Meshes").
        [Coherencia("COH-AVI-02")]
        public static List<string> Avi02_PuertasDeAccesoConCollider()
        {
            var f = new List<string>();
            const string ruta = "Assets/_Project/Prefabs/Escena/Elementos/P_Op_9_Servidores_PuertasDeAcceso.prefab";
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(ruta);
            if (prefab == null) { f.Add("falta " + ruta); return f; }
            int piezas = 0;
            foreach (var t in prefab.GetComponentsInChildren<Transform>(true))
            {
                if (!(t.name.StartsWith("Hoja_") || t.name.StartsWith("Jamba_")) || t.name.EndsWith("_Franja")) continue;
                piezas++;
                var caja = t.GetComponent<BoxCollider>();
                if (caja == null || caja.size != Vector3.one || caja.center != Vector3.zero) f.Add(t.name + " sin BoxCollider del tamano del cubo");
            }
            if (piezas != 12) f.Add("se esperaban 12 hojas y jambas, hay " + piezas);
            return f;
        }
    }
}
