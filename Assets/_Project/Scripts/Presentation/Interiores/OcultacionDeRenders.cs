using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace SP.Presentation
{
    // INTERIORES (vista): la UNICA mano que deja de dibujar una pieza del escenario para destapar la vista. Cada sistema pide con su motivo; la pieza
    // se oculta mientras quede algun motivo y vuelve EXACTAMENTE a como estaba cuando se va el ultimo (antes cada ocultador guardaba su propia copia del
    // modo de sombra y dos sobre la misma pieza se pisaban). Nunca toca colliders ni activa/desactiva objetos: balas y navegacion no cambian.
    // Una pieza que proyectaba sombra la sigue proyectando (ShadowsOnly: la casa no se ilumina de golpe); una que no, deja de dibujarse del todo.
    public static class OcultacionDeRenders
    {
        public const int PorTechoRegistrado = 1, PorTechoDetectado = 2, PorPlantaDeMansion = 4;

        sealed class Entrada { public Renderer r; public ShadowCastingMode sombra; public bool forzado; public int motivos; }

        static readonly Dictionary<Renderer, Entrada> entradas = new Dictionary<Renderer, Entrada>();
        static readonly Stack<Entrada> libres = new Stack<Entrada>();
        static readonly List<Renderer> porSoltar = new List<Renderer>();

        public static int Ocultos => entradas.Count;
        public static bool EstaOculto(Renderer r) => r != null && entradas.ContainsKey(r);
        public static bool EstaOculto(Renderer r, int motivo) => r != null && entradas.TryGetValue(r, out var e) && (e.motivos & motivo) != 0;
        // El modo de sombra que tiene la pieza "de verdad" (para quien necesite leerlo mientras esta oculta).
        public static ShadowCastingMode SombraOriginal(Renderer r) => entradas.TryGetValue(r, out var e) ? e.sombra : r.shadowCastingMode;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { entradas.Clear(); }

        public static void Pedir(Renderer r, int motivo, bool ocultar)
        {
            if (r == null) return;
            entradas.TryGetValue(r, out var e);
            if (ocultar)
            {
                if (e == null)
                {
                    e = libres.Count > 0 ? libres.Pop() : new Entrada();
                    e.r = r; e.sombra = r.shadowCastingMode; e.forzado = r.forceRenderingOff; e.motivos = 0;
                    entradas[r] = e;
                    if (e.sombra == ShadowCastingMode.Off) r.forceRenderingOff = true; else r.shadowCastingMode = ShadowCastingMode.ShadowsOnly;
                }
                e.motivos |= motivo;
            }
            else if (e != null)
            {
                e.motivos &= ~motivo;
                if (e.motivos == 0) { Devolver(e); entradas.Remove(r); libres.Push(e); }
            }
        }

        static void Devolver(Entrada e)
        {
            if (e.r != null) { e.r.shadowCastingMode = e.sombra; e.r.forceRenderingOff = e.forzado; }
            e.r = null;
        }

        // Quita un motivo de todas las piezas (cambio de escena, apagar un sistema). Tambien limpia las piezas que ya no existen.
        public static void Soltar(int motivo)
        {
            porSoltar.Clear();
            foreach (var kv in entradas) { kv.Value.motivos &= ~motivo; if (kv.Value.motivos == 0 || kv.Value.r == null) porSoltar.Add(kv.Key); }
            for (int i = 0; i < porSoltar.Count; i++)
            {
                var e = entradas[porSoltar[i]];
                Devolver(e); entradas.Remove(porSoltar[i]); libres.Push(e);
            }
            porSoltar.Clear();
        }

        public static void SoltarTodo() => Soltar(~0);
    }
}
