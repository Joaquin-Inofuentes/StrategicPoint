using System.Collections.Generic;
using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Efectos;
using SP.Presentation;

namespace SP.Enemigos
{
    // MORTERO "YUNQUE": emplazamiento de fuego indirecto (plan 7.E, P3.3). Tubo con bipode y placa base, caja de granadas y un operador agachado.
    //   VIGILA    el operador mira alrededor; recuerda donde vio por ultima vez a la escuadra (el o cualquier companero).
    //   CARGA     saca una granada de la caja, la lleva a la boca del tubo (aviso: sonido y luz ambar, 1,2 s) y la suelta.
    //   RETROCEDE el tubo patea, sale el anillo de humo, el operador se tapa los oidos; CB-24 anuncia el impacto 1,8 s antes.
    //   HUYE      con la escuadra a 12 m el operador abandona el tubo y corre; vuelve cuando se alejan.
    // Contrajuego: acercarse (a menos de 15 m no puede tirar), flanquearlo o bajarlo de lejos.
    public sealed class EnemigoMortero : EnemigoDeCampo
    {
        public const string Prefijo = "Mortero";
        public const int Vida = 90, TopeSimultaneo = 2;
        public static Color Acento => KitDeEnemigo.AcentoBermellon;
        public override int VidaBase => Vida;
        public override SP.Presentation.IconoDeEnemigo Icono => SP.Presentation.IconoDeEnemigo.Mortero;

        public const float AlcanceMinimo = 15f, AlcanceMaximo = 70f, DistanciaDeHuida = 12f, DistanciaDeRegreso = 24f;
        public const float SegundosDeCarga = 1.2f, SegundosDeVuelo = 1.8f, SegundosEntreTiros = 5f, SegundosDeMemoria = 12f;
        public const float RadioDeImpacto = 4.5f, Dispersion = 1.5f, VelocidadDeHuida = 4.5f;
        public const int Dano = 55;
        const float LargoDelTubo = 1.0f, InclinacionDelTubo = 30f, DuracionDelAnillo = 0.9f;

        public enum Fase { Vigila, Carga, Retrocede, Huye, Vuelve, Muerto }

        public static EnemigoMortero Aplicar(Soldier s) => KitDeEnemigo.Convertir<EnemigoMortero>(s, Prefijo, TopeSimultaneo);

        public Fase Estado { get; private set; } = Fase.Vigila;
        public Transform Emplazamiento { get; private set; }
        public bool Abandonado { get; private set; }
        public int Impactos { get; private set; }
        public int Danados { get; private set; }
        public int GranadasEnVuelo => granadas.Count;
        public Vector3? UltimaPosicionConocida => memoria > 0f ? conocida : (Vector3?)null;

        struct Granada { public Vector3 Punto; public float Resta; }
        readonly List<Granada> granadas = new List<Granada>(2);
        System.Random azar;
        Vector3 conocida, puesto; float memoria, proximaMirada, espera = 1.5f, tPatada = 9f;

        // Partes animadas
        Transform tubo, boca, anillo, granadaEnMano, operador, torso, cabeza;
        PataDeDosHuesos piernaIzq, piernaDer, brazoIzq, brazoDer;
        Renderer luzBoca, lamparaCaja, anilloR;
        Resorte retroceso, sacudida;
        Oscilador respiracion, carrera;
        float agache, taparse, fasePaso;
        Vector3 posAnterior;

        protected override Vector3 TamanoDeColision => new Vector3(1.1f, 1.25f, 1.2f);
        protected override Transform CabezaDelModelo => cabeza;
        protected override float SegundosDeMuerte => 3f;

        // -------------------------------------------------------------- modelo
        protected override void ConstruirModelo(Transform raiz)
        {
            azar = new System.Random(Soldado.Id * 6271 + 5);
            puesto = transform.position;
            posAnterior = transform.position;
            var acero = KitDeEnemigo.Acero; var metal = KitDeEnemigo.Metal; var oliva = KitDeEnemigo.Oliva; var goma = KitDeEnemigo.Caucho;
            var ambar = KitDeEnemigo.Luz(Acento);
            var piel = KitDeEnemigo.Material("piel", new Color(0.55f, 0.38f, 0.28f), 0.2f);

            Emplazamiento = KitDeEnemigo.Nodo(raiz, "Emplazamiento", Vector3.zero);
            var e = Emplazamiento;
            KitDeEnemigo.Pieza(e, "PlacaBase", MallaProcedural.Revolucion(8, new Vector2(0.38f, 0f), new Vector2(0.34f, 0.06f), new Vector2(0.14f, 0.1f)), acero, new Vector3(0f, 0f, 0.1f));
            tubo = KitDeEnemigo.Nodo(e, "Tubo", new Vector3(0f, 0.09f, 0.1f), new Vector3(InclinacionDelTubo, 0f, 0f));
            KitDeEnemigo.Pieza(tubo, "Canon", MallaProcedural.Cilindro(0.1f, LargoDelTubo, 10), oliva, new Vector3(0f, LargoDelTubo * 0.5f, 0f));
            KitDeEnemigo.Pieza(tubo, "Culata", MallaProcedural.Cupula(0.13f, 10, 2), acero, new Vector3(0f, 0.05f, 0f), new Vector3(180f, 0f, 0f));
            KitDeEnemigo.Pieza(tubo, "Abrazadera", MallaProcedural.Anillo(0.12f, 0.04f, 10), metal, new Vector3(0f, 0.6f, 0f));
            KitDeEnemigo.Pieza(tubo, "Mira", MallaProcedural.Caja(new Vector3(0.08f, 0.12f, 0.08f), 0.015f), acero, new Vector3(0.16f, 0.66f, 0f));
            luzBoca = KitDeEnemigo.Pieza(tubo, "LuzBoca", MallaProcedural.Anillo(0.115f, 0.035f, 12), ambar, new Vector3(0f, LargoDelTubo - 0.01f, 0f));
            boca = KitDeEnemigo.Nodo(tubo, "Boca", new Vector3(0f, LargoDelTubo, 0f));
            for (int s = -1; s <= 1; s += 2)
            {
                KitDeEnemigo.Pieza(e, "PataBipode", MallaProcedural.Cilindro(0.028f, 0.72f, 6), metal, new Vector3(s * 0.2f, 0.3f, 0.52f), new Vector3(-12f, 0f, s * 26f));
                KitDeEnemigo.Pieza(e, "Zapata", MallaProcedural.Caja(new Vector3(0.14f, 0.04f, 0.14f), 0.01f), acero, new Vector3(s * 0.36f, 0.02f, 0.59f));
            }
            var caja = KitDeEnemigo.Nodo(e, "Caja", new Vector3(0.55f, 0f, -0.1f), new Vector3(0f, -18f, 0f));
            KitDeEnemigo.Pieza(caja, "Cajon", MallaProcedural.Caja(new Vector3(0.46f, 0.24f, 0.62f), 0.03f), oliva, new Vector3(0f, 0.12f, 0f));
            KitDeEnemigo.Pieza(caja, "Franja", MallaProcedural.Caja(new Vector3(0.47f, 0.035f, 0.63f)), ambar, new Vector3(0f, 0.19f, 0f));
            KitDeEnemigo.Pieza(caja, "Tapa", MallaProcedural.Caja(new Vector3(0.46f, 0.04f, 0.62f), 0.01f), oliva, new Vector3(0.3f, 0.36f, 0f), new Vector3(0f, 0f, 72f));
            for (int i = 0; i < 3; i++) ArmarGranada(caja, new Vector3(-0.1f + i * 0.1f, 0.3f, -0.15f + i * 0.14f));
            KitDeEnemigo.Pieza(caja, "Mastil", MallaProcedural.Cilindro(0.015f, 0.5f, 5), metal, new Vector3(0.18f, 0.49f, -0.26f));
            lamparaCaja = KitDeEnemigo.Pieza(caja, "Lampara", MallaProcedural.Capsula(0.04f, 0.11f, 8), ambar, new Vector3(0.18f, 0.77f, -0.26f));
            anillo = KitDeEnemigo.Nodo(e, "AnilloDeHumo", new Vector3(0f, 1.05f, 0.65f));
            anilloR = KitDeEnemigo.Pieza(anillo, "Humo", MallaProcedural.Anillo(0.18f, 0.07f, 14), KitDeEnemigo.Material("humo", new Color(0.55f, 0.53f, 0.5f), 0f), Vector3.zero);
            anillo.gameObject.SetActive(false);

            // operador: frente al tubo (+Z), a la izquierda
            operador = KitDeEnemigo.Nodo(raiz, "Operador", new Vector3(-0.4f, 0f, 0.3f));
            torso = KitDeEnemigo.Nodo(operador, "Torso", new Vector3(0f, 0.55f, 0f));
            KitDeEnemigo.Pieza(torso, "Pecho", MallaProcedural.Caja(new Vector3(0.4f, 0.48f, 0.26f), 0.07f), oliva, new Vector3(0f, 0.25f, 0f));
            KitDeEnemigo.Pieza(torso, "Chaleco", MallaProcedural.Caja(new Vector3(0.43f, 0.26f, 0.3f), 0.04f), acero, new Vector3(0f, 0.23f, 0f));
            KitDeEnemigo.Pieza(torso, "Cadera", MallaProcedural.Caja(new Vector3(0.34f, 0.16f, 0.24f), 0.03f), goma, Vector3.zero);
            cabeza = KitDeEnemigo.Nodo(torso, "Cabeza", new Vector3(0f, 0.64f, 0f));
            KitDeEnemigo.Pieza(cabeza, "Cara", MallaProcedural.Caja(new Vector3(0.2f, 0.22f, 0.2f), 0.05f), piel, Vector3.zero);
            KitDeEnemigo.Pieza(cabeza, "Casco", MallaProcedural.Cupula(0.17f, 10, 3), oliva, new Vector3(0f, 0.04f, 0f));
            KitDeEnemigo.Pieza(cabeza, "Orejera", MallaProcedural.Capsula(0.05f, 0.34f, 8), goma, new Vector3(0f, 0f, 0f), new Vector3(0f, 0f, 90f));
            brazoIzq = Brazo("BrazoIzq", -0.24f, -8f, oliva, goma);
            brazoDer = Brazo("BrazoDer", 0.24f, 24f, oliva, goma);
            KitDeEnemigo.Pieza(brazoIzq.Cadera, "Brazalete", MallaProcedural.Cilindro(0.075f, 0.06f, 8), ambar, new Vector3(0f, -0.13f, 0f));
            granadaEnMano = ArmarGranada(brazoDer.Pie, new Vector3(0f, -0.02f, 0.02f));
            granadaEnMano.gameObject.SetActive(false);
            piernaIzq = Pierna("PiernaIzq", -0.12f, acero, goma);
            piernaDer = Pierna("PiernaDer", 0.12f, acero, goma);
            SP.Tropa.PielDeSoldado.Vestir(new SP.Tropa.NodosDePose { Raiz = operador, Torso = torso, Cabeza = cabeza, PiernaI = piernaIzq, PiernaD = piernaDer, BrazoI = brazoIzq, BrazoD = brazoDer },
                SP.Tropa.ClaseDeTropa.Fusilero, SP.Tropa.HornoDeSoldados.Uniforme(new Color(0.80f, 0.70f, 0.50f)), "Pecho", "Chaleco", "Cadera", "Cara", "Casco");
        }

        static Transform ArmarGranada(Transform padre, Vector3 pos)
        {
            var g = KitDeEnemigo.Nodo(padre, "Granada", pos);
            KitDeEnemigo.Pieza(g, "Cuerpo", MallaProcedural.Capsula(0.055f, 0.26f, 8), KitDeEnemigo.Metal, Vector3.zero);
            KitDeEnemigo.Pieza(g, "Banda", MallaProcedural.Cilindro(0.058f, 0.03f, 8), KitDeEnemigo.Luz(Acento), new Vector3(0f, 0.05f, 0f));
            return g;
        }

        PataDeDosHuesos Brazo(string nombre, float x, float guinada, Material manga, Material guante)
        {
            var hombro = KitDeEnemigo.Nodo(torso, nombre, new Vector3(x, 0.4f, 0f), new Vector3(0f, guinada, 0f));
            var b = new PataDeDosHuesos(hombro, nombre, Vector3.zero, 0.27f, 0.27f);
            KitDeEnemigo.Pieza(b.Cadera, "Brazo", MallaProcedural.Capsula(0.065f, 0.32f, 8), manga, new Vector3(0f, -0.13f, 0f));
            KitDeEnemigo.Pieza(b.Rodilla, "Antebrazo", MallaProcedural.Capsula(0.055f, 0.3f, 8), manga, new Vector3(0f, -0.13f, 0f));
            KitDeEnemigo.Pieza(b.Pie, "Mano", MallaProcedural.Caja(new Vector3(0.08f, 0.09f, 0.09f), 0.02f), guante, Vector3.zero);
            return b;
        }

        PataDeDosHuesos Pierna(string nombre, float x, Material pantalon, Material bota)
        {
            var p = new PataDeDosHuesos(operador, nombre, new Vector3(x, 0.55f, 0f), 0.34f, 0.32f);
            KitDeEnemigo.Pieza(p.Cadera, "Muslo", MallaProcedural.Capsula(0.085f, 0.4f, 8), pantalon, new Vector3(0f, -0.17f, 0f));
            KitDeEnemigo.Pieza(p.Rodilla, "Canilla", MallaProcedural.Capsula(0.07f, 0.37f, 8), pantalon, new Vector3(0f, -0.16f, 0f));
            KitDeEnemigo.Pieza(p.Pie, "Bota", MallaProcedural.Caja(new Vector3(0.14f, 0.12f, 0.24f), 0.03f), bota, new Vector3(0f, 0.02f, 0.05f));
            return p;
        }

        // -------------------------------------------------------------- estados
        protected override void Pensar(float dt)
        {
            TickGranadas(dt);
            memoria -= dt; espera -= dt;
            var cercano = KitDeEnemigo.BuscarBlanco(transform.position, AlcanceMaximo);
            float cerca = cercano != null ? Plano(cercano.transform.position - transform.position).magnitude : float.MaxValue;
            proximaMirada -= dt;
            if (proximaMirada <= 0f) { proximaMirada = 0.4f; Observar(); }

            if (cerca <= DistanciaDeHuida && Estado != Fase.Huye) Huir();
            switch (Estado)
            {
                case Fase.Huye:
                    if (cercano != null && cerca < DistanciaDeRegreso)
                    {
                        var lejos = Plano(transform.position - cercano.transform.position);
                        if (lejos.sqrMagnitude < 0.01f) lejos = -transform.forward;
                        Avanzar(transform.position + lejos.normalized * 6f, VelocidadDeHuida, dt, 540f);
                    }
                    else Estado = Fase.Vuelve;
                    break;
                case Fase.Vuelve:
                    if (Plano(puesto - transform.position).magnitude > 0.5f) Avanzar(puesto, VelocidadDeHuida * 0.6f, dt);
                    else Volver();
                    break;
                case Fase.Carga:
                    if (memoria <= 0f || cerca < AlcanceMinimo) { CancelarAviso(); Estado = Fase.Vigila; break; }
                    Mirar(conocida - transform.position, dt, 60f);
                    if (Disparar(SegundosDeCarga)) Lanzar();
                    break;
                case Fase.Retrocede:
                    if (tPatada >= 0.8f) Estado = Fase.Vigila;
                    break;
                default:
                    if (memoria <= 0f) break;
                    float d = Plano(conocida - transform.position).magnitude;
                    if (d < AlcanceMinimo || d > AlcanceMaximo || cerca < AlcanceMinimo) break;
                    Mirar(conocida - transform.position, dt, 60f);
                    if (espera > 0f || Vector3.Angle(transform.forward, Plano(conocida - transform.position)) > 20f) break;
                    Estado = Fase.Carga;
                    Avisar(SfxKind.MorteroCarga);
                    break;
            }
        }

        static Vector3 Plano(Vector3 v) { v.y = 0f; return v; }

        // La posicion conocida es la del aliado mas cercano (en alcance de tiro) que ve el mortero o algun companero.
        void Observar()
        {
            var yo = transform.position;
            Soldier mejor = null; float md = float.MaxValue;
            var actores = ActorRegistry.All;
            for (int i = 0; i < actores.Count; i++)
            {
                var a = actores[i];
                if (!Sirve(a, TeamId.Player) || a.Encarcelado) continue;
                float d = Plano(a.transform.position - yo).magnitude;
                if (d < AlcanceMinimo || d > AlcanceMaximo || d >= md || !LoVen(a)) continue;
                md = d; mejor = a;
            }
            if (mejor == null) return;
            conocida = mejor.transform.position;
            memoria = SegundosDeMemoria;
        }

        static bool Sirve(Soldier a, TeamId bando) => a != null && a.Team == bando && a.Health != null && a.Health.IsAlive && a.gameObject.activeInHierarchy;

        bool LoVen(Soldier blanco)
        {
            var p = blanco.transform.position + Vector3.up * 0.5f;
            if (KitDeEnemigo.LineaLibre(transform.position + Vector3.up * 0.7f, p, transform)) return true;
            var actores = ActorRegistry.All;
            int rayos = 0;
            for (int i = 0; i < actores.Count && rayos < 6; i++)
            {
                var c = actores[i];
                if (c == Soldado || !Sirve(c, TeamId.Enemy) || (c.transform.position - p).sqrMagnitude > 40f * 40f) continue;
                rayos++;
                if (KitDeEnemigo.LineaLibre(c.transform.position + Vector3.up * 0.7f, p, c.transform)) return true;
            }
            return false;
        }

        void Lanzar()
        {
            float ang = (float)azar.NextDouble() * Mathf.PI * 2f, r = (float)azar.NextDouble() * Dispersion;
            var punto = conocida + new Vector3(Mathf.Sin(ang) * r, -SoldierMotor.PivoteSobrePiso, Mathf.Cos(ang) * r);
            granadas.Add(new Granada { Punto = punto, Resta = SegundosDeVuelo });
            CB24_Mortero.Anunciar(punto, SegundosDeVuelo);
            tPatada = 0f; espera = SegundosEntreTiros;
            retroceso.Impulso(-2.4f);
            Estado = Fase.Retrocede;
            if (!Application.isPlaying) return;
            SP.Mensajeria.Suena.En(SfxKind.MorteroSalida, boca.position, 1f, 1f);
            MuzzleLightPool.Flash(boca.position, Acento, 5f, 8f);
        }

        void TickGranadas(float dt)
        {
            for (int i = granadas.Count - 1; i >= 0; i--)
            {
                var g = granadas[i];
                g.Resta -= dt;
                if (g.Resta > 0f) { granadas[i] = g; continue; }
                granadas.RemoveAt(i);
                Impactos++;
                CB24_Mortero.Impactar(g.Punto);
                InfluenciaDeCampo.Explosion(g.Punto, RadioDeImpacto);
                Danados += KitDeEnemigo.DanarEnRadio(g.Punto + Vector3.up * 0.5f, RadioDeImpacto, Dano, Soldado.Id);
            }
        }

        void Huir()
        {
            CancelarAviso();
            Estado = Fase.Huye;
            if (Abandonado) return;
            Abandonado = true;
            Emplazamiento.SetParent(null, true);   // el tubo queda donde esta
            KitDeEnemigo.AjustarColision(Soldado, new Vector3(0.7f, 1.3f, 0.7f));
        }

        void Volver()
        {
            transform.position = puesto;
            var frente = Plano(Emplazamiento.forward);
            if (frente.sqrMagnitude > 0.01f) transform.rotation = Quaternion.LookRotation(frente);
            Emplazamiento.SetParent(Modelo, false);
            Emplazamiento.localPosition = Vector3.zero; Emplazamiento.localRotation = Quaternion.identity;
            Abandonado = false;
            KitDeEnemigo.AjustarColision(Soldado, TamanoDeColision);
            Estado = Fase.Vigila;
        }

        // -------------------------------------------------------------- animacion
        protected override void Animar(float dt)
        {
            float metros = Plano(transform.position - posAnterior).magnitude;
            posAnterior = transform.position;
            bool corre = Estado == Fase.Huye || Estado == Fase.Vuelve;
            float carga = Estado == Fase.Carga ? Mathf.Clamp01((Reloj - InicioDelAviso) / SegundosDeCarga) : 0f;
            respiracion.Avanzar(dt * 0.45f);
            float golpe = sacudida.Tick(dt, 160f, 12f);
            agache = Mathf.MoveTowards(agache, corre ? 0f : 1f, dt * 4f);
            taparse = Mathf.MoveTowards(taparse, Estado == Fase.Retrocede ? 1f : 0f, dt * 6f);

            float cadera = Mathf.Lerp(0.66f, 0.46f, agache) - taparse * 0.06f;
            operador.localPosition = corre ? Vector3.zero : new Vector3(-0.4f, 0f, 0.3f);
            torso.localPosition = new Vector3(0f, cadera + respiracion.Seno() * 0.012f, golpe * 0.08f);
            float inclinacion = corre ? 22f : 10f + taparse * 28f + Mathf.Sin(carga * Mathf.PI) * 14f;
            torso.localRotation = Quaternion.Euler(inclinacion - golpe * 25f, 0f, golpe * 12f);
            float mirada = Estado == Fase.Vigila ? Mathf.Sin(Reloj * 0.7f) * 40f : Estado == Fase.Huye ? Mathf.Sin(Reloj * 3f) * 30f : 25f;
            cabeza.localRotation = Quaternion.Euler(taparse * 20f, mirada * (1f - taparse), 0f);

            if (corre)
            {
                fasePaso += AnimacionProcedural.AvanceDeZancada(metros, 0.55f);
                carrera.Fase = Mathf.Repeat(fasePaso, 1f);
                var a = AnimacionProcedural.Paso(fasePaso, 0.55f, 0.2f);
                var b = AnimacionProcedural.Paso(fasePaso + 0.5f, 0.55f, 0.2f);
                piernaIzq.Cadera.localPosition = new Vector3(-0.12f, cadera, 0f);
                piernaDer.Cadera.localPosition = new Vector3(0.12f, cadera, 0f);
                piernaIzq.Apoyar(a.x, -cadera + 0.06f + a.y);
                piernaDer.Apoyar(b.x, -cadera + 0.06f + b.y);
                brazoIzq.Pose(-carrera.Seno() * 50f, -70f);
                brazoDer.Pose(carrera.Seno() * 50f, -70f);
            }
            else
            {
                // rodilla en tierra
                piernaIzq.Cadera.localPosition = new Vector3(-0.12f, cadera, 0f);
                piernaDer.Cadera.localPosition = new Vector3(0.12f, cadera, 0f);
                piernaIzq.Apoyar(0.26f, -cadera + 0.06f);
                piernaDer.Pose(8f, 102f);
                if (taparse > 0.01f)
                {   // manos a los oidos
                    brazoIzq.Pose(Mathf.Lerp(-30f, -70f, taparse), Mathf.Lerp(-40f, -135f, taparse));
                    brazoDer.Pose(Mathf.Lerp(-30f, -70f, taparse), Mathf.Lerp(-40f, -135f, taparse));
                }
                else
                {
                    // carga: 0..0,35 mete la mano en la caja, despues sube la granada hasta la boca
                    float z, y;
                    if (Estado != Fase.Carga) { z = 0.22f + respiracion.Seno() * 0.03f; y = -0.28f; }
                    else if (carga < 0.35f) { float k = carga / 0.35f; z = Mathf.Lerp(0.22f, -0.25f, k); y = Mathf.Lerp(-0.28f, -0.45f, k); }
                    else { float k = Mathf.Clamp01((carga - 0.35f) / 0.5f); z = Mathf.Lerp(-0.25f, 0.34f, k); y = Mathf.Lerp(-0.45f, 0.04f, k) + Mathf.Sin(k * Mathf.PI) * 0.16f; }
                    brazoDer.Apoyar(z, y, false);
                    brazoIzq.Apoyar(0.28f, -0.24f + (Estado == Fase.Vigila ? Mathf.Sin(Reloj * 1.3f) * 0.04f : 0f), false);
                }
            }
            granadaEnMano.gameObject.SetActive(Estado == Fase.Carga && carga > 0.35f);
            AnimarTubo(dt);

            float pulso = Avisando ? 1.5f + 4f * Mathf.Abs(Mathf.Sin(Reloj * (6f + carga * 14f))) : 1.6f;
            KitDeEnemigo.Iluminar(luzBoca, ColorDeAviso(Acento), pulso);
            KitDeEnemigo.Iluminar(lamparaCaja, ColorDeAviso(Acento), Avisando ? pulso : 1.8f + respiracion.Seno() * 0.8f);
        }

        // El tubo patea hacia abajo, la placa se entierra y el anillo de humo sube y se abre.
        void AnimarTubo(float dt)
        {
            tPatada += dt;
            float r = retroceso.Tick(dt, 220f, 16f);
            tubo.localPosition = new Vector3(0f, 0.09f, 0.1f) + tubo.localRotation * Vector3.up * r;
            tubo.localRotation = Quaternion.Euler(InclinacionDelTubo - r * 30f, 0f, 0f);
            bool humo = tPatada < DuracionDelAnillo;
            if (anillo.gameObject.activeSelf != humo) anillo.gameObject.SetActive(humo);
            if (!humo) return;
            float k = tPatada / DuracionDelAnillo;
            anillo.localPosition = new Vector3(0f, 1.05f + k * 1.1f, 0.65f + k * 0.5f);
            anillo.localRotation = Quaternion.Euler(InclinacionDelTubo, 0f, 0f);
            float esc = 0.7f + k * 3f;
            anillo.localScale = new Vector3(esc, (1f - k) * esc, esc);
        }

        // -------------------------------------------------------------- impacto y muerte
        protected override void AlRecibirImpacto(int dano) => sacudida.Impulso(2.5f);

        protected override void AlMorir()
        {
            Estado = Fase.Muerto;
            granadaEnMano.gameObject.SetActive(false);
            KitDeEnemigo.Iluminar(lamparaCaja, ColorDeAviso(Acento), 0.1f);
            KitDeEnemigo.Iluminar(luzBoca, ColorDeAviso(Acento), 0.1f);
        }

        // El operador cae de espaldas y el tubo se vence sobre el bipode; las granadas en vuelo llegan igual.
        protected override void AnimarMuerte(float dt)
        {
            TickGranadas(dt);
            float k = Mathf.Clamp01(TiempoMuerto / 0.55f); k *= k;
            operador.localRotation = Quaternion.Euler(-85f * k, 15f * k, 0f);
            var p = operador.localPosition; p.y = 0.18f * k; operador.localPosition = p;
            brazoIzq.Pose(-110f * k, -20f);
            brazoDer.Pose(-60f * k, -50f);
            cabeza.localRotation = Quaternion.Euler(-20f * k, 35f * k, 0f);
            tPatada += dt;
            if (!Abandonado) tubo.localRotation = Quaternion.Euler(InclinacionDelTubo + 14f * k, 0f, 9f * k);
            if (anillo.gameObject.activeSelf && tPatada >= DuracionDelAnillo) anillo.gameObject.SetActive(false);
        }

        protected override void AlLiberar() => granadas.Clear();

        protected override void AlDestruir()
        {
            if (!Abandonado || Emplazamiento == null) return;
            if (Application.isPlaying) Destroy(Emplazamiento.gameObject); else DestroyImmediate(Emplazamiento.gameObject);
        }
    }
}
