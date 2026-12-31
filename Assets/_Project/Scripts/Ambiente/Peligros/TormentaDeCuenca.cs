using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using SP.Core;
using SP.Zombis;

namespace SP.Ambiente
{
    // Prueba de un peligro de ambiente en un nivel viejo, detras de un interruptor (apagado por defecto): en el capitulo 6 de
    // Sal Negra la tormenta de sal, que hasta ahora era solo dibujo, empuja, desvia los tiros y arrastra escombros.
    // Se prende con PlayerPrefs "sp_amb_tormenta_cuenca" = 1 o el argumento -ambtormenta. No edita la escena ni el nivel.
    public sealed partial class TormentaDeCuenca : MonoBehaviour
    {
        public const string Clave = "sp_amb_tormenta_cuenca", Argumento = "-ambtormenta";

        JuegoZombi juego;
        Huracan huracan;
        Text aviso;
        Canvas lienzo;
        float reloj, sal;
        int rafagas;

        public static bool Activada => PlayerPrefs.GetInt(Clave, 0) == 1 || System.Array.IndexOf(System.Environment.GetCommandLineArgs(), Argumento) >= 0;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Enganchar()
        {
            SceneManager.sceneLoaded -= AlCargar;
            SceneManager.sceneLoaded += AlCargar;
        }

        static void AlCargar(Scene escena, LoadSceneMode modo)
        {
            if (!Activada || !SP.Red.Sesion.TengoAutoridad) return;   // en red la decide el anfitrion (NivelCuenca.Red)
            foreach (var raiz in escena.GetRootGameObjects())
            {
                var j = raiz.GetComponentInChildren<JuegoZombi>();
                if (j != null) { Colocar(j); return; }
            }
        }

        public static TormentaDeCuenca Colocar(JuegoZombi juego)
        {
            if (!(juego.Nivel is NivelCuenca nivel)) return null;
            var t = new GameObject("TormentaDeCuenca").AddComponent<TormentaDeCuenca>();
            SceneManager.MoveGameObjectToScene(t.gameObject, juego.gameObject.scene);
            t.juego = juego;
            nivel.PonerTormenta(t);
            t.huracan = Crear(nivel, t.transform);
            t.aviso = CrearCartel(t.transform);
            t.lienzo = t.aviso.GetComponentInParent<Canvas>();
            GameLog.Line("[Ambiente] tormenta de sal con efecto real en la cuenca");
            return t;
        }

        // El peligro, con las medidas de la cuenca. El refugio queda al abrigo.
        public static Huracan Crear(NivelZombi nivel, Transform padre)
        {
            var go = new GameObject("Huracan");
            go.transform.SetParent(padre, false);
            var h = go.AddComponent<Huracan>();
            h.Manual = true; h.Niebla = false; h.Lluvia = false;
            h.Centro = new Vector3(0f, 2f, 65f); h.Tamano = new Vector3(80f, 30f, 160f);
            h.Direccion = new Vector3(13f, 0f, -3f);   // la misma que los granos de sal
            h.VientoBase = 1.5f; h.VientoDeRafaga = 9f; h.EmpujeBase = 0.3f; h.EmpujeDeRafaga = 2.5f;
            h.SegundosDeCalma = 14f; h.DanoDeObjeto = 4; h.Objetos = 10;
            Resguardo.Crear(go.transform, nivel.CentroDelRefugio, nivel.TamanoDelRefugio);
            h.Asegurar();
            return h;
        }

        static Text CrearCartel(Transform padre)
        {
            var go = new GameObject("CartelDeTormenta", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
            go.transform.SetParent(padre, false);
            var c = go.GetComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceCamera; c.sortingOrder = 90;
            var e = go.GetComponent<CanvasScaler>(); e.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; e.referenceResolution = new Vector2(1280f, 720f); e.matchWidthOrHeight = 0.5f;
            var t = new GameObject("Texto", typeof(RectTransform), typeof(Text), typeof(Outline)).GetComponent<Text>();
            t.transform.SetParent(go.transform, false);
            t.font = SP.Presentation.FuentesBelicas.Para(0); t.fontSize = 28; t.alignment = TextAnchor.MiddleCenter; t.raycastTarget = false;
            t.color = new Color(1f, 0.75f, 0.15f); t.horizontalOverflow = HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow;
            t.GetComponent<Outline>().effectColor = new Color(0f, 0f, 0f, 0.85f);
            t.rectTransform.anchorMin = t.rectTransform.anchorMax = new Vector2(0.5f, 0.66f);   // [sub19] a 0.72 pisaba el cartel del capitulo
            return t;
        }

        // [sub19] Con la zona entera (80 x 160 m) 10 escombros no golpeaban a nadie: la pared de viento acompaña al grupo.
        public const float LadoDeLaPared = 30f;
        public static void Acompanar(Huracan h, NivelZombi nivel)
        {
            Vector3 suma = Vector3.zero; int n = 0;
            foreach (var s in nivel.Supervivientes) if (s != null && s.Vivo) { suma += s.transform.position; n++; }
            if (n == 0) return;
            suma /= n;
            h.Centro = new Vector3(suma.x, 2f, suma.z); h.Tamano = new Vector3(LadoDeLaPared, 30f, LadoDeLaPared);
        }

        // [sub19] Los escombros les pegaban casi siempre a los infectados: la sal que arrastra la rafaga lastima al grupo al descubierto.
        public const float SegundosEntreGranos = 0.7f;
        public const int DanoDeLaSal = 2;
        public static void Arenar(Huracan h, NivelZombi nivel, float dt, ref float reloj)
        {
            if (h.Fase != FaseDelHuracan.Rafaga) { reloj = 0f; return; }
            reloj += dt;
            if (reloj < SegundosEntreGranos || !SP.Red.Sesion.TengoAutoridad) return;
            reloj -= SegundosEntreGranos;
            foreach (var s in nivel.Supervivientes)
                if (s.EnPie && h.Expuesto(s.transform.position) && !h.ACubierto(s.Salud)) s.Salud.TakeDamage(DanoDeLaSal, -1);
        }

        // Solo sopla mientras se juega: ni en cinematicas, pausa, refugio inicial o final.
        public static bool Sopla(FaseDelNivel fase) => fase == FaseDelNivel.Fusibles || fase == FaseDelNivel.Tablero || fase == FaseDelNivel.Alarma || fase == FaseDelNivel.Refugiarse;

        void Update()
        {
            if (juego == null) { Destroy(gameObject); return; }
            // Sigue el reloj del nivel, que no avanza en pausa ni en cinematicas (y en el piloto automatico corre varios pasos por cuadro).
            float dt = Mathf.Clamp(juego.Nivel.Tiempo - reloj, 0f, 0.25f);
            reloj = juego.Nivel.Tiempo;
            bool sopla = !juego.EnCinematica && !juego.Pausado && Sopla(juego.Nivel.Fase);
            if (huracan.gameObject.activeSelf != sopla) huracan.gameObject.SetActive(sopla);
            if (sopla) { Acompanar(huracan, juego.Nivel); huracan.Paso(dt); Arenar(huracan, juego.Nivel, dt, ref sal); }
            if (huracan.Rafagas > rafagas) { rafagas = huracan.Rafagas; GameLog.Line($"[Ambiente] rafaga {rafagas}, escombros que golpearon: {huracan.Impactos}"); }
            var camara = juego.Camara;
            if (camara != null && lienzo.worldCamera != camara) { lienzo.worldCamera = camara; lienzo.planeDistance = camara.nearClipPlane + 0.03f; }
            var dicho = sopla && camara != null ? huracan.Aviso(camara.transform.position) ?? "" : "";
            SP.Sonido.Voz.Dialogo.SiCambia(aviso.text, dicho);
            aviso.text = dicho;
        }
    }
}
