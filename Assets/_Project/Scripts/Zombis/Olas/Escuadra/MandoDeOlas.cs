using UnityEngine;
using SP.Actors;
using SP.Ai;
using SP.Combat;
using SP.Core;
using SP.Red;

namespace SP.Zombis.Olas
{
    // Tus companeros en las arenas de olas: pelean con la IA de la campana y ademas hacen lo de la arena: auxiliar al caido que les toca y
    // volver a su puesto cuando la pelea los alejo. Si vos les das una orden, manda la tuya.
    public sealed class MandoDeOlas
    {
        public const float AlcanceDeAuxilio = 35f, PegadoAlCaido = 1.8f, Correa = 9f, CorreaLarga = 14f, CercaDelPuesto = 2f, SegundosYendo = 8f, SegundosTrabado = 6f;

        readonly ArenaDeOlas a;
        readonly Vector3[] meta = new Vector3[ArenaDeOlas.Jugadores], marca = new Vector3[ArenaDeOlas.Jugadores];
        readonly bool[] conMeta = new bool[ArenaDeOlas.Jugadores];
        readonly float[] desdeLaOrden = new float[ArenaDeOlas.Jugadores], trabado = new float[ArenaDeOlas.Jugadores];

        public int Vueltas { get; private set; }     // ordenes de volver al puesto (lo miran las pruebas)
        public int Auxilios { get; private set; }    // cuadros accionando sobre un caido

        public MandoDeOlas(ArenaDeOlas arena) { a = arena; }

        // Al que maneja la persona no le queda nada de cuando era companero (quieto accionando, sin pelear).
        public void Soltar(int i, SupervivienteZombi s)
        {
            s.Cuerpo.Motor.Retenido = false; s.Cuerpo.Brain.Pasivo = false; conMeta[i] = false; trabado[i] = 0f;
        }

        public ComandoDeJugador Companero(int i, SupervivienteZombi s, float dt)
        {
            var c = new ComandoDeJugador { Rumbo = s.transform.eulerAngles.y };
            var cerebro = s.Cuerpo.Brain;
            s.Cuerpo.Motor.Retenido = false;
            // En el poligono los companeros no tiran: solo cuando el bicho agarro a alguien (la persona es la que lo enfrenta).
            cerebro.Pasivo = SP.Bestiario.BestiarioPoligono.Activo && !AlguienAgarrado();
            // Agarrado, el companero forcejea a ritmo de persona; si justo lo maneja la persona, valen las pulsaciones de ella.
            c.Pulsos = cerebro.IsPossessedByPlayer ? MandoDeForcejeo.Cuenta : s.PulsosDeBot;
            if (!s.EnPie || s.AgarradoPor != null || cerebro.IsPossessedByPlayer) { conMeta[i] = false; return c; }
            desdeLaOrden[i] += dt;
            var pos = s.transform.position;

            var caido = a.CaidoMasCercano(s);
            if (caido != null && MeToca(s, caido) && !EnemigoEncima(pos, 3.5f))
            {
                if (Plano(caido.transform.position, pos) > PegadoAlCaido) Ir(i, s, caido.transform.position, dt);
                else
                {
                    var v = caido.transform.position - pos; v.y = 0f;
                    if (v.sqrMagnitude > 0.01f) { s.transform.rotation = Quaternion.LookRotation(v); c.Rumbo = s.transform.eulerAngles.y; }
                    s.Cuerpo.Motor.Retenido = true;   // quieto mientras lo levanta; sigue tirando
                    c.Usar = true; Auxilios++;
                }
                return c;
            }
            AlPuesto(i, s, dt);
            return c;
        }

        bool AlguienAgarrado()
        {
            foreach (var s in a.Supervivientes) if (s.AgarradoPor != null) return true;
            return false;
        }

        // Va el que esta mas cerca de los que pueden (empatados, el de puesto mas bajo); nunca el que maneja la persona: ese decide solo.
        bool MeToca(SupervivienteZombi s, SupervivienteZombi caido)
        {
            float mia = Plano(s.transform.position, caido.transform.position);
            if (mia > AlcanceDeAuxilio || a.LoAtiendeOtro(caido, s)) return false;
            foreach (var o in a.Supervivientes)
            {
                if (o == s || o == caido || !o.EnPie || o.AgarradoPor != null || o.Cuerpo.Brain.IsPossessedByPlayer) continue;
                float suya = Plano(o.transform.position, caido.transform.position);
                if (suya < mia - 0.05f || (suya < mia + 0.05f && o.Jugador < s.Jugador)) return false;
            }
            return true;
        }

        void Ir(int i, SupervivienteZombi s, Vector3 adonde, float dt)
        {
            Destrabar(i, s, adonde, dt);
            if (conMeta[i] && (adonde - meta[i]).sqrMagnitude < 0.25f && desdeLaOrden[i] < 2f) return;
            conMeta[i] = true; meta[i] = adonde; desdeLaOrden[i] = 0f;
            s.Cuerpo.Brain.IssueMoveOrder(adonde);
        }

        // Una esquina no lo deja llegar al caido: se lo acerca, como hacian los bots.
        void Destrabar(int i, SupervivienteZombi s, Vector3 adonde, float dt)
        {
            var pos = s.transform.position;
            if ((pos - marca[i]).sqrMagnitude > 0.6f) { marca[i] = pos; trabado[i] = 0f; return; }
            trabado[i] += dt;
            if (trabado[i] < SegundosTrabado) return;
            trabado[i] = 0f;
            s.Teletransportar(adonde + Vector3.up * SupervivienteZombi.AlturaDelPivoteViejo);
            s.Cuerpo.Brain.ReactivarNavegacion();
        }

        // Peleando se alejan del lugar que hay que sostener: pasada la correa vuelven a su puesto. Con una orden tuya, se quedan donde los dejaste.
        void AlPuesto(int i, SupervivienteZombi s, float dt)
        {
            var cerebro = s.Cuerpo.Brain;
            var puesto = a.Puestos[s.Jugador].position;
            float d = Plano(puesto, s.transform.position);
            if (conMeta[i])
            {
                if (d > CercaDelPuesto && desdeLaOrden[i] < SegundosYendo && (meta[i] - puesto).sqrMagnitude < 0.25f) return;   // esta volviendo
                conMeta[i] = false;
                return;
            }
            if (cerebro.TieneOrden) return;   // la dio quien juega (o es la mia, ya cumplida: quedo en el puesto)
            bool peleando = cerebro.State == AiState.Attack || cerebro.State == AiState.Chase;
            if (d <= Correa || (peleando && d <= CorreaLarga)) return;
            conMeta[i] = true; meta[i] = puesto; desdeLaOrden[i] = 0f; Vueltas++;
            cerebro.IssueMoveOrder(puesto);
        }

        static bool EnemigoEncima(Vector3 p, float radio) => ActorRegistry.FindNearestEnemyInRange(p, TeamId.Player, radio) != null;
        static float Plano(Vector3 a, Vector3 b) { a.y = b.y = 0f; return Vector3.Distance(a, b); }
    }
}
