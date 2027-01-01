using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SP.Actors;
using SP.Ai;
using SP.Combat;
using SP.Core;
using static SP.Vehicles.Vehicle;

namespace SP.Vehicles
{
    // Las dos etapas de la destruccion: agonia y explosion final.
    internal sealed class VehicleDestruccion : VehicleContexto
    {
        readonly VehiclePintura pintura;
        readonly VehicleAsientos asientos;

        internal VehicleDestruccion(Vehicle m, VehicleEstado e, VehiclePintura pintura, VehicleAsientos asientos) : base(m, e) { this.pintura = pintura; this.asientos = asientos; }

        void CacheColorIfNeeded() => pintura.CacheColorIfNeeded();
        bool Dismount(Soldier soldier) => asientos.Dismount(soldier);

        internal void OnDestroyed()
        {
            IsDestroyed = true;
            IsInAgony = true;

            foreach (var occupant in new List<Soldier>(Occupants)) Dismount(occupant);

            var motor = GetComponent<VehicleMotor>();
            if (motor != null) motor.enabled = false;
            var vb = GetComponent<VehicleBrain>();
            if (vb != null) vb.enabled = false;
            foreach (var turret in GetComponentsInChildren<TurretWeapon>()) turret.enabled = false;
            foreach (var ai in GetComponentsInChildren<TurretAI>()) ai.enabled = false;

            // Etapa 1: se apaga, pero todavia con su color reconocible --
            // solo un poco apagado. El negro de carcasa quemada es de la
            // etapa 2, si no la explosion final no tendria nada que
            // cambiar visualmente.
            CacheColorIfNeeded();
            if (chassisRenderers != null)
                for (int i = 0; i < chassisRenderers.Length; i++) if (chassisRenderers[i] != null && chassisRenderers[i].sharedMaterial != null) SP.Presentation.SafeMaterial.PonerColor(chassisRenderers[i].sharedMaterial, Color.Lerp(baseColors[i], Color.black, 0.35f));

            EventBus.Instance.Publish(new VehicleDestroyedEvent(m));

            if (Application.isPlaying) m.Invoke(nameof(FinalExplosion), AgonySeconds);
            else FinalExplosion(); // en Edit mode (suite headless) no hay Invoke util
        }

        internal void FinalExplosion()
        {
            if (FinalExplosionDone) return;
            FinalExplosionDone = true;
            IsInAgony = false;

            if (chassisRenderers != null)
                for (int i = 0; i < chassisRenderers.Length; i++) if (chassisRenderers[i] != null && chassisRenderers[i].sharedMaterial != null) SP.Presentation.SafeMaterial.PonerColor(chassisRenderers[i].sharedMaterial, Color.Lerp(baseColors[i], Color.black, 0.85f));

            // Bug #072: bola de fuego 1,5 veces mas grande (4 a 6 m) y, en el tanque, tres explosiones escalonadas con chapas volando. La
            // camioneta ya hace las suyas (OperacionAuto.Estallidos) y su crater, asi que aca no lo repite.
            SP.Presentation.ImpactFx.SpawnExplosion(transform.position + Vector3.up, 6f, !EsAutonomo);
            if (Application.isPlaying && !EsAutonomo)
            {
                SP.Presentation.DestruccionDeVehiculo.Chapas(transform.position + Vector3.up * 1.2f, UnityEngine.Random.Range(8, 11), 11f);
                StartCoroutine(ExplosionesEscalonadas(transform.position + Vector3.up));
            }
            // Bug #072: la explosion final era muda. Estruendo con graves + chapa que se retuerce y cae. La camioneta ya suena por
            // OperacionAuto.Estallidos (al morir), asi que no se duplica.
            if (Application.isPlaying && GetComponent<SP.Operacion.OperacionAuto>() == null)
            {
                var pe = transform.position + Vector3.up;
                SP.Mensajeria.Suena.En(SP.Presentation.SfxKind.Explosion, pe, 1f, 1f);
                SP.Mensajeria.Suena.En(SP.Presentation.SfxKind.DestruccionVehiculo, pe, 0.9f, 0.95f);
            }
            DetachTurret();
        }

        System.Collections.IEnumerator ExplosionesEscalonadas(Vector3 centro)
        {
            float[] esperas = { 0.18f, 0.16f };
            float[] radios = { 4.5f, 5.2f };
            for (int i = 0; i < esperas.Length; i++)
            {
                yield return new WaitForSeconds(esperas[i]);
                var p = centro + new Vector3(UnityEngine.Random.Range(-1.4f, 1.4f), UnityEngine.Random.Range(0.1f, 0.9f), UnityEngine.Random.Range(-1.8f, 1.8f));
                SP.Presentation.ImpactFx.SpawnExplosion(p, radios[i], false);
                SP.Mensajeria.Suena.En(SP.Presentation.SfxKind.Explosion, p, 0.8f, 0.9f);
            }
        }

        // La destruccion del tanque no tenia una señal legible a
        // distancia: en vista RTS costaba saber si murio. Un cañon
        // volando por el aire se ve desde cualquier zoom.
        void DetachTurret()
        {
            // BUG REAL que esto corrige: GetComponentInChildren<TurretWeapon>()
            // devolvia CUALQUIERA de los dos TurretWeapon del tanque desde
            // que existe MetralletaPivot -- segun el orden de la jerarquia,
            // la explosion final podia terminar lanzando por el aire la
            // metralleta chica en vez del cañon grande, justo lo opuesto
            // de "se ve desde cualquier zoom" que pide el comentario de
            // arriba. Se busca la torreta del cañon por nombre, sin
            // adivinar.
            var turretPivotT = transform.Find("TurretMount/TurretPivot");
            var turret = turretPivotT != null ? turretPivotT.GetComponent<TurretWeapon>() : GetComponentInChildren<TurretWeapon>(true);
            if (turret == null) return;
            var t = turret.transform;
            if (t.parent == null) return;

            t.SetParent(null, true);
            var flier = t.gameObject.AddComponent<DetachedTurretFlight>();
            flier.Conservar = TryGetComponent<SP.Tropa.FotoDeSoldado>(out _);
            flier.Launch();
        }
    }
}
