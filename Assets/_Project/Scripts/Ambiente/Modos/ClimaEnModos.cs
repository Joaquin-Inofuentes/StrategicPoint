using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using SP.Core;

namespace SP.Ambiente
{
    public enum PeligroDeModo { Tren, Tornado, Helicoptero, Huracan }

    // Los peligros de ambiente dentro de modos que ya existen. No edita escenas ni codigo de esos modos: al cargar la escena se
    // cuelga solo. Un interruptor por nivel: PlayerPrefs "sp_amb_<escena>" (1 o 0; sin guardar vale el de la tabla) y, por encima,
    // "-ambclima si|no" en la linea de comandos.
    public sealed class ClimaEnModos : MonoBehaviour
    {
        public sealed class Entrada
        {
            public string Escena;
            public PeligroDeModo Peligro;
            public bool Encendido;   // por defecto; decidido con medicion (Docs/FASE_TOTAL/sub/sub12.md)
        }

        public static readonly Entrada[] Tabla =
        {
            new Entrada { Escena = "SC_Bandera_Cantera", Peligro = PeligroDeModo.Tren, Encendido = true },
            new Entrada { Escena = "SC_Nivel3", Peligro = PeligroDeModo.Tornado, Encendido = true },
            new Entrada { Escena = "SC_Nivel4", Peligro = PeligroDeModo.Helicoptero, Encendido = true },   // solo con la alarma sonando
            new Entrada { Escena = "SC_Nivel5", Peligro = PeligroDeModo.Helicoptero, Encendido = true },
            new Entrada { Escena = "SC_ZombiOlas_Estacion", Peligro = PeligroDeModo.Huracan, Encendido = true },
        };

        public const string Argumento = "-ambclima";
        public static string Clave(string escena) => "sp_amb_" + escena;

        public static bool Activado(Entrada e, string[] args)
        {
            int i = Array.IndexOf(args, Argumento);
            if (i >= 0 && i + 1 < args.Length) return args[i + 1] == "si";
            return PlayerPrefs.GetInt(Clave(e.Escena), e.Encendido ? 1 : 0) == 1;
        }

        public Entrada Datos { get; private set; }
        public Peligro Peligro { get; private set; }
        public int Pasadas { get; private set; }

        SP.Zombis.Olas.JuegoDeOlas olas;
        float desde = -1f, reloj, relojDeArena;
        Text aviso;
        Canvas lienzo;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Enganchar()
        {
            SceneManager.sceneLoaded -= AlCargar;
            SceneManager.sceneLoaded += AlCargar;
        }

        static void AlCargar(Scene escena, LoadSceneMode modo)
        {
            foreach (var e in Tabla)
                if (e.Escena == escena.name && Activado(e, Environment.GetCommandLineArgs())) { Colocar(e, escena); return; }
        }

        public static ClimaEnModos Colocar(Entrada e, Scene escena)
        {
            var go = new GameObject("ClimaEnModo");
            SceneManager.MoveGameObjectToScene(go, escena);
            var c = go.AddComponent<ClimaEnModos>();
            c.Datos = e;
            foreach (var raiz in escena.GetRootGameObjects()) if (c.olas == null) c.olas = raiz.GetComponentInChildren<SP.Zombis.Olas.JuegoDeOlas>();
            c.Peligro = Crear(e.Peligro, go.transform);
            c.Peligro.Manual = c.olas != null;   // en las olas sigue el reloj de la arena (el piloto corre varios pasos por cuadro)
            // El modelo se arma con el nivel: apagado no corre Start, y el helicoptero se armaba entero (mallas y materiales, unos
            // 250 KB) recien al sonar la alarma, en plena pelea.
            if (Application.isPlaying) c.Peligro.Asegurar();
            c.Peligro.gameObject.SetActive(false);
            c.aviso = Cartel(go.transform);
            c.lienzo = c.aviso.GetComponentInParent<Canvas>();
            Precalentar();
            GameLog.Line($"[Ambiente] {e.Peligro} en {e.Escena}");
            return c;
        }

        // Sonidos, voces y particulas del peligro se arman con el nivel: al primer uso caian en plena partida.
        static void Precalentar()
        {
            if (!Application.isPlaying) return;
            foreach (var id in new[] { "alerta", "disparo", "explosion", "rotor", "tornado", "tren", "bocina", "campana", "viento", "trueno" }) KitDeAmbiente.Sonido(id);
            KitDeAmbiente.PrepararFuentes();
            KitDeAmbiente.PrepararEstallidos();
            SP.Sonido.SonidosDeAmbiente.Precalentar();
            SP.Sonido.AudioTotal.Preparar();
        }

        // Las medidas de cada peligro en su nivel. Se arman aparte para que las pruebas midan lo mismo que el juego.
        public static Peligro Crear(PeligroDeModo tipo, Transform padre)
        {
            var go = new GameObject(tipo.ToString());
            go.transform.SetParent(padre, false);
            Peligro p;
            switch (tipo)
            {
                case PeligroDeModo.Tren:
                {
                    // Cantera: la linea z=0 esta libre y queda a la misma distancia de las dos bases (z = +-56).
                    var t = go.AddComponent<TrenPeligroso>();
                    t.Origen = new Vector3(-95f, 0f, 0f); t.Destino = new Vector3(95f, 0f, 0f);
                    t.Velocidad = 30f; t.Espera = 40f; t.Desfase = -10f; t.Vagones = 4;
                    p = t; break;
                }
                case PeligroDeModo.Tornado:
                {
                    var t = go.AddComponent<Tornado>();
                    // La otra orilla: ahi la escuadra se queda aguantando (M_Obj_4, z=50).
                    go.transform.position = new Vector3(-30f, 0f, 36f);
                    t.Radio = 9f; t.Nucleo = 2.5f; t.Velocidad = 4f; t.DanoPorGolpe = 4; t.Arrastre = 4f; t.Giro = 4f;
                    p = t; break;
                }
                case PeligroDeModo.Helicoptero:
                {
                    var h = go.AddComponent<HelicopteroDeAtaque>();
                    h.VidaMaxima = 500; h.DanoPorTiro = 4; h.TirosPorRafaga = 10; h.EntreRafagas = 5f;
                    p = h; break;
                }
                default:
                {
                    var h = go.AddComponent<Huracan>();
                    h.Centro = new Vector3(0f, 2f, 0f); h.Tamano = new Vector3(80f, 30f, 80f);
                    h.SegundosDeCalma = 14f; h.VientoBase = 1.5f; h.VientoDeRafaga = 10f; h.EmpujeBase = 0.3f; h.EmpujeDeRafaga = 2.5f;
                    h.DanoDeObjeto = 4; h.Objetos = 10;
                    p = h; break;
                }
            }
            return p;
        }

        const float Retraso = 15f;                    // segundos de juego antes de que aparezca
        const float CadaPasada = 50f, DuraPasada = 24f;

        // La camara del jugador (el piloto de olas la apaga para no dibujar de mas).
        public Camera Ojo => olas != null ? olas.Camara : CamaraPrincipal.Actual;

        bool Jugando()
        {
            if (olas != null) return !olas.Pausado && olas.Arena.Estado == SP.Zombis.Olas.EstadoDeOlas.Ola;
            if (Datos.Peligro == PeligroDeModo.Tren) { var b = SP.Estandarte.BanderaDirector.Activo; return b != null && b.Partida != null && b.Partida.Fase != SP.Estandarte.FaseDeBandera.Terminada; }
            var guia = SP.Niveles.GuiaDeNivel.Actual;
            if (guia is SP.Niveles.Nivel4_RefineriaEnLlamas n4 && !n4.Alarma) return false;   // en la entrada en sigilo no hay helicoptero
            return guia != null && !guia.Terminado && SP.Player.PlayerInputDriver.Activo != null;
        }

        void Update()
        {
            bool jugando = Jugando();
            if (jugando && desde < 0f) desde = Time.time;
            bool sopla = jugando && desde >= 0f && Time.time - desde >= (Datos.Peligro == PeligroDeModo.Tren ? 0f : Retraso);
            if (Datos.Peligro == PeligroDeModo.Helicoptero) Pasada((HelicopteroDeAtaque)Peligro, sopla);
            else if (Datos.Peligro == PeligroDeModo.Tornado) Cruce((Tornado)Peligro, sopla);
            else if (Peligro.gameObject.activeSelf != sopla) Peligro.gameObject.SetActive(sopla);
            if (olas != null)
            {
                float dt = Mathf.Clamp(olas.Arena.Tiempo - relojDeArena, 0f, 0.5f);
                relojDeArena = olas.Arena.Tiempo;
                if (Peligro.gameObject.activeSelf) Peligro.Paso(dt);
            }

            var camara = Ojo;
            if (camara != null && lienzo.worldCamera != camara) { lienzo.worldCamera = camara; lienzo.planeDistance = camara.nearClipPlane + 0.03f; }
            string texto = camara != null && Peligro.gameObject.activeSelf ? Peligro.Aviso(camara.transform.position) : null;
            // La pasada se anuncia a todos al entrar, ademas del aviso al que queda dentro de la marca.
            if (texto == null && Datos.Peligro == PeligroDeModo.Helicoptero && Peligro.gameObject.activeSelf && reloj < 4f) texto = "HELICOPTERO ENEMIGO: BUSCÁ TECHO";
            SP.Sonido.Voz.Dialogo.SiCambia(aviso.text, texto);
            aviso.text = texto ?? "";
        }

        public string Resumen()
            => Peligro is TrenPeligroso t ? $"pasadas={t.Pasadas} arrollados={t.Arrollados}"
             : Peligro is Tornado o ? $"golpes={o.Golpes} arrastre={o.ArrastreAcumulado:0}m"
             : Peligro is Huracan u ? $"rafagas={u.Rafagas} golpes={u.Impactos}"
             : Peligro is HelicopteroDeAtaque h ? $"pasadas={Pasadas} tiros={h.TirosHechos} aciertos={h.Aciertos}" : "";

        // El informe va una vez, al irse el nivel: cada 20 s pedia memoria en plena partida.
        void OnDestroy() { if (desde >= 0f && Peligro != null) GameLog.Line("[Ambiente] " + Datos.Peligro + " " + Resumen()); }

        public const float CadaCruce = 60f, DuraCruce = 15f;   // 60 m a 4 m/s: cruza una vez y se disipa

        void Cruce(Tornado t, bool sopla)
        {
            if (!sopla) { t.gameObject.SetActive(false); reloj = 0f; return; }
            reloj += Time.deltaTime;
            bool activo = t.gameObject.activeSelf;
            if (!activo && (Pasadas == 0 || reloj >= CadaCruce - DuraCruce))
            {
                // Pasa de costado por donde esta el jugador (a 5 m del centro), alternando el sentido.
                var camara = Ojo;
                var medio = camara != null ? new Vector3(camara.transform.position.x, 0f, camara.transform.position.z + 5f) : new Vector3(0f, 0f, 41f);
                var a = medio + Vector3.left * 30f; var b = medio + Vector3.right * 30f;
                if (Pasadas % 2 == 1) (a, b) = (b, a);
                t.transform.position = a; t.Recorrido = new[] { b };
                t.gameObject.SetActive(true);
                Pasadas++; reloj = 0f;
                GameLog.Line("[Ambiente] cruza el tornado " + Pasadas);
            }
            else if (activo && reloj >= DuraCruce) { t.gameObject.SetActive(false); reloj = 0f; }
        }

        // Una pasada: entra desde lejos hacia donde esta el jugador, ametralla un rato y se va.
        void Pasada(HelicopteroDeAtaque h, bool sopla)
        {
            if (!sopla) { h.gameObject.SetActive(false); reloj = 0f; return; }
            bool activo = h.gameObject.activeSelf;
            if (h.Derribado) return;
            reloj += Time.deltaTime;
            if (!activo && (Pasadas == 0 || reloj >= CadaPasada - DuraPasada))
            {
                var camara = Ojo;
                var meta = camara != null ? camara.transform.position : Vector3.zero;
                if (Physics.Raycast(meta, Vector3.down, out var piso, 30f, ~0, QueryTriggerInteraction.Ignore)) meta = piso.point;
                h.Ancla = meta; h.Aterrizando = false;
                h.gameObject.SetActive(true); h.Asegurar();
                h.transform.position = meta + new Vector3(-90f, h.Altura, 40f);
                Pasadas++; reloj = 0f;
                KitDeAmbiente.SonarEn("alerta", meta + Vector3.up * 2f, 1f);
                GameLog.Line("[Ambiente] pasada de helicoptero " + Pasadas);
            }
            else if (activo && reloj >= DuraPasada + 6f) { h.gameObject.SetActive(false); reloj = 0f; }
            else if (activo && reloj >= DuraPasada) h.Ancla = new Vector3(h.Ancla.x + 200f * Time.deltaTime, h.Ancla.y, h.Ancla.z);
        }

        public static Text Cartel(Transform padre)
        {
            var go = new GameObject("CartelDeAmbiente", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
            go.transform.SetParent(padre, false);
            var c = go.GetComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceCamera; c.sortingOrder = 90;
            var e = go.GetComponent<CanvasScaler>(); e.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; e.referenceResolution = new Vector2(1280f, 720f); e.matchWidthOrHeight = 0.5f;
            var t = new GameObject("Texto", typeof(RectTransform), typeof(Text), typeof(Outline)).GetComponent<Text>();
            t.transform.SetParent(go.transform, false);
            t.font = SP.Presentation.FuentesBelicas.Para(0); t.fontSize = 28; t.alignment = TextAnchor.MiddleCenter; t.raycastTarget = false;
            t.color = new Color(1f, 0.75f, 0.15f); t.horizontalOverflow = HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow;
            t.GetComponent<Outline>().effectColor = new Color(0f, 0f, 0f, 0.85f);
            t.rectTransform.anchorMin = t.rectTransform.anchorMax = new Vector2(0.5f, 0.72f);
            return t;
        }
    }
}
