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
    // Base de las partes de Vehicle: la fachada y el estado, con los mismos nombres de siempre.
    internal abstract class VehicleContexto
    {
        private protected readonly Vehicle m;
        private protected readonly VehicleEstado e;

        private protected VehicleContexto(Vehicle m, VehicleEstado e) { this.m = m; this.e = e; }

        private protected ref bool IsDestroyed => ref e.IsDestroyed;
        private protected ref bool IsInAgony => ref e.IsInAgony;
        private protected ref bool FinalExplosionDone => ref e.FinalExplosionDone;
        private protected ref bool SinMetralleta => ref e.SinMetralleta;
        private protected ref TeamId Bando => ref e.Bando;
        private protected ref TurretWeapon torretaCanon => ref e.torretaCanon;
        private protected ref TurretWeapon torretaMetralleta => ref e.torretaMetralleta;
        private protected ref Transform metralletaStandPoint => ref e.metralletaStandPoint;
        private protected ref bool torretasResueltas => ref e.torretasResueltas;
        private protected ref GameObject diamondMarker => ref e.diamondMarker;
        private protected ref Material diamondMaterial => ref e.diamondMaterial;
        private protected Dictionary<VehicleSeatRole, Soldier> seats => e.seats;
        private protected Dictionary<Soldier, Coroutine> mountAnimations => e.mountAnimations;
        private protected Dictionary<Soldier, Vector3> mountTrueScale => e.mountTrueScale;
        private protected Dictionary<Soldier, Vector3> escalaAlSubir => e.escalaAlSubir;
        private protected ref Renderer[] chassisRenderers => ref e.chassisRenderers;
        private protected ref Color[] baseColors => ref e.baseColors;
        private protected ref Color baseColor => ref e.baseColor;
        private protected ref bool colorCached => ref e.colorCached;
        private protected ref List<Soldier> ocupantes => ref e.ocupantes;
        private protected Dictionary<Soldier, Transform> padreAnterior => e.padreAnterior;
        private protected ref Transform carritoDeParado => ref e.carritoDeParado;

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
