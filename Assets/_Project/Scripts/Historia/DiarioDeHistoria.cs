using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using SP.Core;
using SP.UI;

namespace SP.Historia
{
    // Diario de historia del menu: capitulos (con las escenas para volver a verlas y la pagina del diario) y personajes.
    public sealed class DiarioDeHistoria : MonoBehaviour
    {
        public const string NombreDelBoton = "DiarioButton";
        static readonly Color Ambar = new Color(0.96f, 0.82f, 0.45f);

        public static DiarioDeHistoria Activo { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { Activo = null; botonDelMenu = null; }

        static Button botonDelMenu;
        public static Button BotonDelMenu => botonDelMenu;

        public int Capitulo { get; private set; }   // -1 = pagina de personajes
        RectTransform hoja;
        Button volverAlMenu;
        readonly List<Button> pestanas = new List<Button>();
        Component botonDeOrigen;

        // Boton arriba a la derecha del menu principal.
        public static Button PonerBoton(Transform lienzoDelMenu)
        {
            if (botonDelMenu != null && botonDelMenu.transform.parent == lienzoDelMenu) return botonDelMenu;
            Button b = null;
            b = botonDelMenu = UiDeHistoria.Boton(lienzoDelMenu, NombreDelBoton, "DIARIO DE HISTORIA", 17, new Color(0.30f, 0.24f, 0.12f, 0.96f), () => Abrir(b));
            var r = (RectTransform)b.transform;
            r.anchorMin = r.anchorMax = r.pivot = new Vector2(1f, 1f);
            r.anchoredPosition = new Vector2(-18f, -18f);
            r.sizeDelta = new Vector2(196f, 42f);
            return b;
        }

        public static DiarioDeHistoria Abrir(Component origen = null)
        {
            if (Activo != null) return Activo;
            var lienzo = UiDeHistoria.Lienzo("DiarioDeHistoria", 500, new Vector2(1280f, 720f));
            var d = lienzo.gameObject.AddComponent<DiarioDeHistoria>();
            d.botonDeOrigen = origen;
            d.Armar();
            Activo = d;
            return d;
        }

        void Armar()
        {
            var fondo = UiDeHistoria.Caja(transform, "Fondo", new Color(0.035f, 0.045f, 0.065f, 1f), true);
            UiDeHistoria.Anclar(fondo.rectTransform, 0f, 0f, 1f, 1f, -400f);
            var t = UiDeHistoria.Texto(transform, "Titulo", "DIARIO DE HISTORIA  ·  " + GuionDeCampana.Titulo, 34, Ambar, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiDeHistoria.Anclar(t.rectTransform, 0.03f, 0.89f, 0.75f, 0.98f);

            var caps = GuionDeCampana.Capitulos;
            for (int i = 0; i <= caps.Length; i++)
            {
                int n = i == caps.Length ? -1 : i;
                string texto = n < 0 ? "PERSONAJES" : ProgresoDeHistoria.Abierto(caps[i]) ? caps[i].Titulo : (i == 0 ? "PROLOGO" : "CAPITULO " + i) + " · ???";
                var b = UiDeHistoria.Boton(transform, "Pestana" + i, texto, 18, UiKit.Neutro, () => Ver(n));
                float paso = 0.83f / (caps.Length + 1), y1 = 0.865f - i * paso - (n < 0 ? 0.008f : 0f);
                UiDeHistoria.Anclar((RectTransform)b.transform, 0.03f, y1 - paso * 0.9f, 0.30f, y1);
                pestanas.Add(b);
            }
            volverAlMenu = UiDeHistoria.Boton(transform, "Volver", "VOLVER  [ESC]", 20, new Color(0.34f, 0.17f, 0.17f, 1f), Cerrar);
            UiDeHistoria.Anclar((RectTransform)volverAlMenu.transform, 0.80f, 0.90f, 0.97f, 0.97f);

            var h = UiDeHistoria.Caja(transform, "Hoja", new Color(0.08f, 0.10f, 0.14f, 1f));
            UiKit.Redondear(h);
            hoja = h.rectTransform;
            UiDeHistoria.Anclar(hoja, 0.32f, 0.04f, 0.97f, 0.865f);
            int enCurso = Mathf.Max(0, RegistroDeCampana.CapituloEnCurso);   // abre donde se quedo
            Ver(enCurso);
            UiKit.Elegir(pestanas[enCurso]);
        }

        public void Ver(int capitulo)
        {
            Capitulo = capitulo;
            SP.Sonido.Voz.Dialogo.Callar();
            for (int i = hoja.childCount - 1; i >= 0; i--)
            {
                var hijo = hoja.GetChild(i).gameObject;
                hijo.SetActive(false);
                UiDeHistoria.Quitar(hijo);
            }
            for (int i = 0; i < pestanas.Count; i++)
                pestanas[i].GetComponent<Image>().color = (i == capitulo || capitulo < 0 && i == pestanas.Count - 1) ? new Color(0.45f, 0.34f, 0.12f, 1f) : UiKit.Neutro;
            if (capitulo < 0) VerPersonajes();
            else VerCapitulo(GuionDeCampana.Capitulos[capitulo]);
        }

        void Parrafo(string texto, int tam, Color color, float x0, float y0, float x1, float y1, FontStyle estilo = FontStyle.Normal)
        {
            var t = UiDeHistoria.Texto(hoja, "Parrafo", texto, tam, color, TextAnchor.UpperLeft, estilo);
            UiDeHistoria.Anclar(t.rectTransform, x0, y0, x1, y1);
        }

        void VerCapitulo(CapituloDeCampana c)
        {
            bool abierto = ProgresoDeHistoria.Abierto(c);
            var vista = UiDeHistoria.Figura(hoja, "Vista", Fondos.De(c.Fondo));
            UiDeHistoria.Anclar(vista.rectTransform, 0.04f, 0.52f, 0.96f, 0.97f);
            vista.uvRect = new Rect(0f, 0.08f, 1f, 0.72f);
            vista.color = abierto ? Color.white : new Color(0.16f, 0.16f, 0.2f, 1f);
            Parrafo(abierto ? c.Titulo : "CAPITULO SIN ABRIR", 28, Ambar, 0.04f, 0.43f, 0.96f, 0.50f, FontStyle.Bold);
            string estado = c.Id == "dominio" && RegistroDeCampana.HayFinal ? "  ·  FINAL: " + GuionDeCampana.NombresDeFinal[(int)RegistroDeCampana.Final]
                : c.Numero == RegistroDeCampana.CapituloEnCurso ? "  ·  EN CURSO" : "";
            Parrafo(c.Mision + estado, 18, UiKit.TextoSuave, 0.04f, 0.37f, 0.96f, 0.425f);
            string pagina = !abierto ? "Jugá la misión para escribir esta página."
                : ProgresoDeHistoria.Disponible(c, Momento.Despues) ? c.Diario : "La página se escribe cuando termines la misión.";
            Parrafo(pagina, 21, Color.white, 0.04f, 0.22f, 0.96f, 0.36f, FontStyle.Italic);
            SP.Sonido.Voz.Dialogo.Decir(pagina, SP.Sonido.Voz.PrioridadDeVoz.Historia, "Doc", enPausaTambien: true);
            Escena(c, Momento.Antes, "VER ESCENA: ANTES", 0.04f, 0.34f);
            Escena(c, Momento.Despues, "VER ESCENA: DESPUES", 0.36f, 0.66f);
            if (ProgresoDeHistoria.Jugable(c))
            {
                var jugar = UiDeHistoria.Boton(hoja, "Jugar", "JUGAR ESTE CAPITULO", 18, UiKit.Primario, () => { Cerrar(); SP.Core.SceneLoader.Cargar(c.Escenas[0]); });
                UiDeHistoria.Anclar((RectTransform)jugar.transform, 0.04f, 0.125f, 0.50f, 0.205f);
            }
            if (c.Id == "dominio" && RegistroDeCampana.HayFinal)
            {
                var ver = UiDeHistoria.Boton(hoja, "Final", "VER EL FINAL", 18, UiKit.Primario, () => EscenaDeHistoria.Abrir(GuionDeCampana.EscenaFinal(RegistroDeCampana.Final), Momento.Despues));
                UiDeHistoria.Anclar((RectTransform)ver.transform, 0.52f, 0.125f, 0.96f, 0.205f);
            }
            Text radio = null;
            var b = UiDeHistoria.Boton(hoja, "Radio", TextoDeRadio(), 17, UiKit.Neutro, () => { ProgresoDeHistoria.RadioActiva = !ProgresoDeHistoria.RadioActiva; radio.text = TextoDeRadio(); });
            radio = b.GetComponentInChildren<Text>();
            UiDeHistoria.Anclar((RectTransform)b.transform, 0.68f, 0.03f, 0.96f, 0.12f);
        }

        static string TextoDeRadio() => "RADIO EN MISION: " + (ProgresoDeHistoria.RadioActiva ? "SI" : "NO");

        void Escena(CapituloDeCampana c, Momento m, string texto, float x0, float x1)
        {
            bool hay = ProgresoDeHistoria.Disponible(c, m);
            var b = UiDeHistoria.Boton(hoja, m.ToString(), hay ? texto : texto + " (bloqueada)", 17, hay ? UiKit.Primario : new Color(0.16f, 0.18f, 0.22f, 1f), () =>
            {
                ProgresoDeHistoria.MarcarVisto(c, m);
                EscenaDeHistoria.Abrir(c, m);
            });
            b.interactable = hay;
            UiDeHistoria.Anclar((RectTransform)b.transform, x0, 0.03f, x1, 0.12f);
        }

        void VerPersonajes()
        {
            var gente = GuionDeCampana.Personajes;
            var fichas = new System.Collections.Generic.List<string>();
            for (int i = 0; i < gente.Length; i++)
            {
                var p = gente[i];
                bool conocido = p.Id != Quien.Tadeo || ProgresoDeHistoria.Abierto(GuionDeCampana.DeId("n1"));
                float x0 = 0.025f + (i % 2) * 0.485f, y1 = 0.975f - (i / 2) * 0.325f;
                var cara = UiDeHistoria.Figura(hoja, "Cara", Retratos.De(p.Id));
                UiDeHistoria.Anclar(cara.rectTransform, x0, y1 - 0.170f, x0 + 0.105f, y1);
                if (!conocido) cara.color = new Color(0.08f, 0.08f, 0.1f, 1f);
                Parrafo(conocido ? p.Nombre : "???", 19, Retratos.Acento(p.Id), x0 + 0.115f, y1 - 0.048f, x0 + 0.465f, y1, FontStyle.Bold);
                if (!conocido) continue;
                fichas.Add(p.Ficha);
                Parrafo(p.Rol, 16, UiKit.TextoSuave, x0 + 0.115f, y1 - 0.090f, x0 + 0.465f, y1 - 0.048f);
                Parrafo(p.Personalidad, 16, Color.white, x0 + 0.115f, y1 - 0.172f, x0 + 0.465f, y1 - 0.092f, FontStyle.Italic);
                // La ficha va debajo del retrato, a todo el ancho: a 960x540 se sigue leyendo (16 de referencia = 12 px).
                Parrafo(p.Ficha, 16, new Color(0.86f, 0.88f, 0.93f), x0, y1 - 0.315f, x0 + 0.465f, y1 - 0.182f);
            }
            foreach (var ficha in fichas) SP.Sonido.Voz.Dialogo.Decir(ficha, SP.Sonido.Voz.PrioridadDeVoz.Historia, "Narrador", enPausaTambien: true, encadenado: true);
        }

        public void Cerrar()
        {
            SP.Sonido.Voz.Dialogo.Callar();
            if (Activo == this) Activo = null;
            UiDeHistoria.Quitar(gameObject);
            if (Application.isPlaying && botonDeOrigen != null) UiKit.Elegir(botonDeOrigen);
        }

        void Update()
        {
            if (EscenaDeHistoria.Activa != null) return;
            var kb = Keyboard.current;
            var pad = Gamepad.current;
            if (kb != null && kb.escapeKey.wasPressedThisFrame || pad != null && pad.buttonEast.wasPressedThisFrame) Cerrar();
        }

        void OnDestroy() { if (Activo == this) Activo = null; }
    }
}
