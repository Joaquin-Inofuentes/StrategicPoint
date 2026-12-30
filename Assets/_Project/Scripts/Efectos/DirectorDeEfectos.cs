using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SP.Efectos
{
    // Uno por escena de juego (ni menu, ni carga, ni con -vfxoff). Se arma solo al cargar la escena; los pedidos de otros
    // sistemas (CB22_HumoTactico.Lanzar, CB34_Bandera.Crear...) llegan desde Start en adelante, no desde Awake.
    public sealed class DirectorDeEfectos : MonoBehaviour
    {
        const float IntervaloDeConteo = 0.25f;

        readonly List<EfectoDeCampo> efectos = new List<EfectoDeCampo>(36);
        readonly Dictionary<Type, EfectoDeCampo> porTipo = new Dictionary<Type, EfectoDeCampo>(36);
        readonly System.Diagnostics.Stopwatch reloj = new System.Diagnostics.Stopwatch();
        int versionVista;
        float hastaContar;

        public static DirectorDeEfectos Actual { get; private set; }

        public ContextoDeNivel Contexto { get; private set; }
        public Transform Raiz => transform;
        public IReadOnlyList<EfectoDeCampo> Efectos => efectos;

        // El efecto pedido, solo si esta encendido (null si no hay director o esta apagado).
        public static T Efecto<T>() where T : EfectoDeCampo =>
            Actual != null && Actual.porTipo.TryGetValue(typeof(T), out var e) && e.Activo ? (T)e : null;

        public static bool DebeExistir(string escena, string[] args) =>
            !string.IsNullOrEmpty(escena)
            && escena.StartsWith("SC_", StringComparison.Ordinal)
            && escena != "SC_MainMenu" && escena != "SC_Loading"
            && !SP.Moba.JuegoMoba.EsEscena(escena)
            && !SP.Zombis.ModoZombi.EsEscena(escena)   // fase zombis: cada capitulo trae su clima (si no, el bioma por defecto hacia llover)
            && escena != SP.Galerias.VisorDeGaleria.Escena   // [sub22] sin lluvia en las galerias (A11-11)
            && !AjustesDeCampo.TieneVfxOff(args);

        // Crea y arma el director de la escena (lo usa el arranque automatico y las comprobaciones sin modo Play).
        public static DirectorDeEfectos Crear(string escena)
        {
            var director = new GameObject("SP_DirectorDeEfectos").AddComponent<DirectorDeEfectos>();
            director.Armar(escena);
            return director;
        }

        void Armar(string escena)
        {
            Actual = this;
            Contexto = new ContextoDeNivel(escena);
            InfluenciaDeCampo.Limpiar();
            Contexto.Vestido.RegistrarInfluencias();
            var raices = UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects();
            for (int i = 0; i < raices.Length; i++) InfluenciaDeCampo.RegistrarVegetacionYCrateres(raices[i].GetComponentsInChildren<Transform>(false));
            foreach (var ficha in CatalogoDeCampo.Todas)
            {
                var efecto = ficha.Crear();
                efectos.Add(efecto);
                porTipo[efecto.GetType()] = efecto;
            }
            Sincronizar();
        }

        void Sincronizar()
        {
            versionVista = AjustesDeCampo.Version;
            foreach (var efecto in efectos)
            {
                bool quiere = AjustesDeCampo.Encendido(efecto.Codigo);
                if (quiere == efecto.Activo) continue;
                try
                {
                    if (quiere) efecto.Iniciar(this);
                    else efecto.Apagar();
                }
                catch (Exception e) { Fallo(efecto, e); }
            }
        }

        public void Tick(float dt)
        {
            if (versionVista != AjustesDeCampo.Version) Sincronizar();
            if (dt <= 0f) return;
            reloj.Restart();
            hastaContar -= dt;
            if (hastaContar <= 0f)
            {
                hastaContar = IntervaloDeConteo;
                PresupuestoDeEfectos.Contar();
            }
            InfluenciaDeCampo.Tick(dt);
            for (int i = 0; i < efectos.Count; i++)
            {
                UnityEngine.Profiling.Profiler.BeginSample(efectos[i].Codigo);   // costo por efecto en el profiler
                try { efectos[i].Tick(dt); }
                catch (Exception e) { Fallo(efectos[i], e); }
                UnityEngine.Profiling.Profiler.EndSample();
            }
            PresupuestoDeEfectos.MsDelUltimoCuadro = (float)reloj.Elapsed.TotalMilliseconds;
        }

        // Un efecto roto se apaga y se informa una vez; los demas siguen.
        static void Fallo(EfectoDeCampo efecto, Exception error)
        {
            Debug.LogError($"[SP.Efectos] {efecto.Codigo} fallo y queda apagado.\n{error}");
            try { efecto.Apagar(); }
            catch (Exception otro) { Debug.LogException(otro); }
            AjustesDeCampo.Fijar(efecto.Codigo, false);
        }

        public void Desarmar()
        {
            foreach (var efecto in efectos)
            {
                try { efecto.Apagar(); }
                catch (Exception e) { Debug.LogException(e); }
            }
            efectos.Clear();
            porTipo.Clear();
            if (Actual == this)
            {
                Actual = null;
                InfluenciaDeCampo.Limpiar();
            }
        }

        void Update() => Tick(Time.deltaTime);

        void OnDestroy() => Desarmar();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => Actual = null;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Arrancar()
        {
            SceneManager.sceneLoaded -= AlCargarEscena;
            SceneManager.sceneLoaded += AlCargarEscena;
            Asegurar(SceneManager.GetActiveScene());
        }

        // Los sectores aditivos no rearman nada: el director es de la escena principal.
        static void AlCargarEscena(Scene escena, LoadSceneMode modo)
        {
            if (modo == LoadSceneMode.Single) Asegurar(escena);
        }

        static void Asegurar(Scene escena)
        {
            if (Actual != null || !DebeExistir(escena.name, Environment.GetCommandLineArgs())) return;
            Crear(escena.name);
        }
    }
}
