using UnityEngine;
using SP.Actors;
using SP.Core;
using SP.Presentation;
using SP.UI;

namespace SP.Adaptativa
{
    // La "reposicion de botiquines" del plan §7.1 en campania y Dominio: ahi nadie cura solo a la escuadra y quien juega flojo se
    // desgasta nivel tras nivel aunque el enemigo pegue menos. Mientras la adaptativa ayuda (nivel < 0), el medico de campania va
    // reponiendo a los que siguen en pie, rapido si no les estan pegando y apenas si les estan pegando, nunca por encima del tope.
    public static class ReposicionDeCampana
    {
        public const float EnCalma = 0.05f, BajoFuego = 0.02f;   // fraccion de la vida maxima por segundo, con la ayuda completa
        public const float Calma = 4f, Tope = 0.65f;
        public const float ZonaMuerta = 0.12f, NivelDeAyudaCompleta = 0.4f;   // hasta -0,12 no repone (al que va bien no se lo toca); desde -0,4 va entera
        public const float AvisarAyuda = -0.15f, AvisarNormal = -0.05f, AvisarPresion = 0.15f;

        // 0 sin ayuda, 1 con la ayuda completa. Apagada la adaptativa vale siempre 0.
        public static float Fuerza => Adaptacion.Rige ? Mathf.Clamp01((-Adaptacion.Controlador.Nivel - ZonaMuerta) / (NivelDeAyudaCompleta - ZonaMuerta)) : 0f;

        public static float PorSegundo(float segundosSinDano) => Fuerza * (segundosSinDano >= Calma ? EnCalma : BajoFuego);

        // Devuelve cuanta vida repuso.
        public static int Reponer(Soldier s, float fraccion)
        {
            if (s == null || s.Health == null || !s.Health.IsAlive || fraccion <= 0f) return 0;
            int tope = Mathf.RoundToInt(s.Health.MaxHealth * Tope), antes = s.Health.Current;
            if (antes >= tope) return 0;
            s.Health.Heal(Mathf.Min(tope - antes, Mathf.Max(1, Mathf.RoundToInt(s.Health.MaxHealth * fraccion))));
            return s.Health.Current - antes;
        }

        // Transparencia (pedido del plan): el jugador ve cuando la adaptativa cambia de postura.
        static int postura;   // -1 ayudando, 0 normal, +1 apretando
        public static void Olvidar() => postura = 0;
        public static int Postura => postura;

        public static string Anunciar()
        {
            float n = Adaptacion.Rige ? Adaptacion.Controlador.Nivel : 0f;
            int nueva = n <= AvisarAyuda ? -1 : n >= AvisarPresion ? 1 : Mathf.Abs(n) <= -AvisarNormal ? 0 : postura;
            if (nueva == postura) return null;
            postura = nueva;
            string texto = Loc.T(nueva < 0 ? "DIFICULTAD ADAPTATIVA: TE ESTAMOS AYUDANDO"
                : nueva > 0 ? "DIFICULTAD ADAPTATIVA: VAS SOBRADO, SUBE LA PRESION" : "DIFICULTAD ADAPTATIVA: AJUSTE NORMAL");
            GameLog.Line("[Adaptativa] aviso: " + texto);
            AvisoUnico.Mostrar(texto, 3f, new Color(0.55f, 0.85f, 1f), AvisoUnico.PrioridadMedia);
            return texto;
        }
    }
}
