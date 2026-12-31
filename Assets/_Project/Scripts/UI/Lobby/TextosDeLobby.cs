using SP.Red;
using SP.Red.Lobby;
using SP.UI.Modos;
using SP.Zombis;

namespace SP.UI.Lobby
{
    public static class TextosDeLobby
    {
        // "Pendiente (hace 7 s)". Vacio si no hay nada que contar: la fila muestra el boton.
        public static string De(InviteRecord r, double ahora)
        {
            if (r == null) return "";
            int s = (int)System.Math.Max(0, ahora - r.Desde);
            switch (r.Estado)
            {
                case EstadoDeInvitacion.SENDING: return "Solicitud enviada";
                case EstadoDeInvitacion.PENDING: return $"Pendiente (hace {(int)System.Math.Max(0, ahora - r.Enviada)} s)";
                case EstadoDeInvitacion.ACCEPTED: return "Aceptó, está entrando";
                case EstadoDeInvitacion.REJECTED: return $"Rechazada (hace {s} s)";
                case EstadoDeInvitacion.EXPIRED: return $"Sin respuesta (hace {s} s)";
                default: return "";
            }
        }

        public static string Partida(int p) => CatalogoDeModos.Tildes(MenuSalaZombi.Titulo(p));

        // "SAL NEGRA · CORDÓN" -> modo y mapa. Las misiones clasicas no traen modo en el titulo.
        public static (string modo, string mapa) EnDos(int p)
        {
            string t = Partida(p);
            int i = t.IndexOf(" · ", System.StringComparison.Ordinal);
            if (i > 0) return (t.Substring(0, i), t.Substring(i + 3));
            return t.EndsWith("(MOBA)") ? ("MOBA", t.Replace(" (MOBA)", "")) : ("PARTIDA", t);
        }

        // Ilustracion del modo (Resources/UI/Estilo/modo_*).
        public static string Arte(int p)
        {
            if (p >= MenuSalaZombi.PrimeraArena && p < CampanaEnRed.Primera || CampanaEnRed.EsSupervivencia(p)) return "modo_olas";
            if (CampanaEnRed.EsSalNegra(p)) return "modo_zombis";
            if (CampanaEnRed.EsClasica(p)) return "modo_campana";
            if (!CampanaEnRed.EsModo(p)) return "modo_libreta";
            if (p < CampanaEnRed.PrimerModo + 2) return "modo_puestos";
            if (p < CampanaEnRed.PrimerRts) return "modo_bandera";
            return p < CampanaEnRed.PrimerDuelo + 2 ? "modo_rts" : "modo_moba";
        }
    }
}
