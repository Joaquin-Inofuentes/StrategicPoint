using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using SP.Presentation;
using SP.UI;

namespace SP.EditorTools
{
    // Fase 4, area B: la misma pausa en todas las pantallas. Sin entrar a Play, sobre el prefab comun; el recorrido por todas
    // las escenas, con las mismas reglas (RevisarPausaF4), esta en ProbarPausaEnEscenas.
    public static partial class ChecksCoherencia
    {
        static readonly (string objeto, string texto)[] ColumnaF4 =
        {
            ("ContinueButton", "CONTINUAR"), ("REINICIAR", "REINICIAR"), ("SettingsButton", "CONFIGURACIONES"), ("MenuButton", "VOLVER AL MENÚ"),
        };

        // Orden de arriba a abajo, textos y que nada de lo que hay en pantalla se dibuje por encima del lienzo de la pausa.
        public static List<string> RevisarPausaF4(PauseController pc)
        {
            var f = new List<string>();
            var panel = pc.PanelDePausa.transform;
            var activos = panel.Cast<Transform>().Where(t => t.gameObject.activeSelf && t.GetComponent<Button>() != null)
                .Cast<RectTransform>().OrderByDescending(r => r.anchoredPosition.y).ToList();
            var primeros = activos.Take(ColumnaF4.Length).Select(r => r.name).ToArray();
            if (!primeros.SequenceEqual(ColumnaF4.Select(c => c.objeto))) f.Add("orden: " + string.Join(", ", activos.Select(r => r.name)));
            foreach (var (objeto, texto) in ColumnaF4)
            {
                var t = panel.Find(objeto);
                var rotulo = t != null ? t.GetComponentInChildren<Text>(true) : null;
                if (rotulo == null || rotulo.text != texto) f.Add($"texto de {objeto}: '{(rotulo == null ? "falta" : rotulo.text)}' (va '{texto}')");
            }
            var mio = pc.GetComponentInParent<Canvas>().rootCanvas;
            foreach (var c in Object.FindObjectsByType<Canvas>(FindObjectsInactive.Exclude))
                if (c.isRootCanvas && c != mio && c.enabled && c.renderMode == RenderMode.ScreenSpaceOverlay && c.sortingOrder >= mio.sortingOrder
                    && c.GetComponentsInChildren<Graphic>(false).Any(g => g.enabled && g.color.a > 0.05f))
                    f.Add($"'{c.name}' (orden {c.sortingOrder}) se dibuja sobre la pausa ({mio.sortingOrder})");
            return f;
        }

        [Coherencia("F4-B-ORDEN CONTINUAR, REINICIAR, CONFIGURACIONES y VOLVER AL MENU, en ese orden, a 1280x720 y 844x390, con y sin modo")]
        static List<string> F4PausaOrden()
        {
            var f = new List<string>();
            foreach (bool conModo in new[] { true, false })
                using (var p = new PausaDePrueba(conModo))
                {
                    p.Pc.Abrir(Pausa.PorTecla);
                    foreach (var (w, h) in new[] { (1280, 720), (844, 390), (390, 844) })
                    {
                        p.Medir(w, h);
                        foreach (var x in RevisarPausaF4(p.Pc)) f.Add($"{(conModo ? "con modo" : "campana")} {w}x{h}: {x}");
                    }
                    if (p.Pc.GetComponentInParent<Canvas>().rootCanvas.sortingOrder != PauseController.OrdenDeLaPausa) f.Add("el lienzo de la pausa no tiene su orden");
                    if (p.Pc.BotonReiniciar == null || !p.Pc.BotonReiniciar.interactable) f.Add("REINICIAR apagado fuera de linea");
                    p.Pc.OnContinueClicked();
                }
            return f;
        }

        [Coherencia("F4-B-LINEA en linea la pausa no frena el reloj ni calla la partida, y el reloj repuesto fuera de linea se vuelve a frenar")]
        static List<string> F4PausaEnLinea()
        {
            var f = new List<string>();
            using (var p = new PausaDePrueba(true))
            {
                p.Anfitrion.Red = true;
                Time.timeScale = 1f;
                p.Pc.Abrir(Pausa.PorTecla);
                if (Time.timeScale != 1f) f.Add("en linea la pausa frena el reloj (" + Time.timeScale + ")");
                if (AudioListener.pause) f.Add("en linea la pausa calla la partida");
                p.Pc.SostenerElTiempo();
                if (Time.timeScale != 1f) f.Add("en linea la pausa abierta frena el reloj despues");
                p.Pc.OnContinueClicked();
                p.Anfitrion.Red = false;
                p.Pc.Abrir(Pausa.PorTecla);
                Time.timeScale = 0.25f;   // una camara lenta o una cinematica escriben con la pausa abierta
                p.Pc.SostenerElTiempo();
                if (Time.timeScale != 0f) f.Add("con la pausa abierta algo pudo reponer el reloj");
                p.Pc.OnContinueClicked();
            }
            return f;
        }

        [Coherencia("F4-B-AJUSTES Configuraciones trae horizonte estable, los controles y la reasignacion, y VER CONTROLES vuelve a Configuraciones")]
        static List<string> F4PausaAjustes()
        {
            var f = new List<string>();
            bool habia = PlayerPrefs.HasKey(SP.Secuencias.Secuencia.ClaveDeComodidad);
            int previo = PlayerPrefs.GetInt(SP.Secuencias.Secuencia.ClaveDeComodidad, 0);
            using (var p = new PausaDePrueba(true))
            {
                try
                {
                    var pc = p.Pc;
                    pc.Abrir(Pausa.PorTecla);
                    pc.OnSettingsClicked();
                    var panel = pc.PanelDeAjustes.transform;
                    Button B(string n) { var t = SP.Core.BuscarHijo.Ruta(panel, n); return t != null ? t.GetComponent<Button>() : null; }
                    foreach (var n in new[] { PanelAjustesExtra.BotonHorizonte, PanelAjustesExtra.BotonVerControles, PanelAjustesExtra.BotonControles })
                        if (B(n) == null) f.Add("configuraciones no trae " + n);
                    if (f.Count > 0) return f;
                    bool antes = PanelAjustesExtra.HorizonteEstable;
                    B(PanelAjustesExtra.BotonHorizonte).onClick.Invoke();
                    if (PanelAjustesExtra.HorizonteEstable == antes || !pc.IsPaused) f.Add("horizonte estable no cambia sin salir de la pausa");
                    B(PanelAjustesExtra.BotonVerControles).onClick.Invoke();
                    if (!Activo(pc.PanelDeControles) || Activo(pc.PanelDeAjustes)) f.Add("VER CONTROLES no muestra la tabla");
                    pc.OnControlsBackClicked();
                    if (!Activo(pc.PanelDeAjustes) || Activo(pc.PanelDeControles) || Activo(pc.PanelDePausa)) f.Add("volver de los controles no deja Configuraciones");
                    pc.OnSettingsBackClicked();
                    if (!Activo(pc.PanelDePausa)) f.Add("volver de Configuraciones no deja la pausa");
                    pc.OnContinueClicked();
                }
                finally
                {
                    if (habia) PlayerPrefs.SetInt(SP.Secuencias.Secuencia.ClaveDeComodidad, previo); else PlayerPrefs.DeleteKey(SP.Secuencias.Secuencia.ClaveDeComodidad);
                    PlayerPrefs.Save();
                }
            }
            return f;
        }
    }
}
