using UnityEngine;
using UnityEngine.UI;
using SP.Presentation;

namespace SP.UI
{
    // PM2 (consigna): Configuraciones con
    //   a) IDIOMA Es/En (aplica al instante: Loc.Poner reescribe todos los Text vivos),
    //   b) TAMANO DE SUBTITULOS (CHICO / MEDIO / GRANDE) y SUBTITULOS si/no, que afectan a SubtitulosView (los subtitulos reales),
    //   c) CONTROLES: abre el panel de reasignacion de teclas (KeyRebindView),
    //   d) volumen por canal: General(maestro) + Ambiente, Efectos, Musica y Voces.
    // El mismo panel lo usan la pausa y el menu principal (PauseController en modo menu), asi que todo se agrega aca, de forma idempotente.
    public static partial class PanelAjustesExtra
    {
        public const string FilaMusica = "Musica", BotonSubtitulos = "Subtitulos", BotonTamanoSubtitulos = "TamanoSubtitulos", BotonControles = "Controles", BotonAyudas = "Ayudas";
        public const string BotonHorizonte = "HorizonteEstable", BotonVerControles = "VerControles";
        public static bool HorizonteEstable => PlayerPrefs.GetInt(SP.Secuencias.Secuencia.ClaveDeComodidad, 0) == 1;

        // Nombres de los controles de volumen por canal (el nombre es el del Text/Slider de la escena; la etiqueta que se ve es otra).
        public static readonly string[] NombresDeCanales = { "General", "VFX", "Musica", "Voces" };

        static void PrepararPM2(RectTransform panel)
        {
            var font = SP.Presentation.FuentesBelicas.Para(0);

            PrepararFase4(panel, font);

            // Los cuatro canales (Ambiente, Efectos, Musica, Voces). En las escenas de juego General / VFX / Voces ya estaban y las conecta
            // PauseController al abrir; las que falten (menu principal, escenas nuevas) se crean y se conectan aca.
            ConstruirCanalSiFalta(panel, font, "General", "Ambiente", SP.Presentation.SfxChannel.Ambient);
            ConstruirCanalSiFalta(panel, font, "VFX", "Efectos", SP.Presentation.SfxChannel.Sfx);
            ConstruirCanalSiFalta(panel, font, FilaMusica, "Musica", SP.Presentation.SfxChannel.Music);
            ConstruirCanalSiFalta(panel, font, "Voces", "Voces", SP.Presentation.SfxChannel.Voice);
            Rotular(panel, "General", "Ambiente");
            Rotular(panel, "VFX", "Efectos");
            Rotular(panel, FilaMusica, "Musica");
            Rotular(panel, "Voces", "Voces");

            if (SP.Core.BuscarHijo.Ruta(panel, BotonSubtitulos) == null)
            {
                Boton(panel, font, BotonSubtitulos, SP.Core.Loc.T("SUBTITULOS"), () =>
                {
                    Subtitulos.Poner(!Subtitulos.Activos);
                    SP.Presentation.AudioDirector.PlayUi2D(SP.Presentation.SfxKind.UiClick, 0.55f, 1f);
                    if (Subtitulos.Activos) SubtitulosView.VistaPrevia();
                    Refrescar(panel);
                });
                Boton(panel, font, BotonTamanoSubtitulos, SP.Core.Loc.T("TAMANO SUBTITULOS"), () =>
                {
                    Subtitulos.SiguienteTamano();
                    SP.Presentation.AudioDirector.PlayUi2D(SP.Presentation.SfxKind.UiClick, 0.55f, 1f);
                    SubtitulosView.Limpiar();
                    SubtitulosView.VistaPrevia();
                    Refrescar(panel);
                });
            }
            if (SP.Core.BuscarHijo.Ruta(panel, BotonAyudas) == null)
            {
                // 2026-12-14: imagenes animadas de ayuda (solo la tecla como texto); se pueden apagar desde aca.
                Boton(panel, font, BotonAyudas, SP.Core.Loc.T("AYUDAS EN PANTALLA"), () =>
                {
                    AyudasContextuales.PonerActivas(!AyudasContextuales.Activas);
                    SP.Presentation.AudioDirector.PlayUi2D(SP.Presentation.SfxKind.UiClick, 0.55f, 1f);
                    Refrescar(panel);
                });
            }
            if (SP.Core.BuscarHijo.Ruta(panel, BotonControles) == null)
            {
                Boton(panel, font, BotonControles, SP.Core.Loc.T("CONTROLES"), () =>
                {
                    SP.Presentation.AudioDirector.PlayUi2D(SP.Presentation.SfxKind.UiClick, 0.55f, 1f);
                    var pc = panel.GetComponentInParent<SP.Presentation.PauseController>();
                    if (pc != null) pc.OnRebindClicked();
                });
            }
        }

        // Fase 4: lo que antes estaba suelto en la pausa (horizonte estable, ver los controles) vive en Configuraciones.
        static void PrepararFase4(RectTransform panel, Font font)
        {
            if (SP.Core.BuscarHijo.Ruta(panel, BotonHorizonte) == null)
                Boton(panel, font, BotonHorizonte, SP.Core.Loc.T("HORIZONTE ESTABLE"), () =>
                {
                    bool si = !HorizonteEstable;
                    PlayerPrefs.SetInt(SP.Secuencias.Secuencia.ClaveDeComodidad, si ? 1 : 0); PlayerPrefs.Save();
                    var mision = Object.FindAnyObjectByType<SP.Secuencias.Secuencia>();
                    if (mision != null) mision.PonerComodidad(si);
                    SP.Presentation.AudioDirector.PlayUi2D(SP.Presentation.SfxKind.UiClick, 0.55f, 1f);
                    Refrescar(panel);
                });
            if (SP.Core.BuscarHijo.Ruta(panel, BotonVerControles) == null)
                Boton(panel, font, BotonVerControles, SP.Core.Loc.T("VER CONTROLES"), () =>
                {
                    SP.Presentation.AudioDirector.PlayUi2D(SP.Presentation.SfxKind.UiClick, 0.55f, 1f);
                    var pc = panel.GetComponentInParent<SP.Presentation.PauseController>();
                    if (pc != null) pc.OnControlsClicked();
                });
        }

        static void Rotular(RectTransform panel, string nombre, string titulo)
        {
            var t = SP.Core.BuscarHijo.Ruta(panel, nombre + "_Label");
            var tx = t != null ? t.GetComponent<Text>() : null;
            if (tx == null) return;
            string v = SP.Core.Loc.T(titulo);
            if (tx.text != v) tx.text = v;
        }

        // Fila de volumen de un canal (mismo diseno que las otras: etiqueta, valor, barra), conectada a AudioDirector.SetGain.
        static void ConstruirCanalSiFalta(RectTransform panel, Font font, string nombre, string titulo, SP.Presentation.SfxChannel canal)
        {
            if (SP.Core.BuscarHijo.Ruta(panel, nombre + "_Slider") != null) return;
            Texto(panel, font, nombre + "_Label", SP.Core.Loc.T(titulo), 18, TextAnchor.MiddleLeft, EstiloDeAjustes.Etiqueta);
            Texto(panel, font, nombre + "_Value", "1.00", 16, TextAnchor.MiddleCenter, EstiloDeAjustes.Dorado);
            var go = UnityEngine.UI.DefaultControls.CreateSlider(new UnityEngine.UI.DefaultControls.Resources());
            go.name = nombre + "_Slider";
            go.transform.SetParent(panel, false);
            var s = go.GetComponent<Slider>();
            s.minValue = 0f; s.maxValue = 1f; s.wholeNumbers = false;
            float guardado = SP.Presentation.AudioDirector.ChannelSetting(canal);
            s.SetValueWithoutNotify(guardado);
            var valor = SP.Core.BuscarHijo.Ruta(panel, nombre + "_Value").GetComponent<Text>();
            valor.text = guardado.ToString("0.00");
            s.onValueChanged.AddListener(v =>
            {
                SP.Presentation.AudioDirector.SetGain(canal, v);
                valor.text = v.ToString("0.00");
            });
        }

        // Valores de los botones nuevos (se llama desde Refrescar).
        static void RefrescarPM2(Transform panel)
        {
            Poner(panel, BotonSubtitulos, SP.Core.Loc.T(Subtitulos.Activos ? "SI" : "NO"));
            Poner(panel, BotonTamanoSubtitulos, SP.Core.Loc.T(Subtitulos.TextoDeTamano()));
            Poner(panel, BotonControles, SP.Core.Loc.T("REASIGNAR") + "  >");
            Poner(panel, BotonAyudas, SP.Core.Loc.T(AyudasContextuales.Activas ? "SI" : "NO"));
            Poner(panel, BotonHorizonte, SP.Core.Loc.T(HorizonteEstable ? "SI" : "NO"));
            Poner(panel, BotonVerControles, ">");
            Rotular((RectTransform)panel, "General", "Ambiente");
            Rotular((RectTransform)panel, "VFX", "Efectos");
            Rotular((RectTransform)panel, FilaMusica, "Musica");
            // Los sliders de canal muestran el valor guardado de CADA canal (sin el maestro).
            SincronizarCanal(panel, "General", SP.Presentation.SfxChannel.Ambient);
            SincronizarCanal(panel, "VFX", SP.Presentation.SfxChannel.Sfx);
            SincronizarCanal(panel, FilaMusica, SP.Presentation.SfxChannel.Music);
            SincronizarCanal(panel, "Voces", SP.Presentation.SfxChannel.Voice);
        }

        static void SincronizarCanal(Transform panel, string nombre, SP.Presentation.SfxChannel canal)
        {
            var st = SP.Core.BuscarHijo.Ruta(panel, nombre + "_Slider");
            var s = st != null ? st.GetComponent<Slider>() : null;
            if (s == null) return;
            float v = SP.Presentation.AudioDirector.ChannelSetting(canal);
            if (!Mathf.Approximately(s.value, v)) s.SetValueWithoutNotify(v);
            var vt = SP.Core.BuscarHijo.Ruta(panel, nombre + "_Value");
            var tx = vt != null ? vt.GetComponent<Text>() : null;
            if (tx != null) tx.text = v.ToString("0.00");
        }

        // Idioma: el seleccionado en blanco, el otro apagado (ES / EN).
        static string TextoDeIdioma()
        {
            bool es = SP.Core.Loc.Actual == SP.Core.Idioma.Es;
            return es ? "<color=#FFFFFF>ES</color>  /  <color=#6F7685>EN</color>" : "<color=#6F7685>ES</color>  /  <color=#FFFFFF>EN</color>";
        }
    }
}
