using UnityEngine;
using SP.Combat;

namespace SP.Sonido
{
    // Un metodo por modulo: desde cada modo se llama una linea y la traduccion evento -> sonido queda aca.
    public static class SonidosDeMoba
    {
        public static void Empezar() { AudioTotal.Lecho(SonidoTotal.LechoCampo); AudioTotal.Musica(SonidoTotal.MusicaMoba); }

        public static SonidoTotal De(Moba.FormaDeHabilidad f)
        {
            switch (f)
            {
                case Moba.FormaDeHabilidad.Proyectil: return SonidoTotal.HabProyectil;
                case Moba.FormaDeHabilidad.ZonaEnPunto: return SonidoTotal.HabZona;
                case Moba.FormaDeHabilidad.Salto: return SonidoTotal.HabSalto;
                case Moba.FormaDeHabilidad.Mejora: return SonidoTotal.HabMejora;
                case Moba.FormaDeHabilidad.ZonaPropia: return SonidoTotal.HabZonaPropia;
                case Moba.FormaDeHabilidad.SobreEnemigo: return SonidoTotal.HabSobreEnemigo;
                case Moba.FormaDeHabilidad.CurarAliado: return SonidoTotal.HabCurar;
                case Moba.FormaDeHabilidad.Torreta: return SonidoTotal.HabTorreta;
                case Moba.FormaDeHabilidad.Canje: return SonidoTotal.HabCanje;
                case Moba.FormaDeHabilidad.Barrera: return SonidoTotal.HabBarrera;
                case Moba.FormaDeHabilidad.LlamarTren: return SonidoTotal.HabTren;
                case Moba.FormaDeHabilidad.Senuelo: return SonidoTotal.HabSenuelo;
                case Moba.FormaDeHabilidad.Revelar: return SonidoTotal.HabRevelar;
                default: return SonidoTotal.HabTrampa;
            }
        }

        // Habilidad del jugador (la cuarta es la definitiva).
        public static void Habilidad(Moba.Habilidad a, int casilla)
        {
            AudioTotal.Tocar(De(a.Forma), 0.7f);
            if (casilla == 3) AudioTotal.Tocar(SonidoTotal.HabDefinitiva, 0.8f);
        }

        public static void Compra() => AudioTotal.Tocar(SonidoTotal.MobaCompra, 0.7f);
        public static void Fin(bool gane) { AudioTotal.Musica(null); AudioTotal.Tocar(gane ? SonidoTotal.Victoria : SonidoTotal.Derrota); }

        // Eventos de la simulacion que no tenian sonido (o lo tenian generico). 'cerca' va de 0 a 1.
        public static void Evento(in Moba.Evento e, Moba.Unidad yo, float cerca)
        {
            switch (e.Tipo)
            {
                case Moba.TipoDeEvento.Rayo: if (cerca > 0f) AudioTotal.Tocar(SonidoTotal.MobaRayo, cerca * 0.5f); break;
                case Moba.TipoDeEvento.Salto: if (cerca > 0f) AudioTotal.Tocar(SonidoTotal.MobaSalto, cerca * 0.4f); break;
                case Moba.TipoDeEvento.Curacion: if (cerca > 0f) AudioTotal.Tocar(SonidoTotal.MobaCuracion, cerca * 0.4f); break;
                case Moba.TipoDeEvento.SubeNivel: if (e.Unidad == yo) AudioTotal.Tocar(SonidoTotal.MobaSubeNivel, 0.8f); break;
                case Moba.TipoDeEvento.Anuncio: AudioTotal.Tocar(SonidoTotal.MobaAnuncio, 0.6f); break;
                case Moba.TipoDeEvento.Aviso: if (cerca > 0f) AudioTotal.Tocar(SonidoTotal.AvisoEnemigo, 0.4f + 0.4f * cerca); break;
                case Moba.TipoDeEvento.Muerte: if (e.Unidad == yo) AudioTotal.Tocar(SonidoTotal.MobaCaida, 0.8f); break;
            }
        }
    }

    public static class SonidosDeRts
    {
        public static void Enganchar(Rts.RtsDirector director)
        {
            director.AvisoDeTexto += texto => { AudioTotal.Tocar(De(texto), De(texto) == SonidoTotal.RtsBaseAtacada ? 0.9f : 0.6f); VocesGrabadas.Decir(texto); };
        }

        // Los avisos del director llegan como texto.
        public static SonidoTotal De(string aviso)
        {
            if (aviso.StartsWith("Obra lista")) return SonidoTotal.RtsObraLista;
            if (aviso.StartsWith("Mejora lista")) return SonidoTotal.RtsMejoraLista;
            if (aviso.StartsWith("¡Atacan")) return SonidoTotal.RtsBaseAtacada;
            if (aviso.StartsWith("Perdido")) return SonidoTotal.RtsEdificioPerdido;
            if (aviso.StartsWith("Requiere") || aviso.StartsWith("No ") || aviso.StartsWith("Falta")) return SonidoTotal.RtsRechazo;
            return SonidoTotal.RtsAviso;
        }

        public static void Seleccion(int cuantos) { if (cuantos > 0) AudioTotal.Tocar(SonidoTotal.RtsSeleccion, 0.5f); }
        public static void Orden() => AudioTotal.Tocar(SonidoTotal.RtsOrden, 0.5f);
        public static void UnidadLista() => AudioTotal.Tocar(SonidoTotal.RtsUnidadLista, 0.6f);
        public static void Torreta(Vector3 boca) => AudioTotal.TocarEn(SonidoTotal.RtsTorreta, boca, 0.6f, 90f);
        public static void Fin(bool gane) => AudioTotal.Tocar(gane ? SonidoTotal.Victoria : SonidoTotal.Derrota);
    }

    public static class SonidosDeBandera
    {
        public static void Tomada(bool robada) => AudioTotal.Tocar(robada ? SonidoTotal.BanderaRobada : SonidoTotal.BanderaTomada);
        public static void Caida() => AudioTotal.Tocar(SonidoTotal.BanderaCaida);
        public static void Ronda() => AudioTotal.Tocar(SonidoTotal.PuntoDeControl);
        public static void RondaGanada(bool propia) => AudioTotal.Tocar(propia ? SonidoTotal.Victoria : SonidoTotal.Derrota);
        public static void Devuelta() => AudioTotal.Tocar(SonidoTotal.BanderaDevuelta);
        public static void Capturada(bool propia) => AudioTotal.Tocar(propia ? SonidoTotal.BanderaCapturada : SonidoTotal.BanderaCapturaEnemiga);
    }

    public static class SonidosDeSecuencia
    {
        public static void Cine(bool si)
        {
            MusicaDeUsuario.Cinematica(si);
            // Con introduccion.* del usuario, la musica de cine sintetizada le deja el lugar.
            AudioTotal.Musica(si && !MusicaDeUsuario.Hay(Pista.Introduccion) ? SonidoTotal.MusicaCine : (SonidoTotal?)null);
        }
        public static void AvisoEnemigo(bool cohete, Vector3 donde) => AudioTotal.TocarEn(cohete ? SonidoTotal.AvisoCohete : SonidoTotal.AvisoEnemigo, donde, 0.8f, 200f);
        public static void PuntoDeControl() => AudioTotal.Tocar(SonidoTotal.PuntoDeControl);
        public static void Recalentado() => AudioTotal.Tocar(SonidoTotal.Recalentado, 0.7f);
        public static void Caida() => AudioTotal.Tocar(SonidoTotal.Caida);
        public static void Ganada() => AudioTotal.Tocar(SonidoTotal.Victoria);
    }

    public static class SonidosDeAmbiente
    {
        // La primera vez que suena, cada sonido se sintetiza (decenas de KB): se hace al armar el nivel y no en plena partida.
        public static void Precalentar()
        {
            foreach (var s in new[] { SonidoTotal.AvisoHuracan, SonidoTotal.AvisoHelicoptero, SonidoTotal.AvisoTornado, SonidoTotal.Interaccion, SonidoTotal.Victoria, SonidoTotal.Derrota })
                SintesisTotal.Clip(s);
        }

        public static void Huracan() => AudioTotal.Tocar(SonidoTotal.AvisoHuracan, 0.9f);
        public static void Helicoptero(Vector3 marcado) => AudioTotal.TocarEn(SonidoTotal.AvisoHelicoptero, marcado, 0.8f, 110f);
        public static void Interaccion(Vector3 donde) => AudioTotal.TocarEn(SonidoTotal.Interaccion, donde, 0.7f, 40f);
        public static void Fin(bool gane) => AudioTotal.Tocar(gane ? SonidoTotal.Victoria : SonidoTotal.Derrota);

        // Se llama en cada paso del tornado: avisa antes de entrar en el radio de arrastre.
        public const float RadiosDeAviso = 2f;
        public static void Tornado(Vector3 centro, float radio)
        {
            var cam = SP.Core.CamaraPrincipal.Actual;
            if (cam == null) return;
            var d = cam.transform.position - centro; d.y = 0f;
            if (d.magnitude < radio * RadiosDeAviso && d.magnitude >= radio) AudioTotal.Tocar(SonidoTotal.AvisoTornado, 0.9f);
        }
    }

    public static class SonidosDeHistoria
    {
        public static void Empezar() { VocesGrabadas.Callar(); AudioTotal.Lecho(SonidoTotal.LechoSala); }
        public static void Radio(AudioSource voz, float segundos) { AudioTotal.Radio(voz, segundos); VocesGrabadas.DialogoAfuera(segundos); SP.Historia.SonidoDeRadio.CallarLetras(segundos); }
    }
}
