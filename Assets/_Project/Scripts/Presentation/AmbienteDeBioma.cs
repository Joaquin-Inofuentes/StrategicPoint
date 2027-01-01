using SP.Mensajeria;
using System;
using SP.Core;
using SP.Efectos;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SP.Presentation
{
    // P4.11 (7.I): cama de ambiente segun el bioma, en 2D y por el canal Ambiente. Dos voces propias para fundir al cambiar
    // de tramo (SC_Operacion); baja un momento con las explosiones y durante la musica de victoria.
    public sealed class AmbienteDeBioma : MonoBehaviour
    {
        public const float Volumen = 0.3f, SegundosDeFundido = 2.5f;
        const float Atenuado = 0.4f, SegundosDeRecuperacion = 1.5f;

        readonly AudioSource[] voces = new AudioSource[2];
        readonly float[] peso = new float[2];
        // A4: sucesos sueltos sobre la cama, cada 8 a 25 s: asi no se repiten a compas.
        public const float EntreSucesosMin = 8f, EntreSucesosMax = 25f;
        AudioSource sucesos;
        float proximoSuceso = EntreSucesosMin;
        string escena;
        ContextoDeNivel contexto;
        SfxKind? actual;
        int activa;
        float hastaMirar, atenuacion = 1f;
        IDisposable granadas, vehiculos;

        // La cama de cada lugar, o null (menu, carga, tutorial con sus voces).
        public static SfxKind? CamaDe(string escena, BiomaDeCampo bioma)
        {
            if (string.IsNullOrEmpty(escena) || !escena.StartsWith("SC_", StringComparison.Ordinal)) return null;
            if (escena == "SC_MainMenu" || escena == "SC_Loading" || escena == "SC_Tutorial" || escena == "SC_TestLevel") return null;
            if (SP.Moba.JuegoMoba.EsEscena(escena)) return null;
            if (escena == SP.Galerias.VisorDeGaleria.Escena) return null;   // [sub22]
            if (SP.Zombis.ModoZombi.EsEscena(escena)) return null;   // el modo zombi pone su propio viento
            if (escena == "SC_Nivel5") return SfxKind.AmbienteValleViento;   // valle abierto con tormenta (la lluvia la pone CB-30)
            switch (bioma)
            {
                case BiomaDeCampo.Bosque: return SfxKind.AmbienteBosqueLluvia;
                case BiomaDeCampo.Industrial: return SfxKind.AmbienteIndustria;
                default: return SfxKind.AmbienteValleViento;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Arrancar()
        {
            var go = new GameObject("AmbienteDeBioma") { hideFlags = HideFlags.HideInHierarchy };
            DontDestroyOnLoad(go);
            go.AddComponent<AmbienteDeBioma>();
        }

        void Awake()
        {
            for (int i = 0; i < voces.Length; i++)
            {
                voces[i] = gameObject.AddComponent<AudioSource>();
                voces[i].loop = true;
                voces[i].playOnAwake = false;
                voces[i].spatialBlend = 0f;
                voces[i].priority = 200;   // nunca le gana la voz al combate
            }
            sucesos = gameObject.AddComponent<AudioSource>();
            sucesos.playOnAwake = false;
            sucesos.spatialBlend = 0f;
            sucesos.priority = 210;
        }

        // N5 y Dominio ya tienen truenos propios (CB-29 y CB-30): ahi solo artilleria lejana.
        static float Entre(float a, float b) => Mathf.Lerp(a, b, (float)AudioDirector.AzarDeSonido.NextDouble());

        static SfxKind SucesoDe(SfxKind cama, string escena)
        {
            if (cama == SfxKind.AmbienteIndustria) return (float)AudioDirector.AzarDeSonido.NextDouble() < 0.6f ? SfxKind.VaporFuga : SfxKind.ImpactMetal;
            bool conTruenos = escena == "SC_Nivel5" || escena.StartsWith("SC_Dominio", StringComparison.Ordinal);
            return !conTruenos && (float)AudioDirector.AzarDeSonido.NextDouble() < 0.5f ? SfxKind.Trueno : SfxKind.MorteroSalida;
        }

        void OnEnable()
        {
            granadas = EventBus.Instance.Subscribe<GrenadeExplodedEvent>(_ => atenuacion = Atenuado);
            vehiculos = EventBus.Instance.Subscribe<VehicleDestroyedEvent>(_ => atenuacion = Atenuado);
        }

        void OnDisable()
        {
            granadas?.Dispose();
            vehiculos?.Dispose();
        }

        void Update()
        {
            float dt = Time.unscaledDeltaTime;   // el audio no sigue a timeScale
            hastaMirar -= dt;
            if (hastaMirar <= 0f)
            {
                hastaMirar = 1f;
                Mirar();
            }
            atenuacion = Mathf.MoveTowards(atenuacion, 1f, dt * (1f - Atenuado) / SegundosDeRecuperacion);
            float ganancia = Volumen * atenuacion * AudioDirector.GainFor(SfxChannel.Ambient) * Mathf.Lerp(0.25f, 1f, MusicDirector.FactorOtros);
            proximoSuceso -= Time.deltaTime;   // en pausa no corre
            if (proximoSuceso <= 0f)
            {
                proximoSuceso = Entre(EntreSucesosMin, EntreSucesosMax);
                if (actual != null)
                {
                    sucesos.pitch = Entre(0.75f, 1f);
                    sucesos.panStereo = Entre(-0.6f, 0.6f);
                    Suena.UnaVez(sucesos, GenericSfx.Get(SucesoDe(actual.Value, escena)), Mathf.Clamp01(ganancia * Entre(0.5f, 0.9f)));
                }
            }
            for (int i = 0; i < voces.Length; i++)
            {
                bool suena = i == activa && actual != null;
                peso[i] = Mathf.MoveTowards(peso[i], suena ? 1f : 0f, dt / SegundosDeFundido);
                voces[i].volume = peso[i] * ganancia;
                if (!suena && peso[i] <= 0f && voces[i].isPlaying) voces[i].Stop();
            }
        }

        void Mirar()
        {
            string nombre = SceneManager.GetActiveScene().name;
            if (nombre != escena)
            {
                escena = nombre;
                contexto = new ContextoDeNivel(nombre);
            }
            var camara = CamaraPrincipal.Actual;
            var punto = camara != null ? camara.transform.position : Vector3.zero;
            var bioma = ContextoDeNivel.BiomaPorCoordenada(nombre, punto, out var b) ? b : contexto.BiomaBase;
            var cama = CamaDe(nombre, bioma);
            if (cama == actual) return;
            actual = cama;
            if (cama == null) return;
            activa = 1 - activa;
            voces[activa].clip = GenericSfx.Get(cama.Value);
            voces[activa].Play();
        }
    }
}
