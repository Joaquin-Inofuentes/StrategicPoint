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
            // Con el dedo: perfil de Estrategia; el toque es clic izquierdo si hay una orden u obra armada o nada elegido.
            SP.Player.PerfilTactil.Usar(c, "estrategia");
            SP.Player.MandoDePerfil.ToqueEsIzquierdo = () => c != null && (c.Modo != ModoDeClic.Normal || (c.Seleccion.Count == 0 && c.Edificio == null));
            if (c.Director.GetComponent<RtsAuto>() != null) return;   // IA contra IA: nadie a quien ensenar
            // El tutorial trae su propio cartel: el de primeros pasos no se muestra a la vez.
            if (TutorialDeRts.Para(c)) { ControladorDeTutorialRts.Iniciar(c); return; }
            Enganche.Mostrar(c, Crear(c.Director, c), Esquina.ArribaDerecha, 46f, () => !c.Director.Terminada && !c.Arbol && !c.Pausado);
        }

        public static PrimerosPasos Crear(RtsDirector d, RtsControles c)
        {
            TeamId yo = d.Vista, rival = RtsDirector.Rival(yo);
            bool Militar(RtsUnidad u) => u.Bando == yo && u.Viva && u.Tipo != TipoDeUnidad.Obrero;
            // El miliciano que sale solo no cuenta como entrenado.
            bool Entrenado(RtsUnidad u) => Militar(u) && u.Tipo != RtsDirector.TropaSola;
            return new PrimerosPasos("rts", "COMANDO", new[]
            {
                new Paso("ELEGÍ UN OBRERO", "CLIC SOBRE UNO, O F1 PARA EL OBRERO LIBRE.", "LMB F1",
                    () => () => c.Seleccion.Exists(u => u.Tipo == TipoDeUnidad.Obrero)),
                new Paso("JUNTÁ COMBUSTIBLE", "CON EL OBRERO ELEGIDO, CLIC DERECHO EN UNA VETA DE COMBUSTIBLE.", "RMB",
                    () => () => d.Unidades.Exists(u => u.Bando == yo && u.Orden == Orden.Recolectar && u.Veta != null && u.Veta.Tipo == TipoDeRecurso.Combustible)),
                new Paso("LEVANTÁ UN CUARTEL", "OBRERO ELEGIDO: APRETÁ Z Y HACÉ CLIC EN UN LUGAR LIBRE.", "Z + LMB",
                    () => () => d.Edificios.Exists(e => e.Bando == yo && e.Tipo == TipoDeEdificio.Cuartel && e.Viva)),
                new Paso("ENTRENÁ UN SOLDADO", "CLIC EN EL CUARTEL Y APRETÁ Q. SI FALTA CUPO, VIVIENDA. CADA 30 S SALE UN MILICIANO SOLO.", "LMB + Q",
                    () => () => d.Unidades.Exists(Entrenado)),
                new Paso("ATACÁ AVANZANDO", "SIN ORDEN SE DEFIENDEN SOLOS. PARA ATACAR: F2, M Y CLIC.", "F2 M + LMB",
                    () => () => d.Unidades.Exists(u => Militar(u) && u.Orden == Orden.AtacarMover)),
                new Paso("MIRÁ LAS MEJORAS", "T ABRE EL ARBOL. SE INVESTIGAN EN EL ARSENAL (OBRERO ELEGIDO: C).", "T",
                    () => () => c.Arbol),
                new Paso("ROMPÉ SU BASE", "DERRIBÁ UN EDIFICIO ENEMIGO. SIN CENTRO DE MANDO, PIERDE.", "M + LMB",
                    () => () => d.Bando(rival).EdificiosPerdidos > 0),
            });
        }
    }
}
