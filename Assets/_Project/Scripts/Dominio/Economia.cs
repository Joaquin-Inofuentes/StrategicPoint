using System;
using SP.Combat;
using SP.Core;

namespace SP.Dominio
{
    // DOMINIO (7.H): creditos de los dos bandos. Logica pura: se engancha a un Marcador (de ahi salen las
    // banderas y los premios por capturar/neutralizar) y avanza con Tick(dt).
    public sealed class Economia
    {
        public const int CreditosIniciales = 200;
        public const float SegundosPorIngreso = 5f;
        public const int IngresoBase = 10, IngresoPorBandera = 8, ExtraPorCentral = 4;
        public const int PremioInfanteria = 5, PremioEspecial = 15, PremioVehiculo = 40;
        public const int PremioCapturar = 50, PremioNeutralizar = 20;
        public const float AjusteDeDificultad = 0.2f;

        readonly Marcador marcador;
        readonly double[] creditos = { CreditosIniciales, CreditosIniciales };
        readonly double[] ingresado = new double[2];
        readonly int[] gastado = new int[2];
        readonly double factorEnemigo;
        double reloj;

        // factorIngresoEnemigo: solo escala el ingreso periodico del comandante enemigo (ver FactorDeIngreso).
        public Economia(Marcador marcador, float factorIngresoEnemigo = 1f)
        {
            this.marcador = marcador ?? throw new ArgumentNullException(nameof(marcador));
            factorEnemigo = Math.Round(factorIngresoEnemigo, 4);   // 0.8f exacto, sin el error de float
            marcador.Capturada += (b, bando) => Sumar(bando, PremioCapturar);
            marcador.Neutralizada += (b, bando) => Sumar(bando, PremioNeutralizar);
        }

        public static float FactorDeIngreso(NivelDificultad d)
            => d == NivelDificultad.Facil ? 1f - AjusteDeDificultad : d == NivelDificultad.Dificil ? 1f + AjusteDeDificultad : 1f;

        // Ayudas al rival en una partida real (DesafioDeDominio). En cero, las reglas de siempre.
        public int ApoyoEnemigo { get; set; }
        public int BonoEnemigoPorDesventaja { get; set; }
        public int BonoJugadorPorDesventaja { get; set; }

        public void Subsidiar(TeamId bando, int monto) => creditos[(int)bando] += monto;

        public event Action<TeamId, int> IngresoCobrado;   // ingreso periodico (no los premios)

        public int Creditos(TeamId bando) => (int)Math.Floor(creditos[(int)bando] + 1e-6);
        public int TotalIngresado(TeamId bando) => (int)Math.Floor(ingresado[(int)bando] + 1e-6);   // sin los iniciales
        public int TotalGastado(TeamId bando) => gastado[(int)bando];

        public float IngresoPorCiclo(TeamId bando)
        {
            int n = IngresoBase + IngresoPorBandera * marcador.BanderasDe(bando);
            if (marcador.Banderas[ReglasDeDominio.BanderaC].Dueno == bando) n += ExtraPorCentral;
            if (bando != TeamId.Enemy) return n + BonoJugadorPorDesventaja * Math.Max(0, marcador.BanderasDe(TeamId.Enemy) - marcador.BanderasDe(TeamId.Player));
            int desventaja = Math.Max(0, marcador.BanderasDe(TeamId.Player) - marcador.BanderasDe(TeamId.Enemy));
            return (float)(n * factorEnemigo) + ApoyoEnemigo + BonoEnemigoPorDesventaja * desventaja;
        }

        public void Tick(float dt)
        {
            if (marcador.Fase == FaseDePartida.Terminada || dt <= 0f) return;
            reloj += dt;
            while (reloj >= SegundosPorIngreso - 1e-4)
            {
                reloj -= SegundosPorIngreso;
                for (int i = 0; i < 2; i++)
                {
                    var bando = (TeamId)i;
                    float monto = IngresoPorCiclo(bando);
                    int antes = Creditos(bando);
                    Sumar(bando, monto);
                    IngresoCobrado?.Invoke(bando, Creditos(bando) - antes);
                }
            }
        }

        public void PremiarBaja(TeamId quienElimino, TipoDeBaja tipo)
            => Sumar(quienElimino, tipo == TipoDeBaja.Vehiculo ? PremioVehiculo : tipo == TipoDeBaja.Especial ? PremioEspecial : PremioInfanteria);

        // Valida y, si todo esta bien, cobra. El conteo lo arma quien llama (unidades vivas + en camino).
        public ResultadoDeCompra Comprar(TeamId bando, TipoDeCompra tipo, ConteoDeTropa tropa)
        {
            var r = CatalogoDeUnidades.Validar(tipo, bando, Creditos(bando), tropa, marcador.BanderasDe(bando));
            if (r != ResultadoDeCompra.Ok) return r;
            int costo = CatalogoDeUnidades.Item(tipo).Costo;
            creditos[(int)bando] -= costo;
            gastado[(int)bando] += costo;
            return r;
        }

        // Para una entrega que no se pudo hacer.
        public void Reembolsar(TeamId bando, TipoDeCompra tipo)
        {
            int costo = CatalogoDeUnidades.Item(tipo).Costo;
            creditos[(int)bando] += costo;
            gastado[(int)bando] -= costo;
        }

        // En red: creditos de los dos y ayuda al jugador (entra en el ingreso que muestra el HUD).
        public void Escribir(System.IO.BinaryWriter w)
        {
            for (int i = 0; i < 2; i++) { w.Write((float)creditos[i]); w.Write((float)ingresado[i]); w.Write(gastado[i]); }
            w.Write((short)BonoJugadorPorDesventaja);
        }

        public void Leer(System.IO.BinaryReader r)
        {
            for (int i = 0; i < 2; i++) { creditos[i] = r.ReadSingle(); ingresado[i] = r.ReadSingle(); gastado[i] = r.ReadInt32(); }
            BonoJugadorPorDesventaja = r.ReadInt16();
        }

        void Sumar(TeamId bando, double monto)
        {
            creditos[(int)bando] += monto;
            ingresado[(int)bando] += monto;
        }
    }

    // Sin unidades vivas, el jugador recibe un Fusilero gratis a los 8 s: la partida nunca queda trabada.
    public sealed class RescateDeFusilero
    {
        public const float Segundos = 8f;
        float sinTropa;

        public float Restante => Math.Max(0f, Segundos - sinTropa);

        // unidadesVivas incluye las que ya estan en camino. Devuelve true el cuadro en que toca entregarlo.
        public bool Tick(float dt, int unidadesVivas)
        {
            if (unidadesVivas > 0) { sinTropa = 0f; return false; }
            sinTropa += dt;
            if (sinTropa < Segundos - 1e-4f) return false;
            sinTropa = 0f;
            return true;
        }
    }
}
