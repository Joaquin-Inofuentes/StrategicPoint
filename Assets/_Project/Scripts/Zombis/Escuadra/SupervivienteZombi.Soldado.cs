using System;
using UnityEngine;
using UnityEngine.AI;
using SP.Actors;
using SP.Combat;
using SP.Player;
using SP.Red;
using SP.Tropa;

namespace SP.Zombis
{
    // El superviviente que es un soldado de la escuadra: camina, tira, recarga, se cura y se levanta con el codigo de la campana. Aca queda lo que
    // es del capitulo: el rescate, lo que lleva en las manos y quien lo tiene agarrado. Cuanto aguanta caido lo cuenta CaidasDeCampana.
    public sealed partial class SupervivienteZombi
    {
        public const float PasoConCarga = 0.65f, AlturaDelPivoteViejo = 1.05f;

        public Soldier Cuerpo { get; private set; }
        public bool EsSoldado => Cuerpo != null;
        public bool Dirigido;                 // partida automatica: el bot maneja este cuerpo en vez de una persona
        public int Levantados { get; private set; }   // veces que lo levanto un companero

        float ultimoTiro = -100f, ultimoCuchillo;
        Vector3 dondeCayo;

        public void Encarnar(Soldier s)
        {
            Cuerpo = s;
            SeLevantaSolo = false;
            Preparar();
            Pertrechar();
        }

        int ReservaDelSoldado
        {
            get
            {
                var w = Cuerpo.Weapon;
                if (!w.UsaReservas || (CargadoresDeMas == 0 && w.MunicionCompleta())) return ReservaMaxima;
                // Con cargadores de mas (arenas de olas) "lleno" es la reserva entera: si no, con media carga la caja no se ofrecia.
                int lleno = w.MagazineSize * (WeaponHolder.CargadoresDeReserva + CargadoresDeMas);
                if (CargadoresDeMas > 0 && w.ReservaActual >= lleno && w.CurrentAmmo >= w.MagazineSize) return ReservaMaxima;
                return Mathf.Clamp(Mathf.RoundToInt(ReservaMaxima * w.ReservaActual / (float)Mathf.Max(1, lleno)), 0, ReservaMaxima - 1);
            }
        }

        // Arenas de olas: la caja de municion deja el doble de reserva. El fusil de la campana lleva 24 + 96 balas y el de las olas viejas
        // llevaba 30 + 240: con la carga comun no alcanzaba para una ola. Solo cuenta para quien maneja la persona (a los demas no se les acaban).
        public int CargadoresDeMas;

        public void Abastecer() { if (EsSoldado) Pertrechar(); }

        void Pertrechar()
        {
            Cuerpo.Weapon.ReponerMunicion();
            if (CargadoresDeMas > 0) Cuerpo.Weapon.AgregarMunicion(CargadoresDeMas);
            if (CatalogoDeTropa.Existe(Cuerpo.Clase)) Cuerpo.Weapon.ReponerGranadas(CatalogoDeTropa.De(Cuerpo.Clase).Granadas);
        }

        void LevantarSoldado(float fraccion = 1f)
        {
            Salud.PermitirAuxilio();
            if (!Salud.IsAlive) SP.Player.Reanimacion.Ejecutar(Cuerpo, fraccion);
            Cuerpo.RestoDeCaida = -1f;
        }

        // Las posiciones de los capitulos vienen con el pivote del superviviente viejo: se apoya al soldado en el piso que haya debajo.
        void UbicarSoldado(Vector3 posicion)
        {
            float pies = posicion.y - AlturaDelPivoteViejo;
            if (Piso(posicion, out float y)) pies = y;
            Cuerpo.transform.position = new Vector3(posicion.x, pies + SoldierMotor.PivoteSobrePiso, posicion.z);
            if (Cuerpo.Motor != null) Cuerpo.Motor.ResetMotionState();
        }

        static readonly RaycastHit[] pisos = new RaycastHit[16];
        static bool Piso(Vector3 desde, out float y)
        {
            y = float.NegativeInfinity;
            int n = Physics.RaycastNonAlloc(desde + Vector3.up * 0.2f, Vector3.down, pisos, 3f, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++)
            {
                var c = pisos[i].collider;
                if (c.GetComponentInParent<Soldier>() != null || c.GetComponentInParent<Infectado>() != null) continue;
                if (pisos[i].point.y > y) y = pisos[i].point.y;
            }
            return y > float.NegativeInfinity;
        }

        void ArrastrarSoldado(Vector3 delta)
        {
            var t = Cuerpo.transform;
            var pies = t.position - Vector3.up * SoldierMotor.PivoteSobrePiso;
            if (!NavMesh.SamplePosition(pies + delta, out var h, 0.6f, NavMesh.AllAreas)) return;
            t.position = new Vector3(h.position.x, t.position.y, h.position.z);
        }

        void PasoDeSoldado(float dt)
        {
            if (!Salud.IsAlive)
            {
                if (EnPie) { dondeCayo = Cuerpo.transform.position; Caer(); }
                if (Salud.MuerteDefinitiva) Estado = EstadoDeSuperviviente.Muerto;
                if (Estado == EstadoDeSuperviviente.Muerto) return;
                Reanimacion = Mathf.Max(0f, Reanimacion - dt);
                if (Cuerpo.RestoDeCaida >= 0f) Desangre = Cuerpo.RestoDeCaida;   // el reloj es el de todos; aca se copia para el HUD y la red
                Sujetar();
                return;
            }
            if (Estado == EstadoDeSuperviviente.Caido) { Estado = EstadoDeSuperviviente.EnPie; Levantados++; Cuerpo.RestoDeCaida = -1f; Cuerpo.Auxilio = 0f; if (Mathf.Abs(Cuerpo.transform.position.y - dondeCayo.y) > 0.6f) UbicarSoldado(dondeCayo + Vector3.up * 0.3f); }
            Forcejear(dt);
            Sujetar();
            if (Dirigido) Obedecer(dt);
            var w = Cuerpo.Weapon;
            if (w.TiempoDelUltimoDisparo > ultimoTiro)
            {
                ultimoTiro = w.TiempoDelUltimoDisparo;
                Tiros++;
                AlDisparar?.Invoke(this, w.UltimaBoca, w.UltimaBoca + w.UltimaDireccion * 60f);
            }
            // El cuchillazo tambien aparta a los que estan encima y suelta al que tienen agarrado.
            if (w.KnifeCooldownRemaining > ultimoCuchillo + 0.01f) Empujon();
            ultimoCuchillo = w.KnifeCooldownRemaining;
            empujon -= dt;
            if (empujon <= 0f && AgarradoPor == null && !Cargando && Sesion.Actual.TryComando(Jugador, out var orden) && orden.Empujar) Empujon();
        }

        public void CurarDelTodo() { Salud.Heal(Salud.MaxHealth); Caidas = 0; Curaciones++; }

        // Invitado: lo que decidio el anfitrion sobre el capitulo. Vida, lugar y armas le llegan por la replica de la campana.
        public void ReplicarCapitulo(EstadoDeSuperviviente estado, float desangre, float reanimacion, Infectado presa, bool cargando, bool linterna)
        {
            Estado = estado; Desangre = desangre; Reanimacion = reanimacion; AgarradoPor = presa; Cargando = cargando; Linterna = linterna;
            Sujetar();
        }

        // Agarrado no camina ni tira; con un bulto en las manos va despacio y no tira.
        void Sujetar()
        {
            Cuerpo.Motor.Atado = AgarradoPor != null;
            Cuerpo.Weapon.Trabada = AgarradoPor != null || Cargando;
            if (Cargando) Cuerpo.Motor.FactorDeBuff = PasoConCarga;
            else if (Mathf.Approximately(Cuerpo.Motor.FactorDeBuff, PasoConCarga)) Cuerpo.Motor.FactorDeBuff = 1f;
        }

        // Lo que haria una persona con ese comando, con las piernas y el arma del soldado.
        void Obedecer(float dt)
        {
            if (!Sesion.Actual.TryComando(Jugador, out var c)) return;
            var t = Cuerpo.transform;
            t.rotation = Quaternion.Euler(0f, c.Rumbo, 0f);
            var m = Vector2.ClampMagnitude(c.Mover, 1f);
            if (m.sqrMagnitude > 0.0001f) Cuerpo.Motor.Move(t.right * m.x + t.forward * m.y, dt);
            if (c.Recargar) Cuerpo.Weapon.Reload();
            if (!c.Disparar) return;
            // Desde los ojos, como la mira de una persona: detras de una barrera baja la boca del arma quedaba tapada.
            Vector3 ojos = t.position + Vector3.up * AlturaDeOjos, dir = Quaternion.Euler(-c.Elevacion, c.Rumbo, 0f) * Vector3.forward;
            Cuerpo.Weapon.TryFire(ojos, dir, 0f, ojos + dir * 0.4f);
        }

        // Cuerpo a la vista (cinematicas y epilogo), sea soldado o el modelo viejo.
        public void Mostrar(bool si)
        {
            if (EsSoldado) Cuerpo.SetBodyVisible(si);
            else GetComponent<CuerpoDeSuperviviente>().Mostrar(si);
        }
    }
}
