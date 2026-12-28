using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine.SceneManagement;

namespace SP.Mil.Juego
{
    // Que efecto de la familia usa cada clave del juego: siempre el mismo para la misma escena y clave, y distinto entre
    // escenas, para que jugando se vea mas catalogo que la primera ficha de cada familia.
    public static class VarianteDeEfecto
    {
        // Claves que no usan el catalogo (queda la receta del juego): las que no aguantan el presupuesto o no se leen.
        public static readonly HashSet<string> Fuera = new HashSet<string>
        {
            // La lluvia (SP.Vfx.VfxModos) pide este impacto por cada gota: el catalogo dibujaba salpicaduras de 1 a 2 m con anillos,
            // que tapaban el piso de las olas. Queda la gota del juego.
            "impacto:Agua",
        };

        static readonly Dictionary<(string, string), string> elegidas = new Dictionary<(string, string), string>();

        static Scene escenaLeida;
        static string nombreLeido;

        // Scene.name arma una cadena nueva en cada lectura: se guarda (esto corre en cada impacto).
        public static string Elegir(string clave, string fichaBase)
        {
            var escena = SceneManager.GetActiveScene();
            if (nombreLeido == null || escena != escenaLeida) { escenaLeida = escena; nombreLeido = escena.name; }
            return Elegir(nombreLeido, clave, fichaBase);
        }

        public static string Elegir(string escena, string clave, string fichaBase)
        {
            if (Fuera.Contains(clave)) return null;
            if (elegidas.TryGetValue((escena, clave), out var id)) return id;
            int guion = fichaBase.LastIndexOf('-');
            var familia = CatalogoFx.Actual.Familia(fichaBase.Substring(0, guion));
            id = familia.Count == 0 ? fichaBase : familia[(int)(Huella(escena + "|" + clave) % (uint)familia.Count)].Id;
            return elegidas[(escena, clave)] = id;
        }

        // FNV-1a: GetHashCode de string no promete el mismo valor entre ejecuciones.
        public static uint Huella(string s)
        {
            uint h = 2166136261;
            foreach (var c in s) h = (h ^ c) * 16777619;
            return h;
        }
    }
}
