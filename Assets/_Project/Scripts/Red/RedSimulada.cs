using System;
using System.Collections.Generic;

namespace SP.Red
{
    // Red en memoria con latencia, variacion y perdida, en tiempo virtual (avanza con Avanzar(dt)) y con semilla: las pruebas son
    // repetibles. Lo no fiable se pierde y se desordena; lo fiable se reenvia hasta llegar y se entrega en orden.
    public sealed class RedSimulada : IServicioDeSalas
    {
        public const int MaximoPorSala = IdsDeJugador.Maximo;

        public float Latencia = 0.08f;    // segundos de ida
        public float Variacion = 0.02f;   // +- sobre la latencia
        public float Perdida;             // 0..1 por envio
        public float Ahora { get; private set; }
        public int Perdidos { get; private set; }
        public long BytesDelAnfitrion { get; private set; }
        public long BytesDeClientes { get; private set; }
        public bool EsSimulado => true;

        sealed class Sala
        {
            public Extremo Anfitrion;
            public readonly Dictionary<int, Extremo> Clientes = new Dictionary<int, Extremo>();
            public int Proximo = 1;
        }

        sealed class EnViaje { public float Llega; public long Orden; public Extremo Destino; public Paquete Paquete; }

        readonly Dictionary<string, Sala> salas = new Dictionary<string, Sala>();
        readonly List<EnViaje> viajando = new List<EnViaje>();
        readonly System.Random azar;
        long orden;

        public RedSimulada(int semilla = 1) => azar = new System.Random(semilla);

        public ITransporte Crear()
        {
            string codigo;
            do codigo = CodigoDeSala.Nuevo(azar); while (salas.ContainsKey(codigo));
            var e = new Extremo { Red = this, EsAnfitrion = true, Codigo = codigo, Par = 0 };
            salas[codigo] = new Sala { Anfitrion = e };
            return e;
        }

        public ITransporte Unirse(string codigo)
        {
            codigo = CodigoDeSala.Normalizar(codigo);
            var e = new Extremo { Red = this, Codigo = codigo, Par = -1 };
            if (!salas.TryGetValue(codigo, out var sala)) { Fallar(e, "No hay ninguna sala con el codigo " + codigo); return e; }
            if (sala.Clientes.Count >= MaximoPorSala - 1) { Fallar(e, SesionEnRed.SalaLlena); return e; }
            e.Par = sala.Proximo++;
            sala.Clientes[e.Par] = e;
            Mandar(e, sala.Anfitrion, new Paquete { Tipo = TipoDePaquete.Entro, De = e.Par }, true);
            return e;
        }

        void Fallar(Extremo e, string motivo) => e.Entrada.Enqueue(new Paquete { Tipo = TipoDePaquete.Fallo, Motivo = motivo });

        public void Avanzar(float dt)
        {
            Ahora += dt;
            viajando.Sort((a, b) => a.Llega != b.Llega ? a.Llega.CompareTo(b.Llega) : a.Orden.CompareTo(b.Orden));
            int n = 0;
            while (n < viajando.Count && viajando[n].Llega <= Ahora)
            {
                var v = viajando[n++];
                if (!v.Destino.Cerrado) v.Destino.Entrada.Enqueue(v.Paquete);
            }
            viajando.RemoveRange(0, n);
        }

        void Mandar(Extremo origen, Extremo destino, Paquete p, bool fiable)
        {
            float demora = Latencia + (float)(azar.NextDouble() * 2.0 - 1.0) * Variacion;
            while (azar.NextDouble() < Perdida)
            {
                Perdidos++;
                if (!fiable) return;
                demora += Latencia * 2f + 0.02f;   // reenvio
            }
            float llega = Ahora + Math.Max(0f, demora);
            if (fiable)
            {
                origen.UltimaFiable.TryGetValue(destino, out float antes);
                llega = Math.Max(llega, antes);
                origen.UltimaFiable[destino] = llega;
            }
            viajando.Add(new EnViaje { Llega = llega, Orden = orden++, Destino = destino, Paquete = p });
        }

        sealed class Extremo : ITransporte
        {
            public RedSimulada Red;
            public bool EsAnfitrion { get; set; }
            public string Codigo { get; set; }
            public int Par;
            public bool Cerrado;
            public readonly Queue<Paquete> Entrada = new Queue<Paquete>();
            public readonly Dictionary<Extremo, float> UltimaFiable = new Dictionary<Extremo, float>();

            public void Paso(float dt) { }   // el reloj lo mueve la red (una sola vez por cuadro)

            public void Enviar(int par, byte[] datos, bool fiable)
            {
                if (Cerrado || !Red.salas.TryGetValue(Codigo, out var sala)) return;
                Extremo destino;
                if (EsAnfitrion) { if (!sala.Clientes.TryGetValue(par, out destino)) return; Red.BytesDelAnfitrion += datos.Length; }
                else { if (!sala.Clientes.ContainsKey(Par)) return; destino = sala.Anfitrion; Red.BytesDeClientes += datos.Length; }
                Red.Mandar(this, destino, new Paquete { Tipo = TipoDePaquete.Datos, De = Par, Datos = (byte[])datos.Clone() }, fiable);
            }

            public bool TryRecibir(out Paquete p)
            {
                if (Entrada.Count > 0) { p = Entrada.Dequeue(); return true; }
                p = default;
                return false;
            }

            public void Expulsar(int par)
            {
                if (!EsAnfitrion || !Red.salas.TryGetValue(Codigo, out var sala) || !sala.Clientes.TryGetValue(par, out var c)) return;
                sala.Clientes.Remove(par);
                Red.Mandar(this, c, new Paquete { Tipo = TipoDePaquete.Salio, De = 0, Motivo = "El anfitrion te saco de la sala" }, true);
            }

            public void Cerrar()
            {
                if (Cerrado) return;
                if (Red.salas.TryGetValue(Codigo, out var sala))
                {
                    if (EsAnfitrion)
                    {
                        foreach (var c in sala.Clientes.Values) Red.Mandar(this, c, new Paquete { Tipo = TipoDePaquete.Salio, De = 0, Motivo = "El anfitrion cerro la sala" }, true);
                        Red.salas.Remove(Codigo);
                    }
                    else if (sala.Clientes.Remove(Par)) Red.Mandar(this, sala.Anfitrion, new Paquete { Tipo = TipoDePaquete.Salio, De = Par }, true);
                }
                Cerrado = true;
                Entrada.Clear();
            }
        }
    }
}
