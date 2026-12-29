using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Tropa;

namespace SP.EditorTools
{
    // UNI-RESERVA-*: el soldado que vuelve de la reserva no se acuerda de nada del anterior.
    public static partial class ChecksCoherencia
    {
        [Coherencia("UNI-RESERVA-01")]
        static List<string> UniReservaLimpia()
        {
            var f = new List<string>();
            var d = DomEscenario();
            var dueno = new object();
            try
            {
                ReservaDeSoldados.Activar(dueno);
                foreach (var bando in new[] { TeamId.Player, TeamId.Enemy })
                {
                    var prefab = bando == TeamId.Player ? d.prefabAliado : d.prefabEnemigo;
                    PedidoDeSoldado Pedido(string nombre, ClaseDeTropa clase) => new PedidoDeSoldado
                    { Prefab = prefab, Nombre = nombre, Bando = bando, Clase = clase, Vida = 90, Rumbo = Quaternion.identity, Punto = new Vector3(60f, 0f, 60f) };

                    var usado = FabricaDeSoldados.Crear(Pedido("Usado", ClaseDeTropa.Asalto));
                    var cuerpo = usado.gameObject;
                    int idViejo = usado.Id;
                    // Se ensucia todo lo que una vida deja: orden, posesion, arma, granadas, rapidez, encierro, auxilio, cuerpo y muerte.
                    usado.Brain.IssueMoveOrder(new Vector3(70f, 0f, 70f));
                    usado.Brain.IsPossessedByPlayer = true;
                    usado.Brain.Pasivo = true;
                    usado.Weapon.ReponerGranadas(0);
                    usado.Weapon.Loadout.Clear();
                    usado.Motor.FactorDeBuff = 0.5f;
                    usado.Encarcelado = true; usado.Estabilizado = true; usado.Auxilio = 3f; usado.RestoDeCaida = 4f; usado.DtLodPendiente = 1f;
                    usado.Weapon.enabled = false;
                    var colisionador = usado.GetComponentInChildren<Collider>();
                    if (colisionador != null) colisionador.enabled = false;
                    var hueso = usado.transform.GetChild(0);
                    var giro = hueso.localRotation;
                    hueso.localRotation = Quaternion.Euler(80f, 0f, 0f);
                    new GameObject("CascoDeObra").transform.SetParent(usado.transform, false);
                    usado.Health.TakeDamage(10000, -1);
                    usado.Health.MorirDeVerdad();
                    FabricaDeSoldados.Retirar(usado);
                    if (cuerpo == null) { f.Add($"{bando}: el retirado se destruyo en vez de guardarse"); continue; }
                    ActorRegistry.Rebarrer();   // el barrido periodico de la escena no lo puede volver a dar de alta
                    if (cuerpo.activeSelf || ActorRegistry.All.Contains(usado)) f.Add($"{bando}: guardado pero a la vista");

                    Random.InitState(7);
                    var reusado = FabricaDeSoldados.Crear(Pedido("Nuevo", ClaseDeTropa.Fusilero));
                    if (reusado.gameObject != cuerpo) { f.Add($"{bando}: no se reuso el cuerpo"); continue; }
                    ReservaDeSoldados.Desactivar(dueno);   // el testigo nace de cero, y el reusado no se va con la reserva
                    Random.InitState(7);
                    var testigo = FabricaDeSoldados.Crear(Pedido("Nuevo", ClaseDeTropa.Fusilero));
                    ReservaDeSoldados.Activar(dueno);

                    if (reusado.Id == idViejo) f.Add($"{bando}: conserva el numero del anterior");
                    if (!ActorRegistry.All.Contains(reusado) || ActorRegistry.FindById(reusado.Id) != reusado) f.Add($"{bando}: no esta registrado");
                    if (!reusado.Health.IsAlive || reusado.Health.MuerteDefinitiva || reusado.Health.Current != 90) f.Add($"{bando}: vida {reusado.Health.Current}, muerto {reusado.Health.MuerteDefinitiva}");
                    if (reusado.Brain.IsPossessedByPlayer || reusado.Brain.Pasivo || reusado.Brain.CurrentOrderDestination.HasValue) f.Add($"{bando}: la IA recuerda posesion, orden o pasividad");
                    if (reusado.Encarcelado || reusado.Estabilizado || reusado.Auxilio != 0f || reusado.RestoDeCaida != -1f) f.Add($"{bando}: recuerda la caida");
                    if (reusado.transform.Find("CascoDeObra") != null) f.Add($"{bando}: trae el casco del anterior");
                    if (Quaternion.Angle(reusado.transform.GetChild(0).localRotation, giro) > 1f) f.Add($"{bando}: el cuerpo quedo en la pose del muerto");
                    if (reusado.Health.ActorId != reusado.Id) f.Add($"{bando}: la vida quedo con el numero del anterior");
                    ReservaCompararCampos(bando, reusado, testigo, f);
                    ReservaDeSoldados.Desactivar(dueno);
                    ReservaDeSoldados.Activar(dueno);
                    FabricaDeSoldados.Retirar(reusado); FabricaDeSoldados.Retirar(testigo);
                }
            }
            finally { ReservaDeSoldados.Desactivar(dueno); d.Liberar(); }
            return f;
        }

        [Coherencia("UNI-RESERVA-02")]
        static List<string> UniReservaDeVehiculosLimpia()
        {
            var f = new List<string>();
            var d = DomEscenario();
            var dueno = new object();
            try
            {
                if (d.prefabVehiculo == null) d.prefabVehiculo = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/P_Tank.prefab");
                if (d.prefabVehiculo == null) { f.Add("sin prefab de vehiculo para medir"); return f; }
                foreach (bool ligero in new[] { false, true })
                {
                    ReservaDeVehiculos.Activar(dueno);
                    var go = ReservaDeVehiculos.Sacar(d.prefabVehiculo, ligero, new Vector3(60f, 0.6f, 60f), Quaternion.identity, null);
                    var v = go.GetComponent<SP.Vehicles.Vehicle>();
                    int hijos = go.GetComponentsInChildren<Transform>(true).Length;
                    var pivote = go.transform.Find(ligero ? "MetralletaMount/MetralletaPivot" : "TurretMount/TurretPivot");
                    var padreDelPivote = pivote != null ? pivote.parent : null;
                    // Se usa: otro bando, escala y motor de otro modelo, casco de obra colgado, reventado (el canon sale volando).
                    v.AsignarBando(TeamId.Enemy, Color.red);
                    go.transform.localScale *= 1.4f;
                    var motor = go.GetComponent<SP.Vehicles.VehicleMotor>();
                    if (motor != null) { motor.Configurar(motor.VelocidadBase * 2f, motor.Aceleracion * 2f); motor.enabled = false; }
                    v.TakeDamage(100000, -1);
                    if (!v.IsDestroyed) f.Add("no se pudo reventar: no se midio");
                    if (!ReservaDeVehiculos.Devolver(v)) { f.Add($"ligero={ligero}: los restos no vuelven a la reserva"); continue; }
                    if (go.activeSelf || SP.Vehicles.Vehicle.Todos.Contains(v) || WorldSystemsRegistry.Vehicles.Contains(v)) f.Add($"ligero={ligero}: guardado pero a la vista");

                    var otra = ReservaDeVehiculos.Sacar(d.prefabVehiculo, ligero, new Vector3(60f, 0.6f, 60f), Quaternion.identity, null);
                    if (otra != go) { f.Add($"ligero={ligero}: no se reuso"); continue; }
                    ReservaDeVehiculos.Desactivar(dueno);
                    ReservaDeVehiculos.Activar(new object());
                    var testigo = ReservaDeVehiculos.Sacar(d.prefabVehiculo, ligero, new Vector3(70f, 0.6f, 60f), Quaternion.identity, null);
                    var w = testigo.GetComponent<SP.Vehicles.Vehicle>();
                    if (v.IsDestroyed || v.FinalExplosionDone || v.Health.Current != w.Health.Current) f.Add($"ligero={ligero}: vuelve roto");
                    if (v.Bando != w.Bando || v.OccupantCount != 0) f.Add($"ligero={ligero}: recuerda bando u ocupantes");
                    if ((go.transform.localScale - testigo.transform.localScale).sqrMagnitude > 1e-4f) f.Add($"ligero={ligero}: recuerda la escala");
                    if (go.GetComponentsInChildren<Transform>(true).Length != hijos) f.Add($"ligero={ligero}: {go.GetComponentsInChildren<Transform>(true).Length} piezas, nacio con {hijos}");
                    if (pivote != null && pivote.parent != padreDelPivote) f.Add($"ligero={ligero}: el canon no volvio a su lugar");
                    var mw = testigo.GetComponent<SP.Vehicles.VehicleMotor>();
                    if (motor != null && (!motor.enabled || !Mathf.Approximately(motor.VelocidadBase, mw.VelocidadBase))) f.Add($"ligero={ligero}: recuerda el motor");
                    Object.DestroyImmediate(testigo); Object.DestroyImmediate(go);
                }
            }
            finally { d.Liberar(); ReservaDeVehiculos.Activar(dueno); ReservaDeVehiculos.Desactivar(dueno); }
            return f;
        }

        // Campo por campo de cada componente del juego: numeros, textos, marcas y largo de las colecciones.
        static void ReservaCompararCampos(TeamId bando, Soldier a, Soldier b, List<string> f)
        {
            foreach (var cb in b.GetComponents<MonoBehaviour>())
            {
                var tipo = cb.GetType();
                if (tipo.Namespace == null || !tipo.Namespace.StartsWith("SP.") || tipo == typeof(FotoDeSoldado)) continue;
                var ca = a.GetComponent(tipo) as MonoBehaviour;
                if (ca == null) { f.Add($"{bando}: al reusado le falta {tipo.Name}"); continue; }
                if (ca.enabled != cb.enabled) f.Add($"{bando}: {tipo.Name}.enabled = {ca.enabled}");
                foreach (var campo in FotoDeSoldado.CamposDe(tipo))
                {
                    if (campo.Name == "id" || campo.Name.Contains("ActorId")) continue;   // identidad propia: se mira aparte
                    object x = campo.GetValue(ca), y = campo.GetValue(cb);
                    var t = campo.FieldType;
                    bool igual = t.IsValueType || t == typeof(string) ? Equals(x, y)
                        : x is ICollection cx && y is ICollection cy ? cx.Count == cy.Count
                        : (x as Object != null || x != null && !(x is Object)) == (y as Object != null || y != null && !(y is Object));
                    if (!igual) f.Add($"{bando}: {tipo.Name}.{campo.Name} = {x} (nuevo: {y})");
                }
            }
        }
    }
}
