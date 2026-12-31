using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using SP.Presentation;
using SP.UI.Modos;

namespace SP.EditorTools
{
    // Pantalla de MODOS. El recorrido real en Play (entrar y volver de cada modo) es RecorridoDeModos.
    public static partial class ChecksCoherencia
    {
        const string MenuDeModos = "Assets/_Project/Scenes/SC_MainMenu.unity";

        [Coherencia("TOT-UI-MODOS-ESCENAS")]
        static List<string> ModosEscenas()
        {
            var f = new List<string>();
            var build = EditorBuildSettings.scenes.Where(s => s.enabled).ToDictionary(s => Path.GetFileNameWithoutExtension(s.path), s => s.path);
            foreach (var modo in CatalogoDeModos.Todos)
                foreach (var escena in modo.Escenas)
                {
                    if (!build.TryGetValue(escena, out var ruta)) { f.Add($"{modo.Id}: {escena} no esta en el build"); continue; }
                    if (!EditorSceneManager.OpenScene(ruta, OpenSceneMode.Single).IsValid()) f.Add($"{modo.Id}: {escena} no abre");
                }
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            return f;
        }

        // Arma el menu como lo arma su Awake (que fuera de Play no se puede llamar entero).
        static (MainMenuController menu, Transform lienzo, Button abrir) MenuArmado()
        {
            EditorSceneManager.OpenScene(MenuDeModos, OpenSceneMode.Single);
            var menu = Object.FindFirstObjectByType<MainMenuController>();
            var lienzo = menu.transform.parent;
            Button De(string n) => lienzo.Find(n).GetComponent<Button>();
            var jugar = De("PlayButton");
            typeof(MainMenuController).GetMethod("PrepararModoZombi", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(menu, new object[] { lienzo, jugar });
            var moba = SP.Moba.MenuMoba.Agregar(lienzo, jugar);
            var ambiente = SP.Ambiente.MenuDeTemporal.Colocar(lienzo, jugar);
            var rts = SP.Rts.MenuRts.Agregar(lienzo, jugar);
            var abrir = PantallaDeModos.Instalar(menu, lienzo, jugar, moba, ambiente, rts);
            SP.Secuencias.MenuDeSecuencias.Agregar(lienzo, menu.BotonZombi, jugar);
            SP.Historia.DiarioDeHistoria.PonerBoton(lienzo);
            lienzo.GetComponent<RecogedorDeBotones>().Recoger();
            return (menu, lienzo, abrir);
        }

        // QUE MEDIA (sub04): los botones sueltos de cada modo quedaban recogidos y en el menu se veian JUGAR, TUTORIAL, SALIR y un unico
        // boton MODOS. QUE MIDE AHORA (fase 3, sub40): lo mismo de los recogidos, y MODOS pasa a ser uno mas de ellos, porque la pantalla
        // inicial muestra solo JUGAR, CONFIGURACIONES y CRÉDITOS (los tres exactos se miden en TOT-INICIO-TRES-BOTONES, con el menu armado
        // por su Awake). No es mas debil: aca sigue sin aceptarse ningun boton suelto fuera de la lista y se agregan dos tarjetas.
        [Coherencia("TOT-UI-MODOS-BOTONES")]
        static List<string> ModosBotones()
        {
            var f = new List<string>();
            var (menu, lienzo, abrir) = MenuArmado();
            var hijos = lienzo.Cast<Transform>().Where(h => h.gameObject.activeSelf && h.GetComponent<Button>() != null).ToList();
            foreach (var nombre in CatalogoDeModos.Todos.Where(m => m.Boton != null).Select(m => m.Boton).Concat(new[] { PantallaDeModos.NombreDelBoton }))
            {
                var iguales = hijos.Where(h => h.name == nombre).ToList();
                if (iguales.Count != 1) { f.Add($"{nombre}: hay {iguales.Count}"); continue; }
                if (iguales[0].GetComponent<BotonRecogido>() == null || iguales[0].GetComponent<CanvasGroup>().alpha > 0f) f.Add(nombre + " sigue suelto en la pantalla principal");
            }
            var visibles = hijos.Where(h => h.GetComponent<BotonRecogido>() == null).ToList();
            var textos = visibles.Select(h => h.GetComponentInChildren<Text>(true).text).ToList();
            foreach (var repetido in textos.GroupBy(t => t).Where(g => g.Count() > 1)) f.Add("boton duplicado en el menu: " + repetido.Key);
            // MenuArmado no corre el Awake del menu: TUTORIAL y SALIR de la escena siguen prendidos aca (el Awake los apaga).
            foreach (var h in visibles.Where(h => h.name != "PlayButton" && h.name != "TutorialButton" && h.name != "ExitButton")) f.Add("boton suelto que no se esperaba: " + h.name);
            if (abrir == null || abrir.name != PantallaDeModos.NombreDelBoton) f.Add("Instalar no devuelve el boton MODOS (lo usan los recorridos)");

            var panel = PantallaDeModos.Abrir(menu, lienzo, abrir);
            if (panel.Tarjetas.Count != CatalogoDeModos.Todos.Length) f.Add($"tarjetas: {panel.Tarjetas.Count} de {CatalogoDeModos.Todos.Length}");
            if (panel.transform.Find("Contenido/" + PantallaDeModos.NombreDeVolver) == null) f.Add("falta VOLVER");
            // Las ventanas de los modulos clonan los botones recogidos: las copias tienen que verse.
            var copia = Object.Instantiate(lienzo.Find("ZombiButton").gameObject, lienzo);
            var grupo = copia.GetComponent<CanvasGroup>();
            if (grupo != null && (grupo.alpha < 1f || !grupo.interactable)) f.Add("la copia de un boton recogido queda invisible");
            return f;
        }

        [Coherencia("TOT-UI-MODOS-CAJAS")]
        static List<string> ModosCajas()
        {
            var f = new List<string>();
            var (menu, lienzo, abrir) = MenuArmado();
            var panel = PantallaDeModos.Abrir(menu, lienzo, abrir);
            Canvas.ForceUpdateCanvases();
            foreach (var t in panel.GetComponentsInChildren<Text>(true))
            {
                var caja = t.rectTransform.sizeDelta;
                var a = t.GetGenerationSettings(new Vector2(caja.x, 0f));
                a.resizeTextForBestFit = false; a.fontSize = t.resizeTextMinSize; a.scaleFactor = 1f;
                float alto = t.cachedTextGeneratorForLayout.GetPreferredHeight(t.text, a);
                if (alto > caja.y + 3f) f.Add($"'{t.text}' necesita {alto:0} de alto y tiene {caja.y:0}");
            }
            var cajas = panel.GetComponentsInChildren<Button>(true).Select(b => (b.name, r: new Rect(((RectTransform)b.transform).anchoredPosition - ((RectTransform)b.transform).sizeDelta * 0.5f, ((RectTransform)b.transform).sizeDelta))).ToList();
            var pantalla = new Rect(-480f, -270f, 960f, 540f);
            for (int i = 0; i < cajas.Count; i++)
            {
                var r = cajas[i].r;
                if (r.xMin < pantalla.xMin || r.xMax > pantalla.xMax || r.yMin < pantalla.yMin || r.yMax > pantalla.yMax) f.Add(cajas[i].name + " se sale de 960x540");
                for (int j = i + 1; j < cajas.Count; j++) if (r.Overlaps(cajas[j].r)) f.Add($"{cajas[i].name} se superpone con {cajas[j].name}");
            }
            return f;
        }

        [Coherencia("TOT-UI-MODOS-ZOMBI-ENTRA")]
        static List<string> ModosZombiEntra()
        {
            var f = new List<string>();
            var (menu, lienzo, _) = MenuArmado();
            // Con partida guardada aparece CONTINUAR y la ventana tiene una fila mas: es el caso que se cortaba.
            string previa = SP.Zombis.GuardadoZombi.RutaDePrueba;
            SP.Zombis.GuardadoZombi.RutaDePrueba = "Temp/partida_zombi_modos.json";
            try
            {
                File.WriteAllText(SP.Zombis.GuardadoZombi.Ruta, JsonUtility.ToJson(new SP.Zombis.GuardadoZombi.Partida()));
                var panel = SP.Zombis.MenuZombi.Abrir(lienzo, lienzo.Find("PlayButton").GetComponent<Button>(), (a, b) => { }, null);
                if (panel.transform.Find("Continuar") == null) f.Add("no aparecio CONTINUAR: no se probo el caso largo");
                foreach (var b in panel.GetComponentsInChildren<Button>(true))
                {
                    var rt = (RectTransform)b.transform;
                    if (rt.anchoredPosition.y - rt.sizeDelta.y * 0.5f < -270f || rt.anchoredPosition.y + rt.sizeDelta.y * 0.5f > 270f) f.Add(b.name + " se sale de 960x540");
                }
            }
            finally { File.Delete(SP.Zombis.GuardadoZombi.Ruta); SP.Zombis.GuardadoZombi.RutaDePrueba = previa; }
            return f;
        }

        [Coherencia("TOT-UI-CONTENIDO")]
        static List<string> UiContenido()
        {
            var f = new List<string>();
            // Ajustes reales de cada modulo: se guardan y se reponen.
            var claves = SP.Ambiente.ClimaEnModos.Tabla.Select(e => SP.Ambiente.ClimaEnModos.Clave(e.Escena))
                .Concat(new[] { SP.Ambiente.TormentaDeCuenca.Clave, SP.Ai.Goap.InterruptorGoap.Preferencia, SP.Adaptativa.Adaptacion.Clave }).ToArray();
            var previas = claves.ToDictionary(c => c, c => PlayerPrefs.HasKey(c) ? PlayerPrefs.GetInt(c) : (int?)null);
            bool zombi = SP.Bestiario.BestiarioEnCampana.Activo, soldados = SP.Bestiario.NeutralesDeBestiario.Activo;
            var panel = new GameObject("Ajustes", typeof(RectTransform));
            try
            {
                SP.UI.PanelAjustesExtra.Preparar(panel);
                SP.UI.PanelAjustesExtra.Preparar(panel);   // dos veces: no duplica
                Button B(string n) => SP.Core.BuscarHijo.Ruta(panel.transform, n)?.GetComponent<Button>();
                var vista = panel.GetComponent<SP.UI.VistaDeContenido>();
                void Alterna(string nombre, System.Func<bool> leer, params string[] guardadas)
                {
                    var b = B(nombre);
                    if (b == null) { f.Add("falta " + nombre); return; }
                    if (panel.transform.Cast<Transform>().Count(h => h.name == nombre) != 1) f.Add(nombre + " duplicado");
                    bool antes = leer();
                    foreach (var c in guardadas) PlayerPrefs.DeleteKey(c);
                    bool inicial = leer();
                    b.onClick.Invoke();
                    if (leer() == inicial) f.Add(nombre + " no cambia el ajuste");
                    foreach (var c in guardadas) if (!PlayerPrefs.HasKey(c)) f.Add($"{nombre} no guarda {c}");
                    b.onClick.Invoke();
                    if (leer() != inicial) f.Add(nombre + " no vuelve atras");
                }
                var clima = SP.Ambiente.ClimaEnModos.Tabla;
                Alterna(SP.UI.PanelAjustesExtra.BotonClima, () => clima.All(e => SP.Ambiente.ClimaEnModos.Activado(e, new string[0])),
                    clima.Select(e => SP.Ambiente.ClimaEnModos.Clave(e.Escena)).ToArray());
                Alterna(SP.UI.PanelAjustesExtra.BotonTormenta, () => PlayerPrefs.GetInt(SP.Ambiente.TormentaDeCuenca.Clave, 0) == 1, SP.Ambiente.TormentaDeCuenca.Clave);
                Alterna(SP.UI.PanelAjustesExtra.BotonIa, () => SP.Ai.Goap.InterruptorGoap.Opcion, SP.Ai.Goap.InterruptorGoap.Preferencia);
                Alterna(SP.UI.PanelAjustesExtra.BotonAdaptativa, () => SP.Adaptativa.Adaptacion.Activada, SP.Adaptativa.Adaptacion.Clave);
                // Bestiario: su modulo no lo guarda (se apaga al cerrar el juego); se comprueba el ajuste en memoria.
                Alterna(SP.UI.PanelAjustesExtra.BotonBestiarioZombi, () => SP.Bestiario.BestiarioEnCampana.Activo);
                Alterna(SP.UI.PanelAjustesExtra.BotonBestiarioSoldados, () => SP.Bestiario.NeutralesDeBestiario.Activo);

                var fila = SP.Core.BuscarHijo.Ruta(panel.transform, SP.UI.PanelAjustesExtra.BotonClima).gameObject;
                if (fila.activeSelf) f.Add("los interruptores se ven fuera de CONTENIDO");
                B(SP.UI.PanelAjustesExtra.BotonContenido).onClick.Invoke();
                if (!vista.Visible || !fila.activeSelf || B(SP.UI.PanelAjustesExtra.BotonContenido).gameObject.activeSelf) f.Add("CONTENIDO no cambia de vista");
                B(SP.UI.VistaDeContenido.Volver).onClick.Invoke();
                if (vista.Visible || fila.activeSelf || !B(SP.UI.PanelAjustesExtra.BotonContenido).gameObject.activeSelf) f.Add("VOLVER no regresa");
            }
            finally
            {
                Object.DestroyImmediate(panel);
                foreach (var p in previas) if (p.Value.HasValue) PlayerPrefs.SetInt(p.Key, p.Value.Value); else PlayerPrefs.DeleteKey(p.Key);
                PlayerPrefs.Save();
                SP.Bestiario.BestiarioEnCampana.Activo = zombi; SP.Bestiario.NeutralesDeBestiario.Activo = soldados;
            }
            return f;
        }

        [Coherencia("TOT-UI-MODOS-MARCO")]
        static string ModosMarcoNoSeClona()
        {
            var go = new GameObject("Boton", typeof(RectTransform), typeof(Image), typeof(Button), typeof(SP.UI.ButtonSfx));
            go.GetComponent<SP.UI.ButtonSfx>().OnSelect(null);
            var copia = Object.Instantiate(go);
            // Fuera de Play no corre OnEnable solo.
            typeof(SP.UI.ButtonSfx).GetMethod("OnEnable", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(copia.GetComponent<SP.UI.ButtonSfx>(), null);
            var marco = copia.GetComponent<Outline>();
            bool mal = marco != null && marco.enabled;
            Object.DestroyImmediate(go); Object.DestroyImmediate(copia);
            return mal ? "la copia de un boton elegido queda con el marco prendido" : null;
        }

        [Coherencia("TOT-UI-MODOS-VUELTA")]
        static List<string> ModosVuelta()
        {
            const string S = "Assets/_Project/Scripts/";
            // Quien carga SC_MainMenu desde cada modo (campana, bandera y puestos usan la pausa comun).
            var quien = new Dictionary<string, string>
            {
                { "campana", "Presentation/PauseController.cs" }, { "libreta", "Presentation/PauseController.cs" }, { "bandera", "Presentation/PauseController.cs" }, { "puestos", "Presentation/PauseController.cs" },
                { "zombis", "Presentation/PauseController.cs" }, { "cooperativo", "Zombis/JuegoZombi.cs" }, { "moba", "Moba/JuegoMoba.cs" }, { "rts", "Rts/RtsHud.cs" },
                { "tutorial", "Tutorial/TutorialManager.cs" }, { "olas", "Zombis/Olas/JuegoDeOlas.cs" },   // [fase 3] modos nuevos de la lista
                { "vehiculos", "Secuencias/SecuenciaHud.cs" }, { "catastrofes", "Ambiente/Demo/NivelAmbiente.cs" }, { "bestiario", "Bestiario/DesfileDeBestiario.cs" }, { "galerias", "Galerias/VisorDeGaleria.cs" },
            };
            var f = new List<string>();
            foreach (var modo in CatalogoDeModos.Todos.Where(m => m.Escenas.Length > 0))
                if (!quien.TryGetValue(modo.Id, out var archivo) || !File.ReadAllText(S + archivo).Contains("\"SC_MainMenu\""))
                    f.Add(modo.Id + ": sin camino de vuelta al menu");
            return f;
        }
    }
}
