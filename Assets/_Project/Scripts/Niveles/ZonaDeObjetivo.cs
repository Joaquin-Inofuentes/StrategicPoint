using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Core;

namespace SP.Niveles
{
    // Zona circular de objetivo: quien esta dentro y cuanto hace que la escuadra la sostiene sin enemigos.
    public sealed class ZonaDeObjetivo : MonoBehaviour
    {
        public float radio = 6f;
        public float altura = 4f;   // diferencia de altura aceptada (terrazas, plantas)

        public float Progreso { get; private set; }

        public bool Contiene(Vector3 p)
        {
            var d = p - transform.position;
            return Mathf.Abs(d.y) <= altura && d.x * d.x + d.z * d.z <= radio * radio;
        }

        public bool HayAliado => Contar(TeamId.Player) > 0;

        // Vivos de un bando dentro de la zona (los civiles no cuentan).
        public int Contar(TeamId bando)
        {
            int n = 0;
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (s == null || s.Team != bando || s.Role == RoleType.Civilian || s.Health == null || !s.Health.IsAlive) continue;
                if (Contiene(s.transform.position)) n++;
            }
            return n;
        }

        // Acumula mientras haya aliados y ningun enemigo; disputada se congela; vacia retrocede. True al completar "segundos".
        public bool Tomada(float dt, float segundos)
        {
            bool aliados = HayAliado;
            if (!aliados) Progreso = Mathf.Max(0f, Progreso - dt);
            else if (Contar(TeamId.Enemy) == 0) Progreso += dt;
            return Progreso >= segundos;
        }

        public void Reiniciar() => Progreso = 0f;
    }
}
