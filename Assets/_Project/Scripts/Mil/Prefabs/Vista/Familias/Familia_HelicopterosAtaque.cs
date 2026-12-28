using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Helicoptero de ataque. E: cabina(tandem|facetada|lado), morro(sensor|aguja|radomo), alas(cortas|largas|dobles|ninguna),
    // carga(cohetes|misiles|mixto|tanques|ninguna), cola(rotor|fenestron|hache|coaxial), motores(laterales|dorsal|barquillas),
    // tren(ruedas|patines|retractil), palas(2..6), mastil(0|1), armas(canon|metralleta|ambas).
    [FamiliaMil("helicopteros_ataque", "aire")]
    public sealed class Familia_HelicopterosAtaque : IFamiliaDePieza
    {
        const float Piso = 1.0f;

        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            var chapa = Mat.Acento;
            string cabina = f.Texto("cabina", "tandem"), cola = f.Texto("cola", "rotor"), motores = f.Texto("motores", "laterales");
            float zCola = -f.Num("largocola", 6.0f), radio = f.Num("rotor", 4.8f);
            float yc = 1.9f;
            // fuselaje
            float an = cabina == "lado" ? 1.75f : 1.15f;
            c.Casco(chapa, 0f, (-2.2f, an * 0.55f, yc - 0.35f, yc + 0.5f, 0.25f), (-0.9f, an, Piso, 2.55f, 0.22f), (0.7f, an, Piso, 2.25f, 0.22f), (2.4f, an * 0.85f, Piso + 0.08f, 1.9f, 0.25f), (3.2f, an * 0.62f, Piso + 0.18f, 1.7f, 0.28f));
            if (cabina == "tandem")
            {
                c.Casco(Mat.Vidrio, 0f, (-0.45f, 0.8f, 2.3f, 2.95f, 0.32f), (0.35f, 0.88f, 2.15f, 3.0f, 0.32f), (1.0f, 0.82f, 2.05f, 2.45f, 0.3f));
                c.Casco(Mat.Vidrio, 0f, (1.05f, 0.76f, 2.0f, 2.42f, 0.32f), (1.75f, 0.82f, 1.9f, 2.45f, 0.32f), (2.75f, 0.5f, 1.65f, 1.9f, 0.3f));
                c.Cable(chapa, 0.035f, 6, new Vector3(0f, 2.95f, -0.45f), new Vector3(0f, 3.02f, 0.35f), new Vector3(0f, 2.47f, 1.0f), new Vector3(0f, 2.47f, 1.75f), new Vector3(0f, 1.92f, 2.75f));
            }
            else if (cabina == "facetada")
            {
                c.Perfil(Mat.Vidrio, new[] { new Vector2(-0.4f, 2.2f), new Vector2(-0.25f, 2.95f), new Vector2(0.55f, 2.95f), new Vector2(1.05f, 2.45f), new Vector2(1.85f, 2.45f), new Vector2(2.85f, 1.75f), new Vector2(1.0f, 1.9f) }, 0.82f, 0f, 0.9f);
                c.Simetrico(s => { c.Barra(chapa, new Vector3(s * 0.4f, 2.93f, 0.55f), new Vector3(s * 0.42f, 2.15f, 0.75f), 0.05f, 6); c.Barra(chapa, new Vector3(s * 0.4f, 2.43f, 1.85f), new Vector3(s * 0.42f, 1.85f, 1.8f), 0.05f, 6); c.Caja(chapa, new Vector3(s * 0.62f, 1.75f, 1.0f), new Vector3(0.14f, 0.55f, 2.2f), 0.05f); });
                c.Caja(chapa, new Vector3(0f, 2.98f, 0.12f), new Vector3(0.75f, 0.09f, 0.95f), 0.03f);
            }
            else
            {
                c.Casco(Mat.Vidrio, 0f, (-0.1f, 1.45f, 2.15f, 2.8f, 0.28f), (0.9f, 1.55f, 2.0f, 2.75f, 0.28f), (2.0f, 1.3f, 1.8f, 2.3f, 0.28f), (2.8f, 0.85f, 1.6f, 1.8f, 0.28f));
                c.Cable(chapa, 0.05f, 6, new Vector3(0f, 2.8f, -0.1f), new Vector3(0f, 2.76f, 0.9f), new Vector3(0f, 2.31f, 2.0f), new Vector3(0f, 1.82f, 2.8f));
            }
            // morro
            string morro = f.Texto("morro", "sensor");
            if (morro == "sensor")
            {
                c.Cilindro(Mat.MetalOscuro, new Vector3(0f, 1.5f, 3.32f), 0.32f, 0.3f, Eje.Z, 14);
                c.Caja(Mat.MetalOscuro, new Vector3(0f, 1.5f, 3.62f), new Vector3(0.62f, 0.42f, 0.34f), 0.12f);
                c.Simetrico(s => c.Cilindro(Mat.Vidrio, new Vector3(s * 0.15f, 1.5f, 3.8f), 0.11f, 0.05f, Eje.Z, 12));
            }
            else if (morro == "aguja")
            {
                c.Casco(chapa, 0f, (3.2f, an * 0.6f, Piso + 0.18f, 1.7f, 0.28f), (4.1f, 0.18f, 1.28f, 1.48f, 0.3f));
                c.Barra(Mat.Metal, new Vector3(0f, 1.38f, 4.05f), new Vector3(0f, 1.38f, 4.9f), 0.025f, 6);
                c.Simetrico(s => c.Caja(chapa, new Vector3(s * 0.42f, 1.45f, 3.1f), new Vector3(0.5f, 0.05f, 0.32f), 0.015f, new Vector3(0f, s * 20f, 0f)));
            }
            else
            {
                c.Revolucion(Mat.Gris, new Vector3(0f, 1.45f, 3.15f), Eje.Z, 16, new Vector2(0.4f, 0f), new Vector2(0.42f, 0.3f), new Vector2(0.3f, 0.65f), new Vector2(0.02f, 0.85f));
                c.Anillo(Mat.MetalOscuro, new Vector3(0f, 1.45f, 3.3f), 0.4f, 0.06f, Eje.Z, 16, 5);
            }
            Motores(c, motores, an, chapa);
            // cola
            var raiz = new Vector3(0f, yc + 0.1f, -2.1f); var punta = new Vector3(0f, yc + 0.3f, zCola);
            float l = (punta - raiz).magnitude;
            c.Revolucion(chapa, (raiz + punta) * 0.5f, punta - raiz, 10, new Vector2(0.38f, -l * 0.5f), new Vector2(0.15f, l * 0.5f));
            Cola(c, cola, punta, chapa);
            Alas(c, f.Texto("alas", "cortas"), f.Texto("carga", "cohetes"), an, chapa);
            // rotor
            int palas = f.Entero("palas", 4);
            var cubo = new Vector3(0f, 3.45f, -0.75f);
            float alto = cola == "coaxial" ? 0.85f : 0f;
            c.Barra(Mat.Metal, new Vector3(0f, 2.4f, -0.75f), cubo + Vector3.up * alto, 0.12f, 10);
            c.Cono(chapa, new Vector3(0f, 2.75f, -0.75f), 0.42f, 0.2f, 0.4f, Eje.Y, 12);
            Rotor(c, "RotorPrincipal", cubo, radio, palas, 25f, 5f);
            if (cola == "coaxial") Rotor(c, "RotorSuperior", cubo + Vector3.up * alto, radio * 0.95f, palas, 25f + 180f / palas, -5f);
            if (f.Si("mastil"))
            {
                float y = cubo.y + alto;
                c.Barra(Mat.MetalOscuro, new Vector3(0f, y, -0.75f), new Vector3(0f, y + 0.4f, -0.75f), 0.07f, 8);
                c.Revolucion(chapa, new Vector3(0f, y + 0.55f, -0.75f), Eje.Y, 16, new Vector2(0.3f, -0.2f), new Vector2(0.62f, -0.05f), new Vector2(0.55f, 0.15f), new Vector2(0.02f, 0.3f));
            }
            Tren(c, f.Texto("tren", "ruedas"), an);
            Armas(c, f.Texto("armas", "canon"), an);
            c.Asiento(new Vector3(cabina == "lado" ? 0.38f : 0f, 2.0f, cabina == "lado" ? 0.8f : 1.6f));
            if (f.Entero("asientos", 2) > 1) c.Asiento(new Vector3(cabina == "lado" ? -0.38f : 0f, cabina == "lado" ? 2.0f : 2.3f, cabina == "lado" ? 0.8f : 0.2f));
            c.Colision(new Vector3(0f, 1.95f, 0.6f), new Vector3(an + 0.2f, 2.1f, 5.6f));
            c.Colision(new Vector3(0f, yc + 0.2f, (zCola - 2.2f) * 0.5f), new Vector3(0.6f, 0.8f, -zCola - 2.2f));
        }

        static void Motores(ConstructorDePieza c, string tipo, float an, Mat chapa)
        {
            if (tipo == "laterales")
                c.Simetrico(s =>
                {
                    float x = s * (an * 0.5f + 0.18f);
                    c.Casco(chapa, x, (-2.0f, 0.3f, 2.15f, 2.55f, 0.3f), (-1.5f, 0.55f, 2.05f, 2.7f, 0.28f), (-0.35f, 0.5f, 2.1f, 2.65f, 0.28f));
                    c.Cilindro(Mat.Negro, new Vector3(x, 2.38f, -0.32f), 0.18f, 0.08f, Eje.Z, 12);
                    c.Cono(Mat.MetalOscuro, new Vector3(x, 2.35f, -2.1f), 0.2f, 0.15f, 0.3f, Eje.Z, 12);
                });
            else if (tipo == "dorsal")
            {
                c.Casco(chapa, 0f, (-2.4f, 0.55f, 2.35f, 2.75f, 0.3f), (-1.6f, 0.95f, 2.35f, 3.05f, 0.28f), (-0.55f, 0.65f, 2.4f, 2.95f, 0.28f));
                c.Cilindro(Mat.MetalOscuro, new Vector3(0f, 2.55f, -2.48f), 0.2f, 0.25f, Eje.Z, 12);
                c.Simetrico(s => c.Caja(Mat.Negro, new Vector3(s * 0.4f, 2.75f, -0.85f), new Vector3(0.15f, 0.3f, 0.45f), 0.04f));
            }
            else
                c.Simetrico(s =>
                {
                    float x = s * (an * 0.5f + 0.55f);
                    c.Revolucion(chapa, new Vector3(x, 2.7f, -1.2f), Eje.Z, 14, new Vector2(0.2f, -0.95f), new Vector2(0.38f, -0.5f), new Vector2(0.38f, 0.55f), new Vector2(0.3f, 0.75f));
                    c.Cilindro(Mat.Negro, new Vector3(x, 2.7f, -0.42f), 0.23f, 0.06f, Eje.Z, 14);
                    c.Cono(Mat.Metal, new Vector3(x, 2.7f, -0.3f), 0.1f, 0.01f, 0.25f, Eje.Z, 10);
                    c.Cono(Mat.MetalOscuro, new Vector3(x, 2.7f, -2.3f), 0.15f, 0.2f, 0.3f, Eje.Z, 12);
                    c.Caja(chapa, new Vector3(s * (an * 0.5f + 0.15f), 2.5f, -1.2f), new Vector3(0.5f, 0.14f, 0.8f), 0.05f);
                });
        }

        static void Cola(ConstructorDePieza c, string tipo, Vector3 p, Mat chapa)
        {
            float y = p.y, z = p.z;
            if (tipo == "rotor" || tipo == "fenestron")
            {
                c.Perfil(chapa, new[] { new Vector2(z + 0.7f, y), new Vector2(z - 0.2f, y + 1.5f), new Vector2(z - 0.65f, y + 1.5f), new Vector2(z - 0.3f, y - 0.1f), new Vector2(z - 0.35f, y - 0.55f), new Vector2(z + 0.05f, y - 0.55f) }, 0.14f, 0f, 0.93f);
                c.Caja(chapa, new Vector3(0f, y, z + 0.8f), new Vector3(2.3f, 0.08f, 0.55f), 0.025f);
                if (tipo == "rotor")
                {
                    var o = new Vector3(-0.24f, y + 0.75f, z - 0.25f);
                    c.Barra(Mat.Metal, o, o + new Vector3(0.22f, 0f, 0f), 0.05f);
                    RotorCola(c, o, 0.95f, 4);
                }
                else
                {
                    var o = new Vector3(0f, y + 0.25f, z - 0.55f);
                    for (int i = 0; i < 16; i++)
                    {
                        float a = i * 22.5f;
                        c.Caja(chapa, o + Quaternion.Euler(a, 0f, 0f) * new Vector3(0f, 0.72f, 0f), new Vector3(0.32f, 0.3f, 0.32f), 0.03f, new Vector3(a, 0f, 0f));
                    }
                    c.Barra(Mat.Metal, o + Vector3.down * 0.6f, o + Vector3.up * 0.6f, 0.035f, 6);
                    RotorCola(c, o, 0.54f, 7);
                }
            }
            else if (tipo == "hache")
            {
                c.Caja(chapa, new Vector3(0f, y, z + 0.2f), new Vector3(2.8f, 0.1f, 0.7f), 0.03f);
                c.Simetrico(s => c.Perfil(chapa, new[] { new Vector2(z + 0.65f, y - 0.5f), new Vector2(z + 0.15f, y + 1.1f), new Vector2(z - 0.45f, y + 1.1f), new Vector2(z - 0.2f, y - 0.5f) }, 0.11f, s * 1.42f, 0.93f));
                var o = new Vector3(0f, y, z - 0.35f);
                var g = c.NuevoGrupo("HeliceEmpuje", o, Mov.Giro, Vector3.forward, 16f);
                c.En(g, () =>
                {
                    c.Cono(Mat.MetalOscuro, o + Vector3.back * 0.08f, 0.02f, 0.14f, 0.25f, Eje.Z, 10);
                    for (int i = 0; i < 4; i++) { float a = 45f + i * 90f; c.Caja(Mat.Negro, o + Quaternion.Euler(0f, 0f, a) * new Vector3(0.5f, 0f, 0f), new Vector3(1.0f, 0.16f, 0.04f), 0.012f, new Vector3(0f, 0f, a)); }
                });
            }
            else
            {
                c.Perfil(chapa, new[] { new Vector2(z + 0.9f, y), new Vector2(z - 0.15f, y + 1.3f), new Vector2(z - 0.6f, y + 1.3f), new Vector2(z - 0.4f, y - 0.6f), new Vector2(z + 0.1f, y - 0.6f) }, 0.14f, 0f, 0.93f);
                c.Caja(chapa, new Vector3(0f, y, z + 0.6f), new Vector3(2.4f, 0.09f, 0.6f), 0.03f);
                c.Simetrico(s => c.Caja(chapa, new Vector3(s * 1.2f, y + 0.25f, z + 0.55f), new Vector3(0.09f, 0.8f, 0.55f), 0.03f));
            }
        }

        static void RotorCola(ConstructorDePieza c, Vector3 p, float r, int palas)
        {
            var g = c.NuevoGrupo("RotorCola", p, Mov.Giro, Vector3.right, 16f);
            c.En(g, () =>
            {
                c.Cilindro(Mat.MetalOscuro, p, 0.11f, 0.14f, Eje.X, 10);
                for (int i = 0; i < palas; i++)
                {
                    float a = 30f + i * 360f / palas;
                    c.Caja(Mat.Negro, p + Quaternion.Euler(a, 0f, 0f) * new Vector3(0f, 0f, r * 0.5f), new Vector3(0.03f, 0.14f, r), 0.01f, new Vector3(a, 0f, 0f));
                }
            });
        }

        static void Rotor(ConstructorDePieza c, string nombre, Vector3 cubo, float r, int palas, float fase, float vps)
        {
            var g = c.NuevoGrupo(nombre, cubo, Mov.Giro, Vector3.up, vps);
            c.En(g, () =>
            {
                c.Cilindro(Mat.MetalOscuro, cubo, 0.24f, 0.2f, Eje.Y, 12);
                c.Cupula(Mat.Metal, cubo + Vector3.up * 0.09f, 0.17f, 0.16f, 12, 3);
                for (int i = 0; i < palas; i++)
                {
                    float a = fase + i * 360f / palas;
                    var q = Quaternion.Euler(0f, a, 0f);
                    c.Barra(Mat.Metal, cubo, cubo + q * new Vector3(0.75f, 0f, 0f), 0.07f, 6);
                    c.Caja(Mat.Negro, cubo + q * new Vector3((r + 0.55f) * 0.5f, 0f, 0f), new Vector3(r - 0.55f, 0.05f, 0.34f), 0.014f, new Vector3(0f, a, 0f));
                    c.Caja(Mat.Amarillo, cubo + q * new Vector3(r + 0.12f, 0f, 0f), new Vector3(0.25f, 0.055f, 0.34f), 0.014f, new Vector3(0f, a, 0f));
                }
            });
        }

        static void Alas(ConstructorDePieza c, string alas, string carga, float an, Mat chapa)
        {
            if (alas == "ninguna") return;
            float span = alas == "largas" ? 3.0f : 1.9f, y = 1.75f;
            c.Simetrico(s =>
            {
                c.Planta(chapa, new[] { new Vector2(s * an * 0.35f, -1.35f), new Vector2(s * span, -1.25f), new Vector2(s * span, -0.65f), new Vector2(s * an * 0.35f, -0.25f) }, 0.14f, y, 0.93f);
                if (alas == "dobles") c.Planta(chapa, new[] { new Vector2(s * an * 0.3f, 0.9f), new Vector2(s * 1.35f, 0.95f), new Vector2(s * 1.35f, 1.35f), new Vector2(s * an * 0.3f, 1.65f) }, 0.1f, 1.35f, 0.93f);
                if (alas == "largas") c.Caja(chapa, new Vector3(s * span, y + 0.2f, -0.98f), new Vector3(0.09f, 0.5f, 0.65f), 0.03f);
                int n = alas == "largas" ? 2 : 1;
                for (int i = 0; i < n; i++)
                {
                    float x = s * (alas == "largas" ? 1.45f + i * 0.95f : span - 0.3f);
                    string tipo = carga == "mixto" ? (i == 0 ? "cohetes" : "misiles") : carga;
                    Pilon(c, tipo, new Vector3(x, y, -0.9f), s);
                    if (carga == "mixto" && n == 1) Pilon(c, "misiles", new Vector3(s * (an * 0.5f + 0.35f), y, -0.9f), s);
                }
                if (alas == "dobles") Pilon(c, "misiles", new Vector3(s * 1.15f, 1.35f, 1.2f), s);
            });
        }

        static void Pilon(ConstructorDePieza c, string tipo, Vector3 p, float s)
        {
            if (tipo == "ninguna") return;
            c.Caja(Mat.MetalOscuro, p + Vector3.down * 0.17f, new Vector3(0.08f, 0.26f, 0.5f), 0.02f);
            var o = p + Vector3.down * 0.52f;
            if (tipo == "cohetes")
            {
                c.Cilindro(Mat.Oliva, o, 0.29f, 1.2f, Eje.Z, 14);
                c.Cilindro(Mat.Negro, o + Vector3.forward * 0.605f, 0.25f, 0.02f, Eje.Z, 14);
                for (int i = 0; i < 6; i++) c.Cilindro(Mat.Laton, o + Quaternion.Euler(0f, 0f, i * 60f) * new Vector3(0.15f, 0f, 0f) + Vector3.forward * 0.63f, 0.055f, 0.04f, Eje.Z, 7);
            }
            else if (tipo == "misiles")
            {
                c.Caja(Mat.MetalOscuro, o + Vector3.up * 0.17f, new Vector3(0.5f, 0.09f, 0.55f), 0.02f);
                for (int k = 0; k < 4; k++)
                {
                    var m = o + new Vector3((k % 2 == 0 ? -0.15f : 0.15f), k < 2 ? 0.03f : -0.24f, 0f);
                    c.Cilindro(Mat.Gris, m, 0.1f, 1.25f, Eje.Z, 8);
                    c.Cono(Mat.Rojo, m + Vector3.forward * 0.72f, 0.1f, 0.02f, 0.2f, Eje.Z, 8);
                    c.Caja(Mat.Gris, m + Vector3.back * 0.52f, new Vector3(0.28f, 0.025f, 0.16f), 0f);
                }
            }
            else
            {
                c.Revolucion(Mat.Gris, o, Eje.Z, 14, new Vector2(0.02f, -1.1f), new Vector2(0.3f, -0.6f), new Vector2(0.33f, 0.5f), new Vector2(0.02f, 1.1f));
                c.Anillo(Mat.Amarillo, o, 0.325f, 0.06f, Eje.Z, 14, 5);
            }
        }

        static void Tren(ConstructorDePieza c, string tipo, float an)
        {
            if (tipo == "patines")
                c.Simetrico(s =>
                {
                    c.Cable(Mat.MetalOscuro, 0.07f, 8, new Vector3(s * 1.1f, 0.07f, -1.7f), new Vector3(s * 1.1f, 0.07f, 1.7f), new Vector3(s * 1.1f, 0.32f, 2.15f));
                    c.Cable(Mat.Metal, 0.06f, 8, new Vector3(s * 1.1f, 0.08f, 0.9f), new Vector3(s * 0.85f, 0.65f, 0.9f), new Vector3(s * 0.35f, Piso + 0.1f, 0.9f));
                    c.Cable(Mat.Metal, 0.06f, 8, new Vector3(s * 1.1f, 0.08f, -0.9f), new Vector3(s * 0.85f, 0.65f, -0.9f), new Vector3(s * 0.35f, Piso + 0.1f, -0.9f));
                });
            else if (tipo == "ruedas")
            {
                c.Simetrico(s =>
                {
                    c.Barra(Mat.Metal, new Vector3(s * an * 0.45f, Piso + 0.35f, 0.9f), new Vector3(s * 1.05f, 0.4f, 0.55f), 0.09f);
                    c.Barra(Mat.Metal, new Vector3(s * an * 0.45f, Piso + 0.1f, -0.2f), new Vector3(s * 1.05f, 0.4f, 0.55f), 0.055f);
                    c.Rueda("Rueda_" + (s < 0 ? "I" : "D"), new Vector3(s * 1.17f, 0.4f, 0.55f), 0.4f, 0.22f);
                });
                c.Barra(Mat.Metal, new Vector3(0f, 1.95f, -2.9f), new Vector3(0f, 0.3f, -3.3f), 0.1f);
                c.Barra(Mat.Metal, new Vector3(0f, 1.75f, -2.0f), new Vector3(0f, 0.75f, -3.18f), 0.06f);
                c.Rueda("Rueda_C", new Vector3(0f, 0.28f, -3.3f), 0.28f, 0.18f);
            }
            else
            {
                // tren retraido: carenas laterales y apoyos cortos
                c.Simetrico(s =>
                {
                    c.Casco(Mat.Acento, s * (an * 0.5f + 0.12f), (-1.4f, 0.2f, Piso, Piso + 0.35f, 0.3f), (-0.6f, 0.5f, Piso - 0.2f, Piso + 0.5f, 0.3f), (0.9f, 0.45f, Piso - 0.15f, Piso + 0.45f, 0.3f), (1.8f, 0.15f, Piso + 0.1f, Piso + 0.3f, 0.3f));
                    c.Rueda("Rueda_" + (s < 0 ? "I" : "D"), new Vector3(s * (an * 0.5f + 0.12f), Piso - 0.2f, 0.2f), 0.28f, 0.2f);
                });
                c.Rueda("Rueda_C", new Vector3(0f, Piso - 0.2f, 2.3f), 0.28f, 0.16f);
            }
        }

        static void Armas(ConstructorDePieza c, string armas, float an)
        {
            if (armas == "canon" || armas == "ambas")
            {
                var p = new Vector3(0f, 0.8f, 2.35f);
                c.Cilindro(Mat.MetalOscuro, new Vector3(0f, 0.98f, 2.35f), 0.28f, 0.22f, Eje.Y, 14);
                var (piv, cano) = c.Torreta(p, p + new Vector3(0f, -0.04f, 0.3f));
                c.En(piv, () => { c.Caja(Mat.MetalOscuro, p, new Vector3(0.34f, 0.3f, 0.65f), 0.08f); c.Caja(Mat.Laton, p + new Vector3(0f, 0.02f, -0.42f), new Vector3(0.24f, 0.2f, 0.22f), 0.04f); });
                c.En(cano, () =>
                {
                    c.Tubo(Mat.Negro, p + new Vector3(0f, -0.04f, 1.05f), 0.085f, 0.05f, 1.5f, Eje.Z, 12);
                    c.Cilindro(Mat.MetalOscuro, p + new Vector3(0f, -0.04f, 1.75f), 0.12f, 0.2f, Eje.Z, 10);
                });
                c.Boca(p + new Vector3(0f, -0.04f, 1.9f));
            }
            if (armas == "metralleta" || armas == "ambas")
            {
                bool sola = armas == "metralleta";
                var p = sola ? new Vector3(0f, 0.8f, 2.35f) : new Vector3(an * 0.5f + 0.22f, 1.45f, 1.9f);
                Grupo piv, cano;
                if (sola) (piv, cano) = c.Torreta(p, p + new Vector3(0f, -0.04f, 0.25f), true);
                else
                {
                    var mount = c.NuevoGrupo("MetralletaMount", p);
                    piv = c.NuevoGrupo("MetralletaPivot", p, padre: mount);
                    cano = c.NuevoGrupo("MetralletaBarrel", p + Vector3.forward * 0.25f, Mov.Retroceso, Vector3.back, 0.08f, piv);
                    c.Barra(Mat.MetalOscuro, new Vector3(an * 0.3f, 1.45f, 1.9f), p, 0.07f);
                }
                if (sola) c.Cilindro(Mat.MetalOscuro, new Vector3(0f, 0.98f, 2.35f), 0.22f, 0.18f, Eje.Y, 12);
                c.En(piv, () => c.Caja(Mat.MetalOscuro, p, new Vector3(0.3f, 0.3f, 0.5f), 0.1f));
                c.En(cano, () =>
                {
                    for (int i = 0; i < 3; i++) c.Barra(Mat.Negro, p + Quaternion.Euler(0f, 0f, i * 120f) * new Vector3(0f, 0.065f, 0f) + Vector3.forward * 0.2f, p + Quaternion.Euler(0f, 0f, i * 120f) * new Vector3(0f, 0.065f, 0f) + Vector3.forward * 1.25f, 0.035f, 7);
                    c.Cilindro(Mat.Metal, p + Vector3.forward * 1.05f, 0.12f, 0.06f, Eje.Z, 10);
                });
                if (sola) c.Boca(p + Vector3.forward * 1.3f);
            }
        }
    }
}
