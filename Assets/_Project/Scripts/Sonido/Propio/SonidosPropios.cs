using System.Collections.Generic;
using UnityEngine;
using SP.Core;
using SP.Presentation;

namespace SP.Sonido
{
    // sub37: banco de sonidos recreados con sintesis propia (Tools/Sonido/generar_sonidos.py). Cada sonido tiene 10 variantes en
    // Resources/Audio/Propio/<Clave>/vNN/<Clave>.wav y el indice dice cual(es) suenan. La eleccion es un DATO: la columna
    // "elegidas" de indice.txt, o lo que el jugador marque en GALERIAS > SONIDOS (se guarda en PlayerPrefs). 0 = el sonido anterior.
    public static class SonidosPropios
    {
        public const int Variantes = 10;
        public const string Raiz = "Audio/Propio/", Indice = "Audio/Propio/indice", PrefijoDePref = "sp.sonido.";

        public sealed class Ficha
        {
            public string Clave, Familia;
            public int[] DeFabrica;                       // elegidas por medicion (1..10)
            public int[] Elegidas;                        // las vigentes (pueden venir del jugador); vacio = sonido anterior
            public string[] Medidas = new string[Variantes];   // "sonoridad/pico/centroide/duracion" de cada variante
            public AudioClip[] Clips;                     // los clips vigentes ya cargados (null = sin cargar)
        }

        static readonly Dictionary<string, Ficha> fichas = new Dictionary<string, Ficha>();
        static readonly List<Ficha> lista = new List<Ficha>();
        static bool leido;

        // Para oir o medir el sonido ANTERIOR sin cambiar la eleccion (galeria y pruebas).
        public static bool SoloAnteriores;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { fichas.Clear(); lista.Clear(); leido = false; SoloAnteriores = AntesPorEntorno; }

        // Para grabar "antes y despues" con el mismo ejecutable: SP_SONIDO_ANTERIOR=1 deja el banco y las colas apagados.
        public static bool AntesPorEntorno => System.Environment.GetEnvironmentVariable("SP_SONIDO_ANTERIOR") == "1";

        public static IReadOnlyList<Ficha> Todas { get { Leer(); return lista; } }

        public static Ficha De(string clave)
        {
            Leer();
            return clave != null && fichas.TryGetValue(clave, out var f) ? f : null;
        }

        static void Leer()
        {
            if (leido) return;
            leido = true;
            var texto = RecursosCache.Cargar<TextAsset>(Indice);
            if (texto == null) return;
            foreach (var cruda in texto.text.Split('\n'))
            {
                var linea = cruda.Trim();
                if (linea.Length == 0 || linea[0] == '#') continue;
                var p = linea.Split('|');
                if (p.Length < 3) continue;
                var f = new Ficha { Clave = p[0], Familia = p[1], DeFabrica = Numeros(p[2]) };
                if (p.Length > 3)
                {
                    var m = p[3].Split(';');
                    for (int i = 0; i < Variantes && i < m.Length; i++) f.Medidas[i] = m[i];
                }
                f.Elegidas = f.DeFabrica;
                if (Application.isPlaying && PlayerPrefs.HasKey(PrefijoDePref + f.Clave)) f.Elegidas = Numeros(PlayerPrefs.GetString(PrefijoDePref + f.Clave));
                fichas[f.Clave] = f;
                lista.Add(f);
            }
        }

        static int[] Numeros(string s)
        {
            var r = new List<int>();
            foreach (var t in s.Split(','))
                if (int.TryParse(t.Trim(), out int v) && v >= 1 && v <= Variantes && !r.Contains(v)) r.Add(v);
            return r.ToArray();
        }

        public static string Ruta(string clave, int variante) => Raiz + clave + "/v" + variante.ToString("00") + "/" + clave;

        // Una variante concreta (galeria, pruebas). El clip se llama igual que la clave.
        public static AudioClip Variante(string clave, int variante) => RecursosCache.Cargar<AudioClip>(Ruta(clave, variante));

        // Los clips que suenan hoy para esta clave; vacio si no hay banco o si se eligio el sonido anterior.
        public static AudioClip[] Vigentes(string clave)
        {
            var f = De(clave);
            if (f == null || SoloAnteriores) return System.Array.Empty<AudioClip>();
            if (f.Clips == null)
            {
                var l = new List<AudioClip>(f.Elegidas.Length);
                foreach (int v in f.Elegidas) { var c = Variante(clave, v); if (c != null) l.Add(c); }
                if (l.Count == 0 && PaquetesWeb.EnCamino(Raiz + clave)) return System.Array.Empty<AudioClip>();   // web: todavia esta bajando
                f.Clips = l.ToArray();
            }
            return f.Clips;
        }

        // El clip a reproducir (rota entre las elegidas si hay varias: pasos, impactos, gemidos). null = usar el anterior.
        public static AudioClip Clip(string clave)
        {
            var c = Vigentes(clave);
            return c.Length == 0 ? null : c.Length == 1 ? c[0] : c[AudioDirector.AzarDeSonido.Next(c.Length)];
        }

        // Cambia la eleccion: 1..10 = esa variante, 0 = sonido anterior, -1 = volver a la de fabrica. Se guarda en este equipo.
        public static void Elegir(string clave, int variante)
        {
            var f = De(clave);
            if (f == null) return;
            if (variante < 0) { f.Elegidas = f.DeFabrica; if (Application.isPlaying) PlayerPrefs.DeleteKey(PrefijoDePref + clave); }
            else
            {
                f.Elegidas = variante == 0 ? System.Array.Empty<int>() : new[] { Mathf.Clamp(variante, 1, Variantes) };
                if (Application.isPlaying) PlayerPrefs.SetString(PrefijoDePref + clave, variante == 0 ? "0" : f.Elegidas[0].ToString());
            }
            f.Clips = null;
        }

        public static bool EsElegida(string clave, int variante)
        {
            var f = De(clave);
            return f != null && (variante == 0 ? f.Elegidas.Length == 0 : System.Array.IndexOf(f.Elegidas, variante) >= 0);
        }

        // ---------------------------------------------------------------- quien usa cada clave
        static readonly Dictionary<SfxKind, string> nombresDeSfx = new Dictionary<SfxKind, string>();
        static readonly Dictionary<SonidoTotal, string> nombresDeTotal = new Dictionary<SonidoTotal, string>();

        // Nombres ya armados: pedirlos no reserva memoria (antes cada Get hacia kind.ToString()).
        public static string ClaveDe(SfxKind k)
        {
            if (!nombresDeSfx.TryGetValue(k, out var n)) nombresDeSfx[k] = n = k.ToString();
            return n;
        }

        public static string ClaveDe(SonidoTotal s)
        {
            if (!nombresDeTotal.TryGetValue(s, out var n)) nombresDeTotal[s] = n = "Total_" + s;
            return n;
        }

        // El clip que el JUEGO reproduce para una clave, por su camino real (con sus horneados). null si la clave no es de nadie.
        public static AudioClip ComoSuenaEnJuego(string clave)
        {
            if (clave.StartsWith("Total_")) return System.Enum.TryParse(clave.Substring(6), out SonidoTotal s) ? SintesisTotal.Clip(s) : null;
            if (clave.StartsWith("Zombi_")) return SP.Zombis.SonidosZombi.Clip(clave.Substring(6));
            if (clave.StartsWith("Shot_")) return System.Enum.TryParse(clave.Substring(5), out SP.Combat.WeaponKind w) ? GenericSfx.GetWeaponShot(w) : null;
            if (clave.StartsWith("Reload_")) return System.Enum.TryParse(clave.Substring(7), out SP.Combat.WeaponKind w) ? GenericSfx.GetWeaponReload(w) : null;
            if (clave.StartsWith("Draw_")) return System.Enum.TryParse(clave.Substring(5), out SP.Combat.WeaponKind w) ? GenericSfx.GetWeaponDraw(w) : null;
            if (clave.StartsWith("Dry_")) return System.Enum.TryParse(clave.Substring(4), out SP.Combat.WeaponKind w) ? GenericSfx.GetWeaponDry(w) : null;
            return System.Enum.TryParse(clave, out SfxKind k) ? GenericSfx.Get(k) : null;
        }

        public static AudioClip Anterior(string clave)
        {
            bool antes = SoloAnteriores;
            SoloAnteriores = true;
            try { return ComoSuenaEnJuego(clave); }
            finally { SoloAnteriores = antes; }
        }
    }
}
