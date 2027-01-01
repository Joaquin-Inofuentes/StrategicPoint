namespace SP.Presentation
{
    // Arma las partes de AudioDirector. Solo lo usa la fachada.
    internal sealed class AudioDirectorPartes
    {
        internal readonly AudioDirectorEstado Estado = new AudioDirectorEstado();
        internal readonly AudioDirectorPiscina Piscina;
        internal readonly AudioDirectorOyente Oyente;
        internal readonly AudioDirectorVoces Voces;

        internal AudioDirectorPartes(AudioDirector m)
        {
            Piscina = new AudioDirectorPiscina(m, Estado);
            Oyente = new AudioDirectorOyente(m, Estado);
            Voces = new AudioDirectorVoces(m, Estado, Piscina, Oyente);
        }
    }
}
