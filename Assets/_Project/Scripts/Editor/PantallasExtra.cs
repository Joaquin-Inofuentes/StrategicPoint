using System.Collections;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;
using SP.Historia;
using SP.Presentation;
using SP.UI;
using SP.UI.Modos;
using SP.UI.Inicio;
using UnityEngine.SceneManagement;
using Fotos = SP.EditorTools.CapturasDeUiCompletas;

namespace SP.EditorTools
{
    // Las pantallas que no estaban en el recorrido: modos, mapas, lobby, historia, diario y el HUD de cada modo.
    public static class PantallasExtra
    {
        internal static void Llamar(object o, string metodo, params object[] args)
        {
            if (o == null) { Debug.LogWarning("[CapturasUi] sin objeto para " + metodo); return; }
            var m = o.GetType().GetMethods(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public).FirstOrDefault(x => x.Name == metodo && x.GetParameters().Length == args.Length);
            if (m == null) { Debug.LogWarning("[CapturasUi] sin metodo " + metodo); return; }
            m.Invoke(o, args);
        }

        public static IEnumerator Todo()
        {
            yield return Fotos.Cargar("SC_MainMenu", 1.5f);
            var menu = Object.FindFirstObjectByType<MainMenuController>();
            var raiz = GameObject.Find("PlayButton").transform.parent;
            var modos = PantallaDeModos.Abrir(menu, raiz, null);
            yield return Fotos.Segundos(0.6f);
            yield return Fotos.Foto("modos");
            modos.gameObject.SetActive(false);
            foreach (var modo in CatalogoDeModos.Todos.Where(m => !m.EsDeConsulta))
            {
                var mapas = PantallaDeMapas.Abrir(raiz, modo);
                yield return Fotos.Segundos(0.6f);
                yield return Fotos.Foto("mapas_" + modo.Id);
                Object.Destroy(mapas.gameObject);
                yield return null;
            }

            var lobby = SP.UI.Lobby.PantallaDeLobby.Abrir(raiz);
            yield return Fotos.Segundos(0.5f);
            yield return Fotos.Foto("lobby_entrada");
            lobby.BotonUnirse.onClick.Invoke();
            yield return Fotos.Foto("lobby_codigo");
            lobby.UnPasoAtras();
            lobby.BotonCrear.onClick.Invoke();
            yield return Fotos.Segundos(0.5f);
            yield return Fotos.Foto("lobby_crear");
            Object.Destroy(lobby.gameObject);

            var diario = DiarioDeHistoria.Abrir();
            diario.Ver(1);
            yield return Fotos.Foto("diario_capitulo");
            diario.Ver(-1);
            yield return Fotos.Foto("diario_personajes");
            diario.Cerrar();
            var escena = EscenaDeHistoria.Abrir(GuionDeCampana.Capitulos[1], Momento.Antes);
            escena.IrA(2);
            yield return Fotos.Foto("historia_escena");
            escena.Cerrar(false);

            foreach (var modo in CatalogoDeModos.Todos.Where(m => !m.EsDeConsulta))
            {
                var mapa = modo.Mapas.FirstOrDefault(m => m.Abierto && m.Id != "continuar");
                if (mapa == null) continue;
                mapa.Preparar?.Invoke();
                Time.timeScale = 1f;
                if (mapa.Cargar != null) mapa.Cargar(); else SceneManager.LoadScene(mapa.Escena);
                yield return Fotos.Cuadros(5);
                yield return Fotos.Segundos(3f);
                yield return Fotos.SaltarIntro();
                yield return Fotos.Segundos(3f);
                yield return Fotos.Foto("hud_" + modo.Id);
            }
        }
    }
}
