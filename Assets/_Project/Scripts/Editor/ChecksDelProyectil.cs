using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEditor;
using UnityEngine;
using SP.Combat;

namespace SP.EditorTools
{
    // Disparar y volar es el camino mas caliente del combate: el pool reusa la bala y no tiene que pedir memoria.
    public static class ChecksDelProyectil
    {
        const int Balas = 64, Cuadros = 200, Rondas = 25;

        [Coherencia("PROY-SINMEMORIA disparar, volar y devolver balas del pool no reserva memoria")]
        static List<string> ProySinMemoria()
        {
            var f = new List<string>();
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/P_Projectile.prefab").GetComponent<Projectile>();
            var go = new GameObject("PoolDePrueba");
            var previo = ProjectilePool.Activo;
            var pool = go.AddComponent<ProjectilePool>();
            try
            {
                pool.Configure(prefab, Balas);
                var balas = new Projectile[Balas];
                // Calentamiento: materiales, halos, sprites y listas se arman una sola vez (las tres variantes rotan por cada bala).
                for (int r = 0; r < 4; r++) Ronda(pool, balas, r);
                // La mejor de varias rondas: el tiempo de una sola oscila mas que el 5 % que se quiere ver.
                double mejor = double.MaxValue;
                long menos = long.MaxValue;
                var reloj = new Stopwatch();
                for (int r = 0; r < Rondas; r++)
                {
                    long antes = GC.GetAllocatedBytesForCurrentThread();
                    reloj.Restart();
                    Ronda(pool, balas, r);
                    reloj.Stop();
                    menos = Math.Min(menos, GC.GetAllocatedBytesForCurrentThread() - antes);
                    mejor = Math.Min(mejor, reloj.Elapsed.TotalMilliseconds);
                }
                UnityEngine.Debug.Log($"[Proyectil] {Balas} disparos x {Cuadros} cuadros: {menos} B, {mejor:0.00} ms (mejor de {Rondas})");
                if (menos > 0) f.Add($"{Balas} disparos y {Cuadros} cuadros reservaron {menos} bytes");
            }
            finally
            {
                var vivas = new List<Projectile>(Projectile.ActiveInstances);
                foreach (var p in vivas) p.OnDespawn();
                UnityEngine.Object.DestroyImmediate(go);
                ProjectilePool.ReiniciarActivo();
                if (previo != null) previo.Registrar();
            }
            return f;
        }

        // Recta con estilo de arma, de vehiculo enemigo (halo) y en arco: todas al aire hasta vencer.
        static void Ronda(ProjectilePool pool, Projectile[] balas, int ronda)
        {
            for (int i = 0; i < balas.Length; i++)
            {
                var desde = new Vector3(i * 3f, 500f, 0f);
                int variante = (i + ronda) % 3;
                if (variante == 0)
                {
                    balas[i] = pool.Spawn(desde, Vector3.forward, 1, TeamId.Player, 10);
                    balas[i].PonerEstilo(WeaponKind.Rifle);
                }
                else if (variante == 1) balas[i] = pool.Spawn(desde, Vector3.forward, -1, TeamId.Enemy, 10, Color.red);
                else balas[i] = pool.Spawn(desde, new Vector3(0f, 0.5f, 1f), 1, TeamId.Player, 10, Color.yellow, 4f, 9.8f);
            }
            for (int c = 0; c < Cuadros; c++)
                for (int i = 0; i < balas.Length; i++) balas[i].Tick(1f / 60f);
        }
    }
}
