using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using SP.Actors;
using SP.Ai;
using SP.Combat;
using SP.Core;

namespace SP.EditorTools
{
    // El cerebro corre cada cuadro para todos los soldados: se mide cuanto pide y cuanto tarda un combate fijo.
    public static class ChecksDeLaIA
    {
        const int PorBando = 8, Calentamiento = 120, Cuadros = 300, Rondas = 9;
        const float Dt = 1f / 30f, Altura = 500f;

        [Coherencia("IA-COSTO los cuadros de la IA en combate, cobertura y repliegue se miden (bytes y ms)")]
        static List<string> IaCosto()
        {
            var f = new List<string>();
            double mejor = double.MaxValue;
            long menos = long.MaxValue;
            bool pausa = AiBrain.IAPausada;
            var azar = UnityEngine.Random.state;
            try
            {
                AiBrain.IAPausada = false;
                for (int r = 0; r < Rondas; r++)
                {
                    var escena = new Escena();
                    try
                    {
                        UnityEngine.Random.InitState(1234);
                        escena.Armar();
                        for (int c = 0; c < Calentamiento; c++) escena.Cuadro(null);
                        var reloj = new Stopwatch();
                        long antes = GC.GetAllocatedBytesForCurrentThread();
                        for (int c = 0; c < Cuadros; c++) escena.Cuadro(reloj);
                        menos = Math.Min(menos, GC.GetAllocatedBytesForCurrentThread() - antes);
                        mejor = Math.Min(mejor, reloj.Elapsed.TotalMilliseconds);
                        if (r == 0) UnityEngine.Debug.Log($"[IA] estados al final: {escena.Resumen()}");
                    }
                    finally { escena.Limpiar(); }
                }
                UnityEngine.Debug.Log($"[IA] {PorBando * 2} soldados x {Cuadros} cuadros: {menos} B, {mejor:0.00} ms (mejor de {Rondas})");
            }
            finally { AiBrain.IAPausada = pausa; UnityEngine.Random.state = azar; }
            return f;
        }

        sealed class Escena
        {
            readonly List<GameObject> objetos = new List<GameObject>();
            readonly List<Soldier> soldados = new List<Soldier>();

            GameObject Cubo(Vector3 pos, Vector3 tam)
            {
                var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
                go.transform.position = pos;
                go.transform.localScale = tam;
                objetos.Add(go);
                return go;
            }

            internal void Armar()
            {
                Cubo(new Vector3(0f, Altura - 0.5f, 10f), new Vector3(60f, 1f, 60f));
                for (int i = 0; i < 6; i++)
                {
                    Cubo(new Vector3(-12f + i * 5f, Altura + 0.52f, 5f), new Vector3(2.3f, 1.05f, 0.7f));
                    Cubo(new Vector3(-10f + i * 5f, Altura + 0.52f, 15f), new Vector3(2.3f, 1.05f, 0.7f));
                }
                Physics.SyncTransforms();
                Coberturas.Registrar();
                var pool = new GameObject("PoolDeIA");
                objetos.Add(pool);
                var balas = pool.AddComponent<ProjectilePool>();
                balas.Configure(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/P_Projectile.prefab").GetComponent<Projectile>(), 64);
                for (int i = 0; i < PorBando * 2; i++)
                {
                    bool aliado = i < PorBando;
                    var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/P_Soldier_" + (aliado ? "Ally" : "Enemy") + ".prefab");
                    var pos = new Vector3(-10f + (i % PorBando) * 3f, Altura + 0.8f, aliado ? 1f : 19f);
                    var go = UnityEngine.Object.Instantiate(prefab, pos, Quaternion.Euler(0f, aliado ? 0f : 180f, 0f));
                    objetos.Add(go);
                    var s = go.GetComponent<Soldier>();
                    s.Configure("IA" + i, aliado ? TeamId.Player : TeamId.Enemy, aliado ? RoleType.Assault : RoleType.Enemy, 5000);
                    if (s.Weapon != null) s.Weapon.SetPool(balas);
                    s.Brain.ConfigurarAlcances(24f, 13f);
                    s.Brain.CoberturaPropia = true;
                    soldados.Add(s);
                }
                // Dos aliados malheridos: recorren el repliegue.
                for (int i = 0; i < 2; i++) soldados[i].Health.RestaurarVida(1500);
                Physics.SyncTransforms();
            }

            internal void Cuadro(Stopwatch reloj)
            {
                reloj?.Start();
                for (int i = 0; i < soldados.Count; i++) soldados[i].Brain.Tick(Dt);
                reloj?.Stop();
                var vivas = Projectile.ActiveInstances;
                for (int i = vivas.Count - 1; i >= 0; i--) if (i < vivas.Count) vivas[i].Tick(Dt);
                Physics.SyncTransforms();
            }

            internal string Resumen()
            {
                var sb = new System.Text.StringBuilder();
                foreach (var s in soldados)
                    sb.Append(s.Brain.State).Append(s.Brain.EnCobertura ? "+cob" : "").Append(s.Brain.EnRepliegue ? "+rep" : "").Append(' ');
                int elegidas = 0, repliegues = 0;
                foreach (var s in soldados) { elegidas += s.Brain.CoberturasElegidas; repliegues += s.Brain.Repliegues; }
                return sb + "| coberturas " + elegidas + " repliegues " + repliegues;
            }

            internal void Limpiar()
            {
                foreach (var p in new List<Projectile>(Projectile.ActiveInstances)) p.OnDespawn();
                var alDestruir = typeof(AiBrain).GetMethod("OnDestroy", BindingFlags.NonPublic | BindingFlags.Instance);
                foreach (var s in soldados)
                {
                    alDestruir.Invoke(s.Brain, null);   // en modo edicion Unity no lo llama y quedarian suscriptos
                    ActorRegistry.Unregister(s);
                }
                foreach (var o in objetos) UnityEngine.Object.DestroyImmediate(o);
                ProjectilePool.ReiniciarActivo();
                Coberturas.Registrar();
            }
        }
    }
}
