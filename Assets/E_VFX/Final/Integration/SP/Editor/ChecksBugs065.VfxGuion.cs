// VFXFinal · WP-18 · contrato v2-SP
using System;
using System.Collections;
using System.Collections.Generic;
using DaVinci.VFXFinal.Integration.SP.Checks;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Operacion;
using SP.Player;
using SP.Presentation;
using SP.Tutorial;
using SP.Vehicles;
using UnityEngine;
using UnityEngine.InputSystem;
using Object = UnityEngine.Object;

namespace SP.EditorTools
{
    // VFXFinal (WP-18): acciones provocadas para los checks de misión Bug850a..Bug881b (anexo F SP, 4.2). Cambian el estado del
    // juego a propósito (disparan, matan, rompen, tiran granadas): por eso viven sólo acá, en Integration/SP/Editor (no entra al
    // build; la regla I-4 exceptúa esta carpeta). Todo método nuevo de esta clase parcial empieza con "Vfx" para no chocar con los
    // de StrategicPoint y no matchea el patrón de registro ^Bug(\d{3})([a-z]?)$.
    public static partial class ChecksBugs065
    {
        // Sesión del check VFX en curso (uno por vez; la recarga de dominio entre checks la reinicia).
        static VfxSesionDeCheck vfxSesion;

        // Contadores de lo provocado en el check en curso (los informa la evidencia).
        static int vfxDisparos, vfxBajas, vfxGranadas, vfxGolpesADestruibles, vfxGranadaConG;

        // Criterios de nivel N0..N7 de WP-25 (PED-W25-06), sólo con los efectos encendidos: en los "b" la capa no se arma
        // (modo None) y N0 fallaría a propósito. Se llama con al menos 3 s en el tramo. Los ids N* no chocan con los nuestros.
        static void VfxNivel(VfxSesionDeCheck s, string tramo)
        {
            if (s.Efectos != VfxModoDeCheck.EfectosTodos) return;
            foreach (var c in VfxCriteriosDeNivelPuente.Evaluar(tramo)) s.Agregar(c);
        }

        static void VfxReiniciarContadores() { vfxDisparos = vfxBajas = vfxGranadas = vfxGolpesADestruibles = vfxGranadaConG = 0; }

        // ---------------------------------------------------------------- tramo y espera

        static VfxTramo VfxTramoDe(FaseOperacion f, VfxTramo anterior)
        {
            switch (f)
            {
                case FaseOperacion.Infiltrar:
                case FaseOperacion.Puestos:
                case FaseOperacion.CentroDeDatos:
                    return VfxTramo.Bosque;
                case FaseOperacion.Huir:
                    return VfxTramo.Ruta;
                case FaseOperacion.Resistir:
                case FaseOperacion.Extraer:
                case FaseOperacion.Victoria:
                    return VfxTramo.Ciudad;
                default:
                    return anterior;   // Derrota: queda el tramo en el que se perdió
            }
        }

        // Cada cuadro: tramo del registrador según la fase del director y muestreo de la sesión.
        static void VfxActualizar()
        {
            var s = vfxSesion;
            if (s == null) return;
            var d = OperacionDirector.Instancia;
            if (d != null) s.Recorder.Tramo = VfxTramoDe(d.Fase, s.Recorder.Tramo);
            s.Muestrear();
        }

        // Espera en tiempo real (como Esperar) actualizando la sesión cada cuadro.
        static IEnumerable VfxEsperar(float segundosReales)
        {
            float t0 = Time.realtimeSinceStartup;
            do { VfxActualizar(); yield return null; }
            while (Time.realtimeSinceStartup - t0 < segundosReales);
        }

        static void VfxCapturar() { if (vfxSesion != null) vfxSesion.Capturar(CamaraPrincipal.Actual); }

        // ---------------------------------------------------------------- quién es quién

        static Soldier VfxYo()
        {
            var driver = PlayerInputDriver.Activo;
            return driver != null && driver.Brain != null ? driver.Brain.Current : null;
        }

        static Vector3 VfxPosicionDelJugador()
        {
            var yo = VfxYo();
            return yo != null ? yo.transform.position : Vector3.zero;
        }

        static bool VfxVivo(Soldier s) => s != null && s.gameObject.activeInHierarchy && s.Health != null && s.Health.IsAlive;

        // Enemigo vivo más cercano dentro del radio; si no hay, cualquier enemigo vivo (null si no queda ninguno).
        static Soldier VfxEnemigo(float radio = 150f)
        {
            Vector3 p = VfxPosicionDelJugador();
            var cerca = ActorRegistry.FindNearestEnemyInRange(p, TeamId.Player, radio);
            if (VfxVivo(cerca) && cerca.Team == TeamId.Enemy) return cerca;
            Soldier mejor = null; float mejorD = float.MaxValue;
            foreach (var s in ActorRegistry.All)
            {
                if (!VfxVivo(s) || s.Team != TeamId.Enemy) continue;
                float dd = (s.transform.position - p).sqrMagnitude;
                if (dd < mejorD) { mejorD = dd; mejor = s; }
            }
            return mejor;
        }

        static int VfxEnemigosVivos()
        {
            int n = 0;
            foreach (var s in ActorRegistry.All) if (VfxVivo(s) && s.Team == TeamId.Enemy) n++;
            return n;
        }

        static Soldier VfxEscuadrista(RoleType rol)
        {
            var driver = PlayerInputDriver.Activo;
            if (driver == null || driver.Squad == null) return null;
            foreach (var s in driver.Squad) if (VfxVivo(s) && s.Role == rol) return s;
            return null;
        }

        static Vector3 VfxPecho(Soldier s) => s.transform.position + Vector3.up * 1.25f;

        static bool VfxEsVegetacion(ObstacleMarker m)
        {
            string n = m.name;
            return n.IndexOf("Arbol", StringComparison.OrdinalIgnoreCase) >= 0 || n.IndexOf("Arbusto", StringComparison.OrdinalIgnoreCase) >= 0
                || n.IndexOf("Cactus", StringComparison.OrdinalIgnoreCase) >= 0 || n.IndexOf("Planta", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        // Destructible sano más cercano que cumple el filtro (null si no hay).
        static ObstacleMarker VfxDestruible(Vector3 cerca, float radio, Func<ObstacleMarker, bool> filtro)
        {
            ObstacleMarker mejor = null; float mejorD = radio * radio;
            foreach (var m in VfxBuscar.Todos<ObstacleMarker>(false))
            {
                if (m == null || m.IsCollapsed || !m.EsDestruible || m.SoloExplosiones) continue;
                if (filtro != null && !filtro(m)) continue;
                float dd = (m.transform.position - cerca).sqrMagnitude;
                if (dd < mejorD) { mejorD = dd; mejor = m; }
            }
            return mejor;
        }

        static Vector3 VfxCentro(Component c)
        {
            var col = c.GetComponentInChildren<Collider>();
            return col != null ? col.bounds.center : c.transform.position + Vector3.up;
        }

        // ---------------------------------------------------------------- acciones

        // Un disparo real del arma del jugador (proyectil, impacto, eventos del juego): la bala sale a 'distancia' m del punto, en la
        // línea desde los ojos del jugador, para que no la frene lo que haya en el medio (WeaponHolder.TryFire con bocaForzada).
        static bool VfxDisparo(Vector3 punto, float distancia = 3f)
        {
            var yo = VfxYo();
            if (yo == null || yo.Weapon == null) return false;
            Vector3 ojos = yo.EyeAnchor != null ? yo.EyeAnchor.position : yo.transform.position + Vector3.up * 1.5f;
            Vector3 dir = punto - ojos;
            if (dir.sqrMagnitude < 0.01f) dir = yo.transform.forward;
            dir.Normalize();
            Vector3 boca = punto - dir * distancia;
            bool ok = yo.Weapon.TryFire(boca, dir, 0f, boca);
            if (ok) vfxDisparos++;
            return ok;
        }

        // 'veces' disparos al punto, esperando el enfriamiento del arma (como mucho 1,5 s por disparo).
        static IEnumerable VfxRafaga(Func<Vector3> punto, int veces)
        {
            for (int i = 0; i < veces; i++)
            {
                float limite = Time.realtimeSinceStartup + 1.5f;
                while (!VfxDisparo(punto()) && Time.realtimeSinceStartup < limite) { VfxActualizar(); yield return null; }
                VfxActualizar(); yield return null;
            }
        }

        static IEnumerable VfxTiroALaCabeza(Soldier e)
        {
            if (!VfxVivo(e)) yield break;
            var cabeza = HitboxCabeza.De(e);
            Vector3 p = cabeza != null ? cabeza.Centro : e.transform.position + Vector3.up * 1.7f;
            foreach (var x in VfxRafaga(() => p, 1)) yield return x;
        }

        // Baja con el id del jugador: publica los mismos eventos que un disparo y alimenta la RachaDeBajas (anexo F SP, 4.2).
        // G4 (PED-G3-14, PP-03): el modo dios apaga el daño al jugador; se levanta un golpe chico y se repone.
        static IEnumerable VfxGolpeAlJugador()
        {
            var yo = VfxYo();
            var otro = VfxEnemigo();
            if (VfxVivo(yo))
            {
                ModoDios.Poner(false);
                bool invulnerable = yo.Health.Invulnerable;
                yo.Health.Invulnerable = false;
                yo.Health.TakeDamage(Mathf.Max(1, yo.Health.MaxHealth / 10), otro != null ? otro.Id : -1);
                yo.Health.Invulnerable = invulnerable;
                ModoDios.Poner(true);
            }
            foreach (var x in VfxEsperar(0.6f)) yield return x;
        }

        static bool VfxMatar(Soldier e, bool cabeza = false)
        {
            var yo = VfxYo();
            if (!VfxVivo(e) || yo == null) return false;
            e.Health.Invulnerable = false;
            e.Health.TakeDamage(Mathf.Max(1, e.Health.MaxHealth * 4), yo.Id, cabeza);
            bool murio = !e.Health.IsAlive;
            if (murio) vfxBajas++;
            return murio;
        }

        static IEnumerable VfxBajasSeguidas(int cuantas, float pausa)
        {
            for (int i = 0; i < cuantas; i++)
            {
                var e = VfxEnemigo();
                if (e == null) yield break;
                VfxMatar(e, i == 0);
                foreach (var x in VfxEsperar(pausa)) yield return x;
            }
        }

        static void VfxGolpear(ObstacleMarker m, int cantidad)
        {
            if (m == null || m.IsCollapsed) return;
            m.TakeDamage(Mathf.Max(1, cantidad), VfxPosicionDelJugador());
            vfxGolpesADestruibles++;
        }

        // Daño por etapas hasta tirarlo (Ec03, Shop01): 'etapas' golpes iguales y, si sigue en pie, se demuele.
        static IEnumerable VfxDanioPorEtapas(ObstacleMarker m, int etapas, float pausa)
        {
            if (m == null) yield break;
            int golpe = Mathf.Max(1, Mathf.CeilToInt(m.MaxHealth / (float)Mathf.Max(1, etapas)));
            for (int i = 0; i < etapas && !m.IsCollapsed; i++)
            {
                foreach (var x in VfxRafaga(() => VfxCentro(m), 1)) yield return x;
                VfxGolpear(m, golpe);
                foreach (var x in VfxEsperar(pausa)) yield return x;
            }
            if (m != null && !m.IsCollapsed) { m.Demoler(VfxPosicionDelJugador()); vfxGolpesADestruibles++; }
        }

        // Granada que cae sobre un punto (Granada.Lanzar: el respaldo del anexo F SP, 4.2).
        static void VfxGranadaSobre(Vector3 punto)
        {
            var yo = VfxYo();
            if (yo == null) return;
            if (Granada.Lanzar(punto + Vector3.up * 2.5f, Vector3.down * 1.5f, yo) != null) vfxGranadas++;
        }

        // La granada con la tecla de verdad (G por defecto) en el teclado virtual del Input System: se mantiene y se suelta, igual que
        // una persona. Mientras dura, la entrada humana se ignora (EntradaVirtual.IgnorarHumano) y al destruir el objeto se restaura.
        // G4 (PED-G3-14): Granada.Lanzar sale del que la tira, así que una granada "sobre" un árbol lejano explota a sus pies.
        // Para prender vegetación y barriles de la Operación se usa la misma onda del juego en el punto: la vegetación cae
        // (fuego de área) y el barril recibe un golpe chico (arde sin romperse).
        static int VfxPrender(float radio = 90f)
        {
            var yo = VfxYo();
            if (yo == null) return 0;
            int prendidos = 0;
            var planta = VfxDestruible(VfxPosicionDelJugador(), radio, DaVinci.VFXFinal.Integration.SP.Bootstrap.SpVisualFuel.IsVegetation);
            if (planta != null) { Projectile.DestruirObstaculosEnRadio(planta.transform.position, 2.5f, yo.Id); prendidos++; }
            var barril = VfxDestruible(VfxPosicionDelJugador(), radio * 2f, DaVinci.VFXFinal.Integration.SP.Bootstrap.SpVisualFuel.IsInertBarrel);
            if (barril != null) { Projectile.ExplodeAt(barril.transform.position + Vector3.up, 2.5f, 12, yo.Id, TeamId.Player); prendidos++; }
            return prendidos;
        }

        static IEnumerable VfxGranadaConLaG()
        {
            var driver = PlayerInputDriver.Activo;
            var yo = VfxYo();
            if (driver == null || yo == null || yo.Weapon == null) yield break;
            yo.Weapon.ReponerGranadas();
            int antes = driver.GranadasLanzadasPorElJugador;
            var go = new GameObject("VFXF_EntradaVirtualDeCheck");
            var entrada = EntradaVirtual.Asegurar(go);
            EntradaVirtual.IgnorarHumano = true;
            Key tecla = KeyBindings.Get(KeyBindings.Granada);
            if (tecla == Key.None) tecla = Key.G;
            entrada.Apretar(tecla);
            foreach (var x in VfxEsperar(0.6f)) yield return x;
            entrada.Soltar(tecla);
            foreach (var x in VfxEsperar(0.8f)) yield return x;
            Object.Destroy(go);   // OnDestroy de EntradaVirtual saca los dispositivos virtuales y vuelve a escuchar a la persona
            EntradaVirtual.IgnorarHumano = false;
            if (driver.GranadasLanzadasPorElJugador > antes) { vfxGranadaConG++; vfxGranadas++; }
        }

        static bool VfxRomperReflector()
        {
            Vector3 p = VfxPosicionDelJugador();
            ReflectorVigia mejor = null; float mejorD = float.MaxValue;
            foreach (var r in ReflectorVigia.Todos)
            {
                if (r == null || r.EstaRoto) continue;
                float dd = (r.transform.position - p).sqrMagnitude;
                if (dd < mejorD) { mejorD = dd; mejor = r; }
            }
            if (mejor == null) return false;
            if (mejor.cabeza != null) VfxDisparo(mejor.cabeza.position, 2f);
            if (!mejor.EstaRoto) mejor.RomperYa();
            return mejor.EstaRoto;
        }

        static bool VfxTirarGenerador()
        {
            foreach (var g in VfxBuscar.Todos<GeneradorDelCuartel>(false))
            {
                if (g == null || g.EstaCaido) continue;
                if (g.marca != null) VfxGolpear(g.marca, g.marca.MaxHealth * 2);
                if (!g.EstaCaido) g.Caer();
                return g.EstaCaido;
            }
            return false;
        }

        static IEnumerable VfxTirarTorre()
        {
            Vector3 p = VfxPosicionDelJugador();
            TorreDestruible mejor = null; float mejorD = float.MaxValue;
            foreach (var t in TorreDestruible.Todas)
            {
                if (t == null || t.EstaCaida || t.Cayendo) continue;
                float dd = (t.transform.position - p).sqrMagnitude;
                if (dd < mejorD) { mejorD = dd; mejor = t; }
            }
            if (mejor == null) yield break;
            if (mejor.Marca != null) foreach (var x in VfxDanioPorEtapas(mejor.Marca, 4, 0.8f)) yield return x;
            if (!mejor.EstaCaida && !mejor.Cayendo) mejor.CaerYa();
            foreach (var x in VfxEsperar(2f)) yield return x;
        }

        static IEnumerable VfxVolarCarga()
        {
            var asalto = VfxEscuadrista(RoleType.Assault) ?? VfxYo();
            foreach (var c in VfxBuscar.Todos<CargaExplosiva>(false))
            {
                if (c == null || c.EstaVolada || !c.gameObject.activeInHierarchy) continue;
                if (!c.EstaPlantada) c.PlantarPorPrueba(asalto);
                foreach (var x in VfxEsperar(0.5f)) yield return x;
                c.VolarYa();
                foreach (var x in VfxEsperar(2.5f)) yield return x;
                yield break;
            }
        }

        static bool VfxRomperLuminaria(Vector3 cerca)
        {
            Luminaria mejor = null; float mejorD = float.MaxValue;
            foreach (var l in VfxBuscar.Todos<Luminaria>(false))
            {
                if (l == null || l.Rota) continue;
                float dd = (l.transform.position - cerca).sqrMagnitude;
                if (dd < mejorD) { mejorD = dd; mejor = l; }
            }
            if (mejor == null) return false;
            VfxDisparo(mejor.transform.position, 2f);
            if (!mejor.Rota) mejor.TakeDamage(999, mejor.transform.position);
            return mejor.Rota;
        }

        // Recoger: un arma del piso (WeaponPickup.EquipOn publica WeaponPickedUpEvent) y una caja de munición junto al jugador (la toma
        // sola por distancia, sin evento: la ve la sonda de pickups de WP-13).
        static bool VfxRecoger()
        {
            var yo = VfxYo();
            if (yo == null) return false;
            bool arma = false;
            foreach (var w in VfxBuscar.Todos<WeaponPickup>(false))
            {
                if (w == null || !w.gameObject.activeInHierarchy) continue;
                w.EquipOn(yo.Weapon, yo.Id);
                arma = true;
                break;
            }
            MunicionPickup.Crear(yo.transform.position + yo.transform.forward * 0.8f);
            return arma;
        }

        static IEnumerable VfxDestruirVehiculo(float esperaMaxima)
        {
            var d = OperacionDirector.Instancia;
            float limite = Time.realtimeSinceStartup + esperaMaxima;
            Vehicle blanco = null;
            while (blanco == null && Time.realtimeSinceStartup < limite)
            {
                Vector3 p = VfxPosicionDelJugador(); float mejorD = float.MaxValue;
                foreach (var v in Vehicle.Todos)
                {
                    if (v == null || v.IsDestroyed || (d != null && v == d.tanque) || !v.gameObject.activeInHierarchy) continue;
                    float dd = (v.transform.position - p).sqrMagnitude;
                    if (dd < mejorD) { mejorD = dd; blanco = v; }
                }
                if (blanco == null) { VfxActualizar(); yield return null; }
            }
            if (blanco == null) yield break;
            var b = blanco;
            foreach (var x in VfxRafaga(() => b != null ? b.transform.position + Vector3.up : Vector3.zero, 5)) yield return x;   // impactos en metal
            var yo = VfxYo();
            if (b != null && !b.IsDestroyed) b.TakeDamage(99999, yo != null ? yo.Id : -1);
            foreach (var x in VfxEsperar(2.5f)) yield return x;
        }

        // Combate provocado: disparos al enemigo más cercano (o a un destructible), un tiro a la cabeza cada 3 s, una baja cada 4 s,
        // una granada cada 5 s y un golpe a un destructible cada 2,5 s.
        static IEnumerable VfxCombate(float segundos)
        {
            float t0 = Time.realtimeSinceStartup;
            float proxCabeza = t0 + 1f, proxBaja = t0 + 2f, proxGranada = t0 + 2.5f, proxGolpe = t0 + 0.5f;
            while (Time.realtimeSinceStartup - t0 < segundos)
            {
                float ahora = Time.realtimeSinceStartup;
                var e = VfxEnemigo();
                if (e != null) VfxDisparo(VfxPecho(e));
                else { var m = VfxDestruible(VfxPosicionDelJugador(), 40f, null); if (m != null) VfxDisparo(VfxCentro(m)); }
                if (ahora >= proxCabeza && e != null) { proxCabeza = ahora + 3f; var c = HitboxCabeza.De(e); VfxDisparo(c != null ? c.Centro : VfxPecho(e) + Vector3.up * 0.45f, 2f); }
                if (ahora >= proxBaja) { proxBaja = ahora + 4f; var v = VfxEnemigo(); if (v != null) VfxMatar(v); }
                if (ahora >= proxGranada) { proxGranada = ahora + 5f; var g = VfxEnemigo(60f); VfxGranadaSobre(g != null ? g.transform.position : VfxPosicionDelJugador() + VfxDireccionDelJugador() * 12f); }
                if (ahora >= proxGolpe) { proxGolpe = ahora + 2.5f; var m = VfxDestruible(VfxPosicionDelJugador(), 35f, null); if (m != null) VfxGolpear(m, Mathf.Max(1, m.MaxHealth / 3)); }
                VfxActualizar();
                yield return null;
            }
        }

        static Vector3 VfxDireccionDelJugador()
        {
            var yo = VfxYo();
            if (yo == null) return Vector3.forward;
            var f = yo.transform.forward; f.y = 0f;
            return f.sqrMagnitude > 0.01f ? f.normalized : Vector3.forward;
        }

        static void VfxMedirContadores(VfxSesionDeCheck s)
        {
            s.Medir("disparos", vfxDisparos);
            s.Medir("bajas", vfxBajas);
            s.Medir("granadas", vfxGranadas);
            s.Medir("granadasConLaG", vfxGranadaConG);
            s.Medir("golpesADestruibles", vfxGolpesADestruibles);
        }
    }
}
