// VFXFinal · WP-13 · contrato v2-SP
using System.Collections.Generic;
using DaVinci.VFXFinal.Composition;
using DaVinci.VFXFinal.Integration.SP.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DaVinci.VFXFinal.Integration.SP.Bootstrap
{
    /// <summary>
    /// Arranque de la integración en StrategicPoint (anexo D SP, 3). Nada en las escenas: todo empieza acá.
    /// <list type="number">
    /// <item><c>AfterSceneLoad</c>: con <c>-vfxoff</c> (<see cref="SpIntegrationSwitch.OffArgument"/>) termina sin
    /// escuchar nada ni leer el archivo de ajustes (cero rastro, <c>Bug850b</c> y la medición de referencia de WP-29).
    /// Si no, escucha <c>SceneManager.sceneLoaded</c> / <c>sceneUnloaded</c> y el interruptor, y evalúa.</item>
    /// <item>Evaluar: si la integración está encendida (<see cref="SpIntegrationSwitch.IsOn"/>, que incluye la clave de
    /// sesión de los checks, PED-W18-02) y la escena activa es principal (<see cref="SpSceneTable"/>), arma el puente
    /// (<see cref="SpRootFactory"/>); si no, lo desarma.</item>
    /// <item>Sector de la Operación cargado en modo aditivo (<c>CargadorDeEntorno</c>, <c>Core/CargadorDeEntorno.cs:28</c>,
    /// no avisa): <see cref="SpBridgeHost.OnSectorLoaded"/>.</item>
    /// <item>Panel "EFECTOS VFX" de WP-26 (G3-02): se instala una vez al arrancar, salvo con la integración apagada "como
    /// <c>-vfxoff</c>" (<see cref="SpIntegrationSwitch.HardOff"/>); con el ajuste del jugador apagado sí, porque desde el
    /// panel se vuelve a encender. Cada armado o desarmado le pasa los buses del ámbito vivo y cada escena cargada le
    /// avisa que el mundo cambió (pone el botón en la pausa).</item>
    /// </list>
    /// El prefab raíz se carga con la única llamada a <c>RecursosCache.Cargar</c> de la integración (I-13) y se recuerda
    /// también si falta (RecursosCache no guarda los fallos). Estado estático sólo acá, limpio en
    /// <c>SubsystemRegistration</c> (sin recarga de dominio).
    /// </summary>
    public static class SpBridgeBootstrap
    {
        /// <summary>Ruta del prefab raíz dentro de <c>Resources</c>.</summary>
        public const string RootResourcePath = "VFXFinal/SpRoot";

        private static readonly List<IPortSource> s_portSources = new List<IPortSource>();
        private static SpBridgeHost s_host;
        private static SpEffectsPanelHost s_panel;
        private static GameObject s_rootPrefab;
        private static bool s_prefabLoaded;
        private static bool s_listening;

        /// <summary>El puente armado ahora (null si no hay). Lo leen los checks.</summary>
        public static SpBridgeHost Host => s_host;

        /// <summary>El panel "EFECTOS VFX" de WP-26 (null con la integración apagada como <c>-vfxoff</c>). Lo leen los checks.</summary>
        public static SpEffectsPanelHost Panel => s_panel;

        public static bool IsRunning => s_host != null && s_host.IsRunning;

        /// <summary>true si escucha escenas (no corre con <c>-vfxoff</c>).</summary>
        public static bool IsListening => s_listening;

        /// <summary>Para checks: un proveedor de puertos más (se registra en el próximo armado).</summary>
        public static void AddPortSource(IPortSource source)
        {
            if (source != null && !s_portSources.Contains(source))
            {
                s_portSources.Add(source);
            }
        }

        public static void RemovePortSource(IPortSource source)
        {
            s_portSources.Remove(source);
        }

        /// <summary>Arma o desarma según el interruptor y la escena activa.</summary>
        public static void Evaluate()
        {
            Scene active = SceneManager.GetActiveScene();
            bool wanted = SpSceneTable.IsMain(active.name) && SpIntegrationSwitch.IsOn;
            if (s_host != null && (!wanted || s_host.SceneName != active.name))
            {
                SpBridgeHost host = s_host;
                s_host = null;
                host.Shutdown();
            }

            if (wanted && s_host == null)
            {
                s_host = SpRootFactory.Create(active, RootPrefab(), s_portSources);
            }

            BindPanel();
        }

        /// <summary>Lo llama el anfitrión al destruirse (escena descargada o integración apagada).</summary>
        internal static void OnHostGone(SpBridgeHost host)
        {
            if (ReferenceEquals(s_host, host))
            {
                s_host = null;
                BindPanel();
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (SpIntegrationSwitch.OffByCommandLine)
            {
                return;
            }

            Listen();
            Evaluate();
            InstallPanel();
        }

        /// <summary>
        /// WP-26 (pedido 1 de W26): una sola vez, con el servicio de ajustes. Con la integración apagada por un check de
        /// WP-18 ("como -vfxoff", <c>Bug850b</c> pide cero objetos y componentes nuestros) no se instala.
        /// </summary>
        private static void InstallPanel()
        {
            if (s_panel != null || SpIntegrationSwitch.HardOff)
            {
                return;
            }

            s_panel = SpEffectsPanelHost.Install(SpSettingsHub.Service, null, null);
            BindPanel();
        }

        /// <summary>"Probar" del panel publica en los buses del ámbito vivo; sin puente, en ninguno (G3-01).</summary>
        private static void BindPanel()
        {
            if (s_panel == null)
            {
                return;
            }

            Scope scope = s_host != null && s_host.Root != null ? s_host.Root.Scope : null;
            s_panel.Rebind(scope != null ? scope.Cues : null, scope != null ? scope.Domain : null);
        }

        /// <summary>WP-26 (pedido 2 de W26): escena o sector nuevo, volver a poner el botón en la pausa.</summary>
        private static void NotifyPanelWorldChanged()
        {
            if (s_panel != null)
            {
                s_panel.OnWorldChanged();
            }
        }

        private static void Listen()
        {
            if (s_listening)
            {
                return;
            }

            s_listening = true;
            SceneManager.sceneLoaded += OnSceneLoaded;
            SceneManager.sceneUnloaded += OnSceneUnloaded;
            SpIntegrationSwitch.Changed += OnSwitchChanged;
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (mode == LoadSceneMode.Additive && SpSceneTable.IsSector(scene.name))
            {
                if (s_host != null)
                {
                    s_host.OnSectorLoaded(scene);
                }

                NotifyPanelWorldChanged();
                return;
            }

            Evaluate();
            InstallPanel();   // por si el juego destruyó lo que no se descarga al volver al menú
            NotifyPanelWorldChanged();
        }

        private static void OnSceneUnloaded(Scene scene)
        {
            if (s_host != null && scene.name == s_host.SceneName)
            {
                OnHostGone(s_host);
            }
        }

        private static void OnSwitchChanged()
        {
            Evaluate();
        }

        private static GameObject RootPrefab()
        {
            if (!s_prefabLoaded)
            {
                s_prefabLoaded = true;
                s_rootPrefab = global::SP.Core.RecursosCache.Cargar<GameObject>(RootResourcePath);
            }

            return s_rootPrefab;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            global::DaVinci.VFXFinal.Cursada.CursadaRecursos.Fuera = global::SP.Core.PaquetesWeb.Buscar<Object>;
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneUnloaded -= OnSceneUnloaded;
            SpIntegrationSwitch.Changed -= OnSwitchChanged;
            s_portSources.Clear();
            s_host = null;
            s_panel = null;
            s_rootPrefab = null;
            s_prefabLoaded = false;
            s_listening = false;
        }
    }
}
