using System.IO;
using SP.Ambiente;

// La tormenta opcional de la cuenca en red: la enciende la autoridad y el cliente la ve igual (sin que lo empuje: eso ya viene en la foto).
namespace SP.Ambiente
{
    public sealed partial class Huracan
    {
        public void EscribirRed(BinaryWriter w)
        {
            w.Write((byte)Fase); w.Write(DeVuelta); w.Write(reloj); w.Write(Intensidad); w.Write(sinOjo); w.Write((ushort)Rafagas); w.Write((byte)enTanda);
        }

        public void LeerRed(BinaryReader r)
        {
            var fase = (FaseDelHuracan)r.ReadByte(); bool devuelta = r.ReadBoolean();
            reloj = r.ReadSingle(); Intensidad = r.ReadSingle(); sinOjo = r.ReadSingle(); Rafagas = r.ReadUInt16(); enTanda = r.ReadByte();
            if (fase == Fase && devuelta == DeVuelta) return;
            Fase = fase; DeVuelta = devuelta;
            if (armado) Soplar();
        }
    }

    public sealed partial class TormentaDeCuenca
    {
        public Huracan Huracan => huracan;
    }
}

namespace SP.Zombis
{
    public sealed partial class NivelCuenca
    {
        TormentaDeCuenca tormenta;
        // La del anfitrion la coloca la escena (TormentaDeCuenca.AlCargar) o una prueba: el nivel tiene que conocerla para mandarla.
        public void PonerTormenta(TormentaDeCuenca t) => tormenta = t;
        public TormentaDeCuenca Tormenta => tormenta;

        protected override void EscribirCapitulo(BinaryWriter w)
        {
            base.EscribirCapitulo(w);
            w.Write(tormenta != null);
            if (tormenta != null) tormenta.Huracan.EscribirRed(w);
        }

        protected override void LeerCapitulo(BinaryReader r)
        {
            base.LeerCapitulo(r);
            bool hay = r.ReadBoolean();
            if (hay && tormenta == null) { var juego = GetComponent<JuegoZombi>(); if (juego != null) TormentaDeCuenca.Colocar(juego); }
            if (!hay && tormenta != null) { if (UnityEngine.Application.isPlaying) Destroy(tormenta.gameObject); else DestroyImmediate(tormenta.gameObject); tormenta = null; }
            if (hay && tormenta != null) tormenta.Huracan.LeerRed(r);
        }
    }
}
