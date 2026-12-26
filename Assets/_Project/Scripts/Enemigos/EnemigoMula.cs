using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Efectos;
using SP.Presentation;

namespace SP.Enemigos
{
    // MULA: robot terrestre de orugas (plan 7.E, P3.4). Chasis bajo, dos orugas de eslabones, torreta doble, mastil de sensores y antena.
    //   PATRULLA  sin blanco: barre con el sensor y va y viene despacio.
    //   AVANZA    se acerca lento hasta AlcanceDeTiro con linea libre.
    //   APUNTA    aviso: pitido, los canos se aceleran y las luces blanco parpadean.
    //   RAFAGA    10 balas de supresion (CB-19 y el cerebro aliado reaccionan a las balas reales), con retroceso y sacudida.
    // Contrajuego: de frente las balas hacen 30 %, por el panel trasero 150 %; las explosiones entran completas. El chasis gira despacio.
    // Deja huellas de oruga chicas (CB-01).
    public sealed class EnemigoMula : EnemigoDeCampo
    {
        public const string Prefijo = "Mula";
        public const int Vida = 420, TopeSimultaneo = 2;
        public static Color Acento => KitDeEnemigo.AcentoBlancoFrio;
        public override int VidaBase => Vida;
        public override SP.Presentation.IconoDeEnemigo Icono => SP.Presentation.IconoDeEnemigo.Oruga;

        public const float Vision = 55f, AlcanceDeTiro = 26f, Velocidad = 1.8f, GiroDelChasis = 40f, GiroDeTorreta = 90f;
        public const float SegundosDeAviso = 0.9f, SegundosEntreBalas = 0.12f, SegundosEntreRafagas = 2.6f;
        public const int BalasPorRafaga = 10, DanoPorBala = 7;
        public const float FactorFrontal = 0.3f, FactorTrasero = 1.5f, SemianguloFrontal = 70f, SemianguloTrasero = 55f;
        public const float Trocha = 1.1f, AnchoDeHuella = 0.24f;
        const int Eslabones = 18, Ruedas = 4;
        const float MedioLargo = 0.65f, RadioDeOruga = 0.2f, AlturaDeOruga = 0.22f;

        public enum Fase { Patrulla, Avanza, Apunta, Rafaga, Muerto }

        public static EnemigoMula Aplicar(Soldier s) => KitDeEnemigo.Convertir<EnemigoMula>(s, Prefijo, TopeSimultaneo);

        public Fase Estado { get; private set; } = Fase.Patrulla;
        public int Balas { get; private set; }
        public int Frenados { get; private set; }
        public float MetrosRodados { get; private set; }
        public float YawDeTorreta => yaw;
        // true si el golpe en curso es una bala directa (no una explosion ni un golpe de guion): solo eso frena el blindaje.
        public System.Func<bool> EsBala;

        System.Random azar;
        Vector3 casa, posAnterior; float yawAnterior;
        float espera = 1f, proximaBala, yaw, velocidadDeYaw, giroDeCanos, faseIzq, faseDer, tFogonazo = 9f;
        int balasPendientes, serieVista;

        // Partes animadas
        Transform chasis, torreta, canos, antena, antenaPunta, sensor, fogonazo, boca;
        readonly Transform[] eslabonesIzq = new Transform[Eslabones], eslabonesDer = new Transform[Eslabones];
        readonly Transform[] ruedasIzq = new Transform[Ruedas], ruedasDer = new Transform[Ruedas];
        readonly Transform[] humo = new Transform[6];
        Renderer luzSensor, luzTorreta, luzMastil, panel, faro;
        Resorte retroceso, sacudida, vaiven, balanceo;
        Vector3 torretaSalto;

        protected override Vector3 TamanoDeColision => new Vector3(1.35f, 1.25f, 1.7f);
        protected override float SegundosDeMuerte => 3f;

        // -------------------------------------------------------------- modelo
        protected override void ConstruirModelo(Transform raiz)
        {
            azar = new System.Random(Soldado.Id * 9343 + 11);
            casa = posAnterior = transform.position; yawAnterior = transform.eulerAngles.y;
            var acero = KitDeEnemigo.Acero; var metal = KitDeEnemigo.Metal; var oliva = KitDeEnemigo.Oliva; var goma = KitDeEnemigo.Caucho;
            var blanco = KitDeEnemigo.Luz(Acento);

            for (int lado = -1; lado <= 1; lado += 2)
            {
                var oruga = KitDeEnemigo.Nodo(raiz, lado < 0 ? "OrugaIzq" : "OrugaDer", new Vector3(lado * Trocha * 0.5f, 0f, 0f));
                var links = lado < 0 ? eslabonesIzq : eslabonesDer;
                for (int i = 0; i < Eslabones; i++)
                    links[i] = KitDeEnemigo.Pieza(oruga, "Eslabon", MallaProcedural.Caja(new Vector3(AnchoDeHuella, 0.05f, 0.17f), 0.012f), goma, Vector3.zero).transform;
                var ruedas = lado < 0 ? ruedasIzq : ruedasDer;
                for (int i = 0; i < Ruedas; i++)
                {
                    float z = Mathf.Lerp(-MedioLargo, MedioLargo, i / (Ruedas - 1f));
                    var eje = KitDeEnemigo.Nodo(oruga, "Rueda", new Vector3(0f, AlturaDeOruga, z));
                    KitDeEnemigo.Pieza(eje, "Llanta", MallaProcedural.Cilindro(0.17f, 0.16f, 8), acero, Vector3.zero, new Vector3(0f, 0f, 90f));
                    KitDeEnemigo.Pieza(eje, "Rayo", MallaProcedural.Caja(new Vector3(0.18f, 0.26f, 0.045f)), metal, Vector3.zero);
                    ruedas[i] = eje;
                }
                PonerOruga(links, 0f);
            }

            chasis = KitDeEnemigo.Nodo(raiz, "Chasis", new Vector3(0f, 0.28f, 0f));
            KitDeEnemigo.Pieza(chasis, "Casco", MallaProcedural.Caja(new Vector3(0.82f, 0.34f, 1.4f), 0.07f), oliva, new Vector3(0f, 0.14f, 0f));
            KitDeEnemigo.Pieza(chasis, "Glacis", MallaProcedural.Cuna(new Vector3(1.3f, 0.34f, 0.36f)), acero, new Vector3(0f, 0.24f, 0.83f));
            KitDeEnemigo.Pieza(chasis, "Defensa", MallaProcedural.Caja(new Vector3(1.36f, 0.12f, 0.1f), 0.03f), metal, new Vector3(0f, 0.12f, 1.02f));
            for (int lado = -1; lado <= 1; lado += 2)
            {
                KitDeEnemigo.Pieza(chasis, "Faldon", MallaProcedural.Caja(new Vector3(0.34f, 0.07f, 1.6f), 0.02f), oliva, new Vector3(lado * 0.56f, 0.21f, 0f));
                KitDeEnemigo.Pieza(chasis, "Alforja", MallaProcedural.Caja(new Vector3(0.24f, 0.18f, 0.5f), 0.04f), acero, new Vector3(lado * 0.54f, 0.33f, -0.3f));
                KitDeEnemigo.Pieza(chasis, "Marcador", MallaProcedural.Caja(new Vector3(0.03f, 0.035f, 1.2f)), blanco, new Vector3(lado * 0.735f, 0.21f, 0f));
            }
            faro = KitDeEnemigo.Pieza(chasis, "Faro", MallaProcedural.Caja(new Vector3(0.6f, 0.035f, 0.03f)), blanco, new Vector3(0f, 0.13f, 1.08f));
            // panel trasero: el punto debil, con rejilla encendida
            panel = KitDeEnemigo.Pieza(chasis, "PanelTrasero", MallaProcedural.Caja(new Vector3(0.6f, 0.26f, 0.05f), 0.015f), blanco, new Vector3(0f, 0.16f, -0.72f));
            for (int i = 0; i < 4; i++)
                KitDeEnemigo.Pieza(chasis, "Rejilla", MallaProcedural.Caja(new Vector3(0.66f, 0.028f, 0.05f)), acero, new Vector3(0f, 0.07f + i * 0.065f, -0.755f));

            torreta = KitDeEnemigo.Nodo(chasis, "Torreta", new Vector3(0f, 0.34f, 0.08f));
            KitDeEnemigo.Pieza(torreta, "Aro", MallaProcedural.Cilindro(0.34f, 0.08f, 10), acero, new Vector3(0f, 0.03f, 0f));
            KitDeEnemigo.Pieza(torreta, "Domo", MallaProcedural.TroncoDeCono(0.3f, 0.19f, 0.26f, 8), oliva, new Vector3(0f, 0.2f, 0f));
            KitDeEnemigo.Pieza(torreta, "Municion", MallaProcedural.Caja(new Vector3(0.18f, 0.2f, 0.28f), 0.03f), acero, new Vector3(-0.33f, 0.18f, -0.04f));
            luzTorreta = KitDeEnemigo.Pieza(torreta, "Visor", MallaProcedural.Caja(new Vector3(0.2f, 0.05f, 0.03f)), blanco, new Vector3(0f, 0.27f, 0.23f));
            canos = KitDeEnemigo.Nodo(torreta, "Canos", new Vector3(0f, 0.18f, 0.3f));
            var tubos = KitDeEnemigo.Nodo(canos, "Tambor", Vector3.zero);
            for (int lado = -1; lado <= 1; lado += 2)
            {
                KitDeEnemigo.Pieza(tubos, "Cano", MallaProcedural.Cilindro(0.035f, 0.66f, 8), metal, new Vector3(lado * 0.07f, 0f, 0.33f), new Vector3(90f, 0f, 0f));
                KitDeEnemigo.Pieza(tubos, "Freno", MallaProcedural.Cilindro(0.052f, 0.1f, 8), acero, new Vector3(lado * 0.07f, 0f, 0.66f), new Vector3(90f, 0f, 0f));
            }
            KitDeEnemigo.Pieza(canos, "Afuste", MallaProcedural.Caja(new Vector3(0.26f, 0.13f, 0.2f), 0.03f), acero, new Vector3(0f, 0f, 0.04f));
            boca = KitDeEnemigo.Nodo(canos, "Boca", new Vector3(0f, 0f, 0.76f));
            fogonazo = KitDeEnemigo.Pieza(boca, "Fogonazo", MallaProcedural.Revolucion(5, new Vector2(0f, -0.04f), new Vector2(0.13f, 0.05f), new Vector2(0f, 0.34f)),
                KitDeEnemigo.Luz(KitDeEnemigo.AcentoAmbar), Vector3.zero, new Vector3(90f, 0f, 0f)).transform;
            fogonazo.gameObject.SetActive(false);

            var mastil = KitDeEnemigo.Nodo(chasis, "Mastil", new Vector3(0.28f, 0.3f, -0.48f));
            KitDeEnemigo.Pieza(mastil, "Poste", MallaProcedural.Cilindro(0.04f, 0.82f, 6), metal, new Vector3(0f, 0.41f, 0f));
            sensor = KitDeEnemigo.Nodo(mastil, "Sensor", new Vector3(0f, 0.86f, 0f));
            KitDeEnemigo.Pieza(sensor, "Cabezal", MallaProcedural.Caja(new Vector3(0.26f, 0.15f, 0.16f), 0.035f), acero, Vector3.zero);
            luzSensor = KitDeEnemigo.Pieza(sensor, "Lente", MallaProcedural.Cilindro(0.048f, 0.03f, 10), blanco, new Vector3(0f, 0f, 0.09f), new Vector3(90f, 0f, 0f));
            luzMastil = KitDeEnemigo.Pieza(sensor, "Baliza", MallaProcedural.Capsula(0.04f, 0.12f, 8), blanco, new Vector3(0f, 0.13f, 0f));
            antena = KitDeEnemigo.Nodo(chasis, "Antena", new Vector3(-0.3f, 0.3f, -0.56f));
            KitDeEnemigo.Pieza(antena, "Varilla", MallaProcedural.Cilindro(0.014f, 0.6f, 5), goma, new Vector3(0f, 0.3f, 0f));
            antenaPunta = KitDeEnemigo.Nodo(antena, "Tramo", new Vector3(0f, 0.6f, 0f));
            KitDeEnemigo.Pieza(antenaPunta, "Varilla", MallaProcedural.Cilindro(0.01f, 0.45f, 5), goma, new Vector3(0f, 0.22f, 0f));
            KitDeEnemigo.Pieza(antenaPunta, "Punta", MallaProcedural.Capsula(0.028f, 0.07f, 6), blanco, new Vector3(0f, 0.46f, 0f));

            var gris = KitDeEnemigo.Material("humo_negro", new Color(0.09f, 0.085f, 0.08f), 0f);
            for (int i = 0; i < humo.Length; i++)
            {
                humo[i] = KitDeEnemigo.Pieza(raiz, "Humo", MallaProcedural.Capsula(0.14f, 0.3f, 6, 1), gris, Vector3.zero).transform;
                humo[i].gameObject.SetActive(false);
            }

            Soldado.Health.FiltroDeDano = Blindaje;
            serieVista = Projectile.SerieDeImpactosEnSoldado;
            EsBala = EsBalaDirecta;
            CintaDeSuelo.Registrar(raiz, Trocha, AnchoDeHuella, true);
        }

        // Punto s (metros) del recorrido cerrado de la oruga: tramo de abajo, rueda de adelante, tramo de arriba y rueda de atras.
        static void PonerOruga(Transform[] links, float fase)
        {
            float recta = MedioLargo * 2f, arco = Mathf.PI * RadioDeOruga, total = (recta + arco) * 2f;
            for (int i = 0; i < links.Length; i++)
            {
                float s = Mathf.Repeat(fase + total * i / links.Length, total);
                float y, z, giro;
                if (s < recta) { z = MedioLargo - s; y = -RadioDeOruga; giro = 0f; }
                else if (s < recta + arco) { float a = (s - recta) / RadioDeOruga; z = -MedioLargo - Mathf.Sin(a) * RadioDeOruga; y = -Mathf.Cos(a) * RadioDeOruga; giro = a * Mathf.Rad2Deg; }
                else if (s < recta * 2f + arco) { z = -MedioLargo + (s - recta - arco); y = RadioDeOruga; giro = 180f; }
                else { float a = (s - recta * 2f - arco) / RadioDeOruga; z = MedioLargo + Mathf.Sin(a) * RadioDeOruga; y = Mathf.Cos(a) * RadioDeOruga; giro = 180f + a * Mathf.Rad2Deg; }
                links[i].localPosition = new Vector3(0f, AlturaDeOruga + y, z);
                links[i].localRotation = Quaternion.Euler(giro, 0f, 0f);
            }
        }

        // -------------------------------------------------------------- blindaje
        public float FactorPorOrigen(Vector3 origen)
        {
            var d = origen - transform.position; d.y = 0f;
            if (d.sqrMagnitude < 0.01f) return 1f;
            float ang = Vector3.Angle(transform.forward, d);
            if (ang <= SemianguloFrontal) return FactorFrontal;
            return ang >= 180f - SemianguloTrasero ? FactorTrasero : 1f;
        }

        bool EsBalaDirecta()
        {
            bool bala = Projectile.SerieDeImpactosEnSoldado != serieVista && Projectile.UltimoSoldadoImpactado == Soldado;
            serieVista = Projectile.SerieDeImpactosEnSoldado;
            return bala;
        }

        int Blindaje(int dano, int atacanteId, bool cabeza)
        {
            if (atacanteId < 0 || (EsBala != null && !EsBala())) return dano;   // explosion, barril o guion
            var atacante = ActorRegistry.FindById(atacanteId);
            if (atacante == null) return dano;
            float k = FactorPorOrigen(atacante.transform.position);
            if (k < 1f)
            {
                Frenados++;
                if (Application.isPlaying)
                {
                    var hacia = (atacante.transform.position - transform.position).normalized;
                    ChispasDeMetal.Spawn(transform.position + hacia * 0.9f, hacia);
                    AudioDirector.PlayAt(SfxKind.ImpactoEscudo, transform.position, 0.6f, 1.3f);
                }
            }
            return Mathf.Max(1, Mathf.RoundToInt(dano * k));
        }

        // -------------------------------------------------------------- estados
        protected override void Pensar(float dt)
        {
            espera -= dt;
            if (Blanco == null || Blanco.Health == null || !Blanco.Health.IsAlive || Blanco.Encarcelado || !Blanco.gameObject.activeInHierarchy
                || (Estado == Fase.Patrulla || Estado == Fase.Avanza)) Blanco = KitDeEnemigo.BuscarBlanco(transform.position, Vision);

            if (Blanco == null)
            {
                CancelarAviso(); balasPendientes = 0; Estado = Fase.Patrulla;
                var meta = casa + Vector3.forward * (Mathf.Repeat(Reloj, 16f) < 8f ? 3f : -3f);
                Avanzar(meta, Velocidad * 0.5f, dt, GiroDelChasis);
                return;
            }

            var d = Blanco.transform.position - transform.position; d.y = 0f;
            bool libre = KitDeEnemigo.LineaLibre(transform.position + Vector3.up * 0.4f, Blanco.transform.position, transform);
            bool encanonado = Mathf.Abs(Mathf.DeltaAngle(yaw, YawHaciaElBlanco())) < 8f;

            if (Estado == Fase.Rafaga)
            {
                Mirar(d, dt, GiroDelChasis);
                proximaBala -= dt;
                while (balasPendientes > 0 && proximaBala <= 0f) { DispararBala(); proximaBala += SegundosEntreBalas; }
                if (balasPendientes <= 0) { Estado = Fase.Avanza; espera = SegundosEntreRafagas; }
                return;
            }
            if (d.magnitude > AlcanceDeTiro || !libre)
            {
                CancelarAviso(); Estado = Fase.Avanza;
                Avanzar(Blanco.transform.position, Velocidad, dt, GiroDelChasis);
                return;
            }
            Mirar(d, dt, GiroDelChasis);
            if (Estado == Fase.Apunta)
            {
                if (Disparar(SegundosDeAviso)) { Estado = Fase.Rafaga; balasPendientes = BalasPorRafaga; proximaBala = 0f; }
            }
            else
            {
                Estado = Fase.Avanza;
                if (espera <= 0f && encanonado) { Estado = Fase.Apunta; Avisar(SfxKind.MulaServo); }
            }
        }

        float YawHaciaElBlanco()
        {
            if (Blanco == null) return 0f;
            var local = transform.InverseTransformDirection(Blanco.transform.position - transform.position);
            return Mathf.Atan2(local.x, local.z) * Mathf.Rad2Deg;
        }

        void DispararBala()
        {
            balasPendientes--; Balas++;
            retroceso.Impulso(-1.6f); sacudida.Impulso(balasPendientes % 2 == 0 ? 0.5f : -0.5f); vaiven.Impulso(-9f);
            tFogonazo = 0f;
            var origen = boca.position;
            var meta = Blanco.transform.position + new Vector3(Azar(0.6f), Azar(0.35f), Azar(0.6f));
            var dir = (meta - origen).normalized;
            EventBus.Instance.Publish(new ShotFiredEvent(Soldado.Id));
            var pool = ProjectilePool.Activo;
            if (Application.isPlaying && pool != null)
            {
                pool.Spawn(origen, dir, Soldado.Id, TeamId.Enemy, DanoPorBala, Projectile.ColorDeTrazadoraEnemiga);
                MuzzleLightPool.Flash(origen, new Color(1f, 0.75f, 0.35f), 4f, 7f);
                AudioDirector.PlayAt(SfxKind.Shoot, origen, 0.7f, 0.8f);
            }
            else if (balasPendientes % 3 == 0 && KitDeEnemigo.LineaLibre(origen, Blanco.transform.position, transform))
                Blanco.Health.TakeDamage(DanoPorBala, Soldado.Id);   // sin pool (simulacion): una de cada tres pega
        }

        float Azar(float m) => ((float)azar.NextDouble() * 2f - 1f) * m;

        // -------------------------------------------------------------- animacion
        float relojDeMotor;

        protected override void Animar(float dt)
        {
            var paso = transform.position - posAnterior; paso.y = 0f;
            float avance = Vector3.Dot(paso, transform.forward);
            float giro = Mathf.DeltaAngle(yawAnterior, transform.eulerAngles.y) * Mathf.Deg2Rad * Trocha * 0.5f;
            posAnterior = transform.position; yawAnterior = transform.eulerAngles.y;
            MetrosRodados += Mathf.Abs(avance) + Mathf.Abs(giro);
            Rodar(eslabonesIzq, ruedasIzq, ref faseIzq, avance + giro);
            Rodar(eslabonesDer, ruedasDer, ref faseDer, avance - giro);

            bool anda = Mathf.Abs(avance) > 0.001f;
            relojDeMotor -= dt;
            if (anda && relojDeMotor <= 0f && Application.isPlaying) { relojDeMotor = 1.8f; AudioDirector.PlayAt(SfxKind.MulaMotor, transform.position, 0.55f, 1f); }
            float motor = Mathf.Sin(Reloj * (anda ? 31f : 19f)) * (anda ? 0.008f : 0.003f);
            float golpe = sacudida.Tick(dt, 240f, 14f), cabeceo = balanceo.Tick(dt, 60f, 7f);
            if (anda && Mathf.Repeat(MetrosRodados, 1.1f) < 0.03f) balanceo.Impulso(6f);
            chasis.localPosition = new Vector3(golpe * 0.04f, 0.28f + motor, retroceso.Valor * 0.12f);
            chasis.localRotation = Quaternion.Euler(cabeceo * 3f + retroceso.Valor * 12f, 0f, golpe * 5f);

            float objetivo = Blanco != null ? YawHaciaElBlanco() : Mathf.Sin(Reloj * 0.6f) * 55f;
            yaw = AnimacionProcedural.GirarConInercia(yaw, objetivo, ref velocidadDeYaw, 0.25f, GiroDeTorreta, dt);
            torreta.localRotation = Quaternion.Euler(0f, yaw, 0f);
            float r = retroceso.Tick(dt, 260f, 18f);
            canos.localPosition = new Vector3(0f, 0.18f, 0.3f + r);
            float giroMeta = Estado == Fase.Rafaga ? 1400f : Avisando ? Mathf.Lerp(100f, 1400f, (Reloj - InicioDelAviso) / SegundosDeAviso) : 0f;
            giroDeCanos = Mathf.MoveTowards(giroDeCanos, giroMeta, 2200f * dt);
            AnimacionProcedural.Girar(canos.GetChild(0), Vector3.forward, giroDeCanos, dt);
            tFogonazo += dt;
            bool fuego = tFogonazo < 0.05f;
            if (fogonazo.gameObject.activeSelf != fuego) fogonazo.gameObject.SetActive(fuego);
            if (fuego) fogonazo.localScale = Vector3.one * (0.8f + Mathf.Repeat(Balas * 0.37f, 0.5f));

            // el sensor barre; al apuntar se clava en el blanco
            float barrido = Blanco != null ? YawHaciaElBlanco() : Mathf.Sin(Reloj * 1.4f) * 110f;
            sensor.localRotation = Quaternion.Euler(Avisando ? 8f : 0f, barrido, 0f);
            float v = vaiven.Tick(dt, 45f, 2.5f);
            float ondeo = Mathf.Sin(Reloj * 2.3f) * 2.5f + (anda ? Mathf.Sin(Reloj * 9f) * 3f : 0f);
            antena.localRotation = Quaternion.Euler(v * 12f + ondeo, 0f, ondeo * 0.6f);
            antenaPunta.localRotation = Quaternion.Euler(v * 22f - ondeo, 0f, ondeo);

            bool parpadeo = Mathf.Repeat(Reloj * 7f, 1f) < 0.5f;
            float alerta = Avisando ? (parpadeo ? 6f : 0.4f) : Estado == Fase.Rafaga ? 4f : 1.8f;
            KitDeEnemigo.Iluminar(luzSensor, ColorDeAviso(Acento), alerta + 0.6f);
            KitDeEnemigo.Iluminar(luzTorreta, ColorDeAviso(Acento), alerta);
            KitDeEnemigo.Iluminar(luzMastil, ColorDeAviso(Acento), Avisando ? alerta : Mathf.Repeat(Reloj, 1.6f) < 0.15f ? 5f : 0.5f);
            KitDeEnemigo.Iluminar(panel, ColorDeAviso(Acento), 1.3f + Mathf.Sin(Reloj * 3f) * 0.5f);
            KitDeEnemigo.Iluminar(faro, ColorDeAviso(Acento), 2f);

            // averiada: humea por el panel
            if (Soldado.Health.Current < Soldado.Health.MaxHealth * 0.4f) Humear(3, new Vector3(0f, 0.7f, -0.7f), 0.7f);
        }

        void Rodar(Transform[] links, Transform[] ruedas, ref float fase, float metros)
        {
            if (Mathf.Abs(metros) < 1e-5f) return;
            fase = Mathf.Repeat(fase + metros, 100f * (MedioLargo * 4f + Mathf.PI * RadioDeOruga * 2f));
            PonerOruga(links, fase);
            foreach (var r in ruedas) r.localRotation *= Quaternion.Euler(metros / RadioDeOruga * Mathf.Rad2Deg, 0f, 0f);
        }

        void Humear(int cuantos, Vector3 origen, float alto)
        {
            for (int i = 0; i < cuantos && i < humo.Length; i++)
            {
                float k = Mathf.Repeat(Reloj * 0.6f + i / (float)cuantos, 1f);
                if (!humo[i].gameObject.activeSelf) humo[i].gameObject.SetActive(true);
                humo[i].localPosition = origen + new Vector3(Mathf.Sin(i * 2.4f) * 0.25f * k, k * alto * 2f, Mathf.Cos(i * 2.4f) * 0.25f * k);
                humo[i].localScale = Vector3.one * Mathf.Sin(k * Mathf.PI) * (0.5f + k);
            }
        }

        // -------------------------------------------------------------- impacto y muerte
        protected override void AlRecibirImpacto(int dano)
        {
            float k = Mathf.Clamp(dano / 15f, 0.4f, 2f);
            sacudida.Impulso(1.6f * k); vaiven.Impulso(14f * k); balanceo.Impulso(5f * k);
        }

        protected override void AlMorir()
        {
            Estado = Fase.Muerto;
            balasPendientes = 0;
            fogonazo.gameObject.SetActive(false);
            torretaSalto = torreta.localPosition;
            KitDeEnemigo.Iluminar(luzTorreta, ColorDeAviso(Acento), 0f);
            KitDeEnemigo.Iluminar(luzMastil, ColorDeAviso(Acento), 0f);
            KitDeEnemigo.Iluminar(faro, ColorDeAviso(Acento), 0f);
            if (!Application.isPlaying) return;
            var p = transform.position;
            ImpactFx.SpawnExplosion(p, 1.8f, false);
            ChispasDeMetal.Spawn(p + Vector3.up * 0.3f, Vector3.up, 24);
            AudioDirector.PlayAt(SfxKind.DestruccionVehiculo, p, 0.8f, 1.2f);
        }

        // La torreta salta y cae dada vuelta al costado, la oruga izquierda se desarma, el chasis se asienta ladeado y humea.
        protected override void AnimarMuerte(float dt)
        {
            float t = TiempoMuerto;
            float vuelo = Mathf.Clamp01(t / 0.9f);
            torreta.localPosition = torretaSalto + new Vector3(0.95f * vuelo, Mathf.Sin(vuelo * Mathf.PI) * 1.3f - 0.3f * vuelo, -0.25f * vuelo);
            torreta.localRotation = Quaternion.Euler(200f * vuelo, yaw + 90f * vuelo, 35f * vuelo);
            float k = Mathf.Clamp01(t / 0.4f);
            chasis.localPosition = new Vector3(0f, 0.28f - 0.1f * k, 0f);
            chasis.localRotation = Quaternion.Euler(-4f * k, 0f, 9f * k);
            sensor.localRotation = Quaternion.Euler(55f * k, 40f * k, 20f * k);
            antena.localRotation = Quaternion.Euler(-70f * k, 0f, 25f * k);
            antenaPunta.localRotation = Quaternion.Euler(-60f * k, 0f, 0f);
            // eslabones sueltos: se desparraman hacia afuera y caen al piso (una sola vez cada uno)
            float caida = Mathf.Clamp01(t / 0.7f);
            if (t - dt < 0.7f)
                for (int i = 0; i < Eslabones; i += 2)
                {
                    var l = eslabonesIzq[i];
                    var p = l.localPosition;
                    p.x = -caida * (0.25f + (i % 6) * 0.08f);
                    p.y = Mathf.Lerp(p.y, 0.03f, caida * caida);
                    l.localPosition = p;
                    l.localRotation = Quaternion.Slerp(l.localRotation, Quaternion.Euler(0f, i * 37f, 0f), caida);
                }
            float chispa = t < 1.2f && Mathf.Repeat(t * 11f, 1f) < 0.3f ? 5f : 0f;
            KitDeEnemigo.Iluminar(panel, ColorDeAviso(Acento), chispa);
            KitDeEnemigo.Iluminar(luzSensor, ColorDeAviso(Acento), chispa);
            Humear(humo.Length, new Vector3(0f, 0.55f, -0.1f), 1.1f);
        }

        protected override void AlLiberar()
        {
            foreach (var h in humo) if (h != null) h.gameObject.SetActive(false);
            if (Soldado != null && Soldado.Health != null && Soldado.Health.FiltroDeDano == (System.Func<int, int, bool, int>)Blindaje) Soldado.Health.FiltroDeDano = null;
        }
    }
}
