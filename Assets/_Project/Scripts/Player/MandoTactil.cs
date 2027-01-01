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

    // Donde va cada control segun el tamano de la pantalla, el area segura (muescas), los puntos por pulgada y el HUD de la partida.
    // Es una cuenta pura (sin leer nada del motor) para poder comprobarla en cualquier tamano.
    //   Izquierda abajo: stick de movimiento (encima de las fichas de la escuadra); encima, CAMBIAR DE SOLDADO y AGACHARSE.
    //   Derecha abajo: DISPARAR en la esquina (encima del panel del arma) y, en grilla a su lado, el resto.
    //   Arriba, a la izquierda del minimapa: PAUSA. El resto de la pantalla gira la camara.
    // El HUD de la partida ocupa las cuatro esquinas (fichas, arma, minimapa, objetivo): son obstaculos, y los controles se achican
    // hasta no pisar ninguno.
    public sealed class DisposicionTactil
    {
        public const int Botones = 11;
        public const float MilimetrosMinimos = 9f;
        // Sin dato de densidad se supone el lado corto de un telefono (62 mm) o, si la pantalla es mas cuadrada que 16:10, el de una
        // tableta chica (110 mm): no hay telefonos de 4:3.
        public const float LadoCortoSupuestoMm = 62f, LadoCortoDeTabletaMm = 110f;
        public static float LadoCortoSupuesto(float ancho, float alto) => Mathf.Max(ancho, alto) / Mathf.Max(1f, Mathf.Min(ancho, alto)) >= 1.6f ? LadoCortoSupuestoMm : LadoCortoDeTabletaMm;

        // El HUD de la partida en sus unidades de diseno (lienzo de 960 de ancho en apaisado, 640 en vertical: ver PauseController.HudScaler):
        // lo que ocupa cada esquina, con algo de aire. Medido sobre la partida (ValidarTactil lo vuelve a medir contra el HUD real).
        public const float AnchoDeHudApaisado = 960f, AnchoDeHudVertical = 640f, AltoDeHud = 540f;
        // Las fichas: 18 de margen y 61 por soldado (4 soldados = 262).
        public const float HudFichaAncho = 61f, HudFichaMargen = 18f;
        public static readonly Vector2 HudFichas = new Vector2(262f, 102f), HudArma = new Vector2(222f, 124f), HudMinimapa = new Vector2(202f, 202f), HudObjetivo = new Vector2(246f, 74f);
        public static float AnchoDeHud(float ancho, float alto) => alto > ancho ? AnchoDeHudVertical : AnchoDeHudApaisado;

        public float Ancho, Alto;
        public Rect Segura;
        public float PixelesPorMm;
        public float EscalaDeHud;           // pixeles por unidad de diseno del HUD
        public float Diametro;              // de un boton comun
        public bool Vertical;
        public bool Angosta;                // grilla de dos columnas (pantallas verticales): mas alta y mas angosta
        public bool CumpleTamanoMinimo;     // false si la pantalla es tan chica que los botones no llegan a 9 mm
        public Vector2 StickCentro;
        public float StickRadio;
        public Rect ZonaStick;              // un toque que empieza aca (y no sobre un boton) es el stick
        public Rect Fichas, Arma, Minimapa, Objetivo;   // las esquinas del HUD, en pixeles
        public Rect Mira;                               // el centro de la pantalla (la mira): ningun control lo tapa
        public readonly Vector2[] Centro = new Vector2[Botones];
        public readonly float[] Radio = new float[Botones];

        public Rect RectDe(BotonTactil b) { int i = (int)b; float r = Radio[i]; return new Rect(Centro[i].x - r, Centro[i].y - r, 2f * r, 2f * r); }
        public Rect RectDelStick => new Rect(StickCentro.x - StickRadio, StickCentro.y - StickRadio, 2f * StickRadio, 2f * StickRadio);
        public bool Dentro(BotonTactil b, Vector2 p) { int i = (int)b; return (p - Centro[i]).sqrMagnitude <= Radio[i] * Radio[i]; }

        // `escalaDeHud`: pixeles por unidad de diseno del HUD (el scaleFactor de su lienzo); 0 = la que le corresponde a ese tamano.
        // `soldados`: cuantas fichas tiene la escuadra (ensanchan la esquina de abajo a la izquierda).
        public static DisposicionTactil Calcular(float ancho, float alto, Rect segura, float dpi, float escalaDeHud = 0f, int soldados = 4)
        {
            var d = new DisposicionTactil { Ancho = ancho, Alto = alto };
            if (segura.width < 1f || segura.height < 1f) segura = new Rect(0f, 0f, ancho, alto);
            d.Segura = segura;
            d.Vertical = segura.height > segura.width;
            float u = Mathf.Min(segura.width, segura.height);
            d.PixelesPorMm = dpi > 1f ? dpi / 25.4f : u / LadoCortoSupuesto(segura.width, segura.height);
            // El lienzo del HUD nunca mide menos que su referencia (ancho x 540): escala por el lado que mas aprieta.
            float h = escalaDeHud > 0f ? escalaDeHud : Mathf.Min(ancho / AnchoDeHud(ancho, alto), alto / AltoDeHud);
            d.EscalaDeHud = h;
            d.Fichas = new Rect(0f, 0f, (HudFichaMargen + HudFichaAncho * Mathf.Max(1, soldados)) * h, HudFichas.y * h);
            float mira = 0.04f * u;
            d.Mira = new Rect(ancho * 0.5f - mira, alto * 0.5f - mira, 2f * mira, 2f * mira);
            d.Arma = new Rect(ancho - HudArma.x * h, 0f, HudArma.x * h, HudArma.y * h);
            d.Minimapa = new Rect(ancho - HudMinimapa.x * h, alto - HudMinimapa.y * h, HudMinimapa.x * h, HudMinimapa.y * h);
            d.Objetivo = new Rect(0f, alto - HudObjetivo.y * h, HudObjetivo.x * h, HudObjetivo.y * h);
            float minimo = MilimetrosMinimos * d.PixelesPorMm;
            // 9 mm segun la densidad que informa el equipo y, ademas, nunca menos de 9/62 del lado corto: hay navegadores que informan
            // una densidad de escritorio en un telefono, y con ese piso el boton sigue midiendo 9 mm en un telefono de 62 mm de ancho.
            float deseado = Mathf.Max(minimo, u * MilimetrosMinimos / LadoCortoSupuestoMm);   // en una tableta sin densidad: hasta 16 mm si entra
            // Dos grillas: la ancha (dos filas, apaisado) y la angosta (dos columnas, vertical). Cada una se achica de a poco hasta que
            // entra sin pisar el HUD ni salirse; va la que deja el boton mas grande y, si empatan, la ancha (mas cerca del pulgar).
            float ancha = d.Ajustar(false, deseado), angosta = d.Ajustar(true, deseado);
            d.Angosta = angosta > ancha + 0.01f;
            d.Diametro = d.Angosta ? angosta : ancha;
            d.CumpleTamanoMinimo = d.Diametro >= minimo - 0.5f;
            d.Colocar();
            return d;
        }

        float Ajustar(bool angosta, float deseado)
        {
            Angosta = angosta;
            float dm = deseado;
            for (int i = 0; i < 80; i++)
            {
                Diametro = dm;
                Colocar();
                if (Entra()) return dm;
                dm *= 0.97f;
            }
            return 0f;
        }

        // Todo dentro del area segura, sin pisar el HUD y sin encimarse.
        bool Entra()
        {
            var stick = RectDelStick;
            if (!Bien(stick)) return false;
            for (int i = 0; i < Botones; i++)
            {
                var r = RectDe((BotonTactil)i);
                if (!Bien(r) || r.Overlaps(stick)) return false;
                for (int j = 0; j < i; j++) if (r.Overlaps(RectDe((BotonTactil)j))) return false;
            }
            return true;
        }

        bool Bien(Rect r) =>
            r.xMin >= Segura.xMin && r.xMax <= Segura.xMax && r.yMin >= Segura.yMin && r.yMax <= Segura.yMax
            && !r.Overlaps(Fichas) && !r.Overlaps(Arma) && !r.Overlaps(Minimapa) && !r.Overlaps(Objetivo) && !r.Overlaps(Mira);

        const float Paso = 1.12f;                 // de centro a centro en la grilla, en diametros
        const float RadioDeDisparo = 0.75f;
        const float Margen = 0.18f;
        const float StickAncha = 1.05f, StickAngosta = 0.9f;   // radio del stick

        void Poner(BotonTactil b, float x, float y, float radio) { Centro[(int)b] = new Vector2(x, y); Radio[(int)b] = radio; }

        void Colocar()
        {
            float dm = Diametro, c = Paso * dm, r = 0.5f * dm, m = Margen * dm;
            float derecha = Segura.xMax - m, izquierda = Segura.xMin + m;
            // ARMA va al lado del panel del arma (a su izquierda, contra el borde de abajo): se toca lo que se quiere cambiar.
            float piso = Segura.yMin + m;
            Poner(BotonTactil.CambiarArma, Mathf.Min(derecha, Arma.xMin - m) - r, piso + r, r);
            // Derecha: grilla encima del panel del arma (y de ARMA), con DISPARAR (mas grande) contra el borde.
            float abajo = Mathf.Max(Arma.yMax, piso + dm) + m;
            Poner(BotonTactil.Disparar, derecha - 0.85f * c, abajo + 0.85f * c - 0.1f * dm, RadioDeDisparo * dm);
            Poner(BotonTactil.Saltar, derecha - 2.15f * c, abajo + r, r);
            if (!Angosta)
            {
                Poner(BotonTactil.Interactuar, derecha - 3.15f * c, abajo + r, r);
                Poner(BotonTactil.Cuchillo, derecha - 4.15f * c, abajo + r, r);
                Poner(BotonTactil.Apuntar, derecha - 2.15f * c, abajo + r + c, r);
                Poner(BotonTactil.Recargar, derecha - 3.15f * c, abajo + r + c, r);
                Poner(BotonTactil.Granada, derecha - 4.15f * c, abajo + r + c, r);
            }
            else
            {
                Poner(BotonTactil.Recargar, derecha - 2.15f * c, abajo + r + c, r);
                Poner(BotonTactil.Apuntar, derecha - 0.6f * c, abajo + 2.15f * c, r);
                Poner(BotonTactil.Interactuar, derecha - 2.15f * c, abajo + r + 2f * c, r);
                Poner(BotonTactil.Granada, derecha - 0.6f * c, abajo + 3.2f * c, r);
                Poner(BotonTactil.Cuchillo, derecha - 0.6f * c, abajo + 4.25f * c, r);
            }
            // Izquierda: stick encima de las fichas y, encima, CAMBIAR DE SOLDADO y AGACHARSE (lado a lado en la ancha, apilados en la angosta).
            float abajoIzq = Mathf.Max(Segura.yMin, Fichas.yMax) + m;
            StickRadio = (Angosta ? StickAngosta : StickAncha) * dm;
            StickCentro = new Vector2(izquierda + StickRadio, abajoIzq + StickRadio);
            float fila = abajoIzq + 2f * StickRadio + m + r;
            Poner(BotonTactil.CambiarSoldado, izquierda + r, fila, r);
            if (Angosta) Poner(BotonTactil.Agachar, izquierda + r, fila + c, r);
            else Poner(BotonTactil.Agachar, izquierda + r + c, fila, r);
            // La pausa: arriba, a la izquierda del minimapa.
            Poner(BotonTactil.Pausa, Mathf.Min(derecha, Minimapa.xMin - m) - r, Segura.yMax - m - r, r);
            // El stick es flotante: nace donde apoya el dedo, dentro de esta zona (abajo a la izquierda, sin llegar a la grilla).
            float anchoZona = Mathf.Max(Segura.width * 0.40f, 2f * StickRadio + 2f * m);
            float bordeDeGrilla = Mathf.Min(derecha - (Angosta ? 2.15f : 4.15f) * c - r - m, Centro[(int)BotonTactil.CambiarArma].x - r - m);
            anchoZona = Mathf.Min(anchoZona, Mathf.Max(2f * StickRadio + 2f * m, bordeDeGrilla - Segura.xMin));
            float techo = Mathf.Max(abajoIzq + 2f * StickRadio + m, Alto * 0.55f);
            ZonaStick = new Rect(Segura.xMin, 0f, anchoZona, techo);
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
        public static bool Activo
        {
            get => activo;
            set
            {
                if (activo == value) return;
                activo = value;
                // Los carteles dejan de nombrar teclas ("[E] ABRIR") y nombran el boton ("[USAR] ABRIR"); al apagarse, vuelven.
                if (!value) KeyBindings.FijarRotulos(null);
                else
                {
                    var r = new List<KeyValuePair<string, string>>();
                    foreach (var t in teclas) r.Add(new KeyValuePair<string, string>(t.accion, Rotulos[(int)t.boton]));
                    r.Add(new KeyValuePair<string, string>(KeyBindings.CiclarPosesion, "ÓRDENES")); r.Add(new KeyValuePair<string, string>(KeyBindings.AlternarVista, "VISTA"));
                    KeyBindings.FijarRotulos(r);
                }
            }
        }
        static bool activo;
        // El nombre de cada boton, como se lee en pantalla (mismo orden que BotonTactil).
        public static readonly string[] Rotulos = { "FUEGO", "MIRA", "RECARGA", "ARMA", "GRANADA", "CUCHILLO", "SOLDADO", "USAR", "SALTO", "AGACHAR", "PAUSA" };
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
            activo = false; KeyBindings.FijarRotulos(null); Apuntando = false; Agachado = false; ultimoToque = 0f;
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
