using System;
using System.IO;
using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Enemigos;
using SP.Player;
using SP.Vehicles;

namespace SP.Red
{
    // Ordenes de los invitados a la tropa y estado propio de cada modo. El invitado usa los mismos menus y teclas de siempre: la orden se corta
    // justo donde llegaria al cerebro del soldado (AiBrain, VehicleBrain) y sigue en la maquina del anfitrion.
    public sealed partial class CoopDeCampana
    {
        public enum Orden : byte { Mover, Encolar, Atacar, Seguir, Cubrirse, Subir, AtacarVehiculo, Cancelar }
        const float SegundosEntreRepetidas = 0.25f;

        // (soldado, a donde o null si sigue a alguien, a quien sigue). Lo escucha quien sostiene ordenes por su cuenta (MandoDeDominio).
        public static event Action<Soldier, Vector3?, Soldier> OrdenDeInvitado;
        public static event Action<Vehicle, Vector3?> OrdenDeInvitadoAVehiculo;
        public static event Action<Soldier> OrdenCancelada;   // fase 4 (F): el invitado suelta a una unidad
        public int OrdenesPedidas { get; private set; }     // invitado: mandadas; anfitrion: cumplidas

        Soldier ultimoOrdenado; Orden ultimaOrden; Vector3 ultimoPunto; float relojDeOrden;

        static bool Bloquea => CampanaEnRed.SoyInvitado && Activo != null;

        // true = la orden no se cumple aca (soy un invitado): ya salio para el anfitrion.
        public static bool OrdenEnRed(Soldier s, Orden que, Vector3 punto = default, Component blanco = null, Vector3 lado = default, float segundos = 0f)
        {
            if (!Bloquea) return false;
            var a = Activo;
            if (Copiando || !a.alDia || !a.preparada || s == null || s.Team != TeamId.Player || s == a.MiSoldado || CampanaEnRed.EsDeOtroJugador(s)) return true;
            var c = a.DeSoldado(s);
            if (c == null) return true;
            float ahora = Ahora;
            if (s == a.ultimoOrdenado && que == a.ultimaOrden && (punto - a.ultimoPunto).sqrMagnitude < 0.04f && ahora - a.relojDeOrden < SegundosEntreRepetidas) return true;
            a.ultimoOrdenado = s; a.ultimaOrden = que; a.ultimoPunto = punto; a.relojDeOrden = ahora;
            ushort objetivo = blanco != null && a.porCuerpo.TryGetValue(blanco.transform, out var b) ? b.Numero : (ushort)0;
            a.OrdenesPedidas++;
            PedirOrden(a, que, c.Numero, punto, objetivo, lado, segundos);
            return true;
        }

        // Aparte: una lambda que captura parametros pide memoria al entrar al metodo, aunque no haya red.
        static void PedirOrden(CoopDeCampana a, Orden que, ushort quien, Vector3 punto, ushort objetivo, Vector3 lado, float segundos) =>
            a.Pedir(P.Orden, w => { w.Write((byte)que); w.Write(quien); Escribir(w, punto); w.Write(objetivo); EscribirCorto(w, lado); w.Write(segundos); });
        static void PedirOrdenDeVehiculo(CoopDeCampana a, ushort quien, Vector3 punto) =>
            a.Pedir(P.OrdenDeVehiculo, w => { w.Write(quien); Escribir(w, punto); });

        // Vehiculo con un aliado al volante. El que manejo yo lo lleva mi maquina (conduccion automatica incluida).
        public static bool OrdenEnRed(Vehicle v, Vector3? punto)
        {
            if (!Bloquea) return v != null && CampanaEnRed.EsDeOtroJugador(v.Driver);
            var a = Activo;
            if (a.miVehiculo != null && v == a.miVehiculo.Vehiculo && a.miAsiento == VehicleSeatRole.Driver) return false;
            if (!Copiando && a.alDia && a.preparada && v != null && punto.HasValue && a.porCuerpo.TryGetValue(v.transform, out var c))
            {
                a.OrdenesPedidas++;
                PedirOrdenDeVehiculo(a, c.Numero, punto.Value);
            }
            return true;
        }

        void CumplirOrden(Soldier jefe, BinaryReader r)
        {
            var que = (Orden)r.ReadByte(); ushort quien = r.ReadUInt16(); Vector3 punto = Leer(r); ushort objetivo = r.ReadUInt16(); Vector3 lado = LeerCorto(r); float segundos = r.ReadSingle();
            if (!porNumero.TryGetValue(quien, out var c) || c.Soldado == null) return;
            var s = c.Soldado;
            if (s.Team != TeamId.Player || !s.Health.IsAlive || s.Brain == null || CampanaEnRed.EsDeOtroJugador(s) || OrderService.LoManejaElJugador(s) || float.IsNaN(punto.sqrMagnitude)) return;
            porNumero.TryGetValue(objetivo, out var o);
            var cerebro = s.Brain;
            if (que <= Orden.Cubrirse && que != Orden.Encolar) OrderService.BajarSiVaMontado(s);
            if (que != Orden.Subir) cerebro.IsPossessedByPlayer = false;
            var especial = s.GetComponent<EnemigoDeCampo>();
            switch (que)
            {
                case Orden.Mover: case Orden.Encolar:
                    if (especial != null) especial.DestinoDeMarcha = punto; else cerebro.IssueMoveOrder(punto, que == Orden.Encolar);
                    OrdenDeInvitado?.Invoke(s, punto, null);
                    break;
                case Orden.Seguir:
                    var aQuien = o != null && o.Soldado != null ? o.Soldado : jefe;
                    if (aQuien == null) return;
                    if (especial != null) especial.DestinoDeMarcha = aQuien.transform.position; else cerebro.IssueFollowOrder(aQuien, lado, segundos);
                    OrdenDeInvitado?.Invoke(s, null, aQuien);
                    break;
                case Orden.Atacar:
                    if (o == null || o.Soldado == null || o.Soldado.Team == s.Team) return;
                    cerebro.IssueAttackOrder(o.Soldado);
                    OrdenDeInvitado?.Invoke(s, o.T.position, null);
                    break;
                case Orden.AtacarVehiculo: if (o == null || o.Vehiculo == null) return; cerebro.IssueAttackVehicleOrder(o.Vehiculo); break;
                case Orden.Subir: if (o == null || o.Vehiculo == null) return; cerebro.IssueMountOrder(o.Vehiculo); break;
                case Orden.Cubrirse: cerebro.IssueCoverOrder(punto, Cobertura(punto)); OrdenDeInvitado?.Invoke(s, punto, null); break;
                case Orden.Cancelar: cerebro.CancelOrder(); OrdenCancelada?.Invoke(s); break;
            }
            OrdenesPedidas++;
        }

        static Collider Cobertura(Vector3 punto)
        {
            int n = Physics.OverlapSphereNonAlloc(punto + Vector3.up * 0.6f, 1.6f, cerca, ~0, QueryTriggerInteraction.Ignore);
            Collider mejor = null; float d = float.MaxValue;
            for (int k = 0; k < n; k++)
            {
                if (cerca[k] is TerrainCollider || cerca[k].GetComponentInParent<Soldier>() != null) continue;
                float x = (cerca[k].bounds.center - punto).sqrMagnitude;
                if (x < d) { d = x; mejor = cerca[k]; }
            }
            return mejor;
        }

        void CumplirOrdenDeVehiculo(BinaryReader r)
        {
            ushort cual = r.ReadUInt16(); Vector3 punto = Leer(r);
            if (!porNumero.TryGetValue(cual, out var c) || c.Vehiculo == null || c.Vehiculo.IsDestroyed || c.Vehiculo.Bando != TeamId.Player) return;
            var chofer = c.Vehiculo.Driver;
            if (chofer == null || (chofer.Brain != null && chofer.Brain.IsPossessedByPlayer) || !c.Vehiculo.TryGetComponent<VehicleBrain>(out var cerebro)) return;
            cerebro.IssueMoveOrder(punto);
            OrdenDeInvitadoAVehiculo?.Invoke(c.Vehiculo, punto);
            OrdenesPedidas++;
        }

        // ------------------------------------------------------------ estado del modo
        float relojDeModo;
        byte[] modoMandado;
        public int EstadosDeModo { get; private set; }

        internal void PedirAlModo(Action<BinaryWriter> que) { if (!red.EsAnfitrion && alDia && preparada) Pedir(P.Modo, que); }
        internal void AvisarDelModo(Action<BinaryWriter> que) { if (red.EsAnfitrion && preparada) Avisar(E.ModoAviso, que); }

        void MandarModo(float dt)
        {
            var modo = ModoEnRed.Actual;
            if (modo == null || (relojDeModo -= dt) > 0f) return;
            relojDeModo = modo.Cada;
            var m = new MemoryStream();
            using var w = new BinaryWriter(m);
            modo.Escribir(w); w.Flush();
            var datos = m.ToArray();
            if (Iguales(modoMandado, datos)) return;
            modoMandado = datos; EstadosDeModo++;
            Avisar(E.Modo, x => x.Write(datos));
        }
    }
}
