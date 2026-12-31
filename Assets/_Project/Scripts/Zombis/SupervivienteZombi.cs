using System;
using UnityEngine;
using SP.Combat;
using SP.Red;

namespace SP.Zombis
{
    public enum EstadoDeSuperviviente { EnPie, Caido, Muerto }

    // Superviviente: obedece el ComandoDeJugador de la sesion (nunca lee teclas), venga de una persona o de un bot. Disparo instantaneo,
    // recarga, empujon, botiquin y caida: caido se puede reanimar durante 10 s, y despues muere hasta el rescate (la regla de todos los modos,
    // ReglasDeCaida). En el prototipo se levanta solo.
    // Con la escuadra de campana el cuerpo lo pone un Soldier (ver SupervivienteZombi.Soldado): aca quedan solo las reglas del capitulo.
    [RequireComponent(typeof(Health))]
    public sealed partial class SupervivienteZombi : MonoBehaviour
    {
        public const int PrimerId = 2000000;
        public const float Velocidad = 5f, AlturaDeOjos = 0.6f, Cadencia = 0.12f, CadenciaCaido = 0.45f, SegundosCaido = 5f;
        public const int DanoPorTiro = 34, VidaMaxima = 100, Cargador = 30, ReservaMaxima = 240;
        public const float SegundosDeRecarga = 1.8f, SegundosDeDesangre = SP.Tropa.ReglasDeCaida.SegundosCaido, SegundosDeReanimar = 4f, SegundosDeBotiquin = 2.5f, SegundosEntreEmpujones = 0.8f;
        public const int VidaAlReanimar = 40, CuraDeBotiquin = 70;

        public int Jugador = IdsDeJugador.Local;
        public string Nombre = "Ines";
        public bool SeLevantaSolo = true;
        public Health Salud { get; private set; }
        public EstadoDeSuperviviente Estado { get; private set; }
        public int Tiros { get; private set; }
        public int Balas { get => EsSoldado ? Cuerpo.Weapon.CurrentAmmo : balas; private set => balas = value; }
        public int Reserva { get => EsSoldado ? ReservaDelSoldado : reserva; private set => reserva = value; }
        public int Botiquines { get; private set; }
        public int Caidas { get; private set; }
        public float Recargando { get; private set; }
        public float Curando { get; private set; }
        public float Desangre { get; private set; }
        public float Reanimacion { get; private set; }
        public Infectado AgarradoPor { get; private set; }
        public int Curaciones { get; private set; }
        public bool Cargando;          // con un bulto entre las manos: camina despacio y no dispara
        public bool Linterna = true;   // apagada no despierta a los Faroleros
        public bool EnPie => Estado == EstadoDeSuperviviente.EnPie;
        public bool Vivo => Estado != EstadoDeSuperviviente.Muerto;

        public Action<SupervivienteZombi, Vector3, Vector3> AlDisparar;   // origen, punto de llegada
        public Action<SupervivienteZombi> AlCaer;
        public Action<SupervivienteZombi, bool> AlAcertar;   // tiro propio en un infectado; true si lo abatio (para las marcas del cursor)
        public int Impactos { get; private set; }   // tiros que dieron en un infectado (para la punteria del fin de partida)
        public Action<SupervivienteZombi> AlEmpujar, AlRecargar;

        CharacterController control;
        float enfriando, caido, empujon, vertical;
        int balas = Cargador, reserva = ReservaMaxima;
        int IdPropio => EsSoldado ? Cuerpo.Id : PrimerId + Jugador;

        public void Preparar()
        {
            Salud = GetComponent<Health>();
            if (!EsSoldado && !TryGetComponent(out control)) control = gameObject.AddComponent<CharacterController>();
            Salud.Initialize(IdPropio, VidaMaxima);
            SP.Adaptativa.MedidorDeDesempeno.Anotar(this);
            Estado = EstadoDeSuperviviente.EnPie;
            Balas = Cargador; Reserva = ReservaMaxima; Botiquines = 0; Caidas = 0;
            Recargando = Curando = Desangre = Reanimacion = 0f; AgarradoPor = null; GraciaDeAgarre = 0f; Cargando = false; Linterna = true;
        }

        // Vuelve a estar en pie en 'posicion' (punto de control o rescate).
        public void Reponer(Vector3 posicion, int vida)
        {
            if (EsSoldado) LevantarSoldado();
            Teletransportar(posicion);
            Salud.Initialize(IdPropio, VidaMaxima);
            if (vida < VidaMaxima) Salud.TakeDamage(VidaMaxima - vida, -1);
            Estado = EstadoDeSuperviviente.EnPie;
            Caidas = 0; AgarradoPor = null; Curando = Desangre = Reanimacion = Recargando = 0f; Cargando = false;
            Balas = Cargador; Reserva = Mathf.Max(Reserva, ReservaMaxima / 2);
            if (EsSoldado) Pertrechar();
        }

        public void Teletransportar(Vector3 posicion)
        {
            if (EsSoldado) { UbicarSoldado(posicion); return; }
            if (control == null) control = GetComponent<CharacterController>();
            control.enabled = false;
            transform.position = posicion;
            control.enabled = true;
        }

        // Cliente en red: se copia lo que decidio el anfitrion, sin avisos ni reglas.
        public void Replicar(EstadoDeSuperviviente estado, int vida, int balas, int reserva, int botiquines, float desangre, float recargando, float curando, float reanimacion, Infectado presa)
        {
            Estado = estado; Salud.Replicar(vida);
            Balas = balas; Reserva = reserva; Botiquines = botiquines;
            Desangre = desangre; Recargando = recargando; Curando = curando; Reanimacion = reanimacion; AgarradoPor = presa;
        }

        public void Agarrado(Infectado quien) { AgarradoPor = quien; Curando = 0f; Forcejeo.Empezar(); pulsoAlAgarrar = pulsoVisto; }
        public void Soltado(Infectado quien) { if (AgarradoPor == quien) AgarradoPor = null; }

        // ------------------------------------------------------------ forcejeo (la regla es ForcejeoDeAgarre, la misma en todos los modos)
        public ForcejeoDeAgarre Forcejeo;
        public float GraciaDeAgarre { get; private set; }   // recien soltado forcejeando: nadie lo agarra
        public int Zafadas { get; private set; }             // veces que se solto solo
        public Action<SupervivienteZombi> AlZafar;
        /// <summary>Lo que mira el que quiere agarrarlo: libre y sin el instante de gracia de recien soltado.</summary>
        public bool Agarrable => AgarradoPor == null && GraciaDeAgarre <= 0f;
        byte pulsoVisto, pulsoAlAgarrar;
        bool prediciendo;

        /// <summary>El contador que manda quien no es una persona (companero, piloto, bot de red): pulsa a ritmo de persona tranquila.</summary>
        public byte PulsosDeBot => AgarradoPor == null ? pulsoVisto : unchecked((byte)(pulsoAlAgarrar + ForcejeoDeAgarre.PulsosDeBot(Forcejeo.Tiempo)));

        // Autoridad: cuenta lo que subio el contador del comando y avanza la barra. Llena, aparta al que lo tiene y queda un instante a salvo.
        void Forcejear(float dt)
        {
            if (GraciaDeAgarre > 0f) GraciaDeAgarre -= dt;
            bool hay = Sesion.Actual.TryComando(Jugador, out var c);
            int n = hay ? (c.Pulsos - pulsoVisto) & 3 : 0;
            if (hay) pulsoVisto = c.Pulsos;
            if (AgarradoPor == null) return;
            if (!Forcejeo.Paso(dt, n)) return;
            var quien = AgarradoPor;
            quien.Empujar(transform.position);   // todos los que agarran sueltan al ser apartados
            AgarradoPor = null;
            GraciaDeAgarre = ForcejeoDeAgarre.Gracia;
            Zafadas++;                           // todo el que lo tuviera (aunque fueran dos a la vez) ve que la cuenta cambio y lo deja en su paso
            AlZafar?.Invoke(this);
        }

        /// <summary>Invitado en red: la barra que ve es la misma regla corrida aca con sus pulsaciones (quien decide es el anfitrion).</summary>
        public void PredecirForcejeo(float dt, byte cuenta)
        {
            int n = (cuenta - pulsoVisto) & 3; pulsoVisto = cuenta;
            if (AgarradoPor == null) { prediciendo = false; return; }
            if (!prediciendo) { prediciendo = true; Forcejeo.Empezar(); n = 0; }
            Forcejeo.Paso(dt, n);
        }
        public void Arrastrar(Vector3 delta) { if (EsSoldado) ArrastrarSoldado(delta); else if (control != null && control.enabled) control.Move(delta); }

        // Inventario con el que se llega desde el refugio anterior (guardado).
        public void Restaurar(bool botiquin, int reserva)
        {
            Botiquines = botiquin ? 1 : 0;
            Reserva = Mathf.Clamp(reserva, ReservaMaxima / 2, ReservaMaxima);
            if (EsSoldado) Pertrechar();
        }

        public bool DarMunicion()
        {
            if (Reserva >= ReservaMaxima) return false;
            if (EsSoldado) { Pertrechar(); return true; }
            Reserva = ReservaMaxima;
            return true;
        }

        public bool DarBotiquin()
        {
            if (Botiquines > 0) return false;
            Botiquines = 1;
            return true;
        }

        // Lo llama quien lo esta ayudando mientras mantiene [Usar].
        public bool Reanimar(float dt)
        {
            if (Estado != EstadoDeSuperviviente.Caido) return false;
            Reanimacion += dt * 2f;   // el doble porque sin ayuda baja a la misma velocidad
            if (EsSoldado) Cuerpo.Auxilio = SP.Tropa.ReglasDeCaida.SegundosDeAuxilio;   // el reloj comun lo espera
            if (Reanimacion < SegundosDeReanimar) return false;
            Reanimacion = 0f;
            if (EsSoldado) { LevantarSoldado(VidaAlReanimar / (float)VidaMaxima); return true; }   // en el proximo Paso se lo ve en pie, venga de quien venga el auxilio
            Salud.Initialize(IdPropio, VidaMaxima);
            Salud.TakeDamage(VidaMaxima - VidaAlReanimar, -1);
            Estado = EstadoDeSuperviviente.EnPie;
            return true;
        }

        public void Paso(float dt)
        {
            if (EsSoldado) { PasoDeSoldado(dt); return; }
            if (!Salud.IsAlive)
            {
                if (SeLevantaSolo)
                {
                    caido += dt;
                    if (caido >= SegundosCaido) { caido = 0f; Salud.Initialize(IdPropio, VidaMaxima); }
                    return;
                }
                if (Estado == EstadoDeSuperviviente.EnPie) Caer();
                if (Estado == EstadoDeSuperviviente.Muerto) return;
                Reanimacion = Mathf.Max(0f, Reanimacion - dt);
                if (Reanimacion <= 0f) Desangre -= dt;
                if (Desangre <= 0f) { Estado = EstadoDeSuperviviente.Muerto; return; }
            }
            if (SeLevantaSolo) Salud.Tick(dt);
            enfriando -= dt; empujon -= dt;
            if (Recargando > 0f)
            {
                Recargando -= dt;
                if (Recargando <= 0f) { int n = Mathf.Min(Cargador - Balas, Reserva); Balas += n; Reserva -= n; Recargando = 0f; }
            }
            Forcejear(dt);
            if (!Sesion.Actual.TryComando(Jugador, out var c)) return;
            SP.Vida.Plaga.EstadosDeVictima.Filtrar(this, ref c);   // [vida-zombis] lo que la plaga le hace al mando
            transform.rotation = Quaternion.Euler(0f, c.Rumbo, 0f);
            if (Estado == EstadoDeSuperviviente.EnPie)
            {
                Vector2 m = AgarradoPor != null ? Vector2.zero : Vector2.ClampMagnitude(c.Mover, 1f);
                if (Curando > 0f) m *= 0.4f;
                if (Cargando) m *= 0.65f;
                vertical = control.isGrounded ? -2f : vertical + Physics.gravity.y * dt;
                control.Move((transform.right * m.x + transform.forward * m.y) * (Velocidad * dt) + Vector3.up * (vertical * dt));
                if (AgarradoPor != null || Cargando) return;
                if (c.Empujar && empujon <= 0f && !SeLevantaSolo) Empujon();
                if (c.Habilidad && Botiquines > 0 && Salud.Current < VidaMaxima)
                {
                    Curando += dt;
                    if (Curando >= SegundosDeBotiquin)
                    {
                        Curando = 0f; Botiquines--; Curaciones++; Caidas = 0;
                        Salud.Heal(CuraDeBotiquin);
                    }
                    return;
                }
                Curando = 0f;
            }
            bool quiereRecargar = (c.Recargar && Balas < Cargador) || (Balas == 0 && c.Disparar);
            if (quiereRecargar && Recargando <= 0f && Reserva > 0 && !SeLevantaSolo) { Recargando = SegundosDeRecarga; AlRecargar?.Invoke(this); }
            if (c.Disparar && enfriando <= 0f && Recargando <= 0f && (Balas > 0 || SeLevantaSolo)) Disparar(c);
        }

        void Caer()
        {
            AgarradoPor = null; Curando = 0f; Recargando = 0f;
            Caidas++;
            AlCaer?.Invoke(this);
            Estado = EstadoDeSuperviviente.Caido;
            Desangre = SegundosDeDesangre;   // cada caida cuenta entera, como en los demas modos
            Reanimacion = 0f;
        }

        void Empujon()
        {
            empujon = SegundosEntreEmpujones;
            var vivos = Infectado.Vivos;
            for (int i = 0; i < vivos.Count; i++)
            {
                var inf = vivos[i];
                if (!inf.Salud.IsAlive) continue;
                Vector3 d = inf.transform.position - transform.position; d.y = 0f;
                if (d.sqrMagnitude > 4f || Vector3.Dot(d.normalized, transform.forward) < 0.3f) continue;
                inf.Empujar(transform.position);
            }
            AlEmpujar?.Invoke(this);
        }

        static readonly RaycastHit[] golpes = new RaycastHit[24];

        void Disparar(in ComandoDeJugador c)
        {
            enfriando = EnPie ? Cadencia : CadenciaCaido;
            Tiros++;
            if (!SeLevantaSolo) Balas--;
            Vector3 ojos = transform.position + Vector3.up * (EnPie ? AlturaDeOjos : -0.2f);
            Vector3 dir = Quaternion.Euler(-c.Elevacion, c.Rumbo, 0f) * Vector3.forward;
            dir = SP.Ambiente.Viento.DesviarTiro(ojos, dir);   // [sub12] sin peligros de ambiente no cambia nada
            // El primer golpe que no sea otro superviviente (sin fuego amigo en esta version).
            int n = Vision.Golpes(ojos, dir, 80f, golpes, out var tocados);   // con mas de 24 en la linea no se pierde el mas cercano
            int mejor = -1;
            for (int i = 0; i < n; i++)
                if (!(tocados[i].collider is CharacterController) && (mejor < 0 || tocados[i].distance < tocados[mejor].distance)) mejor = i;
            if (mejor < 0) { AlDisparar?.Invoke(this, ojos, ojos + dir * 60f); return; }
            var h = tocados[mejor];
            AlDisparar?.Invoke(this, ojos, h.point);
            if (h.collider.TryGetComponent<Infectado>(out var inf))
            {
                bool cabeza = h.point.y - inf.transform.position.y > 1.45f;
                Impactos++;
                inf.Alerta = true;
                inf.Salud.TakeDamage(inf.Mitigar(cabeza ? DanoPorTiro * 2 : DanoPorTiro, ojos), PrimerId + Jugador);
                AlAcertar?.Invoke(this, !inf.Salud.IsAlive);
            }
        }
    }
}
