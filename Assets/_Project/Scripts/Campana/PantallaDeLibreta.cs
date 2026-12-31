using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using SP.Core;
using SP.Historia;
using SP.UI;

namespace SP.Campana
{
    // Menu de LA LIBRETA: actos arriba, las tres campanas del acto con sus misiones y la hoja de la mision elegida. Muestra y avisa; que se
    // puede jugar lo decide MisionActiva.
    public sealed class PantallaDeLibreta : MonoBehaviour
    {
        static readonly Color Papel = new Color(0.93f, 0.89f, 0.78f), Tinta = new Color(0.16f, 0.14f, 0.12f), Ambar = new Color(0.96f, 0.82f, 0.45f),
            Tarjeta = new Color(0.20f, 0.24f, 0.28f, 1f), Elegida = new Color(0.44f, 0.35f, 0.14f, 1f), Cerrada = new Color(0.12f, 0.13f, 0.15f, 1f), Lista = new Color(0.16f, 0.32f, 0.22f, 1f);

        public static PantallaDeLibreta Activa { get; private set; }
        static MisionDeActo ultima;
        static bool volvioDeMision;

        public MisionDeActo Mision { get; private set; }
        public int Acto { get; private set; }
        public Button Empezar { get; private set; }
        public Button EnLinea { get; private set; }
        public System.Action<MisionDeActo> AlEmpezar = MisionActiva.Jugar;   // la sala en red pone el suyo
        RectTransform hoja;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar()
        {
            Activa = null; ultima = null; volvioDeMision = false;
            SceneManager.sceneLoaded -= AlCargar;
            SceneManager.sceneLoaded += AlCargar;
        }

        // Al salir de una mision hacia el menu se vuelve a la libreta, en la que sigue.
        static void AlCargar(Scene s, LoadSceneMode modo)
        {
            if (ultima != null && s.name == ultima.Mapa) { volvioDeMision = true; return; }
            if (s.name != "SC_MainMenu" || !volvioDeMision) return;
            volvioDeMision = false;
            var siguiente = Libreta.Siguiente(ultima);
            Abrir().Mostrar(MisionActiva.Hecha(ultima) && siguiente != null ? siguiente : ultima);
        }

        public static PantallaDeLibreta Abrir()
        {
            if (Activa != null) return Activa;
            var lienzo = UiDeHistoria.Lienzo("PantallaDeLibreta", 510, new Vector2(1280f, 720f));
            Activa = lienzo.gameObject.AddComponent<PantallaDeLibreta>();
            var fondo = UiDeHistoria.Caja(lienzo.transform, "Fondo", new Color(0.045f, 0.05f, 0.06f, 1f), true);
            UiDeHistoria.Anclar(fondo.rectTransform, 0f, 0f, 1f, 1f, -400f);
            MisionDeActo primera = null;
            foreach (var m in Libreta.Misiones) if (primera == null && MisionActiva.Abierta(m) && !MisionActiva.Hecha(m)) primera = m;
            Activa.Mostrar(primera ?? Libreta.Por(0));
            return Activa;
        }

        public void Mostrar(MisionDeActo m)
        {
            Mision = m; Acto = m.Campana.Acto.Numero;
            if (hoja != null) { hoja.gameObject.SetActive(false); UiDeHistoria.Quitar(hoja.gameObject); }
            hoja = new GameObject("Hoja", typeof(RectTransform)).GetComponent<RectTransform>();
            hoja.SetParent(transform, false);
            UiDeHistoria.Anclar(hoja, 0f, 0f, 1f, 1f);
            var acto = m.Campana.Acto;

            Poner(hoja, "Titulo", Libreta.Titulo, 34, Ambar, 0.03f, 0.92f, 0.40f, 0.985f, FontStyle.Bold);
            var volver = UiDeHistoria.Boton(hoja, "Volver", "VOLVER  [ESC]", 18, UiKit.Neutro, Cerrar);
            UiDeHistoria.Anclar((RectTransform)volver.transform, 0.84f, 0.925f, 0.97f, 0.98f);

            var actos = Libreta.Actos;
            for (int i = 0; i < actos.Count; i++)
            {
                var a = actos[i];
                var b = UiDeHistoria.Boton(hoja, "Acto" + a.Numero, "ACTO " + a.Numero + "\n" + a.Titulo, 17, a == acto ? Elegida : Tarjeta, () => Mostrar(PrimeraDe(a)));
                UiDeHistoria.Anclar((RectTransform)b.transform, 0.03f + i * 0.19f, 0.81f, 0.21f + i * 0.19f, 0.905f);
            }
            Poner(hoja, "Inspiracion", acto.Inspiracion + "   ·   " + acto.Quien, 17, Ambar, 0.03f, 0.765f, 0.97f, 0.803f, FontStyle.Normal);
            Poner(hoja, "Contexto", acto.Contexto, 16, new Color(0.78f, 0.80f, 0.84f), 0.03f, 0.69f, 0.97f, 0.765f, FontStyle.Normal);

            for (int c = 0; c < acto.Campanas.Length; c++)
            {
                var campana = acto.Campanas[c];
                float y1 = 0.67f - c * 0.215f;
                Poner(hoja, "Campana" + c, campana.Titulo, 19, Ambar, 0.03f, y1 - 0.045f, 0.52f, y1, FontStyle.Bold);
                Poner(hoja, "Resumen" + c, campana.Resumen, 14, new Color(0.70f, 0.73f, 0.78f), 0.03f, y1 - 0.082f, 0.52f, y1 - 0.045f, FontStyle.Normal);
                for (int i = 0; i < campana.Misiones.Length; i++)
                {
                    var x = campana.Misiones[i];
                    bool abierta = MisionActiva.Abierta(x), hecha = MisionActiva.Hecha(x);
                    var b = UiDeHistoria.Boton(hoja, x.Id, x.Titulo + "\n" + (hecha ? "ANOTADA" : abierta ? "DISPONIBLE" : "CERRADA"), 15,
                        x == m ? Elegida : hecha ? Lista : abierta ? Tarjeta : Cerrada, () => Mostrar(x));
                    UiDeHistoria.Anclar((RectTransform)b.transform, 0.03f + i * 0.165f, y1 - 0.18f, 0.185f + i * 0.165f, y1 - 0.09f);
                }
            }

            var papel = UiDeHistoria.Caja(hoja, "Papel", Papel);
            UiDeHistoria.Anclar(papel.rectTransform, 0.55f, 0.03f, 0.97f, 0.67f);
            Poner(papel.transform, "Mision", m.Titulo, 27, Tinta, 0.05f, 0.87f, 0.95f, 0.97f, FontStyle.Bold);
            Poner(papel.transform, "Donde", NombreDelMapa(m.Mapa) + "   ·   " + m.Clima.ToString().ToUpperInvariant(), 15, new Color(0.45f, 0.38f, 0.28f), 0.05f, 0.81f, 0.95f, 0.87f, FontStyle.Normal);
            var texto = Poner(papel.transform, "Antes", "“" + m.Antes + "”" + (MisionActiva.Hecha(m) ? "\n\n“" + m.Despues + "”" : ""), 18, Tinta, 0.05f, 0.46f, 0.95f, 0.80f, FontStyle.Normal);
            texto.alignment = TextAnchor.UpperLeft;
            var pasos = new System.Text.StringBuilder();
            for (int i = 0; i < m.Objetivos.Length; i++) pasos.Append(i + 1).Append(". ").Append(m.Objetivos[i].Texto).Append('\n');
            Poner(papel.transform, "Objetivos", pasos.ToString(), 15, new Color(0.30f, 0.24f, 0.16f), 0.05f, 0.18f, 0.95f, 0.45f, FontStyle.Normal).alignment = TextAnchor.UpperLeft;
            bool puede = MisionActiva.Abierta(m);
            Empezar = UiDeHistoria.Boton(papel.transform, "Empezar", puede ? "EMPEZAR" : "TERMINÁ LA ANTERIOR", 22, puede ? UiKit.Primario : UiKit.Neutro, () => { if (MisionActiva.Abierta(Mision)) { ultima = Mision; AlEmpezar(Mision); } });
            Empezar.interactable = puede;
            UiDeHistoria.Anclar((RectTransform)Empezar.transform, 0.05f, 0.04f, 0.53f, 0.15f);
            // La misma mision con otros: la sala de siempre, ya con esta elegida. El invitado no necesita tenerla abierta.
            EnLinea = UiDeHistoria.Boton(papel.transform, "EnLinea", "CO-OP EN LÍNEA", 20, UiKit.Neutro, () => SP.Zombis.MenuSalaZombi.Abrir(transform, EnLinea, SP.Red.CampanaEnRed.PrimeraDeLibreta + (puede ? Mision.Numero : 0)));
            UiDeHistoria.Anclar((RectTransform)EnLinea.transform, 0.56f, 0.04f, 0.95f, 0.15f);
            UiKit.Elegir(puede ? Empezar : volver);
        }

        static MisionDeActo PrimeraDe(ActoDeLibreta a)
        {
            foreach (var c in a.Campanas) foreach (var m in c.Misiones) if (!MisionActiva.Hecha(m)) return m;
            return a.Campanas[0].Misiones[0];
        }

        static string NombreDelMapa(string escena)
        {
            switch (escena)
            {
                case "SC_Dominio": return "CRUCE DE CAMINOS";
                case "SC_DominioBruma": return "CIUDADELA";
                case "SC_Bandera_Rio": return "PASO DEL RÍO";
                default: return "LA CANTERA";
            }
        }

        static Text Poner(Transform padre, string nombre, string texto, int cuerpo, Color color, float x0, float y0, float x1, float y1, FontStyle estilo)
        {
            var t = UiDeHistoria.Texto(padre, nombre, texto, cuerpo, color, TextAnchor.MiddleLeft, estilo);
            UiDeHistoria.Anclar(t.rectTransform, x0, y0, x1, y1);
            return t;
        }

        void Update()
        {
            var k = Keyboard.current; var pad = Gamepad.current;
            if (SP.UI.Inicio.Atras.Primero == null && ((k != null && k.escapeKey.wasPressedThisFrame) || (pad != null && pad.buttonEast.wasPressedThisFrame))) Cerrar();   // con el lobby encima, ESC es del lobby
        }

        public void Cerrar() { Activa = null; UiDeHistoria.Quitar(gameObject); }
        void OnDestroy() { if (Activa == this) Activa = null; }
    }
}
