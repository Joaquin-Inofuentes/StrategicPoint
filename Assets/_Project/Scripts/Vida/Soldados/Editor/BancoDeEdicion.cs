using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SP.Actors;
using SP.Ai;
using SP.Combat;
using SP.Core;
using SP.Vida;
using SP.Vida.Tropa;

namespace SP.EditorTools
{
    // Arma en edicion lo que la tropa necesita para simular y para medir siluetas y animaciones.
    public static class BancoDeTropaEdicion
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

        // Corre el hecho de arena 'deHecho' con el tipo 'sujeto' puesto en el. true = cumplido.
        public static bool Correr(string deHecho, string sujeto, out string detalle, out float tardo)
        {
            var hecho = RepartoDeTropa.CrearClase(deHecho).Hecho();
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
                    if (Array.IndexOf(Environment.GetCommandLineArgs(), "-traza") >= 0 && Mathf.RoundToInt(t / dt) % 20 == 0)
                    {
                        var v = s.Arena.Sujeto; var c = s.Arena.Conducta;
                        var e = c.Enemigo(200f, 0f, false);
                        Debug.Log($"[VidaSol] TRAZA {sujeto} t={t:0} pos={v.transform.position - s.Arena.Origen} estado={c.Estado} cerebro={v.Brain.State} dist={(e != null ? c.Distancia(e.transform.position) : -1f):0.0} disparos={c.Arma.Disparos} {hecho.Detalle(s.Arena)}");
                    }
                    if (hecho.Cumplido(s.Arena)) break;
                }
                tardo = t;
                detalle = hecho.Detalle(s.Arena) + " estado=" + s.Arena.Conducta.Estado;
                return hecho.Cumplido(s.Arena);
            }
        }

        // Cuerpo suelto (sin conducta) para siluetas y animaciones.
        public static CuerpoDeTropa Cuerpo(FichaDeSoldado f, Vector3 pos, out GameObject go)
        {
            go = UnityEngine.Object.Instantiate(Prefab(Aliado), pos + Vector3.up * SoldierMotor.PivoteSobrePiso, Quaternion.identity);
            go.name = f.Rotulo + " (muestra)";
            var s = go.GetComponent<Soldier>();
            s.Configure(go.name, TeamId.Player, RoleType.Assault, f.Vida);
            s.Bootstrap();
            var look = go.AddComponent<SoldierLook>();
            look.Aplicar();
            var cuerpo = new CuerpoDeTropa(f, go.transform, go.GetComponentInChildren<Animator>(true));
            // El fusil del juego no se ve en los tipos con arma propia.
            if (cuerpo.Equipo.OcultaArmaDelJuego)
                foreach (var r in go.GetComponentsInChildren<Renderer>(true))
                    if (r.name == "WeaponVisual") r.enabled = false;
            return cuerpo;
        }
    }
}
