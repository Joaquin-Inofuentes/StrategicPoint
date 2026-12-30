using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SP.Actors;
using SP.Ai;
using SP.Combat;
using SP.Core;
using SP.Tropa;
using SP.Tropa.Tipos;

namespace SP.EditorTools
{
    // Arma en edicion una arena donde un tipo se mide por lo que hace.
    public static class BancoDeTipos
    {
        public const string Aliado = "Assets/_Project/Prefabs/P_Soldier_Ally.prefab";
        public const string Enemigo = "Assets/_Project/Prefabs/P_Soldier_Enemy.prefab";
        public const string Bala = "Assets/_Project/Prefabs/P_Projectile.prefab";

        public static GameObject Prefab(string ruta) => AssetDatabase.LoadAssetAtPath<GameObject>(ruta);

        public sealed class Sesion : IDisposable
        {
            public readonly Arena Arena;
            readonly SueloDeArena suelo;
            readonly GameObject raiz;

            public Sesion()
            {
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                ActorRegistry.Clear();
                ObrasDeTropa.Limpiar();
                Coberturas.Registrar();
                raiz = new GameObject("Banco");
                suelo = new SueloDeArena(raiz.transform, Vector3.zero, 100f, new Color(0.3f, 0.3f, 0.27f));
                var pool = new GameObject("Proyectiles").AddComponent<ProjectilePool>();
                pool.transform.SetParent(raiz.transform);
                pool.Configure(Prefab(Bala).GetComponent<Projectile>(), 40);
                pool.Registrar();
                Arena = new Arena(Vector3.zero, Prefab(Aliado), Prefab(Enemigo), new GameObject("Arena").transform);
            }

            public void Paso(HechoDeArena hecho, float dt)
            {
                Arena.Avanzar(dt);
                Physics.SyncTransforms();
                WorldSimulationDriver.Step(dt);
                var balas = Projectile.ActiveInstances.ToArray();
                foreach (var p in balas) if (p != null) p.Tick(dt);
                hecho?.Paso(Arena, dt);
            }

            public void Dispose()
            {
                Arena.Desmontar();
                suelo.Quitar();
                ProjectilePool.ReiniciarActivo();
                ActorRegistry.Clear();
                if (raiz != null) UnityEngine.Object.DestroyImmediate(raiz);
            }
        }

        static Dictionary<ClaseDeTropa, Type> hechos;
        public static HechoDeArena HechoDe(ClaseDeTropa clase)
        {
            if (hechos == null)
            {
                hechos = new Dictionary<ClaseDeTropa, Type>();
                foreach (var t in typeof(BancoDeTipos).Assembly.GetTypes())
                    if (Attribute.GetCustomAttribute(t, typeof(HechoDeAttribute)) is HechoDeAttribute a) hechos.Add(a.Clase, t);
            }
            return hechos.TryGetValue(clase, out var x) ? (HechoDeArena)Activator.CreateInstance(x) : throw new InvalidOperationException("sin hecho de arena para " + clase);
        }

        // Corre el hecho de arena de 'deQuien' con 'sujeto' puesto en su lugar. true = cumplido.
        public static bool Correr(ClaseDeTropa deQuien, ClaseDeTropa sujeto, out string detalle, out float tardo)
        {
            var hecho = HechoDe(deQuien);
            UnityEngine.Random.InitState(12345);
            using (var s = new Sesion())
            {
                s.Arena.PonerSujeto(sujeto);
                hecho.Montar(s.Arena);
                const float dt = 0.05f;
                float t = 0f;
                while (t < hecho.Segundos)
                {
                    s.Paso(hecho, dt); t += dt;
                    if (hecho.Cumplido(s.Arena)) break;
                }
                tardo = t;
                detalle = hecho.Detalle(s.Arena) + " estado=" + (s.Arena.Vivo != null && s.Arena.Vivo.Conducta != null ? s.Arena.Conducta.Estado : "-");
                return hecho.Cumplido(s.Arena);
            }
        }
    }
}
