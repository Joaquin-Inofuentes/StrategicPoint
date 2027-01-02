using System;
using UnityEngine;
using UnityEngine.UI;
using SP.Enemigos;
using SP.Mensajeria;
using SP.Presentation;

namespace SP.Rts
{
    // Lo que se ve: el cartel del paso, el de LISTO y la marca en el suelo. No decide nada.
    public sealed class VistaDeTutorialRts
    {
        static readonly Color Verde = new Color(0.35f, 0.95f, 0.45f), Rojo = new Color(0.98f, 0.25f, 0.2f);

        readonly GameObject lienzo, cartel, final, marca;
        readonly IconoDeTutorialRts icono;
        readonly Text titulo;
        readonly Image[] puntos = new Image[3];
        readonly Renderer dibujoDeMarca;

        public VistaDeTutorialRts(Transform padre, Action saltar, Action jugar, Action volver)
        {
            lienzo = new GameObject("TutorialRts", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            lienzo.transform.SetParent(padre, false);
            var c = lienzo.GetComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            c.sortingOrder = 110;
            SP.Core.EscalaDeUi.Aplicar(lienzo.GetComponent<CanvasScaler>(), new Vector2(1280f, 720f));

            // Arriba de todo (los soldados quedan al medio), lejos de los botones tactiles de los costados.
            cartel = Caja(lienzo.transform, "Paso", new Vector2(0.5f, 1f), new Vector2(0f, -110f), new Vector2(340f, 184f));
            var g = new GameObject("Icono", typeof(RectTransform), typeof(CanvasRenderer));
            g.transform.SetParent(cartel.transform, false);
            icono = g.AddComponent<IconoDeTutorialRts>();
            icono.raycastTarget = false;
            Ubicar(icono.rectTransform, new Vector2(0f, 42f), new Vector2(170f, 90f));
            titulo = Texto(cartel.transform, "", 24, new Vector2(0f, -20f), new Vector2(330f, 30f));
            for (int i = 0; i < puntos.Length; i++)
            {
                puntos[i] = Caja(cartel.transform, "Punto" + i, new Vector2(0.5f, 0.5f), new Vector2(-130f + i * 20f, -66f), new Vector2(12f, 12f)).GetComponent<Image>();
                puntos[i].raycastTarget = false;
            }
            Boton(cartel.transform, TextosDeTutorialRts.Saltar, new Vector2(95f, -64f), new Vector2(130f, 44f), 18, saltar);

            final = Caja(lienzo.transform, "Fin", new Vector2(0.5f, 0.5f), new Vector2(0f, 40f), new Vector2(460f, 200f));
            Texto(final.transform, TextosDeTutorialRts.Listo, 56, new Vector2(0f, 45f), new Vector2(440f, 70f)).color = Verde;
            Boton(final.transform, TextosDeTutorialRts.Jugar, new Vector2(-108f, -48f), new Vector2(200f, 60f), 26, jugar);
            Boton(final.transform, TextosDeTutorialRts.Volver, new Vector2(108f, -48f), new Vector2(200f, 60f), 26, volver);
            final.SetActive(false);

            marca = new GameObject("MarcaDeTutorial", typeof(MeshFilter), typeof(MeshRenderer));
            marca.transform.SetParent(padre, false);
            marca.GetComponent<MeshFilter>().sharedMesh = MallaProcedural.Anillo(3f, 0.45f, 32);
            dibujoDeMarca = marca.GetComponent<Renderer>();
            dibujoDeMarca.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            marca.SetActive(false);
        }

        public void Mostrar(PasoDeTutorialRts paso, bool tactil)
        {
            bool listo = paso == PasoDeTutorialRts.Listo;
            cartel.SetActive(!listo);
            final.SetActive(listo);
            if (listo) { marca.SetActive(false); return; }
            icono.Poner(paso, tactil);
            titulo.text = TextosDeTutorialRts.LeyendaDePaso(paso, tactil);
            ((RectTransform)cartel.transform).anchoredPosition = new Vector2(tactil ? -190f : 0f, -110f);   // con el dedo, a la derecha estan los botones
            for (int i = 0; i < puntos.Length; i++) puntos[i].color = i < (int)paso ? Verde : i == (int)paso ? Color.white : new Color(0.35f, 0.38f, 0.45f);
        }

        public void Marcar(Vector3 punto, bool enemigo)
        {
            var color = enemigo ? Rojo : Verde;
            dibujoDeMarca.sharedMaterial = KitDeEnemigo.Material("rts_tutorial_" + ColorUtility.ToHtmlStringRGB(color), color, 0f, 0f, color);
            marca.transform.position = punto + Vector3.up * 0.15f;
            marca.SetActive(true);
            Dibuja.Choque.SpawnShockwaveRing(punto, color, 7f, 0.6f);
        }

        public void Desmarcar() => marca.SetActive(false);

        // Late para que se distinga de los anillos de bando. Con pausa o el arbol abierto, el cartel se corre.
        public void Animar(bool visible)
        {
            lienzo.SetActive(visible);
            float k = 1f + Mathf.PingPong(Time.unscaledTime * 0.5f, 0.25f);
            marca.transform.localScale = new Vector3(k, 1f, k);
        }

        static void Ubicar(RectTransform r, Vector2 pos, Vector2 tam)
        {
            r.anchorMin = r.anchorMax = r.pivot = new Vector2(0.5f, 0.5f);
            r.anchoredPosition = pos; r.sizeDelta = tam;
        }

        static GameObject Caja(Transform padre, string nombre, Vector2 ancla, Vector2 pos, Vector2 tam)
        {
            var go = new GameObject(nombre, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(padre, false);
            var r = (RectTransform)go.transform;
            Ubicar(r, pos, tam);
            r.anchorMin = r.anchorMax = ancla;
            go.GetComponent<Image>().color = new Color(0.07f, 0.09f, 0.12f, 0.92f);
            return go;
        }

        static Text Texto(Transform padre, string s, int tam, Vector2 pos, Vector2 caja)
        {
            var t = new GameObject("Texto", typeof(RectTransform), typeof(Text), typeof(Shadow)).GetComponent<Text>();
            t.transform.SetParent(padre, false);
            t.font = FuentesBelicas.Para(tam); t.fontSize = tam; t.alignment = TextAnchor.MiddleCenter; t.color = Color.white; t.text = s;
            t.raycastTarget = false;
            t.resizeTextForBestFit = true; t.resizeTextMinSize = 12; t.resizeTextMaxSize = tam;
            Ubicar(t.rectTransform, pos, caja);
            SP.UI.TextoSoloMision.Permitir(t);
            return t;
        }

        static void Boton(Transform padre, string texto, Vector2 pos, Vector2 tam, int letra, Action accion)
        {
            var go = Caja(padre, texto, new Vector2(0.5f, 0.5f), pos, tam);
            go.GetComponent<Image>().color = new Color(0.2f, 0.34f, 0.46f);
            var b = go.AddComponent<Button>();
            b.onClick.AddListener(() => accion());
            var nav = b.navigation; nav.mode = Navigation.Mode.None; b.navigation = nav;   // la barra espaciadora (volver a la base) no lo aprieta
            SP.UI.ButtonSfx.Attach(b);
            Texto(go.transform, texto, letra, Vector2.zero, tam);
        }
    }
}
