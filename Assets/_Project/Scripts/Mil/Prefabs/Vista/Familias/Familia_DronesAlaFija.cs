using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Dron de ala fija. E: planta(recta|flecha|delta|volante|tandem|caja|canard), cola(convencional|te|uve|doble_viga|deriva|puntas),
    // propulsion(helice_delante|helice_atras|turbina|bimotor|cuatrimotor), tren(ruedas|patines|catapulta|panza),
    // carga(sensor|misiles|radomo|satcom|bombas|disco|tanques), armas(ninguna|metralleta).
    [FamiliaMil("drones_ala_fija", "aire")]
    public sealed class Familia_DronesAlaFija : IFamiliaDePieza
    {
        const float Y = 1.0f;   // eje del fuselaje (modelo unitario)
        float k;

        Vector3 P(float x, float y, float z) => new Vector3(x, y, z) * k;

        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            k = f.Num("escala", 1f);
            var chapa = Mat.Acento;
            string planta = f.Texto("planta", "recta"), cola = f.Texto("cola", "uve"), prop = f.Texto("propulsion", "helice_atras"), carga = f.Texto("carga", "sensor");
            float env = f.Num("envergadura", 3.4f);          // semienvergadura
            Fuselaje(c, planta, chapa);
            Alas(c, planta, env, chapa);
            Cola(c, cola, planta, env, chapa);
            Propulsion(c, prop, planta, chapa);
            Tren(c, f.Texto("tren", "ruedas"), planta);
            Carga(c, carga, planta, env, chapa);
            Detalles(c, planta, env);
            if (f.Texto("armas", "ninguna") == "metralleta")
            {
                var p = P(0f, Y - 0.52f, 1.85f);
                c.Barra(Mat.MetalOscuro, P(0f, Y - 0.15f, 1.85f), p, 0.08f * k);
                var (piv, cano) = c.Torreta(p, p + P(0f, -0.03f, 0.22f), true);
                c.En(piv, () => { c.Caja(Mat.MetalOscuro, p, P(0.28f, 0.22f, 0.55f), 0.06f * k); c.Caja(Mat.Laton, p + P(0.2f, -0.03f, -0.05f), P(0.13f, 0.2f, 0.26f), 0.03f * k); });
                c.En(cano, () => c.Simetrico(s => c.Tubo(Mat.Negro, p + P(s * 0.07f, -0.03f, 0.75f), 0.04f * k, 0.022f * k, 1.0f * k, Eje.Z, 10)));
                c.Boca(p + P(0f, -0.03f, 1.28f));
            }
            c.Asiento(P(0f, Y, 0f));
            c.Colision(P(0f, Y, 0f), P(0.8f, 0.7f, 3.6f));
            c.Colision(P(0f, Y + 0.1f, -0.1f), P(env * 2f, 0.2f, 1.2f));
        }

        void Loft(ConstructorDePieza c, Mat m, float x, params (float z, float ancho, float yb, float ya, float ch)[] s)
        {
            for (int i = 0; i < s.Length; i++) s[i] = (s[i].z * k, s[i].ancho * k, s[i].yb * k, s[i].ya * k, s[i].ch);
            c.Casco(m, x * k, s);
        }

        // Superficie en planta: puntos (x,z) del semiplano derecho; se espeja.
        void Ala(ConstructorDePieza c, Mat m, float y, float alto, params Vector2[] xz)
        {
            c.Simetrico(s =>
            {
                var q = new Vector2[xz.Length];
                for (int i = 0; i < q.Length; i++) q[i] = new Vector2(s * xz[i].x, xz[i].y) * k;
                c.Planta(m, q, alto * k, y * k, 0.94f);
            });
        }

        void Fuselaje(ConstructorDePieza c, string planta, Mat chapa)
        {
            if (planta == "volante")
            {
                Loft(c, chapa, 0f, (-0.9f, 0.5f, Y - 0.1f, Y + 0.14f, 0.3f), (-0.2f, 0.95f, Y - 0.2f, Y + 0.3f, 0.32f), (0.7f, 0.75f, Y - 0.18f, Y + 0.26f, 0.32f), (1.35f, 0.2f, Y - 0.05f, Y + 0.08f, 0.3f));
                Loft(c, Mat.MetalOscuro, 0f, (0.0f, 0.34f, Y + 0.24f, Y + 0.36f, 0.3f), (0.7f, 0.3f, Y + 0.18f, Y + 0.31f, 0.3f), (1.05f, 0.14f, Y + 0.08f, Y + 0.17f, 0.3f));
                return;
            }
            if (planta == "delta")
            {
                Loft(c, chapa, 0f, (-1.8f, 0.55f, Y - 0.2f, Y + 0.2f, 0.3f), (0.3f, 0.6f, Y - 0.24f, Y + 0.26f, 0.3f), (1.4f, 0.38f, Y - 0.16f, Y + 0.18f, 0.3f), (2.4f, 0.04f, Y - 0.03f, Y + 0.02f, 0.3f));
                Loft(c, Mat.Vidrio, 0f, (0.2f, 0.26f, Y + 0.22f, Y + 0.33f, 0.32f), (0.9f, 0.26f, Y + 0.17f, Y + 0.34f, 0.32f), (1.5f, 0.12f, Y + 0.13f, Y + 0.2f, 0.32f));
                return;
            }
            Loft(c, chapa, 0f, (-1.9f, 0.14f, Y - 0.04f, Y + 0.14f, 0.3f), (-0.8f, 0.46f, Y - 0.22f, Y + 0.24f, 0.29f), (0.8f, 0.52f, Y - 0.26f, Y + 0.28f, 0.29f), (1.35f, 0.62f, Y - 0.26f, Y + 0.46f, 0.3f), (1.9f, 0.55f, Y - 0.22f, Y + 0.38f, 0.3f), (2.3f, 0.18f, Y - 0.1f, Y + 0.08f, 0.3f));
            c.Caja(Mat.MetalOscuro, P(0f, Y + 0.29f, 0.1f), P(0.22f, 0.04f, 0.6f), 0.012f * k);
        }

        void Alas(ConstructorDePieza c, string planta, float e, Mat chapa)
        {
            if (planta == "recta")
            {
                Ala(c, chapa, Y + 0.18f, 0.09f, new Vector2(0.15f, -0.3f), new Vector2(e, -0.12f), new Vector2(e, 0.28f), new Vector2(0.15f, 0.55f));
                Ala(c, Mat.Blanco, Y + 0.185f, 0.1f, new Vector2(e - 0.45f, -0.14f), new Vector2(e - 0.12f, -0.12f), new Vector2(e - 0.12f, 0.29f), new Vector2(e - 0.45f, 0.32f));
            }
            else if (planta == "flecha")
                Ala(c, chapa, Y + 0.02f, 0.1f, new Vector2(0.18f, -0.5f), new Vector2(e, -1.55f), new Vector2(e, -1.05f), new Vector2(0.18f, 0.8f));
            else if (planta == "delta")
                Ala(c, chapa, Y - 0.05f, 0.1f, new Vector2(0.22f, -1.75f), new Vector2(e, -1.75f), new Vector2(e, -1.4f), new Vector2(0.22f, 1.35f));
            else if (planta == "volante")
            {
                Ala(c, chapa, Y, 0.12f, new Vector2(0.3f, -0.75f), new Vector2(e * 0.55f, -0.8f), new Vector2(e, -1.55f), new Vector2(e, -1.15f), new Vector2(e * 0.55f, -0.05f), new Vector2(0.3f, 0.95f));
                Ala(c, Mat.MetalOscuro, Y + 0.004f, 0.13f, new Vector2(0.55f, -0.74f), new Vector2(e * 0.54f, -0.79f), new Vector2(e * 0.54f, -0.55f), new Vector2(0.55f, -0.5f));
            }
            else if (planta == "tandem")
            {
                Ala(c, chapa, Y - 0.08f, 0.09f, new Vector2(0.18f, 0.8f), new Vector2(e * 0.82f, 0.85f), new Vector2(e * 0.82f, 1.25f), new Vector2(0.18f, 1.45f));
                Ala(c, chapa, Y + 0.28f, 0.09f, new Vector2(0.1f, -1.55f), new Vector2(e, -1.45f), new Vector2(e, -1.02f), new Vector2(0.1f, -0.8f));
            }
            else if (planta == "caja")
            {
                Ala(c, chapa, Y - 0.1f, 0.08f, new Vector2(0.18f, 0.35f), new Vector2(e, -0.35f), new Vector2(e, 0.05f), new Vector2(0.18f, 1.0f));
                Ala(c, chapa, Y + 0.82f, 0.08f, new Vector2(0.03f, -1.9f), new Vector2(e, -0.4f), new Vector2(e, 0.0f), new Vector2(0.03f, -1.35f));
                c.Simetrico(s => c.Caja(chapa, P(s * e, Y + 0.36f, -0.17f), P(0.09f, 1.0f, 0.45f), 0.03f * k));
                c.Perfil(chapa, new[] { new Vector2(-1.3f, Y) * k, new Vector2(-1.45f, Y + 0.82f) * k, new Vector2(-1.95f, Y + 0.82f) * k, new Vector2(-1.85f, Y) * k }, 0.09f * k);
            }
            else
            {
                Ala(c, chapa, Y + 0.02f, 0.1f, new Vector2(0.18f, -1.0f), new Vector2(e, -1.5f), new Vector2(e, -1.15f), new Vector2(0.18f, 0.1f));
                Ala(c, chapa, Y + 0.05f, 0.06f, new Vector2(0.15f, 1.45f), new Vector2(e * 0.36f, 1.28f), new Vector2(e * 0.36f, 1.52f), new Vector2(0.15f, 1.85f));
            }
        }

        void Deriva(ConstructorDePieza c, Mat m, float x, float y, float z, float alto, float cuerda)
        {
            c.Perfil(m, new[] { new Vector2(z + cuerda * 0.6f, y) * k, new Vector2(z - cuerda * 0.05f, y + alto) * k, new Vector2(z - cuerda * 0.55f, y + alto) * k, new Vector2(z - cuerda * 0.4f, y) * k }, 0.07f * k, x * k, 0.94f);
        }

        void Cola(ConstructorDePieza c, string tipo, string planta, float e, Mat chapa)
        {
            if (tipo == "puntas")
                c.Simetrico(s => Deriva(c, chapa, s * e, planta == "delta" ? Y - 0.08f : Y - 0.02f, planta == "delta" ? -1.55f : -1.3f, 0.65f, 0.6f));
            else if (tipo == "deriva")
            {
                if (planta != "caja") Deriva(c, chapa, 0f, Y + 0.12f, planta == "volante" ? -0.55f : -1.45f, 0.95f, 0.9f);
            }
            else if (tipo == "doble_viga")
            {
                c.Simetrico(s =>
                {
                    c.Barra(Mat.MetalOscuro, P(s * 0.85f, Y + 0.14f, 0.15f), P(s * 0.85f, Y + 0.14f, -2.9f), 0.075f * k, 10);
                    Deriva(c, chapa, s * 0.85f, Y + 0.14f, -2.65f, 0.7f, 0.6f);
                });
                c.Caja(chapa, P(0f, Y + 0.8f, -2.93f), P(1.9f, 0.06f, 0.4f), 0.02f * k);
            }
            else
            {
                c.Barra(chapa, P(0f, Y + 0.08f, -1.7f), P(0f, Y + 0.12f, -2.7f), 0.085f * k, 10);
                if (tipo == "uve")
                    c.Simetrico(s => c.Caja(chapa, P(s * 0.45f, Y + 0.5f, -2.55f), P(1.15f, 0.06f, 0.45f), 0.02f * k, new Vector3(0f, s * 12f, s * 42f)));
                else if (tipo == "te")
                {
                    Deriva(c, chapa, 0f, Y + 0.1f, -2.45f, 1.0f, 0.65f);
                    c.Caja(chapa, P(0f, Y + 1.12f, -2.7f), P(1.7f, 0.06f, 0.4f), 0.02f * k);
                }
                else
                {
                    Deriva(c, chapa, 0f, Y + 0.1f, -2.45f, 0.85f, 0.65f);
                    c.Caja(chapa, P(0f, Y + 0.14f, -2.55f), P(1.8f, 0.06f, 0.45f), 0.02f * k);
                }
            }
        }

        void Helice(ConstructorDePieza c, string nombre, Vector3 p, float r, float sentido, bool adelante)
        {
            var g = c.NuevoGrupo(nombre, p * k, Mov.Giro, Vector3.forward, 18f);
            c.En(g, () =>
            {
                float d = adelante ? 1f : -1f;
                c.Revolucion(Mat.Metal, p * k, Vector3.forward * d, 12, new Vector2(0.1f, -0.03f) * k, new Vector2(0.08f, 0.1f) * k, new Vector2(0.01f, 0.2f) * k);
                for (int i = 0; i < 3; i++)
                {
                    float a = 90f + i * 120f;
                    var q = Quaternion.Euler(0f, 0f, a);
                    var m = p + q * new Vector3(r * 0.5f, 0f, 0f);
                    var t = p + q * new Vector3(r, 0f, 0f);
                    c.Caja(Mat.Negro, m * k, P(r, 0.11f, 0.025f), 0.008f * k, new Vector3(0f, 0f, a));
                    c.Caja(Mat.Amarillo, t * k, P(0.11f, 0.112f, 0.03f), 0.008f * k, new Vector3(0f, 0f, a));
                }
            });
        }

        void Gondola(ConstructorDePieza c, float x, float y, float z, string nombre, Mat chapa)
        {
            c.Revolucion(chapa, P(x, y, z), Eje.Z, 14, new Vector2(0.08f, -0.5f) * k, new Vector2(0.18f, -0.15f) * k, new Vector2(0.19f, 0.3f) * k, new Vector2(0.14f, 0.45f) * k);
            c.Cilindro(Mat.MetalOscuro, P(x, y, z + 0.47f), 0.11f * k, 0.08f * k, Eje.Z, 12);
            Helice(c, nombre, new Vector3(x, y, z + 0.54f), 0.55f, 1f, true);
        }

        void Propulsion(ConstructorDePieza c, string tipo, string planta, Mat chapa)
        {
            float zc = planta == "volante" ? -0.95f : -1.9f, zn = planta == "volante" ? 1.35f : planta == "delta" ? 2.4f : 2.3f;
            if (tipo == "helice_delante")
            {
                c.Cilindro(Mat.MetalOscuro, P(0f, Y, zn), 0.14f * k, 0.14f * k, Eje.Z, 14);
                Helice(c, "Helice", new Vector3(0f, Y, zn + 0.1f), 0.85f, 1f, true);
            }
            else if (tipo == "helice_atras")
            {
                c.Cilindro(Mat.MetalOscuro, P(0f, Y + 0.05f, zc - 0.05f), 0.17f * k, 0.26f * k, Eje.Z, 14);
                Helice(c, "Helice", new Vector3(0f, Y + 0.05f, zc - 0.25f), planta == "canard" || planta == "delta" || planta == "volante" ? 0.75f : 0.65f, 1f, false);
            }
            else if (tipo == "turbina")
            {
                float y = Y + (planta == "volante" ? 0.34f : 0.55f), z = planta == "volante" ? -0.45f : -0.9f;
                c.Revolucion(chapa, P(0f, y, z), Eje.Z, 18, new Vector2(0.2f, -0.65f) * k, new Vector2(0.3f, -0.3f) * k, new Vector2(0.31f, 0.45f) * k, new Vector2(0.27f, 0.6f) * k);
                c.Cilindro(Mat.Negro, P(0f, y, z + 0.61f), 0.22f * k, 0.03f * k, Eje.Z, 18);
                c.Cono(Mat.Metal, P(0f, y, z + 0.68f), 0.08f * k, 0.01f * k, 0.14f * k, Eje.Z, 10);
                c.Cono(Mat.MetalOscuro, P(0f, y, z - 0.76f), 0.14f * k, 0.19f * k, 0.24f * k, Eje.Z, 14);
                c.Caja(chapa, P(0f, y - 0.27f, z), P(0.12f, 0.24f, 0.7f), 0.03f * k);
            }
            else
            {
                float y = planta == "recta" ? Y + 0.18f : planta == "tandem" ? Y - 0.08f : Y;
                float z = planta == "recta" ? 0.4f : planta == "tandem" ? 1.3f : -0.1f;
                if (planta == "flecha" || planta == "canard") z = -0.2f;
                c.Simetrico(s =>
                {
                    Gondola(c, s * 1.15f, y, z, "Helice_" + (s < 0 ? "I" : "D"), chapa);
                    if (tipo == "cuatrimotor") Gondola(c, s * 2.3f, y, planta == "flecha" ? z - 0.55f : z - 0.05f, "Helice2_" + (s < 0 ? "I" : "D"), chapa);
                });
            }
        }

        void Tren(ConstructorDePieza c, string tipo, string planta)
        {
            float zd = planta == "volante" ? 0.75f : 1.4f, zt = planta == "volante" ? -0.45f : -0.55f;
            if (tipo == "ruedas")
            {
                c.Barra(Mat.Metal, P(0f, Y - 0.1f, zd), P(0f, 0.17f, zd + 0.1f), 0.04f * k);
                c.Rueda("Rueda_N", P(0f, 0.17f, zd + 0.1f), 0.17f * k, 0.11f * k);
                c.Simetrico(s =>
                {
                    c.Barra(Mat.Metal, P(s * 0.18f, Y - 0.1f, zt), P(s * 0.68f, 0.21f, zt), 0.045f * k);
                    c.Rueda("Rueda_" + (s < 0 ? "I" : "D"), P(s * 0.74f, 0.21f, zt), 0.21f * k, 0.13f * k);
                });
            }
            else if (tipo == "patines")
                c.Simetrico(s =>
                {
                    c.Cable(Mat.MetalOscuro, 0.045f * k, 8, P(s * 0.6f, 0.05f, zt - 0.6f), P(s * 0.6f, 0.05f, zd), P(s * 0.6f, 0.2f, zd + 0.3f));
                    foreach (var z in new[] { zd - 0.3f, zt }) c.Barra(Mat.Metal, P(s * 0.6f, 0.05f, z), P(s * 0.18f, Y - 0.15f, z), 0.035f * k);
                });
            else if (tipo == "catapulta")
            {
                c.Simetrico(s =>
                {
                    c.Barra(Mat.Amarillo, P(s * 0.27f, -0.05f, -1.9f), P(s * 0.27f, 0.52f, 2.1f), 0.06f * k, 8);
                    c.Barra(Mat.MetalOscuro, P(s * 0.27f, 0.4f, 1.3f), P(s * 0.8f, -0.55f, 1.5f), 0.055f * k);
                    c.Barra(Mat.MetalOscuro, P(s * 0.27f, 0.02f, -1.4f), P(s * 0.8f, -0.55f, -1.5f), 0.055f * k);
                });
                for (int i = 0; i < 5; i++) { float z = -1.6f + i * 0.85f, y = -0.05f + (z + 1.9f) * 0.1425f; c.Barra(Mat.MetalOscuro, P(-0.27f, y, z), P(0.27f, y, z), 0.035f * k); }
                c.Caja(Mat.MetalOscuro, P(0f, 0.59f, 0.2f), P(0.45f, 0.54f, 0.4f), 0.05f * k);
            }
            else
            {
                c.Caja(Mat.MetalOscuro, P(0f, Y - 0.27f, planta == "volante" ? 0.1f : -0.1f), P(0.2f, 0.09f, planta == "volante" ? 1.1f : 1.8f), 0.03f * k);
            }
        }

        // luces de punta, tubo pitot, antenas, escapes y compuertas
        void Detalles(ConstructorDePieza c, string planta, float e)
        {
            float y = planta == "recta" ? Y + 0.18f : planta == "flecha" || planta == "canard" ? Y + 0.02f : planta == "delta" ? Y - 0.05f : planta == "tandem" ? Y + 0.28f : planta == "caja" ? Y - 0.1f : Y;
            float z = planta == "recta" ? 0.08f : planta == "flecha" ? -1.3f : planta == "delta" ? -1.58f : planta == "volante" ? -1.35f : planta == "tandem" ? -1.23f : planta == "caja" ? -0.15f : -1.32f;
            c.Simetrico(s =>
            {
                var m = s < 0 ? Mat.LuzRoja : Mat.LuzVerde;
                c.Revolucion(m, P(s * e, y, z), Eje.Z, 12, new Vector2(0.01f, -0.22f) * k, new Vector2(0.075f, -0.08f) * k, new Vector2(0.075f, 0.1f) * k, new Vector2(0.01f, 0.24f) * k);
            });
            float yt = planta == "volante" ? Y + 0.33f : planta == "delta" ? Y + 0.24f : Y + 0.26f;
            c.Perfil(Mat.MetalOscuro, new[] { new Vector2(-0.45f, yt) * k, new Vector2(-0.68f, yt + 0.3f) * k, new Vector2(-0.82f, yt + 0.3f) * k, new Vector2(-0.8f, yt - 0.03f) * k }, 0.035f * k);
            c.Cupula(Mat.Blanco, P(0f, yt - 0.02f, planta == "volante" ? -0.2f : 0.55f), 0.13f * k, 0.09f * k, 16, 4);
            float zn = planta == "volante" ? 1.3f : planta == "delta" ? 2.35f : 2.25f;
            c.Barra(Mat.Metal, P(0.1f, Y - 0.02f, zn - 0.2f), P(0.14f, Y - 0.02f, zn + 0.45f), 0.018f * k, 8);
            float ancho = planta == "volante" ? 0.45f : planta == "delta" ? 0.29f : 0.25f;
            c.Simetrico(s =>
            {
                for (int i = 0; i < 3; i++) c.Cilindro(Mat.MetalOscuro, P(s * ancho, Y + 0.02f, -0.1f - i * 0.18f), 0.055f * k, 0.05f * k, Eje.X, 10);
                c.Caja(Mat.Negro, P(s * ancho, Y - 0.03f, 0.42f), P(0.035f, 0.11f, 0.34f), 0.008f * k);
            });
        }

        void Carga(ConstructorDePieza c, string tipo, string planta, float e, Mat chapa)
        {
            float zs = planta == "volante" ? 0.85f : 1.65f;      // bola sensora bajo la nariz
            if (tipo == "sensor")
            {
                c.Cilindro(Mat.MetalOscuro, P(0f, Y - 0.2f, zs), 0.2f * k, 0.12f * k, Eje.Y, 16);
                c.Esfera(Mat.Gris, P(0f, Y - 0.36f, zs), 0.22f * k, 16, 8);
                c.Cilindro(Mat.Vidrio, P(0f, Y - 0.38f, zs + 0.21f), 0.1f * k, 0.05f * k, Eje.Z, 12);
            }
            else if (tipo == "misiles" || tipo == "bombas" || tipo == "tanques")
                c.Simetrico(s =>
                {
                    float x = s * (tipo == "tanques" ? e * 0.5f : 1.65f);
                    float zp = planta == "tandem" ? 1.05f : planta == "flecha" ? -0.45f : planta == "caja" ? 0.15f : planta == "canard" ? -0.8f : -0.1f;
                    float y = Y - 0.3f;
                    c.Caja(Mat.MetalOscuro, P(x, Y - 0.1f, zp), P(0.07f, 0.34f, 0.42f), 0.02f * k);
                    if (tipo == "misiles")
                        for (int j = -1; j <= 1; j += 2)
                        {
                            float xm = x + j * 0.13f;
                            c.Cilindro(Mat.Blanco, P(xm, y, zp), 0.08f * k, 1.2f * k, Eje.Z, 10);
                            c.Cono(Mat.Rojo, P(xm, y, zp + 0.7f), 0.08f * k, 0.015f * k, 0.2f * k, Eje.Z, 10);
                            c.Caja(Mat.MetalOscuro, P(xm, y, zp - 0.5f), P(0.24f, 0.022f, 0.16f));
                            c.Caja(Mat.MetalOscuro, P(xm, y, zp - 0.5f), P(0.022f, 0.24f, 0.16f));
                        }
                    else if (tipo == "bombas")
                    {
                        c.Revolucion(Mat.Oliva, P(x, y - 0.14f, zp), Eje.Z, 14, new Vector2(0.04f, -0.55f) * k, new Vector2(0.2f, -0.15f) * k, new Vector2(0.23f, 0.3f) * k, new Vector2(0.02f, 0.6f) * k);
                        c.Cilindro(Mat.Amarillo, P(x, y - 0.14f, zp + 0.2f), 0.235f * k, 0.09f * k, Eje.Z, 14);
                        c.Caja(Mat.Oliva, P(x, y - 0.14f, zp - 0.5f), P(0.45f, 0.03f, 0.2f));
                        c.Caja(Mat.Oliva, P(x, y - 0.14f, zp - 0.5f), P(0.03f, 0.45f, 0.2f));
                    }
                    else
                        c.Revolucion(Mat.Gris, P(x, y - 0.12f, zp), Eje.Z, 14, new Vector2(0.03f, -1.0f) * k, new Vector2(0.24f, -0.45f) * k, new Vector2(0.25f, 0.45f) * k, new Vector2(0.03f, 1.0f) * k);
                });
            else if (tipo == "radomo")
            {
                c.Caja(Mat.MetalOscuro, P(0f, Y - 0.28f, 0.2f), P(0.3f, 0.14f, 0.9f), 0.04f * k);
                Loft(c, Mat.Blanco, 0f, (-0.9f, 0.14f, Y - 0.52f, Y - 0.4f, 0.3f), (-0.4f, 0.55f, Y - 0.66f, Y - 0.32f, 0.3f), (0.9f, 0.55f, Y - 0.66f, Y - 0.32f, 0.3f), (1.5f, 0.14f, Y - 0.52f, Y - 0.4f, 0.3f));
            }
            else if (tipo == "satcom")
            {
                Loft(c, Mat.Blanco, 0f, (0.7f, 0.2f, Y + 0.24f, Y + 0.34f, 0.3f), (1.2f, 0.62f, Y + 0.3f, Y + 0.72f, 0.3f), (1.9f, 0.55f, Y + 0.25f, Y + 0.66f, 0.3f), (2.25f, 0.18f, Y + 0.05f, Y + 0.2f, 0.3f));
                c.Cilindro(Mat.Gris, P(0f, Y - 0.3f, 1.4f), 0.17f * k, 0.14f * k, Eje.Y, 14);
                c.Cupula(Mat.Negro, P(0f, Y - 0.36f, 1.4f), 0.16f * k, -0.15f * k, 14, 4);
            }
            else
            {
                c.Simetrico(s => c.Barra(Mat.MetalOscuro, P(s * 0.2f, Y + 0.2f, -0.2f), P(s * 0.45f, Y + 0.85f, -0.3f), 0.05f * k));
                c.Revolucion(Mat.Gris, P(0f, Y + 0.95f, -0.3f), Eje.Y, 24, new Vector2(0.4f, -0.1f) * k, new Vector2(1.05f, -0.02f) * k, new Vector2(1.0f, 0.08f) * k, new Vector2(0.4f, 0.17f) * k);
                c.Caja(Mat.MetalOscuro, P(0f, Y + 1.11f, -0.3f), P(0.18f, 0.05f, 1.6f), 0.015f * k);
            }
        }
    }
}
