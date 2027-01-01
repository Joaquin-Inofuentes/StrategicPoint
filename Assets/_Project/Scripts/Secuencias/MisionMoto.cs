using SP.UI;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using SP.Ambiente;
using SP.Enemigos;

namespace SP.Secuencias
{
    // Moto por el bosque: esquivar troncos y piedras (o saltarlos), y bajar a los tiradores y motoqueros del camino.
    public sealed class MisionMoto : Secuencia
    {
        protected override void MostrarPrimerosPasos() => SP.Tutorial.Modos.ModoMoto.Iniciar(this);
        public override string Id => "moto";
        public override string Titulo => "SENDERO QUEMADO";
        public override string Objetivo => "Llevá el parte al puente antes de que lo corten";
        public override float Meta => 7500f;   // a fondo (30 m/s) son mas de 4 minutos
        static readonly float[] puntosDeControl = { 1000f, 2000f, 3000f, 4000f, 5000f, 6000f, 7000f };   // sub06: era un arreglo nuevo en cada consulta
        public override float[] PuntosDeControl => puntosDeControl;
        protected override string Motor => "moto";
        public override Transform VehiculoPropio => moto;
        public override string Momento
        {
            get
            {
                if (Tornado != null && Tornado.transform.position.z - Avance > 25f && Tornado.transform.position.z - Avance < 55f) return "tornado";
                foreach (var r in Rampas) if (r.Usada && Avance - r.Z > 2f && Avance - r.Z < 8f) return "rampa";
                return EnElVado && Avance - Vados[0].Desde > 10f && Avance < Vados[0].Hasta ? "vado" : null;
            }
        }
        public override string Marcador => $"{velocidad * 3.6f:0}" + SP.Tutorial.TextosTactiles.De(" km/h  ·  [A/D] girar  [W/S] acelerar  [ESPACIO] saltar");
        public override void EscribirMarcador(System.Text.StringBuilder sb) => sb.Num(Mathf.RoundToInt(velocidad * 3.6f)).Append(SP.Tutorial.TextosTactiles.De(" km/h  ·  [A/D] girar  [W/S] acelerar  [ESPACIO] saltar"));
        protected override Vector2 LimiteDeElevacion => new Vector2(-30f, 20f);
        protected override float UmbralDeEsquiva => 1.4f;

        const float MedioCamino = 5f;
        // Por debajo de esta velocidad (frenando) un choque solo frena; por encima, dana mas cuanto mas rapido se va.
        public const float VelocidadSinDano = 18f;

        public sealed class Obstaculo { public float Z, X, Ancho, Alto; public bool Saltable, Tocado; }
        public readonly List<Obstaculo> Obstaculos = new List<Obstaculo>();

        // Situaciones del recorrido: rampas para saltar un camion cruzado (un salto comun no alcanza), vados que frenan y tornados
        // que cruzan el sendero (el componente de ambiente, movido a mano por la mision).
        public sealed class Rampa { public float Z, X; public bool Usada; }
        public sealed class Vado { public float Desde, Hasta; }
        public readonly List<Rampa> Rampas = new List<Rampa>();
        public readonly List<Vado> Vados = new List<Vado>();
        public static readonly float[] ZonasDeRampa = { 1500f, 3500f, 5300f, 6900f }, ZonasDeVado = { 800f, 2200f, 4300f, 6400f }, ZonasDeTornado = { 2650f, 4750f, 5900f };
        public const float AltoDelCamion = 1.8f, LargoDelVado = 36f, VelocidadEnElVado = 15f;
        public Tornado Tornado { get; private set; }
        public bool EnElVado { get; private set; }
        int tornadoSiguiente;
        float golpeDeTornado, salpicadura;

        Transform moto, delantera, trasera;
        float velocidad = 22f, altura, subida, polvo;

        public static float Centro(float z) => 14f * Mathf.Sin(z / 130f) + 6f * Mathf.Sin(z / 57f);

        Vector3 Punto(float z, float lat, float y = 0f) => new Vector3(Centro(z) + lat, y, z);

        protected override Vector3 OrigenDePlano => moto.position;
        protected override Vector3 Boca => moto.TransformPoint(new Vector3(0.3f, 1.25f, 0.8f));

        float Azar(float a, float b) => a + (float)azar.NextDouble() * (b - a);

        protected override void ArmarMundo()
        {
            RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.52f, 0.52f, 0.55f);
            RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = new Color(0.62f, 0.55f, 0.44f);
            RenderSettings.fogStartDistance = 35f; RenderSettings.fogEndDistance = 170f;
            var sol = new GameObject("Sol").AddComponent<Light>();
            sol.transform.SetParent(mundo, false);
            sol.type = LightType.Directional; sol.intensity = 1.35f; sol.color = new Color(1f, 0.83f, 0.6f); sol.shadows = LightShadows.Soft;
            sol.transform.rotation = Quaternion.Euler(32f, -55f, 0f);

            float fin = Meta + 250f;
            Piezas.Cinta(mundo, "Suelo", Centro, -60f, fin, -90f, -0.02f, 90f, -0.02f, Piezas.Pasto);
            Piezas.Cinta(mundo, "Camino", Centro, -60f, fin, -MedioCamino - 0.6f, 0.01f, MedioCamino + 0.6f, 0.01f, Piezas.Tierra, 4f);
            for (int s = -1; s <= 1; s += 2) Piezas.Cinta(mundo, "Huella", Centro, -60f, fin, s * 1.6f - 0.25f, 0.025f, s * 1.6f + 0.25f, 0.025f, Piezas.Mat("huella", 0.27f, 0.20f, 0.13f), 4f);

            var bosque = new Piezas.Sembrador();
            for (float z = -50f; z < fin; z += 3.4f)
                for (int s = -1; s <= 1; s += 2)
                {
                    bosque.Pino(Punto(z + Azar(-1.5f, 1.5f), s * Azar(7.5f, 11f)), Azar(6f, 11f), azar);
                    bosque.Pino(Punto(z + Azar(-1.5f, 1.5f), s * Azar(13f, 27f)), Azar(8f, 15f), azar);
                    if (azar.Next(3) == 0) bosque.Pino(Punto(z, s * Azar(28f, 48f)), Azar(10f, 17f), azar);
                    if (azar.Next(4) == 0) bosque.Piedra(Punto(z, s * Azar(5.8f, 7.5f), 0.1f), Azar(0.3f, 0.8f), azar);
                }
            bosque.Cerrar(mundo);

            // Obstaculos: piedras y barriles (esquivar) y troncos cruzados (saltar). Siempre queda un paso libre.
            for (float z = 130f; z < Meta - 90f; z += Azar(34f, 48f))
            {
                int tipo = azar.Next(4);
                if (Ocupado(z)) continue;
                var t = Piezas.Nodo(mundo, "Obstaculo", Punto(z, 0f));
                if (tipo == 0)
                {
                    Piezas.Cono(t, "Tronco", new Vector3(0f, 0.4f, 0f), 0.42f, 0.36f, MedioCamino * 2f + 1f, Piezas.Tronco, new Vector3(0f, 0f, 90f));
                    for (int k = -4; k <= 4; k += 2) Piezas.Caja(t, "Marca", new Vector3(k, 0.82f, 0f), new Vector3(0.5f, 0.06f, 0.2f), Piezas.Naranja);
                    Obstaculos.Add(new Obstaculo { Z = z, X = 0f, Ancho = MedioCamino + 1f, Saltable = true });
                    continue;
                }
                float x = (azar.Next(3) - 1) * 3.2f;
                t.position = Punto(z, x);
                if (tipo == 1)
                    for (int k = 0; k < 3; k++) Piezas.Bola(t, "Roca", new Vector3(Azar(-0.6f, 0.6f), 0.4f, Azar(-0.4f, 0.4f)), Azar(0.55f, 0.85f), Piezas.Roca);
                else
                    for (int k = -1; k <= 1; k++)
                    {
                        Piezas.Cono(t, "Barril", new Vector3(k * 0.85f, 0.6f, 0f), 0.4f, 0.4f, 1.2f, Piezas.Rojo, null, 10);
                        Piezas.Cono(t, "Aro", new Vector3(k * 0.85f, 0.8f, 0f), 0.43f, 0.43f, 0.14f, Piezas.Blanco, null, 10);
                    }
                Obstaculos.Add(new Obstaculo { Z = z, X = x, Ancho = 1.6f });
            }

            ArmarRampasYVados();

            // Arcos de los puntos de control y el puente del final.
            foreach (var p in PuntosDeControl) Arco(p, Piezas.Luz("control", new Color(1f, 0.75f, 0.2f), 1.5f));
            Arco(Meta, Piezas.Luz("meta", new Color(0.3f, 0.9f, 1f), 1.5f));
            var puente = Piezas.Nodo(mundo, "Puente", Punto(Meta + 40f, 0f));
            for (int s = -1; s <= 1; s += 2)
            {
                for (int k = 0; k < 8; k++) Piezas.Caja(puente, "Poste", new Vector3(s * 5.6f, 1f, k * 5f), new Vector3(0.45f, 2.2f, 0.45f), Piezas.Madera);
                Piezas.Caja(puente, "Baranda", new Vector3(s * 5.6f, 2.1f, 17.5f), new Vector3(0.3f, 0.3f, 36f), Piezas.Madera);
            }
            Piezas.Caja(puente, "Puesto", new Vector3(-9f, 1.6f, 34f), new Vector3(4f, 3.2f, 4f), Piezas.Oliva);
            Piezas.Persona(puente, Piezas.Azul, false, new Vector3(-3.5f, 0f, 30f)).localRotation = Quaternion.Euler(0f, 180f, 0f);
            Piezas.Persona(puente, Piezas.Azul, false, new Vector3(3.8f, 0f, 33f)).localRotation = Quaternion.Euler(0f, 195f, 0f);

            moto = Piezas.Moto(raiz, Piezas.Azul, Piezas.Oliva, out delantera, out trasera);

            Intro = new[]
            {
                new Plano(4.5f, new Vector3(9f, 6f, 16f), new Vector3(5f, 2.4f, 9f), new Vector3(0f, 1f, 0f), new Vector3(0f, 1f, 0f), "CMTE. ALDANA", "Cortaron la radio en todo el valle. El parte sale en moto o no sale."),
                new Plano(4f, new Vector3(2.6f, 1.6f, 2.8f), new Vector3(1.8f, 1.5f, 1.2f), new Vector3(0f, 1.2f, 0f), new Vector3(0f, 1.3f, 0f), "SGTO. VEGA", "Sendero quemado, entonces. Si me ven, no freno."),
                new Plano(4f, new Vector3(0.8f, 4.5f, -10f), new Vector3(0f, 2.6f, -5f), new Vector3(0f, 1f, 6f), new Vector3(0f, 1.4f, 14f), "CMTE. ALDANA", "Tiradores entre los pinos. Luz roja: ya te apuntaron, cambiá de línea."),
            };
            Final = new[]
            {
                new Plano(4f, new Vector3(3.8f, 2.8f, 13f), new Vector3(3f, 1.8f, 8f), new Vector3(0f, 1f, 0f), new Vector3(0f, 1.1f, 1f), "TADEO RIOS", "¡Es Vega! ¡Abran paso, abran paso!"),
                new Plano(5f, new Vector3(-4f, 1.8f, 7f), new Vector3(-2.5f, 1.7f, 4.5f), new Vector3(0f, 1.2f, 0f), new Vector3(0f, 1.3f, 0f), "SGTO. VEGA", "Parte entregado. Díganles que el valle todavía es nuestro."),
            };
        }

        static bool Ocupado(float z)
        {
            foreach (var p in ZonasDeRampa) if (z > p - 45f && z < p + 55f) return true;
            foreach (var p in ZonasDeVado) if (z > p - 30f && z < p + LargoDelVado + 20f) return true;
            foreach (var p in ZonasDeTornado) if (Mathf.Abs(z - p) < 35f) return true;
            return false;
        }

        void ArmarRampasYVados()
        {
            foreach (var zona in ZonasDeRampa)
            {
                float x = (azar.Next(3) - 1) * 2.6f;
                var r = new Rampa { Z = zona, X = x };
                Rampas.Add(r);
                var t = Piezas.Nodo(mundo, "Rampa", Punto(zona, x));
                Piezas.Caja(t, "Tabla", new Vector3(0f, 0.45f, 0f), new Vector3(2.8f, 0.16f, 4.2f), Piezas.Madera, new Vector3(-13f, 0f, 0f));
                for (int s = -1; s <= 1; s += 2) Piezas.Caja(t, "Borde", new Vector3(s * 1.4f, 0.55f, 0f), new Vector3(0.14f, 0.14f, 4.2f), Piezas.Naranja, new Vector3(-13f, 0f, 0f));
                var c = Piezas.Camion(mundo, Piezas.Oliva, true);
                c.name = "CamionCruzado";
                c.SetPositionAndRotation(Punto(zona + 9f, 0f), Quaternion.Euler(0f, 90f, 0f));
                c.localScale = new Vector3(1f, 0.62f, 1.8f);
                Obstaculos.Add(new Obstaculo { Z = zona + 9f, X = 0f, Ancho = MedioCamino + 1f, Alto = AltoDelCamion });
            }
            foreach (var zona in ZonasDeVado)
            {
                Vados.Add(new Vado { Desde = zona, Hasta = zona + LargoDelVado });
                Piezas.Cinta(mundo, "Vado", Centro, zona, zona + LargoDelVado, -26f, 0.035f, 26f, 0.035f, Piezas.Agua, 4f);
                for (int s = -1; s <= 1; s += 2)
                    foreach (var z in new[] { zona, zona + LargoDelVado })
                        Piezas.Caja(mundo, "Estaca", Punto(z, s * (MedioCamino + 0.5f), 0.7f), new Vector3(0.2f, 1.4f, 0.2f), Piezas.Naranja);
            }
        }

        // El tornado aparece a un costado del sendero y lo cruza justo cuando llega la moto.
        void SoltarTornado(float z, int lado)
        {
            QuitarTornado();
            var go = new GameObject("TornadoDelSendero");
            go.transform.SetParent(raiz, false);
            go.transform.position = Punto(z, lado * 22f);
            Tornado = go.AddComponent<Tornado>();
            Tornado.Manual = true;
            Tornado.Recorrido = new[] { Punto(z, -lado * 45f) };
            Tornado.Asegurar();
            Hud.Cartel("¡TORNADO! CRUZÁ EL SENDERO", 3f);
        }

        void QuitarTornado()
        {
            if (Tornado == null) return;
            Peligro.Activos.Remove(Tornado);
            Piezas.Borrar(Tornado.gameObject);
            Tornado = null;
        }

        void Situaciones(float antes, float dt)
        {
            foreach (var r in Rampas)
                if (!r.Usada && r.Z >= antes - 0.6f && r.Z <= Avance && Mathf.Abs(Lateral - r.X) < 1.6f && altura <= 0.1f)
                {
                    r.Usada = true; subida = 11f; altura = Mathf.Max(altura, 0.05f);
                }
            bool enAgua = false;
            foreach (var v in Vados) if (Avance >= v.Desde && Avance <= v.Hasta) enAgua = true;
            EnElVado = enAgua && altura <= 0f;
            salpicadura -= dt;
            if (EnElVado && salpicadura <= 0f)
            {
                salpicadura = 0.06f;
                for (int s = -1; s <= 1; s += 2) Particula(Punto(Avance - 0.6f, Lateral + s * 0.5f, 0.2f), 0.25f, 0.9f, 0.4f, new Vector3(s * 3f, 2f, 0f), Piezas.Espuma);
            }

            if (tornadoSiguiente < ZonasDeTornado.Length && Avance >= ZonasDeTornado[tornadoSiguiente] - 150f)
            {
                int i = tornadoSiguiente++;
                if (Avance < ZonasDeTornado[i]) SoltarTornado(ZonasDeTornado[i], i % 2 == 0 ? -1 : 1);
            }
            if (Tornado == null) return;
            Tornado.Paso(dt);
            var p = Punto(Avance, Lateral);
            Lateral = Mathf.Clamp(Lateral + Tornado.VientoEn(p).x * 0.8f * dt, -MedioCamino, MedioCamino);
            golpeDeTornado -= dt;
            if (golpeDeTornado <= 0f && Tornado.DistanciaA(p) < 7f) { golpeDeTornado = 1.5f; Herir(12f); }
            if (Tornado.transform.position.z < Avance - 60f) QuitarTornado();
        }

        void Arco(float z, Material m)
        {
            var t = Piezas.Nodo(mundo, "Arco", Punto(z, 0f));
            for (int s = -1; s <= 1; s += 2) Piezas.Caja(t, "Pie", new Vector3(s * (MedioCamino + 0.8f), 2.2f, 0f), new Vector3(0.3f, 4.4f, 0.3f), Piezas.Acero);
            Piezas.Caja(t, "Travesano", new Vector3(0f, 4.4f, 0f), new Vector3(MedioCamino * 2f + 1.9f, 0.3f, 0.3f), m);
        }

        protected override void Programar()
        {
            Reservar("tirador", 8, NuevoTirador);
            Reservar("motoquero", 4, NuevoMotoquero);
            for (float z = 90f; z < Meta - 110f; z += 62f)
            {
                float donde = z;
                int i = Mathf.RoundToInt((z - 90f) / 62f);
                En(donde - 85f, () => Tirador(donde + 8f, i % 2 == 0 ? -1 : 1));
                if (i % 3 == 2) En(donde, () => Motoquero(i % 2 == 0 ? -2.5f : 2.5f));
                if (i % 4 == 3) En(donde - 60f, () => Tirador(donde + 25f, i % 2 == 0 ? 1 : -1));
            }
        }

        Blanco NuevoTirador()
        {
            var t = Piezas.Nodo(raiz, "Tirador");
            Piezas.Persona(t, Piezas.Rojo, false, Vector3.zero);
            Piezas.Caja(t, "Bolsas", new Vector3(0f, 0.3f, 0.6f), new Vector3(1.4f, 0.6f, 0.4f), Piezas.Arena);
            t.rotation = Quaternion.Euler(0f, 180f, 0f);
            return new Blanco { Tipo = "tirador", T = t, Centro = new Vector3(0f, 1.15f, 0f), Radio = 0.9f, Vida = 3f, Cadencia = 2.6f, Dano = 11f, Alcance = 65f };
        }

        void Tirador(float z, int lado)
        {
            var b = Tomar("tirador");
            b.T.position = Punto(z, lado * (MedioCamino + 1.1f));
            Sumar(b);
        }

        Blanco NuevoMotoquero()
        {
            var t = Piezas.Moto(raiz, Piezas.Rojo, Piezas.Negro, out _, out _);
            t.name = "Motoquero";
            var b = new Blanco { Tipo = "motoquero", T = t, Centro = new Vector3(0f, 1.1f, 0f), Radio = 1.1f, Vida = 7f, Cadencia = 2.8f, Dano = 8f, Alcance = 60f, Persistente = true };
            b.Mover = MoverMotoquero;
            return b;
        }

        // Z y X: donde va; P: su carril.
        void Motoquero(float carril)
        {
            var b = Tomar("motoquero");
            b.Z = Avance - 14f; b.X = b.P = carril;
            b.T.SetPositionAndRotation(Punto(b.Z, b.X), Quaternion.identity);
            Sumar(b);
        }

        // Se adelanta y queda delante del jugador, zigzagueando.
        void MoverMotoquero(Blanco yo, float dt)
        {
            yo.Z = Mathf.MoveTowards(yo.Z, Avance + 17f, (velocidad + 12f) * dt);
            yo.X = Mathf.MoveTowards(yo.X, yo.P + Mathf.Sin(yo.Edad * 1.4f) * 2f, 3f * dt);
            yo.T.SetPositionAndRotation(Punto(yo.Z, yo.X), Quaternion.Euler(0f, 0f, -Mathf.Cos(yo.Edad * 1.4f) * 14f));
            if (yo.Edad > 14f || Avance > Meta - 40f) { yo.X = Mathf.MoveTowards(yo.X, yo.P * 9f, 9f * dt); if (Mathf.Abs(yo.X) > 8f) Retirar(yo); }
        }

        protected override void Conducir(float dt)
        {
            float quiere = EnElVado ? VelocidadEnElVado : 23f + control.Marcha * 7f;
            velocidad = Mathf.MoveTowards(velocidad, quiere, (EnElVado ? 30f : 12f) * dt);
            Lateral = Mathf.Clamp(Lateral + control.Lado * (EnElVado ? 5f : 9f) * dt, -MedioCamino, MedioCamino);
            float antes = Avance;
            Avance += velocidad * dt;
            if (control.Saltar && altura <= 0f) subida = 7.5f;
            if (altura > 0f || subida > 0f)
            {
                altura += subida * dt; subida -= 20f * dt;
                if (altura <= 0f) { altura = 0f; subida = 0f; sacudida = 0.3f; SP.Vfx.VfxModos.Barro(Punto(Avance, Lateral, 0.1f)); }
            }
            foreach (var o in Obstaculos)
            {
                if (o.Tocado || o.Z < antes - 0.6f || o.Z > Avance + 0.6f) continue;
                if (Mathf.Abs(Lateral - o.X) > o.Ancho || (o.Saltable && altura > 0.55f) || (o.Alto > 0f && altura > o.Alto)) continue;
                o.Tocado = true;
                float exceso = velocidad - VelocidadSinDano;
                if (exceso > 0f) Herir(exceso * (o.Saltable ? 1.4f : o.Alto > 0f ? 2.5f : 1.7f));
                velocidad = Mathf.Min(velocidad, 12f);
                Explosion(Punto(o.Z, Lateral, 0.6f), 0.7f);
            }
            Situaciones(antes, dt);
            Colocar(dt);
            SP.Vfx.VfxModos.Seguir(moto, SP.Vfx.EstelaVfx.Polvo, 1.2f);
            polvo -= dt;
            if (polvo <= 0f && altura <= 0f)
            {
                polvo = 0.07f;
                Particula(Punto(Avance - 1.1f, Lateral, 0.2f), 0.2f, 0.9f, 0.45f, new Vector3(-control.Lado, 0.8f, 0f), Piezas.Mat("polvo", 0.55f, 0.45f, 0.3f));
            }
        }

        void Colocar(float dt)
        {
            float rumboPista = Mathf.Atan((Centro(Avance + 2f) - Centro(Avance - 2f)) / 4f) * Mathf.Rad2Deg;
            moto.SetPositionAndRotation(Punto(Avance, Lateral, altura), Quaternion.Euler(-subida * 2f, rumboPista + control.Lado * 8f, -control.Lado * 18f));
            delantera.Rotate(velocidad * dt * 150f, 0f, 0f, Space.Self);
            trasera.Rotate(velocidad * dt * 150f, 0f, 0f, Space.Self);
        }

        protected override void PonerCamara(float dt)
        {
            var q = Quaternion.Euler(-elevacion, rumbo, 0f);
            Vector3 eje = Punto(Avance, Lateral * 0.92f, 2.35f + (Comodidad ? 0f : altura * 0.6f));
            Camara.transform.SetPositionAndRotation(eje - q * Vector3.forward * 4.6f + Vector3.up * 0.25f, q);
            Camara.fieldOfView = Comodidad ? 68f : 68f + (velocidad - 23f) * 0.9f;
        }

        protected override void AlGanar() => QuitarTornado();
        protected override void AlLiberar() => QuitarTornado();

        protected override void AlVolver()
        {
            Lateral = 0f; altura = subida = 0f; velocidad = 20f;
            control = default;
            foreach (var o in Obstaculos) if (o.Z >= Avance) o.Tocado = false;
            foreach (var r in Rampas) if (r.Z >= Avance) r.Usada = false;
            QuitarTornado();
            tornadoSiguiente = 0;
            while (tornadoSiguiente < ZonasDeTornado.Length && ZonasDeTornado[tornadoSiguiente] - 150f < Avance) tornadoSiguiente++;
            EnElVado = false;
            Colocar(0f);
        }

        protected override void AnimarPlano(bool final, int indice, float k, float dt)
        {
            // Entrada: parada en el sendero. Salida: cruza el puente y frena junto a la guardia.
            float z = final ? Meta + Mathf.Lerp(indice == 0 ? 20f : 52f, indice == 0 ? 52f : 60f, k) : 0f;
            moto.SetPositionAndRotation(Punto(z, 0f), Quaternion.identity);
            if (final && indice == 0) { delantera.Rotate(dt * 1500f, 0f, 0f, Space.Self); trasera.Rotate(dt * 1500f, 0f, 0f, Space.Self); }
        }

        public override void Pilotar(ref Control c)
        {
            Apuntar(ref c);
            // Linea: la mas cercana que no tenga obstaculo en los proximos metros ni un disparo ya apuntado.
            float mejor = Lateral, costo = float.MaxValue;
            for (float x = -4.5f; x <= 4.5f; x += 0.9f)
            {
                float k = Mathf.Abs(x - Lateral) * 0.4f + Mathf.Abs(x) * 0.05f;
                foreach (var r in Rampas)
                    if (!r.Usada && Visto(r.Z) && r.Z > Avance && r.Z < Avance + 60f) k += Mathf.Abs(x - r.X) * 40f;
                if (Tornado != null && Tornado.DistanciaA(Punto(Avance + 15f, x)) < 9f) k += 9f - Tornado.DistanciaA(Punto(Avance + 15f, x));
                foreach (var o in Obstaculos)
                    if (!o.Saltable && o.Alto <= 0f && !o.Tocado && Visto(o.Z) && o.Z > Avance - 1f && o.Z < Avance + velocidad * 1.4f && Mathf.Abs(x - o.X) < o.Ancho + 0.5f) k += 100f;
                foreach (var b in Blancos)
                    if (Advertido(b) && Mathf.Abs(x - b.Apunte.x) < UmbralDeEsquiva + 0.2f) k += 10f;
                if (k < costo) { costo = k; mejor = x; }
            }
            c.Lado = Mathf.Clamp((mejor - Lateral) * 2f, -1f, 1f);
            foreach (var o in Obstaculos)
                if (o.Saltable && !o.Tocado && Visto(o.Z) && o.Z - Avance > 0f && o.Z - Avance < velocidad * 0.3f) c.Saltar = true;
        }
    }
}
