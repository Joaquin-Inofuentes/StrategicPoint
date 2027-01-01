using System;
using UnityEngine;
using SP.Mensajeria;
using SP.Core;
using SP.Efectos;
using SP.Presentation;
using SP.UI.Lobby;

namespace SP.Sonido
{
    // El unico que escucha el canal de audio: traduce cada evento a la llamada de siempre, sin cambiar nada de lo que suena.
    public static class SuscriptorDeAudio
    {
        static readonly IDisposable[] bajas = new IDisposable[11];

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
#if UNITY_EDITOR
        [UnityEditor.InitializeOnLoadMethod]
#endif
        static void Iniciar()
        {
            Suena.Conectar = Conectar;
            Conectar();
        }

        // Idempotente: primero suelta lo suyo, asi nunca queda enganchado dos veces (cada sonido sonaria doble).
        static void Conectar()
        {
            for (int i = 0; i < bajas.Length; i++) bajas[i]?.Dispose();
            var bus = EventBus.Instance;
            bajas[0] = bus.Subscribe<SonidoEnPunto>(EnPunto);
            bajas[1] = bus.Subscribe<ClipEnPunto>(Clip);
            bajas[2] = bus.Subscribe<SonidoPlano>(Plano);
            bajas[3] = bus.Subscribe<TonoSuelto>(Tono);
            bajas[4] = bus.Subscribe<SonidoDelRepertorio>(Repertorio);
            bajas[5] = bus.Subscribe<GolpeDeCampo>(Campo);
            bajas[6] = bus.Subscribe<GolpeEnFuente>(EnFuente);
            bajas[7] = bus.Subscribe<ArranqueDeFuente>(Arranque);
            bajas[8] = bus.Subscribe<ClipDelMotor>(DelMotor);
            bajas[9] = bus.Subscribe<AvisoSonoroDeModo>(Modo);
            bajas[10] = bus.Subscribe<SucesoDeMoba>(Moba);
        }

        static void EnPunto(SonidoEnPunto e)
        {
            Suena.Atendido();
            Suena.Resultado(e.ConPerfil ? AudioDirector.PlayAt(e.Kind, e.Posicion, e.Volumen, e.Prioridad, e.Perfil, e.Tono)
                                        : AudioDirector.PlayAt(e.Kind, e.Posicion, e.Volumen, e.Prioridad));
        }

        static void Clip(ClipEnPunto e)
        {
            Suena.Atendido();
            Suena.Resultado(e.ConPerfil ? AudioDirector.PlayClipAt(e.Clip, e.Posicion, e.Volumen, e.Prioridad, e.Perfil, e.Tono)
                                        : AudioDirector.PlayClipAt(e.Clip, e.Posicion, e.Volumen, e.Prioridad));
        }

        static void Plano(SonidoPlano e)
        {
            Suena.Atendido();
            Suena.Resultado(e.DeVoz ? AudioDirector.PlayVoice2D(e.Kind, e.Volumen, e.Prioridad) : AudioDirector.PlayUi2D(e.Kind, e.Volumen, e.Prioridad));
        }

        static void Tono(TonoSuelto e)
        {
            Suena.Atendido();
            var clip = e.PorTipo ? GenericSfx.Get(e.Kind) : e.Clip;
            GenericSfx.PlayOneShot2D(clip, e.ConMezcla ? e.Volumen * AudioDirector.GainFor(SfxChannel.Sfx) : e.Volumen, e.Tono, e.Nombre);
        }

        static void Repertorio(SonidoDelRepertorio e)
        {
            Suena.Atendido();
            if (e.ConPosicion) AudioTotal.TocarEn(e.Sonido, e.Donde, e.Volumen, e.Alcance);
            else AudioTotal.Tocar(e.Sonido, e.Volumen);
        }

        static void Campo(GolpeDeCampo e) { Suena.Atendido(); Suena.Resultado(SonidoDeCampo.Golpe(e.Kind, e.Punto, e.Volumen)); }
        static void EnFuente(GolpeEnFuente e) { Suena.Atendido(); e.Fuente.PlayOneShot(e.Clip, e.Volumen); }
        static void Arranque(ArranqueDeFuente e) { Suena.Atendido(); e.Fuente.Play(); }
        static void DelMotor(ClipDelMotor e) { Suena.Atendido(); AudioSource.PlayClipAtPoint(e.Clip, e.Posicion, e.Volumen); }
        static void Moba(SucesoDeMoba e) { Suena.Atendido(); SonidosDeMoba.Evento(e.Suceso, e.Yo, e.Cerca); }

        static void Modo(AvisoSonoroDeModo e)
        {
            Suena.Atendido();
            switch (e.Aviso)
            {
                case AvisoDeModo.SecuenciaCine: SonidosDeSecuencia.Cine(e.Si); break;
                case AvisoDeModo.SecuenciaAvisoEnemigo: SonidosDeSecuencia.AvisoEnemigo(e.Si, e.Donde); break;
                case AvisoDeModo.SecuenciaPuntoDeControl: SonidosDeSecuencia.PuntoDeControl(); break;
                case AvisoDeModo.SecuenciaRecalentado: SonidosDeSecuencia.Recalentado(); break;
                case AvisoDeModo.SecuenciaCaida: SonidosDeSecuencia.Caida(); break;
                case AvisoDeModo.SecuenciaGanada: SonidosDeSecuencia.Ganada(); break;
                case AvisoDeModo.AmbienteHuracan: SonidosDeAmbiente.Huracan(); break;
                case AvisoDeModo.AmbienteHelicoptero: SonidosDeAmbiente.Helicoptero(e.Donde); break;
                case AvisoDeModo.AmbienteInteraccion: SonidosDeAmbiente.Interaccion(e.Donde); break;
                case AvisoDeModo.AmbienteFin: SonidosDeAmbiente.Fin(e.Si); break;
                case AvisoDeModo.AmbienteTornado: SonidosDeAmbiente.Tornado(e.Donde, e.Radio); break;
                case AvisoDeModo.BanderaTomada: SonidosDeBandera.Tomada(e.Si); break;
                case AvisoDeModo.BanderaCaida: SonidosDeBandera.Caida(); break;
                case AvisoDeModo.BanderaRonda: SonidosDeBandera.Ronda(); break;
                case AvisoDeModo.BanderaRondaGanada: SonidosDeBandera.RondaGanada(e.Si); break;
                case AvisoDeModo.BanderaDevuelta: SonidosDeBandera.Devuelta(); break;
                case AvisoDeModo.BanderaCapturada: SonidosDeBandera.Capturada(e.Si); break;
                case AvisoDeModo.RtsFin: SonidosDeRts.Fin(e.Si); break;
                case AvisoDeModo.RtsUnidadLista: SonidosDeRts.UnidadLista(); break;
                case AvisoDeModo.RtsTorreta: SonidosDeRts.Torreta(e.Donde); break;
                case AvisoDeModo.HistoriaEmpezar: SonidosDeHistoria.Empezar(); break;
                case AvisoDeModo.LobbyTocar: SonidosDeLobby.Tocar(e.Nombre); break;
                case AvisoDeModo.OperacionDetenerAmbiente: SonidosDeOperacion.DetenerAmbiente(); break;
            }
        }
    }
}
