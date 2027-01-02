using System.Text;
using SP.Combat;

namespace SP.Rts
{
    // Las dos pantallas que si son de leer: el arbol de mejoras y el final.
    public static class TextosDeRts
    {
        public static string Arbol(RtsDirector d, RtsBando b)
        {
            var sb = new StringBuilder("ARBOL DE TECNOLOGIA\n\nEDIFICIOS\n");
            foreach (var f in RtsCatalogo.Edificios)
                sb.Append(f.Nombre).Append(f.Requiere.HasValue ? " (pide " + RtsCatalogo.De(f.Requiere.Value).Nombre + ")" : "").Append(d.TieneEdificio(d.Vista, f.Tipo) ? "  [construido]" : "").Append('\n');
            sb.Append("\nMEJORAS (en el Arsenal)\n");
            foreach (var m in RtsCatalogo.Mejoras)
            {
                sb.Append(m.Previa.HasValue ? "   " + RtsCatalogo.De(m.Previa.Value).Nombre + " > " : "").Append(m.Nombre).Append(": ").Append(m.Efecto).Append("  ").Append(m.Costo);
                if (m.Requiere.HasValue) sb.Append(" (pide ").Append(RtsCatalogo.De(m.Requiere.Value).Nombre).Append(')');
                sb.Append(b.Tiene(m.Id) ? "  [lista]" : b.EnCurso.Contains(m.Id) ? "  [en curso]" : "").Append('\n');
            }
            return sb.Append("\n[T] cerrar").ToString();
        }

        public static string Final(RtsDirector d)
        {
            var sb = new StringBuilder(d.Ganador == d.Vista ? "VICTORIA" : "DERROTA");
            if (SP.Metricas.Partida.UltimaFueRecord) sb.Append("  ·  ").Append(SP.Metricas.Partida.TextoDeRecord);
            int s = (int)d.Tiempo;
            sb.Append("\n").Append(d.MotivoDeFin).Append($"\nDuracion {s / 60:00}:{s % 60:00}\n\n");
            foreach (var t in new[] { TeamId.Player, TeamId.Enemy })
            {
                var b = d.Bando(t);
                sb.Append(t == TeamId.Player ? "AZUL" : "ROJO").Append($": recolectado {b.Recolectado}, unidades {b.UnidadesCreadas}, perdidas {b.UnidadesPerdidas},\nedificios perdidos {b.EdificiosPerdidos}, puntos {d.Puntaje(t)}\n");
            }
            return sb.ToString();
        }
    }
}
