namespace SP.Tutorial
{
    // Arma las partes del tutorial y le entrega a cada una solo las que usa, de las que no dependen de nadie a las demas.
    // Solo la usa la fachada: a las partes no se les pasa esta clase.
    sealed class TutorialManagerPartes
    {
        internal readonly TutorialManagerPractica Practica;
        internal readonly TutorialManagerControl Control;
        internal readonly TutorialManagerEventos Eventos;
        internal readonly TutorialManagerArranque Arranque;

        internal TutorialManagerPartes(TutorialManager m)
        {
            var consultas = new TutorialManagerConsultas(m);
            Practica = new TutorialManagerPractica(m, consultas);
            var olas = new TutorialManagerOlas(m);
            var presentacion = new TutorialManagerPresentacion(m, olas);
            Control = new TutorialManagerControl(m, consultas, olas, presentacion);
            Eventos = new TutorialManagerEventos(m, consultas);
            Arranque = new TutorialManagerArranque(m, consultas, Eventos,
                new TutorialManagerPasosBasicos(m, consultas),
                new TutorialManagerPasosTacticos(m, consultas, Practica),
                new TutorialManagerPasosRadial(m, consultas, Practica),
                new TutorialManagerPasosEquipo(m, consultas, Practica),
                new TutorialManagerPasosTanque(m, consultas, olas),
                new TutorialManagerVariantesSimples(m, consultas, Practica, olas));
        }
    }
}
