using SP.Presentation;
using UnityEngine;

namespace SP.Efectos
{
    // CB-03: terrones, polvo y salpicaduras segun superficie y velocidad, en las dos bandas traseras de cada vehiculo.
    // Influencia: el polvo alto delata al vehiculo (Delata); el enganche de vision +20 % es de P2.10.
    public sealed class CB03_BarroDeRodadura : EfectoDeCampo
    {
        public const float VelocidadMinima = 1.5f, VelocidadDePolvoAlto = 5f, BonoDeVision = 0.2f;
        const float Paso = 1.1f, SegundosDelatado = 2f;

        readonly RastreoDeVehiculos rastreo = new RastreoDeVehiculos();
        readonly System.Random azar = new System.Random(303);
        EmisorCompartido polvo, terrones, gotas;
        RelojDeRafagas rafagas;

        public override string Codigo => "CB-03";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(600, 24, 70f);
        public override int Instancias => rafagas != null ? rafagas.Activas : 0;

        // Ultima superficie que levanto algo (para las comprobaciones).
        public SuperficieDeCampo UltimaSuperficie { get; private set; }

        // true si ese vehiculo esta levantando una polvareda que se ve de lejos.
        public bool Delata(SP.Vehicles.Vehicle vehiculo)
        {
            for (int i = 0; i < rastreo.Cantidad; i++)
                if (ReferenceEquals(rastreo[i].Vehiculo, vehiculo)) return rastreo[i].Reloj > 0f;
            return false;
        }

        protected override void AlIniciar()
        {
            int total = Tope.Particulas;
            polvo = new EmisorCompartido(Raiz, new RecetaDeParticulas { Nombre = "Polvo", Maximo = total / 2, CrecimientoFinal = 2.6f, Gravedad = -0.02f });
            terrones = new EmisorCompartido(Raiz, new RecetaDeParticulas { Nombre = "Terrones", Maximo = total / 4, Gravedad = 1f, AlfaFinal = 0.8f });
            gotas = new EmisorCompartido(Raiz, new RecetaDeParticulas { Nombre = "Salpicadura", Maximo = total / 4, Gravedad = 1.2f, Estirada = true });
            rafagas = new RelojDeRafagas(Tope.Instancias);
        }

        protected override void AlApagar()
        {
            rastreo.Limpiar();
            polvo = terrones = gotas = null;
            rafagas = null;
        }

        protected override void AlTick(float dt)
        {
            rafagas.Tick(dt);
            rastreo.Actualizar(dt);
            for (int i = 0; i < rastreo.Cantidad; i++)
            {
                var v = rastreo[i];
                if (v.Reloj > 0f) v.Reloj -= dt;
                if (v.Previo > 0f) v.Previo -= dt;   // hasta que se puede repetir el lazo de oruga
                if (v.Rapidez < VelocidadMinima) continue;
                v.Acumulado += v.Recorrido;
                if (v.Acumulado < Paso) continue;
                v.Acumulado %= Paso;
                if (!EnRango(v.Posicion)) continue;
                Levantar(v);
            }
        }

        void Levantar(VehiculoSeguido v)
        {
            float fuerza = Mathf.Clamp01(v.Rapidez / 12f);
            float atras = -Mathf.Sign(v.Velocidad);
            var adelante = v.Vehiculo.transform.forward;
            var lado = v.Vehiculo.transform.right;
            float trocha = v.MitadAncho * 0.8f;
            for (int banda = -1; banda <= 1; banda += 2)
            {
                var punto = v.PuntoBase(banda * trocha, atras * v.MitadLargo * 0.9f) + Vector3.up * 0.15f;
                var superficie = Contexto.SuperficieEn(punto);
                UltimaSuperficie = superficie;
                var color = PaletaDeCampo.DeSuperficie(superficie);
                var hacia = adelante * atras * (1f + fuerza * 2f) + lado * (banda * azar.Entre(0.2f, 0.8f));
                switch (superficie)
                {
                    case SuperficieDeCampo.Barro:
                        Terrones(punto, hacia, color, fuerza, 5);
                        Gotas(punto, hacia, color * 1.2f, fuerza, 3);
                        break;
                    case SuperficieDeCampo.Agua:
                        Gotas(punto, hacia, new Color(0.45f, 0.55f, 0.62f), fuerza, 9);
                        break;
                    case SuperficieDeCampo.Tierra:
                    case SuperficieDeCampo.Arena:
                        Polvo(v, punto, hacia, PaletaDeCampo.Polvo, fuerza, 5, 0.55f);
                        Terrones(punto, hacia, color, fuerza, 2);
                        break;
                    case SuperficieDeCampo.Pasto:
                        Terrones(punto, hacia, color, fuerza, 3);
                        Polvo(v, punto, hacia, PaletaDeCampo.Tierra, fuerza, 2, 0.3f);
                        break;
                    case SuperficieDeCampo.Madera:
                        Terrones(punto, hacia, color, fuerza, 3);
                        break;
                    default:
                        Polvo(v, punto, hacia, PaletaDeCampo.Ceniza, fuerza, 2, 0.25f);
                        break;
                }
            }
            if (!v.Ruedas && v.Previo <= 0f && SonidoDeCampo.Lazo(OrugaSobre(UltimaSuperficie), v.Posicion, 0.25f + 0.25f * fuerza))
                v.Previo = SonidoDeCampo.SegundosDeLazo;
            rafagas.Agregar(2.2f);
            ContarDisparo();
        }

        public static SfxKind OrugaSobre(SuperficieDeCampo s) =>
            s == SuperficieDeCampo.Barro || s == SuperficieDeCampo.Agua || s == SuperficieDeCampo.Tierra
            || s == SuperficieDeCampo.Arena || s == SuperficieDeCampo.Pasto ? SfxKind.OrugaBarro : SfxKind.OrugaAsfalto;

        void Polvo(VehiculoSeguido v, Vector3 punto, Vector3 hacia, Color color, float fuerza, int cuantas, float alfa)
        {
            int n = AzarDeCampo.Cantidad(Mathf.CeilToInt(cuantas * (0.5f + fuerza)), Intensidad);
            var rig = SP.CameraSystem.CameraRig.Instance;
            float velo = rig != null && rig.Mode == SP.CameraSystem.ControlMode.Rts ? 0.7f : 1f;   // desde arriba la cinta de polvo pesa mas
            for (int i = 0; i < n; i++)
                polvo.Emitir(punto + azar.Disco(0.45f), hacia * 0.5f + Vector3.up * azar.Entre(0.3f, 0.6f + fuerza),
                    azar.Matiz(color, 0.12f, alfa * velo * azar.Entre(0.6f, 1f)), azar.Entre(0.5f, 0.9f) + fuerza * 0.5f, azar.Entre(1.1f, 2.2f));
            if (n > 0 && alfa >= 0.4f && v.Rapidez >= VelocidadDePolvoAlto) v.Reloj = SegundosDelatado;
        }

        void Terrones(Vector3 punto, Vector3 hacia, Color color, float fuerza, int cuantos)
        {
            int n = AzarDeCampo.Cantidad(Mathf.CeilToInt(cuantos * (0.4f + fuerza)), Intensidad);
            for (int i = 0; i < n; i++)
                terrones.Emitir(punto + azar.Disco(0.25f), hacia * azar.Entre(0.6f, 1.4f) + Vector3.up * azar.Entre(1.2f, 2.5f + fuerza * 2f),
                    azar.Matiz(color, 0.25f, 1f), azar.Entre(0.07f, 0.2f), azar.Entre(0.5f, 0.9f));
        }

        void Gotas(Vector3 punto, Vector3 hacia, Color color, float fuerza, int cuantas)
        {
            int n = AzarDeCampo.Cantidad(Mathf.CeilToInt(cuantas * (0.4f + fuerza)), Intensidad);
            for (int i = 0; i < n; i++)
                gotas.Emitir(punto + azar.Disco(0.3f), hacia * azar.Entre(0.5f, 1.3f) + Vector3.up * azar.Entre(1.5f, 2.5f + fuerza * 3f),
                    azar.Matiz(color, 0.15f, 0.75f), azar.Entre(0.05f, 0.1f), azar.Entre(0.4f, 0.8f));
        }
    }
}
