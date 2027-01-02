using UnityEngine;
using UnityEngine.UI;

namespace SP.Rts
{
    // Los controles, desde la pausa (antes tapaban la esquina durante toda la partida).
    public static class AyudaRts
    {
        const string Nombre = "AyudaRts";

        static readonly (string icono, string teclado, string dedo)[] filas =
        {
            ("mover", "WASD / flechas: camara · rueda: zoom", "un dedo: camara · dos: zoom"),
            ("atacar", "clic derecho: mover, atacar, entrar", "tocar: mover, atacar, entrar"),
            ("secuencia-si", "Ctrl o Shift + clics: secuencia", "SECUENCIA + toques"),
            ("atacar-mover", "M: mover atacando", "boton mover atacando + toque"),
            ("patrullar", "P: patrullar (con Ctrl, varios puntos)", "patrullar + SECUENCIA: varios puntos"),
            ("detener", "X: detener · H: mantener · L: salir", "botones del panel"),
            ("cupo", "G + 1-9: grupo · F1 obrero · F2 ejercito", "SELECCIONAR + arrastrar · OBRERO · EJERCITO"),
            ("reloj", "T: mejoras · Espacio: base · Esc: pausa", "ARBOL · BASE · ATRAS"),
        };

        static GameObject ventana;

        public static void Cerrar()
        {
            if (ventana != null) RtsMundo.Quitar(ventana);
            ventana = null;
        }

        public static void Alternar(Transform padre)
        {
            if (ventana != null) { Cerrar(); return; }
            var go = new GameObject(Nombre, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            ventana = go;
            go.transform.SetParent(padre, false);
            var c = go.GetComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            c.sortingOrder = 400;   // encima de la pausa
            SP.Core.EscalaDeUi.Aplicar(go.GetComponent<CanvasScaler>(), new Vector2(1280f, 720f));
            var panel = PiezasDeHud.Panel(go.transform, "Panel", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(560f, 480f), 0.99f);
            bool tactil = SP.Player.PerfilesEnPantalla.EsTactil;
            for (int i = 0; i < filas.Length; i++)
            {
                float y = 200f - i * 50f;
                IconoRts.Crear(panel, 40f, new Vector2(-235f, y)).Poner(filas[i].icono);
                var rt = PiezasDeHud.Nodo(panel, "Fila" + i, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(40f, y), new Vector2(460f, 30f));
                PiezasDeHud.Texto(rt, tactil ? filas[i].dedo : filas[i].teclado, 18, TextAnchor.MiddleLeft);
            }
            var cerrar = PiezasDeHud.Panel(panel, "CerrarAyuda", new Vector2(0.5f, 0.5f), new Vector2(0f, -208f), new Vector2(72f, 48f), 1f);
            IconoRts.Crear(cerrar, 34f, Vector2.zero).Poner("cancelar");
            cerrar.gameObject.AddComponent<Button>().onClick.AddListener(Cerrar);
        }
    }
}
