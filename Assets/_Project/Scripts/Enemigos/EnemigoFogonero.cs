using System;
using System.Collections.Generic;
using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Efectos;
using SP.Presentation;

namespace SP.Enemigos
{
    // FOGONERO: lanzallamas pesado (plan 7.E).
    //   REPOSO/AVANCE  camina pesado hasta tener el blanco a 8 m.
    //   AVISO          levanta la lanza, el piloto crece y los lentes parpadean (>= 1,1 s).
    //   BARRIDO        barre de lado a lado con CB-23 (fuego en el suelo) y quema lo que este en el chorro.
    //   RECARGA        baja la lanza.
    // Punto debil: los tanques. Un tiro por la espalda, una granada o un cohete los revienta: muere y dana a todos alrededor.
    public sealed class EnemigoFogonero : EnemigoDeCampo
    {
        public enum Fase { Reposo, Avance, Aviso, Barrido, Recarga, Muerto }

        public const string Prefijo = "Fogonero";
        public const int Vida = 260, TopeSimultaneo = 2;
        public const float RangoDeDeteccion = 40f, AlcanceDeFuego = 8f, AlcanceDelChorro = 9f, Velocidad = 1.7f;
        public const float SegundosDeAviso = 1.1f, SegundosDeBarrido = 2.2f, SegundosDeRecarga = 2.5f;
        public const float AmplitudDelBarrido = 35f, SemiAnguloDelChorro = 17f, SegundosEntrePulsos = 0.25f;
        public const int DanoPorPulso = 6, DanoDeTanques = 80, DanoQuePerfora = 75;
        public const float RadioDeTanques = 6f, AnguloDeEspalda = 110f;

        const float Zancada = 0.42f, AlturaDeCadera = 0.9f;

        public static Color Acento => KitDeEnemigo.AcentoNaranja;
        public override int VidaBase => Vida;
        public override SP.Presentation.IconoDeEnemigo Icono => SP.Presentation.IconoDeEnemigo.Llama;
        protected override Vector3 TamanoDeColision => new Vector3(0.95f, 1.9f, 0.85f);
        protected override float SegundosDeMuerte => 2.5f;
        protected override Transform CabezaDelModelo => cabeza;

        public Fase Estado { get; private set; } = Fase.Reposo;
        public bool TanquesPerforados { get; private set; }
        public bool TanquesReventados { get; private set; }

        public static EnemigoFogonero Aplicar(Soldier s) => KitDeEnemigo.Convertir<EnemigoFogonero>(s, Prefijo, TopeSimultaneo);

        Transform torso, cabeza, tanques, lanza, boquilla, llama;
        PataDeDosHuesos piernaI, piernaD, brazoI, brazoD;
        readonly Transform[] manguera = new Transform[9];
        Renderer lenteI, lenteD, llamaMalla, manometro;
        Light luz;
        Oscilador paso, respiro;
        Resorte golpe, retroceso, bamboleo;
        float desdeFase, proximoPulso, anguloDeLanza, caminando;
        Vector3 posicionPrevia;
        int perforadoPor = -1;
        IDisposable granadas;
        static readonly List<Soldier> quemados = new List<Soldier>();

        // -------------------------------------------------------------- modelo
        protected override void ConstruirModelo(Transform raiz)
        {
            var acero = KitDeEnemigo.Acero; var metal = KitDeEnemigo.Metal; var oliva = KitDeEnemigo.Oliva; var goma = KitDeEnemigo.Caucho;
            var naranja = KitDeEnemigo.Luz(Acento);
            var traje = KitDeEnemigo.Material("traje_fogonero", new Color(0.42f, 0.38f, 0.27f), 0.35f, 0.15f);

            // piernas
            piernaI = Pierna(raiz, "PiernaI", -0.17f, traje, acero, goma);
            piernaD = Pierna(raiz, "PiernaD", 0.17f, traje, acero, goma);

            // torso abultado
            torso = KitDeEnemigo.Nodo(raiz, "Torso", new Vector3(0f, 0.98f, 0f));
            KitDeEnemigo.Pieza(torso, "Pelvis", MallaProcedural.Caja(new Vector3(0.52f, 0.24f, 0.36f), 0.07f), traje, new Vector3(0f, -0.04f, 0f));
            KitDeEnemigo.Pieza(torso, "Cinturon", MallaProcedural.Caja(new Vector3(0.55f, 0.07f, 0.39f), 0.02f), goma, new Vector3(0f, 0.08f, 0f));
            KitDeEnemigo.Pieza(torso, "Pecho", MallaProcedural.Caja(new Vector3(0.68f, 0.56f, 0.46f), 0.14f), traje, new Vector3(0f, 0.36f, 0f));
            KitDeEnemigo.Pieza(torso, "Delantal", MallaProcedural.Caja(new Vector3(0.4f, 0.62f, 0.05f), 0.015f), acero, new Vector3(0f, 0.12f, 0.235f), new Vector3(-5f, 0f, 0f));
            KitDeEnemigo.Pieza(torso, "Cuello", MallaProcedural.TroncoDeCono(0.23f, 0.17f, 0.16f, 10), oliva, new Vector3(0f, 0.68f, 0f));
            for (int i = -1; i <= 1; i += 2)
                KitDeEnemigo.Pieza(torso, "Hombrera" + i, MallaProcedural.Cupula(0.2f, 8, 2), oliva, new Vector3(i * 0.38f, 0.5f, 0f), new Vector3(0f, 0f, -i * 28f));

            // mascara con dos lentes redondos
            cabeza = KitDeEnemigo.Nodo(torso, "Cabeza", new Vector3(0f, 0.85f, 0.03f));
            KitDeEnemigo.Pieza(cabeza, "Capucha", MallaProcedural.Capsula(0.17f, 0.38f, 9), traje, new Vector3(0f, 0f, -0.02f));
            KitDeEnemigo.Pieza(cabeza, "Casco", MallaProcedural.Cupula(0.2f, 10, 3), acero, new Vector3(0f, 0.07f, -0.02f));
            KitDeEnemigo.Pieza(cabeza, "Mascara", MallaProcedural.Caja(new Vector3(0.26f, 0.23f, 0.12f), 0.05f), goma, new Vector3(0f, -0.02f, 0.14f));
            for (int i = -1; i <= 1; i += 2)
            {
                KitDeEnemigo.Pieza(cabeza, "Montura" + i, MallaProcedural.Anillo(0.062f, 0.022f, 12), metal, new Vector3(i * 0.075f, 0.025f, 0.208f), new Vector3(90f, 0f, 0f));
                var lente = KitDeEnemigo.Pieza(cabeza, "Lente" + i, MallaProcedural.Cilindro(0.055f, 0.02f, 12), naranja, new Vector3(i * 0.075f, 0.025f, 0.204f), new Vector3(90f, 0f, 0f));
                if (i < 0) lenteI = lente; else lenteD = lente;
            }
            KitDeEnemigo.Pieza(cabeza, "Filtro", MallaProcedural.Cilindro(0.06f, 0.1f, 8), metal, new Vector3(0f, -0.1f, 0.21f), new Vector3(70f, 0f, 0f));

            // dos tanques a la espalda (punto debil, con banda de aviso)
            tanques = KitDeEnemigo.Nodo(torso, "Tanques", new Vector3(0f, 0.36f, -0.36f));
            tanques.localScale = new Vector3(1.25f, 1f, 1.1f);   // silueta: se lo reconoce de lejos
            KitDeEnemigo.Pieza(tanques, "Bastidor", MallaProcedural.Caja(new Vector3(0.5f, 0.55f, 0.06f), 0.015f), acero, new Vector3(0f, 0f, 0.13f));
            for (int i = -1; i <= 1; i += 2)
            {
                KitDeEnemigo.Pieza(tanques, "Tanque" + i, MallaProcedural.Capsula(0.155f, 0.8f, 10), oliva, new Vector3(i * 0.17f, 0f, 0f));
                KitDeEnemigo.Pieza(tanques, "Banda" + i, MallaProcedural.Cilindro(0.162f, 0.07f, 10), naranja, new Vector3(i * 0.17f, 0.1f, 0f));
                KitDeEnemigo.Pieza(tanques, "Valvula" + i, MallaProcedural.Cilindro(0.04f, 0.09f, 8), metal, new Vector3(i * 0.17f, 0.43f, 0f));
                KitDeEnemigo.Pieza(tanques, "Volante" + i, MallaProcedural.Anillo(0.055f, 0.015f, 8), metal, new Vector3(i * 0.17f, 0.48f, 0f));
            }
            manometro = KitDeEnemigo.Pieza(tanques, "Manometro", MallaProcedural.Cupula(0.05f, 8, 2), naranja, new Vector3(0f, 0.3f, -0.07f), new Vector3(-90f, 0f, 0f));

            // lanza con llama piloto
            lanza = KitDeEnemigo.Nodo(torso, "Lanza", new Vector3(0.1f, 0.16f, 0.36f));
            var eje = new Vector3(90f, 0f, 0f);
            KitDeEnemigo.Pieza(lanza, "Deposito", MallaProcedural.Caja(new Vector3(0.1f, 0.12f, 0.24f), 0.025f), acero, new Vector3(0f, 0f, 0.02f));
            KitDeEnemigo.Pieza(lanza, "Tubo", MallaProcedural.Cilindro(0.032f, 0.66f, 8), metal, new Vector3(0f, 0.01f, 0.43f), eje);
            for (int i = 0; i < 3; i++)
                KitDeEnemigo.Pieza(lanza, "Disipador" + i, MallaProcedural.Cilindro(0.05f, 0.03f, 8), acero, new Vector3(0f, 0.01f, 0.45f + i * 0.08f), eje);
            KitDeEnemigo.Pieza(lanza, "Campana", MallaProcedural.TroncoDeCono(0.04f, 0.07f, 0.12f, 9), acero, new Vector3(0f, 0.01f, 0.78f), eje);
            KitDeEnemigo.Pieza(lanza, "Empunadura", MallaProcedural.Caja(new Vector3(0.05f, 0.14f, 0.06f), 0.012f), goma, new Vector3(0f, -0.11f, -0.04f), new Vector3(15f, 0f, 0f));
            KitDeEnemigo.Pieza(lanza, "Apoyo", MallaProcedural.Caja(new Vector3(0.05f, 0.11f, 0.05f), 0.012f), goma, new Vector3(0f, -0.08f, 0.3f));
            boquilla = KitDeEnemigo.Nodo(lanza, "Boquilla", new Vector3(0f, 0.01f, 0.86f));
            llama = KitDeEnemigo.Nodo(lanza, "Piloto", new Vector3(0f, -0.055f, 0.82f));
            llamaMalla = KitDeEnemigo.Pieza(llama, "Llama", MallaProcedural.Revolucion(7, new Vector2(0.001f, -0.02f), new Vector2(0.03f, 0.02f), new Vector2(0f, 0.13f)), naranja, Vector3.zero, eje);
            luz = llama.gameObject.AddComponent<Light>();
            luz.type = LightType.Point; luz.color = Acento; luz.range = 3f; luz.intensity = 1.2f; luz.shadows = LightShadows.None;

            for (int i = 0; i < manguera.Length; i++)
                manguera[i] = KitDeEnemigo.Pieza(torso, "Manguera" + i, MallaProcedural.Cilindro(0.04f, 1f, 7), goma, Vector3.zero).transform;

            // brazos (codo hacia atras) que siguen a la lanza
            brazoI = Brazo("BrazoI", -0.37f, traje, goma);
            brazoD = Brazo("BrazoD", 0.37f, traje, goma);

            SP.Tropa.PielDeSoldado.Vestir(new SP.Tropa.NodosDePose { Raiz = raiz, Torso = torso, Cabeza = cabeza, PiernaI = piernaI, PiernaD = piernaD, BrazoI = brazoI, BrazoD = brazoD },
                SP.Tropa.ClaseDeTropa.Asalto, SP.Tropa.HornoDeSoldados.Uniforme(new Color(0.95f, 0.80f, 0.55f)), "Pelvis", "Pecho", "Capucha", "Cuello", "Cinturon", "Hombrera-1", "Hombrera1");
            Soldado.Health.CapasDeCabeza = 1;   // el primer tiro a la cabeza solo rompe la mascara
            Soldado.Health.FiltroDeDano = Filtrar;
            granadas = EventBus.Instance.Subscribe<GrenadeExplodedEvent>(AlEstallarGranada);
            posicionPrevia = transform.position;
            Animar(0.0001f);
        }

        static PataDeDosHuesos Pierna(Transform raiz, string nombre, float x, Material traje, Material acero, Material goma)
        {
            var p = new PataDeDosHuesos(raiz, nombre, new Vector3(x, AlturaDeCadera, 0f), 0.45f, 0.45f);
            KitDeEnemigo.Pieza(p.Cadera, "Muslo", MallaProcedural.Caja(new Vector3(0.23f, 0.48f, 0.25f), 0.07f), traje, new Vector3(0f, -0.22f, 0f));
            KitDeEnemigo.Pieza(p.Rodilla, "Rodillera", MallaProcedural.Caja(new Vector3(0.18f, 0.14f, 0.09f), 0.03f), acero, new Vector3(0f, -0.02f, 0.11f));
            KitDeEnemigo.Pieza(p.Rodilla, "Canilla", MallaProcedural.Caja(new Vector3(0.2f, 0.44f, 0.22f), 0.06f), traje, new Vector3(0f, -0.22f, 0f));
            KitDeEnemigo.Pieza(p.Pie, "Bota", MallaProcedural.Caja(new Vector3(0.23f, 0.13f, 0.34f), 0.04f), goma, new Vector3(0f, 0.005f, 0.05f));
            return p;
        }

        PataDeDosHuesos Brazo(string nombre, float x, Material traje, Material goma)
        {
            var montura = KitDeEnemigo.Nodo(torso, nombre + "_Montura", new Vector3(x, 0.47f, 0.01f));
            var b = new PataDeDosHuesos(montura, nombre, Vector3.zero, 0.34f, 0.34f);
            KitDeEnemigo.Pieza(b.Cadera, "Humero", MallaProcedural.Capsula(0.095f, 0.42f, 8), traje, new Vector3(0f, -0.17f, 0f));
            KitDeEnemigo.Pieza(b.Rodilla, "Antebrazo", MallaProcedural.Capsula(0.085f, 0.4f, 8), traje, new Vector3(0f, -0.16f, 0f));
            KitDeEnemigo.Pieza(b.Pie, "Guante", MallaProcedural.Caja(new Vector3(0.11f, 0.11f, 0.11f), 0.035f), goma, Vector3.zero);
            return b;
        }

        // -------------------------------------------------------------- punto debil
        int Filtrar(int dano, int atacanteId, bool cabezazo)
        {
            if (TanquesPerforados || cabezazo || atacanteId == Soldado.Id) return dano;
            if (EsDeSuBando(atacanteId)) return dano;
            var atacante = atacanteId >= 0 ? ActorRegistry.FindById(atacanteId) : null;
            bool porLaEspalda = false;
            if (atacante != null)
            {
                var d = atacante.transform.position - transform.position; d.y = 0f;
                porLaEspalda = d.sqrMagnitude > 0.01f && Vector3.Angle(transform.forward, d) > AnguloDeEspalda;
            }
            if (porLaEspalda || dano >= DanoQuePerfora) { TanquesPerforados = true; perforadoPor = atacanteId; }
            return dano;
        }

        // Un companero (o sus vehiculos, autores -2 y -3) no le perfora los tanques: antes quedaba clavado esperando una
        // ejecucion que el fuego amigo rechazaba.
        bool EsDeSuBando(int autor)
        {
            if (autor == -2 || autor == -3) return Soldado.Team == TeamId.Enemy;
            var a = autor >= 0 ? ActorRegistry.FindById(autor) : null;
            return a != null && a != Soldado && a.Team == Soldado.Team;
        }

        void AlEstallarGranada(GrenadeExplodedEvent e)
        {
            if (this == null || Muerto || Soldado == null || Soldado.Health == null || !Soldado.Health.IsAlive || EsDeSuBando(e.OwnerId)) return;
            if ((e.Position - transform.position).sqrMagnitude > Granada.RadioDeExplosion * Granada.RadioDeExplosion) return;
            if (!KitDeEnemigo.LineaLibre(e.Position + Vector3.up * 0.3f, transform.position, transform)) return;
            TanquesPerforados = true; perforadoPor = e.OwnerId;
        }

        void ReventarTanques(bool conDano)
        {
            if (TanquesReventados) return;
            TanquesReventados = true;
            var centro = Modelo.TransformPoint(new Vector3(0f, 1.3f, -0.36f));
            tanques.gameObject.SetActive(false);
            foreach (var t in manguera) t.gameObject.SetActive(false);
            if (conDano)
            {
                KitDeEnemigo.DanarEnRadio(centro, RadioDeTanques, DanoDeTanques, -1);
                InfluenciaDeCampo.Explosion(centro, RadioDeTanques);
            }
            if (!Application.isPlaying) return;
            SP.Mensajeria.Dibuja.Choque.SpawnExplosion(centro, conDano ? RadioDeTanques * 0.7f : 1.5f, conDano);
            SP.Mensajeria.Suena.En(SfxKind.Explosion, centro, conDano ? 1f : 0.6f, 1f);
        }

        // -------------------------------------------------------------- logica
        protected override void Pensar(float dt)
        {
            desdeFase += dt;
            if (TanquesPerforados) { Soldado.Health.Ejecutar(perforadoPor, false); return; }
            if (!Vivo(Blanco) || Estado == Fase.Reposo) Blanco = KitDeEnemigo.BuscarBlanco(transform.position, RangoDeDeteccion);
            var d = Blanco != null ? Blanco.transform.position - transform.position : Vector3.zero;
            d.y = 0f;
            float distancia = d.magnitude;

            switch (Estado)
            {
                case Fase.Reposo:
                    if (Blanco != null) Cambiar(Fase.Avance);
                    break;
                case Fase.Avance:
                    if (Blanco == null) { Cambiar(Fase.Reposo); break; }
                    bool aTiro = distancia <= AlcanceDeFuego && Ve(Blanco);
                    if (!aTiro) { Avanzar(Blanco.transform.position, Velocidad, dt, 150f); break; }
                    Mirar(d, dt, 150f);
                    if (Vector3.Angle(transform.forward, d) < 20f) Cambiar(Fase.Aviso);
                    break;
                case Fase.Aviso:
                    if (Blanco == null || distancia > AlcanceDelChorro + 2f) { CancelarAviso(); Cambiar(Fase.Avance); break; }
                    Avisar(SfxKind.FogoneroChispa);
                    Mirar(d, dt, 90f);
                    if (Disparar(SegundosDeAviso)) { Cambiar(Fase.Barrido); proximoPulso = 0.2f; retroceso.Impulso(-220f); }
                    break;
                case Fase.Barrido:
                    if (Blanco != null) Mirar(d, dt, 35f);   // gira lento: se lo puede rodear
                    Quemar(dt);
                    if (desdeFase >= SegundosDeBarrido) Cambiar(Fase.Recarga);
                    break;
                case Fase.Recarga:
                    if (Blanco != null) Mirar(d, dt, 60f);
                    if (desdeFase >= SegundosDeRecarga) Cambiar(Fase.Avance);
                    break;
            }
        }

        static bool Vivo(Soldier s) => s != null && s.Health != null && s.Health.IsAlive && s.gameObject.activeInHierarchy && !s.Encarcelado;
        bool Ve(Soldier s) => KitDeEnemigo.LineaLibre(transform.position + Vector3.up * 0.5f, s.transform.position + Vector3.up * 0.3f, transform);
        void Cambiar(Fase f) { Estado = f; desdeFase = 0f; }

        float AnguloDelBarrido => Mathf.Sin(desdeFase / SegundosDeBarrido * Mathf.PI * 3f) * AmplitudDelBarrido;

        void Quemar(float dt)
        {
            var rumbo = Quaternion.AngleAxis(AnguloDelBarrido, Vector3.up) * transform.forward;
            var direccion = (rumbo + Vector3.down * 0.1f).normalized;
            CB23_Lanzallamas.Emitir(boquilla.position, direccion, dt);
            LazoDeSonido.Mantener(boquilla, SfxKind.LanzallamasChorro, 0.85f);
            proximoPulso -= dt;
            if (proximoPulso > 0f) return;
            proximoPulso += SegundosEntrePulsos;
            quemados.Clear();
            foreach (var s in ActorRegistry.All)
            {
                if (s == null || s.Team != TeamId.Player || !Vivo(s)) continue;
                var v = s.transform.position - transform.position; v.y = 0f;
                if (v.magnitude <= AlcanceDelChorro && Vector3.Angle(rumbo, v) <= SemiAnguloDelChorro && Ve(s)) quemados.Add(s);
            }
            foreach (var s in quemados) s.Health.TakeDamage(DanoPorPulso, Soldado.Id);
        }

        // -------------------------------------------------------------- animacion
        protected override void Animar(float dt)
        {
            var movido = transform.position - posicionPrevia; movido.y = 0f;
            posicionPrevia = transform.position;
            float metros = movido.magnitude;
            caminando = Mathf.MoveTowards(caminando, metros > 0.001f ? 1f : 0f, 4f * dt);
            paso.Avanzar(AnimacionProcedural.AvanceDeZancada(metros, Zancada));
            respiro.Avanzar(dt * 0.45f);

            Apoyar(piernaI, paso.Fase);
            Apoyar(piernaD, paso.Fase + 0.5f);

            golpe.Tick(dt, 140f, 11f);
            retroceso.Tick(dt, 110f, 9f);
            bamboleo.Impulso(paso.Seno() * caminando * 90f * dt);
            bool fuego = Estado == Fase.Barrido;
            float inclinacion = 7f + golpe.Valor + retroceso.Valor + (fuego ? Mathf.Sin(Reloj * 45f) * 0.8f - 6f : 0f);
            torso.localPosition = new Vector3(paso.Seno() * 0.05f * caminando, 0.98f + Mathf.Abs(paso.Seno()) * 0.035f * caminando + respiro.Seno() * 0.008f, 0f);
            torso.localRotation = Quaternion.Euler(inclinacion, 0f, paso.Seno() * 5f * caminando);
            tanques.localRotation = Quaternion.Euler(0f, 0f, bamboleo.Tick(dt, 60f, 5f));
            cabeza.localRotation = Quaternion.Euler(-inclinacion * 0.6f, fuego ? AnguloDelBarrido * 0.5f : respiro.Seno(0.3f) * 8f * (1f - caminando), 0f);

            float pitch = 16f;
            if (Estado == Fase.Aviso) pitch = -2f;
            else if (fuego) pitch = 4f - inclinacion;
            else if (Estado == Fase.Recarga) pitch = 30f;
            anguloDeLanza = fuego ? AnguloDelBarrido : Mathf.MoveTowards(anguloDeLanza, 0f, 90f * dt);
            var pose = Quaternion.Euler(pitch, anguloDeLanza, 0f);
            lanza.localRotation = fuego ? pose : Quaternion.RotateTowards(lanza.localRotation, pose, 120f * dt);
            lanza.localPosition = new Vector3(0.1f + Mathf.Sin(anguloDeLanza * Mathf.Deg2Rad) * 0.08f, 0.16f, 0.36f + retroceso.Valor * 0.004f);

            Agarrar(brazoD, new Vector3(0f, -0.11f, -0.04f));
            Agarrar(brazoI, new Vector3(0f, -0.09f, 0.3f));
            Tender();

            float k = Avisando ? Mathf.Clamp01((Reloj - InicioDelAviso) / SegundosDeAviso) : 0f;
            bool parpadeo = Mathf.Repeat(Reloj * (4f + 8f * k), 1f) < 0.5f;
            float brillo = Avisando ? (parpadeo ? 7f : 1.5f) : fuego ? 5f : 2.5f;
            KitDeEnemigo.Iluminar(lenteI, ColorDeAviso(Acento), brillo);
            KitDeEnemigo.Iluminar(lenteD, ColorDeAviso(Acento), brillo);
            KitDeEnemigo.Iluminar(manometro, ColorDeAviso(Acento), Estado == Fase.Recarga ? (Mathf.Repeat(Reloj * 2f, 1f) < 0.5f ? 4f : 0.5f) : 2.5f);
            KitDeEnemigo.Iluminar(llamaMalla, ColorDeAviso(Acento), 4f + Mathf.Sin(Reloj * 37f));
            float temblor = 1f + Mathf.Sin(Reloj * 31f) * 0.18f + Mathf.Sin(Reloj * 53f) * 0.1f;
            llama.localScale = Vector3.one * (temblor * (1f + k * 2f + (fuego ? 2.5f : 0f)));
            luz.intensity = temblor * (fuego ? 4f : 1.2f + k * 2.5f);
            luz.range = fuego ? 10f : 3f + k * 3f;
        }

        void Apoyar(PataDeDosHuesos pierna, float fase)
        {
            var p = AnimacionProcedural.Paso(fase, Zancada, 0.15f) * caminando;
            pierna.Apoyar(p.x, -0.835f + p.y);
            pierna.Pie.localRotation = Quaternion.Inverse(pierna.Cadera.localRotation * pierna.Rodilla.localRotation);
        }

        // Orienta la montura del hombro hacia la mano y resuelve el codo en ese plano.
        void Agarrar(PataDeDosHuesos brazo, Vector3 enLaLanza)
        {
            var mano = lanza.localPosition + lanza.localRotation * enLaLanza;
            var montura = brazo.Cadera.parent;
            var d = mano - montura.localPosition;
            float yaw = Mathf.Atan2(d.x, Mathf.Max(0.01f, d.z)) * Mathf.Rad2Deg;
            montura.localRotation = Quaternion.Euler(0f, yaw, 0f);
            brazo.Apoyar(Mathf.Sqrt(d.x * d.x + d.z * d.z), d.y, false);
        }

        // La manguera cuelga en curva desde abajo de los tanques hasta la cola de la lanza.
        void Tender()
        {
            var a = tanques.localPosition + tanques.localRotation * new Vector3(0.17f, -0.38f, 0f);
            var c = lanza.localPosition + lanza.localRotation * new Vector3(0f, -0.03f, -0.1f);
            var b = new Vector3(0.62f, -0.2f + bamboleo.Valor * 0.01f, 0f);
            var previo = a;
            for (int i = 0; i < manguera.Length; i++)
            {
                float t = (i + 1f) / manguera.Length;
                var punto = Vector3.Lerp(Vector3.Lerp(a, b, t), Vector3.Lerp(b, c, t), t);
                var d = punto - previo;
                manguera[i].localPosition = (previo + punto) * 0.5f;
                manguera[i].localRotation = Quaternion.FromToRotation(Vector3.up, d);
                manguera[i].localScale = new Vector3(1f, d.magnitude * 1.15f, 1f);
                previo = punto;
            }
        }

        protected override void AlRecibirImpacto(int dano)
        {
            golpe.Impulso(-Mathf.Min(260f, 40f + dano * 4f));
            bamboleo.Impulso(dano % 2 == 0 ? 80f : -80f);
        }

        protected override void AlMorir()
        {
            Estado = Fase.Muerto;
            llama.gameObject.SetActive(false);
            granadas?.Dispose(); granadas = null;
            if (TanquesPerforados) ReventarTanques(true);
        }

        // Se le aflojan las rodillas, cae de frente y los tanques estallan.
        protected override void AnimarMuerte(float dt)
        {
            float k = Mathf.Clamp01(TiempoMuerto / 0.5f);
            piernaI.Pose(Mathf.Lerp(0f, -55f, k), Mathf.Lerp(0f, 95f, k));
            piernaD.Pose(Mathf.Lerp(0f, -30f, k), Mathf.Lerp(0f, 70f, k));
            float temblor = TanquesReventados ? 0f : Mathf.Sin(TiempoMuerto * 60f) * 4f * k;
            torso.localPosition = new Vector3(0f, Mathf.Lerp(0.98f, 0.72f, k), 0f);
            torso.localRotation = Quaternion.Euler(Mathf.Lerp(7f, 24f, k), 0f, temblor);
            if (TiempoMuerto > 0.35f) AnimacionProcedural.Desplome(Modelo, TiempoMuerto - 0.35f, 0.6f, 78f, Vector3.right, 0.3f);
            if (TiempoMuerto >= 1.1f) ReventarTanques(false);
        }

        protected override void AlLiberar()
        {
            granadas?.Dispose(); granadas = null;
            if (luz != null) luz.enabled = false;
        }
    }
}
