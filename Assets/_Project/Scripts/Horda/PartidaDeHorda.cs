using System;
using System.Collections.Generic;
using SP.Zombis.Olas;

namespace SP.Horda
{
    public enum FaseDeHorda { Preparacion, Ola, Terminada }

    // Reglas de la supervivencia por olas, sin escena ni reloj de Unity: preparacion -> ola -> preparacion, hasta que no quede nadie.
    // El director le cuenta cuantos infectados y cuantos propios quedan, y ella dice que sale y cuando.
    public sealed class PartidaDeHorda
    {
        public const float SegundosDePreparacion = 25f, SegundosSinNadie = 2f, SegundosDeRezagados = 60f;
        public const int TopeDeVivos = 22, PremioBase = 40, PremioPorOla = 10;

        readonly System.Random azar;
        readonly List<EspecieDeInfectado> porSalir = new List<EspecieDeInfectado>();
        float proximo, sinNadie, sinNovedad;
        int vivosAntes;

        public FaseDeHorda Fase { get; private set; } = FaseDeHorda.Preparacion;
        public int Ola { get; private set; }          // la que esta en curso o la ultima jugada
        public int Superadas { get; private set; }
        public int Bajas { get; private set; }
        public float Reloj { get; private set; } = SegundosDePreparacion;
        public float Transcurrido { get; private set; }
        public int Vivos { get; private set; }
        public int Faltan => faltanAfuera > 0 ? faltanAfuera : porSalir.Count + Vivos;

        public event Action<int> Empezo;              // ola
        public event Action<int, int> Supero;         // ola, premio
        public event Action Termino;

        readonly int semilla;
        public PartidaDeHorda(int semilla) { this.semilla = semilla; azar = new System.Random(semilla); }

        // Lo que cambia en la ola en curso (o en la que viene): niebla, mas campaneros, bajas que pagan la mitad o infectados mas duros.
        public Marea Marea { get; private set; }
        public Marea MareaDe(int ola) => FormulaDeOlas.MareaDe(ola, semilla);

        public static int Premio(int ola) => PremioBase + PremioPorOla * ola;

        // Cuanto mas pegan y corren en cada ola, sobre su ficha.
        // Desde la 8 suben de a mucho: la partida tiene que terminar aunque la tropa este completa.
        public const int OlaDura = 8;
        public const float SubaPorOlaDura = 1.12f;
        public static float Dureza(int ola) => (float)Math.Pow(SubaPorOlaDura, Math.Max(0, ola - OlaDura));
        public static float Fuerza(int ola) => Dureza(ola) * FormulaDeOlas.Fuerza(Math.Max(1, ola)) / FormulaDeOlas.Fuerza(1);
        public static float Prisa(int ola) => FormulaDeOlas.Prisa(Math.Max(1, ola)) / FormulaDeOlas.Prisa(1);

        // Lo que trae una ola: comunes, corredores desde la 2, odres desde la 3, campaneros desde la 4 y el coloso cada cinco.
        public static List<EspecieDeInfectado> Tanda(int ola, int equipo, System.Random azar, Marea marea = Marea.Ninguna)
        {
            var l = new List<EspecieDeInfectado>();
            int total = Math.Max(4, FormulaDeOlas.Cantidad(ola, equipo));
            int odres = FormulaDeOlas.Odres(ola), campaneros = ola < CatalogoDeInfectados.De(EspecieDeInfectado.Campanero).DesdeOla ? 0 : 1 + (ola - 4) / 4 + (marea == Marea.Campaneros ? 2 : 0);
            int corredores = ola < 2 ? 0 : Math.Min(total / 2, total * (15 + 3 * ola) / 100);
            for (int i = 0; i < odres; i++) l.Add(EspecieDeInfectado.Odre);
            for (int i = 0; i < campaneros; i++) l.Add(EspecieDeInfectado.Campanero);
            foreach (var e in new[] { EspecieDeInfectado.Anzuelo, EspecieDeInfectado.Zancudo })
                for (int i = CatalogoDeInfectados.De(e).DesdeOla; i <= ola; i += 4) l.Add(e);
            for (int i = 0; i < corredores; i++) l.Add(EspecieDeInfectado.Corredor);
            while (l.Count < total) l.Add(EspecieDeInfectado.Salado);
            for (int i = l.Count - 1; i > 0; i--) { int k = azar.Next(i + 1); (l[i], l[k]) = (l[k], l[i]); }
            if (FormulaDeOlas.HayJefe(ola)) l.Insert(Math.Min(4, l.Count), EspecieDeInfectado.Coloso);   // no abre la ola: deja verlo llegar
            return l;
        }

        // No hace falta esperar: con todo comprado se llama la ola.
        public void LlamarYa() { if (Fase == FaseDeHorda.Preparacion) Reloj = Math.Min(Reloj, 0.01f); }

        // El campanero pide mas.
        public void Sumar(int comunes) { if (Fase == FaseDeHorda.Ola) for (int i = 0; i < comunes; i++) porSalir.Add(EspecieDeInfectado.Salado); }

        public void AnotarBaja() => Bajas++;

        // Devuelve el infectado que tiene que aparecer en este paso, o null.
        public EspecieDeInfectado? Tick(float dt, int infectadosVivos, int propiosVivos, bool vienenRefuerzos)
        {
            if (Fase == FaseDeHorda.Terminada || dt <= 0f) return null;
            Transcurrido += dt;
            Vivos = infectadosVivos;
            sinNadie = propiosVivos > 0 || vienenRefuerzos ? 0f : sinNadie + dt;
            if (sinNadie >= SegundosSinNadie) { Fase = FaseDeHorda.Terminada; Termino?.Invoke(); return null; }
            if (Fase == FaseDeHorda.Preparacion)
            {
                Reloj -= dt;
                if (Reloj > 0f) return null;
                Ola++; Marea = MareaDe(Ola);
                porSalir.Clear();
                porSalir.AddRange(Tanda(Ola, Math.Max(1, Math.Min(4, propiosVivos)), azar, Marea));
                proximo = 0f; sinNovedad = 0f; vivosAntes = 0;
                Fase = FaseDeHorda.Ola;
                Empezo?.Invoke(Ola);
            }
            // Un rezagado que no encuentra el camino no cuelga la partida.
            sinNovedad = infectadosVivos != vivosAntes || porSalir.Count > 0 ? 0f : sinNovedad + dt;
            vivosAntes = infectadosVivos;
            if (porSalir.Count == 0 && (infectadosVivos == 0 || sinNovedad >= SegundosDeRezagados)) { Cerrar(); return null; }
            proximo -= dt;
            if (proximo > 0f || porSalir.Count == 0 || infectadosVivos >= TopeDeVivos) return null;
            proximo = FormulaDeOlas.Intervalo(Ola);
            var sale = porSalir[0]; porSalir.RemoveAt(0);
            return sale;
        }

        // ------------------------------------------------------------ en red: el invitado copia y se entera de lo que cambio
        int faltanAfuera;
        public void Escribir(System.IO.BinaryWriter w)
        {
            w.Write((byte)Fase); w.Write((byte)Marea); w.Write((ushort)Ola); w.Write((ushort)Superadas); w.Write((ushort)Math.Min(ushort.MaxValue, Bajas));
            w.Write((byte)Math.Max(0, Math.Min(255, (int)Math.Ceiling(Reloj)))); w.Write((ushort)Math.Max(0, Faltan)); w.Write((ushort)Transcurrido);
        }

        public void Leer(System.IO.BinaryReader r)
        {
            var fase = (FaseDeHorda)r.ReadByte(); Marea = (Marea)r.ReadByte(); int ola = r.ReadUInt16(), superadas = r.ReadUInt16();
            Bajas = r.ReadUInt16(); Reloj = r.ReadByte(); faltanAfuera = r.ReadUInt16(); Transcurrido = r.ReadUInt16();
            bool empezo = ola > Ola, supero = superadas > Superadas, termino = fase == FaseDeHorda.Terminada && Fase != fase;
            Fase = fase; Ola = ola; Superadas = superadas; Vivos = 0; porSalir.Clear();
            if (supero) Supero?.Invoke(superadas, Premio(superadas));
            if (empezo) Empezo?.Invoke(ola);
            if (termino) Termino?.Invoke();
        }

        // Un infectado que no pudo nacer vuelve a la cola.
        public void Devolver(EspecieDeInfectado e) => porSalir.Add(e);

        void Cerrar()
        {
            Superadas = Ola;
            Reloj = SegundosDePreparacion;
            Fase = FaseDeHorda.Preparacion;
            Supero?.Invoke(Ola, Premio(Ola));
        }
    }
}
