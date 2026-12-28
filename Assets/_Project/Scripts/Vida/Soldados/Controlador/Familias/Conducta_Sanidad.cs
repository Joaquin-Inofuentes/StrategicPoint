using System.Collections.Generic;
using UnityEngine;
using SP.Actors;
using SP.Ai.Goap;
using SP.Combat;
using SP.Core;

namespace SP.Vida.Tropa
{
    using H = HechosTropa;

    // Lo comun de sanidad y logistica: nadie lleva arma a la vista, cada uno camina a su propia velocidad y mira los muros.
    public abstract class SoldadoDeSanidad : SoldadoVida
    {
        public override bool OcultaArmaDelJuego => true;
        public override WeaponKind[] ArmasDelJuego => new[] { WeaponKind.Pistol };

        // Como Ir, pero a 'metrosPorSegundo' (el motor del juego camina a una sola velocidad).
        protected bool IrA(Vector3 destino, float umbral, float metrosPorSegundo, float dt)
        {
            var motor = Yo.Motor;
            motor.Retenido = false;
            motor.SetRunning(false);
            float antes = motor.SpeedMultiplier, base_ = motor.MoveSpeed;
            if (base_ > 0.01f) motor.SpeedMultiplier = antes * metrosPorSegundo / base_;
            bool llego = Ir(destino, umbral, dt);
            motor.SpeedMultiplier = antes;
            Sujetar();
            return llego;
        }

        // Quieto en el sitio, pegado a quien atiende.
        protected void Plantarse() { Frenar(); Sujetar(); }

        // El cerebro separa a los companeros a menos de 3,2 m justo despues de decidir: empujaria al que trabaja en contacto
        // (nunca llegaria al herido). Se retiene solo durante ese paso; las obras corren despues de los cerebros y lo sueltan.
        Obra freno;
        void Sujetar()
        {
            var motor = Yo.Motor;
            motor.Retenido = true;
            if (freno != null && !freno.Terminada) { freno.Restante = 1f; return; }
            freno = ObrasDeTropa.Crear("freno_sanidad", Yo, Yo.transform.position, 0f, 1f);
            freno.AlAvanzar = (o, paso) => motor.Retenido = false;
            freno.AlTerminar = o => { if (motor != null) motor.Retenido = false; };
        }

        protected static float Vida01(Soldier s) => (float)s.Health.Current / Mathf.Max(1, s.Health.MaxHealth);

        static readonly RaycastHit[] choques = new RaycastHit[16];

        // Hay una pared (no un soldado) entre los dos puntos.
        public static bool Tapado(Vector3 desde, Vector3 hasta)
        {
            var d = hasta - desde; float m = d.magnitude;
            if (m < 0.5f) return false;
            int n = Physics.RaycastNonAlloc(desde, d / m, choques, m - 0.3f, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++)
                if (choques[i].collider.GetComponentInParent<Soldier>() == null && choques[i].collider.GetComponentInParent<Projectile>() == null) return true;
            return false;
        }

        static readonly Collider[] cerca = new Collider[64];

        // La pared mas cercana a 'punto': algo solido, mas alto que un soldado agachado y que no sea el piso.
        public static Collider ParedCercana(Vector3 punto, float radio)
        {
            int n = Physics.OverlapSphereNonAlloc(punto, radio, cerca, ~0, QueryTriggerInteraction.Ignore);
            Collider mejor = null; float d0 = float.MaxValue;
            for (int i = 0; i < n; i++)
            {
                var c = cerca[i];
                var b = c.bounds;
                if (b.max.y < punto.y + 0.6f || b.size.x > 30f || b.size.z > 30f) continue;
                if (c.GetComponentInParent<Soldier>() != null || c.GetComponentInParent<Projectile>() != null) continue;
                float d = b.SqrDistance(punto);
                if (d < d0) { d0 = d; mejor = c; }
            }
            return mejor;
        }
    }

    // Montaje de heridos: deja la vida exacta (el golpe solo corta la regeneracion sola; el juego lo escala segun dificultad).
    static class MontajeDeSanidad
    {
        public static void Herir(Soldier s, int vida)
        {
            s.Health.TakeDamage(2, -1);
            s.Health.RestaurarVida(vida);
        }
    }

    // ------------------------------------------------------------------ SOL-25: medico
    [TipoDeTropa("sanidad-01")]
    public sealed class Soldado_Sanidad01 : SoldadoDeSanidad
    {
        const float PorSegundo = 25f;
        static readonly AccionGoap[] acciones =
        {
            Acto("llegar al herido", 2f).Requiere(H.AliadoHerido).Requiere(H.JuntoAlAliado, false).Produce(H.JuntoAlAliado),
            Acto("transfundir", 1f).Requiere(H.AliadoHerido).Requiere(H.JuntoAlAliado).Produce(H.Hecho),
        };
        Soldier paciente;
        float meta, acumulado;
        Obra suero;

        // Triage: primero los que estan por debajo del 60 %, puntuados por vida que les falta sobre distancia.
        void Elegir()
        {
            if (paciente != null && Vivo_(paciente) && Vida01(paciente) < meta) return;
            paciente = null;
            var todos = ActorRegistry.All; float mejor = 0f; bool graveElegido = false;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (!Vivo_(s) || s == Yo || s.Team != Yo.Team) continue;
                float v = Vida01(s), d = Distancia(s.transform.position);
                if (v >= 0.95f || d > 40f) continue;
                bool grave = v < 0.6f;
                float nota = (s.Health.MaxHealth - s.Health.Current) / (d + 5f);
                if ((grave && !graveElegido) || (grave == graveElegido && nota > mejor)) { paciente = s; mejor = nota; graveElegido = grave; }
            }
            if (paciente != null) { meta = graveElegido ? 0.6f : 0.95f; acumulado = 0f; }
        }

        protected override bool Decidir(float dt)
        {
            Elegir();
            ulong h = 0;
            if (paciente != null) { h |= H.AliadoHerido; if (Distancia(paciente.transform.position) <= 1.6f) h |= H.JuntoAlAliado; }
            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0: Estado = "acudiendo"; IrA(paciente.transform.position, 1.4f, 7f, dt); return true;
                case 1:
                    Estado = "transfundiendo"; Plantarse(); Mirar(paciente.transform.position, dt); Propio();
                    if (suero == null || suero.Terminada || suero.Usos != paciente.Id)
                    {
                        suero = ObrasDeTropa.Crear("transfusion", Yo, paciente.transform.position, 0.5f, 6f);
                        suero.Usos = paciente.Id;
                    }
                    suero.Restante = 6f;
                    int minimo = Mathf.CeilToInt(paciente.Health.MaxHealth * 0.1f);
                    if (paciente.Health.Current < minimo) paciente.Health.Heal(minimo - paciente.Health.Current);   // estabiliza
                    acumulado += PorSegundo * dt;
                    int n = Mathf.FloorToInt(acumulado);
                    if (n > 0) { acumulado -= n; paciente.Health.Heal(n); }
                    return true;
            }
            // Desarmado: con enemigos cerca se queda quieto en vez de sacar la pistola.
            if (Enemigos(Ficha.Alcance + 20f) == 0) return false;
            Estado = "a_cubierto"; Plantarse(); Agacharse(true);
            return true;
        }

        public override HechoDeArena Hecho() => new HechoPlasma();
    }

    sealed class HechoPlasma : HechoDeArena
    {
        Soldier cercano, lejano;
        float reloj, mayorDelCercano;
        bool lejanoPrimero, decidido;
        public override string Texto => "Con un aliado cercano al 80 % y otro lejano al 10 %, va primero al lejano y lo sube a 60+";
        public override void Montar(Arena a)
        {
            cercano = a.Aliado(-3f, 3f); lejano = a.Aliado(6f, 14f);
            MontajeDeSanidad.Herir(cercano, 80); MontajeDeSanidad.Herir(lejano, 10);
        }
        public override void Paso(Arena a, float dt)
        {
            reloj += dt;
            // Siguen bajo fuego: un rasguno cada tanto corta la regeneracion sola del juego.
            if (reloj >= 6f) { reloj = 0f; cercano.Health.TakeDamage(2, -1); lejano.Health.TakeDamage(2, -1); }
            if (decidido) return;
            mayorDelCercano = Mathf.Max(mayorDelCercano, cercano.Health.Current);
            if (lejano.Health.Current < 60) return;
            decidido = true;
            lejanoPrimero = mayorDelCercano <= 80f && a.Obras("transfusion") > 0 && a.DistanciaDelSujeto(lejano.transform.position) <= 2.5f;
        }
        public override bool Cumplido(Arena a) => decidido && lejanoPrimero && a.Sujeto.Health.IsAlive;
        public override string Detalle(Arena a) => $"lejano={lejano.Health.Current} cercanoMax={mayorDelCercano:0} primeroElGrave={lejanoPrimero}";
    }

    // ------------------------------------------------------------------ SOL-26: camillero
    [TipoDeTropa("sanidad-02")]
    public sealed class Soldado_Sanidad02 : SoldadoDeSanidad
    {
        const float Arrastre = 2f, Detras = 1.1f, Enganche = 0.6f;
        static readonly AccionGoap[] acciones =
        {
            Acto("correr al expuesto", 2f).Requiere(H.AliadoHerido).Requiere(H.JuntoAlAliado, false).Produce(H.JuntoAlAliado),
            Acto("cargar en la camilla", 1f).Requiere(H.JuntoAlAliado).Requiere(H.ConCarga, false).Produce(H.ConCarga),
            Acto("arrastrar", 1f).Requiere(H.ConCarga).Requiere(H.EnPuesto, false).Produce(H.EnPuesto),
            Acto("soltar", 1f).Requiere(H.ConCarga).Requiere(H.EnPuesto).Produce(H.Hecho),
        };
        Soldier paciente, tirador;
        bool cargando;
        float enganchando;
        readonly Vector3[] ruta = new Vector3[3];
        int tramos, tramo, estirones;
        Vector3 refugio;   // hacia donde seguir si al final de la ruta todavia lo ven

        static Vector3 Ojo(Soldier s) => s.transform.position + Vector3.up * 0.7f;

        Soldier QuienLoVe(Soldier herido)
        {
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
            {
                var e = todos[i];
                if (Vivo_(e) && e.Team != Yo.Team && (e.transform.position - herido.transform.position).sqrMagnitude < 3600f && !Tapado(Ojo(e), herido.transform.position)) return e;
            }
            return null;
        }

        // Solo el herido que esta a tiro: al que ya esta tapado no lo toca (no cura).
        void Buscar()
        {
            if (paciente != null && !Vivo_(paciente)) Soltar();
            if (paciente != null) return;
            var todos = ActorRegistry.All; float mejor = 40f;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (!Vivo_(s) || s == Yo || s.Team != Yo.Team || Vida01(s) >= 0.5f) continue;
                float d = Distancia(s.transform.position);
                if (d >= mejor) continue;
                var e = QuienLoVe(s);
                if (e == null) continue;
                paciente = s; tirador = e; mejor = d;
            }
        }

        // Ruta detras de la pared mas cercana al herido, rodeando su punta. Sin pared, se lo aleja del tirador.
        void TrazarRuta()
        {
            var p = paciente.transform.position;
            var enemigo = tirador != null ? tirador.transform.position : p + Vector3.forward * 20f;
            var pared = ParedCercana(p, 16f);
            tramo = 0; estirones = 0;
            if (pared == null)
            {
                var lejos = p - enemigo; lejos.y = 0f;
                refugio = lejos.normalized;
                ruta[0] = p + refugio * 9f; tramos = 1;
                return;
            }
            var b = pared.bounds;
            bool largoEnX = b.size.x >= b.size.z;
            var eje = largoEnX ? Vector3.right : Vector3.forward;
            var n = largoEnX ? Vector3.forward : Vector3.right;
            float medio = largoEnX ? b.extents.x : b.extents.z, grueso = largoEnX ? b.extents.z : b.extents.x;
            var c = b.center; c.y = p.y;
            if (Vector3.Dot(enemigo - c, n) < 0f) n = -n;
            float s = Vector3.Dot(p - c, eje) >= 0f ? 1f : -1f;
            var punta = c + eje * s * (medio + 1.2f);
            var escondite = c - n * (grueso + 1f) - eje * s * (medio * 0.35f);
            tramos = 0;
            if (Vector3.Dot(p - c, n) > 0f) { ruta[tramos++] = punta + n * (grueso + 1.1f); ruta[tramos++] = punta - n * (grueso + 1f); }
            ruta[tramos++] = escondite;
            refugio = -eje * s;
        }

        protected override bool Decidir(float dt)
        {
            Buscar();
            if (paciente == null)
            {
                if (Enemigos(30f) == 0) return false;
                Estado = "atento"; Plantarse(); return true;
            }
            ulong h = H.AliadoHerido;
            if (cargando) h |= H.ConCarga | H.JuntoAlAliado;
            else if (Distancia(paciente.transform.position) <= 1.5f) h |= H.JuntoAlAliado;
            if (cargando && tramo >= tramos) h |= H.EnPuesto;
            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0: Estado = "yendo_al_herido"; IrA(paciente.transform.position, 1.3f, 6f, dt); return true;
                case 1:
                    Estado = "enganchando"; Plantarse(); Mirar(paciente.transform.position, dt); Propio();
                    enganchando += dt;
                    if (enganchando >= Enganche) { cargando = true; enganchando = 0f; TrazarRuta(); }
                    return true;
                case 2:
                    Estado = "arrastrando";
                    // Al llegar a una esquina sigue en el mismo paso: un cuadro quieto cortaria la marcha y patinarian los pies.
                    while (tramo < tramos && IrA(ruta[tramo], 0.4f, Arrastre, dt)) tramo++;
                    Remolcar(dt);
                    return true;
                case 3:
                    Remolcar(dt);
                    if (QuienLoVe(paciente) != null && estirones++ < 3) { ruta[0] = Yo.transform.position + refugio * 2f; tramo = 0; tramos = 1; return true; }
                    Estado = "a_salvo"; Plantarse();
                    ObrasDeTropa.Crear("camilla", Yo, paciente.transform.position, 1f, 20f);
                    paciente = null; cargando = false;
                    return true;
            }
            return false;
        }

        // El caido va acostado detras del camillero, con la cabeza hacia el.
        void Remolcar(float dt)
        {
            var t = paciente.transform;
            var hacia = Yo.transform.position - t.position; hacia.y = 0f;
            var destino = Yo.transform.position - Yo.transform.forward * Detras;
            destino.y = Yo.transform.position.y - 0.45f;
            t.position = Vector3.MoveTowards(t.position, destino, 5f * dt);
            if (hacia.sqrMagnitude > 0.04f)
                t.rotation = Quaternion.RotateTowards(t.rotation, Quaternion.LookRotation(Vector3.up, hacia.normalized), 360f * dt);
        }

        void Soltar() { paciente = null; cargando = false; enganchando = 0f; }
        public override void AlMorir() => Soltar();

        public override HechoDeArena Hecho() => new HechoTrineo();
    }

    sealed class HechoTrineo : HechoDeArena
    {
        Soldier herido, tirador;
        GameObject muro;
        Vector3 inicio;
        public override string Texto => "Arrastra 6 m o mas a un herido expuesto hasta dejarlo detras del muro, sin que el tirador lo vea";
        public override float Segundos => 15f;
        float Arrastrado() { var d = herido.transform.position - inicio; d.y = 0f; return d.magnitude; }
        float AlMuro() { var c = muro.GetComponent<Collider>(); var p = herido.transform.position; p.y = c.bounds.center.y; return Mathf.Sqrt(c.bounds.SqrDistance(p)); }
        bool Visto() => !SoldadoDeSanidad.Tapado(tirador.transform.position + Vector3.up * 0.7f, herido.transform.position);
        public override void Montar(Arena a)
        {
            tirador = a.Enemigo(3f, 22f, 900);
            herido = a.Aliado(5f, 9f);
            MontajeDeSanidad.Herir(herido, 20);
            muro = a.Muro(-1.5f, 3f, 5f, 2.4f, 0.5f);
            inicio = herido.transform.position;
            a.Disparale(tirador, herido, 1, 3f);
        }
        public override bool Cumplido(Arena a) => a.Obras("camilla") > 0 && herido.Health.IsAlive && a.Sujeto.Health.IsAlive && Arrastrado() >= 6f && AlMuro() <= 2f && !Visto();
        public override string Detalle(Arena a) => $"arrastrado={Arrastrado():0.0} alMuro={AlMuro():0.0} visto={Visto()} camilla={a.Obras("camilla")} en={herido.transform.position - a.Origen}";
    }

    // ------------------------------------------------------------------ SOL-27: municionero
    [TipoDeTropa("sanidad-03")]
    public sealed class Soldado_Sanidad03 : SoldadoDeSanidad
    {
        const float Ronda_ = 3.2f, Entrega = 0.6f;
        static readonly AccionGoap[] acciones =
        {
            Acto("seguir la ronda", 2f).Requiere(H.AliadoHerido).Requiere(H.JuntoAlAliado, false).Produce(H.JuntoAlAliado),
            Acto("repartir", 1f).Requiere(H.AliadoHerido).Requiere(H.JuntoAlAliado).Produce(H.Hecho),
        };
        Soldier siguiente;
        float anguloVisitado, repartiendo;

        static bool Recargando(Soldier s)
        {
            var v = s.GetComponent<SoldadoVivo>();
            if (v != null && v.Conducta != null) return v.Conducta.Arma.Recargando;
            return s.Weapon != null && s.Weapon.IsReloading;
        }

        static bool SinBalas(Soldier s)
        {
            var v = s.GetComponent<SoldadoVivo>();
            if (v != null && v.Conducta != null) return v.Conducta.Arma.Balas * 2 < v.Conducta.Arma.Espec.Cargador;
            return s.Weapon != null && s.Weapon.CurrentAmmo * 2 < s.Weapon.MagazineSize;
        }

        // El circuito es la vuelta alrededor de la escuadra: sigue por angulo desde el ultimo; el que esta recargando se adelanta.
        void Ronda()
        {
            if (siguiente != null && Vivo_(siguiente) && (SinBalas(siguiente) || Recargando(siguiente))) return;
            siguiente = null;
            var todos = ActorRegistry.All; var centro = Vector3.zero; int n = 0;
            for (int i = 0; i < todos.Count; i++)
                if (Vivo_(todos[i]) && todos[i] != Yo && todos[i].Team == Yo.Team) { centro += todos[i].transform.position; n++; }
            if (n == 0) return;
            centro /= n;
            float mejor = float.MaxValue;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (!Vivo_(s) || s == Yo || s.Team != Yo.Team || Distancia(s.transform.position) > 45f) continue;
                bool recarga = Recargando(s);
                if (!recarga && !SinBalas(s)) continue;
                var d = s.transform.position - centro;
                float vuelta = Mathf.Repeat(Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg - anguloVisitado, 360f) - (recarga ? 360f : 0f);
                if (vuelta < mejor) { mejor = vuelta; siguiente = s; }
            }
            if (siguiente != null) { var d = siguiente.transform.position - centro; anguloVisitado = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; repartiendo = 0f; }
        }

        protected override bool Decidir(float dt)
        {
            Ronda();
            ulong h = 0;
            if (siguiente != null) { h |= H.AliadoHerido; if (Distancia(siguiente.transform.position) <= 1.8f) h |= H.JuntoAlAliado; }
            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0: Estado = "en_ronda"; IrA(siguiente.transform.position, 1.6f, Ronda_, dt); return true;
                case 1:
                    Estado = "repartiendo"; Plantarse(); Propio();
                    repartiendo += dt;
                    if (repartiendo >= Entrega) { Repartir(); siguiente = null; repartiendo = 0f; }
                    return true;
            }
            // Terminada la ronda se queda junto a los suyos: si soltara el control, la separacion lo correria de costado a rastras.
            if (AliadoCercano(3.3f) == null && Enemigos(30f) == 0) return false;
            Estado = "esperando_turno"; Plantarse(); return true;
        }

        // Cargadores llenos a todos los que esten a 2 m.
        void Repartir()
        {
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (!Vivo_(s) || s == Yo || s.Team != Yo.Team || Distancia(s.transform.position) > 2f) continue;
                var v = s.GetComponent<SoldadoVivo>();
                if (v != null && v.Conducta != null) v.Conducta.Arma.Reponer();
                if (s.Weapon != null) { s.Weapon.ReponerMunicion(); s.Weapon.RestaurarMunicion(s.Weapon.MagazineSize); }
                var o = ObrasDeTropa.Crear("reparto", Yo, s.transform.position, 0.5f, 30f);
                o.Usos = s.Id;
            }
        }

        public override HechoDeArena Hecho() => new HechoCartucho();
    }

    sealed class HechoCartucho : HechoDeArena
    {
        public override string Texto => "Tres aliados separados con el arma vacia quedan con el cargador lleno en menos de 14 s";
        public override float Segundos => 14f;
        public override void Montar(Arena a)
        {
            a.Aliado(-5f, 4f); a.Aliado(5f, 7f); a.Aliado(0f, 12f);
            foreach (var s in a.Aliados) s.Weapon.RestaurarMunicion(0);
        }
        static int Llenos(Arena a)
        {
            int n = 0;
            foreach (var s in a.Aliados) if (s.Weapon.CurrentAmmo >= s.Weapon.MagazineSize) n++;
            return n;
        }
        bool vaciados;
        public override void Paso(Arena a, float dt)
        {
            // En Play el arma del maniqui se llena sola en su Start: se vuelve a vaciar en el primer cuadro.
            if (vaciados) return;
            vaciados = true;
            foreach (var s in a.Aliados) s.Weapon.RestaurarMunicion(0);
        }
        public override bool Cumplido(Arena a) => a.Aliados.Count == 3 && Llenos(a) == 3 && a.Obras("reparto") >= 3 && a.Sujeto.Health.IsAlive;
        public override string Detalle(Arena a) => $"llenos={Llenos(a)} repartos={a.Obras("reparto")}";
    }

    // ------------------------------------------------------------------ SOL-28: radiooperador
    [TipoDeTropa("sanidad-04")]
    public sealed class Soldado_Sanidad04 : SoldadoDeSanidad
    {
        const float Vigencia = 4f;
        static readonly AccionGoap[] acciones =
        {
            Acto("transmitir", 1f).Requiere(H.Observado).Requiere(H.Listo).Produce(H.Hecho),
            Acto("ir al centro", 1f).Requiere(H.EnPuesto, false).Produce(H.EnPuesto),
            Acto("escuchar", 2f).Requiere(H.EnPuesto).Produce(H.Hecho),
        };
        readonly Soldier[] enlazados = new Soldier[16];
        int cuantos;
        float proxima, hasta;
        Vector3 marcado;

        static bool LoVe(Soldier quien, Soldier e)
        {
            var d = e.transform.position - quien.transform.position; d.y = 0f;
            return d.sqrMagnitude < 3600f && Vector3.Angle(quien.transform.forward, d) < 65f
                   && !Tapado(quien.transform.position + Vector3.up * 0.7f, e.transform.position + Vector3.up * 0.3f);
        }

        // Un enemigo que alguno de la escuadra (incluido el) este viendo.
        Soldier Avistado()
        {
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
            {
                var e = todos[i];
                if (!Vivo_(e) || e.Team == Yo.Team) continue;
                for (int j = 0; j < todos.Count; j++)
                {
                    var a = todos[j];
                    if (Vivo_(a) && a.Team == Yo.Team && Distancia(a.transform.position) <= Ficha.Alcance && LoVe(a, e)) return e;
                }
            }
            return null;
        }

        protected override bool Decidir(float dt)
        {
            var todos = ActorRegistry.All; var centro = Vector3.zero; int n = 0;
            for (int i = 0; i < todos.Count; i++)
                if (Vivo_(todos[i]) && todos[i] != Yo && todos[i].Team == Yo.Team && Distancia(todos[i].transform.position) <= Ficha.Alcance + 5f)
                { centro += todos[i].transform.position; n++; }
            if (n == 0) return false;
            centro /= n;
            if (Reloj < hasta) Girar(dt);
            var enemigo = Reloj >= proxima ? Avistado() : null;
            ulong h = 0;
            if (enemigo != null) h |= H.Observado | H.Listo;
            if (Distancia(centro) <= 2.5f) h |= H.EnPuesto;
            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0:
                    Estado = "transmitiendo"; Plantarse(); Transmitir(enemigo);
                    return true;
                case 1: Estado = "al_centro"; IrA(centro, 2f, 4f, dt); return true;
                case 2: Estado = "escuchando"; Plantarse(); Propio(); return true;
            }
            return false;
        }

        // Le pasa la posicion a todos los que no lo tienen a la vista.
        void Transmitir(Soldier enemigo)
        {
            proxima = Reloj + Vigencia; hasta = Reloj + Vigencia;
            marcado = enemigo.transform.position;
            cuantos = 0;
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count && cuantos < enlazados.Length; i++)
            {
                var a = todos[i];
                if (!Vivo_(a) || a == Yo || a.Team != Yo.Team || Distancia(a.transform.position) > Ficha.Alcance || LoVe(a, enemigo)) continue;
                enlazados[cuantos++] = a;
            }
            var o = ObrasDeTropa.Crear("enlace", Yo, marcado, 1f, Vigencia);
            o.Usos = cuantos;
        }

        void Girar(float dt)
        {
            for (int i = 0; i < cuantos; i++)
                if (Vivo_(enlazados[i])) enlazados[i].Motor.LookTowards(marcado, dt);
        }

        public override HechoDeArena Hecho() => new HechoEstatica();
    }

    sealed class HechoEstatica : HechoDeArena
    {
        Soldier enemigo, observador, lejano;
        float t, logrado = -1f;
        public override string Texto => "Un enemigo que solo ve un observador: un aliado a 35 m y de espaldas queda mirandolo en menos de 3 s";
        public override float Segundos => 5f;
        float Angulo() { var d = enemigo.transform.position - lejano.transform.position; d.y = 0f; return Vector3.Angle(lejano.transform.forward, d); }
        public override void Montar(Arena a)
        {
            enemigo = a.Enemigo(0f, 20f, 900);
            a.Muro(0f, 8f, 6f, 3f, 0.5f);
            observador = a.Aliado(10f, 14f);
            lejano = a.Aliado(-20f, -28f);
            var v = enemigo.transform.position - observador.transform.position; v.y = 0f;
            observador.transform.rotation = Quaternion.LookRotation(v);
            var w = lejano.transform.position - enemigo.transform.position; w.y = 0f;
            lejano.transform.rotation = Quaternion.LookRotation(w);
        }
        public override void Paso(Arena a, float dt)
        {
            t += dt;
            bool sinVerlo = SoldadoDeSanidad.Tapado(a.Sujeto.transform.position + Vector3.up * 0.7f, enemigo.transform.position + Vector3.up * 0.3f);
            if (logrado < 0f && sinVerlo && a.Obras("enlace") > 0 && Angulo() < 12f) logrado = t;
        }
        public override bool Cumplido(Arena a) => logrado >= 0f && logrado <= 3f && a.Sujeto.Health.IsAlive;
        public override string Detalle(Arena a) => $"angulo={Angulo():0} logrado={logrado:0.00} enlaces={a.Obras("enlace")}";
    }

    // ------------------------------------------------------------------ SOL-29: abastecedor
    [TipoDeTropa("sanidad-05")]
    public sealed class Soldado_Sanidad05 : SoldadoDeSanidad
    {
        const float Descarga = 2.5f, Retiro = 11f;
        static readonly AccionGoap[] acciones =
        {
            Acto("llevar el fardo", 2f).Requiere(H.EnPuesto, false).Requiere(H.Desplegado, false).Produce(H.EnPuesto),
            Acto("descargar", 1f).Requiere(H.EnPuesto).Requiere(H.Desplegado, false).Produce(H.Desplegado),
            Acto("volver a retaguardia", 1f).Requiere(H.Desplegado).Produce(H.Hecho),
        };
        Obra caja;
        Vector3 punto, retaguardia, salida;
        bool conPunto, conSalida;
        float descargando;

        // El reparto va en el medio de los aliados, detras de una pared si hay una al lado.
        bool ElegirPunto()
        {
            var todos = ActorRegistry.All; var centro = Vector3.zero; int n = 0;
            for (int i = 0; i < todos.Count; i++)
                if (Vivo_(todos[i]) && todos[i] != Yo && todos[i].Team == Yo.Team && Distancia(todos[i].transform.position) <= 35f)
                { centro += todos[i].transform.position; n++; }
            if (n == 0) return false;
            punto = centro / n; punto.y = Yo.transform.position.y;
            if (!conSalida) { salida = Yo.transform.position; conSalida = true; }
            var enemigo = Enemigo(60f, 0f, false);
            Vector3 atras;
            if (enemigo != null)
            {
                atras = punto - enemigo.transform.position;
                var pared = ParedCercana(punto, 6f);
                if (pared != null)
                {
                    var c = pared.bounds.center; c.y = punto.y;
                    var u = c - enemigo.transform.position; u.y = 0f;
                    punto = c + u.normalized * (Mathf.Min(pared.bounds.extents.x, pared.bounds.extents.z) + 1.2f);
                }
            }
            else atras = salida - punto;
            atras.y = 0f;
            retaguardia = punto + (atras.sqrMagnitude > 0.25f ? atras.normalized : -Yo.transform.forward) * Retiro;
            conPunto = true;
            return true;
        }

        protected override bool Decidir(float dt)
        {
            bool hayCaja = caja != null && !caja.Terminada;
            if (!hayCaja && !conPunto && !ElegirPunto()) return false;
            ulong h = 0;
            if (hayCaja) h |= H.Desplegado;
            else if (Distancia(punto) <= 1f) h |= H.EnPuesto;
            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0: Estado = "cargando_fardo"; descargando = 0f; IrA(punto, 0.8f, 4.5f, dt); return true;
                case 1:
                    Estado = "descargando"; Plantarse(); Propio();
                    descargando += dt;
                    if (descargando >= Descarga) Plantar();
                    return true;
                case 2:
                    conPunto = false;
                    if (IrA(retaguardia, 0.5f, 4.5f, dt)) { Estado = "en_retaguardia"; Plantarse(); return Enemigos(30f) > 0; }
                    Estado = "a_retaguardia"; return true;
            }
            return false;
        }

        // La caja queda sirviendo sola: cada aliado que la toca recupera vida y municion, cuatro veces.
        void Plantar()
        {
            descargando = 0f;
            var donde = Yo.transform.position + Yo.transform.forward * 0.7f;
            var piso = donde + Vector3.down * SoldierMotor.PivoteSobrePiso;
            var objeto = ObrasDeTropa.Bloque("Caja_Viveres", piso + Vector3.up * 0.3f, new Vector3(0.8f, 0.6f, 0.6f), Tinta.Desierto);
            var tapa = ObrasDeTropa.Bloque("Tapa", piso + Vector3.up * 0.65f, new Vector3(0.9f, 0.1f, 0.7f), Tinta.Verde);
            tapa.transform.SetParent(objeto.transform, true);
            var servidos = new HashSet<int>();
            var bando = Yo.Team; int propio = Yo.Id;
            caja = ObrasDeTropa.Crear("caja_viveres", Yo, donde, 1.6f, 120f, objeto);
            caja.Usos = 4;
            caja.AlAvanzar = (o, paso) =>
            {
                var todos = ActorRegistry.All;
                for (int i = 0; i < todos.Count && o.Usos > 0; i++)
                {
                    var s = todos[i];
                    if (!Vivo_(s) || s.Team != bando || s.Id == propio || servidos.Contains(s.Id)) continue;
                    var d = s.transform.position - o.Pos; d.y = 0f;
                    if (d.sqrMagnitude > o.Radio * o.Radio || s.Health.Current >= s.Health.MaxHealth) continue;
                    servidos.Add(s.Id);
                    s.Health.Heal(30);
                    if (s.Weapon != null) s.Weapon.RestaurarMunicion(s.Weapon.MagazineSize);
                    var v = s.GetComponent<SoldadoVivo>();
                    if (v != null && v.Conducta != null) v.Conducta.Arma.Reponer();
                    o.Usos--;
                }
                if (o.Usos <= 0) o.Restante = 0f;
            };
        }

        public override HechoDeArena Hecho() => new HechoCantimplora();
    }

    sealed class HechoCantimplora : HechoDeArena
    {
        Soldier uno, dos;
        int vidaUno, vidaDos, ganoUno, ganoDos;
        float cajaX, cajaZ;
        Obra caja;
        public override string Texto => "Planta una sola caja y se va a 10 m; dos heridos caminan hasta ella y le quedan 2 usos";
        public override float Segundos => 15f;
        public override void Montar(Arena a)
        {
            uno = a.Aliado(-6f, 6f); dos = a.Aliado(6f, 6f);
            MontajeDeSanidad.Herir(uno, 40); MontajeDeSanidad.Herir(dos, 40);
            vidaUno = uno.Health.Current; vidaDos = dos.Health.Current;
        }
        public override void Paso(Arena a, float dt)
        {
            // Un salto grande de vida es la caja (la regeneracion sola sube de a poco).
            if (uno.Health.Current - vidaUno >= 25) { ganoUno = uno.Health.Current - vidaUno; a.Caminar(dos, cajaX, cajaZ, 3f); }
            if (dos.Health.Current - vidaDos >= 25) ganoDos = dos.Health.Current - vidaDos;
            vidaUno = uno.Health.Current; vidaDos = dos.Health.Current;
            if (caja != null) return;
            caja = ObrasDeTropa.Buscar("caja_viveres", a.Sujeto.Id);
            if (caja == null) return;
            cajaX = caja.Pos.x - a.Origen.x; cajaZ = caja.Pos.z - a.Origen.z;
            a.Caminar(uno, cajaX, cajaZ, 3f);
        }
        public override bool Cumplido(Arena a) => caja != null && !caja.Terminada && a.Obras("caja_viveres") == 1 && ganoUno >= 25 && ganoDos >= 25 && caja.Usos == 2 && a.DistanciaDelSujeto(caja.Pos) >= 10f;
        public override string Detalle(Arena a) => $"gano={ganoUno}/{ganoDos} usos={(caja != null ? caja.Usos : -1)} lejosDeLaCaja={(caja != null ? a.DistanciaDelSujeto(caja.Pos) : 0f):0.0}";
    }

    // ------------------------------------------------------------------ SOL-30: conductor
    [TipoDeTropa("sanidad-06")]
    public sealed class Soldado_Sanidad06 : SoldadoDeSanidad
    {
        const float Marcha_ = 7f, Arranque = 0.3f, Subida = 0.35f, Trompa = 1.1f;
        static readonly AccionGoap[] acciones =
        {
            Acto("arrancar", 1f).Requiere(H.Listo, false).Produce(H.Listo),
            Acto("buscar al herido", 2f).Requiere(H.Listo).Requiere(H.ConCarga, false).Requiere(H.JuntoAlAliado, false).Produce(H.JuntoAlAliado),
            Acto("subirlo", 1f).Requiere(H.JuntoAlAliado).Requiere(H.ConCarga, false).Produce(H.ConCarga),
            Acto("evacuar", 1f).Requiere(H.Listo).Requiere(H.ConCarga).Produce(H.Hecho),
        };
        Soldier pasajero;
        Vector3 retaguardia;
        float alturaDelPasajero, arrancando, subiendo;
        bool conRetaguardia, montado, encendido;

        void Buscar()
        {
            if (pasajero != null && !Vivo_(pasajero)) Bajar();
            if (pasajero != null) return;
            var todos = ActorRegistry.All; float peor = 0.6f;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (!Vivo_(s) || s == Yo || s.Team != Yo.Team || Distancia(s.transform.position) > 50f) continue;
                var lejos = s.transform.position - retaguardia; lejos.y = 0f;
                if (conRetaguardia && lejos.sqrMagnitude < 16f) continue;   // ese ya esta a salvo
                float v = Vida01(s);
                if (v < peor) { peor = v; pasajero = s; }
            }
            // El punto seguro queda fijo donde estaba la primera vez que lo llamaron.
            if (pasajero != null && !conRetaguardia) { retaguardia = Yo.transform.position; conRetaguardia = true; }
        }

        protected override bool Decidir(float dt)
        {
            Buscar();
            if (pasajero == null)
            {
                encendido = false;
                if (Enemigos(30f) == 0) return false;
                Estado = "en_punto"; Plantarse(); return true;
            }
            ulong h = 0;
            if (encendido) h |= H.Listo;
            if (montado) h |= H.ConCarga | H.JuntoAlAliado;
            else if (Distancia(pasajero.transform.position) <= 1.9f) h |= H.JuntoAlAliado;
            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0:
                    Estado = "arrancando"; Plantarse(); Mirar(pasajero.transform.position, dt); Propio();
                    arrancando += dt;
                    if (arrancando >= Arranque) { encendido = true; arrancando = 0f; }
                    return true;
                case 1: Estado = "a_buscar"; Conducir(pasajero.transform.position, 1.7f, dt); return true;
                case 2:
                    Estado = "cargando_herido"; Plantarse(); Mirar(retaguardia, dt);
                    subiendo += dt;
                    if (subiendo >= Subida) { montado = true; subiendo = 0f; alturaDelPasajero = pasajero.transform.position.y; Acomodar(); }
                    return true;
                case 3:
                    Estado = "evacuando";
                    bool llego = Conducir(retaguardia, 0.8f, dt);
                    Acomodar();
                    if (!llego) return true;
                    var lado = retaguardia + Yo.transform.right * 1.2f; lado.y = alturaDelPasajero;
                    pasajero.transform.position = lado;
                    ObrasDeTropa.Crear("evacuacion", Yo, retaguardia, 1f, 20f);
                    Estado = "entregado"; Plantarse(); pasajero = null; montado = false; encendido = false;
                    return true;
            }
            return false;
        }

        // Avanza sin frenar y aparta de costado al enemigo que este en el camino.
        bool Conducir(Vector3 destino, float umbral, float dt)
        {
            bool llego = IrA(destino, umbral, Marcha_, dt);
            var rumbo = destino - Yo.transform.position; rumbo.y = 0f;
            if (llego || rumbo.sqrMagnitude < 0.01f) return llego;
            rumbo.Normalize();
            var derecha = Vector3.Cross(Vector3.up, rumbo);
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
            {
                var e = todos[i];
                if (!Vivo_(e) || e.Team == Yo.Team) continue;
                var d = e.transform.position - Yo.transform.position; d.y = 0f;
                float delante = Vector3.Dot(d, rumbo), costado = Vector3.Dot(d, derecha);
                if (delante < -0.5f || delante > 3f || Mathf.Abs(costado) >= 1.9f) continue;
                e.transform.position += derecha * (costado >= 0f ? 1f : -1f) * 12f * dt;
                if (ObrasDeTropa.Buscar("atropello", Yo.Id) == null) ObrasDeTropa.Crear("atropello", Yo, e.transform.position, 0.5f, 1f);   // una marca, no una por cuadro
            }
            return false;
        }

        // El herido viaja sentado sobre la plataforma, delante del conductor.
        void Acomodar()
        {
            var p = Yo.transform.position + Yo.transform.forward * Trompa; p.y = alturaDelPasajero + 0.25f;
            pasajero.transform.SetPositionAndRotation(p, Yo.transform.rotation);
        }

        void Bajar()
        {
            if (montado && pasajero != null) { var p = pasajero.transform.position; p.y = alturaDelPasajero; pasajero.transform.position = p; }
            pasajero = null; montado = false; encendido = false;
        }
        public override void AlMorir() => Bajar();

        public override HechoDeArena Hecho() => new HechoVolante();
    }

    sealed class HechoVolante : HechoDeArena
    {
        Soldier herido, estorbo;
        Vector3 puesto, meta;
        float t, entrega = -1f;
        public override string Texto => "Trae a un herido desde 18 m hasta la retaguardia en menos de 8 s, apartando a un enemigo del camino";
        public override float Segundos => 9f;
        static float Plano(Vector3 a, Vector3 b) { a.y = b.y = 0f; return Vector3.Distance(a, b); }
        public override void Montar(Arena a)
        {
            herido = a.Aliado(0f, 18f);
            MontajeDeSanidad.Herir(herido, 30);
            estorbo = a.Enemigo(0.2f, 9f, 900);
            puesto = estorbo.transform.position; meta = a.P(0f, 0f);
        }
        public override void Paso(Arena a, float dt)
        {
            t += dt;
            if (entrega < 0f && a.Obras("evacuacion") > 0 && Plano(herido.transform.position, meta) <= 2.5f) entrega = t;
        }
        public override bool Cumplido(Arena a) => entrega >= 0f && entrega <= 8f && Plano(estorbo.transform.position, puesto) >= 1.5f && a.Sujeto.Health.IsAlive && herido.Health.IsAlive;
        public override string Detalle(Arena a) => $"entrega={entrega:0.0} aRetaguardia={Plano(herido.transform.position, meta):0.0} apartado={Plano(estorbo.transform.position, puesto):0.0}";
    }
}
