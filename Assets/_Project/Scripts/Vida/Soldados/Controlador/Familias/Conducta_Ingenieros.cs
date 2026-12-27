using UnityEngine;
using SP.Actors;
using SP.Ai.Goap;
using SP.Combat;
using SP.Core;
using SP.Vida;

namespace SP.Vida.Tropa
{
    using H = HechosTropa;

    // Lo comun a los ingenieros: piso, objetos en el mundo y geometria plana. Nada asigna memoria por cuadro.
    static class Obraje
    {
        public static Vector3 Plano(Vector3 v) { v.y = 0f; return v; }
        public static float Lejania(Vector3 a, Vector3 b) => Plano(a - b).magnitude;
        public static Vector3 Piso(Vector3 p, Soldier referencia) { p.y = referencia.transform.position.y - SoldierMotor.PivoteSobrePiso; return p; }

        // Distancia plana de 'p' al tramo a-b.
        public static float AlTramo(Vector3 p, Vector3 a, Vector3 b)
        {
            var ab = Plano(b - a); var ap = Plano(p - a);
            float k = ab.sqrMagnitude > 0.001f ? Mathf.Clamp01(Vector3.Dot(ap, ab) / ab.sqrMagnitude) : 0f;
            return (ap - ab * k).magnitude;
        }

        static readonly RaycastHit[] golpes = new RaycastHit[16];

        // Primer solido del escenario (los soldados no tapan) en esa direccion; -1 = nada.
        public static float Solido(Vector3 desde, Vector3 dir, float maximo, float radio = 0f)
        {
            int n = radio > 0f
                ? Physics.SphereCastNonAlloc(desde, radio, dir, golpes, maximo, ~0, QueryTriggerInteraction.Ignore)
                : Physics.RaycastNonAlloc(desde, dir, golpes, maximo, ~0, QueryTriggerInteraction.Ignore);
            float mejor = -1f;
            for (int i = 0; i < n; i++)
            {
                if (golpes[i].distance <= 0f || golpes[i].collider.GetComponentInParent<Soldier>() != null) continue;
                if (mejor < 0f || golpes[i].distance < mejor) mejor = golpes[i].distance;
            }
            return mejor;
        }

        // Plantado para trabajar: la separacion entre companeros del cerebro no lo corre de su sitio. Una obra lo suelta en el
        // paso siguiente si no lo vuelve a pedir (cambio de estado, lo maneja el jugador o muere).
        public static void Plantarse(Soldier yo)
        {
            yo.Motor.SetRunning(false);
            var motor = yo.Motor;
            var freno = ObrasDeTropa.Buscar("freno_ingeniero", yo.Id);
            if (freno == null)
            {
                freno = ObrasDeTropa.Crear("freno_ingeniero", yo, yo.transform.position, 0.1f, 0.3f);
                freno.AlAvanzar = (o, paso) => { if (motor != null) motor.Retenido = false; };
                freno.AlTerminar = o => { if (motor != null) motor.Retenido = false; };
            }
            freno.Restante = 0.3f;
            motor.Retenido = true;
        }

        // Varias piezas simples bajo un solo objeto (el objeto de una obra).
        public static GameObject Grupo(string nombre, Vector3 pos)
        {
            var g = new GameObject(nombre);
            g.transform.position = pos;
            return g;
        }

        public static GameObject Pieza(GameObject grupo, Vector3 local, Vector3 tam, Tinta tinta, float giro = 0f)
        {
            var b = ObrasDeTropa.Bloque(grupo.name + "_pieza", Vector3.zero, tam, tinta);
            b.transform.SetParent(grupo.transform, false);
            b.transform.localPosition = local;
            b.transform.localRotation = Quaternion.Euler(0f, giro, 0f);
            return b;
        }
    }

    // ------------------------------------------------------------------ SOL-19: minador
    [TipoDeTropa("ingenieros-01")]
    public sealed class Soldado_Ingenieros01 : SoldadoVida
    {
        const int Minas = 6;
        const float Sembrado = 2f, Ciclo = 2.6f, Gatillo = 1.5f;
        static readonly AccionGoap[] acciones =
        {
            Acto("replegarse tras el campo", 1f).Requiere(H.MuyCerca).Produce(H.MuyCerca, false),
            Acto("llevar la mina", 2f).Requiere(H.ConCarga).Requiere(H.EnPuesto, false).Produce(H.EnPuesto),
            Acto("sembrar", 1f).Requiere(H.ConCarga).Requiere(H.EnPuesto).Produce(H.Hecho),
            Acto("cuidar el campo", 4f).Requiere(H.ConCarga, false).Requiere(H.MuyCerca, false).Produce(H.Hecho),
        };

        public override bool OcultaArmaDelJuego => true;
        public override WeaponKind[] ArmasDelJuego => new[] { WeaponKind.Pistol };

        // Memoria corta de por donde viene cada enemigo.
        readonly int[] ids = new int[8];
        readonly Vector3[] antes = new Vector3[8], rumbo = new Vector3[8];
        Vector3 puesto, sitio;
        bool conPuesto, conSitio, puesta;
        float visto, sembrando;

        Vector3 Rumbo(Soldier s, float dt)
        {
            int libre = -1;
            for (int i = 0; i < ids.Length; i++)
            {
                if (ids[i] == s.Id)
                {
                    var v = Obraje.Plano(s.transform.position - antes[i]) / Mathf.Max(0.001f, dt);
                    antes[i] = s.transform.position;
                    if (v.sqrMagnitude < 100f) rumbo[i] = Vector3.Lerp(rumbo[i], v, 0.3f);
                    return rumbo[i];
                }
                if (ids[i] == 0 && libre < 0) libre = i;
            }
            if (libre < 0) libre = 0;
            ids[libre] = s.Id; antes[libre] = s.transform.position; rumbo[libre] = Vector3.zero;
            return Vector3.zero;
        }

        // Busca el primer enemigo cuyo camino previsto no tiene mina y da el punto donde ponerla: 4 m antes del puesto.
        bool PasoSinMinar(float dt, out Vector3 donde, out Soldier peor)
        {
            donde = default; peor = null;
            var todos = ActorRegistry.All; float urgencia = 9999f;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (!Vivo_(s) || s.Team == Yo.Team || Distancia(s.transform.position) > Ficha.Alcance + 30f) continue;
                var v = Rumbo(s, dt);
                var e = s.transform.position;
                var dir = v.magnitude > 0.3f ? v.normalized : Obraje.Plano(puesto - e).normalized;
                float largo = Vector3.Dot(Obraje.Plano(puesto - e), dir);
                if (largo < 6f) continue;                            // ya esta encima o se va
                if (Cubierto(e, e + dir * (largo + 2f))) continue;
                float tramo = Mathf.Max(3f, largo - 4f);
                var p = e + dir * tramo;
                for (int k = 0; k < 4 && !Separado(p); k++) p += Vector3.Cross(Vector3.up, dir) * 1.6f;
                if (tramo < urgencia) { urgencia = tramo; donde = p; peor = s; }
            }
            return peor != null;
        }

        bool Cubierto(Vector3 desde, Vector3 hasta)
        {
            for (int i = 0; i < ObrasDeTropa.Todas.Count; i++)
            {
                var o = ObrasDeTropa.Todas[i];
                if (o.Tipo == "mina_siembra" && o.Duenio == Yo.Id && Obraje.AlTramo(o.Pos, desde, hasta) < Gatillo - 0.2f) return true;
            }
            return false;
        }

        bool Separado(Vector3 p)
        {
            for (int i = 0; i < ObrasDeTropa.Todas.Count; i++)
            {
                var o = ObrasDeTropa.Todas[i];
                if (o.Tipo == "mina_siembra" && o.Duenio == Yo.Id && Obraje.Lejania(o.Pos, p) < 3f) return false;
            }
            return true;
        }

        protected override bool Decidir(float dt)
        {
            var cercano = Enemigo(Ficha.Alcance + 30f, 0f, false);
            if (cercano == null) { conPuesto = false; conSitio = false; sembrando = 0f; visto = 0f; return false; }
            if (!conPuesto) { conPuesto = true; puesto = Yo.transform.position; }
            visto += dt;
            bool hayPaso = PasoSinMinar(dt, out var donde, out var amenaza);
            var enemigo = amenaza != null ? amenaza : cercano;
            // Antes de elegir mira medio segundo por donde caminan.
            if (!conSitio && sembrando <= 0f && hayPaso && visto > 0.5f && ObrasDeTropa.Contar("mina_siembra", Yo.Id) < Minas) { conSitio = true; sitio = donde; puesta = false; }

            ulong h = 0;
            if (conSitio) h |= H.ConCarga;
            // Con la mina ya en la mano termina; a medio camino, el enemigo encima manda replegarse.
            if (sembrando <= 0f && Distancia(cercano.transform.position) < 6f) h |= H.MuyCerca;
            var lado = Obraje.Plano(puesto - sitio).normalized;
            var parada = sitio + lado * 0.55f;
            if (conSitio && (sembrando > 0f || Distancia(parada) <= 0.35f)) h |= H.EnPuesto;

            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0:
                    Estado = "replegandose"; conSitio = false;
                    var atras = puesto - Obraje.Plano(cercano.transform.position - puesto).normalized * 4f;
                    if (Ir(atras, 0.6f, dt)) Mirar(cercano.transform.position, dt);
                    return true;
                case 1: Estado = "llevando_mina"; Ir(parada, 0.3f, dt); return true;
                case 2:
                    Estado = "sembrando"; Obraje.Plantarse(Yo);
                    Mirar(enemigo.transform.position, dt); Propio();
                    sembrando += dt;
                    if (!puesta && sembrando >= Sembrado) { puesta = true; Plantar(sitio); }
                    if (sembrando >= Ciclo) { sembrando = 0f; conSitio = false; }
                    return true;
                case 3:
                    // Detras del campo: 2 m hacia atras del puesto, mirando al que viene.
                    var detras = puesto - Obraje.Plano(cercano.transform.position - puesto).normalized * 2f;
                    Estado = "detras_del_campo";
                    if (Ir(detras, 0.5f, dt)) { Frenar(); Mirar(cercano.transform.position, dt); }
                    return true;
            }
            return false;
        }

        void Plantar(Vector3 punto)
        {
            var p = Obraje.Piso(punto, Yo);
            var g = Obraje.Grupo("Mina_Siembra", p);
            Obraje.Pieza(g, Vector3.up * 0.04f, new Vector3(0.32f, 0.08f, 0.32f), Tinta.OlivaOscuro);
            Obraje.Pieza(g, Vector3.up * 0.04f, new Vector3(0.32f, 0.075f, 0.32f), Tinta.OlivaOscuro, 45f);
            Obraje.Pieza(g, Vector3.up * 0.1f, new Vector3(0.09f, 0.06f, 0.09f), Tinta.Amarillo);
            var quien = Yo;
            var mina = ObrasDeTropa.Crear("mina_siembra", quien, p, Gatillo, 90f, g);
            mina.AlAvanzar = (o, paso) =>
            {
                if (o.Edad < 0.4f) return;
                var todos = ActorRegistry.All;
                for (int i = 0; i < todos.Count; i++)
                {
                    var s = todos[i];
                    if (!Vivo_(s) || s.Team == o.Bando || Obraje.Lejania(s.transform.position, o.Pos) > Gatillo) continue;
                    ObrasDeTropa.Explotar(quien, o.Pos + Vector3.up * 0.3f, 2.2f, 90);
                    ObrasDeTropa.Crear("mina_estallada", quien, o.Pos, 2.2f, 60f);
                    if (Application.isPlaying) SP.Vfx.Vfx.Explosion(o.Pos, 1.2f);
                    ObrasDeTropa.Retirar(o);
                    return;
                }
            };
        }

        public override HechoDeArena Hecho() => new HechoSiembra();
    }

    sealed class HechoSiembra : HechoDeArena
    {
        Soldier e1, e2;
        public override string Texto => "Dos enemigos avanzan por carriles distintos: cada uno pisa una mina propia (80+) sin que el sujeto dispare";
        public override float Segundos => 22f;
        public override void Montar(Arena a)
        {
            e1 = a.Enemigo(-2.5f, 22f, 300); e2 = a.Enemigo(2.5f, 26f, 300);
            a.Caminar(e1, -2.5f, -6f, 1.5f); a.Caminar(e2, 2.5f, -6f, 1.5f);
        }
        public override bool Cumplido(Arena a) => a.Obras("mina_estallada") >= 2 && a.DanoA(e1) >= 80 && a.DanoA(e2) >= 80 && a.Conducta.Arma.Disparos == 0;
        public override string Detalle(Arena a) => $"sembradas={a.Obras("mina_siembra")} estalladas={a.Obras("mina_estallada")} dano={a.DanoA(e1)}/{a.DanoA(e2)} disparos={a.Conducta.Arma.Disparos}";
    }

    // ------------------------------------------------------------------ SOL-20: desminador
    [TipoDeTropa("ingenieros-02")]
    public sealed class Soldado_Ingenieros02 : SoldadoVida
    {
        const float Brazo = 1.9f, Desarme = 1.5f;
        static readonly AccionGoap[] acciones =
        {
            Acto("apartarse del tirador", 1f).Requiere(H.MuyCerca).Produce(H.MuyCerca, false),
            Acto("barrer hasta la mina", 2f).Requiere(H.MuyCerca, false).Requiere(H.EnPuesto, false).Produce(H.EnPuesto),
            Acto("desactivar", 1f).Requiere(H.MuyCerca, false).Requiere(H.EnPuesto).Produce(H.Hecho),
        };

        public override bool OcultaArmaDelJuego => true;
        public override WeaponKind[] ArmasDelJuego => new[] { WeaponKind.Pistol };

        Obra mina;
        float desarmando;

        // Delantal blindado: las explosiones sin duenio pegan el 40 %.
        protected override void Iniciar()
        {
            if (Yo.Health.FiltroDeDano == null) Yo.Health.FiltroDeDano = (cantidad, atacante, cabeza) => atacante == -1 ? Mathf.Max(1, Mathf.RoundToInt(cantidad * 0.4f)) : cantidad;
        }

        bool Trampa(Obra o) => (o.Tipo == "mina_enemiga" || o.Tipo == "carga_enemiga") && o.Bando != Yo.Team && !o.Terminada;

        // La trampa mas cercana a la ruta del companero mas proximo (su posicion y 8 m por delante).
        Obra Urgente()
        {
            var aliado = AliadoCercano(40f);
            var desde = aliado != null ? aliado.transform.position : Yo.transform.position;
            var hasta = desde + (aliado != null ? aliado.transform.forward : Yo.transform.forward) * 8f;
            Obra mejor = null; float nota = 9999f;
            for (int i = 0; i < ObrasDeTropa.Todas.Count; i++)
            {
                var o = ObrasDeTropa.Todas[i];
                if (!Trampa(o) || Distancia(o.Pos) > 40f) continue;
                float n = Obraje.AlTramo(o.Pos, desde, hasta) * 2f + Obraje.Lejania(o.Pos, desde);
                if (n < nota) { nota = n; mejor = o; }
            }
            return mejor;
        }

        // Si el camino recto pasa sobre otra mina, rodea por el costado.
        Vector3 Rodeo(Vector3 destino, Obra objetivo)
        {
            var yo = Yo.transform.position;
            for (int i = 0; i < ObrasDeTropa.Todas.Count; i++)
            {
                var o = ObrasDeTropa.Todas[i];
                if (o == objetivo || !Trampa(o) || Distancia(o.Pos) > Distancia(destino) || Obraje.AlTramo(o.Pos, yo, destino) > 1.8f) continue;
                var lado = Vector3.Cross(Vector3.up, Obraje.Plano(destino - yo).normalized);
                if (Vector3.Dot(yo - o.Pos, lado) < 0f) lado = -lado;
                return o.Pos + lado * 2.4f;
            }
            return destino;
        }

        protected override bool Decidir(float dt)
        {
            if (mina == null || mina.Terminada) { mina = Urgente(); desarmando = 0f; }
            var cerca = Enemigo(8f);
            if (mina == null && cerca == null) return false;
            ulong h = 0;
            if (cerca != null) h |= H.MuyCerca;
            if (mina != null && Distancia(mina.Pos) <= Brazo) h |= H.EnPuesto;
            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0: Estado = "apartandose"; desarmando = 0f; Ir(Lejos(cerca.transform.position, 6f), 0.5f, dt); return true;
                case 1:
                    if (mina == null) return false;
                    Estado = "barriendo"; desarmando = 0f;
                    var meta = Rodeo(mina.Pos, mina);
                    Ir(meta, meta == mina.Pos ? Brazo - 0.1f : 0.4f, dt);
                    return true;
                case 2:
                    Estado = "desactivando"; Obraje.Plantarse(Yo); Mirar(mina.Pos, dt); Propio();
                    desarmando += dt;
                    if (desarmando >= Desarme)
                    {
                        var p = mina.Pos;
                        ObrasDeTropa.Retirar(mina);
                        var g = Obraje.Grupo("Mina_Desactivada", p);
                        Obraje.Pieza(g, Vector3.up * 0.015f, new Vector3(0.3f, 0.03f, 0.3f), Tinta.Verde, 45f);
                        ObrasDeTropa.Crear("mina_desactivada", Yo, p, 0.5f, 40f, g);
                        mina = null; desarmando = 0f;
                    }
                    return true;
            }
            return false;
        }

        public override HechoDeArena Hecho() => new HechoEscoba();
    }

    sealed class HechoEscoba : HechoDeArena
    {
        Soldier aliado;
        readonly Obra[] minas = new Obra[3];
        int explotadas;
        Vector3 meta;

        public override string Texto => "Un companero cruza un pasillo con tres minas enemigas: el sujeto las retira y el companero llega intacto";
        public override float Segundos => 22f;

        public override void Montar(Arena a)
        {
            aliado = a.Aliado(0f, -3f);
            meta = a.P(0f, 17f);
            a.Caminar(aliado, 0f, 17f, 1.3f);
            for (int i = 0; i < 3; i++)
            {
                var p = a.P(i == 0 ? 0f : i == 1 ? 0.6f : -0.6f, 6f + i * 4f);
                p.y = a.Origen.y;
                var g = Obraje.Grupo("Mina_Enemiga", p);
                Obraje.Pieza(g, Vector3.up * 0.04f, new Vector3(0.34f, 0.08f, 0.34f), Tinta.GrisOscuro);
                Obraje.Pieza(g, Vector3.up * 0.1f, new Vector3(0.1f, 0.05f, 0.1f), Tinta.Rojo);
                var o = ObrasDeTropa.Crear("mina_enemiga", null, p, 1.5f, 120f, g);
                o.Bando = TeamId.Enemy;
                o.AlAvanzar = (obra, dt) =>
                {
                    var todos = ActorRegistry.All;
                    for (int k = 0; k < todos.Count; k++)
                    {
                        var s = todos[k];
                        if (!SoldadoVida.Vivo_(s) || Obraje.Lejania(s.transform.position, obra.Pos) > obra.Radio) continue;
                        explotadas++;
                        s.Health.TakeDamage(80, -1);
                        ObrasDeTropa.Retirar(obra);
                        return;
                    }
                };
                minas[i] = o;
            }
        }

        public override bool Cumplido(Arena a) =>
            a.Obras("mina_desactivada") >= 3 && explotadas == 0 && a.DanoA(aliado) == 0 && Obraje.Lejania(aliado.transform.position, meta) < 0.5f && a.Sujeto.Health.IsAlive;

        public override string Detalle(Arena a) =>
            $"desactivadas={a.Obras("mina_desactivada")} explotadas={explotadas} danoAliado={a.DanoA(aliado)} falta={Obraje.Lejania(aliado.transform.position, meta):0.0}";
    }

    // ------------------------------------------------------------------ SOL-21: demoliciones
    [TipoDeTropa("ingenieros-03")]
    public sealed class Soldado_Ingenieros03 : SoldadoVida
    {
        const float Radio = 4f, Seguro = 9.5f, Colocacion = 1.45f;
        static readonly AccionGoap[] acciones =
        {
            Acto("llegar a la cobertura", 2f).Requiere(H.ConCarga).Requiere(H.EnPuesto, false).Produce(H.EnPuesto),
            Acto("adherir la carga", 1f).Requiere(H.ConCarga).Requiere(H.EnPuesto).Produce(H.ConCarga, false),
            Acto("desenrollar atras", 1f).Requiere(H.ConCarga, false).Requiere(H.MuyCerca).Produce(H.MuyCerca, false),
            Acto("esperar el momento", 2f).Requiere(H.ConCarga, false).Requiere(H.MuyCerca, false).Requiere(H.Listo, false).Produce(H.Listo),
            Acto("hundir el embolo", 1f).Requiere(H.ConCarga, false).Requiere(H.MuyCerca, false).Requiere(H.Listo).Produce(H.Hecho),
        };

        public override bool OcultaArmaDelJuego => true;
        public override WeaponKind[] ArmasDelJuego => new[] { WeaponKind.Pistol };

        Obra carga, muro, cable;
        float colocando, tirando, proxima;

        int EnRadio(Vector3 p, float radio)
        {
            var todos = ActorRegistry.All; int n = 0;
            for (int i = 0; i < todos.Count; i++)
                if (Vivo_(todos[i]) && todos[i].Team != Yo.Team && Obraje.Lejania(todos[i].transform.position, p) <= radio) n++;
            return n;
        }

        // La cobertura rompible con mas enemigos pegados.
        Obra Cobertura()
        {
            Obra mejor = null; int n = 0;
            for (int i = 0; i < ObrasDeTropa.Todas.Count; i++)
            {
                var o = ObrasDeTropa.Todas[i];
                if (o.Tipo != "muro_rompible" || Distancia(o.Pos) > 45f) continue;
                int c = EnRadio(o.Pos, Radio);
                if (c > n) { n = c; mejor = o; }
            }
            return mejor;
        }

        protected override bool Decidir(float dt)
        {
            bool puesta = carga != null && !carga.Terminada;
            if (!puesta) { Recoger(); }
            var blanco = Enemigo(Ficha.Alcance + 20f, 0f, false);
            if (!puesta && (blanco == null || Reloj < proxima)) { colocando = 0f; return false; }

            Vector3 punto, parada;
            if (puesta) { punto = carga.Pos; parada = punto; }
            else
            {
                muro = Cobertura();
                // Sin cobertura que volar, la deja en el paso, a 3 m del enemigo.
                var de = muro != null ? muro.Pos : blanco.transform.position;
                var u = Obraje.Plano(Yo.transform.position - de).normalized;
                punto = de + u * (muro != null ? muro.Radio : 3f);
                parada = punto + u * 0.6f;
            }

            ulong h = 0;
            if (!puesta) h |= H.ConCarga;
            if (!puesta && (colocando > 0f || Distancia(parada) <= 0.45f)) h |= H.EnPuesto;
            if (puesta && tirando <= 0f && Distancia(punto) < Seguro) h |= H.MuyCerca;
            if (puesta && (tirando > 0f || EnRadio(punto, Radio) >= 2)) h |= H.Listo;

            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0: Estado = "acercandose"; Ir(parada, 0.4f, dt); return true;
                case 1:
                    Estado = "colocando"; Obraje.Plantarse(Yo); Mirar(punto, dt); Propio();
                    colocando += dt;
                    if (colocando >= Colocacion) { colocando = 0f; Adherir(Obraje.Piso(punto, Yo)); }
                    return true;
                case 2:
                    // De espaldas, mirando la carga, soltando cable.
                    Estado = "desenrollando";
                    var atras = Obraje.Plano(Yo.transform.position - punto).normalized;
                    Yo.Motor.SetRunning(false);
                    Yo.Motor.Move(atras * 0.5f, dt); Mirar(punto, dt); Tender();
                    return true;
                case 3: Estado = "esperando"; Obraje.Plantarse(Yo); Mirar(punto, dt); Tender(); return true;
                case 4:
                    Estado = "detonando"; Obraje.Plantarse(Yo); Mirar(punto, dt); Animar(Clips.Atacar);
                    tirando += dt;
                    if (tirando >= Ficha.Aviso) Detonar();
                    return true;
            }
            return false;
        }

        void Recoger()
        {
            tirando = 0f;
            if (cable != null) { ObrasDeTropa.Retirar(cable); cable = null; }
            carga = null;
        }

        void Adherir(Vector3 p)
        {
            var g = Obraje.Grupo("Carga_Mecha", p);
            Obraje.Pieza(g, Vector3.up * 0.7f, new Vector3(0.4f, 0.3f, 0.14f), Tinta.Caqui);
            Obraje.Pieza(g, Vector3.up * 0.7f, new Vector3(0.42f, 0.07f, 0.16f), Tinta.Rojo);
            carga = ObrasDeTropa.Crear("carga_mecha", Yo, p, Radio, 60f, g);
            var c = ObrasDeTropa.Bloque("Cable_Mecha", p, new Vector3(0.03f, 0.02f, 1f), Tinta.Negro);
            cable = ObrasDeTropa.Crear("cable_mecha", Yo, p, 1f, 60f, c);
        }

        void Tender()
        {
            if (cable == null || cable.Objeto == null) return;
            var yo = Obraje.Piso(Yo.transform.position, Yo);
            var d = Obraje.Plano(yo - carga.Pos);
            if (d.sqrMagnitude < 0.01f) return;
            var t = cable.Objeto.transform;
            t.position = carga.Pos + d * 0.5f + Vector3.up * 0.02f;
            t.rotation = Quaternion.LookRotation(d.normalized);
            t.localScale = new Vector3(1f, 1f, d.magnitude);
        }

        void Detonar()
        {
            var p = carga.Pos;
            ObrasDeTropa.Explotar(Yo, p + Vector3.up * 0.5f, Radio, 100);
            if (muro != null && !muro.Terminada && Obraje.Lejania(muro.Pos, p) <= Radio) ObrasDeTropa.Retirar(muro);
            ObrasDeTropa.Crear("explosion_mecha", Yo, p, Radio, 40f);
            if (Application.isPlaying) SP.Vfx.Vfx.Explosion(p + Vector3.up * 0.5f, 2.2f);
            ObrasDeTropa.Retirar(carga);
            Recoger();
            muro = null; proxima = Reloj + 6f;
        }

        public override HechoDeArena Hecho() => new HechoMecha();
    }

    sealed class HechoMecha : HechoDeArena
    {
        Soldier e1, e2;
        Obra muro;
        float separacion = -1f;

        public override string Texto => "Vuela con una sola carga el muro y a los dos enemigos que tapa, detonando desde 8 m o mas";
        public override float Segundos => 18f;

        public override void Montar(Arena a)
        {
            e1 = a.Enemigo(-1f, 17.4f, 300); e2 = a.Enemigo(1f, 17.6f, 300);
            var go = a.Muro(0f, 16f, 6f, 2.2f, 0.5f);
            muro = ObrasDeTropa.Crear("muro_rompible", null, a.Origen + new Vector3(0f, 0f, 16f), 0.35f, 999f, go);
        }

        public override void Paso(Arena a, float dt)
        {
            if (separacion < 0f && a.Obras("explosion_mecha") > 0) separacion = a.DistanciaDelSujeto(muro.Pos);
        }

        public override bool Cumplido(Arena a) => a.Obras("explosion_mecha") == 1 && muro.Terminada && a.DanoA(e1) >= 80 && a.DanoA(e2) >= 80 && separacion >= 8f;
        public override string Detalle(Arena a) => $"explosiones={a.Obras("explosion_mecha")} muroRoto={muro.Terminada} dano={a.DanoA(e1)}/{a.DanoA(e2)} separacion={separacion:0.0}";
    }

    // ------------------------------------------------------------------ SOL-22: constructor de coberturas
    [TipoDeTropa("ingenieros-04")]
    public sealed class Soldado_Ingenieros04 : SoldadoVida
    {
        const float Construccion = 3f, ADelante = 1.1f;
        static readonly AccionGoap[] acciones =
        {
            Acto("interponerse", 2f).Requiere(H.AliadoHerido).Requiere(H.JuntoAlAliado, false).Produce(H.JuntoAlAliado),
            Acto("levantar parapeto", 1f).Requiere(H.AliadoHerido).Requiere(H.JuntoAlAliado).Produce(H.Hecho),
            Acto("ir por mas sacos", 3f).Requiere(H.AliadoHerido, false).Produce(H.Hecho),
        };

        public override bool OcultaArmaDelJuego => true;
        public override WeaponKind[] ArmasDelJuego => new[] { WeaponKind.Pistol };

        Soldier protegido, tirador;
        Vector3 origen;
        bool conOrigen;
        float levantando, revisar;
        Vector3 reserva, codo;
        bool enCamino;

        // El tirador tiene una linea limpia al pecho del companero.
        static bool Apunta(Soldier enemigo, Soldier amigo)
        {
            var desde = enemigo.transform.position + Vector3.up * 0.5f;
            var d = amigo.transform.position + Vector3.up * 0.2f - desde;
            float m = d.magnitude;
            return m > 2f && Obraje.Solido(desde, d / m, m - 0.3f) < 0f;
        }

        void Buscar()
        {
            protegido = null; tirador = null;
            var todos = ActorRegistry.All; float mejor = 30f;
            for (int i = 0; i < todos.Count; i++)
            {
                var a = todos[i];
                if (!Vivo_(a) || a == Yo || a.Team != Yo.Team || Distancia(a.transform.position) >= mejor) continue;
                for (int j = 0; j < todos.Count; j++)
                {
                    var e = todos[j];
                    if (!Vivo_(e) || e.Team == Yo.Team || Obraje.Lejania(e.transform.position, a.transform.position) > 45f || !Apunta(e, a)) continue;
                    protegido = a; tirador = e; mejor = Distancia(a.transform.position);
                    break;
                }
            }
        }

        protected override bool Decidir(float dt)
        {
            revisar -= dt;
            // Mientras apila no cambia de companero.
            if (levantando <= 0f && (revisar <= 0f || protegido != null && !Vivo_(protegido))) { revisar = 0.3f; Buscar(); }
            if (levantando > 0f && (!Vivo_(protegido) || !Vivo_(tirador))) levantando = 0f;
            var enemigo = tirador != null && Vivo_(tirador) ? tirador : Enemigo(45f, 0f, false);
            if (enemigo == null) { levantando = 0f; enCamino = false; conOrigen = false; return false; }
            if (!conOrigen) { conOrigen = true; origen = Yo.transform.position; }

            bool hay = protegido != null && Vivo_(protegido) && ObrasDeTropa.Contar("parapeto_muralla", Yo.Id) < 3;
            Vector3 frente = default, parada = default;
            ulong h = 0;
            if (hay)
            {
                frente = Obraje.Plano(tirador.transform.position - protegido.transform.position).normalized;
                parada = protegido.transform.position + frente * (ADelante + 0.8f);
                h |= H.AliadoHerido;
                if (levantando > 0f || Distancia(parada) <= 0.45f) h |= H.JuntoAlAliado;
            }
            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0: Estado = "interponiendose"; enCamino = false; Ir(parada, 0.35f, dt); return true;
                case 1:
                    Estado = "apilando"; Obraje.Plantarse(Yo); Mirar(tirador.transform.position, dt); Propio();
                    levantando += dt;
                    if (levantando >= Construccion)
                    {
                        levantando = 0f; revisar = 0f;
                        Levantar(protegido.transform.position + frente * ADelante, frente);
                        Retirada(frente);
                    }
                    return true;
                case 2:
                    Estado = "buscando_sacos";
                    if (!enCamino) { Frenar(); Mirar(enemigo.transform.position, dt); return true; }
                    if (codo != reserva) { if (Ir(codo, 0.5f, dt)) codo = reserva; return true; }
                    if (Ir(reserva, 0.6f, dt)) Mirar(enemigo.transform.position, dt);
                    return true;
            }
            return false;
        }

        // Sale por el costado del parapeto y vuelve a la retaguardia, lejos del companero cubierto.
        void Retirada(Vector3 frente)
        {
            var lado = Vector3.Cross(Vector3.up, frente);
            var yo = Yo.transform.position;
            // Se va hacia el costado por el que vino (la retaguardia).
            float s = Vector3.Dot(origen - protegido.transform.position, lado) >= 0f ? 1f : -1f;
            codo = yo + lado * (s * 2.2f);
            reserva = protegido.transform.position + lado * (s * 8f) - frente * 7f;
            enCamino = true;
        }

        void Levantar(Vector3 donde, Vector3 frente)
        {
            var p = Obraje.Piso(donde, Yo);
            var muro = ObrasDeTropa.Bloque("Parapeto_Muralla", p + Vector3.up * 0.55f, new Vector3(1.9f, 1.1f, 0.45f), Tinta.Caqui, true);
            muro.transform.rotation = Quaternion.LookRotation(frente);
            // Juntas de los sacos: tres hiladas trabadas por delante y por detras.
            for (int fila = 0; fila < 3; fila++)
                for (int i = 0; i < 3; i++)
                {
                    var saco = ObrasDeTropa.Bloque("Saco", Vector3.zero, new Vector3(0.58f, 0.3f, 0.5f), ((i + fila) & 1) == 0 ? Tinta.Desierto : Tinta.Caqui);
                    saco.transform.SetParent(muro.transform, false);
                    saco.transform.localPosition = new Vector3((i - 1) * 0.62f + ((fila & 1) == 0 ? -0.04f : 0.04f), -0.37f + fila * 0.36f, 0f);
                }
            Physics.SyncTransforms();
            ObrasDeTropa.Crear("parapeto_muralla", Yo, p, 1f, 90f, muro);
        }

        public override HechoDeArena Hecho() => new HechoMurallaDeSacos();
    }

    sealed class HechoMurallaDeSacos : HechoDeArena
    {
        Soldier aliado, tirador;
        ArmaDeTropa fusil;
        Vector3 sitio;
        float desde = -1f, corrido;
        int dano0, tiros0;

        public override string Texto => "Un tirador a 25 m castiga a un companero quieto: el sujeto levanta un parapeto, se va a mas de 8 m y el companero no pierde mas vida";
        public override float Segundos => 20f;

        public override void Montar(Arena a)
        {
            aliado = a.Aliado(5f, 4f, 300); tirador = a.Enemigo(5f, 29f, 900);
            sitio = aliado.transform.position;
            var espec = EspecDeArma.Fusil; espec.Dispersion = 0f; espec.Cadencia = 1.1f;
            fusil = new ArmaDeTropa(tirador, espec);
        }

        public override void Paso(Arena a, float dt)
        {
            fusil.Tick(dt);
            var centro = aliado.transform.position + Vector3.up * 0.2f;
            var boca = tirador.transform.position + Vector3.up * 0.5f + Obraje.Plano(centro - tirador.transform.position).normalized * 0.65f;
            if (aliado.Health.IsAlive) fusil.TryFire(boca, fusil.Apuntar(boca, centro));
            corrido = Mathf.Max(corrido, Obraje.Lejania(aliado.transform.position, sitio));
            bool lejos = a.Obras("parapeto_muralla") > 0 && a.DistanciaDelSujeto(aliado.transform.position) > 8f;
            if (!lejos) desde = -1f;
            else if (desde < 0f) { desde = a.T; dano0 = a.DanoA(aliado); tiros0 = fusil.Disparos; }
        }

        public override bool Cumplido(Arena a) =>
            desde >= 0f && a.T - desde >= 4f && fusil.Disparos - tiros0 >= 3 && dano0 > 0 && a.DanoA(aliado) == dano0 && corrido < 0.3f && aliado.Health.IsAlive;

        public override string Detalle(Arena a) =>
            $"parapetos={a.Obras("parapeto_muralla")} danoAliado={a.DanoA(aliado)} antes={dano0} tiros={fusil.Disparos - tiros0} lejos={(desde >= 0f ? a.T - desde : 0f):0.0}s dist={a.DistanciaDelSujeto(aliado.transform.position):0.0}";
    }

    // ------------------------------------------------------------------ SOL-23: mecanico
    [TipoDeTropa("ingenieros-05")]
    public sealed class Soldado_Ingenieros05 : SoldadoVida
    {
        const float AlAlcance = 1.7f, Ajuste = 2.2f, Prorroga = 30f;
        static readonly AccionGoap[] acciones =
        {
            Acto("defenderse con la pistola", 1f).Requiere(H.MuyCerca).Produce(H.MuyCerca, false),
            Acto("ir al aparato", 2f).Requiere(H.MuyCerca, false).Requiere(H.JuntoAlAliado, false).Produce(H.JuntoAlAliado),
            Acto("ajustar tuercas", 1f).Requiere(H.MuyCerca, false).Requiere(H.JuntoAlAliado).Produce(H.Hecho),
        };

        public override EspecDeArma Especificacion => new EspecDeArma { Dano = 9, Rafaga = 1, Perdigones = 1, Cargador = 8, Cadencia = 0.7f, Dispersion = 4f, Velocidad = 1f, Recarga = 2.5f, Alcance = 10f };
        public override bool OcultaArmaDelJuego => true;
        public override WeaponKind[] ArmasDelJuego => new[] { WeaponKind.Pistol };

        Obra trabajo;
        float ajustando;

        static bool Reparable(string tipo) => tipo == "tripode" || tipo == "bolsas" || tipo == "torreta" || tipo == "barricada" || tipo == "parapeto_muralla";

        // Lo mas valioso por metro: un arma trabada vale mas que un aparato por vencer.
        Obra Pendiente()
        {
            Obra mejor = null; float nota = 0f;
            for (int i = 0; i < ObrasDeTropa.Todas.Count; i++)
            {
                var o = ObrasDeTropa.Todas[i];
                if (o.Bando != Yo.Team || Distancia(o.Pos) > 35f) continue;
                float valor = o.Tipo == "traba" ? 60f : Reparable(o.Tipo) && o.Restante < 15f ? 40f : 0f;
                float n = valor / Mathf.Max(2f, Distancia(o.Pos));
                if (n > nota) { nota = n; mejor = o; }
            }
            return mejor;
        }

        protected override bool Decidir(float dt)
        {
            if (trabajo == null || trabajo.Terminada) { trabajo = Pendiente(); ajustando = 0f; }
            var cerca = Enemigo(Ficha.Alcance + 2f);
            if (trabajo == null && cerca == null) return false;
            ulong h = 0;
            if (cerca != null) h |= H.MuyCerca;
            if (trabajo != null && (ajustando > 0f && Distancia(trabajo.Pos) < AlAlcance + 0.6f || Distancia(trabajo.Pos) <= AlAlcance)) h |= H.JuntoAlAliado;
            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0: Estado = "defendiendose"; ajustando = 0f; Frenar(); Disparar(cerca, dt); return true;
                case 1:
                    if (trabajo == null) return false;
                    Estado = "yendo"; ajustando = 0f; Ir(trabajo.Pos, AlAlcance - 0.1f, dt); return true;
                case 2:
                    Estado = "ajustando"; Obraje.Plantarse(Yo); Mirar(trabajo.Pos, dt); Propio();
                    ajustando += dt;
                    if (ajustando >= Ajuste) Reparar();
                    return true;
            }
            return false;
        }

        void Reparar()
        {
            var marca = ObrasDeTropa.Crear("arreglo_tuerca", Yo, trabajo.Pos, 1f, 60f);
            marca.Usos = 1;
            if (trabajo.Tipo == "traba") ObrasDeTropa.Retirar(trabajo);
            else trabajo.Restante += Prorroga;
            trabajo = null; ajustando = 0f;
        }

        public override HechoDeArena Hecho() => new HechoTuerca();
    }

    sealed class HechoTuerca : HechoDeArena
    {
        Soldier aliado, enemigo;
        Obra tripode, traba;
        ArmaDeTropa fusil;

        public override string Texto => "A un tripode a punto de vencer le suma 30 s y le destraba el arma a un companero, que vuelve a tirar";
        public override float Segundos => 18f;

        public override void Montar(Arena a)
        {
            aliado = a.Aliado(4f, 7f); enemigo = a.Enemigo(10f, 24f, 900);
            var p = a.P(-4f, 5f); p.y = a.Origen.y;
            var g = Obraje.Grupo("Tripode_Aliado", p);
            Obraje.Pieza(g, new Vector3(0f, 0.3f, 0f), new Vector3(0.06f, 0.6f, 0.06f), Tinta.Metal);
            Obraje.Pieza(g, new Vector3(0f, 0.03f, 0f), new Vector3(0.7f, 0.05f, 0.08f), Tinta.Metal);
            Obraje.Pieza(g, new Vector3(0f, 0.03f, 0f), new Vector3(0.08f, 0.05f, 0.7f), Tinta.Metal);
            Obraje.Pieza(g, new Vector3(0f, 0.68f, 0.1f), new Vector3(0.14f, 0.16f, 0.5f), Tinta.Negro);
            tripode = ObrasDeTropa.Crear("tripode", null, p, 1f, 12f, g);
            traba = ObrasDeTropa.Crear("traba", null, aliado.transform.position, 0.5f, 60f);
            var espec = EspecDeArma.Fusil; espec.Dispersion = 0f; espec.Cadencia = 0.5f;
            fusil = new ArmaDeTropa(aliado, espec);
        }

        public override void Paso(Arena a, float dt)
        {
            fusil.Tick(dt);
            if (!traba.Terminada || !aliado.Health.IsAlive) return;
            var centro = enemigo.transform.position + Vector3.up * 0.2f;
            var boca = aliado.transform.position + Vector3.up * 0.5f + Obraje.Plano(centro - aliado.transform.position).normalized * 0.65f;
            fusil.TryFire(boca, fusil.Apuntar(boca, centro));
        }

        public override bool Cumplido(Arena a) => !tripode.Terminada && tripode.Restante >= 30f && traba.Terminada && a.Obras("arreglo_tuerca") >= 2 && a.DanoDe(aliado) > 0;
        public override string Detalle(Arena a) => $"tripode={(tripode.Terminada ? -1f : tripode.Restante):0.0}s destrabado={traba.Terminada} arreglos={a.Obras("arreglo_tuerca")} danoDelCompanero={a.DanoDe(aliado)}";
    }

    // ------------------------------------------------------------------ SOL-24: lanzallamas
    [TipoDeTropa("ingenieros-06")]
    public sealed class Soldado_Ingenieros06 : SoldadoVida
    {
        const float Puesto = 6.5f, Rociado = 2.2f, Brasas = 8f, RadioDelFuego = 2.2f;
        static readonly AccionGoap[] acciones =
        {
            Acto("soltar y huir", 1f).Requiere(H.BajoFuego).Produce(H.BajoFuego, false),
            Acto("tomar distancia de fuego", 2f).Requiere(H.BajoFuego, false).Requiere(H.EnRango, false).Produce(H.EnRango),
            Acto("esperar en el paso", 3f).Requiere(H.BajoFuego, false).Requiere(H.EnRango).Requiere(H.Listo, false).Produce(H.Hecho),
            Acto("rociar", 1f).Requiere(H.BajoFuego, false).Requiere(H.EnRango).Requiere(H.Listo).Produce(H.Hecho),
        };

        public override bool OcultaArmaDelJuego => true;
        public override WeaponKind[] ArmasDelJuego => new[] { WeaponKind.Shotgun, WeaponKind.Pistol };

        Vector3 paso, foco;
        bool hayPaso;
        float revisar, rociando, enfriado, chorro;
        Obra llama;

        // El tanque estalla si lo matan.
        public override void AlMorir()
        {
            ObrasDeTropa.Explotar(Yo, Yo.transform.position, 3f, 40);
            if (Application.isPlaying) SP.Vfx.Vfx.Explosion(Yo.transform.position, 1.6f);
        }

        // Estrechamiento: un punto del camino hacia el enemigo con pared a los dos lados. Gana el mas cercano al enemigo.
        bool Estrechamiento(Vector3 enemigo, out Vector3 centro)
        {
            centro = default;
            var yo = Yo.transform.position;
            var u = Obraje.Plano(enemigo - yo);
            float largo = u.magnitude;
            if (largo < 4f) return false;
            u /= largo;
            var lado = Vector3.Cross(Vector3.up, u);
            for (float d = largo - 1f; d > 2f; d -= 0.7f)
            {
                var p = yo + u * d; p.y = yo.y + 0.3f;
                float a = Obraje.Solido(p, lado, 3.5f, 0.4f); if (a < 0f) continue;
                float b = Obraje.Solido(p, -lado, 3.5f, 0.4f); if (b < 0f || a + b > 4f) continue;
                centro = p + lado * ((a - b) * 0.5f); centro.y = yo.y;
                return true;
            }
            return false;
        }

        bool AliadoEnElCono(Vector3 hacia)
        {
            var todos = ActorRegistry.All;
            var u = Obraje.Plano(hacia - Yo.transform.position).normalized;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (!Vivo_(s) || s == Yo || s.Team != Yo.Team) continue;
                var d = Obraje.Plano(s.transform.position - Yo.transform.position);
                if (d.magnitude < 10f && (Vector3.Angle(u, d) < 25f || Obraje.Lejania(s.transform.position, hacia) < RadioDelFuego)) return true;
            }
            return false;
        }

        protected override bool Decidir(float dt)
        {
            var blanco = Enemigo(Ficha.Alcance + 25f, 0f, false);
            if (blanco == null) { rociando = 0f; hayPaso = false; return false; }
            revisar -= dt;
            if (revisar <= 0f && rociando <= 0f)
            {
                revisar = 0.5f;
                // Un paso ya elegido no se suelta porque el primero en llegar lo haya cruzado.
                if (Estrechamiento(blanco.transform.position, out var p)) { paso = p; hayPaso = true; }
                else if (hayPaso && Distancia(paso) > 14f) hayPaso = false;
            }
            var donde = hayPaso ? paso : blanco.transform.position;
            bool encendido = llama != null && !llama.Terminada;

            ulong h = 0;
            if (Yo.Health.Current < Yo.Health.MaxHealth * 0.3f) h |= H.BajoFuego;
            if (Distancia(donde) <= (hayPaso ? Puesto + 1f : Ficha.Alcance)) h |= H.EnRango;
            bool aTiro = Obraje.Lejania(blanco.transform.position, donde) <= (hayPaso ? 6.5f : 2f);
            if (rociando > 0f || Reloj >= enfriado && aTiro && !AliadoEnElCono(donde)) h |= H.Listo;

            switch (Planear(acciones, h, H.Hecho, H.Hecho))
            {
                case 0: Estado = "huyendo"; rociando = 0f; Ir(Lejos(blanco.transform.position, 10f), 0.6f, dt); return true;
                case 1:
                    Estado = "avanzando";
                    Ir(donde - Obraje.Plano(donde - Yo.transform.position).normalized * Puesto, 0.4f, dt);
                    return true;
                case 2:
                    Estado = encendido ? "cuidando_el_fuego" : "esperando";
                    Obraje.Plantarse(Yo); Mirar(donde, dt);
                    return true;
                case 3:
                    if (rociando <= 0f) foco = hayPaso ? paso : Vector3.MoveTowards(Yo.transform.position, donde, 7f);
                    Obraje.Plantarse(Yo); Mirar(foco, dt);
                    rociando += dt;
                    if (rociando < Ficha.Aviso) { Estado = "apuntando_lanza"; Animar(Clips.Atacar); return true; }
                    Estado = "rociando"; Propio();
                    Encender(Obraje.Piso(foco, Yo));
                    Chorro(dt);
                    if (rociando >= Ficha.Aviso + Rociado) { rociando = 0f; enfriado = Reloj + 10f; }
                    return true;
            }
            return false;
        }

        // El chorro quema de frente mientras sale.
        void Chorro(float dt)
        {
            var marca = ObrasDeTropa.Buscar("chorro_brasa", Yo.Id);
            if (marca == null) marca = ObrasDeTropa.Crear("chorro_brasa", Yo, foco, 1f, 0.2f);
            marca.Restante = 0.2f;
            chorro += dt;
            if (chorro < 0.5f) return;
            chorro = 0f;
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (!Vivo_(s) || s.Team == Yo.Team) continue;
                var d = Obraje.Plano(s.transform.position - Yo.transform.position);
                if (d.magnitude <= Ficha.Alcance && Vector3.Angle(Yo.transform.forward, d) < 20f) s.Health.TakeDamage(4, Yo.Id);
            }
        }

        // Un charco de fuego en el piso: 10 de dano por segundo a lo que este encima, aunque el ya no rocie.
        void Encender(Vector3 p)
        {
            if (llama != null && !llama.Terminada && Obraje.Lejania(llama.Pos, p) < 1f) { llama.Restante = Mathf.Max(llama.Restante, Brasas - Rociado); return; }
            var g = Obraje.Grupo("Fuego_Brasa", p);
            for (int i = 0; i < 9; i++)
            {
                float a = i * 2.4f, r = RadioDelFuego * 0.85f * Mathf.Sqrt((i + 0.3f) / 9f);
                var en = new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r);
                Obraje.Pieza(g, en + Vector3.up * 0.02f, new Vector3(0.9f, 0.03f, 0.9f), Tinta.Rojo, a * 40f);
                Obraje.Pieza(g, en + Vector3.up * 0.25f, new Vector3(0.22f, 0.45f + (i % 3) * 0.16f, 0.22f), (i & 1) == 0 ? Tinta.Naranja : Tinta.Amarillo, a * 30f);
            }
            var quien = Yo;
            float cuenta = 0f;
            llama = ObrasDeTropa.Crear("fuego_brasa", quien, p, RadioDelFuego, Brasas, g);
            llama.AlAvanzar = (o, dt) =>
            {
                if (o.Objeto != null) o.Objeto.transform.localScale = new Vector3(1f, 0.8f + 0.35f * Mathf.Abs(Mathf.Sin(o.Edad * 11f)), 1f);
                cuenta += dt;
                if (cuenta < 0.5f) return;
                cuenta -= 0.5f;
                var todos = ActorRegistry.All;
                for (int i = 0; i < todos.Count; i++)
                {
                    var s = todos[i];
                    if (Vivo_(s) && s.Team != o.Bando && Obraje.Lejania(s.transform.position, o.Pos) <= o.Radio) s.Health.TakeDamage(5, quien.Id);
                }
            };
        }

        public override HechoDeArena Hecho() => new HechoBrasa();
    }

    sealed class HechoBrasa : HechoDeArena
    {
        readonly Soldier[] e = new Soldier[3];
        readonly int[] alApagar = new int[3];
        bool roceando, apagado;

        public override string Texto => "Tres enemigos pasan por un hueco de 3 m: el suelo ardiendo los sigue quemando despues de que deja de rociar";
        public override float Segundos => 18f;

        public override void Montar(Arena a)
        {
            a.Muro(-5f, 10f, 7f, 2.4f, 0.5f); a.Muro(5f, 10f, 7f, 2.4f, 0.5f);
            for (int i = 0; i < 3; i++)
            {
                float x = i == 0 ? -0.5f : i == 1 ? 0.5f : 0f, z = 20f + i * 2f;
                e[i] = a.Enemigo(x, z, 300);
                a.Caminar(e[i], x, 1f, 1.6f);
            }
        }

        public override void Paso(Arena a, float dt)
        {
            bool sale = a.Obras("chorro_brasa") > 0;
            if (roceando && !sale && !apagado)
            {
                apagado = true;
                for (int i = 0; i < 3; i++) alApagar[i] = a.DanoA(e[i]);
            }
            roceando = sale;
        }

        int Despues(Arena a, int i) => apagado ? a.DanoA(e[i]) - alApagar[i] : 0;
        public override bool Cumplido(Arena a) => apagado && Despues(a, 0) >= 10 && Despues(a, 1) >= 10 && Despues(a, 2) >= 10 && a.DanoA(e[0]) >= 20 && a.DanoA(e[1]) >= 20 && a.DanoA(e[2]) >= 20;
        public override string Detalle(Arena a) => $"fuego={a.Obras("fuego_brasa")} apagado={apagado} danoDespues={Despues(a, 0)}/{Despues(a, 1)}/{Despues(a, 2)} total={a.DanoA(e[0])}/{a.DanoA(e[1])}/{a.DanoA(e[2])}";
    }
}
