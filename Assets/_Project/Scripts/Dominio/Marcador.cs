using System;
using System.Collections.Generic;
using System.IO;
using SP.Combat;

namespace SP.Dominio
{
    // DOMINIO (7.H): reglas de captura y puntaje como logica pura. No usa UnityEngine: el director le pasa la
    // presencia de cada bando en cada bandera y llama a Tick(dt).

    public static class ReglasDeDominio
    {
        public const int CantidadDeBanderas = 5;
        public const int BanderaA = 0, BanderaB = 1, BanderaC = 2, BanderaD = 3, BanderaE = 4;
        public const int ValorNormal = 1, ValorCentral = 2;

        public const float RadioDeCaptura = 7f;
        public const int PresenciaSoldado = 1, PresenciaVehiculo = 2;
        public const float ProgresoMaximo = 100f;
        public const float CapturaPorSegundo = 12.5f;    // por punto de ventaja
        public const int VentajaMaxima = 3;
        public const float RetrocesoPorSegundo = 5f;     // sin nadie adentro, vuelve al estado del dueno

        public const float PuntosPorBanderaTomando = 2f;
        public const float BonoPorBanderaExtra = 0.25f;

        public const int MetaNormal = 2500, MetaCorta = 1200;
        public const float DuracionNormal = 12f * 60f, DuracionCorta = 6f * 60f;
        public const float SegundosDeDominioTotal = 30f;

        // REAGRUPAMIENTO (contra la bola de nieve): con esta desventaja en banderas sostenida, el bando usa el cupo de tropa
        // de BanderasDeCupoAlReagrupar, captura mas rapido y recibe refuerzos (los entrega el director).
        public const int BanderasDeDesventajaParaReagrupar = 2;
        public const float SegundosDeDesventajaParaReagrupar = 20f;
        public const int BanderasDeCupoAlReagrupar = 3;
        public const float CapturaAlReagrupar = 1.5f;
        public const int RefuerzosAlReagrupar = 4;
        public const float SegundosEntreRefuerzosAlReagrupar = 45f;

        public static char Letra(int bandera) => (char)('A' + bandera);

        // M(n) = 1 + 0,25 x (n - 1): mas banderas, mas puntos.
        public static float Multiplicador(int banderasPropias)
            => banderasPropias <= 0 ? 0f : 1f + BonoPorBanderaExtra * (banderasPropias - 1);

        public static TeamId Rival(TeamId bando) => bando == TeamId.Player ? TeamId.Enemy : TeamId.Player;
    }

    public enum FaseDePartida { EnJuego, MuerteSubita, Terminada }
    public enum MotivoDeFin { Ninguno, Meta, Tiempo, DominioTotal, MuerteSubita }

    public sealed class EstadoDeBandera
    {
        internal double progreso;
        internal readonly int[] presencia = new int[2];

        internal EstadoDeBandera(int id, int valor) { Id = id; Valor = valor; }

        public int Id { get; }
        public int Valor { get; }
        public TeamId? Dueno { get; internal set; }          // null = neutral
        // Con dueno: cuanto control le queda (100 = firme). Neutral: cuanto lleva tomado el Aspirante.
        public float Progreso => (float)progreso;
        public TeamId? Aspirante { get; internal set; }      // solo en una bandera neutral con progreso
        public TeamId? Tomando { get; internal set; }        // quien la esta neutralizando o tomando ahora
        public bool Disputada { get; internal set; }         // ambos presentes y ventaja 0: congelada

        public int Presencia(TeamId bando) => presencia[(int)bando];
    }

    public sealed class Marcador
    {
        const double PasoMaximo = 0.05;   // un dt grande se parte para no saltear transiciones
        const double Margen = 1e-6;

        readonly EstadoDeBandera[] banderas;
        readonly double[] puntos = new double[2];
        readonly double[] dominio = new double[2];
        double transcurrido;

        public Marcador(int meta = ReglasDeDominio.MetaNormal, float duracion = ReglasDeDominio.DuracionNormal)
        {
            Meta = meta;
            Duracion = duracion;
            banderas = new EstadoDeBandera[ReglasDeDominio.CantidadDeBanderas];
            for (int i = 0; i < banderas.Length; i++)
                banderas[i] = new EstadoDeBandera(i, i == ReglasDeDominio.BanderaC ? ReglasDeDominio.ValorCentral : ReglasDeDominio.ValorNormal);
        }

        public static Marcador PartidaCorta() => new Marcador(ReglasDeDominio.MetaCorta, ReglasDeDominio.DuracionCorta);

        public int Meta { get; private set; }
        // Cuanto hay que sostener las 5 banderas para ganar por dominio total.
        public float SegundosParaDominioTotal { get; set; } = ReglasDeDominio.SegundosDeDominioTotal;
        public float Duracion { get; private set; }
        public float Transcurrido => (float)transcurrido;
        public float Restante => (float)Math.Max(0.0, Duracion - transcurrido);
        public FaseDePartida Fase { get; private set; }
        public MotivoDeFin Motivo { get; private set; }
        public TeamId? Ganador { get; private set; }
        public IReadOnlyList<EstadoDeBandera> Banderas => banderas;

        public event Action<EstadoDeBandera, TeamId> Neutralizada;   // (bandera, bando que la neutralizo)
        public event Action<EstadoDeBandera, TeamId> Capturada;
        public event Action<TeamId, MotivoDeFin> Terminada;

        public int Puntos(TeamId bando) => (int)Math.Floor(puntos[(int)bando] + Margen);
        public double PuntosExactos(TeamId bando) => puntos[(int)bando];
        public float SegundosDeDominio(TeamId bando) => (float)dominio[(int)bando];

        public int BanderasDe(TeamId bando)
        {
            int n = 0;
            foreach (var b in banderas) if (b.Dueno == bando) n++;
            return n;
        }

        readonly bool[] puedeReagrupar = new bool[2], reagrupando = new bool[2];
        readonly double[] enDesventaja = new double[2];

        public event Action<TeamId, bool> ReagrupamientoCambiado;   // (bando, empieza)

        // Sin habilitar (reglas puras) no pasa nada: lo habilita el director segun la dificultad.
        public void HabilitarReagrupamiento(TeamId bando, bool si)
        {
            puedeReagrupar[(int)bando] = si;
            if (!si) { reagrupando[(int)bando] = false; enDesventaja[(int)bando] = 0; }
        }

        public bool Reagrupando(TeamId bando) => reagrupando[(int)bando];

        // Banderas que cuentan para el cupo de tropa y de vehiculos.
        public int BanderasDeCupo(TeamId bando)
            => reagrupando[(int)bando] ? Math.Max(BanderasDe(bando), ReglasDeDominio.BanderasDeCupoAlReagrupar) : BanderasDe(bando);

        void RevisarReagrupamiento(double dt)
        {
            for (int i = 0; i < 2; i++)
            {
                if (!puedeReagrupar[i]) continue;
                var bando = (TeamId)i;
                int desventaja = BanderasDe(ReglasDeDominio.Rival(bando)) - BanderasDe(bando);
                if (reagrupando[i])
                {
                    if (desventaja >= ReglasDeDominio.BanderasDeDesventajaParaReagrupar) continue;
                    reagrupando[i] = false;
                    enDesventaja[i] = 0;
                    ReagrupamientoCambiado?.Invoke(bando, false);
                    continue;
                }
                enDesventaja[i] = desventaja >= ReglasDeDominio.BanderasDeDesventajaParaReagrupar ? enDesventaja[i] + dt : 0;
                if (enDesventaja[i] < ReglasDeDominio.SegundosDeDesventajaParaReagrupar - Margen) continue;
                reagrupando[i] = true;
                ReagrupamientoCambiado?.Invoke(bando, true);
            }
        }

        public float PuntosPorSegundo(TeamId bando)
        {
            int propias = 0, tomando = 0, suma = 0;
            foreach (var b in banderas)
            {
                if (b.Tomando == bando) tomando++;
                if (b.Dueno != bando) continue;
                propias++;
                suma += b.Valor * (b.Presencia(bando) > 0 ? 2 : 1);   // permanecer duplica
            }
            return ReglasDeDominio.Multiplicador(propias) * suma + ReglasDeDominio.PuntosPorBanderaTomando * tomando;
        }

        // Presencia ya sumada (soldado = 1, vehiculo = 2). Queda vigente hasta la proxima llamada.
        public void FijarPresencia(int bandera, int jugador, int enemigo)
        {
            var b = banderas[bandera];
            b.presencia[(int)TeamId.Player] = Math.Max(0, jugador);
            b.presencia[(int)TeamId.Enemy] = Math.Max(0, enemigo);
        }

        // Para armar escenarios (pruebas, inicio con banderas ya repartidas): no emite eventos ni premios.
        public void FijarDueno(int bandera, TeamId? dueno)
        {
            var b = banderas[bandera];
            b.Dueno = dueno;
            b.progreso = dueno.HasValue ? ReglasDeDominio.ProgresoMaximo : 0f;
            b.Aspirante = null;
            b.Tomando = null;
            b.Disputada = false;
        }

        public void Tick(float dt)
        {
            double resta = dt;
            while (resta > 1e-9 && Fase != FaseDePartida.Terminada)
            {
                double paso = Math.Min(resta, PasoMaximo);
                resta -= paso;
                Paso(paso);
            }
        }

        void Paso(double dt)
        {
            transcurrido += dt;
            foreach (var b in banderas)
            {
                AvanzarCaptura(b, dt);
                if (Fase == FaseDePartida.Terminada) return;   // muerte subita resuelta por esta captura
            }
            // Las dos tasas se calculan antes de sumar: mismo instante para los dos bandos.
            puntos[0] += PuntosPorSegundo(TeamId.Player) * dt;
            puntos[1] += PuntosPorSegundo(TeamId.Enemy) * dt;
            RevisarFin(dt);
            if (Fase != FaseDePartida.Terminada) RevisarReagrupamiento(dt);
        }

        void AvanzarCaptura(EstadoDeBandera b, double dt)
        {
            int jugador = b.presencia[(int)TeamId.Player], enemigo = b.presencia[(int)TeamId.Enemy];
            int ventaja = jugador - enemigo;
            b.Disputada = ventaja == 0 && jugador > 0;
            b.Tomando = null;

            if (jugador == 0 && enemigo == 0)
            {
                double vuelta = ReglasDeDominio.RetrocesoPorSegundo * dt;
                if (b.Dueno.HasValue) b.progreso = Math.Min(ReglasDeDominio.ProgresoMaximo, b.progreso + vuelta);
                else
                {
                    b.progreso = Math.Max(0.0, b.progreso - vuelta);
                    if (b.progreso <= Margen) { b.progreso = 0; b.Aspirante = null; }
                }
                return;
            }
            if (ventaja == 0) return;

            var bando = ventaja > 0 ? TeamId.Player : TeamId.Enemy;
            double avance = ReglasDeDominio.CapturaPorSegundo * Math.Min(ReglasDeDominio.VentajaMaxima, Math.Abs(ventaja)) * dt;
            if (reagrupando[(int)bando]) avance *= ReglasDeDominio.CapturaAlReagrupar;

            if (b.Dueno == bando)
            {
                b.progreso = Math.Min(ReglasDeDominio.ProgresoMaximo, b.progreso + avance);
                return;
            }

            b.Tomando = bando;
            if (b.Dueno.HasValue)   // primero neutralizar: 100 -> 0
            {
                b.progreso -= avance;
                if (b.progreso > Margen) return;
                avance = Math.Max(0.0, -b.progreso);
                b.progreso = 0;
                b.Dueno = null;
                Neutralizada?.Invoke(b, bando);
            }
            else if (b.Aspirante.HasValue && b.Aspirante != bando)   // borrar lo que habia avanzado el otro
            {
                b.progreso -= avance;
                if (b.progreso > Margen) return;
                avance = Math.Max(0.0, -b.progreso);
                b.progreso = 0;
            }

            b.Aspirante = bando;
            b.progreso += avance;
            if (b.progreso < ReglasDeDominio.ProgresoMaximo - Margen) return;

            b.progreso = ReglasDeDominio.ProgresoMaximo;
            b.Dueno = bando;
            b.Aspirante = null;
            b.Tomando = null;
            bool subita = Fase == FaseDePartida.MuerteSubita;
            Capturada?.Invoke(b, bando);
            if (subita) Terminar(bando, MotivoDeFin.MuerteSubita);
        }

        void RevisarFin(double dt)
        {
            for (int i = 0; i < 2; i++)
            {
                dominio[i] = BanderasDe((TeamId)i) == banderas.Length ? dominio[i] + dt : 0;
                if (dominio[i] >= SegundosParaDominioTotal - Margen) { Terminar((TeamId)i, MotivoDeFin.DominioTotal); return; }
            }
            if (Fase != FaseDePartida.EnJuego) return;

            int j = Puntos(TeamId.Player), e = Puntos(TeamId.Enemy);
            if ((j >= Meta || e >= Meta) && j != e) { Terminar(j > e ? TeamId.Player : TeamId.Enemy, MotivoDeFin.Meta); return; }
            if (transcurrido < Duracion - Margen) return;
            if (j != e) Terminar(j > e ? TeamId.Player : TeamId.Enemy, MotivoDeFin.Tiempo);
            else Fase = FaseDePartida.MuerteSubita;
        }

        // En red: el tablero entero. El que lee avisa lo que cambio con los mismos eventos de siempre (cartel, sonido, HUD).
        public void Escribir(BinaryWriter w)
        {
            w.Write(Meta); w.Write(Duracion); w.Write(SegundosParaDominioTotal); w.Write((float)transcurrido);
            for (int i = 0; i < 2; i++) { w.Write((float)puntos[i]); w.Write((float)dominio[i]); w.Write(reagrupando[i]); }
            foreach (var b in banderas)
            {
                w.Write(Codigo(b.Dueno)); w.Write(Codigo(b.Aspirante)); w.Write(Codigo(b.Tomando)); w.Write(b.Disputada);
                w.Write((float)b.progreso); w.Write((byte)Math.Min(255, b.presencia[0])); w.Write((byte)Math.Min(255, b.presencia[1]));
            }
            w.Write((byte)Fase); w.Write((byte)Motivo); w.Write(Codigo(Ganador));
        }

        public void Leer(BinaryReader r)
        {
            Meta = r.ReadInt32(); Duracion = r.ReadSingle(); SegundosParaDominioTotal = r.ReadSingle(); transcurrido = r.ReadSingle();
            for (int i = 0; i < 2; i++)
            {
                puntos[i] = r.ReadSingle(); dominio[i] = r.ReadSingle();
                bool antes = reagrupando[i]; reagrupando[i] = r.ReadBoolean();
                if (antes != reagrupando[i]) ReagrupamientoCambiado?.Invoke((TeamId)i, reagrupando[i]);
            }
            foreach (var b in banderas)
            {
                var antes = b.Dueno;
                b.Dueno = Bando(r.ReadByte()); b.Aspirante = Bando(r.ReadByte()); b.Tomando = Bando(r.ReadByte()); b.Disputada = r.ReadBoolean();
                b.progreso = r.ReadSingle(); b.presencia[0] = r.ReadByte(); b.presencia[1] = r.ReadByte();
                if (antes == b.Dueno || !leido) continue;
                if (b.Dueno.HasValue) Capturada?.Invoke(b, b.Dueno.Value); else Neutralizada?.Invoke(b, ReglasDeDominio.Rival(antes.Value));
            }
            var fase = (FaseDePartida)r.ReadByte(); Motivo = (MotivoDeFin)r.ReadByte(); Ganador = Bando(r.ReadByte());
            bool termina = fase == FaseDePartida.Terminada && Fase != fase;
            Fase = fase; leido = true;
            if (termina && Ganador.HasValue) Terminada?.Invoke(Ganador.Value, Motivo);
        }

        bool leido;
        public static byte Codigo(TeamId? b) => b.HasValue ? (byte)(1 + (int)b.Value) : (byte)0;
        public static TeamId? Bando(byte c) => c == 0 ? (TeamId?)null : (TeamId)(c - 1);

        void Terminar(TeamId ganador, MotivoDeFin motivo)
        {
            if (Fase == FaseDePartida.Terminada) return;
            Fase = FaseDePartida.Terminada;
            Ganador = ganador;
            Motivo = motivo;
            foreach (var b in banderas) { b.Tomando = null; b.Disputada = false; }
            Terminada?.Invoke(ganador, motivo);
        }
    }
}
