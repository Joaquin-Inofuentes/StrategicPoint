using System;
using System.Collections.Generic;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Efectos;
using SP.Vehicles;
using UnityEngine;

namespace SP.EditorTools
{
    // COH-EFX de CB-03/04/05/06/09/10/11/12 (P2.6, P2.7, P2.9). Sin modo Play: se mueve todo a mano y se llama a Tick.
    // Cada una: el disparador produce el efecto, respeta el tope, vuelve a 0 y apagado no crea nada.
    public static partial class ChecksCoherencia
    {
        const float Dt = 0.05f;

        sealed class BancoDeEfectos : IDisposable
        {
            public readonly DirectorDeEfectos Director;
            readonly List<GameObject> objetos = new List<GameObject>();
            readonly List<Vehicle> vehiculos = new List<Vehicle>();
            readonly List<Soldier> soldados = new List<Soldier>();

            public BancoDeEfectos(string nombreDelPiso = "PisoBarro", params string[] args)
            {
                AjustesDeCampo.LeerLinea(args);
                var piso = GameObject.CreatePrimitive(PrimitiveType.Cube);
                piso.name = nombreDelPiso;
                piso.transform.position = new Vector3(0f, -0.5f, 0f);
                piso.transform.localScale = new Vector3(200f, 1f, 200f);
                objetos.Add(piso);
                Physics.SyncTransforms();
                Director = DirectorDeEfectos.Crear("SC_TestLevel");
            }

            public Vehicle Tanque(Vector3 posicion)
            {
                var go = new GameObject("Tanque_Coherencia");
                go.transform.position = posicion + Vector3.up;
                go.AddComponent<BoxCollider>().size = new Vector3(3f, 2f, 5f);
                var v = go.AddComponent<Vehicle>();
                objetos.Add(go);
                vehiculos.Add(v);
                if (!Vehicle.Todos.Contains(v)) Vehicle.Todos.Add(v);
                return v;
            }

            public Soldier Soldado(TeamId equipo, Vector3 posicion, int vida = 100)
            {
                var go = new GameObject("Soldado_Coherencia");
                go.transform.position = posicion + Vector3.up * 0.8f;
                go.AddComponent<Health>();
                var s = go.AddComponent<Soldier>();
                s.Configure("Soldado_Coherencia", equipo, default, 100);
                s.Bootstrap();
                if (vida < 100) s.Health.RestaurarVida(vida);
                ActorRegistry.Register(s);
                objetos.Add(go);
                soldados.Add(s);
                return s;
            }

            public void Avanzar(Transform t, Vector3 porSegundo, float segundos)
            {
                for (float s = 0f; s < segundos; s += Dt)
                {
                    t.position += porSegundo * Dt;
                    Physics.SyncTransforms();
                    Director.Tick(Dt);
                }
            }

            public void Esperar(float segundos, float paso = 0.5f)
            {
                for (float s = 0f; s < segundos; s += paso) Director.Tick(paso);
            }

            public void Dispose()
            {
                Director.Desarmar();
                UnityEngine.Object.DestroyImmediate(Director.gameObject);
                foreach (var v in vehiculos) Vehicle.Todos.Remove(v);
                foreach (var s in soldados) ActorRegistry.Unregister(s);
                foreach (var o in objetos) UnityEngine.Object.DestroyImmediate(o);
                AjustesDeCampo.Reiniciar();
            }
        }

        static string Vivo(EfectoDeCampo e, int minimoDisparos = 1)
        {
            if (e == null) return "el efecto no esta encendido";
            if (e.Disparos < minimoDisparos) return e.Codigo + ": no se disparo";
            if (e.Instancias <= 0) return e.Codigo + ": sin instancias";
            if (e.Instancias > e.Tope.Instancias) return $"{e.Codigo}: {e.Instancias} instancias, tope {e.Tope.Instancias}";
            return null;
        }

        static string Vacio(EfectoDeCampo e) => e.Instancias == 0 ? null : $"{e.Codigo}: quedaron {e.Instancias} instancias";

        static string Apagado<T>(string codigo) where T : EfectoDeCampo
        {
            using (var b = new BancoDeEfectos("PisoBarro", "-campooff", codigo))
            {
                if (DirectorDeEfectos.Efecto<T>() != null) return codigo + " encendido con -campooff";
                foreach (var e in b.Director.Efectos)
                    if (e.Codigo == codigo && e.Raiz != null) return codigo + " apagado pero creo objetos";
            }
            return null;
        }

        [Coherencia("COH-EFX-03")]
        public static string Efx03_Rodadura()
        {
            using (var b = new BancoDeEfectos())
            {
                var v = b.Tanque(Vector3.zero);
                var e = DirectorDeEfectos.Efecto<CB03_BarroDeRodadura>();
                b.Director.Tick(Dt);
                b.Avanzar(v.transform, Vector3.forward * 8f, 3f);
                var falla = Vivo(e);
                if (falla != null) return falla;
                if (e.UltimaSuperficie != SuperficieDeCampo.Barro) return "esperaba barro y dio " + e.UltimaSuperficie;
                if (e.Delata(v)) return "el barro no levanta polvareda que delate";
                b.Esperar(5f);
                falla = Vacio(e);
                if (falla != null) return falla;
            }
            using (var b = new BancoDeEfectos("PisoRutaTierra_x"))
            {
                // "Ruta" en el nombre da asfalto: polvo tenue, que no delata. El vehiculo quieto tampoco emite.
                var v = b.Tanque(Vector3.zero);
                var e = DirectorDeEfectos.Efecto<CB03_BarroDeRodadura>();
                b.Esperar(2f, Dt);
                if (e.Disparos != 0) return "emite detenido";
                b.Avanzar(v.transform, Vector3.forward * 8f, 2f);
                if (e.UltimaSuperficie != SuperficieDeCampo.Asfalto) return "esperaba asfalto y dio " + e.UltimaSuperficie;
                if (e.Delata(v)) return "el polvo tenue del asfalto no delata";
            }
            return Apagado<CB03_BarroDeRodadura>("CB-03");
        }

        [Coherencia("COH-EFX-04")]
        public static string Efx04_Vegetacion()
        {
            using (var b = new BancoDeEfectos())
            {
                var v = b.Tanque(new Vector3(0f, 0f, -80f));
                var e = DirectorDeEfectos.Efecto<CB04_VegetacionAplastada>();
                e.HayVegetacion = _ => false;
                b.Director.Tick(Dt);
                b.Avanzar(v.transform, Vector3.forward * 10f, 1f);
                if (e.Disparos != 0) return "aplasto sin vegetacion";
                e.HayVegetacion = _ => true;
                b.Avanzar(v.transform, Vector3.forward * 10f, 14f);
                var falla = Vivo(e, 50);
                if (falla != null) return falla;
                b.Esperar(65f);
                falla = Vacio(e);
                if (falla != null) return falla;
            }
            return Apagado<CB04_VegetacionAplastada>("CB-04");
        }

        [Coherencia("COH-EFX-05")]
        public static string Efx05_Pisadas()
        {
            using (var b = new BancoDeEfectos())
            {
                var s = b.Soldado(TeamId.Enemy, Vector3.zero);
                var e = DirectorDeEfectos.Efecto<CB05_Pisadas>();
                b.Director.Tick(Dt);
                b.Avanzar(s.transform, Vector3.forward * 3f, 3f);
                var falla = Vivo(e, 8);
                if (falla != null) return falla;
                if (!e.RastroEnemigo(s.transform.position, 3f, out _, out var rumbo) || rumbo.z < 0.9f) return "no se puede rastrear al enemigo";
                b.Esperar(CB05_Pisadas.SegundosDeRastreo + 1f);
                if (e.RastroEnemigo(s.transform.position, 3f, out _, out _)) return "el rastro sigue fresco despues de 15 s";
                b.Esperar(30f);
                falla = Vacio(e);
                if (falla != null) return falla;
            }
            using (var b = new BancoDeEfectos("PisoHormigonAsfalto"))
            {
                var s = b.Soldado(TeamId.Player, Vector3.zero);
                var e = DirectorDeEfectos.Efecto<CB05_Pisadas>();
                b.Director.Tick(Dt);
                b.Avanzar(s.transform, Vector3.forward * 3f, 2f);
                if (e.Disparos != 0) return "dejo pisadas secas en el asfalto";
                InfluenciaDeCampo.Agregar(TipoDeInfluencia.Charco, s.transform.position + Vector3.forward, 1.5f, 30f);
                b.Avanzar(s.transform, Vector3.forward * 3f, 3f);
                if (e.Disparos < 3) return "no dejo pisadas mojadas al salir del charco";
            }
            return Apagado<CB05_Pisadas>("CB-05");
        }

        [Coherencia("COH-EFX-06")]
        public static string Efx06_Casquillos()
        {
            using (var b = new BancoDeEfectos())
            {
                var s = b.Soldado(TeamId.Player, Vector3.zero);
                var e = DirectorDeEfectos.Efecto<CB06_Casquillos>();
                for (int i = 0; i < 600; i++)
                {
                    EventBus.Instance.Publish(new ShotFiredEvent(s.Id));
                    b.Director.Tick(0.02f);
                }
                var falla = Vivo(e, 600);
                if (falla != null) return falla;
                if (!CB06_Casquillos.DisparoDeTorreta(1f, 0f) || CB06_Casquillos.DisparoDeTorreta(0.5f, 0.6f)) return "deteccion de disparo de torreta";
                b.Esperar(45f);
                falla = Vacio(e);
                if (falla != null) return falla;
            }
            return Apagado<CB06_Casquillos>("CB-06");
        }

        [Coherencia("COH-EFX-09")]
        public static string Efx09_Sangre()
        {
            using (var b = new BancoDeEfectos())
            {
                var sano = b.Soldado(TeamId.Enemy, new Vector3(10f, 0f, 0f));
                var herido = b.Soldado(TeamId.Enemy, Vector3.zero, 15);
                var e = DirectorDeEfectos.Efecto<CB09_RastroDeSangre>();
                b.Director.Tick(Dt);
                b.Avanzar(sano.transform, Vector3.forward * 3f, 2f);
                if (e.Disparos != 0) return "sangra un soldado sano";
                b.Avanzar(herido.transform, Vector3.forward * 3f, 3f);
                var falla = Vivo(e, 8);
                if (falla != null) return falla;
                if (!e.RastroDe(herido.Id, out var ultima) || Vector3.Distance(ultima, herido.transform.position) > 1.5f) return "no se puede seguir al herido";
                if (!e.HaySangre(ultima)) return "HaySangre no encuentra la gota";
                b.Esperar(65f);
                falla = Vacio(e);
                if (falla != null) return falla;
            }
            return Apagado<CB09_RastroDeSangre>("CB-09");
        }

        [Coherencia("COH-EFX-10")]
        public static string Efx10_Escape()
        {
            using (var b = new BancoDeEfectos())
            {
                var v = b.Tanque(Vector3.zero);
                var e = DirectorDeEfectos.Efecto<CB10_EscapeDiesel>();
                b.Esperar(1f, Dt);
                if (e.Disparos != 0) return "echa humo un tanque vacio y detenido";
                b.Avanzar(v.transform, Vector3.forward * 6f, Dt * 2f);
                if (e.Disparos == 0 || e.UltimoRegimen != CB10_EscapeDiesel.Regimen.Acelerando) return "sin bocanada al arrancar";
                b.Avanzar(v.transform, Vector3.forward * 6f, 2f);
                var falla = Vivo(e, 3);
                if (falla != null) return falla;
                if (e.UltimoRegimen != CB10_EscapeDiesel.Regimen.Crucero) return "no pasa a crucero";
                b.Esperar(5f);
                falla = Vacio(e);
                if (falla != null) return falla;
            }
            return Apagado<CB10_EscapeDiesel>("CB-10");
        }

        [Coherencia("COH-EFX-11")]
        public static string Efx11_OndaDeCanon()
        {
            using (var b = new BancoDeEfectos())
            {
                var e = DirectorDeEfectos.Efecto<CB11_OndaDeCanon>();
                var boca = new Vector3(0f, 2f, 0f);
                for (int i = 0; i < 20; i++) e.Disparar(boca, Vector3.forward);
                var falla = Vivo(e, 20);
                if (falla != null) return falla;
                if (!InfluenciaDeCampo.Consultar(TipoDeInfluencia.Supresion, boca + Vector3.right * 3f)) return "no aturde a 3 m de la boca";
                if (InfluenciaDeCampo.Consultar(TipoDeInfluencia.Supresion, boca + Vector3.right * 5f)) return "aturde a 5 m de la boca";
                b.Esperar(5f);
                if (InfluenciaDeCampo.Consultar(TipoDeInfluencia.Supresion, boca)) return "el aturdimiento no vence";
                falla = Vacio(e);
                if (falla != null) return falla;
            }
            return Apagado<CB11_OndaDeCanon>("CB-11");
        }

        [Coherencia("COH-EFX-12")]
        public static string Efx12_Chispas()
        {
            using (var b = new BancoDeEfectos())
            {
                var v = b.Tanque(Vector3.zero);
                var muro = GameObject.CreatePrimitive(PrimitiveType.Cube);
                try
                {
                    muro.name = "Muro";
                    muro.transform.position = new Vector3(1.9f, 1.5f, 5f);
                    muro.transform.localScale = new Vector3(0.6f, 3f, 30f);
                    Physics.SyncTransforms();
                    var e = DirectorDeEfectos.Efecto<CB12_ChispasDeRoce>();
                    b.Director.Tick(Dt);
                    b.Avanzar(v.transform, Vector3.forward * 6f, 2f);
                    var falla = Vivo(e, 5);
                    if (falla != null) return falla;
                    if (!InfluenciaDeCampo.Consultar(TipoDeInfluencia.Ruido, v.transform.position)) return "el roce no hace ruido";
                    b.Esperar(4f);
                    falla = Vacio(e);
                    if (falla != null) return falla;
                }
                finally { UnityEngine.Object.DestroyImmediate(muro); }
            }
            return Apagado<CB12_ChispasDeRoce>("CB-12");
        }
    }
}
