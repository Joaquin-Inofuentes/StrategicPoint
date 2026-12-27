using System;

namespace SP.Ai.Goap
{
    // Nucleo GOAP sin dependencias de Unity. El mundo es un campo de bits (hasta 64 hechos), las acciones son
    // (precondicion, efecto, costo) y la busqueda es A* hacia adelante sobre arreglos preasignados: despues del
    // constructor no asigna memoria. La busqueda se puede cortar y retomar (presupuesto de nodos por cuadro).
    public sealed class AccionGoap
    {
        public readonly string Nombre;
        public ulong ReqMascara, ReqValor, EfMascara, EfValor;
        public readonly float CostoBase;

        public AccionGoap(string nombre, float costoBase) { Nombre = nombre; CostoBase = costoBase; }

        public AccionGoap Requiere(ulong hecho, bool valor = true)
        {
            ReqMascara |= hecho; ReqValor = valor ? ReqValor | hecho : ReqValor & ~hecho; return this;
        }

        public AccionGoap Produce(ulong hecho, bool valor = true)
        {
            EfMascara |= hecho; EfValor = valor ? EfValor | hecho : EfValor & ~hecho; return this;
        }

        public bool Aplicable(ulong estado) => (estado & ReqMascara) == ReqValor;
        public ulong Aplicar(ulong estado) => (estado & ~EfMascara) | EfValor;
    }

    public readonly struct MetaGoap
    {
        public readonly string Nombre;
        public readonly ulong Mascara, Valor;
        public MetaGoap(string nombre, ulong mascara, ulong valor) { Nombre = nombre; Mascara = mascara; Valor = valor; }
        public bool Cumplida(ulong estado) => (estado & Mascara) == Valor;
    }

    public enum Busqueda { Inactiva, EnCurso, Exito, SinPlan }

    public sealed class Planificador
    {
        public const int LargoMaximoDePlan = 6;

        readonly ulong[] estados;
        readonly float[] g, f, fEnMonton;   // fEnMonton: f con la que entro cada entrada (para descartar las viejas)
        readonly int[] padre, accion, profundidad, monton;
        // tabla hash estado -> nodo, con sello de generacion para no limpiarla entre busquedas
        readonly int[] tabla, sello;
        readonly int mascaraTabla;
        readonly float[] costos = new float[64];
        readonly int[] plan = new int[LargoMaximoDePlan];
        AccionGoap[] acciones;
        MetaGoap meta;
        float costoMinimo;
        int efectosMaximos, generacion, nNodos, nMonton;

        public Busqueda Estado { get; private set; }
        public int LargoDelPlan { get; private set; }
        public float CostoDelPlan { get; private set; }
        public int NodosExpandidos { get; private set; }
        public int AccionDelPlan(int i) => plan[i];

        public Planificador(int capacidadDeNodos = 512)
        {
            estados = new ulong[capacidadDeNodos];
            g = new float[capacidadDeNodos];
            f = new float[capacidadDeNodos];
            padre = new int[capacidadDeNodos];
            accion = new int[capacidadDeNodos];
            profundidad = new int[capacidadDeNodos];
            monton = new int[capacidadDeNodos * 4];
            fEnMonton = new float[capacidadDeNodos * 4];
            int t = 16;
            while (t < capacidadDeNodos * 2) t <<= 1;
            tabla = new int[t];
            sello = new int[t];
            mascaraTabla = t - 1;
        }

        // costosActuales: costo por accion en esta busqueda (null = CostoBase). Un costo negativo o infinito la deshabilita.
        public void Empezar(ulong inicio, in MetaGoap objetivo, AccionGoap[] disponibles, float[] costosActuales = null)
        {
            if (disponibles.Length > costos.Length) throw new ArgumentException("demasiadas acciones (maximo 64)");
            acciones = disponibles;
            meta = objetivo;
            costoMinimo = float.MaxValue;
            efectosMaximos = 1;
            for (int i = 0; i < acciones.Length; i++)
            {
                float c = costosActuales != null ? costosActuales[i] : acciones[i].CostoBase;
                if (c < 0f || float.IsNaN(c)) c = float.PositiveInfinity;
                costos[i] = c;
                if (c < costoMinimo) costoMinimo = c;
                efectosMaximos = Math.Max(efectosMaximos, Bits(acciones[i].EfMascara));
            }
            if (costoMinimo == float.MaxValue) costoMinimo = 0f;
            generacion++;
            nNodos = 0; nMonton = 0;
            LargoDelPlan = 0; CostoDelPlan = 0f; NodosExpandidos = 0;
            Estado = Busqueda.EnCurso;
            Insertar(inicio, 0f, -1, -1, 0);
        }

        // Expande hasta maxNodos nodos. Devuelve Exito / SinPlan cuando termina.
        public Busqueda Avanzar(int maxNodos)
        {
            if (Estado != Busqueda.EnCurso) return Estado;
            int usados = 0;
            while (usados < maxNodos)
            {
                if (nMonton == 0) return Estado = Busqueda.SinPlan;
                float fCima;
                int n = Sacar(out fCima);
                if (fCima > f[n] + 0.0001f) continue;   // entrada vieja: el nodo se mejoro despues
                usados++;
                NodosExpandidos++;
                ulong s = estados[n];
                if (meta.Cumplida(s)) { Reconstruir(n); return Estado = Busqueda.Exito; }
                if (profundidad[n] >= LargoMaximoDePlan) continue;
                for (int i = 0; i < acciones.Length; i++)
                {
                    var a = acciones[i];
                    if (float.IsPositiveInfinity(costos[i]) || !a.Aplicable(s)) continue;
                    ulong s2 = a.Aplicar(s);
                    if (s2 == s) continue;
                    Insertar(s2, g[n] + costos[i], n, i, profundidad[n] + 1);
                }
            }
            return Estado;
        }

        public void Cancelar() => Estado = Busqueda.Inactiva;

        static int Bits(ulong v) { int n = 0; while (v != 0) { v &= v - 1; n++; } return n; }

        float Heuristica(ulong s) => Bits((s ^ meta.Valor) & meta.Mascara) * costoMinimo / efectosMaximos;

        void Insertar(ulong s, float costo, int desde, int conAccion, int prof)
        {
            int h = (int)((s * 0x9E3779B97F4A7C15UL) >> 40) & mascaraTabla;
            while (sello[h] == generacion)
            {
                int n = tabla[h];
                if (estados[n] == s)
                {
                    if (costo >= g[n]) return;
                    g[n] = costo; f[n] = costo + Heuristica(s); padre[n] = desde; accion[n] = conAccion; profundidad[n] = prof;
                    Meter(n);
                    return;
                }
                h = (h + 1) & mascaraTabla;
            }
            if (nNodos >= estados.Length) return;   // tope de memoria: se descarta
            int nuevo = nNodos++;
            sello[h] = generacion; tabla[h] = nuevo;
            estados[nuevo] = s; g[nuevo] = costo; f[nuevo] = costo + Heuristica(s);
            padre[nuevo] = desde; accion[nuevo] = conAccion; profundidad[nuevo] = prof;
            Meter(nuevo);
        }

        // Monton binario de indices de nodo ordenado por la f con la que entraron.
        void Meter(int n)
        {
            if (nMonton >= monton.Length) return;
            float valor = f[n];
            int i = nMonton++;
            while (i > 0)
            {
                int p = (i - 1) >> 1;
                if (fEnMonton[p] <= valor) break;
                monton[i] = monton[p]; fEnMonton[i] = fEnMonton[p]; i = p;
            }
            monton[i] = n; fEnMonton[i] = valor;
        }

        int Sacar(out float fCima)
        {
            int cima = monton[0];
            fCima = fEnMonton[0];
            int ultimo = monton[--nMonton];
            float valor = fEnMonton[nMonton];
            int i = 0;
            while (true)
            {
                int h = i * 2 + 1;
                if (h >= nMonton) break;
                if (h + 1 < nMonton && fEnMonton[h + 1] < fEnMonton[h]) h++;
                if (valor <= fEnMonton[h]) break;
                monton[i] = monton[h]; fEnMonton[i] = fEnMonton[h]; i = h;
            }
            if (nMonton > 0) { monton[i] = ultimo; fEnMonton[i] = valor; }
            return cima;
        }

        void Reconstruir(int n)
        {
            CostoDelPlan = g[n];
            int largo = profundidad[n];
            LargoDelPlan = largo;
            for (int i = largo - 1; i >= 0; i--) { plan[i] = accion[n]; n = padre[n]; }
        }
    }
}
