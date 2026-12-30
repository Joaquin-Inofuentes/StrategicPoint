using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using SP.Bestiario;
using SP.Zombis.Olas;

namespace SP.Zombis
{
    // Lo que comparten capitulos y arenas al viajar: las cuatro personas y los infectados (con sus replicas en el cliente).
    public sealed class ReplicaDeMundo
    {
        public enum Tipo : byte { Salado, Campanero, Anzuelo, Zancudo, Odre, Costra, Farolero, Mojon, Jefe, Bestia, Plaga }

        public readonly Dictionary<int, Infectado> Replicas = new Dictionary<int, Infectado>();
        public Action<Infectado> AlCrear;
        readonly Transform raiz;
        Transform padre;

        public ReplicaDeMundo(Transform raiz) => this.raiz = raiz;

        // Dos maquinas con distinto bestiario no pueden jugar juntas: se compara al entrar a la sala.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void AnunciarContenido() => SP.Red.SesionEnRed.HuellaDeContenido = () =>
        {
            int h = 17;
            foreach (var f in CatalogoDeEnemigos.Todos) foreach (var c in f.Id) h = unchecked(h * 31 + c);
            return h;
        };

        public static byte Byte(float v) => (byte)Mathf.Clamp(Mathf.RoundToInt(v), 0, 255);

        static Tipo TipoDe(Infectado i) =>
            i is InfectadoCampanero ? Tipo.Campanero : i is InfectadoAnzuelo ? Tipo.Anzuelo : i is InfectadoZancudo ? Tipo.Zancudo : i is InfectadoOdre ? Tipo.Odre
            : i is InfectadoCostra ? Tipo.Costra : i is InfectadoFarolero ? Tipo.Farolero : i is InfectadoMojon ? Tipo.Mojon : i is JefeDeOlas ? Tipo.Jefe
            : i is InfectadoDeBestiario ? Tipo.Bestia : i is SP.Vida.Plaga.ZombiVida ? Tipo.Plaga : Tipo.Salado;

        static ushort FichaDe(Infectado i)
        {
            if (i is SP.Vida.Plaga.ZombiVida z) return (ushort)SP.Vida.Plaga.FabricaZombi.IndiceDe(z.Ficha);   // [vida-zombis]
            if (!(i is InfectadoDeBestiario b)) return 0;
            var todos = CatalogoDeEnemigos.Todos;
            for (int k = 0; k < todos.Count; k++) if (todos[k] == b.Ficha) return (ushort)k;
            return 0;
        }

        static EstadoDeRed.Bicho Foto(Infectado i)
        {
            var b = new EstadoDeRed.Bicho
            {
            Indice = (ushort)i.Numero, Tipo = (byte)TipoDe(i), Ficha = FichaDe(i),
            Vida = (ushort)Mathf.Clamp(i.Salud.Current, 0, ushort.MaxValue), Rumbo = (byte)(EstadoDeRed.Vuelta(i.transform.eulerAngles.y) >> 8),
            Muerto = Byte(i.Muerto * 100f), Dato = i.DatoDeRed, Alerta = i.Alerta, Pos = new EstadoDeRed.Punto(i.transform.position)
            };
            if (i is InfectadoDeBestiario bestia) bestia.EscribirAviso(ref b);
            return b;
        }

        // Lo que el bestiario deja suelto (proyectiles, marcas, charcos, minas, telas), en capitulos y en arenas.
        static readonly List<(int, TipoDePeligro, Vector3, float, Color)> peligros = new List<(int, TipoDePeligro, Vector3, float, Color)>();

        public static void EscribirPeligros(BinaryWriter w)
        {
            var activos = CampoDePeligros.Activos;
            int n = Math.Min(activos.Count, 255);
            w.Write((byte)n);
            for (int i = 0; i < n; i++)
            {
                var p = activos[i];
                var pos = new EstadoDeRed.Punto(p.Pos);
                Color32 c = p.Color;
                w.Write(p.Id); w.Write((byte)p.Tipo); w.Write(pos.X); w.Write(pos.Y); w.Write(pos.Z); w.Write(p.Radio); w.Write(c.r); w.Write(c.g); w.Write(c.b);
            }
            SP.Vida.Plaga.PlagaEnRed.Escribir(w);   // [vida-zombis] los charcos y nubes de La Plaga
        }

        public static void LeerPeligros(BinaryReader r)
        {
            peligros.Clear();
            for (int n = r.ReadByte(); n > 0; n--)
                peligros.Add((r.ReadInt32(), (TipoDePeligro)r.ReadByte(), new EstadoDeRed.Punto { X = r.ReadInt16(), Y = r.ReadInt16(), Z = r.ReadInt16() }.Valor,
                    r.ReadSingle(), new Color32(r.ReadByte(), r.ReadByte(), r.ReadByte(), 255)));
            CampoDePeligros.Replicar(peligros);
            SP.Vida.Plaga.PlagaEnRed.Leer(r);
        }

        public void Capturar(EstadoDeRed e, HordaZombi horda, List<Infectado> especiales)
        {
            if (horda != null) foreach (var inf in horda.EnUso) e.Infectados.Add(Foto(inf));
            foreach (var inf in especiales) e.Infectados.Add(Foto(inf));
            foreach (var par in Replicas) if (par.Value.gameObject.activeSelf && !especiales.Contains(par.Value)) e.Infectados.Add(Foto(par.Value));
            e.Infectados.Sort((a, b) => a.Indice.CompareTo(b.Indice));
        }

        Infectado Crear(in EstadoDeRed.Bicho b)
        {
            int k = b.Indice;
            switch ((Tipo)b.Tipo)
            {
                case Tipo.Campanero: return Infectado.Crear<InfectadoCampanero>(padre, k, "Campanero");
                case Tipo.Anzuelo: return Infectado.Crear<InfectadoAnzuelo>(padre, k, "Anzuelo");
                case Tipo.Zancudo: return Infectado.Crear<InfectadoZancudo>(padre, k, "Zancudo");
                case Tipo.Odre: return Infectado.Crear<InfectadoOdre>(padre, k, "Odre");
                case Tipo.Costra: return Infectado.Crear<InfectadoCostra>(padre, k, "Costra");
                case Tipo.Farolero: return Infectado.Crear<InfectadoFarolero>(padre, k, "Farolero");
                case Tipo.Mojon: return Infectado.Crear<InfectadoMojon>(padre, k, "Mojon");
                case Tipo.Jefe: return Infectado.Crear<JefeDeOlas>(padre, k, "Jefe");
                case Tipo.Bestia: return b.Ficha < CatalogoDeEnemigos.Todos.Count ? InfectadoDeBestiario.Crear(padre, CatalogoDeEnemigos.Todos[b.Ficha], k) : null;
                case Tipo.Plaga: return b.Ficha < SP.Vida.Plaga.FabricaZombi.Fichas.Todos.Count ? SP.Vida.Plaga.ZombiVida.Crear(padre, SP.Vida.Plaga.FabricaZombi.Fichas.Todos[b.Ficha], k - 3000) : null;   // [vida-zombis] con el indice validado como el resto (A08-12)
                case Tipo.Salado: return Infectado.Crear(padre, k);
                default: return null;   // un tipo que esta version no conoce
            }
        }

        public void Replicar(EstadoDeRed e, List<Infectado> especiales, IReadOnlyList<SupervivienteZombi> equipo)
        {
            if (padre == null) { padre = new GameObject("Replicas").transform; padre.SetParent(raiz, false); }
            var presentes = new HashSet<int>();
            foreach (var b in e.Infectados)
            {
                presentes.Add(b.Indice);
                if (!Replicas.TryGetValue(b.Indice, out var inf))
                {
                    inf = Crear(b);
                    if (inf == null) continue;
                    Replicas[b.Indice] = inf; AlCrear?.Invoke(inf);
                }
                if (!inf.gameObject.activeSelf) inf.Aparecer(b.Pos.Valor);
                if (b.Tipo != 0 && !especiales.Contains(inf)) especiales.Add(inf);
                inf.transform.SetPositionAndRotation(b.Pos.Valor, Quaternion.Euler(0f, b.Rumbo * (360f / 256f), 0f));
                if (b.Vida > inf.Salud.MaxHealth) inf.Salud.Initialize(inf.Id, b.Vida);   // vida escalada por la ola o el jefe
                inf.Replicar(b.Vida, b.Alerta, b.Muerto / 100f, b.Dato, equipo);
                if (inf is InfectadoDeBestiario bestia) bestia.LeerAviso(b, equipo);
            }
            foreach (var par in Replicas)
                if (!presentes.Contains(par.Key) && par.Value.gameObject.activeSelf) { par.Value.Retirar(); especiales.Remove(par.Value); }
        }

        public static EstadoDeRed.Persona Persona(SupervivienteZombi s, float progreso, float cegado) => new EstadoDeRed.Persona
        {
            Pos = new EstadoDeRed.Punto(s.transform.position), Rumbo = EstadoDeRed.Vuelta(s.transform.eulerAngles.y),
            Reserva = (ushort)s.Reserva, Presa = s.AgarradoPor != null ? (ushort)(s.AgarradoPor.Numero + 1) : (ushort)0,
            Estado = (byte)s.Estado, Vida = Byte(s.Salud.Current), Balas = Byte(s.Balas), Botiquines = Byte(s.Botiquines),
            Desangre = Byte(Mathf.Ceil(s.Desangre * 4f)), Recargando = Byte(s.Recargando * 100f), Curando = Byte(s.Curando * 50f), Reanimacion = Byte(s.Reanimacion * 50f),
            Progreso = Byte(progreso * 255f), Cegado = Byte(Mathf.Ceil(cegado * 40f)), Cargando = s.Cargando, Linterna = s.Linterna
        };

        public void Aplicar(in EstadoDeRed.Persona p, SupervivienteZombi s)
        {
            Infectado presa = null;
            if (p.Presa > 0) Replicas.TryGetValue(p.Presa - 1, out presa);
            // Al soldado de campana lo mueve la replica comun: de aca sale solo lo que es del capitulo.
            if (s.EsSoldado) { s.ReplicarCapitulo((EstadoDeSuperviviente)p.Estado, p.Desangre / 4f, p.Reanimacion / 50f, presa, p.Cargando, p.Linterna); return; }
            s.Teletransportar(p.Pos.Valor);
            s.transform.rotation = Quaternion.Euler(0f, EstadoDeRed.Grados(p.Rumbo), 0f);
            s.Replicar((EstadoDeSuperviviente)p.Estado, p.Vida, p.Balas, p.Reserva, p.Botiquines, p.Desangre / 4f, p.Recargando / 100f, p.Curando / 50f, p.Reanimacion / 50f, presa);
            s.Cargando = p.Cargando; s.Linterna = p.Linterna;
        }
    }
}
