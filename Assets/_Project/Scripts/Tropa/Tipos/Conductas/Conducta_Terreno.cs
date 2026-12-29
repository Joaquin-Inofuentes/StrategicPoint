using UnityEngine;
using SP.Actors;
using SP.Ai.Goap;
using SP.Combat;
using SP.Core;
using SP.Vida;

namespace SP.Tropa.Tipos
{
    using H = HechosTropa;

    // Lo comun de la familia terreno: nadie lleva el arma del juego a la vista y cada uno se mueve a su velocidad.
    public abstract class SoldadoDeTerreno : ConductaDeTipo
    {
        // Un paso en la direccion 'u' a 'metrosPorSegundo' (el motor del juego camina a una sola velocidad).
        protected void Empujar(Vector3 u, float metrosPorSegundo, float dt)
        {
            var motor = Yo.Motor;
            motor.Retenido = false;
            motor.SetRunning(false);
            float antes = motor.SpeedMultiplier, base_ = motor.MoveSpeed;
            if (base_ > 0.01f) motor.SpeedMultiplier = antes * metrosPorSegundo / base_;
            motor.Move(u, dt);
            motor.SpeedMultiplier = antes;
        }

        protected bool IrA(Vector3 destino, float umbral, float metrosPorSegundo, float dt)
        {
            var motor = Yo.Motor;
            motor.Retenido = false;
            motor.SetRunning(false);
            float antes = motor.SpeedMultiplier, base_ = motor.MoveSpeed;
            if (base_ > 0.01f) motor.SpeedMultiplier = antes * metrosPorSegundo / base_;
            bool llego = Ir(destino, umbral, dt);
            motor.SpeedMultiplier = antes;
            return llego;
        }

        // El cerebro separa a los companeros a menos de 3,2 m justo despues de decidir: se retiene solo durante ese paso
        // (las obras corren despues de los cerebros y lo sueltan).
        Obra freno;
        protected void Sujetar()
        {
            var motor = Yo.Motor;
            motor.Retenido = true;
            if (freno != null && !freno.Terminada) { freno.Restante = 1f; return; }
            freno = ObrasDeTropa.Crear("freno_terreno", Yo, Yo.transform.position, 0f, 1f);
            freno.AlAvanzar = (o, paso) => motor.Retenido = false;
            freno.AlTerminar = o => { if (motor != null) motor.Retenido = false; };
        }

        protected static Vector3 Plano(Vector3 v) { v.y = 0f; return v; }

        // Centro de los enemigos vivos a menos de 'radio'. Devuelve cuantos son.
        protected int Grupo(float radio, out Vector3 centro)
        {
            var todos = ActorRegistry.All; int n = 0; var suma = Vector3.zero;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (!Vivo_(s) || s.Team == Yo.Team || Distancia(s.transform.position) > radio) continue;
                suma += s.transform.position; n++;
            }
            centro = n > 0 ? suma / n : Yo.transform.position;
            return n;
        }

        static readonly Collider[] cerca = new Collider[64];

        // La pared mas cercana: algo solido (ni soldado ni el piso) cuyo borde queda entre 'bajo' y 'alto' metros sobre los pies.
        protected Collider Pared(float radio, float bajo, float alto)
        {
            var p = Yo.transform.position;
            float pies = p.y - SoldierMotor.PivoteSobrePiso;
            int n = Physics.OverlapSphereNonAlloc(p, radio, cerca, ~0, QueryTriggerInteraction.Ignore);
            Collider mejor = null; float d0 = float.MaxValue;
            for (int i = 0; i < n; i++)
            {
                var c = cerca[i];
                var b = c.bounds;
                float h = b.max.y - pies;
                if (h < bajo || h > alto || b.size.x > 30f || b.size.z > 30f || c.name.StartsWith("Camello")) continue;
                if (c.GetComponentInParent<Soldier>() != null || c.GetComponentInParent<Projectile>() != null) continue;
                float d = b.SqrDistance(p);
                if (d < d0) { d0 = d; mejor = c; }
            }
            return mejor;
        }

        protected static bool EsMuroAjeno(Collider c) => c != null && c.GetComponentInParent<Soldier>() == null && c.GetComponentInParent<Projectile>() == null;
    }

    [ConductaDe(ClaseDeTropa.Machetero)]
    public sealed class Conducta_Machetero : SoldadoDeTerreno
    {
        const int Tajo = 70;
        static readonly AccionGoap[] acciones =
        {
            Acto("abrir senda", 1f).Requiere(H.ConCarga).Produce(H.ConCarga, false),
            Acto("avanzar", 2f).Requiere(H.ConCarga, false).Requiere(H.EnRango, false).Produce(H.EnRango),
            Acto("tajo", 1f).Requiere(H.ConCarga, false).Requiere(H.EnRango).Produce(H.Hecho),
        };
        float golpe;

        // La mata que queda justo delante, en el camino hacia 'destino'.
        static Obra Mata(Vector3 punto, float radio, Obra salvo)
        {
            Obra mejor = null; float d0 = radio * radio;
            var todas = ObrasDeTropa.Todas;
            for (int i = 0; i < todas.Count; i++)
            {
                var o = todas[i];
                if (o.Tipo != "maleza" || o == salvo) continue;
                float d = Plano(o.Pos - punto).sqrMagnitude;
                if (d <= d0) { d0 = d; mejor = o; }
            }
            return mejor;
        }

        protected override bool Decidir(float dt)
        {
            var presa = Enemigo(40f, 0f, false);
            if (presa == null) { golpe = 0f; return false; }
            var u = Plano(presa.transform.position - Yo.transform.position).normalized;
            var mata = Mata(Yo.transform.position + u * 0.9f, 1f, null);
            ulong h = 0;
            if (mata != null) h |= H.ConCarga;
            if (Distancia(presa.transform.position) <= 1.9f) h |= H.EnRango;
            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0:
                    Estado = "abriendo_senda"; Frenar(); Sujetar(); Mirar(mata.Pos, dt); Golpear();
                    golpe += dt;
                    if (golpe >= Ficha.Aviso)
                    {
                        golpe = 0f;
                        // El tajo en cruz se lleva la mata de delante y la de al lado: por ahi ya pasa otro.
                        var lado = Mata(mata.Pos, 1.3f, mata);
                        ObrasDeTropa.Retirar(mata);
                        if (lado != null) ObrasDeTropa.Retirar(lado);
                        ObrasDeTropa.Crear("senda", Yo, mata.Pos, 1.2f, 30f);
                    }
                    return true;
                case 1: Estado = "acechando"; golpe = 0f; IrA(presa.transform.position, 1.7f, 4.5f, dt); return true;
                case 2:
                    Estado = "tajando"; Frenar(); Mirar(presa.transform.position, dt); Golpear();
                    golpe += dt;
                    if (golpe >= Ficha.Aviso)
                    {
                        golpe = -0.6f;
                        presa.Health.TakeDamage(Tajo, Yo.Id);
                    }
                    return true;
            }
            return false;
        }
    }
}
