using System.Collections.Generic;

namespace SP.Sonido
{
    // Eventos de los modos nuevos que tienen sonido propio. Los nuevos van al final.
    public enum SonidoTotal
    {
        // avisos de peligro (R10)
        AvisoTornado, AvisoHuracan, AvisoHelicoptero, AvisoEnemigo, AvisoCohete,
        // MOBA
        HabProyectil, HabZona, HabSalto, HabMejora, HabZonaPropia, HabSobreEnemigo, HabCurar, HabTorreta, HabTrampa, HabDefinitiva,
        MobaRayo, MobaSalto, MobaCuracion, MobaSubeNivel, MobaAnuncio, MobaCompra, MobaCaida,
        // RTS
        RtsSeleccion, RtsOrden, RtsObraLista, RtsUnidadLista, RtsMejoraLista, RtsBaseAtacada, RtsEdificioPerdido, RtsRechazo, RtsAviso, RtsTorreta,
        // bandera
        BanderaTomada, BanderaRobada, BanderaCaida, BanderaDevuelta, BanderaCapturada, BanderaCapturaEnemiga,
        // secuencias y ambiente
        PuntoDeControl, Recalentado, Caida, Interaccion,
        // comunes
        Victoria, Derrota,
        // lechos en lazo (evitan silencios con juego activo)
        LechoCampo, LechoSala,
        // musica calma en lazo (sin percusion: el proyecto no lleva musica de accion)
        MusicaMoba, MusicaCine,
        // formas de habilidad del MOBA nuevo
        HabCanje, HabBarrera, HabTren, HabSenuelo, HabRevelar
    }

    public struct FichaDeSonido
    {
        public float Min, Max;      // duracion declarada en segundos
        public int Prioridad;       // 0..3; un aviso (3) le roba la voz a lo demas
        public int Simultaneos;     // tope de voces del mismo sonido
        public float Intervalo;     // segundos minimos entre dos del mismo
        public bool Lazo;
        public bool EsAviso => Prioridad == 3;
    }

    public static class CatalogoTotal
    {
        static FichaDeSonido F(float min, float max, int prioridad, int simultaneos = 2, float intervalo = 0.09f, bool lazo = false)
            => new FichaDeSonido { Min = min, Max = max, Prioridad = prioridad, Simultaneos = simultaneos, Intervalo = intervalo, Lazo = lazo };

        public static FichaDeSonido De(SonidoTotal s)
        {
            switch (s)
            {
                case SonidoTotal.AvisoTornado: return F(2.4f, 2.8f, 3, 1, 6f);
                case SonidoTotal.AvisoHuracan: return F(2.6f, 3.2f, 3, 1, 3f);
                case SonidoTotal.AvisoHelicoptero: return F(0.9f, 1.3f, 3, 2, 0.6f);
                case SonidoTotal.AvisoEnemigo: return F(0.3f, 0.6f, 3, 2, 0.25f);
                case SonidoTotal.AvisoCohete: return F(0.6f, 0.9f, 3, 2, 0.4f);
                case SonidoTotal.HabProyectil: return F(0.2f, 0.4f, 1);
                case SonidoTotal.HabZona: return F(0.4f, 0.7f, 1);
                case SonidoTotal.HabSalto: return F(0.15f, 0.35f, 1);
                case SonidoTotal.HabMejora: return F(0.35f, 0.6f, 1);
                case SonidoTotal.HabZonaPropia: return F(0.45f, 0.8f, 1);
                case SonidoTotal.HabSobreEnemigo: return F(0.15f, 0.35f, 1);
                case SonidoTotal.HabCurar: return F(0.4f, 0.7f, 1);
                case SonidoTotal.HabTorreta: return F(0.3f, 0.55f, 1);
                case SonidoTotal.HabTrampa: return F(0.15f, 0.3f, 1);
                case SonidoTotal.HabDefinitiva: return F(0.8f, 1.3f, 2);
                case SonidoTotal.HabCanje: return F(0.3f, 0.5f, 1);
                case SonidoTotal.HabBarrera: return F(0.4f, 0.6f, 1);
                case SonidoTotal.HabTren: return F(0.9f, 1.3f, 2, 1);
                case SonidoTotal.HabSenuelo: return F(0.3f, 0.5f, 1);
                case SonidoTotal.HabRevelar: return F(0.5f, 0.8f, 1);
                case SonidoTotal.MobaRayo: return F(0.12f, 0.3f, 1, 2, 0.12f);
                case SonidoTotal.MobaSalto: return F(0.12f, 0.3f, 0, 2, 0.15f);
                case SonidoTotal.MobaCuracion: return F(0.25f, 0.5f, 0, 1, 0.3f);
                case SonidoTotal.MobaSubeNivel: return F(0.6f, 1f, 2, 1);
                case SonidoTotal.MobaAnuncio: return F(0.4f, 0.7f, 2, 1, 0.5f);
                case SonidoTotal.MobaCompra: return F(0.2f, 0.4f, 1, 1);
                case SonidoTotal.MobaCaida: return F(0.8f, 1.2f, 2, 1);
                case SonidoTotal.RtsSeleccion: return F(0.04f, 0.12f, 1, 1);
                case SonidoTotal.RtsOrden: return F(0.08f, 0.2f, 1, 1);
                case SonidoTotal.RtsObraLista: return F(0.4f, 0.7f, 2, 1, 0.3f);
                case SonidoTotal.RtsUnidadLista: return F(0.25f, 0.45f, 1, 1, 0.3f);
                case SonidoTotal.RtsMejoraLista: return F(0.6f, 1f, 2, 1);
                case SonidoTotal.RtsBaseAtacada: return F(1f, 1.5f, 3, 1, 4f);
                case SonidoTotal.RtsEdificioPerdido: return F(0.8f, 1.2f, 2, 1, 0.5f);
                case SonidoTotal.RtsRechazo: return F(0.15f, 0.35f, 1, 1, 0.3f);
                case SonidoTotal.RtsAviso: return F(0.15f, 0.3f, 1, 1, 0.3f);
                case SonidoTotal.RtsTorreta: return F(0.08f, 0.22f, 0, 3, 0.08f);
                case SonidoTotal.BanderaTomada:
                case SonidoTotal.BanderaRobada:
                case SonidoTotal.BanderaCaida:
                case SonidoTotal.BanderaDevuelta: return F(0.4f, 1f, 2, 1);
                case SonidoTotal.BanderaCapturada:
                case SonidoTotal.BanderaCapturaEnemiga: return F(0.9f, 1.5f, 2, 1);
                case SonidoTotal.PuntoDeControl: return F(0.4f, 0.7f, 2, 1);
                case SonidoTotal.Recalentado: return F(0.6f, 1f, 2, 1, 0.8f);
                case SonidoTotal.Caida: return F(0.7f, 1.1f, 2, 1);
                case SonidoTotal.Interaccion: return F(0.2f, 0.4f, 1, 1);
                case SonidoTotal.Victoria:
                case SonidoTotal.Derrota: return F(1.2f, 2f, 2, 1, 1f);
                case SonidoTotal.MusicaMoba:
                case SonidoTotal.MusicaCine: return F(15.9f, 16.1f, 1, 1, 0f, true);
                default: return F(7.9f, 8.1f, 1, 1, 0f, true);   // lechos
            }
        }

        public static IEnumerable<SonidoTotal> Todos => (SonidoTotal[])System.Enum.GetValues(typeof(SonidoTotal));
    }
}
