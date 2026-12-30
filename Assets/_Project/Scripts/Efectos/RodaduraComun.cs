using System;
using System.Collections.Generic;
using SP.Actors;
using SP.Vehicles;
using UnityEngine;

namespace SP.Efectos
{
    // Ayudas compartidas por CB-03/04/05/06/09/10/11/12: seguimiento de vehiculos, emisor compartido y vidas por Tick (R4).

    // Estado de un vehiculo seguido. Velocidad, aceleracion y giro salen de la posicion (sirve con o sin VehicleMotor).
    public sealed class VehiculoSeguido
    {
        public Vehicle Vehiculo;
        public BoxCollider Caja;
        public bool Ruedas;
        public Vector3 Posicion;
        public float Rumbo;
        public float Velocidad;      // m/s hacia adelante (negativa marcha atras)
        public float Aceleracion;    // m/s2 del modulo de la velocidad
        public float Giro;           // grados por segundo sobre Y
        public float Recorrido;      // metros en el ultimo Tick
        public float Acumulado, Reloj, Previo, PrevioSecundario;   // de uso libre de cada efecto
        internal bool Visto;

        public float Rapidez => Mathf.Abs(Velocidad);
        public float MitadAncho => Caja != null ? Caja.size.x * 0.5f * Mathf.Abs(Vehiculo.transform.lossyScale.x) : 1.3f;
        public float MitadLargo => Caja != null ? Caja.size.z * 0.5f * Mathf.Abs(Vehiculo.transform.lossyScale.z) : 2.2f;
        public float MitadAlto => Caja != null ? Caja.size.y * 0.5f * Mathf.Abs(Vehiculo.transform.lossyScale.y) : 0.9f;
        public Vector3 Centro => Caja != null ? Vehiculo.transform.TransformPoint(Caja.center) : Vehiculo.transform.position + Vector3.up * 0.9f;

        // Punto en ejes del casco (x lateral, z adelante) a la altura de la base de la caja.
        public Vector3 PuntoBase(float lateral, float adelante)
        {
            var t = Vehiculo.transform;
            return Centro + t.right * lateral + t.forward * adelante - t.up * MitadAlto;
        }
    }

    public sealed class RastreoDeVehiculos
    {
        const float SaltoMaximo = 15f;   // teletransporte: se reinicia el seguimiento
        readonly List<VehiculoSeguido> lista = new List<VehiculoSeguido>(32);

        public int Cantidad => lista.Count;
        public VehiculoSeguido this[int i] => lista[i];

        public void Limpiar() => lista.Clear();

        // Solo vehiculos de suelo enteros (sin helicopteros).
        public void Actualizar(float dt)
        {
            if (dt <= 0f) return;
            for (int i = 0; i < lista.Count; i++) lista[i].Visto = false;
            var todos = Vehicle.Todos;
            for (int i = 0; i < todos.Count; i++)
            {
                var v = todos[i];
                if (v == null || v.IsDestroyed || !v.gameObject.activeInHierarchy) continue;
                var e = Buscar(v);
                if (e == null)
                {
                    if (v.GetComponent<SP.Operacion.HelicopteroEnemigo>() != null) continue;
                    e = new VehiculoSeguido
                    {
                        Vehiculo = v,
                        Caja = v.GetComponent<BoxCollider>(),
                        Ruedas = v.GetComponent<SP.Operacion.OperacionAuto>() != null,
                        Posicion = v.transform.position,
                        Rumbo = v.transform.eulerAngles.y
                    };
                    lista.Add(e);
                }
                e.Visto = true;
                Medir(e, dt);
            }
            for (int i = lista.Count - 1; i >= 0; i--)
                if (!lista[i].Visto) lista.RemoveAt(i);
        }

        VehiculoSeguido Buscar(Vehicle v)
        {
            for (int i = 0; i < lista.Count; i++)
                if (ReferenceEquals(lista[i].Vehiculo, v)) return lista[i];
            return null;
        }

        static void Medir(VehiculoSeguido e, float dt)
        {
            var t = e.Vehiculo.transform;
            var delta = t.position - e.Posicion;
            delta.y = 0f;
            float rumbo = t.eulerAngles.y;
            if (delta.magnitude > SaltoMaximo) { delta = Vector3.zero; e.Velocidad = 0f; }
            float velocidad = Vector3.Dot(delta, t.forward) / dt;
            e.Aceleracion = (Mathf.Abs(velocidad) - Mathf.Abs(e.Velocidad)) / dt;
            e.Velocidad = velocidad;
            e.Giro = Mathf.DeltaAngle(e.Rumbo, rumbo) / dt;
            e.Recorrido = delta.magnitude;
            e.Posicion = t.position;
            e.Rumbo = rumbo;
        }
    }

    // Un ParticleSystem en mundo que no emite solo: cada particula se pide con posicion, velocidad, color y tamano.
    public sealed class EmisorCompartido
    {
        public readonly ParticleSystem Sistema;

        public EmisorCompartido(Transform padre, RecetaDeParticulas receta)
        {
            receta.Bucle = true;
            receta.PorSegundo = 0f;
            receta.Rafaga = 0;
            receta.Forma = FormaDeEmision.Punto;
            receta.EnMundo = true;
            // Polvo y humo con borde suave: sin textura salian cuadrados duros. Lisos solo terrones, astillas y trazos.
            if (receta.Textura == null && !receta.Estirada && receta.Nombre != "Terrones" && receta.Nombre != "Astillas")
                receta.Textura = EmisorDeVehiculo.Disco;
            Sistema = FabricaDeParticulas.Crear(padre, receta);
            Sistema.Play();
        }

        public int Vivas => Sistema != null ? Sistema.particleCount : 0;

        public bool Emitir(Vector3 posicion, Vector3 velocidad, Color color, float tamano, float vida)
        {
            if (Sistema == null || PresupuestoDeEfectos.Conceder(1) == 0) return false;
            var p = new ParticleSystem.EmitParams
            {
                position = posicion,
                velocity = velocidad,
                startColor = color,
                startSize = tamano,
                startLifetime = vida
            };
            Sistema.Emit(p, 1);
            return true;
        }

        public void Limpiar()
        {
            if (Sistema != null) Sistema.Clear();
        }
    }

    // Instancias vivas de un efecto de particulas, contadas por Tick. Lleno: reemplaza la que antes termina.
    public sealed class RelojDeRafagas
    {
        readonly float[] restos;
        int activas;

        public RelojDeRafagas(int tope) => restos = new float[Mathf.Max(1, tope)];

        public int Activas => activas;

        public void Agregar(float vida)
        {
            if (activas < restos.Length) { restos[activas++] = vida; return; }
            int menor = 0;
            for (int i = 1; i < activas; i++)
                if (restos[i] < restos[menor]) menor = i;
            restos[menor] = vida;
        }

        public void Tick(float dt)
        {
            for (int i = activas - 1; i >= 0; i--)
            {
                restos[i] -= dt;
                if (restos[i] <= 0f) restos[i] = restos[--activas];
            }
        }
    }

    // Azar con semilla (R4) y utilidades chicas.
    public static class AzarDeCampo
    {
        public static float Entre(this System.Random azar, float a, float b) => a + (float)azar.NextDouble() * (b - a);

        public static Vector3 Disco(this System.Random azar, float radio)
        {
            float a = azar.Entre(0f, Mathf.PI * 2f), r = Mathf.Sqrt((float)azar.NextDouble()) * radio;
            return new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r);
        }

        public static Color Matiz(this System.Random azar, Color c, float variacion, float alfa)
        {
            float k = 1f + azar.Entre(-variacion, variacion);
            return new Color(Mathf.Clamp01(c.r * k), Mathf.Clamp01(c.g * k), Mathf.Clamp01(c.b * k), alfa);
        }

        // Cantidad escalada por la intensidad del panel: con intensidad > 0 siempre sale al menos una.
        public static int Cantidad(int pedida, float intensidad) =>
            intensidad <= 0f || pedida <= 0 ? 0 : Mathf.Max(1, Mathf.RoundToInt(pedida * intensidad));
    }
}
