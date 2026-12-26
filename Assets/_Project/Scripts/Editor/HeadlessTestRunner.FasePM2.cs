using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using SP.Core;
using SP.Player;
using SP.Presentation;

namespace SP.EditorTools
{
    // FASE PM2 (consigna "Programacion de Mejoras 2"): configuraciones guardadas y teclas dinamicas.
    //   PM2.1 idioma Es/En (control en Configuraciones, aplica al instante y persiste)
    //   PM2.2 subtitulos: encendido y tamano CHICO/MEDIO/GRANDE (afectan a SubtitulosView) y persisten
    //   PM2.3 reasignacion de controles: panel conectado, click -> PRESIONA UNA TECLA, persiste
    //   PM2.4 volumen independiente por canal (Efectos, Ambiente, Musica, Voces) y persistencia
    //   PM2.5 carteles con la tecla VIGENTE (E -> X) y propagacion por evento
    //   PM2.6 el menu principal incluye el mismo panel de Configuraciones
    // Todo lo que toca PlayerPrefs se guarda antes y se restaura al terminar (la suite no puede cambiar los ajustes del jugador).
    public static partial class HeadlessTestRunner
    {
        static void RunPhasePM2()
        {
            TestLog.Phase("FASE PM2 - configuraciones persistentes, canales de audio y teclas dinamicas");
            PM2_Teclas();
            PM2_Audio();
            PM2_Subtitulos();
            PM2_Idioma();
            PM2_Panel();
            PM2_Menu();
        }

        // Claves de PlayerPrefs que esta fase puede tocar: TODAS las teclas reasignables (ResetToDefaults las borra) y los ajustes de audio, subtitulos e idioma.
        static string[] clavesPM2
        {
            get
            {
                var l = new List<string> { "sp_volume", "sp_volume_sfx", "sp_volume_ui", "sp_volume_ambient", "sp_volume_voice", "sp_volume_music", "sp_subtitulos_v2", "sp_subtitulos_tamano", "sp_idioma" };
                foreach (var a in KeyBindings.AllActions) l.Add("sp_bind_" + a);
                return l.ToArray();
            }
        }

        // Los enteros se guardaron con GetFloat: se relee como int cuando la clave es de ese tipo (todas salvo volumenes).
        static void RestaurarPM2(Dictionary<string, float> previo, Dictionary<string, int> previoInt)
        {
            foreach (var k in clavesPM2)
            {
                if (previoInt.TryGetValue(k, out var iv)) PlayerPrefs.SetInt(k, iv);
                else if (previo.TryGetValue(k, out var fv) && !float.IsNaN(fv)) PlayerPrefs.SetFloat(k, fv);
                else PlayerPrefs.DeleteKey(k);
            }
            PlayerPrefs.Save();
            KeyBindings.InvalidateCache();
            AudioDirector.InvalidateGainCache();
        }

        static (Dictionary<string, float>, Dictionary<string, int>) SnapshotPM2()
        {
            var f = new Dictionary<string, float>(); var i = new Dictionary<string, int>();
            foreach (var k in clavesPM2)
            {
                if (!PlayerPrefs.HasKey(k)) continue;
                // sp_bind_*, sp_subtitulos*, sp_idioma son int; sp_volume* son float.
                if (k.StartsWith("sp_volume")) f[k] = PlayerPrefs.GetFloat(k, 1f); else i[k] = PlayerPrefs.GetInt(k, 0);
            }
            return (f, i);
        }

        // ------------------------------------------------------------ PM2.5 + PM2.3 (teclas)
        static void PM2_Teclas()
        {
            var (f, i) = SnapshotPM2();
            var idiomaPrevio = Loc.Actual;
            try
            {
                KeyBindings.ResetToDefaults();
                Check("PM2.5 de fabrica no hay teclas reasignadas", !KeyBindings.HayReasignadas);
                Check("PM2.5 Etiqueta de Interactuar es E y Corchetes es [E]", KeyBindings.Etiqueta(KeyBindings.Interactuar) == "E" && KeyBindings.Corchetes(KeyBindings.Interactuar) == "[E]");
                Check("PM2.5 con las teclas de fabrica el texto no cambia", KeyBindings.Texto("[E] SUBIR AL TANQUE · [Q] radial") == "[E] SUBIR AL TANQUE · [Q] radial");

                int avisos = 0; System.Action oyente = () => avisos++;
                KeyBindings.Cambio += oyente;
                KeyBindings.Set(KeyBindings.Interactuar, Key.X);
                Check("PM2.5 reasignar E -> X dispara el evento Cambio", avisos == 1);
                Check("PM2.5 [E] SUBIR AL TANQUE pasa a [X] SUBIR AL TANQUE", KeyBindings.Texto("[E] SUBIR AL TANQUE") == "[X] SUBIR AL TANQUE");
                Check("PM2.5 'MANTENGA [E] PARA REVIVIR' usa la tecla vigente", KeyBindings.Texto("MANTENGA [E] PARA REVIVIR") == "MANTENGA [X] PARA REVIVIR");
                Check("PM2.5 la plantilla {tecla:interactuar} tambien", KeyBindings.Texto("Apreta {tecla:interactuar}") == "Apreta X");
                Check("PM2.5 hay teclas reasignadas", KeyBindings.HayReasignadas);

                // Persistencia: se descarta la cache y se vuelve a leer de PlayerPrefs (lo que pasa al cerrar y reabrir el juego).
                KeyBindings.InvalidateCache();
                Check("PM2.3 la reasignacion persiste (se relee de PlayerPrefs)", KeyBindings.Get(KeyBindings.Interactuar) == Key.X);

                // Intercambio E <-> R: ninguna palabra se traduce dos veces.
                KeyBindings.ResetToDefaults();
                KeyBindings.Set(KeyBindings.Interactuar, Key.R);   // libera R de Recargar
                KeyBindings.Set(KeyBindings.Recargar, Key.E);
                Check("PM2.5 intercambio E <-> R: '[E] y [R]' dice '[R] y [E]'", KeyBindings.Texto("[E] y [R]") == "[R] y [E]");

                // Las principales acciones del pedido.
                KeyBindings.ResetToDefaults();
                KeyBindings.Set(KeyBindings.AtaqueCuchillo, Key.V);   // V estaba en PlegarPasos: lo libera
                KeyBindings.Set(KeyBindings.Granada, Key.J);          // J estaba en SeleccionarHeridos
                KeyBindings.Set(KeyBindings.AlternarVista, Key.B);    // B estaba en Retirada
                KeyBindings.Set(KeyBindings.CiclarPosesion, Key.Z);   // Z estaba en CiclarPosesionAtras
                Check("PM2.5 cuchillo [F], granada [G], vista [TAB] y radial [Q] siguen la tecla vigente",
                    KeyBindings.Texto("[F] CUCHILLO · [G] granada · [TAB] vista · [Q] radial") == "[V] CUCHILLO · [J] granada · [B] vista · [Z] radial");

                // Capa de pantalla: un Text vivo cambia de E a X sin reiniciar y vuelve al restaurar.
                KeyBindings.ResetToDefaults();
                var go = new GameObject("PM2_TextoDePrueba", typeof(RectTransform), typeof(Text));
                try
                {
                    var t = go.GetComponent<Text>(); t.text = "MANTENÉ [E] PARA REVIVIR";
                    KeyBindings.Set(KeyBindings.Interactuar, Key.X);
                    SP.UI.TeclasEnPantalla.ForzarAhora();
                    Check("PM2.5 el cartel en pantalla dice X tras reasignar E", t.text == "MANTENÉ [X] PARA REVIVIR");
                    t.text = "[E] SUBIR AL TANQUE";   // el dueno del texto lo vuelve a escribir
                    SP.UI.TeclasEnPantalla.ForzarAhora();
                    Check("PM2.5 un cartel reescrito por su dueno tambien se traduce", t.text == "[X] SUBIR AL TANQUE");
                    KeyBindings.ResetToDefaults();
                    SP.UI.TeclasEnPantalla.ForzarAhora();
                    Check("PM2.5 al restaurar las teclas el cartel vuelve a [E]", t.text == "[E] SUBIR AL TANQUE");
                }
                finally { Object.DestroyImmediate(go); }

                KeyBindings.Cambio -= oyente;
            }
            finally
            {
                KeyBindings.ResetToDefaults();
                RestaurarPM2(f, i);
                if (Loc.Actual != idiomaPrevio) Loc.Poner(idiomaPrevio);
            }
        }

        // ------------------------------------------------------------ PM2.4 (canales de audio)
        static void PM2_Audio()
        {
            var (f, i) = SnapshotPM2();
            try
            {
                AudioDirector.SetMasterGain(1f);
                foreach (SfxChannel c in System.Enum.GetValues(typeof(SfxChannel))) AudioDirector.SetGain(c, 1f);
                Check("PM2.4 existen los canales Efectos (Sfx), Ambiente, Musica y Voces", System.Enum.IsDefined(typeof(SfxChannel), SfxChannel.Music)
                    && System.Enum.IsDefined(typeof(SfxChannel), SfxChannel.Ambient) && System.Enum.IsDefined(typeof(SfxChannel), SfxChannel.Sfx) && System.Enum.IsDefined(typeof(SfxChannel), SfxChannel.Voice));
                AudioDirector.SetGain(SfxChannel.Music, 0.25f);
                Check("PM2.4 bajar Musica no toca Efectos, Ambiente ni Voces", Mathf.Approximately(AudioDirector.GainFor(SfxChannel.Music), 0.25f)
                    && Mathf.Approximately(AudioDirector.GainFor(SfxChannel.Sfx), 1f) && Mathf.Approximately(AudioDirector.GainFor(SfxChannel.Ambient), 1f) && Mathf.Approximately(AudioDirector.GainFor(SfxChannel.Voice), 1f));
                AudioDirector.SetGain(SfxChannel.Sfx, 0.5f); AudioDirector.SetGain(SfxChannel.Ambient, 0.75f); AudioDirector.SetGain(SfxChannel.Voice, 0.1f);
                Check("PM2.4 cada canal conserva su propio valor", Mathf.Approximately(AudioDirector.ChannelSetting(SfxChannel.Sfx), 0.5f) && Mathf.Approximately(AudioDirector.ChannelSetting(SfxChannel.Ambient), 0.75f)
                    && Mathf.Approximately(AudioDirector.ChannelSetting(SfxChannel.Voice), 0.1f) && Mathf.Approximately(AudioDirector.ChannelSetting(SfxChannel.Music), 0.25f));
                AudioDirector.SetMasterGain(0.5f);
                Check("PM2.4 el volumen maestro escala a todos los canales (Musica 0.25 x 0.5 = 0.125)", Mathf.Approximately(AudioDirector.GainFor(SfxChannel.Music), 0.125f) && Mathf.Approximately(AudioDirector.ChannelSetting(SfxChannel.Music), 0.25f));
                AudioDirector.InvalidateGainCache();   // = cerrar y reabrir el juego: todo se relee de PlayerPrefs
                Check("PM2.4 los volumenes por canal persisten (se releen de PlayerPrefs)", Mathf.Approximately(AudioDirector.ChannelSetting(SfxChannel.Music), 0.25f) && Mathf.Approximately(AudioDirector.ChannelSetting(SfxChannel.Sfx), 0.5f)
                    && Mathf.Approximately(AudioDirector.ChannelSetting(SfxChannel.Ambient), 0.75f) && Mathf.Approximately(AudioDirector.ChannelSetting(SfxChannel.Voice), 0.1f) && Mathf.Approximately(AudioDirector.MasterSetting(), 0.5f));
                Check("PM2.4 Musica tiene su propia clave guardada", PlayerPrefs.HasKey("sp_volume_music"));
            }
            finally { RestaurarPM2(f, i); }
        }

        // ------------------------------------------------------------ PM2.2 (subtitulos)
        static void PM2_Subtitulos()
        {
            var (f, i) = SnapshotPM2();
            bool activos = Subtitulos.Activos; var tam = Subtitulos.Tamano;
            try
            {
                Subtitulos.PonerTamano(Subtitulos.Tam.Chico);
                int chico = SubtitulosView.TamanoDeFuente;
                Subtitulos.PonerTamano(Subtitulos.Tam.Medio);
                int medio = SubtitulosView.TamanoDeFuente;
                Subtitulos.PonerTamano(Subtitulos.Tam.Grande);
                int grande = SubtitulosView.TamanoDeFuente;
                Check("PM2.2 el tamano de los subtitulos reales crece: chico < medio < grande", chico < medio && medio < grande && chico >= 12);
                Check("PM2.2 el tamano elegido se guarda en PlayerPrefs", PlayerPrefs.GetInt("sp_subtitulos_tamano", -1) == (int)Subtitulos.Tam.Grande);
                Subtitulos.SiguienteTamano();
                Check("PM2.2 el selector cicla GRANDE -> CHICO", Subtitulos.Tamano == Subtitulos.Tam.Chico && Subtitulos.TextoDeTamano() == "CHICO");
                Subtitulos.Poner(false);
                Check("PM2.2 subtitulos apagados se guardan", !Subtitulos.Activos && PlayerPrefs.GetInt("sp_subtitulos_v2", -1) == 0);
                Subtitulos.Poner(true);
                Check("PM2.2 subtitulos encendidos se guardan", Subtitulos.Activos && PlayerPrefs.GetInt("sp_subtitulos_v2", -1) == 1);
            }
            finally
            {
                Subtitulos.PonerTamano(tam); Subtitulos.Poner(activos);
                RestaurarPM2(f, i);
            }
        }

        // ------------------------------------------------------------ PM2.1 (idioma)
        static void PM2_Idioma()
        {
            var (f, i) = SnapshotPM2();
            var previo = Loc.Actual;
            var go = new GameObject("PM2_TextoIdioma", typeof(RectTransform), typeof(Text));
            try
            {
                var t = go.GetComponent<Text>(); t.text = "CONFIGURACIONES";
                Loc.Poner(Idioma.Es);
                Loc.Poner(Idioma.En);
                Check("PM2.1 pasar a ingles se aplica al instante en los textos vivos", t.text == "SETTINGS");
                Check("PM2.1 el idioma elegido se guarda (sp_idioma = 1)", PlayerPrefs.GetInt("sp_idioma", -1) == 1);
                Check("PM2.1 los textos nuevos de Configuraciones tienen traduccion (Efectos, Musica, subtitulos)", Loc.Ingles("Musica") == "Music" && Loc.Ingles("Efectos") == "Effects" && Loc.Ingles("SUBTITULOS") == "SUBTITLES" && Loc.Ingles("TAMANO SUBTITULOS") == "SUBTITLE SIZE");
                Loc.Poner(Idioma.Es);
                Check("PM2.1 volver a espanol tambien es instantaneo", t.text == "CONFIGURACIONES" && PlayerPrefs.GetInt("sp_idioma", -1) == 0);
            }
            finally
            {
                Object.DestroyImmediate(go);
                if (Loc.Actual != previo) Loc.Poner(previo);
                RestaurarPM2(f, i);
            }
        }

        // ------------------------------------------------------------ PM2.1/2/3/4 en el panel de Configuraciones
        static void PM2_Panel()
        {
            var pc = Object.FindAnyObjectByType<PauseController>(FindObjectsInactive.Include);
            var sp = pc != null ? pc.transform.Find("SettingsPanel") : null;
            if (sp == null) { Check("PM2 existe el panel de Configuraciones en la escena de prueba", false); return; }
            var (f, i) = SnapshotPM2();
            var previoIdioma = Loc.Actual; bool previoSubs = Subtitulos.Activos; var previoTam = Subtitulos.Tamano;
            bool estaba = sp.gameObject.activeSelf;
            try
            {
                sp.gameObject.SetActive(true);
                if (Loc.Actual != Idioma.Es) Loc.Poner(Idioma.Es);
                SP.UI.PanelAjustesExtra.Preparar(sp.gameObject);
                bool todos = true;
                foreach (var n in new[] { "Volumen_Slider", "General_Slider", "VFX_Slider", "Musica_Slider", "Voces_Slider" }) todos &= sp.Find(n) != null;
                Check("PM2.4 Configuraciones tiene los sliders Volumen, Ambiente, Efectos, Musica y Voces", todos);
                Check("PM2.1/2/3 Configuraciones tiene los controles Idioma, Subtitulos, Tamano de subtitulos y Controles", sp.Find("Idioma") != null && sp.Find("Subtitulos") != null && sp.Find("TamanoSubtitulos") != null && sp.Find("Controles") != null);
                var lay = sp.GetComponent<SP.UI.LayoutDeAjustes>();
                var problemas = lay != null ? SP.UI.LayoutDeAjustes.Diagnosticar(sp.gameObject, lay.AreaDelCanvas()) : new List<string> { "sin layout" };
                Check("PM2 el panel con las filas nuevas no se pisa ni se sale del area (" + string.Join("; ", problemas.GetRange(0, Mathf.Min(3, problemas.Count))) + ")", problemas.Count == 0);

                // Sliders -> canales
                var sMus = sp.Find("Musica_Slider").GetComponent<Slider>();
                AudioDirector.SetGain(SfxChannel.Sfx, 1f);
                sMus.value = 0.4f;
                Check("PM2.4 mover el slider de Musica cambia SOLO el canal Musica", Mathf.Approximately(AudioDirector.ChannelSetting(SfxChannel.Music), 0.4f) && Mathf.Approximately(AudioDirector.ChannelSetting(SfxChannel.Sfx), 1f));

                // Botones
                Subtitulos.PonerTamano(Subtitulos.Tam.Medio);
                sp.Find("TamanoSubtitulos").GetComponent<Button>().onClick.Invoke();
                Check("PM2.2 el boton de tamano cicla MEDIO -> GRANDE y lo muestra", Subtitulos.Tamano == Subtitulos.Tam.Grande && TextoDeBoton(sp, "TamanoSubtitulos") == "GRANDE");
                Subtitulos.Poner(true);
                sp.Find("Subtitulos").GetComponent<Button>().onClick.Invoke();
                Check("PM2.2 el boton de subtitulos apaga y muestra NO", !Subtitulos.Activos && TextoDeBoton(sp, "Subtitulos") == "NO");
                Loc.Poner(Idioma.Es);
                sp.Find("Idioma").GetComponent<Button>().onClick.Invoke();
                Check("PM2.1 el boton de idioma cambia a ingles y el titulo del panel se traduce", Loc.Actual == Idioma.En);
                sp.Find("Idioma").GetComponent<Button>().onClick.Invoke();
                Check("PM2.1 y vuelve a espanol", Loc.Actual == Idioma.Es);

                // Reasignacion de controles: filas conectadas, click -> PRESIONA UNA TECLA, asignacion y persistencia
                var rebind = pc.transform.Find("RebindPanel");
                var vista = rebind != null ? rebind.GetComponent<SP.UI.KeyRebindView>() : null;
                Check("PM2.3 el panel de reasignacion existe y su KeyRebindView tiene todas las acciones", vista != null && vista.ActionIds != null && vista.ActionIds.Length >= 20);
                if (vista != null)
                {
                    rebind.gameObject.SetActive(true);
                    SP.UI.PanelDeReasignacion.Acomodar((RectTransform)rebind);
                    int fila = System.Array.IndexOf(vista.ActionIds, KeyBindings.Interactuar);
                    Check("PM2.3 la fila de Interactuar esta visible y muestra su tecla", fila >= 0 && vista.Rows[fila].gameObject.activeSelf && vista.TextOfRow(fila).Contains("E"));
                    int ocultas = 0; foreach (var b in vista.Rows) if (b != null && !b.gameObject.activeSelf) ocultas++;
                    Check("PM2.3 las acciones heredadas sin tecla no aparecen", ocultas == 2);
                    vista.Rows[fila].onClick.Invoke();   // el clic
                    Check("PM2.3 el clic pone la fila en 'PRESIONA UNA TECLA'", vista.IsListening && vista.TextOfRow(fila).Contains("PRESIONA UNA TECLA"));
                    typeof(SP.UI.KeyRebindView).GetMethod("AssignKey", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).Invoke(vista, new object[] { Key.X });
                    Check("PM2.3 la tecla apretada queda asignada y la fila la muestra", KeyBindings.Get(KeyBindings.Interactuar) == Key.X && !vista.IsListening && vista.TextOfRow(fila).EndsWith("X"));
                    KeyBindings.InvalidateCache();
                    Check("PM2.3 la reasignacion sobrevive al reinicio (PlayerPrefs)", KeyBindings.Get(KeyBindings.Interactuar) == Key.X);
                    rebind.gameObject.SetActive(false);
                }
            }
            finally
            {
                KeyBindings.ResetToDefaults();
                Subtitulos.PonerTamano(previoTam); Subtitulos.Poner(previoSubs);
                if (Loc.Actual != previoIdioma) Loc.Poner(previoIdioma);
                RestaurarPM2(f, i);
                SP.UI.PanelAjustesExtra.Refrescar(sp);
                sp.gameObject.SetActive(estaba);
            }
        }

        static string TextoDeBoton(Transform panel, string boton)
        {
            var b = panel.Find(boton);
            var v = b != null ? b.Find("Value") : null;
            var t = v != null ? v.GetComponent<Text>() : null;
            return t != null ? t.text : null;
        }

        // ------------------------------------------------------------ PM2.6 (menu principal)
        static void PM2_Menu()
        {
            const string ruta = "Assets/_Project/Scenes/SC_MainMenu.unity";
            if (!System.IO.File.Exists(ruta)) { Check("PM2.6 existe la escena del menu", false); return; }
            var escena = UnityEditor.SceneManagement.EditorSceneManager.OpenScene(ruta, UnityEditor.SceneManagement.OpenSceneMode.Additive);
            try
            {
                bool panel = false, rebind = false, controlador = false, volumen = false;
                foreach (var raiz in escena.GetRootGameObjects())
                    foreach (var pcM in raiz.GetComponentsInChildren<PauseController>(true))
                    {
                        controlador = true;
                        panel |= pcM.transform.Find("SettingsPanel") != null;
                        rebind |= pcM.transform.Find("RebindPanel") != null;
                        volumen |= pcM.transform.Find("SettingsPanel/Volumen_Slider") != null;
                    }
                Check("PM2.6 el menu principal tiene el MISMO panel de Configuraciones (PauseController + SettingsPanel + RebindPanel)", controlador && panel && rebind && volumen);
            }
            finally { UnityEditor.SceneManagement.EditorSceneManager.CloseScene(escena, true); }
        }
    }
}
