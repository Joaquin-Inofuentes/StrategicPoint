using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using SP.Enemigos;

namespace SP.Secuencias
{
    // Artillero de puerta: el helicoptero escolta un convoy por el valle. Camionetas, cohetes (se pueden derribar), drones y puestos.
    // Lo demas esta por archivo: .TrenDeCarga, .Motos (motos y camion bomba) y .Drones (de todos lados, y suicidas).
    public sealed partial class MisionArtillero : Secuencia
    {
        protected override void MostrarPrimerosPasos() => SP.Tutorial.Modos.ModoArtillero.Iniciar(this);
        public override string Id => "artillero";
        public override string Titulo => "PUERTA ABIERTA";
        public override string Objetivo => "Cubrí al convoy desde el aire hasta la represa";
        public override float Meta => 3000f;
        static readonly float[] puntosDeControl = { 600f, 1200f, 1800f, 2400f };   // sub06: era un arreglo nuevo en cada consulta
        public override float[] PuntosDeControl => puntosDeControl;
        protected override string Motor => "heli";
        public override Transform VehiculoPropio => heli;
        protected override float RumboBase => -90f;   // la puerta mira al valle (-X)
        protected override Vector2 LimiteDeRumbo => new Vector2(-70f, 70f);
        protected override Vector2 LimiteDeElevacion => new Vector2(-60f, 8f);
        protected override float Cadencia => 0.075f;
        protected override float CalorPorTiro => 0.022f;
        protected override float UmbralDeEsquiva => 4f;
        public override Vector2 Esquiva => new Vector2(corrimiento, subida);
        public override float Escoltado => convoy;
        public override Transform VehiculoEscoltado => camiones[camiones.Length - 1];   // el ultimo del convoy, al que le apuntan
        protected override Vector3 Boca => arma.TransformPoint(new Vector3(0f, 0f, 1.1f));
        public override string Marcador => SP.Tutorial.TextosTactiles.De("Kes vuela  ·  [A/D] [W/S] pedile que esquive");

        // El tren blindado corre por la via paralela hacia el paso del convoy: hay que perseguirlo y parar la locomotora. Al rato
        // entra un helicoptero rival que se mide de igual a igual.
        public const float SalidaDelTren = 1350f, PasoDelTren = 2250f, SalidaDelRival = 1650f, Via = -30f;
        public Blanco Locomotora { get; private set; }
        public Blanco Rival { get; private set; }
        public bool TrenDetenido { get; private set; }
        public bool TrenLlego { get; private set; }
        readonly List<Blanco> vagones = new List<Blanco>();
        float ventajaDelTren;

        public override string Momento
        {
            get
            {
                if (Rival != null && Rival.Vivo && Rival.Edad > 1.2f && Rival.Edad < 3f) return "rival";
                if (Locomotora != null && Locomotora.Vivo && Locomotora.Edad > 1.5f && Locomotora.Edad < 4f) return "tren";
                if (Carga.Fase == FaseDeCarga.AlLado) return "tren_de_carga";
                if (Carga.Fase == FaseDeCarga.Frena && Carga.Edad > 0.8f) return Carga.Edad < 2f ? "carga_frena" : Carga.Edad < 5f ? "carga_atras" : null;
                foreach (var b in Blancos)
                {
                    if (!b.Vivo) continue;
                    if (b.Tipo == "moto" && b.Edad > 5f) return "motos";
                    if (b.Tipo == "camion bomba" && b.Edad > 5f) return "camion_bomba";
                    if (b.Tipo == "suicida" && b.Q == 2f && b.X > 0.6f) return "suicida";
                    if (b.Tipo == "dron" && b.Q == 0f && b.V.x < -10f && b.Edad > 1.2f && b.P == 0f) return nombresDeLado[UltimoLado];
                }
                return null;
            }
        }

        float convoy = 100f, corrimiento, subida;
        int camionetas;
        Transform heli, rotor, arma;
        readonly Transform[] camiones = new Transform[3];

        public static float Centro(float z) => 18f * Mathf.Sin(z / 170f) + 7f * Mathf.Sin(z / 71f);

        Vector3 Punto(float z, float lat, float y = 0f) => new Vector3(Centro(z) + lat, y, z);
        float Azar(float a, float b) => a + (float)azar.NextDouble() * (b - a);
        protected override Vector3 OrigenDePlano => Fase == FaseDeSecuencia.Final ? Punto(Meta + 30f, 0f) : Punto(0f, 0f);

        protected override void ArmarMundo()
        {
            RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.55f, 0.54f, 0.58f);
            RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = new Color(0.66f, 0.62f, 0.60f);
            RenderSettings.fogStartDistance = 80f; RenderSettings.fogEndDistance = 330f;
            var sol = new GameObject("Sol").AddComponent<Light>();
            sol.transform.SetParent(mundo, false);
            sol.type = LightType.Directional; sol.intensity = 1.35f; sol.color = new Color(1f, 0.88f, 0.68f); sol.shadows = LightShadows.Soft;
            sol.transform.rotation = Quaternion.Euler(40f, -70f, 0f);

            float fin = Meta + 450f;
            Piezas.Cinta(mundo, "Valle", Centro, -250f, fin, -200f, -0.05f, 120f, -0.05f, Piezas.Mat("valle", 0.40f, 0.36f, 0.21f), 8f);
            Piezas.Cinta(mundo, "Ruta", Centro, -250f, fin, -5f, 0.03f, 5f, 0.03f, Piezas.Mat("ruta", 0.17f, 0.17f, 0.18f, 0.2f), 5f);
            for (float z = -200f; z < fin; z += 9f) Piezas.Caja(mundo, "Linea", Punto(z, 0f, 0.06f), new Vector3(0.25f, 0.02f, 3.5f), Piezas.Blanco);

            var sembrado = new Piezas.Sembrador();
            var monte = MallaProcedural.TroncoDeCono(1f, 0.18f, 1f, 7);
            for (float z = -200f; z < fin; z += 6f)
            {
                for (int k = 0; k < 3; k++)
                {
                    float lat = Azar(-95f, 45f);
                    if (Mathf.Abs(lat) < 20f || Mathf.Abs(lat - Via) < 4.5f) continue;
                    sembrado.Pino(Punto(z + Azar(-3f, 3f), lat), Azar(4f, 9f), azar);
                }
                if (azar.Next(3) == 0) sembrado.Piedra(Punto(z, Azar(-45f, -12f), 0.3f), Azar(0.6f, 2.2f), azar);
                if (azar.Next(4) == 0)
                {
                    float r = Azar(18f, 40f), alto = Azar(14f, 34f);
                    sembrado.Poner(monte, Piezas.Mat("monte", 0.33f, 0.28f, 0.2f), Punto(z, Azar(-190f, -125f), alto * 0.5f), Quaternion.Euler(0f, azar.Next(360), 0f), new Vector3(r, alto, r));
                }
                if (azar.Next(14) == 0)
                {
                    var casa = Piezas.Nodo(mundo, "Casa", Punto(z, Azar(-55f, -22f)));
                    Piezas.Caja(casa, "Muro", new Vector3(0f, 1.6f, 0f), new Vector3(6f, 3.2f, 5f), Piezas.Mat("adobe", 0.62f, 0.5f, 0.36f));
                    Piezas.Caja(casa, "Techo", new Vector3(0f, 3.5f, 0f), new Vector3(6.6f, 0.5f, 5.6f), Piezas.Mat("teja", 0.45f, 0.2f, 0.14f));
                }
            }
            sembrado.Cerrar(mundo);
            // La via del tren.
            for (int s = -1; s <= 1; s += 2) Piezas.Cinta(mundo, "Riel", Centro, -250f, fin, Via + s * 0.8f - 0.1f, 0.12f, Via + s * 0.8f + 0.1f, 0.12f, Piezas.Acero, 5f);
            for (float z = -200f; z < fin; z += 2.4f) Piezas.Caja(mundo, "Durmiente", Punto(z, Via, 0.05f), new Vector3(2.6f, 0.08f, 0.5f), Piezas.Tronco);

            for (int i = 0; i < camiones.Length; i++) camiones[i] = Piezas.Camion(raiz, Piezas.Oliva, true);
            ArmarTrenDeCarga();

            // La represa del final.
            var represa = Piezas.Nodo(mundo, "Represa", Punto(Meta + 110f, 0f));
            var hormigon = Piezas.Mat("hormigon", 0.56f, 0.55f, 0.52f);
            for (int s = -1; s <= 1; s += 2)
            {
                Piezas.Caja(represa, "Muro", new Vector3(s * 40f, 11f, 0f), new Vector3(68f, 22f, 9f), hormigon);
                Piezas.Caja(represa, "Torre", new Vector3(s * 8f, 14f, -1f), new Vector3(5f, 28f, 11f), hormigon);
                Piezas.Bola(represa, "Baliza", new Vector3(s * 8f, 29f, -1f), 1f, Piezas.Luz("meta", new Color(0.3f, 0.9f, 1f)));
            }
            Piezas.Caja(represa, "Dintel", new Vector3(0f, 19f, 0f), new Vector3(14f, 6f, 9f), hormigon);

            // El helicoptero: desde la puerta se ven el piso de cabina, el marco, el patin y el arma.
            heli = Piezas.Nodo(raiz, "Helicoptero");
            var casco = Piezas.Oliva;
            Piezas.Caja(heli, "Piso", new Vector3(1.1f, -0.1f, 0f), new Vector3(2.4f, 0.18f, 3.4f), Piezas.Acero);
            Piezas.Caja(heli, "Techo", new Vector3(1.1f, 2.35f, 0f), new Vector3(2.5f, 0.18f, 3.6f), casco);
            for (int s = -1; s <= 1; s += 2) Piezas.Caja(heli, "Marco", new Vector3(0f, 1.1f, s * 1.75f), new Vector3(0.14f, 2.4f, 0.16f), casco);
            Piezas.Caja(heli, "Fondo", new Vector3(2.35f, 1.1f, 0f), new Vector3(0.14f, 2.4f, 3.6f), casco);
            Piezas.Caja(heli, "Trompa", new Vector3(1.2f, 0.8f, 3.2f), new Vector3(2.1f, 1.7f, 2.6f), casco, new Vector3(0f, 0f, 0f));
            Piezas.Caja(heli, "Cola", new Vector3(1.2f, 1.5f, -5f), new Vector3(0.5f, 0.6f, 6.6f), casco);
            Piezas.Caja(heli, "Deriva", new Vector3(1.2f, 2.6f, -8f), new Vector3(0.15f, 2f, 0.8f), casco);
            Piezas.Caja(heli, "Patin", new Vector3(-0.2f, -1.1f, 0f), new Vector3(0.14f, 0.14f, 4.4f), Piezas.Acero);
            for (int s = -1; s <= 1; s += 2) Piezas.Caja(heli, "Pata", new Vector3(0.05f, -0.6f, s * 1.2f), new Vector3(0.1f, 1.1f, 0.1f), Piezas.Acero, new Vector3(0f, 0f, -22f));
            Piezas.Persona(heli, Piezas.Azul, true, new Vector3(1.4f, 0.45f, 2.2f));
            rotor = Piezas.Nodo(heli, "Rotor", new Vector3(1.2f, 2.85f, 0f));
            for (int k = 0; k < 4; k++) Piezas.Caja(rotor, "Pala" + k, Quaternion.Euler(0f, k * 90f, 0f) * new Vector3(3.6f, 0f, 0f), new Vector3(7f, 0.05f, 0.34f), Piezas.Negro, new Vector3(0f, k * 90f, 0f));
            arma = Piezas.Nodo(raiz, "ArmaDePuerta");
            Piezas.Caja(arma, "Caja", new Vector3(0f, 0f, 0f), new Vector3(0.24f, 0.24f, 0.5f), Piezas.Acero);
            for (int k = 0; k < 6; k++)
            {
                var o = Quaternion.Euler(0f, 0f, k * 60f) * new Vector3(0.065f, 0f, 0f);
                Piezas.Cono(arma, "Tubo", o + new Vector3(0f, 0f, 0.65f), 0.026f, 0.026f, 0.85f, Piezas.Negro, new Vector3(90f, 0f, 0f), 6);
            }
            Piezas.Caja(arma, "Cinta", new Vector3(-0.2f, -0.14f, -0.05f), new Vector3(0.14f, 0.2f, 0.28f), Piezas.Oliva);

            Intro = new[]
            {
                new Plano(4.5f, new Vector3(-34f, 6f, 30f), new Vector3(-24f, 4f, 14f), new Vector3(0f, 2f, -4f), new Vector3(0f, 2f, -8f), "CMTE. ALDANA", "Tres camiones con el equipo de Tadeo para la antena. Sin él la ciudad queda muda."),
                new Plano(4f, new Vector3(20f, 27f, 12f), new Vector3(30f, 29f, 0f), new Vector3(42f, 26f, -4f), new Vector3(40f, 26f, -2f), "CABO KES", "Vos poné el ojo, yo vuelo. Cuando tiren, avisame para dónde me corro."),
                new Plano(4f, new Vector3(16f, 14f, -40f), new Vector3(10f, 10f, -28f), new Vector3(0f, 1f, 10f), new Vector3(0f, 1f, 40f), "CMTE. ALDANA", "Camionetas, motos y un tren por la vía. Los drones vienen de cualquier lado. Los cohetes se revientan en el aire."),
            };
            Final = new[]
            {
                new Plano(4.5f, new Vector3(-22f, 9f, -26f), new Vector3(-14f, 6f, -8f), new Vector3(0f, 2f, 10f), new Vector3(0f, 4f, 60f), "CMTE. ALDANA", "Convoy en la represa. El equipo para la antena llegó entero."),
                new Plano(5f, new Vector3(26f, 16f, -30f), new Vector3(34f, 30f, -46f), new Vector3(20f, 20f, 0f), new Vector3(0f, 14f, 70f), "CABO KES", "Buen pulso, artillero. Volvemos a casa antes de que prendan las luces."),
            };
        }

        protected override void Programar()
        {
            Reservar("camioneta", 8, () => PiezasReusadas.ConDesgaste(NuevaCamioneta()));
            Reservar("puesto", 6, NuevoPuesto);
            Reservar("cohete", 12, NuevoCohete);
            Reservar("dron", 12, () => PiezasReusadas.ConDesgaste(NuevoDron()));
            Reservar("suicida", 9, NuevoSuicida);
            Reservar("moto", 12, () => PiezasReusadas.ConDesgaste(NuevaMoto()));
            Reservar("camion bomba", 2, () => PiezasReusadas.ConDesgaste(NuevoCamionBomba()));
            Reservar("carguero", Carga.Vagones.Length * GentePorVagon, NuevoCarguero);
            BarajarLados();
            PiezasReusadas.Desgastable(heli, true);
            PiezasReusadas.Desgastable(VehiculoEscoltado, false);
            for (int i = 0; i < 5; i++) { int n = i; Reservar("tren" + n, 1, () => PiezasReusadas.ConDesgaste(NuevoVagon(n))); }
            Reservar("rival", 1, () => PiezasReusadas.ConDesgaste(NuevoRival()));
            for (int i = 0; i < vientos.Length; i++) vientos[i] = Azar(-1.2f, 1.2f);   // viento de cola o de frente por tramo
            En(SalidaDelTren, Tren);
            En(SalidaDelRival, HelicopteroRival);
            foreach (float z in SalidasDeCarga) En(z, SacarTrenDeCarga);
            // Los refuerzos salen de una bolsa mezclada: en cada partida aparece todo, en otro orden, y nunca dos veces seguidas lo mismo
            // (apilados no dejan salida).
            var bolsa = new List<int>();
            int previo = -1;
            for (float z = 40f; z < Meta - 90f; z += 65f)
            {
                float d = z;
                if (z > SalidaDelTren - 100f && z < SalidaDelTren + 330f) continue;   // la persecucion del tren es un tramo propio
                bool conTren = false;
                foreach (float t in SalidasDeCarga) conTren |= z > t - 40f && z < t + 150f;
                float lat = -Azar(11f, 20f), desfase = Azar(30f, 50f) * (azar.Next(2) == 0 ? 1f : -1f), atras = d + Azar(20f, 45f);
                int cuantos = 3 + azar.Next(2);
                if (bolsa.Count == 0) bolsa.AddRange(refuerzos);
                int cual = azar.Next(bolsa.Count);
                for (int k = 0; k < bolsa.Count && bolsa[cual] == previo; k++) cual = (cual + 1) % bolsa.Count;
                int tipo = conTren || z < 100f ? 0 : bolsa[cual];
                if (tipo != 0 || !conTren && z >= 100f) bolsa.RemoveAt(cual);
                previo = tipo;
                if (tipo != 3) En(d, () => Camioneta(lat, desfase));
                // A veces se suma un puesto de cohetes en la loma: es lo que obliga a elegir a quien tirarle primero.
                if (!conTren && tipo > 1 && azar.Next(5) == 0) En(atras + 15f, () => Puesto(atras + 85f, Azar(-48f, -37f)));
                switch (tipo)
                {
                    case 1: En(atras, () => Puesto(atras + 70f, Azar(-48f, -37f))); break;
                    case 2: En(d + 30f, () => Drones(cuantos, false)); break;
                    case 3: En(d, () => Motos(cuantos, lat)); break;
                    case 4: En(d + 20f, CamionBomba); break;
                    case 5: En(d + 30f, () => Drones(cuantos > 3 ? 3 : 2, true)); break;
                    case 6: En(d + 45f, () => Camioneta(-22f, -55f)); break;
                }
            }
        }

        // 0 nada, 1 puesto de cohetes, 2 drones, 3 motos, 4 camion bomba, 5 suicidas, 6 segunda camioneta.
        static readonly int[] refuerzos = { 1, 1, 1, 2, 2, 3, 3, 4, 5, 6 };

        void Tren()
        {
            TrenDetenido = TrenLlego = false;
            frenoDelTren = 0f;
            ventajaDelTren = 45f;
            vagones.Clear();
            for (int i = 0; i < 5; i++)
            {
                var b = Tomar(clavesDelTren[i]);
                b.T.position = Punto(Avance + ventajaDelTren - i * 10f, Via);
                Sumar(b);
                vagones.Add(b);
                if (i == 0) Locomotora = b;
            }
            Hud.Cartel("¡TREN BLINDADO! Pará la locomotora antes de que llegue al paso", 4f);
        }

        static readonly string[] clavesDelTren = { "tren0", "tren1", "tren2", "tren3", "tren4" };

        // Z guarda el lugar en la formacion (0 = locomotora).
        Blanco NuevoVagon(int i)
        {
            var t = Piezas.Nodo(raiz, i == 0 ? "Locomotora" : "Vagon");
            Piezas.Caja(t, "Chasis", new Vector3(0f, 0.8f, 0f), new Vector3(2.6f, 0.4f, 8.6f), Piezas.Negro);
            if (i == 0)
            {
                Piezas.Caja(t, "Caldera", new Vector3(0f, 1.9f, 1.4f), new Vector3(2.3f, 1.8f, 5.2f), Piezas.Rojo);
                Piezas.Caja(t, "Cabina", new Vector3(0f, 2.6f, -2.6f), new Vector3(2.7f, 3f, 2.8f), Piezas.Rojo);
                Piezas.Cono(t, "Chimenea", new Vector3(0f, 3.4f, 2.8f), 0.35f, 0.55f, 1.3f, Piezas.Negro);
            }
            else
            {
                Piezas.Caja(t, "Caja", new Vector3(0f, 2f, 0f), new Vector3(2.7f, 2f, 8f), Piezas.Mat("blindaje", 0.25f, 0.23f, 0.22f, 0.3f));
                Piezas.Caja(t, "Franja", new Vector3(0f, 2.6f, 0f), new Vector3(2.76f, 0.3f, 8.05f), Piezas.Rojo);
                if (i % 2 == 1) Piezas.Persona(t, Piezas.Rojo, false, new Vector3(0f, 3f, 0f)).localRotation = Quaternion.Euler(0f, 90f, 0f);
            }
            var b = new Blanco
            {
                Tipo = i == 0 ? "locomotora" : "vagon", T = t, Centro = new Vector3(0f, 2.2f, 0f), Radio = i == 0 ? 2.6f : 2.2f,
                Vida = i == 0 ? 45f : 14f, Cadencia = i == 0 ? 5f : i == 2 ? 5.5f : 0f, Dano = 6f, Alcance = 140f, Persistente = true, Z = i
            };
            b.Mover = MoverVagon;
            if (i == 0) b.AlMorir = _ => { TrenDetenido = true; Hud.Cartel("TREN DETENIDO", 2.5f); };
            return b;
        }

        void MoverVagon(Blanco yo, float dt)
        {
            if (yo.Z == 0f) ventajaDelTren = Mathf.MoveTowards(ventajaDelTren, -25f, 2.5f * dt);
            else if (TrenDetenido) yo.Cadencia = 0f;   // sin locomotora ya no pelean
            yo.T.position = Punto(Avance + ventajaDelTren - yo.Z * 10f, Via);
            if (yo.Z == 0f && (int)(yo.Edad * 10f) % 3 == 0) Particula(yo.T.position + Vector3.up * 4.4f, 0.8f, 3f, 1.2f, new Vector3(0f, 2.5f, -5f), Piezas.Mat("humo", 0.16f, 0.15f, 0.14f));
        }

        // Sin locomotora los vagones quedan atras; si la locomotora llega al paso, corta el camino del convoy.
        void SeguirTren(float dt)
        {
            if (Locomotora == null || vagones.Count == 0) return;
            if (!TrenDetenido && Avance >= PasoDelTren)
            {
                TrenLlego = true;
                convoy = Mathf.Max(0f, convoy - 40f);
                Hud.Cartel("EL TREN EMBISTIO AL CONVOY", 3f);
            }
            if (!TrenDetenido && !TrenLlego) return;
            if (TrenDetenido)
            {
                // Los vagones ruedan sin maquina: van perdiendo velocidad y quedan atras a la vista, no desaparecen de golpe.
                frenoDelTren = Mathf.MoveTowards(frenoDelTren, Velocidad, 3.5f * dt);
                ventajaDelTren -= frenoDelTren * dt;
                if (ventajaDelTren > -130f) return;
            }
            foreach (var v in vagones) if (v.Vivo) Retirar(v);
            vagones.Clear();
        }
        float frenoDelTren;

        Blanco NuevoRival()
        {
            var t = Piezas.Nodo(raiz, "HeliRival");
            Piezas.Caja(t, "Casco", Vector3.zero, new Vector3(1.8f, 1.7f, 4.6f), Piezas.Mat("rival", 0.13f, 0.12f, 0.14f, 0.4f));
            Piezas.Caja(t, "Cola", new Vector3(0f, 0.3f, -4f), new Vector3(0.4f, 0.5f, 3.8f), Piezas.Rojo);
            Piezas.Caja(t, "Vidrio", new Vector3(0f, 0.3f, 2.35f), new Vector3(1.4f, 0.7f, 0.2f), Piezas.Azul);
            for (int s = -1; s <= 1; s += 2) Piezas.Caja(t, "Patin", new Vector3(s * 0.8f, -1.3f, 0f), new Vector3(0.12f, 0.12f, 3.4f), Piezas.Acero);
            var aspas = Piezas.Nodo(t, "Aspas", new Vector3(0f, 1.2f, 0f));
            Piezas.Caja(aspas, "Pala1", Vector3.zero, new Vector3(8f, 0.06f, 0.3f), Piezas.Negro);
            Piezas.Caja(aspas, "Pala2", Vector3.zero, new Vector3(0.3f, 0.06f, 8f), Piezas.Negro);
            var b = new Blanco { Tipo = "rival", T = t, Radio = 2.6f, Vida = 40f, Cadencia = 2.4f, Dano = 10f, Alcance = 90f, Persistente = true, Dato = aspas };
            b.Mover = MoverRival;
            return b;
        }

        // V: posicion respecto del artillero; Q: cuanto falta para el proximo cohete.
        void HelicopteroRival()
        {
            var b = Tomar("rival");
            b.V = new Vector3(-60f, 4f, 60f); b.Q = 5f;
            b.T.position = PosicionDelArtillero(Vector2.zero) + b.V;
            Rival = Sumar(b);
        }

        void MoverRival(Blanco yo, float dt)
        {
            yo.V = Vector3.MoveTowards(yo.V, new Vector3(-34f, -2f + Mathf.Sin(yo.Edad * 0.7f) * 4f, Mathf.Sin(yo.Edad * 0.45f) * 26f), 16f * dt);
            yo.T.position = PosicionDelArtillero(Esquiva * 0.3f) + yo.V;
            yo.T.rotation = Quaternion.Euler(0f, Mathf.Cos(yo.Edad * 0.45f) * 25f, Mathf.Cos(yo.Edad * 0.7f) * 8f);
            ((Transform)yo.Dato).Rotate(0f, 900f * dt, 0f, Space.Self);
            yo.Q -= dt;
            if (yo.Q <= 0f) { yo.Q = 7f; Cohete(yo.Posicion); }
            if (yo.Edad > 35f) { Hud.Cartel("EL RIVAL SE RETIRA", 2f); Retirar(yo); }
        }

        Blanco NuevaCamioneta()
        {
            var t = Piezas.Camion(raiz, Piezas.Rojo, false);
            t.name = "Camioneta";
            var b = new Blanco { Tipo = "camioneta", T = t, Centro = new Vector3(0f, 1.6f, 0f), Radio = 2.4f, Vida = 16f, Cadencia = 3f, Dano = 10f, Alcance = 120f, Persistente = true };
            b.Mover = MoverCamioneta;
            return b;
        }

        // Z y X: donde va; P: su banquina.
        void Camioneta(float lat, float desfase)
        {
            var b = Tomar("camioneta");
            b.Z = Avance + desfase; b.X = b.P = lat;
            b.AlEscoltado = ++camionetas % 3 != 0;   // una de cada tres lleva el arma apuntada al helicoptero
            b.T.position = Punto(b.Z, b.X);
            Sumar(b);
        }

        void MoverCamioneta(Blanco yo, float dt)
        {
            yo.Z = Mathf.MoveTowards(yo.Z, Avance + Mathf.Sin(yo.Edad * 0.5f) * 14f, (Velocidad + 9f) * dt);
            yo.X = Mathf.MoveTowards(yo.X, yo.P + 4f, 1f * dt);
            yo.T.position = Punto(yo.Z, yo.X);
            if ((int)(yo.Edad * 12f) % 2 == 0) Particula(Punto(yo.Z - 3.2f, yo.X, 0.4f), 0.4f, 1.6f, 0.5f, Vector3.up, Piezas.Mat("polvo", 0.55f, 0.45f, 0.3f));
        }

        Blanco NuevoPuesto()
        {
            var t = Piezas.Nodo(raiz, "Puesto");
            Piezas.Caja(t, "Parapeto", new Vector3(0f, 0.5f, 0f), new Vector3(3.6f, 1f, 3.6f), Piezas.Arena);
            Piezas.Persona(t, Piezas.Rojo, false, new Vector3(0f, 1f, 0f)).localRotation = Quaternion.Euler(0f, 90f, 0f);
            Piezas.Cono(t, "Lanzador", new Vector3(0.9f, 2f, 0f), 0.22f, 0.22f, 1.8f, Piezas.Negro, new Vector3(0f, 0f, -60f));
            var b = new Blanco { Tipo = "puesto", SinDesgaste = true, T = t, Centro = new Vector3(0f, 1.4f, 0f), Radio = 2.2f, Vida = 8f };
            b.Mover = MoverPuesto;
            return b;
        }

        // P: cuanto falta para el proximo cohete.
        void Puesto(float z, float lat)
        {
            var b = Tomar("puesto");
            b.P = 0.8f;
            b.T.position = Punto(z, lat);
            Sumar(b);
        }

        void MoverPuesto(Blanco yo, float dt)
        {
            yo.P -= dt;
            if (yo.P > 0f || Mathf.Abs(yo.T.position.z - Avance) > 110f) return;
            yo.P = 3.6f;
            Cohete(yo.Posicion + Vector3.up);
        }

        const float VueloDelCohete = 3f;

        Blanco NuevoCohete()
        {
            var t = Piezas.Nodo(raiz, "Cohete");
            Piezas.Cono(t, "Cuerpo", Vector3.zero, 0.2f, 0.12f, 1.4f, Piezas.Acero, new Vector3(90f, 0f, 0f));
            Piezas.Bola(t, "Llama", new Vector3(0f, 0f, -0.9f), 0.32f, Piezas.Luz("fuego", new Color(1f, 0.55f, 0.1f), 3f));
            var b = new Blanco { Tipo = "cohete", T = t, Radio = 1f, Vida = 3f, Persistente = true, Proyectil = true };
            b.Mover = MoverCohete;
            return b;
        }

        // Cohete al helicoptero: apunta a donde estaba al salir (V); hay que moverse o reventarlo. P: edad de vuelo; Q: humo.
        void Cohete(Vector3 desde)
        {
            var b = Tomar("cohete");
            b.P = b.Q = 0f; b.V = Esquiva;
            b.T.SetPositionAndRotation(desde, Quaternion.identity);
            Sumar(b);
            Hud.Cartel("¡COHETE!", 1.2f);
        }

        void MoverCohete(Blanco yo, float dt)
        {
            var t = yo.T;
            Vector2 apuntado = yo.V;
            yo.P += dt; yo.Q -= dt;
            // Relativo al helicoptero, que avanza mientras el cohete viaja.
            Vector3 destino = PosicionDelArtillero(apuntado);
            t.position = Vector3.MoveTowards(t.position, destino, Vector3.Distance(t.position, destino) * dt / Mathf.Max(0.05f, VueloDelCohete - yo.P));
            if ((destino - t.position).sqrMagnitude > 0.1f) t.rotation = Quaternion.LookRotation(destino - t.position);
            if (yo.Q <= 0f) { yo.Q = 0.07f; Particula(t.position, 0.3f, 1.2f, 0.7f, Vector3.up * 0.5f, Piezas.Mat("estela", 0.75f, 0.74f, 0.72f)); }
            if (yo.P < VueloDelCohete - 0.15f) return;
            if (Vector2.Distance(Esquiva, apuntado) < UmbralDeEsquiva) Herir(34f);
            else Hud.Cartel("¡ESQUIVADO!", 0.8f);
            Explosion(t.position + Vector3.left * 3f, 1.6f);
            Retirar(yo);
        }

        readonly float[] vientos = new float[8];
        float Velocidad => 11f + vientos[Mathf.Clamp((int)(Avance / 450f), 0, vientos.Length - 1)];

        Vector3 PosicionDelArtillero(Vector2 corrido) => new Vector3(Centro(Avance) + 40f, 27f + corrido.y, Avance - 4f + corrido.x);

        protected override void Conducir(float dt)
        {
            // En la puerta que mira a -X, la derecha es +Z. El jugador solo pide la esquiva: sin pedido, Kes vuelve a su puesto.
            corrimiento = control.Lado != 0f ? Mathf.Clamp(corrimiento + control.Lado * 8f * dt, -10f, 10f) : Mathf.MoveTowards(corrimiento, 0f, 2.5f * dt);
            subida = control.Marcha != 0f ? Mathf.Clamp(subida + control.Marcha * 7f * dt, -7f, 7f) : Mathf.MoveTowards(subida, 0f, 2f * dt);
            Lateral = corrimiento;
            Avance += Velocidad * dt;
            SeguirTren(dt);
            MoverTrenDeCarga(dt);
            Colocar(dt);
        }

        void Colocar(float dt)
        {
            for (int i = 0; i < camiones.Length; i++)
            {
                float z = Avance + 12f - i * 11f;
                camiones[i].SetPositionAndRotation(Punto(z, 1.6f), Quaternion.LookRotation(Punto(z + 3f, 1.6f) - Punto(z, 1.6f)));
                if (convoy < 45f && dt > 0f && (int)(Tiempo * 10f + i * 3f) % 4 == 0) Particula(camiones[i].position + Vector3.up * 2.5f, 0.6f, 2.4f, 1.1f, Vector3.up * 3f, Piezas.Mat("humo", 0.16f, 0.15f, 0.14f));
            }
            var p = PosicionDelArtillero(Esquiva);
            heli.SetPositionAndRotation(p + Vector3.down * 1.75f, Quaternion.Euler(Mathf.Sin(Tiempo * 1.3f) * 0.8f, 0f, control.Lado * 1.5f));
            rotor.Rotate(0f, 900f * dt, 0f, Space.Self);
            SP.Vfx.VfxModos.LavadoDeRotor(p);
        }

        protected override void PonerCamara(float dt)
        {
            var q = Quaternion.Euler(-elevacion, RumboBase + rumbo, 0f);
            Vector3 cabeza = PosicionDelArtillero(Esquiva) + new Vector3(-0.3f, 0f, 0f);   // asomado: el tubo no toca el piso
            Camara.transform.SetPositionAndRotation(cabeza, q);
            Camara.fieldOfView = 62f;
            arma.SetPositionAndRotation(cabeza + q * new Vector3(0.22f, -0.38f, 0.75f), q);
        }

        protected override Vector3 DestinoDelTiro(Blanco b, bool pega) =>
            b.AlEscoltado ? camiones[(int)b.Edad % camiones.Length].position + Vector3.up * 2f : base.DestinoDelTiro(b, pega);

        protected override void AlPasarPunto() => convoy = Mathf.Min(100f, convoy + 30f);   // los mecanicos del puesto remiendan los camiones

        protected override void HerirEscoltado(float dano)
        {
            if (Fase != FaseDeSecuencia.Jugando) return;
            convoy = Mathf.Max(0f, convoy - dano * 0.7f);
            Chispa(camiones[azar.Next(camiones.Length)].position + Vector3.up * 2.2f, 1.6f);
        }

        protected override bool Perdio(out string motivo)
        {
            if (convoy <= 0f) { motivo = "Perdimos el convoy"; return true; }
            motivo = "Derribaron el helicóptero";
            return Vida <= 0f;
        }

        protected override void AlVolver()
        {
            convoy = 100f; camionetas = 0; corrimiento = subida = 0f;
            Locomotora = null; Rival = null; TrenDetenido = TrenLlego = false; vagones.Clear(); control = default;
            GuardarTrenDeCarga(); motosSueltas = 0;
            Colocar(0f);
        }

        // Las pruebas y las capturas piden un encuentro suelto sin esperar a que lo traiga la semilla.
        public void Traer(string que)
        {
            switch (que)
            {
                case "tren de carga": SacarTrenDeCarga(); break;
                case "motos": Motos(3, -14f); break;
                case "camion bomba": CamionBomba(); break;
                case "drones": Drones(2, false); break;
                case "suicida": Drones(1, true); break;
            }
        }

        protected override void AnimarPlano(bool final, int indice, float k, float dt)
        {
            float z = final ? Meta + 30f + Mathf.Lerp(indice == 0 ? 0f : 45f, indice == 0 ? 45f : 68f, k) : -10f + (indice + k) * 4f;
            for (int i = 0; i < camiones.Length; i++)
            {
                float zi = z + 12f - i * 11f;
                camiones[i].SetPositionAndRotation(Punto(zi, final ? 0f : 1.6f), Quaternion.LookRotation(Punto(zi + 3f, 0f) - Punto(zi, 0f)));
            }
            var origen = final ? Punto(Meta + 30f, 0f) : Punto(0f, 0f);
            Vector3 p = final ? origen + new Vector3(24f - (indice + k) * 3f, 24f + (indice + k) * 4f, (indice + k) * 26f) : new Vector3(Centro(0f) + 40f, 25.3f, -4f);
            heli.SetPositionAndRotation(p, Quaternion.identity);
            arma.SetPositionAndRotation(p + new Vector3(0f, 1.35f, 0.7f), Quaternion.Euler(20f, -90f, 0f));
            rotor.Rotate(0f, 900f * Mathf.Max(dt, 0.01f), 0f, Space.Self);
        }

        public override void Pilotar(ref Control c)
        {
            Apuntar(ref c, 150f);
            // Ante un cohete, se corre hacia el lado con mas lugar.
            bool cohete = false;
            foreach (var b in Blancos) if (b.Vivo && (b.Proyectil && b.Edad >= Piloto.Reaccion && Visto(b.Cadencia + Bajas) || Advertido(b) && !b.AlEscoltado)) cohete = true;
            if (!cohete) return;
            c.Lado = corrimiento > 0f ? -1f : 1f;
            c.Marcha = subida > 0f ? -1f : 1f;
        }
    }
}
