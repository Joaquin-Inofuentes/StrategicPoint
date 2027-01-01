using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using SP.Actors;
using SP.CameraSystem;
using SP.Campana;
using SP.Combat;
using SP.Player;
using SP.Tropa;

namespace SP.EditorTools
{
    // TOT-TACTIL-*: la capa de mando tactil (sub38). No hay celular en el banco de pruebas: los dedos se simulan, primero como
    // toques inventados sobre la logica (MandoTactil.Procesar) y despues como eventos de una pantalla tactil virtual del Input System
    // que recorren el camino entero: pantalla -> MandoTactilVista -> MandoTactil -> MandoFps/KeyBindings -> PlayerInputDriver -> soldado.
    // La partida jugada en Play con toques (granada, pausa, cambio de soldado) y las capturas las hace ValidarTactil.
    public static partial class ChecksCoherencia
    {
        // Tamano, densidad (0 = desconocida) y area segura (null = toda la pantalla).
        static readonly (int w, int h, float dpi, Rect? segura)[] TactilPantallas =
        {
            (360, 640, 0f, null), (640, 360, 0f, null), (360, 640, 160f, null), (640, 360, 160f, null),
            (768, 1024, 0f, null), (1024, 768, 132f, null), (768, 1024, 132f, null),
            (1920, 1080, 0f, null), (1080, 1920, 0f, null), (1920, 1080, 96f, null), (1080, 1920, 420f, null), (1920, 1080, 420f, null),
            (2560, 1440, 0f, null), (1440, 2560, 0f, null), (2560, 1440, 109f, null),
            // Con muesca: apaisado con 110 px comidos a cada lado y 60 abajo; vertical con 120 arriba y 90 abajo.
            (2340, 1080, 0f, new Rect(110f, 60f, 2120f, 1020f)), (1080, 2340, 0f, new Rect(0f, 90f, 1080f, 2130f)),
            (844, 390, 0f, new Rect(47f, 21f, 750f, 369f)),
        };

        static void TactilCaja(List<string> f, string donde, string nombre, Rect r, DisposicionTactil d)
        {
            if (r.xMin < d.Segura.xMin - 0.01f || r.xMax > d.Segura.xMax + 0.01f || r.yMin < d.Segura.yMin - 0.01f || r.yMax > d.Segura.yMax + 0.01f)
                f.Add($"{donde}: {nombre} se sale del area segura ({r.xMin:0},{r.yMin:0} a {r.xMax:0},{r.yMax:0})");
            foreach (var (que, hud) in new[] { ("las fichas de la escuadra", d.Fichas), ("el panel del arma", d.Arma), ("el minimapa", d.Minimapa), ("el objetivo", d.Objetivo), ("la mira del centro", d.Mira) })
                if (r.Overlaps(hud)) f.Add($"{donde}: {nombre} tapa {que}");
        }

        [Coherencia("TOT-TACTIL-01 en 18 pantallas (360x640 a 2560x1440, apaisado y vertical, con y sin muesca) ningun control queda fuera, encimado ni bajo 9 mm")]
        static List<string> TactilDisposicion()
        {
            var f = new List<string>();
            foreach (var (w, h, dpi, segura) in TactilPantallas)
            {
                string donde = $"{w}x{h}@{dpi:0}{(segura.HasValue ? " con muesca" : "")}";
                var d = DisposicionTactil.Calcular(w, h, segura ?? new Rect(0, 0, w, h), dpi);
                var cajas = new List<(string, Rect)> { ("stick", d.RectDelStick) };
                for (int i = 0; i < DisposicionTactil.Botones; i++) cajas.Add((((BotonTactil)i).ToString(), d.RectDe((BotonTactil)i)));
                foreach (var (nombre, r) in cajas) TactilCaja(f, donde, nombre, r, d);
                // Encimados: por rectangulos (mas exigente que por circulos).
                for (int a = 0; a < cajas.Count; a++)
                    for (int b = a + 1; b < cajas.Count; b++)
                        if (cajas[a].Item2.Overlaps(cajas[b].Item2)) f.Add($"{donde}: {cajas[a].Item1} y {cajas[b].Item1} se enciman");
                // Tamano de toque: 9 mm con la densidad informada (o la supuesta de un telefono de 62 mm de ancho).
                if (!d.CumpleTamanoMinimo) f.Add($"{donde}: los botones no llegan a 9 mm");
                for (int i = 0; i < DisposicionTactil.Botones; i++)
                {
                    float mm = 2f * d.Radio[i] / d.PixelesPorMm;
                    if (mm < DisposicionTactil.MilimetrosMinimos - 0.05f) f.Add($"{donde}: {(BotonTactil)i} mide {mm:0.0} mm");
                }
                // La zona del stick no puede tragarse botones de la derecha ni dejar al stick en reposo afuera.
                if (!d.ZonaStick.Contains(d.StickCentro)) f.Add($"{donde}: el stick en reposo queda fuera de su zona");
                foreach (var b in new[] { BotonTactil.Disparar, BotonTactil.Apuntar, BotonTactil.Recargar, BotonTactil.Saltar, BotonTactil.Interactuar, BotonTactil.Granada, BotonTactil.Cuchillo, BotonTactil.CambiarArma })
                    if (d.ZonaStick.Overlaps(d.RectDe(b))) f.Add($"{donde}: la zona del stick llega hasta {b}");
                // Tiene que quedar pantalla libre para girar la camara: al menos un cuarto del area segura sin controles ni zona de stick.
                float ocupado = d.ZonaStick.width * Mathf.Max(0f, d.ZonaStick.yMax - d.Segura.yMin);
                for (int i = 0; i < DisposicionTactil.Botones; i++) ocupado += 4f * d.Radio[i] * d.Radio[i];
                if (ocupado > 0.75f * d.Segura.width * d.Segura.height) f.Add($"{donde}: los controles ocupan {ocupado / (d.Segura.width * d.Segura.height):P0} de la pantalla");
            }
            return f;
        }

        // Un punto del lado derecho donde no hay ningun boton ni zona de stick: ahi el dedo gira la camara.
        static Vector2 TactilPuntoLibre(DisposicionTactil d)
        {
            for (float y = 0.9f; y > 0.2f; y -= 0.05f)
                for (float x = 0.9f; x > 0.1f; x -= 0.05f)
                {
                    var p = new Vector2(d.Segura.xMin + d.Segura.width * x, d.Alto * y);
                    if (d.ZonaStick.Contains(p)) continue;
                    bool libre = true;
                    for (int i = 0; i < DisposicionTactil.Botones && libre; i++) if ((p - d.Centro[i]).magnitude < d.Radio[i] * 1.6f) libre = false;
                    if (libre) return p;
                }
            return new Vector2(d.Ancho * 0.5f, d.Alto * 0.5f);
        }

        static void TactilLimpiar()
        {
            MandoTactil.Reiniciar();
            foreach (var a in new[] { KeyBindings.Recargar, KeyBindings.Granada, KeyBindings.AtaqueCuchillo, KeyBindings.CambiarAliado, KeyBindings.Interactuar, KeyBindings.Saltar })
            { KeyBindings.FijarVirtual(a, false); KeyBindings.FijarVirtual(a, false); }
        }

        [Coherencia("TOT-TACTIL-02 multitoque: tres dedos a la vez mueven, giran y disparan sin pisarse; zona muerta, correr en el borde y un toque sobre la interfaz no gira")]
        static List<string> TactilMultitoque()
        {
            var f = new List<string>();
            TactilLimpiar();
            try
            {
                foreach (var (w, h) in new[] { (1280, 720), (360, 640), (640, 360), (768, 1024) })
                {
                    var d = DisposicionTactil.Calcular(w, h, new Rect(0, 0, w, h), 0f);
                    string donde = $"{w}x{h}";
                    MandoTactil.Soltar(); MandoTactil.Activo = true;
                    var libre = TactilPuntoLibre(d);
                    Vector2 stick = d.StickCentro, fuego = d.Centro[(int)BotonTactil.Disparar];
                    var dedos = new List<ToqueTactil> { new ToqueTactil(1, stick), new ToqueTactil(2, libre), new ToqueTactil(3, fuego) };
                    MandoTactil.Procesar(dedos, d);
                    if (MandoFps.Mover != Vector2.zero) f.Add($"{donde}: apoyar el dedo sin mover ya mueve");
                    if (MandoFps.MirarGrados != Vector2.zero) f.Add($"{donde}: apoyar el dedo sin arrastrar ya gira");
                    if (!MandoFps.Disparar) f.Add($"{donde}: el tercer dedo sobre FUEGO no dispara");
                    // Los tres se mueven en el mismo cuadro: stick arriba a la derecha, camara a la izquierda y abajo.
                    dedos[0] = new ToqueTactil(1, stick + new Vector2(0.5f, 0.5f) * d.StickRadio);
                    dedos[1] = new ToqueTactil(2, libre + new Vector2(-6f, -3f) * d.PixelesPorMm);
                    MandoTactil.Procesar(dedos, d);
                    var mv = MandoFps.Mover; var gi = MandoFps.MirarGrados;
                    if (!(mv.x > 0.3f && mv.y > 0.3f)) f.Add($"{donde}: el stick a 45 grados da {mv}");
                    if (!(gi.x < -10f && gi.y < -5f)) f.Add($"{donde}: arrastrar 6 mm a la izquierda y 3 abajo gira {gi} grados");
                    if (Mathf.Abs(gi.x + 6f * MandoTactil.GradosPorMm) > 0.5f) f.Add($"{donde}: 6 mm no dan {6f * MandoTactil.GradosPorMm:0.0} grados sino {gi.x:0.0}");
                    if (!MandoFps.Disparar) f.Add($"{donde}: moviendo y girando se corta el disparo");
                    // Sin mover los dedos no hay mas giro (es un arrastre, no una velocidad) y el stick sigue.
                    MandoTactil.Procesar(dedos, d);
                    if (MandoFps.MirarGrados != Vector2.zero) f.Add($"{donde}: con el dedo quieto la camara sigue girando");
                    if (MandoFps.Mover == Vector2.zero) f.Add($"{donde}: con el dedo quieto el stick se suelta");
                    // Se levanta el dedo de la camara: los otros dos siguen.
                    dedos.RemoveAt(1);
                    MandoTactil.Procesar(dedos, d);
                    if (MandoFps.Mover == Vector2.zero || !MandoFps.Disparar) f.Add($"{donde}: levantar un dedo suelta a los otros");
                    // Zona muerta y correr.
                    dedos[0] = new ToqueTactil(1, stick + new Vector2(0f, 0.1f) * d.StickRadio);
                    MandoTactil.Procesar(dedos, d);
                    if (MandoFps.Mover != Vector2.zero) f.Add($"{donde}: un 10 % de stick (zona muerta) mueve {MandoFps.Mover}");
                    if (MandoFps.Correr) f.Add($"{donde}: corre con el stick casi quieto");
                    dedos[0] = new ToqueTactil(1, stick + new Vector2(0f, 3f) * d.StickRadio);
                    MandoTactil.Procesar(dedos, d);
                    if (Mathf.Abs(MandoFps.Mover.magnitude - 1f) > 0.01f) f.Add($"{donde}: el stick pasado del borde da {MandoFps.Mover.magnitude:0.00}");
                    if (!MandoFps.Correr) f.Add($"{donde}: el stick a fondo hacia adelante no corre");
                    dedos[0] = new ToqueTactil(1, stick + new Vector2(0f, -3f) * d.StickRadio);
                    MandoTactil.Procesar(dedos, d);
                    if (MandoFps.Correr) f.Add($"{donde}: corre hacia atras");
                    // Arrastrar desde FUEGO tambien apunta (el pulgar que dispara sigue girando).
                    dedos[1] = new ToqueTactil(3, fuego + new Vector2(4f, 0f) * d.PixelesPorMm);
                    MandoTactil.Procesar(dedos, d);
                    if (!(MandoFps.MirarGrados.x > 5f) || !MandoFps.Disparar) f.Add($"{donde}: arrastrar desde FUEGO no gira o corta el disparo");
                    // Todo arriba: nada queda apretado.
                    dedos.Clear();
                    MandoTactil.Procesar(dedos, d);
                    if (MandoFps.Mover != Vector2.zero || MandoFps.Disparar || MandoFps.MirarGrados != Vector2.zero || MandoTactil.DedosActivos != 0) f.Add($"{donde}: sin dedos queda algo apretado");
                    // Un toque que empieza sobre un boton de la interfaz del juego no gira ni mueve, aunque despues se arrastre.
                    dedos.Add(new ToqueTactil(9, libre));
                    MandoTactil.Procesar(dedos, d, p => true);
                    dedos[0] = new ToqueTactil(9, libre + new Vector2(30f, 30f) * d.PixelesPorMm);
                    MandoTactil.Procesar(dedos, d, p => false);
                    if (MandoFps.MirarGrados != Vector2.zero || MandoFps.Mover != Vector2.zero) f.Add($"{donde}: un toque nacido sobre la interfaz gira la camara");
                    dedos.Clear(); MandoTactil.Procesar(dedos, d);
                    // Un segundo dedo en la zona del stick no le roba el stick al primero: gira.
                    dedos.Add(new ToqueTactil(1, stick)); MandoTactil.Procesar(dedos, d);
                    dedos.Add(new ToqueTactil(2, stick + new Vector2(0f, d.StickRadio * 0.5f))); MandoTactil.Procesar(dedos, d);
                    dedos[1] = new ToqueTactil(2, stick + new Vector2(5f * d.PixelesPorMm, d.StickRadio * 0.5f)); MandoTactil.Procesar(dedos, d);
                    if (MandoFps.Mover != Vector2.zero || !(MandoFps.MirarGrados.x > 5f)) f.Add($"{donde}: un segundo dedo en la zona del stick mueve el stick del primero");
                    dedos.Clear(); MandoTactil.Procesar(dedos, d);
                    // Apagada, la capa no deja pasar nada.
                    dedos.Add(new ToqueTactil(1, stick + Vector2.up * d.StickRadio)); dedos.Add(new ToqueTactil(3, fuego));
                    MandoTactil.Procesar(dedos, d);
                    MandoTactil.Activo = false;
                    if (MandoFps.Mover != Vector2.zero || MandoFps.Disparar || MandoFps.Correr) f.Add($"{donde}: con la capa apagada sigue entrando el toque");
                    MandoTactil.Soltar();
                }
            }
            finally { TactilLimpiar(); }
            return f;
        }

        [Coherencia("TOT-TACTIL-03 cada boton hace lo suyo por el camino del mando (MandoFps) o de las teclas (KeyBindings): flancos de un cuadro, mantener, alternar")]
        static List<string> TactilBotones()
        {
            var f = new List<string>();
            TactilLimpiar();
            try
            {
                foreach (var (w, h) in new[] { (640, 360), (360, 640), (1920, 1080) })
                {
                    var d = DisposicionTactil.Calcular(w, h, new Rect(0, 0, w, h), 0f);
                    string donde = $"{w}x{h}";
                    MandoTactil.Soltar(); MandoTactil.Activo = true;
                    var dedos = new List<ToqueTactil>();
                    void Apretar(BotonTactil b) { dedos.Clear(); dedos.Add(new ToqueTactil(40 + (int)b, d.Centro[(int)b])); MandoTactil.Procesar(dedos, d); }
                    void Seguir() => MandoTactil.Procesar(dedos, d);
                    void Levantar() { dedos.Clear(); MandoTactil.Procesar(dedos, d); }

                    // Camino del mando.
                    Apretar(BotonTactil.Disparar);
                    if (!MandoFps.Disparar) f.Add($"{donde}: FUEGO no dispara");
                    Levantar();
                    if (MandoFps.Disparar) f.Add($"{donde}: FUEGO queda apretado al soltar");

                    Apretar(BotonTactil.Apuntar); bool a1 = MandoFps.Apuntar; Seguir(); bool a2 = MandoFps.Apuntar; Levantar(); bool a3 = MandoFps.Apuntar;
                    Apretar(BotonTactil.Apuntar); bool a4 = MandoFps.Apuntar; Levantar();
                    if (!a1 || !a2 || !a3 || a4) f.Add($"{donde}: MIRA no alterna (da {a1},{a2},{a3},{a4}; va si,si,si,no)");

                    Apretar(BotonTactil.Agachar); bool g1 = MandoFps.Agachar; Levantar(); bool g2 = MandoFps.Agachar; Apretar(BotonTactil.Agachar); bool g3 = MandoFps.Agachar; Levantar();
                    if (!g1 || !g2 || g3) f.Add($"{donde}: AGACHAR no alterna");
                    if (MandoFps.AgacharDelMando) f.Add($"{donde}: AGACHAR tactil pide la habilidad especial del mando");

                    Apretar(BotonTactil.CambiarArma); bool c1 = MandoFps.ArmaSiguiente; Seguir(); bool c2 = MandoFps.ArmaSiguiente; Levantar();
                    if (!c1 || c2) f.Add($"{donde}: ARMA no es un pulso de un cuadro ({c1},{c2})");
                    if (MandoFps.ArmaAnterior) f.Add($"{donde}: ARMA dispara tambien el arma anterior");

                    Apretar(BotonTactil.Pausa); bool p1 = MandoFps.Pausa; Seguir(); bool p2 = MandoFps.Pausa; Levantar();
                    if (!p1 || p2) f.Add($"{donde}: PAUSA no es un pulso de un cuadro ({p1},{p2})");

                    // Camino de las teclas: bajar un cuadro, mantener, soltar.
                    foreach (var (boton, accion) in new[] { (BotonTactil.Recargar, KeyBindings.Recargar), (BotonTactil.Granada, KeyBindings.Granada), (BotonTactil.Cuchillo, KeyBindings.AtaqueCuchillo),
                                 (BotonTactil.CambiarSoldado, KeyBindings.CambiarAliado), (BotonTactil.Interactuar, KeyBindings.Interactuar), (BotonTactil.Saltar, KeyBindings.Saltar) })
                    {
                        if (KeyBindings.IsPressed(accion) || KeyBindings.WasPressed(accion)) f.Add($"{donde}: {accion} ya figura apretada antes de tocar");
                        Apretar(boton);
                        bool bajo = KeyBindings.WasPressed(accion), apretada = KeyBindings.IsPressed(accion);
                        Seguir();
                        bool bajo2 = KeyBindings.WasPressed(accion), apretada2 = KeyBindings.IsPressed(accion);
                        Levantar();
                        bool apretada3 = KeyBindings.IsPressed(accion);
                        if (!bajo || !apretada) f.Add($"{donde}: {boton} no apreta {accion}");
                        if (bajo2) f.Add($"{donde}: {boton} repite el flanco de {accion} en el segundo cuadro");
                        if (!apretada2) f.Add($"{donde}: {boton} no se mantiene");
                        if (apretada3) f.Add($"{donde}: {boton} queda apretado al soltar");
                        // Los demas no se enteran.
                        foreach (var otra in new[] { KeyBindings.Recargar, KeyBindings.Granada, KeyBindings.AtaqueCuchillo, KeyBindings.CambiarAliado, KeyBindings.Interactuar, KeyBindings.Saltar })
                            if (otra != accion && KeyBindings.VirtualApretada(otra)) f.Add($"{donde}: {boton} tambien apreta {otra}");
                        Levantar();
                    }

                    // Tocar contra mantener (USAR: un toque interactua, mantener es la habilidad): se resuelve igual que con la tecla.
                    Apretar(BotonTactil.Interactuar); KeyBindings.WasTapped(KeyBindings.Interactuar, 5f);
                    Levantar(); bool toque = KeyBindings.WasTapped(KeyBindings.Interactuar, 5f);
                    if (!toque) f.Add($"{donde}: un toque corto de USAR no cuenta como toque");
                    Apretar(BotonTactil.Interactuar); KeyBindings.IsHeld(KeyBindings.Interactuar, 0.3f);
                    KeyBindings.ForzarInicioDePulsacion(KeyBindings.Interactuar, 1f); Seguir();
                    if (!KeyBindings.IsHeld(KeyBindings.Interactuar, 0.3f)) f.Add($"{donde}: USAR mantenido 1 s no cuenta como mantener");
                    if (KeyBindings.HeldSeconds(KeyBindings.Interactuar) < 0.9f) f.Add($"{donde}: USAR mantenido no informa los segundos");
                    Levantar(); KeyBindings.WasTapped(KeyBindings.Interactuar, 0.3f);

                    // Los carteles nombran el boton, no la tecla, mientras la capa esta; al apagarla vuelven a la tecla.
                    string cartel = "[E] ABRIR · SOLTA [G] PARA LANZAR · [F] CUCHILLO · [R] · [C] · [TAB] VISTA";
                    string tactil = KeyBindings.Texto(cartel);
                    if (tactil != "[USAR] ABRIR · SOLTA [GRANADA] PARA LANZAR · [CUCHILLO] CUCHILLO · [RECARGA] · [SOLDADO] · [VISTA] VISTA") f.Add($"{donde}: con la capa los carteles dicen '{tactil}'");
                    if (!KeyBindings.HayReasignadas) f.Add($"{donde}: con la capa nadie reescribe los carteles ya dibujados");
                    MandoTactil.Activo = false;
                    if (KeyBindings.Texto(cartel) != cartel || KeyBindings.HayRotulos) f.Add($"{donde}: al apagar la capa los carteles no vuelven a las teclas");
                    MandoTactil.Activo = true;

                    // En un vehiculo solo existen USAR y PAUSA: FUEGO no se puede apretar y el dedo gira.
                    dedos.Clear(); dedos.Add(new ToqueTactil(77, d.Centro[(int)BotonTactil.Disparar]));
                    MandoTactil.Procesar(dedos, d, null, (1 << (int)BotonTactil.Interactuar) | (1 << (int)BotonTactil.Pausa));
                    if (MandoFps.Disparar) f.Add($"{donde}: en el vehiculo FUEGO sigue existiendo");
                    Levantar();
                    MandoTactil.Soltar();
                }
            }
            finally { TactilLimpiar(); }
            return f;
        }

        // ------------------------------------------------------------ camino entero con una pantalla tactil virtual
        static readonly MethodInfo tactilUpdateDelMando = typeof(PlayerInputDriver).GetMethod("Update", BindingFlags.Instance | BindingFlags.NonPublic);

        static void TactilDedo(Touchscreen ts, int id, Vector2 pos, UnityEngine.InputSystem.TouchPhase fase)
        {
            InputSystem.QueueStateEvent(ts, new TouchState { touchId = id, phase = fase, position = pos });
        }

        [Coherencia("TOT-TACTIL-04 camino entero con una pantalla tactil virtual y el Update del jugador: el stick lo hace caminar y correr, el arrastre gira la camara, FUEGO llega al gatillo, MIRA hace zoom, AGACHAR agacha y ARMA cambia de arma")]
        static List<string> TactilCaminoEntero()
        {
            var f = new List<string>();
            TactilLimpiar();
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Sesion_Reiniciar();
            Touchscreen ts = null; Keyboard kb = null; bool kbPropio = false;
            MandoTactilVista vista = null;
            try
            {
                var sistemas = SistemasDeCampana.Poner(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
                if (sistemas == null || sistemas.Mando == null) { f.Add("no se pudieron poner los sistemas de campana"); return f; }
                var drv = sistemas.Mando;
                var piso = GameObject.CreatePrimitive(PrimitiveType.Cube); piso.name = "PisoTactil"; piso.transform.localScale = new Vector3(80f, 0.2f, 80f); piso.transform.position = new Vector3(0f, -0.1f, 0f);
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/P_Soldier_Ally.prefab");
                var s = FabricaDeSoldados.Crear(new PedidoDeSoldado { Prefab = prefab, Nombre = "Soldado_Tactil", Bando = TeamId.Player, Clase = ClaseDeTropa.Asalto, Vida = 100, Punto = Vector3.zero, Rumbo = Quaternion.identity, RadioDeMalla = 1f });
                if (s == null) { f.Add("no se pudo crear el soldado"); return f; }
                drv.Brain.Registrar();
                drv.Registrar();
                drv.Brain.Possess(s);
                if (drv.Brain.Current != s) { f.Add("no se pudo poseer al soldado"); return f; }
                if (drv.Rig.Mode != ControlMode.Fps) drv.Rig.SetMode(ControlMode.Fps);
                kb = Keyboard.current;
                if (kb == null) { kb = InputSystem.AddDevice<Keyboard>("TecladoDePruebaTactil"); kbPropio = true; }
                ts = InputSystem.AddDevice<Touchscreen>("PantallaDePruebaTactil");
                vista = MandoTactilVista.Asegurar();
                MandoTactilVista.Forzar = true;
                vista.Paso();
                if (!MandoTactil.Activo || !vista.Visible) { f.Add("con un soldado poseido a pie la capa no aparece"); return f; }
                var d = vista.Redisponer();

                void Cuadro()
                {
                    try { InputSystem.Update(); } catch { }
                    vista.Paso();
                    tactilUpdateDelMando.Invoke(drv, null);
                }

                // 1. Stick hacia adelante: el soldado avanza sobre su frente.
                var p0 = s.transform.position; var frente = s.transform.forward;
                TactilDedo(ts, 1, d.StickCentro, UnityEngine.InputSystem.TouchPhase.Began); Cuadro();
                if (ts.touches[0].touchId.ReadValue() != 1) { f.Add("la pantalla tactil virtual no recibe el toque (sin esto la prueba no vale)"); return f; }
                for (int i = 0; i < 30; i++) { TactilDedo(ts, 1, d.StickCentro + Vector2.up * d.StickRadio * 0.7f, UnityEngine.InputSystem.TouchPhase.Moved); Cuadro(); }
                float avance = Vector3.Dot(s.transform.position - p0, frente), costado = Mathf.Abs(Vector3.Dot(s.transform.position - p0, s.transform.right));
                // En lote el reloj del editor puede estar en cero (el soldado se mueve velocidad x tiempo): ahi se mira lo que el mando del
                // jugador decidio con ese stick (camina; en el borde y hacia adelante, corre). Los metros de verdad los mide ValidarTactil en Play.
                bool camina = (bool)typeof(CameraRig).GetField("walking", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(drv.Rig);
                if (!camina) f.Add("stick adelante: el mando del jugador no lo toma como caminar");
                if (s.Motor.Corriendo) f.Add("stick al 70 %: corre sin llegar al borde");
                if (Time.deltaTime > 0f && (!(avance > 0.05f) || costado > avance * 0.2f)) f.Add($"stick adelante: avanzo {avance:0.000} m y se corrio {costado:0.000} m de costado");
                TactilDedo(ts, 1, d.StickCentro + Vector2.up * d.StickRadio * 1.5f, UnityEngine.InputSystem.TouchPhase.Moved); Cuadro();
                if (!s.Motor.Corriendo) f.Add("stick a fondo hacia adelante: no corre");
                TactilDedo(ts, 1, d.StickCentro + Vector2.right * d.StickRadio * 1.5f, UnityEngine.InputSystem.TouchPhase.Moved); Cuadro();
                if (s.Motor.Corriendo) f.Add("stick a fondo de costado: corre (solo se corre hacia adelante)");
                // 2. Sin soltar el stick, otro dedo arrastra a la derecha y arriba: gira el cuerpo y sube la vista.
                float yaw0 = s.transform.eulerAngles.y, pitch0 = drv.Rig.Pitch;
                var libre = TactilPuntoLibre(d);
                TactilDedo(ts, 2, libre, UnityEngine.InputSystem.TouchPhase.Began); Cuadro();
                TactilDedo(ts, 2, libre + new Vector2(8f, 4f) * d.PixelesPorMm, UnityEngine.InputSystem.TouchPhase.Moved); Cuadro();
                float giro = Mathf.DeltaAngle(yaw0, s.transform.eulerAngles.y), subida = drv.Rig.Pitch - pitch0;
                float esperado = 8f * MandoTactil.GradosPorMm * (drv.LookSensitivity / 0.15f);
                if (Mathf.Abs(giro - esperado) > esperado * 0.1f) f.Add($"arrastrar 8 mm gira {giro:0.0} grados (va {esperado:0.0})");
                if (Mathf.Abs(subida) < 1f) f.Add($"arrastrar 4 mm hacia arriba no inclina la vista ({subida:0.00})");
                if (!MandoTactil.StickEnUso) f.Add("girar suelta el stick");
                // 3. Un tercer dedo en FUEGO: se gastan balas mientras se mueve y gira.
                int balas0 = s.Weapon.CurrentAmmo;
                TactilDedo(ts, 3, d.Centro[(int)BotonTactil.Disparar], UnityEngine.InputSystem.TouchPhase.Began);
                for (int i = 0; i < 12; i++) Cuadro();
                if (!MandoFps.Disparar) f.Add("con tres dedos, FUEGO no llega a MandoFps");
                if (Application.isPlaying && s.Weapon.CurrentAmmo >= balas0) f.Add("FUEGO no gasto balas");
                TactilDedo(ts, 3, d.Centro[(int)BotonTactil.Disparar], UnityEngine.InputSystem.TouchPhase.Ended);
                TactilDedo(ts, 2, libre, UnityEngine.InputSystem.TouchPhase.Ended);
                TactilDedo(ts, 1, d.StickCentro, UnityEngine.InputSystem.TouchPhase.Ended); Cuadro();
                if (MandoTactil.DedosActivos != 0) f.Add($"al levantar los tres dedos quedan {MandoTactil.DedosActivos} con dueno");
                var p1 = s.transform.position; Cuadro(); Cuadro();
                if ((s.transform.position - p1).magnitude > 0.001f) f.Add("sin dedos el soldado sigue caminando");
                // 4. MIRA (alterna): zoom de mirilla.
                TactilDedo(ts, 4, d.Centro[(int)BotonTactil.Apuntar], UnityEngine.InputSystem.TouchPhase.Began); Cuadro();
                TactilDedo(ts, 4, d.Centro[(int)BotonTactil.Apuntar], UnityEngine.InputSystem.TouchPhase.Ended); Cuadro(); Cuadro();
                if (!drv.Rig.EstaConZoom) f.Add("MIRA no hace zoom");
                TactilDedo(ts, 5, d.Centro[(int)BotonTactil.Apuntar], UnityEngine.InputSystem.TouchPhase.Began); Cuadro();
                TactilDedo(ts, 5, d.Centro[(int)BotonTactil.Apuntar], UnityEngine.InputSystem.TouchPhase.Ended); Cuadro(); Cuadro();
                if (drv.Rig.EstaConZoom) f.Add("un segundo toque de MIRA no saca el zoom");
                // 5. AGACHAR (alterna).
                TactilDedo(ts, 6, d.Centro[(int)BotonTactil.Agachar], UnityEngine.InputSystem.TouchPhase.Began); Cuadro();
                TactilDedo(ts, 6, d.Centro[(int)BotonTactil.Agachar], UnityEngine.InputSystem.TouchPhase.Ended); Cuadro(); Cuadro();
                if (!s.Motor.IsCrouching) f.Add("AGACHAR no agacha");
                TactilDedo(ts, 7, d.Centro[(int)BotonTactil.Agachar], UnityEngine.InputSystem.TouchPhase.Began); Cuadro();
                TactilDedo(ts, 7, d.Centro[(int)BotonTactil.Agachar], UnityEngine.InputSystem.TouchPhase.Ended); Cuadro(); Cuadro();
                if (s.Motor.IsCrouching) f.Add("un segundo toque de AGACHAR no lo levanta");
                // 6. ARMA: pasa a la siguiente del equipo.
                var arma0 = s.Weapon.CurrentWeaponKind;
                TactilDedo(ts, 8, d.Centro[(int)BotonTactil.CambiarArma], UnityEngine.InputSystem.TouchPhase.Began); Cuadro();
                TactilDedo(ts, 8, d.Centro[(int)BotonTactil.CambiarArma], UnityEngine.InputSystem.TouchPhase.Ended); Cuadro();
                if (s.Weapon.CurrentWeaponKind == arma0) f.Add($"ARMA no cambia de arma (sigue {arma0})");
                // 7. Un toque mas corto que un cuadro (baja y sube entre dos lecturas) igual cuenta.
                var arma1 = s.Weapon.CurrentWeaponKind;
                TactilDedo(ts, 9, d.Centro[(int)BotonTactil.CambiarArma], UnityEngine.InputSystem.TouchPhase.Began);
                TactilDedo(ts, 9, d.Centro[(int)BotonTactil.CambiarArma], UnityEngine.InputSystem.TouchPhase.Ended); Cuadro(); Cuadro();
                if (s.Weapon.CurrentWeaponKind == arma1) f.Add("un toque mas corto que un cuadro se pierde");
                // 8. Con el mando del jugador apagado (cinematica, fin de partida) la capa se apaga y suelta todo.
                drv.enabled = false;
                TactilDedo(ts, 10, d.Centro[(int)BotonTactil.Disparar], UnityEngine.InputSystem.TouchPhase.Began);
                try { InputSystem.Update(); } catch { }
                vista.Paso();
                if (MandoTactil.Activo || vista.Visible || MandoFps.Disparar) f.Add("con el mando del jugador apagado la capa sigue en pantalla o dispara");
            }
            finally
            {
                MandoTactilVista.Forzar = false;
                PlayerInputDriver.ReiniciarActivo(); PlayerBrain.ReiniciarActivo();
                if (vista != null) Object.DestroyImmediate(vista.gameObject);
                if (ts != null) InputSystem.RemoveDevice(ts);
                if (kbPropio && kb != null) InputSystem.RemoveDevice(kb);
                TactilLimpiar();
                Sesion_Reiniciar();
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            }
            return f;
        }

        static void Sesion_Reiniciar() { SP.Red.Sesion.Reiniciar(); SP.Core.ActorRegistry.Clear(); }
    }
}
