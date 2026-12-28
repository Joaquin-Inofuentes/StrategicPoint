using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using SP.Campana;
using SP.Core;

namespace SP.Horda
{
    // La supervivencia elegida en el menu: los mapas de la campana arrancan como olas en vez de como partida o mision.
    public static class HordaActiva
    {
        public const string Argumento = "-horda";
        public static readonly string[] Mapas = { "SC_Bandera_Cantera", "SC_Dominio", "SC_Bandera_Rio", "SC_DominioBruma" };
        public static readonly string[] Titulos = { "LA CANTERA", "EL CRUCE", "EL RÍO", "EL VALLE" };

        public static string Mapa { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar()
        {
            Mapa = null;
            var args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, Argumento);
            if (i >= 0 && i + 1 < args.Length && Array.IndexOf(Mapas, args[i + 1]) >= 0) Mapa = args[i + 1];
            SceneManager.sceneLoaded -= AlCargar;
            SceneManager.sceneLoaded += AlCargar;
        }

        public static void Elegir(string mapa) { Mapa = mapa; if (mapa != null) MisionActiva.Soltar(); }
        public static void Jugar(string mapa) { Elegir(mapa); SceneLoader.Cargar(mapa); }

        static void AlCargar(Scene escena, LoadSceneMode modo)
        {
            if (modo != LoadSceneMode.Single || Mapa == null) return;
            if (escena.name == "SC_MainMenu") { Mapa = null; return; }
            if (escena.name == Mapa && MisionActiva.Actual == null) Montar(escena, Environment.TickCount & 0x7fffffff);
        }

        public static HordaDirector Montar(Scene escena, int semilla)
        {
            var viejo = MisionActiva.ApagarPartida(escena, out var lugares);
            if (viejo == null) return null;
            var go = new GameObject("HordaDirector");
            SceneManager.MoveGameObjectToScene(go, escena);
            go.SetActive(false);
            var d = go.AddComponent<HordaDirector>();
            d.Configurar(viejo, lugares, semilla);
            go.AddComponent<AmbienteDeMision>().Configurar(Paisaje.Valle, ClimaDeMision.Noche);
            go.SetActive(true);
            GameLog.Line($"[Horda] en {escena.name}, semilla {semilla}");
            return d;
        }
    }
}
