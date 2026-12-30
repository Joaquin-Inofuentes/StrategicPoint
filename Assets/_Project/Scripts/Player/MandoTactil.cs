using System;
using System.Collections.Generic;
using UnityEngine;

namespace SP.Player
{
    // Los botones de la capa tactil. El orden es el de los arreglos de DisposicionTactil.
    public enum BotonTactil { Disparar, Apuntar, Recargar, CambiarArma, Granada, Cuchillo, CambiarSoldado, Interactuar, Saltar, Agachar, Pausa }

    // Un dedo apoyado en este cuadro, en pixeles de pantalla (origen abajo a la izquierda, como el Input System).
    public struct ToqueTactil
    {
        public int Id;
        public Vector2 Pos;
        public ToqueTactil(int id, Vector2 pos) { Id = id; Pos = pos; }
    }

    // Donde va cada control segun el tamano de la pantalla, el area segura (muescas) y los puntos por pulgada.
    // Es una cuenta pura (sin leer nada del motor) para poder comprobarla en cualquier tamano.
    //   Izquierda abajo: stick de movimiento; encima, CAMBIAR DE SOLDADO y AGACHARSE.
    //   Derecha abajo: DISPARAR en la esquina y, en grilla alrededor, APUNTAR, RECARGAR, SALTAR, USAR, CUCHILLO, ARMA y GRANADA.
    //   Arriba a la derecha: PAUSA. El resto de la pantalla gira la camara.
    // Las franjas de arriba y de abajo quedan libres para el HUD (objetivo y carteles arriba; fichas de la escuadra y municion abajo).
    public sealed class DisposicionTactil
    {
        public const int Botones = 11;
        public const float MilimetrosMinimos = 9f;
        // Sin dato de densidad se supone el lado corto de un telefono (62 mm).
        public const float LadoCortoSupuestoMm = 62f;

        public float Ancho, Alto;
        public Rect Segura;
        public float PixelesPorMm;
        public float Diametro;              // de un boton comun
        public bool Vertical;
        public bool CumpleTamanoMinimo;     // false si la pantalla es tan chica que los botones no llegan a 9 mm
        public Vector2 StickCentro;
        public float StickRadio;
        public Rect ZonaStick;              // un toque que empieza aca (y no sobre un boton) es el stick
        public float FranjaDeAbajo, FranjaDeArriba;
        public readonly Vector2[] Centro = new Vector2[Botones];
        public readonly float[] Radio = new float[Botones];

        public Rect RectDe(BotonTactil b) { int i = (int)b; float r = Radio[i]; return new Rect(Centro[i].x - r, Centro[i].y - r, 2f * r, 2f * r); }
        public Rect RectDelStick => new Rect(StickCentro.x - StickRadio, StickCentro.y - StickRadio, 2f * StickRadio, 2f * StickRadio);
        public bool Dentro(BotonTactil b, Vector2 p) { int i = (int)b; return (p - Centro[i]).sqrMagnitude <= Radio[i] * Radio[i]; }

        // Fraccion del alto que ocupa el HUD de abajo (fichas de la escuadra, municion) y el de arriba (objetivo, carteles).
        public const float HudAbajo = 0.115f, HudArriba = 0.10f;

        public bool Angosta;                // grilla de dos columnas (pantallas verticales): mas alta y mas angosta

        public static DisposicionTactil Calcular(float ancho, float alto, Rect segura, float dpi)
        {
            var d = new DisposicionTactil { Ancho = ancho, Alto = alto };
            if (segura.width < 1f || segura.height < 1f) segura = new Rect(0f, 0f, ancho, alto);
            d.Segura = segura;
            d.Vertical = segura.height > segura.width;
            float u = Mathf.Min(segura.width, segura.height);
            d.PixelesPorMm = dpi > 1f ? dpi / 25.4f : u / LadoCortoSupuestoMm;
            float minimo = MilimetrosMinimos * d.PixelesPorMm;
            // 9 mm segun la densidad que informa el equipo y, ademas, nunca menos de 9/62 del lado corto: hay navegadores que informan
            // una densidad de escritorio en un telefono, y con ese piso el boton sigue midiendo 9 mm en un telefono de 62 mm de ancho.
            float deseado = Mathf.Max(minimo, u * MilimetrosMinimos / LadoCortoSupuestoMm);
            d.FranjaDeAbajo = HudAbajo * alto + Mathf.Max(0f, segura.yMin);
            d.FranjaDeArriba = HudArriba * alto + Mathf.Max(0f, alto - segura.yMax);
            float disponibleAlto = alto - d.FranjaDeAbajo - d.FranjaDeArriba;
            // Dos grillas: la ancha (tres columnas, apaisado) y la angosta (dos columnas, vertical). Va la que deja el boton mas grande;
            // si las dos alcanzan el tamano deseado, la ancha (queda mas baja, mas cerca del pulgar).
            float topeAncha = Mathf.Min(disponibleAlto / AltoAncha, segura.width / AnchoAncha);
            float topeAngosta = Mathf.Min(disponibleAlto / AltoAngosta, segura.width / AnchoAngosta);
            d.Angosta = topeAncha < deseado && topeAngosta > topeAncha;
            float tope = d.Angosta ? topeAngosta : topeAncha;
            // Si ni asi entra (pantalla minima con densidad muy alta), se achica hasta que entre y se declara.
            d.CumpleTamanoMinimo = tope >= minimo - 0.5f;
            d.Diametro = Mathf.Min(deseado, tope);
            d.Colocar();
            return d;
        }

        // Medidas de las dos grillas en diametros de boton (ver Colocar): sirven para saber si entran.
        const float Paso = 1.12f;                 // de centro a centro en la grilla
        const float RadioDeDisparo = 0.75f;
        const float Margen = 0.18f;
        const float StickAncha = 1.05f, StickAngosta = 0.9f;   // radio del stick
        // Alto: la columna de la derecha (APUNTAR, y en la angosta tambien ARMA y GRANADA) mas la PAUSA encima, con sus margenes.
        const float AltoAncha = 2.15f * Paso + 0.5f + 1f + 3f * Margen + 0.02f;
        const float AltoAngosta = 4.25f * Paso + 0.5f + 1f + 3f * Margen + 0.02f;
        // Ancho: margen + stick + margen + grilla + margen.
        const float AnchoAncha = 3.15f * Paso + 0.5f + 2f * StickAncha + 3f * Margen + 0.02f;
        const float AnchoAngosta = 2.15f * Paso + 0.5f + 2f * StickAngosta + 3f * Margen + 0.02f;

        void Poner(BotonTactil b, float x, float y, float radio) { Centro[(int)b] = new Vector2(x, y); Radio[(int)b] = radio; }

        void Colocar()
        {
            float dm = Diametro, c = Paso * dm, r = 0.5f * dm, m = Margen * dm;
            float derecha = Segura.xMax - m, izquierda = Segura.xMin + m, abajo = FranjaDeAbajo + m;
            // Derecha: grilla anclada a la esquina de abajo, con DISPARAR (mas grande) en la esquina.
            Poner(BotonTactil.Disparar, derecha - 0.85f * c, abajo + 0.85f * c - 0.1f * dm, RadioDeDisparo * dm);
            Poner(BotonTactil.Saltar, derecha - 2.15f * c, abajo + r, r);
            Poner(BotonTactil.Recargar, derecha - 2.15f * c, abajo + r + c, r);
            Poner(BotonTactil.Apuntar, derecha - 0.6f * c, abajo + 2.15f * c, r);
            if (!Angosta)
            {
                Poner(BotonTactil.Interactuar, derecha - 3.15f * c, abajo + r, r);
                Poner(BotonTactil.Cuchillo, derecha - 3.15f * c, abajo + r + c, r);
                Poner(BotonTactil.CambiarArma, derecha - 1.65f * c, abajo + 2.5f * c, r);
                Poner(BotonTactil.Granada, derecha - 2.7f * c, abajo + 2.5f * c, r);
            }
            else
            {
                Poner(BotonTactil.Interactuar, derecha - 2.15f * c, abajo + r + 2f * c, r);
                Poner(BotonTactil.Cuchillo, derecha - 2.15f * c, abajo + r + 3f * c, r);
                Poner(BotonTactil.CambiarArma, derecha - 0.6f * c, abajo + 3.2f * c, r);
                Poner(BotonTactil.Granada, derecha - 0.6f * c, abajo + 4.25f * c, r);
            }
            // Izquierda: stick y, encima, CAMBIAR DE SOLDADO y AGACHARSE (lado a lado en la ancha, apilados en la angosta).
            StickRadio = (Angosta ? StickAngosta : StickAncha) * dm;
            StickCentro = new Vector2(izquierda + StickRadio, abajo + StickRadio);
            float fila = abajo + 2f * StickRadio + m + r;
            Poner(BotonTactil.CambiarSoldado, izquierda + r, fila, r);
            if (Angosta) Poner(BotonTactil.Agachar, izquierda + r, fila + c, r);
            else Poner(BotonTactil.Agachar, izquierda + r + c, fila, r);
            // La pausa va debajo de la franja del HUD de arriba, contra el borde derecho.
            Poner(BotonTactil.Pausa, derecha - r, Alto - FranjaDeArriba - m - r, r);
            // El stick es flotante: nace donde apoya el dedo, dentro de esta zona (la mitad izquierda de abajo, sin llegar a la grilla).
            float anchoZona = Mathf.Max(Segura.width * 0.40f, 2f * StickRadio + 2f * m);
            float bordeDeGrilla = derecha - (Angosta ? 2.15f : 3.15f) * c - r - m;
            anchoZona = Mathf.Min(anchoZona, Mathf.Max(2f * StickRadio + 2f * m, bordeDeGrilla - Segura.xMin));
            float altoZona = Mathf.Max((Alto - FranjaDeAbajo - FranjaDeArriba) * 0.55f, 2f * StickRadio + 2f * m);
            ZonaStick = new Rect(Segura.xMin, 0f, anchoZona, FranjaDeAbajo + altoZona);
        }
    }

    // El estado de la capa tactil: que dedo maneja que, y lo que sale hacia el juego. La vista (MandoTactilVista) lee la pantalla
    // tactil y llama a Procesar una vez por cuadro; las pruebas la llaman con toques inventados.
    // Lo que produce entra al juego por los mismos dos caminos que ya existian:
    //   - MandoFps (el del mando): mover, mirar, disparar, apuntar, agacharse, correr, arma siguiente y pausa;
    //   - KeyBindings (el de las teclas reasignables): recargar, granada, cuchillo, cambiar de soldado, interactuar y saltar.
    public static class MandoTactil
    {
        // Giro de la camara al arrastrar: grados por milimetro de dedo (5 cm de arrastre = media vuelta larga).
        public const float GradosPorMm = 3.2f;
        // El stick empujado hasta el borde hace correr (el movimiento a pie no es analogico: adentro camina, en el borde corre).
        public const float UmbralDeCorrer = 0.92f;
        // Un dedo que se apoyo hace menos que esto no cuenta para girar (evita el salto del primer cuadro).
        public const float ArrastreMinimoMm = 0.4f;

        enum Rol { Ignorado, Stick, Mirar, Boton }
        struct Dedo { public Rol Rol; public BotonTactil Boton; public Vector2 Origen, Anterior; public bool Visto; }

        static readonly Dictionary<int, Dedo> dedos = new Dictionary<int, Dedo>();
        static readonly List<int> porSoltar = new List<int>();
        static readonly bool[] sostenido = new bool[DisposicionTactil.Botones];
        static readonly bool[] sostenidoAntes = new bool[DisposicionTactil.Botones];

        // true mientras la capa esta en pantalla y manda (la vista lo pone). Con false nada de aca llega al juego.
        public static bool Activo { get; set; }
        // true si hubo un dedo apoyado hace muy poco: el clic de mouse que algunos navegadores inventan tras un toque no dispara.
        public static bool IgnorarMouse => Activo && Time.unscaledTime - ultimoToque < 0.6f && ultimoToque > 0f;
        static float ultimoToque;

        public static Vector2 Mover { get; private set; }             // crudo, -1..1 (la zona muerta la pone MandoFps.Zona)
        public static Vector2 MirarGrados { get; private set; }       // giro pedido en este cuadro (x: derecha, y: arriba)
        public static bool Correr { get; private set; }
        public static bool Apuntando { get; private set; }            // alterna con cada toque
        public static bool Agachado { get; private set; }             // alterna con cada toque
        public static bool PulsoArmaSiguiente { get; private set; }   // dura un cuadro
        public static bool PulsoPausa { get; private set; }           // dura un cuadro
        public static bool StickEnUso { get; private set; }
        public static Vector2 StickOrigen { get; private set; }       // donde nacio el stick flotante (para dibujarlo)
        public static int DedosActivos => dedos.Count;

        public static bool Sostenido(BotonTactil b) => Activo && sostenido[(int)b];
        public static bool Disparar => Sostenido(BotonTactil.Disparar);

        // Que boton apreta que accion de KeyBindings (las que el juego ya leia como tecla).
        static readonly (BotonTactil boton, string accion)[] teclas =
        {
            (BotonTactil.Recargar, KeyBindings.Recargar), (BotonTactil.Granada, KeyBindings.Granada), (BotonTactil.Cuchillo, KeyBindings.AtaqueCuchillo),
            (BotonTactil.CambiarSoldado, KeyBindings.CambiarAliado), (BotonTactil.Interactuar, KeyBindings.Interactuar), (BotonTactil.Saltar, KeyBindings.Saltar),
        };

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Reiniciar()
        {
            Soltar();
            Activo = false; Apuntando = false; Agachado = false; ultimoToque = 0f;
        }

        // Suelta todo (pausa, cambio de escena, capa apagada): ningun boton queda apretado ni ningun dedo con dueno.
        public static void Soltar()
        {
            dedos.Clear();
            for (int i = 0; i < sostenido.Length; i++) { sostenido[i] = false; sostenidoAntes[i] = false; }
            Mover = Vector2.zero; MirarGrados = Vector2.zero; Correr = false; StickEnUso = false;
            PulsoArmaSiguiente = false; PulsoPausa = false;
            foreach (var t in teclas) KeyBindings.FijarVirtual(t.accion, false);
        }

        // Un cuadro de la capa. `toques`: los dedos apoyados ahora. `sobreInterfaz`: true si en ese punto hay un boton de la
        // interfaz del juego (un toque que empieza ahi es de la interfaz: ni gira ni mueve).
        // `botones`: mascara de los botones que existen ahora (en un vehiculo solo USAR y PAUSA); los demas no se pueden apretar.
        public const int Todos = (1 << DisposicionTactil.Botones) - 1;
        public static void Procesar(IList<ToqueTactil> toques, DisposicionTactil d, Func<Vector2, bool> sobreInterfaz = null, int botones = Todos)
        {
            if (botones != Todos) { Apuntando = false; Agachado = false; }
            PulsoArmaSiguiente = false; PulsoPausa = false;
            Vector2 mirarPx = Vector2.zero;
            Vector2 mover = Vector2.zero;
            bool stick = false;
            for (int i = 0; i < sostenido.Length; i++) { sostenidoAntes[i] = sostenido[i]; sostenido[i] = false; }

            foreach (var id in dedos.Keys) porSoltar.Add(id);
            for (int n = 0; n < toques.Count; n++)
            {
                var t = toques[n];
                porSoltar.Remove(t.Id);
                if (!dedos.TryGetValue(t.Id, out var dedo))
                {
                    dedo = new Dedo { Origen = t.Pos, Anterior = t.Pos };
                    if (sobreInterfaz != null && sobreInterfaz(t.Pos)) dedo.Rol = Rol.Ignorado;
                    else if (BotonEn(d, t.Pos, botones, out var b)) { dedo.Rol = Rol.Boton; dedo.Boton = b; }
                    else if (d.ZonaStick.Contains(t.Pos) && !HayStick()) dedo.Rol = Rol.Stick;
                    else dedo.Rol = Rol.Mirar;
                }
                switch (dedo.Rol)
                {
                    case Rol.Stick:
                        stick = true;
                        StickOrigen = dedo.Origen;
                        mover = Vector2.ClampMagnitude((t.Pos - dedo.Origen) / Mathf.Max(1f, d.StickRadio), 1f);
                        break;
                    case Rol.Mirar:
                        mirarPx += t.Pos - dedo.Anterior;
                        break;
                    case Rol.Boton:
                        sostenido[(int)dedo.Boton] = true;
                        // Con el pulgar en DISPARAR o en GRANADA se sigue apuntando: arrastrar desde esos botones tambien gira.
                        if (dedo.Boton == BotonTactil.Disparar || dedo.Boton == BotonTactil.Granada) mirarPx += t.Pos - dedo.Anterior;
                        break;
                }
                dedo.Anterior = t.Pos; dedo.Visto = true;
                dedos[t.Id] = dedo;
            }
            for (int i = 0; i < porSoltar.Count; i++) dedos.Remove(porSoltar[i]);
            porSoltar.Clear();
            if (toques.Count > 0) ultimoToque = Time.unscaledTime;

            StickEnUso = stick;
            Mover = mover;
            Correr = stick && mover.magnitude >= UmbralDeCorrer && mover.y > 0.3f;
            float minimo = ArrastreMinimoMm * d.PixelesPorMm;
            MirarGrados = mirarPx.magnitude < minimo * 0.05f ? Vector2.zero : mirarPx / Mathf.Max(0.01f, d.PixelesPorMm) * GradosPorMm;

            // Flancos: los que alternan y los de un solo cuadro.
            if (Baja(BotonTactil.Apuntar)) Apuntando = !Apuntando;
            if (Baja(BotonTactil.Agachar)) Agachado = !Agachado;
            if (Baja(BotonTactil.CambiarArma)) PulsoArmaSiguiente = true;
            if (Baja(BotonTactil.Pausa)) PulsoPausa = true;
            foreach (var t in teclas) KeyBindings.FijarVirtual(t.accion, Activo && sostenido[(int)t.boton]);
        }

        static bool Baja(BotonTactil b) => sostenido[(int)b] && !sostenidoAntes[(int)b];

        static bool HayStick()
        {
            foreach (var kv in dedos) if (kv.Value.Rol == Rol.Stick) return true;
            return false;
        }

        // El boton bajo el punto. Se da un 12 % de holgura alrededor de cada boton: un pulgar no acierta al pixel.
        static bool BotonEn(DisposicionTactil d, Vector2 p, int botones, out BotonTactil boton)
        {
            float mejor = float.MaxValue; boton = default; bool hay = false;
            for (int i = 0; i < DisposicionTactil.Botones; i++)
            {
                if ((botones & (1 << i)) == 0) continue;
                float r = d.Radio[i] * 1.12f;
                float dist = (p - d.Centro[i]).sqrMagnitude;
                if (dist <= r * r && dist < mejor) { mejor = dist; boton = (BotonTactil)i; hay = true; }
            }
            return hay;
        }
    }
}
