using System;
using System.Collections.Generic;
using UnityEngine;
using SP.Core;

namespace SP.Metricas
{
    // El unico que le habla a un proveedor. Tres trabajos:
    //  1. Consentimiento: con ESTADISTICAS ANONIMAS apagado no pasa ningun evento, se tira lo que estaba en espera y se le
    //     avisa al proveedor que corte. Se puede cambiar en caliente.
    //  2. Cola con tope: si el proveedor todavia no esta listo o necesita red y no hay, los eventos esperan; pasado el
    //     tope se descarta el mas viejo.
    //  3. Errores: cualquier excepcion del proveedor se atrapa y se anota una vez. Nunca rompe ni frena el juego.
    public sealed class ProxyDeMetricas : IProveedorDeMetricas
    {
        readonly IProveedorDeMetricas real;
        readonly Queue<EventoDeMetricas> cola = new Queue<EventoDeMetricas>();
        int tope = 200;
        bool avisoDeError;

        public Func<bool> HayRed = () => Application.internetReachability != NetworkReachability.NotReachable;
        public Func<bool> Consentido = () => ConsentimientoDeMetricas.Activo;

        public int EnCola => cola.Count;
        public int Enviados { get; private set; }
        public int Descartados { get; private set; }   // por tope de cola
        public int Errores { get; private set; }
        public IProveedorDeMetricas Real => real;

        public ProxyDeMetricas(IProveedorDeMetricas proveedor) { real = proveedor; }

        public string Nombre => Seguro(() => real.Nombre, "?");
        public bool Listo => SeguroBool(() => real.Listo);
        public bool NecesitaRed => SeguroBool(() => real.NecesitaRed);

        public void Iniciar(ConfiguracionDeMetricas configuracion)
        {
            if (configuracion != null) tope = Mathf.Max(1, configuracion.cola_maxima);
            ConsentimientoDeMetricas.Cambio -= Consentimiento;
            ConsentimientoDeMetricas.Cambio += Consentimiento;
            Intentar(() => real.Iniciar(configuracion));
            bool si = SeguroBool(Consentido);
            Intentar(() => real.Consentimiento(si));
        }

        public void Soltar() { ConsentimientoDeMetricas.Cambio -= Consentimiento; cola.Clear(); }

        public void Consentimiento(bool activo)
        {
            if (!activo) cola.Clear();
            Intentar(() => real.Consentimiento(activo));
        }

        public void Enviar(EventoDeMetricas evento)
        {
            if (evento == null || !SeguroBool(Consentido)) return;
            cola.Enqueue(evento);
            while (cola.Count > tope) { cola.Dequeue(); Descartados++; }
            Bombear();
        }

        // Manda lo que este en espera si ya se puede. Lo llama Enviar y, cada tanto, el controlador.
        public void Bombear()
        {
            if (cola.Count == 0) return;
            if (!SeguroBool(Consentido)) { cola.Clear(); return; }
            if (!Listo || (NecesitaRed && !SeguroBool(HayRed))) return;
            while (cola.Count > 0)
            {
                var e = cola.Dequeue();
                try { real.Enviar(e); Enviados++; }
                catch (Exception x) { Anotar(x); }
            }
        }

        public void Vaciar()
        {
            Bombear();
            if (SeguroBool(Consentido)) Intentar(() => real.Vaciar());
        }

        void Intentar(Action a) { try { a(); } catch (Exception x) { Anotar(x); } }
        bool SeguroBool(Func<bool> f) { try { return f(); } catch (Exception x) { Anotar(x); return false; } }
        string Seguro(Func<string> f, string siFalla) { try { return f(); } catch (Exception x) { Anotar(x); return siFalla; } }

        void Anotar(Exception x)
        {
            Errores++;
            if (avisoDeError) return;
            avisoDeError = true;
            Debug.LogWarning("[Metricas] el proveedor fallo (se sigue jugando; no se repite este aviso): " + x.GetType().Name + ": " + x.Message);
        }
    }
}
