using SP.Mensajeria;
using System.Collections.Generic;
using UnityEngine;
using SP.Presentation;

namespace SP.UI.Lobby
{
    // Sonidos del lobby con nombre propio. Para reemplazar uno alcanza con dejar Resources/Audio/Online/<nombre> (ogg o wav): si no esta,
    // suena uno de los que el juego ya tiene.
    public static class SonidosDeLobby
    {
        public const string Carpeta = "Audio/Online/", Invitacion = "invitacion", Entra = "entra", Sale = "sale", Rechazo = "rechazo", Empieza = "empieza";
        static readonly Dictionary<string, SfxKind> deRespaldo = new Dictionary<string, SfxKind>
        {
            { Invitacion, SfxKind.Logro }, { Entra, SfxKind.RadialConfirm }, { Sale, SfxKind.RadialCancel }, { Rechazo, SfxKind.CompraRechazada }, { Empieza, SfxKind.ObjetivoCumplido },
        };
        static AudioSource fuente;
        public static string Ultimo { get; private set; } = "";

        public static bool TieneRespaldo(string nombre) => deRespaldo.ContainsKey(nombre);

        public static void Tocar(string nombre)
        {
            Ultimo = nombre;
            if (!Application.isPlaying || Application.isBatchMode) return;
            var clip = SP.Core.RecursosCache.Cargar<AudioClip>(Carpeta + nombre);
            if (clip == null && nombre == Invitacion) clip = SP.Core.RecursosCache.Cargar<AudioClip>("Audio/UI/invitacion");   // el que dejo el area de audio
            if (clip == null) { Suena.Ui(deRespaldo[nombre], 0.7f); return; }
            if (fuente == null)
            {
                var go = new GameObject("SonidosDeLobby") { hideFlags = HideFlags.HideAndDontSave };
                Object.DontDestroyOnLoad(go);
                fuente = go.AddComponent<AudioSource>();
                fuente.playOnAwake = false; fuente.spatialBlend = 0f; fuente.ignoreListenerPause = true;
            }
            Suena.UnaVez(fuente, clip, Transiciones.VolumenDeInterfaz);
        }
    }
}
