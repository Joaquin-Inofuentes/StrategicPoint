using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Helicoptero ligero. E: cabina(burbuja|gota|utilitaria|abierta), cola(viga|celosia|carenada), antipar(rotor|fenestron|soplado|coaxial),
    // tren(patines|ruedas|flotadores), palas(2..5), estab(ninguno|te|uve|hache), equipo(ninguno|camilla|reflector|tanques|gancho|fumigador), armas.
    [FamiliaMil("helicopteros_ligeros", "aire")]
    public sealed class Familia_HelicopterosLigeros : IFamiliaDePieza
    {
        const float Piso = 0.75f;

        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            var chapa = Mat.Acento;
            string cabina = f.Texto("cabina", "gota"), cola = f.Texto("cola", "viga"), antipar = f.Texto("antipar", "rotor");
            float zCola = -f.Num("largocola", 5.2f), radio = f.Num("rotor", 4.1f);
            Cabina(c, cabina, chapa);
            float yc = 1.85f;
            // cola
            var raiz = new Vector3(0f, yc, -1.1f); var punta = new Vector3(0f, yc + 0.15f, zCola);
            if (cola == "celosia")
            {
                Vector3[] a = { new Vector3(-0.35f, yc - 0.3f, -1.1f), new Vector3(0.35f, yc - 0.3f, -1.1f), new Vector3(0f, yc + 0.3f, -1.1f) };
                Vector3[] b = { punta + new Vector3(-0.08f, -0.08f, 0f), punta + new Vector3(0.08f, -0.08f, 0f), punta + new Vector3(0f, 0.08f, 0f) };
                for (int i = 0; i < 3; i++)
                {
                    c.Barra(Mat.MetalOscuro, a[i], b[i], 0.045f, 6);
                    for (int k = 0; k < 6; k++)
                        c.Barra(Mat.Metal, Vector3.Lerp(a[i], b[i], k / 6f), Vector3.Lerp(a[(i + 1) % 3], b[(i + 1) % 3], (k + 1) / 6f), 0.022f, 5);
                }
                c.Barra(Mat.Metal, raiz + new Vector3(0f, 0.36f, 0f), punta + new Vector3(0f, 0.14f, 0f), 0.03f, 6);
            }
            else if (cola == "carenada")
                c.Casco(chapa, 0f, (zCola, 0.22f, punta.y - 0.18f, punta.y + 0.2f, 0.3f), (zCola * 0.55f, 0.42f, yc - 0.28f, yc + 0.34f, 0.3f), (-1.0f, 0.95f, yc - 0.65f, yc + 0.45f, 0.28f));
            else
            {
                c.Revolucion(chapa, (raiz + punta) * 0.5f, punta - raiz, 12, new Vector2(0.26f, -(punta - raiz).magnitude * 0.5f), new Vector2(0.11f, (punta - raiz).magnitude * 0.5f));
                for (int i = 1; i <= 3; i++) c.Anillo(Mat.MetalOscuro, Vector3.Lerp(raiz, punta, i * 0.25f), 0.25f - i * 0.035f, 0.035f, Eje.Z, 12, 5);
            }
            Antipar(c, antipar, punta, chapa);
            Estabilizador(c, f.Texto("estab", "ninguno"), antipar, punta, chapa);
            // rotor principal
            int palas = f.Entero("palas", 2);
            var cubo = new Vector3(0f, 3.0f, -0.25f);
            c.Barra(Mat.Metal, new Vector3(0f, 2.3f, -0.25f), cubo + Vector3.up * (antipar == "coaxial" ? 0.7f : 0f), 0.085f, 10);
            c.Simetrico(s => c.Barra(Mat.MetalOscuro, new Vector3(s * 0.4f, 2.2f, -0.55f), new Vector3(0f, 2.75f, -0.25f), 0.035f, 6));
            Rotor(c, "RotorPrincipal", cubo, radio, palas, 20f, 6f);
            if (antipar == "coaxial") Rotor(c, "RotorSuperior", cubo + Vector3.up * 0.7f, radio * 0.94f, palas, 20f + 180f / palas, -6f);
            Tren(c, f.Texto("tren", "patines"));
            Equipo(c, f.Texto("equipo", "ninguno"), chapa);
            // luces y antena
            c.Esfera(Mat.LuzRoja, new Vector3(0f, punta.y + 0.2f, zCola + 0.1f), 0.07f, 8, 4);
            c.Barra(Mat.MetalOscuro, new Vector3(0f, 2.2f, -1.0f), new Vector3(0f, 2.75f, -1.35f), 0.015f, 5);
            if (f.Texto("armas", "ninguna") == "metralleta")
            {
                var p = new Vector3(0f, 0.55f, 1.55f);
                c.Barra(Mat.MetalOscuro, new Vector3(0f, Piso + 0.05f, 1.55f), p, 0.07f);
                var (piv, cano) = c.Torreta(p, p + new Vector3(0f, -0.05f, 0.2f), true);
                c.En(piv, () => { c.Caja(Mat.MetalOscuro, p + Vector3.down * 0.06f, new Vector3(0.28f, 0.2f, 0.42f), 0.05f); c.Caja(Mat.Laton, p + new Vector3(0.2f, -0.06f, 0f), new Vector3(0.1f, 0.18f, 0.24f), 0.02f); });
                c.En(cano, () => c.Simetrico(s => c.Tubo(Mat.Negro, p + new Vector3(s * 0.06f, -0.06f, 0.6f), 0.035f, 0.018f, 0.8f, Eje.Z, 8)));
                c.Boca(p + new Vector3(0f, -0.06f, 1.02f));
            }
            c.Asiento(new Vector3(0.36f, Piso + 0.45f, 0.7f));
            if (f.Entero("asientos", 2) > 1) c.Asiento(new Vector3(-0.36f, Piso + 0.45f, 0.7f));
            for (int i = 2; i < f.Entero("asientos", 2); i++) c.Asiento(new Vector3(i == 2 ? 0.36f : -0.36f, Piso + 0.45f, -0.3f));
            c.Colision(new Vector3(0f, 1.5f, 0.4f), new Vector3(1.9f, 2.0f, 3.4f));
            c.Colision(new Vector3(0f, yc, (zCola - 1.3f) * 0.5f), new Vector3(0.5f, 0.6f, -zCola - 1.3f));
        }

        static void Asientos(ConstructorDePieza c, float z)
        {
            c.Simetrico(s =>
            {
                c.Caja(Mat.Negro, new Vector3(s * 0.36f, Piso + 0.35f, z), new Vector3(0.45f, 0.12f, 0.45f), 0.05f);
                c.Caja(Mat.Negro, new Vector3(s * 0.36f, Piso + 0.68f, z - 0.25f), new Vector3(0.45f, 0.62f, 0.1f), 0.04f, new Vector3(-8f, 0f, 0f));
            });
        }

        void Cabina(ConstructorDePieza c, string tipo, Mat chapa)
        {
            if (tipo == "burbuja")
            {
                c.Casco(Mat.Vidrio, 0f, (0.1f, 1.7f, Piso + 0.25f, 2.45f, 0.29f), (0.9f, 1.8f, Piso + 0.15f, 2.4f, 0.29f), (1.65f, 1.45f, Piso + 0.22f, 2.1f, 0.29f), (2.05f, 0.75f, Piso + 0.45f, 1.7f, 0.29f));
                c.Casco(chapa, 0f, (-0.3f, 1.3f, Piso, 1.75f, 0.2f), (0.2f, 1.7f, Piso, Piso + 0.4f, 0.25f), (1.6f, 1.4f, Piso, Piso + 0.35f, 0.25f), (2.05f, 0.7f, Piso + 0.25f, Piso + 0.5f, 0.25f));
                c.Cable(chapa, 0.035f, 6, new Vector3(0f, 1.7f, 2.08f), new Vector3(0f, 2.13f, 1.66f), new Vector3(0f, 2.43f, 0.9f), new Vector3(0f, 2.48f, 0.05f));
                // motor a la vista y deposito
                c.Caja(Mat.MetalOscuro, new Vector3(0f, 1.6f, -0.65f), new Vector3(0.75f, 0.7f, 0.7f), 0.12f);
                c.Simetrico(s => c.Cilindro(chapa, new Vector3(s * 0.55f, 2.05f, -0.45f), 0.25f, 0.8f, Eje.Z, 12));
                c.Cilindro(Mat.Metal, new Vector3(0f, 1.6f, -1.1f), 0.2f, 0.3f, Eje.Z, 10);
            }
            else if (tipo == "gota")
            {
                c.Casco(chapa, 0f, (-1.4f, 0.8f, 1.35f, 2.25f, 0.3f), (-0.5f, 1.65f, Piso, 2.4f, 0.28f), (0.8f, 1.7f, Piso, 1.7f, 0.22f), (1.8f, 1.35f, Piso + 0.08f, 1.55f, 0.28f), (2.45f, 0.45f, Piso + 0.35f, 1.15f, 0.3f));
                c.Casco(Mat.Vidrio, 0f, (-0.2f, 1.45f, 1.6f, 2.36f, 0.28f), (0.8f, 1.6f, 1.55f, 2.3f, 0.28f), (1.7f, 1.22f, 1.45f, 1.95f, 0.28f), (2.25f, 0.6f, 1.15f, 1.4f, 0.28f));
                c.Simetrico(s => { c.Barra(chapa, new Vector3(s * 0.79f, 1.66f, 0.35f), new Vector3(s * 0.56f, 2.3f, 0.35f), 0.045f); c.Caja(Mat.Negro, new Vector3(s * 0.855f, 1.4f, 0.1f), new Vector3(0.02f, 0.06f, 0.22f)); });
                c.Cable(chapa, 0.03f, 6, new Vector3(0f, 2.37f, -0.2f), new Vector3(0f, 2.31f, 0.8f), new Vector3(0f, 1.96f, 1.7f), new Vector3(0f, 1.4f, 2.27f));
                c.Caja(chapa, new Vector3(0f, 2.42f, -0.6f), new Vector3(0.8f, 0.3f, 1.1f), 0.12f);
                c.Cilindro(Mat.Negro, new Vector3(0f, 2.4f, -1.2f), 0.14f, 0.2f, Eje.Z, 12);
            }
            else if (tipo == "utilitaria")
            {
                c.Casco(chapa, 0f, (-1.5f, 1.3f, 1.1f, 2.25f, 0.18f), (-0.9f, 1.85f, Piso, 2.35f, 0.12f), (1.45f, 1.85f, Piso, 2.35f, 0.12f), (2.2f, 1.5f, Piso, 1.6f, 0.2f), (2.45f, 1.0f, Piso + 0.15f, 1.3f, 0.25f));
                c.Frente(Mat.Vidrio, new[] { new Vector2(-0.68f, 1.58f), new Vector2(0.68f, 1.58f), new Vector2(0.6f, 2.18f), new Vector2(-0.6f, 2.18f) }, 0.55f, 1.62f);
                c.Simetrico(s =>
                {
                    c.Caja(Mat.Vidrio, new Vector3(s * 0.92f, 1.8f, 0.9f), new Vector3(0.04f, 0.6f, 0.65f), 0.015f);
                    c.Caja(Mat.MetalOscuro, new Vector3(s * 0.925f, 1.5f, -0.15f), new Vector3(0.04f, 1.25f, 1.05f), 0.015f);
                    c.Caja(Mat.Vidrio, new Vector3(s * 0.95f, 1.8f, -0.15f), new Vector3(0.03f, 0.5f, 0.6f), 0.01f);
                    c.Barra(Mat.Metal, new Vector3(s * 0.96f, 2.18f, -0.9f), new Vector3(s * 0.96f, 2.18f, 0.55f), 0.025f, 6);
                });
                c.Caja(chapa, new Vector3(0f, 2.5f, -0.35f), new Vector3(1.2f, 0.36f, 1.8f), 0.14f);
                c.Simetrico(s => c.Cilindro(Mat.MetalOscuro, new Vector3(s * 0.36f, 2.5f, -1.3f), 0.15f, 0.3f, Eje.Z, 12));
            }
            else
            {
                c.Planta(chapa, new[] { new Vector2(-0.75f, -0.9f), new Vector2(0.75f, -0.9f), new Vector2(0.75f, 1.4f), new Vector2(0.3f, 2.0f), new Vector2(-0.3f, 2.0f), new Vector2(-0.75f, 1.4f) }, 0.18f, Piso + 0.09f, 0.94f);
                Asientos(c, 0.6f);
                c.Simetrico(s =>
                {
                    c.Cable(Mat.MetalOscuro, 0.045f, 8, new Vector3(s * 0.7f, Piso + 0.1f, 1.3f), new Vector3(s * 0.62f, 2.15f, 0.65f), new Vector3(s * 0.55f, 2.3f, -0.7f), new Vector3(s * 0.6f, Piso + 0.1f, -0.85f));
                    c.Barra(Mat.MetalOscuro, new Vector3(s * 0.6f, Piso + 0.15f, -0.85f), new Vector3(s * 0.55f, 2.3f, -0.7f), 0.03f, 6);
                });
                c.Barra(Mat.MetalOscuro, new Vector3(-0.62f, 2.15f, 0.65f), new Vector3(0.62f, 2.15f, 0.65f), 0.04f);
                c.Barra(Mat.MetalOscuro, new Vector3(-0.55f, 2.3f, -0.7f), new Vector3(0.55f, 2.3f, -0.7f), 0.04f);
                c.Perfil(Mat.Vidrio, new[] { new Vector2(1.55f, Piso + 0.18f), new Vector2(1.95f, Piso + 0.18f), new Vector2(1.5f, 1.55f), new Vector2(1.38f, 1.52f) }, 0.9f);
                c.Caja(Mat.MetalOscuro, new Vector3(0f, 1.5f, -0.65f), new Vector3(0.8f, 0.75f, 0.65f), 0.14f);
                c.Cilindro(chapa, new Vector3(0f, 2.05f, -0.6f), 0.28f, 0.95f, Eje.X, 14);
                c.Cable(Mat.Laton, 0.07f, 8, new Vector3(0.3f, 1.35f, -0.9f), new Vector3(0.45f, 1.35f, -1.25f), new Vector3(0.45f, 1.7f, -1.5f));
                return;
            }
            Asientos(c, 0.6f);
        }

        static void Rotor(ConstructorDePieza c, string nombre, Vector3 cubo, float r, int palas, float fase, float vps)
        {
            var g = c.NuevoGrupo(nombre, cubo, Mov.Giro, Vector3.up, vps);
            c.En(g, () =>
            {
                c.Cilindro(Mat.MetalOscuro, cubo, 0.18f, 0.16f, Eje.Y, 10);
                c.Cupula(Mat.Metal, cubo + Vector3.up * 0.07f, 0.13f, 0.14f, 10, 3);
                for (int i = 0; i < palas; i++)
                {
                    float a = fase + i * 360f / palas;
                    var q = Quaternion.Euler(0f, a, 0f);
                    c.Barra(Mat.Metal, cubo, cubo + q * new Vector3(0.6f, 0f, 0f), 0.05f, 6);
                    c.Caja(Mat.Negro, cubo + q * new Vector3((r + 0.45f) * 0.5f, 0f, 0f), new Vector3(r - 0.45f, 0.04f, 0.27f), 0.012f, new Vector3(0f, a, 0f));
                    c.Caja(Mat.Amarillo, cubo + q * new Vector3(r + 0.1f, 0f, 0f), new Vector3(0.22f, 0.045f, 0.27f), 0.012f, new Vector3(0f, a, 0f));
                }
            });
        }

        static void RotorCola(ConstructorDePieza c, Vector3 p, float r, int palas)
        {
            var g = c.NuevoGrupo("RotorCola", p, Mov.Giro, Vector3.right, 18f);
            c.En(g, () =>
            {
                c.Cilindro(Mat.MetalOscuro, p, 0.09f, 0.12f, Eje.X, 8);
                for (int i = 0; i < palas; i++)
                {
                    float a = 25f + i * 360f / palas;
                    var q = Quaternion.Euler(a, 0f, 0f);
                    c.Caja(Mat.Negro, p + q * new Vector3(0f, 0f, r * 0.5f), new Vector3(0.025f, 0.13f, r), 0.008f, new Vector3(a, 0f, 0f));
                    c.Caja(Mat.Blanco, p + q * new Vector3(0f, 0f, r), new Vector3(0.03f, 0.135f, 0.12f), 0.008f, new Vector3(a, 0f, 0f));
                }
            });
        }

        static void Antipar(ConstructorDePieza c, string tipo, Vector3 p, Mat chapa)
        {
            float y = p.y, z = p.z;
            if (tipo == "rotor")
            {
                c.Perfil(chapa, new[] { new Vector2(z + 0.45f, y), new Vector2(z - 0.1f, y + 1.05f), new Vector2(z - 0.42f, y + 1.05f), new Vector2(z - 0.15f, y - 0.05f), new Vector2(z - 0.2f, y - 0.55f), new Vector2(z + 0.05f, y - 0.55f) }, 0.12f, 0f, 0.93f);
                c.Barra(Mat.Metal, p, p + new Vector3(0.22f, 0f, 0f), 0.045f);
                RotorCola(c, p + new Vector3(0.24f, 0f, 0f), 0.82f, 2);
            }
            else if (tipo == "fenestron")
            {
                var o = new Vector3(0f, y + 0.12f, z - 0.45f);
                // aro hueco por segmentos (Tubo/Anillo dibujan una tapa interior)
                for (int i = 0; i < 16; i++)
                {
                    float a = i * 22.5f;
                    c.Caja(chapa, o + Quaternion.Euler(a, 0f, 0f) * new Vector3(0f, 0.65f, 0f), new Vector3(0.3f, 0.26f, 0.29f), 0.03f, new Vector3(a, 0f, 0f));
                }
                c.Perfil(chapa, new[] { new Vector2(z, y + 0.65f), new Vector2(z - 0.8f, y + 1.55f), new Vector2(z - 1.15f, y + 1.55f), new Vector2(z - 0.9f, y + 0.7f) }, 0.14f, 0f, 0.93f);
                c.Barra(Mat.Metal, o + Vector3.down * 0.53f, o + Vector3.up * 0.53f, 0.03f, 6);
                RotorCola(c, o, 0.46f, 6);
            }
            else if (tipo == "soplado")
            {
                c.Cilindro(chapa, p + new Vector3(0f, 0f, -0.15f), 0.3f, 0.55f, Eje.Z, 14);
                c.Simetrico(s => c.Repetir(3, i => c.Caja(Mat.Negro, p + new Vector3(s * 0.29f, -0.1f + i * 0.1f, -0.2f), new Vector3(0.04f, 0.055f, 0.34f), 0.008f)));
                c.Cono(Mat.MetalOscuro, p + new Vector3(0f, 0f, -0.55f), 0.1f, 0.3f, 0.25f, Eje.Z, 14);
            }
            else
            {
                c.Cono(chapa, p + new Vector3(0f, 0f, -0.2f), 0.03f, 0.13f, 0.4f, Eje.Z, 10);
                c.Caja(chapa, p + new Vector3(0f, 0f, 0.2f), new Vector3(1.7f, 0.08f, 0.55f), 0.025f);
                c.Simetrico(s => c.Perfil(chapa, new[] { new Vector2(z + 0.5f, y - 0.3f), new Vector2(z + 0.1f, y + 0.85f), new Vector2(z - 0.35f, y + 0.85f), new Vector2(z - 0.05f, y - 0.3f) }, 0.09f, s * 0.88f, 0.93f));
            }
        }

        static void Estabilizador(ConstructorDePieza c, string tipo, string antipar, Vector3 p, Mat chapa)
        {
            float y = p.y, z = p.z;
            if (tipo == "te") c.Caja(chapa, new Vector3(0f, y + (antipar == "fenestron" ? 1.55f : 1.05f), z - (antipar == "fenestron" ? 0.95f : 0.25f)), new Vector3(2.1f, 0.08f, 0.45f), 0.025f);
            else if (tipo == "uve") c.Simetrico(s => c.Caja(chapa, new Vector3(s * 0.55f, y + 0.35f, z + 1.1f), new Vector3(1.15f, 0.07f, 0.42f), 0.02f, new Vector3(0f, s * 14f, s * 35f)));
            else if (tipo == "hache")
            {
                c.Caja(chapa, new Vector3(0f, y - 0.05f, z + 1.25f), new Vector3(1.9f, 0.07f, 0.42f), 0.022f);
                c.Simetrico(s => c.Caja(chapa, new Vector3(s * 0.96f, y + 0.08f, z + 1.2f), new Vector3(0.07f, 0.65f, 0.45f), 0.022f));
            }
        }

        static void Tren(ConstructorDePieza c, string tipo)
        {
            if (tipo == "ruedas")
            {
                c.Simetrico(s =>
                {
                    c.Barra(Mat.Metal, new Vector3(s * 0.6f, Piso + 0.15f, -0.4f), new Vector3(s * 1.2f, 0.3f, -0.55f), 0.07f);
                    c.Barra(Mat.Metal, new Vector3(s * 0.6f, Piso + 0.1f, 0.3f), new Vector3(s * 1.17f, 0.32f, -0.5f), 0.04f);
                    c.Rueda("Rueda_" + (s < 0 ? "I" : "D"), new Vector3(s * 1.28f, 0.3f, -0.55f), 0.3f, 0.18f);
                });
                c.Barra(Mat.Metal, new Vector3(0f, Piso + 0.1f, 1.6f), new Vector3(0f, 0.22f, 1.75f), 0.055f);
                c.Rueda("Rueda_N", new Vector3(0f, 0.22f, 1.75f), 0.22f, 0.16f);
            }
            else if (tipo == "flotadores")
            {
                c.Simetrico(s =>
                {
                    c.Revolucion(Mat.Naranja, new Vector3(s * 1.15f, 0.34f, 0.35f), Eje.Z, 14, new Vector2(0.06f, -2.0f), new Vector2(0.3f, -1.5f), new Vector2(0.34f, 1.2f), new Vector2(0.24f, 1.8f), new Vector2(0.05f, 2.15f));
                    for (int i = 0; i < 3; i++) c.Anillo(Mat.MetalOscuro, new Vector3(s * 1.15f, 0.34f, -0.7f + i * 0.9f), 0.335f, 0.04f, Eje.Z, 14, 5);
                    c.Barra(Mat.Metal, new Vector3(s * 0.55f, Piso + 0.1f, 1.1f), new Vector3(s * 1.1f, 0.55f, 1.1f), 0.05f);
                    c.Barra(Mat.Metal, new Vector3(s * 0.55f, Piso + 0.1f, -0.5f), new Vector3(s * 1.1f, 0.55f, -0.5f), 0.05f);
                });
            }
            else
            {
                c.Simetrico(s =>
                {
                    c.Cable(Mat.Metal, 0.06f, 8, new Vector3(s * 0.95f, 0.06f, -1.25f), new Vector3(s * 0.95f, 0.06f, 1.65f), new Vector3(s * 0.95f, 0.28f, 2.05f));
                    c.Cable(Mat.MetalOscuro, 0.05f, 8, new Vector3(s * 0.95f, 0.07f, 0.95f), new Vector3(s * 0.8f, 0.5f, 0.95f), new Vector3(s * 0.4f, Piso + 0.1f, 0.95f));
                    c.Cable(Mat.MetalOscuro, 0.05f, 8, new Vector3(s * 0.95f, 0.07f, -0.5f), new Vector3(s * 0.8f, 0.5f, -0.5f), new Vector3(s * 0.4f, Piso + 0.1f, -0.5f));
                });
            }
        }

        static void Equipo(ConstructorDePieza c, string tipo, Mat chapa)
        {
            if (tipo == "camilla")
                c.Simetrico(s =>
                {
                    float x = s * 1.22f;
                    c.Casco(Mat.Blanco, x, (-0.8f, 0.4f, 0.95f, 1.35f, 0.3f), (1.1f, 0.5f, 0.95f, 1.45f, 0.3f), (1.45f, 0.25f, 1.05f, 1.3f, 0.3f));
                    c.Caja(Mat.Rojo, new Vector3(x + s * 0.25f, 1.18f, 0.2f), new Vector3(0.03f, 0.1f, 0.34f));
                    c.Caja(Mat.Rojo, new Vector3(x + s * 0.25f, 1.18f, 0.2f), new Vector3(0.03f, 0.34f, 0.1f));
                    c.Barra(Mat.MetalOscuro, new Vector3(s * 0.6f, 1.05f, 0.7f), new Vector3(x, 1.05f, 0.7f), 0.04f, 6);
                    c.Barra(Mat.MetalOscuro, new Vector3(s * 0.6f, 1.05f, -0.4f), new Vector3(x, 1.05f, -0.4f), 0.04f, 6);
                });
            else if (tipo == "reflector")
            {
                c.Barra(Mat.MetalOscuro, new Vector3(-0.7f, 1.0f, 1.4f), new Vector3(-1.15f, 0.9f, 1.6f), 0.05f);
                c.Revolucion(Mat.MetalOscuro, new Vector3(-1.15f, 0.9f, 1.65f), Eje.Z, 14, new Vector2(0.14f, -0.22f), new Vector2(0.3f, 0.2f));
                c.Cilindro(Mat.LuzAmbar, new Vector3(-1.15f, 0.9f, 1.86f), 0.25f, 0.04f, Eje.Z, 14);
                c.Esfera(Mat.Negro, new Vector3(0f, Piso - 0.12f, 1.85f), 0.24f, 14, 7);
                c.Cilindro(Mat.Vidrio, new Vector3(0f, Piso - 0.12f, 2.07f), 0.1f, 0.06f, Eje.Z, 10);
            }
            else if (tipo == "tanques")
                c.Simetrico(s =>
                {
                    c.Caja(chapa, new Vector3(s * 1.15f, 1.3f, -0.35f), new Vector3(0.8f, 0.1f, 0.5f), 0.03f);
                    c.Revolucion(Mat.Gris, new Vector3(s * 1.5f, 1.05f, -0.3f), Eje.Z, 12, new Vector2(0.02f, -0.95f), new Vector2(0.28f, -0.55f), new Vector2(0.3f, 0.45f), new Vector2(0.02f, 0.95f));
                    c.Anillo(Mat.Rojo, new Vector3(s * 1.5f, 1.05f, -0.3f), 0.295f, 0.05f, Eje.Z, 12, 5);
                });
            else if (tipo == "gancho")
            {
                c.Cable(Mat.MetalOscuro, 0.02f, 5, new Vector3(0.75f, 2.3f, 0.2f), new Vector3(1.35f, 2.35f, 0.2f), new Vector3(1.35f, 0.95f, 0.2f));
                c.Caja(Mat.Amarillo, new Vector3(1.25f, 2.3f, 0.2f), new Vector3(0.3f, 0.22f, 0.45f), 0.06f);
                c.Caja(Mat.Madera, new Vector3(1.35f, 0.45f, 0.2f), new Vector3(0.6f, 0.5f, 0.7f), 0.04f);
                c.Simetrico(s => { c.Barra(Mat.MetalOscuro, new Vector3(1.35f, 0.95f, 0.2f), new Vector3(1.35f + s * 0.3f, 0.7f, 0.55f), 0.015f, 5); c.Barra(Mat.MetalOscuro, new Vector3(1.35f, 0.95f, 0.2f), new Vector3(1.35f + s * 0.3f, 0.7f, -0.15f), 0.015f, 5); });
            }
            else if (tipo == "fumigador")
            {
                c.Cilindro(Mat.Blanco, new Vector3(0f, Piso - 0.2f, -0.2f), 0.3f, 1.4f, Eje.Z, 14);
                c.Barra(Mat.Metal, new Vector3(-3.2f, 0.6f, -0.9f), new Vector3(3.2f, 0.6f, -0.9f), 0.05f, 8);
                c.Simetrico(s =>
                {
                    for (int i = 1; i <= 6; i++) c.Cono(Mat.Amarillo, new Vector3(s * i * 0.5f, 0.5f, -0.9f), 0.07f, 0.03f, 0.14f, Eje.Y, 8);
                    c.Barra(Mat.Metal, new Vector3(s * 0.4f, Piso, -0.6f), new Vector3(s * 1.6f, 0.6f, -0.9f), 0.03f, 6);
                });
            }
        }
    }
}
