using UnityEngine;

namespace SP.Ambiente
{
    // Nivel 2, "Ojo del temporal": un caserio bajo un huracan con un tornado suelto. Juntar cinco bidones, encender el generador,
    // aguantar hasta que llegue el helicoptero aliado y subir.
    public sealed class NivelTemporal : NivelAmbiente
    {
        public const float SegundosDeEspera = 75f;
        public Huracan Huracan { get; private set; }
        public Tornado Tornado { get; private set; }
        public HelicopteroDeAtaque Aliado { get; private set; }
        public int Bidones { get; private set; }
        public bool Encendido { get; private set; }
        public float Aguante { get; private set; }
        readonly Interaccion[] bidones = new Interaccion[5];
        Interaccion generador;
        Vector3 pista = new Vector3(0f, 0f, 90f);

        protected override Vector3 Inicio => new Vector3(0f, 0.1f, 2f);

        protected override void MostrarPrimerosPasos() => SP.Tutorial.Modos.ModoTemporal.Iniciar(this);
        // sub06: cada texto con numero se arma una sola vez.
        static readonly System.Collections.Generic.Dictionary<int, string> objetivos = new System.Collections.Generic.Dictionary<int, string>();
        static string Guardado(int cual, int n)
        {
            if (!objetivos.TryGetValue(cual * 1000 + n, out var s))
                objetivos[cual * 1000 + n] = s = cual == 0 ? $"Juntá combustible ({n}/5) · las paredes te cubren de las ráfagas" : $"Aguantá: el helicóptero aliado te cubre ({n} s)";
            return s;
        }

        public override string TextoDelObjetivo()
        {
            if (Bidones < 5) return Guardado(0, Bidones);
            if (!Encendido) return Generador;
            if (Aguante < SegundosDeEspera) return Guardado(1, Mathf.CeilToInt(SegundosDeEspera - Aguante));
            return Subir;
        }

        const string Generador = "Encendé el generador de la baliza, al norte", Subir = "¡Subí! Llegá al helicóptero";

        void PrepararTextos()
        {
            HudAmbiente.PrepararTexto(Generador); HudAmbiente.PrepararTexto(Subir);
            for (int n = 0; n < 5; n++) HudAmbiente.PrepararTexto(Guardado(0, n));
            for (int n = 0; n <= Mathf.CeilToInt(SegundosDeEspera); n++) HudAmbiente.PrepararTexto(Guardado(1, n));
        }

        protected override void Construir()
        {
            PrepararTextos();
            Ambiente(new Color(0.27f, 0.31f, 0.36f), new Color(0.46f, 0.5f, 0.56f), 0.75f, new Color(0.8f, 0.85f, 0.95f), 50f, 0.017f);
            var suelo = KitDeAmbiente.Solido("barro", new Color(0.2f, 0.19f, 0.15f), 0.55f);
            var muro = KitDeAmbiente.Solido("pared", new Color(0.55f, 0.5f, 0.42f));
            var techo = KitDeAmbiente.Solido("techo", new Color(0.4f, 0.13f, 0.08f));
            var cerco = KitDeAmbiente.Solido("piedra", new Color(0.3f, 0.3f, 0.31f));
            var copa = KitDeAmbiente.Solido("copa", new Color(0.12f, 0.24f, 0.12f));
            var tronco = KitDeAmbiente.Solido("tronco", new Color(0.22f, 0.14f, 0.08f));
            Bloque(new Vector3(0f, -0.5f, 48f), new Vector3(220f, 1f, 200f), suelo);
            for (int s = -1; s <= 1; s += 2) Bloque(new Vector3(36f * s, 1f, 48f), new Vector3(1f, 2f, 105f), cerco);
            Bloque(new Vector3(0f, 1f, -4.5f), new Vector3(73f, 2f, 1f), cerco);
            Bloque(new Vector3(0f, 1f, 100.5f), new Vector3(73f, 2f, 1f), cerco);
            // Casas rotas y tapias: cortan el viento del oeste.
            Vector3[] casas = { new Vector3(-13, 0, 16), new Vector3(14, 0, 24), new Vector3(-24, 0, 42), new Vector3(12, 0, 57), new Vector3(-10, 0, 76), new Vector3(25, 0, 74) };
            foreach (var c in casas)
            {
                Bloque(c + new Vector3(-3f, 1.6f, 0f), new Vector3(0.5f, 3.2f, 6f), muro);
                Bloque(c + new Vector3(0f, 1.6f, 3f), new Vector3(5.5f, 3.2f, 0.5f), muro);
                Bloque(c + new Vector3(3f, 0.8f, 1.5f), new Vector3(0.5f, 1.6f, 2.5f), muro);
                Bloque(c + new Vector3(-1.5f, 3.6f, 0f), new Vector3(3.6f, 0.2f, 6.4f), techo, 0f, false);
            }
            // Sotanos marcados: adentro no entran ni el tornado ni el huracan.
            var marca = KitDeAmbiente.Solido("resguardo", new Color(0.1f, 0.35f, 0.8f), 0.5f, 0f, new Color(0.1f, 0.4f, 1.2f));
            foreach (var c in new[] { casas[0], casas[3], casas[4] })
            {
                Resguardo.Crear(escenario, c + new Vector3(0f, 1.5f, 0.5f), new Vector3(5.5f, 3f, 5f));
                Bloque(c + new Vector3(0f, 0.04f, 0.5f), new Vector3(2.4f, 0.04f, 2.4f), marca, 45f, false);
            }
            Vector3[] tapias = { new Vector3(3, 0, 10), new Vector3(-3, 0, 30), new Vector3(3, 0, 44), new Vector3(-3, 0, 58), new Vector3(3, 0, 70), new Vector3(-6, 0, 90), new Vector3(8, 0, 88) };
            foreach (var t in tapias) Bloque(t + new Vector3(0f, 1.1f, 0f), new Vector3(0.6f, 2.2f, 3.5f), cerco);
            var azar = new System.Random(21);
            var arboles = new GameObject("Arboles").transform; arboles.SetParent(escenario, false);
            for (int i = 0; i < 46; i++)
            {
                float lado = i % 2 == 0 ? -1f : 1f;
                var p = new Vector3(lado * (39f + (float)azar.NextDouble() * 18f), 0f, (float)azar.NextDouble() * 110f - 5f);
                float alto = 3f + (float)azar.NextDouble() * 3f;
                KitDeAmbiente.Caja(arboles, "Tronco", p + Vector3.up * (alto * 0.5f), new Vector3(0.45f, alto, 0.45f), tronco, false, new Vector3(0f, 0f, -12f));
                SP.Enemigos.KitDeEnemigo.Pieza(arboles, "Copa", SP.Enemigos.MallaProcedural.TroncoDeCono(1.8f, 0.2f, 3f, 8), copa, p + new Vector3(alto * 0.2f, alto, 0f), new Vector3(0f, 0f, -18f));
            }
            KitDeAmbiente.Combinar(arboles);
            foreach (var p in new[] { new Vector3(4, 0, 4), new Vector3(-6, 0, 48), new Vector3(6, 0, 80) }) Farol(p);
            Bloque(pista + Vector3.up * 0.03f, new Vector3(9f, 0.06f, 9f), KitDeAmbiente.Solido("pista", new Color(0.3f, 0.3f, 0.32f)), 0f, false);
            var senal = KitDeAmbiente.Solido("salida", new Color(0.1f, 0.6f, 0.3f), 0.5f, 0f, new Color(0.1f, 1.4f, 0.5f));
            for (int i = 0; i < 4; i++) MarcasDeLlegada.Add(Bloque(pista + Quaternion.Euler(0f, 90f * i, 0f) * new Vector3(0f, 0.08f, 4.3f), new Vector3(8.6f, 0.08f, 0.25f), senal, 90f * i, false));

            Huracan = Poner<Huracan>("Huracan", Vector3.zero, h =>
            {
                h.Agua = true; h.Direccion = Vector3.right; h.Centro = new Vector3(0f, 2f, 48f); h.Tamano = new Vector3(110f, 30f, 130f);
            });
            Tornado = Poner<Tornado>("Tornado", new Vector3(-26f, 0f, 36f), t =>
            {
                t.Recorrido = new[] { new Vector3(16f, 0f, 36f), new Vector3(20f, 0f, 66f), new Vector3(-20f, 0f, 62f), new Vector3(-26f, 0f, 36f) };
                t.Velocidad = 2.6f; t.Radio = 13f;
            });
            bidones[0] = Bidon(new Vector3(-14f, 0f, 16f));
            bidones[1] = Bidon(new Vector3(13f, 0f, 41f));
            bidones[2] = Bidon(new Vector3(-12f, 0f, 68f));
            bidones[3] = Bidon(new Vector3(24f, 0f, 68f));
            bidones[4] = Bidon(new Vector3(-24f, 0f, 34f));
            generador = Usable("encender el generador", new Vector3(0f, 0f, 80f), 3f, Encender);
            generador.Disponible = () => Bidones >= 5;
            Enemigo(14, 25); Enemigo(-22, 43); Enemigo(12, 58); Enemigo(-10, 77);
        }

        Interaccion Bidon(Vector3 donde)
        {
            var rojo = KitDeAmbiente.Solido("bidon", new Color(0.75f, 0.08f, 0.05f), 0.5f, 0.2f, new Color(0.5f, 0.03f, 0f));
            var g = KitDeAmbiente.Caja(escenario, "Bidon", donde + new Vector3(0f, 0.4f, 0.6f), new Vector3(0.6f, 0.8f, 0.35f), rojo, false);
            KitDeAmbiente.Caja(g.transform, "Asa", new Vector3(0f, 0.48f, 0f), new Vector3(0.3f, 0.12f, 0.1f), rojo, false);
            var i = new Interaccion { Texto = "cargar el bidón", Donde = donde, Segundos = 1.2f };
            i.Al = () => { Bidones++; g.SetActive(false); };
            Interacciones.Add(i);
            return i;
        }

        void Encender()
        {
            Encendido = true;
            Aliado = Poner<HelicopteroDeAtaque>("HelicopteroAliado", new Vector3(0f, 18f, 90f), h =>
            {
                h.Equipo = Bando.Aliado; h.Ancla = pista; h.Altura = 14f; h.RadioDeOrbita = 16f;
                h.DanoPorTiro = 14; h.EntreRafagas = 1.6f; h.Dispersion = 0.6f; h.Blindado = true;
            });
            Aliado.transform.position = new Vector3(-70f, 30f, 120f);   // llega desde lejos
            Enemigo(-24, 90); Enemigo(24, 88); Enemigo(-20, 68); Enemigo(22, 60);
            // El tornado se va hacia el sur, lejos de la pista.
            Tornado.Recorrido = new[] { new Vector3(-20f, 0f, 30f), new Vector3(22f, 0f, 45f) };
        }

        protected override void AvanzarNivel(float dt)
        {
            if (!Encendido) return;
            Aguante += dt;
            if (Aguante < SegundosDeEspera) return;
            Aliado.Aterrizando = true;
            var d = Jugador.transform.position - pista; d.y = 0f;
            if (d.magnitude < 4f && Aliado.transform.position.y < 3f) Ganar();
        }

        public override Vector3 Destino(out bool esperar, out bool usar)
        {
            esperar = usar = false;
            var p = Jugador.transform.position;
            var lejos = p - Tornado.transform.position; lejos.y = 0f;
            if (lejos.magnitude < Tornado.Radio * 0.8f)
            {
                var huida = p + lejos.normalized * 8f;
                huida.x = Mathf.Clamp(huida.x, -33f, 33f); huida.z = Mathf.Clamp(huida.z, -2f, 97f);
                return huida;
            }
            Interaccion meta = null;
            foreach (var b in bidones) if (!b.Hecha) { meta = b; break; }
            if (meta == null && !Encendido) meta = generador;
            if (meta != null)
            {
                var d = meta.Donde - p; d.y = 0f;
                if (d.magnitude < meta.Radio - 0.2f) { usar = true; return d.magnitude > 1f ? meta.Donde : p; }
                return Rodear(p, meta.Donde);
            }
            if (Aguante < SegundosDeEspera) return Rodear(p, new Vector3(-4f, 0f, 90f));
            return Rodear(p, pista);
        }

        // Ruta del bot entre casas y tapias: si no hay linea recta, baja por un campo de distancias sobre una grilla de 1 m.
        const int AnchoDeRuta = 69, LargoDeRuta = 102, OesteDeRuta = -34, SurDeRuta = -3;
        bool[] tapado;
        int[] campo, cola;
        int destinoDelCampo = -1;
        static readonly Collider[] vecinos = new Collider[16];
        static readonly RaycastHit[] enElCamino = new RaycastHit[16];

        static int Celda(Vector3 p) => Mathf.Clamp(Mathf.RoundToInt(p.x) - OesteDeRuta, 0, AnchoDeRuta - 1)
            + Mathf.Clamp(Mathf.RoundToInt(p.z) - SurDeRuta, 0, LargoDeRuta - 1) * AnchoDeRuta;
        static Vector3 PuntoDe(int c) => new Vector3(c % AnchoDeRuta + OesteDeRuta, 0f, c / AnchoDeRuta + SurDeRuta);

        static bool Libre(Vector3 desde, Vector3 hasta)
        {
            var d = hasta - desde; d.y = 0f;
            float largo = d.magnitude;
            if (largo < 0.1f) return true;
            int n = Physics.SphereCastNonAlloc(new Vector3(desde.x, 1f, desde.z), 0.4f, d / largo, enElCamino, largo, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++) if (enElCamino[i].collider.GetComponentInParent<SP.Combat.Health>() == null) return false;
            return true;
        }

        Vector3 Rodear(Vector3 p, Vector3 meta)
        {
            if (Libre(p, meta)) return meta;
            if (tapado == null)
            {
                tapado = new bool[AnchoDeRuta * LargoDeRuta]; campo = new int[tapado.Length]; cola = new int[tapado.Length];
                for (int c = 0; c < tapado.Length; c++)
                {
                    int n = Physics.OverlapSphereNonAlloc(PuntoDe(c) + Vector3.up, 0.45f, vecinos, ~0, QueryTriggerInteraction.Ignore);
                    for (int i = 0; i < n; i++) if (vecinos[i].GetComponentInParent<SP.Combat.Health>() == null) { tapado[c] = true; break; }
                }
            }
            int fin = Celda(meta);
            if (fin != destinoDelCampo)
            {
                destinoDelCampo = fin;
                for (int c = 0; c < campo.Length; c++) campo[c] = int.MaxValue;
                campo[fin] = 0; cola[0] = fin;
                for (int a = 0, b = 1; a < b; a++)
                    for (int k = 0; k < 4; k++)
                    {
                        int v = Vecino(cola[a], k);
                        if (v >= 0 && !tapado[v] && campo[v] == int.MaxValue) { campo[v] = campo[cola[a]] + 1; cola[b++] = v; }
                    }
            }
            // Se apunta a la celda mas adelantada del camino que todavia se ve en linea recta.
            int aqui = Celda(p);
            var punto = meta;
            for (int paso = 0; paso < 8 && aqui != fin; paso++)
            {
                int mejor = -1;
                for (int k = 0; k < 4; k++)
                {
                    int v = Vecino(aqui, k);
                    if (v >= 0 && campo[v] != int.MaxValue && (mejor < 0 || campo[v] < campo[mejor])) mejor = v;
                }
                if (mejor < 0 || (paso > 0 && !Libre(p, PuntoDe(mejor)))) break;
                aqui = mejor; punto = PuntoDe(aqui);
            }
            return punto;
        }

        static int Vecino(int c, int k)
        {
            int x = c % AnchoDeRuta, z = c / AnchoDeRuta;
            if (k == 0) return x > 0 ? c - 1 : -1;
            if (k == 1) return x < AnchoDeRuta - 1 ? c + 1 : -1;
            if (k == 2) return z > 0 ? c - AnchoDeRuta : -1;
            return z < LargoDeRuta - 1 ? c + AnchoDeRuta : -1;
        }
    }
}
