using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using SP.Core;
using SP.Presentation;
using SP.Red;

namespace SP.Zombis
{
    // Pantalla de sala del cooperativo (capitulo 1): crear una sala y ver su codigo, o entrar con un codigo. Sin Photon la red es
    // simulada dentro de esta maquina: se pueden sumar jugadores de prueba; al empezar sus lugares los cubren bots.
    public sealed class MenuSalaZombi : MonoBehaviour
    {
        public const string Nombre = "PanelSalaZombi";
        public const int PrimeraArena = 101;   // en Empezar: 1-7 capitulos, 101-103 arenas de olas

        public int Partida { get; private set; } = 1;
        public static bool Valida(int p) => (p >= 1 && p <= ModoZombi.CantidadDeCapitulos) || (p >= PrimeraArena && p < PrimeraArena + Olas.MenuDeOlas.Arenas.Length) || CampanaEnRed.Valida(p);
        public static string Titulo(int p) => CampanaEnRed.EsModo(p) || CampanaEnRed.EsSalNegra(p) ? CampanaEnRed.Titulo(p) : CampanaEnRed.Valida(p) ? "CAMPAÑA · " + CampanaEnRed.Titulo(p) : !Valida(p) ? "?" : p >= PrimeraArena ? "OLAS · " + Olas.MenuDeOlas.Titulos[p - PrimeraArena] : MenuZombi.Titulos[p - 1];
        public static string Escena(int p) => CampanaEnRed.Valida(p) ? CampanaEnRed.Escena(p) : p >= PrimeraArena ? Olas.MenuDeOlas.Escena(Olas.MenuDeOlas.Arenas[p - PrimeraArena]) : ModoZombi.Escena(p);

        Button modelo;
        Text estado, lista;
        InputField codigo;
        Button crear, unirse, sumar, empezar, cambiar, otroModo;
        Text titulo;
        readonly List<SesionEnRed> prueba = new List<SesionEnRed>();
        bool cargando;

        public SesionEnRed Sesion_ => Sesion.Red;

        public static MenuSalaZombi Abrir(Transform raiz, Button modelo, int partida = 1)
        {
            var fondo = new GameObject(Nombre, typeof(RectTransform), typeof(Image));
            fondo.transform.SetParent(raiz, false);
            var rt = (RectTransform)fondo.transform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
            fondo.GetComponent<Image>().color = new Color(0.03f, 0.04f, 0.06f, 0.98f);
            var m = fondo.AddComponent<MenuSalaZombi>();
            m.modelo = modelo;
            m.Partida = partida;
            m.Armar();
            return m;
        }

        void Armar()
        {
            titulo = Texto("Titulo", 36, new Vector2(0f, 210f), new Vector2(800f, 50f), new Color(1f, 0.85f, 0.4f));
            var nota = Texto("Nota", 16, new Vector2(0f, 170f), new Vector2(900f, 24f), new Color(1f, 1f, 1f, 0.65f));
            nota.text = Salas.Servicio.EsSimulado ? "Red simulada en esta máquina: para jugar por internet falta activar Photon (Docs/ACTIVAR_PHOTON.md)." : "Por internet con Photon.";
            estado = Texto("Estado", 30, new Vector2(0f, 125f), new Vector2(900f, 40f), Color.white);
            lista = Texto("Lista", 20, new Vector2(0f, 45f), new Vector2(700f, 110f), Color.white);
            crear = Boton("CrearSala", "CREAR SALA", -225f, -55f, Crear);
            codigo = Campo(new Vector2(0f, -55f));
            unirse = Boton("Unirse", "ENTRAR CON CODIGO", 225f, -55f, () => Unirse(codigo.text));
            sumar = Boton("SumarPrueba", "SUMAR JUGADOR DE PRUEBA", -225f, -125f, SumarPrueba);
            empezar = Boton("Empezar", "EMPEZAR", 225f, -125f, Empezar);
            cambiar = Boton("Cambiar", "OTRA PARTIDA", 0f, -125f, Cambiar);
            otroModo = Boton("OtroModo", "OTRO MODO", -225f, -200f, CambiarModo);
            cambiar.GetComponent<RectTransform>().sizeDelta = new Vector2(190f, 52f);
            Boton("Salir", "VOLVER", 0f, -200f, () => { Sesion.Cerrar(); Destroy(gameObject); });
            Refrescar();
        }

        Text Texto(string n, int cuerpo, Vector2 pos, Vector2 caja, Color color)
        {
            var t = new GameObject(n, typeof(RectTransform), typeof(Text)).GetComponent<Text>();
            t.transform.SetParent(transform, false);
            t.font = FuentesBelicas.Para(0); t.fontSize = cuerpo; t.color = color; t.alignment = TextAnchor.MiddleCenter;
            t.horizontalOverflow = HorizontalWrapMode.Wrap; t.verticalOverflow = VerticalWrapMode.Overflow;
            t.rectTransform.sizeDelta = caja; t.rectTransform.anchoredPosition = pos;
            return t;
        }

        InputField Campo(Vector2 pos)
        {
            var go = new GameObject("Codigo", typeof(RectTransform), typeof(Image), typeof(InputField));
            go.transform.SetParent(transform, false);
            var rt = (RectTransform)go.transform;
            rt.sizeDelta = new Vector2(190f, 52f); rt.anchoredPosition = pos;
            go.GetComponent<Image>().color = new Color(0.9f, 0.9f, 0.85f);
            var t = Texto("Texto", 26, Vector2.zero, new Vector2(180f, 40f), Color.black);
            t.transform.SetParent(go.transform, false); t.supportRichText = false;
            var f = go.GetComponent<InputField>();
            f.textComponent = t; f.characterLimit = CodigoDeSala.Largo;
            f.onValueChanged.AddListener(s => { if (s != s.ToUpperInvariant()) f.text = s.ToUpperInvariant(); });
            return f;
        }

        Button Boton(string n, string texto, float x, float y, System.Action accion)
        {
            var go = Instantiate(modelo.gameObject, transform);
            go.name = n;
            var r = (RectTransform)go.transform;
            r.anchorMin = r.anchorMax = r.pivot = new Vector2(0.5f, 0.5f);
            r.sizeDelta = new Vector2(230f, 52f); r.anchoredPosition = new Vector2(x, y);
            var t = go.GetComponentInChildren<Text>(true);
            if (t != null) { t.text = texto; t.resizeTextForBestFit = true; t.resizeTextMinSize = 10; t.fontSize = t.resizeTextMaxSize = 18; }
            var b = go.GetComponent<Button>();
            b.onClick = new Button.ButtonClickedEvent();
            b.interactable = true;
            b.onClick.AddListener(() => accion());
            SP.UI.ButtonSfx.Attach(b);
            return b;
        }

        // Campana, capitulos 1 a 7 y despues las tres arenas.
        public void Cambiar()
        {
            Partida = Partida == ModoZombi.CantidadDeCapitulos ? PrimeraArena : Partida == PrimeraArena + Olas.MenuDeOlas.Arenas.Length - 1 ? CampanaEnRed.Primera
                : CampanaEnRed.Valida(Partida) ? (CampanaEnRed.Siguiente(Partida) > 0 ? CampanaEnRed.Siguiente(Partida) : 1) : Partida + 1;
            Sesion.Red?.Elegir(Partida);
            Refrescar();
        }

        // Primera partida de cada grupo: Sal Negra, olas, campana clasica, La Libreta y los modos.
        static readonly int[] grupos = { 1, PrimeraArena, CampanaEnRed.Primera, CampanaEnRed.PrimeraDeLibreta, CampanaEnRed.PrimerModo, CampanaEnRed.PrimerModo + 2, CampanaEnRed.PrimerRts, CampanaEnRed.PrimerDuelo, CampanaEnRed.PrimerDuelo + 2, CampanaEnRed.PrimeraSupervivencia };

        public void CambiarModo()
        {
            Partida = System.Array.Find(grupos, g => g > Partida) is int sigue && sigue > 0 ? sigue : grupos[0];
            Sesion.Red?.Elegir(Partida);
            Refrescar();
        }

        public void Crear()
        {
            Cerrar();
            Sesion.Abrir(new SesionEnRed(Salas.Servicio.Crear()));
            Sesion.Red.Elegir(Partida);
            Refrescar();
        }

        public void Unirse(string c)
        {
            if (CodigoDeSala.Normalizar(c).Length != CodigoDeSala.Largo) { estado.text = $"El código tiene {CodigoDeSala.Largo} letras"; return; }
            Cerrar();
            Sesion.Abrir(new SesionEnRed(Salas.Servicio.Unirse(c)));
            Refrescar();
        }

        public void SumarPrueba()
        {
            var s = Sesion.Red;
            if (s == null || !s.EsAnfitrion || !Salas.Servicio.EsSimulado || s.Personas + 0 >= IdsDeJugador.Maximo) return;
            prueba.Add(new SesionEnRed(Salas.Servicio.Unirse(s.Codigo)));
        }

        public void Empezar()
        {
            var s = Sesion.Red;
            if (s == null || !s.EsAnfitrion || s.Estado != EstadoDeSala.EnSala) return;
            foreach (var p in prueba) p.Cerrar();
            prueba.Clear();
            s.Empezar(Partida, System.Environment.TickCount & 0x7fffffff);
        }

        void Cerrar()
        {
            foreach (var p in prueba) p.Cerrar();
            prueba.Clear();
            Sesion.Cerrar();
        }

        void Update() => Paso(Time.unscaledDeltaTime);

        public void Paso(float dt)
        {
            if (cargando) return;
            if (Salas.Servicio is RedSimulada red) red.Avanzar(dt);
            foreach (var p in prueba) p.Paso(dt);
            var s = Sesion.Red;
            if (s != null)
            {
                s.Paso(dt);
                if (s.Estado == EstadoDeSala.Jugando && !Valida(s.Capitulo)) s.Cerrar(SesionEnRed.OtraVersion);
                if (s.Estado == EstadoDeSala.Jugando)
                {
                    cargando = true;
                    Application.runInBackground = true;
                    GuardadoZombi.Continuando = false;
                    GameLog.Line("[Red] empieza el cooperativo, puesto " + s.JugadorLocal);
                    if (CampanaEnRed.Valida(s.Capitulo)) CoopDeCampana.Iniciar(); else SceneLoader.Cargar(Escena(s.Capitulo));
                    return;
                }
            }
            Refrescar();
        }

        void Refrescar()
        {
            var s = Sesion.Red;
            bool libre = s == null || s.Estado == EstadoDeSala.Terminada;
            estado.text = libre ? (s != null ? s.Motivo : "Creá una sala o entrá con un código")
                : s.Estado == EstadoDeSala.Conectando ? "Conectando..." : "CODIGO DE SALA:  " + s.Codigo;
            var texto = "";
            if (!libre && s.Estado == EstadoDeSala.EnSala)
                for (int i = 0; i < IdsDeJugador.Maximo; i++)
                    texto += $"{NivelZombi.Nombres[i]}: {(s.Ocupado[i] ? (i == s.JugadorLocal ? "vos" : "jugador") : "bot")}{(i == 0 ? " (anfitrión)" : "")}\n";
            lista.text = texto;
            bool anfitrion = !libre && s.EsAnfitrion;
            titulo.text = "COOPERATIVO · " + Titulo(libre || anfitrion ? Partida : s.Capitulo);
            cambiar.interactable = otroModo.interactable = libre || anfitrion;
            sumar.interactable = anfitrion && Salas.Servicio.EsSimulado && s.Personas < IdsDeJugador.Maximo;
            empezar.interactable = anfitrion;
            crear.interactable = libre; unirse.interactable = libre; codigo.interactable = libre;
        }
    }
}
