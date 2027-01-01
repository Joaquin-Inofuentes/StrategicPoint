using SP.UI;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using SP.Ambiente;
using SP.Enemigos;

namespace SP.Secuencias
{
    // Persecucion por el rio con el arma de proa: escoltas, nidos en la orilla, minas, y al final la barcaza que se lleva los codigos.
    // Lo demas esta por archivo: .Bombas (bombardera y ondas), .Tiburones, .Rio (curvas, rocas, escombros y olas).
    public sealed partial class MisionLancha : Secuencia
    {
        protected override void MostrarPrimerosPasos() => SP.Tutorial.Modos.ModoLancha.Iniciar(this);
        public override string Id => "lancha";
        public override string Titulo => "RIO ABAJO";
        public override string Objetivo => "Alcanzá la barcaza y hundila antes de la frontera";
        public override float Meta => 3150f;   // fase 4: tramos a la mitad (eran 900 m), unos dos minutos y medio con mas variedad
        static readonly float[] puntosDeControl = { 450f, 900f, 1350f, 1800f, 2250f, 2700f };   // sub06: era un arreglo nuevo en cada consulta (valores de sub16)
        public override float[] PuntosDeControl => puntosDeControl;
        protected override string Motor => "lancha";
        public override Transform VehiculoPropio => lancha;
        protected override Vector2 LimiteDeRumbo => new Vector2(-110f, 110f);
        protected override Vector2 LimiteDeElevacion => new Vector2(-25f, 22f);
        protected override float UmbralDeEsquiva => 2.4f;
        public override string Marcador => jefe != null && jefe.Vivo ? $"LA URRACA  {Mathf.CeilToInt(100f * jefe.Vida / VidaDelJefe)}%" : SP.Tutorial.TextosTactiles.De("Kes maneja  ·  [A/D] pedile que esquive");
        public override void EscribirMarcador(System.Text.StringBuilder sb)
        {
            if (jefe != null && jefe.Vivo) sb.Append("LA URRACA  ").Num(Mathf.CeilToInt(100f * jefe.Vida / VidaDelJefe)).Append('%');
            else sb.Append(SP.Tutorial.TextosTactiles.De("Kes maneja  ·  [A/D] pedile que esquive"));
        }

        public const float VueltaAlMedio = 1.2f;
        const float MedioRio = 13f, VidaDelJefe = 90f;

        public sealed class Mina { public float Z, X; public bool Tocada, Suelta, Bomba; }
        public readonly List<Mina> Minas = new List<Mina>();

        // Tres tramos del rio bajo huracan (el componente de ambiente, movido a mano): las rafagas anunciadas empujan la lancha
        // hacia la orilla y el rio picado sacude mas la mira.
        public const float DerivaPorViento = 0.22f;
        public static readonly Vector2[] Tormentas = { new Vector2(560f, 830f), new Vector2(1400f, 1700f), new Vector2(2290f, 2590f) };
        public static float HuracanDesde => Tormentas[1].x;   // la del medio, la que miran las pruebas
        public static float HuracanHasta => Tormentas[1].y;
        Huracan huracan;   // uno solo, armado al cargar: cada tormenta lo prende y lo apaga
        public Huracan Huracan => huracan != null && huracan.gameObject.activeSelf ? huracan : null;

        public override string Momento
        {
            get
            {
                foreach (var o in Olas) if (o.Activa && o.Z - Avance < 34f && o.Z > Avance + 12f) return o.Lado == 0f ? "ola_de_frente" : "ola_cruzada";
                foreach (var b in Blancos)
                {
                    if (!b.Vivo) continue;
                    if (b.Tipo == "tiburon" && b.P == 2f && b.Q > 0.45f && b.Q < 0.75f) return "tiburon";
                    if (b.Tipo == "tiburon" && b.P == 0f && b.Z <= 32f) return "aleta";
                    if (b.Tipo == "bombardera" && b.Edad > 5f && b.Z - Avance < 36f) return "bombardera";
                    if (b.Tipo == "escombro" && b.Q - Avance < 26f && b.Q > Avance + 10f) return "escombros";
                }
                if (Huracan != null && Huracan.Fase == FaseDelHuracan.Rafaga) return "huracan";
                foreach (var r in Rocas) if (r.Z - Avance > 12f && r.Z - Avance < 22f) return "roca";
                foreach (float z in Curvas) if (z - Avance > 5f && z - Avance < 30f) return "curva";
                return null;
            }
        }

        void Temporal(float dt)
        {
            bool dentro = false;
            foreach (var t in Tormentas) dentro |= Avance >= t.x && Avance < t.y;
            if (!dentro) { QuitarHuracan(); return; }
            if (Huracan == null)
            {
                huracan.gameObject.SetActive(true);
                huracan.Direccion = azar.Next(2) == 0 ? Vector3.right : Vector3.left;
                huracan.Centro = lancha.position;
                // Si quedo a mitad de una rafaga, que no pegue sin avisar: arranca siempre en calma.
                for (int i = 0; i < 80 && huracan.Fase != FaseDelHuracan.Calma; i++) huracan.Paso(0.1f);
                Hud.Cartel("HURACAN: LAS RAFAGAS TE EMPUJAN A LA ORILLA", 3f);
            }
            var antes = Huracan.Fase;
            Huracan.Centro = lancha.position;
            Huracan.Paso(dt);
            if (Huracan.Fase != antes && Huracan.Fase == FaseDelHuracan.Aviso) Hud.Cartel("¡VIENE UNA RAFAGA! AGUANTÁ EL TIMON", 2.5f);
            Cielo(Mathf.MoveTowards(temporal, 1f, dt * 0.4f));
            Lateral = Mathf.Clamp(Lateral + Huracan.VientoEn(lancha.position).x * DerivaPorViento * dt, -MedioRio + 2f, MedioRio - 2f);
        }

        static readonly Color CieloSereno = new Color(0.56f, 0.66f, 0.72f), CieloDeTormenta = new Color(0.23f, 0.27f, 0.31f);
        static readonly Color LuzSerena = new Color(0.50f, 0.58f, 0.66f), LuzDeTormenta = new Color(0.30f, 0.34f, 0.42f);
        float temporal;

        void ArmarHuracan()
        {
            var go = new GameObject("HuracanDelRio");
            go.transform.SetParent(raiz, false);
            huracan = go.AddComponent<Huracan>();
            huracan.Manual = true;
            huracan.Niebla = false;                 // la niebla es la de la mision
            huracan.SegundosDeCalma = 2.5f;         // tramos cortos: dos rafagas por tormenta
            huracan.RafagasAntesDelOjo = 1000;
            huracan.Asegurar();
            Peligro.Activos.Remove(huracan);
            go.SetActive(false);
        }

        // El cielo se cierra al entrar al huracan y se abre al salir.
        void Cielo(float k)
        {
            temporal = k;
            var c = Color.Lerp(CieloSereno, CieloDeTormenta, k);
            RenderSettings.fogColor = c; Camara.backgroundColor = c;
            RenderSettings.fogEndDistance = Mathf.Lerp(230f, 150f, k);
            RenderSettings.ambientLight = Color.Lerp(LuzSerena, LuzDeTormenta, k);
        }

        void QuitarHuracan()
        {
            if (Camara != null && temporal > 0f) Cielo(0f);
            if (Huracan == null) return;
            Peligro.Activos.Remove(huracan);
            huracan.gameObject.SetActive(false);
        }

        Transform lancha, barcazaDeAdorno;
        Blanco jefe;
        float velocidad = 18f, estela;

        Vector3 Punto(float z, float lat, float y = 0f) => new Vector3(Centro(z) + lat, y, z);
        float Azar(float a, float b) => a + (float)azar.NextDouble() * (b - a);
        protected override Vector3 OrigenDePlano => lancha.position;
        protected override Vector3 Boca => canon != null ? canon.TransformPoint(new Vector3(0f, 0.02f, 1.5f)) : base.Boca;

        protected override void ArmarMundo()
        {
            RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.50f, 0.58f, 0.66f);
            RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = new Color(0.56f, 0.66f, 0.72f);
            RenderSettings.fogStartDistance = 45f; RenderSettings.fogEndDistance = 230f;
            var sol = new GameObject("Sol").AddComponent<Light>();
            sol.transform.SetParent(mundo, false);
            sol.type = LightType.Directional; sol.intensity = 1.25f; sol.color = new Color(1f, 0.94f, 0.82f); sol.shadows = LightShadows.Soft;
            sol.transform.rotation = Quaternion.Euler(44f, 35f, 0f);

            float fin = Meta + 750f;
            Piezas.Cinta(mundo, "Rio", Centro, -80f, fin, -MedioRio - 2.5f, 0f, MedioRio + 2.5f, 0f, Piezas.Agua);
            for (int s = -1; s <= 1; s += 2)
            {
                float a = s * (MedioRio + 2.5f), b = s * (MedioRio + 6f), c = s * 90f;
                // La orilla se recorre de izquierda a derecha para que mire hacia arriba.
                if (s > 0) { Piezas.Cinta(mundo, "Playa", Centro, -80f, fin, a, 0f, b, 1.1f, Piezas.Arena); Piezas.Cinta(mundo, "Orilla", Centro, -80f, fin, b, 1.1f, c, 3f, Piezas.Pasto); }
                else { Piezas.Cinta(mundo, "Playa", Centro, -80f, fin, b, 1.1f, a, 0f, Piezas.Arena); Piezas.Cinta(mundo, "Orilla", Centro, -80f, fin, c, 3f, b, 1.1f, Piezas.Pasto); }
            }
            var verde = new Piezas.Sembrador();
            for (float z = -70f; z < fin; z += 4.2f)
                for (int s = -1; s <= 1; s += 2)
                {
                    verde.Pino(Punto(z + Azar(-2f, 2f), s * Azar(21f, 30f), 1.2f), Azar(5f, 10f), azar);
                    if (azar.Next(2) == 0) verde.Pino(Punto(z, s * Azar(33f, 55f), 1.8f), Azar(8f, 14f), azar);
                    if (azar.Next(3) == 0) verde.Piedra(Punto(z, s * Azar(15f, 19f), 0.4f), Azar(0.5f, 1.8f), azar);
                }
            verde.Cerrar(mundo);
            // Reflejos quietos sobre el agua: dan la sensacion de velocidad.
            var brillo = new Piezas.Sembrador();
            var raya = MallaProcedural.Caja(Vector3.one);
            for (float z = -40f; z < fin; z += 2.3f)
                brillo.Poner(raya, Piezas.Mat("reflejo", 0.25f, 0.45f, 0.5f, 0.6f), Punto(z, Azar(-MedioRio, MedioRio), 0.01f), Quaternion.identity, new Vector3(0.12f, 0.02f, Azar(0.6f, 2.2f)));
            brillo.Cerrar(mundo);

            for (float z = 170f; z < Meta + 300f; z += Azar(52f, 70f))
            {
                float x = Azar(-8f, 8f);
                Minas.Add(new Mina { Z = z, X = x });
            }
            SembrarRocas();
            BuscarCurvas();

            foreach (var p in PuntosDeControl) Boyas(p, Piezas.Luz("control", new Color(1f, 0.75f, 0.2f), 1.5f));
            Boyas(Meta, Piezas.Luz("meta", new Color(1f, 0.3f, 0.2f), 2f));

            lancha = Piezas.Lancha(raiz, Piezas.Azul);
            Piezas.Persona(lancha, Piezas.Oliva, true, new Vector3(0.55f, 0.9f, -1.5f));   // timonel
            Piezas.Caja(lancha, "Soporte", new Vector3(0f, 1.05f, 0.5f), new Vector3(0.16f, 0.8f, 0.16f), Piezas.Acero);
            Piezas.Caja(lancha, "Escudo", new Vector3(-0.62f, 1.35f, 0.75f), new Vector3(0.45f, 0.45f, 0.06f), Piezas.Oliva);
            Piezas.Caja(lancha, "Escudo2", new Vector3(0.62f, 1.35f, 0.75f), new Vector3(0.45f, 0.45f, 0.06f), Piezas.Oliva);
            barcazaDeAdorno = Barcaza(raiz);
            barcazaDeAdorno.gameObject.SetActive(false);

            Intro = new[]
            {
                new Plano(4.5f, new Vector3(-12f, 7f, 14f), new Vector3(-6f, 3f, 8f), new Vector3(0f, 1f, 0f), new Vector3(0f, 1f, 0f), "CMTE. ALDANA", "La Urraca zarpó hace seis minutos con los códigos de las repetidoras."),
                new Plano(4f, new Vector3(3f, 2.4f, -2f), new Vector3(2.2f, 2f, -0.5f), new Vector3(0f, 1.4f, -1f), new Vector3(0f, 1.3f, 1f), "CABO KES", "Yo manejo, vos tirás. Si ves luz roja, gritame para qué lado me corro."),
                new Plano(4f, new Vector3(0f, 3.5f, -9f), new Vector3(0f, 2.4f, -5f), new Vector3(0f, 1f, 10f), new Vector3(0f, 1f, 24f), "CMTE. ALDANA", "Dejan bombas en el canal. Reventalas cuando ellos estén cerca. Y ojo: hay tiburones."),
            };
            Final = new[]
            {
                new Plano(4.5f, new Vector3(9f, 4f, 6f), new Vector3(11f, 6f, 2f), new Vector3(0f, 2f, 34f), new Vector3(0f, 1f, 36f), "CABO KES", "¡Le diste al motor! Mirá cómo se va a pique."),
                new Plano(5f, new Vector3(-5f, 3f, 7f), new Vector3(-3f, 2.2f, 4f), new Vector3(0f, 1.3f, 0f), new Vector3(0f, 1.3f, -0.5f), "CMTE. ALDANA", "Los códigos se hundieron con ella. Vuelvan despacio, se lo ganaron."),
            };
        }


        void Boyas(float z, Material m)
        {
            for (float x = -MedioRio; x <= MedioRio; x += MedioRio / 2f)
            {
                var t = Piezas.Nodo(mundo, "Boya", Punto(z, x));
                Piezas.Cono(t, "Base", new Vector3(0f, 0.4f, 0f), 0.45f, 0.2f, 0.8f, Piezas.Blanco);
                Piezas.Bola(t, "Luz", new Vector3(0f, 1f, 0f), 0.22f, m);
            }
        }

        static Transform Barcaza(Transform padre)
        {
            var t = Piezas.Lancha(padre, Piezas.Rojo, 12f);
            t.name = "Urraca";
            t.localScale = Vector3.one * 1.5f;
            Piezas.Caja(t, "Puente", new Vector3(0f, 1.6f, -1f), new Vector3(1.8f, 1.8f, 2.6f), Piezas.Negro);
            Piezas.Caja(t, "Ventanas", new Vector3(0f, 2f, -2.32f), new Vector3(1.6f, 0.4f, 0.05f), Piezas.Luz("ventana", new Color(1f, 0.7f, 0.3f)));
            Piezas.Caja(t, "Mastil", new Vector3(0f, 3.4f, -1f), new Vector3(0.1f, 2f, 0.1f), Piezas.Acero);
            Piezas.Persona(t, Piezas.Rojo, false, new Vector3(0.6f, 0.7f, -3.6f)).localRotation = Quaternion.Euler(0f, 180f, 0f);
            return t;
        }

        protected override void Programar()
        {
            Reservar("escolta", 8, () => PiezasReusadas.ConDesgaste(NuevaEscolta()));
            Reservar("nido+", 6, () => NuevoNido(1));
            Reservar("nido-", 6, () => NuevoNido(-1));
            Reservar("mina", 24, NuevaMina);
            Reservar("urraca", 1, () => PiezasReusadas.ConDesgaste(NuevaUrraca()));
            Reservar("bomba", 14, NuevaBomba);
            Reservar("bombardera", 3, () => PiezasReusadas.ConDesgaste(NuevaBombardera()));
            Reservar("tiburon", 6, NuevoTiburon);
            Reservar("escombro", 10, NuevoEscombro);
            PiezasReusadas.Desgastable(lancha, true);
            ArmarOlas();
            ArmarHuracan();
            for (int i = 0; i < 64; i++) minasLibres.Push(new Mina { Suelta = true });
            Minas.Capacity = 256;
            // La semilla decide cada encuentro, el lado, la distancia y los rapidos. Los tipos salen de una bolsa mezclada: en cada partida
            // aparece todo, en otro orden, y nunca dos veces seguidas lo mismo.
            for (int i = 0; i < corrientes.Length; i++) corrientes[i] = Azar(-2.5f, 2.5f);
            var bolsa = new List<int>();
            int previo = -1, vuelta = 0;
            for (float z = 70f; z < Meta - 430f; z += Azar(82f, 108f))
            {
                float donde = z, carril = Azar(3f, 8f) * (azar.Next(2) == 0 ? -1f : 1f), lejos = Azar(22f, 38f);
                int lado = azar.Next(2) == 0 ? 1 : -1;
                if (vuelta++ < 2) { En(donde, () => Escolta(carril, lejos)); if (vuelta == 2) En(donde + 30f, () => Nido(donde + 120f, lado)); continue; }   // para entrar en calor
                if (bolsa.Count == 0) for (int k = 0; k < Encuentros; k++) bolsa.Add(k);
                int cual = azar.Next(bolsa.Count);
                if (bolsa[cual] == previo) cual = (cual + 1) % bolsa.Count;
                int tipo = previo = bolsa[cual];
                bolsa.RemoveAt(cual);
                Encuentro(tipo, donde, carril, lejos, lado);
            }
            En(Meta - 420f, Jefe);
            En(Meta - 250f, () => Nido(Meta - 130f, 1));
            En(Meta - 160f, () => Nido(Meta - 40f, -1));
        }

        const int Encuentros = 9;

        void Encuentro(int tipo, float donde, float carril, float lejos, int lado)
        {
            switch (tipo)
            {
                case 0: En(donde, () => Escolta(carril, lejos)); En(donde + 40f, () => Escolta(-carril, lejos + 8f)); break;
                case 1: En(donde, () => Escolta(carril, lejos)); En(donde + 25f, () => Nido(donde + 120f, lado)); En(donde + 50f, () => Nido(donde + 135f, -lado)); break;
                case 2: En(donde, () => CampoDeMinas(carril)); En(donde + 25f, () => Escolta(-carril, lejos)); break;
                case 3: En(donde, () => Bombardera(carril)); En(donde + 25f, () => Escolta(-carril, 40f)); break;
                case 4: En(donde, () => { Tiburon(carril, 0f); Tiburon(-carril, 2.6f); }); En(donde + 45f, () => Escolta(carril, lejos)); break;
                case 5: En(donde, () => Escombros(carril)); En(donde + 15f, () => Escolta(-carril, 42f)); En(donde + 40f, () => Nido(donde + 130f, lado)); break;
                case 6: En(donde, () => LanzarOla(Mathf.Sign(carril) * 4.5f, 0f)); En(donde + 20f, () => Escolta(carril, lejos)); break;
                case 7: En(donde, () => LanzarOla(Mathf.Sign(carril) * 4.5f, -Mathf.Sign(carril))); En(donde + 45f, () => LanzarOla(-Mathf.Sign(carril) * 4.5f, Mathf.Sign(carril))); En(donde + 30f, () => Nido(donde + 125f, lado)); break;
                default: En(donde, () => { CampoDeMinas(carril); Escolta(carril, 42f); }); En(donde + 22f, TiburonALaBomba); break;
            }
        }

        readonly Stack<Mina> minasLibres = new Stack<Mina>();

        Mina MinaSuelta(float z, float x, bool bomba = false)
        {
            var m = minasLibres.Count > 0 ? minasLibres.Pop() : new Mina { Suelta = true };
            m.Z = z; m.X = x; m.Tocada = false; m.Bomba = bomba;
            Minas.Add(m);
            return m;
        }

        // Tres minas en diagonal que bajan juntas con la corriente.
        void CampoDeMinas(float carril)
        {
            for (int k = 0; k < 3; k++)
                Sembrar(MinaSuelta(Avance + 75f + k * 9f, Mathf.Clamp(carril - Mathf.Sign(carril) * k * 4f, -MedioRio + 2f, MedioRio - 2f)));
        }

        readonly float[] corrientes = new float[16];
        public float Corriente => corrientes[Mathf.Clamp((int)(Avance / 200f), 0, corrientes.Length - 1)];

        Blanco NuevaEscolta()
        {
            var t = Piezas.Lancha(raiz, Piezas.Negro, 4.5f);
            t.name = "Escolta";
            Piezas.Persona(t, Piezas.Rojo, false, new Vector3(0f, 0.7f, -0.4f)).localRotation = Quaternion.Euler(0f, 180f, 0f);
            var b = new Blanco { Tipo = "escolta", T = t, Centro = new Vector3(0f, 1.3f, 0f), Radio = 1.5f, Vida = 9f, Cadencia = 2.8f, Dano = 14f, Alcance = 70f, Persistente = true };
            b.Mover = MoverEscolta;
            return b;
        }

        // Z: donde va; P: carril; Q: distancia que mantiene; X: donde salio; V.x: fase del zigzag.
        void Escolta(float carril, float distancia)
        {
            var b = Tomar("escolta");
            b.Z = Avance + 90f; b.X = Avance; b.P = carril; b.Q = distancia; b.V = new Vector3((float)azar.NextDouble() * 6f, 0f, 0f);
            b.T.SetPositionAndRotation(Punto(b.Z, carril), Quaternion.identity);
            Sumar(b);
        }

        void MoverEscolta(Blanco yo, float dt)
        {
            yo.Z = Mathf.MoveTowards(yo.Z, Avance + yo.Q, (velocidad + 14f) * dt);
            // Se rinde por distancia recorrida: si fuera por tiempo, a fondo se le apilaban las escoltas al jugador.
            if (Avance - yo.X > 280f) yo.Q -= 14f * dt;
            float x = Mathf.Clamp(yo.P + Mathf.Sin(yo.Edad * 0.9f + yo.V.x) * 4f, -MedioRio + 2f, MedioRio - 2f);
            yo.T.SetPositionAndRotation(Punto(yo.Z, x, Mathf.Sin(yo.Edad * 4f) * 0.08f), Quaternion.Euler(0f, RumboDelRio(yo.Z), -Mathf.Cos(yo.Edad * 0.9f + yo.V.x) * 9f));
            if (yo.Z < Avance - 6f) Retirar(yo);
            Estela(Punto(yo.Z - 2.6f, x, 0.05f));
        }

        Blanco NuevoNido(int lado)
        {
            var t = Piezas.Nodo(raiz, "Nido");
            Piezas.Caja(t, "Plataforma", new Vector3(0f, 0.1f, 0f), new Vector3(2.6f, 0.3f, 2.6f), Piezas.Madera);
            Piezas.Caja(t, "Bolsas", new Vector3(-lado * 1.1f, 0.6f, 0f), new Vector3(0.5f, 0.8f, 2.4f), Piezas.Arena);
            Piezas.Persona(t, Piezas.Rojo, false, new Vector3(0f, 0.2f, 0f)).localRotation = Quaternion.Euler(0f, 180f + lado * 35f, 0f);
            return new Blanco { Tipo = "nido", SinDesgaste = true, T = t, Centro = new Vector3(0f, 1.4f, 0f), Radio = 1.3f, Vida = 4f, Cadencia = 2.6f, Dano = 12f, Alcance = 75f };
        }

        void Nido(float z, int lado)
        {
            var b = Tomar(lado > 0 ? "nido+" : "nido-");
            b.T.position = Punto(z, lado * (MedioRio + 4.5f), 0.8f);
            Sumar(b);
        }

        Blanco NuevaUrraca()
        {
            var b = new Blanco { Tipo = "urraca", T = Barcaza(raiz), Centro = new Vector3(0f, 2.2f, -3f), Radio = 2.6f, Vida = VidaDelJefe, Cadencia = 2.2f, Dano = 13f, Alcance = 90f, Persistente = true, Objetivo = true };
            b.Mover = MoverUrraca;
            b.AlMorir = yo => { Explosion(yo.Posicion + Vector3.forward * 3f, 5f); Explosion(yo.Posicion - Vector3.forward * 3f, 4f); Hud.Cartel("LA URRACA SE HUNDE", 3f); };
            return b;
        }

        // Z: donde va; P: cuanto falta para soltar la proxima mina.
        void Jefe()
        {
            jefe = Tomar("urraca");
            jefe.Z = Avance + 75f; jefe.P = 4f;
            jefe.T.SetPositionAndRotation(Punto(jefe.Z, 0f), Quaternion.identity);
            Sumar(jefe);
            Hud.Cartel("LA URRACA A LA VISTA: tirale al puente o a las bombas que suelta", 4f);
        }

        void MoverUrraca(Blanco yo, float dt)
        {
            yo.Z = Mathf.MoveTowards(yo.Z, Avance + 36f, (velocidad + 8f) * dt);
            float x = Mathf.Sin(yo.Edad * 0.45f) * 5f;
            yo.T.SetPositionAndRotation(Punto(yo.Z, x, Mathf.Sin(yo.Edad * 2.5f) * 0.1f), Quaternion.Euler(0f, RumboDelRio(yo.Z) + Mathf.Cos(yo.Edad * 0.45f) * 8f, 0f));
            yo.P -= dt;
            if (yo.P <= 0f) { yo.P = 4.5f; Sembrar(MinaSuelta(yo.Z - 9f, x, true)); }
            Estela(Punto(yo.Z - 9f, x, 0.05f));
            if (yo.Vida < VidaDelJefe * 0.5f) { yo.Cadencia = 1.7f; if ((int)(yo.Edad * 8f) % 3 == 0) Particula(yo.Posicion, 0.6f, 2f, 1f, Vector3.up * 3f, Piezas.Mat("humo", 0.16f, 0.15f, 0.14f)); }
        }

        // Una mina es tambien un blanco: se puede hacer explotar de lejos.
        Blanco NuevaMina()
        {
            var t = Piezas.Nodo(raiz, "Mina");
            Piezas.Bola(t, "Cuerpo", Vector3.zero, 0.6f, Piezas.Negro);
            for (int k = 0; k < 4; k++) Piezas.Caja(t, "Cuerno", Quaternion.Euler(0f, k * 90f, 0f) * new Vector3(0.55f, 0.3f, 0f), new Vector3(0.16f, 0.16f, 0.16f), Piezas.Acero);
            Piezas.Bola(t, "Luz", new Vector3(0f, 0.65f, 0f), 0.16f, Piezas.Luz("mina", new Color(1f, 0.2f, 0.1f), 3f));
            var b = new Blanco { Tipo = "mina", T = t, Radio = 0.8f, Vida = 2f };
            b.Mover = MoverMina;
            b.AlMorir = Reventar;
            return b;
        }

        void Sembrar(Mina m)
        {
            var b = Tomar(m.Bomba ? "bomba" : "mina");
            b.Dato = m;
            b.T.position = Punto(m.Z, m.X, 0.15f);
            Sumar(b);
        }

        void MoverMina(Blanco yo, float dt)
        {
            var m = (Mina)yo.Dato;
            yo.T.position = Punto(m.Z, m.X, 0.15f + Mathf.Sin(yo.Edad * 3f) * 0.08f);
            if (!m.Tocada && Avance + 2.8f >= m.Z && Avance - 2.5f <= m.Z && Mathf.Abs(Lateral - m.X) < 1.9f) { Herir(30f); Explosion(yo.Posicion, 1.6f); Retirar(yo); Reventar(yo); }
        }

        int sembradas;

        protected override void Conducir(float dt)
        {
            float quiere = 20f + Corriente;   // la velocidad es cosa del timonel
            // Un golpe contra una roca o una ola clava la lancha de golpe; despues vuelve a tomar velocidad.
            velocidad = frenada > 0f ? Mathf.MoveTowards(velocidad, quiere * 0.4f, 38f * dt) : Mathf.MoveTowards(velocidad, quiere, 8f * dt);
            // El jugador solo pide la esquiva; sin pedido, Kes vuelve de a poco al medio del rio.
            Lateral = control.Lado != 0f ? Mathf.Clamp(Lateral + control.Lado * 6.5f * dt, -MedioRio + 2f, MedioRio - 2f)
                : Mathf.MoveTowards(Lateral, 0f, VueltaAlMedio * dt);
            Doblar(dt);
            MoverOlas(dt);
            Avance += velocidad * dt;
            ChocarRocas();
            // Las minas fijas aparecen a medida que se acerca; las que suelta la barcaza ya entran sembradas.
            while (sembradas < Minas.Count && (Minas[sembradas].Z < Avance + 130f || jefe != null && jefe.Vivo))
            {
                var m = Minas[sembradas++];
                if (!m.Tocada && m.Z > Avance + 10f && !Sembrada(m)) Sembrar(m);
            }
            Temporal(dt);
            Colocar();
            SP.Vfx.VfxModos.Seguir(lancha, SP.Vfx.EstelaVfx.Agua, 1.8f);
            estela -= dt;
            if (estela <= 0f)
            {
                estela = 0.06f;
                for (int s = -1; s <= 1; s += 2) Particula(Punto(Avance - 3.2f, Lateral + s * 0.8f, 0.1f), 0.3f, 1.1f, 0.5f, new Vector3(s * 2.5f, 0.8f, -2f), Piezas.Espuma);
            }
            if (jefe != null && jefe.Vivo && Avance > Meta) Hud.Cartel("¡LAS BOYAS ROJAS! HUNDILA YA", 0.2f);
        }

        bool Sembrada(Mina m)
        {
            var p = Punto(m.Z, m.X);
            foreach (var b in Blancos) if (b.Vivo && EsBomba(b) && Mathf.Abs(b.T.position.z - p.z) < 0.5f && Mathf.Abs(b.T.position.x - p.x) < 0.5f) return true;
            return false;
        }

        float ultimaEstela;
        void Estela(Vector3 p)
        {
            if (Tiempo - ultimaEstela < 0.03f) return;
            ultimaEstela = Tiempo;
            Particula(p, 0.4f, 1.4f, 0.6f, new Vector3(0f, 0.6f, 0f), Piezas.Espuma);
        }

        void Colocar()
        {
            float rumboRio = RumboDelRio(Avance);
            lancha.SetPositionAndRotation(Punto(Avance, Lateral, Mathf.Sin(Tiempo * 3.3f) * 0.07f + cabeceo * 0.5f), Quaternion.Euler(-2.5f - cabeceo * 13f + Mathf.Sin(Tiempo * 2.1f) * 1.2f, rumboRio + control.Lado * 7f, -control.Lado * 10f));
        }

        protected override void PonerCamara(float dt)
        {
            // El oleaje mueve la mira (salvo con horizonte estable), sin sacarla del arco.
            float ola = Comodidad ? 0f : Mathf.Sin(Tiempo * 2.1f) * (0.8f + (Huracan != null ? Huracan.Intensidad * 0.8f : 0f)) + cabeceo * 5f;
            var q = Quaternion.Euler(-Mathf.Clamp(elevacion + ola, LimiteDeElevacion.x, LimiteDeElevacion.y), rumbo, 0f);
            // De pie detras del arma de proa: el cañon gira con la mira.
            Vector3 arma = lancha.position + Vector3.up * 1.7f + Vector3.forward * 0.5f;
            if (Comodidad) arma.y = 1.7f;
            Camara.transform.SetPositionAndRotation(arma - q * Vector3.forward * 1.6f + Vector3.up * 0.7f, q);
            if (canon == null) canon = Canon();
            canon.SetPositionAndRotation(arma, q);
        }

        Transform canon;
        Transform Canon()
        {
            var t = Piezas.Nodo(raiz, "Canon");
            Piezas.Caja(t, "Caja", new Vector3(0f, 0f, 0f), new Vector3(0.28f, 0.26f, 0.6f), Piezas.Acero);
            Piezas.Cono(t, "Tubo", new Vector3(0f, 0.02f, 0.85f), 0.05f, 0.05f, 1.2f, Piezas.Negro, new Vector3(90f, 0f, 0f));
            Piezas.Caja(t, "Cargador", new Vector3(-0.24f, -0.06f, 0f), new Vector3(0.18f, 0.24f, 0.3f), Piezas.Oliva);
            for (int s = -1; s <= 1; s += 2) Piezas.Caja(t, "Empunadura", new Vector3(s * 0.12f, -0.06f, -0.38f), new Vector3(0.06f, 0.2f, 0.06f), Piezas.Madera);
            return t;
        }

        protected override void AlVolver()
        {
            Lateral = 0f; velocidad = 16f; control = default; jefe = null;
            QuitarHuracan();
            // Se quitan las minas que solto la barcaza y se vuelven a armar las del recorrido.
            LimpiarRio();
            sembradas = 0;
            foreach (var m in Minas) if (m.Suelta) minasLibres.Push(m);
            Minas.RemoveAll(m => m.Suelta);
            foreach (var m in Minas) if (m.Z >= Avance) m.Tocada = false;
            Colocar();
        }

        protected override void AlGanar() { QuitarHuracan(); LimpiarRio(); }

        // Las pruebas y las capturas piden un encuentro suelto sin esperar a que lo traiga la semilla.
        public void Traer(string que)
        {
            switch (que)
            {
                case "escolta": Escolta(5f, 30f); break;
                case "escolta lejos": Escolta(-6f, 55f); break;
                case "bombardera": Bombardera(5f); break;
                case "tiburon": Tiburon(3f, 0f); break;
                case "escombros": Escombros(4f); break;
                case "ola de frente": LanzarOla(4.5f, 0f); break;
                case "ola cruzada": LanzarOla(4.5f, -1f); break;
            }
        }
        public Blanco SoltarBomba(float z, float x) { Sembrar(MinaSuelta(z, x, true)); return Blancos[Blancos.Count - 1]; }

        protected override void AlLiberar() { QuitarHuracan(); SoltarOlas(); }

        protected override bool Perdio(out string motivo)
        {
            if (jefe != null && jefe.Vivo && Avance > Meta + 420f) { motivo = "La Urraca cruzó la frontera"; return true; }
            motivo = "Hundieron la lancha";
            return Vida <= 0f;
        }

        protected override void AnimarPlano(bool final, int indice, float k, float dt)
        {
            float z = final ? Avance + (indice + k) * 5f : 0f;
            lancha.SetPositionAndRotation(Punto(z, 0f, Mathf.Sin((indice * 4f + k * 4f) * 3f) * 0.07f), Quaternion.identity);
            if (canon != null) canon.SetPositionAndRotation(lancha.position + new Vector3(0f, 1.7f, 0.5f), Quaternion.identity);
            barcazaDeAdorno.gameObject.SetActive(final && indice == 0);
            if (final && indice == 0)
            {
                Vector3 p = lancha.position + Vector3.forward * 36f;
                p.y = -k * 2.6f;
                barcazaDeAdorno.SetPositionAndRotation(p, Quaternion.Euler(k * 14f, 25f, k * 28f));
                if (dt > 0f && (int)(k * 40f) % 5 == 0) Explosion(p + new Vector3((k - 0.5f) * 5f, 2f, (float)azar.NextDouble() * 6f - 3f), 2f);
            }
        }

        public override void Pilotar(ref Control c)
        {
            Apuntar(ref c, 100f);
            float mejor = Lateral, costo = float.MaxValue;
            for (float x = -10f; x <= 10f; x += 1f)
            {
                float k = Mathf.Abs(x - Lateral) * 0.3f + Mathf.Abs(x) * 0.05f;
                foreach (var m in Minas)
                    if (!m.Tocada && Visto(m.Z) && m.Z > Avance - 3f && m.Z < Avance + velocidad * 1.7f && Mathf.Abs(x - m.X) < 2.8f) k += 100f;
                foreach (var r in Rocas)
                    if (!r.Tocada && Visto(r.Z) && r.Z > Avance - 3f && r.Z < Avance + velocidad * 2f && Mathf.Abs(x - r.X) < r.Radio + 1.7f) k += 100f;
                foreach (var o in Olas)
                    if (o.Activa && !o.Pego && Visto(o.X + (int)(o.Z + o.Edad * 9f)) && o.Z < Avance + 65f && Mathf.Abs(x - o.X) < MedioAnchoDeOla + 0.8f) k += 30f;
                foreach (var b in Blancos)
                {
                    if (!b.Vivo) continue;
                    if (b.Tipo == "escombro" && Visto(b.Numero) && b.Q > Avance - 3f && b.Q < Avance + velocidad * 1.7f && Mathf.Abs(x - b.X) < 3f) k += 60f;
                    if (b.Tipo == "tiburon" && Visto(b.Numero) && (b.P == 1f && b.Q >= Piloto.Reaccion || b.P == 2f) && b.V.x < 100f && Mathf.Abs(x - b.V.y) < AnchoDeMordida + 0.9f) k += 45f;
                }
                foreach (var b in Blancos)
                    if (Advertido(b) && Mathf.Abs(x - b.Apunte.x) < UmbralDeEsquiva + 0.3f) k += 10f;
                if (k < costo) { costo = k; mejor = x; }
            }
            c.Lado = Mathf.Clamp((mejor - Lateral) * 2f, -1f, 1f);
        }
    }
}
