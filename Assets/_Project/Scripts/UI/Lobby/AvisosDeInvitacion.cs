using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using SP.Red.Lobby;
using SP.UI.Inicio;

namespace SP.UI.Lobby
{
    // Carteles de invitacion: arriba a la derecha (o arriba, con el celular parado), tres a la vez, encima de cualquier menu. Cada uno con
    // quien invita, a que, cuantos hay y lo que queda para contestar.
    public sealed class AvisosDeInvitacion : MonoBehaviour
    {
        public sealed class Cartel
        {
            public InvitacionEntrante De;
            public RectTransform Caja;
            public CanvasGroup Grupo;
            public Text Titulo, Detalle;
            public Image Barra;
            public Button Si, No;
            public float Entrada, Lugar;   // 0 afuera, 1 en su sitio; lugar en la pila (se desliza)
            public bool Saliendo;
        }

        NucleoDeLobby nucleo;
        RectTransform lienzo;
        readonly List<Cartel> carteles = new List<Cartel>();
        public IReadOnlyList<Cartel> Carteles => carteles;
        public RectTransform Lienzo => lienzo;

        public static AvisosDeInvitacion Crear(Transform padre, NucleoDeLobby nucleo)
        {
            var go = new GameObject("AvisosDeInvitacion", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            go.transform.SetParent(padre, false);
            var c = go.GetComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = 850;
            var s = go.GetComponent<CanvasScaler>(); s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; s.referenceResolution = PiezasDeMenu.Referencia; s.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            var a = go.AddComponent<AvisosDeInvitacion>();
            a.nucleo = nucleo; a.lienzo = (RectTransform)go.transform;
            nucleo.Bus.Suscribir<LlegoUnaInvitacion>(_ => { SonidosDeLobby.Tocar(SonidosDeLobby.Invitacion); a.Acomodar(); a.Rotular(); });
            nucleo.Bus.Suscribir<SeFueLaInvitacion>(e => a.Sacar(e.Invitacion));
            return a;
        }

        void Acomodar()
        {
            int puestos = 0;
            foreach (var c in carteles) if (!c.Saliendo) puestos++;
            foreach (var e in nucleo.Lobby.Entrantes)
            {
                if (puestos >= ReglasDeLobby.AVISOS_A_LA_VEZ) return;
                if (carteles.Exists(c => c.De == e)) continue;
                carteles.Add(Armar(e, puestos++));
            }
        }

        void Sacar(InvitacionEntrante e)
        {
            var c = carteles.FirstOrDefault(x => x.De == e);
            if (c != null) { c.Saliendo = true; c.Grupo.interactable = c.Grupo.blocksRaycasts = false; }
            Acomodar();
            Rotular();
        }

        Cartel Armar(InvitacionEntrante e, int lugar)
        {
            var go = PiezasDeMenu.Panel(lienzo, "Invitacion_" + e.Creador, new Color(0f, 0f, 0f, 0f));
            var c = new Cartel { De = e, Caja = (RectTransform)go.transform, Grupo = go.GetComponent<CanvasGroup>(), Lugar = lugar };
            c.Grupo.alpha = 0f;
            var fondo = go.GetComponent<Image>();
            fondo.sprite = Estilo.Arte("panel", 34f); fondo.type = Image.Type.Sliced; fondo.color = Color.white; go.AddComponent<Desborde>().Sobra = Estilo.Halo;
            c.Titulo = PiezasDeMenu.Texto(go.transform, "Titulo", e.Creador + " TE INVITA", 20, Color.white);
            c.Detalle = PiezasDeMenu.Texto(go.transform, "Detalle", $"{TextosDeLobby.Partida(e.Partida)}\nEn la sala: {e.Ocupados} de {e.Maximo}", 14, Estilo.TextoSecundario);
            c.Titulo.alignment = c.Detalle.alignment = TextAnchor.MiddleLeft;
            Estilo.Letra(c.Titulo, true, Estilo.Ambar); Estilo.Letra(c.Detalle, false, Estilo.TextoSecundario);
            var b = new GameObject("Barra", typeof(RectTransform), typeof(Image)); b.transform.SetParent(go.transform, false);
            c.Barra = b.GetComponent<Image>(); c.Barra.color = Estilo.Ambar; c.Barra.raycastTarget = false;
            c.Si = Boton(go.transform, "Aceptar", "ACEPTAR", "btn_si", () => { if (nucleo.Lobby.Aceptar(e)) { c.Titulo.text = "ENTRANDO..."; c.Si.interactable = c.No.interactable = false; } Rotular(); });
            c.No = Boton(go.transform, "Rechazar", "RECHAZAR", "btn_no", () => { SonidosDeLobby.Tocar(SonidosDeLobby.Rechazo); nucleo.Lobby.Rechazar(e); });
            return c;
        }

        // ------------------------------------------------------------ sin mouse
        // El primero de la pila se contesta con Y / N, o con los botones de arriba y de la izquierda del mando: el menu de atras no usa ninguno.
        public Cartel ConAtajo => carteles.FirstOrDefault(c => !c.Saliendo && c.Si.interactable);
        bool conMando;

        static bool Escribiendo()
        {
            var es = EventSystem.current;
            return es != null && es.currentSelectedGameObject != null && es.currentSelectedGameObject.GetComponent<InputField>() != null;
        }

        void LeerAtajos()
        {
            var k = Keyboard.current; var m = Gamepad.current;
            bool antes = conMando;
            if (m != null && (k == null || m.lastUpdateTime > k.lastUpdateTime)) conMando = true; else if (k != null) conMando = false;
            if (antes != conMando) Rotular();
            bool letras = k != null && !Escribiendo();
            bool si = (letras && k.yKey.wasPressedThisFrame) || (m != null && m.buttonNorth.wasPressedThisFrame);
            bool no = (letras && k.nKey.wasPressedThisFrame) || (m != null && m.buttonWest.wasPressedThisFrame);
            if (si || no) Contestar(si);
        }

        // Recien aparecido no cuenta: una tecla que ya venia en camino no contesta por la persona.
        public void Contestar(bool si)
        {
            var c = ConAtajo;
            if (c == null || c.Entrada < 1f) return;
            (si ? c.Si : c.No).onClick.Invoke();
        }

        void Rotular()
        {
            var c = FichasDeCarga.Tactil ? null : ConAtajo;
            foreach (var x in carteles)
            {
                x.Si.GetComponentInChildren<Text>(true).text = x == c ? "ACEPTAR (Y)" : "ACEPTAR";
                x.No.GetComponentInChildren<Text>(true).text = x == c ? conMando ? "RECHAZAR (X)" : "RECHAZAR (N)" : "RECHAZAR";
            }
        }

        static Button Boton(Transform padre, string nombre, string texto, string placa, System.Action accion)
        {
            var b = PiezasDeMenu.Boton(padre, nombre, UiKit.Neutro);
            Estilo.Letra(PiezasDeMenu.Texto(b.transform, "Texto", texto, 17, Color.white), true);
            Estilo.Placa(b, placa);
            b.navigation = new Navigation { mode = Navigation.Mode.None };   // las flechas del menu de atras no caen aca
            b.onClick.AddListener(() => accion());
            return b;
        }

        void Update() { if (carteles.Count > 0) LeerAtajos(); Pintar(Time.unscaledDeltaTime, PiezasDeMenu.Lienzo(lienzo)); }

        public void Pintar(float dt, Vector2 tam)
        {
            bool vertical = PiezasDeMenu.EsVertical(tam);
            float k = PiezasDeMenu.Escala(tam), ancho = Mathf.Min(tam.x - 24f, 330f * k), alto = 132f * k;
            int puesto = 0;
            for (int i = 0; i < carteles.Count; i++)
            {
                var c = carteles[i];
                c.Entrada = Mathf.MoveTowards(c.Entrada, c.Saliendo ? 0f : 1f, dt / 0.28f);
                if (c.Saliendo && c.Entrada <= 0f) { PiezasDeMenu.Destruir(c.Caja.gameObject); carteles.RemoveAt(i--); continue; }
                if (!c.Saliendo) c.Lugar = Mathf.MoveTowards(c.Lugar, puesto++, dt * 5f);
                float s = 1f - Mathf.Pow(1f - c.Entrada, 3f);   // entra rapido y frena
                c.Grupo.alpha = s;
                float x = vertical ? 0f : tam.x * 0.5f - ancho * 0.5f - 14f + (1f - s) * (ancho * 0.6f), y = tam.y * 0.5f - 14f - alto * 0.5f - c.Lugar * (alto + 8f * k) + (vertical ? (1f - s) * alto : 0f);
                PiezasDeMenu.Poner(c.Caja, new Vector2(x, y), new Vector2(ancho, alto));
                float m = 16f * k;
                PiezasDeMenu.Poner(c.Titulo, new Vector2(0f, alto * 0.5f - 24f * k), new Vector2(ancho - m * 2f, 26f * k), 19f * k);
                PiezasDeMenu.Poner(c.Detalle, new Vector2(0f, alto * 0.5f - 55f * k), new Vector2(ancho - m * 2f, 38f * k), 14f * k);
                float boton = (ancho - m * 2f - 10f * k) * 0.5f, yb = -alto * 0.5f + 33f * k;
                PiezasDeMenu.Poner(c.Si, new Vector2(-boton * 0.5f - 5f * k, yb), new Vector2(boton, 38f * k), 16f * k);
                PiezasDeMenu.Poner(c.No, new Vector2(boton * 0.5f + 5f * k, yb), new Vector2(boton, 38f * k), 16f * k);
                Estilo.Letra(c.Titulo, true); Estilo.Letra(c.Detalle, false);
                foreach (var b in new[] { c.Si, c.No }) Estilo.Letra(b.GetComponentInChildren<Text>(true), true);
                float resta = Mathf.Clamp01(nucleo.Lobby.Resta(c.De) / ReglasDeLobby.INVITE_TTL_SEC), largo = (ancho - m * 2f) * resta;
                PiezasDeMenu.Poner(c.Barra.rectTransform, new Vector2(-(ancho - m * 2f - largo) * 0.5f, -alto * 0.5f + 8f * k), new Vector2(largo, 4f * k));
                c.Barra.color = resta < 0.25f ? UiKit.Falta : Estilo.Ambar;
            }
        }
    }
}
