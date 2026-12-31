using UnityEngine;
using UnityEngine.AI;
using SP.Actors;
using SP.Ai;
using SP.Combat;
using SP.Core;
using SP.Player;
using SP.Red;

namespace SP.Zombis
{
    // Tus companeros en Sal Negra: pelean con la IA de la campana y ademas hacen lo que pide el capitulo (auxiliar, ocupar el otro puesto de un puzle,
    // entrar al refugio). Todo con las ordenes de siempre: si vos les das una, manda la tuya hasta que el puzle los necesite.
    public sealed class MandoDeCompaneros : IManejoDeGrupo
    {
        public const float AlcanceDeAuxilio = 35f, PegadoAlCaido = 1.8f, LejosDelGrupo = 30f, Correa = 14f, CorreaEnLaAlarma = 9f, SegundosPerdido = 5f, SegundosTrabado = 6f, ReiterarOrden = 2f, AlcanceDeCamino = 14f;
        static readonly Vector3[] Formacion = { new Vector3(0f, 0f, -2f), new Vector3(-1.6f, 0f, -1.6f), new Vector3(1.6f, 0f, -1.6f), new Vector3(0f, 0f, -3f) };

        readonly NivelZombi n;
        readonly System.Func<ComandoDeJugador> persona;     // teclado o mando de quien juega
        readonly System.Func<SupervivienteZombi, ComandoDeJugador> deOtro;   // lo que pide otra persona en red
        readonly Vector3[] meta = new Vector3[4], marca = new Vector3[4];
        readonly bool[] conMeta = new bool[4], ordenAjena = new bool[4];
        readonly float[] desdeLaOrden = new float[4], perdido = new float[4], trabado = new float[4];

        public MandoDeCompaneros(NivelZombi nivel, System.Func<ComandoDeJugador> persona, System.Func<SupervivienteZombi, ComandoDeJugador> deOtro = null)
        {
            n = nivel; this.persona = persona; this.deOtro = deOtro ?? (_ => default);
        }

        public ComandoDeJugador Comandar(int puesto, BotZombi bot, float dt)
        {
            var s = n.Supervivientes[puesto];
            bool deOtraPersona = SP.Red.CampanaEnRed.EsDeOtroJugador(s.Cuerpo);
            // A quien maneja una persona no le queda nada de cuando era companero (quieto accionando, corriendo sin pelear).
            if (puesto == 0 || deOtraPersona) { s.Cuerpo.Motor.Retenido = false; s.Cuerpo.Brain.Pasivo = false; conMeta[puesto] = false; }
            if (deOtraPersona) return deOtro(s);
            if (puesto == 0)
            {
                if (!s.Dirigido) return persona();
                bot.SinAtajos = true;   // hace de persona: si se traba, se traba (asi se ve por donde no se puede pasar)
                return bot.Comando(dt, true);
            }
            return Companero(puesto, s, dt);
        }

        public void Olvidar() { for (int i = 0; i < 4; i++) { conMeta[i] = ordenAjena[i] = false; perdido[i] = trabado[i] = 0f; } }

        ComandoDeJugador Companero(int i, SupervivienteZombi s, float dt)
        {
            var c = new ComandoDeJugador { Rumbo = s.transform.eulerAngles.y };
            var cerebro = s.Cuerpo.Brain;
            s.Cuerpo.Motor.Retenido = false; cerebro.Pasivo = false;
            // Agarrado, el companero forcejea a ritmo de persona; si justo lo maneja la persona, valen las pulsaciones de ella.
            c.Pulsos = cerebro.IsPossessedByPlayer ? MandoDeForcejeo.Cuenta : s.PulsosDeBot;
            if (!s.EnPie || s.AgarradoPor != null || cerebro.IsPossessedByPlayer) { conMeta[i] = false; return c; }
            desdeLaOrden[i] += dt;
            var pos = s.transform.position;

            var caido = n.CaidoMasCercano(s);
            if (caido != null && MeToca(s, caido) && !EnemigoEncima(pos, 3.5f))
            {
                if (Plano(caido.transform.position, pos) > PegadoAlCaido) Ir(i, s, caido.transform.position, dt); else Usar(ref c, s, caido.transform.position);
                return c;
            }
            if (n.ObjetivoDeAyudante(s, out var puesto, out float radio, out var mira))
            {
                if (Plano(puesto, pos) > Mathf.Max(radio, 0.5f)) Ir(i, s, puesto, dt); else if (!EnemigoEncima(pos, 2f)) Usar(ref c, s, mira);
                return c;
            }
            if (n.HayQueRefugiarse)
            {
                if (!n.EnElRefugio(pos)) Ir(i, s, n.LugarEnElRefugio(i), dt);
                else { conMeta[i] = false; s.Cuerpo.Motor.Retenido = true; }   // adentro se queda y cubre la entrada
                return c;
            }
            Seguir(i, s, dt);
            return c;
        }

        bool MeToca(SupervivienteZombi s, SupervivienteZombi caido)
        {
            float mia = Plano(s.transform.position, caido.transform.position);
            if (mia > AlcanceDeAuxilio || n.LoAtiendeOtro(caido, s)) return false;
            for (int k = 1; k < 4; k++)
            {
                var o = n.Supervivientes[k];
                if (o == s || !o.EnPie || o.AgarradoPor != null) continue;
                float suya = Plano(o.transform.position, caido.transform.position);
                if (suya < mia - 0.05f || (suya < mia + 0.05f && k < s.Jugador)) return false;   // empatados va el primero
            }
            return true;
        }

        void Usar(ref ComandoDeJugador c, SupervivienteZombi s, Vector3 mira)
        {
            var v = mira - s.transform.position; v.y = 0f;
            if (v.sqrMagnitude > 0.01f) { s.transform.rotation = Quaternion.LookRotation(v); c.Rumbo = s.transform.eulerAngles.y; }
            s.Cuerpo.Motor.Retenido = true;   // quieto mientras acciona; sigue tirando
            c.Usar = true;
        }

        void Ir(int i, SupervivienteZombi s, Vector3 adonde, float dt)
        {
            ordenAjena[i] = false;
            s.Cuerpo.Brain.Pasivo = true;     // no se distrae persiguiendo: tira de camino
            TirarDeCamino(s);
            Destrabar(i, s, adonde, dt);
            if (conMeta[i] && (adonde - meta[i]).sqrMagnitude < 0.25f && desdeLaOrden[i] < ReiterarOrden) return;
            conMeta[i] = true; meta[i] = adonde; desdeLaOrden[i] = 0f;
            s.Cuerpo.Brain.IssueMoveOrder(adonde);
        }

        static void TirarDeCamino(SupervivienteZombi s)
        {
            var pos = s.transform.position;
            var e = ActorRegistry.FindNearestEnemyInRange(pos, TeamId.Player, AlcanceDeCamino);
            if (e == null || s.Cargando) return;
            var ojos = pos + Vector3.up * SupervivienteZombi.AlturaDeOjos;
            var hacia = e.transform.position + Vector3.up * 0.2f - ojos;
            if (Vision.Libre(ojos, ojos + hacia)) s.Cuerpo.Weapon.TryFire(ojos, hacia.normalized, 2f, ojos + hacia.normalized * 0.4f);
        }

        // El puzle lo necesita y una esquina no lo deja llegar: se lo acerca, como hacian los bots.
        void Destrabar(int i, SupervivienteZombi s, Vector3 adonde, float dt)
        {
            var pos = s.transform.position;
            if ((pos - marca[i]).sqrMagnitude > 0.6f) { marca[i] = pos; trabado[i] = 0f; return; }
            trabado[i] += dt;
            if (trabado[i] < SegundosTrabado || (trabado[i] < SegundosTrabado * 2f && EnemigoEncima(pos, 6f))) return;
            trabado[i] = 0f;
            s.Teletransportar(adonde + Vector3.up * SupervivienteZombi.AlturaDelPivoteViejo);
            s.Cuerpo.Brain.ReactivarNavegacion();
        }

        void Seguir(int i, SupervivienteZombi s, float dt)
        {
            var lider = n.Lider();
            var cerebro = s.Cuerpo.Brain;
            if (lider == null || lider == s) return;
            float d = Vector3.Distance(lider.transform.position, s.transform.position);
            perdido[i] = d > LejosDelGrupo && !ordenAjena[i] ? perdido[i] + dt : 0f;
            if (perdido[i] > SegundosPerdido) { perdido[i] = 0f; Acercar(s, lider); }
            // Tiene que venir y no se mueve: quedo fuera de la malla (contra una pared) o encajonado. Primero se lo apoya en ella; si sigue, se lo acerca.
            if (d > Correa && !ordenAjena[i])
            {
                var pos = s.transform.position;
                if ((pos - marca[i]).sqrMagnitude > 0.6f) { marca[i] = pos; trabado[i] = 0f; }
                float antes = trabado[i]; trabado[i] += dt;
                if (antes < 3f && trabado[i] >= 3f && NavMesh.SamplePosition(pos - Vector3.up * SoldierMotor.PivoteSobrePiso, out var malla, 1.5f, NavMesh.AllAreas))
                {
                    s.transform.position = malla.position + Vector3.up * SoldierMotor.PivoteSobrePiso;
                    cerebro.ReactivarNavegacion();
                }
                if (trabado[i] >= SegundosTrabado * 2f) { trabado[i] = 0f; Acercar(s, lider); }
            }
            if (conMeta[i]) { conMeta[i] = false; ordenAjena[i] = false; }
            else if (cerebro.TieneOrden && cerebro.FollowTarget == null) { ordenAjena[i] = true; return; }   // la dio quien juega
            else if (ordenAjena[i] && cerebro.FollowTarget == null && d < LejosDelGrupo * 0.8f) return;       // cumplio y espera donde lo dejaste
            ordenAjena[i] = false;
            // Peleando se alejaban del lugar que hay que sostener: pasada la correa vuelven, y en el camino no se enganchan.
            if (d > (n.Fase == FaseDelNivel.Alarma ? CorreaEnLaAlarma : Correa) && !cerebro.SiguiendoForzado)
            {
                desdeLaOrden[i] = 0f;
                cerebro.IssueFollowOrder(lider.Cuerpo, Formacion[i], 2f);
                return;
            }
            if (cerebro.SiguiendoForzado) { TirarDeCamino(s); return; }
            if (cerebro.FollowTarget == lider.Cuerpo || desdeLaOrden[i] < 0.5f || cerebro.State == AiState.Attack || cerebro.State == AiState.Chase) return;
            desdeLaOrden[i] = 0f;
            cerebro.IssueFollowOrder(lider.Cuerpo, Formacion[i]);
        }

        static void Acercar(SupervivienteZombi s, SupervivienteZombi lider)
        {
            s.Teletransportar(lider.transform.position - lider.transform.forward * 1.2f + Vector3.up * 0.25f);
            s.Cuerpo.Brain.ReactivarNavegacion();
        }

        static bool EnemigoEncima(Vector3 p, float radio) => ActorRegistry.FindNearestEnemyInRange(p, TeamId.Player, radio) != null;
        static float Plano(Vector3 a, Vector3 b) { a.y = b.y = 0f; return Vector3.Distance(a, b); }
    }
}
