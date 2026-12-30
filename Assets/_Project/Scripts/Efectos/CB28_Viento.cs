using System;
using System.Collections.Generic;
using SP.Core;
using UnityEngine;

namespace SP.Efectos
{
    // CB-28: viento compartido (escribe Contexto.Viento, que leen humo, hojas y lluvia) y lo que arrastra segun el bioma:
    // hojas en el bosque, arena en la ruta, papeles y ceniza en la ciudad, papeles y polvo de obra en la industria.
    // Explosiones y rotores empujan tambien lo que ya esta en el aire.
    public sealed class CB28_Viento : EfectoDeCampo
    {
        const float RadioDeSiembra = 18f, IntervaloDeEmpuje = 0.05f;

        struct CB28Impulso
        {
            public Vector3 Centro;
            public float Fuerza, Radio, Resta, Dura;
        }

        readonly List<CB28Impulso> impulsos = new List<CB28Impulso>(4);
        readonly System.Random azar = new System.Random(2801);
        static Texture2D hoja, papel;
        ParticleSystem hojas, papeles, granos;
        ParticleSystem.Particle[] buffer;
        float reloj, hastaRafaga, rafaga, duracionDeRafaga, fuerzaDeRafaga, emitir, hastaEmpujar, hastaBioma;
        BiomaDeCampo bioma;

        public override string Codigo => "CB-28";
        public override TopeDeEfecto TopeBase => new TopeDeEfecto(350, 4, 60f);
        public override int Instancias => impulsos.Count;
        public int Arrastrados => Vivas(hojas) + Vivas(papeles) + Vivas(granos);
        public int Rafagas { get; private set; }

        static int Vivas(ParticleSystem ps) => ps != null ? ps.particleCount : 0;

        // Empujon radial (explosion, derrumbe). Se apaga solo en un segundo y medio.
        public static void Impulso(Vector3 centro, float fuerza, float radio) => DirectorDeEfectos.Efecto<CB28_Viento>()?.Empujar(centro, fuerza, radio);

        // Viento (m/s) en un punto: el general mas explosiones y rotor. Sin efecto, cero.
        public static Vector3 VientoEn(Vector3 punto)
        {
            var efecto = DirectorDeEfectos.Efecto<CB28_Viento>();
            return (efecto == null ? Vector3.zero : efecto.En(punto)) + SP.Ambiente.Viento.En(punto);   // [sub12] huracan y tornado
        }

        Vector3 En(Vector3 punto)
        {
            var v = Contexto.Viento + CB16_LavadoDeRotor.Empuje(punto);
            for (int i = 0; i < impulsos.Count; i++)
            {
                var m = impulsos[i];
                var d = punto - m.Centro;
                float dist = d.magnitude;
                if (dist >= m.Radio || dist < 0.01f) continue;
                v += (d / dist + Vector3.up * 0.4f) * (m.Fuerza * (1f - dist / m.Radio) * (m.Resta / m.Dura));
            }
            return v;
        }

        void Empujar(Vector3 centro, float fuerza, float radio)
        {
            if (radio <= 0f || !EnRango(centro)) return;
            if (impulsos.Count >= Tope.Instancias) impulsos.RemoveAt(0);
            impulsos.Add(new CB28Impulso { Centro = centro, Fuerza = fuerza, Radio = radio, Resta = 1.5f, Dura = 1.5f });
            ContarDisparo();
        }

        protected override void AlIniciar()
        {
            reloj = rafaga = emitir = hastaEmpujar = hastaBioma = 0f;
            hastaRafaga = 1f;
            Rafagas = 0;
            int max = Tope.Particulas;
            hojas = Sistema(new RecetaDeParticulas { Nombre = "HojasAlViento", Maximo = max / 3, VidaMin = 2f, VidaMax = 4f, TamanoMin = 0.09f, TamanoMax = 0.2f, Gravedad = 0.12f, Textura = Hoja() });
            papeles = Sistema(new RecetaDeParticulas { Nombre = "PapelesAlViento", Maximo = max / 6, VidaMin = 3f, VidaMax = 5f, TamanoMin = 0.18f, TamanoMax = 0.34f, Gravedad = 0.06f, Textura = Papel() });
            granos = Sistema(new RecetaDeParticulas { Nombre = "ArenaAlViento", Maximo = max / 2, VidaMin = 0.8f, VidaMax = 1.8f, TamanoMin = 0.03f, TamanoMax = 0.07f, Estirada = true, Textura = EmisorDeVehiculo.Disco });
            buffer = new ParticleSystem.Particle[max];
            Escuchar<GrenadeExplodedEvent>(e => Empujar(e.Position, 9f, 12f));
            Escuchar<VehicleDestroyedEvent>(e => { if (e.Vehicle != null) Empujar(e.Vehicle.transform.position, 12f, 18f); });
        }

        ParticleSystem Sistema(RecetaDeParticulas receta)
        {
            receta.Bucle = true;
            receta.AlfaFinal = 0f;
            var ps = FabricaDeParticulas.Crear(Raiz, receta);
            ps.Play();
            return ps;
        }

        protected override void AlTick(float dt)
        {
            reloj += dt;
            bool hayOjo = CB2630Ojo.En(out var ojo);
            hastaBioma -= dt;
            if (hastaBioma <= 0f)
            {
                hastaBioma = 1f;
                bioma = hayOjo ? Contexto.BiomaEn(new Vector3(ojo.x, 0f, ojo.z)) : Contexto.BiomaBase;
            }

            // Rafagas: calma larga, subida y bajada en seno.
            float golpe = 0f;
            if (rafaga > 0f)
            {
                rafaga -= dt;
                golpe = fuerzaDeRafaga * Mathf.Sin(Mathf.PI * Mathf.Clamp01(1f - rafaga / duracionDeRafaga));
            }
            else
            {
                hastaRafaga -= dt;
                if (hastaRafaga <= 0f)
                {
                    duracionDeRafaga = rafaga = Entre(2.5f, 5f);
                    fuerzaDeRafaga = Entre(1.5f, 4f) * (bioma == BiomaDeCampo.Ruta ? 1.4f : bioma == BiomaDeCampo.Bosque ? 0.8f : 1f);
                    hastaRafaga = Entre(4f, 11f);
                    Rafagas++;
                    ContarDisparo();
                }
            }
            float rumbo = 25f + 50f * (Mathf.PerlinNoise(reloj * 0.02f, 0.5f) - 0.5f);
            Contexto.Viento = Quaternion.Euler(0f, rumbo, 0f) * Vector3.right * (0.9f + golpe);

            for (int i = impulsos.Count - 1; i >= 0; i--)
            {
                var m = impulsos[i];
                m.Resta -= dt;
                if (m.Resta <= 0f) impulsos.RemoveAt(i);
                else impulsos[i] = m;
            }

            if (hayOjo)
            {
                emitir += dt * (3f + golpe * 14f) * Intensidad;
                while (emitir >= 1f)
                {
                    emitir -= 1f;
                    Sembrar(ojo);
                }
            }

            hastaEmpujar -= dt;
            if (hastaEmpujar <= 0f)
            {
                hastaEmpujar = IntervaloDeEmpuje;
                Arrastrar(hojas, 0.12f);
                Arrastrar(papeles, 0.09f);
                Arrastrar(granos, 0.25f);
            }
        }

        // Lo que vuela se acerca de a poco a la velocidad del viento en su punto.
        void Arrastrar(ParticleSystem ps, float k)
        {
            int n = ps.GetParticles(buffer);
            for (int i = 0; i < n; i++)
            {
                var v = buffer[i].velocity;
                var meta = En(buffer[i].position);
                meta.y += v.y;
                v = Vector3.Lerp(v, meta, k);
                // Aleteo vertical para que no vuelen en linea recta.
                v.y += Mathf.Sin(reloj * 5f + i) * 0.04f;
                buffer[i].velocity = v;
            }
            ps.SetParticles(buffer, n);
        }

        void Sembrar(Vector3 ojo)
        {
            // Se siembra a barlovento, cerca del suelo, para que cruce por delante.
            var viento = Contexto.Viento;
            var punto = ojo - viento.normalized * Entre(2f, RadioDeSiembra * 0.6f) + new Vector3(Entre(-RadioDeSiembra, RadioDeSiembra), 0f, Entre(-RadioDeSiembra, RadioDeSiembra));
            punto.y = Contexto.Piso(new Vector3(punto.x, ojo.y + 2f, punto.z), 40f, out var golpe) ? golpe.point.y : 0f;
            punto.y += Entre(0.1f, 1.4f);
            var velocidad = viento * Entre(0.6f, 1.1f) + Vector3.up * Entre(0.1f, 0.8f);
            switch (bioma)
            {
                case BiomaDeCampo.Ruta:
                    Emitir(granos, punto, velocidad * 1.6f, Elegir(new Color(0.55f, 0.46f, 0.32f, 0.6f), PaletaDeCampo.Polvo, PaletaDeCampo.Tierra), 0f);
                    break;
                case BiomaDeCampo.Ciudad:
                    // La ceniza va oscura y chica: nada que parezca nieve.
                    if (azar.Next(4) == 0) Emitir(papeles, punto, velocidad, Elegir(new Color(0.5f, 0.46f, 0.38f), new Color(0.42f, 0.4f, 0.36f), new Color(0.46f, 0.38f, 0.27f)), Entre(-200f, 200f));
                    else Emitir(granos, punto, velocidad, Elegir(new Color(0.16f, 0.15f, 0.14f, 0.8f), new Color(0.24f, 0.22f, 0.21f, 0.7f), PaletaDeCampo.Humo), 0f);
                    break;
                case BiomaDeCampo.Industrial:
                    if (azar.Next(5) == 0) Emitir(papeles, punto, velocidad, new Color(0.4f, 0.32f, 0.2f), Entre(-150f, 150f));
                    else Emitir(granos, punto, velocidad, Elegir(new Color(0.38f, 0.26f, 0.16f, 0.6f), PaletaDeCampo.Ceniza, PaletaDeCampo.Polvo), 0f);
                    break;
                default:
                    Emitir(hojas, punto, velocidad, Elegir(new Color(0.2f, 0.27f, 0.12f), new Color(0.36f, 0.25f, 0.1f), new Color(0.3f, 0.17f, 0.08f)), Entre(-260f, 260f));
                    break;
            }
        }

        void Emitir(ParticleSystem ps, Vector3 punto, Vector3 velocidad, Color color, float giro)
        {
            if (Arrastrados >= Tope.Particulas || PresupuestoDeEfectos.Conceder(1) == 0) return;
            var p = new ParticleSystem.EmitParams { position = punto, velocity = velocidad, startColor = color, rotation = giro, angularVelocity = giro, applyShapeToPosition = false };
            ps.Emit(p, 1);
        }

        Color Elegir(Color a, Color b, Color c)
        {
            int i = azar.Next(3);
            return i == 0 ? a : i == 1 ? b : c;
        }

        // Hoja con dos puntas y nervadura.
        static Texture2D Hoja() => hoja != null ? hoja : hoja = Forma("SP_Hoja", (x, y) =>
            Mathf.Abs(x) < 0.55f * (1f - y * y) && Mathf.Abs(x) > 0.04f ? 1f : Mathf.Abs(x) <= 0.04f && Mathf.Abs(y) < 0.95f ? 0.7f : 0f);

        // Papel rasgado: rectangulo torcido con el borde comido.
        static Texture2D Papel() => papel != null ? papel : papel = Forma("SP_Papel", (x, y) =>
            Mathf.Abs(x + y * 0.18f) < 0.62f && Mathf.Abs(y - x * 0.1f) < 0.78f - 0.2f * Mathf.PerlinNoise(x * 4f + 3f, y * 4f) ? (Mathf.Repeat(y * 4f, 1f) < 0.2f ? 0.7f : 1f) : 0f);

        static Texture2D Forma(string nombre, Func<float, float, float> alfa)
        {
            const int lado = 32;
            var t = new Texture2D(lado, lado, TextureFormat.RGBA32, false) { name = nombre, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
            var px = new Color32[lado * lado];
            for (int y = 0; y < lado; y++)
                for (int x = 0; x < lado; x++)
                    px[y * lado + x] = new Color32(255, 255, 255, (byte)(255f * alfa((x + 0.5f) / lado * 2f - 1f, (y + 0.5f) / lado * 2f - 1f)));
            t.SetPixels32(px);
            t.Apply();
            return t;
        }

        protected override void AlApagar()
        {
            impulsos.Clear();
            PresupuestoDeEfectos.Olvidar(hojas);
            PresupuestoDeEfectos.Olvidar(papeles);
            PresupuestoDeEfectos.Olvidar(granos);
            hojas = papeles = granos = null;
        }

        float Entre(float a, float b) => a + (float)azar.NextDouble() * (b - a);
    }
}
