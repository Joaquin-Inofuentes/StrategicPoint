using System;
using UnityEngine;
using SP.Actors;
using SP.Ai.Goap;
using SP.Combat;
using SP.Core;
using SP.Vida;

namespace SP.Tropa.Tipos
{
    using H = HechosTropa;

    // Lo comun de los irregulares: armas propias, paso a la velocidad que haga falta, quedarse clavado y buscar por Id.
    public abstract class SoldadoIrregular : ConductaDeTipo
    {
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

    [ConductaDe(ClaseDeTropa.VecinoArmado)]
    public sealed class Conducta_VecinoArmado : SoldadoIrregular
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
                    else if (Ir(monton, hay == 1 ? 3.5f : 1.5f, dt, true)) { Plantarse(); Mirar(blanco.transform.position, dt); Gesticular(); }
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
    }

    [ConductaDe(ClaseDeTropa.Guerrillero)]
    public sealed class Conducta_Guerrillero : SoldadoIrregular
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
                    Estado = "tendiendo"; Frenar(); Mirar(blanco.transform.position, dt); Gesticular();
                    tendiendo += dt;
                    if (tendiendo >= Tendido) Tender(blanco.transform.position);
                    return true;
                case 1:
                    Estado = "provocando"; Frenar();
                    if (Disparar(blanco, dt)) provocado = true;
                    return true;
                case 2: Estado = "escabulliendose"; Ir(refugio, 0.6f, dt, true); return true;
                case 3:
                    Estado = "agazapado"; Frenar(); Gesticular();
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
                    if (!Vivo_(s) || s.Team == o.Bando) continue;
                    var d = s.transform.position - o.Pos; d.y = 0f;
                    if (Mathf.Abs(Vector3.Dot(d, frente)) > 0.45f || Mathf.Abs(Vector3.Dot(d, lado)) > o.Radio) continue;
                    Tumbar(o, s);
                    o.Restante = 0f;
                    return;
                }
            };
        }

        static void Tumbar(Obra cable, Soldier s)
        {
            var motor = s.Motor;
            if (motor != null) motor.Atado = true;
            var caida = ObrasDeTropa.Crear("tropiezo", null, s.transform.position, 0.5f, 3.05f);
            caida.AlTerminar = o => { if (motor != null) motor.Atado = false; };
            caida.Duenio = cable.Duenio; caida.Bando = cable.Bando;
            s.Health.TakeDamage(40, cable.Duenio);
        }
    }

    [ConductaDe(ClaseDeTropa.Mercenario)]
    public sealed class Conducta_Mercenario : SoldadoIrregular
    {
        static readonly AccionGoap[] acciones =
        {
            Acto("romper contacto", 1f).Requiere(H.BajoFuego).Produce(H.BajoFuego, false).Produce(H.Hecho),
            Acto("ir por el premio", 2f).Requiere(H.BajoFuego, false).Requiere(H.EnRango, false).Produce(H.EnRango),
            Acto("cobrar", 1f).Requiere(H.BajoFuego, false).Requiere(H.EnRango).Produce(H.Hecho),
        };
        readonly ArmaDeTropa otra = new ArmaDeTropa();
        Soldier uno, dos;
        float apuntando;
        public int Cobradas { get; private set; }

        protected override void Iniciar() => otra.Empezar(Yo, Ficha.Arma);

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
                    Apuntar();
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
    }

    [ConductaDe(ClaseDeTropa.Saboteador)]
    public sealed class Conducta_Saboteador : SoldadoIrregular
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
            if (Trabado(presa)) { Estado = "escondido"; Plantarse(); Gesticular(); return true; }
            ulong h = 0;
            if (Mirado()) h |= H.Observado;
            if (Distancia(presa.transform.position) <= Contacto) h |= H.EnRango;
            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0: Estado = "quieto_como_barril"; cortando = 0f; Frenar(); Gesticular(); return true;
                case 1:
                    Estado = "infiltrando"; cortando = 0f;
                    var cara = Yo.transform.position - presa.transform.position; cara.y = 0f;
                    IrA(presa.transform.position + cara.normalized * 1.5f, 0.2f, Paso_, dt);
                    return true;
                case 2:
                    Estado = "cortando"; Plantarse(); Mirar(presa.transform.position, dt); Golpear();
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
            var tropa = s.GetComponent<SoldadoDeTipo>();
            traba.AlAvanzar = (o, paso) =>
            {
                if (s == null) return;
                o.Pos = s.transform.position;
                if (s.Weapon != null) s.Weapon.RestaurarMunicion(0);
                if (tropa != null && tropa.Conducta != null) tropa.Conducta.Arma.Vaciar();
            };
            traba.AlAvanzar(traba, 0f);
        }
    }

    [ConductaDe(ClaseDeTropa.Centinela)]
    public sealed class Conducta_Centinela : SoldadoIrregular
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

        protected override bool Decidir(float dt)
        {
            if (Retoma) { puesto = Yo.transform.position; avisado = false; tocando = 0f; }
            var intruso = Enemigo(45f);
            if (intruso == null)
            {
                sinIntrusos += dt; tocando = 0f;
                if (sinIntrusos > 4f) avisado = false;
                // El puesto es donde esta parado mientras no pasa nada.
                if (!avisado) { puesto = Yo.transform.position; return false; }
                Estado = "de_ronda"; Frenar(); Gesticular(); return true;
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
                    Estado = "tocando_alarma"; Frenar(); Mirar(intruso.transform.position, dt); Gesticular();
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
            var vivos = SoldadoDeTipo.Activos;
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
    }

    [ConductaDe(ClaseDeTropa.Recluta)]
    public sealed class Conducta_Recluta : SoldadoIrregular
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
                case 0: Estado = "paralizado"; Frenar(); Agacharse(true); Gesticular(); return true;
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
            else if (Vivo_(mentor)) { Mirar(Yo.transform.position + mentor.transform.forward * 5f, dt); Gesticular(); }
        }
    }
}
