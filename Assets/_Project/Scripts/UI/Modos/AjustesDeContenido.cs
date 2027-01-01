using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using SP.Presentation;

namespace SP.UI
{
    // Configuraciones > CONTENIDO: lo que se puede prender o apagar del juego, en un solo lugar. Cada boton lee y escribe el ajuste que ya
    // usa su modulo (no hay estado propio). Es otra vista del mismo panel: los botones siguen siendo hijos directos de Configuraciones.
    public static partial class PanelAjustesExtra
    {
        public const string BotonContenido = "Contenido", BotonClima = "ClimaEnNiveles", BotonTormenta = "TormentaDeCuenca",
            BotonBestiarioZombi = "BestiarioEnSalNegra", BotonBestiarioSoldados = "BestiarioEnSoldados", BotonIa = "IaDeOficiales",
            BotonPlaga = "PlagaEnSalNegra", BotonFauna = "FaunaEnNiveles", BotonGalerias = "GaleriasDeCatalogos",
            BotonEfectosMil = "EfectosDelCatalogo", BotonDecoradoMil = "DecoradoDelCatalogo",
            BotonPoligonoMil = "PoligonoDePiezas", BotonCiviles = "CivilesEnNiveles";

        static void PrepararContenido(RectTransform panel)
        {
            if (SP.Core.BuscarHijo.Ruta(panel, BotonContenido) != null) return;
            var font = FuentesBelicas.Para(0);
            var vista = panel.gameObject.AddComponent<VistaDeContenido>();
            void Interruptor(string nombre, string titulo, System.Action cambiar) => Boton(panel, font, nombre, SP.Core.Loc.T(titulo), () =>
            {
                cambiar();
                PlayerPrefs.Save();
                SP.Mensajeria.Suena.Ui(SfxKind.UiClick, 0.55f, 1f);
                Refrescar(panel);
            });
            Boton(panel, font, BotonContenido, SP.Core.Loc.T("CONTENIDO"), () => vista.Mostrar(true));
            Poner(panel, BotonContenido, "ABRIR  >");
            Interruptor(BotonClima, "CLIMA EN NIVELES", () => PonerClima(!ClimaActivo));
            Interruptor(BotonTormenta, "TORMENTA EN LA CUENCA", () => PlayerPrefs.SetInt(SP.Ambiente.TormentaDeCuenca.Clave, PlayerPrefs.GetInt(SP.Ambiente.TormentaDeCuenca.Clave, 0) == 1 ? 0 : 1));
            Interruptor(BotonBestiarioZombi, "BESTIARIO EN SAL NEGRA *", () => SP.Bestiario.BestiarioEnCampana.Activo = !SP.Bestiario.BestiarioEnCampana.Activo);
            Interruptor(BotonBestiarioSoldados, "BESTIARIO EN DOMINIO *", () => SP.Bestiario.NeutralesDeBestiario.Activo = !SP.Bestiario.NeutralesDeBestiario.Activo);
            Interruptor(BotonIa, "IA TACTICA DE OFICIALES", () => SP.Ai.Goap.InterruptorGoap.Opcion = !SP.Ai.Goap.InterruptorGoap.Opcion);
            Interruptor(BotonPlaga, "LA PLAGA EN SAL NEGRA", () => SP.Vida.Plaga.PlagaEnJuego.Activa = !SP.Vida.Plaga.PlagaEnJuego.Activa);
            Interruptor(BotonFauna, "FAUNA", () => SP.Vida.Fauna.FaunaDeNivel.Activo = !SP.Vida.Fauna.FaunaDeNivel.Activo);
            Interruptor(BotonCiviles, "CIVILES EN NIVELES", () => SP.Vida.Gente.GenteDeNivel.Activa = !SP.Vida.Gente.GenteDeNivel.Activa);
            Interruptor(BotonGalerias, "GALERIAS DE CATALOGOS", () => SP.Galerias.ListaDeGalerias.Activas = !SP.Galerias.ListaDeGalerias.Activas);
            Interruptor(BotonEfectosMil, "EFECTOS DEL CATALOGO", () => SP.Mil.Juego.ContenidoMil.Efectos = !SP.Mil.Juego.ContenidoMil.Efectos);
            Interruptor(BotonDecoradoMil, "DECORADO DEL CATALOGO", () => SP.Mil.Juego.ContenidoMil.Decorado = !SP.Mil.Juego.ContenidoMil.Decorado);
            Boton(panel, font, BotonPoligonoMil, SP.Core.Loc.T("POLIGONO DE PIEZAS"), () => SP.Mil.Juego.PoligonoDePiezas.Abrir());
            Poner(panel, BotonPoligonoMil, "ABRIR  >");
            Texto(panel, font, VistaDeContenido.Titulo, "CONTENIDO", 30, TextAnchor.MiddleCenter, EstiloDeAjustes.Dorado);
            Texto(panel, font, VistaDeContenido.Nota, SP.Core.Loc.T("* HASTA CERRAR EL JUEGO"), 15, TextAnchor.MiddleCenter, EstiloDeAjustes.Etiqueta);
            Boton(panel, font, VistaDeContenido.Volver, SP.Core.Loc.T("VOLVER"), () => vista.Mostrar(false));
            // Boton() deja el rotulo a la izquierda (fila con valor): VOLVER va centrado.
            var rotulo = SP.Core.BuscarHijo.Ruta(panel, VistaDeContenido.Volver + "/Label").GetComponent<Text>();
            rotulo.alignment = TextAnchor.MiddleCenter;
            rotulo.rectTransform.anchorMax = Vector2.one; rotulo.rectTransform.offsetMin = rotulo.rectTransform.offsetMax = Vector2.zero;
            vista.Iniciar();
        }

        // Encendido = todos los niveles de la tabla de clima con su interruptor puesto.
        static bool ClimaActivo
        {
            get
            {
                foreach (var e in SP.Ambiente.ClimaEnModos.Tabla)
                    if (PlayerPrefs.GetInt(SP.Ambiente.ClimaEnModos.Clave(e.Escena), e.Encendido ? 1 : 0) != 1) return false;
                return true;
            }
        }

        static void PonerClima(bool si)
        {
            foreach (var e in SP.Ambiente.ClimaEnModos.Tabla) PlayerPrefs.SetInt(SP.Ambiente.ClimaEnModos.Clave(e.Escena), si ? 1 : 0);
        }

        static void RefrescarContenido(Transform panel)
        {
            string SiNo(bool si) => SP.Core.Loc.T(si ? "SI" : "NO");
            Poner(panel, BotonClima, SiNo(ClimaActivo));
            Poner(panel, BotonTormenta, SiNo(PlayerPrefs.GetInt(SP.Ambiente.TormentaDeCuenca.Clave, 0) == 1));
            Poner(panel, BotonBestiarioZombi, SiNo(SP.Bestiario.BestiarioEnCampana.Activo));
            Poner(panel, BotonBestiarioSoldados, SiNo(SP.Bestiario.NeutralesDeBestiario.Activo));
            Poner(panel, BotonIa, SiNo(SP.Ai.Goap.InterruptorGoap.Opcion));
            Poner(panel, BotonPlaga, SiNo(SP.Vida.Plaga.PlagaEnJuego.Activa));
            Poner(panel, BotonFauna, SiNo(SP.Vida.Fauna.FaunaDeNivel.Activo));
            Poner(panel, BotonCiviles, SiNo(SP.Vida.Gente.GenteDeNivel.Activa));
            Poner(panel, BotonGalerias, SiNo(SP.Galerias.ListaDeGalerias.Activas));
            Poner(panel, BotonEfectosMil, SiNo(SP.Mil.Juego.ContenidoMil.Efectos));
            Poner(panel, BotonDecoradoMil, SiNo(SP.Mil.Juego.ContenidoMil.Decorado));
        }
    }

    // Cambia el panel de Configuraciones entre los ajustes generales y la vista CONTENIDO.
    public sealed class VistaDeContenido : MonoBehaviour
    {
        public const string Titulo = "Info_TituloContenido", Nota = "Info_NotaContenido", Volver = "VolverDeContenido";
        const float Ancho = 560f, Alto = 38f, Hueco = 6f;

        static readonly string[] Filas =
        {
            PanelAjustesExtra.BotonClima, PanelAjustesExtra.BotonTormenta, PanelAjustesExtra.BotonBestiarioZombi, PanelAjustesExtra.BotonBestiarioSoldados,
            PanelAjustesExtra.BotonIa, PanelAjustesExtra.BotonPlaga, PanelAjustesExtra.BotonFauna, PanelAjustesExtra.BotonCiviles, PanelAjustesExtra.BotonEfectosMil, PanelAjustesExtra.BotonDecoradoMil,
            PanelAjustesExtra.BotonPoligonoMil, PanelAjustesExtra.BotonAdaptativa, SP.UI.PanelAjustesExtra.BotonTutoriales, PanelAjustesExtra.BotonGalerias,
        };

        public bool Visible { get; private set; }
        readonly List<GameObject> ocultados = new List<GameObject>();

        bool EsDeContenido(Transform h) => h.name == Titulo || h.name == Nota || h.name == Volver || System.Array.IndexOf(Filas, h.name) >= 0;

        public void Iniciar() => Ocultar();

        void Ocultar()
        {
            foreach (Transform h in transform) if (EsDeContenido(h)) h.gameObject.SetActive(false);
        }

        public void Mostrar(bool si)
        {
            if (si == Visible) return;
            Visible = si;
            var layout = GetComponent<LayoutDeAjustes>();
            if (si)
            {
                ocultados.Clear();
                foreach (Transform h in transform)
                    if (!EsDeContenido(h) && h.gameObject.activeSelf) { ocultados.Add(h.gameObject); h.gameObject.SetActive(false); }
                if (layout != null) layout.enabled = false;
                foreach (Transform h in transform) if (EsDeContenido(h)) h.gameObject.SetActive(true);
                Acomodar();
                UiKit.Elegir(SP.Core.BuscarHijo.Ruta(transform, Filas[0]));
            }
            else
            {
                Ocultar();
                foreach (var go in ocultados) if (go != null) go.SetActive(true);
                ocultados.Clear();
                if (layout != null) { layout.enabled = true; layout.Aplicar(); }
                UiKit.Elegir(SP.Core.BuscarHijo.Ruta(transform, PanelAjustesExtra.BotonContenido));
            }
        }

        // Al cerrar Configuraciones (ESC o VOLVER general) la proxima vez se abre en los ajustes generales.
        // En OnEnable y no al cerrar: Unity no deja activar hijos mientras el padre se esta apagando.
        void OnEnable() { if (Visible) Mostrar(false); }

        void Acomodar()
        {
            var panel = (RectTransform)transform;
            float alto = 90f + Filas.Length * (Alto + Hueco) + 34f + 50f + 40f;
            var canvas = panel.GetComponentInParent<Canvas>();
            var area = canvas != null ? ((RectTransform)canvas.rootCanvas.transform).rect.size : new Vector2(960f, 540f);
            float k = Mathf.Min(1f, area.y * 0.96f / alto);
            panel.anchorMin = panel.anchorMax = panel.pivot = new Vector2(0.5f, 0.5f);
            panel.sizeDelta = new Vector2(Ancho + 80f, alto);
            panel.anchoredPosition = Vector2.zero;
            panel.localScale = new Vector3(k, k, 1f);

            float y = 18f;
            void Poner(string nombre, float w, float h)
            {
                var rt = SP.Core.BuscarHijo.Ruta(panel, nombre) as RectTransform;
                if (rt == null) return;
                rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 1f);
                rt.sizeDelta = new Vector2(w, h);
                rt.anchoredPosition = new Vector2(0f, -y);
                rt.localScale = Vector3.one;
                y += h + Hueco;
            }
            Poner(Titulo, Ancho, 44f);
            y += 20f;
            foreach (var fila in Filas) Poner(fila, Ancho, Alto);
            Poner(Nota, Ancho, 24f);
            y += 10f;
            Poner(Volver, 260f, 50f);
        }
    }
}
