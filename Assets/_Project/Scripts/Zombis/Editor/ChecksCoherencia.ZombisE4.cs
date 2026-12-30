using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using SP.Red;
using SP.Zombis;

namespace SP.EditorTools
{
    public static partial class ChecksCoherencia
    {
        [Coherencia("COH-ZOM-60 cargar entre dos: uno solo no lo mueve; dos juntos si, sin disparar; separarse o empujar lo suelta")]
        static string ZombisCarga() => EnCapitulo(4, (juego, n) =>
        {
            var v = (NivelViaMuerta)n;
            n.ForzarPuzle(); v.Carga.Reiniciar();
            var a = n.Supervivientes[0]; var b = n.Supervivientes[1];
            var equipo = n.Supervivientes.ToArray();
            void Par(Vector3 centro, float sep)
            {
                a.Teletransportar(new Vector3(centro.x, 1.05f, centro.z - sep * 0.5f));
                b.Teletransportar(new Vector3(centro.x, 1.05f, centro.z + sep * 0.5f));
            }
            for (int i = 0; i < 4; i++) Sesion.Actual.EnviarComando(i, default);
            Vector3 origen = v.Bateria.position;
            Par(origen, 1.6f);
            v.Carga.Tomar(a);
            a.Teletransportar(a.transform.position + Vector3.right);
            v.Carga.Paso(equipo, 0.05f);
            if ((v.Bateria.position - origen).magnitude > 0.01f) return "se movio con uno solo";
            v.Carga.Tomar(b);
            if (v.Carga.Portadores != 2 || !a.Cargando || !b.Cargando) return "no quedaron los dos cargando";
            int tiros = a.Tiros;
            Sesion.Actual.EnviarComando(0, new ComandoDeJugador { Disparar = true });
            a.Paso(0.2f);
            if (a.Tiros != tiros) return "dispara con las manos ocupadas";
            Sesion.Actual.EnviarComando(0, default);
            Par(origen, 6f); v.Carga.Paso(equipo, 0.05f);
            if (v.Carga.Portadores != 0 || a.Cargando) return "separados no se cae";
            Par(v.Bateria.position, 1.6f); v.Carga.Tomar(a); v.Carga.Tomar(b);
            Sesion.Actual.EnviarComando(1, new ComandoDeJugador { Empujar = true }); v.Carga.Paso(equipo, 0.05f);
            if (v.Carga.Portadores != 0) return "empujar no suelta";
            Sesion.Actual.EnviarComando(1, default);
            Par(v.Bateria.position, 1.6f); v.Carga.Tomar(a); v.Carga.Tomar(b);
            Par(v.BocaDeLaLocomotora.position, 1.6f); v.Carga.Paso(equipo, 0.05f);
            return v.Carga.Resuelto && !a.Cargando ? null : "no se entrego en la marca";
        });

        [Coherencia("COH-ZOM-61 cambio de via: la posicion se ve en el poste; mal puesto no autoriza; bien puesto si")]
        static string ZombisCambioDeVia() => EnCapitulo(4, (juego, n) =>
        {
            var v = (NivelViaMuerta)n;
            n.ForzarPuzle(); n.ForzarPuzle(); v.Vias.Reiniciar();
            if (v.Vias.Visto.Any(x => x)) return "nace visto";
            if (v.Vias.Correctas() || v.Vias.Autorizar.Bajar()) return "autoriza sin armar la via";
            var yo = n.Supervivientes[0];
            var equipo = new[] { yo };
            for (int k = 0; k < 3; k++)
            {
                yo.Teletransportar(v.Postes[k].position + Vector3.up);
                v.Vias.Paso(equipo, 0.05f);
                if (!v.Vias.Visto[k]) return "parado en el poste " + k + " no se ve";
                if (v.Vias.Puesta[k] != v.Vias.Solucion[k]) v.Vias.Cambiar(k);
            }
            return v.Vias.Autorizar.Bajar() && v.Vias.Resuelto ? null : "bien puesto no autoriza";
        });

        [Coherencia("COH-ZOM-62 Costra: blindada de frente, debil por la espalda, embiste y separa; Farolero quieto a oscuras, la luz lo enfurece")]
        static string ZombisCostraYFarolero() => EnCapitulo(5, (juego, n) =>
        {
            var g = (NivelGaleria)n;
            n.Abrir(n.PuertaInicio, true);
            var yo = n.Supervivientes[0];
            yo.Teletransportar(new Vector3(0f, 1.05f, 30f));
            Physics.SyncTransforms();
            var objetivos = new List<SupervivienteZombi> { yo };
            var c = g.CrearCostra(new Vector3(0f, 0f, 20f));
            c.transform.rotation = Quaternion.identity;
            if (c.Mitigar(100, new Vector3(0f, 1f, 25f)) >= 50) return "el frente no blinda";
            if (c.Mitigar(100, new Vector3(0f, 1f, 15f)) <= 100) return "la espalda no es debil";
            Vector3 antes = yo.transform.position;
            int vida = yo.Salud.Current;
            bool arrollo = false;
            c.AlArrollar += (x, s) => arrollo = true;
            for (int i = 0; i < 120; i++) { c.Paso(0.05f, objetivos); Physics.SyncTransforms(); }
            if (!arrollo || yo.Salud.Current >= vida) return "no embistio";
            if (Vector3.Distance(antes, yo.transform.position) < 2.5f) return "no separa: " + Vector3.Distance(antes, yo.transform.position);
            c.Retirar();

            var f = g.CrearFarolero(new Vector3(0f, 0f, 24f), 180f);
            yo.Teletransportar(new Vector3(0f, 1.05f, 16f));
            yo.transform.rotation = Quaternion.identity;
            Physics.SyncTransforms();
            yo.Linterna = false;
            for (int i = 0; i < 80; i++) f.Paso(0.05f, objetivos);
            if (f.Enfurecido) return "a oscuras se enfurecio";
            if (!f.Ignorable) return "los bots le disparan tranquilo";
            yo.Linterna = true;
            for (int i = 0; i < 40 && !f.Enfurecido; i++) f.Paso(0.05f, objetivos);
            if (!f.Enfurecido) return "la linterna no lo enfurece";
            float d = Vector3.Distance(f.transform.position, yo.transform.position);
            for (int i = 0; i < 20; i++) f.Paso(0.05f, objetivos);
            return Vector3.Distance(f.transform.position, yo.transform.position) < d - 1f ? null : "enfurecido no viene";
        });

        [Coherencia("COH-ZOM-63 montacargas por turnos: suben dos por viaje, con otro en el torno; uno solo tambien sube")]
        static string ZombisMontacargas() => EnCapitulo(5, (juego, n) =>
        {
            var g = (NivelGaleria)n;
            n.ForzarPuzle(); n.ForzarPuzle();   // saltan la ventilacion y las grabaciones
            var m = g.Montacargas;
            if (g.Actual == null || g.Actual.Puzle != m) return "no llego al montacargas: " + g.EtapaActual;
            m.Reiniciar();
            var s = n.Supervivientes;
            var equipo = s.ToArray();
            m.Paso(equipo, 0f);
            for (int i = 0; i < 3; i++) s[i].Teletransportar(g.Jaula.position + new Vector3(-0.6f + 0.6f * i, 1.05f, 0f));
            s[3].Teletransportar(g.TornoAbajo.position + new Vector3(0f, 0f, -0.9f));
            m.Subir(s[3]);
            int arriba = equipo.Count(x => PuzleMontacargas.Arriba(x));
            if (arriba != PuzleMontacargas.Capacidad) return "subieron " + arriba;
            m.Paso(equipo, 0.1f);
            if (m.Resuelto) return "resuelto con gente abajo";
            var abajo = equipo.Where(x => !PuzleMontacargas.Arriba(x)).ToArray();
            foreach (var x in abajo) x.Teletransportar(g.Jaula.position + Vector3.up * 1.05f);
            m.Subir(equipo.First(x => PuzleMontacargas.Arriba(x)));
            m.Paso(equipo, 0.1f);
            if (!m.Resuelto) return "con todos arriba no se resolvio";
            // uno solo
            m.Reiniciar();
            for (int i = 1; i < 4; i++) { s[i].Salud.TakeDamage(999, -1); for (int k = 0; k < 4 && s[i].Vivo; k++) { s[i].Paso(60f); } }
            if (equipo.Count(x => x.Vivo) != 1) return "la prueba no dejo a uno solo";
            s[0].Teletransportar(g.TornoAbajo.position + new Vector3(0f, 0f, -0.9f));
            m.Paso(equipo, 0f);
            m.Subir(s[0]);
            return PuzleMontacargas.Arriba(s[0]) ? null : "uno solo no puede subir";
        });

        [Coherencia("COH-ZOM-64 capitulos 4 y 5: escenas en la build, menu, historia y Nico")]
        static string ZombisCapitulosDeLaLinea()
        {
            foreach (var guion in new[] { HistoriaDeLaLinea.IntroDeLaVia, HistoriaDeLaLinea.FinalDeLaVia, HistoriaDeLaLinea.IntroDeLaGaleria, HistoriaDeLaLinea.FinalDeLaGaleria })
            {
                float total = 0f;
                foreach (var t in guion)
                {
                    total += t.Segundos;
                    if (string.IsNullOrEmpty(t.Texto) || string.IsNullOrEmpty(t.Voz) || t.Desde == t.MiraA) return "toma incompleta " + t.Voz;
                }
                if (total < 20f || total > 60f) return "duracion " + total;
            }
            foreach (var c in new[] { 4, 5 })
                if (!EditorBuildSettings.scenes.Any(e => e.enabled && e.path == BuilderZombiCampana.Ruta(c)) || !File.Exists(BuilderZombiCampana.Ruta(c))) return "falta la escena " + c;
            return HistoriaDeLaLinea.FinalDeLaGaleria.Any(t => t.Quien == "Nico") ? null : "Nico no aparece";
        }

        // 20 corridas automaticas (10 semillas por capitulo): "sin atascos" es el criterio de la etapa E4. CLI: -executeMethod ...CorridasDeLaLinea
        public static void CorridasDeLaLinea()
        {
            var informe = new System.Text.StringBuilder();
            var args = System.Environment.GetCommandLineArgs();
            int i = System.Array.IndexOf(args, "-corridas");
            int cuantas = i >= 0 ? int.Parse(args[i + 1]) : 10;
            int malas = 0;
            foreach (var c in new[] { 4, 5 })
                for (int k = 0; k < cuantas; k++)
                {
                    var r = PartidaSola(c, 1 + k * 3);
                    if (!r.termino) malas++;
                    informe.AppendLine((r.termino ? "OK    " : "FALLO ") + r.resumen);
                }
            informe.Insert(0, $"corridas={cuantas * 2} sin terminar={malas}\n");
            File.WriteAllText("Temp/corridas_linea.txt", informe.ToString());
            Debug.Log("[Zombis] " + informe);
            EditorApplication.Exit(malas == 0 ? 0 : 1);
        }
    }
}
