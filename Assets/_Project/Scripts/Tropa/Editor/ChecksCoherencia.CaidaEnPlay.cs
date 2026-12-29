using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SP.Actors;
using SP.Campana;
using SP.Combat;
using SP.Core;
using SP.Mision;
using SP.Operacion;
using SP.Player;
using SP.Tropa;
using SP.Zombis;

namespace SP.EditorTools
{
    // UNI-CAIDA-PLAY-*: "caido 10 s y muerte definitiva", jugado en Play en cada modo. Se cargan los modos uno atras de otro como desde el menu y en
    // cada uno se tumba a dos companeros lejos del grupo (para que nadie los levante por su cuenta): a uno se lo levanta a los 9 s y tiene que vivir;
    // el otro queda sin auxilio y a los 10 s tiene que morir de verdad, con el aviso y el efecto comunes. Al final cae el que maneja la persona y el
    // juego tiene que darle otro cuerpo. Como COH-CTF-04, las corre CorrerTodos al final (adentro de su bucle no hay Play).
    //   unity_cola.sh caida -nographics -executeMethod SP.EditorTools.ChecksCoherencia.CorrerTodos -coh UNI-CAIDA-PLAY
    public static partial class ChecksCoherencia
    {
        const string CaidaClave = "sp_coh_caida", CaidaPrefijo = "UNI-CAIDA-PLAY-";
        const float CaidaPaso = 0.05f, CaidaSeLevanta = 9f, CaidaTodaviaNo = 9.5f, CaidaYaMurio = 10.7f, CaidaLejos = 300f, CaidaTopeReal = 240f;

        const string SinPlay = "necesita Play: se corre con -executeMethod SP.EditorTools.ChecksCoherencia.CorrerTodos en batch";
        [Coherencia(CaidaPrefijo + "LIBRETA")] static string CaidaLibreta() => SinPlay;
        [Coherencia(CaidaPrefijo + "NIVEL1")] static string CaidaNivel1() => SinPlay;
        [Coherencia(CaidaPrefijo + "NIVEL3")] static string CaidaNivel3() => SinPlay;
        [Coherencia(CaidaPrefijo + "NIVEL4")] static string CaidaNivel4() => SinPlay;
        [Coherencia(CaidaPrefijo + "NIVEL5")] static string CaidaNivel5() => SinPlay;
        [Coherencia(CaidaPrefijo + "OPERACION")] static string CaidaOperacion() => SinPlay;
        [Coherencia(CaidaPrefijo + "SALNEGRA")] static string CaidaSalNegra() => SinPlay;
        [Coherencia(CaidaPrefijo + "DOMINIO")] static string CaidaDominio() => SinPlay;
        [Coherencia(CaidaPrefijo + "BANDERA")] static string CaidaBandera() => SinPlay;
        [Coherencia(CaidaPrefijo + "RTS")] static string CaidaRts() => SinPlay;
        [Coherencia(CaidaPrefijo + "HORDA")] static string CaidaHorda() => SinPlay;

        // Que abre cada una. "libreta:<mision>" y "horda:<mapa>" son la escena con otro director.
        static readonly Dictionary<string, string[]> CaidaEscenas = new Dictionary<string, string[]>
        {
            ["LIBRETA"] = Enumerable.Range(1, 5).Select(acto => "libreta:" + Libreta.Misiones.First(m => m.Id.StartsWith("a" + acto + "c", StringComparison.Ordinal)).Id).ToArray(),
            ["NIVEL1"] = new[] { "SC_Gameplay" }, ["NIVEL3"] = new[] { "SC_Nivel3" }, ["NIVEL4"] = new[] { "SC_Nivel4" }, ["NIVEL5"] = new[] { "SC_Nivel5" },
            ["OPERACION"] = new[] { "SC_Operacion" },
            ["SALNEGRA"] = Enumerable.Range(1, ModoZombi.CantidadDeCapitulos).Select(ModoZombi.Escena).ToArray(),
            ["DOMINIO"] = new[] { "SC_Dominio" }, ["BANDERA"] = new[] { "SC_Bandera_Rio" }, ["RTS"] = new[] { "SC_RTS" }, ["HORDA"] = new[] { "horda:SC_Dominio" },
        };

        static readonly List<string> caidaPendientes = new List<string>();
        static bool CaidaDiferir(string id)
        {
            if (!id.StartsWith(CaidaPrefijo, StringComparison.Ordinal)) return false;
            caidaPendientes.Add(id);
            CaidaSet("ids", string.Join("|", caidaPendientes));   // entre medio puede haber partidas de bandera, que recargan el dominio
            return true;
        }

        static string CaidaGet(string k) => SessionState.GetString(CaidaClave + k, "");
        static void CaidaSet(string k, string v) => SessionState.SetString(CaidaClave + k, v);
        static bool CaidaFaltan => CaidaGet("ids").Length > 0;

        // Lo llama CorrerTodos, o la de bandera cuando termina la suya.
        static void CaidaEmpezarEnPlay(int total, int mal, string informe)
        {
            CaidaSet("total", total.ToString()); CaidaSet("mal", mal.ToString()); CaidaSet("informe", informe); CaidaSet("fallas", ""); CaidaSet("hechas", "");
            CtfCopiarMateriales();
            CaidaPartidas(false);
            CtfPreferenciasDeFabrica();
            CtfSet("registros", string.Join("|", CtfRegistros()));
            SessionState.SetBool(CaidaClave, true);
            CaidaEnganchar();
        }

        // Operacion guarda su punto de control de prueba en Registros/Partidas, que esta versionado: queda como estaba.
        // La letra de respaldo de TextMesh Pro se guarda sola al jugar: tambien.
        static void CaidaPartidas(bool reponer)
        {
            const string letra = "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Fallback.asset", suCopia = "Logs/coh_caida_letra.asset";
            if (File.Exists(reponer ? suCopia : letra)) File.Copy(reponer ? suCopia : letra, reponer ? letra : suCopia, true);
            string donde = Path.Combine(SesionLog.Carpeta, "Partidas"), copia = "Logs/coh_caida_partidas";
            var (de, a) = reponer ? (copia, donde) : (donde, copia);
            if (!Directory.Exists(de)) return;
            Directory.CreateDirectory(a);
            if (reponer) foreach (var r in Directory.GetFiles(a)) if (!File.Exists(Path.Combine(de, Path.GetFileName(r)))) File.Delete(r);
            foreach (var r in Directory.GetFiles(de)) File.Copy(r, Path.Combine(a, Path.GetFileName(r)), true);
            if (reponer) Directory.Delete(copia, true);
        }

        [InitializeOnLoadMethod]
        static void CaidaEnganchar()
        {
            if (!SessionState.GetBool(CaidaClave, false)) return;
            EditorApplication.update -= CaidaCuadro;
            EditorApplication.update += CaidaCuadro;
        }

        // ------------------------------------------------------------ una escena por vez
        static List<(string id, string escena)> caidaCola;
        static int caidaCual = -1, caidaCuadroVisto = -1, caidaCuadroDeCarga;
        static double caidaReal;
        static float caidaT0, caidaListoDesde;
        static int caidaEtapa;
        static Soldier caidaA, caidaB, caidaYo;
        static Vector3 caidaLugarA;
        static bool caidaMiroB;
        static readonly List<Soldier> caidaMurieron = new List<Soldier>();

        static void CaidaCuadro()
        {
            if (!EditorApplication.isPlaying)
            {
                if (EditorApplication.isPlayingOrWillChangePlaymode) return;
                if (CaidaGet("hechas") == "si") { CaidaCerrar(); return; }
                CtfNoGuardarMateriales();
                EditorSceneManager.OpenScene("Assets/_Project/Scenes/SC_MainMenu.unity");
                EditorApplication.isPlaying = true;
                return;
            }
            foreach (var c in Camera.allCameras) c.cullingMask = 0;   // sin dispositivo grafico dibujar estelas cierra el Editor
            if (Time.frameCount == caidaCuadroVisto) return;
            caidaCuadroVisto = Time.frameCount;
            if (caidaCola == null)
            {
                Time.captureDeltaTime = CaidaPaso; Application.runInBackground = true;
                PartidaGuardada.ModoPrueba = true;
                GuardadoZombi.RutaDePrueba = "Temp/caida_salnegra.json";
                SalNegraDirector.SinCine = true;
                if (UnityEngine.InputSystem.Keyboard.current == null) UnityEngine.InputSystem.InputSystem.AddDevice<UnityEngine.InputSystem.Keyboard>();
                if (UnityEngine.InputSystem.Mouse.current == null) UnityEngine.InputSystem.InputSystem.AddDevice<UnityEngine.InputSystem.Mouse>();
                CaidasDeTropa.AlguienMurioDeVerdad += s => caidaMurieron.Add(s);
                caidaCola = CaidaGet("ids").Split('|').SelectMany(id => CaidaEscenas[id.Substring(CaidaPrefijo.Length)].Select(e => (id, e))).ToList();
                CaidaCargar();
                return;
            }
            try { CaidaJugar(); }
            catch (Exception e) { CaidaSiguiente("excepcion: " + e.Message + " " + e.StackTrace?.Split('\n').FirstOrDefault()); }
        }

        static void CaidaCargar()
        {
            caidaCual++;
            if (caidaCual >= caidaCola.Count) { CaidaSet("hechas", "si"); EditorApplication.isPlaying = false; return; }
            string e = caidaCola[caidaCual].escena;
            caidaEtapa = 0; caidaA = caidaB = caidaYo = null; caidaMiroB = false; caidaMurieron.Clear(); caidaListoDesde = -1f;
            caidaReal = EditorApplication.timeSinceStartup;
            Time.timeScale = 1f;
            MisionActiva.Elegir(e.StartsWith("libreta:", StringComparison.Ordinal) ? Libreta.Por(e.Substring(8)) : null);
            SP.Horda.HordaActiva.Elegir(e.StartsWith("horda:", StringComparison.Ordinal) ? e.Substring(6) : null);
            if (e.StartsWith("libreta:", StringComparison.Ordinal)) MisionActiva.Elegir(Libreta.Por(e.Substring(8)));
            UnityEngine.Random.InitState(7);
            caidaCuadroDeCarga = Time.frameCount;
            SceneLoader.CargarDirecto(e.StartsWith("libreta:", StringComparison.Ordinal) ? MisionActiva.Actual.Mapa : e.Substring(e.IndexOf(':') + 1));
        }

        static void CaidaSiguiente(string falla)
        {
            var (id, escena) = caidaCola[caidaCual];
            if (falla != null) CaidaSet("fallas", CaidaGet("fallas") + id + "\t" + escena + ": " + falla.Replace('\n', ' ').Replace('\t', ' ') + "\n");
            Debug.Log($"[{id}] {escena}: {(falla ?? "bien")} ({EditorApplication.timeSinceStartup - caidaReal:0} s)");
            CaidaCargar();
        }

        static Soldier CaidaManejado() => PlayerInputDriver.Activo != null && PlayerInputDriver.Activo.Brain != null ? PlayerInputDriver.Activo.Brain.Current : null;

        static List<Soldier> CaidaPropios()
        {
            var yo = CaidaManejado();
            return ActorRegistry.All.Where(s => s != null && s != yo && s.Team == TeamId.Player && s.Role != RoleType.Civilian && s.Health != null && s.Health.IsAlive
                && s.gameObject.activeInHierarchy && !s.Encarcelado && (s.Brain == null || !s.Brain.MontadoEnVehiculo)).OrderBy(s => s.Id).ToList();
        }

        static void CaidaTumbar(Soldier s)
        {
            s.Health.Invulnerable = false;
            s.Health.TakeDamage(1000000, -1);
            s.transform.position += Vector3.right * CaidaLejos;
        }

        static void CaidaJugar()
        {
            if (Time.frameCount < caidaCuadroDeCarga + 5) return;
            if (EditorApplication.timeSinceStartup - caidaReal > CaidaTopeReal) { CaidaSiguiente($"no avanzo en {CaidaTopeReal} s de reloj (etapa {caidaEtapa})"); return; }
            var intro = UnityEngine.Object.FindAnyObjectByType<CinematicaDeIntro>();
            if (intro != null && SP.Ai.AiBrain.IAPausada) { intro.Saltar(); return; }
            if (OperacionDirector.Instancia != null) CinematicaDeOperacion.Saltar();
            // A nadie mas le pasa nada: solo caen los que tumba la prueba.
            foreach (var s in ActorRegistry.All) if (s != null && s.Team == TeamId.Player && s != caidaA && s != caidaB && s != caidaYo && s.Health != null) s.Health.Invulnerable = true;

            float t = Time.time - caidaT0;
            switch (caidaEtapa)
            {
                case 0:
                    var propios = CaidaPropios();
                    bool rts = SP.Rts.RtsDirector.Activo != null;
                    if (propios.Count < 2 || (!rts && CaidaManejado() == null)) { caidaListoDesde = -1f; return; }
                    if (caidaListoDesde < 0f) caidaListoDesde = Time.time;
                    if (Time.time - caidaListoDesde < 2f) return;   // que el modo termine de acomodarse
                    caidaA = propios[0]; caidaB = propios[1]; caidaLugarA = caidaA.transform.position;
                    CaidaTumbar(caidaA); CaidaTumbar(caidaB);
                    caidaT0 = Time.time; caidaEtapa = 1;
                    return;
                case 1:
                    if (t < CaidaSeLevanta) return;
                    if (!Reanimacion.EstaCaido(caidaA) || !Reanimacion.EstaCaido(caidaB)) { CaidaSiguiente($"a los {t:0.0} s ya no se los puede levantar (reloj {caidaA?.RestoDeCaida:0.0})"); return; }
                    if (caidaA.RestoDeCaida <= 0f || caidaA.RestoDeCaida > 1.2f) { CaidaSiguiente($"a los {t:0.0} s el reloj del caido dice {caidaA.RestoDeCaida:0.0}"); return; }
                    caidaA.transform.position = caidaLugarA;
                    if (!Reanimacion.Ejecutar(caidaA) || !caidaA.Health.IsAlive) { CaidaSiguiente("a los 9 s el auxilio no lo levanta"); return; }
                    caidaA.Health.Invulnerable = true;
                    caidaEtapa = 2;
                    return;
                case 2:
                    if (!caidaMiroB && t >= CaidaTodaviaNo)
                    {
                        caidaMiroB = true;
                        if (!Reanimacion.EstaCaido(caidaB)) { CaidaSiguiente($"a los {t:0.0} s ya murio: el reloj es mas corto"); return; }
                    }
                    if (t < CaidaYaMurio) return;
                    if (caidaB == null) { CaidaSiguiente("el cuerpo desaparecio sin morir a la vista"); return; }
                    if (!caidaB.Health.MuerteDefinitiva) { CaidaSiguiente($"a los {t:0.0} s sin auxilio sigue auxiliable (reloj {caidaB.RestoDeCaida:0.0})"); return; }
                    if (Reanimacion.Ejecutar(caidaB)) { CaidaSiguiente("muerto de verdad y se lo pudo levantar"); return; }
                    if (caidaMurieron.Count(s => s == caidaB) != 1) { CaidaSiguiente($"la muerte se aviso {caidaMurieron.Count(s => s == caidaB)} veces"); return; }
                    if (caidaB.GetComponentsInChildren<SkinnedMeshRenderer>().Any(r => r.enabled)) { CaidaSiguiente("el cuerpo no se deshizo"); return; }
                    if (caidaMurieron.Contains(caidaA) || !caidaA.Health.IsAlive || caidaA.RestoDeCaida >= 0f) { CaidaSiguiente("el que fue levantado a tiempo no quedo vivo y sin reloj"); return; }
                    caidaYo = CaidaManejado();
                    if (SP.Rts.RtsDirector.Activo != null || caidaYo == null) { CaidaSiguiente(null); return; }   // en el RTS nadie maneja un cuerpo
                    CaidaTumbar(caidaYo);
                    caidaT0 = Time.time; caidaEtapa = 3;
                    return;
                default:
                    if (t < ReglasDeCaida.SegundosCaido + 3f) return;
                    var ahora = CaidaManejado();
                    if (caidaYo != null && caidaYo.Health.IsAlive && !caidaYo.EnReserva) CaidaSiguiente("el que manejaba la persona no murio");
                    else if (ahora == null || ahora == caidaYo || !ahora.Health.IsAlive) CaidaSiguiente($"murio el que manejaba la persona y quedo {(ahora == null ? "sin cuerpo" : ahora.name + ", muerto")}");
                    else CaidaSiguiente(null);
                    return;
            }
        }

        static void CaidaCerrar()
        {
            SessionState.SetBool(CaidaClave, false);
            EditorApplication.update -= CaidaCuadro;
            // Jugar marca como cambiados el prefab de sistemas y la letra de respaldo: que Unity no los guarde al cerrar.
            foreach (var o in Resources.FindObjectsOfTypeAll<UnityEngine.Object>()) if (EditorUtility.IsPersistent(o) && EditorUtility.IsDirty(o)) EditorUtility.ClearDirty(o);
            CaidaPartidas(true); CtfBorrarRegistros(); CtfNoGuardarMateriales(); CtfReponerMateriales(); CtfReponerPreferencias();
            int total = int.Parse(CaidaGet("total")), mal = int.Parse(CaidaGet("mal"));
            var fallas = CaidaGet("fallas").Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries).Select(l => l.Split('\t')).ToList();
            string lineas = "";
            foreach (var id in CaidaGet("ids").Split('|'))
            {
                var suyas = fallas.Where(x => x[0] == id).Select(x => x[1]).ToList();
                total++;
                if (suyas.Count > 0) mal++;
                string linea = suyas.Count == 0 ? "OK    " + id : "FALLA " + id + ": " + string.Join("; ", suyas);
                Debug.Log("[Coherencia] " + linea);
                lineas += linea + "\n";
            }
            CaidaSet("ids", "");
            Directory.CreateDirectory(Path.GetDirectoryName(ArchivoDeResultado));
            File.WriteAllText(ArchivoDeResultado, (mal == 0 ? "OK" : "FALLO") + $" {total} comprobaciones, {mal} fallas\n" + CaidaGet("informe") + lineas);
            EditorApplication.Exit(mal == 0 ? 0 : 1);
        }
    }
}
