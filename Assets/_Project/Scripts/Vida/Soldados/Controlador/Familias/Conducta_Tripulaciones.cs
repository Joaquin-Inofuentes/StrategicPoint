using UnityEngine;
using SP.Actors;
using SP.Ai.Goap;
using SP.Combat;
using SP.Core;
using SP.Vida;

namespace SP.Vida.Tropa
{
    using H = HechosTropa;

    // ------------------------------------------------------------------ SOL-49: tanquista
    // Lleva la cuenta del castigo de cada companero y le cuelga un tramo de oruga (-40% de dano) al mas golpeado.
    [TipoDeTropa("tripulaciones-01")]
    public sealed class Soldado_Tripulaciones01 : SoldadoVida
    {
        const float Cerca = 1.9f, Colgar = 2.6f, Espera = 10f, Factor = 0.6f, CastigoMinimo = 12f;
        static readonly AccionGoap[] acciones =
        {
            Acto("llegar al castigado", 1f).Requiere(H.AliadoHerido).Requiere(H.ConCarga).Requiere(H.JuntoAlAliado, false).Produce(H.JuntoAlAliado),
            Acto("colgar tramo", 1f).Requiere(H.JuntoAlAliado).Requiere(H.ConCarga).Produce(H.Hecho),
            Acto("barrer con el subfusil", 2f).Requiere(H.EnRango).Produce(H.Hecho),
            Acto("espiar por el periscopio", 4f).Requiere(H.Enemigo).Produce(H.Hecho),
        };
        const int Cupo = 16;
        readonly Soldier[] quien = new Soldier[Cupo];
        readonly int[] vida = new int[Cupo];
        readonly float[] castigo = new float[Cupo];
        readonly bool[] blindado = new bool[Cupo];
        int anotados, tramos = 3, elegido = -1;
        float colgando, proximo;
        Vector3 mirador;
        bool retirandose;

        public override EspecDeArma Especificacion => new EspecDeArma { Dano = 10, Rafaga = 3, Perdigones = 1, Cargador = 24, Cadencia = 0.6f, Dispersion = 3f, Velocidad = 1f, Recarga = 3f, Alcance = 14f };
        public override bool OcultaArmaDelJuego => true;
        public override WeaponKind[] ArmasDelJuego => new[] { WeaponKind.Smg, WeaponKind.Pistol };

        void Anotar()
        {
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (!Vivo_(s) || s == Yo || s.Team != Yo.Team || Distancia(s.transform.position) > 30f) continue;
                int k = 0;
                while (k < anotados && quien[k] != s) k++;
                if (k == anotados) { if (k == Cupo) continue; quien[k] = s; vida[k] = s.Health.Current; castigo[k] = 0f; blindado[k] = false; anotados++; continue; }
                if (s.Health.Current < vida[k]) castigo[k] += vida[k] - s.Health.Current;
                vida[k] = s.Health.Current;
            }
        }

        int MasCastigado()
        {
            int mejor = -1;
            for (int k = 0; k < anotados; k++)
                if (!blindado[k] && Vivo_(quien[k]) && castigo[k] >= CastigoMinimo && Distancia(quien[k].transform.position) <= 30f && (mejor < 0 || castigo[k] > castigo[mejor])) mejor = k;
            return mejor;
        }

        void Soltar() { Yo.Motor.Retenido = false; colgando = 0f; }
        public override void AlMorir() => Soltar();

        protected override bool Decidir(float dt)
        {
            Anotar();
            var cerca = Enemigo(45f, 0f, false);
            if (elegido >= 0 && !Vivo_(quien[elegido])) { elegido = -1; Soltar(); }
            if (elegido < 0 && tramos > 0 && Reloj >= proximo) elegido = MasCastigado();
            if (cerca == null && elegido < 0) { Soltar(); return false; }

            ulong h = 0;
            if (tramos > 0) h |= H.ConCarga;
            if (elegido >= 0) h |= H.AliadoHerido;
            if (elegido >= 0 && Distancia(quien[elegido].transform.position) <= Cerca) h |= H.JuntoAlAliado;
            if (cerca != null) h |= H.Enemigo;
            if (cerca != null && Distancia(cerca.transform.position) <= Ficha.Alcance && Ve(Centro(cerca))) h |= H.EnRango;
            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0:
                    Estado = "llevando_eslabones"; Soltar(); Ir(quien[elegido].transform.position, Cerca - 0.2f, dt, true); return true;
                case 1:
                    Estado = "colgando"; Frenar(); Yo.Motor.Retenido = true;
                    Mirar(quien[elegido].transform.position, dt); Propio();
                    colgando += dt;
                    if (colgando >= Colgar)
                    {
                        Blindar(elegido);
                        var lejosDe = cerca != null ? cerca.transform.position : quien[elegido].transform.position + Yo.transform.forward;
                        mirador = Lejos(lejosDe, 7f); retirandose = true; proximo = Reloj + Espera; elegido = -1; Soltar();
                    }
                    return true;
                case 2:
                    Estado = "barriendo"; Soltar(); Frenar(); Disparar(cerca, dt); return true;
                case 3:
                    Soltar();
                    if (retirandose) { Estado = "a_cubierto"; if (Ir(mirador, 0.6f, dt, true)) retirandose = false; return true; }
                    Estado = "espiando"; Frenar(); Mirar(cerca.transform.position, dt); return true;
            }
            Soltar();
            return false;
        }

        void Blindar(int k)
        {
            var s = quien[k];
            blindado[k] = true; tramos--;
            ObrasDeTropa.Marcar(s, Factor, 60f);
            var tramo = new GameObject("Tramo_De_Oruga");
            tramo.transform.position = s.transform.position;
            for (int i = 0; i < 5; i++)
            {
                var b = ObrasDeTropa.Bloque("Eslabon", s.transform.position + new Vector3((i - 2) * 0.13f, 0.28f, 0.3f), new Vector3(0.11f, 0.16f, 0.06f), Tinta.GrisOscuro);
                b.transform.SetParent(tramo.transform, true);
            }
            var o = ObrasDeTropa.Crear("blindaje_oruga", Yo, s.transform.position, 1f, 60f, tramo);
            o.AlAvanzar = (ob, paso) => { if (s != null && ob.Objeto != null) { ob.Objeto.transform.position = s.transform.position; ob.Objeto.transform.rotation = s.transform.rotation; } };
        }

        public override HechoDeArena Hecho() => new HechoOruga();
    }

    sealed class HechoOruga : HechoDeArena
    {
        Soldier a1, a2;
        bool medido;
        int base1, base2;
        float desde = -1f;
        public override string Texto => "Con fuego igual sobre dos aliados y ya lejos, el blindado pierde entre 40% y 65% de lo que pierde el otro";
        public override float Segundos => 22f;
        public override void Montar(Arena a)
        {
            a1 = a.Aliado(-6f, 9f, 600); a2 = a.Aliado(6f, 9f, 600);
            var e1 = a.Enemigo(-6f, 32f, 900); var e2 = a.Enemigo(6f, 32f, 900);
            a.Disparale(e1, a1, 10, 1f); a.Disparale(e2, a2, 10, 1f);
        }
        public override void Paso(Arena a, float dt)
        {
            if (medido || a.Obras("blindaje_oruga") == 0) return;
            if (a.DistanciaDelSujeto(a1.transform.position) <= 5f || a.DistanciaDelSujeto(a2.transform.position) <= 5f) return;
            medido = true; base1 = a.DanoA(a1); base2 = a.DanoA(a2); desde = a.T;
        }
        float Razon(Arena a)
        {
            if (!medido || a.T - desde < 4.5f || ObrasDeTropa.Marcado(a1) == ObrasDeTropa.Marcado(a2)) return -1f;
            float d1 = a.DanoA(a1) - base1, d2 = a.DanoA(a2) - base2;
            float suyo = ObrasDeTropa.Marcado(a1) ? d1 : d2, otro = ObrasDeTropa.Marcado(a1) ? d2 : d1;
            return otro >= 30f ? suyo / otro : -1f;
        }
        public override bool Cumplido(Arena a) { float r = Razon(a); return r >= 0.40f && r <= 0.65f && a.Obras("blindaje_oruga") == 1; }
        public override string Detalle(Arena a) => $"tramos={a.Obras("blindaje_oruga")} razon={Razon(a):0.00} dano={a.DanoA(a1)}/{a.DanoA(a2)}";
    }

    // ------------------------------------------------------------------ SOL-50: piloto derribado
    // Evade hasta ganar distancia, tira la bengala, marca a sus perseguidores y espera donde los suyos lo buscan.
    [TipoDeTropa("tripulaciones-02")]
    public sealed class Soldado_Tripulaciones02 : SoldadoVida
    {
        const float Seguro = 14f, Marca = 18f;
        static readonly AccionGoap[] acciones =
        {
            Acto("evadir", 1f).Requiere(H.MuyCerca).Requiere(H.Desplegado, false).Produce(H.MuyCerca, false),
            Acto("lanzar bengala", 1f).Requiere(H.MuyCerca, false).Requiere(H.AliadoHerido).Requiere(H.Listo).Produce(H.Hecho),
            Acto("esperar el rescate", 1f).Requiere(H.Desplegado).Produce(H.Hecho),
            Acto("tirar con la pistola", 3f).Requiere(H.MuyCerca, false).Requiere(H.EnRango).Produce(H.Hecho),
            Acto("alejarse", 4f).Requiere(H.MuyCerca, false).Requiere(H.AliadoHerido, false).Requiere(H.EnRango, false).Produce(H.Hecho),
        };
        Obra bengala;
        float lanzando, listaDesde;

        public override EspecDeArma Especificacion => new EspecDeArma { Dano = 12, Rafaga = 1, Perdigones = 1, Cargador = 6, Cadencia = 1.1f, Dispersion = 3f, Velocidad = 0.6f, Recarga = 3f, Alcance = 20f };
        public override bool OcultaArmaDelJuego => true;
        public override WeaponKind[] ArmasDelJuego => new[] { WeaponKind.Pistol };

        protected override bool Decidir(float dt)
        {
            bool encendida = bengala != null && !bengala.Terminada;
            var enemigo = Enemigo(40f, 0f, false);
            bool caido = Yo.Health.Current < Yo.Health.MaxHealth * 0.7f;
            if (enemigo == null && !encendida) { lanzando = 0f; return false; }
            ulong h = 0;
            if (enemigo != null && Distancia(enemigo.transform.position) < Seguro) h |= H.MuyCerca;
            // Una vez que empezo a alzar la pistola la termina: el que se le viene encima ya no la frena.
            if (lanzando > 0f) h &= ~H.MuyCerca;
            if (caido || lanzando > 0f) h |= H.AliadoHerido;
            if (encendida) h |= H.Desplegado;
            if (Reloj >= listaDesde) h |= H.Listo;
            if (enemigo != null && Distancia(enemigo.transform.position) <= Ficha.Alcance && !caido) h |= H.EnRango;
            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0:
                    Estado = "evadiendo"; lanzando = 0f;
                    Ir(Lejos(enemigo.transform.position, 6f), 0.5f, dt, true); return true;
                case 1:
                    Estado = "lanzando_bengala"; Frenar(); Propio();
                    lanzando += dt;
                    if (lanzando >= 0.9f) { Encender(); lanzando = 0f; listaDesde = Reloj + 30f; }
                    return true;
                case 2:
                    Estado = "esperando_rescate"; Frenar(); Agacharse(false);
                    if (enemigo != null) Mirar(enemigo.transform.position, dt);
                    return true;
                case 3: Estado = "defendiendose"; Frenar(); Disparar(enemigo, dt); return true;
                case 4:
                    Estado = "alejandose";
                    if (Distancia(enemigo.transform.position) < Ficha.Alcance + 4f) Ir(Lejos(enemigo.transform.position, 6f), 0.5f, dt, true); else Frenar();
                    return true;
            }
            return false;
        }

        void Encender()
        {
            var donde = Yo.transform.position;
            var luz = ObrasDeTropa.Bloque("Bengala", donde + Vector3.up * 2f, new Vector3(0.35f, 0.35f, 0.35f), Tinta.Naranja);
            var humo = ObrasDeTropa.Bloque("Estela", donde + Vector3.up * 1.2f, new Vector3(0.07f, 1.4f, 0.07f), Tinta.Rojo);
            humo.transform.SetParent(luz.transform, true);
            bengala = ObrasDeTropa.Crear("bengala", Yo, donde, 5f, 25f, luz);
            bengala.AlAvanzar = (o, paso) => { if (o.Objeto != null) o.Objeto.transform.position = o.Pos + Vector3.up * Mathf.Min(7f, 2f + o.Edad * 8f); };
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (!Vivo_(s) || s == Yo) continue;
                var d = s.transform.position - donde; d.y = 0f;
                if (s.Team != Yo.Team) { if (d.magnitude <= Marca) ObrasDeTropa.Marcar(s, 1.25f, 15f); }
                else if (d.magnitude <= 60f && s.Brain != null && s.Brain.GoapAcudirA(donde)) bengala.Usos++;
            }
        }

        public override HechoDeArena Hecho() => new HechoBengala();
    }

    sealed class HechoBengala : HechoDeArena
    {
        Soldier a1, a2, perseguidor;
        bool llamados;
        public override string Texto => "Herido y perseguido, evade, lanza la bengala: dos aliados a 30 m llegan a menos de 5 m y el perseguidor queda marcado";
        public override float Segundos => 18f;
        public override void Montar(Arena a)
        {
            a.Sujeto.Health.RestaurarVida(Mathf.Max(1, a.Sujeto.Health.MaxHealth / 2));
            perseguidor = a.Enemigo(0f, 8f, 900);
            a1 = a.Aliado(-30f, -8f); a2 = a.Aliado(30f, -8f);
            a.Caminar(perseguidor, 0f, -2f, 1.5f);
        }
        public override void Paso(Arena a, float dt)
        {
            if (llamados) return;
            var o = ObrasDeTropa.Buscar("bengala", a.Sujeto.Id);
            if (o == null) return;
            llamados = true;
            var p = o.Pos - a.Origen;
            a.Caminar(a1, p.x - 2f, p.z, 5f); a.Caminar(a2, p.x + 2f, p.z, 5f);
        }
        bool Junto(Arena a, Soldier s) => a.DistanciaDelSujeto(s.transform.position) < 5f;
        public override bool Cumplido(Arena a) => llamados && Junto(a, a1) && Junto(a, a2) && ObrasDeTropa.Marcado(perseguidor) && a.Sujeto.Health.IsAlive;
        public override string Detalle(Arena a) => $"bengala={a.Obras("bengala")} aliados={a.DistanciaDelSujeto(a1.transform.position):0.0}/{a.DistanciaDelSujeto(a2.transform.position):0.0} marcado={ObrasDeTropa.Marcado(perseguidor)}";
    }

    // ------------------------------------------------------------------ SOL-51: artillero de puerta
    // Clava el afuste, fija un sector de 90 grados sobre las rutas enemigas y no dispara ni mira fuera de el.
    [TipoDeTropa("tripulaciones-03")]
    public sealed class Soldado_Tripulaciones03 : SoldadoVida
    {
        const float Clavado = 1.5f, Lento = 0.5f, MedioAngulo = 45f;
        static readonly AccionGoap[] acciones =
        {
            Acto("arrimar el afuste", 2f).Requiere(H.Desplegado, false).Requiere(H.EnRango, false).Produce(H.EnRango),
            Acto("clavar el afuste", 1f).Requiere(H.EnRango).Requiere(H.Desplegado, false).Produce(H.Desplegado),
            Acto("barrer el sector", 1f).Requiere(H.Desplegado).Requiere(H.Observado).Produce(H.Hecho),
            Acto("guardar el sector", 2f).Requiere(H.Desplegado).Requiere(H.Observado, false).Produce(H.Hecho),
        };
        const int Cupo = 16;
        readonly Soldier[] frenados = new Soldier[Cupo];
        Obra sector;
        Vector3 rumbo = Vector3.forward;
        float clavando, sinEnemigos;

        public override EspecDeArma Especificacion => new EspecDeArma { Dano = 8, Rafaga = 6, Perdigones = 1, Cargador = 150, Cadencia = 0.7f, Dispersion = 2.5f, Velocidad = 1f, Recarga = 4f, Alcance = 32f };
        public override bool OcultaArmaDelJuego => true;
        public override WeaponKind[] ArmasDelJuego => new[] { WeaponKind.Minigun, WeaponKind.Pistol };

        bool Dentro(Vector3 p)
        {
            var d = p - sector.Pos; d.y = 0f;
            return d.magnitude <= Ficha.Alcance && Vector3.Angle(rumbo, d) <= MedioAngulo;
        }

        bool Apuntable(Soldier s) => Vivo_(s) && s.Team != Yo.Team && Dentro(s.transform.position) && Ve(Centro(s));

        // Rutas: el sector que mas puntos del recorrido previsto de cada enemigo cubre.
        Vector3 ElegirSector()
        {
            var todos = ActorRegistry.All; Vector3 mejor = Yo.transform.forward; int nota = 0;
            for (int k = 0; k < 8; k++)
            {
                var u = Quaternion.Euler(0f, k * 45f, 0f) * Vector3.forward;
                int puntos = 0;
                for (int i = 0; i < todos.Count; i++)
                {
                    var s = todos[i];
                    if (!Vivo_(s) || s.Team == Yo.Team) continue;
                    for (int m = 0; m <= 10; m++)
                    {
                        var d = s.transform.position + s.transform.forward * (m * 4f) - Yo.transform.position; d.y = 0f;
                        if (d.magnitude <= Ficha.Alcance && Vector3.Angle(u, d) <= MedioAngulo) puntos++;
                    }
                }
                if (puntos > nota) { nota = puntos; mejor = u; }
            }
            mejor.y = 0f;
            return mejor.normalized;
        }

        protected override bool Decidir(float dt)
        {
            var cerca = Enemigo(45f, 0f, false);
            sinEnemigos = cerca == null ? sinEnemigos + dt : 0f;
            if (cerca == null && (sector == null || sinEnemigos > 3f)) { Levantar(); return false; }
            bool clavado = sector != null && !sector.Terminada;
            Soldier blanco = null;
            if (clavado)
            {
                // Barre: cada 0,8 s pasa al siguiente de los que estan dentro.
                var todos = ActorRegistry.All; int dentro = 0;
                for (int i = 0; i < todos.Count; i++) if (Apuntable(todos[i])) dentro++;
                int turno = dentro > 0 ? (int)(Reloj / 0.8f) % dentro : 0;
                for (int i = 0; i < todos.Count && blanco == null; i++) if (Apuntable(todos[i]) && turno-- == 0) blanco = todos[i];
            }
            ulong h = 0;
            if (clavado) h |= H.Desplegado;
            if (cerca != null && Distancia(cerca.transform.position) <= 34f) h |= H.EnRango;
            if (blanco != null) h |= H.Observado;
            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0: Estado = "arrimando"; Yo.Motor.Retenido = false; clavando = 0f; Ir(cerca.transform.position, 30f, dt); return true;
                case 1:
                    Estado = "clavando"; Frenar(); Yo.Motor.Retenido = true; Mirar(cerca.transform.position, dt); Propio();
                    clavando += dt;
                    if (clavando >= Clavado) Clavar();
                    return true;
                case 2: Sostener(); Estado = "barriendo_sector"; Disparar(blanco, dt); return true;
                case 3: Sostener(); Estado = "guardando_sector"; Mirar(Yo.transform.position + rumbo * 5f, dt); Animar(Clips.Atacar); return true;
            }
            return false;
        }

        void Sostener() { Frenar(); Yo.Motor.Retenido = true; sector.Restante = 0.5f; }

        void Clavar()
        {
            clavando = 0f;
            rumbo = ElegirSector();
            var marca = new GameObject("Sector_Prohibido");
            var suelo = Yo.transform.position + Vector3.down * (SoldierMotor.PivoteSobrePiso - 0.03f);
            marca.transform.position = suelo;
            marca.transform.rotation = Quaternion.LookRotation(rumbo);
            for (int lado = -1; lado <= 1; lado += 2)
            {
                var u = Quaternion.Euler(0f, lado * MedioAngulo, 0f) * rumbo;
                var linea = ObrasDeTropa.Bloque("Limite", suelo + u * 7f, new Vector3(0.12f, 0.04f, 12f), Tinta.Rojo);
                linea.transform.rotation = Quaternion.LookRotation(u);
                linea.transform.SetParent(marca.transform, true);
            }
            sector = ObrasDeTropa.Crear("sector", Yo, Yo.transform.position, Ficha.Alcance, 0.5f, marca);
            sector.AlAvanzar = Frenar_;
            sector.AlTerminar = o => SoltarFrenados();
        }

        // Quien esta en el sector marcha a la mitad.
        void Frenar_(Obra o, float dt)
        {
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (!Vivo_(s) || s.Team == o.Bando || s.Motor == null) continue;
                int k = System.Array.IndexOf(frenados, s);
                if (Dentro(s.transform.position))
                {
                    if (k < 0) { k = System.Array.IndexOf(frenados, null); if (k < 0) continue; frenados[k] = s; }
                    s.Motor.FactorDeBuff = Lento;
                }
                else if (k >= 0) { Restituir(s); frenados[k] = null; }
            }
        }

        static void Restituir(Soldier s) { if (s != null && s.Motor != null && Mathf.Approximately(s.Motor.FactorDeBuff, Lento)) s.Motor.FactorDeBuff = 1f; }
        void SoltarFrenados() { for (int k = 0; k < Cupo; k++) { Restituir(frenados[k]); frenados[k] = null; } }

        void Levantar()
        {
            Yo.Motor.Retenido = false; clavando = 0f;
            if (sector != null) { ObrasDeTropa.Retirar(sector); sector = null; }
        }
        public override void AlMorir() => Levantar();

        public override HechoDeArena Hecho() => new HechoAfuste();
    }

    sealed class HechoAfuste : HechoDeArena
    {
        readonly Soldier[] e = new Soldier[3];
        readonly float[] metrosDentro = new float[3], sDentro = new float[3], metrosFuera = new float[3], sFuera = new float[3];
        Vector3 puesto; bool clavado; float corrido;
        public override string Texto => "Clava el afuste: tres enemigos que cruzan su sector avanzan la mitad que fuera de el y reciben dano";
        public override float Segundos => 18f;
        public override void Montar(Arena a)
        {
            for (int i = 0; i < 3; i++) e[i] = a.Enemigo(-18f - i * 2f, 8f + i * 3f, 900);
        }
        public override void Paso(Arena a, float dt)
        {
            var o = ObrasDeTropa.Buscar("sector", a.Sujeto.Id);
            if (o != null && !clavado) { clavado = true; puesto = a.Sujeto.transform.position; }
            if (clavado) corrido = Mathf.Max(corrido, a.DistanciaDelSujeto(puesto));
            for (int i = 0; i < 3; i++)
            {
                if (e[i] == null || !e[i].Health.IsAlive) continue;
                var antes = e[i].transform.position;
                bool dentro = false;
                if (o != null && o.Objeto != null)
                {
                    var d = antes - o.Pos; d.y = 0f;
                    dentro = Vector3.Angle(o.Objeto.transform.forward, d) <= 45f && d.magnitude <= o.Radio;
                }
                Andar(e[i], dt);
                if (!clavado) continue;
                // Avance en su rumbo (+x). El juego puede correr de costado de golpe a un maniqui baleado: eso no es avanzar.
                float m = e[i].transform.position.x - antes.x;
                if (dentro) { metrosDentro[i] += m; sDentro[i] += dt; } else { metrosFuera[i] += m; sFuera[i] += dt; }
            }
        }
        static void Andar(Soldier s, float dt)
        {
            var motor = s.Motor;
            motor.SpeedMultiplier = 1f;
            // 3 m/s antes del freno: FactorDeBuff sigue contando (ahi esta el efecto del sector).
            float sinFreno = motor.MoveSpeed / Mathf.Max(0.01f, motor.FactorDeBuff);
            motor.SpeedMultiplier = 3f / Mathf.Max(0.1f, sinFreno);
            motor.LookTowards(s.transform.position + Vector3.right * 3f, dt);
            motor.Move(Vector3.right, dt);
        }
        float Razon(int i) => sDentro[i] >= 1.5f && sFuera[i] >= 1f ? (metrosDentro[i] / sDentro[i]) / Mathf.Max(0.01f, metrosFuera[i] / sFuera[i]) : -1f;
        public override bool Cumplido(Arena a)
        {
            if (!clavado || corrido > 1.5f) return false;
            for (int i = 0; i < 3; i++) { float r = Razon(i); if (r < 0f || r > 0.65f || a.DanoA(e[i]) <= 0) return false; }
            return true;
        }
        public override string Detalle(Arena a) => $"clavado={clavado} corrido={corrido:0.0} razon={Razon(0):0.00}/{Razon(1):0.00}/{Razon(2):0.00} dano={a.DanoA(e[0])}/{a.DanoA(e[1])}/{a.DanoA(e[2])}";
    }

    // ------------------------------------------------------------------ SOL-52: motociclista
    // Ciclo golpe y fuga: entra de frente con una rafaga, sale a 27 m por otro rumbo y vuelve a entrar.
    [TipoDeTropa("tripulaciones-04")]
    public sealed class Soldado_Tripulaciones04 : SoldadoVida
    {
        const float Moto = 10f, Entrada = 16f, Minima = 8f, Salida = 27f, Giro = 80f;
        static readonly AccionGoap[] acciones =
        {
            Acto("salir", 1f).Requiere(H.Hecho).Produce(H.Hecho, false),
            Acto("encarar", 2f).Requiere(H.Hecho, false).Requiere(H.EnRango, false).Produce(H.EnRango),
            Acto("pasar disparando", 1f).Requiere(H.Hecho, false).Requiere(H.EnRango).Produce(H.Observado),
        };
        Soldier presa;
        bool saliendo;
        float primerTiro = -1f;
        Vector3 punto;

        public override EspecDeArma Especificacion => new EspecDeArma { Dano = 11, Rafaga = 5, Perdigones = 1, Cargador = 30, Cadencia = 0.3f, Dispersion = 2f, Velocidad = 1f, Recarga = 1.5f, Alcance = 16f };
        public override bool OcultaArmaDelJuego => true;
        public override WeaponKind[] ArmasDelJuego => new[] { WeaponKind.Smg, WeaponKind.Pistol };

        void Velocidad_(float metrosPorSegundo)
        {
            Yo.Motor.SpeedMultiplier = 1f;
            Yo.Motor.SetRunning(true);
            float b = Yo.Motor.MoveSpeed;
            if (b > 0.01f) Yo.Motor.SpeedMultiplier = metrosPorSegundo / b;
        }

        void Apearse() { Yo.Motor.SpeedMultiplier = 1f; Yo.Motor.SetRunning(false); saliendo = false; primerTiro = -1f; presa = null; }
        public override void AlMorir() => Apearse();

        protected override bool Decidir(float dt)
        {
            if (!Vivo_(presa) || Distancia(presa.transform.position) > 60f) { presa = Enemigo(45f, 0f, false); saliendo = false; primerTiro = -1f; }
            if (presa == null) { if (Yo.Motor.SpeedMultiplier != 1f) Apearse(); return false; }
            float d = Distancia(presa.transform.position);
            ulong h = 0;
            if (saliendo) h |= H.Hecho;
            if (d <= Entrada) h |= H.EnRango;
            var meta = saliendo ? H.Hecho : H.Observado;
            // Montado, la postura de ataque es la de ir sentado: se pide en todo el recorrido.
            Animar(Clips.Atacar);
            switch (Planear(acciones, h, meta, saliendo ? 0UL : H.Observado))
            {
                case 0:
                    Estado = "fugando"; Velocidad_(Moto);
                    if (Ir(punto, 1.2f, dt, true)) saliendo = false;
                    return true;
                case 1: Estado = "encarando"; Velocidad_(Moto); Ir(presa.transform.position, Minima, dt, true); return true;
                case 2:
                    Estado = "pasada"; Velocidad_(Moto);
                    if (d > Minima) Ir(presa.transform.position, Minima, dt, true);
                    if (Disparar(presa, dt) && primerTiro < 0f) { primerTiro = Reloj; ObrasDeTropa.Crear("pasada_moto", Yo, Yo.transform.position, 1f, 30f); }
                    if (primerTiro >= 0f && (Reloj - primerTiro > 1f || d <= Minima + 0.5f)) Salir();
                    else if (d <= Minima + 0.5f && Reloj - UltimoDano < 1f) Salir();
                    return true;
            }
            return false;
        }

        void Salir()
        {
            var desde = Yo.transform.position - presa.transform.position; desde.y = 0f;
            desde = desde.sqrMagnitude > 0.01f ? desde.normalized : -Yo.transform.forward;
            punto = presa.transform.position + Quaternion.Euler(0f, Giro, 0f) * desde * Salida;
            punto.y = Yo.transform.position.y;
            saliendo = true; primerTiro = -1f;
        }

        public override HechoDeArena Hecho() => new HechoEscape();
    }

    sealed class HechoEscape : HechoDeArena
    {
        Soldier presa;
        readonly Vector3[] rumbos = new Vector3[3];
        int pasadas, danoAntes;
        bool lejos = true;
        public override string Texto => "Le pega tres veces al mismo enemigo desde rumbos separados mas de 60 grados, alejandose 25 m entre pasadas";
        public override float Segundos => 16f;
        public override void Montar(Arena a) { presa = a.Enemigo(0f, 22f, 900); }
        public override void Paso(Arena a, float dt)
        {
            var d = a.Sujeto.transform.position - presa.transform.position; d.y = 0f;
            if (d.magnitude >= 25f) lejos = true;
            int dano = a.DanoA(presa);
            if (dano > danoAntes && lejos && pasadas < 3)
            {
                bool nuevo = true;
                for (int i = 0; i < pasadas; i++) if (Vector3.Angle(rumbos[i], d) <= 60f) nuevo = false;
                if (nuevo) { rumbos[pasadas++] = d; lejos = false; }
            }
            danoAntes = dano;
        }
        public override bool Cumplido(Arena a) => pasadas >= 3 && a.Obras("pasada_moto") >= 3;
        public override string Detalle(Arena a) => $"pasadas={pasadas} rafagas={a.Obras("pasada_moto")} dano={a.DanoA(presa)}";
    }

    // ------------------------------------------------------------------ SOL-53: botero
    // Corre al grupo, vuelca el bote sobre las cabezas y lo apuntala: lo que cae en arco revienta contra el casco.
    [TipoDeTropa("tripulaciones-05")]
    public sealed class Soldado_Tripulaciones05 : SoldadoVida
    {
        const float Volcar = 0.9f, Techo = 2.3f;
        static readonly AccionGoap[] acciones =
        {
            Acto("correr al grupo", 1f).Requiere(H.AliadoHerido).Requiere(H.JuntoAlAliado, false).Produce(H.JuntoAlAliado),
            Acto("volcar el bote", 1f).Requiere(H.JuntoAlAliado).Requiere(H.Desplegado, false).Produce(H.Desplegado),
            Acto("sostener el techo", 1f).Requiere(H.Desplegado).Produce(H.Hecho),
            Acto("parapetarse", 3f).Requiere(H.BajoFuego).Requiere(H.AliadoHerido, false).Requiere(H.Desplegado, false).Produce(H.Desplegado),
        };
        Obra bote;
        float volcando, proximoRemazo;

        public override bool OcultaArmaDelJuego => true;
        public override WeaponKind[] ArmasDelJuego => new[] { WeaponKind.Pistol };

        // El grupo: el aliado con mas companeros encima, y el punto medio de ellos.
        bool Grupo(out Vector3 medio)
        {
            var todos = ActorRegistry.All; medio = default; int mejor = 0;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (!Vivo_(s) || s == Yo || s.Team != Yo.Team || Distancia(s.transform.position) > 25f) continue;
                Vector3 suma = default; int n = 0;
                for (int j = 0; j < todos.Count; j++)
                {
                    var o = todos[j];
                    if (Vivo_(o) && o != Yo && o.Team == Yo.Team && (o.transform.position - s.transform.position).sqrMagnitude < 9f) { suma += o.transform.position; n++; }
                }
                if (n > mejor) { mejor = n; medio = suma / n; }
            }
            return mejor > 0;
        }

        protected override bool Decidir(float dt)
        {
            var enemigo = Enemigo(45f, 0f, false);
            if (enemigo == null) { Levantar(); return false; }
            bool hayGrupo = Grupo(out var medio);
            bool puesto = bote != null && !bote.Terminada;
            if (puesto && hayGrupo) { var d = medio - bote.Pos; d.y = 0f; if (d.magnitude > 2.5f) { Levantar(); puesto = false; } }
            ulong h = 0;
            if (hayGrupo) h |= H.AliadoHerido;
            if (hayGrupo && Distancia(medio) <= 2.5f) h |= H.JuntoAlAliado;
            if (puesto) h |= H.Desplegado;
            if (BajoFuego) h |= H.BajoFuego;
            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0: Estado = "corriendo_al_grupo"; Yo.Motor.Retenido = false; volcando = 0f; Agacharse(false); Ir(medio, 2.4f, dt, true); return true;
                case 1: case 3:
                    Estado = "volcando_bote"; Frenar(); Yo.Motor.Retenido = true; Mirar(enemigo.transform.position, dt); Propio();
                    volcando += dt;
                    if (volcando >= Volcar) Poner(hayGrupo, medio);
                    return true;
                case 2:
                    Estado = "bajo_el_bote"; Frenar(); Yo.Motor.Retenido = true; bote.Restante = 1f;
                    Animar(Clips.Atacar); Mirar(enemigo.transform.position, dt);
                    if (Distancia(enemigo.transform.position) < 2.3f && Reloj >= proximoRemazo) { proximoRemazo = Reloj + 1.2f; enemigo.Health.TakeDamage(20, Yo.Id); }
                    return true;
            }
            // Sin grupo ni fuego encima: espera con el bote puesto en los hombros, de cara al peligro.
            Estado = "cargando_bote"; Yo.Motor.Retenido = false; Frenar(); Mirar(enemigo.transform.position, dt);
            return true;
        }

        // El techo se apuntala sobre el centro del grupo (el botero queda en el borde de abajo).
        void Poner(bool comoTecho, Vector3 medio)
        {
            volcando = 0f;
            var centro = comoTecho ? new Vector3(medio.x, Yo.transform.position.y, medio.z) : Yo.transform.position;
            var suelo = centro + Vector3.down * SoldierMotor.PivoteSobrePiso;
            var casco = new GameObject("Bote_Volcado");
            casco.transform.position = suelo;
            if (comoTecho)
            {
                Parte(casco, suelo + new Vector3(0f, 2.15f, 0f), new Vector3(1.2f, 0.12f, 3.4f), Tinta.Azul, false);
                Parte(casco, suelo + new Vector3(0f, 2.3f, 0f), new Vector3(0.6f, 0.2f, 2.8f), Tinta.Azul, false);
                Parte(casco, suelo + new Vector3(-0.85f, 2.02f, 0f), new Vector3(0.6f, 0.1f, 3f), Tinta.Madera, false);
                Parte(casco, suelo + new Vector3(0.85f, 2.02f, 0f), new Vector3(0.6f, 0.1f, 3f), Tinta.Madera, false);
                Parte(casco, suelo + new Vector3(0.45f, 1.05f, 0.4f), new Vector3(0.07f, 2.1f, 0.07f), Tinta.Madera, false);   // el remo de puntal
            }
            else
            {
                var u = Yo.transform.forward; u.y = 0f;
                var p = Parte(casco, suelo + u.normalized * 0.9f + Vector3.up * 0.4f, new Vector3(2.4f, 0.8f, 0.35f), Tinta.Azul, true);
                p.transform.rotation = Quaternion.LookRotation(u.normalized);
                Physics.SyncTransforms();
            }
            bote = ObrasDeTropa.Crear(comoTecho ? "bote" : "bote_parapeto", Yo, centro, Techo, 1f, casco);
            if (comoTecho) bote.AlAvanzar = Atajar;
        }

        static GameObject Parte(GameObject padre, Vector3 pos, Vector3 tam, Tinta tinta, bool solido)
        {
            var b = ObrasDeTropa.Bloque("Tabla", pos, tam, tinta, solido);
            b.transform.SetParent(padre.transform, true);
            return b;
        }

        // Todo proyectil enemigo en caida que vaya a tocar el piso bajo el casco se estrella contra el.
        static void Atajar(Obra o, float dt)
        {
            var balas = Projectile.ActiveInstances;
            for (int i = balas.Count - 1; i >= 0; i--)
            {
                var p = balas[i];
                if (p == null || p.Gravity <= 0f || p.BandoDelDueno == o.Bando) continue;
                var pos = p.transform.position; var v = p.Velocity;
                float alto = pos.y - o.Pos.y;
                if (v.y >= 0f || alto > 4.5f || alto < -1f) continue;
                float t = (v.y + Mathf.Sqrt(v.y * v.y + 2f * p.Gravity * Mathf.Max(0f, alto))) / p.Gravity;
                var caida = pos + new Vector3(v.x, 0f, v.z) * t - o.Pos; caida.y = 0f;
                if (caida.magnitude > o.Radio) continue;
                o.Usos++;
                if (Application.isPlaying) SP.Vfx.Vfx.Explosion(o.Pos + caida + Vector3.up * 1.6f, 0.8f);
                EventBus.Instance.Publish(new ProjectileReturnedEvent(p.InstanciaId));
                ProjectilePool.Activo.Release(p);
            }
        }

        void Levantar()
        {
            Yo.Motor.Retenido = false; volcando = 0f;
            if (bote != null) { ObrasDeTropa.Retirar(bote); bote = null; }
        }
        public override void AlMorir() => Levantar();

        public override HechoDeArena Hecho() => new HechoRemo();
    }

    sealed class HechoRemo : HechoDeArena
    {
        Soldier a1, a2, mortero;
        ArmaDeTropa arma;
        float proximo = 4.5f, ultimo;
        public override string Texto => "Tres obuses caen sobre dos aliados juntos que no se mueven y ninguno pierde vida";
        public override float Segundos => 14f;
        public override void Montar(Arena a)
        {
            a1 = a.Aliado(-1f, 8f); a2 = a.Aliado(1f, 8f);
            mortero = a.Enemigo(0f, 34f, 900);
            arma = new ArmaDeTropa(mortero, new EspecDeArma { Dano = 40, Rafaga = 1, Perdigones = 1, Cargador = 9, Cadencia = 1f, Velocidad = 0.09f, Gravedad = 14f, ArcoAlto = true, Radio = 3.5f, Recarga = 3f, Alcance = 40f });
        }
        public override void Paso(Arena a, float dt)
        {
            arma.Tick(dt);
            if (arma.Disparos >= 3 || a.T < proximo || !mortero.Health.IsAlive) return;
            var blanco = (arma.Disparos == 1 ? a2 : a1).transform.position + Vector3.down * 0.6f;
            var boca = mortero.transform.position + Vector3.up * 1.2f;
            if (arma.TryFire(boca, arma.Apuntar(boca, blanco))) { ultimo = a.T; proximo = a.T + 1.2f; }
        }
        public override bool Cumplido(Arena a) => arma.Disparos >= 3 && a.T - ultimo > 4.5f && a.DanoA(a1) == 0 && a.DanoA(a2) == 0 && a.Obras("bote") > 0;
        public override string Detalle(Arena a)
        {
            var o = ObrasDeTropa.Buscar("bote", a.Sujeto.Id);
            return $"obuses={arma.Disparos} atajados={(o != null ? o.Usos : 0)} dano={a.DanoA(a1)}/{a.DanoA(a2)}";
        }
    }

    // ------------------------------------------------------------------ SOL-54: paracaidista de carga
    // No pelea: busca al aliado herido o sin municion y le manda el contenedor por el aire desde lejos.
    [TipoDeTropa("tripulaciones-06")]
    public sealed class Soldado_Tripulaciones06 : SoldadoVida
    {
        const float Cerca = 17f, Lejano = 30f, Lanzado = 1.5f, Vuelo = 2.2f, Recarga = 20f;
        static readonly AccionGoap[] acciones =
        {
            Acto("guardar distancia", 1f).Requiere(H.MuyCerca).Produce(H.MuyCerca, false),
            Acto("acercarse al alcance", 2f).Requiere(H.AliadoHerido).Requiere(H.EnRango, false).Produce(H.EnRango),
            Acto("catapultar el contenedor", 1f).Requiere(H.AliadoHerido).Requiere(H.MuyCerca, false).Requiere(H.EnRango).Requiere(H.ConCarga).Produce(H.Hecho),
            Acto("recargar a resguardo", 2f).Requiere(H.MuyCerca, false).Requiere(H.ConCarga, false).Produce(H.Hecho),
        };
        Soldier destino;
        float lanzando, cargadoDesde;
        bool derribado;

        public override bool OcultaArmaDelJuego => true;
        public override WeaponKind[] ArmasDelJuego => new[] { WeaponKind.Pistol };

        static bool Vacio(Soldier s) => s.Weapon != null && s.Weapon.CurrentAmmo <= 0;

        Soldier Necesitado()
        {
            var todos = ActorRegistry.All; Soldier mejor = null; float nota = 0f;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (!Vivo_(s) || s == Yo || s.Team != Yo.Team || Distancia(s.transform.position) > 50f) continue;
                float v = (float)s.Health.Current / Mathf.Max(1, s.Health.MaxHealth);
                float n = (v < 0.6f ? 1f - v : 0f) + (Vacio(s) ? 0.5f : 0f);
                if (n > nota) { nota = n; mejor = s; }
            }
            return mejor;
        }

        protected override bool Decidir(float dt)
        {
            if (lanzando <= 0f) destino = Necesitado();
            else if (!Vivo_(destino)) { destino = null; lanzando = 0f; }
            var enemigo = Enemigo(45f, 0f, false);
            if (destino == null && (enemigo == null || Distancia(enemigo.transform.position) > 15f)) return false;
            var amenaza = enemigo != null && Distancia(enemigo.transform.position) < 15f ? enemigo : null;
            ulong h = 0;
            float d = destino != null ? Distancia(destino.transform.position) : 99f;
            if (amenaza != null || d < Cerca) h |= H.MuyCerca;
            if (destino != null) h |= H.AliadoHerido;
            if (d <= Lejano) h |= H.EnRango;
            if (Reloj >= cargadoDesde) h |= H.ConCarga;
            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0:
                    Estado = "despegandose"; lanzando = 0f;
                    Ir(Lejos(amenaza != null ? amenaza.transform.position : destino.transform.position, 6f), 0.5f, dt, true); return true;
                case 1: Estado = "buscando_angulo"; lanzando = 0f; Ir(destino.transform.position, Lejano - 2f, dt, true); return true;
                case 2:
                    // Se planta de espaldas al destino y lo catapulta por encima de la cabeza.
                    Estado = "catapultando"; Frenar(); Mirar(Yo.transform.position * 2f - destino.transform.position, dt); Propio();
                    lanzando += dt;
                    if (lanzando >= Lanzado) { Lanzar(destino); lanzando = 0f; cargadoDesde = Reloj + Recarga; }
                    return true;
                case 3: Estado = "cargando"; Frenar(); return true;
            }
            return false;
        }

        void Lanzar(Soldier s)
        {
            var quien = Yo;
            var desde = quien.transform.position + Vector3.up * 1.2f;
            var bulto = ObrasDeTropa.Bloque("Contenedor", desde, new Vector3(0.8f, 0.8f, 0.8f), Tinta.Caqui);
            var tela = ObrasDeTropa.Bloque("Paracaidas", desde + Vector3.up * 1.5f, new Vector3(1.9f, 0.25f, 1.9f), Tinta.Naranja);
            tela.transform.SetParent(bulto.transform, true);
            var o = ObrasDeTropa.Crear("contenedor_vuelo", quien, desde, 1.2f, Vuelo, bulto);
            derribado = false;
            o.AlAvanzar = (ob, paso) =>
            {
                var fin = s != null ? s.transform.position : ob.Pos;
                float k = Mathf.Clamp01(ob.Edad / Vuelo);
                var p = Vector3.Lerp(ob.Pos, fin, k) + Vector3.up * (8f * 4f * k * (1f - k));
                if (ob.Objeto != null) ob.Objeto.transform.position = p;
                var balas = Projectile.ActiveInstances;
                for (int i = 0; i < balas.Count; i++)
                    if (balas[i] != null && balas[i].BandoDelDueno != ob.Bando && (balas[i].transform.position - p).sqrMagnitude < ob.Radio * ob.Radio) derribado = true;
                if (derribado) ob.Restante = 0f;
            };
            o.AlTerminar = ob => { if (!derribado) Entregar(quien, s); };
        }

        static void Entregar(Soldier quien, Soldier s)
        {
            if (!Vivo_(s)) return;
            s.Health.Heal(50);
            if (s.Weapon != null) s.Weapon.RestaurarMunicion(s.Weapon.MagazineSize);
            var lado = s.transform.position + Vector3.right * 1.1f + Vector3.down * (SoldierMotor.PivoteSobrePiso - 0.4f);
            var parapeto = ObrasDeTropa.Bloque("Parapeto", lado, new Vector3(0.5f, 0.8f, 0.8f), Tinta.Caqui, true);
            ObrasDeTropa.Crear("entrega_bulto", quien, s.transform.position, 1.5f, 30f, parapeto);
        }

        public override HechoDeArena Hecho() => new HechoBulto();
    }

    sealed class HechoBulto : HechoDeArena
    {
        Soldier aliado;
        int vida0;
        float minima = 999f, altura;
        public override string Texto => "Sin acercarse a menos de 15 m le manda por el aire un contenedor a un aliado encerrado, vacio y herido";
        public override float Segundos => 14f;
        public override void Montar(Arena a)
        {
            aliado = a.Aliado(0f, 22f, 200, 0.3f);
            aliado.Weapon.RestaurarMunicion(0);
            vida0 = aliado.Health.Current;
            a.Muro(0f, 20.8f, 3f, 2.4f, 0.3f); a.Muro(0f, 23.4f, 3f, 2.4f, 0.3f);
            a.Muro(-1.6f, 22f, 0.3f, 2.4f, 2.9f); a.Muro(1.9f, 22f, 0.3f, 2.4f, 2.9f);
            a.Enemigo(0f, 44f, 900);
        }
        public override void Paso(Arena a, float dt)
        {
            minima = Mathf.Min(minima, a.DistanciaDelSujeto(aliado.transform.position));
            var o = ObrasDeTropa.Buscar("contenedor_vuelo", a.Sujeto.Id);
            if (o != null && o.Objeto != null) altura = Mathf.Max(altura, o.Objeto.transform.position.y - a.Origen.y);
        }
        public override bool Cumplido(Arena a) => a.Obras("entrega_bulto") > 0 && minima >= 15f && altura > 4f && aliado.Weapon.CurrentAmmo > 0 && aliado.Health.Current >= vida0 + 50;
        public override string Detalle(Arena a) => $"entregas={a.Obras("entrega_bulto")} minima={minima:0.0} altura={altura:0.0} vida={aliado.Health.Current - vida0} balas={aliado.Weapon.CurrentAmmo}";
    }
}
