using SP.Combat;
using SP.Rts;

namespace SP.Tutorial.Modos
{
    // RTS. Reglas: RtsCatalogo (obreros juntan chatarra y combustible, el cuartel entrena, el arsenal mejora) y
    // RtsDirector.RevisarFinal (pierde quien se queda sin centro de mando). Teclas: RtsControles.Comandos.
    public static class ModoRts
    {
        public static void Iniciar(RtsControles c)
        {
            if (c.Director.GetComponent<RtsAuto>() != null) return;   // IA contra IA: nadie a quien ensenar
            Enganche.Mostrar(c, Crear(c.Director, c), Esquina.ArribaDerecha, 46f, () => !c.Director.Terminada && !c.Arbol && !c.Pausado);
        }

        public static PrimerosPasos Crear(RtsDirector d, RtsControles c)
        {
            TeamId yo = d.Vista, rival = RtsDirector.Rival(yo);
            bool Militar(RtsUnidad u) => u.Bando == yo && u.Viva && u.Tipo != TipoDeUnidad.Obrero;
            return new PrimerosPasos("rts", "COMANDO", new[]
            {
                new Paso("ELEGI UN OBRERO", "CLIC SOBRE UNO, O F1 PARA EL OBRERO LIBRE.", "LMB F1",
                    () => () => c.Seleccion.Exists(u => u.Tipo == TipoDeUnidad.Obrero)),
                new Paso("JUNTA COMBUSTIBLE", "CON EL OBRERO ELEGIDO, CLIC DERECHO EN UNA VETA DE COMBUSTIBLE.", "RMB",
                    () => () => d.Unidades.Exists(u => u.Bando == yo && u.Orden == Orden.Recolectar && u.Veta != null && u.Veta.Tipo == TipoDeRecurso.Combustible)),
                new Paso("LEVANTA UN CUARTEL", "OBRERO ELEGIDO: APRETA D Y HACE CLIC EN UN LUGAR LIBRE.", "D + LMB",
                    () => () => d.Edificios.Exists(e => e.Bando == yo && e.Tipo == TipoDeEdificio.Cuartel && e.Viva)),
                new Paso("ENTRENA UN SOLDADO", "CLIC EN EL CUARTEL TERMINADO Y APRETA Q. SI FALTA CUPO, VIVIENDA.", "LMB + Q",
                    () => () => d.Unidades.Exists(Militar)),
                new Paso("ATACA AVANZANDO", "F2 ELIGE EL EJERCITO. APRETA A Y CLIC: VAN PELEANDO.", "F2 A + LMB",
                    () => () => d.Unidades.Exists(u => Militar(u) && u.Orden == Orden.AtacarMover)),
                new Paso("MIRA LAS MEJORAS", "T ABRE EL ARBOL. SE INVESTIGAN EN EL ARSENAL.", "T",
                    () => () => c.Arbol),
                new Paso("ROMPE SU BASE", "DERRIBA UN EDIFICIO ENEMIGO. SIN CENTRO DE MANDO, PIERDE.", "A + LMB",
                    () => () => d.Bando(rival).EdificiosPerdidos > 0),
            });
        }
    }
}
