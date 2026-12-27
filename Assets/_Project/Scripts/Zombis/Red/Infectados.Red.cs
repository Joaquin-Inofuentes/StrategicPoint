using System.Collections.Generic;
using UnityEngine;

// El byte DatoDeRed de cada especial: lo que un cliente necesita para verlo igual. Codificar(Leer(x)) tiene que dar x.
namespace SP.Zombis
{
    public sealed partial class InfectadoZancudo
    {
        public override byte DatoDeRed => (byte)((Presa != null ? Presa.Jugador + 1 : 0) | (agazapado > 0f ? 8 : 0) | (vuelo > 0f ? 16 : 0));

        public override void Replicar(int vida, bool alerta, float muerto, byte dato, IReadOnlyList<SupervivienteZombi> equipo)
        {
            base.Replicar(vida, alerta, muerto, dato, equipo);
            int k = dato & 7;
            Presa = k > 0 && k <= equipo.Count ? equipo[k - 1] : null;
            agazapado = (dato & 8) != 0 ? SegundosDeAviso * 0.6f : 0f;
            vuelo = (dato & 16) != 0 ? SegundosDeSalto * 0.5f : 0f;
        }
    }

    public sealed partial class InfectadoOdre
    {
        public override byte DatoDeRed =>
            (byte)((Reventado ? 1 : 0) | ((hinchazon > 0f ? Mathf.Clamp(Mathf.RoundToInt(hinchazon / SegundosDeHinchazon * 100f), 1, 127) : 0) << 1));

        public override void Replicar(int vida, bool alerta, float muerto, byte dato, IReadOnlyList<SupervivienteZombi> equipo)
        {
            base.Replicar(vida, alerta, muerto, dato, equipo);
            Reventado = (dato & 1) != 0;
            hinchazon = (dato >> 1) * SegundosDeHinchazon / 100f;
            modelo.gameObject.SetActive(!Reventado); charco.gameObject.SetActive(Reventado);
        }
    }

    public sealed partial class InfectadoCostra
    {
        public override byte DatoDeRed => (byte)((corriendo > 0f ? 1 : 0) | (aviso > 0f ? 2 : 0) | (aturdido > 0f ? 4 : 0));

        public override void Replicar(int vida, bool alerta, float muerto, byte dato, IReadOnlyList<SupervivienteZombi> equipo)
        {
            base.Replicar(vida, alerta, muerto, dato, equipo);
            corriendo = (dato & 1) != 0 ? 0.5f : 0f;
            aviso = (dato & 2) != 0 ? SegundosDeAviso * 0.6f : 0f;
            aturdido = (dato & 4) != 0 ? 0.5f : 0f;
        }
    }

    public sealed partial class InfectadoFarolero
    {
        public override byte DatoDeRed => (byte)((Enfurecido ? 1 : 0) | (Mathf.Clamp(Mathf.RoundToInt(Excitacion / SegundosDeAguante * 100f), 0, 127) << 1));

        public override void Replicar(int vida, bool alerta, float muerto, byte dato, IReadOnlyList<SupervivienteZombi> equipo)
        {
            base.Replicar(vida, alerta, muerto, dato, equipo);
            Enfurecido = (dato & 1) != 0;
            Excitacion = (dato >> 1) * SegundosDeAguante / 100f;
        }
    }

    public sealed partial class InfectadoMojon
    {
        // 2 bits de gesto y 6 de cuanto le queda mojado, en cuartos de segundo.
        public override byte DatoDeRed => (byte)((int)Accion | (Mathf.Clamp(Mathf.CeilToInt(Mojado * 4f), 0, 63) << 2));

        public override void Replicar(int vida, bool alerta, float muerto, byte dato, IReadOnlyList<SupervivienteZombi> equipo)
        {
            base.Replicar(vida, alerta, muerto, dato, equipo);
            var gesto = (Gesto)(dato & 3);
            if (gesto != Accion) { Accion = gesto; enGesto = gesto == Gesto.Andar ? 0f : SegundosDeAviso * 0.6f; }
            float mojado = (dato >> 2) / 4f;
            if ((mojado > 0f) != (Mojado > 0f)) Vestir(mojado > 0f);
            Mojado = mojado;
        }
    }
}

namespace SP.Bestiario
{
    public sealed partial class InfectadoDeBestiario
    {
        public override byte DatoDeRed => (byte)((BajoTierra ? 1 : 0) | (Oculto ? 2 : 0));

        public override void Replicar(int vida, bool alerta, float muerto, byte dato, IReadOnlyList<SP.Zombis.SupervivienteZombi> equipo)
        {
            base.Replicar(vida, alerta, muerto, dato, equipo);
            BajoTierra = (dato & 1) != 0; Oculto = (dato & 2) != 0;
        }
    }
}
