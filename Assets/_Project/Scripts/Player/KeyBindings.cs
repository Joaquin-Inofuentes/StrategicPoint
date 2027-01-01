using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SP.Player
{
    // Item 208: remapeo de teclas.
    //
    // Las ~35 lecturas de teclado de PlayerInputDriver estaban hardcodeadas
    // (kb.rKey, kb.eKey, ...), asi que la unica forma de cambiar un control
    // era editar codigo. Esta capa mete un nivel de indireccion: el driver
    // pregunta por una ACCION y esta clase resuelve que tecla fisica le
    // corresponde hoy.
    //
    // Por que NO se uso un InputActionAsset de Unity: en este proyecto toda
    // la escena se construye por codigo desde HeadlessTestRunner, y un
    // InputActionAsset es un asset del Editor. Meterlo obligaria a romper
    // esa invariante para una sola funcionalidad. Un diccionario con
    // respaldo en PlayerPrefs da lo mismo sin ese costo.
    //
    // Es estatico a proposito: un campo de componente no sobrevive el
    // domain reload (bug recurrente del proyecto), y ademas lo consultan
    // tanto el driver como la UI de configuracion.
    public static class KeyBindings
    {
        // Los ids son strings estables y NO el nombre de la tecla: si
        // fueran la tecla, remapear romperia la clave de PlayerPrefs.
        public const string Disparar = "disparar";
        public const string Recargar = "recargar";
        public const string Interactuar = "interactuar";
        public const string SubirBajarVehiculo = "vehiculo_entrar_salir";
        public const string Poseer = "poseer";
        public const string CiclarPosesion = "ciclar_posesion";
        public const string CiclarPosesionAtras = "ciclar_posesion_atras";
        public const string PoseerMasCercano = "poseer_cercano";
        public const string AlternarVista = "alternar_vista";
        public const string Controles = "controles";
        public const string Frenar = "frenar";
        // Mantener: muestra las coberturas del piso (las rutas enemigas solo se ven en RTS o con el radial abierto).
        public const string VerTactico = "ver_tactico";
        // Era "camara_vehiculo" (V alternaba primera/tercera persona en el
        // vehiculo) -- ese toggle ya no existe, la vista de vehiculo es
        // siempre 3ra persona. La tecla pasa a ser el golpe de
        // cuchillo ([F] por defecto). Ahora tiene su PROPIO id: reutilizar "camara_vehiculo" hacia que
        // quien habia remapeado esa tecla heredara un cuchillo en una tecla rara.
        public const string AtaqueCuchillo = "ataque_cuchillo";
        // Granada de mano: se MANTIENE para ver la curva y se suelta para lanzar (ronda 7).
        public const string Granada = "granada";
        public const string Recentrar = "recentrar";
        public const string CancelarOrden = "cancelar_orden";
        public const string Reagrupar = "reagrupar";
        public const string Retirada = "retirada";
        public const string CiclarFormacion = "ciclar_formacion";
        public const string SeleccionarHeridos = "seleccionar_heridos";
        public const string SeleccionarMismoTipo = "seleccionar_mismo_tipo";
        public const string MinimapAgrandar = "minimap_agrandar";
        // N ya es SeleccionarMismoTipo: L queda libre y evita que una
        // sola tecla dispare dos acciones sin relacion (elegir unidades
        // del mismo tipo Y ciclar el minimapa) en el mismo frame.
        public const string MinimapCiclarTamano = "minimap_ciclar_tamano";
        public const string FocalizarRts = "focalizar_rts";
        public const string RotarCamaraRts = "rotar_camara_rts";
        // Bug #039: [Espacio] a pie vuelve a ser SALTAR de verdad (el radial queda solo en [Q] mantenido).
        public const string Saltar = "saltar";
        // Marca el instante actual como "bug" en el registro de sesion (ver SesionLog): foto del estado + camara. Tambien [8].
        public const string MarcarBug = "marcar_bug";
        // WP9a (#097): pliega o despliega la lista de los 6 pasos de la operacion bajo el objetivo (la V no se usaba en ningun contexto).
        public const string PlegarPasos = "plegar_pasos";
        // P7 (#120c): [C] cambia de aliado (toque = el mas cercano; mantener = resalta los rombos de todos y al soltar se posee al mas centrado).
        // Las coberturas del piso (VerTactico) pasaron a [T] y la ruta al objetivo (RutaAlObjetivo, mantener) a [I].
        public const string CambiarAliado = "cambiar_aliado";
        public const string VerRuta = "ver_ruta";
        // Fase 4 (A5): agacharse era [Ctrl], y agachado y caminando era Ctrl+W: el navegador cierra la pestaña y no deja anularlo.
        // [X] solo se usaba en la vista tactica (cancelar orden), que nunca se lee junto con esta.
        public const string Agacharse = "agacharse";
        // Vista tactica: [G] mantenida + A / 4..9 / clic derecho (antes Ctrl). La granada es de la vista a pie.
        public static bool ModificadorTactico => Keyboard.current != null && Keyboard.current.gKey.isPressed;

        // Valores de fabrica. Son EXACTAMENTE los que el juego ya usaba, de
        // modo que sin tocar nada el remapeo es invisible.
        static readonly Dictionary<string, Key> defaults = new Dictionary<string, Key>
        {
            { Recargar, Key.R },
            { Interactuar, Key.E },
            // BUG REAL: SubirBajarVehiculo y CancelarOrden (mas abajo)
            // compartian Key.X de fabrica -- dos acciones remapeables
            // distintas atadas a la misma tecla fisica, exactamente lo que
            // los comentarios de mas abajo (N/L, T) dicen evitar a
            // proposito. No se notaba porque hoy se leen en ramas de
            // Update() mutuamente excluyentes (FPS/vehiculo vs RTS), pero
            // KeyBindings.Set/DisplayName siguen mostrando "X" como si
            // estuviera libre para remapear cualquiera de las dos sin
            // pisar a la otra. O esta libre (no tiene default asignado).
            { SubirBajarVehiculo, Key.O },
            { Poseer, Key.None },   // heredada: poseer ahora es del radial; [F] es el cuchillo
            { CiclarPosesion, Key.Q },
            { CiclarPosesionAtras, Key.Z },
            { PoseerMasCercano, Key.None },   // heredada: [C] pasa a ser la vista tactica
            { VerTactico, Key.T },   // era [C]: P7 le dio [C] al cambio de aliado
            { CambiarAliado, Key.C },
            { VerRuta, Key.I },
            { AlternarVista, Key.Tab },
            { Controles, Key.H },
            // Pedido explicito: G -> T. Despues se pidio que [T] mande el
            // vehiculo al punto apuntado DESDE CUALQUIER ASIENTO (tambien el
            // de conductor), y ahi chocaba con el freno: apretar T daba la
            // orden y en el mismo frame la cancelaba por "frenando". El freno
            // pasa a [Espacio] (freno de mano; Espacio solo salta a pie y
            // recentra en RTS, nunca dentro del vehiculo).
            { Frenar, Key.Space },
            { AtaqueCuchillo, Key.F },
            { Granada, Key.G },
            { Recentrar, Key.Space },
            { CancelarOrden, Key.X },
            { Reagrupar, Key.Y },   // Z ya es ciclar-posesion-atras y las dos se leen en RTS
            { Retirada, Key.B },
            { CiclarFormacion, Key.K },
            { SeleccionarHeridos, Key.J },
            { SeleccionarMismoTipo, Key.N },
            { MinimapAgrandar, Key.M },
            { MinimapCiclarTamano, Key.L },
            { FocalizarRts, Key.F },
            { RotarCamaraRts, Key.Backquote },
            { Saltar, Key.Space },
            { MarcarBug, Key.U },
            { PlegarPasos, Key.V },
            { Agacharse, Key.X },
        };

        static Dictionary<string, Key> current;

        // PM2: aviso de que una tecla cambio. Los carteles que nombran teclas (interaccion, tutorial, HUD) se reescriben al
        // recibirlo, asi que reasignar E -> X se ve en pantalla sin reiniciar.
        public static event System.Action Cambio;
        public static int Version { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ReiniciarEventos() { Cambio = null; current = null; Version++; }

        static void Avisar() { Version++; Cambio?.Invoke(); }

        static void EnsureLoaded()
        {
            if (current != null) return;
            current = new Dictionary<string, Key>(defaults);
            foreach (var id in new List<string>(defaults.Keys))
            {
                int saved = PlayerPrefs.GetInt(PrefKey(id), -1);
                if (saved >= 0 && System.Enum.IsDefined(typeof(Key), saved)) current[id] = (Key)saved;
            }
        }

        static string PrefKey(string id) => "sp_bind_" + id;

        public static Key Get(string actionId)
        {
            EnsureLoaded();
            return current.TryGetValue(actionId, out var k) ? k : Key.None;
        }

        public static string Set(string actionId, Key key)
        {
            EnsureLoaded();
            string freedAction = null;
            if (key != Key.None)
            {
                foreach (var other in new List<string>(current.Keys))
                {
                    if (other == actionId) continue;
                    if (current[other] == key)
                    {
                        current[other] = Key.None;
                        PlayerPrefs.SetInt(PrefKey(other), (int)Key.None);
                        freedAction = other;
                        break; 
                    }
                }
            }
            current[actionId] = key;
            PlayerPrefs.SetInt(PrefKey(actionId), (int)key);
            PlayerPrefs.Save();
            Avisar();
            return freedAction;
        }

        public static void ResetToDefaults()
        {
            EnsureLoaded();
            foreach (var kv in defaults)
            {
                current[kv.Key] = kv.Value;
                PlayerPrefs.DeleteKey(PrefKey(kv.Key));
            }
            PlayerPrefs.Save();
            Avisar();
        }

        // Solo para tests: fuerza releer PlayerPrefs en la proxima consulta.
        public static void InvalidateCache() { current = null; Version++; }

        public static IEnumerable<string> AllActions => defaults.Keys;

        // ---- Pulsaciones virtuales (capa tactil, sub38) ----
        // La capa tactil no tiene teclas: aprieta la ACCION. Cada lectura de abajo junta la tecla fisica con esta pulsacion
        // virtual, asi un boton en pantalla hace exactamente lo mismo que la tecla (tocar, mantener, soltar), sin otra rama
        // en el jugador. Quien la usa llama a FijarVirtual una vez por cuadro por accion: los flancos valen hasta la llamada siguiente.
        struct Virtual { public bool Apretada, Bajo, Solto; }
        static readonly Dictionary<string, Virtual> virtuales = new Dictionary<string, Virtual>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ReiniciarVirtuales() { virtuales.Clear(); rotulos.Clear(); }

        public static void FijarVirtual(string actionId, bool apretada)
        {
            virtuales.TryGetValue(actionId, out var v);
            if (!apretada && !v.Apretada && !v.Bajo && !v.Solto) return;
            v.Bajo = apretada && !v.Apretada;
            v.Solto = !apretada && v.Apretada;
            v.Apretada = apretada;
            virtuales[actionId] = v;
        }

        // Con la capa tactil en pantalla los carteles no pueden decir "[E]": no hay teclas. Cada accion que tiene boton lleva su rotulo
        // ("USAR", "GRANADA"...) y Texto()/Etiqueta() lo usan en lugar de la tecla; TeclasEnPantalla reescribe lo que ya esta dibujado.
        static readonly Dictionary<string, string> rotulos = new Dictionary<string, string>();
        public static bool HayRotulos => rotulos.Count > 0;
        public static void FijarRotulos(IEnumerable<KeyValuePair<string, string>> nuevos)
        {
            bool habia = rotulos.Count > 0;
            rotulos.Clear();
            if (nuevos != null) foreach (var kv in nuevos) rotulos[kv.Key] = kv.Value;
            if (habia || rotulos.Count > 0) Avisar();
        }

        public static bool VirtualApretada(string actionId) => virtuales.TryGetValue(actionId, out var v) && v.Apretada;

        // Estado de la accion en este cuadro: tecla fisica (si hay teclado y la accion tiene tecla) o pulsacion virtual.
        static void Leer(string actionId, out bool apretada, out bool bajo, out bool solto)
        {
            apretada = bajo = solto = false;
            var kb = Keyboard.current;
            if (kb != null)
            {
                var key = Get(actionId);
                if (key != Key.None)
                {
                    var control = kb[key];
                    apretada = control.isPressed; bajo = control.wasPressedThisFrame; solto = control.wasReleasedThisFrame;
                }
            }
            if (virtuales.Count > 0 && virtuales.TryGetValue(actionId, out var v))
            {
                apretada |= v.Apretada; bajo |= v.Bajo; solto |= v.Solto;
            }
        }

        // --- Lectura ---
        // El driver llama esto en vez de kb.<x>Key. Si el teclado no existe
        // (batch mode) o la accion no esta mapeada, devuelve false en vez de
        // tirar.
        public static bool WasPressed(string actionId)
        {
            Leer(actionId, out _, out bool bajo, out _);
            return bajo;
        }

        public static bool IsPressed(string actionId)
        {
            Leer(actionId, out bool apretada, out _, out _);
            return apretada;
        }

        // Item 207: mantener contra tocar. Devuelve true una sola vez, al
        // soltar, si la tecla estuvo apretada MENOS de holdSeconds. El
        // "mantener" lo consulta el llamador con IsPressed. Se resuelve al
        // SOLTAR y no al apretar, que es lo unico que permite distinguir
        // los dos gestos sin agregar latencia al camino de "mantener".
        static readonly Dictionary<string, float> pressStart = new Dictionary<string, float>();

        // Sin recarga de dominio una pulsacion registrada en la corrida anterior hacia que IsHeld/HeldSeconds dieran "mantenida" de entrada.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ReiniciarPulsaciones() => pressStart.Clear();

        // El reloj de toques y mantenidas. El grabador de video usa el del juego: cada cuadro le lleva medio segundo real.
        public static bool RelojDelJuego;
        public static float Ahora => RelojDelJuego ? Time.time : Time.unscaledTime;

        public static bool WasTapped(string actionId, float holdSeconds = 0.3f)
        {
            Leer(actionId, out _, out bool bajo, out bool solto);
            if (bajo) pressStart[actionId] = Ahora;

            if (solto && pressStart.TryGetValue(actionId, out float t0))
            {
                pressStart.Remove(actionId);
                return Ahora - t0 < holdSeconds;
            }
            return false;
        }

        public static bool IsHeld(string actionId, float holdSeconds = 0.3f)
        {
            // Registra el inicio de la pulsacion por su cuenta en vez de
            // confiar en que alguien mas haya llamado a WasTapped este
            // frame: pressStart solo se llenaba alla, asi que un llamador
            // que use unicamente IsHeld nunca veia nada. Con el registro
            // aca, cada gesto funciona pidiendo solo lo que le importa.
            Leer(actionId, out bool apretada, out bool bajo, out _);
            if (bajo) pressStart[actionId] = Ahora;
            if (!apretada) return false;
            return pressStart.TryGetValue(actionId, out float t0) && Ahora - t0 >= holdSeconds;
        }

        // A4: cuanto lleva sostenida la tecla ahora mismo, en segundos (0 si
        // no esta apretada). IsHeld solo da el umbral cumplido o no -- esto
        // es lo que necesita un progreso 0-1 (revivir a un caido).
        public static float HeldSeconds(string actionId)
        {
            Leer(actionId, out bool apretada, out bool bajo, out _);
            if (bajo) pressStart[actionId] = Ahora;
            if (!apretada) return 0f;
            return pressStart.TryGetValue(actionId, out float t0) ? Ahora - t0 : 0f;
        }

        // Solo para tests: simula que la tecla se apreto hace 'segundos'.
        // Sin esto no hay forma de probar el gesto de mantener en la suite,
        // que corre sin teclado real (Keyboard.current es null).
        public static void ForzarInicioDePulsacion(string actionId, float segundos)
        {
            pressStart[actionId] = Ahora - segundos;
        }

        public static bool HayPulsacionRegistrada(string actionId, float holdSeconds)
        {
            return pressStart.TryGetValue(actionId, out float t0) && Ahora - t0 >= holdSeconds;
        }

        // Nombre legible para la UI de configuracion y para ControlsTable.
        public static string DisplayName(string actionId)
        {
            var key = Get(actionId);
            return key == Key.None ? "-" : key.ToString().ToUpperInvariant();
        }

        // ---- PM2: etiquetas de teclas para TODO texto en pantalla ----
        // true si alguna accion tiene una tecla distinta de la de fabrica (mientras sea false no hay nada que reescribir en pantalla).
        static int versionHay = -1; static bool hay;
        public static bool HayReasignadas
        {
            get
            {
                if (rotulos.Count > 0) return true;   // con rotulos tactiles hay carteles que reescribir aunque las teclas sean las de fabrica
                if (versionHay == Version) return hay;
                EnsureLoaded();
                hay = false;
                foreach (var kv in defaults) if (!current.TryGetValue(kv.Key, out var k) || k != kv.Value) { hay = true; break; }
                versionHay = Version;
                return hay;
            }
        }

        public static Key PorDefecto(string actionId) => defaults.TryGetValue(actionId, out var k) ? k : Key.None;

        // Nombre corto de una tecla fisica ("E", "TAB", "ESPACIO", "SHIFT"...).
        public static string NombreDeTecla(Key key)
        {
            switch (key)
            {
                case Key.None: return "-";
                case Key.Space: return "ESPACIO";
                case Key.Backquote: return "`";
                case Key.Comma: return ",";
                case Key.Period: return ".";
                case Key.Semicolon: return ";";
                case Key.Minus: return "-";
                case Key.Equals: return "=";
                case Key.Slash: return "/";
                case Key.Backslash: return "\\";
                case Key.Quote: return "'";
                case Key.LeftBracket: return "[";
                case Key.RightBracket: return "]";
                case Key.LeftShift: case Key.RightShift: return "SHIFT";
                case Key.LeftCtrl: case Key.RightCtrl: return "CTRL";
                case Key.LeftAlt: case Key.RightAlt: return "ALT";
                case Key.Escape: return "ESC";
                case Key.Enter: case Key.NumpadEnter: return "ENTER";
                case Key.Tab: return "TAB";
                case Key.UpArrow: return "FLECHA ARRIBA";
                case Key.DownArrow: return "FLECHA ABAJO";
                case Key.LeftArrow: return "FLECHA IZQ.";
                case Key.RightArrow: return "FLECHA DER.";
            }
            string s = key.ToString().ToUpperInvariant();
            if (s.Length == 6 && s.StartsWith("DIGIT")) return s.Substring(5);
            return s;
        }

        // Etiqueta de la tecla VIGENTE de una accion, p. ej. Etiqueta(Interactuar) = "E" (o "X" si el jugador la reasigno).
        public static string Etiqueta(string actionId) => rotulos.Count > 0 && rotulos.TryGetValue(actionId, out var ro) ? ro : NombreDeTecla(Get(actionId));

        // La misma, entre corchetes: "[E]".
        public static string Corchetes(string actionId) => "[" + Etiqueta(actionId) + "]";

        // Los carteles del juego escriben la tecla por defecto entre corchetes ("[E] SUBIR AL TANQUE"). Cada token se mapea a la accion que
        // lo usa; Texto() lo reemplaza por la tecla vigente. Si la accion no tiene tecla, queda el token original.
        static readonly Dictionary<string, string> tokenAAccion = new Dictionary<string, string>
        {
            { "E", Interactuar }, { "F", AtaqueCuchillo }, { "G", Granada }, { "R", Recargar }, { "Q", CiclarPosesion },
            { "C", CambiarAliado }, { "T", VerTactico }, { "TAB", AlternarVista }, { "H", Controles }, { "I", VerRuta }, { "X", CancelarOrden },
            { "O", SubirBajarVehiculo }, { "V", PlegarPasos }, { "U", MarcarBug },
        };
        static readonly System.Text.RegularExpressions.Regex reToken = new System.Text.RegularExpressions.Regex(@"\[(E|F|G|R|Q|C|T|TAB|H|I|X|O|V|U)\]");
        static readonly System.Text.RegularExpressions.Regex reTecla = new System.Text.RegularExpressions.Regex(@"\{tecla:([a-z_]+)\}");

        // Devuelve el texto con las teclas de los corchetes reemplazadas por las vigentes. Tambien acepta "{tecla:interactuar}".
        public static string Texto(string texto)
        {
            if (string.IsNullOrEmpty(texto)) return texto;
            if (texto.IndexOf('[') >= 0)
                texto = reToken.Replace(texto, m =>
                {
                    if (!tokenAAccion.TryGetValue(m.Groups[1].Value, out var accion)) return m.Value;
                    if (rotulos.Count > 0 && rotulos.TryGetValue(accion, out var ro)) return "[" + ro + "]";
                    var k = Get(accion);
                    return k == Key.None ? m.Value : "[" + NombreDeTecla(k) + "]";
                });
            if (texto.IndexOf("{tecla:", System.StringComparison.Ordinal) >= 0)
                texto = reTecla.Replace(texto, m => Etiqueta(m.Groups[1].Value));
            return texto;
        }
    }
}
