using System;
using System.Collections.Generic;
using SP.Core;
using SP.Efectos;
using SP.Vehicles;
using UnityEngine;

namespace SP.EditorTools
{
    // COH-EFX-07/08/13/14/15/16 (P2.8, P2.14, P2.15): disparador, tope, vida, influencia y apagado, sin modo Play.
    public static partial class ChecksCoherencia
    {
        // Escena de prueba: piso, director y vehiculos anotados a mano (en modo Editor no corre OnEnable).
        sealed class Banco : IDisposable
        {
            readonly List<GameObject> objetos = new List<GameObject>();
            public readonly DirectorDeEfectos Director;

            public Banco()
            {
                AjustesDeCampo.Reiniciar();
                var piso = GameObject.CreatePrimitive(PrimitiveType.Cube);
                piso.name = "Piso";
                piso.transform.position = new Vector3(0f, -0.5f, 0f);
                piso.transform.localScale = new Vector3(60f, 1f, 60f);
                objetos.Add(piso);
                Physics.SyncTransforms();
                Director = DirectorDeEfectos.Crear("SC_TestLevel");
            }

            public Vehicle Vehiculo(Vector3 punto)
            {
                var go = new GameObject("VehiculoDePrueba");
                go.transform.position = punto;
                var caja = go.AddComponent<BoxCollider>();
                caja.center = Vector3.up;
                caja.size = new Vector3(2.4f, 1.4f, 4.5f);
                var v = go.AddComponent<Vehicle>();
                objetos.Add(go);
                if (!Vehicle.Todos.Contains(v)) Vehicle.Todos.Add(v);
                Physics.SyncTransforms();
                return v;
            }

            public GameObject Objeto(Vector3 punto)
            {
                var go = new GameObject("ObjetoDePrueba");
                go.transform.position = punto;
                objetos.Add(go);
                return go;
            }

            public void Correr(float segundos, float paso = 0.1f)
            {
                for (float t = 0f; t < segundos; t += paso) Director.Tick(paso);
            }

            // Apagado por panel o -campooff: no hay efecto ni raiz.
            public string Apagado(string codigo)
            {
                AjustesDeCampo.Fijar(codigo, false);
                Director.Tick(0.02f);
                foreach (var e in Director.Efectos)
                    if (e.Codigo == codigo) return e.Activo || e.Raiz != null || e.Instancias != 0 ? codigo + " apagado sigue creando cosas" : null;
                return codigo + " no esta en el director";
            }

            public void Dispose()
            {
                Director.Desarmar();
                UnityEngine.Object.DestroyImmediate(Director.gameObject);
                foreach (var go in objetos)
                {
                    if (go == null) continue;
                    var v = go.GetComponent<Vehicle>();
                    if (v != null) Vehicle.Todos.Remove(v);
                    UnityEngine.Object.DestroyImmediate(go);
                }
                CB08_Charcos.QuitarSitios();
                AjustesDeCampo.Reiniciar();
                InfluenciaDeCampo.Limpiar();
            }
        }

        static void Destruido(Vehicle v) => EventBus.Instance.Publish(new VehicleDestroyedEvent(v));

        [Coherencia("COH-EFX-07")]
        public static string Efx07_Aceite()
        {
            using var banco = new Banco();
            var efecto = DirectorDeEfectos.Efecto<CB07_Aceite>();
            var v = banco.Vehiculo(Vector3.zero);
            v.PonerVida01(0.4f);
            banco.Correr(1f);
            if (efecto.Instancias == 0) return "un vehiculo al 40 % no gotea";
            Destruido(v);
            if (efecto.Charcos != 1 || !InfluenciaDeCampo.Consultar(TipoDeInfluencia.Aceite, Vector3.zero)) return "al destruirse no deja charco inflamable";
            v.PonerVida01(1f);
            CB07_Aceite.Encender(Vector3.zero, 3f, v);
            if (efecto.Encendidos != 0) return "sus propios estallidos lo encienden";
            InfluenciaDeCampo.Agregar(TipoDeInfluencia.Fuego, new Vector3(1.5f, 0.3f, 0f), 1f, 1f);
            banco.Correr(0.2f);
            if (efecto.Encendidos != 1) return "el fuego no enciende el charco";
            banco.Correr(2f);
            if (!InfluenciaDeCampo.Consultar(TipoDeInfluencia.Fuego, new Vector3(0f, 0.5f, 0f))) return "el charco encendido no es zona de fuego";
            banco.Correr(60f, 0.5f);
            if (efecto.Instancias != 0) return "quedan " + efecto.Instancias + " instancias al terminar";
            return banco.Apagado("CB-07");
        }

        [Coherencia("COH-EFX-08")]
        public static string Efx08_Charcos()
        {
            CB08_Charcos.QuitarSitios();
            CB08_Charcos.AgregarSitio(Vector3.zero, 2f);
            using var banco = new Banco();
            var efecto = DirectorDeEfectos.Efecto<CB08_Charcos>();
            banco.Correr(0.3f);
            if (efecto.Sitios != 1 || efecto.Instancias != 1) return $"sitios {efecto.Sitios}, quads {efecto.Instancias}";
            if (!InfluenciaDeCampo.Consultar(TipoDeInfluencia.Charco, Vector3.zero)) return "el sitio no es zona de charco";
            if (InfluenciaDeCampo.Consultar(TipoDeInfluencia.Ruido, Vector3.zero)) return "hace ruido sin que nadie lo cruce";
            banco.Vehiculo(Vector3.zero);
            banco.Correr(0.2f);
            if (efecto.Cruces == 0 || !InfluenciaDeCampo.Consultar(TipoDeInfluencia.Ruido, Vector3.zero)) return "cruzarlo no salpica ni hace ruido";
            for (int i = 0; i < 80; i++) CB08_Charcos.AgregarSitio(new Vector3(i % 9, 0f, i / 9), 0.5f);
            banco.Correr(0.7f);
            if (efecto.Instancias > efecto.Tope.Instancias || efecto.Sitios > CB08_Charcos.MaximoDeSitios) return "supero el tope";
            var error = banco.Apagado("CB-08");
            return error ?? (InfluenciaDeCampo.Consultar(TipoDeInfluencia.Charco, Vector3.zero) ? "apagado deja zonas de charco" : null);
        }

        [Coherencia("COH-EFX-13")]
        public static string Efx13_Dano()
        {
            using var banco = new Banco();
            var efecto = DirectorDeEfectos.Efecto<CB13_DanoDeVehiculo>();
            var v = banco.Vehiculo(Vector3.zero);
            banco.Correr(0.2f);
            if (efecto.Instancias != 0) return "un vehiculo sano tiene dano";
            float[] vidas = { 0.7f, 0.45f, 0.2f };
            for (int i = 0; i < vidas.Length; i++)
            {
                v.PonerVida01(vidas[i]);
                banco.Correr(0.5f);
                if (efecto.EtapaActual(v) != i + 1) return $"al {vidas[i]:P0} la etapa es {efecto.EtapaActual(v)}";
                bool arde = InfluenciaDeCampo.Consultar(TipoDeInfluencia.Fuego, Vector3.up);
                if (arde != (i == 2)) return $"al {vidas[i]:P0} zona de fuego = {arde}";
            }
            v.PonerVida01(1f);
            banco.Correr(0.2f);
            if (efecto.Instancias != 0 || InfluenciaDeCampo.Consultar(TipoDeInfluencia.Fuego, Vector3.up)) return "reparado sigue danado";
            return banco.Apagado("CB-13");
        }

        [Coherencia("COH-EFX-14")]
        public static string Efx14_Municion()
        {
            using var banco = new Banco();
            var efecto = DirectorDeEfectos.Efecto<CB14_MunicionEnCadena>();
            var v = banco.Vehiculo(Vector3.zero);
            Destruido(v);
            if (efecto.Instancias != 1 || !InfluenciaDeCampo.Consultar(TipoDeInfluencia.Peligro, Vector3.up)) return "sin cadena o sin zona de peligro";
            banco.Correr(CB14_MunicionEnCadena.Segundos + 0.5f);
            if (efecto.Estallidos < 4) return "solo hubo " + efecto.Estallidos + " estallidos";
            if (efecto.Instancias != 0 || InfluenciaDeCampo.Consultar(TipoDeInfluencia.Peligro, Vector3.up)) return "no termina a los 6 s";
            for (int i = 0; i < 20; i++) Destruido(v);
            if (efecto.Instancias > efecto.Tope.Instancias) return "supero el tope";
            return banco.Apagado("CB-14");
        }

        [Coherencia("COH-EFX-15")]
        public static string Efx15_Carcasa()
        {
            if (CB15_CarcasaAlRojo.BrilloA(0f) < 1f || CB15_CarcasaAlRojo.BrilloA(60f) > 0f) return "el brillo no se apaga en 60 s";
            using var banco = new Banco();
            var efecto = DirectorDeEfectos.Efecto<CB15_CarcasaAlRojo>();
            var v = banco.Vehiculo(Vector3.zero);
            Destruido(v);
            banco.Correr(1f);
            var humo = new Vector3(0f, 1.7f, 0f);
            if (efecto.Instancias != 1 || !InfluenciaDeCampo.Consultar(TipoDeInfluencia.Humo, humo)) return "sin carcasa o sin zona de humo";
            banco.Correr(CB15_CarcasaAlRojo.SegundosDeColumna, 0.5f);
            if (efecto.Instancias != 0 || InfluenciaDeCampo.Consultar(TipoDeInfluencia.Humo, humo)) return "la columna no termina";
            for (int i = 0; i < 20; i++) Destruido(v);
            if (efecto.Instancias > efecto.Tope.Instancias) return "supero el tope";
            return banco.Apagado("CB-15");
        }

        [Coherencia("COH-EFX-16")]
        public static string Efx16_Rotor()
        {
            using var banco = new Banco();
            var efecto = DirectorDeEfectos.Efecto<CB16_LavadoDeRotor>();
            var heli = banco.Objeto(new Vector3(0f, 6f, 0f)).transform;
            CB16_LavadoDeRotor.Registrar(heli);
            try
            {
                banco.Correr(1f);
                if (efecto.Instancias != 1) return "a 6 m del suelo no sopla";
                if (!InfluenciaDeCampo.Consultar(TipoDeInfluencia.Supresion, Vector3.up)) return "sin supresion debajo";
                if (CB16_LavadoDeRotor.Empuje(new Vector3(3f, 0.5f, 0f)).x <= 0f) return "no empuja hacia afuera";
                heli.position = new Vector3(0f, 30f, 0f);
                banco.Correr(1f);
                if (efecto.Instancias != 0 || InfluenciaDeCampo.Consultar(TipoDeInfluencia.Supresion, Vector3.up)) return "a 30 m sigue soplando";
                return banco.Apagado("CB-16");
            }
            finally { CB16_LavadoDeRotor.Olvidar(heli); }
        }
    }
}
