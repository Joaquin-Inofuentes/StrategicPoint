using System;
using SP.Core;

namespace SP.Sonido
{
    // Como se va el tema anterior: Cruce = fundido corto sin final (entra el combate); ConFinal = suena su final y se
    // desvanece debajo de lo nuevo; EsperarFinal = suena el final entero y recien despues entra lo nuevo.
    public enum Salida { Cruce, ConFinal, EsperarFinal }

    // Pista null = silencio (el tema que sonaba termina con su final entero).
    public readonly struct MusicaPedidaEvent
    {
        public readonly Pista? Ranura;
        public readonly int Tema;
        public readonly Salida Salida;
        public MusicaPedidaEvent(Pista? ranura, int tema, Salida salida) { Ranura = ranura; Tema = tema; Salida = salida; }
    }

    public struct MomentoDeMusica
    {
        public bool Introduccion, Secuencia, Menu, Selector, Mision, CombateForzado;
    }

    // Bug #144 ("el enemigo me ve y se acciona la musica de accion"): que te vean o te persigan no cuenta. Solo los tiros que
    // pegan, y varios seguidos; y una vez adentro no se sale enseguida, para que no vaya y venga.
    public sealed class DetectorDeCombate
    {
        public const int Golpes = 3;
        public const float Ventana = 5f, SegundosSinGolpes = 10f, SegundosMinimos = 15f;
        readonly float[] ultimos = new float[Golpes];
        int cuantos;
        float ultimo, desde;
        bool activo;

        public void Golpe(float t)
        {
            ultimos[cuantos % Golpes] = t;
            cuantos++;
            ultimo = t;
            if (!activo && cuantos >= Golpes && t - ultimos[cuantos % Golpes] <= Ventana) { activo = true; desde = t; }
        }

        public bool Activo(float t)
        {
            if (activo && t - ultimo >= SegundosSinGolpes && t - desde >= SegundosMinimos) Olvidar();
            return activo;
        }

        public void Olvidar() { activo = false; cuantos = 0; }
    }

    // Decide que ranura y que tema van, y lo publica en el bus; VistaDeMusica reproduce. C# puro.
    public sealed class ControladorDeMusica
    {
        public readonly DetectorDeCombate Combate = new DetectorDeCombate();
        readonly Func<Pista, int> cantidad;
        readonly Action<MusicaPedidaEvent> publicar;
        readonly int[] turno = new int[Enum.GetValues(typeof(Pista)).Length];
        Pista? actual;

        public ControladorDeMusica(Func<Pista, int> cantidad, Action<MusicaPedidaEvent> publicar)
        {
            this.cantidad = cantidad;
            this.publicar = publicar;
        }

        public Pista? Ranura(MomentoDeMusica m, float t)
        {
            var propia = MusicaDeUsuario.Pedida(m.Introduccion, m.Secuencia);
            Pista? p = propia;
            if (p == null && m.Menu) p = m.Selector && cantidad(Pista.Selector) > 0 ? Pista.Selector : Pista.Menu;
            if (p == null && m.Mision) p = m.CombateForzado || Combate.Activo(t) ? Pista.Accion : Pista.Calma;
            if (p == Pista.Accion && cantidad(Pista.Accion) == 0) p = m.Mision ? Pista.Calma : (Pista?)null;
            return p != null && cantidad(p.Value) > 0 ? p : null;
        }

        public static Salida ComoSale(Pista? de, Pista? a)
            => a == Pista.Accion ? Salida.Cruce : de == Pista.Accion && a == Pista.Calma ? Salida.EsperarFinal : Salida.ConFinal;

        public void Paso(MomentoDeMusica m, float t)
        {
            var p = Ranura(m, t);
            if (p == actual) return;
            var salida = ComoSale(actual, p);
            actual = p;
            // Cada vez que se vuelve a una ranura le toca el tema siguiente.
            int tema = p == null ? 0 : turno[(int)p.Value]++ % cantidad(p.Value);
            publicar(new MusicaPedidaEvent(p, tema, salida));
        }
    }
}
