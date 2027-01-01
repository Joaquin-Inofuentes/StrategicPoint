using UnityEngine;
using SP.Actors;
using SP.Ai.Goap;
using SP.Combat;
using SP.Core;
using SP.Vida;

namespace SP.Tropa.Tipos
{
    using H = HechosTropa;

    public static class AyudaEspeciales
    {
        public static Vector3 Plano(Vector3 v) { v.y = 0f; return v.sqrMagnitude > 1e-6f ? v.normalized : Vector3.forward; }
        public static float Separacion(Vector3 a, Vector3 b) { a.y = 0f; b.y = 0f; return Vector3.Distance(a, b); }
    }

    // Plantarse: la IA separa a 3,2 m a los del mismo bando y estos tipos trabajan pegados a un companiero. Mientras esta
    // plantado el motor no lo corre nadie; se suelta solo si la conducta deja de decidir (orden, posesion, muerte).
    public sealed class Ancla : IReusable
    {
        Obra obra;
        void IReusable.Reiniciar() => obra = null;
        public void Soltar() { if (obra != null) ObrasDeTropa.Retirar(obra); obra = null; }
        public void Plantar(Soldier yo)
        {
            if (yo.Motor == null) return;
            if (obra == null || obra.Terminada)
            {
                obra = ObrasDeTropa.Crear("plantado", yo, yo.transform.position, 0f, 0.2f);
                var motor = yo.Motor;
                obra.AlTerminar = o => { if (motor != null) motor.Retenido = false; };
            }
            obra.Restante = 0.2f;
            yo.Motor.Retenido = true;
        }
    }

    [ConductaDe(ClaseDeTropa.EscuderoDePaves)]
    public sealed class Conducta_EscuderoDePaves : ConductaDeTipo
    {
        static readonly AccionGoap[] acciones =
        {
            Acto("mazazo", 1f).Requiere(H.MuyCerca).Produce(H.MuyCerca, false),
            Acto("interponerse", 2f).Requiere(H.MuyCerca, false).Requiere(H.EnPuesto, false).Produce(H.EnPuesto),
            Acto("sostener", 1f).Requiere(H.MuyCerca, false).Requiere(H.EnPuesto).Produce(H.Hecho),
        };
        Obra paves;
        BoxCollider bloque;
        float golpeando, plantado, proximoGolpe;
        Vector3 puestoAnterior;
        readonly Ancla ancla = new Ancla();

        // El companiero mas adelantado hacia el tirador entre los que van cerca.
        Soldier Expuesto(Vector3 tirador)
        {
            var todos = ActorRegistry.All; Soldier mejor = null; float cerca = float.MaxValue;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (!Vivo_(s) || s == Yo || s.Team != Yo.Team || Distancia(s.transform.position) > 8f) continue;
                float d = AyudaEspeciales.Separacion(s.transform.position, tirador);
                if (d < cerca) { cerca = d; mejor = s; }
            }
            return mejor;
        }

        protected override bool Decidir(float dt)
        {
            ancla.Soltar();
            var tirador = Enemigo(45f, 0f, false);
            if (tirador == null) { Bajar(); return false; }
            var aliado = Expuesto(tirador.transform.position);
            var puesto = Yo.transform.position;
            if (aliado != null) puesto = aliado.transform.position + AyudaEspeciales.Plano(tirador.transform.position - aliado.transform.position) * 1.35f;
            var frente = AyudaEspeciales.Plano(tirador.transform.position - Yo.transform.position);
            ulong h = 0;
            if (Distancia(tirador.transform.position) <= 2.2f) h |= H.MuyCerca;
            if (Distancia(puesto) <= 0.3f) h |= H.EnPuesto;
            plantado = AyudaEspeciales.Separacion(puesto, puestoAnterior) < 0.01f ? plantado + dt : 0f;
            puestoAnterior = puesto;
            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0:
                    Estado = "mazazo"; Frenar(); Mirar(tirador.transform.position, dt); Golpear();
                    golpeando += dt;
                    if (golpeando >= Ficha.Aviso && Reloj >= proximoGolpe) { tirador.Health.TakeDamage(30, Yo.Id); golpeando = 0f; proximoGolpe = Reloj + 0.6f; }
                    break;
                case 1:
                    Estado = "interponiendose"; golpeando = 0f;
                    // El paves propio no puede trabarle el paso.
                    if (bloque != null) bloque.enabled = false;
                    Ir(puesto, 0.1f, dt, Distancia(puesto) > 2.5f);
                    Mirar(Yo.transform.position + frente * 3f, dt);
                    break;
                default:
                    Estado = "cubriendo"; golpeando = 0f; Frenar(); Mirar(Yo.transform.position + frente * 3f, dt);
                    if (plantado > 0.8f) Gesticular();
                    break;
            }
            Sostener(frente);
            if (aliado != null) ancla.Plantar(Yo);
            return true;
        }

        // El paves es un bloque solido (no se dibuja: se ve el del equipo) que va siempre entre el y el tirador.
        void Sostener(Vector3 frente)
        {
            if (paves == null || paves.Terminada)
            {
                var go = ObrasDeTropa.Bloque("Paves", Yo.transform.position, new Vector3(1.3f, 1.9f, 0.1f), Tinta.Gris, true);
                go.GetComponent<MeshRenderer>().enabled = false;
                bloque = go.GetComponent<BoxCollider>();
                paves = ObrasDeTropa.Crear("paves", Yo, go.transform.position, 1f, 0.4f, go);
            }
            var pos = Yo.transform.position + frente * 0.65f;
            pos.y = Yo.transform.position.y - SoldierMotor.PivoteSobrePiso + 0.97f;
            paves.Pos = pos; paves.Restante = 0.4f;
            paves.Objeto.transform.SetPositionAndRotation(pos, Quaternion.LookRotation(frente));
            // Los que cubre tiran por encima: el escudo solo ataja cuando viene una bala del otro bando.
            bloque.enabled = BalaRival(pos);
            Physics.SyncTransforms();
        }

        const float Reaccion = 26f;
        bool BalaRival(Vector3 p)
        {
            var balas = Projectile.ActiveInstances;
            for (int i = 0; i < balas.Count; i++)
                if (balas[i] != null && balas[i].BandoDelDueno != Yo.Team && (balas[i].transform.position - p).sqrMagnitude < Reaccion * Reaccion) return true;
            return false;
        }

        void Bajar() { if (paves != null) ObrasDeTropa.Retirar(paves); paves = null; bloque = null; golpeando = 0f; }
        public override void AlMorir() => Bajar();
    }

    [ConductaDe(ClaseDeTropa.GuiaDePerro)]
    public sealed class Conducta_GuiaDePerro : ConductaDeTipo
    {
        const float Distante = 14f, VelocidadDelPerro = 8f;
        static readonly AccionGoap[] acciones =
        {
            Acto("soltar al perro", 1f).Requiere(H.ConCarga).Requiere(H.Listo).Produce(H.ConCarga, false),
            Acto("abrir distancia", 1f).Requiere(H.MuyCerca).Produce(H.MuyCerca, false),
            Acto("arrimarse", 2f).Requiere(H.EnRango, false).Produce(H.EnRango),
            Acto("cubrir", 1f).Requiere(H.ConCarga, false).Requiere(H.MuyCerca, false).Requiere(H.EnRango).Produce(H.Hecho),
        };
        Obra perro;
        Soldier presa;
        float soltando, proximaMordida, proximoPerro;
        bool volviendo, sujetando;


        // El enemigo que tiene mas lejos a su companiero mas cercano.
        Soldier Aislado()
        {
            var todos = ActorRegistry.All; Soldier mejor = null; float nota = float.MinValue;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (!Vivo_(s) || s.Team == Yo.Team || Distancia(s.transform.position) > 30f) continue;
                float solo = 40f;
                for (int j = 0; j < todos.Count; j++)
                    if (j != i && Vivo_(todos[j]) && todos[j].Team == s.Team) solo = Mathf.Min(solo, AyudaEspeciales.Separacion(s.transform.position, todos[j].transform.position));
                float n = solo - Distancia(s.transform.position) * 0.1f;
                if (n > nota) { nota = n; mejor = s; }
            }
            return mejor;
        }

        Soldier Otro(Soldier menos)
        {
            var todos = ActorRegistry.All; Soldier mejor = null; float d0 = Ficha.Alcance + 4f;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (!Vivo_(s) || s == menos || s.Team == Yo.Team) continue;
                float d = Distancia(s.transform.position);
                if (d < d0 && Ve(s)) { d0 = d; mejor = s; }
            }
            return mejor;
        }

        protected override bool Decidir(float dt)
        {
            if (perro != null && perro.Terminada) perro = null;
            if (perro == null || !Vivo_(presa)) presa = Aislado();
            if (presa == null && perro == null) return false;
            if (perro != null) LlevarPerro(dt);
            ulong h = 0;
            var centro = presa != null ? presa.transform.position : Yo.transform.position + Yo.transform.forward * Distante;
            if (perro == null) h |= H.ConCarga;
            if (Reloj >= proximoPerro) h |= H.Listo;
            if (presa != null && Distancia(centro) < Distante - 1f) h |= H.MuyCerca;
            if (Distancia(centro) <= Ficha.Alcance + 4f) h |= H.EnRango;
            int acto = Planear(acciones, h, H.Hecho, H.Hecho);
            // Sin perro listo cubre igual con la pistola.
            if (acto < 0) acto = (h & H.MuyCerca) != 0 ? 1 : 3;
            switch (acto)
            {
                case 0:
                    Estado = "soltando_perro"; Frenar(); Mirar(centro, dt); Gesticular();
                    soltando += dt;
                    if (soltando >= Ficha.Aviso) { soltando = 0f; Soltar(); }
                    break;
                case 1: Estado = "abriendo_distancia"; Ir(Lejos(centro, 4f), 0.5f, dt, true); break;
                case 2: Estado = "arrimandose"; Ir(centro, Ficha.Alcance, dt); break;
                default:
                    var otro = Otro(presa);
                    if (otro != null) { Estado = "cubriendo_al_perro"; Frenar(); Disparar(otro, dt); }
                    else { Estado = "guiando"; Frenar(); Mirar(centro, dt); }
                    break;
            }
            return true;
        }

        void Soltar()
        {
            var pie = Yo.transform.position + Yo.transform.right * 0.55f + Yo.transform.forward * 0.6f;
            pie.y = Yo.transform.position.y - SoldierMotor.PivoteSobrePiso;
            perro = ObrasDeTropa.Crear("perro", Yo, pie, 0.5f, 1.5f, FiguraDePerro(pie));
            perro.Autor = this;
            perro.AlTerminar = o => { Liberar(); };
            volviendo = false;
        }

        static GameObject FiguraDePerro(Vector3 pie)
        {
            var go = ObrasDeTropa.Grupo("Perro", pie);
            Parte(go, new Vector3(0f, 0.45f, 0f), new Vector3(0.25f, 0.27f, 0.65f), Tinta.Marron);
            Parte(go, new Vector3(0f, 0.66f, 0.38f), new Vector3(0.2f, 0.2f, 0.25f), Tinta.Marron);
            Parte(go, new Vector3(0f, 0.62f, 0.56f), new Vector3(0.1f, 0.09f, 0.16f), Tinta.Negro);
            Parte(go, new Vector3(0f, 0.52f, -0.42f), new Vector3(0.07f, 0.07f, 0.25f), Tinta.Marron);
            for (int i = 0; i < 4; i++) Parte(go, new Vector3(i % 2 == 0 ? 0.09f : -0.09f, 0.17f, i < 2 ? 0.23f : -0.23f), new Vector3(0.08f, 0.34f, 0.08f), Tinta.Marron);
            return go;
        }

        static void Parte(GameObject padre, Vector3 pos, Vector3 tam, Tinta tinta)
        {
            var g = ObrasDeTropa.Bloque("Parte", padre.transform.position + pos, tam, tinta);
            g.transform.SetParent(padre.transform, true);
        }

        void Liberar()
        {
            if (sujetando && presa != null && presa.Motor != null) presa.Motor.Atado = false;
            sujetando = false;
        }

        // Corre a la presa y la sujeta a mordiscos; si le llueven balas encima, el guia lo llama.
        void LlevarPerro(float dt)
        {
            perro.Restante = 0.5f;
            if (!Vivo_(presa)) volviendo = true;
            var balas = Projectile.ActiveInstances;
            for (int i = 0; i < balas.Count; i++)
                if (balas[i] != null && balas[i].BandoDelDueno != Yo.Team && (balas[i].transform.position - (perro.Pos + Vector3.up * 0.45f)).sqrMagnitude < 0.36f) perro.Usos++;
            if (perro.Usos >= 3) volviendo = true;
            var meta = volviendo ? Yo.transform.position : presa.transform.position;
            meta.y = perro.Pos.y;
            var d = meta - perro.Pos; float lejos = d.magnitude;
            if (lejos > 0.7f)
            {
                Liberar();
                perro.Pos += d / lejos * Mathf.Min(VelocidadDelPerro * dt, lejos - 0.6f);
                perro.Objeto.transform.SetPositionAndRotation(perro.Pos, Quaternion.LookRotation(d / lejos));
                return;
            }
            if (volviendo) { ObrasDeTropa.Retirar(perro); perro = null; proximoPerro = Reloj + 6f; return; }
            sujetando = true;
            if (presa.Motor != null) presa.Motor.Atado = true;
            ObrasDeTropa.PonerDispersion(presa, 30f, 0.4f);
            perro.Objeto.transform.position = perro.Pos + Vector3.up * Mathf.Abs(Mathf.Sin(Reloj * 9f)) * 0.12f;
            if (Reloj >= proximaMordida) { proximaMordida = Reloj + 1.6f; presa.Health.TakeDamage(15, Yo.Id); }
        }

        public override void AlMorir() { if (perro != null) ObrasDeTropa.Retirar(perro); perro = null; }
    }

    [ConductaDe(ClaseDeTropa.Descontaminador)]
    public sealed class Conducta_Descontaminador : ConductaDeTipo
    {
        const float Radio = 4f;
        static readonly AccionGoap[] acciones =
        {
            Acto("entrar en la nube", 1f).Requiere(H.Observado).Requiere(H.EnRango, false).Produce(H.EnRango),
            Acto("descontaminar", 1f).Requiere(H.Observado).Requiere(H.EnRango).Produce(H.Observado, false),
            Acto("cegar al que se arrima", 2f).Requiere(H.Observado, false).Requiere(H.MuyCerca).Produce(H.MuyCerca, false),
            Acto("acompaniar", 3f).Requiere(H.Observado, false).Requiere(H.MuyCerca, false).Produce(H.Hecho),
        };
        float rociando, cegando;
        bool siguiendo;
        readonly Ancla ancla = new Ancla();

        // Inmune al gas: lo que venga del duenio de una nube que lo envuelve no le entra.
        protected override void Iniciar()
        {
            var salud = Yo.Health;
            var yo = Yo;
            salud.FiltroDeDano = (cantidad, atacante, cabeza) =>
            {
                var todas = ObrasDeTropa.Todas;
                for (int i = 0; i < todas.Count; i++)
                    if (todas[i].Tipo == "gas" && todas[i].Duenio == atacante && AyudaEspeciales.Separacion(todas[i].Pos, yo.transform.position) <= todas[i].Radio) return 0;
                return cantidad;
            };
        }

        // La nube mas cercana, con preferencia por las que tienen companieros adentro.
        static bool Limpiable(Obra o) => o.Tipo == "gas" || o.Tipo == "humo" || o.Tipo == "fuego_brasa";

        Obra Nube()
        {
            var todas = ObrasDeTropa.Todas; var gente = ActorRegistry.All; Obra mejor = null; float nota = float.MaxValue;
            for (int i = 0; i < todas.Count; i++)
            {
                var o = todas[i];
                if (!Limpiable(o)) continue;
                if (o.Tipo != "gas" && o.Bando == Yo.Team) continue;   // el humo propio cubre: no se toca
                float d = Distancia(o.Pos);
                if (d > 30f) continue;
                for (int j = 0; j < gente.Count; j++)
                    if (Vivo_(gente[j]) && gente[j].Team == Yo.Team && gente[j] != Yo && AyudaEspeciales.Separacion(gente[j].transform.position, o.Pos) <= o.Radio) { d -= 100f; break; }
                if (d < nota) { nota = d; mejor = o; }
            }
            return mejor;
        }

        protected override bool Decidir(float dt)
        {
            ancla.Soltar();
            var nube = Nube();
            var cerca = Enemigo(5f);
            var lejos = Enemigo(50f, 0f, false);
            if (nube == null && lejos == null) return false;
            ulong h = 0;
            if (nube != null) h |= H.Observado;
            if (nube != null && Distancia(nube.Pos) <= 3.4f) h |= H.EnRango;
            if (cerca != null) h |= H.MuyCerca;
            int acto = Planear(acciones, h, H.Hecho | H.Observado | H.MuyCerca, H.Hecho);
            switch (acto)
            {
                case 0: Estado = "entrando"; rociando = 0f; Ir(nube.Pos, 3.2f, dt, true); break;
                case 1:
                    Estado = "descontaminando"; Frenar(); Mirar(nube.Pos, dt); Gesticular();
                    rociando += dt;
                    if (rociando >= 2.4f) { rociando = 0f; Lavar(); }
                    ancla.Plantar(Yo);
                    break;
                case 2:
                    Estado = "cegando"; Frenar(); Mirar(cerca.transform.position, dt); Apuntar();
                    cegando += dt;
                    if (cegando >= Ficha.Aviso) { ObrasDeTropa.PonerDispersion(cerca, 3f, 2f); }
                    break;
                default:
                    var guia = Adelantado(lejos.transform.position);
                    cegando = 0f;
                    // Arranca de lejos y para antes de los 3,2 m en que la IA empuja a los del mismo bando: si no, camina y lo
                    // corren a la vez, y los pies patinan.
                    float sep = guia != null ? Distancia(guia.transform.position) : 0f;
                    siguiendo = siguiendo ? sep > 3.7f : sep > 5f;
                    if (siguiendo) { Estado = "acompaniando"; Ir(guia.transform.position, 3.6f, dt); }
                    else { Estado = "atento"; Frenar(); Mirar(lejos.transform.position, dt); ancla.Plantar(Yo); }
                    break;
            }
            return true;
        }

        Soldier Adelantado(Vector3 frente)
        {
            var todos = ActorRegistry.All; Soldier mejor = null; float d0 = float.MaxValue;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (!Vivo_(s) || s == Yo || s.Team != Yo.Team || Distancia(s.transform.position) > 25f) continue;
                float d = AyudaEspeciales.Separacion(s.transform.position, frente);
                if (d < d0) { d0 = d; mejor = s; }
            }
            return mejor;
        }

        // Disipa todas las nubes a 4 m y le saca el temblor a los companieros de ahi.
        void Lavar()
        {
            var todas = ObrasDeTropa.Todas;
            for (int i = todas.Count - 1; i >= 0; i--)
                if (i < todas.Count && Limpiable(todas[i]) && Distancia(todas[i].Pos) <= Radio) ObrasDeTropa.Retirar(todas[i]);
            var gente = ActorRegistry.All;
            for (int i = 0; i < gente.Count; i++)
                if (Vivo_(gente[i]) && gente[i].Team == Yo.Team && Distancia(gente[i].transform.position) <= Radio + 3f) ObrasDeTropa.PonerDispersion(gente[i], 1f, 0.1f);
            ObrasDeTropa.Crear("descontaminado", Yo, Yo.transform.position, Radio, 10f);
        }
    }

    [ConductaDe(ClaseDeTropa.CazadorDeTanques)]
    public sealed class Conducta_CazadorDeTanques : ConductaDeTipo
    {
        const int Pesado = 300, Estocada = 500, EstocadaAlCasco = 220;
        const float MedioCasco = 2f;   // la distancia a un vehiculo se cuenta hasta la chapa
        const float Salto = 4.5f, Punta = 2.8f;
        static readonly AccionGoap[] acciones =
        {
            Acto("replegarse", 1f).Requiere(H.Listo, false).Produce(H.Hecho),
            Acto("acercarse al paso", 2f).Requiere(H.Listo).Requiere(H.Observado, false).Produce(H.Observado),
            Acto("esperar agazapado", 1f).Requiere(H.Listo).Requiere(H.Observado).Requiere(H.EnRango, false).Produce(H.Hecho),
            Acto("estocada", 1f).Requiere(H.Listo).Requiere(H.Observado).Requiere(H.EnRango).Produce(H.Hecho),
        };
        const float Paciencia = 5f;   // si lo grande no se le viene, va el
        float listo, carga, esperando;
        bool lanzado;

        // Solo le interesa lo grande: la infanteria comun la deja pasar.
        Soldier Presa()
        {
            var todos = ActorRegistry.All; Soldier mejor = null; float d0 = 35f;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (!Vivo_(s) || s.Team == Yo.Team || s.Health.MaxHealth < Pesado) continue;
                float d = Distancia(s.transform.position);
                if (d < d0) { d0 = d; mejor = s; }
            }
            return mejor;
        }

        protected override bool Decidir(float dt)
        {
            var carro = VehiculoRival(35f);
            var presa = carro == null ? Presa() : null;
            if (carro == null && presa == null) { lanzado = false; carga = esperando = 0f; if (Estado == "emboscado") Agacharse(false); Estado = "guardia"; return false; }
            var donde = carro != null ? carro.transform.position : presa.transform.position;
            float d = Distancia(donde) - (carro != null ? MedioCasco : 0f);
            bool harto = esperando >= Paciencia;
            if (d > 20f) esperando = 0f;
            if (d > (harto ? 20f : 7f)) { lanzado = false; carga = 0f; }
            if ((d <= Salto || harto) && Reloj >= listo) lanzado = true;
            ulong h = 0;
            if (Reloj >= listo) h |= H.Listo;
            if (d <= 18f) h |= H.Observado;
            if (lanzado) h |= H.EnRango;
            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0:
                    Estado = "replegandose"; Agacharse(false);
                    if (d < 14f) Ir(Lejos(donde, 5f), 0.5f, dt, true); else { Frenar(); Mirar(donde, dt); }
                    return true;
                case 1: Estado = "buscando_el_paso"; Agacharse(false); Ir(donde, 16f, dt); return true;
                case 2: Estado = "emboscado"; esperando += dt; Frenar(); Agacharse(true); Mirar(donde, dt); return true;
                case 3:
                    Estado = "estocada"; Agacharse(false); Golpear();
                    carga += dt;
                    if (d > Punta - 0.6f) Ir(donde, Punta - 0.7f + (carro != null ? MedioCasco : 0f), dt, true); else Frenar();
                    Mirar(donde, dt);
                    if (carga >= Ficha.Aviso && d <= Punta)
                    {
                        if (carro != null) carro.TakeDamage(EstocadaAlCasco, Yo.Id, Yo.transform.position); else presa.Health.TakeDamage(Estocada, Yo.Id);
                        ObrasDeTropa.Crear("estocada", Yo, donde, 1f, 20f);
                        if (Application.isPlaying) SP.Mensajeria.Dibuja.Zona.Explosion(donde, 1f);
                        listo = Reloj + 20f; lanzado = false; carga = esperando = 0f;
                    }
                    return true;
            }
            return false;
        }
    }

    [ConductaDe(ClaseDeTropa.GuardiaDeElite)]
    public sealed class Conducta_GuardiaDeElite : ConductaDeTipo
    {
        static readonly AccionGoap[] acciones =
        {
            Acto("volver al puesto", 1f).Requiere(H.EnPuesto, false).Produce(H.EnPuesto),
            Acto("tirar al que se acerca", 1f).Requiere(H.EnPuesto).Requiere(H.Enemigo).Requiere(H.EnRango).Produce(H.Hecho),
            Acto("montar guardia", 4f).Requiere(H.EnPuesto).Produce(H.Hecho),
        };
        Soldier protegido;
        float lado;
        readonly Ancla ancla = new Ancla();

        Soldier Principal()
        {
            var todos = ActorRegistry.All; Soldier mejor = null; int vida = 0;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (!Vivo_(s) || s == Yo || s.Team != Yo.Team || Distancia(s.transform.position) > 25f || s.Health.MaxHealth <= vida) continue;
                mejor = s; vida = s.Health.MaxHealth;
            }
            return mejor;
        }

        // Pegado a su protegido se lleva la mitad de cada golpe que iba para el.
        void Escoltar(Soldier s)
        {
            protegido = s;
            var salud = s.Health;
            var previo = salud.FiltroDeDano;
            var guardia = Yo;
            salud.FiltroDeDano = (cantidad, atacante, cabeza) =>
            {
                if (previo != null) cantidad = previo(cantidad, atacante, cabeza);
                if (cantidad < 2 || protegido != s || !Vivo_(guardia) || !ReferenceEquals(Vivo.Conducta, this)
                    || AyudaEspeciales.Separacion(guardia.transform.position, s.transform.position) > 2f) return cantidad;
                int mitad = cantidad / 2;
                guardia.Health.TakeDamage(mitad, atacante);
                return cantidad - mitad;
            };
        }

        protected override bool Decidir(float dt)
        {
            // La supresion no le entra.
            ObrasDeTropa.PonerDispersion(Yo, 1f, 0.5f);
            Arma.FactorDeDispersion = 1f;
            ancla.Soltar();
            if (!Vivo_(protegido) || Distancia(protegido.transform.position) > 30f)
            {
                var nuevo = Principal();
                if (nuevo != null) Escoltar(nuevo); else protegido = null;
            }
            var centro = protegido != null ? protegido.transform.position : Yo.transform.position;
            var amenaza = MasCercanoA(centro);
            if (protegido == null && amenaza == null) return false;
            var puesto = centro;
            if (protegido != null)
            {
                // Adelantado y a un costado: asi no choca con el protegido al llegar ni le tapa el tiro.
                var frente = AyudaEspeciales.Plano((amenaza != null ? amenaza.transform.position : centro + protegido.transform.forward) - centro);
                if (lado == 0f) lado = Vector3.Cross(frente, Yo.transform.position - centro).y < 0f ? -1f : 1f;
                puesto += Quaternion.Euler(0f, 62f * lado, 0f) * frente * 1.5f;
            }
            ulong h = 0;
            if (Distancia(puesto) <= 0.35f) h |= H.EnPuesto;
            if (amenaza != null) h |= H.Enemigo;
            if (amenaza != null && Distancia(amenaza.transform.position) <= Ficha.Alcance && Ve(amenaza)) h |= H.EnRango;
            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0: Estado = "al_puesto"; Ir(puesto, 0.25f, dt, Distancia(puesto) > 2f); break;
                case 1: Estado = "defendiendo"; Frenar(); Disparar(amenaza, dt); break;
                default:
                    Estado = "de_guardia"; Frenar();
                    if (amenaza != null) Mirar(amenaza.transform.position, dt);
                    Gesticular();
                    break;
            }
            if (protegido != null) ancla.Plantar(Yo);
            return true;
        }

        Soldier MasCercanoA(Vector3 centro)
        {
            var todos = ActorRegistry.All; Soldier mejor = null; float d0 = 35f;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (!Vivo_(s) || s.Team == Yo.Team) continue;
                float d = AyudaEspeciales.Separacion(s.transform.position, centro);
                if (d < d0) { d0 = d; mejor = s; }
            }
            return mejor;
        }
    }

    [ConductaDe(ClaseDeTropa.Interrogador)]
    public sealed class Conducta_Interrogador : ConductaDeTipo
    {
        static readonly AccionGoap[] acciones =
        {
            Acto("rondar", 2f).Requiere(H.EnRango, false).Produce(H.EnRango),
            Acto("deslumbrar", 1f).Requiere(H.EnRango).Requiere(H.Observado, false).Produce(H.Observado),
            Acto("echarle mano", 1f).Requiere(H.Observado).Requiere(H.JuntoAlAliado, false).Produce(H.JuntoAlAliado),
            Acto("interrogar", 1f).Requiere(H.Observado).Requiere(H.JuntoAlAliado).Produce(H.Hecho),
        };
        Soldier preso;
        Obra grillete;
        float encendiendo, interrogando;
        bool confesado;

        Soldier ElMasSolo()
        {
            var todos = ActorRegistry.All; Soldier mejor = null; float solo = -1f;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (!Vivo_(s) || s.Team == Yo.Team || Distancia(s.transform.position) > 35f) continue;
                float n = 60f;
                for (int j = 0; j < todos.Count; j++)
                    if (j != i && Vivo_(todos[j]) && todos[j].Team == s.Team) n = Mathf.Min(n, AyudaEspeciales.Separacion(s.transform.position, todos[j].transform.position));
                if (n > solo) { solo = n; mejor = s; }
            }
            return mejor;
        }

        protected override bool Decidir(float dt)
        {
            if (!Vivo_(preso) || Distancia(preso.transform.position) > 40f)
            {
                Soltar();
                preso = ElMasSolo(); confesado = false; interrogando = 0f;
            }
            if (preso == null) return false;
            float d = Distancia(preso.transform.position);
            ulong h = 0;
            if (d <= Ficha.Alcance && Ve(preso)) h |= H.EnRango;
            if (ObrasDeTropa.FactorDeDispersion(preso) >= 3f) h |= H.Observado;
            if (d <= 1.7f) h |= H.JuntoAlAliado;
            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0: Estado = "rondando"; encendiendo = 0f; Ir(preso.transform.position, Ficha.Alcance * 0.8f, dt); return true;
                case 1:
                    Estado = "deslumbrando"; Frenar(); Mirar(preso.transform.position, dt); Apuntar();
                    encendiendo += dt;
                    if (encendiendo >= Ficha.Aviso) { encendiendo = 0f; ObrasDeTropa.PonerDispersion(preso, 3f, 4f); ObrasDeTropa.Crear("foco", Yo, preso.transform.position, 1f, 4f); }
                    return true;
                case 2:
                    Estado = "capturando";
                    ObrasDeTropa.PonerDispersion(preso, 3f, 2f);
                    Ir(preso.transform.position, 1.5f, dt, true);
                    return true;
                case 3:
                    Estado = "interrogando"; Frenar(); Mirar(preso.transform.position, dt); Gesticular();
                    Retener();
                    interrogando += dt;
                    if (!confesado && interrogando >= 3f) Confesion();
                    return true;
            }
            return false;
        }

        // Mientras lo tiene al lado no se mueve ni apunta.
        void Retener()
        {
            ObrasDeTropa.PonerDispersion(preso, 3.5f, 1.5f);
            if (grillete == null || grillete.Terminada)
            {
                grillete = ObrasDeTropa.Crear("retenido", Yo, preso.transform.position, 1f, 0.4f);
                var quien = preso;
                grillete.AlTerminar = o => { if (quien != null && quien.Motor != null) quien.Motor.Atado = false; };
            }
            grillete.Restante = 0.4f;
            if (preso.Motor != null) preso.Motor.Atado = true;
        }

        void Confesion()
        {
            confesado = true;
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
                if (Vivo_(todos[i]) && todos[i] != preso && todos[i].Team != Yo.Team && AyudaEspeciales.Separacion(todos[i].transform.position, preso.transform.position) <= 30f)
                    ObrasDeTropa.Marcar(todos[i], 1.25f, 20f);
            ObrasDeTropa.Crear("confesion", Yo, preso.transform.position, 30f, 20f);
        }

        void Soltar() { if (grillete != null) ObrasDeTropa.Retirar(grillete); grillete = null; }
        public override void AlMorir() => Soltar();
    }
}
