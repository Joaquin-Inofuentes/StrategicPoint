using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Estado de cada puzle para la red. LeerRed copia sin disparar avisos, sonidos ni premios (eso lo manda la autoridad como evento).
namespace SP.Zombis
{
    public abstract partial class Puzle
    {
        public virtual void EscribirRed(BinaryWriter w) => w.Write(Resuelto);
        public virtual void LeerRed(BinaryReader r, IReadOnlyList<SupervivienteZombi> equipo) => Resuelto = r.ReadBoolean();

        protected static void Escribir(BinaryWriter w, bool[] v) { foreach (var x in v) w.Write(x); }
        protected static void Leer(BinaryReader r, bool[] v) { for (int i = 0; i < v.Length; i++) v[i] = r.ReadBoolean(); }
        protected static void Escribir(BinaryWriter w, int[] v) { foreach (var x in v) w.Write((byte)x); }
        protected static void Leer(BinaryReader r, int[] v) { for (int i = 0; i < v.Length; i++) v[i] = r.ReadByte(); }
    }

    public sealed partial class PuzleRecoger
    {
        public override void EscribirRed(BinaryWriter w) { base.EscribirRed(w); Escribir(w, Tomada); }
        public override void LeerRed(BinaryReader r, IReadOnlyList<SupervivienteZombi> equipo)
        {
            base.LeerRed(r, equipo); Leer(r, Tomada);
            for (int i = 0; i < cosas.Length; i++) cosas[i].gameObject.SetActive(!Tomada[i]);
        }
    }

    public sealed partial class PuzleCodigo
    {
        public override void EscribirRed(BinaryWriter w) { base.EscribirRed(w); Escribir(w, Puesto); Escribir(w, Leida); }
        public override void LeerRed(BinaryReader r, IReadOnlyList<SupervivienteZombi> equipo) { base.LeerRed(r, equipo); Leer(r, Puesto); Leer(r, Leida); }
    }

    public sealed partial class PuzleDosALaVez
    {
        public override void EscribirRed(BinaryWriter w) { base.EscribirRed(w); w.Write(Giro); Escribir(w, ocupado); Escribir(w, sostiene); }
        public override void LeerRed(BinaryReader r, IReadOnlyList<SupervivienteZombi> equipo)
        {
            base.LeerRed(r, equipo); Giro = r.ReadSingle(); Leer(r, ocupado); Leer(r, sostiene);
        }
    }

    public sealed partial class PuzleValvulas
    {
        public override void EscribirRed(BinaryWriter w) { base.EscribirRed(w); Escribir(w, Puesta); Bomba.EscribirRed(w); }
        public override void LeerRed(BinaryReader r, IReadOnlyList<SupervivienteZombi> equipo) { base.LeerRed(r, equipo); Leer(r, Puesta); Bomba.LeerRed(r, equipo); }
    }

    public sealed partial class PuzleZona
    {
        public override void EscribirRed(BinaryWriter w) { base.EscribirRed(w); w.Write(Avance); w.Write(Defendida); }
        public override void LeerRed(BinaryReader r, IReadOnlyList<SupervivienteZombi> equipo)
        {
            base.LeerRed(r, equipo); Avance = r.ReadSingle(); Defendida = r.ReadBoolean();
            AlAvanzar?.Invoke(Mathf.Clamp01(Avance / duracion));
        }
    }

    public sealed partial class PuzleCargarDeADos
    {
        public override void EscribirRed(BinaryWriter w)
        {
            base.EscribirRed(w);
            w.Write((byte)puntas.Count);
            foreach (var s in puntas) w.Write((byte)s.Jugador);
            var p = new EstadoDeRed.Punto(Bulto.position);
            w.Write(p.X); w.Write(p.Y); w.Write(p.Z); w.Write(EstadoDeRed.Vuelta(Bulto.eulerAngles.y));
        }

        public override void LeerRed(BinaryReader r, IReadOnlyList<SupervivienteZombi> equipo)
        {
            base.LeerRed(r, equipo);
            puntas.Clear();
            for (int n = r.ReadByte(); n > 0; n--) puntas.Add(equipo[r.ReadByte()]);
            Bulto.position = new EstadoDeRed.Punto { X = r.ReadInt16(), Y = r.ReadInt16(), Z = r.ReadInt16() }.Valor;
            Bulto.rotation = Quaternion.Euler(0f, EstadoDeRed.Grados(r.ReadUInt16()), 0f);
        }
    }

    public sealed partial class PuzleCambioDeVia
    {
        public override void EscribirRed(BinaryWriter w) { base.EscribirRed(w); Escribir(w, Puesta); Escribir(w, Visto); Autorizar.EscribirRed(w); }
        public override void LeerRed(BinaryReader r, IReadOnlyList<SupervivienteZombi> equipo) { base.LeerRed(r, equipo); Leer(r, Puesta); Leer(r, Visto); Autorizar.LeerRed(r, equipo); }
    }

    public sealed partial class PuzleMontacargas
    {
        public override void EscribirRed(BinaryWriter w) { base.EscribirRed(w); w.Write((byte)Viajes); w.Write(anim); w.Write(equipo != null); }
        public override void LeerRed(BinaryReader r, IReadOnlyList<SupervivienteZombi> grupo)
        {
            base.LeerRed(r, grupo); Viajes = r.ReadByte(); anim = r.ReadSingle();
            equipo = r.ReadBoolean() ? grupo : null;   // hasta el primer paso de la etapa la autoridad no cuenta a nadie
            var p = Jaula.localPosition;
            Jaula.localPosition = new Vector3(p.x, anim < 1f ? Mathf.Sin(anim * Mathf.PI) * alto : 0f, p.z);
        }
    }

    public sealed partial class PuzleCarrera
    {
        public override void EscribirRed(BinaryWriter w) { base.EscribirRed(w); w.Write(Transcurrido); }
        public override void LeerRed(BinaryReader r, IReadOnlyList<SupervivienteZombi> equipo)
        {
            base.LeerRed(r, equipo); Transcurrido = r.ReadSingle();
            AlAvanzar?.Invoke(Mathf.Clamp01(Transcurrido / Limite));
        }
    }

    public sealed partial class PuzleAntenas
    {
        public override void EscribirRed(BinaryWriter w) { base.EscribirRed(w); Escribir(w, Puesta); }
        public override void LeerRed(BinaryReader r, IReadOnlyList<SupervivienteZombi> equipo) { base.LeerRed(r, equipo); Leer(r, Puesta); }
    }

    public sealed partial class PuzleJefe
    {
        public override void EscribirRed(BinaryWriter w)
        {
            base.EscribirRed(w);
            for (int i = 0; i < Chorro.Length; i++) { w.Write(Chorro[i]); w.Write(Recarga[i]); }
        }

        public override void LeerRed(BinaryReader r, IReadOnlyList<SupervivienteZombi> equipo)
        {
            base.LeerRed(r, equipo);
            for (int i = 0; i < Chorro.Length; i++)
            {
                Chorro[i] = r.ReadSingle(); Recarga[i] = r.ReadSingle();
                AlChorro?.Invoke(i, Mathf.Clamp01(Chorro[i] / SegundosDeChorro));
            }
        }
    }

    public sealed partial class PuzleRelevo
    {
        public override void EscribirRed(BinaryWriter w)
        {
            base.EscribirRed(w);
            w.Write(Presion); w.Write(Traba); w.Write(Bombeando); w.Write(Girando); Escribir(w, bombea); Escribir(w, gira); Mando.EscribirRed(w);
        }

        public override void LeerRed(BinaryReader r, IReadOnlyList<SupervivienteZombi> equipo)
        {
            base.LeerRed(r, equipo);
            Presion = r.ReadSingle(); Traba = r.ReadSingle(); Bombeando = r.ReadBoolean(); Girando = r.ReadBoolean(); Leer(r, bombea); Leer(r, gira); Mando.LeerRed(r, equipo);
            AlPresion?.Invoke(Presion); AlTraba?.Invoke(Traba);
        }
    }
}
