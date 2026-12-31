using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using SP.Actors;
using SP.Combat;
using SP.Red;
using SP.UI;

namespace SP.Zombis
{
    // Sal Negra en cooperativo sobre la replica de la campana. Los cuatro soldados y los puzles nacen iguales en cada maquina (misma escena, misma
    // semilla); CoopDeCampana lleva soldados, tiros, auxilio y resultado, y aca viaja lo del capitulo: puzles, puertas, refugio e infectados.
    public sealed partial class SalNegraDirector : IModoEnRed
    {
        const byte AvisoDeTexto = 1, AvisoDeSonido = 2;
        const byte PedidoDeManos = 1, PedidoDeGolpe = 2;
        const byte Empuja = 1, SinLuz = 2;   // y en los bits 2 y 3, el contador de pulsaciones de forcejeo modulo 4
        const float RefrescoDeManos = 0.5f;

        sealed class DeOtro { public bool Usa; public byte Manos; }
        readonly Dictionary<SupervivienteZombi, DeOtro> otros = new Dictionary<SupervivienteZombi, DeOtro>();
        byte manosMandadas; float relojDeManos;
        public int FotosDelCapitulo { get; private set; }     // invitado: recibidas
        public int GolpesDeOtros { get; private set; }        // anfitrion: aciertos de invitados cobrados

        public bool ConSoldado => true;
        public GameObject Molde(TeamId bando, bool vehiculo) => vehiculo ? null : bando == TeamId.Player ? sistemas.prefabAliado : sistemas.prefabEnemigo;
        public float Cada => 0.1f;

        public void Escribir(BinaryWriter w)
        {
            Nivel.EscribirElenco(w);
            var foto = Nivel.Capturar().Escribir();
            w.Write(foto.Length); w.Write(foto);
        }

        public void Leer(BinaryReader r)
        {
            Nivel.LeerElenco(r);
            Nivel.Replicar(EstadoDeRed.Leer(r.ReadBytes(r.ReadInt32())));
            FotosDelCapitulo++;
        }

        void Mandar(byte que, string texto) { if (Sesion.EnRed && Sesion.TengoAutoridad) ModoEnRed.Avisar(w => { w.Write(que); w.Write(texto); }); }

        public void Aviso(BinaryReader r)
        {
            byte que = r.ReadByte(); string texto = SP.Red.TextoDeRed.Leer(r);
            if (que == AvisoDeSonido) Sonar(texto);
            else AvisoUnico.Mostrar(texto, 3f, new Color(1f, 0.9f, 0.6f), AvisoUnico.PrioridadAlta);
        }

        // ------------------------------------------------------------ anfitrion
        DeOtro De(SupervivienteZombi s)
        {
            if (!otros.TryGetValue(s, out var o)) otros[s] = o = new DeOtro();
            return o;
        }

        // [E] de un invitado: la capa comun lo repite en cada cuadro mientras lo mantiene.
        public void UsaOtro(Soldier s) { if (s.TryGetComponent<SupervivienteZombi>(out var z)) De(z).Usa = true; }

        ComandoDeJugador OrdenDeOtro(SupervivienteZombi s)
        {
            var o = De(s);
            var c = new ComandoDeJugador { Rumbo = s.transform.eulerAngles.y, Empujar = (o.Manos & Empuja) != 0, SinLuz = (o.Manos & SinLuz) != 0, Pulsos = (byte)((o.Manos >> 2) & 3) };
            c.Usar = o.Usa && Nivel.ParaReanimar(s) == null;   // levantar a un caido lo pide aparte
            s.Linterna = !c.SinLuz;
            o.Usa = false;
            return c;
        }

        public void Pedido(int jugador, Soldier suyo, BinaryReader r)
        {
            if (suyo == null || !suyo.TryGetComponent<SupervivienteZombi>(out var s)) return;
            if (r.ReadByte() == PedidoDeManos) { De(s).Manos = r.ReadByte(); return; }
            int numero = r.ReadUInt16(), dano = r.ReadUInt16(); bool mortal = r.ReadBoolean();
            if (!suyo.Health.IsAlive || s.Cuerpo.Weapon.Trabada) return;
            foreach (var i in Infectado.Vivos)
            {
                if (i.Numero != numero || !i.Salud.IsAlive) continue;
                GolpesDeOtros++;
                i.Salud.TakeDamage(Mathf.Min(dano, WeaponCatalog.Get(suyo.Weapon.CurrentWeaponKind).Damage * 2), suyo.Id, mortal);
                return;
            }
        }

        // ------------------------------------------------------------ invitado
        public void PedirGolpe(Infectado a, int dano, bool mortal) => ModoEnRed.Pedir(w =>
        {
            w.Write(PedidoDeGolpe); w.Write((ushort)a.Numero); w.Write((ushort)Mathf.Clamp(dano, 0, 65535)); w.Write(mortal);
        });

        void PasoDeInvitado(float dt)
        {
            Nivel.PasoDeCliente(dt);
            var teclado = Keyboard.current;
            byte manos = (byte)((EnPrimeraPersona && teclado != null && teclado.vKey.isPressed ? Empuja : 0) | (linternaPrendida ? 0 : SinLuz) | ((MandoDeForcejeo.Cuenta & 3) << 2));
            relojDeManos += dt;
            if (manos == manosMandadas && relojDeManos < RefrescoDeManos) return;
            manosMandadas = manos; relojDeManos = 0f;
            ModoEnRed.Pedir(w => { w.Write(PedidoDeManos); w.Write(manos); });
        }
    }
}
