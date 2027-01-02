using System;
using System.Collections.Generic;

namespace SP.Sonido.Voz
{
    // La vista que sabe reproducir: el controlador no conoce nada de Unity.
    public interface ISalidaDeVoz
    {
        bool Sonando { get; }                                  // tambien mientras esta en pausa
        void Reproducir(IReadOnlyList<string> clips, bool enPausaTambien);
        void Cortar();
    }

    // Controlador (C# puro): una sola voz a la vez. Aviso < guia (tutorial) < historia. Algo de menor prioridad no corta lo que
    // suena: la guia y el dialogo esperan su turno, el aviso se pierde. No repite la misma frase antes de unos segundos.
    public sealed class ControladorDeVoz
    {
        public const float SegundosSinRepetir = 8f, SegundosEntreOrdenes = 1.2f;
        public const int Ordenes = 6;

        readonly ArmadoDeFrases armado;
        readonly ISalidaDeVoz salida;
        readonly Func<float> reloj;
        readonly Func<string, bool> existe;
        readonly Dictionary<string, float> dichas = new Dictionary<string, float>();
        readonly List<(List<string> clips, PrioridadDeVoz prioridad, bool enPausa)> cola = new List<(List<string>, PrioridadDeVoz, bool)>();
        PrioridadDeVoz actual;
        int turno;
        float ultimaOrden = -100f;

        public readonly List<string> SinVoz = new List<string>();
        public Func<IQuienPuedeHablar> Quien = () => QuienHabla.Todos;

        public ControladorDeVoz(ArmadoDeFrases armado, Func<string, bool> existe, ISalidaDeVoz salida, Func<float> reloj)
        { this.armado = armado; this.existe = existe; this.salida = salida; this.reloj = reloj; }

        public void Recibir(DialogoEvent e)
        {
            if (!Quien().Dialogos) return;
            var clips = e.Id != null && existe("Audio/" + e.Id) ? new List<string> { "Audio/" + e.Id } : armado.Resolver(e.Texto);
            if (clips == null)
            {
                if (!string.IsNullOrEmpty(e.Texto) && SinVoz.Count < 200 && !SinVoz.Contains(e.Texto)) SinVoz.Add(e.Texto);
                return;
            }
            var huella = string.Join("+", clips);
            bool deEscena = e.Id != null || e.EnPausaTambien;   // releer una pagina o repetir una toma siempre suena
            if (!deEscena && dichas.TryGetValue(huella, out var t) && reloj() - t < SegundosSinRepetir) return;
            if (e.Encadenado && (salida.Sonando || cola.Count > 0)) { cola.Add((clips, e.Prioridad, e.EnPausaTambien)); dichas[huella] = reloj(); return; }
            if (salida.Sonando && e.Prioridad < actual)
            {
                // un aviso que se pierde no cuenta como dicho: puede volver a pedirse
                if (e.Prioridad >= PrioridadDeVoz.Guia) { dichas[huella] = reloj(); cola.RemoveAll(x => x.prioridad == e.Prioridad); cola.Add((clips, e.Prioridad, e.EnPausaTambien)); }
                return;
            }
            dichas[huella] = reloj();
            cola.RemoveAll(x => x.prioridad <= e.Prioridad);
            Sonar(clips, e.Prioridad, e.EnPausaTambien);
        }

        public void Orden()
        {
            if (!Quien().Ordenes) return;
            if (reloj() - ultimaOrden < SegundosEntreOrdenes || salida.Sonando && actual > PrioridadDeVoz.Aviso) return;
            var clip = ArmadoDeFrases.Voces + "orden_" + (turno % Ordenes + 1);
            if (!existe(clip)) return;
            turno++; ultimaOrden = reloj();
            Sonar(new List<string> { clip }, PrioridadDeVoz.Aviso, false);
        }

        public void Callar()
        {
            cola.Clear();
            actual = 0;
            salida.Cortar();
        }

        // La vista lo llama cada cuadro: cuando queda libre sigue la cola.
        public void Paso()
        {
            if (cola.Count == 0 || salida.Sonando) return;
            var (clips, prioridad, enPausa) = cola[0];
            cola.RemoveAt(0);
            Sonar(clips, prioridad, enPausa);
        }

        void Sonar(List<string> clips, PrioridadDeVoz prioridad, bool enPausa)
        {
            actual = prioridad;
            salida.Reproducir(clips, enPausa);
        }
    }
}
