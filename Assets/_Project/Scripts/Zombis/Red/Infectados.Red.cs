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
        // Con jugadores en otra maquina el aviso se estira: la foto tarda en llegar y su respuesta en volver.
        public const float AvisoExtraEnRed = 0.25f;
        public static float MargenDeRed()
        {
            var red = SP.Red.Sesion.Red;
            if (red == null) return 0f;
            for (int i = 1; i < SP.Red.IdsDeJugador.Maximo; i++) if (red.EsRemoto(i)) return AvisoExtraEnRed;
            return 0f;
        }

        public int AvisosVistos { get; private set; }   // cliente: amagues que empezo a mostrar

        public override byte DatoDeRed => (byte)((BajoTierra ? 1 : 0) | (Oculto ? 2 : 0) | (Velado > 0f ? 4 : 0) | (Escudo > 0f ? 8 : 0) | (Aturdido > 0f ? 16 : 0));

        bool EnEmbestida => Ficha.Locomocion == Locomocion.Embiste && fase == 1;

        public void EscribirAviso(ref SP.Zombis.EstadoDeRed.Bicho b)
        {
            float k = EnEmbestida ? especial : Amague / Datos.Aviso;
            b.Amague = (byte)(k > 0f ? Mathf.Clamp(Mathf.CeilToInt(k * 255f - 0.001f), 1, 255) : 0);
            b.Modo = (byte)((fase & 3) | (avisoHabilidad > 0f ? 4 : 0) | ((Presa != null ? Presa.Jugador + 1 : 0) << 3));
        }

        public void LeerAviso(in SP.Zombis.EstadoDeRed.Bicho b, IReadOnlyList<SP.Zombis.SupervivienteZombi> equipo)
        {
            bool amagaba = Amague > 0f, embestia = EnEmbestida, usaba = avisoHabilidad > 0f;
            int presa = b.Modo >> 3 & 7;
            Presa = presa > 0 && presa <= equipo.Count ? equipo[presa - 1] : null;
            fase = b.Modo & 3;
            avisoHabilidad = (b.Modo & 4) != 0 ? 0.75f : 0f;
            especial = EnEmbestida ? b.Amague / 255f : 0f;
            Amague = EnEmbestida ? 0f : b.Amague / 255f * Datos.Aviso;
            if (!Salud.IsAlive) { Linea(false); return; }
            var blanco = Cercano(equipo);
            if (!amagaba && Amague > 0f)
            {
                AvisosVistos++;
                Voces.Sonar(Ficha, 1, Pecho);
                if (blanco != null) SP.Vfx.VfxModos.AvisoDeAtaque(Ficha.Ataque, transform.position, blanco.transform.position, Datos.Aviso - Amague, Alcanza);
            }
            if ((!embestia && EnEmbestida) || (!usaba && avisoHabilidad > 0f)) Voces.Sonar(Ficha, usaba ? 0 : 1, Pecho);
            if (Presa != null) Linea(true, Presa.transform.position);
            else if (Ficha.Ataque == Ataque.Rayo && Amague > 0f && blanco != null) Linea(true, blanco.transform.position);
            else Linea(false);
        }

        public override void Replicar(int vida, bool alerta, float muerto, byte dato, IReadOnlyList<SP.Zombis.SupervivienteZombi> equipo)
        {
            bool herido = vida < Salud.Current;
            base.Replicar(vida, alerta, muerto, dato, equipo);
            if (herido && Salud.IsAlive) Forma.Impacto();
            bool enterrado = (dato & 1) != 0, oculto = (dato & 2) != 0, velado = (dato & 4) != 0;
            if (enterrado != BajoTierra) Enterrar(enterrado);
            else if (enterrado) GetComponent<Collider>().enabled = false;
            bool redibujar = oculto != Oculto || velado != Velado > 0f;
            Oculto = oculto; Velado = velado ? 1f : 0f;
            if (redibujar) Dibujar();
            Escudo = (dato & 8) != 0 ? 1f : 0f;
            Aturdido = (dato & 16) != 0 ? 1f : 0f;
        }
    }
}
