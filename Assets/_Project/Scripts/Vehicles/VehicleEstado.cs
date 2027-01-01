using System.Collections.Generic;
using UnityEngine;
using SP.Actors;
using SP.Combat;

namespace SP.Vehicles
{
    // Estado que comparten la fachada Vehicle y sus partes (nada serializado).
    internal sealed class VehicleEstado
    {
        internal bool IsDestroyed;
        internal bool IsInAgony;
        internal bool FinalExplosionDone;
        internal bool SinMetralleta;
        internal TeamId Bando = TeamId.Player;

        // Las dos torretas se resuelven UNA vez (antes UpdateInVehicle hacia dos Transform.Find por frame).
        // Cada una se busca por su pivote, sin adivinar (hay dos TurretWeapon: canon y metralleta).
        internal TurretWeapon torretaCanon, torretaMetralleta;
        internal Transform metralletaStandPoint;
        internal bool torretasResueltas;
        internal GameObject diamondMarker;
        internal Material diamondMaterial;
        internal readonly Dictionary<VehicleSeatRole, Soldier> seats = new Dictionary<VehicleSeatRole, Soldier>();
        internal readonly Dictionary<Soldier, Coroutine> mountAnimations = new Dictionary<Soldier, Coroutine>();
        internal readonly Dictionary<Soldier, Vector3> mountTrueScale = new Dictionary<Soldier, Vector3>();
        // Escala del soldado al subir, para devolversela al bajar. mountTrueScale no sirve para eso: la animacion de
        // subida la borra al terminar, y en Edit mode ni se llena.
        internal readonly Dictionary<Soldier, Vector3> escalaAlSubir = new Dictionary<Soldier, Vector3>();
        // Feedback de color: el chasis se pone un poco más oscuro/saturado
        // cuando tiene gente adentro, y vuelve a su color de base al vaciarse.
        internal Renderer[] chassisRenderers;
        // BUG REAL ("el material del tanque esta roto"): baseColor salia del PRIMER renderer (el cubo gris 0,5 del blockout) y se
        // aplicaba a TODOS: los meshes del trimsheet (color blanco = la textura tal cual) quedaban multiplicados por gris 0,5 y por
        // el oscurecimiento de ocupado/danado: el tanque se veia casi negro. Las UV y la textura estaban bien. Ahora cada renderer
        // oscurece desde SU color, y el rombo del tanque (un Unlit propio) ya no se tine.
        internal Color[] baseColors;
        internal Color baseColor;
        internal bool colorCached;
        internal List<Soldier> ocupantes;
        internal readonly Dictionary<Soldier, Transform> padreAnterior = new Dictionary<Soldier, Transform>();
        internal Transform carritoDeParado;
    }
}
