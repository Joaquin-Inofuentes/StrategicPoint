using System;
using UnityEngine;
using SP.Combat;
using SP.Core;
using SP.Presentation;
using SP.Sonido;

// Catalogo del canal de AUDIO: los unicos eventos con los que el juego pide un sonido, y la fachada que los publica.
// Lo escucha un solo suscriptor (SP.Sonido.SuscriptorDeAudio). Todo son structs: publicar no pide memoria.
namespace SP.Mensajeria
{
    public readonly struct SonidoEnPunto
    {
        public readonly SfxKind Kind; public readonly Vector3 Posicion; public readonly float Volumen, Prioridad, Tono;
        public readonly PerfilEspacial Perfil; public readonly bool ConPerfil;   // sin perfil, cada SfxKind hereda el suyo
        public SonidoEnPunto(SfxKind kind, Vector3 posicion, float volumen, float prioridad, PerfilEspacial perfil, float tono, bool conPerfil)
        { Kind = kind; Posicion = posicion; Volumen = volumen; Prioridad = prioridad; Perfil = perfil; Tono = tono; ConPerfil = conPerfil; }
    }

    public readonly struct ClipEnPunto
    {
        public readonly AudioClip Clip; public readonly Vector3 Posicion; public readonly float Volumen, Prioridad, Tono;
        public readonly PerfilEspacial Perfil; public readonly bool ConPerfil;
        public ClipEnPunto(AudioClip clip, Vector3 posicion, float volumen, float prioridad, PerfilEspacial perfil, float tono, bool conPerfil)
        { Clip = clip; Posicion = posicion; Volumen = volumen; Prioridad = prioridad; Perfil = perfil; Tono = tono; ConPerfil = conPerfil; }
    }

    // Sin posicion: interfaz, o voz de orden (canal propio del slider Voces).
    public readonly struct SonidoPlano
    {
        public readonly SfxKind Kind; public readonly float Volumen, Prioridad; public readonly bool DeVoz;
        public SonidoPlano(SfxKind kind, float volumen, float prioridad, bool deVoz)
        { Kind = kind; Volumen = volumen; Prioridad = prioridad; DeVoz = deVoz; }
    }

    // Un 2D con tono propio, en un AudioSource temporal. O trae el clip, o trae el SfxKind y el canal arma el clip
    // (ConMezcla: ademas multiplica el volumen por el del canal de efectos).
    public readonly struct TonoSuelto
    {
        public readonly AudioClip Clip; public readonly float Volumen, Tono; public readonly string Nombre;
        public readonly SfxKind Kind; public readonly bool PorTipo, ConMezcla;
        public TonoSuelto(AudioClip clip, float volumen, float tono, string nombre)
        { Clip = clip; Volumen = volumen; Tono = tono; Nombre = nombre; Kind = default; PorTipo = false; ConMezcla = false; }
        public TonoSuelto(SfxKind kind, float volumen, float tono, string nombre, bool conMezcla)
        { Clip = null; Volumen = volumen; Tono = tono; Nombre = nombre; Kind = kind; PorTipo = true; ConMezcla = conMezcla; }
    }

    public readonly struct SonidoDelRepertorio
    {
        public readonly SonidoTotal Sonido; public readonly Vector3 Donde; public readonly float Volumen, Alcance; public readonly bool ConPosicion;
        public SonidoDelRepertorio(SonidoTotal sonido, Vector3 donde, float volumen, float alcance, bool conPosicion)
        { Sonido = sonido; Donde = donde; Volumen = volumen; Alcance = alcance; ConPosicion = conPosicion; }
    }

    public readonly struct GolpeDeCampo
    {
        public readonly SfxKind Kind; public readonly Vector3 Punto; public readonly float Volumen;
        public GolpeDeCampo(SfxKind kind, Vector3 punto, float volumen) { Kind = kind; Punto = punto; Volumen = volumen; }
    }

    // Fuentes propias de una entidad (motor, viento, radio, efectos del modo).
    public readonly struct GolpeEnFuente
    {
        public readonly AudioSource Fuente; public readonly AudioClip Clip; public readonly float Volumen;
        public GolpeEnFuente(AudioSource fuente, AudioClip clip, float volumen) { Fuente = fuente; Clip = clip; Volumen = volumen; }
    }

    public readonly struct ArranqueDeFuente
    {
        public readonly AudioSource Fuente;
        public ArranqueDeFuente(AudioSource fuente) { Fuente = fuente; }
    }

    // AudioSource.PlayClipAtPoint: objeto temporal del motor, fuera del director.
    public readonly struct ClipDelMotor
    {
        public readonly AudioClip Clip; public readonly Vector3 Posicion; public readonly float Volumen;
        public ClipDelMotor(AudioClip clip, Vector3 posicion, float volumen) { Clip = clip; Posicion = posicion; Volumen = volumen; }
    }

    // Avisos con nombre de cada modo (la traduccion a sonidos vive en el canal).
    public enum AvisoDeModo
    {
        SecuenciaCine, SecuenciaAvisoEnemigo, SecuenciaPuntoDeControl, SecuenciaRecalentado, SecuenciaCaida, SecuenciaGanada,
        AmbienteHuracan, AmbienteHelicoptero, AmbienteInteraccion, AmbienteFin, AmbienteTornado,
        BanderaTomada, BanderaCaida, BanderaRonda, BanderaRondaGanada, BanderaDevuelta, BanderaCapturada,
        RtsFin, RtsUnidadLista, RtsTorreta, HistoriaEmpezar, LobbyTocar, OperacionDetenerAmbiente,
    }

    public readonly struct AvisoSonoroDeModo
    {
        public readonly AvisoDeModo Aviso; public readonly bool Si; public readonly Vector3 Donde; public readonly float Radio; public readonly string Nombre;
        public AvisoSonoroDeModo(AvisoDeModo aviso, bool si, Vector3 donde, float radio, string nombre)
        { Aviso = aviso; Si = si; Donde = donde; Radio = radio; Nombre = nombre; }
    }

    public readonly struct SucesoDeMoba
    {
        public readonly Moba.Evento Suceso; public readonly Moba.Unidad Yo; public readonly float Cerca;
        public SucesoDeMoba(in Moba.Evento suceso, Moba.Unidad yo, float cerca) { Suceso = suceso; Yo = yo; Cerca = cerca; }
    }

    // Fachada: mismas firmas que las llamadas de antes, para que quien pide un sonido no arme el struct a mano.
    public static class Suena
    {
        // Los pone el suscriptor. Conectar se usa solo si el bus se vacio (ClearAll): se vuelve a enganchar y se reintenta.
        public static Action Conectar;
        static bool atendido, sono;
        public static void Atendido() => atendido = true;
        public static void Resultado(bool ok) => sono = ok;

        static bool Pedir<T>(in T pedido) where T : struct
        {
            atendido = false; sono = false;
            EventBus.Instance.Publish(pedido);
            if (!atendido && Conectar != null) { Conectar(); EventBus.Instance.Publish(pedido); }
            return sono;
        }

        public static bool En(SfxKind kind, Vector3 position, float volume, float priority = 1f)
            => Pedir(new SonidoEnPunto(kind, position, volume, priority, default, 0f, false));
        public static bool En(SfxKind kind, Vector3 position, float volume, float priority, PerfilEspacial perfil, float pitch = 0f)
            => Pedir(new SonidoEnPunto(kind, position, volume, priority, perfil, pitch, true));
        public static bool ClipEn(AudioClip clip, Vector3 position, float volume, float priority = 1f)
            => Pedir(new ClipEnPunto(clip, position, volume, priority, default, 0f, false));
        public static bool ClipEn(AudioClip clip, Vector3 position, float volume, float priority, PerfilEspacial perfil, float pitch = 0f)
            => Pedir(new ClipEnPunto(clip, position, volume, priority, perfil, pitch, true));
        public static bool Ui(SfxKind kind, float volume, float priority = 1f) => Pedir(new SonidoPlano(kind, volume, priority, false));
        public static bool Voz(SfxKind kind, float volume, float priority = 1f) => Pedir(new SonidoPlano(kind, volume, priority, true));
        public static void Tono2D(AudioClip clip, float volume, float pitch, string name = "OneShotTone") => Pedir(new TonoSuelto(clip, volume, pitch, name));
        public static void Tono2D(SfxKind kind, float volume, float pitch, string name) => Pedir(new TonoSuelto(kind, volume, pitch, name, false));
        public static void Aviso2D(SfxKind kind, float volume, float pitch, string name) => Pedir(new TonoSuelto(kind, volume, pitch, name, true));
        public static void Total(SonidoTotal s, float volumen = 0.8f) => Pedir(new SonidoDelRepertorio(s, default, volumen, 0f, false));
        public static void TotalEn(SonidoTotal s, Vector3 donde, float volumen = 0.8f, float alcance = 120f)
            => Pedir(new SonidoDelRepertorio(s, donde, volumen, alcance, true));
        public static bool Golpe(SfxKind kind, Vector3 punto, float volumen) => Pedir(new GolpeDeCampo(kind, punto, volumen));
        public static void UnaVez(AudioSource fuente, AudioClip clip, float volumen = 1f) => Pedir(new GolpeEnFuente(fuente, clip, volumen));
        public static void Arrancar(AudioSource fuente) => Pedir(new ArranqueDeFuente(fuente));
        public static void DelMotor(AudioClip clip, Vector3 posicion, float volumen = 1f) => Pedir(new ClipDelMotor(clip, posicion, volumen));

        static void Modo(AvisoDeModo aviso, bool si = false, Vector3 donde = default, float radio = 0f, string nombre = null)
            => Pedir(new AvisoSonoroDeModo(aviso, si, donde, radio, nombre));

        public static class Secuencia
        {
            public static void Cine(bool si) => Modo(AvisoDeModo.SecuenciaCine, si);
            public static void AvisoEnemigo(bool cohete, Vector3 donde) => Modo(AvisoDeModo.SecuenciaAvisoEnemigo, cohete, donde);
            public static void PuntoDeControl() => Modo(AvisoDeModo.SecuenciaPuntoDeControl);
            public static void Recalentado() => Modo(AvisoDeModo.SecuenciaRecalentado);
            public static void Caida() => Modo(AvisoDeModo.SecuenciaCaida);
            public static void Ganada() => Modo(AvisoDeModo.SecuenciaGanada);
        }

        public static class Ambiente
        {
            public static void Huracan() => Modo(AvisoDeModo.AmbienteHuracan);
            public static void Helicoptero(Vector3 marcado) => Modo(AvisoDeModo.AmbienteHelicoptero, donde: marcado);
            public static void Interaccion(Vector3 donde) => Modo(AvisoDeModo.AmbienteInteraccion, donde: donde);
            public static void Fin(bool gane) => Modo(AvisoDeModo.AmbienteFin, gane);
            public static void Tornado(Vector3 centro, float radio) => Modo(AvisoDeModo.AmbienteTornado, donde: centro, radio: radio);
        }

        public static class Bandera
        {
            public static void Tomada(bool robada) => Modo(AvisoDeModo.BanderaTomada, robada);
            public static void Caida() => Modo(AvisoDeModo.BanderaCaida);
            public static void Ronda() => Modo(AvisoDeModo.BanderaRonda);
            public static void RondaGanada(bool propia) => Modo(AvisoDeModo.BanderaRondaGanada, propia);
            public static void Devuelta() => Modo(AvisoDeModo.BanderaDevuelta);
            public static void Capturada(bool propia) => Modo(AvisoDeModo.BanderaCapturada, propia);
        }

        public static class Rts
        {
            public static void Fin(bool gane) => Modo(AvisoDeModo.RtsFin, gane);
            public static void UnidadLista() => Modo(AvisoDeModo.RtsUnidadLista);
            public static void Torreta(Vector3 boca) => Modo(AvisoDeModo.RtsTorreta, donde: boca);
        }

        public static class Historia { public static void Empezar() => Modo(AvisoDeModo.HistoriaEmpezar); }
        public static class Lobby { public static void Tocar(string nombre) => Modo(AvisoDeModo.LobbyTocar, nombre: nombre); }
        public static class Operacion { public static void DetenerAmbiente() => Modo(AvisoDeModo.OperacionDetenerAmbiente); }
        public static class Moba { public static void Evento(in SP.Moba.Evento e, SP.Moba.Unidad yo, float cerca) => Pedir(new SucesoDeMoba(e, yo, cerca)); }
    }
}
