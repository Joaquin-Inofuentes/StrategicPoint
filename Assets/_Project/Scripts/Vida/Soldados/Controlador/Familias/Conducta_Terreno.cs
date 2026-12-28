using UnityEngine;
using SP.Actors;
using SP.Ai.Goap;
using SP.Combat;
using SP.Core;
using SP.Vida;

namespace SP.Vida.Tropa
{
    using H = HechosTropa;

    // Lo comun de la familia terreno: nadie lleva el arma del juego a la vista y cada uno se mueve a su velocidad.
    public abstract class SoldadoDeTerreno : SoldadoVida
    {
        public override bool OcultaArmaDelJuego => true;
        public override WeaponKind[] ArmasDelJuego => new[] { WeaponKind.Pistol };

        // Un paso en la direccion 'u' a 'metrosPorSegundo' (el motor del juego camina a una sola velocidad).
        protected void Empujar(Vector3 u, float metrosPorSegundo, float dt)
        {
            var motor = Yo.Motor;
            motor.Retenido = false;
            motor.SetRunning(false);
            float antes = motor.SpeedMultiplier, base_ = motor.MoveSpeed;
            if (base_ > 0.01f) motor.SpeedMultiplier = antes * metrosPorSegundo / base_;
            motor.Move(u, dt);
            motor.SpeedMultiplier = antes;
        }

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

        // El cerebro separa a los companeros a menos de 3,2 m justo despues de decidir: se retiene solo durante ese paso
        // (las obras corren despues de los cerebros y lo sueltan).
        Obra freno;
        protected void Sujetar()
        {
            var motor = Yo.Motor;
            motor.Retenido = true;
            if (freno != null && !freno.Terminada) { freno.Restante = 1f; return; }
            freno = ObrasDeTropa.Crear("freno_terreno", Yo, Yo.transform.position, 0f, 1f);
            freno.AlAvanzar = (o, paso) => motor.Retenido = false;
            freno.AlTerminar = o => { if (motor != null) motor.Retenido = false; };
        }

        protected static Vector3 Plano(Vector3 v) { v.y = 0f; return v; }

        // Centro de los enemigos vivos a menos de 'radio'. Devuelve cuantos son.
        protected int Grupo(float radio, out Vector3 centro)
        {
            var todos = ActorRegistry.All; int n = 0; var suma = Vector3.zero;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (!Vivo_(s) || s.Team == Yo.Team || Distancia(s.transform.position) > radio) continue;
                suma += s.transform.position; n++;
            }
            centro = n > 0 ? suma / n : Yo.transform.position;
            return n;
        }

        static readonly Collider[] cerca = new Collider[64];

        // La pared mas cercana: algo solido (ni soldado ni el piso) cuyo borde queda entre 'bajo' y 'alto' metros sobre los pies.
        protected Collider Pared(float radio, float bajo, float alto)
        {
            var p = Yo.transform.position;
            float pies = p.y - SoldierMotor.PivoteSobrePiso;
            int n = Physics.OverlapSphereNonAlloc(p, radio, cerca, ~0, QueryTriggerInteraction.Ignore);
            Collider mejor = null; float d0 = float.MaxValue;
            for (int i = 0; i < n; i++)
            {
                var c = cerca[i];
                var b = c.bounds;
                float h = b.max.y - pies;
                if (h < bajo || h > alto || b.size.x > 30f || b.size.z > 30f || c.name.StartsWith("Camello")) continue;
                if (c.GetComponentInParent<Soldier>() != null || c.GetComponentInParent<Projectile>() != null) continue;
                float d = b.SqrDistance(p);
                if (d < d0) { d0 = d; mejor = c; }
            }
            return mejor;
        }

        protected static bool EsMuroAjeno(Collider c) => c != null && c.GetComponentInParent<Soldier>() == null && c.GetComponentInParent<Projectile>() == null;
    }

    // ------------------------------------------------------------------ SOL-43: esquiador
    [TipoDeTropa("terreno-01")]
    public sealed class Soldado_Terreno01 : SoldadoDeTerreno
    {
        const float Ancho = 10f, Largo = 9f, Velocidad = 6f;
        static readonly AccionGoap[] acciones =
        {
            Acto("arrimarse a la pista", 2f).Requiere(H.EnRango, false).Produce(H.EnRango),
            Acto("tomar impulso", 1f).Requiere(H.EnRango).Requiere(H.Listo, false).Produce(H.Listo),
            Acto("deslizar y tirar", 1f).Requiere(H.EnRango).Requiere(H.Listo).Produce(H.Hecho),
        };
        float impulso;

        public override EspecDeArma Especificacion => new EspecDeArma { Dano = 8, Rafaga = 3, Perdigones = 1, Cargador = 60, Cadencia = 0.45f, Dispersion = 2f, Velocidad = 1f, Recarga = 1.5f, Alcance = 22f };

        protected override bool Decidir(float dt)
        {
            if (Grupo(Ficha.Alcance + 14f, out var centro) == 0) { impulso = 0f; return false; }
            ulong h = 0;
            if (Distancia(centro) <= 14f) h |= H.EnRango;
            if (impulso >= Ficha.Aviso) h |= H.Listo;
            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0: Estado = "bajando_a_la_pista"; IrA(centro, Largo, Velocidad, dt); return true;
                case 1: Estado = "tomando_impulso"; Frenar(); Propio(); impulso += dt; return true;
                case 2:
                    Estado = "deslizando";
                    Elipse(centro, dt);
                    Tirar();
                    return true;
            }
            return false;
        }

        // Elipse alrededor del grupo, siempre en el mismo sentido y sin frenar.
        void Elipse(Vector3 centro, float dt)
        {
            var r = Plano(Yo.transform.position - centro);
            float ang = Mathf.Atan2(r.z / Largo, r.x / Ancho) + 0.3f;
            var meta = centro + new Vector3(Mathf.Cos(ang) * Ancho, 0f, Mathf.Sin(ang) * Largo);
            var u = Plano(meta - Yo.transform.position).normalized;
            Empujar(u, Velocidad, dt);
            Yo.Motor.LookTowards(Yo.transform.position + u * 3f, dt);
            Animar(Clips.Atacar);
        }

        // Pasa tirando: el subfusil sale hacia el costado; a los enemigos les cuesta seguirlo.
        void Tirar()
        {
            var presa = Enemigo(Ficha.Alcance);
            if (presa == null) return;
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
                if (Vivo_(todos[i]) && todos[i].Team != Yo.Team) ObrasDeTropa.PonerDispersion(todos[i], 1.6f, 0.5f);
            var hacia = Plano(presa.transform.position - Yo.transform.position).normalized;
            var boca = Yo.transform.position + Vector3.up * 0.5f + hacia * 0.65f;
            Arma.TryFire(boca, Arma.Apuntar(boca, Centro(presa)));
        }

        public override HechoDeArena Hecho() => new HechoVentisca();
    }

    sealed class HechoVentisca : HechoDeArena
    {
        Soldier e1, e2;
        Vector3 centro, antes;
        float vuelta, anguloAntes, lento, velocidadMinima = 99f, dMin = 99f, dMax;
        int danoAntes, cuadrantes;
        bool enPista;
        public override string Texto => "Da una vuelta entera alrededor de dos enemigos entre 6 y 14 m, sin detenerse, y los dana desde tres cuadrantes";
        public override float Segundos => 16f;
        public override void Montar(Arena a)
        {
            e1 = a.Enemigo(-1.5f, 10f, 900); e2 = a.Enemigo(1.5f, 10f, 900);
            centro = a.P(0f, 10f); antes = a.Sujeto.transform.position;
        }
        public override void Paso(Arena a, float dt)
        {
            var p = a.Sujeto.transform.position;
            var r = p - centro; r.y = 0f;
            var d = p - antes; d.y = 0f; antes = p;
            float ang = Mathf.Atan2(r.z, r.x) * Mathf.Rad2Deg;
            float v = dt > 0f ? d.magnitude / dt : 0f;
            int dano = a.DanoA(e1) + a.DanoA(e2);
            if (!enPista) { enPista = v > 4f; anguloAntes = ang; danoAntes = dano; return; }
            if (vuelta < 360f)
            {
                vuelta += Mathf.DeltaAngle(anguloAntes, ang);
                lento = v < 3f ? lento + dt : 0f;
                if (lento > 0.25f) { vuelta = 0f; cuadrantes = 0; }
                velocidadMinima = Mathf.Min(velocidadMinima, v);
                dMin = Mathf.Min(dMin, r.magnitude); dMax = Mathf.Max(dMax, r.magnitude);
                if (dano > danoAntes) cuadrantes |= 1 << (Mathf.FloorToInt(Mathf.Repeat(ang, 360f) / 90f) & 3);
            }
            anguloAntes = ang; danoAntes = dano;
        }
        int Cuantos() { int n = 0; for (int i = 0; i < 4; i++) if ((cuadrantes & (1 << i)) != 0) n++; return n; }
        public override bool Cumplido(Arena a) => vuelta >= 360f && dMin >= 6f && dMax <= 14f && Cuantos() >= 3;
        public override string Detalle(Arena a) => $"vuelta={vuelta:0} radios={dMin:0.0}..{dMax:0.0} cuadrantes={Cuantos()} vmin={velocidadMinima:0.0} dano={a.DanoA(e1) + a.DanoA(e2)}";
    }

    // ------------------------------------------------------------------ SOL-44: escalador
    [TipoDeTropa("terreno-02")]
    public sealed class Soldado_Terreno02 : SoldadoDeTerreno
    {
        const float Subida = 2f, Lanzamiento = 1.6f;
        static readonly AccionGoap[] acciones =
        {
            Acto("ir al pie del muro", 2f).Requiere(H.Desplegado, false).Requiere(H.EnPuesto, false).Produce(H.EnPuesto),
            Acto("trepar", 1f).Requiere(H.Desplegado, false).Requiere(H.EnPuesto).Produce(H.Desplegado),
            Acto("tirar desde arriba", 1f).Requiere(H.Desplegado).Produce(H.Hecho),
        };
        Vector3 pie, puesto;
        float cima, lanzando, piso;
        bool hayMuro, arriba, subiendo;
        Obra cuerda;

        public override EspecDeArma Especificacion => new EspecDeArma { Dano = 10, Rafaga = 4, Perdigones = 1, Cargador = 40, Cadencia = 0.8f, Dispersion = 1.8f, Velocidad = 1f, Recarga = 2f, Alcance = 25f };

        // El punto alto: el muro de 2,5 a 4,3 m mas cercano; se sube por la cara que no mira al enemigo.
        bool Elegir(Vector3 enemigo)
        {
            var muro = Pared(25f, 2.5f, 4.3f);
            if (muro == null) return false;
            var b = muro.bounds;
            var d = b.center - enemigo;
            bool enZ = Mathf.Abs(d.z) >= Mathf.Abs(d.x);
            var n = enZ ? new Vector3(0f, 0f, Mathf.Sign(d.z)) : new Vector3(Mathf.Sign(d.x), 0f, 0f);
            float medio = enZ ? b.extents.z : b.extents.x;
            var y = Yo.transform.position.y;
            pie = new Vector3(b.center.x, y, b.center.z) + n * (medio + 0.45f);
            puesto = new Vector3(b.center.x, y, b.center.z) - n * Mathf.Max(0f, medio - 0.4f);
            cima = b.max.y + SoldierMotor.PivoteSobrePiso;
            piso = y;
            return true;
        }

        protected override bool Decidir(float dt)
        {
            var blanco = Enemigo(Ficha.Alcance + 25f, 0f, false);
            if (blanco == null) { if (arriba || subiendo) Bajar(); return false; }
            if (!hayMuro) hayMuro = Elegir(blanco.transform.position);
            if (!hayMuro) { Estado = "buscando_altura"; return false; }
            ulong h = 0;
            if (arriba) h |= H.Desplegado;
            if (subiendo || Distancia(pie) <= 0.25f) h |= H.EnPuesto;
            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0: Estado = "buscando_el_muro"; IrA(pie, 0.2f, 5f, dt); return true;
                case 1: Trepar(dt); return true;
                case 2:
                    Frenar();
                    if (Distancia(blanco.transform.position) <= Ficha.Alcance && Ve(Centro(blanco))) { Estado = "tirando_desde_arriba"; Disparar(blanco, dt); }
                    else { Estado = "oteando"; Mirar(blanco.transform.position, dt); Animar(Clips.Atacar); }
                    return true;
            }
            return false;
        }

        // Primero revolea y lanza; despues sube pegado al muro (expuesto: recibe la mitad mas de dano) y pasa el borde.
        void Trepar(float dt)
        {
            Frenar(); Propio();
            var p = Yo.transform.position;
            Mirar(puesto, dt);
            if (lanzando < Lanzamiento) { Estado = "lanzando_el_gancho"; lanzando += dt; return; }
            if (!subiendo)
            {
                subiendo = true;
                float alto = cima - piso;
                var cara = pie + (puesto - pie).normalized * 0.4f;
                var go = ObrasDeTropa.Bloque("Cuerda_Cornisa", new Vector3(cara.x, piso - SoldierMotor.PivoteSobrePiso + alto * 0.5f, cara.z), new Vector3(0.05f, alto, 0.05f), Tinta.Caqui);
                cuerda = ObrasDeTropa.Crear("cuerda", Yo, pie, 1f, 120f, go);
            }
            ObrasDeTropa.Marcar(Yo, 1.5f, 0.3f);
            if (p.y < cima + 0.19f)
            {
                Estado = "trepando";
                p.y = Mathf.Min(cima + 0.2f, p.y + Subida * dt);
            }
            else
            {
                Estado = "pasando_el_borde";
                var plano = Vector3.MoveTowards(new Vector3(p.x, 0f, p.z), new Vector3(puesto.x, 0f, puesto.z), 1.6f * dt);
                p.x = plano.x; p.z = plano.z;
                if (Distancia(puesto) < 0.08f) { p.y = cima; arriba = true; subiendo = false; }
            }
            Yo.transform.position = p;
        }

        // Sin blancos (o al caer) vuelve al pie del muro.
        void Bajar()
        {
            arriba = subiendo = false; hayMuro = false; lanzando = 0f;
            if (cuerda != null) ObrasDeTropa.Retirar(cuerda);
            var p = pie; p.y = piso; Yo.transform.position = p;
        }

        public override void AlMorir()
        {
            if (!arriba && !subiendo) return;
            var t = Yo.transform; var desde = t.position;
            var hasta = pie + (pie - puesto).normalized * 0.8f; hasta.y = piso;
            var caida = ObrasDeTropa.Crear("caida_cornisa", Yo, desde, 0f, 1.5f);
            caida.AlAvanzar = (o, paso) =>
            {
                if (t == null) return;
                float k = Mathf.Clamp01(o.Edad / 0.7f);
                var p = Vector3.Lerp(desde, hasta, k); p.y = Mathf.Lerp(desde.y, hasta.y, k * k);
                t.position = p;
            };
        }

        public override HechoDeArena Hecho() => new HechoCornisa();
    }

    sealed class HechoCornisa : HechoDeArena
    {
        Soldier enemigo;
        const float Cara = 5.2f;
        float maximo, lejosDelMuro, danoArriba;
        int danoAntes;
        bool oculto;
        public override string Texto => "Sube pegado a un muro de 4 m, queda arriba y desde ahi dana a un enemigo que desde el suelo no se veia";
        public override float Segundos => 18f;
        public override void Montar(Arena a)
        {
            a.Muro(0f, 6f, 4f, 4f, 1.6f);
            a.Muro(0f, 18f, 8f, 1.8f, 0.4f);
            enemigo = a.Enemigo(0f, 22f, 900);
            // Desde el suelo (a la altura de los ojos) el muro bajo lo tapa.
            var ojo = a.P(0f, 0f) + Vector3.up * 0.7f; var d = enemigo.transform.position + Vector3.up * 0.2f - ojo;
            oculto = Physics.Raycast(ojo, d.normalized, d.magnitude - 0.4f, ~0, QueryTriggerInteraction.Ignore);
        }
        public override void Paso(Arena a, float dt)
        {
            var p = a.Sujeto.transform.position - a.Origen;
            float pies = p.y - SoldierMotor.PivoteSobrePiso;
            maximo = Mathf.Max(maximo, pies);
            if (pies > 0.3f && pies < 3.9f) lejosDelMuro = Mathf.Max(lejosDelMuro, Cara - p.z);
            int dano = a.DanoA(enemigo);
            if (pies > 3f) danoArriba += dano - danoAntes;
            danoAntes = dano;
        }
        public override bool Cumplido(Arena a) => oculto && maximo >= 3.9f && maximo <= 4.5f && lejosDelMuro < 1f && a.Sujeto.transform.position.y - a.Origen.y > 3.8f && danoArriba >= 40f;
        public override string Detalle(Arena a) => $"altura={maximo:0.00} separado={lejosDelMuro:0.00} danoDesdeArriba={danoArriba:0} oculto={oculto}";
    }

    // ------------------------------------------------------------------ SOL-45: machetero de selva
    [TipoDeTropa("terreno-03")]
    public sealed class Soldado_Terreno03 : SoldadoDeTerreno
    {
        const int Tajo = 70;
        static readonly AccionGoap[] acciones =
        {
            Acto("abrir senda", 1f).Requiere(H.ConCarga).Produce(H.ConCarga, false),
            Acto("avanzar", 2f).Requiere(H.ConCarga, false).Requiere(H.EnRango, false).Produce(H.EnRango),
            Acto("tajo", 1f).Requiere(H.ConCarga, false).Requiere(H.EnRango).Produce(H.Hecho),
        };
        float golpe;

        public override EspecDeArma Especificacion => new EspecDeArma { Dano = 0, Rafaga = 1, Perdigones = 1, Cargador = 0, Cadencia = 1f, Alcance = 2f };

        // La mata que queda justo delante, en el camino hacia 'destino'.
        static Obra Mata(Vector3 punto, float radio, Obra salvo)
        {
            Obra mejor = null; float d0 = radio * radio;
            var todas = ObrasDeTropa.Todas;
            for (int i = 0; i < todas.Count; i++)
            {
                var o = todas[i];
                if (o.Tipo != "maleza" || o == salvo) continue;
                float d = Plano(o.Pos - punto).sqrMagnitude;
                if (d <= d0) { d0 = d; mejor = o; }
            }
            return mejor;
        }

        protected override bool Decidir(float dt)
        {
            var presa = Enemigo(40f, 0f, false);
            if (presa == null) { golpe = 0f; return false; }
            var u = Plano(presa.transform.position - Yo.transform.position).normalized;
            var mata = Mata(Yo.transform.position + u * 0.9f, 1f, null);
            ulong h = 0;
            if (mata != null) h |= H.ConCarga;
            if (Distancia(presa.transform.position) <= 1.9f) h |= H.EnRango;
            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0:
                    Estado = "abriendo_senda"; Frenar(); Sujetar(); Mirar(mata.Pos, dt); Animar(Clips.Atacar);
                    golpe += dt;
                    if (golpe >= Ficha.Aviso)
                    {
                        golpe = 0f;
                        // El tajo en cruz se lleva la mata de delante y la de al lado: por ahi ya pasa otro.
                        var lado = Mata(mata.Pos, 1.3f, mata);
                        ObrasDeTropa.Retirar(mata);
                        if (lado != null) ObrasDeTropa.Retirar(lado);
                        ObrasDeTropa.Crear("senda", Yo, mata.Pos, 1.2f, 30f);
                    }
                    return true;
                case 1: Estado = "acechando"; golpe = 0f; IrA(presa.transform.position, 1.7f, 4.5f, dt); return true;
                case 2:
                    Estado = "tajando"; Frenar(); Mirar(presa.transform.position, dt); Animar(Clips.Atacar);
                    golpe += dt;
                    if (golpe >= Ficha.Aviso)
                    {
                        golpe = -0.6f;
                        presa.Health.TakeDamage(Tajo, Yo.Id);
                    }
                    return true;
            }
            return false;
        }

        public override HechoDeArena Hecho() => new HechoLiana();
    }

    sealed class HechoLiana : HechoDeArena
    {
        const float Cortina = 7f;
        const int Matas = 15;
        Soldier enemigo, aliado;
        Vector3 hueco;
        bool abierto, paso;
        float cercaAlCaer = 99f;
        public override string Texto => "Corta una cortina de maleza, un aliado pasa por el hueco y el derriba de cerca al enemigo del otro lado";
        public override float Segundos => 20f;
        public override void Montar(Arena a)
        {
            for (int i = 0; i < Matas; i++)
            {
                var p = a.Origen + new Vector3(i - Matas / 2, 1f, Cortina);
                var go = ObrasDeTropa.Bloque("Maleza", p, new Vector3(0.95f, 2f, 0.5f), Tinta.Verde, true);
                go.transform.SetParent(a.Raiz, true);
                ObrasDeTropa.Crear("maleza", null, p, 0.6f, 600f, go);
            }
            Physics.SyncTransforms();
            aliado = a.Aliado(2.5f, -3f);
            enemigo = a.Enemigo(0f, 11f, 200);
        }
        public override void Paso(Arena a, float dt)
        {
            var senda = ObrasDeTropa.Buscar("senda", a.Sujeto.Id);
            if (senda != null && !abierto) { abierto = true; hueco = senda.Pos; }
            if (abierto && !paso && aliado.Health.IsAlive)
            {
                // El aliado espera su hueco: primero se pone enfrente y despues cruza derecho.
                var p = aliado.transform.position;
                bool enfrente = Mathf.Abs(p.x - hueco.x) < 0.1f || p.z > hueco.z - 1.3f;
                var meta = enfrente ? new Vector3(hueco.x, p.y, a.Origen.z + Cortina + 2.5f) : new Vector3(hueco.x, p.y, a.Origen.z + Cortina - 2f);
                aliado.transform.position = Vector3.MoveTowards(p, meta, 4f * dt);
                paso = aliado.transform.position.z > a.Origen.z + Cortina + 2f;
            }
            if (!enemigo.Health.IsAlive && cercaAlCaer > 98f) cercaAlCaer = a.DistanciaDelSujeto(enemigo.transform.position);
        }
        public override bool Cumplido(Arena a) => abierto && a.Obras("senda") > 0 && paso && a.BajasDelSujeto() > 0 && cercaAlCaer < 2.5f && a.Conducta.Arma.Disparos == 0;
        public override string Detalle(Arena a) => $"maleza={ObrasDeTropa.Contar("maleza")}/{Matas} aliadoPaso={paso} bajas={a.BajasDelSujeto()} cerca={cercaAlCaer:0.0} dano={a.DanoA(enemigo)}";
    }

    // ------------------------------------------------------------------ SOL-46: desierto con camello
    [TipoDeTropa("terreno-04")]
    public sealed class Soldado_Terreno04 : SoldadoDeTerreno
    {
        const float Echada = 1.3f;
        static readonly AccionGoap[] acciones =
        {
            Acto("acercar el camello", 3f).Requiere(H.EnRango, false).Produce(H.EnRango),
            Acto("echar el camello", 1f).Requiere(H.EnRango).Requiere(H.EnPuesto, false).Requiere(H.Desplegado, false).Produce(H.Desplegado),
            Acto("tirar tras el lomo", 1f).Requiere(H.EnRango).Requiere(H.Desplegado).Produce(H.Hecho),
            Acto("tirar desde el muro", 2f).Requiere(H.EnRango).Requiere(H.EnPuesto).Produce(H.Hecho),
        };
        Obra camello;
        float echando, proximaAgua;

        public override EspecDeArma Especificacion => new EspecDeArma { Dano = 34, Rafaga = 1, Perdigones = 1, Cargador = 6, Cadencia = 1.5f, Dispersion = 0.5f, Velocidad = 1.4f, Recarga = 2.5f, Alcance = 45f };

        protected override bool Decidir(float dt)
        {
            var blanco = Enemigo(Ficha.Alcance + 15f, 0f, false);
            if (blanco == null) { Levantar(); return false; }
            Bota();
            ulong h = 0;
            if (Distancia(blanco.transform.position) <= Ficha.Alcance) h |= H.EnRango;
            if (camello != null && !camello.Terminada) h |= H.Desplegado;
            else if (Pared(10f, 1.2f, 30f) != null) h |= H.EnPuesto;
            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0: Estado = "guiando_el_camello"; Levantar(); IrA(blanco.transform.position, Ficha.Alcance * 0.85f, 2.5f, dt); return true;
                case 1:
                    Estado = "echando_el_camello"; Frenar(); Mirar(blanco.transform.position, dt); Propio();
                    echando += dt;
                    if (echando >= Echada) Echar(blanco.transform.position);
                    return true;
                case 2:
                    Estado = "tras_el_lomo"; Frenar(); Animar(Clips.Atacar);
                    TirarSobreElLomo(blanco, dt);
                    return true;
                case 3: Estado = "resguardado"; Frenar(); Disparar(blanco, dt); return true;
            }
            return false;
        }

        // Fusil apoyado arriba del lomo: la boca queda mas alta que el animal.
        void TirarSobreElLomo(Soldier blanco, float dt)
        {
            Mirar(blanco.transform.position, dt);
            if (Vector3.Angle(Yo.transform.forward, Plano(blanco.transform.position - Yo.transform.position)) > 12f) return;
            var boca = Yo.transform.position + Vector3.up * 0.85f + Yo.transform.forward * 0.5f;
            Arma.TryFire(boca, Arma.Apuntar(boca, Centro(blanco)));
        }

        void Echar(Vector3 enemigo)
        {
            echando = 0f;
            var u = Plano(enemigo - Yo.transform.position).normalized;
            var suelo = Yo.transform.position + Vector3.down * SoldierMotor.PivoteSobrePiso + u * 1.15f;
            var cuerpo = ObrasDeTropa.Bloque("Camello_Echado", suelo + Vector3.up * 0.68f, new Vector3(2.1f, 1.36f, 0.55f), Tinta.Desierto, true);
            var t = cuerpo.transform;
            Parte(t, new Vector3(-0.1f, 0.72f, 0f), new Vector3(0.7f, 0.3f, 0.45f), Tinta.Desierto);    // joroba
            Parte(t, new Vector3(1.12f, 0.5f, 0f), new Vector3(0.26f, 0.95f, 0.24f), Tinta.Desierto);    // cuello
            Parte(t, new Vector3(1.36f, 1.02f, 0f), new Vector3(0.55f, 0.26f, 0.24f), Tinta.Desierto);   // cabeza
            Parte(t, new Vector3(-0.1f, 0f, -0.34f), new Vector3(0.75f, 0.6f, 0.14f), Tinta.Cuero);      // alforja
            Parte(t, new Vector3(0.35f, -0.58f, -0.45f), new Vector3(0.9f, 0.18f, 0.3f), Tinta.Caqui);   // patas plegadas
            Parte(t, new Vector3(-0.6f, -0.58f, 0.45f), new Vector3(0.9f, 0.18f, 0.3f), Tinta.Caqui);
            t.rotation = Quaternion.LookRotation(u);
            Physics.SyncTransforms();
            camello = ObrasDeTropa.Crear("camello", Yo, t.position, 3f, 90f, cuerpo);
        }

        static void Parte(Transform padre, Vector3 pos, Vector3 tam, Tinta tinta)
        {
            var go = ObrasDeTropa.Bloque("Camello_Parte", pos, tam, tinta);
            go.transform.SetParent(padre, false);
            go.transform.localPosition = pos;
        }

        // La bota de agua: cada tanto, 15 de vida al companero que esta al lado.
        void Bota()
        {
            if (Reloj < proximaAgua) return;
            var s = AliadoHerido(3f);
            if (s == null) return;
            proximaAgua = Reloj + 8f;
            s.Health.RestaurarVida(Mathf.Min(s.Health.MaxHealth, s.Health.Current + 15));
            ObrasDeTropa.Crear("bota_de_agua", Yo, s.transform.position, 1f, 2f);
        }

        void Levantar() { echando = 0f; if (camello != null) { ObrasDeTropa.Retirar(camello); camello = null; } }
        public override HechoDeArena Hecho() => new HechoDuna();
    }

    sealed class HechoDuna : HechoDeArena
    {
        Soldier tirador;
        ArmaDeTropa fusil;
        float reloj;
        int parados, disparos, vidaAntes;
        public override string Texto => "En campo sin muros un tirador le tira: el camello le para 3 balas, el pierde menos de 20 y lo dana desde detras";
        public override float Segundos => 16f;
        public override void Montar(Arena a)
        {
            tirador = a.Enemigo(0f, 24f, 900);
            fusil = new ArmaDeTropa(tirador, new EspecDeArma { Dano = 12, Rafaga = 1, Perdigones = 1, Cargador = 200, Cadencia = 0.9f, Dispersion = 0.4f, Velocidad = 1f, Recarga = 2f, Alcance = 40f });
            vidaAntes = a.Sujeto.Health.Current;
        }
        public override void Paso(Arena a, float dt)
        {
            reloj += dt;
            fusil.Tick(dt);
            if (reloj < 1.8f || !tirador.Health.IsAlive || !a.Sujeto.Health.IsAlive) return;
            var boca = tirador.transform.position + Vector3.up * 0.5f + tirador.transform.forward * 0.65f;
            var blanco = a.Sujeto.transform.position + Vector3.up * 0.2f;
            if (!fusil.TryFire(boca, fusil.Apuntar(boca, blanco))) return;
            disparos++;
            var d = blanco - boca;
            if (Physics.Raycast(boca, d.normalized, out var golpe, d.magnitude, ~0, QueryTriggerInteraction.Ignore) && golpe.collider.name == "Camello_Echado") parados++;
        }
        public override bool Cumplido(Arena a) => parados >= 3 && vidaAntes - a.Sujeto.Health.Current < 20 && a.DanoA(tirador) >= 60 && a.Obras("camello") > 0;
        public override string Detalle(Arena a) => $"parados={parados}/{disparos} perdio={vidaAntes - a.Sujeto.Health.Current} danoAlTirador={a.DanoA(tirador)} camello={a.Obras("camello")}";
    }

    // ------------------------------------------------------------------ SOL-47: anfibio
    [TipoDeTropa("terreno-05")]
    public sealed class Soldado_Terreno05 : SoldadoDeTerreno
    {
        const float EnSeco = 3.5f, EnAgua = 4.5f;
        static readonly AccionGoap[] acciones =
        {
            Acto("buscar al que falta", 1f).Requiere(H.AliadoHerido).Requiere(H.ConCarga, false).Produce(H.ConCarga),
            Acto("cruzar", 1f).Requiere(H.ConCarga).Produce(H.EnPuesto),
            Acto("cruzar solo", 4f).Requiere(H.AliadoHerido, false).Requiere(H.EnPuesto, false).Produce(H.EnPuesto),
            Acto("acercarse", 2f).Requiere(H.EnPuesto).Requiere(H.EnRango, false).Produce(H.EnRango),
            Acto("tirar", 1f).Requiere(H.EnPuesto).Requiere(H.EnRango).Produce(H.Hecho),
        };
        Obra flotador;
        Soldier remolcado;
        Vector3 rumbo;
        float inflando;

        public override EspecDeArma Especificacion => new EspecDeArma { Dano = 13, Rafaga = 2, Perdigones = 1, Cargador = 24, Cadencia = 0.6f, Dispersion = 1.8f, Velocidad = 1f, Recarga = 2.5f, Alcance = 18f };

        // Distancia sobre el eje de cruce desde el medio del agua: negativa en esta orilla, positiva en la de enfrente.
        static float Sobre(Obra agua, Vector3 p, Vector3 u) => Vector3.Dot(Plano(p - agua.Pos), u);

        bool FaltaPasar(Soldier s, Obra agua, Vector3 u) => Sobre(agua, s.transform.position, u) < -agua.Radio + 0.3f;

        Soldier Rezagado(Obra agua, Vector3 u)
        {
            var todos = ActorRegistry.All; Soldier mejor = null; float d0 = 15f;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (!Vivo_(s) || s == Yo || s.Team != Yo.Team || !FaltaPasar(s, agua, u)) continue;
                float d = Distancia(s.transform.position);
                if (d < d0) { d0 = d; mejor = s; }
            }
            return mejor;
        }

        protected override bool Decidir(float dt)
        {
            var blanco = Enemigo(60f, 0f, false);
            if (blanco == null) { Soltar(); return false; }
            var agua = ObrasDeTropa.Buscar("agua");
            ulong h = 0;
            Soldier falta = null;
            bool cargando = flotador != null && !flotador.Terminada;
            float lado = 0f;
            if (agua != null)
            {
                var eje = agua.Objeto != null ? agua.Objeto.transform.forward : Vector3.forward;
                if (!cargando) rumbo = Vector3.Dot(eje, blanco.transform.position - agua.Pos) >= 0f ? eje : -eje;
                lado = Sobre(agua, Yo.transform.position, rumbo);
                falta = cargando ? remolcado : Rezagado(agua, rumbo);
                if (falta != null) h |= H.AliadoHerido;      // falta pasar a alguien
                if (cargando) h |= H.ConCarga;
                else if (lado > agua.Radio) h |= H.EnPuesto;
            }
            else h |= H.EnPuesto;
            if (Distancia(blanco.transform.position) <= Ficha.Alcance) h |= H.EnRango;
            float paso = agua != null && Mathf.Abs(lado) < agua.Radio ? EnAgua : EnSeco;
            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0:
                    Estado = "buscando_al_companero"; Agacharse(false);
                    if (Distancia(falta.transform.position) > 2f) { IrA(falta.transform.position, 1.8f, paso, dt); Sujetar(); return true; }
                    Frenar(); Sujetar(); Mirar(falta.transform.position, dt); Propio();
                    inflando += dt;
                    if (inflando >= 0.8f) Enganchar(falta);
                    return true;
                case 1:
                    Estado = "remolcando";
                    IrA(Orilla(agua, 3f), 0.3f, paso, dt); Sujetar(); Llevar();
                    if (Sobre(agua, Yo.transform.position, rumbo) > agua.Radio + 2f) Soltar();
                    return true;
                case 2: Estado = "cruzando"; IrA(Orilla(agua, 2f), 0.3f, paso, dt); return true;
                case 3: Estado = "avanzando"; IrA(blanco.transform.position, Ficha.Alcance * 0.85f, EnSeco, dt); return true;
                case 4: Estado = "cubriendo_la_orilla"; Frenar(); Sujetar(); Disparar(blanco, dt); return true;
            }
            return false;
        }

        Vector3 Orilla(Obra agua, float mas)
        {
            var propio = Plano(Yo.transform.position - agua.Pos);
            propio -= rumbo * Vector3.Dot(propio, rumbo);
            var p = agua.Pos + propio + rumbo * (agua.Radio + mas);
            p.y = Yo.transform.position.y;
            return p;
        }

        void Enganchar(Soldier s)
        {
            inflando = 0f; remolcado = s;
            var go = ObrasDeTropa.Bloque("Cabo_Nutria", Yo.transform.position, new Vector3(0.06f, 0.06f, 1.2f), Tinta.Naranja);
            flotador = ObrasDeTropa.Crear("flotador", Yo, Yo.transform.position, 2.5f, 40f, go);
            var yo = Yo.transform; var obra = flotador;
            obra.AlAvanzar = (o, paso) => { if (yo != null) o.Pos = yo.position; };
        }

        // El remolcado va detras, agarrado del cabo: sin piernas propias mientras dura.
        void Llevar()
        {
            if (remolcado == null || flotador == null) return;
            var meta = Yo.transform.position - rumbo * 1.3f;
            meta.y = remolcado.transform.position.y;
            remolcado.transform.position = Vector3.MoveTowards(remolcado.transform.position, meta, 0.3f);
            remolcado.Motor.Retenido = true;
            flotador.Restante = 40f;
            if (flotador.Objeto != null) flotador.Objeto.transform.SetPositionAndRotation((Yo.transform.position + meta) * 0.5f, Quaternion.LookRotation(rumbo));
        }

        void Soltar()
        {
            inflando = 0f;
            if (remolcado != null) remolcado.Motor.Retenido = false;
            remolcado = null;
            if (flotador != null) ObrasDeTropa.Retirar(flotador);
            flotador = null;
        }

        public override void AlMorir() => Soltar();
        public override HechoDeArena Hecho() => new HechoNutria();
    }

    sealed class HechoNutria : HechoDeArena
    {
        const float Desde = 4f, Hasta = 12f;
        Soldier aliado, enemigo;
        bool remolcado, pasaron;
        int devueltos;
        public override string Texto => "Cruza un foso de agua de 8 m llevando a un aliado, y los dos quedan al otro lado";
        public override float Segundos => 20f;
        public override void Montar(Arena a)
        {
            // Solo el dibujo (sin solido): lo que moja hasta la cintura.
            var go = ObrasDeTropa.Bloque("Foso_Agua", a.Origen + new Vector3(0f, 0.22f, (Desde + Hasta) * 0.5f), new Vector3(30f, 0.44f, Hasta - Desde), Tinta.Celeste);
            go.transform.SetParent(a.Raiz, true);
            ObrasDeTropa.Crear("agua", null, go.transform.position, (Hasta - Desde) * 0.5f, 600f, go);
            aliado = a.Aliado(3f, -1f);
            enemigo = a.Enemigo(0f, 26f, 900);
        }
        // El foso devuelve a la orilla al que entra sin flotador.
        bool Mojar(Arena a, Soldier s)
        {
            var p = s.transform.position; float z = p.z - a.Origen.z;
            if (z <= Desde || z >= Hasta) return false;
            var f = ObrasDeTropa.Buscar("flotador", a.Sujeto.Id);
            var d = f != null ? f.Pos - p : Vector3.zero; d.y = 0f;
            if (f != null && d.magnitude <= f.Radio) return true;
            p.z = a.Origen.z + (z < (Desde + Hasta) * 0.5f ? Desde - 0.1f : Hasta + 0.1f);
            s.transform.position = p;
            devueltos++;
            return false;
        }
        public override void Paso(Arena a, float dt)
        {
            Mojar(a, a.Sujeto);
            if (Mojar(a, aliado)) remolcado = true;
            pasaron |= aliado.transform.position.z - a.Origen.z > Hasta + 0.3f && a.Sujeto.transform.position.z - a.Origen.z > Hasta + 0.3f;
        }
        public override bool Cumplido(Arena a) => remolcado && pasaron && a.DanoA(enemigo) > 0;
        public override string Detalle(Arena a) => $"remolcado={remolcado} alOtroLado={pasaron} devueltos={devueltos} aliadoZ={aliado.transform.position.z - a.Origen.z:0.0} sujetoZ={a.Sujeto.transform.position.z - a.Origen.z:0.0} dano={a.DanoA(enemigo)}";
    }

    // ------------------------------------------------------------------ SOL-48: jinete
    [TipoDeTropa("terreno-06")]
    public sealed class Soldado_Terreno06 : SoldadoDeTerreno
    {
        const float Galope = 9f, Carrera = 11f, Sablazo = 50;
        static readonly AccionGoap[] acciones =
        {
            Acto("tomar distancia", 2f).Requiere(H.ConCarga, false).Requiere(H.MuyCerca).Produce(H.MuyCerca, false),
            Acto("apuntar la carga", 1f).Requiere(H.ConCarga, false).Requiere(H.MuyCerca, false).Produce(H.ConCarga),
            Acto("cargar", 1f).Requiere(H.ConCarga).Produce(H.Hecho),
        };
        bool lanzado;
        float brida, fin;
        Vector3 linea, salida;
        readonly int[] tocados = new int[24];
        int numeroDeTocados;

        public override EspecDeArma Especificacion => new EspecDeArma { Dano = 0, Rafaga = 1, Perdigones = 1, Cargador = 0, Cadencia = 1f, Alcance = 3f };

        protected override bool Decidir(float dt)
        {
            if (Grupo(50f, out var centro) == 0) { lanzado = false; brida = 0f; return false; }
            var u = Plano(centro - Yo.transform.position);
            u = u.sqrMagnitude > 0.1f ? u.normalized : Yo.transform.forward;
            ulong h = 0;
            if (lanzado) h |= H.ConCarga;
            else if (Primero(u) < Carrera) h |= H.MuyCerca;
            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0: Estado = "tomando_carrera"; brida = 0f; IrA(Yo.transform.position - u * 6f, 0.4f, 5f, dt); return true;
                case 1:
                    Estado = "encarando"; Frenar(); Mirar(centro, dt); Propio();
                    brida += dt;
                    if (brida >= Ficha.Aviso)
                    {
                        lanzado = true; brida = 0f; numeroDeTocados = 0;
                        linea = u; salida = Yo.transform.position; fin = Ultimo(u) + 8f;
                        ObrasDeTropa.Crear("carga_de_caballo", Yo, salida, 1.6f, 8f);
                    }
                    return true;
                case 2:
                    Estado = "cargando"; Galopar(dt);
                    return true;
            }
            return false;
        }

        // Metros hasta el enemigo mas proximo y el mas lejano, medidos sobre la linea.
        float Primero(Vector3 u)
        {
            var todos = ActorRegistry.All; float m = 99f;
            for (int i = 0; i < todos.Count; i++)
                if (Vivo_(todos[i]) && todos[i].Team != Yo.Team) m = Mathf.Min(m, Distancia(todos[i].transform.position));
            return m;
        }

        float Ultimo(Vector3 u)
        {
            var todos = ActorRegistry.All; float m = 0f;
            for (int i = 0; i < todos.Count; i++)
                if (Vivo_(todos[i]) && todos[i].Team != Yo.Team && Distancia(todos[i].transform.position) < 50f)
                    m = Mathf.Max(m, Vector3.Dot(Plano(todos[i].transform.position - Yo.transform.position), u));
            return m;
        }

        void Galopar(float dt)
        {
            Animar(Clips.Atacar);
            // Un obstaculo solido corta la carrera.
            var pecho = Yo.transform.position;
            if (Physics.Raycast(pecho, linea, out var golpe, 1.2f, ~0, QueryTriggerInteraction.Ignore) && EsMuroAjeno(golpe.collider)) { lanzado = false; return; }
            Empujar(linea, Galope, dt);
            Yo.Motor.LookTowards(Yo.transform.position + linea * 3f, dt);
            Arrollar();
            if (Vector3.Dot(Plano(Yo.transform.position - salida), linea) >= fin) lanzado = false;
        }

        // Todo lo que esta en la linea, justo delante: sablazo y afuera.
        void Arrollar()
        {
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (!Vivo_(s) || s.Team == Yo.Team) continue;
                var r = Plano(s.transform.position - Yo.transform.position);
                float delante = Vector3.Dot(r, linea);
                var costado = r - linea * delante;
                if (delante < -0.5f || delante > 1.8f || costado.magnitude > 1.6f || Tocado(s.Id)) continue;
                if (numeroDeTocados < tocados.Length) tocados[numeroDeTocados++] = s.Id;
                var lado = costado.sqrMagnitude > 0.04f ? costado.normalized : Vector3.Cross(Vector3.up, linea) * ((numeroDeTocados & 1) == 0 ? -1f : 1f);
                s.Health.TakeDamage((int)Sablazo, Yo.Id);
                Despedir(s, (lado * 2.8f + linea * 1.2f));
            }
        }

        bool Tocado(int id)
        {
            for (int i = 0; i < numeroDeTocados; i++) if (tocados[i] == id) return true;
            return false;
        }

        void Despedir(Soldier s, Vector3 cuanto)
        {
            var t = s.transform; var desde = t.position;
            var obra = ObrasDeTropa.Crear("despedido", Yo, desde, 0f, 0.4f);
            obra.AlAvanzar = (o, paso) =>
            {
                if (t == null) return;
                var p = desde + cuanto * Mathf.Clamp01(o.Edad / 0.3f); p.y = t.position.y;
                t.position = p;
            };
        }

        public override HechoDeArena Hecho() => new HechoHerradura();
    }

    sealed class HechoHerradura : HechoDeArena
    {
        readonly Soldier[] fila = new Soldier[3];
        readonly Vector3[] donde = new Vector3[3];
        readonly float[] cuando = { -1f, -1f, -1f };
        public override string Texto => "En una sola carga atraviesa tres enemigos en fila, le saca 50 a cada uno, los corre 2 m y termina al otro lado";
        public override float Segundos => 14f;
        public override void Montar(Arena a)
        {
            for (int i = 0; i < 3; i++) { fila[i] = a.Enemigo(0f, 14f + i * 2f, 200); donde[i] = fila[i].transform.position; }
        }
        public override void Paso(Arena a, float dt)
        {
            for (int i = 0; i < 3; i++) if (cuando[i] < 0f && a.DanoA(fila[i]) >= 50) cuando[i] = a.T;
        }
        float Corrido(int i) { var d = fila[i].transform.position - donde[i]; d.y = 0f; return d.magnitude; }
        public override bool Cumplido(Arena a)
        {
            for (int i = 0; i < 3; i++) if (cuando[i] < 0f || Corrido(i) < 2f) return false;
            return Mathf.Max(cuando[0], cuando[1], cuando[2]) - Mathf.Min(cuando[0], cuando[1], cuando[2]) < 1.5f
                   && a.Sujeto.transform.position.z - a.Origen.z > 21f && a.Obras("carga_de_caballo") > 0 && a.Conducta.Arma.Disparos == 0;
        }
        public override string Detalle(Arena a) => $"dano={a.DanoA(fila[0])}/{a.DanoA(fila[1])}/{a.DanoA(fila[2])} corridos={Corrido(0):0.0}/{Corrido(1):0.0}/{Corrido(2):0.0} z={a.Sujeto.transform.position.z - a.Origen.z:0.0}";
    }
}
