using System.Collections.Generic;
using UnityEngine;
using SP.UI.Modos;

namespace SP.UI.Inicio
{
    // Una viñeta de la pantalla de carga: un dibujo (clave de Laminas) y un rotulo de pocas palabras.
    public sealed class Vineta
    {
        public string Dibujo, Texto, TextoTactil;
        public string Rotulo(bool tactil) => tactil && TextoTactil != null ? TextoTactil : Texto;
    }

    public sealed class Ficha
    {
        public string Modo, Titulo;
        public Vineta[] Vinetas;
    }

    // "Como se juega" de cada modo, para la pantalla de carga. Un solo sistema con datos: sumar un modo es sumar una ficha aca.
    public static class FichasDeCarga
    {
        public const int MaximoDePalabras = 4;   // por rotulo: el dibujo explica, el texto solo nombra

        static Dictionary<string, Ficha> fichas;
        static Dictionary<string, Ficha> Fichas => fichas ?? (fichas = Armar());

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { fichas = null; ForzarTactil = null; }

        // Las pruebas y las capturas fuerzan una u otra variante.
        public static bool? ForzarTactil;
        public static bool Tactil => ForzarTactil ?? (Application.isMobilePlatform
            || (UnityEngine.InputSystem.Touchscreen.current != null && UnityEngine.InputSystem.Mouse.current == null && UnityEngine.InputSystem.Keyboard.current == null));

        static Vineta V(string dibujo, string texto, string tactil = null) => new Vineta { Dibujo = dibujo, Texto = texto, TextoTactil = tactil };

        static Dictionary<string, Ficha> Armar()
        {
            var d = new Dictionary<string, Ficha>();
            void F(string modo, string titulo, params Vineta[] v) => d[modo] = new Ficha { Modo = modo, Titulo = titulo, Vinetas = v };
            F("campana", "CAMPAÑA", V("marca", "SEGUÍ LA MARCA"), V("a_pie", "MOVETE Y DISPARÁ"), V("escuadra", "MANDÁ A TU ESCUADRA"), V("lista", "CUMPLÍ LOS OBJETIVOS"));
            F("tutorial", "TUTORIAL", V("a_pie", "MOVETE Y DISPARÁ"), V("escuadra", "MANDÁ A TU ESCUADRA"), V("lista", "SEGUÍ LOS PASOS"));
            F("olas", "SUPERVIVENCIA POR OLAS", V("zombis_vienen", "AGUANTÁ LAS OLAS"), V("a_pie", "MOVETE Y DISPARÁ"), V("que_no_te_toquen", "QUE NO TE ALCANCEN"));
            F("libreta", "LA LIBRETA", V("marca", "SEGUÍ LA MARCA"), V("a_pie", "MOVETE Y DISPARÁ"), V("lista", "CUMPLÍ LOS OBJETIVOS"));
            F("zombis", "ZOMBIS", V("zombis_vienen", "AGUANTÁ A LOS ZOMBIS"), V("a_pie", "MOVETE Y DISPARÁ"), V("que_no_te_toquen", "QUE NO TE ALCANCEN"));
            F("cooperativo", "COOPERATIVO", V("en_equipo", "JUGÁ EN EQUIPO"), V("zombis_vienen", "AGUANTEN JUNTOS"), V("levantar", "LEVANTÁ AL CAÍDO"));
            F("bandera", "CAPTURA LA BANDERA", V("robar_bandera", "ROBÁ SU BANDERA"), V("traer_bandera", "TRAELA A TU BASE"), V("cuidar_bandera", "CUIDÁ LA TUYA"), V("comprar", "Ñ: COMPRÁ REFUERZOS", "COMPRÁ REFUERZOS"));
            F("puestos", "CAPTURA DE PUESTOS", V("tomar_puesto", "TOMÁ LOS PUESTOS"), V("sumar_puntos", "SUMÁ MÁS PUNTOS"), V("comprar", "Ñ: COMPRÁ REFUERZOS", "COMPRÁ REFUERZOS"));
            F("moba", "CRUCE DE VÍAS", V("moba_mover", "CLIC DERECHO: CAMINÁ", "MOVÉ A TU HÉROE"), V("moba_habilidades", "1 A 4: HABILIDADES", "USÁ TUS HABILIDADES"), V("moba_torres", "DERRIBÁ SUS TORRES"), V("tren", "CUIDADO CON EL TREN"));
            F("rts", "ESTRATEGIA RTS", V("rts_recursos", "JUNTÁ RECURSOS"), V("rts_construir", "CONSTRUÍ TU BASE"), V("rts_atacar", "DESTRUÍ LA SUYA"));
            F("vehiculos", "EN VEHÍCULO", V("veh_esquivar", "A Y D: ESQUIVÁ", "ESQUIVÁ"), V("veh_disparar", "APUNTÁ Y DISPARÁ"), V("meta", "LLEGÁ AL FINAL"));
            F("catastrofes", "CATÁSTROFES", V("escapar", "ESCAPÁ DEL PELIGRO"), V("resguardo", "BUSCÁ RESGUARDO"), V("mantener_e", "MANTENÉ E: ACCIONÁ", "MANTENÉ: ACCIONÁ"));
            F("historia", "DIARIO DE HISTORIA", V("leer", "RELEÉ LOS CAPÍTULOS"), V("personajes", "CONOCÉ A TODOS"));
            F("bestiario", "BESTIARIO", V("mirar_enemigos", "MIRÁ A LOS ENEMIGOS"), V("trucos", "APRENDÉ SUS TRUCOS"));
            F("galerias", "GALERÍAS", V("recorrer", "RECORRÉ LAS GALERÍAS"), V("probar", "PROBÁ LOS EFECTOS"));
            return d;
        }

        public static Ficha De(string idDeModo) => idDeModo != null && Fichas.TryGetValue(idDeModo, out var f) ? f : null;

        // Modo al que pertenece una escena tal como se esta por cargar (el mismo mapa puede ser de la campaña, de la libreta o en red).
        public static string ModoDe(string escena)
        {
            if (string.IsNullOrEmpty(escena)) return null;
            string id = null;
            // La libreta juega sus misiones en mapas de otros modos (bandera, puestos, niveles): por la escena sola gana el modo dueño
            // del mapa, y la libreta solo cuando hay una mision suya en curso (abajo) o el mapa es exclusivamente suyo.
            foreach (var modo in CatalogoDeModos.Todos)
                if (modo.Id != "libreta" && System.Array.IndexOf(modo.Escenas, escena) >= 0) { id = modo.Id; break; }
            if (id == null && System.Array.IndexOf(SP.Campana.Libreta.Mapas, escena) >= 0) id = "libreta";
            if (!Application.isPlaying) return id;
            if ((id == "zombis" || id == "olas") && SP.Red.Sesion.EnRed) return "cooperativo";
            var mision = SP.Campana.MisionActiva.Actual;
            if (mision != null && mision.Mapa == escena) return "libreta";
            if (SP.Horda.HordaActiva.Mapa == escena) return "zombis";
            return id;
        }

        public static Ficha ParaEscena(string escena) => De(ModoDe(escena));
    }
}
