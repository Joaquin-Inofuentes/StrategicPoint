using System.IO;
using UnityEngine;

// Lo que cada capitulo 2-7 suma a la foto: la etapa, sus puzles, sus puertas y lo que se ve en el escenario (sin sonidos: esos viajan aparte).
namespace SP.Zombis
{
    public abstract partial class NivelDePuzles
    {
        // Puertas propias del capitulo, en orden fijo.
        protected virtual PuertaZombi[] PuertasDelCapitulo => System.Array.Empty<PuertaZombi>();
        // Lo visible que la autoridad cambia por avisos (textos, carteles, objetos).
        protected virtual void VestirReplica() { }

        protected override void EscribirCapitulo(BinaryWriter w)
        {
            w.Write((byte)EtapaActual); w.Write((byte)PuntoDeControl); w.Write(TiempoEnLaEtapa);
            foreach (var p in PuertasDelCapitulo) w.Write(p.Abierta);
            foreach (var e in Etapas) e.Puzle.EscribirRed(w);
        }

        protected override void LeerCapitulo(BinaryReader r)
        {
            EtapaActual = r.ReadByte(); PuntoDeControl = r.ReadByte(); TiempoEnLaEtapa = r.ReadSingle();
            foreach (var p in PuertasDelCapitulo) p.Poner(r.ReadBoolean());
            foreach (var e in Etapas) e.Puzle.LeerRed(r, Supervivientes);
            VestirReplica();
        }

        public override void PasoDeCliente(float dt)
        {
            base.PasoDeCliente(dt);
            foreach (var p in PuertasDelCapitulo) p.Paso(dt);
        }
    }

    public sealed partial class NivelCordon
    {
        protected override PuertaZombi[] PuertasDelCapitulo => new[] { Porton };
        protected override void VestirReplica()
        {
            PuertaDelArmero.gameObject.SetActive(PuntoDeControl < 1);
            for (int i = 0; i < Tambores.Length && i < Codigo.Puesto.Length; i++) Escribir(Tambores[i], Codigo.Puesto[i].ToString());
        }
    }

    public sealed partial class NivelArchivo
    {
        protected override PuertaZombi[] PuertasDelCapitulo => new[] { Boveda, RejaDelTecho };
        protected override void VestirReplica()
        {
            for (int i = 0; i < Tambores.Length && i < Caja.Puesto.Length; i++) Escribir(Tambores[i], Caja.Puesto[i].ToString());
            for (int i = 0; i < Valvulas.Length; i++) Valvulas[i].localRotation = Quaternion.Euler(0f, Valvulas[i].localEulerAngles.y, -90f * Valvuleo.Puesta[i]);
            if (Agua != null) Agua.localPosition = new Vector3(Agua.localPosition.x, Boveda.Abierta ? -0.3f : NivelDelAgua, Agua.localPosition.z);
        }
    }

    public sealed partial class NivelViaMuerta
    {
        protected override void VestirReplica()
        {
            for (int i = 0; i < Palancas.Length; i++) PintarVia(i);
            if (FaroDeLaLocomotora != null) FaroDeLaLocomotora.enabled = PuntoDeControl >= 1;
        }
    }

    public sealed partial class NivelGaleria
    {
        protected override void VestirReplica()
        {
            for (int i = 0; i < Compuertas.Length; i++) Compuertas[i].localRotation = Quaternion.Euler(0f, Compuertas[i].localEulerAngles.y, -90f * Ventilacion.Puesta[i]);
            ventilando = PuntoDeControl >= 1;
        }
    }

    public sealed partial class NivelCuenca
    {
        protected override PuertaZombi[] PuertasDelCapitulo => new[] { PortonDeEstacion };
        protected override void AlCrearReplica(Infectado inf) { if (inf is InfectadoMojon m) Mojon = m; }
        protected override void VestirReplica() { PintarAntenas(); Orientar(true); }
    }

    public sealed partial class NivelCompuertas
    {
        protected override PuertaZombi[] PuertasDelCapitulo => new[] { RejaDelMando };
    }
}
