using System;
using SP.Red;

namespace SP.Zombis
{
    // Quien le da ordenes a cada superviviente cuando el grupo es una escuadra de campana.
    public interface IManejoDeGrupo { ComandoDeJugador Comandar(int puesto, BotZombi bot, float dt); }

    public partial class NivelZombi
    {
        public Func<NivelZombi, int, SupervivienteZombi> Reparto;   // de donde salen los cuatro; null = los del cooperativo
        public IManejoDeGrupo Manejo;

        void Sumar(SupervivienteZombi s)
        {
            s.AlDisparar += Ruido;
            Supervivientes.Add(s);
            Horda.Supervivientes.Add(s);
        }

        // El botiquin de la campana no se guarda en el bolsillo: se abre ahi y cura a los que esten al lado.
        public const float RadioDeBotiquin = 8f;
        bool AlLado(SupervivienteZombi s, SupervivienteZombi o) => o.EnPie && (o.transform.position - s.transform.position).sqrMagnitude <= RadioDeBotiquin * RadioDeBotiquin;
        bool HayHeridosCerca(SupervivienteZombi s)
        {
            foreach (var o in Supervivientes) if (AlLado(s, o) && o.Salud.Current < o.Salud.MaxHealth) return true;
            return false;
        }
        bool CurarCerca(SupervivienteZombi s)
        {
            if (!HayHeridosCerca(s)) return false;
            foreach (var o in Supervivientes) if (AlLado(s, o)) o.CurarDelTodo();
            return true;
        }

        // El puesto 0 es el de quien maneja la persona: los puzles y la guia lo buscan ahi. Al cambiar de cuerpo se intercambian los puestos.
        public void TomarMando(SupervivienteZombi s) => Intercambiar(0, Supervivientes.IndexOf(s));

        void Intercambiar(int a, int b)
        {
            if (b < 0 || a == b) return;
            (Supervivientes[a], Supervivientes[b]) = (Supervivientes[b], Supervivientes[a]);
            (bots[a], bots[b]) = (bots[b], bots[a]);
            (cegado[a], cegado[b]) = (cegado[b], cegado[a]);
            foreach (int k in new[] { a, b }) { Supervivientes[k].Jugador = k; usando[k] = null; atendiendo[k] = null; sostenido[k] = 0f; apretaba[k] = false; }
        }

        // Invitado: los puestos del anfitrion, por nombre (0-3 en el orden de siempre).
        public void EscribirElenco(System.IO.BinaryWriter w) { foreach (var s in Supervivientes) w.Write((byte)Array.IndexOf(Nombres, s.Nombre)); }
        public void LeerElenco(System.IO.BinaryReader r)
        {
            for (int i = 0; i < 4; i++)
            {
                string n = Nombres[Math.Min(3, (int)r.ReadByte())];
                for (int j = i; j < 4; j++) if (Supervivientes[j].Nombre == n) { Intercambiar(i, j); break; }
            }
        }

        // Cada uno a su lugar de siempre: las cinematicas nombran a los cuatro por su orden.
        public void OrdenarElenco()
        {
            for (int i = 0; i < Supervivientes.Count; i++)
                for (int j = i; j < Supervivientes.Count; j++)
                    if (Supervivientes[j].Nombre == Nombres[i]) { Intercambiar(i, j); break; }
        }
    }
}
