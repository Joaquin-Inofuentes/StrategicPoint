using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Red;

namespace SP.Rts
{
    // RTS en red sobre la capa comun: el anfitrion simula; soldados y vehiculos se replican solos (CoopDeCampana) y aca va lo propio del modo
    // (recursos, edificios, produccion, ordenes de cada unidad) y los comandos. En cooperativo todos mandan el lado azul; en duelo, los
    // puestos impares mandan el rojo y no hay comandante de la maquina.
    public partial class RtsDirector : IModoEnRed
    {
        public bool ConSoldado => false;
        public float Cada => 0.25f;
        public bool EsCopia => CampanaEnRed.SoyInvitado;
        static bool Duelo => Sesion.EnRed && CampanaEnRed.EsDuelo(Sesion.Red.Capitulo);
        public static TeamId LadoDe(int jugador) => Duelo && jugador % 2 == 1 ? TeamId.Enemy : TeamId.Player;

        enum C : byte { Grupo, Detener, Mantener, Atacar, Recolectar, Levantar, Construir, Entrenar, Investigar, Cancelar, Reunion }
        public int ComandosDeOtros { get; private set; }

        public GameObject Molde(TeamId bando, bool vehiculo) => vehiculo ? prefabVehiculo : bando == TeamId.Player ? prefabAliado : prefabEnemigo;

        // ------------------------------------------------------------ comandos: el invitado los pide, el anfitrion los cumple
        static ushort Numero(RtsUnidad u) => (ushort)(u == null ? 0 : u.Vehiculo != null ? CoopDeCampana.NumeroDe(u.Vehiculo) : CoopDeCampana.NumeroDe(u.Soldado));

        static void Pedir(C que, Action<BinaryWriter> resto) => ModoEnRed.Pedir(w => { w.Write((byte)que); resto(w); });

        static void Escribir(BinaryWriter w, IReadOnlyList<RtsUnidad> grupo)
        {
            w.Write((byte)Mathf.Min(255, grupo.Count));
            for (int i = 0; i < grupo.Count && i < 255; i++) w.Write(Numero(grupo[i]));
        }

        RtsUnidad PorNumero(int n)
        {
            if (n != 0) foreach (var u in Unidades) if (Numero(u) == n) return u;
            return null;
        }
        RtsEdificio EdificioPorNumero(int n) => Edificios.Find(e => e.Numero == n);

        List<RtsUnidad> LeerGrupo(BinaryReader r, TeamId lado)
        {
            var l = new List<RtsUnidad>();
            for (int n = r.ReadByte(); n > 0; n--) { var u = PorNumero(r.ReadUInt16()); if (u != null && u.Viva && u.Bando == lado) l.Add(u); }
            return l;
        }

        static void Punto(BinaryWriter w, Vector3 p) { w.Write(p.x); w.Write(p.z); }
        static Vector3 Punto(BinaryReader r)
        {
            float x = r.ReadSingle(), z = r.ReadSingle();
            return new Vector3(Mathf.Clamp(float.IsNaN(x) ? 0f : x, -RtsMapa.Medio, RtsMapa.Medio), 0f, Mathf.Clamp(float.IsNaN(z) ? 0f : z, -RtsMapa.Medio, RtsMapa.Medio));
        }

        public void Pedido(int jugador, Soldier suyo, BinaryReader r)
        {
            if (Terminada) return;
            var lado = LadoDe(jugador);
            var que = (C)r.ReadByte();
            ComandosDeOtros++;
            switch (que)
            {
                case C.Grupo: { var g = LeerGrupo(r, lado); var orden = (Orden)r.ReadByte(); var p = Punto(r); if (orden == Orden.Mover || orden == Orden.AtacarMover || orden == Orden.Patrullar) OrdenarGrupo(g, orden, p); break; }
                case C.Detener: foreach (var u in LeerGrupo(r, lado)) Detener(u); break;
                case C.Mantener: foreach (var u in LeerGrupo(r, lado)) Mantener(u); break;
                case C.Atacar:
                {
                    var g = LeerGrupo(r, lado); bool edificio = r.ReadBoolean(); int n = r.ReadInt32();
                    var o = edificio ? (RtsEntidad)EdificioPorNumero(n) : PorNumero(n);
                    if (o != null) foreach (var u in g) Atacar(u, o);
                    break;
                }
                case C.Recolectar: { var g = LeerGrupo(r, lado); int v = r.ReadByte(); if (v < Yacimientos.Count) foreach (var u in g) Recolectar(u, Yacimientos[v]); break; }
                case C.Levantar: { var g = LeerGrupo(r, lado); var e = EdificioPorNumero(r.ReadInt32()); if (e != null) foreach (var u in g) Levantar(u, e); break; }
                case C.Construir:
                {
                    var g = LeerGrupo(r, lado); var tipo = (TipoDeEdificio)r.ReadByte(); var p = Punto(r);
                    if (g.Count > 0 && Enum.IsDefined(typeof(TipoDeEdificio), tipo) && Construir(lado, tipo, p, g) == null) Avisar(lado, "No se puede construir ahi");
                    break;
                }
                default:
                {
                    var e = EdificioPorNumero(r.ReadInt32());
                    if (e == null || e.Bando != lado) return;
                    if (que == C.Entrenar) { var t = (TipoDeUnidad)r.ReadByte(); if (Enum.IsDefined(typeof(TipoDeUnidad), t)) Entrenar(e, t); }
                    else if (que == C.Investigar) { var m = (Mejora)r.ReadByte(); if (Enum.IsDefined(typeof(Mejora), m)) Investigar(e, m); }
                    else if (que == C.Cancelar) CancelarUltimo(e);
                    else if (que == C.Reunion) FijarReunion(e, Punto(r));
                    break;
                }
            }
        }

        public void FijarReunion(RtsEdificio e, Vector3 p)
        {
            e.Reunion = p;
            if (EsCopia) Pedir(C.Reunion, w => { w.Write(e.Numero); Punto(w, p); });
        }

        // ------------------------------------------------------------ avisos: textos y tiros a edificios y vehiculos (los demas ya se replican)
        struct Golpe { public Vector3 Boca, Fin; public byte Bando; public bool Obus; }
        readonly List<Golpe> golpes = new List<Golpe>();

        internal void Anotar(Vector3 boca, Vector3 fin, TeamId b, bool obus) { if (Sesion.EnRed && !EsCopia && golpes.Count < 200) golpes.Add(new Golpe { Boca = boca, Fin = fin, Bando = (byte)b, Obus = obus }); }

        void MandarGolpes()
        {
            if (golpes.Count == 0) return;
            ModoEnRed.Avisar(w =>
            {
                w.Write((byte)1); w.Write((byte)golpes.Count);
                foreach (var g in golpes) { w.Write(g.Boca.x); w.Write(g.Boca.y); w.Write(g.Boca.z); w.Write(g.Fin.x); w.Write(g.Fin.y); w.Write(g.Fin.z); w.Write(g.Bando); w.Write(g.Obus); }
            });
            golpes.Clear();
        }

        public void Aviso(BinaryReader r)
        {
            byte que = r.ReadByte();
            if (que == 2) { var b = (TeamId)r.ReadByte(); string t = SP.Red.TextoDeRed.Leer(r); if (b == Vista) Aviso_(t); return; }
            for (int n = r.ReadByte(); n > 0; n--)
            {
                var boca = new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle()); var fin = new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());
                var b = (TeamId)r.ReadByte(); bool obus = r.ReadBoolean();
                if (!RevelarTodo && b != Vista && !Niebla(Vista).Visible(boca) && !Niebla(Vista).Visible(fin)) continue;
                if (Pool != null) Pool.Spawn(boca, (fin - boca).normalized, -1, b, 0);
                if (obus) SP.Efectos.CB24_Mortero.Impactar(fin);
            }
        }

        // ------------------------------------------------------------ estado
        public void Escribir(BinaryWriter w)
        {
            w.Write((ushort)Mathf.CeilToInt(Tiempo)); w.Write(Terminada); w.Write((byte)Ganador); w.Write(MotivoDeFin);
            foreach (var b in Bandos)
            {
                w.Write(b.Chatarra); w.Write(b.Combustible); w.Write(b.Recolectado); w.Write((ushort)b.UnidadesCreadas); w.Write((ushort)b.UnidadesPerdidas); w.Write((ushort)b.EdificiosPerdidos); w.Write((ushort)b.Bajas);
                int hechas = 0, enCurso = 0;
                foreach (var m in b.Hechas) hechas |= 1 << (int)m;
                foreach (var m in b.EnCurso) enCurso |= 1 << (int)m;
                w.Write(hechas); w.Write(enCurso);
            }
            foreach (var y in Yacimientos) w.Write((ushort)Mathf.Max(0, y.Cantidad));
            w.Write((ushort)Edificios.Count);
            foreach (var e in Edificios)
            {
                w.Write(e.Numero); w.Write((byte)e.Tipo); w.Write((byte)e.Bando); Punto(w, e.Posicion); w.Write((byte)Mathf.FloorToInt(Mathf.Clamp01(e.Avance) * 250f)); w.Write((ushort)Mathf.Max(0, e.Salud.Current));
                Punto(w, e.Reunion); w.Write((byte)e.Cola.Count);
                foreach (var c in e.Cola) { w.Write(c.EsMejora); w.Write((byte)(c.EsMejora ? (int)c.Mejora : (int)c.Unidad)); w.Write((byte)Mathf.CeilToInt(Mathf.Clamp(c.Resta, 0f, 255f))); w.Write((byte)Mathf.Clamp(c.Total, 0f, 255f)); }
            }
            int n = 0;
            foreach (var u in Unidades) if (Numero(u) != 0) n++;
            w.Write((ushort)n);
            foreach (var u in Unidades) { ushort q = Numero(u); if (q != 0) { w.Write(q); w.Write((byte)u.Tipo); w.Write((byte)u.Orden); w.Write((byte)u.Carga); } }
        }

        readonly HashSet<object> siguen = new HashSet<object>();

        public void Leer(BinaryReader r)
        {
            if (!preparado) return;
            Tiempo = r.ReadUInt16(); bool fin = r.ReadBoolean(); var gano = (TeamId)r.ReadByte(); string motivo = SP.Red.TextoDeRed.Leer(r);
            foreach (var b in Bandos)
            {
                b.Chatarra = r.ReadInt32(); b.Combustible = r.ReadInt32(); b.Recolectado = r.ReadInt32(); b.UnidadesCreadas = r.ReadUInt16(); b.UnidadesPerdidas = r.ReadUInt16(); b.EdificiosPerdidos = r.ReadUInt16(); b.Bajas = r.ReadUInt16();
                int hechas = r.ReadInt32(), enCurso = r.ReadInt32();
                b.Hechas.Clear(); b.EnCurso.Clear();
                foreach (var m in RtsCatalogo.Mejoras) { if ((hechas & 1 << (int)m.Id) != 0) b.Hechas.Add(m.Id); if ((enCurso & 1 << (int)m.Id) != 0) b.EnCurso.Add(m.Id); }
            }
            foreach (var y in Yacimientos) { y.Cantidad = r.ReadUInt16(); if (y.Agotado && y.Objeto != null && y.Objeto.activeSelf) y.Objeto.SetActive(false); }
            LeerEdificios(r);
            LeerUnidades(r);
            if (!fin || Terminada) return;
            Terminada = true; Ganador = gano; MotivoDeFin = motivo;
            SP.Mensajeria.Suena.Rts.Fin(gano == Vista);
            MedirFin();
        }

        // Fase 3: fin de partida (metricas y record). Puntaje: el de la partida (recolectado / 2 + 20 por baja + lo que quedo
        // en pie). Vive en este archivo y lo llama el HUD al mostrar el final, para no tocar RtsDirector.cs: ese archivo
        // decide las partidas y su huella invalida la tabla de espejos de IA contra IA.
        bool finMedido;
        public void MedirFin()
        {
            if (finMedido || !Terminada) return;
            finMedido = true;
            SP.Mision.EstadisticasDeMision.TerminarPartida(Ganador == Vista, Puntaje(Vista), MotivoDeFin, Bando(Vista).Bajas, Tiempo);
        }

        void LeerEdificios(BinaryReader r)
        {
            siguen.Clear();
            for (int n = r.ReadUInt16(); n > 0; n--)
            {
                int cual = r.ReadInt32(); var tipo = (TipoDeEdificio)r.ReadByte(); var bando = (TeamId)r.ReadByte(); var p = Punto(r); float avance = r.ReadByte() / 250f; int vida = r.ReadUInt16(); var reunion = Punto(r);
                var e = EdificioPorNumero(cual);
                if (e == null) { e = CrearEdificio(bando, tipo, p, avance >= 1f); e.Numero = cual; e.Ocultar(!RevelarTodo && bando != Vista && !Niebla(Vista).Explorado(p)); }
                siguen.Add(e);
                bool estaba = e.Listo;
                e.Avance = avance; e.Reunion = reunion;
                e.Modelo.localScale = new Vector3(1f, Mathf.Max(0.15f, avance), 1f);
                if (!estaba && e.Listo) SP.Vfx.VfxModos.ObraLista(e.Posicion, e.Radio);
                e.Salud.Replicar(vida);
                if (vida < e.VidaVista) e.UltimoGolpe = Tiempo;
                e.VidaVista = vida;
                e.Cola.Clear();
                for (int c = r.ReadByte(); c > 0; c--)
                {
                    bool mejora = r.ReadBoolean(); byte id = r.ReadByte(); float resta = r.ReadByte(), total = r.ReadByte();
                    e.Cola.Add(new EnCola { EsMejora = mejora, Unidad = mejora ? default : (TipoDeUnidad)id, Mejora = mejora ? (Mejora)id : default, Resta = resta, Total = total });
                }
            }
            for (int i = Edificios.Count - 1; i >= 0; i--)
            {
                var e = Edificios[i];
                if (siguen.Contains(e)) continue;
                Edificios.RemoveAt(i);
                if (!e.Oculta) { SP.Vfx.VfxModos.Derrumbe(e.Posicion, e.Radio); SP.Efectos.CB24_Mortero.Impactar(e.Posicion + Vector3.up); }
                if (e.Raiz != null) RtsMundo.Quitar(e.Raiz.gameObject);
            }
        }

        void LeerUnidades(BinaryReader r)
        {
            siguen.Clear();
            for (int n = r.ReadUInt16(); n > 0; n--)
            {
                int cual = r.ReadUInt16(); var tipo = (TipoDeUnidad)r.ReadByte(); var orden = (Orden)r.ReadByte(); int carga = r.ReadByte();
                var u = PorNumero(cual) ?? Envolver(cual, tipo);
                if (u == null) continue;   // el alta viaja aparte: entra en el estado que sigue
                siguen.Add(u);
                u.Orden = orden; u.Carga = carga;
                bool viva = u.Viva;
                if (u.Marca != null && u.Marca.activeSelf != viva) u.Marca.SetActive(viva);
                if (!viva && u.Anillo != null) u.Anillo.SetActive(false);
            }
            Unidades.RemoveAll(u => !siguen.Contains(u));
        }

        // El soldado o el vehiculo ya lo creo la capa comun: aca se lo viste y se lo cuenta como unidad.
        RtsUnidad Envolver(int numeroEnRed, TipoDeUnidad tipo)
        {
            var f = RtsCatalogo.De(tipo);
            RtsUnidad u;
            if (f.Vehiculo)
            {
                var v = CoopDeCampana.VehiculoDe(numeroEnRed);
                if (v == null) return null;
                v.transform.localScale *= f.Escala;
                var barra = SP.Presentation.BarraDeVidaVehiculo.Asegurar(v);
                if (barra != null) barra.enabled = false;
                u = new RtsUnidad { Bando = v.Bando, Tipo = tipo, Vehiculo = v, Salud = v.Health, Raiz = v.transform };
            }
            else
            {
                var s = CoopDeCampana.SoldadoDe(numeroEnRed);
                if (s == null) return null;
                u = new RtsUnidad { Bando = s.Team, Tipo = tipo, Soldado = s, Salud = s.Health, Raiz = s.transform };
                if (tipo == TipoDeUnidad.Obrero) VestirDeObrero(s);
            }
            Vestir(u);
            if (u.Bando == Vista && Tiempo > 3f) SP.Mensajeria.Suena.Rts.UnidadLista();
            return u;
        }

        // Copia: solo la vista (niebla y reloj); el resto llega del anfitrion.
        void AvanzarCopia(float dt)
        {
            relojDeNiebla -= dt;
            if (relojDeNiebla > 0f) return;
            relojDeNiebla = IntervaloDeNiebla;
            ActualizarNiebla();
        }
    }
}
