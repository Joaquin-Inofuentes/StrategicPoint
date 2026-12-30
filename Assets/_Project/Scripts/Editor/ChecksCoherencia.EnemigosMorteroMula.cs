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
    // Comprobaciones de P3.3 (Mortero) y P3.4 (MULA). Sin modo Play ni NavMesh: todo se simula con Tick(dt).
    public static partial class ChecksCoherencia
    {
        static Soldier SoldadoDeEnemigo(List<GameObject> creados, TeamId bando, Vector3 posicion, int vida = 100)
        {
            var go = new GameObject("Soldado_Ene_" + bando);
            creados.Add(go);
            go.transform.position = posicion;
            go.AddComponent<BoxCollider>();
            go.AddComponent<Health>();
            go.AddComponent<SoldierMotor>();
            var s = go.AddComponent<Soldier>();
            s.Configure(go.name, bando, default, vida);
            s.Health.Initialize(s.Id, vida);
            return s;
        }

        static string ConEnemigosMorteroMula(Func<List<GameObject>, string> prueba)
        {
            var creados = new List<GameObject>();
            try { return prueba(creados); }
            finally
            {
                foreach (var go in creados)
                {
                    if (go == null) continue;
                    var s = go.GetComponent<Soldier>();
                    var m = go.GetComponent<EnemigoMortero>();
                    if (m != null && m.Emplazamiento != null) UnityEngine.Object.DestroyImmediate(m.Emplazamiento.gameObject);
                    if (s != null) ActorRegistry.Unregister(s);
                    UnityEngine.Object.DestroyImmediate(go);
                }
            }
        }

        static void Simular(EnemigoDeCampo e, float segundos, Action cadaPaso = null)
        {
            for (float t = 0f; t < segundos; t += 0.05f) { e.Tick(0.05f); cadaPaso?.Invoke(); }
        }

        // Modelo con 8 piezas o mas, cuerpo humano invisible y tope simultaneo.
        static string FormaDeEnemigo<T>(List<GameObject> creados, Func<Soldier, T> aplicar, int tope) where T : EnemigoDeCampo
        {
            for (int i = 0; i <= tope; i++)
            {
                var s = SoldadoDeEnemigo(creados, TeamId.Enemy, new Vector3(100f + i * 5f, 0.8f, 100f));
                var humano = GameObject.CreatePrimitive(PrimitiveType.Cube);
                humano.transform.SetParent(s.transform, false);
                var e = aplicar(s);
                if (i == tope) return e == null && humano.GetComponent<Renderer>().enabled ? null : "no respeta el tope de " + tope;
                if (e == null) return "Aplicar no convirtio al soldado";
                if (humano.GetComponent<Renderer>().enabled) return "queda visible el cuerpo humano";
                int piezas = e.Modelo.GetComponentsInChildren<MeshRenderer>(true).Length;
                if (piezas < 8) return "solo " + piezas + " piezas";
            }
            return null;
        }

        [Coherencia("COH-ENE-03")]
        public static string Ene03_Mortero()
        {
            var forma = ConEnemigosMorteroMula(c => FormaDeEnemigo(c, EnemigoMortero.Aplicar, EnemigoMortero.TopeSimultaneo));
            if (forma != null) return forma;

            var tiro = ConEnemigosMorteroMula(c =>
            {
                var aliado = SoldadoDeEnemigo(c, TeamId.Player, new Vector3(0f, 0.8f, 30f), 1000);
                var e = EnemigoMortero.Aplicar(SoldadoDeEnemigo(c, TeamId.Enemy, new Vector3(0f, 0.8f, 0f)));
                var fases = new List<EnemigoMortero.Fase> { e.Estado };
                Simular(e, 60f, () => { if (fases[fases.Count - 1] != e.Estado) fases.Add(e.Estado); });
                if (fases.Count < 3 || fases[1] != EnemigoMortero.Fase.Carga || fases[2] != EnemigoMortero.Fase.Retrocede) return "fases: " + string.Join(">", fases);
                if (e.Impactos == 0 || aliado.Health.Current >= 1000) return "no hizo dano";
                if (e.AnticipacionDelUltimoAtaque < KitDeEnemigo.AvisoMinimo) return "aviso corto: " + e.AnticipacionDelUltimoAtaque;
                e.Soldado.Health.TakeDamage(1000, aliado.Id);
                int ataques = e.Ataques;
                Simular(e, 10f);
                return e.Muerto && e.Ataques == ataques && e.GranadasEnVuelo == 0 ? null : "sigue simulando despues de morir";
            });
            if (tiro != null) return tiro;

            var minimo = ConEnemigosMorteroMula(c =>
            {
                SoldadoDeEnemigo(c, TeamId.Player, new Vector3(0f, 0.8f, 13.5f), 1000);
                var e = EnemigoMortero.Aplicar(SoldadoDeEnemigo(c, TeamId.Enemy, new Vector3(0f, 0.8f, 0f)));
                Simular(e, 20f);
                return e.Ataques == 0 ? null : "disparo a menos de 15 m";
            });
            if (minimo != null) return minimo;

            return ConEnemigosMorteroMula(c =>
            {
                SoldadoDeEnemigo(c, TeamId.Player, new Vector3(0f, 0.8f, 10f), 1000);
                var e = EnemigoMortero.Aplicar(SoldadoDeEnemigo(c, TeamId.Enemy, new Vector3(0f, 0.8f, 0f)));
                Simular(e, 2f);
                if (e.Estado != EnemigoMortero.Fase.Huye || !e.Abandonado) return "el operador no huye a 10 m";
                return e.transform.position.z < -1f && e.Emplazamiento.position.z > -0.5f ? null : "no se alejo dejando el tubo";
            });
        }

        [Coherencia("COH-ENE-04")]
        public static string Ene04_Mula()
        {
            var forma = ConEnemigosMorteroMula(c => FormaDeEnemigo(c, EnemigoMula.Aplicar, EnemigoMula.TopeSimultaneo));
            if (forma != null) return forma;

            var combate = ConEnemigosMorteroMula(c =>
            {
                var aliado = SoldadoDeEnemigo(c, TeamId.Player, new Vector3(0f, 0.8f, 36f), 1000);
                var e = EnemigoMula.Aplicar(SoldadoDeEnemigo(c, TeamId.Enemy, new Vector3(0f, 0.8f, 0f)));
                var fases = new List<EnemigoMula.Fase> { e.Estado };
                Simular(e, 60f, () => { if (fases[fases.Count - 1] != e.Estado) fases.Add(e.Estado); });
                if (fases.Count < 4 || fases[1] != EnemigoMula.Fase.Avanza || fases[2] != EnemigoMula.Fase.Apunta || fases[3] != EnemigoMula.Fase.Rafaga)
                    return "fases: " + string.Join(">", fases);
                if (e.Balas < EnemigoMula.BalasPorRafaga || aliado.Health.Current >= 1000) return "no hizo dano";
                if (e.AnticipacionDelUltimoAtaque < KitDeEnemigo.AvisoMinimo) return "aviso corto: " + e.AnticipacionDelUltimoAtaque;
                if (e.MetrosRodados < 5f) return "no rodo";
                e.Soldado.Health.TakeDamage(10000, -1);
                int balas = e.Balas;
                Simular(e, 10f);
                return e.Muerto && e.Balas == balas ? null : "sigue disparando despues de morir";
            });
            if (combate != null) return combate;

            return ConEnemigosMorteroMula(c =>
            {
                var frente = SoldadoDeEnemigo(c, TeamId.Player, new Vector3(0f, 0.8f, 10f));
                var atras = SoldadoDeEnemigo(c, TeamId.Player, new Vector3(0f, 0.8f, -10f));
                var e = EnemigoMula.Aplicar(SoldadoDeEnemigo(c, TeamId.Enemy, new Vector3(0f, 0.8f, 0f)));
                var vida = e.Soldado.Health;
                e.EsBala = () => true;
                int Golpe(Soldier quien) { int antes = vida.Current; vida.TakeDamage(40, quien.Id); return antes - vida.Current; }
                int deFrente = Golpe(frente), deAtras = Golpe(atras);
                if (deFrente <= 0 || deAtras < deFrente * 3) return $"blindaje: de frente {deFrente}, por detras {deAtras}";
                e.EsBala = () => false;
                int explosion = Golpe(frente);
                return explosion >= 40 ? null : "la explosion de frente entro frenada: " + explosion;
            });
        }

        // La MULA deja huellas de oruga chicas (CB-01) al andar.
        [Coherencia("COH-ENE-04b")]
        public static string Ene04b_MulaDejaHuellas() => ConHuellas((director, huellas) => ConEnemigosMorteroMula(c =>
        {
            var e = EnemigoMula.Aplicar(SoldadoDeEnemigo(c, TeamId.Enemy, new Vector3(0f, 0.8f, 0f)));
            director.Tick(0.05f);
            for (int i = 0; i < 30; i++) { e.transform.position += Vector3.forward * 0.2f; director.Tick(0.05f); }
            return huellas.Instancias >= 20 ? null : huellas.Instancias + " segmentos en 6 m";
        }));
    }
}
