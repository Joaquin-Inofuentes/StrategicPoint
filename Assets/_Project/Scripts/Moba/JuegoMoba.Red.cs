using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Red;

namespace SP.Moba
{
    // MOBA en red sobre la capa comun. La simulacion es la misma en todas las maquinas (misma semilla, pasos fijos): por la red solo viajan los
    // comandos de cada persona, que el anfitrion ordena por paso. Cada tanto manda una suma de control; el que entra tarde recibe la historia.
    public sealed partial class JuegoMoba : IModoEnRed
    {
        public const float Tic = 1f / 30f;
        const int CadaCuantoSuma = 60, Tope = 240;   // pasos entre sumas de control; pasos por cuadro al ponerse al dia
        enum Op : byte { Mover, Avanzar, Atacar, Regresar, Subir, Lanzar, Comprar, Relevar, Soltar, Tomar }
        enum M : byte { Pasos, Historia, Suma }
        enum Q : byte { Elijo, Comando, Historia }

        struct Cmd { public byte Jugador; public Op Que; public Vector2 Punto; public int X, Y; }

        public static bool EnRed => Sesion.EnRed;
        static bool Copia => CampanaEnRed.SoyInvitado;
        int[] manejan;                                                   // que heroe maneja cada puesto (indice en Sim.Heroes)
        int paso;                                                        // pasos ya simulados
        float acumulado;
        bool pideHistoria;
        readonly int[] elegidos = { -1, -1, -1, -1 };
        readonly List<Cmd> porMandar = new List<Cmd>();
        readonly List<(int paso, Cmd cmd)> historia = new List<(int, Cmd)>();   // anfitrion
        readonly Dictionary<int, List<Cmd>> llegaron = new Dictionary<int, List<Cmd>>();
        int hastaDonde;                                                  // invitado: tengo todos los pasos anteriores a este
        readonly Dictionary<int, uint> sumas = new Dictionary<int, uint>(), sumasPropias = new Dictionary<int, uint>();
        byte[] arranque;

        public static float Apuro = 1f;                                  // pruebas: la partida corre mas rapido en el anfitrion
        public int Eligieron { get { int n = 0; foreach (int e in elegidos) if (e >= 0) n++; return n; } }
        public UnidadHeroe HeroeDe(int jugador) => Sim == null ? null : De(jugador);
        public bool Pedir(int que, Vector2 punto, int x = 0, int y = 0) => Hacer((Op)que, punto, x, y);   // pruebas: 0 mover, 1 avanzar, 4 subir, 5 lanzar, 6 comprar, 7 relevar
        public int PasoActual => paso;
        public int Atraso => hastaDonde - paso;
        public int SumasIguales { get; private set; }
        public int SumasDistintas { get; private set; }
        public int ComandosDeOtros { get; private set; }

        public bool ConSoldado => false;
        public float Cada => 0.5f;
        public GameObject Molde(TeamId bando, bool vehiculo) => null;
        void OnEnable() => ModoEnRed.Registrar(this);
        void OnDisable() => ModoEnRed.Quitar(this);

        // ------------------------------------------------------------ comandos
        // Sin red se cumple en el momento; en red entra en un paso de todos.
        bool Hacer(Op que, Vector2 punto = default, int x = 0, int y = 0)
        {
            var c = new Cmd { Jugador = (byte)(EnRed ? Sesion.JugadorLocal : 0), Que = que, Punto = punto, X = x, Y = y };
            if (!EnRed) return Cumplir(c);
            if (Copia) ModoEnRed.Pedir(w => { w.Write((byte)Q.Comando); Escribir(w, c); });
            else porMandar.Add(c);
            return true;
        }

        UnidadHeroe De(int jugador) => !EnRed ? Yo : manejan != null && jugador < manejan.Length && manejan[jugador] >= 0 ? Sim.Heroes[manejan[jugador]] : null;

        bool Cumplir(Cmd c)
        {
            var h = De(c.Jugador);
            if (h == null && c.Que != Op.Tomar) return false;
            switch (c.Que)
            {
                case Op.Mover: Sim.OrdenMover(h, c.Punto); return true;
                case Op.Avanzar: Sim.OrdenAvanzar(h, c.Punto); return true;
                case Op.Regresar: Sim.OrdenRegresar(h); return true;
                case Op.Atacar: { var o = PorId(c.X); if (o == null || o.Bando == h.Bando) return false; Sim.OrdenAtacar(h, o); return true; }
                case Op.Subir: return c.X >= 0 && c.X < 4 && Sim.SubirRango(h, c.X);
                case Op.Lanzar: return c.X >= 0 && c.X < 4 && Sim.Lanzar(h, c.X, c.Punto, PorId(c.Y));
                case Op.Comprar: return c.X >= 0 && c.X < DatosMoba.Objetos.Length && Sim.Comprar(h, c.X);
                case Op.Relevar:
                    if (c.X < 0 || c.X >= Sim.Heroes.Count || !Sim.Relevar(h, Sim.Heroes[c.X])) return false;
                    if (EnRed) manejan[c.Jugador] = c.X;
                    if (!EnRed || c.Jugador == Sesion.JugadorLocal) Cambiar(Sim.Heroes[c.X]);
                    return true;
                case Op.Tomar:   // entro tarde (o volvio): se queda con un heroe que llevaba la maquina
                    if (h != null || c.X < 0 || c.X >= Sim.Heroes.Count || !Sim.Heroes[c.X].Bot.Activo) return false;
                    var libre = Sim.Heroes[c.X];
                    libre.Bot.Activo = false; libre.ElijeSusRangos = true; manejan[c.Jugador] = c.X;
                    if (c.Jugador == Sesion.JugadorLocal) Cambiar(libre);
                    return true;
                case Op.Soltar:
                    h.ElijeSusRangos = false; h.Bot.Tomar(); Sim.RepartirPuntos(h); manejan[c.Jugador] = -1;
                    return true;
            }
            return false;
        }

        Unidad PorId(int id)
        {
            if (id > 0) foreach (var u in Sim.Unidades) if (u.Id == id) return u.Viva ? u : null;
            return null;
        }

        static void Escribir(BinaryWriter w, Cmd c) { w.Write(c.Jugador); w.Write((byte)c.Que); w.Write(c.Punto.x); w.Write(c.Punto.y); w.Write(c.X); w.Write(c.Y); }
        static Cmd LeerCmd(BinaryReader r) => new Cmd { Jugador = r.ReadByte(), Que = (Op)r.ReadByte(), Punto = new Vector2(r.ReadSingle(), r.ReadSingle()), X = r.ReadInt32(), Y = r.ReadInt32() };

        // ------------------------------------------------------------ eleccion y comienzo
        void ElegirEnRed()
        {
            if (Copia) { ModoEnRed.Pedir(w => { w.Write((byte)Q.Elijo); w.Write((byte)Elegido); }); GameLog.Line("[Moba] heroe elegido, espero al anfitrion"); return; }
            elegidos[0] = Elegido;
            EmpezarEnRed(Environment.TickCount & 0x7fffffff);
        }

        // Puestos 1 a 3 en Aurora; el cuarto, del otro lado. Quien no eligio, o eligio uno tomado, recibe el siguiente libre.
        public void EmpezarEnRed(int semilla)
        {
            if (Sim != null || Copia) return;
            var usados = new HashSet<int>(); var suyo = new int[IdsDeJugador.Maximo];
            for (int j = 0; j < suyo.Length; j++)
            {
                suyo[j] = -1;
                if (!Sesion.Red.Ocupado[j]) continue;
                int h = Mathf.Clamp(elegidos[j], 0, DatosMoba.Heroes.Length - 1);
                while (!usados.Add(h)) h = (h + 1) % DatosMoba.Heroes.Length;
                suyo[j] = h;
            }
            var libres = new List<int>(); var azar = new System.Random(semilla);
            for (int i = 0; i < DatosMoba.Heroes.Length; i++) if (!usados.Contains(i)) libres.Insert(azar.Next(libres.Count + 1), i);
            var aurora = new List<int>(); var ceniza = new List<int>(); manejan = new[] { -1, -1, -1, -1 };
            for (int j = 0; j < 3; j++) if (suyo[j] >= 0) { manejan[j] = aurora.Count; aurora.Add(suyo[j]); }
            while (aurora.Count < DatosMoba.PorEquipo) { aurora.Add(libres[0]); libres.RemoveAt(0); }
            if (suyo[3] >= 0) { manejan[3] = aurora.Count; ceniza.Add(suyo[3]); }
            while (ceniza.Count < DatosMoba.PorEquipo) { ceniza.Add(libres[0]); libres.RemoveAt(0); }

            var m = new MemoryStream(); var w = new BinaryWriter(m);
            w.Write(semilla); w.Write((byte)DificultadElegida); w.Write(!SP.Ai.Goap.InterruptorGoap.Activo);
            foreach (int i in aurora) w.Write((byte)i);
            foreach (int i in ceniza) w.Write((byte)i);
            foreach (int i in manejan) w.Write((sbyte)i);
            w.Flush(); arranque = m.ToArray();
            Arrancar(new BinaryReader(new MemoryStream(arranque)));
        }

        void Arrancar(BinaryReader r)
        {
            int semilla = r.ReadInt32(); var dif = (Dificultad)r.ReadByte(); bool sinPlan = r.ReadBoolean();
            var a = new int[DatosMoba.PorEquipo]; var c = new int[DatosMoba.PorEquipo]; var quien = new int[IdsDeJugador.Maximo];
            for (int i = 0; i < a.Length; i++) a[i] = r.ReadByte();
            for (int i = 0; i < c.Length; i++) c[i] = r.ReadByte();
            for (int i = 0; i < quien.Length; i++) quien[i] = r.ReadSByte();
            manejan = quien;
            int mio = quien[Sesion.JugadorLocal];
            Montar(new SimMoba(semilla, a, c, Dificultad.Normal, dif), sinPlan, mio >= 0 ? mio : 0);
            foreach (int i in quien) if (i >= 0) { Sim.Heroes[i].Bot.Activo = false; Sim.Heroes[i].ElijeSusRangos = true; }
            if (mio < 0) { int deOtro = Array.IndexOf(quien, 0); Yo.Bot.Activo = deOtro < 0; Yo.ElijeSusRangos = deOtro >= 0; }   // entro tarde: mira hasta que le den un heroe
            Vista.Suave = true;
            paso = 0; acumulado = 0f;
            GameLog.Line($"[Moba] partida en red {semilla}: puesto {Sesion.JugadorLocal}, {Yo.Nombre}");
        }

        public void Escribir(BinaryWriter w) { w.Write(arranque != null); if (arranque != null) w.Write(arranque); }

        public void Leer(BinaryReader r)
        {
            if (!r.ReadBoolean() || Sim != null) return;
            Arrancar(r);
            pideHistoria = true;
            ModoEnRed.Pedir(w => w.Write((byte)Q.Historia));
        }

        public void Pedido(int jugador, Soldier suyo, BinaryReader r)
        {
            switch ((Q)r.ReadByte())
            {
                case Q.Elijo: elegidos[jugador] = r.ReadByte(); break;
                case Q.Comando:
                    var c = LeerCmd(r); c.Jugador = (byte)jugador;
                    if (Sim == null || c.Que >= Op.Soltar || float.IsNaN(c.Punto.x + c.Punto.y)) return;
                    ComandosDeOtros++; porMandar.Add(c);
                    break;
                case Q.Historia:
                    if (Sim == null) return;
                    int hasta = paso;
                    if (manejan[jugador] < 0)
                    {
                        int suyoAhora = Sim.Heroes.FindIndex(x => x.Bando == (jugador == 3 ? Bando.Ceniza : Bando.Aurora) && x.Bot.Activo);
                        if (suyoAhora >= 0) porMandar.Add(new Cmd { Jugador = (byte)jugador, Que = Op.Tomar, X = suyoAhora });
                    }
                    ModoEnRed.Avisar(w => { w.Write((byte)M.Historia); w.Write(hasta); w.Write(historia.Count); foreach (var (p, q) in historia) { w.Write(p); Escribir(w, q); } });
                    break;
            }
        }

        public void Aviso(BinaryReader r)
        {
            switch ((M)r.ReadByte())
            {
                case M.Historia:
                {
                    if (!pideHistoria) return;
                    pideHistoria = false;
                    int hasta = r.ReadInt32();
                    foreach (var k in new List<int>(llegaron.Keys)) if (k < hasta) llegaron.Remove(k);
                    for (int n = r.ReadInt32(); n > 0; n--) { int p = r.ReadInt32(); Guardar(p, LeerCmd(r)); }
                    hastaDonde = Mathf.Max(hastaDonde, hasta);
                    break;
                }
                case M.Pasos:
                {
                    int desde = r.ReadInt32(), cuantos = r.ReadByte();
                    for (int n = r.ReadByte(); n > 0; n--) { int p = r.ReadInt32(); Guardar(p, LeerCmd(r)); }
                    hastaDonde = Mathf.Max(hastaDonde, desde + cuantos);
                    break;
                }
                case M.Suma: { int p = r.ReadInt32(); uint s = r.ReadUInt32(); if (sumasPropias.TryGetValue(p, out var mia)) Comparar(p, s, mia); else sumas[p] = s; break; }
            }
        }

        void Guardar(int p, Cmd c) { if (!llegaron.TryGetValue(p, out var l)) llegaron[p] = l = new List<Cmd>(); l.Add(c); }

        // ------------------------------------------------------------ pasos
        void AvanzarEnRed(float dt)
        {
            if (Copia)
            {
                // Se guardan un par de pasos para tapar los saltos de la red; si se junta mas, corre un poco mas rapido.
                int hay = pideHistoria ? 0 : hastaDonde - paso;
                acumulado = Mathf.Min(acumulado + dt * (hay > 12 ? 1.5f : hay < 3 ? 0.9f : 1f), Tic * 4f);
                int dar = hay > 90 ? Mathf.Min(hay - 6, Tope) : 0;
                while (hay > 0 && (dar > 0 || acumulado >= Tic))
                {
                    if (dar > 0) dar--; else acumulado -= Tic;
                    hay--;
                    if (llegaron.TryGetValue(paso, out var l)) { foreach (var c in l) Cumplir(c); llegaron.Remove(paso); }
                    Dar();
                }
            }
            else
            {
                for (int j = 1; j < manejan.Length; j++)
                    if (manejan[j] >= 0 && !Sesion.Red.Ocupado[j] && !porMandar.Exists(c => c.Que == Op.Soltar && c.Jugador == j)) porMandar.Add(new Cmd { Jugador = (byte)j, Que = Op.Soltar });
                acumulado = Mathf.Min(acumulado + dt * Apuro, Tic * Mathf.Max(8f, 4f * Apuro));
                int desde = paso; int antes = historia.Count;
                while (acumulado >= Tic)
                {
                    acumulado -= Tic;
                    foreach (var c in porMandar) { historia.Add((paso, c)); Cumplir(c); }
                    porMandar.Clear();
                    Dar();
                }
                if (paso > desde)
                {
                    int cuantos = paso - desde;
                    ModoEnRed.Avisar(w =>
                    {
                        w.Write((byte)M.Pasos); w.Write(desde); w.Write((byte)cuantos); w.Write((byte)Mathf.Min(255, historia.Count - antes));
                        for (int i = antes; i < historia.Count && i < antes + 255; i++) { w.Write(historia[i].paso); Escribir(w, historia[i].cmd); }
                    });
                }
            }
            Presentar(dt);
            if (Sim.Ganador.HasValue && !Hud.FinalVisible) Terminar();
        }

        void Dar()
        {
            Sim.Paso(Tic);
            paso++;
            if (paso % CadaCuantoSuma != 0) return;
            uint mia = Suma();
            if (!Copia) { int p = paso; ModoEnRed.Avisar(w => { w.Write((byte)M.Suma); w.Write(p); w.Write(mia); }); return; }
            if (sumas.TryGetValue(paso, out var otra)) { sumas.Remove(paso); Comparar(paso, otra, mia); } else sumasPropias[paso] = mia;
        }

        void Comparar(int p, uint suya, uint mia)
        {
            sumasPropias.Remove(p);
            if (suya == mia) { SumasIguales++; return; }
            if (SumasDistintas++ > 0) return;
            GameLog.Line($"[Moba] la partida se separo de la del anfitrion en el paso {p}");
            Hud.Anuncio("PARTIDA DESINCRONIZADA: SALÍ Y VOLVÉ A ENTRAR", Color.red);
        }

        uint Suma()
        {
            uint h = 2166136261;
            void Mas(float f) { h = unchecked((h ^ (uint)BitConverter.SingleToInt32Bits(f)) * 16777619); }
            foreach (var u in Sim.Unidades) { Mas(u.Pos.x); Mas(u.Pos.y); Mas(u.Vida); }
            foreach (var u in Sim.Heroes) { Mas(u.Mana); Mas(u.Pos.x); }
            return h;
        }
    }
}
