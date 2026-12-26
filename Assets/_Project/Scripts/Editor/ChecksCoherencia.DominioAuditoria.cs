using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Dominio;

namespace SP.EditorTools
{
    // COH-DOM-26..29: hallazgos de la auditoria de la ronda 1 sobre Dominio.
    public static partial class ChecksCoherencia
    {
        [Coherencia("COH-DOM-26")]
        static void DomTorretaSePierdeConLaBandera()
        {
            var d = DomEscenario();
            try
            {
                DomAhorrar(d, TeamId.Player, 600);
                d.Tablero.FijarDueno(ReglasDeDominio.BanderaA, TeamId.Player);
                for (int i = 0; i < 2; i++) DomExigir(d.Tienda.Comprar(TeamId.Player, TipoDeCompra.Torreta) == ResultadoDeCompra.Ok, "no monta la torreta");
                DomExigir(d.Tienda.Conteo(TeamId.Player, TipoDeCompra.Torreta).DelTipo == 2, "no cuenta las dos torretas");
                d.Tablero.FijarDueno(ReglasDeDominio.BanderaA, TeamId.Enemy);
                d.Tienda.Tick(0.1f);
                DomExigir(d.Tienda.Conteo(TeamId.Player, TipoDeCompra.Torreta).DelTipo == 0, "las torretas de una bandera perdida siguen ocupando el cupo");
            }
            finally { d.Liberar(); }
        }

        [Coherencia("COH-DOM-27")]
        static void DomNacimientosLejosDelFrente()
        {
            var d = DomEscenario();
            try
            {
                var disputada = d.PosicionDe(ReglasDeDominio.BanderaC);
                DomSoldado(d, TeamId.Player, disputada);
                d.Tablero.FijarDueno(ReglasDeDominio.BanderaE, TeamId.Enemy);
                var sitio = d.Tienda.SitioDeMortero(TeamId.Enemy, disputada);
                DomExigir(sitio.HasValue && Vector3.Distance(sitio.Value, d.PosicionDe(ReglasDeDominio.BanderaE)) < 10f, "el mortero no se monta en la bandera propia tranquila");
                var dron = d.Tienda.Regalar(TeamId.Enemy, TipoDeCompra.Dron, disputada);
                DomExigir(dron != null && Vector3.Distance(dron.Soldado.transform.position, d.cuartelEnemigo.transform.position) < 20f, "el dron no sale del cuartel");
            }
            finally { d.Liberar(); }
        }

        [Coherencia("COH-DOM-28")]
        static void DomEsPartidaRealSinEscalarALaEscuadra()
        {
            var d = DomEscenario();
            bool activa = Dificultad.Activa;
            try
            {
                Dificultad.Activa = true;
                Dificultad.SinEscala = true;
                var propio = DomSoldado(d, TeamId.Player, Vector3.zero);
                propio.Health.EscalarMaximo(700, 4.6f);   // como lo deja el arranque comun de escena
                d.Endurecer(NivelDificultad.Medio);
                int esperado = Mathf.RoundToInt(TiendaDeUnidades.VidaDeSoldado * DesafioDeDominio.De(NivelDificultad.Medio).VidaDeTuTropa);
                DomExigir(propio.Health.MaxHealth == esperado, $"la escuadra inicial queda con {propio.Health.MaxHealth} y no {esperado}");
                DomExigir(!Dificultad.AjustarVida(propio), "la dificultad de campana vuelve a escalar en Dominio");
                DomExigir(Mathf.Approximately(Dificultad.MultiplicadorDeDano(-1, propio.Health), 1f), "protege a quien no manejas");
                propio.Brain.IsPossessedByPlayer = true;
                DomExigir(Dificultad.MultiplicadorDeDano(-1, propio.Health) < 1f, "el soldado manejado no tiene proteccion");
                DomExigir(AjustesDePartida.Dificultad == NivelDificultad.Medio || PlayerPrefs.HasKey(AjustesDePartida.ClaveDeDificultad), "Dominio no arranca en NORMAL");
            }
            finally
            {
                Dificultad.SoltarModoDeDominio();
                Dificultad.Activa = activa;
                d.Liberar();
            }
        }

        [Coherencia("COH-DOM-29")]
        static void DomElFuegoPropioNoPaga()
        {
            var d = DomEscenario();
            try
            {
                var victima = DomSoldado(d, TeamId.Enemy, Vector3.zero);
                var companero = DomSoldado(d, TeamId.Enemy, Vector3.right * 3f);
                int antes = d.Economia.Creditos(TeamId.Player);
                victima.Health.AplicarDanoDeGuion(victima.Health.Current, companero.Id);
                DomExigir(d.Economia.Creditos(TeamId.Player) == antes, "paga una baja que no hiciste");
                companero.Health.AplicarDanoDeGuion(companero.Health.Current);
                DomExigir(d.Economia.Creditos(TeamId.Player) == antes + Economia.PremioInfanteria, "no paga una baja por explosion sin duenio");
                DomExigir(DominioDirector.ClaveDeMejorPuntajeDe(ProgresoDeNiveles.IdBruma) != DominioDirector.ClaveDeMejorPuntajeDe(ProgresoDeNiveles.IdDominio), "record compartido");
            }
            finally { d.Liberar(); }
        }
    }
}
