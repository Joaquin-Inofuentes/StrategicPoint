using SP.Combat;
using SP.Dominio;
using SP.Estandarte;
using SP.Player;

namespace SP.Tutorial.Modos
{
    // CAPTURA LA BANDERA. Reglas: PartidaDeBandera (se anota al llegar a la base propia con la ajena y con la propia en casa).
    // Tienda y ordenes: las de Dominio (DominioHud: [Ñ]; MandoDeDominio: F5-F8 / F11).
    public static class ModoBandera
    {
        public static void Iniciar(BanderaDirector b)
        {
            if (b.Automatico) return;
            Enganche.Mostrar(b, Crear(b), Esquina.IzquierdaAlMedio, -40f, () => b.Partida != null && b.Partida.Fase != FaseDeBandera.Terminada);
        }

        public static PrimerosPasos Crear(BanderaDirector b) => new PrimerosPasos("bandera", "BANDERA", new[]
        {
            new Paso("SALI DE TU BASE", "CAMINA HACIA LA BANDERA ENEMIGA, MARCADA CON LA E.", "W A S D", () =>
            {
                var s = OrderService.ManejadoAMano;
                var antes = s != null ? s.transform.position : default;
                return () =>
                {
                    var ahora = OrderService.ManejadoAMano;
                    if (ahora == null) return false;
                    if (ahora != s) { s = ahora; antes = ahora.transform.position; return false; }   // cambio de soldado no es caminar
                    return (ahora.transform.position - antes).magnitude > 8f;
                };
            }),
            new Paso("COMPRA REFUERZOS", "LA TECLA Ñ ABRE LA TIENDA. FLECHAS PARA ELEGIR Y ENTER PARA COMPRAR.", "Ñ Enter", () =>
            {
                bool compro = false;
                System.Action<TeamId, TipoDeCompra, ResultadoDeCompra> oir = null;
                var tienda = b.Tienda;
                oir = (bando, tipo, r) => { if (bando == TeamId.Player && r == ResultadoDeCompra.Ok) { compro = true; tienda.Intento -= oir; } };
                tienda.Intento += oir;
                return () => compro;
            }),
            new Paso("MANDA A LA TROPA", "F5 A F8 Y F11 LOS MANDAN A CADA PUNTO. F5 ES TU BANDERA.", "F5 F8", () =>
            {
                var mando = b.GetComponent<MandoDeDominio>();
                string antes = mando != null ? mando.UltimaOrden : "";
                return () => mando != null && mando.UltimaOrden != antes;
            }),
            new Paso("ROBA SU BANDERA", "TOCALA A PIE. SI LA LLEVA UN COMPAÑERO, CUBRILO.", "W A S D",
                () => () => b.Partida.Tomas(TeamId.Player) > 0),
            new Paso("TRAELA A TU BASE", "SOLO PUNTUA SI TU BANDERA ESTA EN CASA. SI LA ROBAN, RECUPERALA.", "W A S D",
                () => () => b.Partida.CapturasTotales(TeamId.Player) > 0),
        });
    }
}
