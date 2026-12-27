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

    // Lo comun de la familia mando: ordenes a cerebros reales, buscar muros y rodearlos.
    static class MandoUtil
    {
        static readonly Collider[] cerca = new Collider[48];
        static readonly RaycastHit[] rayos = new RaycastHit[12];

        // Solo se le puede dar ordenes a quien tiene la IA andando (los maniquies no; el soldado del jugador tampoco).
        public static bool Obedece(Soldier s) => s != null && s.Brain != null && s.Brain.enabled && !s.Brain.Anulado && s.Brain.GoapPuedeDecidir;

        static bool EsMuro(Collider c, float piso) => c != null && !c.isTrigger && c.bounds.max.y > piso + 0.8f && c.bounds.min.y < piso + 0.8f
            && c.GetComponentInParent<Soldier>() == null;

        public static bool MuroCercano(Vector3 centro, float radio, out Bounds muro)
        {
            float piso = centro.y - SoldierMotor.PivoteSobrePiso, mejor = float.MaxValue;
            muro = default;
            int n = Physics.OverlapSphereNonAlloc(centro, radio, cerca, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++)
            {
                if (!EsMuro(cerca[i], piso)) continue;
                float d = (cerca[i].bounds.center - centro).sqrMagnitude;
                if (d < mejor) { mejor = d; muro = cerca[i].bounds; }
            }
            return mejor < float.MaxValue;
        }

        // Si un muro corta el camino, dos puntos por el costado opuesto a 'peligro' (ida por el primero). Devuelve cuantos puso.
        public static int Rodeo(Vector3 desde, Vector3 hasta, Vector3 peligro, Vector3[] puntos)
        {
            float piso = desde.y - SoldierMotor.PivoteSobrePiso;
            var a = new Vector3(desde.x, piso + 0.9f, desde.z);
            var d = new Vector3(hasta.x, piso + 0.9f, hasta.z) - a;
            float largo = d.magnitude;
            if (largo < 1f) return 0;
            int n = Physics.RaycastNonAlloc(a, d / largo, rayos, largo, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++)
            {
                if (!EsMuro(rayos[i].collider, piso)) continue;
                var b = rayos[i].collider.bounds;
                bool largoEnZ = b.extents.z >= b.extents.x;
                var eje = largoEnZ ? Vector3.forward : Vector3.right;
                var costado = largoEnZ ? Vector3.right : Vector3.forward;
                if (Vector3.Dot(b.center - peligro, costado) < 0f) costado = -costado;
                float semiLargo = (largoEnZ ? b.extents.z : b.extents.x) + 1.4f, semiAncho = (largoEnZ ? b.extents.x : b.extents.z) + 1.4f;
                var medio = new Vector3(b.center.x, desde.y, b.center.z) + costado * semiAncho;
                float signo = Vector3.Dot(desde - b.center, eje) < 0f ? -1f : 1f;
                puntos[0] = medio + eje * (signo * semiLargo);
                puntos[1] = medio - eje * (signo * semiLargo);
                return 2;
            }
            return 0;
        }
    }

    // ------------------------------------------------------------------ SOL-31: oficial
    [TipoDeTropa("mando-01")]
    public sealed class Soldado_Mando01 : SoldadoVida
    {
        static readonly AccionGoap[] acciones =
        {
            Acto("abrirse", 1f).Requiere(H.MuyCerca).Produce(H.MuyCerca, false),
            Acto("estudiar el fuego", 1f).Requiere(H.Observado, false).Produce(H.Observado),
            Acto("adelantarse", 2f).Requiere(H.EnRango, false).Produce(H.EnRango),
            Acto("senalar", 1f).Requiere(H.Observado).Requiere(H.EnRango).Requiere(H.Desplegado, false).Produce(H.Desplegado),
            Acto("sostener la orden", 1f).Requiere(H.Desplegado).Requiere(H.MuyCerca, false).Produce(H.Hecho),
        };
        readonly int[] quien = new int[12];
        readonly float[] cuanto = new float[12];
        IDisposable escucha;
        Soldier marcado;
        Obra orden;
        float observando, senalando, repetir;

        public override EspecDeArma Especificacion => new EspecDeArma { Dano = 9, Rafaga = 1, Perdigones = 1, Cargador = 8, Cadencia = 1.1f, Dispersion = 2f, Velocidad = 1f, Recarga = 2f, Alcance = 25f };
        public override bool OcultaArmaDelJuego => true;
        public override WeaponKind[] ArmasDelJuego => new[] { WeaponKind.Pistol };

        protected override void Iniciar() => escucha = EventBus.Instance.Subscribe<DamageTakenEvent>(Anotar);

        static Soldier PorId(int id)
        {
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++) if (todos[i] != null && todos[i].Id == id) return todos[i];
            return null;
        }

        // Quien le esta haciendo dano a los suyos.
        void Anotar(DamageTakenEvent e)
        {
            if (Vivo == null || Vivo.Conducta != this || Yo == null) { escucha?.Dispose(); escucha = null; return; }
            var atacante = PorId(e.AttackerId); var victima = PorId(e.TargetId);
            if (atacante == null || victima == null || atacante.Team == Yo.Team || victima.Team != Yo.Team || Distancia(victima.transform.position) > 30f) return;
            int libre = 0;
            for (int i = 0; i < quien.Length; i++)
            {
                if (quien[i] == e.AttackerId) { libre = i; break; }
                if (cuanto[i] < cuanto[libre]) libre = i;
            }
            if (quien[libre] != e.AttackerId) { quien[libre] = e.AttackerId; cuanto[libre] = 0f; }
            cuanto[libre] += e.Amount;
        }

        public override void AlMorir() { escucha?.Dispose(); escucha = null; }

        Soldier MasDanino()
        {
            Soldier mejor = null; float tope = 1f;
            for (int i = 0; i < quien.Length; i++)
            {
                if (cuanto[i] <= tope) continue;
                var s = PorId(quien[i]);
                if (s != null && Vivo_(s) && Distancia(s.transform.position) <= 45f) { mejor = s; tope = cuanto[i]; }
            }
            return mejor;
        }

        void Transmitir()
        {
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (s != Yo && Vivo_(s) && s.Team == Yo.Team && Distancia(s.transform.position) <= 20f && MandoUtil.Obedece(s)) s.Brain.GoapAtacar(marcado);
            }
        }

        protected override bool Decidir(float dt)
        {
            for (int i = 0; i < cuanto.Length; i++) cuanto[i] *= 1f - dt / 8f;
            // La orden no cambia hasta que el senalado cae.
            if (marcado != null && !Vivo_(marcado)) { ObrasDeTropa.Retirar(orden); orden = null; marcado = null; observando = 0f; senalando = 0f; }
            var cercano = Enemigo(45f, 0f, false);
            if (marcado == null && cercano == null) return false;
            var candidato = marcado != null ? marcado : MasDanino();
            if (candidato != null) observando += dt;
            var blanco = candidato != null ? candidato : cercano;
            ulong h = H.Enemigo;
            if (cercano != null && Distancia(cercano.transform.position) < 7f) h |= H.MuyCerca;
            if (candidato != null && observando >= 1.2f) h |= H.Observado;
            if (Distancia(blanco.transform.position) <= Ficha.Alcance) h |= H.EnRango;
            if (marcado != null) h |= H.Desplegado;
            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0: Estado = "abriendose"; Ir(Lejos(cercano.transform.position, 5f), 0.5f, dt, true); return true;
                case 1: Estado = "estudiando"; Frenar(); Mirar(blanco.transform.position, dt); return true;
                case 2: Estado = "adelantandose"; Ir(blanco.transform.position, Ficha.Alcance * 0.85f, dt); return true;
                case 3:
                    Estado = "senalando"; Frenar(); Mirar(candidato.transform.position, dt); Propio();
                    senalando += dt;
                    if (senalando >= 1.3f)   // el sable ya bajo
                    {
                        marcado = candidato; repetir = 0f;
                        orden = ObrasDeTropa.Crear("orden_foco", Yo, marcado.transform.position, 20f, 3f);
                        orden.Usos = marcado.Id;
                        Transmitir();
                    }
                    return true;
                case 4:
                    Estado = "foco_ordenado";
                    orden.Restante = 3f; orden.Pos = marcado.transform.position;
                    repetir += dt;
                    if (repetir >= 1f) { repetir = 0f; Transmitir(); }
                    senalando += dt;
                    if (senalando < 2.8f) { Frenar(); Mirar(marcado.transform.position, dt); Propio(); return true; }
                    if (Ve(Centro(marcado))) Disparar(marcado, dt); else Ir(marcado.transform.position, Ficha.Alcance * 0.6f, dt);
                    return true;
            }
            return false;
        }

        public override HechoDeArena Hecho() => new HechoSable();
    }

    sealed class HechoSable : HechoDeArena
    {
        readonly Soldier[] mios = new Soldier[3], suyos = new Soldier[3];
        readonly int[] alPeligroso = new int[3];
        float reloj, fuego, respuesta;
        bool ordenado, logrado;
        public override string Texto => "Tres aliados repartidos pasan a tirarle al enemigo que mas dano hacia, y cae primero";
        public override void Montar(Arena a)
        {
            mios[0] = a.Aliado(-6f, 4f, 400); mios[1] = a.Aliado(-1.5f, 3f, 400); mios[2] = a.Aliado(6f, 4f, 400);
            suyos[0] = a.Enemigo(-9f, 17f, 600); suyos[1] = a.Enemigo(2f, 20f, 250); suyos[2] = a.Enemigo(10f, 16f, 600);
        }
        public override void Paso(Arena a, float dt)
        {
            reloj += dt; fuego += dt; respuesta += dt;
            if (fuego >= 0.8f)
            {
                fuego = 0f;
                for (int i = 0; i < 3; i++)
                    if (suyos[i].Health.IsAlive && mios[i].Health.IsAlive) mios[i].Health.TakeDamage(i == 1 ? 11 : 3, suyos[i].Id);
            }
            var o = ObrasDeTropa.Buscar("orden_foco", a.Sujeto.Id);
            int foco = o != null ? o.Usos : -1;
            if (foco == suyos[1].Id) ordenado = true;
            if (respuesta < 0.5f) return;
            respuesta = 0f;
            for (int i = 0; i < 3; i++)
            {
                var blanco = suyos[i];
                for (int j = 0; j < 3; j++) if (suyos[j].Id == foco) blanco = suyos[j];
                if (!mios[i].Health.IsAlive || !blanco.Health.IsAlive) continue;
                if (blanco == suyos[1] && ordenado) alPeligroso[i]++;
                blanco.Health.TakeDamage(7, mios[i].Id);
            }
        }
        public override bool Cumplido(Arena a)
        {
            if (ordenado && !suyos[1].Health.IsAlive && suyos[0].Health.IsAlive && suyos[2].Health.IsAlive && a.Sujeto.Health.IsAlive
                && alPeligroso[0] > 0 && alPeligroso[1] > 0 && alPeligroso[2] > 0 && reloj <= 12f) logrado = true;
            return logrado;
        }
        public override string Detalle(Arena a) => $"ordenado={ordenado} vidaPeligroso={suyos[1].Health.Current} tirosDeCada={alPeligroso[0]}/{alPeligroso[1]}/{alPeligroso[2]} t={reloj:0.0}";
    }

    // ------------------------------------------------------------------ SOL-32: sargento
    [TipoDeTropa("mando-02")]
    public sealed class Soldado_Mando02 : SoldadoVida
    {
        const int Tope = 6;
        static readonly AccionGoap[] acciones =
        {
            Acto("trazar la linea", 1f).Requiere(H.Listo, false).Produce(H.Listo),
            Acto("repartir puestos", 1f).Requiere(H.Listo).Requiere(H.Desplegado, false).Produce(H.Desplegado),
            Acto("ponerse delante", 1f).Requiere(H.Desplegado).Requiere(H.EnPuesto, false).Produce(H.EnPuesto),
            Acto("sostener la linea", 1f).Requiere(H.Desplegado).Requiere(H.EnPuesto).Produce(H.Hecho),
        };
        readonly Soldier[] tropa = new Soldier[Tope];
        readonly Vector3[] puesto = new Vector3[Tope];
        readonly Obra[] obras = new Obra[Tope];
        readonly Vector3[] vuelta = new Vector3[2];
        Vector3 frente, rumbo = Vector3.forward;
        int cuantos, puntos, punto;
        float gritando;
        bool trazada, repartida;

        public override EspecDeArma Especificacion => new EspecDeArma { Dano = 12, Rafaga = 2, Perdigones = 1, Cargador = 24, Cadencia = 1.2f, Dispersion = 2f, Velocidad = 1f, Recarga = 2.5f, Alcance = 20f };
        public override bool OcultaArmaDelJuego => true;
        public override WeaponKind[] ArmasDelJuego => new[] { WeaponKind.Rifle, WeaponKind.Pistol };

        int Reunir(Soldier[] salida)
        {
            var todos = ActorRegistry.All; int n = 0;
            for (int i = 0; i < todos.Count && n < Tope; i++)
            {
                var s = todos[i];
                if (s != Yo && Vivo_(s) && s.Team == Yo.Team && Distancia(s.transform.position) <= 25f) { if (salida != null) salida[n] = s; n++; }
            }
            return n;
        }

        // Linea de a 2 m detras del muro mas proximo (o tres pasos detras de si), de cara al enemigo.
        void Trazar(Vector3 enemigo)
        {
            cuantos = Reunir(tropa);
            var yo = Yo.transform.position;
            rumbo = enemigo - yo; rumbo.y = 0f; rumbo.Normalize();
            var centro = yo - rumbo * 3f;
            float hondo = 0f;
            puntos = 0; punto = 0;
            frente = yo;
            if (MandoUtil.MuroCercano(yo, 16f, out var muro))
            {
                bool caraEnZ = muro.extents.x >= muro.extents.z;
                rumbo = caraEnZ ? Vector3.forward : Vector3.right;
                var c = new Vector3(muro.center.x, yo.y, muro.center.z);
                if (Vector3.Dot(enemigo - c, rumbo) < 0f) rumbo = -rumbo;
                hondo = caraEnZ ? muro.extents.z : muro.extents.x;
                centro = c - rumbo * (hondo + 1f);
                frente = c + rumbo * (hondo + 1.8f);
                var lado = Vector3.Cross(Vector3.up, rumbo);
                if (Vector3.Dot(yo - c, lado) < 0f) lado = -lado;
                float ancho = (caraEnZ ? muro.extents.x : muro.extents.z) + 1.5f;
                if (Vector3.Dot(yo - c, rumbo) < hondo) { vuelta[0] = c + lado * ancho - rumbo * (hondo + 1f); vuelta[1] = c + lado * ancho + rumbo * (hondo + 1.8f); puntos = 2; }
            }
            var eje = Vector3.Cross(Vector3.up, rumbo);
            // Cada uno al hueco que le queda del mismo lado: se ordenan por su posicion a lo largo de la linea y no se cruzan.
            for (int i = 1; i < cuantos; i++)
            {
                var s = tropa[i]; float k = Vector3.Dot(s.transform.position, eje); int j = i - 1;
                while (j >= 0 && Vector3.Dot(tropa[j].transform.position, eje) > k) { tropa[j + 1] = tropa[j]; j--; }
                tropa[j + 1] = s;
            }
            for (int i = 0; i < cuantos; i++) puesto[i] = centro + eje * ((i - (cuantos - 1) * 0.5f) * 2f);
            trazada = true; repartida = false; gritando = 0f;
        }

        void Sostener()
        {
            for (int i = 0; i < cuantos; i++)
                if (obras[i] != null && !obras[i].Terminada) obras[i].Restante = Vivo_(tropa[i]) ? 3f : 0f;
        }

        void Deshacer()
        {
            for (int i = 0; i < obras.Length; i++) { ObrasDeTropa.Retirar(obras[i]); obras[i] = null; }
            trazada = false; repartida = false;
        }

        protected override bool Decidir(float dt)
        {
            var enemigo = Enemigo(45f, 0f, false);
            int ahora = Reunir(null);
            if (enemigo == null || ahora < 2) { if (trazada) Deshacer(); return false; }
            if (trazada && ahora != cuantos) Deshacer();
            ulong h = H.Enemigo;
            if (trazada) h |= H.Listo;
            if (repartida) h |= H.Desplegado;
            if (trazada && puntos == punto && Distancia(frente) <= 0.8f) h |= H.EnPuesto;
            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0: Estado = "midiendo"; Frenar(); Trazar(enemigo.transform.position); return true;
                case 1:
                    Estado = "arengando"; Frenar(); Mirar(puesto[0] + rumbo * 2f, dt); Propio();
                    gritando += dt;
                    if (gritando >= 1f)
                    {
                        repartida = true;
                        for (int i = 0; i < cuantos; i++)
                        {
                            obras[i] = ObrasDeTropa.Crear("puesto", Yo, puesto[i], 0.5f, 3f);
                            obras[i].Usos = tropa[i].Id;
                            if (MandoUtil.Obedece(tropa[i])) tropa[i].Brain.GoapAcudirA(puesto[i]);
                        }
                    }
                    return true;
                case 2:
                    Estado = "poniendose_delante"; Sostener();
                    if (punto < puntos) { if (Ir(vuelta[punto], 0.7f, dt, true)) punto++; }
                    else Ir(frente, 0.6f, dt, true);
                    return true;
                case 3:
                    // Nunca se agacha ni se cubre: queda de pie delante, arengando y tirando.
                    Estado = "sosteniendo_linea"; Frenar(); Agacharse(false); Sostener();
                    gritando += dt;
                    if (Mathf.Repeat(gritando, 6f) < 3f || Distancia(enemigo.transform.position) > Ficha.Alcance) { Mirar(enemigo.transform.position, dt); Propio(); }
                    else Disparar(enemigo, dt);
                    return true;
            }
            return false;
        }

        public override HechoDeArena Hecho() => new HechoMegafono();
    }

    sealed class HechoMegafono : HechoDeArena
    {
        const float MuroZ = 7f;
        readonly float[] xs = new float[4];
        Soldier enemigo;
        float reloj, enLinea = -1f;
        bool logrado;
        public override string Texto => "Cuatro aliados desperdigados quedan en linea de a 2 m tras el muro en menos de 12 s y el queda delante";
        public override float Segundos => 16f;
        public override void Montar(Arena a)
        {
            a.Aliado(-9f, -3f, 300); a.Aliado(8f, -5f, 300); a.Aliado(-10f, 3f, 300); a.Aliado(11f, 2f, 300);
            enemigo = a.Enemigo(0f, 27f, 900);
            a.Muro(0f, MuroZ, 10f, 1.3f, 0.6f);
            a.Disparale(enemigo, a.Aliados[0], 3, 1f); a.Disparale(enemigo, a.Sujeto, 3, 1.5f);
        }
        public override void Paso(Arena a, float dt)
        {
            reloj += dt;
            var todas = ObrasDeTropa.Todas;
            for (int i = 0; i < todas.Count; i++)
            {
                var o = todas[i];
                if (o.Tipo != "puesto" || o.Duenio != a.Sujeto.Id) continue;
                for (int j = 0; j < a.Aliados.Count; j++)
                {
                    var s = a.Aliados[j];
                    if (s.Id != o.Usos || !s.Health.IsAlive) continue;
                    var p = s.transform.position; var destino = new Vector3(o.Pos.x, p.y, o.Pos.z);
                    s.transform.position = Vector3.MoveTowards(p, destino, 4f * dt);
                }
            }
        }
        bool Linea(Arena a)
        {
            for (int i = 0; i < 4; i++)
            {
                var p = a.Aliados[i].transform.position - a.Origen;
                if (!a.Aliados[i].Health.IsAlive || p.z > MuroZ - 0.5f || p.z < MuroZ - 2.2f || Mathf.Abs(p.x) > 5.5f) return false;
                xs[i] = p.x;
            }
            Array.Sort(xs);
            for (int i = 1; i < 4; i++) { float d = xs[i] - xs[i - 1]; if (d < 1.6f || d > 2.4f) return false; }
            return true;
        }
        public override bool Cumplido(Arena a)
        {
            bool linea = Linea(a);
            if (linea && enLinea < 0f) enLinea = reloj;
            if (linea && enLinea <= 12f && a.Obras("puesto") >= 4 && a.Sujeto.Health.IsAlive && a.Sujeto.transform.position.z - a.Origen.z > MuroZ + 0.8f) logrado = true;
            return logrado;
        }
        public override string Detalle(Arena a) => $"puestos={a.Obras("puesto")} lineaA={enLinea:0.0} sargentoZ={a.Sujeto.transform.position.z - a.Origen.z:0.0} t={reloj:0.0}";
    }

    // ------------------------------------------------------------------ SOL-33: abanderado
    [TipoDeTropa("mando-03")]
    public sealed class Soldado_Mando03 : SoldadoVida
    {
        const float Aura = 10f;
        static readonly AccionGoap[] acciones =
        {
            Acto("defender el pano", 1f).Requiere(H.MuyCerca).Produce(H.MuyCerca, false),
            Acto("avanzar con la bandera", 2f).Requiere(H.EnPuesto, false).Produce(H.EnPuesto),
            Acto("ondear", 1f).Requiere(H.EnPuesto).Requiere(H.MuyCerca, false).Produce(H.Hecho),
        };
        Vector3 destino;
        float proximaVuelta;
        bool conDestino;
        Obra aura;

        public override EspecDeArma Especificacion => new EspecDeArma { Dano = 10, Rafaga = 1, Perdigones = 1, Cargador = 8, Cadencia = 0.8f, Dispersion = 2.5f, Velocidad = 1f, Recarga = 2f, Alcance = 15f };
        public override bool OcultaArmaDelJuego => true;
        public override WeaponKind[] ArmasDelJuego => new[] { WeaponKind.Pistol };

        bool Mio(Soldier s) => s != Yo && Vivo_(s) && s.Team == Yo.Team;

        // El punto que deja mas aliados bajo la bandera, corrido un poco hacia el enemigo.
        bool Elegir(Vector3 enemigo)
        {
            var todos = ActorRegistry.All; int mejor = 0; float nota = float.MaxValue;
            for (int i = 0; i < todos.Count; i++)
            {
                if (!Mio(todos[i]) || Distancia(todos[i].transform.position) > 30f) continue;
                var semilla = todos[i].transform.position; var suma = Vector3.zero; int n = 0;
                for (int j = 0; j < todos.Count; j++)
                    if (Mio(todos[j]) && (todos[j].transform.position - semilla).sqrMagnitude <= 18f * 18f) { suma += todos[j].transform.position; n++; }
                var c = suma / n;
                var hacia = enemigo - c; hacia.y = 0f;
                c += hacia.normalized * 1.5f; c.y = Yo.transform.position.y;
                int cubre = 0;
                for (int j = 0; j < todos.Count; j++)
                    if (Mio(todos[j]) && (todos[j].transform.position - c).sqrMagnitude <= 81f) cubre++;
                float lejos = Distancia(c);
                if (cubre > mejor || (cubre == mejor && lejos < nota)) { mejor = cubre; nota = lejos; destino = c; }
            }
            return mejor > 0;
        }

        void Cubrir()
        {
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
                if (Mio(todos[i]) && Distancia(todos[i].transform.position) <= Aura) ObrasDeTropa.PonerDispersion(todos[i], 0.7f, 0.5f);
            if (aura == null || aura.Terminada) aura = ObrasDeTropa.Crear("aura_bandera", Yo, Yo.transform.position, Aura, 1f);
            aura.Restante = 1f; aura.Pos = Yo.transform.position;
        }

        protected override bool Decidir(float dt)
        {
            var enemigo = Enemigo(50f, 0f, false);
            if (enemigo == null) return false;
            if (Reloj >= proximaVuelta) { proximaVuelta = Reloj + 1f; conDestino = Elegir(enemigo.transform.position); }
            if (!conDestino) return false;
            Cubrir();
            ulong h = H.Enemigo;
            if (Distancia(enemigo.transform.position) < 7f) h |= H.MuyCerca;
            if (Distancia(destino) <= 0.8f) h |= H.EnPuesto;
            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0: Estado = "defendiendo"; Frenar(); Disparar(enemigo, dt); return true;
                case 1: Estado = "avanzando_bandera"; Ir(destino, 0.6f, dt, true); return true;
                case 2: Estado = "ondeando"; Frenar(); Agacharse(false); Mirar(enemigo.transform.position, dt); Propio(); return true;
            }
            return false;
        }

        public override HechoDeArena Hecho() => new HechoEstandarte();
    }

    sealed class HechoEstandarte : HechoDeArena
    {
        readonly Soldier[] juntos = new Soldier[3];
        Soldier aislado;
        bool logrado;
        public override string Texto => "Camina hasta cubrir a tres aliados desperdigados (dispersion x0,7) y el cuarto aislado no la recibe";
        public override void Montar(Arena a)
        {
            juntos[0] = a.Aliado(-7f, 12f); juntos[1] = a.Aliado(7f, 13f); juntos[2] = a.Aliado(0f, 20f);
            aislado = a.Aliado(-24f, -4f);
            a.Enemigo(0f, 40f, 900);
        }
        public override bool Cumplido(Arena a)
        {
            if (logrado) return true;
            foreach (var s in juntos) if (ObrasDeTropa.FactorDeDispersion(s) > 0.71f || a.DistanciaDelSujeto(s.transform.position) > 10f) return false;
            logrado = ObrasDeTropa.FactorDeDispersion(aislado) > 0.99f && a.Obras("aura_bandera") > 0 && a.DistanciaDelSujeto(a.Origen) >= 6f && a.Sujeto.Health.IsAlive;
            return logrado;
        }
        public override string Detalle(Arena a) => $"disp={ObrasDeTropa.FactorDeDispersion(juntos[0]):0.0}/{ObrasDeTropa.FactorDeDispersion(juntos[1]):0.0}/{ObrasDeTropa.FactorDeDispersion(juntos[2]):0.0} aislado={ObrasDeTropa.FactorDeDispersion(aislado):0.0} camino={a.DistanciaDelSujeto(a.Origen):0.0}";
    }

    // ------------------------------------------------------------------ SOL-34: policia militar
    [TipoDeTropa("mando-04")]
    public sealed class Soldado_Mando04 : SoldadoVida
    {
        const int Seguidos = 16;
        const float Corriendo = 2f;
        static readonly AccionGoap[] acciones =
        {
            Acto("porrazo", 1f).Requiere(H.MuyCerca).Produce(H.MuyCerca, false),
            Acto("cortarle el paso", 2f).Requiere(H.EnRango, false).Produce(H.EnRango),
            Acto("plantar la paleta", 1f).Requiere(H.EnRango).Requiere(H.Listo).Produce(H.Hecho),
            Acto("vigilar el paso", 1f).Requiere(H.MuyCerca, false).Requiere(H.Listo, false).Produce(H.Hecho),
        };
        readonly int[] ids = new int[Seguidos];
        readonly float[] antes = new float[Seguidos], avance = new float[Seguidos];
        float reloj, muestra, alzando, proximoAlto, proximoGolpe;
        Obra alto;
        Soldier detenido;

        public override EspecDeArma Especificacion => new EspecDeArma { Dano = 8, Rafaga = 1, Perdigones = 1, Cargador = 8, Cadencia = 1f, Dispersion = 3f, Velocidad = 1f, Recarga = 2f, Alcance = 8f };
        public override bool OcultaArmaDelJuego => true;
        public override WeaponKind[] ArmasDelJuego => new[] { WeaponKind.Pistol };

        Soldier Amparado(Vector3 de)
        {
            var todos = ActorRegistry.All; Soldier mejor = null; float d0 = 30f * 30f;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (!Vivo_(s) || s == Yo || s.Team != Yo.Team) continue;
                float d = (s.transform.position - de).sqrMagnitude;
                if (d < d0) { d0 = d; mejor = s; }
            }
            return mejor;
        }

        // Cada cuarto de segundo mide cuanto se acerco cada enemigo a alguno de los suyos; devuelve el mas veloz.
        Soldier Corredor(float dt)
        {
            muestra += dt;
            bool medir = muestra >= 0.25f;
            var todos = ActorRegistry.All; Soldier mejor = null; float tope = Corriendo;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (!Vivo_(s) || s.Team == Yo.Team || s.Motor.Atado || Distancia(s.transform.position) > 45f) continue;
                var a = Amparado(s.transform.position);
                if (a == null) continue;
                float d = Vector3.Distance(s.transform.position, a.transform.position);
                int k = s.Id & (Seguidos - 1);
                if (ids[k] != s.Id) { ids[k] = s.Id; antes[k] = d; avance[k] = 0f; }
                else if (medir) { avance[k] = (antes[k] - d) / muestra; antes[k] = d; }
                if (avance[k] > tope) { tope = avance[k]; mejor = s; }
            }
            if (medir) muestra = 0f;
            return mejor;
        }

        void Detener(Soldier s)
        {
            detenido = s; s.Motor.Atado = true;
            alto = ObrasDeTropa.Crear("alto", Yo, s.transform.position, 1f, 3f);
            alto.Usos = s.Id;
            var motor = s.Motor;
            alto.AlTerminar = _ => { if (motor != null) motor.Atado = false; };
            proximoAlto = reloj + 6f;
        }

        protected override bool Decidir(float dt)
        {
            reloj += dt;
            var corre = Corredor(dt);
            bool reteniendo = alto != null && !alto.Terminada && Vivo_(detenido);
            var blanco = reteniendo ? detenido : corre != null ? corre : Enemigo(30f);
            if (blanco == null) { alzando = 0f; return false; }
            float d = Distancia(blanco.transform.position);
            ulong h = H.Enemigo;
            if (d < 2.2f && !blanco.Motor.Atado) h |= H.MuyCerca;
            if (corre == null || d <= Ficha.Alcance) h |= H.EnRango;
            if (corre != null && !reteniendo && reloj >= proximoAlto) h |= H.Listo;
            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0:
                    Estado = "a_porrazos"; Frenar(); Mirar(blanco.transform.position, dt); Animar(Clips.Atacar);
                    if (reloj >= proximoGolpe) { proximoGolpe = reloj + 0.9f; blanco.Health.TakeDamage(14, Yo.Id); }
                    return true;
                case 1:
                {
                    Estado = "cortando_el_paso"; alzando = 0f;
                    var a = Amparado(blanco.transform.position);
                    var u = blanco.transform.position - a.transform.position; u.y = 0f;
                    Ir(a.transform.position + u.normalized * Mathf.Min(4f, u.magnitude * 0.5f), 0.6f, dt, true);
                    return true;
                }
                case 2:
                    Estado = "alto"; Frenar(); Mirar(blanco.transform.position, dt); Animar(Clips.Atacar);
                    alzando += dt;
                    if (alzando >= Ficha.Aviso) { alzando = 0f; Detener(blanco); }
                    return true;
                case 3: Estado = "controlando"; Frenar(); Mirar(blanco.transform.position, dt); Propio(); return true;
            }
            return false;
        }

        public override HechoDeArena Hecho() => new HechoSilbato();
    }

    sealed class HechoSilbato : HechoDeArena
    {
        Soldier amparado, corredor, paseante;
        float parado, distancia = 99f;
        bool llego, logrado;
        public override string Texto => "Al que corre hacia un aliado lo deja clavado 3 s a menos de 8 m, sin herirlo, y no llega";
        public override void Montar(Arena a)
        {
            amparado = a.Aliado(9f, 1f, 300);
            corredor = a.Enemigo(9f, 27f, 300); paseante = a.Enemigo(-9f, 24f, 300);
        }
        void Mover(Soldier s, float velocidad, float dt)
        {
            var p = s.transform.position; var destino = new Vector3(amparado.transform.position.x, p.y, amparado.transform.position.z);
            if (!s.Motor.Atado && s.Health.IsAlive && Vector3.Distance(p, destino) > 1.2f) s.transform.position = Vector3.MoveTowards(p, destino, velocidad * dt);
        }
        public override void Paso(Arena a, float dt)
        {
            Mover(corredor, 4f, dt); Mover(paseante, 0.8f, dt);
            if (Vector3.Distance(corredor.transform.position, amparado.transform.position) < 2.5f) llego = true;
            var o = ObrasDeTropa.Buscar("alto", a.Sujeto.Id);
            if (corredor.Motor.Atado && o != null && o.Usos == corredor.Id)
            {
                if (parado == 0f) distancia = a.DistanciaDelSujeto(corredor.transform.position);
                parado += dt;
            }
            else if (!logrado) parado = 0f;
        }
        public override bool Cumplido(Arena a)
        {
            if (parado >= 2.85f && distancia < 8f && !llego && a.DanoA(corredor) == 0 && a.Sujeto.Health.IsAlive && amparado.Health.IsAlive) logrado = true;
            return logrado;
        }
        public override string Detalle(Arena a) => $"parado={parado:0.0} dist={distancia:0.0} llego={llego} dano={a.DanoA(corredor)}";
    }

    // ------------------------------------------------------------------ SOL-35: mensajero
    [TipoDeTropa("mando-05")]
    public sealed class Soldado_Mando05 : SoldadoVida
    {
        static readonly AccionGoap[] acciones =
        {
            Acto("tomar el parte", 1f).Requiere(H.ConCarga, false).Produce(H.ConCarga),
            Acto("correr al aislado", 2f).Requiere(H.ConCarga).Requiere(H.JuntoAlAliado, false).Produce(H.JuntoAlAliado),
            Acto("entregar", 1f).Requiere(H.ConCarga).Requiere(H.JuntoAlAliado).Requiere(H.Desplegado, false).Produce(H.Desplegado),
            Acto("volver", 1f).Requiere(H.Desplegado).Produce(H.Hecho),
        };
        readonly Vector3[] desvio = new Vector3[2];
        Soldier emisor, destino;
        int puntos, punto, ultimo = -1;
        float entregando, olvidar;
        bool entregado, atendido;

        public override EspecDeArma Especificacion => new EspecDeArma { Dano = 8, Rafaga = 1, Perdigones = 1, Cargador = 8, Cadencia = 0.8f, Dispersion = 3f, Velocidad = 1f, Recarga = 2f, Alcance = 12f };
        public override bool OcultaArmaDelJuego => true;
        public override WeaponKind[] ArmasDelJuego => new[] { WeaponKind.Pistol };

        // Emisor: el aliado que tiene al lado. Destinatario: el que mas lejos quedo, sin nadie que le haga llegar la voz.
        bool Encargo(Vector3 peligro)
        {
            emisor = AliadoCercano(8f);
            if (emisor == null) return false;
            var todos = ActorRegistry.All; float lejos = 15f; destino = null;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (!Vivo_(s) || s == Yo || s == emisor || s.Team != Yo.Team || s.Id == ultimo) continue;
                float d = Vector3.Distance(s.transform.position, emisor.transform.position);
                if (d > lejos && d < 80f) { lejos = d; destino = s; }
            }
            if (destino == null) return false;
            punto = 0; puntos = MandoUtil.Rodeo(Yo.transform.position, destino.transform.position, peligro, desvio);
            entregado = false; entregando = 0f;
            return true;
        }

        // Corre por el desvio y despues al punto final; true al llegar.
        bool Correr(Vector3 meta, float umbral, float dt)
        {
            if (punto < puntos) { if (Ir(desvio[punto], 0.8f, dt, true)) punto++; return false; }
            return Ir(meta, umbral, dt, true);
        }

        void Soltar() { Yo.Motor.FactorDeClase = 1f; emisor = null; destino = null; }

        protected override bool Decidir(float dt)
        {
            if (Reloj >= olvidar) ultimo = -1;
            var enemigo = Enemigo(60f, 0f, false);
            bool enViaje = destino != null && (entregado || Vivo_(destino));
            if (!enViaje && destino != null) Soltar();
            if (!enViaje && (enemigo == null || atendido && Reloj < olvidar || AliadoCercano(8f) == null)) return false;
            ulong h = 0;
            if (enViaje) h |= H.ConCarga;
            if (entregado) h |= H.Desplegado | H.JuntoAlAliado;
            // El cerebro separa a los companeros hasta 3,2 m (RadioDeSeparacion): "junto" es a esa distancia, y ya entregando no
            // vuelve a correr porque lo empujen unos centimetros.
            else if (enViaje && Distancia(destino.transform.position) <= (entregando > 0f ? 4.5f : 3.5f)) h |= H.JuntoAlAliado;
            var peligro = enemigo != null ? enemigo.transform.position : Yo.transform.position + Yo.transform.forward * 20f;
            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0:
                    if (!Encargo(peligro)) return false;
                    Estado = "tomando_parte"; atendido = false; return true;
                case 1:
                    Estado = "llevando_parte"; Yo.Motor.FactorDeClase = 1.4f; Agacharse(false);
                    Correr(destino.transform.position, 3.3f, dt);
                    return true;
                case 2:
                    Estado = "entregando"; Frenar(); Mirar(destino.transform.position, dt); Propio();
                    entregando += dt;
                    if (entregando >= 0.9f)
                    {
                        entregado = true; ultimo = destino.Id;
                        var parte = ObrasDeTropa.Crear("parte", Yo, destino.transform.position, 1f, 15f);
                        parte.Usos = destino.Id;
                        if (enemigo != null)
                        {
                            ObrasDeTropa.Marcar(enemigo, 1.2f, 15f);
                            if (MandoUtil.Obedece(destino)) destino.Brain.GoapAtacar(enemigo);
                        }
                        punto = 0; puntos = MandoUtil.Rodeo(Yo.transform.position, emisor.transform.position, peligro, desvio);
                    }
                    return true;
                case 3:
                    Estado = "volviendo"; Yo.Motor.FactorDeClase = 1.4f;
                    if (!Vivo_(emisor) || Correr(emisor.transform.position, 3.4f, dt)) { atendido = true; olvidar = Reloj + 20f; Soltar(); }
                    return true;
            }
            return false;
        }

        public override HechoDeArena Hecho() => new HechoPaloma();
    }

    sealed class HechoPaloma : HechoDeArena
    {
        Soldier emisor, aislado, tirador;
        ArmaDeTropa arma;
        float reloj, vuelta = -1f;
        bool llego, logrado;
        public override string Texto => "Lleva el parte a un aliado a 30 m y vuelve junto al emisor en menos de 12 s, bajo fuego y sin parar a tirar";
        public override float Segundos => 16f;
        public override void Montar(Arena a)
        {
            emisor = a.Aliado(0f, -3f, 300); aislado = a.Aliado(0f, 27f, 300);
            tirador = a.Enemigo(-18f, 12f, 900);
            a.Muro(0f, 12f, 1f, 2.2f, 16f);
            var e = EspecDeArma.Fusil; e.Cadencia = 1.5f; e.Dano = 10; e.Dispersion = 0f;
            arma = new ArmaDeTropa(tirador, e);
        }
        public override void Paso(Arena a, float dt)
        {
            reloj += dt;
            arma.Tick(dt);
            var boca = tirador.transform.position + Vector3.up * 0.5f + tirador.transform.forward * 0.65f;
            if (reloj > 0.5f && a.Sujeto.Health.IsAlive) arma.TryFire(boca, arma.Apuntar(boca, SoldadoVida.Centro(a.Sujeto)));
            var o = ObrasDeTropa.Buscar("parte", a.Sujeto.Id);
            if (o != null && o.Usos == aislado.Id && a.DistanciaDelSujeto(aislado.transform.position) <= 4f) llego = true;
            if (llego && vuelta < 0f && a.DistanciaDelSujeto(emisor.transform.position) <= 4f) vuelta = reloj;
        }
        public override bool Cumplido(Arena a)
        {
            if (vuelta >= 0f && vuelta <= 12f && arma.Disparos > 0 && a.Conducta.Arma.Disparos == 0 && a.Sujeto.Health.IsAlive) logrado = true;
            return logrado;
        }
        public override string Detalle(Arena a) => $"llego={llego} vueltaA={vuelta:0.0} tirosRecibibles={arma.Disparos} vida={a.Sujeto.Health.Current} t={reloj:0.0}";
    }

    // ------------------------------------------------------------------ SOL-36: operador de dron
    [TipoDeTropa("mando-06")]
    public sealed class Soldado_Mando06 : SoldadoVida
    {
        const float Altura = 6f, Velocidad = 11f;
        static readonly AccionGoap[] acciones =
        {
            Acto("replegarse", 1f).Requiere(H.MuyCerca).Produce(H.MuyCerca, false),
            Acto("recargar el dron", 1f).Requiere(H.Listo, false).Requiere(H.Desplegado, false).Produce(H.Hecho),
            Acto("despegar", 1f).Requiere(H.MuyCerca, false).Requiere(H.Listo).Requiere(H.Desplegado, false).Produce(H.Desplegado),
            Acto("volar", 2f).Requiere(H.Desplegado).Requiere(H.EnRango, false).Produce(H.EnRango),
            Acto("marcar", 1f).Requiere(H.Desplegado).Requiere(H.EnRango).Requiere(H.Observado, false).Produce(H.Observado),
            Acto("soltar la carga", 1f).Requiere(H.Desplegado).Requiere(H.EnRango).Requiere(H.Observado).Produce(H.Hecho),
        };
        Obra dron;
        Soldier presa;
        float proximoVuelo, encima, apuntando;
        bool marcada;

        public override EspecDeArma Especificacion => new EspecDeArma { Dano = 8, Rafaga = 1, Perdigones = 1, Cargador = 8, Cadencia = 1f, Dispersion = 4f, Velocidad = 1f, Recarga = 2f, Alcance = 45f };
        public override bool OcultaArmaDelJuego => true;
        public override WeaponKind[] ArmasDelJuego => new[] { WeaponKind.Pistol };

        // El que esta tapado primero; entre iguales, el mas cercano.
        Soldier Elegir()
        {
            var todos = ActorRegistry.All; Soldier mejor = null; float nota = float.MaxValue;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (!Vivo_(s) || s.Team == Yo.Team || s.Encarcelado) continue;
                float d = Distancia(s.transform.position);
                if (d > Ficha.Alcance) continue;
                float n = d + (Ve(Centro(s)) ? 100f : 0f);
                if (n < nota) { nota = n; mejor = s; }
            }
            return mejor;
        }

        void Despegar()
        {
            var pos = Yo.transform.position + Vector3.up * 1.6f;
            var go = ObrasDeTropa.Bloque("Dron", pos, new Vector3(0.3f, 0.12f, 0.3f), Tinta.GrisOscuro);
            for (int i = 0; i < 4; i++)
            {
                var aspa = ObrasDeTropa.Bloque("Aspa", pos + new Vector3((i & 1) == 0 ? 0.32f : -0.32f, 0.06f, i < 2 ? 0.32f : -0.32f), new Vector3(0.36f, 0.03f, 0.36f), Tinta.Verde);
                aspa.transform.SetParent(go.transform, true);
            }
            dron = ObrasDeTropa.Crear("dron", Yo, pos, 1f, 2f, go);
            encima = 0f; marcada = false;
        }

        bool Volar(Vector3 meta, float dt)
        {
            dron.Restante = 2f;
            float piso = Yo.transform.position.y - SoldierMotor.PivoteSobrePiso;
            var objetivo = new Vector3(meta.x, piso + Altura, meta.z);
            // Primero sube, despues avanza: asi pasa por encima de los muros.
            if (dron.Pos.y < piso + Altura - 0.5f) objetivo = new Vector3(dron.Pos.x, piso + Altura, dron.Pos.z);
            dron.Pos = Vector3.MoveTowards(dron.Pos, objetivo, Velocidad * dt);
            if (dron.Objeto != null) dron.Objeto.transform.position = dron.Pos;
            var d = meta - dron.Pos; d.y = 0f;
            return d.sqrMagnitude < 1f;
        }

        void Soltar()
        {
            var quien = Yo;
            var bomba = ObrasDeTropa.Bloque("Carga_Dron", dron.Pos, new Vector3(0.16f, 0.24f, 0.16f), Tinta.Rojo);
            var o = ObrasDeTropa.Crear("carga_dron", quien, presa.transform.position, 2.5f, 0.6f, bomba);
            o.AlAvanzar = (obra, paso) => { if (obra.Objeto != null) obra.Objeto.transform.position = Vector3.MoveTowards(obra.Objeto.transform.position, obra.Pos, 11f * paso); };
            o.AlTerminar = obra =>
            {
                ObrasDeTropa.Explotar(quien, obra.Pos, obra.Radio, 60);
                if (Application.isPlaying) SP.Vfx.Vfx.Explosion(obra.Pos, 1.2f);
            };
            proximoVuelo = Reloj + 12f;
        }

        void Guardar() { ObrasDeTropa.Retirar(dron); dron = null; }

        protected override bool Decidir(float dt)
        {
            bool enAire = dron != null && !dron.Terminada;
            if (!enAire || presa == null || !Vivo_(presa)) presa = Elegir();
            if (presa == null) { if (enAire) Guardar(); return false; }
            var cerca = Enemigo(10f);
            ulong h = H.Enemigo;
            if (cerca != null) h |= H.MuyCerca;
            if (Reloj >= proximoVuelo) h |= H.Listo;
            if (enAire)
            {
                h |= H.Desplegado;
                var d = presa.transform.position - dron.Pos; d.y = 0f;
                if (d.sqrMagnitude < 1.5f) h |= H.EnRango;
                if (marcada) h |= H.Observado;
            }
            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0: Estado = "replegandose"; if (enAire) Guardar(); Ir(Lejos(cerca.transform.position, 7f), 0.6f, dt, true); return true;
                case 1: Estado = "recargando_dron"; Frenar(); Mirar(presa.transform.position, dt); return true;
                case 2:
                    // Si tiene un muro a mano se pone detras antes de lanzar.
                    if (MandoUtil.MuroCercano(Yo.transform.position, 7f, out var muro))
                    {
                        var u = muro.center - presa.transform.position; u.y = 0f;
                        var escondite = new Vector3(muro.center.x, Yo.transform.position.y, muro.center.z) + u.normalized * (Mathf.Min(muro.extents.x, muro.extents.z) + 1f);
                        apuntando += dt;
                        if (apuntando < 2f && !Ir(escondite, 0.7f, dt, true)) { Estado = "escondiendose"; return true; }
                    }
                    Estado = "despegando"; Frenar(); Propio(); apuntando = 0f;
                    Despegar();
                    return true;
                case 3: Estado = "volando_dron"; Frenar(); Propio(); encima = 0f; Volar(presa.transform.position, dt); return true;
                case 4:
                    Estado = "marcando"; Frenar(); Propio(); Volar(presa.transform.position, dt);
                    encima += dt;
                    if (encima >= 0.8f)
                    {
                        marcada = true; encima = 0f;
                        ObrasDeTropa.Marcar(presa, 1.25f, 8f);
                        var m = ObrasDeTropa.Crear("marca_dron", Yo, presa.transform.position, 1f, 8f);
                        m.Usos = presa.Id;
                    }
                    return true;
                case 5:
                    Estado = "soltando_carga"; Frenar(); Volar(presa.transform.position, dt);
                    encima += dt;
                    if (encima < Ficha.Aviso) { Propio(); return true; }
                    Animar(Clips.Atacar);
                    Soltar(); Guardar();
                    return true;
            }
            return false;
        }

        public override void AlMorir() => Guardar();
        public override HechoDeArena Hecho() => new HechoZangano();
    }

    sealed class HechoZangano : HechoDeArena
    {
        Soldier presa; Vector3 puesto;
        float corrido, alturaDelDron;
        bool conPuesto, dronEncima, marcadaAntes, golpeSinMarca, logrado;
        public override string Texto => "Sin moverse y sin verlo, a 30 m, lleva el dron sobre un enemigo entre tres muros, lo marca y recien despues lo dana";
        public override void Montar(Arena a)
        {
            presa = a.Enemigo(0f, 30f, 400);
            a.Muro(0f, 28.4f, 5f, 2.6f, 0.4f); a.Muro(-2.4f, 30.2f, 0.4f, 2.6f, 3.2f); a.Muro(2.4f, 30.2f, 0.4f, 2.6f, 3.2f);
        }
        public override void Paso(Arena a, float dt)
        {
            if (!conPuesto) { conPuesto = true; puesto = a.Sujeto.transform.position; }
            corrido = Mathf.Max(corrido, a.DistanciaDelSujeto(puesto));
            var d = ObrasDeTropa.Buscar("dron", a.Sujeto.Id);
            if (d != null)
            {
                var v = d.Pos - presa.transform.position; v.y = 0f;
                if (v.magnitude < 1.5f) { dronEncima = true; alturaDelDron = d.Pos.y - a.Origen.y; }
            }
            var m = ObrasDeTropa.Buscar("marca_dron", a.Sujeto.Id);
            if (a.DanoA(presa) == 0) { if (m != null && m.Usos == presa.Id) marcadaAntes = true; }
            else if (!marcadaAntes) golpeSinMarca = true;
        }
        public override bool Cumplido(Arena a)
        {
            if (dronEncima && alturaDelDron > 3f && marcadaAntes && !golpeSinMarca && a.DanoA(presa) >= 60 && corrido < 2f && a.Conducta.Arma.Disparos == 0
                && a.DistanciaDelSujeto(presa.transform.position) >= 28f && !a.Conducta.Ve(SoldadoVida.Centro(presa)) && a.Sujeto.Health.IsAlive) logrado = true;
            return logrado;
        }
        public override string Detalle(Arena a) => $"encima={dronEncima} altura={alturaDelDron:0.0} marcaAntes={marcadaAntes} dano={a.DanoA(presa)} corrido={corrido:0.0}";
    }
}
