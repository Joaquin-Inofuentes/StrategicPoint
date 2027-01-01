using SP.Mensajeria;
using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using SP.Core;

namespace SP.Historia
{
    // Escena de dialogo a pantalla completa: fondo animado, barras de cine, retrato que habla y parpadea, texto a maquina y salto.
    // Todo con tiempo SIN escala: corre igual con el juego congelado detras.
    public sealed class EscenaDeHistoria : MonoBehaviour, SP.Presentation.IAnfitrionSuperpuesto
    {
        public const float LetrasPorSegundo = 48f, Gracia = 0.35f;
        const int Particulas = 40;

        public static EscenaDeHistoria Activa { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { Activa = null; cuadroDeCierre = -1; }

        static int cuadroDeCierre = -1;
        // Fase 4: [Esc] abre la pausa comun tambien aca (la escena se salta con su boton). Lo consulta quien lee [Esc] por su cuenta.
        public static bool CapturaEsc => Activa != null || cuadroDeCierre == Time.frameCount;

        public CapituloDeCampana Capitulo { get; private set; }
        public Momento Momento { get; private set; }
        public int Indice { get; private set; }
        public int Total => lineas.Length;
        public bool Cerrada { get; private set; }
        public bool Saltada { get; private set; }
        public Linea LineaActual => lineas[Mathf.Clamp(Indice, 0, lineas.Length - 1)];

        Linea[] lineas;
        Action alTerminar;
        RawImage fondo, retrato;
        Text titulo, nombre, rol, cuerpo, contador, radio;
        Image franja, velo;
        readonly RectTransform[] motas = new RectTransform[Particulas];
        float reloj, enLinea, proximaLetra;
        int letras;
        AudioSource audioDeEscena;
        GameObject seleccionPrevia;
        float escalaPrevia;
        SP.Player.PlayerInputDriver entradaPausada;
        CursorLockMode cursorPrevio;

        public static EscenaDeHistoria Abrir(CapituloDeCampana capitulo, Momento momento, Action alTerminar = null)
        {
            if (Activa != null) Activa.Cerrar(false);
            var lienzo = UiDeHistoria.Lienzo("EscenaDeHistoria", 1000, new Vector2(1280f, 720f));
            var e = lienzo.gameObject.AddComponent<EscenaDeHistoria>();
            e.Armar(capitulo, momento, alTerminar);
            Activa = e;
            SP.UI.Transiciones.Destapar();   // entra durante un cambio de escena: el velo negro va por encima de este lienzo
            return e;
        }

        void Armar(CapituloDeCampana capitulo, Momento momento, Action fin)
        {
            Capitulo = capitulo; Momento = momento; alTerminar = fin;
            lineas = capitulo.De(momento);
            var raiz = transform;
            var negro = UiDeHistoria.Caja(raiz, "Negro", Color.black, true);
            UiDeHistoria.Anclar(negro.rectTransform, 0f, 0f, 1f, 1f, -400f);

            fondo = UiDeHistoria.Figura(raiz, "Fondo", Fondos.De(capitulo.Fondo));
            var f = fondo.rectTransform; f.anchorMin = f.anchorMax = new Vector2(0.5f, 0.5f); f.sizeDelta = new Vector2(1280f, 720f);
            for (int i = 0; i < Particulas; i++)
            {
                var m = UiDeHistoria.Caja(raiz, "Mota", ColorDeMota(capitulo.Fondo));
                motas[i] = m.rectTransform;
                motas[i].anchorMin = motas[i].anchorMax = new Vector2(0.5f, 0.5f);
                motas[i].sizeDelta = capitulo.Fondo == Fondo.Puente ? new Vector2(2f, 24f) : Vector2.one * (3 + i % 4);
            }

            var arriba = UiDeHistoria.Caja(raiz, "BarraArriba", Color.black);
            UiDeHistoria.Anclar(arriba.rectTransform, 0f, 0.89f, 1f, 1f);
            titulo = UiDeHistoria.Texto(arriba.transform, "Titulo", capitulo.Titulo + "   ·   " + (momento == Momento.Antes ? "Antes de la misión" : "Después de la misión"), 28,
                new Color(0.96f, 0.82f, 0.45f), TextAnchor.MiddleLeft, FontStyle.Bold);
            UiDeHistoria.Anclar(titulo.rectTransform, 0.03f, 0f, 0.75f, 1f);
            var saltar = UiDeHistoria.Boton(arriba.transform, "Saltar", "SALTAR ESCENA", 20, new Color(0.25f, 0.28f, 0.36f, 0.95f), Saltar);
            UiDeHistoria.Anclar((RectTransform)saltar.transform, 0.77f, 0.18f, 0.98f, 0.82f);
            var nav = saltar.navigation; nav.mode = Navigation.Mode.None; saltar.navigation = nav;

            var abajo = UiDeHistoria.Caja(raiz, "BarraAbajo", new Color(0.02f, 0.025f, 0.04f, 0.93f));
            UiDeHistoria.Anclar(abajo.rectTransform, 0f, 0f, 1f, 0.30f);
            franja = UiDeHistoria.Caja(abajo.transform, "Franja", Color.white);
            UiDeHistoria.Anclar(franja.rectTransform, 0f, 0.975f, 1f, 1f);

            retrato = UiDeHistoria.Figura(raiz, "Retrato", null);
            var r = retrato.rectTransform; r.sizeDelta = new Vector2(260f, 312f); r.pivot = new Vector2(0.5f, 0f);

            nombre = UiDeHistoria.Texto(abajo.transform, "Nombre", "", 30, Color.white, TextAnchor.LowerLeft, FontStyle.Bold);
            rol = UiDeHistoria.Texto(abajo.transform, "Rol", "", 19, new Color(0.7f, 0.75f, 0.84f), TextAnchor.LowerLeft);
            cuerpo = UiDeHistoria.Texto(abajo.transform, "Texto", "", 29, Color.white, TextAnchor.UpperLeft);
            radio = UiDeHistoria.Texto(abajo.transform, "Radio", "((  RADIO  ))", 20, new Color(0.45f, 1f, 0.6f), TextAnchor.LowerRight, FontStyle.Bold);
            contador = UiDeHistoria.Texto(abajo.transform, "Ayuda", "", 16, new Color(0.62f, 0.66f, 0.75f), TextAnchor.LowerRight);
            velo = UiDeHistoria.Caja(raiz, "Fundido", Color.black);
            UiDeHistoria.Anclar(velo.rectTransform, 0f, 0f, 1f, 1f, -400f);

            if (Application.isPlaying)
            {
                escalaPrevia = Time.timeScale;
                RelojDeJuego.PedirEscala(0f);
                // Detras de la escena nadie dispara ni vuelve a bloquear el cursor (pasa al ganar el tutorial, que no tiene pantalla de resultado).
                cursorPrevio = Cursor.lockState;
                Cursor.lockState = CursorLockMode.None; Cursor.visible = true;
                var drv = SP.Player.PlayerInputDriver.Activo;
                if (drv != null && drv.enabled)
                {
                    entradaPausada = drv; drv.enabled = false;
                }
                if (EventSystem.current != null) { seleccionPrevia = EventSystem.current.currentSelectedGameObject; EventSystem.current.SetSelectedGameObject(null); }
                audioDeEscena = gameObject.AddComponent<AudioSource>();
                audioDeEscena.playOnAwake = false; audioDeEscena.spatialBlend = 0f; audioDeEscena.ignoreListenerPause = true;
                GameLog.Line($"[Historia] escena {capitulo.Id}/{momento}");
                SP.Presentation.Pausa.Registrar(this);
            }
            Mostrar(0);
        }

        static Color ColorDeMota(Fondo f)
        {
            switch (f)
            {
                case Fondo.Puente: return new Color(0.75f, 0.88f, 1f, 0.35f);
                case Fondo.Refineria: case Fondo.Campamento: return new Color(1f, 0.6f, 0.2f, 0.75f);
                case Fondo.Cruce: return new Color(1f, 0.85f, 0.55f, 0.4f);
                default: return new Color(0.75f, 0.8f, 0.95f, 0.35f);
            }
        }

        void Mostrar(int i)
        {
            Indice = i; enLinea = 0f; letras = 0; proximaLetra = 0f;
            var l = lineas[i];
            var p = GuionDeCampana.De(l.Quien);
            Color acento = Retratos.Acento(l.Quien);
            bool derecha = l.Quien == Quien.Krell;
            var r = retrato.rectTransform;
            r.anchorMin = r.anchorMax = new Vector2(derecha ? 0.875f : 0.125f, 0.05f);
            retrato.texture = Retratos.De(l.Quien);
            franja.color = acento;
            nombre.text = p.Nombre; nombre.color = acento; rol.text = p.Rol;
            cuerpo.text = "";
            radio.gameObject.SetActive(l.PorRadio);
            float x0 = derecha ? 0.04f : 0.25f, x1 = derecha ? 0.75f : 0.96f;
            UiDeHistoria.Anclar(nombre.rectTransform, x0, 0.74f, x0 + 0.34f, 0.95f);
            UiDeHistoria.Anclar(rol.rectTransform, x0 + 0.35f, 0.74f, x1 - 0.14f, 0.93f);
            UiDeHistoria.Anclar(radio.rectTransform, x1 - 0.14f, 0.74f, x1, 0.93f);
            UiDeHistoria.Anclar(cuerpo.rectTransform, x0, 0.19f, x1, 0.70f);
            UiDeHistoria.Anclar(contador.rectTransform, x0, 0.03f, x1, 0.17f);
            contador.text = $"{i + 1}/{lineas.Length}   ·   {(SP.Player.PerfilesEnPantalla.EsTactil ? "Tocá para seguir" : "[ESPACIO] o clic: seguir")}";
            if (audioDeEscena != null)
            {
                audioDeEscena.Stop();
                Suena.Historia.Empezar();
                SP.Sonido.Voz.Dialogo.Callar();
                if (l.PorRadio) Suena.UnaVez(audioDeEscena, SonidoDeRadio.Chasquido(), SonidoDeRadio.Volumen);
                SP.Sonido.Voz.Dialogo.Decir(l.Texto, SP.Sonido.Voz.PrioridadDeVoz.Historia, l.Quien.ToString(),
                    $"Historia/{Capitulo.Id}_{(Momento == Momento.Antes ? "a" : "d")}{i + 1}", enPausaTambien: true);
            }
            Dibujar();
        }

        // Un paso de la escena. 'avanzar' completa el texto o pasa a la linea siguiente; 'saltar' la cierra.
        public void Tick(float dt, bool avanzar, bool saltar)
        {
            if (Cerrada) return;
            reloj += dt; enLinea += dt;
            if (reloj < Gracia) avanzar = saltar = false;
            if (saltar) { Saltar(); return; }
            string texto = lineas[Indice].Texto;
            bool completo = letras >= texto.Length;
            if (!completo)
            {
                letras = avanzar ? texto.Length : Mathf.Min(texto.Length, (int)(enLinea * LetrasPorSegundo));
                if (audioDeEscena != null && enLinea >= proximaLetra) { proximaLetra = enLinea + 0.075f; Suena.UnaVez(audioDeEscena, SonidoDeRadio.Letra(lineas[Indice].Quien), SonidoDeRadio.Volumen * 0.6f); }
                if (letras >= texto.Length) enLinea = texto.Length / LetrasPorSegundo;
            }
            else if (avanzar || enLinea >= texto.Length / LetrasPorSegundo + 3.5f + texto.Length * 0.035f)
            {
                if (Indice + 1 >= lineas.Length) { Cerrar(true); return; }
                Mostrar(Indice + 1);
                return;
            }
            Dibujar();
        }

        // Fija la toma para capturas: linea i con el texto entero.
        public void IrA(int i)
        {
            Mostrar(Mathf.Clamp(i, 0, lineas.Length - 1));
            reloj = 4f; letras = lineas[Indice].Texto.Length; enLinea = letras / LetrasPorSegundo + 1f;
            Dibujar();
        }

        void Dibujar()
        {
            var l = lineas[Indice];
            bool hablando = letras < l.Texto.Length;
            cuerpo.text = l.Texto.Substring(0, letras) + (hablando ? "<color=#00000000>" + l.Texto.Substring(letras) + "</color>" : "");
            Gesto g = hablando && Mathf.Repeat(reloj, 0.24f) < 0.12f ? Gesto.Hablando : Mathf.Repeat(reloj, 3.1f) > 2.95f ? Gesto.Parpadeo : Gesto.Quieto;
            retrato.texture = Retratos.De(l.Quien, g);
            var r = retrato.rectTransform;
            float entrada = Mathf.Clamp01(enLinea / 0.28f);
            float lado = l.Quien == Quien.Krell ? 1f : -1f;
            bool mismo = Indice > 0 && lineas[Indice - 1].Quien == l.Quien;
            r.anchoredPosition = new Vector2(mismo ? 0f : lado * 120f * (1f - entrada) * (1f - entrada), Mathf.Sin(reloj * 1.7f) * 3f);
            retrato.color = l.PorRadio ? new Color(0.92f, 1f, 0.94f, 0.9f + 0.1f * Mathf.PerlinNoise(reloj * 14f, 0.3f)) : Color.white;

            // Camara lenta sobre el fondo: acercamiento y paneo que cambian con cada linea.
            float k = 1.06f + 0.012f * Mathf.Min(reloj, 25f) / 3f;
            fondo.rectTransform.localScale = Vector3.one * k;
            fondo.rectTransform.anchoredPosition = new Vector2(Mathf.Sin(reloj * 0.11f + Indice) * 30f, 100f + Mathf.Cos(reloj * 0.07f) * 8f);   // subido: el pie del fondo queda sobre el cuadro de texto
            for (int i = 0; i < motas.Length; i++)
            {
                float semilla = Mathf.Repeat(i * 0.6180339f, 1f), vel = Capitulo.Fondo == Fondo.Puente ? -520f : 14f + 40f * semilla;
                float y = Mathf.Repeat(semilla * 977f + reloj * vel, 620f) - 310f;
                float x = Mathf.Repeat(i * 131.7f + Mathf.Sin(reloj * (0.4f + semilla) + i) * 25f, 1280f) - 640f;
                motas[i].anchoredPosition = new Vector2(x, y);
            }
            velo.color = new Color(0f, 0f, 0f, Mathf.Clamp01(1f - reloj / 0.6f));
        }

        public void Saltar() { Saltada = true; Cerrar(true); }

        public void Cerrar(bool avisar)
        {
            if (Cerrada) return;
            Cerrada = true;
            SP.Sonido.Voz.Dialogo.Callar();
            SP.Presentation.Pausa.Quitar(this);
            if (Activa == this) Activa = null;
            if (Application.isPlaying)
            {
                cuadroDeCierre = Time.frameCount;
                if (entradaPausada != null) entradaPausada.enabled = true;
                if (cursorPrevio == CursorLockMode.Locked) { Cursor.lockState = cursorPrevio; Cursor.visible = false; }
                RelojDeJuego.PedirEscala(escalaPrevia);
                if (EventSystem.current != null && seleccionPrevia != null) EventSystem.current.SetSelectedGameObject(seleccionPrevia);
                if (Saltada) GameLog.Line($"[Historia] escena {Capitulo.Id}/{Momento} saltada");
            }
            var fin = alTerminar; alTerminar = null;
            UiDeHistoria.Quitar(gameObject);
            if (avisar) fin?.Invoke();
        }

        float ultimoToque = -10f;

        void Update()
        {
            if (SP.Presentation.Pausa.Abierta || Time.frameCount == cuadroDeContinuar) return;
            var kb = Keyboard.current;
            var mouse = Mouse.current;
            var pad = Gamepad.current;
            bool avanzar = kb != null && (kb.spaceKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame)
                || pad != null && pad.buttonSouth.wasPressedThisFrame
                // el clic sobre SALTAR (franja de arriba) lo atiende el boton
                || mouse != null && mouse.leftButton.wasPressedThisFrame && mouse.position.ReadValue().y < Screen.height * 0.89f;
            // Con el dedo: el toque avanza igual que el clic; si el navegador lo repite como clic un instante despues, no cuenta dos veces.
            var dedo = Touchscreen.current;
            if (dedo != null && dedo.primaryTouch.press.wasPressedThisFrame)
            {
                ultimoToque = Time.unscaledTime;
                avanzar |= dedo.primaryTouch.position.ReadValue().y < Screen.height * 0.89f;
            }
            else if (mouse != null && mouse.leftButton.wasPressedThisFrame && Time.unscaledTime - ultimoToque < 0.5f) avanzar = false;
            bool saltar = pad != null && pad.buttonNorth.wasPressedThisFrame;
            Tick(UiDeHistoria.Paso, avanzar, saltar);
        }

        void OnDestroy() { if (Activa == this) Activa = null; SP.Presentation.Pausa.Quitar(this); }

        // ---------------------------------------------------------------- pausa comun (manda sobre el modo de abajo)
        int cuadroDeContinuar = -1;
        bool SP.Presentation.IAnfitrionDePausa.PuedePausar => !Cerrada;
        bool SP.Presentation.IAnfitrionDePausa.QuiereElPuntero => false;
        bool SP.Presentation.IAnfitrionDePausa.EnRed => SP.Red.Sesion.EnRed;
        bool SP.Presentation.IAnfitrionDePausa.AtrasAntesDePausar() => false;
        void SP.Presentation.IAnfitrionDePausa.AlCambiarLaPausa(bool abierta)
        {
            if (!abierta) cuadroDeContinuar = Time.frameCount;
            if (audioDeEscena == null) return;
            if (abierta) audioDeEscena.Pause(); else audioDeEscena.UnPause();
        }
        void SP.Presentation.IAnfitrionDePausa.AccionesDePausa(System.Collections.Generic.List<SP.Presentation.AccionDePausa> lista)
            => lista.Add(new SP.Presentation.AccionDePausa("REINICIAR", () => { reloj = 0f; Mostrar(0); }));
        string SP.Presentation.IAnfitrionDePausa.RotuloDeSalida => "VOLVER AL MENÚ";
        void SP.Presentation.IAnfitrionDePausa.Salir()
        {
            Cerrar(false);
            SceneLoader.CargarDirecto("SC_MainMenu");
        }
    }
}
