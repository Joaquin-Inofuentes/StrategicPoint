using SP.Core;

namespace SP.Sonido.Voz
{
    // Fase 4 (H): MVC de las voces. Quien muestra un dialogo publica aca (EventBus); ControladorDeVoz decide que suena y cuando;
    // VistaDeVoz lo reproduce. Fuera de esta carpeta nadie toca el controlador, la vista ni los clips (prueba F4-H-MVC).
    public enum PrioridadDeVoz { Aviso = 1, Guia = 2, Historia = 3 }

    public readonly struct DialogoEvent
    {
        public readonly string Id;          // clip con nombre propio ("Historia/n1_a1"); null = se resuelve por el texto
        public readonly string Personaje;
        public readonly string Texto;
        public readonly PrioridadDeVoz Prioridad;
        public readonly bool EnPausaTambien;   // escenas y diario: suenan aunque el juego tenga el audio en pausa
        public readonly bool Encadenado;       // va despues del anterior, sin cortarlo (paginas de fichas)

        public DialogoEvent(string id, string personaje, string texto, PrioridadDeVoz prioridad, bool enPausaTambien = false, bool encadenado = false)
        { Id = id; Personaje = personaje; Texto = texto; Prioridad = prioridad; EnPausaTambien = enPausaTambien; Encadenado = encadenado; }
    }

    // Saltar una escena, cerrar el diario o salir del nivel: se calla lo que suena y lo que esperaba.
    public readonly struct CallarVozEvent { }

    // Acuse hablado de una orden (reemplaza al grito en ingles).
    public readonly struct OrdenHabladaEvent { }

    // Azucar para publicar: no conoce a quien escucha.
    public static class Dialogo
    {
        public static void Decir(string texto, PrioridadDeVoz prioridad = PrioridadDeVoz.Aviso, string personaje = "Aviso", string id = null,
                                 bool enPausaTambien = false, bool encadenado = false)
        {
            if (id == null && (texto = LoDicho(texto)) == null) return;
            EventBus.Instance.Publish(new DialogoEvent(id, personaje, texto, prioridad, enPausaTambien, encadenado));
        }

        // Las indicaciones de tecla ("[E] Subir al vehiculo", "Mantener [E] ...", "· [Q] mantener: radial") se muestran pero no
        // son dialogo: se sacan antes de publicar. null = no queda nada que decir (o es un aviso sin voz).
        public static string LoDicho(string texto)
        {
            texto = SinTeclas(texto);
            return AvisosSinVoz.Es(texto) ? null : texto;
        }

        static string SinTeclas(string texto)
        {
            if (string.IsNullOrEmpty(texto)) return null;
            if (texto.TrimStart().StartsWith("Mantener [")) return null;
            if (texto.IndexOf('[') < 0 && texto.IndexOf("OBJETIVO ", System.StringComparison.Ordinal) < 0) return texto;
            var quedan = new System.Collections.Generic.List<string>();
            foreach (var parte in texto.Split('·'))
                // tampoco la brujula del objetivo ("OBJETIVO justo ENFRENTE ^ · 10 m")
                if (!parte.TrimStart().StartsWith("[") && !System.Text.RegularExpressions.Regex.IsMatch(parte.Trim(), @"^(OBJETIVO .*(ENFRENTE|ATRAS|IZQUIERDA|DERECHA).*|\d+ m)$")) quedan.Add(parte);
            return quedan.Count == 0 ? null : string.Join("·", quedan).Trim();
        }

        public static void Callar() => EventBus.Instance.Publish(new CallarVozEvent());

        // Para carteles que se reescriben cada cuadro: habla solo cuando aparece algo nuevo (un contador que baja no cuenta).
        public static void SiCambia(string antes, string ahora, PrioridadDeVoz prioridad = PrioridadDeVoz.Aviso, string personaje = "Aviso")
        {
            if (string.IsNullOrEmpty(ahora) || SinNumeros(antes) == SinNumeros(ahora)) return;
            Decir(ahora, prioridad, personaje);
        }

        static string SinNumeros(string t)
        {
            if (string.IsNullOrEmpty(t)) return "";
            var sb = new System.Text.StringBuilder(t.Length);
            foreach (var c in t) if (!char.IsDigit(c)) sb.Append(c);
            return sb.ToString();
        }
    }
}
