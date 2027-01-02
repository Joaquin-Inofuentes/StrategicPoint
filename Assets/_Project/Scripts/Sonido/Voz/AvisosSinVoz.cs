using System.Collections.Generic;

namespace SP.Sonido.Voz
{
    // Fase 8 (pedido del usuario): rachas, logros y cambios de modo o de vista no son dialogo. Se muestran y a lo sumo suenan
    // (el tono de cada uno lo pone quien los muestra); no se leen en voz alta. Lista exacta: lo que no esta aca se sigue diciendo.
    public static class AvisosSinVoz
    {
        public static readonly IReadOnlyCollection<string> Todos = new HashSet<string>(System.StringComparer.OrdinalIgnoreCase)
        {
            "DOBLE BAJA", "TRIPLE BAJA", "CUÁDRUPLE BAJA", "QUÍNTUPLE BAJA",
            "HEADSHOT", "¡HEADSHOT!",
            "LOGRO · CUCHILLADA LETAL",
            "VISTA RTS", "VISTA FPS", "VISTA TÁCTICA · DIRIGÍ A TU EQUIPO",
            "TORRETA EN AUTOMATICO", "TORRETA BAJO TU CONTROL",
            "MODO DIOS: NADIE DE TU BANDO RECIBE DAÑO · PEGAS x3 · TODO x2 MAS RAPIDO", "MODO DIOS APAGADO",
            "MODO DIOS: ACTIVADO", "MODO DIOS: APAGADO",
        };

        public static bool Es(string texto) => texto != null && ((HashSet<string>)Todos).Contains(texto.Trim());
    }
}
