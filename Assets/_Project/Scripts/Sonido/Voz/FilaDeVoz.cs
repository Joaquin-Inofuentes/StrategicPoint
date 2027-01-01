using System;
using System.Collections.Generic;

namespace SP.Sonido.Voz
{
    public enum CargaDeClip { SinCargar, Cargando, Cargado, Fallo }

    // Modelo (C# puro): las piezas de una frase esperan en orden a que su clip termine de cargar (en web tarda). Se piden todas al
    // entrar; una que no llega en EsperaMaxima se saltea, para no dejar la voz trabada.
    public sealed class FilaDeVoz
    {
        public const float EsperaMaxima = 6f;

        readonly Func<string, CargaDeClip> estado;
        readonly Action<string> pedir;
        readonly Func<float> reloj;
        readonly Queue<string> cola = new Queue<string>();
        string proxima;
        float desde;

        public FilaDeVoz(Func<string, CargaDeClip> estado, Action<string> pedir, Func<float> reloj)
        { this.estado = estado; this.pedir = pedir; this.reloj = reloj; }

        public Action<string, string> AlSaltear;   // una pieza que no se pudo decir: queda en el registro

        // Mientras haya algo esperando, la voz NO termino (aunque la fuente todavia no suene).
        public bool Pendiente => proxima != null || cola.Count > 0;

        public void Poner(IReadOnlyList<string> rutas)
        {
            Vaciar();
            foreach (var r in rutas) { pedir(r); cola.Enqueue(r); }
        }

        public void Vaciar() { cola.Clear(); proxima = null; }

        // La pieza que ya se puede reproducir, o null si hay que seguir esperando (o no queda nada).
        public string Siguiente()
        {
            if (proxima == null)
            {
                if (cola.Count == 0) return null;
                proxima = cola.Dequeue(); desde = reloj();
            }
            var e = estado(proxima);
            if (e == CargaDeClip.Cargado) { var lista = proxima; proxima = null; return lista; }
            if (e == CargaDeClip.Fallo || reloj() - desde > EsperaMaxima) { AlSaltear?.Invoke(proxima, e.ToString()); proxima = null; return null; }
            if (e == CargaDeClip.SinCargar) pedir(proxima);
            return null;
        }
    }

    // Memoria: quedan cargados los ultimos clips usados; los que sobran se devuelven para soltar sus datos.
    public sealed class ClipsRecientes
    {
        public const int Tope = 40;
        readonly List<string> orden = new List<string>();

        public int Cantidad => orden.Count;
        public IReadOnlyList<string> Todos => orden;

        public string Usar(string ruta)
        {
            orden.Remove(ruta);
            orden.Add(ruta);
            if (orden.Count <= Tope) return null;
            var sobra = orden[0];
            orden.RemoveAt(0);
            return sobra;
        }

        public void Vaciar() => orden.Clear();
    }

    // Que clips de voz hay y cuanto dura cada uno (Audio/Voces/duraciones.txt, lo escribe el generador). Permite saber si algo se
    // puede decir sin cargar nada.
    public sealed class TablaDeDuraciones
    {
        readonly Dictionary<string, float> segundos = new Dictionary<string, float>(StringComparer.Ordinal);

        public TablaDeDuraciones(string texto)
        {
            foreach (var l in (texto ?? "").Split('\n'))
            {
                var p = l.TrimEnd('\r').Split('\t');
                if (p.Length == 2 && float.TryParse(p[1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var s))
                    segundos["Audio/" + p[0]] = s;
            }
        }

        public int Cantidad => segundos.Count;
        public bool Existe(string ruta) => segundos.ContainsKey(ruta);
        public float Total(IReadOnlyList<string> rutas)
        {
            float t = 0f;
            foreach (var r in rutas) if (segundos.TryGetValue(r, out var s)) t += s;
            return t;
        }
    }
}
