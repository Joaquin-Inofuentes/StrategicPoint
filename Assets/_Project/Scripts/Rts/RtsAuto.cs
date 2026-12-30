using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using SP.Combat;

namespace SP.Rts
{
    // Solo con "-rtsauto <carpeta>": IA contra IA en Play hasta que haya ganador, con prueba de los controles al final de la
    // apertura, capturas e informe. "-rtsmapa n", "-rtsazul n", "-rtsrojo n" (0..2), "-rtsmenu" (captura el menu), "-rtssemilla n",
    // "-rtsbalance" (solo IA contra IA, sin la prueba de controles que regala recursos al azul) y "-rtsentrada" (solo raton y
    // teclado virtuales, ver RtsAutoEntrada.cs), "-rtsduelo tipo" (tropas iguales en puntos espejados: mide si un bando pelea mejor).
    public sealed partial class RtsAuto : MonoBehaviour
    {
        public const string Argumento = "-rtsauto";
        const float Dt = 0.1f;

        RtsDirector d;
        RtsControles c;
        string carpeta, prefijo;
        int errores, capturas, mapa, azul, rojo, semilla, duelo;
        bool dibuja, conMenu, balance, entrada, invertir;
        RenderTexture destino;
        readonly StringBuilder informe = new StringBuilder();

        static int Numero(string[] a, string n, int pordefecto)
        {
            int i = Array.IndexOf(a, n);
            return i >= 0 && i + 1 < a.Length ? int.Parse(a[i + 1]) : pordefecto;
        }

        public void Configurar(RtsDirector director, string[] args)
        {
            d = director;
            int i = Array.IndexOf(args, Argumento);
            carpeta = i + 1 < args.Length ? args[i + 1] : "Temp/rtsauto";
            mapa = Numero(args, "-rtsmapa", 0); azul = Numero(args, "-rtsazul", 2); rojo = Numero(args, "-rtsrojo", 1);
            conMenu = Array.IndexOf(args, "-rtsmenu") >= 0;
            semilla = Numero(args, "-rtssemilla", 1234);
            duelo = Numero(args, "-rtsduelo", -1); invertir = Array.IndexOf(args, "-rtsinvertir") >= 0;
            balance = Array.IndexOf(args, "-rtsbalance") >= 0; entrada = Array.IndexOf(args, "-rtsentrada") >= 0;
            prefijo = "m" + mapa + "_";
            Directory.CreateDirectory(carpeta);
            dibuja = SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null;
            if (dibuja) destino = new RenderTexture(1280, 720, 24);
            Application.logMessageReceived += Registro;
            Application.runInBackground = true;
            UnityEngine.Random.InitState(semilla + mapa);
            RtsAjustes.BasesInvertidas = invertir;
            d.Preparar(mapa);
            c = d.gameObject.AddComponent<RtsControles>();
            c.Iniciar(d);
            c.LeerEntrada = false;
            c.Camara.targetTexture = destino;
            c.Camara.enabled = false;
            if (dibuja) { c.Hud.Lienzo.renderMode = RenderMode.ScreenSpaceCamera; c.Hud.Lienzo.worldCamera = c.Camara; c.Hud.Lienzo.planeDistance = 2f; }
            Time.captureDeltaTime = Dt;
            StartCoroutine(Correr());
        }

        void Registro(string texto, string pila, LogType tipo)
        {
            if (tipo == LogType.Log || tipo == LogType.Warning) return;
            if (pila.Contains("UnityEditor.Search") && !pila.Contains("SP.")) return;
            errores++;
            if (errores < 20) informe.AppendLine("ERROR: " + texto + "\n" + pila);
        }

        void Anotar(string s) { informe.AppendLine(s); Debug.Log("[RtsAuto] " + s); }

        IEnumerator Esperar(float segundos)
        {
            float hasta = d.Tiempo + segundos;
            while (d.Tiempo < hasta && !d.Terminada) yield return null;
        }

        IEnumerator Correr()
        {
            yield return Esperar(2f);
            if (duelo >= 0) { yield return Duelo((TipoDeUnidad)duelo); Cerrar(errores == 0, "auto_rts_duelo_" + duelo + "_m" + mapa + "_s" + semilla); yield break; }
            if (entrada) { yield return EntradaReal(); Cerrar(errores == 0, "auto_rts_entrada_m" + mapa); yield break; }
            // Apertura como jugador (niebla puesta): obreros, recuadro, construccion, entrenamiento, grupos y ordenes.
            yield return Foto("1_inicio", c.Foco, 32f);
            if (!balance) yield return Controles();
            d.Comandantes.Add(new RtsIA(d, TeamId.Player, azul));
            d.Comandantes.Add(new RtsIA(d, TeamId.Enemy, rojo));
            Anotar($"mapa={d.Mapa.Nombre} azul={RtsAjustes.Dificultades[azul]} rojo={RtsAjustes.Dificultades[rojo]}");

            float proximo = 60f;
            bool combate = false, asalto = false, niebla = false, ejercito = false, arsenal = false, vehiculos = false;
            float tope = Time.realtimeSinceStartup + 1500f;
            while (!d.Terminada && Time.realtimeSinceStartup < tope)
            {
                if (d.Tiempo >= proximo)
                {
                    proximo += 60f;
                    Anotar(Estado());
                }
                if (!niebla && d.Tiempo > 100f)
                {
                    niebla = true;
                    yield return Foto("2_niebla_jugador", d.Mapa.Bases[0] * 0.6f, 62f);
                }
                if (!arsenal && d.Buscar(TeamId.Player, TipoDeEdificio.Arsenal) is RtsEdificio a && a.Cola.Count > 0)
                {
                    arsenal = true;
                    c.SeleccionarEdificio(a); c.AlternarArbol();
                    yield return Foto("3_arbol", a.Posicion, 34f);
                    c.AlternarArbol(); c.Seleccionar(new RtsUnidad[0]);
                }
                if (!ejercito && Ejercito(TeamId.Player) >= 10)
                {
                    ejercito = true;
                    c.SeleccionarEjercito();
                    yield return Foto("4_base_y_ejercito", d.Mapa.Bases[0] * 0.75f, 46f);
                    c.Seleccionar(new RtsUnidad[0]);
                }
                if (!vehiculos && d.Unidades.Exists(u => u.Tipo == TipoDeUnidad.Tanque && u.Viva))
                {
                    vehiculos = true;
                    var t = d.Unidades.Find(u => u.Tipo == TipoDeUnidad.Tanque);
                    yield return Revelado("5_vehiculos", t.Posicion, 28f);
                }
                if (!combate && Combate(out var donde) && d.Tiempo > 150f)
                {
                    combate = true;
                    yield return Esperar(2f);
                    yield return Revelado("6_combate", donde, 30f);
                }
                if (!asalto && d.Edificios.Find(e => e.Viva && d.Tiempo - e.UltimoGolpe < 1f && d.Tiempo > 240f) is RtsEdificio golpeado)
                {
                    asalto = true;
                    yield return Revelado("7_asalto_a_la_base", golpeado.Posicion, 38f);
                }
                yield return null;
            }
            Anotar(Estado());
            // Si nadie remata, queda escrito en que anda cada soldado (para no adivinar).
            if (d.Tiempo >= RtsDirector.TopeDePartida)
                foreach (var u in d.Unidades)
                    if (u.Viva && u.Soldado != null && u.Tipo != TipoDeUnidad.Obrero)
                        Anotar($"  quieto {u.Bando} {u.Tipo} orden={u.Orden} ia={u.Soldado.Brain.State} pos={u.Posicion} destino={u.Destino}");
            d.RevelarTodo = true;
            d.ActualizarNiebla();
            yield return Foto("8_final", d.Mapa.Bases[1 - (int)d.Ganador] * 0.8f, 55f);
            bool ok = d.Terminada && errores == 0;
            Anotar((ok ? "OK" : "FALLO") + $" ganador={(d.Ganador == TeamId.Player ? "AZUL" : "ROJO")} motivo=\"{d.MotivoDeFin}\" tiempo={d.Tiempo:0}s errores={errores} capturas={capturas} panelFinal={c.Hud.FinalVisible}");
            // Una linea por partida, para la tabla de espejos (Tools/Linux/espejos_rts.py).
            IaDe(TeamId.Player, out int a0, out float t0); IaDe(TeamId.Enemy, out int a1, out float t1);
            Anotar($"FILA\t{mapa}\t{(invertir ? 1 : 0)}\t{semilla}\t{azul}\t{rojo}\t{(d.Ganador == TeamId.Player ? "azul" : "rojo")}\t{d.Tiempo:0}\t{(d.Tiempo >= RtsDirector.TopeDePartida ? "puntos" : "centro")}"
                + $"\t{a0}\t{a1}\t{t0:0}\t{t1:0}\t{d.Bando(TeamId.Player).Bajas}\t{d.Bando(TeamId.Enemy).Bajas}\t{errores}");
            if (conMenu && dibuja) yield return Menu();
            Cerrar(ok && errores == 0, "auto_rts_m" + mapa + (balance ? "_" + azul + "v" + rojo + "_s" + semilla : ""));
        }

        void IaDe(TeamId b, out int ataques, out float primero)
        {
            ataques = 0; primero = -1f;
            foreach (var i in d.Comandantes) if (i.Bando == b) { ataques = i.Ataques; primero = i.MomentoDelPrimerAtaque; }
        }

        void Cerrar(bool ok, string archivo)
        {
            File.WriteAllText(Path.Combine(carpeta, archivo + ".txt"), informe.ToString());
            Application.logMessageReceived -= Registro;
#if UNITY_EDITOR
            UnityEditor.EditorApplication.Exit(ok ? 0 : 1);
#else
            Application.Quit(ok ? 0 : 1);
#endif
        }

        IEnumerator Duelo(TipoDeUnidad tipo)
        {
            const int N = 8;
            var azules = new List<RtsUnidad>(); var rojos = new List<RtsUnidad>();
            var punto = d.Mapa.Bases[invertir ? 1 : 0] * 0.45f;   // invertir: separa la ventaja de bando de la de posicion
            for (int i = 0; i < N; i++)
            {
                var corrimiento = new Vector3((i % 4) * 1.8f - 2.7f, 0f, (i / 4) * -1.8f);
                // La semilla decide quien nace primero: el que nace antes piensa antes en cada paso, y eso no es ventaja de bando.
                if ((semilla & 4) == 0) azules.Add(d.CrearUnidad(TeamId.Player, tipo, punto + corrimiento));
                rojos.Add(d.CrearUnidad(TeamId.Enemy, tipo, -(punto + corrimiento)));
                if ((semilla & 4) != 0) azules.Add(d.CrearUnidad(TeamId.Player, tipo, punto + corrimiento));
            }
            yield return Esperar(1f);
            foreach (var l in new[] { azules, rojos })
            {
                var x = l[0].Soldado;
                if (x != null) Anotar($"  {l[0].Bando}: {SoldierClassNombre(x)} arma={x.Weapon.CurrentWeaponKind} balas={x.Weapon.CurrentAmmo} hp={x.Health.Current} alcance={x.Brain.EffectiveAttackRange:0.0} vision={x.Brain.EffectiveVisionRange:0.0}");
            }
            d.OrdenarGrupo(azules, Orden.AtacarMover, -punto);
            d.OrdenarGrupo(rojos, Orden.AtacarMover, punto);
            float limite = d.Tiempo + 90f, proximo = d.Tiempo;
            int tirosAzules = 0, tirosRojos = 0;
            var escucha = SP.Core.EventBus.Instance.Subscribe<SP.Core.ShotFiredEvent>(e =>
            {
                if (azules.Exists(u => u.Soldado != null && u.Soldado.Id == e.ShooterId)) tirosAzules++; else tirosRojos++;
            });
            var golpes = new Dictionary<string, int>();
            var escucha2 = SP.Core.EventBus.Instance.Subscribe<SP.Core.DamageTakenEvent>(e =>
            {
                string k = (azules.Exists(u => u.Soldado != null && u.Soldado.Id == e.TargetId) ? "a-azul " : "a-rojo ") + e.Amount + (e.AttackerId < 0 ? " sin-autor" : "");
                golpes.TryGetValue(k, out int n); golpes[k] = n + 1;
            });
            while (azules.Exists(u => u.Viva) && rojos.Exists(u => u.Viva) && d.Tiempo < limite)
            {
                if (d.Tiempo >= proximo)
                {
                    proximo += 1f;
                    Anotar($"  t={d.Tiempo:0.0} hp {Vida(azules)}/{Vida(rojos)} tiros {tirosAzules}/{tirosRojos} x0 {azules[0].Posicion} {rojos[0].Posicion}");
                }
                yield return null;
            }
            escucha.Dispose(); escucha2.Dispose();
            foreach (var g in golpes) Anotar("  golpes " + g.Key + " x" + g.Value);
            foreach (var l in new[] { azules, rojos })
                if (l[0].Soldado != null) Anotar($"  fin {l[0].Bando}: " + string.Join(" ", l.ConvertAll(u => u.Viva ? u.Soldado.Weapon.CurrentWeaponKind + ":" + u.Soldado.Brain.State : "x")));
            foreach (var u in azules) if (u.CerebroDeVehiculo != null && u.Viva) Anotar("  " + EstadoDeVehiculo(u));
            foreach (var u in rojos) if (u.CerebroDeVehiculo != null && u.Viva) Anotar("  " + EstadoDeVehiculo(u));
            Anotar($"duelo {tipo}: quedan AZUL {azules.FindAll(u => u.Viva).Count} ({Vida(azules)} hp) ROJO {rojos.FindAll(u => u.Viva).Count} ({Vida(rojos)} hp)");
        }

        string EstadoDeVehiculo(RtsUnidad u)
        {
            var o = d.UnidadEnemiga(u.Bando, u.Posicion, u.Ficha.Vision);
            return $"{u.Bando} {u.Tipo} orden={u.Orden} manejando={u.CerebroDeVehiculo.HasOrder} pos={u.Posicion} destino={u.Destino} hp={u.Salud.Current} ve={(o == null ? "nadie" : Vector3.Distance(o.Posicion, u.Posicion).ToString("0.0") + " m")} alcance={u.Ficha.Alcance}";
        }

        static string SoldierClassNombre(SP.Actors.Soldier s) => SP.Actors.SoldierClasses.NombreDe(s);

        static int Vida(List<RtsUnidad> l)
        {
            int n = 0;
            foreach (var u in l) if (u.Viva) n += u.Salud.Current;
            return n;
        }

        // La misma API que usan el raton y el teclado.
        IEnumerator Controles()
        {
            c.Foco = d.Mapa.Bases[0] * 0.9f; c.Distancia = 56f; c.Encuadrar();
            var obreros = d.Unidades.FindAll(u => u.Bando == TeamId.Player && u.Tipo == TipoDeUnidad.Obrero);
            int n = c.SeleccionarRecuadro(Vector2.zero, new Vector2(1280f, 720f));
            Comprobar(n == obreros.Count && n == 4, "recuadro selecciona los 4 obreros (" + n + " de " + obreros.Count + " vivos)");
            c.GuardarGrupo(2);
            var ia = new RtsIA(d, TeamId.Player, 1);
            var sitio = ia.Sitio(TipoDeEdificio.Cuartel, 12f);
            d.Bando(TeamId.Player).FactorDeIngreso = 1f;
            c.ElegirObra(TipoDeEdificio.Cuartel);
            Comprobar(sitio.HasValue && c.Colocar(sitio.Value), "coloca el cuartel");
            var cuartel = d.Edificios.Find(e => e.Bando == TeamId.Player && e.Tipo == TipoDeEdificio.Cuartel);
            c.SeleccionarEdificio(d.Buscar(TeamId.Player, TipoDeEdificio.Centro));
            Comprobar(d.Entrenar(c.Edificio, TipoDeUnidad.Obrero), "entrena un obrero");
            yield return Esperar(8f);
            c.SeleccionarGrupo(2);
            Comprobar(c.Seleccion.Count >= 3, "el grupo 2 vuelve");
            yield return Foto("1b_obra_y_grupo", cuartel.Posicion, 30f);
            float limite = d.Tiempo + 90f;
            while (!cuartel.Listo && d.Tiempo < limite) yield return null;
            Comprobar(cuartel.Listo, "los obreros terminan el cuartel");
            limite = d.Tiempo + 45f;
            while (d.Bando(TeamId.Player).Recolectado == 0 && d.Tiempo < limite) yield return null;
            Comprobar(d.Bando(TeamId.Player).Recolectado > 0, "los obreros entregan recursos (" + d.Bando(TeamId.Player).Recolectado + ")");
            d.Bando(TeamId.Player).Chatarra += 200;   // dos fusileros de prueba, que despues no sesgan la partida
            d.Entrenar(cuartel, TipoDeUnidad.Fusilero); d.Entrenar(cuartel, TipoDeUnidad.Fusilero);
            d.Bando(TeamId.Enemy).Chatarra += 200;
            limite = d.Tiempo + 60f;
            while (Ejercito(TeamId.Player) < 2 && d.Tiempo < limite) yield return null;
            c.SeleccionarEjercito();
            Comprobar(c.Seleccion.Count == 2, "selecciona el ejercito (" + c.Seleccion.Count + ")");
            var u0 = c.Seleccion[0];
            var meta = d.Mapa.Bases[0] + (-d.Mapa.Bases[0]).normalized * 24f;
            var antes = u0.Posicion;
            c.CambiarModo(ModoDeClic.AtacarMover);
            c.OrdenEn(meta, null, null);
            Comprobar(u0.Orden == Orden.AtacarMover, "mover atacando");
            yield return Esperar(9f);
            // Puede haber salido del cuartel ya cerca de la meta: entonces vale haber llegado.
            Comprobar(Vector3.Distance(u0.Posicion, antes) > 5f || Vector3.Distance(u0.Posicion, u0.Destino) < 3f, $"la unidad avanza ({Vector3.Distance(u0.Posicion, antes):0.0} m)");
            c.CambiarModo(ModoDeClic.Patrullar);
            var otro = u0.Posicion + (-d.Mapa.Bases[0]).normalized * 9f;
            c.OrdenEn(otro, null, null);
            yield return Esperar(12f);
            Comprobar(u0.Orden == Orden.Patrullar && u0.PatrullasCumplidas >= 2, "patrulla ida y vuelta (" + u0.PatrullasCumplidas + ")");
            yield return Foto("1c_patrulla", u0.Posicion, 26f);
            foreach (var u in c.Seleccion) d.Mantener(u);
            antes = u0.Posicion;
            yield return Esperar(3f);
            Comprobar(u0.Orden == Orden.Mantener && Vector3.Distance(u0.Posicion, antes) < 1.5f, "mantener posicion");
            foreach (var u in c.Seleccion) d.Detener(u);
            c.Seleccionar(new RtsUnidad[0]);
        }

        void Comprobar(bool ok, string que)
        {
            Anotar((ok ? "  control OK: " : "  control FALLA: ") + que);
            if (!ok) errores++;
        }

        int Ejercito(TeamId b)
        {
            int n = 0;
            foreach (var u in d.Unidades) if (u.Bando == b && u.Viva && u.Tipo != TipoDeUnidad.Obrero) n++;
            return n;
        }

        bool Combate(out Vector3 donde)
        {
            foreach (var u in d.Unidades)
            {
                if (!u.Viva || u.Bando != TeamId.Player) continue;
                int n = 0;
                foreach (var o in d.Unidades) if (o.Viva && o.Bando == TeamId.Enemy && Vector3.Distance(o.Posicion, u.Posicion) < 16f) n++;
                if (n >= 3) { donde = u.Posicion; return true; }
            }
            donde = default;
            return false;
        }

        string Estado()
        {
            var sb = new StringBuilder($"t={d.Tiempo:0}s");
            foreach (var t in new[] { TeamId.Player, TeamId.Enemy })
            {
                var b = d.Bando(t);
                int obreros = 0, edificios = 0;
                foreach (var u in d.Unidades) if (u.Bando == t && u.Viva && u.Tipo == TipoDeUnidad.Obrero) obreros++;
                foreach (var e in d.Edificios) if (e.Bando == t && e.Viva) edificios++;
                sb.Append($" | {(t == TeamId.Player ? "AZUL" : "ROJO")} ch={b.Chatarra} co={b.Combustible} obreros={obreros} ejercito={Ejercito(t)} edificios={edificios} mejoras={b.Hechas.Count} bajas={b.Bajas} recolectado={b.Recolectado}");
            }
            foreach (var i in d.Comandantes) sb.Append($" ataques{(int)i.Bando}={i.Ataques}");
            // Detalle de obras: tipo y avance; "*" si ningun obrero la esta levantando.
            if (balance)
                foreach (var t in new[] { TeamId.Player, TeamId.Enemy })
                {
                    sb.Append("\n    obras ").Append(t == TeamId.Player ? "AZUL:" : "ROJO:");
                    foreach (var e in d.Edificios)
                    {
                        if (e.Bando != t || !e.Viva) continue;
                        sb.Append(' ').Append(e.Tipo);
                        if (e.Listo) continue;
                        var o = d.Unidades.Find(u => u.Viva && u.Obra == e);
                        sb.Append('(').Append(Mathf.RoundToInt(e.Avance * 100f)).Append("%").Append(o == null ? "*" : " a " + Vector3.Distance(o.Posicion, e.Posicion).ToString("0") + "m").Append(')');
                    }
                }
            return sb.ToString();
        }

        IEnumerator Revelado(string nombre, Vector3 foco, float distancia)
        {
            d.RevelarTodo = true; d.ActualizarNiebla();
            yield return Foto(nombre, foco, distancia);
            d.RevelarTodo = false; d.ActualizarNiebla();
        }

        IEnumerator Foto(string nombre, Vector3 foco, float distancia)
        {
            if (!dibuja) yield break;
            c.Foco = foco; c.Distancia = distancia; c.Encuadrar();
            float escala = Time.timeScale;
            SP.Core.RelojDeJuego.PedirEscala(0f);   // la partida no avanza mientras se dibuja
            c.Camara.enabled = true;
            for (int i = 0; i < 4; i++) yield return null;
            c.Hud.Refrescar(true);
            Canvas.ForceUpdateCanvases();
            yield return Guardar(c.Camara, prefijo + nombre);
            c.Camara.enabled = false;
            SP.Core.RelojDeJuego.PedirEscala(escala);
        }

        IEnumerator Guardar(Camera camara, string nombre)
        {
            var pedido = new RenderPipeline.StandardRequest { destination = destino };
            RenderPipeline.SubmitRenderRequest(camara, pedido);
            var img = new Texture2D(1280, 720, TextureFormat.RGB24, false);
            var antes = RenderTexture.active;
            RenderTexture.active = destino;
            img.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
            RenderTexture.active = antes;
            File.WriteAllBytes(Path.Combine(carpeta, nombre + ".png"), img.EncodeToPNG());
            Destroy(img);
            capturas++;
            Anotar("foto " + nombre);
            yield return null;
        }

        IEnumerator Menu()
        {
            DontDestroyOnLoad(gameObject);
            SceneManager.LoadScene("SC_MainMenu");
            for (int i = 0; i < 20; i++) yield return null;
            var raices = SceneManager.GetActiveScene().GetRootGameObjects();
            Camera camara = null;
            foreach (var r in raices) if (camara == null) camara = r.GetComponentInChildren<Camera>();
            if (camara == null) camara = new GameObject("CamaraDeFoto").AddComponent<Camera>();
            Button boton = null;
            foreach (var r in raices)
            {
                foreach (var cv in r.GetComponentsInChildren<Canvas>())
                    if (cv.isRootCanvas && cv.renderMode == RenderMode.ScreenSpaceOverlay) { cv.renderMode = RenderMode.ScreenSpaceCamera; cv.worldCamera = camara; cv.planeDistance = 1f; }
                foreach (var x in r.GetComponentsInChildren<Button>()) if (x.name == MenuRts.NombreDeBoton) boton = x;
            }
            camara.targetTexture = destino;
            for (int i = 0; i < 4; i++) yield return null;
            yield return Guardar(camara, "menu_principal");
            if (boton == null) { Anotar("FALLO: falta el boton RTS en el menu"); errores++; yield break; }
            // Al irse del RTS no puede quedar nada puesto para otros modos (A02-68). La partida termino, o sea que la IA esta pausada.
            Destroy(d);
            yield return null;
            Comprobar(!SP.Ai.AiBrain.IAPausada && !SP.Combat.Projectile.BandosIguales, $"al salir del RTS no queda la IA pausada ({SP.Ai.AiBrain.IAPausada}) ni los bandos iguales ({SP.Combat.Projectile.BandosIguales})");
            boton.onClick.Invoke();
            for (int i = 0; i < 4; i++) yield return null;
            yield return Guardar(camara, "menu_rts");
        }
    }
}
