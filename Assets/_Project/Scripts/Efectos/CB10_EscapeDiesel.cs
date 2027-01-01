using SP.Mensajeria;
using SP.Presentation;
using UnityEngine;

namespace SP.Efectos
{
    // CB-10: ralenti con bocanadas chicas, humo negro al arrancar o acelerar y estela gris al andar. Dos escapes en los
    // de orugas, uno en los de ruedas. Sin influencia.
    public sealed class CB10_EscapeDiesel : EfectoDeCampo
    {
        public enum Regimen { Ralenti, Crucero, Acelerando }

        const float Aceleracion = 1f;

        static readonly Color Negro = new Color(0.05f, 0.05f, 0.05f);
        static readonly Color Gris = new Color(0.3f, 0.3f, 0.32f);

        readonly RastreoDeVehiculos rastreo = new RastreoDeVehiculos();
        readonly System.Random azar = new System.Random(1010);
        EmisorCompartido humo;
        RelojDeRafagas rafagas;

        public override string Codigo => "CB-10";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(300, 12, 70f);
        public override int Instancias => rafagas != null ? rafagas.Activas : 0;
        public Regimen UltimoRegimen { get; private set; }

        protected override void AlIniciar()
        {
            humo = new EmisorCompartido(Raiz, new RecetaDeParticulas { Nombre = "Escape", Maximo = Tope.Particulas, CrecimientoFinal = 3.2f, Gravedad = -0.04f });
            rafagas = new RelojDeRafagas(Tope.Instancias);
        }

        protected override void AlApagar()
        {
            rastreo.Limpiar();
            humo = null;
            rafagas = null;
        }

        protected override void AlTick(float dt)
        {
            rafagas.Tick(dt);
            rastreo.Actualizar(dt);
            for (int i = 0; i < rastreo.Cantidad; i++)
            {
                var v = rastreo[i];
                var vehiculo = v.Vehiculo;
                bool enMarcha = v.Rapidez > 0.3f || vehiculo.EsAutonomo || vehiculo.OccupantCount > 0;
                bool arranca = v.Previo < 0.3f && v.Rapidez >= 0.3f;
                v.Previo = v.Rapidez;
                v.Reloj -= dt;
                if (!enMarcha) continue;
                var regimen = arranca || v.Aceleracion > Aceleracion ? Regimen.Acelerando : v.Rapidez > 0.3f ? Regimen.Crucero : Regimen.Ralenti;
                // La bocanada de arranque no espera al reloj; las demas si.
                if (v.Reloj > 0f && !(arranca && v.PrevioSecundario <= 0f)) { v.PrevioSecundario -= dt; continue; }
                v.PrevioSecundario = arranca ? 1f : v.PrevioSecundario - dt;
                v.Reloj = regimen == Regimen.Acelerando ? 0.12f : regimen == Regimen.Crucero ? 0.22f : azar.Entre(0.45f, 0.75f);
                if (!EnRango(v.Posicion)) continue;
                Echar(v, regimen, arranca);
            }
        }

        void Echar(VehiculoSeguido v, Regimen regimen, bool arranca)
        {
            UltimoRegimen = regimen;
            if (regimen == Regimen.Acelerando) Suena.Golpe(SfxKind.EscapeDiesel, v.Posicion, arranca ? 0.55f : 0.35f);
            int escapes = v.Ruedas ? 1 : 2;
            float talla = v.Ruedas ? 0.7f : 1f;
            var atras = -v.Vehiculo.transform.forward;
            for (int e = 0; e < escapes; e++)
            {
                float lateral = (escapes == 1 ? 1f : e == 0 ? -1f : 1f) * v.MitadAncho * 0.55f;
                var boca = v.PuntoBase(lateral, -v.MitadLargo) + Vector3.up * v.MitadAlto * (v.Ruedas ? 0.5f : 1.3f);
                bool negro = regimen == Regimen.Acelerando;
                int cuantas = arranca ? 6 : negro ? 3 : regimen == Regimen.Crucero ? 2 : 1;
                int n = AzarDeCampo.Cantidad(cuantas, Intensidad);
                for (int i = 0; i < n; i++)
                    humo.Emitir(boca + azar.Disco(0.08f),
                        atras * azar.Entre(0.5f, 1.4f) + Vector3.up * azar.Entre(0.3f, negro ? 1.6f : 0.8f) + Contexto.Viento * 0.3f,
                        azar.Matiz(negro ? Negro : Gris, 0.15f, negro ? 0.75f : regimen == Regimen.Crucero ? 0.4f : 0.28f),
                        azar.Entre(0.18f, 0.32f) * talla * (negro ? 1.6f : 1f), azar.Entre(0.9f, negro ? 2.2f : 1.5f));
            }
            rafagas.Agregar(1.5f);
            ContarDisparo();
        }
    }
}
