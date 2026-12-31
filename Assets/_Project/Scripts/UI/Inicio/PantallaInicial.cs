using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using SP.Presentation;
using SP.UI.Modos;

namespace SP.UI.Inicio
{
    // Pantalla inicial "con todo": a la izquierda las acciones (CONTINUAR, JUGAR, TUTORIAL, TUTORIAL COMPLETO, CONFIGURACIONES, SALIR)
    // y a la derecha un acceso con miniatura a cada modo. En vertical (celular parado) todo se agranda y los accesos van debajo.
    // Los botones siguen siendo los mismos objetos de la escena (las pruebas y los pilotos los buscan por nombre): aca solo se reparten.
    public sealed class PantallaInicial : MonoBehaviour
    {
        public const string NombreDeAccesos = "Accesos";
        public const string Consejo = "¿Primera vez? Empezá por el TUTORIAL. En partida: [Esc] pausa, con la lista de CONTROLES";

        MainMenuController menu;
        RectTransform raiz, titulo, linea, subtitulo, panel, consejo, version, accesos;
        Button continuar, jugar, tutorial, completo, ajustes, salir, modos, creditos;
        public Button Creditos => creditos;
        readonly List<TarjetaDeModo> fichas = new List<TarjetaDeModo>();
        Vector2 dispuesto;

        public IReadOnlyList<TarjetaDeModo> Fichas => fichas;
        public RectTransform Accesos => accesos;
        public bool Vertical { get; private set; }

        public static PantallaInicial Instalar(MainMenuController menu, Transform raiz, Button continuar, Button jugar, Button tutorial, Button completo, Button ajustes, Button salir, Button modos)
        {
            if (jugar == null || raiz == null) return null;
            var p = raiz.GetComponent<PantallaInicial>();
            if (p == null) p = raiz.gameObject.AddComponent<PantallaInicial>();
            p.menu = menu; p.raiz = (RectTransform)raiz;
            p.continuar = continuar; p.jugar = jugar; p.tutorial = tutorial; p.completo = completo; p.ajustes = ajustes; p.salir = salir; p.modos = modos;
            // Un solo recorrido de los hijos del lienzo (la suite no deja crecer las busquedas por nombre).
            foreach (Transform hijo in raiz)
                switch (hijo.name)
                {
                    case "Title": p.titulo = hijo as RectTransform; break;
                    case "LineaTitulo": p.linea = hijo as RectTransform; break;
                    case "Subtitulo": p.subtitulo = hijo as RectTransform; break;
                    case "PanelBotones": p.panel = hijo as RectTransform; break;
                    case "Consejo": p.consejo = hijo as RectTransform; break;
                    case "Version": p.version = hijo as RectTransform; break;
                    case "CreditosButton": p.creditos = hijo.GetComponent<Button>(); break;   // componente de la sesion principal (CreditosDeMenu): aca solo se lo ubica
                }
            if (p.consejo != null) { var t = p.consejo.GetComponent<Text>(); if (t != null) t.text = Consejo; }
            p.ArmarAccesos();
            p.Disponer(p.LienzoActual());
            return p;
        }

        Vector2 LienzoActual()
        {
            if (!Application.isPlaying || raiz == null) return PantallaDeModos.Referencia;
            var r = raiz.rect.size;
            return r.x < 100f || r.y < 100f ? PantallaDeModos.Referencia : r;
        }

        void ArmarAccesos()
        {
            if (accesos != null) return;
            var go = new GameObject(NombreDeAccesos, typeof(RectTransform));
            go.transform.SetParent(raiz, false);
            accesos = (RectTransform)go.transform;
            accesos.anchorMin = accesos.anchorMax = accesos.pivot = new Vector2(0.5f, 0.5f);
            accesos.sizeDelta = Vector2.zero;
            // Debajo de los carteles (confirmar salida, configuraciones) que la escena ya trae al final.
            accesos.SetSiblingIndex(jugar.transform.GetSiblingIndex());
            foreach (var modo in CatalogoDeModos.Todos)
            {
                var m = modo;
                var t = TarjetaDeModo.Crear(accesos, m, "Acceso_" + m.Id);
                t.Boton.onClick.AddListener(() => Entrar(m, t.Boton));
                fichas.Add(t);
            }
        }

        // Un toque en el acceso = abrir la pantalla de modos y elegir ese modo (un paso para el jugador).
        void Entrar(Modo modo, Button desde)
        {
            if (menu == null) return;
            var pantalla = PantallaDeModos.Abrir(menu, raiz, desde);
            pantalla.ElegirPorId(modo.Id);
        }

        void Update()
        {
            var lienzo = LienzoActual();
            if ((lienzo - dispuesto).sqrMagnitude > 1f) Disponer(lienzo);
        }

        public void Disponer(Vector2 lienzo)
        {
            dispuesto = lienzo;
            float W = lienzo.x, H = lienzo.y;
            Vertical = H >= W * 1.25f;
            float k = Vertical ? 1.7f : 1f, aire = 8f * k;

            // Cabecera
            float arriba = H * 0.5f;
            Centrar(titulo, new Vector2(0f, arriba - 62f * k), new Vector2(Mathf.Min(W - 40f, 700f * k), 64f * k), Mathf.RoundToInt(40f * k));
            Centrar(linea, new Vector2(0f, arriba - 96f * k), new Vector2(360f * k, 3f * k), 0);
            Centrar(subtitulo, new Vector2(0f, arriba - 116f * k), new Vector2(Mathf.Min(W - 40f, 600f * k), 26f * k), Mathf.RoundToInt(19f * k));
            float techo = arriba - 142f * k;

            // Pie
            float pie = -H * 0.5f + H * 0.06f + (Vertical ? 40f : 22f);
            if (consejo != null)
            {
                consejo.sizeDelta = new Vector2(Mathf.Min(W - 60f, 760f * k), Vertical ? 64f : 36f);
                var t = consejo.GetComponent<Text>();
                if (t != null) { t.fontSize = Vertical ? 24 : 17; t.resizeTextForBestFit = true; t.resizeTextMinSize = 11; t.resizeTextMaxSize = t.fontSize; }
            }
            if (version != null) { var t = version.GetComponent<Text>(); if (t != null) t.fontSize = Vertical ? 20 : 14; version.sizeDelta = new Vector2(160f * k, 20f * k); }

            // Columna de acciones
            float anchoCol = 300f * k, xCol = Vertical ? 0f : -W * 0.5f + 24f + 12f + anchoCol * 0.5f, y = techo;
            float yInicio = y;
            Fila(continuar, xCol, ref y, anchoCol, 58f * k, aire, 28f * k);
            Fila(jugar, xCol, ref y, anchoCol, 58f * k, aire, continuar != null ? 25f * k : 28f * k);
            // TUTORIAL y TUTORIAL COMPLETO comparten renglon.
            float medio = (anchoCol - aire) * 0.5f;
            if (tutorial != null && completo != null)
            {
                Boton(tutorial, new Vector2(xCol - (medio + aire) * 0.5f, y - 23f * k), new Vector2(medio, 46f * k), 20f * k);
                Boton(completo, new Vector2(xCol + (medio + aire) * 0.5f, y - 23f * k), new Vector2(medio, 46f * k), 16f * k);
                y -= 46f * k + aire;
            }
            else Fila(tutorial, xCol, ref y, anchoCol, 46f * k, aire, 20f * k);
            Fila(ajustes, xCol, ref y, anchoCol, 46f * k, aire, 20f * k);
            // CRÉDITOS y SALIR comparten el ultimo renglon.
            if (creditos != null && salir != null)
            {
                Boton(creditos, new Vector2(xCol - (medio + aire) * 0.5f, y - 20f * k), new Vector2(medio, 40f * k), 18f * k);
                Boton(salir, new Vector2(xCol + (medio + aire) * 0.5f, y - 20f * k), new Vector2(medio, 40f * k), 20f * k);
                y -= 40f * k + aire;
            }
            else Fila(salir, xCol, ref y, anchoCol, 40f * k, aire, 20f * k);
            float yFin = y + aire;
            if (panel != null)
            {
                panel.anchorMin = panel.anchorMax = panel.pivot = new Vector2(0.5f, 0.5f);
                panel.sizeDelta = new Vector2(anchoCol + 24f, yInicio - yFin + 24f);
                panel.anchoredPosition = new Vector2(xCol, (yInicio + yFin) * 0.5f);
            }

            // Accesos a los modos: cabecera (el boton MODOS, que abre la pantalla completa) y una miniatura por modo.
            float izq, der, zonaArriba, zonaAbajo = pie + 6f;
            if (Vertical) { izq = -W * 0.5f + 20f; der = W * 0.5f - 20f; zonaArriba = yFin - 16f * k; }
            else { izq = xCol + anchoCol * 0.5f + 12f + 18f; der = W * 0.5f - 24f; zonaArriba = techo + 12f; }
            float altoCabecera = 34f * k, anchoZona = der - izq, xZona = (izq + der) * 0.5f;
            if (modos != null)
            {
                Boton(modos, new Vector2(xZona, zonaArriba - altoCabecera * 0.5f), new Vector2(anchoZona, altoCabecera), 20f * k);
                zonaArriba -= altoCabecera + 6f;
            }
            const float Aire = 6f;
            var zona = new Vector2(anchoZona, Mathf.Max(40f, zonaArriba - zonaAbajo));
            Grilla.Calcular(fichas.Count, zona, Aire, 1.4f, out int columnas, out Vector2 tarjeta);
            int filas = (fichas.Count + columnas - 1) / columnas;
            float altoGrilla = filas * tarjeta.y + (filas - 1) * Aire;
            // Pegada arriba de su zona (no flotando en el medio).
            var centro = new Vector2(xZona, zonaArriba - altoGrilla * 0.5f);
            for (int i = 0; i < fichas.Count; i++)
            {
                fichas[i].Medir(tarjeta);
                ((RectTransform)fichas[i].transform).anchoredPosition = centro + Grilla.Centro(i, fichas.Count, columnas, tarjeta, Aire);
            }
        }

        static void Centrar(RectTransform rt, Vector2 pos, Vector2 caja, int cuerpo)
        {
            if (rt == null) return;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos; rt.sizeDelta = caja;
            var t = rt.GetComponent<Text>();
            if (t != null && cuerpo > 0) { t.fontSize = cuerpo; t.resizeTextForBestFit = true; t.resizeTextMinSize = 12; t.resizeTextMaxSize = cuerpo; }
        }

        static void Fila(Button b, float x, ref float y, float ancho, float alto, float aire, float cuerpo)
        {
            if (b == null) return;
            Boton(b, new Vector2(x, y - alto * 0.5f), new Vector2(ancho, alto), cuerpo);
            y -= alto + aire;
        }

        static void Boton(Button b, Vector2 pos, Vector2 tam, float cuerpo)
        {
            var rt = (RectTransform)b.transform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos; rt.sizeDelta = tam;
            int c = Mathf.Max(10, Mathf.RoundToInt(cuerpo));
            foreach (var t in b.GetComponentsInChildren<Text>(true))
            {
                if (t.name == "Detalle") { t.fontSize = Mathf.Max(10, Mathf.RoundToInt(c * 0.46f)); continue; }   // renglon chico de CONTINUAR
                t.resizeTextForBestFit = true; t.resizeTextMinSize = 10; t.fontSize = t.resizeTextMaxSize = c;
            }
        }
    }
}
