using System;
using System.Collections.Generic;

namespace SP.Metricas
{
    // Para pruebas: guarda lo que le llega y se le puede pedir que no este listo, que necesite red o que tire excepciones.
    public sealed class ProveedorFalso : IProveedorDeMetricas
    {
        public readonly List<EventoDeMetricas> Recibidos = new List<EventoDeMetricas>();
        public readonly List<bool> Consentimientos = new List<bool>();
        public bool EstaListo = true, PideRed, TiraExcepciones;
        public int Iniciado, Vaciados;

        public string Nombre => "falso";
        public bool Listo => TiraExcepciones ? throw new InvalidOperationException("falla de prueba (Listo)") : EstaListo;
        public bool NecesitaRed => PideRed;
        public void Iniciar(ConfiguracionDeMetricas configuracion) { Fallar("Iniciar"); Iniciado++; }
        public void Consentimiento(bool activo) { Fallar("Consentimiento"); Consentimientos.Add(activo); }
        public void Enviar(EventoDeMetricas evento) { Fallar("Enviar"); Recibidos.Add(evento); }
        public void Vaciar() { Fallar("Vaciar"); Vaciados++; }

        public EventoDeMetricas Ultimo(string nombre)
        {
            for (int i = Recibidos.Count - 1; i >= 0; i--) if (Recibidos[i].Nombre == nombre) return Recibidos[i];
            return null;
        }

        public int Cuantos(string nombre)
        {
            int n = 0;
            foreach (var e in Recibidos) if (e.Nombre == nombre) n++;
            return n;
        }

        void Fallar(string donde) { if (TiraExcepciones) throw new InvalidOperationException("falla de prueba (" + donde + ")"); }
    }
}
