using System.Globalization;
using UnityEngine;
using SP.Vehicles;
using SP.Mil.Piezas.Modelo;
using SP.Mil.Piezas.Vista;

namespace SP.Mil.Piezas.Controlador
{
    // Configura Vehicle + VehicleMotor (+ TurretWeapon) del juego con los datos de la ficha: se aborda y se maneja como los existentes.
    [RequireComponent(typeof(VistaPiezaMil))]
    public sealed class VehiculoMil : MonoBehaviour
    {
        public DatosDeVehiculo Datos { get; private set; }
        public VistaPiezaMil Vista { get; private set; }
        public Vehicle Vehiculo { get; private set; }
        public VehicleMotor Motor { get; private set; }
        public float Altitud { get; private set; }

        void Awake() => Asegurar();

        public bool Asegurar()
        {
            if (Datos != null) return true;
            Vista = GetComponent<VistaPiezaMil>();
            if (Vista == null || !Vista.Asegurar()) return false;
            var d = DatosDeVehiculo.Desde(Vista.Ficha);
            Vehiculo = GetComponent<Vehicle>(); if (Vehiculo == null) Vehiculo = gameObject.AddComponent<Vehicle>();
            Motor = GetComponent<VehicleMotor>(); if (Motor == null) Motor = gameObject.AddComponent<VehicleMotor>();
            // campos serializados sin metodo publico: se escriben por JSON, sin tocar los archivos del juego
            JsonUtility.FromJsonOverwrite("{\"maxHealth\":" + d.Vida + "}", Vehiculo);
            Vehiculo.Health.Initialize(-1, d.Vida);
            JsonUtility.FromJsonOverwrite("{\"turnDegPerSec\":" + F(d.Giro) + "}", Motor);
            Motor.Configurar(d.VelMax, d.Aceleracion);
            Torreta("TurretPivot", d.Armas == "canon" || d.Armas == "ambas", 0.9f, 45, 3f);
            Torreta("MetralletaPivot", d.Armas == "metralleta" || d.Armas == "ambas", 0.15f, 8, 0f);
            if (!Vehicle.Todos.Contains(Vehiculo)) Vehicle.Todos.Add(Vehiculo);
            Datos = d;
            return true;
        }

        void Torreta(string nodo, bool usar, float cadencia, int dano, float radio)
        {
            var t = Vista.Nodo(nodo);
            if (!usar || t == null || t.GetComponent<TurretWeapon>() != null) return;
            var w = t.gameObject.AddComponent<TurretWeapon>();
            var f = Vista.Ficha;
            JsonUtility.FromJsonOverwrite("{\"fireCooldown\":" + F(f.Num("cadencia", cadencia)) + ",\"damage\":" + f.Entero("dano", dano) + ",\"explosionRadius\":" + F(f.Num("radio", radio)) + "}", w);
            w.Muzzle = Vista.Boca;
            w.Bootstrap();
        }

        static string F(float x) => x.ToString("0.###", CultureInfo.InvariantCulture);

        void Update()
        {
            if (!Application.isPlaying || Datos == null) return;
            Vista.Tick(Time.deltaTime, Motor.CurrentSpeed);
        }

        void LateUpdate()
        {
            if (!Application.isPlaying || Datos == null || Datos.Traccion != "aire") return;
            // los aereos se elevan mientras estan ocupados (el motor mueve el plano XZ)
            float meta = Vehiculo.OccupantCount > 0 && !Vehiculo.IsDestroyed ? Datos.Altura : 0f;
            float antes = Altitud;
            Altitud = Mathf.MoveTowards(Altitud, meta, 3f * Time.deltaTime);
            transform.position += Vector3.up * (Altitud - antes);
        }

        void OnDestroy() { if (Vehiculo != null) Vehicle.Todos.Remove(Vehiculo); }
    }
}
