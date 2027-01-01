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
    // Colores del chasis por equipo, ocupacion y dano, y el rombo que marca al vehiculo.
    internal sealed class VehiclePintura : VehicleContexto
    {
        internal VehiclePintura(Vehicle m, VehicleEstado e) : base(m, e) { }

        // Antes de retirar de la escena unos restos: los materiales clonados no se liberan solos.
        internal void LiberarMateriales()
        {
            if (chassisRenderers != null && colorCached)
                foreach (var r in chassisRenderers) if (r != null && r.sharedMaterial != null) Soltar(r.sharedMaterial);
            if (diamondMaterial != null) Soltar(diamondMaterial);
        }

        static void Soltar(Material m) { if (Application.isPlaying) Destroy(m); else DestroyImmediate(m); }

        static readonly List<Renderer> todosLosDibujos = new List<Renderer>(256), lista = new List<Renderer>(256);
        static readonly Dictionary<Material, Material> copias = new Dictionary<Material, Material>();

        internal void CacheColorIfNeeded()
        {
            if (colorCached) return;
            colorCached = true;
            GetComponentsInChildren(todosLosDibujos);
            lista.Clear();
            foreach (var r in todosLosDibujos)
            {
                if (r == null || r.sharedMaterial == null) continue;
                if (EsDelRombo(r.transform)) continue;
                if (r.name.StartsWith(DesgasteVisual.Prefijo, StringComparison.Ordinal)) continue;   // las manchas y el fuego no se tiñen con el equipo
                lista.Add(r);
            }
            chassisRenderers = lista.ToArray();
            baseColors = new Color[chassisRenderers.Length];
            // Una copia por material de origen y por vehiculo (antes, una por pieza): el tinte sigue siendo de cada vehiculo.
            copias.Clear();
            for (int i = 0; i < chassisRenderers.Length; i++)
            {
                var r = chassisRenderers[i];
                var origen = r.sharedMaterial;
                if (!copias.TryGetValue(origen, out var copia)) copias[origen] = copia = new Material(origen);
                r.sharedMaterial = copia;
                baseColors[i] = SP.Presentation.SafeMaterial.LeerColor(copia, Color.white);
            }
            copias.Clear(); todosLosDibujos.Clear(); lista.Clear();
            if (chassisRenderers.Length > 0 && chassisRenderers[0].sharedMaterial != null) baseColor = SP.Presentation.SafeMaterial.LeerColor(chassisRenderers[0].sharedMaterial, Color.white);
        }

        internal void RefreshOccupancyColor()
        {
            CacheColorIfNeeded();
            if (chassisRenderers != null && chassisRenderers.Length > 0)
            {
                for (int i = 0; i < chassisRenderers.Length; i++)
                {
                    if (chassisRenderers[i] == null || chassisRenderers[i].sharedMaterial == null) continue;   // el vehiculo ligero destruye el montaje del canon despues de cachear
                    SP.Presentation.SafeMaterial.PonerColor(chassisRenderers[i].sharedMaterial, seats.Count > 0 ? Color.Lerp(baseColors[i], Color.black, 0.28f) : baseColors[i]);
                }
            }

            PintarElRombo();
            var minimapIcon = SP.Presentation.MinimapIcon.BuscarPorTarget(transform);
            if (minimapIcon != null) minimapIcon.RepintarPorEquipo(true);
        }

        // Tiñe el casco con el color del equipo (los tanques enemigos rojos).
        internal void AsignarBando(SP.Combat.TeamId bando, Color tinte)
        {
            Bando = bando;
            CacheColorIfNeeded();
            baseColor = tinte;
            if (chassisRenderers != null)
                for (int i = 0; i < chassisRenderers.Length; i++)
                {
                    var r = chassisRenderers[i];
                    if (r == null || r.sharedMaterial == null) continue;
                    // El trimsheet ya trae su propio color: se le mezcla el del equipo a la mitad, no se lo reemplaza por un tinte plano.
                    baseColors[i] = TieneTextura(r) ? Color.Lerp(Color.white, tinte, 0.55f) : tinte;
                    SP.Presentation.SafeMaterial.PonerColor(r.sharedMaterial, baseColors[i]);
                }
            PintarElRombo();   // #417
        }

        // Bug #417 ("se rompio la geometria del coche enemigo"): las camionetas y tanques enemigos de la Huida no llevan tripulacion (seats vacio), asi que su rombo
        // quedaba en el gris de "vehiculo vacio": un cubo blanco enorme flotando sobre el coche (el rombo mantiene su tamaño en pantalla). Un vehiculo del bando
        // enemigo se marca de rojo aunque nadie lo ocupe.
        internal void PintarElRombo()
        {
            if (diamondMaterial != null)
            {
                Color diamondTarget = Bando == SP.Combat.TeamId.Enemy ? SP.Presentation.DiamondGizmo.ColorEnemigo : SP.Presentation.DiamondGizmo.ColorVacio;
                if (seats.Count > 0)
                {
                    bool hasAllied = false;
                    bool hasEnemy = false;
                    foreach (var s in seats.Values)
                    {
                        if (s == null) continue;   // ocupante destruido: no cuenta (y no debe romper el rombo)
                        if (s.Team == SP.Combat.TeamId.Player) hasAllied = true;
                        if (s.Team == SP.Combat.TeamId.Enemy) hasEnemy = true;
                    }
                    if (hasAllied && hasEnemy) diamondTarget = SP.Presentation.DiamondGizmo.ColorMixto;
                    else if (hasAllied) diamondTarget = SP.Presentation.DiamondGizmo.ColorAliado;
                    else if (hasEnemy) diamondTarget = SP.Presentation.DiamondGizmo.ColorEnemigo;
                }
                // Rendido y en reparacion: se pide cuidarlo, no puede verse como enemigo.
                var rep = SP.Operacion.ReparacionDeTanque.Activa;
                if (rep != null && rep.Tanque == m) diamondTarget = new Color(1f, 0.72f, 0.15f, 1f);
                diamondMaterial.color = diamondTarget;
                if (diamondMaterial.HasProperty("_BaseColor")) diamondMaterial.SetColor("_BaseColor", diamondTarget);
            }
        }

        static bool EsDelRombo(Transform t)
        {
            for (; t != null; t = t.parent) if (t.name == "RomboTanque") return true;
            return false;
        }

        static bool TieneTextura(Renderer r)
        {
            var m = r.sharedMaterial;
            return m != null && m.HasProperty("_BaseMap") && m.GetTexture("_BaseMap") != null;
        }

        internal void CrearRombo()
        {
            if (diamondMarker == null)
            {
                diamondMaterial = SP.Presentation.DiamondGizmo.NuevoMaterial(SP.Presentation.DiamondGizmo.ColorVacio);
                // Pedido explicito: "los rombos de los tanques son enormes,
                // deberian ser del tamaño igual al resto" -- 1.8 (mas del
                // triple del TamanoBorde de UnitLocatorCylinder, 0.62, que
                // usan los soldados) se notaba desproporcionado contra el
                // resto de los marcadores del mundo.
                diamondMarker = SP.Presentation.DiamondGizmo.CrearCara("RomboTanque", transform, 0.62f, diamondMaterial);
                diamondMarker.transform.localPosition = new Vector3(0f, 4.5f, 0f);
            }
        }

        internal void SeguirRombo()
        {
            if (diamondMarker != null)
            {
                var cam = SP.Core.CamaraPrincipal.Actual;
                if (cam != null)
                {
                    diamondMarker.transform.rotation = cam.transform.rotation;
                    // Pulido de UI: con la camara RTS casi encima del tanque el rombo se veia gigante y tapaba el HUD;
                    // por debajo de 20 m se achica en proporcion a la distancia (piso 0.4) y de ahi para arriba queda igual.
                    float dist = Vector3.Distance(cam.transform.position, diamondMarker.transform.position);
                    // Bug #377 (2026-11-08: "su rombo enemigo no se ve"): los vehiculos ENEMIGOS lejanos (camionetas a 80-150 m) tenian el rombo de 0,62 m
                    // fijo y desaparecia; ahora crece con la distancia hasta x4 (se ve a lo lejos igual que el de los soldados enemigos).
                    float tope = Bando == SP.Combat.TeamId.Enemy ? 4f : 1f;
                    float k = 0.62f * Mathf.Clamp(dist / 20f, 0.4f, tope);   // 0.62 = tamano base de CrearCara
                    // El casco del tanque esta escalado y no uniforme (~1.4 x 1.7 x 1.4): se compensa para que el rombo mida lo mismo que el de los soldados.
                    var ps = transform.lossyScale;
                    diamondMarker.transform.localScale = new Vector3(k / Mathf.Max(0.01f, ps.x), k / Mathf.Max(0.01f, ps.y), k / Mathf.Max(0.01f, ps.z));
                }
                // Bug #057: "veo el rombo mio, que molesta": yendo a bordo (en primera/tercera persona) el rombo del propio
                // vehiculo flotaba arriba de la mira. Solo se ve desde afuera o en RTS.
                var drv = SP.Player.PlayerInputDriver.Activo;
                var yo = drv != null && drv.Brain != null ? drv.Brain.Current : null;
                bool aBordo = yo != null && RoleOf(yo) != null
                    && !(SP.CameraSystem.CameraRig.Instance != null && SP.CameraSystem.CameraRig.Instance.Mode == SP.CameraSystem.ControlMode.Rts);
                diamondMarker.SetActive(!IsDestroyed && !aBordo);
            }
        }
    }
}
