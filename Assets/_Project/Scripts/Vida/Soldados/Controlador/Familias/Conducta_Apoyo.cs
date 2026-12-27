using UnityEngine;
using SP.Actors;
using SP.Ai.Goap;
using SP.Combat;
using SP.Core;
using SP.Vida;

namespace SP.Vida.Tropa
{
    using H = HechosTropa;

    // ------------------------------------------------------------------ SOL-01: ametrallador pesado
    [TipoDeTropa("apoyo-01")]
    public sealed class Soldado_Apoyo01 : SoldadoVida
    {
        static readonly AccionGoap[] acciones =
        {
            Acto("acercarse", 2f).Requiere(H.Enemigo).Requiere(H.EnRango, false).Produce(H.EnRango),
            Acto("montar", 1f).Requiere(H.Enemigo).Requiere(H.EnRango).Requiere(H.Desplegado, false).Produce(H.Desplegado),
            Acto("barrer", 1f).Requiere(H.Desplegado).Produce(H.Hecho),
        };
        Obra tripode;
        float montando;

        public override EspecDeArma Especificacion => new EspecDeArma { Dano = 9, Rafaga = 8, Perdigones = 1, Cargador = 120, Cadencia = 0.9f, Dispersion = 3f, Velocidad = 1f, Recarga = 4f, Alcance = 30f };
        public override bool OcultaArmaDelJuego => true;
        public override WeaponKind[] ArmasDelJuego => new[] { WeaponKind.Minigun, WeaponKind.Pistol };

        protected override bool Decidir(float dt)
        {
            var blanco = Enemigo(Ficha.Alcance + 20f);
            if (blanco == null) { Levantar(); return false; }
            ulong h = H.Enemigo;
            if (Distancia(blanco.transform.position) <= Ficha.Alcance) h |= H.EnRango;
            if (tripode != null && !tripode.Terminada) h |= H.Desplegado;
            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0: Estado = "avanzando"; Levantar(); Ir(blanco.transform.position, Ficha.Alcance * 0.85f, dt); return true;
                case 1:
                    Estado = "montando"; Frenar(); Mirar(blanco.transform.position, dt); Propio();
                    montando += dt;
                    if (montando >= 2.2f)
                    {
                        tripode = ObrasDeTropa.Crear("tripode", Yo, Yo.transform.position, 1f, 40f);
                        montando = 0f;
                    }
                    return true;
                case 2:
                    Estado = "barriendo"; Frenar();
                    // La rafaga larga desordena la punteria de todo lo que tiene delante.
                    if (Disparar(blanco, dt)) Suprimir(blanco.transform.position);
                    return true;
            }
            return false;
        }

        void Suprimir(Vector3 donde)
        {
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
                if (Vivo_(todos[i]) && todos[i].Team != Yo.Team && (todos[i].transform.position - donde).sqrMagnitude < 36f)
                    ObrasDeTropa.PonerDispersion(todos[i], 2.2f, 2.5f);
        }

        void Levantar() { montando = 0f; if (tripode != null) { ObrasDeTropa.Retirar(tripode); tripode = null; } }
        public override HechoDeArena Hecho() => new HechoYunque();
    }

    sealed class HechoYunque : HechoDeArena
    {
        public override string Texto => "Con tres enemigos a 24 m monta el tripode sin moverse despues y les multiplica la dispersion";
        public override void Montar(Arena a) { a.Enemigo(-3f, 24f, 900); a.Enemigo(0f, 24f, 900); a.Enemigo(3f, 24f, 900); }
        Vector3 puesto; bool montado; float corrido;
        public override void Paso(Arena a, float dt)
        {
            if (a.Obras("tripode") == 0) return;
            if (!montado) { montado = true; puesto = a.Sujeto.transform.position; }
            corrido = Mathf.Max(corrido, a.DistanciaDelSujeto(puesto));
        }
        public override bool Cumplido(Arena a)
        {
            int suprimidos = 0;
            foreach (var e in a.Enemigos) if (ObrasDeTropa.FactorDeDispersion(e) > 1.5f) suprimidos++;
            return montado && corrido < 0.6f && suprimidos >= 2 && a.DanoDelSujeto() > 40;
        }
        public override string Detalle(Arena a) => $"tripode={a.Obras("tripode")} corrido={corrido:0.0} dano={a.DanoDelSujeto()}";
    }

    // ------------------------------------------------------------------ SOL-02: morterista
    [TipoDeTropa("apoyo-02")]
    public sealed class Soldado_Apoyo02 : SoldadoVida
    {
        const float Minima = 8f;
        static readonly AccionGoap[] acciones =
        {
            Acto("apartarse", 1f).Requiere(H.MuyCerca).Produce(H.MuyCerca, false),
            Acto("arrimarse", 3f).Requiere(H.EnRango, false).Produce(H.EnRango),
            Acto("tirar", 1f).Requiere(H.MuyCerca, false).Requiere(H.EnRango).Produce(H.Hecho),
        };

        public override EspecDeArma Especificacion => new EspecDeArma { Dano = 45, Rafaga = 1, Perdigones = 1, Cargador = 1, Cadencia = 0.5f, Velocidad = 0.09f, Gravedad = 14f, ArcoAlto = true, Radio = 3.5f, Recarga = 2.2f, Alcance = 40f };
        public override bool OcultaArmaDelJuego => true;
        public override WeaponKind[] ArmasDelJuego => new[] { WeaponKind.Pistol };

        // El blanco del mortero es el grupo mas apretado fuera del radio minimo, no el primero que aparece.
        Soldier Grupo()
        {
            var todos = ActorRegistry.All; Soldier mejor = null; float nota = 0f;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (!Vivo_(s) || s.Team == Yo.Team) continue;
                float d = Distancia(s.transform.position);
                if (d < Minima || d > Ficha.Alcance + 15f) continue;
                int vecinos = 0;
                for (int j = 0; j < todos.Count; j++)
                    if (Vivo_(todos[j]) && todos[j].Team != Yo.Team && (todos[j].transform.position - s.transform.position).sqrMagnitude < 12f) vecinos++;
                float n = vecinos * 100f - d;
                if (mejor == null || n > nota) { nota = n; mejor = s; }
            }
            return mejor;
        }

        protected override bool Decidir(float dt)
        {
            var cerca = Enemigo(Minima, 0f, false);
            var lejos = Grupo();
            if (cerca == null && lejos == null) return false;
            ulong h = H.Enemigo;
            if (cerca != null) h |= H.MuyCerca;
            if (lejos != null && Distancia(lejos.transform.position) <= Ficha.Alcance) h |= H.EnRango;
            int acto = Planear(acciones, h, H.Hecho, H.Hecho);
            if (acto == 0) { Estado = "apartandose"; Ir(Lejos(cerca.transform.position, 6f), 0.5f, dt, true); return true; }
            if (lejos == null) { Estado = "esperando"; Frenar(); return true; }
            if (acto == 1) { Estado = "acercandose"; Ir(lejos.transform.position, Ficha.Alcance * 0.9f, dt); return true; }
            Estado = "bombardeando"; Frenar(); Agacharse(false);
            var tubo = ObrasDeTropa.Buscar("mortero", Yo.Id);
            if (tubo == null) tubo = ObrasDeTropa.Crear("mortero", Yo, Yo.transform.position, 1f, 6f);
            tubo.Restante = 6f;
            if (Disparar(lejos.transform.position + Vector3.down * 0.6f, dt)) { var o = ObrasDeTropa.Crear("salva_mortero", Yo, lejos.transform.position, 3.5f, 8f); o.Usos = 1; }
            return true;
        }

        public override HechoDeArena Hecho() => new HechoParabola();
    }

    sealed class HechoParabola : HechoDeArena
    {
        Soldier pegado, lejano;
        float alturaMaxima;
        Vector3 caida;
        public override string Texto => "Se aparta del enemigo pegado sin tirarle cerca y bombardea en arco (>3 m de alto) al grupo de 26 m";
        public override float Segundos => 16f;
        public override void Montar(Arena a)
        {
            pegado = a.Enemigo(0f, 5f, 900); lejano = a.Enemigo(0f, 28f, 900); a.Enemigo(1.5f, 29f, 900);
            a.Muro(0f, 14f, 8f, 2.6f, 0.5f);   // el tiro tenso no pasa
        }
        public override void Paso(Arena a, float dt)
        {
            var activos = Projectile.ActiveInstances;
            for (int i = 0; i < activos.Count; i++)
                if (activos[i] != null && activos[i].gameObject.activeInHierarchy && activos[i].Gravity > 0f) { alturaMaxima = Mathf.Max(alturaMaxima, activos[i].transform.position.y - a.Origen.y); caida = activos[i].transform.position - a.Origen; }
        }
        public override bool Cumplido(Arena a) => a.DanoA(lejano) >= 45 && alturaMaxima > 3f && a.DistanciaDelSujeto(pegado.transform.position) >= 8f && a.Obras("salva_mortero") > 0;
        public override string Detalle(Arena a) => $"danoLejos={a.DanoA(lejano)} arco={alturaMaxima:0.0} separado={a.DistanciaDelSujeto(pegado.transform.position):0.0} ultimaBala={caida}";
    }

    // ------------------------------------------------------------------ SOL-03: antitanque
    [TipoDeTropa("apoyo-03")]
    public sealed class Soldado_Apoyo03 : SoldadoVida
    {
        static readonly AccionGoap[] acciones =
        {
            Acto("acechar", 2f).Requiere(H.EnRango, false).Produce(H.EnRango),
            Acto("reubicar", 1f).Requiere(H.Listo, false).Produce(H.Listo),
            Acto("tirar", 1f).Requiere(H.EnRango).Requiere(H.Listo).Produce(H.Hecho),
        };
        Vector3 nuevoSitio;
        bool porMoverse;

        public override EspecDeArma Especificacion => new EspecDeArma { Dano = 180, Rafaga = 1, Perdigones = 1, Cargador = 1, Cadencia = 1f, Velocidad = 0.2f, Radio = 1.6f, Recarga = 6f, Alcance = 34f, VsVehiculo = 4f };
        public override bool OcultaArmaDelJuego => true;
        public override WeaponKind[] ArmasDelJuego => new[] { WeaponKind.Rocket, WeaponKind.Pistol };

        // El mas blindado a la vista: la vida maxima manda, no la cercania.
        Soldier Blindado()
        {
            var todos = ActorRegistry.All; Soldier mejor = null; int vida = 0;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (!Vivo_(s) || s.Team == Yo.Team || Distancia(s.transform.position) > Ficha.Alcance + 20f || s.Health.MaxHealth <= vida) continue;
                mejor = s; vida = s.Health.MaxHealth;
            }
            return mejor;
        }

        protected override bool Decidir(float dt)
        {
            var presa = Blindado();
            if (presa == null) return false;
            ulong h = 0;
            if (Distancia(presa.transform.position) <= Ficha.Alcance && Ve(Centro(presa))) h |= H.EnRango;
            if (!porMoverse) h |= H.Listo;
            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0: Estado = "acechando"; Ir(presa.transform.position, Ficha.Alcance * 0.8f, dt); return true;
                case 1:
                    Estado = "reubicandose";
                    if (Ir(nuevoSitio, 0.6f, dt, true)) porMoverse = false;
                    return true;
                case 2:
                    Estado = "apuntando"; Frenar();
                    if (Disparar(presa, dt))
                    {
                        porMoverse = true;
                        var lado = Vector3.Cross(Vector3.up, (presa.transform.position - Yo.transform.position).normalized);
                        nuevoSitio = Yo.transform.position + lado * ((Arma.Disparos & 1) == 0 ? -6f : 6f);
                        ObrasDeTropa.Crear("estela_cohete", Yo, Yo.transform.position, 1f, 20f);
                    }
                    return true;
            }
            return false;
        }

        public override HechoDeArena Hecho() => new HechoPuas();
    }

    sealed class HechoPuas : HechoDeArena
    {
        Soldier blindado; Vector3 tiro; bool tiro_;
        public override string Texto => "Ignora a los blandos cercanos, le saca 150+ al blindado y se corre 4 m despues del tiro";
        public override void Montar(Arena a)
        {
            a.Enemigo(-6f, 14f, 100); a.Enemigo(7f, 16f, 100); blindado = a.Enemigo(0f, 26f, 900);
        }
        public override void Paso(Arena a, float dt) { if (!tiro_ && a.Obras("estela_cohete") > 0) { tiro_ = true; tiro = a.Sujeto.transform.position; } }
        public override bool Cumplido(Arena a) => tiro_ && a.DanoA(blindado) >= 150 && a.DistanciaDelSujeto(tiro) >= 4f;
        public override string Detalle(Arena a) => $"danoBlindado={a.DanoA(blindado)} corrido={(tiro_ ? a.DistanciaDelSujeto(tiro) : 0f):0.0}";
    }

    // ------------------------------------------------------------------ SOL-04: granadero rotativo
    [TipoDeTropa("apoyo-04")]
    public sealed class Soldado_Apoyo04 : SoldadoVida
    {
        static readonly AccionGoap[] acciones =
        {
            Acto("cerrar distancia", 2f).Requiere(H.EnRango, false).Produce(H.EnRango),
            Acto("salir del cuerpo a cuerpo", 1f).Requiere(H.MuyCerca).Produce(H.MuyCerca, false),
            Acto("descarga", 1f).Requiere(H.EnRango).Requiere(H.MuyCerca, false).Produce(H.Hecho),
        };

        public override EspecDeArma Especificacion => new EspecDeArma { Dano = 30, Rafaga = 3, Perdigones = 1, Cargador = 6, Cadencia = 1.4f, Dispersion = 4f, Velocidad = 0.08f, Gravedad = 16f, ArcoAlto = true, Radio = 2.4f, Recarga = 3.5f, Alcance = 22f };
        public override bool OcultaArmaDelJuego => true;
        public override WeaponKind[] ArmasDelJuego => new[] { WeaponKind.Shotgun, WeaponKind.Pistol };

        protected override bool Decidir(float dt)
        {
            var blanco = Enemigo(Ficha.Alcance + 15f, 0f, false);   // no necesita verlo: tira por encima
            if (blanco == null) return false;
            float d = Distancia(blanco.transform.position);
            ulong h = 0;
            if (d <= Ficha.Alcance) h |= H.EnRango;
            if (d < 5f) h |= H.MuyCerca;
            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0: Estado = "cerrando"; Ir(blanco.transform.position, Ficha.Alcance * 0.75f, dt); return true;
                case 1: Estado = "despegandose"; Ir(Lejos(blanco.transform.position, 6f), 0.5f, dt, true); return true;
                case 2:
                    Estado = "descargando"; Frenar();
                    if (Arma.Recargando) { Propio(); return true; }
                    if (Disparar(blanco.transform.position + Vector3.down * 0.5f, dt)) ObrasDeTropa.Crear("rafaga40", Yo, blanco.transform.position, 2.4f, 10f);
                    return true;
            }
            return false;
        }

        public override HechoDeArena Hecho() => new HechoRepique();
    }

    sealed class HechoRepique : HechoDeArena
    {
        Soldier a1, a2;
        public override string Texto => "Le pega a dos enemigos tapados por un muro a 17 m descargando de a tres";
        public override float Segundos => 16f;
        public override void Montar(Arena a) { a1 = a.Enemigo(-1f, 17f, 900); a2 = a.Enemigo(1f, 17.5f, 900); a.Muro(0f, 14.5f, 7f, 2.2f, 0.4f); }
        public override bool Cumplido(Arena a) => a.DanoA(a1) >= 30 && a.DanoA(a2) >= 30 && a.Obras("rafaga40") > 0 && a.Conducta.Arma.Proyectiles >= 3 * a.Conducta.Arma.Disparos && a.Conducta.Arma.Disparos > 0;
        public override string Detalle(Arena a) => $"dano={a.DanoA(a1)}/{a.DanoA(a2)} proyectiles={a.Conducta.Arma.Proyectiles}/{a.Conducta.Arma.Disparos}";
    }

    // ------------------------------------------------------------------ SOL-05: antiaereo
    [TipoDeTropa("apoyo-05")]
    public sealed class Soldado_Apoyo05 : SoldadoVida
    {
        static readonly AccionGoap[] acciones =
        {
            Acto("vigilar", 1f).Requiere(H.Observado, false).Produce(H.Hecho),
            Acto("lanzar", 1f).Requiere(H.Observado).Requiere(H.Listo).Produce(H.Hecho),
            Acto("seguir con la mira", 2f).Requiere(H.Observado).Requiere(H.Listo, false).Produce(H.Hecho),
        };
        Soldier volador;
        Projectile misil;

        public override EspecDeArma Especificacion => new EspecDeArma { Dano = 160, Rafaga = 1, Perdigones = 1, Cargador = 1, Cadencia = 1f, Velocidad = 0.14f, Radio = 2.5f, Recarga = 5f, Alcance = 60f, VsVehiculo = 3f };
        public override bool OcultaArmaDelJuego => true;
        public override WeaponKind[] ArmasDelJuego => new[] { WeaponKind.Rocket, WeaponKind.Pistol };

        protected override void Iniciar() => Arma.AlSalir = p => misil = p;

        static bool Vuela(Soldier s, float piso) => s.transform.position.y - piso > 3f;

        protected override bool Decidir(float dt)
        {
            float piso = Yo.transform.position.y - SoldierMotor.PivoteSobrePiso;
            var todos = ActorRegistry.All; volador = null; float mejor = Ficha.Alcance;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (!Vivo_(s) || s.Team == Yo.Team || !Vuela(s, piso)) continue;
                float d = Distancia(s.transform.position);
                if (d < mejor) { mejor = d; volador = s; }
            }
            Guiar(dt);
            ulong h = 0;
            if (volador != null) h |= H.Observado;
            if (!Arma.Recargando) h |= H.Listo;
            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0:
                    // Sin nada en el aire barre el cielo; contra tierra ni se molesta.
                    Estado = "vigilando_cielo"; Propio();
                    return Enemigo(12f) == null || Estado != null;
                case 1:
                    Estado = "lanzando"; Frenar();
                    if (Disparar(volador, dt)) ObrasDeTropa.Crear("misil_tierra_aire", Yo, volador.transform.position, 1f, 12f);
                    return true;
                case 2: Estado = "siguiendo"; Mirar(volador.transform.position, dt); Propio(); return true;
            }
            return false;
        }

        // El misil corrige el rumbo hacia el blanco mientras vuela.
        void Guiar(float dt)
        {
            if (misil == null || !misil.gameObject.activeInHierarchy || volador == null) return;
            var deseado = Centro(volador) - misil.transform.position;
            if (deseado.sqrMagnitude < 0.5f) return;
            misil.transform.rotation = Quaternion.RotateTowards(misil.transform.rotation, Quaternion.LookRotation(deseado), 240f * dt);
            misil.Redirigir(misil.transform.forward);
        }

        public override HechoDeArena Hecho() => new HechoCenit();
    }

    sealed class HechoCenit : HechoDeArena
    {
        Soldier volador, peaton;
        public override string Texto => "Con un peaton a 10 m y un aparato a 9 m de altura, derriba lo que vuela y no toca al peaton";
        public override void Montar(Arena a)
        {
            peaton = a.Enemigo(4f, 10f, 900);
            volador = a.Enemigo(-10f, 24f, 150); volador.transform.position += Vector3.up * 9f;
            var col = volador.GetComponent<CharacterController>(); if (col != null) col.enabled = true;
            a.Caminar(volador, 10f, 24f, 3f);
        }
        public override void Paso(Arena a, float dt)
        {
            if (volador == null || !volador.Health.IsAlive) return;
            var p = volador.transform.position; p.y = a.Origen.y + 9f + Arena.Pivote; volador.transform.position = p;
        }
        public override bool Cumplido(Arena a) => a.DanoA(volador) >= 120 && a.DanoA(peaton) == 0 && a.Obras("misil_tierra_aire") > 0;
        public override string Detalle(Arena a) => $"danoAire={a.DanoA(volador)} danoPeaton={a.DanoA(peaton)} misiles={a.Obras("misil_tierra_aire")}";
    }

    // ------------------------------------------------------------------ SOL-06: observador de artilleria
    [TipoDeTropa("apoyo-06")]
    public sealed class Soldado_Apoyo06 : SoldadoVida
    {
        static readonly AccionGoap[] acciones =
        {
            Acto("guardar distancia", 1f).Requiere(H.MuyCerca).Produce(H.MuyCerca, false),
            Acto("observar", 2f).Requiere(H.MuyCerca, false).Requiere(H.Listo, false).Produce(H.Hecho),
            Acto("pedir fuego", 1f).Requiere(H.MuyCerca, false).Requiere(H.Listo).Produce(H.Hecho),
        };
        float proximoPedido, pidiendo;

        public override EspecDeArma Especificacion => new EspecDeArma { Dano = 6, Rafaga = 1, Perdigones = 1, Cargador = 8, Cadencia = 0.8f, Dispersion = 3f, Velocidad = 1f, Recarga = 2f, Alcance = 12f };
        public override bool OcultaArmaDelJuego => true;
        public override WeaponKind[] ArmasDelJuego => new[] { WeaponKind.Pistol };

        protected override bool Decidir(float dt)
        {
            var blanco = Enemigo(Ficha.Alcance, 0f, false);
            if (blanco == null) return false;
            ulong h = 0;
            if (Distancia(blanco.transform.position) < 20f) h |= H.MuyCerca;
            if (Reloj >= proximoPedido) h |= H.Listo;
            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0: Estado = "alejandose"; pidiendo = 0f; Ir(Lejos(blanco.transform.position, 8f), 0.6f, dt, true); return true;
                case 1: Estado = "observando"; Frenar(); Mirar(blanco.transform.position, dt); Propio(); return true;
                case 2:
                    Estado = "pidiendo_fuego"; Frenar(); Mirar(blanco.transform.position, dt); Animar(Clips.Atacar);
                    pidiendo += dt;
                    if (pidiendo >= Ficha.Aviso) { pidiendo = 0f; proximoPedido = Reloj + 9f; Salva(blanco.transform.position); }
                    return true;
            }
            return false;
        }

        // Tres obuses que caen 3 s despues, cada medio segundo, alrededor del punto marcado.
        void Salva(Vector3 punto)
        {
            var quien = Yo;
            for (int i = 0; i < 3; i++)
            {
                var donde = punto + new Vector3((i - 1) * 2f, 0f, (i % 2) * 1.5f);
                var marca = ObrasDeTropa.Bloque("Marca_Artilleria", donde + Vector3.down * 0.75f, new Vector3(1.2f, 0.05f, 1.2f), Tinta.Rojo);
                var o = ObrasDeTropa.Crear("salva_artilleria", quien, donde, 3.5f, 3f + i * 0.5f, marca);
                o.AlTerminar = obra =>
                {
                    ObrasDeTropa.Explotar(quien, obra.Pos, obra.Radio, 40);
                    if (Application.isPlaying) SP.Vfx.Vfx.Explosion(obra.Pos, 1.4f);
                };
            }
        }

        public override HechoDeArena Hecho() => new HechoTrueno();
    }

    sealed class HechoTrueno : HechoDeArena
    {
        Soldier e1, e2;
        public override string Texto => "Sin disparar ni acercarse a menos de 20 m, le saca 60+ a un grupo tapado a 36 m con una salva diferida";
        public override float Segundos => 16f;
        public override void Montar(Arena a) { e1 = a.Enemigo(0f, 36f, 900); e2 = a.Enemigo(1.5f, 37f, 900); a.Muro(0f, 30f, 10f, 3f, 0.5f); }
        public override bool Cumplido(Arena a) => a.DanoA(e1) + a.DanoA(e2) >= 60 && a.Conducta.Arma.Disparos == 0 && a.DistanciaDelSujeto(e1.transform.position) >= 20f;
        public override string Detalle(Arena a) => $"dano={a.DanoA(e1) + a.DanoA(e2)} disparos={a.Conducta.Arma.Disparos}";
    }
}
