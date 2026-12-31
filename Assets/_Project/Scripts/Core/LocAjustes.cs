using System.Collections.Generic;

namespace SP.Core
{
    // PM2: textos nuevos de Configuraciones, de la reasignacion de controles y de los subtitulos, en ingles. Loc los suma a su tabla al iniciar.
    public static class LocAjustes
    {
        public static readonly Dictionary<string, string> Entradas = new Dictionary<string, string>
        {
            { "Ambiente", "Ambient" }, { "Efectos", "Effects" }, { "Musica", "Music" }, { "Voces", "Voices" },
            { "SUBTITULOS", "SUBTITLES" }, { "TAMANO SUBTITULOS", "SUBTITLE SIZE" }, { "AYUDAS EN PANTALLA", "ON-SCREEN HINTS" }, { "DIFICULTAD ADAPTATIVA", "ADAPTIVE DIFFICULTY" },
            { "CHICO", "SMALL" }, { "GRANDE", "LARGE" }, { "NO", "NO" }, { "REASIGNAR", "REMAP" },
            { "REMAPEAR CONTROLES", "REMAP CONTROLS" }, { "PRESIONÁ UNA TECLA", "PRESS A KEY" },
            { "Hacé clic en una accion y presioná la nueva tecla  ·  ESC cancela", "Click an action and press the new key  ·  ESC cancels" },
            { "CONFIGURACIONES", "SETTINGS" }, { "Daño propio", "Your damage" },
            { "Mando: stick izq. mover, stick der. mirar, RT disparar, A saltar, B agacharse, X recargar, RB/LB cambiar arma, Start pausa.",
              "Gamepad: left stick move, right stick look, RT fire, A jump, B crouch, X reload, RB/LB swap weapon, Start pause." },
            // acciones reasignables
            { "Recargar", "Reload" }, { "Interactuar", "Interact" }, { "Subir/bajar del vehiculo", "Get in/out of vehicle" },
            { "Poseer", "Possess" }, { "Ciclar posesion", "Cycle possession" }, { "Ciclar posesion (atras)", "Cycle possession (back)" },
            { "Poseer al mas cercano", "Possess nearest" }, { "Alternar vista FPS/RTS", "Toggle FPS/RTS view" }, { "Ver controles", "Show controls" },
            { "Frenar", "Brake" }, { "Ataque de cuchillo", "Knife attack" }, { "Granada (mantener y soltar)", "Grenade (hold and release)" },
            { "Recentrar camara", "Recenter camera" }, { "Cancelar orden", "Cancel order" }, { "Reagrupar", "Regroup" }, { "Retirada", "Retreat" },
            { "Ciclar formacion", "Cycle formation" }, { "Seleccionar heridos", "Select wounded" }, { "Seleccionar mismo tipo", "Select same type" },
            { "Focalizar seleccion (RTS)", "Focus selection (RTS)" }, { "Rotar camara (RTS)", "Rotate camera (RTS)" },
            { "Radial de ordenes (mantener, a pie)", "Orders radial (hold, on foot)" }, { "Marcar bug (foto del estado)", "Mark bug (state snapshot)" },
            { "Cambiar de aliado (toque / mantener)", "Switch ally (tap / hold)" }, { "Ver la ruta al objetivo (mantener)", "Show route to objective (hold)" },
            { "Ver coberturas del piso (mantener)", "Show floor cover (hold)" },
            { "Agrandar minimapa", "Enlarge minimap" }, { "Ciclar tamano del minimapa", "Cycle minimap size" }, { "Plegar pasos de la operacion", "Fold operation steps" },
        };
    }
}
