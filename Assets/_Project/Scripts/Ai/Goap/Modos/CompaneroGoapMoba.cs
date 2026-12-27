using UnityEngine;
using SP.Core;
using SP.Moba;

namespace SP.Ai.Goap
{
    // Adaptador GOAP para los compañeros del MOBA (los cuatro bots del bando del jugador). No reemplaza a BotMoba: solo
    // toma el turno para SOCORRER a un aliado atacado por un heroe (reunirse y pegarle al agresor), que el bot no hace.
    // Cualquier otra cosa (carril, selva, torres, retirada) la sigue decidiendo BotMoba.
    public sealed class CompaneroGoapMoba : IConductaDeBot
    {
        public const float RadioDeAuxilio = 40f, RadioDePelea = 9f, VidaMinima = 0.45f;

        const ulong AliadoEnApuros = 1UL << 0, JuntoAlAliado = 1UL << 1, AliadoASalvo = 1UL << 2;
        static readonly AccionGoap[] acciones =
        {
            new AccionGoap("Reunirse", 2f).Requiere(AliadoEnApuros).Requiere(JuntoAlAliado, false).Produce(JuntoAlAliado),
            new AccionGoap("Socorrer", 1f).Requiere(AliadoEnApuros).Requiere(JuntoAlAliado).Produce(AliadoASalvo),
        };
        static readonly MetaGoap meta = new MetaGoap("Auxiliar", AliadoASalvo, AliadoASalvo);

        readonly UnidadHeroe yo;
        readonly Planificador plan = new Planificador(16);
        ulong hechosPlaneados = ulong.MaxValue;
        public int Planes { get; private set; }
        public int LargoDelPlan => plan.LargoDelPlan;

        public CompaneroGoapMoba(UnidadHeroe h) => yo = h;

        // Los compañeros del jugador; devuelve cuantos quedaron con adaptador (0 con GOAP apagado).
        public static int Activar(SimMoba sim, UnidadHeroe jugador)
        {
            if (sim == null || jugador == null || !InterruptorGoap.Activo) return 0;
            int n = 0;
            for (int i = 0; i < sim.Heroes.Count && n < ActivadorGoap.Tope; i++)
            {
                var h = sim.Heroes[i];
                if (h == jugador || h.Bando != jugador.Bando || h.Bot == null) continue;
                h.Bot.Conducta = new CompaneroGoapMoba(h);
                n++;
            }
            if (n > 0) GameLog.Line($"[GOAP] modo moba: {n} compañeros con adaptador");
            return n;
        }

        public bool Pensar(SimMoba s)
        {
            if (yo.Fraccion < VidaMinima || yo.Regresando > 0f) return Soltar();
            UnidadHeroe aliado = null, agresor = null;
            float mejor = RadioDeAuxilio;
            for (int i = 0; i < s.Heroes.Count; i++)
            {
                var a = s.Heroes[i];
                if (a == yo || !a.Viva || a.Bando != yo.Bando || s.Tiempo - a.UltimoDano > 2f) continue;
                float d = Vector2.Distance(yo.Pos, a.Pos);
                if (d >= mejor) continue;
                for (int j = 0; j < s.Heroes.Count; j++)
                {
                    var e = s.Heroes[j];
                    if (!e.Viva || e.Bando == yo.Bando || Vector2.Distance(e.Pos, a.Pos) > RadioDePelea) continue;
                    aliado = a; agresor = e; mejor = d;
                    break;
                }
            }
            // No se mete bajo una torre enemiga.
            if (aliado == null || BajoTorre(s, agresor.Pos)) return Soltar();

            ulong hechos = AliadoEnApuros;
            if (Vector2.Distance(yo.Pos, agresor.Pos) <= yo.Alcance + 4f) hechos |= JuntoAlAliado;
            if (hechos != hechosPlaneados)
            {
                plan.Empezar(hechos, meta, acciones);
                plan.Avanzar(16);
                if (plan.Estado != Busqueda.Exito) return Soltar();
                hechosPlaneados = hechos;
                Planes++;
                if (Planes == 1 || Planes % 25 == 0)
                    GameLog.Line($"[GOAP] modo moba: {yo.Nombre} Auxiliar a {aliado.Nombre} = {Describir()} (plan {Planes})");
            }
            yo.Bot.Estado = "auxilio";
            if (plan.AccionDelPlan(0) == 0) s.OrdenAvanzar(yo, aliado.Pos);
            else s.OrdenAtacar(yo, agresor);
            return true;
        }

        bool Soltar() { hechosPlaneados = ulong.MaxValue; return false; }

        string Describir()
        {
            var t = acciones[plan.AccionDelPlan(0)].Nombre;
            for (int i = 1; i < plan.LargoDelPlan; i++) t += ">" + acciones[plan.AccionDelPlan(i)].Nombre;
            return t;
        }

        bool BajoTorre(SimMoba s, Vector2 p)
        {
            for (int i = 0; i < s.Unidades.Count; i++)
            {
                var u = s.Unidades[i];
                if (u.Viva && u.Tipo == SP.Moba.TipoDeUnidad.Torre && u.Bando != yo.Bando && Vector2.Distance(u.Pos, p) < u.Alcance) return true;
            }
            return false;
        }
    }
}
