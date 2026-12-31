using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

namespace SP.Presentation
{
    // Ronda 12: dos fuentes belicas (OFL, Resources/UI/Fuentes) para TODOS los textos: menu inicial, tutorial y partida.
    //  - Black Ops One para titulos y cifras grandes (tamano >= UmbralTitulo).
    //  - Barlow Condensed SemiBold para el resto del HUD y los textos del mundo (se lee a tamano chico; la plantilla militar no).
    // Los ~55 sitios que crean un Text usan la fuente por defecto de Unity; en vez de tocarlos uno por uno, este gestor cambia
    // la fuente de todo Text/TextMesh (activo o no) al cargar una escena y cada 0,25 s (los que se crean en partida).
    public class FuentesBelicas : MonoBehaviour
    {
        public const int UmbralTitulo = 26;
        public const string RutaTitulo = "UI/Fuentes/BlackOpsOne-Regular", RutaTexto = "UI/Fuentes/BarlowCondensed-SemiBold";
        public static int Cambiados { get; private set; }

        static FuentesBelicas instancia;
        float proximo;

        public static Font Titulo => SP.Core.RecursosCache.Cargar<Font>(RutaTitulo);
        public static Font Texto => SP.Core.RecursosCache.Cargar<Font>(RutaTexto);

        // Ronda 13 (T22): unico punto del gameplay que pide fuente. Titulo si tamano >= UmbralTitulo, Texto en el resto;
        // si las fuentes belicas no cargaron (p. ej. Edit mode sin Resources) cae en la integrada de Unity.
        public static Font Para(int tamano = 0)
        {
            var f = tamano >= UmbralTitulo ? Titulo : Texto;
            return f != null ? f : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { instancia = null; Cambiados = 0; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Iniciar()
        {
            if (instancia != null) return;
            var go = new GameObject("FuentesBelicas");
            DontDestroyOnLoad(go);
            instancia = go.AddComponent<FuentesBelicas>();
            SceneManager.sceneLoaded += (e, m) => Aplicar();
            Aplicar();
        }

        void Update()
        {
            if (Time.unscaledTime < proximo) return;
            // Bug #052: el barrido de toda la escena (incluidos inactivos) cada 0,25 s costaba 2-8 ms por vez.
            proximo = Time.unscaledTime + 2.5f;
            Aplicar(FindObjectsInactive.Exclude);
        }

        public static bool EsBelica(Font f) => f != null && (f.name == "BlackOpsOne-Regular" || f.name == "BarlowCondensed-SemiBold" || f.name.StartsWith("Exo2-"));

        // Aplica las fuentes a todo lo que este en las escenas cargadas. Devuelve cuantos textos cambio.
        public static int Aplicar() => Aplicar(FindObjectsInactive.Include);

        public static int Aplicar(FindObjectsInactive inactivos)
        {
            var titulo = Titulo; var texto = Texto;
            if (titulo == null || texto == null) return 0;
            int n = 0;
            if (inactivos == FindObjectsInactive.Exclude)
            {
                // Pulido de rendimiento: FindObjectsByType<Text> recorre los ~11.000 scripts de la escena (2-2,5 ms por barrido, cada 2,5 s).
                // Los Canvas son nativos (barrido casi gratis) y el registro de UGUI ya conoce los graficos activos de cada uno.
                var canvases = Object.FindObjectsByType<Canvas>(FindObjectsInactive.Exclude);
                for (int c = 0; c < canvases.Length; c++)
                {
                    var gs = GraphicRegistry.GetGraphicsForCanvas(canvases[c]);
                    for (int g = 0; g < gs.Count; g++) if (gs[g] is Text t && Aplicar(t, titulo, texto)) n++;
                }
            }
            else
            {
                var textos = Object.FindObjectsByType<Text>(inactivos);
                for (int i = 0; i < textos.Length; i++) if (Aplicar(textos[i], titulo, texto)) n++;
            }
            var mallas = Object.FindObjectsByType<TextMesh>(inactivos);
            for (int i = 0; i < mallas.Length; i++) if (Aplicar(mallas[i], texto)) n++;
            Cambiados += n;
            return n;
        }

        public static bool Aplicar(Text t, Font titulo, Font texto)
        {
            if (t == null) return false;
            bool grande = t.fontSize >= UmbralTitulo;
            bool cambio = false;
            // Ronda 13 (T22): los textos creados con FuentesBelicas.Para ya traen fuente belica; aca solo se centraliza el estilo.
            if (!EsBelica(t.font)) { t.font = grande ? titulo : texto; cambio = true; }
            // Ya es SemiBold: pedirle negrita de nuevo la sintetiza y la empasta.
            if (t.fontStyle == FontStyle.Bold) { t.fontStyle = FontStyle.Normal; cambio = true; }
            else if (t.fontStyle == FontStyle.BoldAndItalic) { t.fontStyle = FontStyle.Italic; cambio = true; }
            if (grande && t.fontStyle != FontStyle.Normal) { t.fontStyle = FontStyle.Normal; cambio = true; }
            return cambio;
        }

        public static bool Aplicar(TextMesh m, Font texto)
        {
            if (m == null || EsBelica(m.font)) return false;
            m.font = texto;
            if (m.fontStyle == FontStyle.Bold) m.fontStyle = FontStyle.Normal;
            var mr = m.GetComponent<MeshRenderer>();
            if (mr != null) mr.sharedMaterial = texto.material;
            return true;
        }
    }
}
