using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using SP.Actors;
using SP.Ai.Goap;
using SP.Combat;
using SP.Core;
using SP.Vida;

namespace SP.Vida.Tropa
{
    using H = HechosTropa;

    // Geometria que comparten los de reconocimiento: lineas libres y como rodear un muro (la malla del banco no los recorta).
    static class Terreno_Recon
    {
        static readonly RaycastHit[] golpes = new RaycastHit[16];
        public static readonly Vector3 Ojo = Vector3.up * 0.7f;

        // Primer obstaculo (ni soldado ni piso) entre a y b. radio 0 = linea de vista.
        public static Collider Estorbo(Vector3 a, Vector3 b, float radio)
        {
            var d = b - a; float m = d.magnitude;
            if (m < 0.3f) return null;
            int n = radio > 0f
                ? Physics.SphereCastNonAlloc(a, radio, d / m, golpes, m, ~0, QueryTriggerInteraction.Ignore)
                : Physics.RaycastNonAlloc(a, d / m, golpes, m - 0.2f, ~0, QueryTriggerInteraction.Ignore);
            Collider mejor = null; float cerca = float.MaxValue;
            for (int i = 0; i < n; i++)
            {
                var c = golpes[i].collider;
                if (golpes[i].distance >= cerca || c.bounds.max.y < a.y - 0.5f || c.GetComponentInParent<Soldier>() != null) continue;
                mejor = c; cerca = golpes[i].distance;
            }
            return mejor;
        }

        public static bool Libre(Vector3 a, Vector3 b, float radio = 0f) => Estorbo(a, b, radio) == null;

        // Punto hacia el que caminar para llegar a 'destino' rodeando la caja que estorba.
        public static Vector3 Rodeo(Vector3 desde, Vector3 destino)
        {
            destino.y = desde.y;
            var c = Estorbo(desde, destino, 0.45f);
            if (c == null) return destino;
            var b = c.bounds; Vector3 mejor = destino; float costo = float.MaxValue;
            for (int i = 0; i < 4; i++)
            {
                var e = new Vector3(b.center.x + ((i & 1) == 0 ? -1f : 1f) * (b.extents.x + 1.4f), desde.y, b.center.z + ((i & 2) == 0 ? -1f : 1f) * (b.extents.z + 1.4f));
                float d = (e - desde).magnitude;
                if (d < 0.8f || !Libre(desde, e, 0.4f)) continue;
                float n = d + (destino - e).magnitude + (Libre(e, destino, 0.45f) ? 0f : 8f);
                if (n < costo) { costo = n; mejor = e; }
            }
            return mejor;
        }
    }

    // ------------------------------------------------------------------ SOL-13: explorador
    [TipoDeTropa("recon-01")]
    public sealed class Soldado_Recon01 : SoldadoVida
    {
        static readonly AccionGoap[] acciones =
        {
            Acto("replegarse", 1f).Requiere(H.Desplegado).Produce(H.Desplegado, false).Produce(H.Hecho),
            Acto("leer huellas", 1f).Requiere(H.Enemigo).Requiere(H.Desplegado, false).Requiere(H.Listo, false).Produce(H.Listo),
            Acto("buscar angulo", 2f).Requiere(H.Enemigo).Requiere(H.Listo).Requiere(H.EnRango, false).Produce(H.EnRango),
            Acto("senalar", 1f).Requiere(H.Enemigo).Requiere(H.EnRango).Requiere(H.Desplegado, false).Produce(H.Hecho),
            Acto("volver con la escuadra", 4f).Requiere(H.Enemigo, false).Requiere(H.Desplegado, false).Produce(H.Hecho),
        };
        float leyendo, senalando, proximoAngulo;
        bool repliegue;
        Vector3 angulo, refugio;
        Soldier presa;

        public override EspecDeArma Especificacion => new EspecDeArma { Dano = 10, Rafaga = 1, Perdigones = 1, Cargador = 15, Cadencia = 0.4f, Dispersion = 2.5f, Velocidad = 1f, Recarga = 2f, Alcance = 30f };
        public override bool OcultaArmaDelJuego => true;
        public override WeaponKind[] ArmasDelJuego => new[] { WeaponKind.Rifle };

        // El enemigo sin marcar mas cercano: sabe que anda por ahi aunque todavia no lo haya visto.
        Soldier SinMarcar(out bool hayEnemigos)
        {
            var todos = ActorRegistry.All; Soldier mejor = null; float d0 = 60f; hayEnemigos = false;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (!Vivo_(s) || s.Team == Yo.Team) continue;
                float d = Distancia(s.transform.position);
                if (d > 60f) continue;
                hayEnemigos = true;
                if (ObrasDeTropa.Marcado(s) || d >= d0) continue;
                mejor = s; d0 = d;
            }
            return mejor;
        }

        bool ALaVista(Soldier s) => Distancia(s.transform.position) <= Ficha.Alcance && Terreno_Recon.Libre(Yo.transform.position + Terreno_Recon.Ojo, Centro(s));

        // Desde donde mirarlo: un punto alrededor de la presa con linea limpia y al que se llega sin chocar, el mas barato.
        Vector3 BuscarAngulo(Soldier s)
        {
            var mejor = s.transform.position; float costo = float.MaxValue;
            var amigo = AliadoCercano(60f);
            for (int i = 0; i < 32; i++)
            {
                float radio = i < 16 ? 9f : 14f;
                var c = s.transform.position + Quaternion.Euler(0f, (i % 16) * 22.5f, 0f) * new Vector3(0f, 0f, radio);
                c.y = Yo.transform.position.y;
                if (!Terreno_Recon.Libre(c + Terreno_Recon.Ojo, Centro(s))) continue;
                float n = Distancia(c) + (amigo != null ? (c - amigo.transform.position).magnitude * 0.4f : 0f);
                if (!Terreno_Recon.Libre(Yo.transform.position, c, 0.45f)) n += 15f;
                if (n < costo) { costo = n; mejor = c; }
            }
            return mejor;
        }

        protected override bool Decidir(float dt)
        {
            var blanco = SinMarcar(out bool hay);
            if (!hay) return false;
            ulong h = 0;
            if (repliegue) h |= H.Desplegado;
            if (blanco != null) h |= H.Enemigo;
            if (leyendo >= 3.4f) h |= H.Listo;
            if (blanco != null && ALaVista(blanco)) h |= H.EnRango;
            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0:   // ya lo canto: se despega hacia los suyos antes de seguir
                    Estado = "replegandose";
                    if (Ir(Terreno_Recon.Rodeo(Yo.transform.position, refugio), 0.6f, dt, true) || Distancia(refugio) < 0.8f) repliegue = false;
                    return true;
                case 1:
                    Estado = "leyendo_huellas"; Frenar(); Mirar(blanco.transform.position, dt); Propio();
                    leyendo += dt;
                    return true;
                case 2:
                    Estado = "rastreando"; senalando = 0f;
                    if (blanco != presa || Reloj >= proximoAngulo) { presa = blanco; proximoAngulo = Reloj + 2.5f; angulo = BuscarAngulo(blanco); }
                    Ir(Terreno_Recon.Rodeo(Yo.transform.position, angulo), 0.5f, dt, true);
                    return true;
                case 3:
                    Estado = "senalando"; Frenar(); Mirar(blanco.transform.position, dt); Animar(Clips.Atacar);
                    senalando += dt;
                    if (senalando >= Ficha.Aviso + 0.2f)
                    {
                        senalando = 0f;
                        ObrasDeTropa.Marcar(blanco, 1.3f, 15f);
                        InteligenciaDeEnemigos.Revelar(blanco.Id);
                        var o = ObrasDeTropa.Crear("marca_explorador", Yo, blanco.transform.position, 1f, 15f,
                            ObrasDeTropa.Bloque("Marca_Explorador", blanco.transform.position + Vector3.up * 1.5f, new Vector3(0.25f, 0.5f, 0.25f), Tinta.Amarillo));
                        var quien = blanco;
                        o.AlAvanzar = (obra, d) => { if (quien != null && obra.Objeto != null) obra.Objeto.transform.position = quien.transform.position + Vector3.up * 1.5f; };
                        var amigo = AliadoCercano(60f);
                        var hacia = (amigo != null ? amigo.transform.position : Yo.transform.position * 2f - blanco.transform.position) - Yo.transform.position;
                        hacia.y = 0f;
                        refugio = Yo.transform.position + Vector3.ClampMagnitude(hacia, 8f);
                        repliegue = true;
                    }
                    return true;
                case 4:
                {
                    var amigo = AliadoCercano(60f);
                    if (amigo != null && Distancia(amigo.transform.position) > 3.5f) { Estado = "volviendo"; Ir(Terreno_Recon.Rodeo(Yo.transform.position, amigo.transform.position), 0.5f, dt, true); }
                    else { Estado = "cubriendo_retaguardia"; Frenar(); }
                    return true;
                }
            }
            return false;
        }

        public override HechoDeArena Hecho() => new HechoRastro();
    }

    sealed class HechoRastro : HechoDeArena
    {
        Soldier a1, a2, amigo;
        bool visto1, visto2;
        public override string Texto => "Encuentra y marca a dos enemigos tapados y separados 30 m, sin disparar, y vuelve con la retaguardia";
        public override float Segundos => 24f;
        public override void Montar(Arena a)
        {
            amigo = a.Aliado(0f, -4f);
            a1 = a.Enemigo(-15f, 18f); a2 = a.Enemigo(15f, 18f);
            a.Muro(-15f, 14f, 9f, 2.6f, 0.5f); a.Muro(15f, 14f, 9f, 2.6f, 0.5f);
        }
        static bool LoVe(Arena a, Soldier e) => ObrasDeTropa.Marcado(e) && Terreno_Recon.Libre(a.Sujeto.transform.position + Terreno_Recon.Ojo, SoldadoVida.Centro(e));
        public override void Paso(Arena a, float dt)
        {
            if (!visto1 && LoVe(a, a1)) visto1 = true;
            if (!visto2 && LoVe(a, a2)) visto2 = true;
        }
        public override bool Cumplido(Arena a) => a.Sujeto.Health.IsAlive && visto1 && visto2 && a.Obras("marca_explorador") == 2
            && a.DistanciaDelSujeto(amigo.transform.position) < 5f && a.Conducta.Arma.Disparos == 0 && a.DanoDelSujeto() == 0;
        public override string Detalle(Arena a) => $"marcados={visto1}/{visto2} marcas={a.Obras("marca_explorador")} alAliado={a.DistanciaDelSujeto(amigo.transform.position):0.0} disparos={a.Conducta.Arma.Disparos}";
    }

    // ------------------------------------------------------------------ SOL-14: francotirador
    [TipoDeTropa("recon-02")]
    public sealed class Soldado_Recon02 : SoldadoVida
    {
        const float Corta = 12f, Minima = 30f;
        static readonly AccionGoap[] acciones =
        {
            Acto("escabullirse", 1f).Requiere(H.MuyCerca).Produce(H.MuyCerca, false),
            Acto("cambiar de nido", 1f).Requiere(H.MuyCerca, false).Requiere(H.Desplegado).Produce(H.Desplegado, false),
            Acto("acomodarse", 1f).Requiere(H.MuyCerca, false).Requiere(H.Desplegado, false).Requiere(H.Listo, false).Produce(H.Listo),
            Acto("esperar escondido", 3f).Requiere(H.Listo).Requiere(H.EnRango, false).Produce(H.Hecho),
            Acto("un tiro", 1f).Requiere(H.MuyCerca, false).Requiere(H.Desplegado, false).Requiere(H.Listo).Requiere(H.EnRango).Produce(H.Hecho),
        };
        bool mudanza, acomodado = true;
        float acomodando, quieto;
        Vector3 nido, antes;

        public override EspecDeArma Especificacion => new EspecDeArma { Dano = 220, Rafaga = 1, Perdigones = 1, Cargador = 5, Cadencia = 2.5f, Dispersion = 0.05f, Velocidad = 1.6f, Recarga = 4f, Alcance = 65f };
        public override bool OcultaArmaDelJuego => true;
        public override WeaponKind[] ArmasDelJuego => new[] { WeaponKind.Rifle };

        public bool Camuflado => quieto >= 2f;

        // Primero el que este lastimando a un aliado; si nadie, el mas lejano.
        Soldier Presa()
        {
            var todos = ActorRegistry.All; Soldier mejor = null; float nota = 0f;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (!Vivo_(s) || s.Team == Yo.Team) continue;
                float d = Distancia(s.transform.position);
                if (d < Minima || d > Ficha.Alcance + 5f || !Ve(Centro(s))) continue;
                float n = d;
                for (int j = 0; j < todos.Count; j++)
                {
                    var a = todos[j];
                    if (Vivo_(a) && a.Team == Yo.Team && a.Health.Current < a.Health.MaxHealth && a.Health.LastAttackerId == s.Id) { n += 1000f; break; }
                }
                if (n > nota) { nota = n; mejor = s; }
            }
            return mejor;
        }

        // Inmovil bajo la capa: mas alla de 12 m los que lo tienen por blanco casi no le aciertan.
        void Camuflarse()
        {
            var o = ObrasDeTropa.Buscar("camuflaje", Yo.Id) ?? ObrasDeTropa.Crear("camuflaje", Yo, Yo.transform.position, Corta, 0.3f);
            o.Pos = Yo.transform.position; o.Restante = 0.3f;
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (Vivo_(s) && s.Team != Yo.Team && s.Brain != null && s.Brain.GoapAmenaza() == Yo && Distancia(s.transform.position) > Corta)
                    ObrasDeTropa.PonerDispersion(s, 4f, 0.5f);
            }
        }

        protected override bool Decidir(float dt)
        {
            var cerca = Enemigo(Corta, 0f, false);
            var presa = Presa();
            if (cerca == null && presa == null && Enemigo(Ficha.Alcance + 5f, 0f, false) == null)
            {
                if (mudanza) { mudanza = false; Yo.Motor.SpeedMultiplier = 1f; }
                return false;
            }
            var p = Yo.transform.position;
            quieto = (p - antes).sqrMagnitude < 0.0009f ? quieto + dt : 0f;
            antes = p;
            if (Camuflado) Camuflarse();
            ulong h = 0;
            if (cerca != null) h |= H.MuyCerca;
            if (mudanza) h |= H.Desplegado;
            if (acomodado) h |= H.Listo;
            if (presa != null) h |= H.EnRango;
            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0: Estado = "escabullendose"; Yo.Motor.SpeedMultiplier = 1f; Ir(Lejos(cerca.transform.position, 10f), 0.5f, dt, true); return true;
                case 1:
                    // Agazapado y despacio (la postura la pone su porte: la del motor, sumada a la pose tendida, lo hundiria).
                    Estado = "reptando_a_otro_nido"; Yo.Motor.SpeedMultiplier = 0.55f;
                    if (Ir(nido, 0.6f, dt)) { Yo.Motor.SpeedMultiplier = 1f; mudanza = false; acomodado = false; acomodando = 0f; }
                    return true;
                case 2:   // en el nido nuevo: cuerpo a tierra, cerrojo y respiracion antes de volver a mirar
                    Estado = "acomodandose"; Frenar(); Propio();
                    if (presa != null) Mirar(presa.transform.position, dt);
                    acomodando += dt;
                    if (acomodando >= 3.8f) acomodado = true;
                    return true;
                case 3: Estado = "al_acecho"; Frenar(); Animar(Clips.Atacar); return true;
                case 4:
                    Estado = "apuntando"; Frenar();
                    if (Disparar(presa, dt))
                    {
                        var u = presa.transform.position - p; u.y = 0f;
                        var lado = Vector3.Cross(Vector3.up, u.normalized) * ((Arma.Disparos & 1) == 1 ? 6.5f : -6.5f);
                        nido = p + lado;
                        if (!Terreno_Recon.Libre(p, nido, 0.4f)) nido = p - lado;
                        mudanza = true;
                    }
                    return true;
            }
            return false;
        }

        public override HechoDeArena Hecho() => new HechoSigilo();
    }

    sealed class HechoSigilo : HechoDeArena
    {
        Soldier amigo, tirador, senuelo;
        ArmaDeTropa fusil;
        Vector3 nido;
        float distancia = -1f;
        public override string Texto => "Elimina de un solo tiro, a mas de 45 m, al que hostiga a un aliado (no al senuelo) y se muda 5 m";
        public override float Segundos => 18f;
        public override void Montar(Arena a)
        {
            amigo = a.Aliado(-7f, 9f, 400);
            tirador = a.Enemigo(3f, 55f);
            senuelo = a.Enemigo(-9f, 40f);
            var espec = EspecDeArma.Fusil; espec.Dano = 4; espec.Cadencia = 1f; espec.Dispersion = 0f; espec.Alcance = 70f;
            fusil = new ArmaDeTropa(tirador, espec);
        }
        public override void Paso(Arena a, float dt)
        {
            if (distancia < 0f && a.Conducta.Arma.Disparos > 0) { nido = a.Sujeto.transform.position; distancia = a.DistanciaDelSujeto(tirador.transform.position); }
            if (!tirador.Health.IsAlive) return;
            // Si sobrevive al primer tiro, se ensania con quien se lo hizo.
            var blanco = distancia >= 0f ? a.Sujeto : amigo;
            var boca = tirador.transform.position + Vector3.up * 0.5f + (blanco.transform.position - tirador.transform.position).normalized * 0.8f;
            fusil.Tick(dt);
            fusil.TryFire(boca, fusil.Apuntar(boca, SoldadoVida.Centro(blanco)));
        }
        float Corrido(Arena a) => distancia < 0f ? 0f : a.DistanciaDelSujeto(nido);
        public override bool Cumplido(Arena a) => a.Sujeto.Health.IsAlive && distancia >= 45f && !tirador.Health.IsAlive && tirador.Health.LastAttackerId == a.Sujeto.Id
            && a.Conducta.Arma.Disparos == 1 && a.DanoA(senuelo) == 0 && a.DanoA(amigo) > 0 && Corrido(a) >= 5f;
        public override string Detalle(Arena a) => $"tiroA={distancia:0.0} disparos={a.Conducta.Arma.Disparos} tirador={tirador.Health.Current} senuelo={a.DanoA(senuelo)} corrido={Corrido(a):0.0}";
    }

    // ------------------------------------------------------------------ SOL-15: observador con telemetro
    [TipoDeTropa("recon-03")]
    public sealed class Soldado_Recon03 : SoldadoVida
    {
        static readonly AccionGoap[] acciones =
        {
            Acto("salir de encima", 1f).Requiere(H.MuyCerca).Produce(H.MuyCerca, false),
            Acto("ir detras de la linea", 1f).Requiere(H.MuyCerca, false).Requiere(H.EnPuesto, false).Produce(H.EnPuesto),
            Acto("medir y cantar", 1f).Requiere(H.MuyCerca, false).Requiere(H.EnPuesto).Requiere(H.Observado).Produce(H.Hecho),
            Acto("vigilar", 4f).Requiere(H.EnPuesto).Requiere(H.Observado, false).Produce(H.Hecho),
        };
        readonly Dictionary<int, (Soldier blanco, float hasta)> tiros = new Dictionary<int, (Soldier, float)>(16);
        IDisposable escucha;
        float midiendo;
        Soldier medido;

        public override EspecDeArma Especificacion => new EspecDeArma { Dano = 6, Rafaga = 3, Perdigones = 1, Cargador = 24, Cadencia = 0.6f, Dispersion = 5f, Velocidad = 0.8f, Recarga = 2.5f, Alcance = 14f };
        public override bool OcultaArmaDelJuego => true;
        public override WeaponKind[] ArmasDelJuego => new[] { WeaponKind.Pistol };

        protected override void Iniciar() => escucha = EventBus.Instance.Subscribe<DamageTakenEvent>(Anotar);

        // Quien le esta pegando a quien, entre los suyos.
        void Anotar(DamageTakenEvent e)
        {
            if (Yo == null || Vivo == null || Vivo.Conducta != this) { escucha?.Dispose(); return; }
            var quien = ActorRegistry.FindById(e.AttackerId);
            if (quien == null || quien == Yo || quien.Team != Yo.Team) return;
            var blanco = ActorRegistry.FindById(e.TargetId);
            if (blanco != null && blanco.Team != Yo.Team) tiros[e.AttackerId] = (blanco, Reloj + 3f);
        }

        public override void AlMorir() { escucha?.Dispose(); escucha = null; }

        // El enemigo al que mas aliados le estan tirando.
        Soldier MasCombatido()
        {
            var todos = ActorRegistry.All; Soldier mejor = null; int n0 = 0;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (!Vivo_(s) || s.Team == Yo.Team || Distancia(s.transform.position) > Ficha.Alcance) continue;
                int n = 0;
                for (int j = 0; j < todos.Count; j++)
                    if (todos[j] != null && tiros.TryGetValue(todos[j].Id, out var t) && t.hasta > Reloj && t.blanco == s) n++;
                if (n > n0) { n0 = n; mejor = s; }
            }
            return mejor;
        }

        // Puesto: 2 m por detras del aliado mas retrasado, sobre el eje que va de la escuadra al enemigo.
        bool Puesto(Soldier enemigo, out Vector3 puesto)
        {
            var todos = ActorRegistry.All; var centro = Vector3.zero; int n = 0;
            puesto = Yo.transform.position;
            for (int i = 0; i < todos.Count; i++)
                if (Vivo_(todos[i]) && todos[i] != Yo && todos[i].Team == Yo.Team && Distancia(todos[i].transform.position) < 30f) { centro += todos[i].transform.position; n++; }
            if (n == 0) return true;
            centro /= n;
            var eje = enemigo.transform.position - centro; eje.y = 0f; eje.Normalize();
            float fondo = 0f;
            for (int i = 0; i < todos.Count; i++)
                if (Vivo_(todos[i]) && todos[i] != Yo && todos[i].Team == Yo.Team && Distancia(todos[i].transform.position) < 30f)
                    fondo = Mathf.Min(fondo, Vector3.Dot(todos[i].transform.position - centro, eje));
            puesto = centro + eje * (fondo - 2f); puesto.y = Yo.transform.position.y;
            return Vector3.Dot(Yo.transform.position - centro, eje) <= fondo - 1f;
        }

        protected override bool Decidir(float dt)
        {
            var cerca = Enemigo(8f);
            var objetivo = MasCombatido();
            var rumbo = objetivo != null ? objetivo : Enemigo(Ficha.Alcance, 0f, false);
            if (rumbo == null) return false;
            if (objetivo != medido) { medido = objetivo; midiendo = 0f; }
            bool atras = Puesto(rumbo, out var puesto);
            ulong h = 0;
            if (cerca != null) h |= H.MuyCerca;
            if (atras) h |= H.EnPuesto;
            if (objetivo != null) h |= H.Observado;
            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0:
                    Estado = "a_la_defensiva"; midiendo = 0f;
                    if (Distancia(cerca.transform.position) < 4f) Disparar(cerca, dt);
                    else Ir(Lejos(cerca.transform.position, 8f), 0.5f, dt, true);
                    return true;
                case 1: Estado = "retrasandose"; midiendo = 0f; Ir(puesto, 0.5f, dt, true); return true;
                case 2:
                    Estado = "midiendo"; Frenar(); Mirar(objetivo.transform.position, dt); Propio();
                    midiendo += dt;
                    if (midiendo >= 1.5f) Corregir(objetivo);
                    return true;
                case 3: Estado = "vigilando"; Frenar(); Mirar(rumbo.transform.position, dt); midiendo = 0f; return true;
            }
            return false;
        }

        void Corregir(Soldier objetivo)
        {
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (Vivo_(s) && Distancia(s.transform.position) <= 15f && tiros.TryGetValue(s.Id, out var t) && t.hasta > Reloj && t.blanco == objetivo)
                    ObrasDeTropa.PonerDispersion(s, 0.6f, 1.2f);
            }
            var o = ObrasDeTropa.Buscar("medicion", Yo.Id);
            if (o == null)
                o = ObrasDeTropa.Crear("medicion", Yo, objetivo.transform.position, 1f, 1.2f,
                    ObrasDeTropa.Bloque("Marca_Telemetro", objetivo.transform.position + Vector3.up * 1.5f, new Vector3(0.9f, 0.08f, 0.08f), Tinta.Celeste));
            o.Pos = objetivo.transform.position; o.Restante = 1.2f;
            if (o.Objeto != null) o.Objeto.transform.position = o.Pos + Vector3.up * 1.5f;
        }

        public override HechoDeArena Hecho() => new HechoParalaje();
    }

    sealed class HechoParalaje : HechoDeArena
    {
        Soldier a1, a2, a3, e1, e2;
        float sostenido;
        public override string Texto => "Se pone detras de la linea y, sin disparar, corrige a los dos aliados que tiran al mismo enemigo y no al tercero";
        public override float Segundos => 12f;
        public override void Montar(Arena a)
        {
            a1 = a.Aliado(-4f, -4f); a2 = a.Aliado(0f, -3f); a3 = a.Aliado(4f, -4f);
            e1 = a.Enemigo(-3f, 26f, 900); e2 = a.Enemigo(6f, 26f, 900);
            a.Disparale(a1, e1, 2, 0.8f); a.Disparale(a2, e1, 2, 1f); a.Disparale(a3, e2, 2, 0.9f);
        }
        static bool Corregidos(Soldier x, Soldier y, Soldier z) => ObrasDeTropa.FactorDeDispersion(x) <= 0.65f && ObrasDeTropa.FactorDeDispersion(y) <= 0.65f
            && Mathf.Abs(ObrasDeTropa.FactorDeDispersion(z) - 1f) < 0.01f;
        public override void Paso(Arena a, float dt)
        {
            bool atras = a.Sujeto.transform.position.z <= Mathf.Min(a1.transform.position.z, a3.transform.position.z);
            sostenido = atras && Corregidos(a1, a2, a3) ? sostenido + dt : 0f;
        }
        public override bool Cumplido(Arena a) => a.Sujeto.Health.IsAlive && sostenido >= 1f && a.Conducta.Arma.Disparos == 0;
        public override string Detalle(Arena a) => $"disp={ObrasDeTropa.FactorDeDispersion(a1):0.00}/{ObrasDeTropa.FactorDeDispersion(a2):0.00}/{ObrasDeTropa.FactorDeDispersion(a3):0.00} sostenido={sostenido:0.0} z={a.Sujeto.transform.position.z - a.Origen.z:0.0}";
    }

    // ------------------------------------------------------------------ SOL-16: comando nocturno
    [TipoDeTropa("recon-04")]
    public sealed class Soldado_Recon04 : SoldadoVida
    {
        const float Rodeo = 19f, Espalda = 130f;
        static readonly AccionGoap[] acciones =
        {
            Acto("zafar", 1f).Requiere(H.BajoFuego).Requiere(H.MuyCerca).Produce(H.MuyCerca, false),
            Acto("rodear", 3f).Requiere(H.EnPuesto, false).Produce(H.EnPuesto),
            Acto("arrimarse por detras", 2f).Requiere(H.EnPuesto).Requiere(H.EnRango, false).Produce(H.EnRango),
            Acto("virote", 1f).Requiere(H.EnPuesto).Requiere(H.EnRango).Requiere(H.Listo).Produce(H.Hecho),
            Acto("tensar", 1f).Requiere(H.EnPuesto).Requiere(H.Listo, false).Produce(H.Listo),
        };
        Soldier presa;
        float lado, apuntando, tensando = 2.4f;

        public override EspecDeArma Especificacion => new EspecDeArma { Dano = 220, Rafaga = 1, Perdigones = 1, Cargador = 1, Cadencia = 1f, Velocidad = 0.25f, Recarga = 2.4f, Alcance = 14f };
        public override bool OcultaArmaDelJuego => true;
        public override WeaponKind[] ArmasDelJuego => new[] { WeaponKind.Pistol };

        // El que mas atras queda respecto de hacia donde miran todos: nadie le cuida la espalda.
        Soldier Rezagado()
        {
            var todos = ActorRegistry.All; var centro = Vector3.zero; var frente = Vector3.zero; int n = 0;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (!Vivo_(s) || s.Team == Yo.Team || Distancia(s.transform.position) > 45f) continue;
                centro += s.transform.position; frente += s.transform.forward; n++;
            }
            if (n == 0) return null;
            centro /= n; Soldier mejor = null; float nota = float.MinValue;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (!Vivo_(s) || s.Team == Yo.Team || Distancia(s.transform.position) > 45f) continue;
                float v = -Vector3.Dot(s.transform.position - centro, frente.normalized);
                if (v > nota) { nota = v; mejor = s; }
            }
            return mejor;
        }

        // Angulo (con signo) desde donde mira la presa hasta donde esta el comando: 180 = a su espalda.
        float Angulo(Soldier s)
        {
            var d = Yo.transform.position - s.transform.position; d.y = 0f;
            var f = s.transform.forward; f.y = 0f;
            return Vector3.SignedAngle(f, d, Vector3.up);
        }

        Vector3 Punto(Soldier s, float grados, float radio)
        {
            var p = s.transform.position + Quaternion.Euler(0f, grados, 0f) * s.transform.forward * radio;
            p.y = Yo.transform.position.y;
            return p;
        }

        // Por que lado dar la vuelta: el que queda mas lejos de los otros.
        float ElegirLado(Soldier s)
        {
            float a = 1f, da = 0f, db = 0f;
            var todos = ActorRegistry.All; da = db = 999f;
            var p = Punto(s, 90f, Rodeo); var q = Punto(s, -90f, Rodeo);
            for (int i = 0; i < todos.Count; i++)
            {
                var o = todos[i];
                if (o == s || !Vivo_(o) || o.Team == Yo.Team) continue;
                da = Mathf.Min(da, (o.transform.position - p).magnitude); db = Mathf.Min(db, (o.transform.position - q).magnitude);
            }
            return db > da ? -a : a;
        }

        protected override bool Decidir(float dt)
        {
            var nuevo = Rezagado();
            if (nuevo == null) return false;
            if (nuevo != presa && (presa == null || !Vivo_(presa))) { presa = nuevo; lado = ElegirLado(presa); apuntando = 0f; }
            float ang = Angulo(presa), d = Distancia(presa.transform.position);
            ulong h = 0;
            if (Mathf.Abs(ang) >= Espalda) h |= H.EnPuesto;
            if (d <= Ficha.Alcance - 4f) h |= H.EnRango;
            if (tensando >= 2.4f) h |= H.Listo;
            if (BajoFuego) h |= H.BajoFuego;
            var cerca = Enemigo(10f, 0f, false);
            if (cerca != null) h |= H.MuyCerca;
            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0: Estado = "zafando"; apuntando = 0f; Ir(Lejos(cerca.transform.position, 12f), 0.5f, dt, true); return true;
                case 1:
                {
                    Estado = "rodeando"; apuntando = 0f;
                    float sentido = Mathf.Abs(ang) > 60f ? Mathf.Sign(ang) : lado;
                    Ir(Punto(presa, sentido * Mathf.Min(150f, Mathf.Abs(ang) + 30f), Rodeo), 0.5f, dt, true);
                    return true;
                }
                case 2: Estado = "acercandose_por_la_espalda"; apuntando = 0f; Ir(Punto(presa, 180f, 6f), 0.5f, dt); return true;
                case 3:
                    Estado = "apuntando"; Frenar(); Mirar(presa.transform.position, dt); Animar(Clips.Atacar);
                    apuntando += dt;
                    var plano = presa.transform.position - Yo.transform.position; plano.y = 0f;
                    if (apuntando >= Ficha.Aviso + 0.1f && Vector3.Angle(Yo.transform.forward, plano) < 10f && Ve(Centro(presa)))
                    {
                        Soltar(presa);
                        apuntando = 0f; tensando = 0f;
                    }
                    return true;
                case 4: Estado = "tensando"; Frenar(); Propio(); tensando += dt; return true;
            }
            return false;
        }

        // Virote mudo: no publica disparo (nadie mas se entera); hiere recien cuando llega.
        void Soltar(Soldier blanco)
        {
            var desde = Boca;
            var objeto = ObrasDeTropa.Bloque("Virote", desde, new Vector3(0.05f, 0.05f, 0.6f), Tinta.Negro);
            objeto.transform.rotation = Quaternion.LookRotation(Centro(blanco) - desde);
            var o = ObrasDeTropa.Crear("virote", Yo, desde, 0.3f, 3f, objeto);
            int quien = Yo.Id;
            o.AlAvanzar = (obra, d) =>
            {
                if (obra.Usos > 0 || blanco == null || !blanco.Health.IsAlive) return;
                var falta = Centro(blanco) - obra.Pos;
                float paso = 45f * d;
                if (falta.magnitude <= paso + 0.25f)
                {
                    obra.Usos = 1; obra.Restante = Mathf.Min(obra.Restante, 1f);
                    obra.Pos = Centro(blanco);
                    blanco.Health.TakeDamage(Especificacion.Dano, quien);
                }
                else obra.Pos += falta.normalized * paso;
                if (obra.Objeto != null) obra.Objeto.transform.position = obra.Pos;
            };
        }

        public override HechoDeArena Hecho() => new HechoLechuza();
    }

    sealed class HechoLechuza : HechoDeArena
    {
        const float Vista = 15f;
        Soldier delante, trasero;
        bool visto, porLaEspalda;
        float desde = -1f, proximoGolpe;
        public override string Texto => "Rodea por fuera de su vista y mata de un virote, por la espalda, al centinela trasero; el otro no lo ve";
        public override float Segundos => 24f;
        public override void Montar(Arena a)
        {
            delante = a.Enemigo(-3f, 16f); trasero = a.Enemigo(1.5f, 20f);
        }
        static float Angulo(Arena a, Soldier s)
        {
            var d = a.Sujeto.transform.position - s.transform.position; d.y = 0f;
            return Vector3.Angle(s.transform.forward, d);
        }
        public override void Paso(Arena a, float dt)
        {
            proximoGolpe -= dt;
            foreach (var e in a.Enemigos)
            {
                if (!e.Health.IsAlive || a.DistanciaDelSujeto(e.transform.position) > Vista || Angulo(a, e) > 60f) continue;
                visto = true;
                if (proximoGolpe <= 0f) { proximoGolpe = 0.5f; a.Sujeto.Health.TakeDamage(12, e.Id); }
            }
            if (desde < 0f && !trasero.Health.IsAlive)
            {
                desde = a.DistanciaDelSujeto(trasero.transform.position);
                porLaEspalda = Angulo(a, trasero) >= 120f && trasero.Health.LastAttackerId == a.Sujeto.Id;
            }
        }
        public override bool Cumplido(Arena a) => a.Sujeto.Health.IsAlive && !visto && porLaEspalda && desde <= 14f && delante.Health.IsAlive && a.DanoA(delante) == 0;
        public override string Detalle(Arena a) => $"visto={visto} espalda={porLaEspalda} desde={desde:0.0} trasero={trasero.Health.Current} delante={delante.Health.Current}";
    }

    // ------------------------------------------------------------------ SOL-17: paracaidista
    [TipoDeTropa("recon-05")]
    public sealed class Soldado_Recon05 : SoldadoVida
    {
        const float Altura = 9f, Bajada = 2.62f, Rodada = 3.45f;
        static readonly AccionGoap[] acciones =
        {
            Acto("esperar el momento", 1f).Requiere(H.Desplegado, false).Requiere(H.Listo, false).Produce(H.Listo),
            Acto("saltar", 1f).Requiere(H.Desplegado, false).Requiere(H.Listo).Produce(H.Desplegado),
            Acto("acercarse", 2f).Requiere(H.Desplegado).Requiere(H.EnRango, false).Produce(H.EnRango),
            Acto("vaciar el cargador", 1f).Requiere(H.Desplegado).Requiere(H.EnRango).Requiere(H.ConCarga).Produce(H.Hecho),
            Acto("replegarse", 1f).Requiere(H.Desplegado).Requiere(H.ConCarga, false).Produce(H.Hecho),
        };
        float esperando, saltoDesde = -99f;
        bool salto;

        // Un solo cargador: despues se repliega.
        public override EspecDeArma Especificacion => new EspecDeArma { Dano = 9, Rafaga = 4, Perdigones = 1, Cargador = 32, Cadencia = 0.45f, Dispersion = 3f, Velocidad = 0.9f, Recarga = 999f, Alcance = 20f };
        public override bool OcultaArmaDelJuego => true;
        public override WeaponKind[] ArmasDelJuego => new[] { WeaponKind.Rifle, WeaponKind.Pistol };

        public bool EnElAire => ObrasDeTropa.Buscar("salto", Yo.Id) != null;

        // Sitio libre a 4 m de la presa, empezando justo a su espalda.
        bool Aterrizaje(Soldier s, out Vector3 sitio)
        {
            for (int i = 0; i < 7; i++)
            {
                float giro = ((i + 1) / 2) * 40f * ((i & 1) == 0 ? 1f : -1f);
                sitio = s.transform.position - Quaternion.Euler(0f, giro, 0f) * s.transform.forward * 4f;
                sitio.y = Yo.transform.position.y;
                var piso = sitio + Vector3.down * SoldierMotor.PivoteSobrePiso;
                if (NavMesh.SamplePosition(piso, out var h, 0.6f, NavMesh.AllAreas) && !Physics.CheckSphere(sitio + Vector3.up * 0.1f, 0.5f, ~0, QueryTriggerInteraction.Ignore)) return true;
            }
            sitio = default;
            return false;
        }

        void Saltar(Soldier presa, Vector3 sitio)
        {
            salto = true; saltoDesde = Reloj;
            Frenar(); Agacharse(false);
            var mira = presa.transform.position - sitio; mira.y = 0f;
            float piso = sitio.y;
            Yo.transform.SetPositionAndRotation(new Vector3(sitio.x, piso + Altura, sitio.z), Quaternion.LookRotation(mira));
            var o = ObrasDeTropa.Crear("salto", Yo, sitio, 1f, Bajada);
            var yo = Yo;
            o.AlAvanzar = (obra, d) =>
            {
                if (yo == null) return;
                var p = yo.transform.position;
                p.y = !yo.Health.IsAlive || obra.Restante <= 0f ? piso : piso + Altura * (obra.Restante / Bajada);
                yo.transform.position = p;
            };
        }

        protected override bool Decidir(float dt)
        {
            if (EnElAire || Reloj - saltoDesde < Rodada)
            {
                Estado = EnElAire ? "cayendo" : "rodando"; Frenar(); Propio();
                return true;
            }
            var blanco = Enemigo(45f, 0f, false);
            if (blanco == null) { esperando = 0f; return false; }
            ulong h = 0;
            if (salto) h |= H.Desplegado;
            if (esperando >= 0.4f) h |= H.Listo;
            if (Distancia(blanco.transform.position) <= Ficha.Alcance && Ve(Centro(blanco))) h |= H.EnRango;
            if (Arma.Balas > 0) h |= H.ConCarga;
            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0: Estado = "esperando"; Frenar(); Mirar(blanco.transform.position, dt); esperando += dt; return true;
                case 1:
                    // Sin donde caer pelea a pie.
                    if (Aterrizaje(blanco, out var sitio)) Saltar(blanco, sitio);
                    else salto = true;
                    Estado = "saltando";
                    return true;
                case 2: Estado = "avanzando"; Ir(blanco.transform.position, Ficha.Alcance * 0.7f, dt, true); return true;
                case 3: Estado = "vaciando"; Frenar(); Disparar(blanco, dt); return true;
                case 4: Estado = "replegandose"; Ir(Lejos(blanco.transform.position, 8f), 0.6f, dt, true); return true;
            }
            return false;
        }

        public override HechoDeArena Hecho() => new HechoCaida();
    }

    sealed class HechoCaida : HechoDeArena
    {
        Soldier enemigo;
        float altura, reloj, cuando = -1f;
        bool detras;
        public override string Texto => "Salta a mas de 6 m, cae del otro lado de un muro sin abertura y le pega por la espalda antes de 8 s";
        public override float Segundos => 8f;
        public override void Montar(Arena a) { a.Muro(0f, 10f, 80f, 3.5f, 0.5f); enemigo = a.Enemigo(0f, 17f, 900); }
        public override void Paso(Arena a, float dt)
        {
            altura = Mathf.Max(altura, a.Sujeto.transform.position.y - a.Origen.y - Arena.Pivote);
            reloj += dt;   // no a.T: en Play la arena ya viene andando desde antes del hecho
            if (cuando >= 0f || a.DanoA(enemigo) < 30) return;
            cuando = reloj;
            detras = a.Sujeto.transform.position.z - a.Origen.z > 10f && Vector3.Dot(a.Sujeto.transform.position - enemigo.transform.position, enemigo.transform.forward) < 0f;
        }
        public override bool Cumplido(Arena a) => a.Sujeto.Health.IsAlive && altura > 6f && detras && cuando >= 0f && cuando < 8f && a.DanoDelSujeto() >= 30;
        public override string Detalle(Arena a) => $"altura={altura:0.0} detras={detras} dano={a.DanoA(enemigo)} a={cuando:0.0}s";
    }

    // ------------------------------------------------------------------ SOL-18: buzo tactico
    [TipoDeTropa("recon-06")]
    public sealed class Soldado_Recon06 : SoldadoVida
    {
        static readonly AccionGoap[] acciones =
        {
            Acto("meterse al agua", 2f).Requiere(H.Desplegado).Requiere(H.EnPuesto, false).Produce(H.EnPuesto),
            Acto("sumergirse", 2f).Requiere(H.EnPuesto).Requiere(H.EnRango, false).Produce(H.Hecho),
            Acto("emerger y arponear", 1f).Requiere(H.EnPuesto).Requiere(H.EnRango).Produce(H.Hecho),
            Acto("defenderse en seco", 5f).Requiere(H.Desplegado, false).Produce(H.Hecho),
        };
        Soldier arponeado;
        int vidaAlTirar;
        float esperandoImpacto;
        bool frenadoPorTierra;

        public override EspecDeArma Especificacion => new EspecDeArma { Dano = 130, Rafaga = 1, Perdigones = 1, Cargador = 1, Cadencia = 1f, Velocidad = 0.25f, Recarga = 3.5f, Alcance = 12f };
        public override bool OcultaArmaDelJuego => true;
        public override WeaponKind[] ArmasDelJuego => new[] { WeaponKind.Pistol };

        Obra Charco()
        {
            Obra mejor = null; float d0 = 40f;
            for (int i = 0; i < ObrasDeTropa.Todas.Count; i++)
            {
                var o = ObrasDeTropa.Todas[i];
                if (o.Tipo != "agua") continue;
                float d = Distancia(o.Pos);
                if (d < d0) { d0 = d; mejor = o; }
            }
            return mejor;
        }

        // Bajo el agua nadie le acierta: a los que lo tienen por blanco se les dispara la dispersion.
        void Sumergido()
        {
            var o = ObrasDeTropa.Buscar("sumergido", Yo.Id) ?? ObrasDeTropa.Crear("sumergido", Yo, Yo.transform.position, 1f, 0.3f);
            o.Pos = Yo.transform.position; o.Restante = 0.3f;
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (Vivo_(s) && s.Team != Yo.Team && s.Brain != null && s.Brain.GoapAmenaza() == Yo) ObrasDeTropa.PonerDispersion(s, 6f, 0.5f);
            }
        }

        // El cable del arpon tira del herido hacia el agua.
        void Arrastrar(Soldier presa, Vector3 agua)
        {
            var cable = ObrasDeTropa.Bloque("Cable_Arpon", Yo.transform.position, new Vector3(0.04f, 0.04f, 1f), Tinta.GrisOscuro);
            var o = ObrasDeTropa.Crear("arrastre", Yo, presa.transform.position, 0.5f, 0.7f, cable);
            var yo = Yo;
            o.AlAvanzar = (obra, d) =>
            {
                if (presa == null || yo == null) return;
                var p = presa.transform.position;
                var u = agua - p; u.y = 0f;
                if (u.magnitude > 1f) presa.transform.position = p + u.normalized * Mathf.Min(6f * d, u.magnitude - 1f);
                obra.Pos = presa.transform.position;
                if (obra.Objeto == null) return;
                var largo = presa.transform.position - yo.transform.position;
                obra.Objeto.transform.position = yo.transform.position + largo * 0.5f + Vector3.up * 0.3f;
                if (largo.sqrMagnitude > 0.01f) obra.Objeto.transform.rotation = Quaternion.LookRotation(largo);
                obra.Objeto.transform.localScale = new Vector3(1f, 1f, largo.magnitude);
            };
        }

        protected override bool Decidir(float dt)
        {
            var charco = Charco();
            if (esperandoImpacto > 0f)
            {
                esperandoImpacto -= dt;
                if (arponeado != null && arponeado.Health.Current < vidaAlTirar && arponeado.Health.LastAttackerId == Yo.Id)
                {
                    if (charco != null) Arrastrar(arponeado, charco.Pos);
                    esperandoImpacto = 0f;
                }
            }
            var blanco = Enemigo(30f);
            if (blanco == null)
            {
                if (frenadoPorTierra) { frenadoPorTierra = false; Yo.Motor.SpeedMultiplier = 1f; Agacharse(false); }
                return false;
            }
            bool mojado = charco != null && Distancia(charco.Pos) <= charco.Radio * 0.3f;
            Yo.Motor.SpeedMultiplier = mojado ? 1f : 0.75f;   // torpe en tierra
            frenadoPorTierra = true;
            ulong h = 0;
            if (charco != null) h |= H.Desplegado;
            if (mojado) h |= H.EnPuesto;
            float d = Distancia(blanco.transform.position);
            if (d <= 11f) h |= H.EnRango;
            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0: Estado = "yendo_al_agua"; Agacharse(false); Ir(charco.Pos, 0.3f, dt); return true;
                case 1: Estado = "sumergido"; Frenar(); Agacharse(true); Mirar(blanco.transform.position, dt); Sumergido(); return true;
                case 2:
                    Frenar(); Mirar(blanco.transform.position, dt);
                    // Para salir del agua se endereza: el clip ya trae sus propias cuclillas.
                    if (d > 8.5f) { Estado = "emergiendo"; Agacharse(false); Propio(); return true; }
                    Agacharse(true);
                    Estado = "arponeando";
                    if (Arma.Recargando) { Animar(Clips.Quieto); Sumergido(); return true; }
                    Tirar(blanco, dt);
                    return true;
                case 3:
                    Estado = "en_seco"; Frenar();
                    if (d <= Ficha.Alcance) Tirar(blanco, dt); else Mirar(blanco.transform.position, dt);
                    return true;
            }
            return false;
        }

        void Tirar(Soldier blanco, float dt)
        {
            int vida = blanco.Health.Current;
            if (!Disparar(blanco, dt)) return;
            arponeado = blanco; vidaAlTirar = vida; esperandoImpacto = 1f;
        }

        public override HechoDeArena Hecho() => new HechoMedusa();
    }

    sealed class HechoMedusa : HechoDeArena
    {
        Soldier enemigo;
        Obra agua;
        ArmaDeTropa fusil;
        float alTirar = -1f, arrastrado;
        bool desdeElAgua;
        public override string Texto => "Desde un charco arponea al que pasa a 7 m y lo arrastra 2,5 m o mas hacia el agua";
        public override float Segundos => 16f;
        public override void Montar(Arena a)
        {
            var centro = a.P(0f, 6f);
            var charco = ObrasDeTropa.Bloque("Charco", a.P(0f, 6f, 0.04f), new Vector3(5f, 0.08f, 5f), Tinta.Azul);
            charco.transform.SetParent(a.Raiz, true);
            agua = ObrasDeTropa.Crear("agua", null, centro, 2.5f, 600f);
            enemigo = a.Enemigo(-12f, 13f);
            a.Caminar(enemigo, 12f, 13f, 1.5f);
            var espec = EspecDeArma.Fusil; espec.Dano = 5; espec.Cadencia = 0.8f; espec.Dispersion = 0f;
            fusil = new ArmaDeTropa(enemigo, espec);
        }
        float AlAgua() { var d = enemigo.transform.position - agua.Pos; d.y = 0f; return d.magnitude; }
        bool Mojado(Arena a) => a.DistanciaDelSujeto(agua.Pos) <= agua.Radio;
        public override void Paso(Arena a, float dt)
        {
            if (enemigo.Health.IsAlive && !Mojado(a) && a.DistanciaDelSujeto(enemigo.transform.position) < 25f)
            {
                var boca = enemigo.transform.position + Vector3.up * 0.5f + (a.Sujeto.transform.position - enemigo.transform.position).normalized * 0.8f;
                fusil.Tick(dt);
                fusil.TryFire(boca, fusil.Apuntar(boca, SoldadoVida.Centro(a.Sujeto)));
            }
            if (alTirar < 0f && a.Conducta.Arma.Disparos > 0)
            {
                alTirar = AlAgua();
                desdeElAgua = Mojado(a) && a.DistanciaDelSujeto(enemigo.transform.position) > 4f;
            }
            if (alTirar >= 0f && a.DanoA(enemigo) >= 100) arrastrado = Mathf.Max(arrastrado, alTirar - AlAgua());
        }
        public override bool Cumplido(Arena a) => a.Sujeto.Health.IsAlive && desdeElAgua && a.DanoDelSujeto() >= 100 && arrastrado >= 2.5f;
        public override string Detalle(Arena a) => $"desdeElAgua={desdeElAgua} dano={a.DanoA(enemigo)} alTirar={alTirar:0.0} arrastrado={arrastrado:0.0}";
    }
}
