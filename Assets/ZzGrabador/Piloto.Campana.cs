using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Mision;
using SP.Niveles;
using SP.Operacion;
using SP.Player;
using SP.Presentation;
using SP.Tutorial;

namespace SP.Grabacion
{
    // Campana (niveles 1 a 5): maneja al soldado que tiene el jugador. Camina por NavMesh hasta el objetivo de la fase, dispara a lo que
    // ve y usa [E] en el anillo. Usa modo dios salvo con -sindios. Si una fase se traba, la fuerza y lo deja anotado como FORZADO.
    public sealed partial class Piloto
    {
        const float SegundosSinAvanceParaForzar = 110f, SegundosSinMoverseParaTeleportar = 12f;

        IEnumerator Campana(string modo)
        {
            // Los niveles apagan al jugador durante la intro y la toma inicial pide "presiona una tecla": se toca Espacio cada tanto (pasa de plano sin saltear la intro).
            var entrada = EntradaVirtual.Asegurar(gameObject);
            float limite = Reloj + 150f, tecla = Reloj + 6f;
            while ((PlayerInputDriver.Activo == null || PlayerInputDriver.Activo.Brain == null || PlayerInputDriver.Activo.Brain.Current == null) && Reloj < limite)
            {
                if (Reloj >= tecla) { tecla = Reloj + 6f; entrada.Apretar(Key.Space); yield return null; yield return null; entrada.Soltar(Key.Space); }
                yield return null;
            }
            if (PlayerInputDriver.Activo == null) { g.Terminar(false, "no hay jugador en la escena", 1f); yield break; }
            if (!g.SinDios) ModoDios.Poner(true);
            g.Anotar("PILOTO", $"campana {modo}: modo dios {(ModoDios.Activo ? "SI" : "NO")}, dificultad {Dificultad.Actual}");

            var camino = new NavMeshPath();
            string fase = "", ultima = "";
            float enFase = 0f, sinMoverse = 0f, rehacer = 0f, seguir = 8f, sostenerE = 0f;
            var antes = Vector3.zero;
            float mejor = float.MaxValue, sinAcercarse = 0f;
            var metaPrevia = Vector3.zero;
            int esquina = 1, forzadas = 0, teleportes = 0;

            while (true)
            {
                float dt = Time.deltaTime;
                var driver = PlayerInputDriver.Activo;
                if (!Estado(out fase, out bool fin, out bool victoria, out Vector3 meta, out bool usar))
                { yield return null; continue; }
                if (fin) { entrada.SoltarTodo(); g.Terminar(victoria, $"{(victoria ? "victoria" : "derrota")}, fases forzadas {forzadas}, teleportes {teleportes}, dios {(g.SinDios ? "no" : "si")}", 9f); yield break; }
                if (fase != ultima) { g.Anotar("FASE", fase); ultima = fase; enFase = 0f; }
                enFase += dt;
                if (enFase > SegundosSinAvanceParaForzar) { forzadas++; g.Anotar("PILOTO", "FORZADO: la fase no avanzo en " + SegundosSinAvanceParaForzar + " s: " + fase); Forzar(); enFase = 0f; yield return null; continue; }

                if (driver == null || driver.Brain == null || dt <= 0f) { yield return null; continue; }
                var yo = driver.Brain.Current;
                if (yo == null || !yo.Health.IsAlive)
                {
                    foreach (var s in driver.Squad) if (s != null && s.Health.IsAlive) { driver.TryPossess(s); break; }
                    yield return null; continue;
                }
                // En el tanque o defendiendo no se camina ni se teletransporta: se mantiene el disparo y la fase avanza sola o se fuerza.
                if (driver.CurrentSeat.HasValue || (OperacionDirector.Activo && (OperacionDirector.Instancia.EnTanque || OperacionDirector.Instancia.Fase == FaseOperacion.Resistir)))
                { entrada.BotonIzquierdo(Reloj % 3f < 2f); entrada.Soltar(Key.E); yield return null; continue; }
                entrada.BotonIzquierdo(false);
                seguir -= dt;
                if (seguir <= 0f) { seguir = 20f; driver.SeguirTodosSiOSi(); }

                // Combate: el enemigo visible mas cercano.
                var ojos = yo.transform.position + Vector3.up * 1.5f;
                Soldier blanco = null; float md = 45f * 45f;
                foreach (var s in ActorRegistry.All)
                {
                    if (s == null || s.Team != TeamId.Enemy || !s.Health.IsAlive || !s.gameObject.activeInHierarchy) continue;
                    var p = s.transform.position + Vector3.up;
                    float d = (p - ojos).sqrMagnitude;
                    if (d >= md || Tapado(ojos, p, yo.transform, s.transform)) continue;
                    md = d; blanco = s;
                }

                var hacia = meta - yo.transform.position; hacia.y = 0f;
                bool llego = hacia.magnitude < 2.2f;
                // Deslizarse contra un muro "se mueve" pero no avanza: si en 30 s no se acerca al objetivo, se lo pone al lado (anotado).
                if ((meta - metaPrevia).sqrMagnitude > 9f) { metaPrevia = meta; mejor = float.MaxValue; sinAcercarse = 0f; }
                if (llego || hacia.magnitude < mejor - 1.5f) { mejor = hacia.magnitude; sinAcercarse = 0f; } else sinAcercarse += dt;
                if (sinAcercarse > 30f && NavMesh.SamplePosition(meta, out var junto, 8f, NavMesh.AllAreas))
                {
                    teleportes++; sinAcercarse = 0f; mejor = float.MaxValue;
                    g.Anotar("PILOTO", $"FORZADO: 30 s sin acercarse al objetivo desde {yo.transform.position}, teleporte a {junto.position}");
                    LlevarGrupo(driver, yo, junto.position);
                    yield return null; continue;
                }
                bool pelea = blanco != null && md < 22f * 22f;
                if (blanco != null)
                {
                    var p = blanco.transform.position + Vector3.up;
                    yo.Motor.LookTowards(p, dt);
                    if (yo.Weapon != null) yo.Weapon.TryFire(yo.transform.position, (p - ojos).normalized);
                }

                // [E]: apretada 3 s y suelta 1 s, asi sirve para "mantener" y para "tocar".
                if (usar && llego) { sostenerE += dt; if (sostenerE % 4f < 3f) entrada.Apretar(Key.E); else entrada.Soltar(Key.E); }
                else { sostenerE = 0f; entrada.Soltar(Key.E); }

                // Escapando, el civil se pierde si queda a mas de 40 m: se lo espera (sin contar como trabado).
                var mision = MisionDirector.Instancia;
                bool esperar = MisionDirector.Activo && mision.Fase == FaseDeMision.Escapar && mision.Civil != null
                               && Vector3.Distance(mision.Civil.transform.position, yo.transform.position) > 14f;
                if (esperar) sinAcercarse = 0f;

                if (!llego && !esperar && !(pelea && md < 14f * 14f))
                {
                    rehacer -= dt;
                    if (rehacer <= 0f)
                    {
                        rehacer = 1f; esquina = 1;
                        if (NavMesh.SamplePosition(yo.transform.position, out var a, 4f, NavMesh.AllAreas) && NavMesh.SamplePosition(meta, out var b, 8f, NavMesh.AllAreas))
                            NavMesh.CalculatePath(a.position, b.position, NavMesh.AllAreas, camino);
                        else camino.ClearCorners();
                    }
                    var cs = camino.corners;
                    var punto = cs.Length > 1 ? cs[Mathf.Min(esquina, cs.Length - 1)] : meta;
                    var plano = punto - yo.transform.position; plano.y = 0f;
                    if (plano.magnitude < 1f && esquina < cs.Length - 1) esquina++;
                    if (blanco == null) yo.Motor.LookTowards(punto + Vector3.up, dt);
                    yo.Motor.SetRunning(blanco == null);
                    if (plano.sqrMagnitude > 0.04f) yo.Motor.Move(plano.normalized, dt);

                    sinMoverse = (yo.transform.position - antes).magnitude < 0.6f * dt ? sinMoverse + dt : 0f;
                    if (sinMoverse > SegundosSinMoverseParaTeleportar)
                    {
                        sinMoverse = 0f; teleportes++;
                        var destino = cs.Length > 1 ? cs[Mathf.Min(esquina + 1, cs.Length - 1)] : Vector3.MoveTowards(yo.transform.position, meta, 8f);
                        if (NavMesh.SamplePosition(destino, out var h, 8f, NavMesh.AllAreas))
                        {
                            g.Anotar("PILOTO", $"FORZADO: trabado en {yo.transform.position}, teleporte a {h.position}");
                            LlevarGrupo(driver, yo, h.position);
                        }
                    }
                }
                else sinMoverse = 0f;
                antes = yo.transform.position;
                yield return null;
            }
        }

        // El salto forzado mueve a todo el grupo (y al civil rescatado): si se muda solo el jugador, el civil queda atras y se pierde.
        static void LlevarGrupo(PlayerInputDriver driver, Soldier yo, Vector3 donde)
        {
            Llevar(yo, donde);
            float lado = 1.5f;
            foreach (var s in driver.Squad) if (s != null && s != yo && s.Health.IsAlive) { Llevar(s, donde + Vector3.right * lado); lado += 1.5f; }
            var m = MisionDirector.Instancia;
            if (MisionDirector.Activo && m.CivilRescatado && m.Civil != null) Llevar(m.Civil, donde - Vector3.right * 1.5f);
        }

        static void Llevar(Soldier s, Vector3 donde)
        {
            var cc = s.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;
            s.transform.position = donde + Vector3.up * 0.1f;
            if (cc != null) cc.enabled = true;
            s.Motor.ResetMotionState();
        }

        static bool Tapado(Vector3 desde, Vector3 hasta, Transform yo, Transform otro)
        {
            if (!Physics.Linecast(desde, hasta, out var h, ~0, QueryTriggerInteraction.Ignore)) return false;
            return !h.transform.IsChildOf(otro) && !h.transform.IsChildOf(yo);
        }

        // La fase y el objetivo del director que haya en la escena.
        static bool Estado(out string fase, out bool fin, out bool victoria, out Vector3 meta, out bool usar)
        {
            fase = ""; fin = false; victoria = false; meta = Vector3.zero; usar = false;
            var guia = GuiaDeNivel.Actual;
            if (guia != null)
            {
                fase = guia.Clave; fin = guia.Terminado; victoria = guia.Victoria;
                if (!fin) meta = guia.PuntoObjetivo();
                usar = true;
                return true;
            }
            var op = OperacionDirector.Instancia;
            if (OperacionDirector.Activo)
            {
                fase = "N2/" + op.Fase + "/" + op.PuestoActual;
                fin = op.Fase == FaseOperacion.Victoria || op.Fase == FaseOperacion.Derrota; victoria = op.Fase == FaseOperacion.Victoria;
                if (op.ObjetivoDelAnillo(out var t, out _, out _) && t != null) { meta = t.position; usar = true; }
                else if (op.GuiaPermitida(out var p)) meta = p;
                else { var d = PlayerInputDriver.Activo; meta = d != null && d.Brain != null && d.Brain.Current != null ? d.Brain.Current.transform.position : Vector3.zero; }
                return true;
            }
            var m = MisionDirector.Instancia;
            if (MisionDirector.Activo)
            {
                fase = "N1/" + m.Fase;
                fin = m.Fase == FaseDeMision.Victoria || m.Fase == FaseDeMision.Derrota; victoria = m.Fase == FaseDeMision.Victoria;
                meta = m.PuntoObjetivoActual();
                usar = m.Fase == FaseDeMision.Rescatar;
                return true;
            }
            return false;
        }

        static void Forzar()
        {
            if (GuiaDeNivel.Actual != null) { GuiaDeNivel.Actual.ForzarSiguiente(); return; }
            if (OperacionDirector.Activo)
            {
                var f = OperacionDirector.Instancia.Fase;
                if (f < FaseOperacion.Victoria) OperacionDirector.Instancia.SaltarA(f + 1);
                return;
            }
            if (MisionDirector.Activo)
            {
                var f = MisionDirector.Instancia.Fase;
                if (f < FaseDeMision.Victoria) MisionDirector.Instancia.SaltarAFase(f + 1);
            }
        }
    }
}
