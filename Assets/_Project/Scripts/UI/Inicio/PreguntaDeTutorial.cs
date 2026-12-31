using System;
using UnityEngine;
using UnityEngine.UI;
using SP.Metricas;

namespace SP.UI.Inicio
{
    // [fase 3] Al elegir JUGAR por primera vez: "¿Querés jugar el tutorial?" con SÍ, NO y ATRÁS. Cualquiera de las tres respuestas
    // queda RECORDADA (PlayerPrefs; en el navegador persiste) y no se vuelve a preguntar: la proxima vez JUGAR va directo a los modos.
    // Mouse, toque, flechas + ENTER y mando (A acepta; B o ESC = ATRÁS).
    public sealed class PreguntaDeTutorial : MonoBehaviour
    {
        public const string Nombre = "PreguntaDeTutorial", NombreSi = "Si", NombreNo = "No", NombreAtras = "Atras";
        public const string Pregunta = "¿QUERÉS JUGAR EL TUTORIAL?", TextoSi = "SÍ", TextoNo = "NO", TextoAtras = "ATRÁS";
        public const string DetalleSi = "APRENDÉ A JUGAR", DetalleNo = "ELEGÍ UN MODO";
        public const string Clave = "sp_pregunta_tutorial", RespuestaSi = "si", RespuestaNo = "no", RespuestaAtras = "atras";

        // "" si todavia no se respondio; si no, lo que se respondio la unica vez que se pregunto.
        public static string Respuesta => PlayerPrefs.GetString(Clave, "");
        public static bool Respondida => Respuesta.Length > 0;
        public static void Olvidar() { PlayerPrefs.DeleteKey(Clave); PlayerPrefs.Save(); }

        static void Recordar(string respuesta)
        {
            PlayerPrefs.SetString(Clave, respuesta);
            PlayerPrefs.Save();
            MetricasBus.Publicar(EventosDeMetricas.TutorialRespuesta, ("respuesta", respuesta));
        }

        public Button Si { get; private set; }
        public Button No { get; private set; }
        public Button Atras { get; private set; }
        public RectTransform Caja { get; private set; }
        Text pregunta, textoSi, textoNo, detalleSi, detalleNo;
        Dibujo dibujoSi, dibujoNo;
        Transform raiz;
        Vector2 dispuesto;
        bool resuelta;

        public static PreguntaDeTutorial Abrir(Transform raiz, Action si, Action no, Action atras)
        {
            var go = PiezasDeMenu.Panel(raiz, Nombre, new Color(0.01f, 0.015f, 0.03f, 0.86f));   // vela el menu y bloquea los toques de atras
            var p = go.AddComponent<PreguntaDeTutorial>();
            p.raiz = raiz;

            var caja = new GameObject("Caja", typeof(RectTransform), typeof(Image));
            caja.transform.SetParent(go.transform, false);
            p.Caja = (RectTransform)caja.transform;
            var fondo = caja.GetComponent<Image>();
            fondo.color = new Color(UiKit.Placa.r, UiKit.Placa.g, UiKit.Placa.b, 1f); UiKit.Redondear(fondo);

            p.pregunta = PiezasDeMenu.Texto(caja.transform, "Pregunta", Pregunta, 30, UiKit.Dorado);
            p.Si = PiezasDeMenu.Boton(caja.transform, NombreSi, UiKit.Primario);
            p.No = PiezasDeMenu.Boton(caja.transform, NombreNo, UiKit.Neutro);
            p.Atras = PiezasDeMenu.Boton(caja.transform, NombreAtras, PiezasDeMenu.Volver);
            PiezasDeMenu.Texto(p.Atras.transform, "Texto", TextoAtras, 20, Color.white);
            p.dibujoSi = Dibujo.Crear(p.Si.transform, "Dibujo", "a_pie", FichasDeCarga.Tactil);
            p.dibujoNo = Dibujo.Crear(p.No.transform, "Dibujo", "mini_puestos");
            p.textoSi = PiezasDeMenu.Texto(p.Si.transform, "Texto", TextoSi, 34, Color.white);
            p.textoNo = PiezasDeMenu.Texto(p.No.transform, "Texto", TextoNo, 34, Color.white);
            p.detalleSi = PiezasDeMenu.Texto(p.Si.transform, "Detalle", DetalleSi, 15, new Color(1f, 1f, 1f, 0.92f));
            p.detalleNo = PiezasDeMenu.Texto(p.No.transform, "Detalle", DetalleNo, 15, new Color(1f, 1f, 1f, 0.92f));
            p.Si.onClick.AddListener(() => p.Resolver(RespuestaSi, si));
            p.No.onClick.AddListener(() => p.Resolver(RespuestaNo, no));
            p.Atras.onClick.AddListener(() => p.Resolver(RespuestaAtras, atras));
            p.Si.navigation = new Navigation { mode = Navigation.Mode.Explicit, selectOnRight = p.No, selectOnDown = p.Atras };
            p.No.navigation = new Navigation { mode = Navigation.Mode.Explicit, selectOnLeft = p.Si, selectOnUp = p.Si, selectOnDown = p.Atras };
            p.Atras.navigation = new Navigation { mode = Navigation.Mode.Explicit, selectOnUp = p.Si, selectOnLeft = p.Si, selectOnRight = p.No };
            p.Disponer(PiezasDeMenu.Lienzo(raiz));
            go.transform.SetAsLastSibling();
            Transiciones.Aparecer(go);
            PiezasDeMenu.Pantalla("pregunta_tutorial");
            UiKit.Elegir(p.Si);   // la primera vez se propone el tutorial
            return p;
        }

        // Apaisado: SÍ y NO lado a lado y ATRÁS debajo. Vertical: mas grandes y uno arriba del otro.
        public void Disponer(Vector2 lienzo)
        {
            dispuesto = lienzo;
            bool vertical = PiezasDeMenu.EsVertical(lienzo);
            float k = PiezasDeMenu.EscalaDe(lienzo);
            float ancho = Mathf.Min(lienzo.x - 40f, 620f * k), altoPregunta = (vertical ? 68f : 56f) * k, aire = 14f * k, altoAtras = PiezasDeMenu.AltoDeBoton * k;
            var boton = vertical ? new Vector2(ancho - aire * 2f, 190f * k) : new Vector2((ancho - aire * 3f) * 0.5f, 190f);
            float alto = aire + altoPregunta + aire + (vertical ? boton.y * 2f + aire : boton.y) + aire + altoAtras + aire;
            PiezasDeMenu.Poner(Caja, Vector2.zero, new Vector2(ancho, alto));
            PiezasDeMenu.Poner(pregunta, new Vector2(0f, alto * 0.5f - aire - altoPregunta * 0.5f), new Vector2(ancho - aire * 2f, altoPregunta), 30f * k);
            float yBotones = alto * 0.5f - aire - altoPregunta - aire - boton.y * 0.5f;
            Colocar(Si, vertical ? new Vector2(0f, yBotones) : new Vector2(-(boton.x + aire) * 0.5f, yBotones), boton, dibujoSi, textoSi, detalleSi, k);
            Colocar(No, vertical ? new Vector2(0f, yBotones - boton.y - aire) : new Vector2((boton.x + aire) * 0.5f, yBotones), boton, dibujoNo, textoNo, detalleNo, k);
            PiezasDeMenu.Poner(Atras, new Vector2(0f, -alto * 0.5f + aire + altoAtras * 0.5f), new Vector2(Mathf.Min(ancho - aire * 2f, 220f * k), altoAtras), 20f * k);
            Vestir(lienzo, k, alto, ancho, altoPregunta, aire);
        }

        Image banda;
        Text marca;

        void Vestir(Vector2 lienzo, float k, float alto, float ancho, float altoPregunta, float aire)
        {
            Estilo.Fondo(transform, "fondo_suave", 0);
            var fondo = Caja.GetComponent<Image>();
            fondo.color = new Color(0f, 0f, 0f, 0f);
            var placa = Estilo.Arte("banner", 38f);
            if (placa != null)
            {
                if (banda == null) banda = Estilo.Capa(Caja, "Banda", placa, 0f);
                var rt = banda.rectTransform;
                PiezasDeMenu.Poner(rt, new Vector2(0f, alto * 0.5f - aire - altoPregunta * 0.5f), new Vector2(ancho - aire + Estilo.Halo * 2f, altoPregunta + Estilo.Halo * 2f));
            }
            if (marca == null) marca = PiezasDeMenu.Texto(transform, "Marca", "STRATEGIC <color=#FFB000>POINT</color>", 30, Color.white);
            marca.supportRichText = true;
            float sobra = lienzo.y * 0.5f - alto * 0.5f;
            marca.gameObject.SetActive(sobra > 44f * k);
            PiezasDeMenu.Poner(marca, new Vector2(0f, alto * 0.5f + sobra * 0.5f), new Vector2(ancho, 40f * k), 30f * k);
            Estilo.Letra(marca, true);
            var ambar = pregunta.GetComponent<PalabraDeColor>();
            if (ambar == null) ambar = pregunta.gameObject.AddComponent<PalabraDeColor>();   // antes que Letra, que le pone la sombra
            ambar.Palabra = "TUTORIAL"; ambar.Color = Estilo.Ambar;
            Estilo.Letra(pregunta, true, Color.white);
            Estilo.Placa(Si, "btn_si"); Estilo.Placa(No, "btn_no"); Estilo.Placa(Atras, "btn_secundario");
            Estilo.Icono(Atras, "atras", 24f * k, 34f * k);
            Estilo.Letra(textoSi, true); Estilo.Letra(textoNo, true); Estilo.Letra(detalleSi, false); Estilo.Letra(detalleNo, false);
            Estilo.Letra(Atras.GetComponentInChildren<Text>(true), true);
        }

        static void Colocar(Button b, Vector2 pos, Vector2 tam, Dibujo dibujo, Text texto, Text detalle, float k)
        {
            PiezasDeMenu.Poner((RectTransform)b.transform, pos, tam);
            float altoTexto = 44f * k, altoDetalle = 24f * k, margen = 8f * k;
            var d = dibujo.rectTransform;
            d.anchorMin = d.anchorMax = d.pivot = new Vector2(0.5f, 0.5f);
            d.sizeDelta = new Vector2(tam.x - margen * 2f, tam.y - altoTexto - altoDetalle - margen * 2f);
            d.anchoredPosition = new Vector2(0f, tam.y * 0.5f - margen - d.sizeDelta.y * 0.5f);
            dibujo.Recolocar();
            PiezasDeMenu.Poner(texto, new Vector2(0f, -tam.y * 0.5f + altoDetalle + altoTexto * 0.5f + margen * 0.5f), new Vector2(tam.x - margen * 2f, altoTexto), 34f * k);
            PiezasDeMenu.Poner(detalle, new Vector2(0f, -tam.y * 0.5f + altoDetalle * 0.5f + margen * 0.5f), new Vector2(tam.x - margen * 2f, altoDetalle), 15f * k);
        }

        void Resolver(string respuesta, Action accion)
        {
            if (resuelta) return;
            resuelta = true;
            Recordar(respuesta);
            var yo = gameObject;
            Transiciones.Desaparecer(yo, () => PiezasDeMenu.Destruir(yo));
            accion?.Invoke();
        }

        // ESC / B / boton atras: lo mismo que tocar ATRÁS.
        public void Cancelar() { if (Atras != null) Atras.onClick.Invoke(); }

        void Update()
        {
            if (resuelta) return;
            var lienzo = PiezasDeMenu.Lienzo(raiz);
            if ((lienzo - dispuesto).sqrMagnitude > 1f) Disponer(lienzo);
            if (SP.UI.Inicio.Atras.Pedido()) Cancelar();
        }
    }
}
