using System;
using SP.Core;
using UnityEngine;

namespace SP.Efectos
{
    // CB-04: al pasar un vehiculo por pasto o maleza quedan briznas aplastadas y sale una rafaga de hojas. Sin influencia.
    public sealed class CB04_VegetacionAplastada : EfectoDeCampo
    {
        const float Paso = 1f, Vida = 45f, Desvanecido = 15f;

        static readonly Color Verde = new Color(0.16f, 0.23f, 0.1f);
        static readonly Color Seco = new Color(0.34f, 0.28f, 0.13f);

        readonly RastreoDeVehiculos rastreo = new RastreoDeVehiculos();
        readonly System.Random azar = new System.Random(404);
        readonly SelloDeSuelo[] sellos = new SelloDeSuelo[3];
        EmisorCompartido hojas;
        int siguiente;

        public override string Codigo => "CB-04";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(200, 200, 60f);
        public override int Instancias => Cuenta(0) + Cuenta(1) + Cuenta(2);
        int Cuenta(int i) => sellos[i] != null ? sellos[i].Activos : 0;

        // Donde hay algo que aplastar; las comprobaciones lo pueden reemplazar.
        public Func<Vector3, bool> HayVegetacion;

        protected override void AlIniciar()
        {
            for (int i = 0; i < sellos.Length; i++)
                sellos[i] = Propio(new SelloDeSuelo(Raiz, Mathf.Max(1, Tope.Instancias / sellos.Length), TexturasDeRastro.Hierba(i), "Hierba"));
            hojas = new EmisorCompartido(Raiz, new RecetaDeParticulas { Nombre = "Hojas", Maximo = Tope.Particulas, Gravedad = 0.45f, AlfaFinal = 0.6f });
            HayVegetacion = EsVegetacion;
        }

        protected override void AlApagar()
        {
            rastreo.Limpiar();
            Array.Clear(sellos, 0, sellos.Length);
            hojas = null;
        }

        protected override void AlTick(float dt)
        {
            for (int i = 0; i < sellos.Length; i++) sellos[i].Tick(dt);
            rastreo.Actualizar(dt);
            for (int i = 0; i < rastreo.Cantidad; i++)
            {
                var v = rastreo[i];
                if (v.Rapidez < 0.5f) continue;
                v.Acumulado += v.Recorrido;
                if (v.Acumulado < Paso) continue;
                v.Acumulado %= Paso;
                if (EnRango(v.Posicion)) Aplastar(v);
            }
        }

        bool EsVegetacion(Vector3 p) => Vegetacion.DentroSinRegla(p) || Contexto.SuperficieEn(p) == SuperficieDeCampo.Pasto;

        void Aplastar(VehiculoSeguido v)
        {
            var punto = v.PuntoBase(0f, 0f);
            if (!HayVegetacion(punto)) return;
            float rumbo = v.Rumbo + (v.Velocidad < 0f ? 180f : 0f);
            float trocha = v.MitadAncho * 0.8f;
            for (int banda = -1; banda <= 1; banda += 2)
            {
                var lugar = v.PuntoBase(banda * trocha + azar.Entre(-0.15f, 0.15f), azar.Entre(-0.3f, 0.3f));
                var color = azar.Matiz(azar.NextDouble() < 0.7 ? Verde : Seco, 0.2f, 0.85f);
                var sello = sellos[siguiente++ % sellos.Length];
                float ancho = azar.Entre(0.7f, 1.05f), largo = azar.Entre(1f, 1.5f), giro = rumbo + azar.Entre(-14f, 14f);
                if (!sello.PonerEnElPiso(lugar, ancho, largo, giro, color, Vida, Desvanecido))
                    sello.Poner(lugar, Vector3.up, ancho, largo, giro, color, Vida, Desvanecido);

                int n = AzarDeCampo.Cantidad(4 + Mathf.RoundToInt(v.Rapidez * 0.3f), Intensidad);
                for (int i = 0; i < n; i++)
                {
                    var vel = azar.Disco(1.4f) + Vector3.up * azar.Entre(0.8f, 2.4f) - v.Vehiculo.transform.forward * Mathf.Sign(v.Velocidad);
                    hojas.Emitir(lugar + azar.Disco(0.4f) + Vector3.up * 0.25f, vel,
                        azar.Matiz(azar.NextDouble() < 0.6 ? Verde * 1.5f : Seco, 0.2f, 1f), azar.Entre(0.06f, 0.14f), azar.Entre(0.8f, 1.6f));
                }
            }
            ContarDisparo();
        }
    }
}
