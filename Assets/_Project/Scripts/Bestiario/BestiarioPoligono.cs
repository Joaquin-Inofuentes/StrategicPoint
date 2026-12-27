using SP.Zombis;
using SP.Zombis.Olas;
using UnityEngine;
using UnityEngine.UI;

namespace SP.Bestiario
{
    // Poligono (PLAN_FASE_TOTAL §5.4): se elige un tipo en el bestiario y se lo enfrenta en una arena sin olas, con su ficha en pantalla.
    // Siempre hay uno (vuelve a los 4 s), la escuadra no muere y los compañeros solo tiran para soltar a alguien.
    public static class BestiarioPoligono
    {
        public const float Regreso = 4f;
        public static FichaDeEnemigo Ficha;
        public static bool Activo => Ficha != null;

        public static bool ElPilotoTira;   // para grabar: el soldado que maneja el piloto automatico si tira
        static GameObject cartel;

        static ArenaDeOlas arena;
        static InfectadoDeBestiario bicho;
        static float espera;
        static int creados;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { Ficha = null; arena = null; bicho = null; cartel = null; ElPilotoTira = false; }

        // Cambia de tipo sin salir de la arena: se va el que esta y aparece el nuevo, con su ficha.
        public static void Cambiar(FichaDeEnemigo f)
        {
            Ficha = f;
            if (arena == null) return;
            if (bicho != null) { arena.Especiales.Remove(bicho); bicho.Retirar(); ReservaDeBestias.Devolver(bicho); bicho = null; }
            CampoDePeligros.Limpiar();
            espera = 0.5f;
            if (cartel != null) { Object.Destroy(cartel); cartel = Cartel(arena.transform); }
        }

        public static bool PuedeTirar(Infectado blanco) => !Activo || blanco is InfectadoDeBestiario b && b.Presa != null;

        // Lo llama la arena en cada paso; true: estamos en el poligono y no corren las olas.
        public static bool Paso(ArenaDeOlas a, float dt)
        {
            if (!Activo) return false;
            if (arena != a) { arena = a; bicho = null; espera = 1.5f; if (Application.isPlaying) cartel = Cartel(a.transform); }
            foreach (var s in a.Supervivientes)
                if (!s.EnPie) s.Reponer(a.Puestos[s.Jugador].position, SupervivienteZombi.VidaMaxima);
            if (bicho != null && a.Especiales.Contains(bicho) && (bicho.Salud.IsAlive || bicho.PorVolver)) return true;
            espera -= dt;
            if (espera > 0f) return true;
            espera = Regreso;
            var donde = Vector3.MoveTowards(a.Entradas[0].position, Vector3.zero, 5f);
            bicho = ReservaDeBestias.Tomar(a.transform, Ficha, 900 + creados++);
            bicho.Aparecer(donde);
            bicho.Mordida = 1f;
            a.Especiales.Add(bicho);
            return true;
        }

        public static GameObject Cartel(Transform padre)
        {
            var go = new GameObject("FichaDelPoligono", typeof(Canvas), typeof(CanvasScaler));
            go.transform.SetParent(padre, false);
            var lienzo = go.GetComponent<Canvas>();
            lienzo.renderMode = RenderMode.ScreenSpaceOverlay; lienzo.sortingOrder = 5;
            var escala = go.GetComponent<CanvasScaler>();
            escala.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; escala.referenceResolution = new Vector2(960f, 540f); escala.matchWidthOrHeight = 0.5f;
            var t = new GameObject("Texto", typeof(RectTransform), typeof(Text), typeof(Outline)).GetComponent<Text>();
            t.transform.SetParent(go.transform, false);
            var r = t.rectTransform;
            r.anchorMin = new Vector2(0.68f, 0.45f); r.anchorMax = new Vector2(0.99f, 0.95f); r.offsetMin = r.offsetMax = Vector2.zero;
            t.font = SP.Presentation.FuentesBelicas.Para(0); t.fontSize = 14; t.alignment = TextAnchor.UpperRight; t.raycastTarget = false;
            t.text = $"POLIGONO\n<color=#FFD966><b>{Ficha.Nombre.ToUpperInvariant()}</b></color>\n{Ficha.Descripcion}\n<color=#7FE08A><b>COMO GANARLE</b></color>\n{Ficha.Counter}";
            return go;
        }
    }
}
