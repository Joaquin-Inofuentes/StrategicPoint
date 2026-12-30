using System;
using System.Collections.Generic;
using UnityEngine;
using SP.Actors;
using SP.Ai;
using SP.Combat;
using SP.Core;
using SP.Efectos;
using SP.Vehicles;

namespace SP.EditorTools
{
    // Comprobaciones del paquete P2.10 (influencia de los efectos en la jugabilidad). No necesitan modo Play.
    public static partial class ChecksCoherencia
    {
        static string ConInfluencia(Func<List<GameObject>, string> prueba)
        {
            var creados = new List<GameObject>();
            bool antes = InfluenciaDeCampo.Activa;
            InfluenciaDeCampo.Limpiar();
            InfluenciaDeCampo.Activa = true;
            try { return prueba(creados); }
            finally
            {
                InfluenciaDeCampo.Limpiar();
                InfluenciaDeCampo.Activa = antes;
                foreach (var go in creados)
                {
                    ActorRegistry.Unregister(go.GetComponent<Soldier>());
                    UnityEngine.Object.DestroyImmediate(go);
                }
                SpatialGrid.Rebuild();
            }
        }

        static Soldier SoldadoDeInfluencia(List<GameObject> creados, TeamId bando, Vector3 posicion, bool conCerebro)
        {
            var go = new GameObject("Soldado_Influencia_" + bando);
            creados.Add(go);
            go.transform.position = posicion;
            go.AddComponent<BoxCollider>();
            go.AddComponent<Health>();
            go.AddComponent<SoldierMotor>();
            if (conCerebro) go.AddComponent<AiBrain>();
            var s = go.AddComponent<Soldier>();
            s.Configure(go.name, bando, default, 100);
            // En modo Editor no corre Awake: sin esto el soldado no entra al registro (ni a la grilla ni al fuego) salvo que
            // justo toque el barrido periodico, que es cada 1,5 s.
            s.Bootstrap();
            ActorRegistry.Register(s);
            return s;
        }

        static Soldier SensadoConInfluencia(List<GameObject> creados, Action zonas)
        {
            var enemigo = SoldadoDeInfluencia(creados, TeamId.Enemy, new Vector3(0f, 0.8f, 0f), true);
            SoldadoDeInfluencia(creados, TeamId.Player, new Vector3(0f, 0.8f, 16f), false);
            enemigo.Brain.ConfigurarAlcances(40f, 10f);
            zonas?.Invoke();
            SpatialGrid.Rebuild();
            enemigo.Brain.Tick(0.02f);
            return enemigo.Brain.CurrentTarget;
        }

        // COH-INF-01: un enemigo no adquiere objetivo a traves de una zona de humo de 6 m.
        [Coherencia("COH-INF-01")]
        public static string Inf01_HumoTapaLaVision()
        {
            var control = ConInfluencia(c => SensadoConInfluencia(c, null) != null ? null : "sin humo el enemigo no ve al blanco (prueba mal armada)");
            if (control != null) return control;
            return ConInfluencia(c =>
                SensadoConInfluencia(c, () => InfluenciaDeCampo.Agregar(TipoDeInfluencia.Humo, new Vector3(0f, 0f, 8f), 3f, 0f)) == null
                    ? null : "adquirio objetivo a traves del humo");
        }

        // COH-INF-02: el fuego quita 8/s a cualquiera dentro y la IA lo rodea.
        [Coherencia("COH-INF-02")]
        public static string Inf02_Fuego()
        {
            var dano = ConInfluencia(c =>
            {
                var aliado = SoldadoDeInfluencia(c, TeamId.Player, new Vector3(0f, 0.8f, 0f), false);
                var enemigo = SoldadoDeInfluencia(c, TeamId.Enemy, new Vector3(1f, 0.8f, 0f), false);
                var lejos = SoldadoDeInfluencia(c, TeamId.Enemy, new Vector3(20f, 0.8f, 0f), false);
                InfluenciaDeCampo.Agregar(TipoDeInfluencia.Fuego, Vector3.zero, 3f, 0f);
                for (int i = 0; i < 8; i++) InfluenciaDeCampo.Tick(0.25f);
                return aliado.Health.Current == 84 && enemigo.Health.Current == 84 && lejos.Health.Current == 100
                    ? null : $"vida tras 2 s: {aliado.Health.Current}/{enemigo.Health.Current}/{lejos.Health.Current}, se esperaba 84/84/100";
            });
            if (dano != null) return dano;
            return ConInfluencia(c =>
            {
                var s = SoldadoDeInfluencia(c, TeamId.Enemy, new Vector3(-8f, 0.8f, 0f), true);
                InfluenciaDeCampo.Agregar(TipoDeInfluencia.Fuego, Vector3.zero, 3f, 0f);
                var meta = new Vector3(8f, 0.8f, 0f);
                float menor = float.MaxValue;
                bool llego = false;
                for (int i = 0; i < 1000 && !llego; i++)
                {
                    llego = s.Motor.MoveTowards(meta, 0.5f, 0.02f);
                    var p = s.transform.position;
                    menor = Mathf.Min(menor, new Vector2(p.x, p.z).magnitude);
                }
                return llego && menor >= 3f ? null : $"llego={llego}, distancia minima al centro {menor:0.00} m (radio 3)";
            });
        }

        // COH-INF-03: el barro quita 25% de velocidad a pie y 15% al vehiculo.
        [Coherencia("COH-INF-03")]
        public static string Inf03_Barro()
        {
            return ConInfluencia(c =>
            {
                var s = SoldadoDeInfluencia(c, TeamId.Player, new Vector3(0f, 0.8f, 0f), false);
                var auto = new GameObject("Vehiculo_Influencia");
                c.Add(auto);
                auto.transform.position = new Vector3(30f, 0.5f, 0f);
                auto.AddComponent<BoxCollider>();
                var motor = auto.AddComponent<VehicleMotor>();

                float velocidad = s.Motor.MoveSpeed;
                motor.Drive(1f, 0f, 0.5f);
                float antes = auto.transform.position.z;
                motor.Drive(1f, 0f, 0.1f);
                float libre = (auto.transform.position.z - antes) / motor.CurrentSpeed;

                InfluenciaDeCampo.Agregar(TipoDeInfluencia.Barro, Vector3.zero, 3f, 0f);
                InfluenciaDeCampo.Agregar(TipoDeInfluencia.Barro, new Vector3(30f, 0f, 0f), 50f, 0f);
                float aPie = s.Motor.MoveSpeed / velocidad;
                antes = auto.transform.position.z;
                motor.Drive(1f, 0f, 0.1f);
                float enBarro = (auto.transform.position.z - antes) / motor.CurrentSpeed;

                return Mathf.Abs(aPie - 0.75f) < 0.001f && Mathf.Abs(enBarro / libre - 0.85f) < 0.02f
                    ? null : $"a pie x{aPie:0.000} (0,75), vehiculo x{enBarro / libre:0.000} (0,85)";
            });
        }

        // COH-INF-04: apagada, las zonas no cambian ninguna consulta ni hacen dano. La parte "la suite existente da lo mismo que
        // la linea base" la corre el integrador con HeadlessTestRunner.RunAll -sininfluencia.
        [Coherencia("COH-INF-04")]
        public static string Inf04_Apagada()
        {
            return ConInfluencia(c =>
            {
                var s = SoldadoDeInfluencia(c, TeamId.Player, new Vector3(0f, 0.8f, 0f), false);
                float velocidad = s.Motor.MoveSpeed;
                foreach (TipoDeInfluencia tipo in Enum.GetValues(typeof(TipoDeInfluencia)))
                    InfluenciaDeCampo.Agregar(tipo, Vector3.zero, 10f, 0f);
                InfluenciaDeCampo.FactorDeVision = 0.5f;
                InfluenciaDeCampo.FactorDeOido = 0.5f;
                InfluenciaDeCampo.Activa = false;
                InfluenciaDeCampo.Tick(2f);
                var p = s.transform.position;
                var rumbo = Vector3.forward;
                bool neutra = s.Health.Current == 100 && s.Motor.MoveSpeed == velocidad
                    && !InfluenciaDeCampo.TapaLaVision(new Vector3(-8f, 0f, 0f), new Vector3(8f, 0f, 0f))
                    && !InfluenciaDeCampo.Hay(TipoDeInfluencia.Luz) && !InfluenciaDeCampo.HaciaAfuera(p, out _)
                    && InfluenciaDeCampo.Rodear(p, rumbo) == rumbo && !InfluenciaDeCampo.RuidoNuevo(p, 0, out _, out _)
                    && InfluenciaDeCampo.FactorDeVelocidadDeVehiculo(p) == 1f && InfluenciaDeCampo.FactorDeCombate(p) == 1f
                    && InfluenciaDeCampo.FactorDeVision == 1f && InfluenciaDeCampo.FactorDeOido == 1f
                    && InfluenciaDeCampo.FactorDeDanoRecibido(p, true) == 1f && InfluenciaDeCampo.FactorDeOcultacion(p, true, 100f) == 1f
                    && !InfluenciaDeCampo.CraterCercano(p, 100f, out _) && !InfluenciaDeCampo.EnVegetacionAlta(p);
                return neutra ? null : "con Activa = false alguna consulta sigue teniendo efecto";
            });
        }
    }
}
