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
    // Base de las partes de Vehicle. El estado sigue en campos de la fachada (la foto de ReservaDeVehiculos lo restaura
    // por reflexion desde el MonoBehaviour); aca se lo expone con los mismos nombres de siempre.
    internal abstract class VehicleContexto
    {
        private protected readonly Vehicle m;

        private protected VehicleContexto(Vehicle m) { this.m = m; }

        private protected bool IsDestroyed { get => m.IsDestroyed; set => m.IsDestroyed = value; }
        private protected bool IsInAgony { get => m.IsInAgony; set => m.IsInAgony = value; }
        private protected bool FinalExplosionDone { get => m.FinalExplosionDone; set => m.FinalExplosionDone = value; }
        private protected bool SinMetralleta { set => m.SinMetralleta = value; }
        private protected TeamId Bando { get => m.Bando; set => m.Bando = value; }
        private protected ref TurretWeapon torretaCanon => ref m.torretaCanon;
        private protected ref TurretWeapon torretaMetralleta => ref m.torretaMetralleta;
        private protected ref Transform metralletaStandPoint => ref m.metralletaStandPoint;
        private protected ref bool torretasResueltas => ref m.torretasResueltas;
        private protected ref GameObject diamondMarker => ref m.diamondMarker;
        private protected ref Material diamondMaterial => ref m.diamondMaterial;
        private protected Dictionary<VehicleSeatRole, Soldier> seats => m.seats;
        private protected Dictionary<Soldier, Coroutine> mountAnimations => m.mountAnimations;
        private protected Dictionary<Soldier, Vector3> mountTrueScale => m.mountTrueScale;
        private protected Dictionary<Soldier, Vector3> escalaAlSubir => m.escalaAlSubir;
        private protected ref Renderer[] chassisRenderers => ref m.chassisRenderers;
        private protected ref Color[] baseColors => ref m.baseColors;
        private protected ref Color baseColor => ref m.baseColor;
        private protected ref bool colorCached => ref m.colorCached;
        private protected ref List<Soldier> ocupantes => ref m.ocupantes;
        private protected Dictionary<Soldier, Transform> padreAnterior => m.padreAnterior;
        private protected ref Transform carritoDeParado => ref m.carritoDeParado;
        private protected ref Collider colliderPrincipal => ref m.colliderPrincipal;

        private protected Transform transform => m.transform;
        private protected GameObject gameObject => m.gameObject;
        private protected Health Health => m.Health;
        private protected float PisoDeVida01 { set => m.PisoDeVida01 = value; }
        private protected int PisoDeVida => m.PisoDeVida;
        private protected System.Func<int, int> AjusteDeDano { get => m.AjusteDeDano; set => m.AjusteDeDano = value; }
        private protected float margenAbordaje => m.MargenAbordaje;
        private protected bool EsAutonomo => m.EsAutonomo;
        private protected bool EsTanque => m.EsTanque;
        private protected IReadOnlyList<Soldier> Occupants => m.Occupants;
        private protected bool IsMountAnimating(Soldier s) => m.IsMountAnimating(s);
        private protected bool IsSeatFree(VehicleSeatRole r) => m.IsSeatFree(r);
        private protected VehicleSeatRole? FirstFreeSeat() => m.FirstFreeSeat();
        private protected VehicleSeatRole? RoleOf(Soldier s) => m.RoleOf(s);
        private protected bool PuedeAbordar(Soldier s) => m.PuedeAbordar(s);

        private protected T GetComponent<T>() => m.GetComponent<T>();
        private protected bool TryGetComponent<T>(out T c) => m.TryGetComponent(out c);
        private protected T GetComponentInChildren<T>(bool inactivos) => m.GetComponentInChildren<T>(inactivos);
        private protected T[] GetComponentsInChildren<T>() => m.GetComponentsInChildren<T>();
        private protected T[] GetComponentsInChildren<T>(bool inactivos) => m.GetComponentsInChildren<T>(inactivos);
        private protected void GetComponentsInChildren<T>(List<T> lista) => m.GetComponentsInChildren(lista);
        private protected Coroutine StartCoroutine(IEnumerator c) => m.StartCoroutine(c);
        private protected void StopCoroutine(Coroutine c) => m.StopCoroutine(c);
        private protected static void Destroy(UnityEngine.Object o) => UnityEngine.Object.Destroy(o);
        private protected static void DestroyImmediate(UnityEngine.Object o) => UnityEngine.Object.DestroyImmediate(o);
    }
}
