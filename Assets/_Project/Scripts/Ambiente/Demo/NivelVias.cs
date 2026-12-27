using UnityEngine;

namespace SP.Ambiente
{
    // Nivel 1, "Playa de maniobras": de noche, cruzar tres vias con trenes, cortar las dos balizas que blindan al helicoptero,
    // derribarlo y llegar al punto de salida.
    public sealed class NivelVias : NivelAmbiente
    {
        public static readonly float[] Vias = { 26f, 48f, 70f };
        public TrenPeligroso[] Trenes { get; private set; }
        public HelicopteroDeAtaque Heli { get; private set; }
        public int Balizas { get; private set; }
        Interaccion primera, segunda;
        Vector3 salida = new Vector3(0f, 0f, 94f);

        protected override Vector3 Inicio => new Vector3(0f, 0.1f, 4f);

        protected override void MostrarPrimerosPasos() => SP.Tutorial.Modos.ModoVias.Iniciar(this);
        public override string TextoDelObjetivo()
        {
            if (Balizas < 2) return Balizas == 0 ? "Cortá las balizas del blindaje (0/2) · cuidado con los trenes" : "Cortá las balizas del blindaje (1/2) · cuidado con los trenes";
            if (!Heli.Derribado) return "¡Sin blindaje! Derribá el helicóptero";
            return "Llegá al punto de salida, al norte";
        }

        protected override void Construir()
        {
            Ambiente(new Color(0.05f, 0.07f, 0.12f), new Color(0.44f, 0.49f, 0.64f), 1.1f, new Color(0.65f, 0.72f, 1f), 38f, 0.008f);
            var suelo = KitDeAmbiente.Solido("tierra", new Color(0.19f, 0.18f, 0.16f), 0.15f);
            var muro = KitDeAmbiente.Solido("muro", new Color(0.27f, 0.25f, 0.24f));
            var cont = new[] { KitDeAmbiente.Solido("cont_a", new Color(0.45f, 0.14f, 0.1f), 0.35f, 0.3f), KitDeAmbiente.Solido("cont_b", new Color(0.1f, 0.28f, 0.4f), 0.35f, 0.3f), KitDeAmbiente.Solido("cont_c", new Color(0.35f, 0.33f, 0.12f), 0.35f, 0.3f) };
            Bloque(new Vector3(0f, -0.5f, 50f), new Vector3(240f, 1f, 160f), suelo);
            // Cerco con huecos donde pasan las vias.
            float[] cortes = { -4f, Vias[0] - 4f, Vias[0] + 4f, Vias[1] - 4f, Vias[1] + 4f, Vias[2] - 4f, Vias[2] + 4f, 104f };
            for (int i = 0; i < cortes.Length; i += 2)
                for (int s = -1; s <= 1; s += 2)
                    Bloque(new Vector3(31f * s, 1.5f, (cortes[i] + cortes[i + 1]) * 0.5f), new Vector3(1f, 3f, cortes[i + 1] - cortes[i]), muro);
            Bloque(new Vector3(0f, 1.5f, -4.5f), new Vector3(63f, 3f, 1f), muro);
            Bloque(new Vector3(0f, 1.5f, 104.5f), new Vector3(63f, 3f, 1f), muro);
            Vector3[] pilas = { new Vector3(-12, 0, 14), new Vector3(10, 0, 17), new Vector3(-7, 0, 36), new Vector3(9, 0, 39), new Vector3(-20, 0, 58), new Vector3(8, 0, 58), new Vector3(-8, 0, 62), new Vector3(16, 0, 84), new Vector3(-14, 0, 86), new Vector3(24, 0, 12) };
            for (int i = 0; i < pilas.Length; i++)
            {
                float giro = (i % 3 - 1) * 12f;
                Bloque(pilas[i] + Vector3.up * 1.25f, new Vector3(5f, 2.5f, 2.4f), cont[i % 3], giro);
                for (int k = -3; k <= 3; k++) Bloque(pilas[i] + Quaternion.Euler(0f, giro, 0f) * new Vector3(k * 0.65f, 1.25f, 0f), new Vector3(0.1f, 2.3f, 2.52f), cont[i % 3], giro, false);
            }
            foreach (var p in new[] { new Vector3(-6, 0, 10), new Vector3(7, 0, 33), new Vector3(-22, 0, 37), new Vector3(-7, 0, 55), new Vector3(22, 0, 59), new Vector3(7, 0, 80), new Vector3(-6, 0, 98) }) Farol(p);
            var tope = KitDeAmbiente.Solido("salida", new Color(0.1f, 0.6f, 0.3f), 0.5f, 0f, new Color(0.1f, 1.4f, 0.5f));
            MarcasDeLlegada.Add(Bloque(salida + Vector3.up * 0.03f, new Vector3(6f, 0.06f, 6f), tope, 0f, false));

            Trenes = new TrenPeligroso[3];
            for (int i = 0; i < 3; i++)
            {
                int n = i;
                float s = i == 1 ? -1f : 1f;
                Trenes[i] = Poner<TrenPeligroso>("Tren" + i, Vector3.zero, t =>
                {
                    t.Origen = new Vector3(-120f * s, 0f, Vias[n]); t.Destino = new Vector3(120f * s, 0f, Vias[n]);
                    t.Velocidad = 32f + n * 4f; t.Espera = 7f + n; t.Desfase = n == 0 ? -3f : n * 2.5f; t.Vagones = 5 + n;
                });
            }
            Heli = Poner<HelicopteroDeAtaque>("HelicopteroEnemigo", new Vector3(0f, 16f, 66f), h =>
            {
                h.Ancla = new Vector3(0f, 0f, 66f); h.Blindado = true; h.Altura = 13f; h.RadioDeOrbita = 17f; h.VidaMaxima = 560;
                h.DanoPorTiro = 6; h.TirosPorRafaga = 10; h.EntreRafagas = 4.5f;
            });
            primera = Usable("cortar la baliza oeste", new Vector3(-17f, 0f, 37f), 2f, () => Cortada());
            segunda = Usable("cortar la baliza este", new Vector3(17f, 0f, 59f), 2f, () => Cortada());
            Enemigo(-13, 19); Enemigo(-21, 41); Enemigo(13, 37); Enemigo(20, 64); Enemigo(-11, 83); Enemigo(12, 90);
        }

        void Cortada()
        {
            Balizas++;
            if (Balizas >= 2) Heli.Blindado = false;
        }

        protected override void AvanzarNivel(float dt)
        {
            var d = Jugador.transform.position - salida; d.y = 0f;
            if (Heli.Derribado && d.magnitude < 3.2f) Ganar();
        }

        // Ruta del bot: cruza las vias solo cuando el tren esta lejos.
        public override Vector3 Destino(out bool esperar, out bool usar)
        {
            esperar = usar = false;
            var p = Jugador.transform.position;
            Vector3 meta = !primera.Hecha ? primera.Donde : !segunda.Hecha ? segunda.Donde : !Heli.Derribado ? new Vector3(0f, 0f, 61f) : salida;
            var interes = !primera.Hecha ? primera : !segunda.Hecha ? segunda : null;
            if (interes != null) { var d = meta - p; d.y = 0f; usar = d.magnitude < interes.Radio - 0.2f; if (usar) return d.magnitude > 1f ? meta : p; }
            for (int i = 0; i < Vias.Length; i++)
            {
                float z = Vias[i];
                bool sur = p.z < z - 2f, norte = p.z > z + 2f;
                bool hayQueCruzar = (sur && meta.z > z) || (norte && meta.z < z);
                bool enLaVia = !sur && !norte;
                if (enLaVia) return new Vector3(p.x, 0f, z + (meta.z > z ? 6f : -6f));
                if (!hayQueCruzar) continue;
                // Los cruces se hacen por las barreras (x = 0).
                var cruce = new Vector3(Mathf.Clamp(p.x, -2.5f, 2.5f), 0f, z + (sur ? -4f : 4f));
                // Ya en la barrera (o pasada hacia la via) no se vuelve atras: exigir estar a 1,2 m dejaba al bot oscilando en el borde.
                if (Mathf.Abs(p.x) > 3.5f || (sur ? p.z < cruce.z - 1.2f : p.z > cruce.z + 1.2f)) return cruce;
                if (Trenes[i].Fase != FaseDelTren.Espera || Trenes[i].SegundosHastaElPaso < 4.5f) { esperar = true; return p; }
                return new Vector3(cruce.x, 0f, z + (sur ? 6f : -6f));
            }
            return meta;
        }
    }
}
