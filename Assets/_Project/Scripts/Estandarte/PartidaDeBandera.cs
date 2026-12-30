using System;
using System.Collections.Generic;
using UnityEngine;
using SP.Combat;

namespace SP.Estandarte
{
    // CAPTURA LA BANDERA clasica: reglas puras (sin escena ni Time). Cada bando tiene un estandarte que el rival roba,
    // transporta, suelta al caer y entrega en su propia base (solo si el propio esta en casa). Se juega por rondas.
    public static class ReglasDeBandera
    {
        public const float RadioDeToque = 2.2f, RadioDeBase = 4f, AlturaDeToque = 3f;
        // Con un vehiculo encima nadie llega a pisarla: se toca desde el costado del vehiculo.
        public const float RadioTapada = 5.5f;
        public const float SegundosDeRetorno = 20f, SegundosDeIntermedio = 6f, SegundosDeMuerteSubita = 120f;
        public const float FactorDePortador = 0.85f;
        public const int PremioTomar = 10, PremioDevolver = 20, PremioCapturar = 80, PremioRonda = 100;
        public const int TropaPorBando = 6;
        public static TeamId Rival(TeamId b) => b == TeamId.Player ? TeamId.Enemy : TeamId.Player;
    }

    public enum EstadoDeEstandarte { EnBase, Llevado, Tirado }
    public enum FaseDeBandera { EnJuego, MuerteSubita, Intermedio, Terminada }
    public enum MotivoDeRonda { Capturas, Tiempo, MuerteSubita, Desempate }

    public sealed class Estandarte
    {
        public TeamId Dueno;
        public Vector3 Casa, Posicion;
        public EstadoDeEstandarte Estado;
        public int PortadorId;        // 0 = nadie
        public float RelojTirado;     // segundos que faltan para volver solo
        public bool Tapado;           // hay un vehiculo encima (lo avisa el director)
        public float RadioDeToque => Tapado ? ReglasDeBandera.RadioTapada : ReglasDeBandera.RadioDeToque;
        public float RadioDeEntrega => Tapado ? Mathf.Max(ReglasDeBandera.RadioTapada, ReglasDeBandera.RadioDeBase) : ReglasDeBandera.RadioDeBase;
    }

    public struct Participante
    {
        public int Id;
        public TeamId Bando;
        public Vector3 Posicion;
        public bool Apto;             // vivo y a pie (montado no puede llevar)
    }

    public sealed class PartidaDeBandera
    {
        public readonly int CapturasPorRonda, RondasParaGanar;
        public readonly float SegundosDeRonda;
        readonly Estandarte[] estandartes = new Estandarte[2];
        readonly int[] capturas = new int[2], rondas = new int[2], tomas = new int[2], bajas = new int[2], capturasTotales = new int[2], devoluciones = new int[2];
        float intermedio;

        public FaseDeBandera Fase { get; private set; }
        public float Restante { get; private set; }
        public int Ronda { get; private set; } = 1;
        public TeamId Ganador { get; private set; }
        public TeamId VentajaEnEmpate { get; set; }       // quien gana un empate total en la ronda 1; se sortea al armar la partida

        public event Action<TeamId, int> Tomada;          // estandarte robado (dueno), id del portador
        public event Action<TeamId, Vector3> Soltada;
        public event Action<TeamId, int> Devuelta;        // id de quien la devolvio; 0 = sola
        public event Action<TeamId, int> Capturada;       // bando que anota, id del portador
        public event Action<TeamId, MotivoDeRonda> RondaGanada;
        public event Action RondaEmpieza;
        public event Action<TeamId> Terminada;

        public PartidaDeBandera(Vector3 casaPropia, Vector3 casaEnemiga, int capturasPorRonda = 3, int rondasParaGanar = 2, float segundosDeRonda = 360f)
        {
            CapturasPorRonda = Mathf.Max(1, capturasPorRonda);
            RondasParaGanar = Mathf.Max(1, rondasParaGanar);
            SegundosDeRonda = Mathf.Max(1f, segundosDeRonda);
            estandartes[(int)TeamId.Player] = new Estandarte { Dueno = TeamId.Player, Casa = casaPropia };
            estandartes[(int)TeamId.Enemy] = new Estandarte { Dueno = TeamId.Enemy, Casa = casaEnemiga };
            EmpezarRonda();
        }

        public Estandarte De(TeamId bando) => estandartes[(int)bando];
        public int Capturas(TeamId b) => capturas[(int)b];
        public int CapturasTotales(TeamId b) => capturasTotales[(int)b];
        public int Rondas(TeamId b) => rondas[(int)b];
        public int Tomas(TeamId b) => tomas[(int)b];
        public int Devoluciones(TeamId b) => devoluciones[(int)b];
        public void RegistrarBaja(TeamId autor) { if (Fase != FaseDeBandera.Intermedio && Fase != FaseDeBandera.Terminada) bajas[(int)autor]++; }

        // Estandarte que lleva este soldado, o null.
        public Estandarte Llevado(int id)
        {
            if (id == 0) return null;
            foreach (var e in estandartes) if (e.Estado == EstadoDeEstandarte.Llevado && e.PortadorId == id) return e;
            return null;
        }

        // ------------------------------------------------------------ en red
        // 'red' traduce el Id local de un soldado a su numero en la partida y 'local' al reves (0 = nadie).
        public void Escribir(System.IO.BinaryWriter w, Func<int, int> red)
        {
            foreach (var e in estandartes)
            {
                w.Write((byte)e.Estado); w.Write(e.Posicion.x); w.Write(e.Posicion.y); w.Write(e.Posicion.z);
                w.Write((ushort)(e.PortadorId != 0 ? red(e.PortadorId) : 0)); w.Write(Mathf.Ceil(e.RelojTirado * 5f) / 5f);
            }
            for (int i = 0; i < 2; i++) { w.Write((byte)capturas[i]); w.Write((byte)rondas[i]); w.Write((byte)tomas[i]); w.Write((ushort)bajas[i]); w.Write((byte)capturasTotales[i]); w.Write((byte)devoluciones[i]); }
            w.Write((byte)Fase); w.Write(Mathf.Ceil(Restante * 5f) / 5f); w.Write((byte)Ronda); w.Write((byte)Ganador);
        }

        public void Leer(System.IO.BinaryReader r, Func<int, int> local)
        {
            foreach (var e in estandartes)
            {
                e.Estado = (EstadoDeEstandarte)r.ReadByte(); e.Posicion = new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());
                int n = r.ReadUInt16(); e.PortadorId = n != 0 ? local(n) : 0; e.RelojTirado = r.ReadSingle();
            }
            for (int i = 0; i < 2; i++) { capturas[i] = r.ReadByte(); rondas[i] = r.ReadByte(); tomas[i] = r.ReadByte(); bajas[i] = r.ReadUInt16(); capturasTotales[i] = r.ReadByte(); devoluciones[i] = r.ReadByte(); }
            Fase = (FaseDeBandera)r.ReadByte(); Restante = r.ReadSingle(); Ronda = r.ReadByte(); Ganador = (TeamId)r.ReadByte();
        }

        void EmpezarRonda()
        {
            foreach (var e in estandartes) ACasa(e);
            for (int i = 0; i < 2; i++) capturas[i] = tomas[i] = bajas[i] = 0;
            Fase = FaseDeBandera.EnJuego;
            Restante = SegundosDeRonda;
        }

        static void ACasa(Estandarte e) { e.Estado = EstadoDeEstandarte.EnBase; e.Posicion = e.Casa; e.PortadorId = 0; e.RelojTirado = 0f; }

        public void Tick(float dt, IReadOnlyList<Participante> gente)
        {
            if (Fase == FaseDeBandera.Terminada || dt <= 0f) return;
            if (Fase == FaseDeBandera.Intermedio)
            {
                intermedio -= dt;
                if (intermedio > 0f) return;
                Ronda++;
                EmpezarRonda();
                RondaEmpieza?.Invoke();
                return;
            }
            Seguir(dt, gente);
            Tocar(gente);
            Entregar();
            if (Fase != FaseDeBandera.EnJuego && Fase != FaseDeBandera.MuerteSubita) return;
            Restante = Mathf.Max(0f, Restante - dt);
            if (Restante > 0f) return;
            int p = capturas[(int)TeamId.Player], e_ = capturas[(int)TeamId.Enemy];
            if (p != e_) CerrarRonda(p > e_ ? TeamId.Player : TeamId.Enemy, MotivoDeRonda.Tiempo);
            else if (Fase == FaseDeBandera.EnJuego) { Fase = FaseDeBandera.MuerteSubita; Restante = ReglasDeBandera.SegundosDeMuerteSubita; }
            else CerrarRonda(Desempate(), MotivoDeRonda.Desempate);
        }

        // Sin capturas ni en muerte subita: mas robos, despues mas bajas; empate total, el sorteado y despues alterna por ronda.
        TeamId Desempate()
        {
            int a = (int)TeamId.Player, b = (int)TeamId.Enemy;
            if (tomas[a] != tomas[b]) return tomas[a] > tomas[b] ? TeamId.Player : TeamId.Enemy;
            if (bajas[a] != bajas[b]) return bajas[a] > bajas[b] ? TeamId.Player : TeamId.Enemy;
            return Ronda % 2 == 1 ? VentajaEnEmpate : ReglasDeBandera.Rival(VentajaEnEmpate);
        }

        // El llevado sigue a su portador; si cayo o se monto, queda tirado donde estaba. El tirado vuelve solo.
        void Seguir(float dt, IReadOnlyList<Participante> gente)
        {
            foreach (var e in estandartes)
            {
                if (e.Estado == EstadoDeEstandarte.Llevado)
                {
                    bool sigue = false;
                    for (int i = 0; i < gente.Count; i++)
                        if (gente[i].Id == e.PortadorId)
                        {
                            if (gente[i].Apto) { sigue = true; e.Posicion = gente[i].Posicion; }
                            break;
                        }
                    if (!sigue)
                    {
                        e.Estado = EstadoDeEstandarte.Tirado;
                        e.PortadorId = 0;
                        e.RelojTirado = ReglasDeBandera.SegundosDeRetorno;
                        Soltada?.Invoke(e.Dueno, e.Posicion);
                    }
                }
                else if (e.Estado == EstadoDeEstandarte.Tirado && (e.RelojTirado -= dt) <= 0f)
                {
                    ACasa(e);
                    Devuelta?.Invoke(e.Dueno, 0);
                }
            }
        }

        public static bool Toca(Vector3 quien, Vector3 punto, float radio)
        {
            var d = quien - punto;
            if (Mathf.Abs(d.y) > ReglasDeBandera.AlturaDeToque) return false;
            return d.x * d.x + d.z * d.z <= radio * radio;
        }

        // Primero las devoluciones (el defensor gana el empate) y despues los robos.
        void Tocar(IReadOnlyList<Participante> gente)
        {
            foreach (var e in estandartes)
            {
                if (e.Estado != EstadoDeEstandarte.Tirado) continue;
                for (int i = 0; i < gente.Count; i++)
                {
                    var g = gente[i];
                    if (!g.Apto || g.Bando != e.Dueno || !Toca(g.Posicion, e.Posicion, e.RadioDeToque)) continue;
                    ACasa(e);
                    devoluciones[(int)g.Bando]++;
                    Devuelta?.Invoke(e.Dueno, g.Id);
                    break;
                }
            }
            foreach (var e in estandartes)
            {
                if (e.Estado == EstadoDeEstandarte.Llevado) continue;
                for (int i = 0; i < gente.Count; i++)
                {
                    var g = gente[i];
                    if (!g.Apto || g.Bando == e.Dueno || Llevado(g.Id) != null || !Toca(g.Posicion, e.Posicion, e.RadioDeToque)) continue;
                    e.Estado = EstadoDeEstandarte.Llevado;
                    e.PortadorId = g.Id;
                    e.Posicion = g.Posicion;
                    tomas[(int)g.Bando]++;
                    Tomada?.Invoke(e.Dueno, g.Id);
                    break;
                }
            }
        }

        // Se anota al llegar a la base propia con la bandera ajena, y solo con la propia en casa.
        void Entregar()
        {
            foreach (var e in estandartes)
            {
                if (e.Estado != EstadoDeEstandarte.Llevado || (Fase != FaseDeBandera.EnJuego && Fase != FaseDeBandera.MuerteSubita)) continue;
                var quien = ReglasDeBandera.Rival(e.Dueno);
                var propio = De(quien);
                if (propio.Estado != EstadoDeEstandarte.EnBase || !Toca(e.Posicion, propio.Casa, propio.RadioDeEntrega)) continue;
                int portador = e.PortadorId;
                ACasa(e);
                capturas[(int)quien]++;
                capturasTotales[(int)quien]++;
                Capturada?.Invoke(quien, portador);
                if (Fase == FaseDeBandera.MuerteSubita) CerrarRonda(quien, MotivoDeRonda.MuerteSubita);
                else if (capturas[(int)quien] >= CapturasPorRonda) CerrarRonda(quien, MotivoDeRonda.Capturas);
            }
        }

        void CerrarRonda(TeamId ganador, MotivoDeRonda motivo)
        {
            rondas[(int)ganador]++;
            foreach (var e in estandartes) ACasa(e);
            bool fin = rondas[(int)ganador] >= RondasParaGanar;
            Fase = fin ? FaseDeBandera.Terminada : FaseDeBandera.Intermedio;
            intermedio = ReglasDeBandera.SegundosDeIntermedio;
            Ganador = ganador;
            RondaGanada?.Invoke(ganador, motivo);
            if (fin) Terminada?.Invoke(ganador);
        }
    }
}
