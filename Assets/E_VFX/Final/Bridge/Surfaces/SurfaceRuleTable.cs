// VFXFinal · WP-12 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Bridge
{
    /// <summary>
    /// Tabla palabra -> superficie para clasificar por nombre de prefab, de raíz o de collider. Nunca por material:
    /// <c>MAT_Trimsheet</c> lo comparten árboles y muros (S01, N-3). Las palabras se guardan en minúsculas y sin
    /// tildes; una palabra se busca tal cual y, si no está, sin la "s" o la "es" del plural.
    /// </summary>
    public sealed class SurfaceRuleTable
    {
        private readonly Dictionary<string, SurfaceRule> _rules = new Dictionary<string, SurfaceRule>(StringComparer.Ordinal);

        /// <summary>Cantidad de palabras en la tabla.</summary>
        public int Count => _rules.Count;

        /// <summary>Agrega o reemplaza una palabra. Devuelve la tabla para encadenar.</summary>
        public SurfaceRuleTable Add(string token, SurfaceKind kind, SurfaceRuleTier tier)
        {
            if (string.IsNullOrEmpty(token))
            {
                throw new ArgumentException("La palabra no puede estar vacía.", nameof(token));
            }

            string key = NameTokenizer.Normalize(token);
            _rules[key] = new SurfaceRule(key, kind, tier);
            return this;
        }

        /// <summary>Busca una palabra ya normalizada; prueba también el singular.</summary>
        public bool TryGet(string token, out SurfaceRule rule)
        {
            if (string.IsNullOrEmpty(token))
            {
                rule = default;
                return false;
            }

            if (_rules.TryGetValue(token, out rule))
            {
                return true;
            }

            if (token.Length > 4 && token.EndsWith("es", StringComparison.Ordinal)
                && _rules.TryGetValue(token.Substring(0, token.Length - 2), out rule))
            {
                return true;
            }

            if (token.Length > 3 && token[token.Length - 1] == 's'
                && _rules.TryGetValue(token.Substring(0, token.Length - 1), out rule))
            {
                return true;
            }

            rule = default;
            return false;
        }

        /// <summary>
        /// La tabla de StrategicPoint, armada con los prefabs de las tres escenas de sector
        /// (<c>staging\F2SP\S01\materiales_por_sector.csv</c>) y los nombres que el código del juego da a sus objetos.
        /// </summary>
        public static SurfaceRuleTable CreateStrategicPoint()
        {
            var t = new SurfaceRuleTable();
            const SurfaceRuleTier D = SurfaceRuleTier.Detail;
            const SurfaceRuleTier O = SurfaceRuleTier.Object;
            const SurfaceRuleTier S = SurfaceRuleTier.Structure;
            const SurfaceRuleTier P = SurfaceRuleTier.Place;

            // Materiales dichos en el nombre.
            AddAll(t, SurfaceKind.Glass, D, "vidrio", "ventana", "cristal", "pantalla", "video", "espejo", "monitor");
            AddAll(t, SurfaceKind.Wood, D, "madera", "tablon", "tabla", "tronco", "tablero");
            AddAll(t, SurfaceKind.Metal, D, "metal", "chapa", "acero", "hierro", "reja", "barrote", "lata");
            AddAll(t, SurfaceKind.Concrete, D, "concreto", "hormigon", "cemento", "ladrillo", "adoquin", "baldosa");
            AddAll(t, SurfaceKind.Dirt, D, "saco", "arena", "tierra", "barro", "lona", "grava");
            AddAll(t, SurfaceKind.Grass, D, "pasto", "cesped", "hierba", "cultivo");
            AddAll(t, SurfaceKind.Snow, D, "nieve", "hielo");

            // Objetos.
            AddAll(t, SurfaceKind.Wood, O, "arbol", "caja", "cajon", "palet", "pallet", "puerta", "banco",
                "decorado", "tronquera", "cerca", "valla", "escalera");
            AddAll(t, SurfaceKind.Grass, O, "arbusto", "mata", "cactus", "planta", "seto", "hoja", "parche", "maceta", "copa");
            AddAll(t, SurfaceKind.Metal, O, "barril", "tambor", "bidon", "contenedor", "camion", "auto", "camioneta",
                "coche", "vehiculo", "tanque", "jeep", "helicoptero", "heli", "blindado", "farola", "poste", "lampara",
                "reflector", "luz", "luminaria", "antena", "radio", "servidor", "gabinete", "rack", "equipamiento",
                "equipo", "terminal", "consola", "computadora", "rotulo", "cartel", "senal", "grua", "mastil", "parabolica",
                "generador", "motor", "baliza", "cabina", "mobiliario", "semaforo", "tuberia", "cano",
                "pieza", "acceso", "garrafa", "ametralladora", "torreta", "carga", "bomba");
            AddAll(t, SurfaceKind.Concrete, O, "jersey", "barrera", "barricada", "roca", "piedra", "pilon", "bloque",
                "bolardo", "cordon", "fuente");

            // Construcciones.
            AddAll(t, SurfaceKind.Concrete, S, "muro", "pared", "losa", "pilar", "columna", "edificio", "casa", "casita",
                "bunker", "barraca", "cuartel", "comedor", "comando", "cochera", "garita", "dintel", "porton",
                "campanario", "ayuntamiento", "mansion", "torre", "techo", "cubierta", "muralla", "soportal", "pasarela",
                "fachada", "balcon", "arco", "modulo", "cierre", "cd", "centro", "piso", "escalon", "rampa", "parapeto",
                "nido", "refugio", "almacen", "hangar", "galpon", "oficina", "puesto", "iglesia");
            AddAll(t, SurfaceKind.Metal, S, "estructura", "parque");
            AddAll(t, SurfaceKind.Dirt, S, "campamento", "tienda", "carpa");
            AddAll(t, SurfaceKind.Dirt, O, "trinchera");

            // Lugares.
            AddAll(t, SurfaceKind.Concrete, P, "calle", "avenida", "asfalto", "autopista", "vereda", "acera", "plaza",
                "patio", "callejon", "escenario", "linea", "borde", "ciudad", "cuarteles", "ruta", "civica", "cruce",
                "puente", "estacionamiento", "km", "franja");
            AddAll(t, SurfaceKind.Dirt, P, "suelo", "surco", "camino", "aproximacion", "terreno", "terrain", "campo",
                "desierto", "valle", "colina", "loma", "zanja", "crater");
            AddAll(t, SurfaceKind.Grass, P, "bosque", "pradera", "jardin", "huerta");
            AddAll(t, SurfaceKind.Water, P, "agua", "rio", "lago", "charco", "estanque");
            return t;
        }

        private static void AddAll(SurfaceRuleTable table, SurfaceKind kind, SurfaceRuleTier tier, params string[] tokens)
        {
            for (int i = 0; i < tokens.Length; i++)
            {
                table.Add(tokens[i], kind, tier);
            }
        }
    }
}
