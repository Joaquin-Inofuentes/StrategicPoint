using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using SP.Actors;
using SP.Ai;
using SP.CameraSystem;
using SP.Combat;
using SP.Core;
using SP.Operacion;
using SP.Player;
using SP.Presentation;
using SP.Vehicles;
using static SP.Tutorial.TutorialManager;

namespace SP.Tutorial
{
    // Lo que el tutorial arma en la escena para practicar: coberturas, enemigos, torreta, muro y anillo del tanque.
    sealed class TutorialManagerPractica : TutorialManagerContexto
    {
        readonly TutorialManagerConsultas consultas;
        internal TutorialManagerPractica(TutorialManager m, TutorialManagerConsultas consultas) : base(m) { this.consultas = consultas; }

        // Reenvios a otras partes (los genera mover.py).
        Vector3 FrenteDelJugador() => consultas.FrenteDelJugador();

        // true si los dos sacos de practica (y el lugar donde se paran los aliados) caben sin tocar edificios ni otros obstaculos.
        internal static bool CoberturasLibres(Vector3 desde, Vector3 frente)
        {
            var lado = Vector3.Cross(Vector3.up, frente);
            for (int i = 0; i < 2; i++)
            {
                var centro = desde + frente * 14f + lado * (i == 0 ? -4f : 4f);
                centro.y = 1f;
                foreach (var col in Physics.OverlapBox(centro, new Vector3(3f, 0.4f, 2.2f), Quaternion.LookRotation(frente), ~0, QueryTriggerInteraction.Ignore))
                {
                    if (col == null || col.name == "Ground" || col.name == "Terrain" || col.bounds.max.y < 0.5f) continue;
                    if (col.GetComponentInParent<Soldier>() != null) continue;
                    return false;
                }
            }
            return true;
        }

        internal void CrearCoberturasDePractica()
        {
            QuitarCoberturasDePractica();
            var yo = driver.Brain.Current; if (yo == null || driver.Rig.Cam == null) return;
            var frente = Vector3.ProjectOnPlane(driver.Rig.Cam.transform.forward, Vector3.up).normalized;
            // Si hacia donde mira el jugador los sacos quedarian pegados a un edificio (o encima de algo), los aliados no pueden
            // llegar ("destino bloqueado"): se prueba girar la direccion de a 25 grados hasta encontrar un lugar libre.
            foreach (var grados in new[] { 0f, 25f, -25f, 50f, -50f, 75f, -75f, 100f, -100f, 125f, -125f, 150f, -150f, 180f })
            {
                var probar = Quaternion.Euler(0f, grados, 0f) * frente;
                if (CoberturasLibres(yo.transform.position, probar)) { frente = probar; break; }
            }
            var lado = Vector3.Cross(Vector3.up, frente);
            for (int i = 0; i < 2; i++)
            {
                var c = GameObject.CreatePrimitive(PrimitiveType.Cube);
                c.name = "Tut_Cobertura_" + (i + 1);
                c.transform.position = yo.transform.position + frente * 14f + lado * (i == 0 ? -4f : 4f);
                c.transform.position = new Vector3(c.transform.position.x, 0.6f, c.transform.position.z);
                c.transform.localScale = new Vector3(3f, 1.2f, 1f);
                c.transform.rotation = Quaternion.LookRotation(frente);
                c.GetComponent<MeshRenderer>().sharedMaterial = SP.Presentation.SafeMaterial.Create(new Color(0.78f, 0.66f, 0.42f));
                c.AddComponent<ObstacleMarker>();
                coberturasPractica.Add(c);
                balizasCobertura.Add(TutorialBeacon.Crear("COBERTURA", naranja_, c.transform.position, null, 1.2f, 6f));
            }
            SP.Core.Coberturas.Registrar();
        }

        internal void QuitarCoberturasDePractica()
        {
            foreach (var c in coberturasPractica) if (c != null) Destroy(c);
            coberturasPractica.Clear();
            foreach (var b in balizasCobertura) if (b != null) b.Quitar();
            balizasCobertura.Clear();
            if (Application.isPlaying) SP.Core.Coberturas.Registrar();
        }

        // Punto a "distancia" del jugador, lo mas cerca posible de la direccion pedida, con linea de vista LIBRE
        // (sin muros ni cajas en el medio). Prueba abanicos de 25 grados a cada lado.
        internal Vector3 PuntoConVista(Vector3 desde, Vector3 dirPreferida, float distancia, float desplazamientoLateral = 0f)
        {
            dirPreferida.y = 0f; dirPreferida.Normalize();
            var ojos = desde + Vector3.up * 1.2f;
            float[] angulos = { 0f, 25f, -25f, 50f, -50f, 75f, -75f, 100f, -100f, 130f, -130f, 180f };
            foreach (var a in angulos)
            {
                var dir = Quaternion.Euler(0f, a, 0f) * dirPreferida;
                var lado = Vector3.Cross(Vector3.up, dir);
                var p = desde + dir * distancia + lado * desplazamientoLateral;
                var objetivo = new Vector3(p.x, 1.2f, p.z);
                if (!Physics.Linecast(ojos, objetivo, out var golpe, ~0, QueryTriggerInteraction.Ignore)) return p;
                if (golpe.collider != null && golpe.collider.GetComponentInParent<Soldier>() != null) return p;
            }
            // Ningun angulo tiene linea de vista a esa distancia (patio chico, muros): se acerca el punto en vez de
            // poner al blanco detras de una pared, donde el jugador no lo veria.
            foreach (var factor in new[] { 0.7f, 0.5f, 0.35f })
                foreach (var a in angulos)
                {
                    var dir = Quaternion.Euler(0f, a, 0f) * dirPreferida;
                    var lado = Vector3.Cross(Vector3.up, dir);
                    var p = desde + dir * distancia * factor + lado * desplazamientoLateral * factor;
                    var objetivo = new Vector3(p.x, 1.2f, p.z);
                    if (!Physics.Linecast(ojos, objetivo, out var golpe, ~0, QueryTriggerInteraction.Ignore)) return p;
                    if (golpe.collider != null && golpe.collider.GetComponentInParent<Soldier>() != null) return p;
                }
            TutorialLog.Escribir("[AVISO]", "PuntoConVista: sin linea de vista libre a ninguna distancia; se usa la direccion pedida");
            return desde + dirPreferida * distancia;
        }

        // Un enemigo de practica: quieto y sin disparar (se queda de blanco). No entra en las olas del tanque.
        internal Soldier CrearEnemigoDePractica(string nombre, Vector3 pos, Vector3 miraHacia)
        {
            if (prefabEnemigo == null) return null;
            pos.y = 0.8f;
            var dir = miraHacia - pos; dir.y = 0f;
            var s = SP.Tropa.FabricaDeSoldados.Clonar(prefabEnemigo, pos, dir.sqrMagnitude > 0.01f ? Quaternion.LookRotation(dir) : Quaternion.identity, nombre);
            if (s == null) return null;
            PonerVidaDePractica(s);
            var ai = s.GetComponent<AiBrain>();
            if (ai != null) { ai.SetPatrolWaypoints(null); ai.Stance = CombatStance.AltoElFuego; }
            return s;
        }

        internal void AcercarEnemigoDelCuchillo()
        {
            var yo = driver.Brain.Current;
            bool vivo = enemigoCuchillo != null && enemigoCuchillo.Health.IsAlive;
            float d = vivo && yo != null ? Vector3.Distance(yo.transform.position, enemigoCuchillo.transform.position) : float.MaxValue;
            if (ui != null) ui.Compacto = d < DistanciaPanelCompacto;
            if (!vivo || yo == null || d > 20f || driver.Rig.Mode != ControlMode.Fps) return;
            if (Time.time < acercarseDesde) return;   // primero se lo ve quieto y se lee la consigna
            var motor = enemigoCuchillo.GetComponent<SoldierMotor>();
            if (motor != null) motor.MoveTowards(yo.transform.position, DistanciaDeAtaqueDePractica, Time.deltaTime * FraccionDeMarchaDePractica);
        }

        internal void QuitarEnemigoDePractica(ref Soldier s, ref TutorialBeacon baliza)
        {
            if (baliza != null) { baliza.Quitar(); baliza = null; }
            if (s != null && s.Health != null && s.Health.IsAlive) Destroy(s.gameObject);
            s = null;
        }

        // Para "bomba del aliado": el jugador pasa a un soldado que NO es de asalto y el asalto queda de aliado.
        internal void AsegurarComoNoAsalto()
        {
            if (driver.Brain.Current != null && driver.Brain.Current.Role != RoleType.Assault) return;
            foreach (var s in driver.Squad)
                if (s != null && s.Role != RoleType.Assault && s.Health.IsAlive) { driver.TryPossess(s); break; }
        }

        internal float DistanciaATorreta()
        {
            if (torretaPractica == null || driver.Brain.Current == null) return 999f;
            var v = torretaPractica.transform.position - driver.Brain.Current.transform.position; v.y = 0f;
            return v.magnitude;
        }

        internal void CrearTorretaDePractica()
        {
            if (torretaPractica != null) return;
            var yo = driver.Brain.Current; if (yo == null || driver.Rig.Cam == null) return;
            var frente = Vector3.ProjectOnPlane(driver.Rig.Cam.transform.forward, Vector3.up).normalized;
            var raiz = new GameObject("Tut_TorretaFija");
            var pos = yo.transform.position + frente * 9f;
            raiz.transform.position = new Vector3(pos.x, 0.5f, pos.z);
            raiz.transform.rotation = Quaternion.LookRotation(frente);
            var gris = SP.Presentation.SafeMaterial.Create(new Color(0.34f, 0.36f, 0.34f));
            var negro = SP.Presentation.SafeMaterial.Create(new Color(0.08f, 0.09f, 0.1f));

            var baseGO = GameObject.CreatePrimitive(PrimitiveType.Cube);
            baseGO.name = "Base"; SP.Core.Decorado.SinColision(baseGO.GetComponent<Collider>());
            baseGO.transform.SetParent(raiz.transform, false);
            baseGO.transform.localPosition = new Vector3(0f, -0.25f, 0f);
            baseGO.transform.localScale = new Vector3(2.6f, 0.5f, 2.6f);
            baseGO.GetComponent<MeshRenderer>().sharedMaterial = gris;

            var tripode = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            tripode.name = "Tripode"; SP.Core.Decorado.SinColision(tripode.GetComponent<Collider>());
            tripode.transform.SetParent(raiz.transform, false);
            tripode.transform.localPosition = new Vector3(0f, 0.35f, 0f);
            tripode.transform.localScale = new Vector3(0.18f, 0.35f, 0.18f);
            tripode.GetComponent<MeshRenderer>().sharedMaterial = negro;

            var canon = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            canon.name = "Canon"; SP.Core.Decorado.SinColision(canon.GetComponent<Collider>());
            canon.transform.SetParent(raiz.transform, false);
            canon.transform.localPosition = new Vector3(0f, 0.75f, 0.55f);
            canon.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            canon.transform.localScale = new Vector3(0.12f, 0.6f, 0.12f);
            canon.GetComponent<MeshRenderer>().sharedMaterial = negro;

            torretaPractica = TorretaFija.Instalar(raiz);
            balizaTorreta = TutorialBeacon.Crear("AMETRALLADORA FIJA", naranja_, raiz.transform.position, null, 1.6f, 10f);
        }

        // Un bloque demolible a unos 5 m adelante (Ronda 11: el alcance de la carga es 4,5 m) (para el paso de demoler).
        internal void CrearMuroDePractica(float distancia = 4.8f)
        {
            if (muroPractica != null) return;
            var yo = driver.Brain.Current; if (yo == null || driver.Rig.Cam == null) return;
            var frente = Vector3.ProjectOnPlane(driver.Rig.Cam.transform.forward, Vector3.up).normalized;
            var c = GameObject.CreatePrimitive(PrimitiveType.Cube);
            c.name = "Tut_MuroDemolible";
            c.transform.position = yo.transform.position + frente * distancia;
            c.transform.position = new Vector3(c.transform.position.x, 1.25f, c.transform.position.z);
            c.transform.localScale = new Vector3(5f, 2.5f, 1.2f);
            c.transform.rotation = Quaternion.LookRotation(frente);
            c.GetComponent<MeshRenderer>().sharedMaterial = SP.Presentation.SafeMaterial.Create(new Color(0.62f, 0.62f, 0.66f));
            muroPractica = c.AddComponent<ObstacleMarker>();
            balizaMuro = TutorialBeacon.Crear("MURO · DEMOLER", naranja_, c.transform.position, null, 1.4f, 8f);
        }

        internal static void AlertQueueSafe(string texto)
            => SP.UI.AlertQueue.Push(texto, SP.UI.AlertPriority.Alta, 2.2f);

        // A3: anillo de subida en el piso del tanque (singleton de la Operacion; en el tutorial no hay director que lo apague cada cuadro).
        internal void MostrarAnilloDelTanque(float radioDeUso, string cartel)
        {
            if (driver == null || driver.Vehicle == null) return;
            AnilloDeSubida.Mostrar(driver.Vehicle.transform, radioDeUso, cartel);
            if (balizaTanque != null) balizaTanque.OcultarAnillo();
        }

        internal void OcultarAnilloDelTanque()
        {
            bool subio = driver != null && driver.Vehicle != null && driver.Vehicle.PlayerAboard;
            AnilloDeSubida.Ocultar(subio);
        }

        internal void Regrupar(float distanciaMaxima)
        {
            if (driver == null || driver.Squad == null || driver.Brain == null || driver.Brain.Current == null) return;
            var yo = driver.Brain.Current;
            int n = 0;
            foreach (var s in driver.Squad)
            {
                if (s == null || s == yo || !s.Health.IsAlive) continue;
                bool enVehiculo = false;
                foreach (var v in Vehicle.Todos) { if (v == null) continue; foreach (var o in v.Occupants) if (o == s) enVehiculo = true; }
                if (enVehiculo) continue;
                var d = s.transform.position - yo.transform.position; d.y = 0f;
                if (d.magnitude <= distanciaMaxima) continue;
                var lado = Vector3.Cross(Vector3.up, FrenteDelJugador());
                var pos = yo.transform.position - FrenteDelJugador() * 2.2f + lado * (n % 2 == 0 ? 1.6f : -1.6f) * (1 + n / 2);
                pos.y = s.transform.position.y;
                s.transform.position = pos;
                if (s.Brain != null) s.Brain.CancelOrder();
                n++;
            }
            if (n > 0) TutorialLog.Escribir("[REGRUPAR]", $"{n} aliado(s) traidos junto al jugador");
        }

        // #81 (15/12): "quiero que aqui la mira apunte al enemigo de manera automatica, solo una vez". Gira el cuerpo del jugador (yaw) y sube/baja la camara (pitch)
        // hasta dejar el punto de mira sobre el pecho del blanco. Una sola vez por entrada al paso (es la AYUDA inicial; despues manda el mouse).
        public static float UltimoErrorDeMiraGrados { get; private set; } = -1f;
        internal void ApuntarUnaVezA(Transform blanco)
        {
            if (blanco == null || driver == null || driver.Brain == null || driver.Brain.Current == null || driver.Rig == null) return;
            var yo = driver.Brain.Current.transform;
            var ojo = yo.position + Vector3.up * 0.7f;   // el pivote del soldado esta a 0,8 m de los pies: los ojos quedan ~0,7 m arriba
            var meta = blanco.position + Vector3.up * 0.4f;
            var d = meta - ojo;
            float yawObjetivo = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
            driver.Brain.RotateYaw(Mathf.DeltaAngle(yo.eulerAngles.y, yawObjetivo));
            float horiz = new Vector2(d.x, d.z).magnitude;
            float pitchObjetivo = Mathf.Atan2(d.y, Mathf.Max(0.1f, horiz)) * Mathf.Rad2Deg;   // + = mira hacia arriba (CameraRig.AddPitch)
            driver.Rig.AddPitch(pitchObjetivo - driver.Rig.Pitch);
            TutorialManager.UltimoErrorDeMiraGrados =  Mathf.Abs(Mathf.DeltaAngle(yo.eulerAngles.y, yawObjetivo)) + Mathf.Abs(pitchObjetivo - driver.Rig.Pitch);
        }
    }
}
