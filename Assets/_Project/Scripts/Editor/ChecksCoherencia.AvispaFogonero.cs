using System;
using System.Collections.Generic;
using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Efectos;
using SP.Enemigos;

namespace SP.EditorTools
{
    // Comprobaciones de los paquetes P3.1 (dron) y P3.2 (fogonero). Simulan con Tick(dt), sin modo Play.
    public static partial class ChecksCoherencia
    {
        const float PasoDeEnemigo = 0.05f;

        static string ConEnemigos(Func<List<GameObject>, string> prueba)
        {
            var creados = new List<GameObject>();
            bool antes = InfluenciaDeCampo.Activa;
            InfluenciaDeCampo.Limpiar();
            InfluenciaDeCampo.Activa = false;
            try { return prueba(creados); }
            finally
            {
                InfluenciaDeCampo.Activa = antes;
                foreach (var go in creados)
                {
                    if (go == null) continue;
                    ActorRegistry.Unregister(go.GetComponent<Soldier>());
                    UnityEngine.Object.DestroyImmediate(go);
                }
            }
        }

        static Soldier SoldadoDePrueba(List<GameObject> creados, TeamId bando, Vector3 posicion, int vida = 1000)
        {
            var go = new GameObject("Prueba_" + bando + "_" + creados.Count);
            creados.Add(go);
            go.transform.position = posicion;
            go.AddComponent<BoxCollider>();
            go.AddComponent<Health>();
            go.AddComponent<SoldierMotor>();
            var cuerpo = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cuerpo.transform.SetParent(go.transform, false);
            UnityEngine.Object.DestroyImmediate(cuerpo.GetComponent<Collider>());
            var s = go.AddComponent<Soldier>();
            s.Configure(go.name, bando, default, vida);
            if (s.Health == null) throw new Exception("soldado de prueba sin vida");
            return s;
        }

        static void Simular(EnemigoDeCampo e, float segundos)
        {
            for (float t = 0f; t < segundos; t += PasoDeEnemigo) e.Tick(PasoDeEnemigo);
        }

        static string RevisarModelo(EnemigoDeCampo e, Vector3 colision)
        {
            if (e.Modelo == null) return "sin modelo";
            int piezas = e.Modelo.GetComponentsInChildren<MeshRenderer>(true).Length;
            if (piezas < 8) return "el modelo tiene " + piezas + " piezas";
            foreach (var r in e.GetComponentsInChildren<Renderer>(true))
                if (r.enabled && !r.transform.IsChildOf(e.Modelo)) return "quedo visible " + r.name + " del cuerpo humano";
            var caja = e.GetComponent<BoxCollider>();
            if (caja == null || (caja.size - colision).magnitude > 0.01f) return "collider fuera de tamano";
            return null;
        }

        // 60 s contra un aliado inmovil: fases en orden, al menos un dano y todo dano precedido por un aviso de 0,8 s o mas.
        static string SimularAtaque<T>(EnemigoDeCampo e, Soldier aliado, Func<T> fase, T[] orden) where T : struct
        {
            int siguiente = 0, golpes = 0, vida = aliado.Health.Current;
            float avisoDesde = -1f;
            for (float t = 0f; t < 60f; t += PasoDeEnemigo)
            {
                e.Tick(PasoDeEnemigo);
                if (siguiente < orden.Length && EqualityComparer<T>.Default.Equals(fase(), orden[siguiente])) siguiente++;
                if (e.Avisando && avisoDesde < 0f) avisoDesde = e.InicioDelAviso;
                if (aliado.Health.Current >= vida) continue;
                vida = aliado.Health.Current;
                golpes++;
                if (e.Ataques < 1 || avisoDesde < 0f || e.AnticipacionDelUltimoAtaque < KitDeEnemigo.AvisoMinimo)
                    return "dano sin aviso de " + KitDeEnemigo.AvisoMinimo + " s";
            }
            if (siguiente < orden.Length) return "no llego a la fase " + orden[siguiente];
            return golpes == 0 ? "no aplico dano" : null;
        }

        static string RevisarTope<T>(List<GameObject> creados, Func<Soldier, T> aplicar, int tope) where T : EnemigoDeCampo
        {
            int ya = EnemigoDeCampo.CuantosVivos<T>(), hechos = 0;
            for (int i = 0; i < tope + 2; i++)
                if (aplicar(SoldadoDePrueba(creados, TeamId.Enemy, new Vector3(100f + i * 3f, 0.8f, 0f), 100)) != null) hechos++;
            return ya + hechos == tope ? null : "tope simultaneo: " + (ya + hechos) + " en vez de " + tope;
        }

        [Coherencia("COH-ENE-01")]
        public static List<string> Ene01_Dron()
        {
            var fallas = new List<string>();
            void Anotar(string f) { if (f != null) fallas.Add(f); }

            Anotar(ConEnemigos(c =>
            {
                var aliado = SoldadoDePrueba(c, TeamId.Player, new Vector3(0f, 0.8f, 18f));
                var dron = EnemigoDron.Aplicar(SoldadoDePrueba(c, TeamId.Enemy, new Vector3(0f, 0.8f, 0f), 100));
                if (dron == null) return "Aplicar no convirtio";
                var f = RevisarModelo(dron, new Vector3(0.95f, 0.45f, 0.95f))
                        ?? SimularAtaque(dron, aliado, () => dron.Estado,
                            new[] { EnemigoDron.Fase.Patrulla, EnemigoDron.Fase.Alerta, EnemigoDron.Fase.Picada, EnemigoDron.Fase.Estallado });
                if (f != null) return f;
                if (dron.Explosiones != 1 || !dron.Muerto || dron.Soldado.Health.IsAlive) return "no murio al estallar";
                return dron.Modelo.gameObject.activeSelf ? "el modelo sigue visible despues de estallar" : null;
            }));

            // Contrajuego: derribado cae donde esta y no dana a mas de 4 m.
            Anotar(ConEnemigos(c =>
            {
                var dron = EnemigoDron.Aplicar(SoldadoDePrueba(c, TeamId.Enemy, new Vector3(0f, 0.8f, 0f), 100));
                if (dron == null) return "Aplicar no convirtio";
                Simular(dron, 4f);
                if (dron.transform.position.y < 4f) return "no subio a patrullar";
                var bajo = dron.transform.position;
                var cerca = SoldadoDePrueba(c, TeamId.Player, new Vector3(bajo.x, 0.8f, bajo.z + 1.5f));
                var lejos = SoldadoDePrueba(c, TeamId.Player, new Vector3(bajo.x, 0.8f, bajo.z - 6f));
                dron.Soldado.Health.TakeDamage(1000, cerca.Id);
                Simular(dron, 5f);
                if (dron.Estado != EnemigoDron.Fase.Estallado) return "derribado y no estallo";
                if (dron.PuntoDeEstallido.y > 1.5f) return "estallo en el aire al ser derribado";
                if (cerca.Health.Current >= 1000) return "derribado no dana donde cae";
                return lejos.Health.Current < 1000 ? "derribado dana a mas de 4 m" : null;
            }));

            Anotar(ConEnemigos(c => RevisarTope(c, EnemigoDron.Aplicar, EnemigoDron.TopeSimultaneo)));
            return fallas;
        }

        [Coherencia("COH-ENE-02")]
        public static List<string> Ene02_Fogonero()
        {
            var fallas = new List<string>();
            void Anotar(string f) { if (f != null) fallas.Add(f); }

            Anotar(ConEnemigos(c =>
            {
                var aliado = SoldadoDePrueba(c, TeamId.Player, new Vector3(0f, 0.8f, 18f));
                var fogonero = EnemigoFogonero.Aplicar(SoldadoDePrueba(c, TeamId.Enemy, new Vector3(0f, 0.8f, 0f), 100));
                if (fogonero == null) return "Aplicar no convirtio";
                var f = RevisarModelo(fogonero, new Vector3(0.95f, 1.9f, 0.85f))
                        ?? SimularAtaque(fogonero, aliado, () => fogonero.Estado,
                            new[] { EnemigoFogonero.Fase.Avance, EnemigoFogonero.Fase.Aviso, EnemigoFogonero.Fase.Barrido, EnemigoFogonero.Fase.Recarga });
                if (f != null) return f;
                // muere con un arma del jugador, completa la muerte y deja de simular
                fogonero.Soldado.Health.TakeDamage(1000, aliado.Id);
                Simular(fogonero, 3f);
                if (!fogonero.Muerto || !fogonero.TanquesReventados) return "no completo la muerte";
                var donde = fogonero.transform.position;
                int ataques = fogonero.Ataques;
                Simular(fogonero, 5f);
                return fogonero.Ataques != ataques || fogonero.transform.position != donde ? "sigue simulando muerto" : null;
            }));

            // Contrajuego: por la espalda revientan los tanques y danan a sus companeros; de frente no.
            Anotar(ConEnemigos(c =>
            {
                var fogonero = EnemigoFogonero.Aplicar(SoldadoDePrueba(c, TeamId.Enemy, new Vector3(0f, 0.8f, 0f), 100));
                if (fogonero == null) return "Aplicar no convirtio";
                var companero = SoldadoDePrueba(c, TeamId.Enemy, new Vector3(2.5f, 0.8f, 0f), 200);
                var frente = SoldadoDePrueba(c, TeamId.Player, new Vector3(0f, 0.8f, 20f));
                var espalda = SoldadoDePrueba(c, TeamId.Player, new Vector3(0f, 0.8f, -20f));
                fogonero.Soldado.Health.TakeDamage(20, frente.Id);
                fogonero.Tick(PasoDeEnemigo);
                if (!fogonero.Soldado.Health.IsAlive || fogonero.TanquesPerforados) return "un tiro de frente revento los tanques";
                fogonero.Soldado.Health.TakeDamage(10, espalda.Id);
                Simular(fogonero, 0.2f);
                if (fogonero.Soldado.Health.IsAlive) return "un tiro por la espalda no lo mato";
                return companero.Health.Current >= 200 ? "los tanques no danaron a su companero" : null;
            }));

            Anotar(ConEnemigos(c => RevisarTope(c, EnemigoFogonero.Aplicar, EnemigoFogonero.TopeSimultaneo)));
            return fallas;
        }
    }
}
