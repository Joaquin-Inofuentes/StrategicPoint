using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Vehicles;
using SP.Mil.Piezas.Modelo;
using SP.Mil.Piezas.Controlador;

namespace SP.EditorTools
{
    // Usabilidad por clase, sobre TODAS las piezas.
    public static partial class ChecksCoherencia
    {
        static Soldier MilSoldado(TeamId equipo, Vector3 pos, int vida = 100000)
        {
            var go = new GameObject("Soldado_Mil");
            go.transform.position = pos;
            go.AddComponent<Health>();
            var s = go.AddComponent<Soldier>();
            s.Configure("Soldado_Mil", equipo, default, vida);
            s.Bootstrap();
            ActorRegistry.Register(s);
            return s;
        }

        static void MilQuitar(Soldier s) { if (s == null) return; ActorRegistry.Unregister(s); UnityEngine.Object.DestroyImmediate(s.gameObject); }

        static (ProjectilePool pool, GameObject[] objetos) MilPool()
        {
            var bala = new GameObject("BalaMil"); var p = bala.AddComponent<Projectile>(); bala.SetActive(false);
            var go = new GameObject("PoolMil"); var pool = go.AddComponent<ProjectilePool>(); pool.Registrar();
            pool.Configure(p, 32);
            return (pool, new[] { bala, go });
        }

        static void MilPaso(ArmaMil arma, float dt)
        {
            arma.Tick(dt);
            SpatialGrid.Rebuild();
            Physics.SyncTransforms();
            foreach (var p in Projectile.ActiveInstances.ToArray()) if (p.gameObject.activeSelf) p.Tick(dt);
        }

        [Coherencia("MIL-PRE-ARMA cada arma dispara, respeta cadencia y recarga y dana a un Health")]
        public static List<string> MilPre_Arma()
        {
            var c = MilCatalogo(); var f = new List<string>(); var fab = FabricaDePiezas.Actual; fab.Vaciar();
            var (pool, objetos) = MilPool();
            var origen = new Vector3(0f, 1.2f, 0f);
            foreach (var ficha in c.Todos.Where(x => x.Clase == ClaseDePieza.Arma || x.Clase == ClaseDePieza.Desplegable && x.Tiene("dano")))
            {
                Soldier blanco = null; GameObject go = null;
                try
                {
                    var d = DatosDeArma.Desde(ficha);
                    go = fab.Crear(ficha.Id, Vector3.zero, Quaternion.identity);
                    var arma = go.GetComponent<ArmaMil>();
                    if (arma == null) { f.Add(ficha.Id + " sin ArmaMil"); continue; }
                    float dist = d.Modo == "melee" ? Mathf.Min(0.9f, d.Alcance * 0.8f) : d.Modo == "mina" ? 0.2f : Mathf.Min(4f, d.Alcance * 0.5f);
                    blanco = MilSoldado(TeamId.Enemy, origen + Vector3.forward * dist + Vector3.down * 0.4f);
                    if (d.Modo == "mina") blanco.gameObject.SetActive(false);
                    SpatialGrid.Rebuild();
                    int vida = blanco.Health.Current;
                    var apunta = blanco.transform.position + Vector3.up * 0.2f - origen;
                    if (d.Gravedad > 0f)
                    {
                        float v = Projectile.VelocidadBase * d.Velocidad, t = dist / v;
                        apunta.y += 0.5f * d.Gravedad * t * t;
                    }
                    if (!arma.TryFire(origen, apunta)) { f.Add(ficha.Id + " no dispara"); continue; }
                    if (arma.TryFire(origen, apunta)) f.Add(ficha.Id + " ignora la cadencia");
                    if (d.Modo == "mina") blanco.gameObject.SetActive(true);
                    float paso = Mathf.Min(0.02f, dist / Mathf.Max(1f, Projectile.VelocidadBase * d.Velocidad) * 0.5f);
                    paso = Mathf.Max(0.002f, paso);
                    for (float t = 0f; t < 2f && blanco.Health.Current == vida; t += paso) MilPaso(arma, paso);
                    if (blanco.Health.Current >= vida) f.Add($"{ficha.Id} no dana (modo {d.Modo}, dist {dist:0.0})");
                    // vaciar el cargador y recargar
                    blanco.gameObject.SetActive(false);
                    int guardia = 0;
                    while (arma.Municion > 0 && guardia++ < 2000) { arma.TryFire(origen, Vector3.up); for (int i = 0; i < 4; i++) arma.Tick(d.Cadencia * 0.3f); if (d.Modo == "mina") break; }
                    if (d.Modo != "mina")
                    {
                        if (arma.Municion != 0) f.Add($"{ficha.Id} no vacia el cargador ({arma.Municion})");
                        arma.Tick(d.Cadencia);
                        if (arma.TryFire(origen, Vector3.up)) f.Add(ficha.Id + " dispara sin municion");
                        if (arma.RecargaRestante <= 0f && d.Recarga > 0.05f) f.Add(ficha.Id + " no empieza la recarga");
                        arma.Tick(Mathf.Max(0.06f, d.Recarga) + 0.1f);
                        if (arma.Municion != d.Cargador) f.Add($"{ficha.Id} no recarga ({arma.Municion}/{d.Cargador})");
                    }
                }
                catch (Exception e) { f.Add(ficha.Id + " excepcion " + e.Message); }
                finally
                {
                    MilQuitar(blanco);
                    foreach (var p in Projectile.ActiveInstances.ToArray()) if (p.gameObject.activeSelf) pool.Release(p);
                    if (go != null) UnityEngine.Object.DestroyImmediate(go);
                }
                if (f.Count > 40) break;
            }
            foreach (var o in objetos) UnityEngine.Object.DestroyImmediate(o);
            pool = null; Projectile.ActiveInstances.Clear(); ProjectilePool.ReiniciarActivo(); fab.Vaciar();
            return Recortar(f);
        }

        [Coherencia("MIL-PRE-VEHICULO se aborda, avanza y gira sobre plano y rampa")]
        public static List<string> MilPre_Vehiculo()
        {
            var c = MilCatalogo(); var f = new List<string>(); var fab = FabricaDePiezas.Actual; fab.Vaciar();
            var piso = GameObject.CreatePrimitive(PrimitiveType.Cube);
            piso.transform.position = new Vector3(0f, -0.55f, 0f); piso.transform.localScale = new Vector3(400f, 1f, 400f);
            var rampa = GameObject.CreatePrimitive(PrimitiveType.Cube);
            rampa.transform.position = new Vector3(100f, -0.45f, 6f); rampa.transform.rotation = Quaternion.Euler(-4f, 0f, 0f); rampa.transform.localScale = new Vector3(30f, 1f, 40f);
            foreach (var ficha in c.Todos.Where(x => x.Clase == ClaseDePieza.Vehiculo))
                foreach (var salida in new[] { new Vector3(0f, 0f, 0f), new Vector3(100f, 0.1f, -4f) })
                {
                    Soldier yo = null; GameObject go = null;
                    try
                    {
                        go = fab.Crear(ficha.Id, salida, Quaternion.identity);
                        var v = go.GetComponent<VehiculoMil>();
                        if (v == null || v.Vehiculo == null) { f.Add(ficha.Id + " sin Vehicle"); continue; }
                        yo = MilSoldado(TeamId.Player, salida + Vector3.right * 4f, 100);
                        if (!v.Vehiculo.Mount(yo, VehicleSeatRole.Driver, true)) { f.Add(ficha.Id + " no se aborda"); continue; }
                        Physics.SyncTransforms();
                        var p0 = go.transform.position; float yaw0 = go.transform.eulerAngles.y;
                        for (int i = 0; i < 40; i++) { v.Motor.Drive(1f, 0f, 0.05f); Physics.SyncTransforms(); }
                        if (Vector3.Distance(p0, go.transform.position) < 1f) f.Add($"{ficha.Id} no avanza ({Vector3.Distance(p0, go.transform.position):0.00} m desde {salida.x})");
                        for (int i = 0; i < 40; i++) { v.Motor.Drive(1f, 1f, 0.05f); Physics.SyncTransforms(); }
                        if (Mathf.Abs(Mathf.DeltaAngle(yaw0, go.transform.eulerAngles.y)) < 5f) f.Add(ficha.Id + " no gira");
                        if (v.Vehiculo.Health.MaxHealth != DatosDeVehiculo.Desde(ficha).Vida) f.Add(ficha.Id + " vida no aplicada");
                    }
                    catch (Exception e) { f.Add(ficha.Id + " excepcion " + e.Message); }
                    finally
                    {
                        MilQuitar(yo);
                        if (go != null) { var v = go.GetComponent<Vehicle>(); if (v != null) Vehicle.Todos.Remove(v); UnityEngine.Object.DestroyImmediate(go); }
                    }
                    if (f.Count > 40) return Recortar(f);
                }
            UnityEngine.Object.DestroyImmediate(piso); UnityEngine.Object.DestroyImmediate(rampa); fab.Vaciar();
            return Recortar(f);
        }

        [Coherencia("MIL-PRE-INTERACCION Interact cambia de estado y el guardado lo devuelve igual")]
        public static List<string> MilPre_Interaccion()
        {
            var c = MilCatalogo(); var f = new List<string>(); var fab = FabricaDePiezas.Actual; fab.Vaciar();
            foreach (var ficha in c.Todos.Where(x => x.Clase != ClaseDePieza.Arma && x.Clase != ClaseDePieza.Vehiculo))
            {
                GameObject go = null;
                try
                {
                    go = fab.Crear(ficha.Id, new Vector3(500f, 0f, 500f), Quaternion.identity);
                    var it = go.GetComponent<InteractuableMil>();
                    if (it == null) { f.Add(ficha.Id + " sin InteractuableMil"); continue; }
                    if (!it.CanInteract(null)) { f.Add(ficha.Id + " no se puede interactuar"); continue; }
                    if (string.IsNullOrEmpty(it.GetPrompt(null))) f.Add(ficha.Id + " sin texto");
                    int antes = it.Estado;
                    it.Interact(null);
                    if (it.Estado == antes) f.Add(ficha.Id + " no cambia de estado");
                    var kv = new Dictionary<string, string>();
                    it.CapturarEstado(kv);
                    int estado = it.Estado, usos = it.UsosHechos, vida = it.Vida;
                    it.OnSpawn();
                    if (it.Estado != 0) f.Add(ficha.Id + " el pool no reinicia el estado");
                    it.RestaurarEstado(kv);
                    if (it.Estado != estado || it.UsosHechos != usos || it.Vida != vida) f.Add(ficha.Id + " el guardado no restaura");
                    if (ficha.Clase == ClaseDePieza.Destructible)
                    {
                        it.OnSpawn(); it.Danar(100000);
                        if (!it.Destruido || it.CanInteract(null)) f.Add(ficha.Id + " no se destruye");
                    }
                }
                catch (Exception e) { f.Add(ficha.Id + " excepcion " + e.Message); }
                finally { if (go != null) UnityEngine.Object.DestroyImmediate(go); }
                if (f.Count > 40) break;
            }
            fab.Vaciar();
            return Recortar(f);
        }
    }
}
