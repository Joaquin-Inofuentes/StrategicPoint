using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace SP.Player
{
    // Donde va un boton del perfil: en el lugar de uno de a pie (misma grilla), en la fila de arriba (de derecha a izquierda desde la
    // pausa) o el de SELECCIONAR, abajo a la izquierda.
    public enum LugarTactil { Disparar, Apuntar, Recargar, CambiarArma, Granada, Cuchillo, CambiarSoldado, Interactuar, Saltar, Agachar, Pausa, Fila, Seleccionar }

    public struct BotonDePerfil
    {
        public string Rotulo;
        public LugarTactil Lugar;
        public Func<Key> Tecla;          // la tecla que publica (puede ser la reasignada)
        public MouseButton? Raton;       // o el boton del mouse
        public bool Arrastra;            // arrastrar desde el boton mueve el puntero (elegir en el radial sin levantar el dedo)
        public static BotonDePerfil T(string r, LugarTactil l, Key k) => new BotonDePerfil { Rotulo = r, Lugar = l, Tecla = () => k };
        public static BotonDePerfil A(string r, LugarTactil l, string accion) => new BotonDePerfil { Rotulo = r, Lugar = l, Tecla = () => KeyBindings.Get(accion) };
        public static BotonDePerfil R(LugarTactil l) { var b = A("ÓRDENES", l, KeyBindings.CiclarPosesion); b.Arrastra = true; return b; }
        public static BotonDePerfil Con(string r, LugarTactil l, Key k, MouseButton b) => new BotonDePerfil { Rotulo = r, Lugar = l, Tecla = () => k, Raton = b };
        public static BotonDePerfil M(string r, LugarTactil l, MouseButton b) => new BotonDePerfil { Rotulo = r, Lugar = l, Raton = b };
    }

    // Que controles tactiles tiene cada modo: SOLO datos. Un modo nuevo agrega una entrada aca y llama a PerfilTactil.Usar(this, id).
    public sealed class PerfilTactil
    {
        public string Id;
        public bool Stick;        // el stick izquierdo publica W A S D
        public bool Mirar;        // arrastrar gira la camara (movimiento del mouse)
        public bool Gestos;       // vista desde arriba: toque = orden, arrastre = camara, dos dedos = zoom, SELECCIONAR = cuadro
        public bool PanConTeclas; // el arrastre mueve la camara con W A S D (vista tactica); si no, con el boton del medio (Estrategia)
        public bool ToqueIzquierdo; // el toque es clic izquierdo (menus en el mundo)
        public float PisoDeSeleccionar, BajarFila;   // en fraccion del alto y en diametros: para no tapar el HUD del modo
        public MouseButton Arrastre = MouseButton.Middle;   // el boton con que el arrastre mueve la camara
        public BotonDePerfil[] Botones = new BotonDePerfil[0];

        const LugarTactil F = LugarTactil.Fila;
        static BotonDePerfil T(string r, LugarTactil l, Key k) => BotonDePerfil.T(r, l, k);
        static BotonDePerfil M(string r, LugarTactil l, MouseButton b) => BotonDePerfil.M(r, l, b);
        static BotonDePerfil A(string r, LugarTactil l, string a) => BotonDePerfil.A(r, l, a);

        static PerfilTactil Arma(string id, params BotonDePerfil[] propios)
        {
            var b = new List<BotonDePerfil>
            {
                M("FUEGO", LugarTactil.Disparar, MouseButton.Left), T("PAUSA", LugarTactil.Pausa, Key.Escape),
            };
            b.AddRange(propios);
            return new PerfilTactil { Id = id, Stick = true, Mirar = true, Botones = b.ToArray() };
        }

        static readonly Dictionary<string, PerfilTactil> tabla = new Dictionary<string, PerfilTactil>();
        static Dictionary<string, PerfilTactil> Tabla
        {
            get
            {
                if (tabla.Count > 0) return tabla;
                var lista = new[]
                {
                    // Campana a pie: se suman a los botones de MandoTactil.
                    new PerfilTactil { Id = "pie", Botones = new[] { A("VISTA", F, KeyBindings.AlternarVista), BotonDePerfil.R(F),
                        BotonDePerfil.Con("ELEGIR", F, Key.LeftShift, MouseButton.Right), M("ENVIAR", F, MouseButton.Right), A("COBERTURAS", F, KeyBindings.VerTactico) } },
                    // Lo que solo pide el tutorial completo.
                    new PerfilTactil { Id = "tutorial", Botones = new[] { T("DIOS", F, Key.F4) } },
                    // Campana en vehiculo: manejar sale del stick (MandoFps); aca va todo lo demas.
                    new PerfilTactil
                    {
                        Id = "vehiculo",
                        Botones = new[]
                        {
                            M("FUEGO", LugarTactil.Disparar, MouseButton.Left), M("MIRA", LugarTactil.Apuntar, MouseButton.Right),
                            A("MUNICIÓN", LugarTactil.Recargar, KeyBindings.Recargar), A("FRENO", LugarTactil.Granada, KeyBindings.Frenar),
                            T("MANEJAR", LugarTactil.Cuchillo, Key.Digit1), T("CAÑÓN", LugarTactil.CambiarSoldado, Key.Digit2), T("METRALLA", LugarTactil.Agachar, Key.Digit3), T("PASAJERO", F, Key.Digit4),
                            A("VISTA", F, KeyBindings.AlternarVista), BotonDePerfil.R(F),
                        }
                    },
                    new PerfilTactil
                    {
                        Id = "tactica", Gestos = true, PanConTeclas = true,
                        Botones = new[]
                        {
                            T("SELECCIONAR", LugarTactil.Seleccionar, Key.None), T("PAUSA", LugarTactil.Pausa, Key.Escape),
                            A("VISTA", F, KeyBindings.AlternarVista), BotonDePerfil.R(F), A("CANCELAR", F, KeyBindings.CancelarOrden),
                        }
                    },
                    new PerfilTactil
                    {
                        Id = "estrategia", Gestos = true, PisoDeSeleccionar = 0.33f, BajarFila = 0.6f,
                        Botones = new[]
                        {
                            T("SELECCIONAR", LugarTactil.Seleccionar, Key.None), T("ATRÁS", LugarTactil.Pausa, Key.Escape),
                            T("BASE", F, Key.Space), T("OBRERO", F, Key.F1), T("EJÉRCITO", F, Key.F2), T("ÁRBOL", F, Key.T),
                        }
                    },
                    Arma("zombi", A("USAR", LugarTactil.Interactuar, KeyBindings.Interactuar), A("RECARGA", LugarTactil.Recargar, KeyBindings.Recargar),
                        T("SALTAR", LugarTactil.Saltar, Key.Space), T("EMPUJAR", LugarTactil.Cuchillo, Key.V), T("HABILIDAD", LugarTactil.Granada, Key.Q),
                        T("LINTERNA", LugarTactil.Agachar, Key.F)),
                    // Cinematicas de la campana: pasar de plano o saltarla.
                    new PerfilTactil { Id = "cine", Botones = new[] { M("SIGUIENTE", LugarTactil.Disparar, MouseButton.Left), T("SALTAR", LugarTactil.Saltar, Key.Space) } },
                    // Pantallas para mirar: las galerias (arrastrar orbita, dos dedos acercan) y el desfile del bestiario.
                    new PerfilTactil { Id = "galeria", Gestos = true, Arrastre = MouseButton.Right, Botones = new[] { T("ATRÁS", LugarTactil.Pausa, Key.Escape) } },
                    new PerfilTactil { Id = "atras", Botones = new[] { T("ATRÁS", LugarTactil.Pausa, Key.Escape) } },
                    Arma("secuencia", T("SALTAR", LugarTactil.Saltar, Key.Space)),
                    new PerfilTactil
                    {
                        Id = "moba", Gestos = true, BajarFila = 0.6f,
                        Botones = new[]
                        {
                            T("PAUSA", LugarTactil.Pausa, Key.Escape), T("1", LugarTactil.Cuchillo, Key.Digit1), T("2", LugarTactil.Granada, Key.Digit2),
                            T("3", LugarTactil.Recargar, Key.Digit3), T("4", LugarTactil.Apuntar, Key.Digit4), T("ATACAR", LugarTactil.Disparar, Key.A),
                            T("SUBIR", LugarTactil.Interactuar, Key.LeftShift), T("VOLVER", F, Key.B), T("QUIETO", F, Key.S), T("TIENDA", F, Key.P), T("RELEVO", F, Key.Tab),
                        }
                    },
                    // Sal Negra y olas con escuadra: encima de los controles de a pie.
                    new PerfilTactil { Id = "linterna", Botones = new[] { T("EMPUJAR", F, Key.V), T("LINTERNA", F, Key.N) } },
                };
                foreach (var p in lista) tabla[p.Id] = p;
                return tabla;
            }
        }

        public static PerfilTactil De(string id) => Tabla[id];

        // El modo que esta en pantalla y no usa al jugador de la campana. Vale mientras viva su duenio.
        static Component duenio;
        static PerfilTactil propio, agregado;
        static Component duenioAgregado;
        public static PerfilTactil DelModo => duenio != null ? propio : null;
        public static PerfilTactil Agregado => duenioAgregado != null ? agregado : null;
        public static void Usar(Component c, string id) { duenio = c; propio = De(id); Avisar(); }
        public static void Dejar() { duenio = null; propio = null; }
        public static void Sumar(Component c, string id) { duenioAgregado = c; agregado = De(id); }
        static void Avisar() { if (Application.isPlaying && Touchscreen.current != null) MandoTactilVista.Asegurar(); }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { duenio = null; propio = null; duenioAgregado = null; agregado = null; tabla.Clear(); }
    }
}
