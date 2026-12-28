using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Dominio;
using SP.Player;
using SP.Vehicles;

namespace SP.Red
{
    // Segunda parte de la prueba: el invitado 1 da una orden, compra (si el modo tiene tienda), sube a un vehiculo, lo maneja con la tecla W,
    // pasa al canon, tira y se baja. Cada paso se mira en las dos maquinas.
    public sealed partial class PruebaDeCampanaEnRed
    {
        bool quieto;     // el bot suelta al soldado mientras se prueban los mandos

        string Ruta(string n) => Path.Combine(carpeta, n);

        IEnumerator MandosDelAnfitrion()
        {
            int antes = Coop.OrdenesPedidas; bool hayAliado = false;
            foreach (var x in ActorRegistry.All) hayAliado |= Libre(x);
            Proteger(true);   // se prueban los mandos, no el combate
            File.WriteAllText(Ruta("ordenes.txt"), "");
            yield return Esperar(() => File.Exists(Ruta("ordenes_listo.txt")), 45f, false);
            Ver(Coop.OrdenesPedidas > antes || !hayAliado, $"ordenes del invitado cumplidas en el anfitrion: {Coop.OrdenesPedidas - antes}");

            var dominio = DominioDirector.Activo;
            if (dominio != null)
            {
                int suyas = 0;
                System.Action<TeamId, TipoDeCompra, ResultadoDeCompra> oir = (b, t, r) => { if (b == TeamId.Player && t == TipoDeCompra.Asalto) { suyas++; Hito("compra pedida: " + t + " " + r); } };
                dominio.Tienda.Intento += oir;
                dominio.Economia.Subsidiar(TeamId.Player, 1000);
                yield return new WaitForSecondsRealtime(1.5f);
                File.WriteAllText(Ruta("comprar.txt"), "");
                yield return Esperar(() => suyas > 0, 20f, false);
                dominio.Tienda.Intento -= oir;
                Ver(suyas > 0, "la compra del invitado llego a la tienda del anfitrion");
            }

            var s = Remoto(1);
            var v = VehiculoPropio();
            if (v == null && dominio != null) { var u = dominio.Tienda.Regalar(TeamId.Player, TipoDeCompra.Blindado); v = u?.Vehiculo; }
            if (v == null || s == null) { Hito("sin vehiculo propio en esta mision: no se prueba manejar"); File.WriteAllText(Ruta("vehiculo.txt"), "no"); Proteger(false); yield break; }
            Proteger(true);
            foreach (var o in new System.Collections.Generic.List<Soldier>(v.Occupants)) v.Dismount(o);
            for (int k = 0; k < 3; k++)
            {
                s = Remoto(1);
                if (s == null) break;
                s.Health.Heal(500);
                s.transform.position = v.ClosestBoardingPoint(s.transform.position);
                yield return new WaitForSecondsRealtime(0.7f);
            }
            var desde = v.transform.position; int canonazos = Coop.CanonazosPedidos;
            File.WriteAllText(Ruta("vehiculo.txt"), v.name);
            float lejos = 0f; bool monto = false;
            float hasta = Time.realtimeSinceStartup + 60f;
            while (Time.realtimeSinceStartup < hasta && !File.Exists(Ruta("vehiculo_listo.txt")))
            {
                if (!monto && Remoto(1) != null && v.RoleOf(Remoto(1)) != null) { monto = true; Hito("el invitado subio a " + v.name + " de " + v.RoleOf(Remoto(1))); }
                lejos = Mathf.Max(lejos, Vector3.Distance(desde, v.transform.position));
                if (Remoto(1) != null && Remoto(1).Health.IsAlive) Remoto(1).Health.Heal(50);
                yield return null;
            }
            Ver(monto, "el invitado subio al vehiculo");
            Ver(lejos > 4f, $"el vehiculo que manejo el invitado avanzo {lejos:0.0} m en el anfitrion");
            if (v.TorretaCanon != null) Ver(Coop.CanonazosPedidos > canonazos, $"canonazos del invitado: {Coop.CanonazosPedidos - canonazos}");
            yield return new WaitForSecondsRealtime(1f);
            Ver(Remoto(1) != null && v.RoleOf(Remoto(1)) == null && !v.PlayerAboard, "el invitado se bajo y el vehiculo quedo libre");
            Proteger(false);
        }

        static void Proteger(bool si)
        {
            foreach (var s in ActorRegistry.All) if (s != null && s.Team == TeamId.Player) s.Health.Invulnerable = si;
            foreach (var v in Vehicle.Todos) if (v != null && v.Bando == TeamId.Player) v.Health.Invulnerable = si;
        }

        static Vehicle VehiculoPropio()
        {
            foreach (var v in Vehicle.Todos) if (v != null && v.Bando == TeamId.Player && !v.IsDestroyed && !v.EsAutonomo && v.gameObject.activeInHierarchy && v.GetComponent<VehicleMotor>() != null) return v;
            return null;
        }

        IEnumerator MandosDelInvitado()
        {
            yield return Esperar(() => File.Exists(Ruta("ordenes.txt")), 60f + segundosDeJuego * 3f, false);
            Soldier aliado = null;
            foreach (var x in ActorRegistry.All) if (Libre(x) && x.Brain.enabled) { aliado = x; break; }
            if (aliado != null)
            {
                var antes = aliado.transform.position; var punto = antes;
                for (int k = 0; k < 12; k++)
                {
                    var q = antes + Quaternion.Euler(0f, k * 30f, 0f) * Vector3.forward * 12f;
                    if (NavMesh.SamplePosition(q, out var h, 2f, NavMesh.AllAreas) && OrderService.IsValidDestination(h.position)) { punto = h.position; break; }
                }
                float primera = Vector3.Distance(antes, punto), cerca = primera;
                float hasta = Time.realtimeSinceStartup + 18f, otra = 0f;
                while (Time.realtimeSinceStartup < hasta && cerca > 3.5f && aliado.Health.IsAlive)
                {
                    if (Time.realtimeSinceStartup > otra) { otra = Time.realtimeSinceStartup + 4f; OrderService.IssueMoveOrder(aliado, punto); }
                    cerca = Mathf.Min(cerca, Vector3.Distance(aliado.transform.position, punto));
                    yield return null;
                }
                Hito($"ORDEN a {aliado.DisplayName}: estaba a {primera:0.0} m del punto y llego a {cerca:0.0} m ({Coop.OrdenesPedidas} pedidas)");
                Ver(cerca < primera - 3f || cerca < 3.5f, "el aliado obedecio la orden del invitado");
            }
            else Hito("sin aliado libre para ordenar");
            var todos = new System.Collections.Generic.List<Soldier>();
            foreach (var x in ActorRegistry.All) if (Libre(x)) todos.Add(x);
            OrderService.IssueFollowOrderForSelection(todos, Coop.MiSoldado);
            yield return new WaitForSecondsRealtime(1f);
            File.WriteAllText(Ruta("ordenes_listo.txt"), "");

            var dominio = DominioDirector.Activo;
            if (dominio != null)
            {
                yield return Esperar(() => File.Exists(Ruta("comprar.txt")), 30f, false);
                yield return new WaitForSecondsRealtime(0.5f);
                Hito($"TABLERO {dominio.Tablero.Puntos(TeamId.Player)} a {dominio.Tablero.Puntos(TeamId.Enemy)}, banderas {dominio.Tablero.BanderasDe(TeamId.Player)} y {dominio.Tablero.BanderasDe(TeamId.Enemy)}, creditos {dominio.Economia.Creditos(TeamId.Player)}, estados recibidos {Coop.EstadosDeModo}");
                Ver(Coop.EstadosDeModo > 5 && dominio.Economia.Creditos(TeamId.Player) >= 1000, "marcador y creditos llegan al invitado");
                var mando = dominio.GetComponent<MandoDeDominio>();
                Ver(mando != null && mando.ComprarYEnviar(TipoDeCompra.Asalto, -1) == ResultadoDeCompra.Ok, "el invitado compra un soldado de asalto");
            }

            yield return Esperar(() => File.Exists(Ruta("vehiculo.txt")), 60f, false);
            if (!File.Exists(Ruta("vehiculo.txt")) || File.ReadAllText(Ruta("vehiculo.txt")) == "no") yield break;
            quieto = true;
            yield return new WaitForSecondsRealtime(1f);
            var drv = PlayerInputDriver.Activo;
            Vehicle v = null; float d = float.MaxValue;
            foreach (var x in Vehicle.Todos) if (x != null && x.Bando == TeamId.Player && !x.IsDestroyed) { float e = Vector3.Distance(x.transform.position, Coop.MiSoldado.transform.position); if (e < d) { d = e; v = x; } }
            Hito($"pido subir a {(v != null ? v.name : "nada")} a {d:0.0} m");
            if (v != null)
            {
                drv.EnterVehicle(v);
                yield return Esperar(() => drv.CurrentSeat.HasValue, 8f, false);
                Ver(drv.CurrentSeat == VehicleSeatRole.Driver && Coop.MiAsiento == VehicleSeatRole.Driver, "voy al volante");
                var desde = v.transform.position; float lejos = 0f;
                foreach (var tecla in new[] { Key.W, Key.S })
                {
                    InputSystem.QueueStateEvent(Keyboard.current, new KeyboardState(tecla));
                    float hasta = Time.realtimeSinceStartup + 4f;
                    while (Time.realtimeSinceStartup < hasta) { lejos = Mathf.Max(lejos, Vector3.Distance(desde, v.transform.position)); yield return null; }
                    InputSystem.QueueStateEvent(Keyboard.current, new KeyboardState());
                    yield return new WaitForSecondsRealtime(0.5f);
                }
                Ver(lejos > 4f, $"manejo: {lejos:0.0} m");
                if (v.TorretaCanon != null)
                {
                    drv.SwitchSeat(VehicleSeatRole.Gunner);
                    yield return Esperar(() => Coop.MiAsiento == VehicleSeatRole.Gunner, 8f, false);
                    Ver(drv.CurrentSeat == VehicleSeatRole.Gunner, "paso al canon");
                    int tiros = 0;
                    for (int k = 0; k < 3; k++) { v.TorretaCanon.AddDesiredYaw(25f); yield return new WaitForSecondsRealtime(1.2f); if (v.TorretaCanon.TryFire()) tiros++; }
                    Ver(tiros > 0 && Coop.CanonazosPedidos > 0, $"tiro con el canon: {tiros} (recarga {v.TorretaCanon.CooldownFraction01:0.00} de {v.TorretaCanon.EffectiveCooldown:0.0} s, balas {(ProjectilePool.Activo != null ? "si" : "no")}, destruido {v.IsDestroyed}, asiento {Coop.MiAsiento})");
                    yield return new WaitForSecondsRealtime(1f);
                }
                drv.ExitVehicle();
                yield return Esperar(() => !drv.CurrentSeat.HasValue, 8f, false);
                yield return new WaitForSecondsRealtime(0.5f);
                Ver(!drv.CurrentSeat.HasValue && Coop.MiSoldado != null && Coop.MiSoldado.gameObject.activeInHierarchy, "me baje y sigo a pie");
            }
            File.WriteAllText(Ruta("vehiculo_listo.txt"), "");
            quieto = false;
        }
    }
}
