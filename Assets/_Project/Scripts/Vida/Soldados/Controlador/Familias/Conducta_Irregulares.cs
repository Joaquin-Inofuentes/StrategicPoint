using System;
using UnityEngine;
using SP.Actors;
using SP.Ai.Goap;
using SP.Combat;
using SP.Core;
using SP.Vida;

namespace SP.Vida.Tropa
{
    using H = HechosTropa;

    // Lo comun de los irregulares: armas propias, paso a la velocidad que haga falta, quedarse clavado y buscar por Id.
    public abstract class SoldadoIrregular : SoldadoVida
    {
        public override bool OcultaArmaDelJuego => true;

        protected bool IrA(Vector3 destino, float umbral, float metrosPorSegundo, float dt)
        {
            var motor = Yo.Motor;
            motor.Retenido = false;
            motor.SetRunning(false);
            float antes = motor.SpeedMultiplier, base_ = motor.MoveSpeed;
            if (base_ > 0.01f) motor.SpeedMultiplier = antes * metrosPorSegundo / base_;
            bool llego = Ir(destino, umbral, dt);
            motor.SpeedMultiplier = antes;
            return llego;
        }

        // El cerebro separa a los companeros a menos de 3,2 m justo despues de decidir: se retiene solo durante ese paso.
        Obra freno;
        protected void Plantarse()
        {
            Frenar();
            var motor = Yo.Motor;
            motor.Retenido = true;
            if (freno != null && !freno.Terminada) { freno.Restante = 1f; return; }
            freno = ObrasDeTropa.Crear("freno_irregular", Yo, Yo.transform.position, 0f, 1f);
            freno.AlAvanzar = (o, paso) => motor.Retenido = false;
            freno.AlTerminar = o => { if (motor != null) motor.Retenido = false; };
        }

        protected static Soldier PorId(int id)
        {
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++) if (todos[i] != null && todos[i].Id == id) return todos[i];
            return null;
        }

        // Escucha el dano de todo el campo mientras esta conducta siga puesta; despues se da de baja sola.
        IDisposable oido;
        protected void Escuchar() => oido = EventBus.Instance.Subscribe<DamageTakenEvent>(AlOir);
        void AlOir(DamageTakenEvent e)
        {
            if (Yo == null || Vivo == null || Vivo.Conducta != this) { oido?.Dispose(); oido = null; return; }
            Oir(e);
        }
        protected virtual void Oir(DamageTakenEvent e) { }
    }

    // ------------------------------------------------------------------ SOL-55: miliciano
    [TipoDeTropa("irregulares-01")]
    public sealed class Soldado_Irregulares01 : SoldadoIrregular
    {
        const float Cerca = 8f, Holgura = 12f, Gatillo = 9f;
        const int Posta = 12;
        static readonly AccionGoap[] acciones =
        {
            Acto("juntarse", 1f).Requiere(H.JuntoAlAliado, false).Produce(H.JuntoAlAliado),
            Acto("cargar en turba", 2f).Requiere(H.JuntoAlAliado).Requiere(H.EnRango, false).Produce(H.EnRango),
            Acto("descargar", 1f).Requiere(H.JuntoAlAliado).Requiere(H.EnRango).Produce(H.Hecho),
        };
        bool envalentonado;

        public override EspecDeArma Especificacion => new EspecDeArma { Dano = Posta, Rafaga = 1, Perdigones = 7, Cargador = 4, Cadencia = 0.8f, Dispersion = 4.5f, Velocidad = 1f, Recarga = 2.5f, Alcance = 12f };
        public override WeaponKind[] ArmasDelJuego => new[] { WeaponKind.Shotgun };

        // Cuantos companeros tiene a menos de 'radio' y donde esta el monton mas cercano (hasta dos).
        int Vecinos(float radio, out Vector3 monton, out int hay)
        {
            var todos = ActorRegistry.All; int n = 0; hay = 0;
            Soldier a = null, b = null; float da = float.MaxValue, db = float.MaxValue;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (!Vivo_(s) || s == Yo || s.Team != Yo.Team) continue;
                float d = Distancia(s.transform.position);
                if (d <= radio) n++;
                if (d < da) { b = a; db = da; a = s; da = d; }
                else if (d < db) { b = s; db = d; }
            }
            monton = Yo.transform.position;
            if (a != null) { monton = a.transform.position; hay = 1; }
            if (b != null) { monton = (monton + b.transform.position) * 0.5f; hay = 2; }
            return n;
        }

        protected override bool Decidir(float dt)
        {
            var blanco = Enemigo(40f, 0f, false);
            if (blanco == null) { envalentonado = false; return false; }
            int n = Vecinos(envalentonado ? Holgura : Cerca, out var monton, out int hay);
            envalentonado = n >= 2;
            ulong h = H.Enemigo;
            if (envalentonado) h |= H.JuntoAlAliado;
            if (Distancia(blanco.transform.position) <= Gatillo) h |= H.EnRango;
            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0:
                    // Solo no vale nada: corre a buscar a los suyos sin gastar un cartucho.
                    Estado = "buscando_vecinos";
                    if (hay == 0) Ir(Lejos(blanco.transform.position, 8f), 0.5f, dt, true);
                    else if (Ir(monton, hay == 1 ? 3.5f : 1.5f, dt, true)) { Plantarse(); Mirar(blanco.transform.position, dt); Propio(); }
                    return true;
                case 1: Estado = "cargando"; Ir(blanco.transform.position, Gatillo - 1f, dt, true); return true;
                case 2:
                    Estado = "en_turba"; Frenar();
                    Arma.Espec.Dano = Posta * 3 / 2;
                    Disparar(blanco, dt);
                    return true;
            }
            return false;
        }

        public override HechoDeArena Hecho() => new HechoHorca();
    }

    sealed class HechoHorca : HechoDeArena
    {
        Soldier a1, a2, enemigo;
        int previo, danoSolo;
        float t, juntos = -1f, caido = -1f;
        public override string Texto => "Solo no hace dano: corre hasta dos aliados lejanos y en menos de 4 s derriba con ellos a un enemigo de 200";
        public override void Montar(Arena a)
        {
            a1 = a.Aliado(-10.5f, 4.5f, 300); a2 = a.Aliado(-9f, 7.5f, 300);
            enemigo = a.Enemigo(-3.5f, 10f, 200);
        }
        public override void Paso(Arena a, float dt)
        {
            t += dt;
            bool acompanado = a.DistanciaDelSujeto(a1.transform.position) <= 8f && a.DistanciaDelSujeto(a2.transform.position) <= 8f;
            if (acompanado && juntos < 0f) juntos = t;
            int dano = a.DanoDelSujeto();
            if (juntos < 0f) danoSolo += dano - previo;
            previo = dano;
            if (caido < 0f && !enemigo.Health.IsAlive) caido = t;
        }
        public override bool Cumplido(Arena a) => danoSolo == 0 && juntos >= 0f && caido >= 0f && caido - juntos < 4f && a.DanoDelSujeto() >= 150 && a.BajasDelSujeto() >= 1;
        public override string Detalle(Arena a) => $"danoSolo={danoSolo} juntos={juntos:0.0} caido={caido:0.0} dano={a.DanoDelSujeto()}";
    }

    // ------------------------------------------------------------------ SOL-56: guerrillero
    [TipoDeTropa("irregulares-02")]
    public sealed class Soldado_Irregulares02 : SoldadoIrregular
    {
        const float Ancho = 5f, Retirada = 13f, Tendido = 1.4f;
        static readonly AccionGoap[] acciones =
        {
            Acto("tender", 2f).Requiere(H.Desplegado, false).Produce(H.Desplegado).Produce(H.Listo),
            Acto("provocar", 1f).Requiere(H.Desplegado).Requiere(H.Listo).Produce(H.Hecho),
            Acto("escabullirse", 1f).Requiere(H.Desplegado).Requiere(H.Listo, false).Requiere(H.EnPuesto, false).Produce(H.Hecho),
            Acto("hacerse bulto", 3f).Requiere(H.Desplegado).Requiere(H.Listo, false).Requiere(H.EnPuesto).Produce(H.Hecho),
        };
        Obra cable;
        float tendiendo, proximoCable;
        bool provocado;
        Vector3 refugio;

        public override EspecDeArma Especificacion => new EspecDeArma { Dano = 14, Rafaga = 1, Perdigones = 1, Cargador = 5, Cadencia = 0.9f, Dispersion = 0.4f, Velocidad = 1f, Recarga = 3f, Alcance = 28f };
        public override WeaponKind[] ArmasDelJuego => new[] { WeaponKind.Rifle };

        protected override bool Decidir(float dt)
        {
            var blanco = Enemigo(Ficha.Alcance + 4f);
            bool puesto = cable != null && !cable.Terminada;
            if (blanco == null && !puesto) { tendiendo = 0f; return false; }
            ulong h = 0;
            if (puesto || Reloj < proximoCable) h |= H.Desplegado;
            if (!provocado && blanco != null) h |= H.Listo;
            if (Distancia(refugio) < 0.8f) h |= H.EnPuesto;
            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0:
                    Estado = "tendiendo"; Frenar(); Mirar(blanco.transform.position, dt); Propio();
                    tendiendo += dt;
                    if (tendiendo >= Tendido) Tender(blanco.transform.position);
                    return true;
                case 1:
                    Estado = "provocando"; Frenar();
                    if (Disparar(blanco, dt)) provocado = true;
                    return true;
                case 2: Estado = "escabulliendose"; Ir(refugio, 0.6f, dt, true); return true;
                case 3:
                    Estado = "agazapado"; Frenar(); Propio();
                    if (blanco != null) Mirar(blanco.transform.position, dt);
                    return true;
            }
            return false;
        }

        // El cable queda entre el y el enemigo, atravesado; el refugio, bien atras en la misma linea.
        void Tender(Vector3 enemigo)
        {
            var frente = enemigo - Yo.transform.position; frente.y = 0f; frente.Normalize();
            var medio = Yo.transform.position + frente * 1.8f;
            medio.y = Yo.transform.position.y - SoldierMotor.PivoteSobrePiso;
            var figura = ObrasDeTropa.Bloque("Cable_Trampa", medio + Vector3.up * 0.18f, new Vector3(Ancho, 0.03f, 0.03f), Tinta.Metal);
            figura.transform.rotation = Quaternion.LookRotation(frente);
            tendiendo = 0f; provocado = false; proximoCable = Reloj + 12f;
            refugio = Yo.transform.position - frente * Retirada;
            var duenio = Yo;
            var lado = Vector3.Cross(Vector3.up, frente);
            cable = ObrasDeTropa.Crear("cable", duenio, medio, Ancho * 0.5f, 25f, figura);
            cable.AlAvanzar = (o, paso) =>
            {
                var todos = ActorRegistry.All;
                for (int i = 0; i < todos.Count; i++)
                {
                    var s = todos[i];
                    if (!Vivo_(s) || s.Team == duenio.Team) continue;
                    var d = s.transform.position - o.Pos; d.y = 0f;
                    if (Mathf.Abs(Vector3.Dot(d, frente)) > 0.45f || Mathf.Abs(Vector3.Dot(d, lado)) > o.Radio) continue;
                    Tumbar(duenio, s);
                    o.Restante = 0f;
                    return;
                }
            };
        }

        static void Tumbar(Soldier duenio, Soldier s)
        {
            var motor = s.Motor;
            if (motor != null) motor.Atado = true;
            var caida = ObrasDeTropa.Crear("tropiezo", duenio, s.transform.position, 0.5f, 3.05f);
            caida.AlTerminar = o => { if (motor != null) motor.Atado = false; };
            s.Health.TakeDamage(40, duenio.Id);
        }

        public override HechoDeArena Hecho() => new HechoPoncho();
    }

    sealed class HechoPoncho : HechoDeArena
    {
        Soldier perseguidor;
        float caido = -1f, quieto, distanciaAlCaer, andado;
        int antesDeCaer, porElCable;
        Vector3 sitio;
        public override string Texto => "El que lo persigue cruza el cable: pierde 40 y queda 3 s clavado, con el guerrillero ya a mas de 10 m";
        public override float Segundos => 16f;
        public override void Montar(Arena a) { perseguidor = a.Enemigo(0f, 14f, 900); }
        public override void Paso(Arena a, float dt)
        {
            bool atado = perseguidor.Motor.Atado;
            if (!atado && a.DanoA(perseguidor) > 0)
            {
                var d = a.Sujeto.transform.position - perseguidor.transform.position; d.y = 0f;
                if (d.magnitude > 2f)
                {
                    float paso = 3f * dt;
                    perseguidor.transform.position += d.normalized * paso;
                    perseguidor.transform.rotation = Quaternion.LookRotation(d.normalized);
                    andado += paso;
                }
            }
            if (atado && caido < 0f && a.Obras("tropiezo") > 0)
            {
                caido = a.T; sitio = perseguidor.transform.position;
                porElCable = a.DanoA(perseguidor) - antesDeCaer;
                distanciaAlCaer = a.DistanciaDelSujeto(sitio);
            }
            else if (atado && caido >= 0f && Vector3.Distance(perseguidor.transform.position, sitio) < 0.05f) quieto += dt;
            antesDeCaer = a.DanoA(perseguidor);
        }
        public override bool Cumplido(Arena a) => andado >= 8f && porElCable >= 40 && quieto >= 2.85f && distanciaAlCaer >= 10f;
        public override string Detalle(Arena a) => $"andado={andado:0.0} cable={porElCable} quieto={quieto:0.0} a={distanciaAlCaer:0.0} dano={a.DanoA(perseguidor)}";
    }

    // ------------------------------------------------------------------ SOL-57: mercenario
    [TipoDeTropa("irregulares-03")]
    public sealed class Soldado_Irregulares03 : SoldadoIrregular
    {
        static readonly AccionGoap[] acciones =
        {
            Acto("romper contacto", 1f).Requiere(H.BajoFuego).Produce(H.BajoFuego, false).Produce(H.Hecho),
            Acto("ir por el premio", 2f).Requiere(H.BajoFuego, false).Requiere(H.EnRango, false).Produce(H.EnRango),
            Acto("cobrar", 1f).Requiere(H.BajoFuego, false).Requiere(H.EnRango).Produce(H.Hecho),
        };
        ArmaDeTropa otra;
        Soldier uno, dos;
        float apuntando;
        public int Cobradas { get; private set; }

        public override EspecDeArma Especificacion => new EspecDeArma { Dano = 26, Rafaga = 1, Perdigones = 1, Cargador = 6, Cadencia = 0.45f, Dispersion = 0.8f, Velocidad = 1f, Recarga = 3f, Alcance = 26f };
        public override WeaponKind[] ArmasDelJuego => new[] { WeaponKind.Rifle, WeaponKind.Pistol };
        protected override void Iniciar() => otra = new ArmaDeTropa(Yo, Especificacion);

        // Lo mas barato de cobrar: poca vida que sacar y cerca. 'lejosDe' obliga a buscar en otro costado.
        Soldier Premio(Soldier descartado, Soldier lejosDe)
        {
            var todos = ActorRegistry.All; Soldier mejor = null; float precio = float.MaxValue;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (!Vivo_(s) || s.Team == Yo.Team || s == descartado) continue;
                float d = Distancia(s.transform.position);
                if (d > Ficha.Alcance + 15f || !Ve(Centro(s))) continue;
                float n = s.Health.Current + d * 4f;
                if (lejosDe != null && Vector3.Angle(s.transform.position - Yo.transform.position, lejosDe.transform.position - Yo.transform.position) < 60f) n += 10000f;
                if (n < precio) { precio = n; mejor = s; }
            }
            return mejor;
        }

        // Cada baja propia se cobra: cargadores llenos y mas cadencia.
        void Cobrar(ref Soldier s)
        {
            if (s == null || Vivo_(s)) return;
            if (uno == dos) dos = null;
            s = null;
            Cobradas++;
            Arma.Reponer(); otra.Reponer();
            Arma.FactorDeCadencia = otra.FactorDeCadencia = 1f / 1.3f;
        }

        protected override bool Decidir(float dt)
        {
            otra.FactorDeDispersion = Arma.FactorDeDispersion;
            otra.Tick(dt);
            Cobrar(ref uno); Cobrar(ref dos);
            if (!Vivo_(uno)) uno = Premio(null, null);
            if (uno == null) { apuntando = 0f; return false; }
            if (!Vivo_(dos) || dos == uno) dos = Premio(uno, uno);
            ulong h = H.Enemigo;
            if (Yo.Health.Current < Yo.Health.MaxHealth * 4 / 10) h |= H.BajoFuego;
            if (Distancia(uno.transform.position) <= Ficha.Alcance) h |= H.EnRango;
            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0: Estado = "salvando_el_pellejo"; apuntando = 0f; Ir(Lejos(uno.transform.position, 8f), 0.6f, dt, true); return true;
                case 1: Estado = "yendo_al_premio"; apuntando = 0f; Ir(uno.transform.position, Ficha.Alcance * 0.85f, dt, true); return true;
                case 2:
                    Estado = "cobrando"; Frenar();
                    Animar(Clips.Atacar);
                    apuntando += dt;
                    var a = uno.transform.position - Yo.transform.position; a.y = 0f;
                    var segundo = dos != null ? dos : uno;
                    var b = segundo.transform.position - Yo.transform.position; b.y = 0f;
                    var medio = a.normalized + b.normalized;
                    if (medio.sqrMagnitude < 0.1f) medio = Vector3.Cross(Vector3.up, a.normalized);
                    Mirar(Yo.transform.position + medio.normalized * 5f, dt);
                    if (apuntando < Ficha.Aviso || Arma.CooldownRemaining > 0f || otra.CooldownRemaining > 0f) return true;
                    Gatillar(Arma, uno); Gatillar(otra, segundo);
                    return true;
            }
            return false;
        }

        void Gatillar(ArmaDeTropa arma, Soldier s)
        {
            var hacia = s.transform.position - Yo.transform.position; hacia.y = 0f;
            var boca = Yo.transform.position + Vector3.up * 0.5f + hacia.normalized * 0.65f;
            arma.TryFire(boca, arma.Apuntar(boca, Centro(s)));
        }

        public override HechoDeArena Hecho() => new HechoBotin();
    }

    sealed class HechoBotin : HechoDeArena
    {
        Soldier facil, caro;
        float primeroFacil = -1f, primeroCaro = -1f, baja = -1f;
        int caroAlCaer, tras;
        public override string Texto => "Pega a la vez a dos enemigos en lados opuestos y, al caer el facil, sigue tirando al otro sin pausa para recargar";
        public override float Segundos => 12f;
        public override void Montar(Arena a) { facil = a.Enemigo(-10f, 1f, 120); caro = a.Enemigo(10f, 1f, 900); }
        public override void Paso(Arena a, float dt)
        {
            if (primeroFacil < 0f && a.DanoA(facil) > 0) primeroFacil = a.T;
            if (primeroCaro < 0f && a.DanoA(caro) > 0) primeroCaro = a.T;
            if (baja < 0f && !facil.Health.IsAlive) { baja = a.T; caroAlCaer = a.DanoA(caro); }
            if (baja >= 0f && a.T - baja <= 1.6f) tras = a.DanoA(caro) - caroAlCaer;
        }
        public override bool Cumplido(Arena a) => primeroFacil >= 0f && primeroCaro >= 0f && Mathf.Abs(primeroFacil - primeroCaro) <= 0.5f && a.BajasDelSujeto() >= 1 && tras >= 70;
        public override string Detalle(Arena a) => $"primeros={primeroFacil:0.00}/{primeroCaro:0.00} baja={baja:0.00} despues={tras} dano={a.DanoA(facil)}/{a.DanoA(caro)}";
    }

    // ------------------------------------------------------------------ SOL-58: saboteador
    [TipoDeTropa("irregulares-04")]
    public sealed class Soldado_Irregulares04 : SoldadoIrregular
    {
        const float Contacto = 1.9f, Corte = 0.7f, Paso_ = 1.3f, Mirada = 65f;
        static readonly AccionGoap[] acciones =
        {
            Acto("hacerse el barril", 1f).Requiere(H.Observado).Requiere(H.EnRango, false).Produce(H.Observado, false),
            Acto("arrimarse", 2f).Requiere(H.Observado, false).Requiere(H.EnRango, false).Produce(H.EnRango),
            Acto("cortar", 1f).Requiere(H.EnRango).Produce(H.Hecho),
        };
        Soldier hostigador;
        float cortando;

        public override EspecDeArma Especificacion => new EspecDeArma { Dano = 4, Rafaga = 1, Perdigones = 1, Cargador = 6, Cadencia = 1f, Dispersion = 5f, Velocidad = 1f, Recarga = 3f, Alcance = 2f };
        public override WeaponKind[] ArmasDelJuego => new[] { WeaponKind.Pistol };
        protected override void Iniciar() => Escuchar();

        // Va por el que le esta pegando a los suyos.
        protected override void Oir(DamageTakenEvent e)
        {
            var victima = PorId(e.TargetId);
            if (victima == null || victima.Team != Yo.Team) return;
            var autor = PorId(e.AttackerId);
            if (Vivo_(autor) && autor.Team != Yo.Team && !Trabado(autor)) hostigador = autor;
        }

        static bool Trabado(Soldier s)
        {
            var obras = ObrasDeTropa.Todas;
            for (int i = 0; i < obras.Count; i++) if (obras[i].Tipo == "traba" && obras[i].Usos == s.Id) return true;
            return false;
        }

        bool Mirado()
        {
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (!Vivo_(s) || s.Team == Yo.Team || Trabado(s)) continue;
                var hacia = Yo.transform.position - s.transform.position; hacia.y = 0f;
                if (hacia.sqrMagnitude < 900f && Vector3.Angle(s.transform.forward, hacia) < Mirada && Ve(Centro(s))) return true;
            }
            return false;
        }

        protected override bool Decidir(float dt)
        {
            var presa = Vivo_(hostigador) && !Trabado(hostigador) ? hostigador : Enemigo(30f, 0f, false);
            if (presa == null) return false;
            if (Trabado(presa)) { Estado = "escondido"; Plantarse(); Propio(); return true; }
            ulong h = 0;
            if (Mirado()) h |= H.Observado;
            if (Distancia(presa.transform.position) <= Contacto) h |= H.EnRango;
            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0: Estado = "quieto_como_barril"; cortando = 0f; Frenar(); Propio(); return true;
                case 1:
                    Estado = "infiltrando"; cortando = 0f;
                    var cara = Yo.transform.position - presa.transform.position; cara.y = 0f;
                    IrA(presa.transform.position + cara.normalized * 1.5f, 0.2f, Paso_, dt);
                    return true;
                case 2:
                    Estado = "cortando"; Plantarse(); Mirar(presa.transform.position, dt); Animar(Clips.Atacar);
                    cortando += dt;
                    if (cortando >= Corte) { cortando = 0f; Trabar(presa); }
                    return true;
            }
            return false;
        }

        // Diez segundos sin poder tirar: el cargador se vacia una y otra vez. Un mecanico puede quitar la traba.
        void Trabar(Soldier s)
        {
            var traba = ObrasDeTropa.Crear("traba", Yo, s.transform.position, 0.5f, 10f);
            traba.Usos = s.Id;
            var tropa = s.GetComponent<SoldadoVivo>();
            traba.AlAvanzar = (o, paso) =>
            {
                if (s == null) return;
                o.Pos = s.transform.position;
                if (s.Weapon != null) s.Weapon.RestaurarMunicion(0);
                if (tropa != null && tropa.Conducta != null) tropa.Conducta.Arma.Vaciar();
            };
            traba.AlAvanzar(traba, 0f);
        }

        public override HechoDeArena Hecho() => new HechoTonel();
    }

    sealed class HechoTonel : HechoDeArena
    {
        const float Vuelta = 5f, DeFrente = 2f;
        Soldier guardia, hostigador, aliado;
        float fuego, contra, trabadoEn = -1f, distanciaAlTrabar = 99f;
        int disparosTrasTraba;
        Vector3 antes;
        public override string Texto => "Se cuela entre dos vigias sin que lo vean moverse y le traba el arma al que hostiga, sin atarlo ni herir a nadie";
        public override float Segundos => 20f;
        public override void Montar(Arena a)
        {
            aliado = a.Aliado(9f, 1f, 600);
            guardia = a.Enemigo(-4f, 9f, 300); hostigador = a.Enemigo(3f, 9f, 300);
            antes = a.Sujeto.transform.position;
        }
        public override void Paso(Arena a, float dt)
        {
            // Los dos miran al frente 2 s y le dan la espalda 3 s, una y otra vez.
            float rumbo = Mathf.Repeat(a.T, Vuelta) < DeFrente ? 180f : 0f;
            var s = a.Sujeto.transform.position;
            bool movio = Vector3.Distance(s, antes) > 0.02f; antes = s;
            contra -= dt;
            foreach (var e in a.Enemigos)
            {
                if (trabadoEn >= 0f && e == hostigador) continue;
                e.transform.rotation = Quaternion.RotateTowards(e.transform.rotation, Quaternion.Euler(0f, rumbo, 0f), 360f * dt);
                var hacia = s - e.transform.position; hacia.y = 0f;
                if (movio && contra <= 0f && hacia.magnitude > 2.5f && Vector3.Angle(e.transform.forward, hacia) < 45f) { contra = 0.3f; a.Sujeto.Health.TakeDamage(10, e.Id); }
            }
            bool trabado = a.Obras("traba") > 0;
            if (trabado && trabadoEn < 0f) { trabadoEn = a.T; distanciaAlTrabar = a.DistanciaDelSujeto(hostigador.transform.position); }
            fuego += dt;
            if (fuego >= 0.8f && !trabado) { fuego = 0f; aliado.Health.TakeDamage(5, hostigador.Id); if (trabadoEn >= 0f) disparosTrasTraba++; }
        }
        public override bool Cumplido(Arena a) => trabadoEn >= 0f && a.T - trabadoEn >= 2f && distanciaAlTrabar < 2f && disparosTrasTraba == 0 && a.DanoA(aliado) > 0
            && a.DanoA(a.Sujeto) == 0 && a.DanoDelSujeto() == 0 && !hostigador.Motor.Atado;
        public override string Detalle(Arena a) => $"trabado={trabadoEn:0.0} a={distanciaAlTrabar:0.0} danoSujeto={a.DanoA(a.Sujeto)} danoAliado={a.DanoA(aliado)} separado={a.DistanciaDelSujeto(hostigador.transform.position):0.0}";
    }

    // ------------------------------------------------------------------ SOL-59: centinela
    [TipoDeTropa("irregulares-05")]
    public sealed class Soldado_Irregulares05 : SoldadoIrregular
    {
        const float Correa = 2.5f, Toque = 0.6f, Campanada = 1.6f;
        static readonly AccionGoap[] acciones =
        {
            Acto("volver al puesto", 1f).Requiere(H.EnPuesto, false).Produce(H.EnPuesto),
            Acto("tocar la campana", 1f).Requiere(H.EnPuesto).Requiere(H.Listo, false).Produce(H.Listo),
            Acto("abrir fuego", 1f).Requiere(H.EnPuesto).Requiere(H.Listo).Requiere(H.EnRango).Produce(H.Hecho),
            Acto("esperarlo", 3f).Requiere(H.EnPuesto).Requiere(H.Listo).Requiere(H.EnRango, false).Produce(H.Hecho),
        };
        Vector3 puesto;
        float tocando, sinIntrusos;
        bool avisado;

        public override EspecDeArma Especificacion => new EspecDeArma { Dano = 16, Rafaga = 1, Perdigones = 1, Cargador = 8, Cadencia = 0.8f, Dispersion = 1.2f, Velocidad = 1f, Recarga = 2.5f, Alcance = 32f };
        public override WeaponKind[] ArmasDelJuego => new[] { WeaponKind.Rifle, WeaponKind.Pistol };

        protected override bool Decidir(float dt)
        {
            var intruso = Enemigo(45f);
            if (intruso == null)
            {
                sinIntrusos += dt; tocando = 0f;
                if (sinIntrusos > 4f) avisado = false;
                // El puesto es donde esta parado mientras no pasa nada.
                if (!avisado) { puesto = Yo.transform.position; return false; }
                Estado = "de_ronda"; Frenar(); Propio(); return true;
            }
            sinIntrusos = 0f;
            ulong h = H.Enemigo;
            if (Distancia(puesto) <= Correa) h |= H.EnPuesto;
            if (avisado) h |= H.Listo;
            if (Distancia(intruso.transform.position) <= Ficha.Alcance) h |= H.EnRango;
            // La primera meta es que todos se enteren; recien despues, pegarle.
            ulong meta = avisado ? H.Hecho : H.Listo;
            switch (Planear(acciones, h, meta, meta))
            {
                case 0: Estado = "volviendo"; Ir(puesto, 0.5f, dt); return true;
                case 1:
                    Estado = "tocando_alarma"; Frenar(); Mirar(intruso.transform.position, dt); Propio();
                    tocando += dt;
                    if (tocando >= Toque && ObrasDeTropa.Buscar("alarma", Yo.Id) == null) Alarma(intruso);
                    if (tocando >= Campanada) { avisado = true; tocando = 0f; }
                    return true;
                case 2: Estado = "disparando"; Frenar(); Disparar(intruso, dt); return true;
                case 3: Estado = "alerta"; Frenar(); Mirar(intruso.transform.position, dt); return true;
            }
            return false;
        }

        // Quien este a 30 m se da vuelta hacia el intruso y queda avisado.
        void Alarma(Soldier intruso)
        {
            var duenio = Yo;
            var alarma = ObrasDeTropa.Crear("alarma", duenio, duenio.transform.position, 30f, 8f);
            var vivos = SoldadoVivo.Activos;
            for (int i = 0; i < vivos.Count; i++)
                if (vivos[i] != null && vivos[i].Yo != duenio && vivos[i].Yo.Team == duenio.Team && Distancia(vivos[i].transform.position) <= alarma.Radio)
                    vivos[i].Conducta.Estimular(Estimulo.Disparo, intruso.transform.position, 1f);
            alarma.AlAvanzar = (o, paso) =>
            {
                if (!Vivo_(intruso)) return;
                var todos = ActorRegistry.All;
                for (int i = 0; i < todos.Count; i++)
                {
                    var s = todos[i];
                    if (!Vivo_(s) || s == duenio || s.Team != duenio.Team || s.Motor == null || (s.transform.position - o.Pos).sqrMagnitude > o.Radio * o.Radio) continue;
                    s.Motor.LookTowards(intruso.transform.position, paso);
                }
            };
        }

        public override HechoDeArena Hecho() => new HechoVigia();
    }

    sealed class HechoVigia : HechoDeArena
    {
        Soldier a1, a2, intruso;
        Vector3 puesto;
        float corrido;
        bool alarma, antesDeDisparar, avisadosATiempo;
        public override string Texto => "Toca la campana antes de disparar: los dos aliados de espaldas miran al intruso antes de que llegue a 15 m, sin dejar el puesto";
        public override void Montar(Arena a)
        {
            a1 = a.Aliado(-4f, 4f); a2 = a.Aliado(4f, 4f);
            intruso = a.Enemigo(1.5f, -27f, 300);
            intruso.transform.rotation = Quaternion.identity;
            a.Caminar(intruso, 1.5f, -5f, 2.5f);
            puesto = a.Sujeto.transform.position;
        }
        static bool Mira(Soldier s, Soldier objetivo)
        {
            var d = objetivo.transform.position - s.transform.position; d.y = 0f;
            return Vector3.Angle(s.transform.forward, d) < 30f;
        }
        public override void Paso(Arena a, float dt)
        {
            corrido = Mathf.Max(corrido, a.DistanciaDelSujeto(puesto));
            if (!alarma && a.Obras("alarma") > 0) { alarma = true; antesDeDisparar = a.Conducta.Arma.Disparos == 0; }
            if (alarma && a.DistanciaDelSujeto(intruso.transform.position) > 15f && Mira(a1, intruso) && Mira(a2, intruso)) avisadosATiempo = true;
        }
        public override bool Cumplido(Arena a) => antesDeDisparar && avisadosATiempo && corrido < 3f && a.DanoA(intruso) > 0;
        public override string Detalle(Arena a) => $"alarma={alarma} antesDeTirar={antesDeDisparar} avisados={avisadosATiempo} corrido={corrido:0.0} dano={a.DanoA(intruso)}";
    }

    // ------------------------------------------------------------------ SOL-60: recluta
    [TipoDeTropa("irregulares-06")]
    public sealed class Soldado_Irregulares06 : SoldadoIrregular
    {
        const float Pegado = 4.5f, Leccion = 5f;
        static readonly AccionGoap[] acciones =
        {
            Acto("congelarse", 1f).Requiere(H.Desplegado, false).Requiere(H.BajoFuego).Produce(H.Hecho),
            Acto("pegarse al veterano", 1f).Requiere(H.Desplegado).Requiere(H.JuntoAlAliado, false).Produce(H.JuntoAlAliado),
            Acto("copiarlo", 1f).Requiere(H.Desplegado).Requiere(H.JuntoAlAliado).Produce(H.Hecho),
            Acto("tirar como aprendio", 1f).Requiere(H.Desplegado, false).Requiere(H.Listo).Produce(H.Hecho),
            Acto("tirar nervioso", 4f).Requiere(H.Desplegado, false).Requiere(H.BajoFuego, false).Produce(H.Hecho),
        };
        Soldier mentor, presa;
        int idVisto = -1;
        float vistoEn, junto;
        bool aprendio;

        public override EspecDeArma Especificacion => new EspecDeArma { Dano = 12, Rafaga = 1, Perdigones = 1, Cargador = 10, Cadencia = 0.45f, Dispersion = 4f, Velocidad = 1f, Recarga = 2.5f, Alcance = 16f };
        public override WeaponKind[] ArmasDelJuego => new[] { WeaponKind.Rifle };
        protected override void Iniciar() => Escuchar();

        // Mira a quien le pega el mentor; tarda un segundo en reaccionar.
        protected override void Oir(DamageTakenEvent e)
        {
            if (mentor == null || e.AttackerId != mentor.Id || e.TargetId == idVisto) return;
            idVisto = e.TargetId; vistoEn = Reloj;
        }

        protected override bool Decidir(float dt)
        {
            var cualquiera = Enemigo(Ficha.Alcance + 20f);
            if (cualquiera == null) { presa = null; idVisto = -1; return false; }
            if (!Vivo_(mentor)) mentor = AliadoCercano(25f);
            if (idVisto >= 0 && Reloj - vistoEn >= 1f) presa = PorId(idVisto);
            bool cerca = mentor != null && Distancia(mentor.transform.position) <= Pegado;
            if (cerca) junto += dt;
            if (!aprendio && junto >= Leccion) { aprendio = true; Arma.Espec.Dispersion *= 0.5f; Arma.Espec.Dano = 20; }
            ulong h = H.Enemigo;
            if (mentor != null) h |= H.Desplegado;
            if (cerca) h |= H.JuntoAlAliado;
            if (aprendio) h |= H.Listo;
            if (BajoFuego) h |= H.BajoFuego;
            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0: Estado = "paralizado"; Frenar(); Agacharse(true); Propio(); return true;
                case 1: Estado = "siguiendo"; Agacharse(false); Ir(mentor.transform.position, 3.8f, dt, true); return true;
                case 2:
                    Estado = "imitando"; Plantarse(); Agacharse(mentor.Motor != null && mentor.Motor.IsCrouching);
                    Tirar(presa, dt);
                    return true;
                case 3:
                    Estado = "solo_pero_sabe"; Agacharse(false); Frenar();
                    Tirar(Vivo_(presa) ? presa : cualquiera, dt);
                    return true;
                case 4: Estado = "tirando_nervioso"; Agacharse(false); Frenar(); Tirar(cualquiera, dt); return true;
            }
            return false;
        }

        void Tirar(Soldier s, float dt)
        {
            // Le ensenaron a tirar al vientre: con su pulso, apuntar mas arriba se va a la cabeza.
            if (Vivo_(s) && Distancia(s.transform.position) <= Ficha.Alcance + 2f) Disparar(s.transform.position + Vector3.down * 0.2f, dt);
            else if (Vivo_(mentor)) { Mirar(Yo.transform.position + mentor.transform.forward * 5f, dt); Propio(); }
        }

        public override HechoDeArena Hecho() => new HechoNovato();
    }

    sealed class HechoNovato : HechoDeArena
    {
        const float Caida = 8f;
        Soldier mentor, cercano, marcado;
        float inicial, aLosCuatro;
        int alCaer = -1;
        public override string Texto => "Pegado a un veterano tira al mismo blanco, a los 5 s afina a la mitad y lo conserva cuando el veterano cae";
        public override float Segundos => 16f;
        public override void Montar(Arena a)
        {
            mentor = a.Aliado(-3.8f, 0.5f, 100);
            cercano = a.Enemigo(-2f, 9f, 900); marcado = a.Enemigo(4f, 13f, 900);
            a.Disparale(mentor, marcado, 4, 0.5f);
            inicial = a.Conducta.Arma.Espec.Dispersion;
        }
        public override void Paso(Arena a, float dt)
        {
            if (a.T <= 4f) aLosCuatro = a.Conducta.Arma.Espec.Dispersion;
            if (a.T >= Caida && alCaer < 0)
            {
                alCaer = a.DanoDelSujeto();
                mentor.Health.TakeDamage(1000, -1);
            }
        }
        int Despues(Arena a) => alCaer < 0 ? 0 : a.DanoDelSujeto() - alCaer;
        public override bool Cumplido(Arena a) => inicial > 0f && aLosCuatro >= inicial && a.Conducta.Arma.Espec.Dispersion <= inicial * 0.55f
            && alCaer > 0 && Despues(a) >= 40 && a.DanoA(cercano) == 0;
        public override string Detalle(Arena a) => $"dispersion={inicial:0.0}/{aLosCuatro:0.0}/{a.Conducta.Arma.Espec.Dispersion:0.0} antes={alCaer} despues={Despues(a)} alOtro={a.DanoA(cercano)}";
    }
}
