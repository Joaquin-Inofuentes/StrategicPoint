using System.Collections.Generic;
using System.IO;
using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Player;
using SP.Vehicles;

namespace SP.Red
{
    // Vehiculos: quien va en cada asiento lo decide el anfitrion y se replica. Quien maneja lo mueve en su maquina (igual que a su soldado) y
    // quien va en un arma apunta y tira en la suya; el anfitrion copia la postura, revisa la cadencia y cobra el dano.
    public sealed partial class CoopDeCampana
    {
        const byte Abajo = 255, Cualquiera = 254;
        const float DistanciaParaSubir = 14f, SaltoDeVehiculo = 25f;
        static readonly VehicleSeatRole[] Asientos = { VehicleSeatRole.Driver, VehicleSeatRole.Gunner, VehicleSeatRole.Passenger1, VehicleSeatRole.Passenger2 };

        Cuerpo miVehiculo;                 // invitado: donde voy montado
        VehicleSeatRole? miAsiento;
        public Vehicle MiVehiculo => miVehiculo?.Vehiculo;
        public VehicleSeatRole? MiAsiento => miAsiento;
        public int CanonazosPedidos { get; private set; }

        // ------------------------------------------------------------ pedidos (los llama Vehicle)
        // true = soy un invitado: no se sube ni se baja a nadie aca, se le pide al anfitrion.
        public static bool AsientoEnRed(Vehicle v, Soldier s, VehicleSeatRole? rol, bool bajar)
        {
            if (!Bloquea || Copiando) return false;
            var a = Activo;
            var c = a.DeSoldado(s);
            if (c != null && a.alDia && a.preparada && v != null && a.porCuerpo.TryGetValue(v.transform, out var cv))
                a.Pedir(P.Asiento, w => { w.Write(cv.Numero); w.Write(c.Numero); w.Write(bajar ? Abajo : rol.HasValue ? (byte)rol.Value : Cualquiera); });
            return true;
        }

        void Sentar(Invitado i, BinaryReader r)
        {
            ushort cual = r.ReadUInt16(), quien = r.ReadUInt16(); byte rol = r.ReadByte();
            if (!porNumero.TryGetValue(cual, out var cv) || cv.Vehiculo == null || !porNumero.TryGetValue(quien, out var c) || c.Soldado == null) return;
            var v = cv.Vehiculo; var s = c.Soldado;
            bool mio = c == i.Suyo;
            if (s.Team != TeamId.Player || (!mio && s.Brain != null && s.Brain.IsPossessedByPlayer)) return;
            bool aBordo = v.RoleOf(s) != null;
            if (rol == Abajo) { if (aBordo) v.Dismount(s); return; }
            if (v.IsDestroyed || !s.Health.IsAlive || v.IsMountAnimating(s)) return;
            if (!aBordo)
            {
                if (!mio || (s.Brain != null && s.Brain.MontadoEnVehiculo) || Vector3.Distance(v.transform.position, s.transform.position) > DistanciaParaSubir) return;
                v.Mount(s, rol == Cualquiera ? (VehicleSeatRole?)null : (VehicleSeatRole)rol);
                return;
            }
            if (rol == Cualquiera) return;
            var otro = v.SoldierInSeat((VehicleSeatRole)rol);
            if (otro == null) v.MoveToSeat(s, (VehicleSeatRole)rol);
            else if (otro != s && (otro.Brain == null || !otro.Brain.IsPossessedByPlayer)) v.SwapSeats(s, otro);
        }

        // ------------------------------------------------------------ anfitrion
        static Vehicle DondeVa(Soldier s)
        {
            if (s == null || s.Brain == null || !s.Brain.MontadoEnVehiculo) return null;
            for (int k = 0; k < Vehicle.Todos.Count; k++) if (Vehicle.Todos[k] != null && Vehicle.Todos[k].RoleOf(s) != null) return Vehicle.Todos[k];
            return null;
        }

        // Lo que el invitado dice de su asiento, en el mismo mensaje que su posicion.
        void EscribirPuesto(BinaryWriter w)
        {
            var v = MiVehiculo;
            var arma = v == null ? null : miAsiento == VehicleSeatRole.Gunner ? v.TorretaCanon : miAsiento == VehicleSeatRole.Passenger1 ? v.TorretaMetralleta : null;
            if (v != null && miAsiento == VehicleSeatRole.Driver)
            {
                w.Write((byte)1); w.Write(miVehiculo.Numero); w.Write(correccion); Escribir(w, v.transform.position);
                var q = v.transform.rotation; w.Write(q.x); w.Write(q.y); w.Write(q.z); w.Write(q.w);
                w.Write(v.TryGetComponent<VehicleMotor>(out var m) ? m.CurrentSpeed : 0f);
            }
            else if (arma != null) { w.Write((byte)2); var g = arma.transform.eulerAngles; w.Write(g.x); w.Write(g.y); }
            else w.Write((byte)0);
        }

        void LeerPuesto(int jugador, Invitado i, BinaryReader r)
        {
            byte que = r.ReadByte();
            if (que == 0) return;
            var s = i.Suyo?.Soldado;
            var v = DondeVa(s);
            if (que == 2)
            {
                float x = r.ReadSingle(), y = r.ReadSingle();
                var arma = v == null || v.IsDestroyed ? null : v.RoleOf(s) == VehicleSeatRole.Gunner ? v.TorretaCanon : v.RoleOf(s) == VehicleSeatRole.Passenger1 ? v.TorretaMetralleta : null;
                if (arma != null) arma.transform.rotation = Quaternion.Euler(x, y, 0f);
                return;
            }
            ushort cual = r.ReadUInt16(); byte cor = r.ReadByte(); Vector3 donde = Leer(r);
            var giro = new Quaternion(r.ReadSingle(), r.ReadSingle(), r.ReadSingle(), r.ReadSingle()); float rapidez = r.ReadSingle();
            if (v == null || v.IsDestroyed || v.Driver != s || cor != i.Correccion || !porCuerpo.TryGetValue(v.transform, out var cv) || cv.Numero != cual) return;
            if (!(Mathf.Abs(giro.x * giro.x + giro.y * giro.y + giro.z * giro.z + giro.w * giro.w - 1f) < 0.05f) || !(donde.sqrMagnitude < 1e8f)) return;
            if ((donde - v.transform.position).sqrMagnitude > SaltoDeVehiculo * SaltoDeVehiculo)
            {
                Correcciones++; i.Correccion++;
                Avisar(E.CorregirVehiculo, w => { w.Write((byte)jugador); w.Write(i.Correccion); w.Write(cv.Numero); Escribir(w, v.transform.position); w.Write(v.transform.eulerAngles.y); });
                return;
            }
            i.VehiculoA = donde; i.VehiculoGiro = giro; i.VehiculoRapidez = rapidez; i.Maneja = v;
        }

        // Un invitado montado: su soldado va con el vehiculo; si maneja, el vehiculo va a donde dice su maquina.
        void LlevarMontado(Invitado i, Soldier s, float dt)
        {
            var v = DondeVa(s);
            if (v == null) return;
            v.PlayerAboard = true;
            i.Abordo = v; i.ConLugar = false; i.Puesto = s.transform.position;
            bool maneja = v.Driver == s;
            if (v.TryGetComponent<VehicleBrain>(out var cerebro) && maneja) cerebro.IsPlayerDriving = true;
            if (!maneja || i.Maneja != v || v.IsDestroyed || !v.TryGetComponent<VehicleMotor>(out var motor)) return;
            var t = v.transform;
            var paso = Vector3.ClampMagnitude((i.VehiculoA - t.position) * Mathf.Min(1f, dt * 14f), (motor.MaxSpeed * 1.7f + 6f) * dt);
            motor.LlevarA(t.position + paso, Quaternion.Slerp(t.rotation, i.VehiculoGiro, Mathf.Min(1f, dt * 14f)), i.VehiculoRapidez);
        }

        // El invitado dejo el vehiculo (se bajo, lo bajaron, exploto o se fue de la partida).
        void SoltarVehiculo(Invitado i)
        {
            var v = i.Abordo;
            i.Abordo = null; i.Maneja = null;
            if (v == null) return;
            var drv = PlayerInputDriver.Activo;
            bool yo = drv != null && drv.CurrentSeat.HasValue && drv.Vehicle == v;
            v.PlayerAboard = yo;
            if (v.TryGetComponent<VehicleBrain>(out var cerebro) && !(yo && drv.CurrentSeat == VehicleSeatRole.Driver)) cerebro.IsPlayerDriving = false;
        }

        static bool MismosAsientos(ushort[] a, ushort[] b) { for (int k = 0; k < 4; k++) if (a[k] != b[k]) return false; return true; }

        void MandarAsientos(bool todos)
        {
            for (int k = 0; k < cuerpos.Count; k++)
            {
                var c = cuerpos[k];
                if (c.Vehiculo == null) continue;
                var ahora = new ushort[4];
                for (int j = 0; j < 4; j++) { var q = DeSoldado(c.Vehiculo.SoldierInSeat(Asientos[j])); ahora[j] = q != null ? q.Numero : (ushort)0; }
                bool vacio = c.Sentados == null && MismosAsientos(ahora, new ushort[4]);
                if (!todos && (vacio || (c.Sentados != null && MismosAsientos(c.Sentados, ahora)))) continue;
                if (todos && vacio) continue;
                c.Sentados = ahora;
                Avisar(E.Asientos, w => { w.Write(c.Numero); for (int j = 0; j < 4; j++) w.Write(ahora[j]); });
            }
        }

        void AlTirarCanon(TurretWeapon arma, Vector3 boca, Vector3 dir)
        {
            if (Copiando) return;
            var v = arma.Vehiculo;
            if (v == null || !porCuerpo.TryGetValue(v.transform, out var c)) return;
            bool canon = v.TorretaCanon == arma;
            void Cuerpo_(BinaryWriter w) { w.Write(c.Numero); w.Write(canon); w.Write((byte)arma.Ammo); Escribir(w, boca); Escribir(w, dir); }
            if (red.EsAnfitrion) Avisar(E.Canon, Cuerpo_, canon);
            else if (c == miVehiculo) { CanonazosPedidos++; Pedir(P.Canon, Cuerpo_); }
        }

        void TirarCanon(Invitado i, Soldier s, BinaryReader r)
        {
            r.ReadUInt16(); bool canon = r.ReadBoolean(); var municion = (TurretWeapon.AmmoType)r.ReadByte(); Vector3 boca = Leer(r), dir = Leer(r);
            var v = DondeVa(s);
            if (v == null || v.IsDestroyed || dir.sqrMagnitude < 0.5f || v.RoleOf(s) != (canon ? VehicleSeatRole.Gunner : VehicleSeatRole.Passenger1)) return;
            var arma = canon ? v.TorretaCanon : v.TorretaMetralleta;
            if (arma == null || (boca - v.transform.position).sqrMagnitude > 900f) return;
            float ahora = Time.unscaledTime;
            i.MargenDeCanon = Mathf.Min(canon ? 1.5f : 8f, i.MargenDeCanon + (ahora - i.UltimoCanon) / Mathf.Max(0.03f, arma.EffectiveCooldown) * 1.2f);
            i.UltimoCanon = ahora;
            if (i.MargenDeCanon < 1f) { TirosRechazados++; return; }
            i.MargenDeCanon -= 1f;
            CanonazosPedidos++;
            arma.PonerMunicion(municion);
            arma.transform.rotation = Quaternion.LookRotation(dir);
            arma.DispararReplicado(null, dir.normalized);
        }

        // ------------------------------------------------------------ invitado
        readonly List<Soldier> bajan = new List<Soldier>();

        void AplicarAsientos(BinaryReader r)
        {
            ushort cual = r.ReadUInt16();
            var van = new ushort[4];
            for (int j = 0; j < 4; j++) van[j] = r.ReadUInt16();
            if (!porNumero.TryGetValue(cual, out var c) || c.Vehiculo == null) return;
            c.Sentados = van;
            var v = c.Vehiculo;
            bajan.Clear();
            for (int j = 0; j < 4; j++)
            {
                var hoy = v.SoldierInSeat(Asientos[j]);
                if (hoy != null && (!porNumero.TryGetValue(van[j], out var debe) || debe.Soldado != hoy)) bajan.Add(hoy);
            }
            foreach (var s in bajan) v.Dismount(s);
            for (int j = 0; j < 4; j++)
            {
                if (van[j] == 0 || !porNumero.TryGetValue(van[j], out var debe) || debe.Soldado == null || v.SoldierInSeat(Asientos[j]) == debe.Soldado) continue;
                var antes = DondeVa(debe.Soldado);
                if (antes != null) antes.Dismount(debe.Soldado);
                v.Mount(debe.Soldado, Asientos[j], true);
            }
            RevisarMiAsiento();
        }

        void RevisarMiAsiento()
        {
            var yo = MiSoldado;
            var v = DondeVa(yo);
            var rol = v != null ? v.RoleOf(yo) : null;
            Cuerpo c = null;
            if (v != null) porCuerpo.TryGetValue(v.transform, out c);
            if (c == miVehiculo && rol == miAsiento) return;
            miVehiculo = c; miAsiento = c != null ? rol : null;
            if (c != null) { c.ConFoto = false; c.Hasta = c.T.position; c.GiroHasta = c.T.rotation; }
            var drv = PlayerInputDriver.Activo;
            if (drv != null) drv.AsientoDeRed(v, miAsiento);
            GameLog.Line("[Red] " + (v == null ? "bajo del vehiculo" : $"voy en {v.name} de {rol}"));
        }

        void MostrarCanon(BinaryReader r)
        {
            ushort cual = r.ReadUInt16(); bool canon = r.ReadBoolean(); var municion = (TurretWeapon.AmmoType)r.ReadByte(); Vector3 boca = Leer(r), dir = Leer(r);
            if (!porNumero.TryGetValue(cual, out var c) || c.Vehiculo == null || dir.sqrMagnitude < 0.5f) return;
            if (c == miVehiculo && miAsiento == (canon ? VehicleSeatRole.Gunner : VehicleSeatRole.Passenger1)) return;   // ya lo vi: lo tire yo
            var arma = canon ? c.Vehiculo.TorretaCanon : c.Vehiculo.TorretaMetralleta;
            if (arma == null) return;
            arma.PonerMunicion(municion);
            arma.transform.rotation = Quaternion.LookRotation(dir);
            arma.DispararReplicado(boca, dir.normalized);
        }

        static void EscribirArma(BinaryWriter w, TurretWeapon arma)
        {
            if (arma == null) return;
            var g = arma.transform.eulerAngles;
            w.Write((byte)Mathf.RoundToInt(Mathf.Repeat(g.x, 360f) / 360f * 255f)); w.Write(Angulo(g.y));
        }

        void GirarArmas(Cuerpo c, float dt)
        {
            float k = Mathf.Min(1f, dt * 14f);
            if (c.ConCanon && c.Vehiculo.TorretaCanon != null && !(c == miVehiculo && miAsiento == VehicleSeatRole.Gunner))
                c.Vehiculo.TorretaCanon.transform.rotation = Quaternion.Slerp(c.Vehiculo.TorretaCanon.transform.rotation, c.GiroCanon, k);
            if (c.ConMetralleta && c.Vehiculo.TorretaMetralleta != null && !(c == miVehiculo && miAsiento == VehicleSeatRole.Passenger1))
                c.Vehiculo.TorretaMetralleta.transform.rotation = Quaternion.Slerp(c.Vehiculo.TorretaMetralleta.transform.rotation, c.GiroMetralleta, k);
        }
    }
}
