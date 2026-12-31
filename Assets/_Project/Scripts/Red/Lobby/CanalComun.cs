using System;
using System.Collections.Generic;

namespace SP.Red.Lobby
{
    public enum TipoDeCanal { Conecto, Entro, Salio, Datos, Fallo }
    public struct PaqueteDeCanal { public TipoDeCanal Tipo; public int De; public byte[] Datos; public string Motivo; }

    // Canal donde estan todos los que miran el menu (no la sala). Todos con todos, fiable y en orden entre cada par.
    public interface ICanalComun
    {
        void Paso(float dt);
        void Enviar(int par, byte[] datos);
        bool TryRecibir(out PaqueteDeCanal p);
        void Cerrar();
    }

    public static class Canales
    {
        static Func<ICanalComun> abrir;
        // Sin Photon: red simulada dentro de esta maquina (la misma para todos los que la pidan).
        public static readonly RedDePresenciaSimulada Simulada = new RedDePresenciaSimulada();
        public static Func<ICanalComun> Abrir
        {
#if SP_FUSION
            get => abrir ?? (() => CanalFusion.Abrir());
#else
            get => abrir ?? (() => Simulada.Conectar());
#endif
            set => abrir = value;
        }
    }

    // Canal en memoria, en tiempo virtual y con semilla. Cortar() = pestaña cerrada: el resto no recibe aviso hasta que Avisar().
    public sealed class RedDePresenciaSimulada
    {
        public float Latencia = 0.08f, Variacion = 0.02f;
        public bool SinServicio;         // lo que pasa con el cupo de Photon lleno o sin internet
        public long Mensajes { get; private set; }
        public int Conectados => extremos.Count;
        double ahora;
        int proximo = 1;
        long orden;
        readonly System.Random azar = new System.Random(7);
        readonly SortedDictionary<int, Extremo> extremos = new SortedDictionary<int, Extremo>();
        readonly List<(double llega, long orden, int a, PaqueteDeCanal p)> viaje = new List<(double, long, int, PaqueteDeCanal)>();

        public ICanalComun Conectar()
        {
            var e = new Extremo { Red = this, Par = proximo++ };
            if (SinServicio) { e.Entrada.Enqueue(new PaqueteDeCanal { Tipo = TipoDeCanal.Fallo, Motivo = "sin servicio" }); e.Muerto = true; return e; }
            Mandar(e, e.Par, new PaqueteDeCanal { Tipo = TipoDeCanal.Conecto });
            foreach (var otro in extremos.Values)
            {
                Mandar(e, e.Par, new PaqueteDeCanal { Tipo = TipoDeCanal.Entro, De = otro.Par });
                Mandar(e, otro.Par, new PaqueteDeCanal { Tipo = TipoDeCanal.Entro, De = e.Par });
            }
            extremos[e.Par] = e;
            return e;
        }

        public void Avanzar(double dt)
        {
            ahora += dt;
            viaje.Sort((x, y) => x.llega != y.llega ? x.llega.CompareTo(y.llega) : x.orden.CompareTo(y.orden));
            int n = 0;
            for (; n < viaje.Count && viaje[n].llega <= ahora; n++)
                if (extremos.TryGetValue(viaje[n].a, out var d) && !d.Muerto) d.Entrada.Enqueue(viaje[n].p);
            viaje.RemoveRange(0, n);
        }

        void Mandar(Extremo de, int a, PaqueteDeCanal p)
        {
            double llega = ahora + Latencia + (azar.NextDouble() * 2 - 1) * Variacion;
            de.Ultimo.TryGetValue(a, out double antes);
            de.Ultimo[a] = llega = Math.Max(llega, antes);   // en orden
            viaje.Add((llega, orden++, a, p));
        }

        // La maquina de ese extremo desaparece sin despedirse.
        public void Cortar(ICanalComun c) => ((Extremo)c).Muerto = true;
        // El servicio se da cuenta y avisa al resto.
        public void Avisar(ICanalComun c) => Sacar((Extremo)c);

        void Sacar(Extremo e)
        {
            e.Muerto = true;
            if (!extremos.Remove(e.Par)) return;
            foreach (var otro in extremos.Values) Mandar(e, otro.Par, new PaqueteDeCanal { Tipo = TipoDeCanal.Salio, De = e.Par });
        }

        sealed class Extremo : ICanalComun
        {
            public RedDePresenciaSimulada Red;
            public int Par;
            public bool Muerto;
            public readonly Queue<PaqueteDeCanal> Entrada = new Queue<PaqueteDeCanal>();
            public readonly Dictionary<int, double> Ultimo = new Dictionary<int, double>();
            public void Paso(float dt) { }
            public void Enviar(int par, byte[] datos)
            {
                if (Muerto || !Red.extremos.ContainsKey(par)) return;
                Red.Mensajes++;
                Red.Mandar(this, par, new PaqueteDeCanal { Tipo = TipoDeCanal.Datos, De = Par, Datos = (byte[])datos.Clone() });
            }
            public bool TryRecibir(out PaqueteDeCanal p) { if (Entrada.Count > 0) { p = Entrada.Dequeue(); return true; } p = default; return false; }
            public void Cerrar() => Red.Sacar(this);
        }
    }
}
