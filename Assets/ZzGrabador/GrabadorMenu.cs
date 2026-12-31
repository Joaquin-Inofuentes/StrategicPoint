using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using SP.Presentation;
using SP.UI;
using SP.UI.Modos;

// -bot menu (sub04): menu principal -> MODOS -> cada tarjeta y su ventana -> CONFIGURACIONES -> CONTENIDO -> volver.
public partial class Grabador
{
    static Button BotonVisible(System.Func<Button, bool> cumple) => FindObjectsByType<Button>(FindObjectsInactive.Exclude, FindObjectsSortMode.None)
        .FirstOrDefault(b => b.IsInteractable() && cumple(b));
    static Button ConTexto(string texto) => BotonVisible(b => { var t = b.GetComponentInChildren<Text>(); return t != null && t.text.ToUpperInvariant().StartsWith(texto); });
    static Button ConNombre(string nombre) => BotonVisible(b => b.name == nombre);

    static void Elegir(Component c) { if (c != null) UiKit.Elegir(c); }
    static void Enter(Component c)
    {
        if (c != null) ExecuteEvents.Execute(c.gameObject, new BaseEventData(EventSystem.current), ExecuteEvents.submitHandler);
    }

    // Muestra el boton elegido un momento y lo aprieta, como con teclado.
    IEnumerator Tocar(Button b, string que, float antes, float despues)
    {
        if (b == null) { Debug.LogError("[BOT] menu: falta el boton " + que); yield break; }
        Elegir(b);
        yield return Espera(antes);
        Log("Se aprieta " + que);
        Enter(b);
        yield return Espera(despues);
    }

    IEnumerator Menu()
    {
        if (SceneManager.GetActiveScene().name != "SC_MainMenu") SceneManager.LoadScene("SC_MainMenu");
        yield return Espera(2f);
        var menu = FindFirstObjectByType<MainMenuController>();
        if (menu == null) { Debug.LogError("[BOT] menu: no hay menu principal"); yield break; }
        Log("Menu principal");
        yield return Espera(3f);
        // [sub39] El camino del jugador: JUGAR -> "¿Querés jugar el tutorial?" -> NO -> modos con miniatura. Antes se entraba por el boton MODOS
        // (que sigue estando, como cabecera de los accesos de la pantalla inicial).
        yield return Tocar(ConNombre("PlayButton"), "JUGAR", 1f, 2f);
        var pregunta = FindFirstObjectByType<SP.UI.Inicio.PreguntaDeTutorial>();
        if (pregunta == null) { Debug.LogError("[BOT] menu: JUGAR no abrio la pregunta del tutorial"); yield break; }
        Log("Pregunta del tutorial: elegido " + (EventSystem.current.currentSelectedGameObject != null ? EventSystem.current.currentSelectedGameObject.name : "nada"));
        yield return Espera(1.5f);
        // Con la flecha se pasa de SÍ a NO, como con teclado o mando.
        ExecuteEvents.Execute(pregunta.Si.gameObject, new AxisEventData(EventSystem.current) { moveDir = MoveDirection.Right }, ExecuteEvents.moveHandler);
        yield return Espera(1f);
        yield return Tocar(pregunta.No, "NO (elegir modo)", 0.5f, 3f);
        var pantalla = FindFirstObjectByType<PantallaDeModos>();
        if (pantalla == null) { Debug.LogError("[BOT] menu: no se abrio la pantalla de modos"); yield break; }
        var modos = CatalogoDeModos.Todos;
        for (int i = 0; i < modos.Length; i++)
        {
            var tarjeta = pantalla.Tarjetas[i];
            Elegir(tarjeta);
            yield return Espera(1f);
            // Tres Sendas entra directo a la partida: se muestra la tarjeta y se sigue (su clip lo graba la duena del modo).
            if (modos[i].Id == "moba") { Log("Tarjeta " + modos[i].Nombre + " (entra directo al modo, no se aprieta)"); continue; }
            Log("Tarjeta " + modos[i].Nombre);
            Enter(tarjeta);
            yield return Espera(3f);
            var volver = ConTexto("VOLVER") ?? ConNombre("Salir");
            if (volver == null) { Debug.LogError("[BOT] menu: sin VOLVER en " + modos[i].Id); yield break; }
            volver.onClick.Invoke();
            yield return Espera(0.6f);
        }
        yield return Tocar(ConNombre(PantallaDeModos.NombreDeVolver), "VOLVER de modos", 1f, 2f);
        // [sub39] Un acceso directo de la pantalla inicial (miniatura de ZOMBIS) y vuelta.
        var acceso = ConNombre("Acceso_zombis");
        yield return Tocar(acceso, "acceso ZOMBIS de la pantalla inicial", 1f, 3f);
        var volverDeAcceso = ConTexto("VOLVER") ?? ConNombre("Salir");
        if (volverDeAcceso != null) { volverDeAcceso.onClick.Invoke(); yield return Espera(1f); }
        yield return Tocar(ConNombre(PantallaDeModos.NombreDeVolver), "VOLVER de modos", 1f, 2f);
        menu.OnConfiguracionesClicked();
        Log("CONFIGURACIONES");
        yield return Espera(4f);
        yield return Tocar(ConNombre(PanelAjustesExtra.BotonContenido), "CONTENIDO", 1f, 3f);
        var fila = ConNombre(PanelAjustesExtra.BotonAdaptativa);
        Log($"Adaptativa: activada={SP.Adaptativa.Adaptacion.Activada} guardada={PlayerPrefs.HasKey(SP.Adaptativa.Adaptacion.Clave)} " +
            $"valor={PlayerPrefs.GetInt(SP.Adaptativa.Adaptacion.Clave, -1)} en pantalla={string.Join("|", fila.GetComponentsInChildren<Text>().Select(t => t.name + ":" + t.text))}");
        // Cada interruptor se cambia y se deja como estaba.
        foreach (var nombre in new[] { PanelAjustesExtra.BotonClima, PanelAjustesExtra.BotonTormenta, PanelAjustesExtra.BotonIa })
        {
            yield return Tocar(ConNombre(nombre), nombre, 0.7f, 1f);
            yield return Tocar(ConNombre(nombre), nombre + " (se repone)", 0.3f, 0.5f);
        }
        yield return Tocar(ConNombre(VistaDeContenido.Volver), "VOLVER de contenido", 0.7f, 2f);
        var cerrar = ConNombre("BackButton");
        yield return Tocar(cerrar, "VOLVER de configuraciones", 0.7f, 3f);
        Log("Recorrido de menus terminado");
    }
}
