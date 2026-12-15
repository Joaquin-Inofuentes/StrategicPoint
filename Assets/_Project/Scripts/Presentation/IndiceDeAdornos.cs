using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SP.Presentation
{
    // Pedido "picos de ms con muchos cohetes": cada derrumbe (ObstacleMarker.OcultarAdornosHuerfanos) buscaba los adornos sueltos que quedaban sin
    // apoyo recorriendo TODOS los renderers de la escena (FindObjectsByType + Renderer.bounds de cada uno): 20-55 ms por derrumbe en la build.
    // Este indice reparte una sola vez (al cargar el nivel, ver PrecalentadoDeCombate) los renderers en celdas de 8 m; la consulta solo mira las celdas
    // que toca la caja del derrumbe. Los filtros caros (soldado, canvas, rigidbody...) siguen aplicandose DESPUES, solo a los pocos candidatos.
    // Solo entran renderers que pueden ser un adorno: activos y habilitados, no particulas/estelas/lineas/sprites, no decals de piso (techo <= 0,15 m).
    // Si se carga una escena aditiva despues de armarlo, se vuelve a armar en la proxima consulta.
    public static class IndiceDeAdornos
    {
        const float Celda = 8f;
        const float MaxTamanoEnCeldas = 40f;   // un renderer mas grande (suelos, fondos) va a la lista de "grandes", que se mira siempre
        struct Entrada { public Renderer R; public Bounds B; }
        static readonly List<Entrada> entradas = new List<Entrada>(32768);
        static readonly List<Entrada> grandes = new List<Entrada>(64);
        static readonly Dictionary<long, List<int>> celdas = new Dictionary<long, List<int>>(8192);
        static int[] vistos = new int[0]; static int consulta;
        static bool listo; static int escenasAlArmar = -1;
        public static int Cantidad => entradas.Count + grandes.Count;
        public static float MsDeConstruccion { get; private set; }
        public static int Construcciones { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { entradas.Clear(); grandes.Clear(); celdas.Clear(); listo = false; escenasAlArmar = -1; MsDeConstruccion = 0f; Construcciones = 0; consulta = 0; }

        public static void Invalidar() { listo = false; }

        static long Clave(int x, int z) => ((long)x << 32) ^ (uint)z;

        public static void Construir()
        {
            if (!Application.isPlaying) return;
            var reloj = System.Diagnostics.Stopwatch.StartNew();
            entradas.Clear(); grandes.Clear(); celdas.Clear();
            foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsInactive.Exclude))
            {
                if (r == null || !r.enabled || r is ParticleSystemRenderer || r is TrailRenderer || r is LineRenderer || r is SpriteRenderer) continue;
                var b = r.bounds;
                if (b.max.y <= 0.15f) continue;                       // decals de piso
                var e = new Entrada { R = r, B = b };
                if (Mathf.Max(b.size.x, b.size.y, b.size.z) > MaxTamanoEnCeldas) { grandes.Add(e); continue; }
                int idx = entradas.Count; entradas.Add(e);
                int x0 = Mathf.FloorToInt(b.min.x / Celda), x1 = Mathf.FloorToInt(b.max.x / Celda);
                int z0 = Mathf.FloorToInt(b.min.z / Celda), z1 = Mathf.FloorToInt(b.max.z / Celda);
                for (int x = x0; x <= x1; x++)
                    for (int z = z0; z <= z1; z++)
                    {
                        long k = Clave(x, z);
                        if (!celdas.TryGetValue(k, out var l)) { l = new List<int>(8); celdas[k] = l; }
                        l.Add(idx);
                    }
            }
            if (vistos.Length < entradas.Count) vistos = new int[entradas.Count + 1024];
            listo = true; escenasAlArmar = SceneManager.sceneCount; Construcciones++;
            MsDeConstruccion = (float)reloj.Elapsed.TotalMilliseconds;
        }

        // Agrega a 'destino' los renderers que pueden tocar 'caja' (los filtros finos los aplica quien llama).
        public static void Candidatos(Bounds caja, List<Renderer> destino)
        {
            if (!listo || escenasAlArmar != SceneManager.sceneCount) Construir();
            consulta++;
            int x0 = Mathf.FloorToInt(caja.min.x / Celda), x1 = Mathf.FloorToInt(caja.max.x / Celda);
            int z0 = Mathf.FloorToInt(caja.min.z / Celda), z1 = Mathf.FloorToInt(caja.max.z / Celda);
            for (int x = x0; x <= x1; x++)
                for (int z = z0; z <= z1; z++)
                {
                    if (!celdas.TryGetValue(Clave(x, z), out var l)) continue;
                    for (int i = 0; i < l.Count; i++)
                    {
                        int idx = l[i];
                        if (vistos[idx] == consulta) continue;
                        vistos[idx] = consulta;
                        var e = entradas[idx];
                        if (e.R == null) continue;
                        destino.Add(e.R);
                    }
                }
            for (int i = 0; i < grandes.Count; i++) if (grandes[i].R != null) destino.Add(grandes[i].R);
        }
    }
}
