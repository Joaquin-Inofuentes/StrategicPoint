using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Helicoptero de transporte. E: rotores(tandem|unico|coaxial|convertiplano), fuselaje(vagon|lancha|grua|panzudo), rampa(0|1),
    // tren(ruedas|patines|zancos|flotadores), carga(ninguna|contenedor|vehiculo|tanques|sonda|red), palas(3..7), armas(ninguna|metralleta).
    [FamiliaMil("helicopteros_transporte", "aire")]
    public sealed class Familia_HelicopterosTransporte : IFamiliaDePieza
    {
        const float Piso = 1.1f;

        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            var chapa = Mat.Acento;
            string rotores = f.Texto("rotores", "tandem"), fus = f.Texto("fuselaje", "vagon"), carga = f.Texto("carga", "ninguna");
            bool grua = fus == "grua", rampa = f.Si("rampa");
            int palas = f.Entero("palas", 4);
            float alto = fus == "panzudo" ? 4.25f : 3.7f;       // techo del fuselaje
            Fuselaje(c, fus, rampa, chapa);
            if (rotores == "tandem")
            {
                c.Perfil(chapa, new[] { new Vector2(3.4f, alto - 0.15f), new Vector2(4.2f, alto + 0.75f), new Vector2(5.0f, alto + 0.75f), new Vector2(5.3f, alto - 0.3f) }, 0.9f, 0f, 0.85f);
                c.Perfil(chapa, new[] { new Vector2(-5.6f, alto - 0.6f), new Vector2(-5.9f, alto + 1.65f), new Vector2(-4.6f, alto + 1.65f), new Vector2(-2.6f, alto - 0.15f) }, 1.15f, 0f, 0.85f);
                c.Simetrico(s => Motor(c, new Vector3(s * 1.05f, alto + 0.25f, -4.7f), chapa));
                Rotor(c, "RotorDelantero", new Vector3(0f, alto + 1.15f, 4.6f), 5.0f, palas, 20f, 4.5f);
                Rotor(c, "RotorTrasero", new Vector3(0f, alto + 2.1f, -5.25f), 5.0f, palas, 20f + 180f / palas, -4.5f);
                c.Barra(Mat.Metal, new Vector3(0f, alto + 0.5f, 4.6f), new Vector3(0f, alto + 1.15f, 4.6f), 0.14f);
                c.Barra(Mat.Metal, new Vector3(0f, alto + 1.4f, -5.25f), new Vector3(0f, alto + 2.1f, -5.25f), 0.14f);
            }
            else if (rotores == "unico" || rotores == "coaxial")
            {
                var cubo = new Vector3(0f, alto + 1.25f, 0.2f);
                c.Casco(chapa, 0f, (-2.4f, 0.9f, alto - 0.2f, alto + 0.25f, 0.3f), (-1.0f, 1.8f, alto - 0.2f, alto + 0.75f, 0.28f), (1.6f, 1.7f, alto - 0.2f, alto + 0.7f, 0.28f), (2.6f, 0.9f, alto - 0.2f, alto + 0.2f, 0.3f));
                c.Simetrico(s => { c.Cilindro(Mat.Negro, new Vector3(s * 0.5f, alto + 0.3f, 2.3f), 0.28f, 0.5f, Eje.Z, 12); c.Cilindro(Mat.MetalOscuro, new Vector3(s * 0.6f, alto + 0.35f, -1.9f), 0.25f, 0.8f, Eje.Z, 12); });
                bool co = rotores == "coaxial";
                c.Barra(Mat.Metal, new Vector3(0f, alto + 0.5f, 0.2f), cubo + Vector3.up * (co ? 1.3f : 0f), 0.2f, 12);
                Rotor(c, "RotorPrincipal", cubo, co ? 6.0f : 7.2f, palas, 30f, 3.5f);
                if (co)
                {
                    Rotor(c, "RotorSuperior", cubo + Vector3.up * 1.3f, 5.7f, palas, 30f + 180f / palas, -3.5f);
                    // cola corta con derivas dobles
                    c.Casco(chapa, 0f, (-8.0f, 0.5f, 2.9f, 3.4f, 0.3f), (-4.2f, 1.5f, 2.2f, alto, 0.25f));
                    c.Caja(chapa, new Vector3(0f, 3.25f, -7.6f), new Vector3(3.8f, 0.14f, 1.0f), 0.04f);
                    c.Simetrico(s => c.Perfil(chapa, new[] { new Vector2(-7.2f, 2.4f), new Vector2(-7.7f, 5.0f), new Vector2(-8.6f, 5.0f), new Vector2(-8.2f, 2.4f) }, 0.16f, s * 1.9f, 0.92f));
                }
                else
                {
                    c.Casco(chapa, 0f, (-10.0f, 0.3f, 3.5f, 3.9f, 0.3f), (-4.2f, 1.2f, 2.6f, alto, 0.28f));
                    c.Perfil(chapa, new[] { new Vector2(-9.0f, 3.6f), new Vector2(-10.1f, 5.9f), new Vector2(-10.9f, 5.9f), new Vector2(-10.1f, 3.5f) }, 0.22f, 0f, 0.92f);
                    c.Caja(chapa, new Vector3(0f, 3.65f, -8.4f), new Vector3(3.6f, 0.12f, 0.8f), 0.04f);
                    var o = new Vector3(0.45f, 5.1f, -10.3f);
                    c.Barra(Mat.Metal, o + Vector3.left * 0.4f, o, 0.09f);
                    var g = c.NuevoGrupo("RotorCola", o, Mov.Giro, Vector3.right, 14f);
                    c.En(g, () =>
                    {
                        c.Cilindro(Mat.MetalOscuro, o, 0.18f, 0.2f, Eje.X, 10);
                        for (int i = 0; i < palas; i++) { float a = 15f + i * 360f / palas; c.Caja(Mat.Negro, o + Quaternion.Euler(a, 0f, 0f) * new Vector3(0f, 0f, 0.8f), new Vector3(0.04f, 0.24f, 1.6f), 0.012f, new Vector3(a, 0f, 0f)); }
                    });
                }
            }
            else
            {
                // convertiplano: ala alta con barquillas basculantes en las puntas
                c.Caja(chapa, new Vector3(0f, alto + 0.2f, -0.2f), new Vector3(11.4f, 0.32f, 1.7f), 0.12f);
                c.Simetrico(s =>
                {
                    float x = s * 5.8f;
                    c.Revolucion(chapa, new Vector3(x, alto + 0.45f, -0.2f), Eje.Y, 14, new Vector2(0.3f, -1.2f), new Vector2(0.55f, -0.7f), new Vector2(0.55f, 0.6f), new Vector2(0.35f, 1.1f));
                    c.Cilindro(Mat.MetalOscuro, new Vector3(x, alto - 0.8f, -0.2f), 0.33f, 0.25f, Eje.Y, 12);
                    Rotor(c, "Rotor_" + (s < 0 ? "I" : "D"), new Vector3(x, alto + 1.75f, -0.2f), 3.7f, palas, 10f + s * 25f, s * 6f);
                });
                c.Casco(chapa, 0f, (-8.2f, 0.4f, 3.0f, 3.5f, 0.3f), (-4.2f, 1.6f, 2.0f, alto, 0.25f));
                c.Caja(chapa, new Vector3(0f, 3.35f, -7.9f), new Vector3(5.0f, 0.14f, 1.0f), 0.04f);
                c.Simetrico(s => c.Perfil(chapa, new[] { new Vector2(-7.4f, 2.8f), new Vector2(-8.0f, 5.2f), new Vector2(-8.9f, 5.2f), new Vector2(-8.4f, 2.8f) }, 0.16f, s * 2.45f, 0.92f));
            }
            Tren(c, f.Texto("tren", "ruedas"), grua);
            Carga(c, carga, grua, chapa);
            if (f.Texto("armas", "ninguna") == "metralleta")
            {
                float x = grua ? 0.95f : 1.55f;
                var p = new Vector3(x, 2.3f, 3.0f);
                c.Barra(Mat.MetalOscuro, new Vector3(x - 0.55f, 1.9f, 3.0f), p, 0.08f);
                var (piv, cano) = c.Torreta(p, p + Vector3.forward * 0.3f, true);
                c.En(piv, () => { c.Caja(Mat.MetalOscuro, p, new Vector3(0.26f, 0.3f, 0.6f), 0.06f); c.Caja(Mat.Oliva, p + new Vector3(0.2f, -0.05f, 0f), new Vector3(0.18f, 0.26f, 0.3f), 0.03f); c.Caja(Mat.MetalOscuro, p + new Vector3(0f, 0.05f, 0.3f), new Vector3(0.7f, 0.65f, 0.05f), 0.015f); });
                c.En(cano, () => { c.Tubo(Mat.Negro, p + Vector3.forward * 0.95f, 0.065f, 0.035f, 1.3f, Eje.Z, 10); c.Cilindro(Mat.Metal, p + Vector3.forward * 1.55f, 0.09f, 0.16f, Eje.Z, 8); });
                c.Boca(p + Vector3.forward * 1.66f);
            }
            float za = grua ? 4.6f : 4.8f;
            c.Asiento(new Vector3(0.45f, 2.2f, za)); c.Asiento(new Vector3(-0.45f, 2.2f, za));
            if (f.Entero("asientos", 4) > 2) c.Asiento(new Vector3(0.7f, Piso + 0.6f, 0.5f));
            if (f.Entero("asientos", 4) > 3) c.Asiento(new Vector3(-0.7f, Piso + 0.6f, 0.5f));
            c.Colision(new Vector3(0f, (Piso + alto) * 0.5f, 0.6f), new Vector3(2.8f, alto - Piso, 10.5f));
        }

        static void Motor(ConstructorDePieza c, Vector3 p, Mat chapa)
        {
            c.Revolucion(chapa, p, Eje.Z, 14, new Vector2(0.28f, -1.0f), new Vector2(0.48f, -0.6f), new Vector2(0.48f, 0.6f), new Vector2(0.38f, 0.9f));
            c.Cilindro(Mat.Negro, p + Vector3.forward * 0.91f, 0.3f, 0.04f, Eje.Z, 14);
            c.Cono(Mat.MetalOscuro, p + Vector3.back * 1.12f, 0.3f, 0.26f, 0.28f, Eje.Z, 14);
        }

        static void Cabina(ConstructorDePieza c, float z0, float an, Mat chapa)
        {
            // cabina vidriada de piloto, desde z0 hacia adelante
            c.Casco(chapa, 0f, (z0, an, Piso, 3.2f, 0.2f), (z0 + 1.0f, an * 0.92f, Piso + 0.05f, 2.35f, 0.24f), (z0 + 1.7f, an * 0.55f, Piso + 0.35f, 1.95f, 0.3f));
            c.Casco(Mat.Vidrio, 0f, (z0 - 0.1f, an * 0.9f, 2.3f, 3.45f, 0.28f), (z0 + 0.7f, an * 0.86f, 2.15f, 3.2f, 0.28f), (z0 + 1.45f, an * 0.6f, 1.9f, 2.3f, 0.28f));
            c.Simetrico(s => c.Cable(chapa, 0.05f, 6, new Vector3(s * an * 0.19f, 3.47f, z0 - 0.1f), new Vector3(s * an * 0.19f, 3.22f, z0 + 0.7f), new Vector3(s * an * 0.13f, 2.33f, z0 + 1.45f)));
        }

        void Fuselaje(ConstructorDePieza c, string tipo, bool rampa, Mat chapa)
        {
            if (tipo == "grua")
            {
                Cabina(c, 3.8f, 1.9f, chapa);
                c.Casco(chapa, 0f, (2.9f, 1.4f, Piso + 0.4f, 3.2f, 0.25f), (3.8f, 1.9f, Piso, 3.2f, 0.2f));
                c.Casco(chapa, 0f, (-5.4f, 0.8f, 3.0f, 3.7f, 0.25f), (3.4f, 1.2f, 2.9f, 3.7f, 0.25f));
                c.Simetrico(s => { for (int i = 0; i < 5; i++) c.Caja(Mat.MetalOscuro, new Vector3(s * 0.5f, 3.3f, -4.2f + i * 1.6f), new Vector3(0.2f, 0.4f, 0.7f), 0.05f); });
                return;
            }
            float an = tipo == "panzudo" ? 3.2f : 2.6f, yt = tipo == "panzudo" ? 4.25f : 3.7f;
            float cz = tipo == "panzudo" ? 0.14f : 0.2f;
            if (tipo == "panzudo")
            {
                c.Casco(chapa, 0f, (-4.4f, 1.8f, 2.3f, 3.9f, 0.3f), (-2.6f, an, Piso, yt, 0.29f), (2.6f, an, Piso, yt, 0.29f), (3.9f, 2.5f, Piso, 3.5f, 0.28f));
                Cabina(c, 3.8f, 2.4f, chapa);
            }
            else
            {
                float chaflan = tipo == "lancha" ? 0.3f : cz;
                c.Casco(chapa, 0f, (-4.4f, an * 0.85f, 2.0f, yt - 0.1f, 0.18f), (-3.0f, an, Piso, yt, cz), (3.9f, an, Piso, yt, cz));
                Cabina(c, 3.8f, an * 0.95f, chapa);
                if (tipo == "lancha")
                {
                    c.Casco(Mat.MetalOscuro, 0f, (-3.1f, an * 0.9f, Piso - 0.2f, Piso + 0.5f, chaflan), (3.6f, an * 1.04f, Piso - 0.3f, Piso + 0.55f, chaflan), (5.0f, an * 0.7f, Piso, Piso + 0.55f, chaflan), (5.9f, 0.35f, Piso + 0.5f, Piso + 0.75f, chaflan));
                    c.Simetrico(s => c.Casco(chapa, s * 1.65f, (-3.0f, 0.3f, 1.2f, 1.7f, 0.3f), (-2.2f, 0.9f, 0.85f, 1.95f, 0.3f), (0.4f, 0.9f, 0.85f, 1.95f, 0.3f), (1.4f, 0.3f, 1.2f, 1.7f, 0.3f)));
                }
            }
            float x = an * 0.5f;
            c.Simetrico(s =>
            {
                for (int i = 0; i < 4; i++)
                {
                    var p = new Vector3(s * (x + 0.005f), tipo == "panzudo" ? 2.9f : 2.75f, -1.9f + i * 1.15f);
                    c.Cilindro(Mat.Vidrio, p, 0.25f, 0.05f, Eje.X, 12);
                    c.Anillo(Mat.MetalOscuro, p, 0.19f, 0.02f, Eje.X, 6, 3);
                    c.Cilindro(Mat.Vidrio, p + Vector3.right * s * 0.022f, 0.2f, 0.02f, Eje.X, 12);
                }
                c.Caja(Mat.MetalOscuro, new Vector3(s * (x + 0.01f), 2.25f, 2.95f), new Vector3(0.05f, 1.7f, 0.95f), 0.02f);
                c.Caja(Mat.Vidrio, new Vector3(s * (x + 0.04f), 2.7f, 2.95f), new Vector3(0.03f, 0.45f, 0.55f), 0.008f);
            });
            if (rampa)
            {
                c.Frente(Mat.Negro, new[] { new Vector2(-x * 0.65f, 2.1f), new Vector2(x * 0.65f, 2.1f), new Vector2(x * 0.65f, 3.2f), new Vector2(-x * 0.65f, 3.2f) }, 0.06f, -4.42f);
                c.Caja(Mat.MetalOscuro, new Vector3(0f, 1.15f, -5.35f), new Vector3(an * 0.68f, 0.14f, 2.6f), 0.04f, new Vector3(-47f, 0f, 0f));
                c.Simetrico(s => c.Barra(Mat.Metal, new Vector3(s * x * 0.66f, 3.0f, -4.4f), new Vector3(s * x * 0.66f, 0.65f, -5.8f), 0.035f, 6));
                for (int i = 0; i < 4; i++) c.Caja(Mat.Amarillo, new Vector3(0f, 0.55f + i * 0.38f, -5.9f + i * 0.355f), new Vector3(an * 0.6f, 0.05f, 0.1f), 0.012f);
            }
            else c.Caja(Mat.MetalOscuro, new Vector3(0f, 2.75f, -4.43f), new Vector3(an * 0.55f, 0.9f, 0.06f), 0.02f);
        }

        static void Rotor(ConstructorDePieza c, string nombre, Vector3 cubo, float r, int palas, float fase, float vps)
        {
            var g = c.NuevoGrupo(nombre, cubo, Mov.Giro, Vector3.up, vps);
            c.En(g, () =>
            {
                c.Cilindro(Mat.MetalOscuro, cubo, 0.36f, 0.28f, Eje.Y, 12);
                c.Cupula(Mat.Metal, cubo + Vector3.up * 0.13f, 0.26f, 0.22f, 12, 3);
                for (int i = 0; i < palas; i++)
                {
                    float a = fase + i * 360f / palas;
                    var q = Quaternion.Euler(0f, a, 0f);
                    c.Barra(Mat.Metal, cubo, cubo + q * new Vector3(0.9f, 0f, 0f), 0.09f, 6);
                    c.Caja(Mat.Negro, cubo + q * new Vector3((r + 0.7f) * 0.5f, 0f, 0f), new Vector3(r - 0.7f, 0.07f, 0.45f), 0.02f, new Vector3(0f, a, 0f));
                    c.Caja(Mat.Amarillo, cubo + q * new Vector3(r + 0.17f, 0f, 0f), new Vector3(0.35f, 0.075f, 0.45f), 0.02f, new Vector3(0f, a, 0f));
                }
            });
        }

        static void Tren(ConstructorDePieza c, string tipo, bool grua)
        {
            float x = grua ? 2.1f : 1.6f;
            if (tipo == "ruedas" || tipo == "zancos")
            {
                bool z = tipo == "zancos";
                float r = z ? 0.5f : 0.45f, xr = z ? 2.5f : x, baja = z ? -0.8f : 0f;
                c.Simetrico(s =>
                {
                    foreach (var zz in new[] { 2.8f, -2.8f })
                    {
                        var eje = new Vector3(s * xr, r + baja, zz);
                        c.Barra(Mat.Metal, new Vector3(s * (grua ? 0.5f : 1.1f), z || grua ? 3.0f : 1.7f, zz), eje, z ? 0.16f : 0.12f, 10);
                        c.Barra(Mat.Metal, new Vector3(s * (grua ? 0.3f : 0.9f), grua ? 3.0f : 1.3f, zz - 0.9f), eje, 0.07f, 8);
                        c.Rueda("Rueda_" + (zz > 0 ? "D" : "T") + (s < 0 ? "I" : "D"), eje + Vector3.right * s * 0.22f, r, 0.3f);
                    }
                });
            }
            else if (tipo == "patines")
                c.Simetrico(s =>
                {
                    float y = 0.1f;
                    c.Cable(Mat.MetalOscuro, 0.13f, 8, new Vector3(s * x * 1.1f, y, -3.6f), new Vector3(s * x * 1.1f, y, 3.6f), new Vector3(s * x * 1.1f, y + 0.5f, 4.4f));
                    foreach (var zz in new[] { 2.2f, -2.2f }) c.Cable(Mat.Metal, 0.11f, 8, new Vector3(s * x * 1.1f, y, zz), new Vector3(s * x * 0.85f, 0.9f, zz), new Vector3(s * 0.6f, grua ? 3.0f : Piso + 0.1f, zz));
                });
            else
                c.Simetrico(s =>
                {
                    float fx = s * 2.1f;
                    c.Revolucion(Mat.Naranja, new Vector3(fx, 0.2f, 0.2f), Eje.Z, 14, new Vector2(0.1f, -4.2f), new Vector2(0.55f, -3.2f), new Vector2(0.62f, 2.8f), new Vector2(0.4f, 3.9f), new Vector2(0.06f, 4.5f));
                    foreach (var zz in new[] { 2.3f, -2.3f }) c.Barra(Mat.Metal, new Vector3(fx, 0.5f, zz), new Vector3(s * 0.8f, Piso + 0.4f, zz), 0.12f, 8);
                });
        }

        static void Carga(ConstructorDePieza c, string tipo, bool grua, Mat chapa)
        {
            if (tipo == "contenedor" || tipo == "vehiculo" || tipo == "red")
            {
                // carga colgada: de la grua queda entre las patas; del resto, debajo de la panza
                float y = grua ? 1.5f : -1.6f, yg = grua ? 3.0f : Piso;
                if (grua || tipo != "red") c.Simetrico(s => { foreach (var z in new[] { 1.1f, -1.1f }) c.Barra(Mat.Negro, new Vector3(0f, yg, 0f), new Vector3(s * 0.9f, y + 0.7f, z), 0.035f, 5); });
                if (tipo == "contenedor")
                {
                    c.Caja(Mat.Rojo, new Vector3(0f, y, 0f), new Vector3(2.2f, 1.5f, 4.0f), 0.08f);
                    c.Simetrico(s => { for (int i = 0; i < 7; i++) c.Caja(Mat.MetalOscuro, new Vector3(s * 1.11f, y, -1.7f + i * 0.56f), new Vector3(0.04f, 1.3f, 0.14f), 0.012f); });
                }
                else if (tipo == "vehiculo")
                {
                    c.Caja(Mat.Oliva, new Vector3(0f, y, 0f), new Vector3(1.9f, 0.7f, 3.6f), 0.18f);
                    c.Caja(Mat.Oliva, new Vector3(0f, y + 0.6f, -0.45f), new Vector3(1.7f, 0.6f, 1.6f), 0.2f);
                    c.Simetrico(s => { foreach (var z in new[] { 1.2f, -1.2f }) c.Cilindro(Mat.Goma, new Vector3(s * 0.98f, y - 0.35f, z), 0.5f, 0.35f, Eje.X, 14); });
                }
                else if (!grua)
                {
                    // bajo la panza no hay altura: red apoyada, una sola capa, para no quedar por debajo de las ruedas
                    for (int i = 0; i < 4; i++) c.Caja(Mat.Madera, new Vector3((i % 2 - 0.5f) * 0.95f, 0.34f, (i / 2 - 0.5f) * 1.1f), new Vector3(0.88f, 0.65f, 1.0f), 0.06f, new Vector3(0f, c.Rango(-9f, 9f), 0f));
                    c.Simetrico(s => { foreach (var z in new[] { 0.9f, -0.9f }) c.Cable(Mat.Negro, 0.03f, 4, new Vector3(0f, Piso, 0f), new Vector3(s * 0.9f, 0.68f, z), new Vector3(s * 0.96f, 0.05f, z)); });
                }
                else
                {
                    for (int i = 0; i < 6; i++) c.Caja(Mat.Madera, new Vector3((i % 2 - 0.5f) * 0.95f, y - 0.2f + i / 4 * 0.7f, (i / 2 % 2 - 0.5f) * 1.1f), new Vector3(0.88f, 0.65f, 1.0f), 0.06f, new Vector3(0f, c.Rango(-9f, 9f), 0f));
                    for (int i = -2; i <= 2; i++) c.Simetrico(s => c.Barra(Mat.Negro, new Vector3(i * 0.45f, y - 0.55f, 0f), new Vector3(i * 0.2f, y + 0.75f, s * 1.1f), 0.025f, 4));
                }
            }
            else if (tipo == "tanques")
                c.Simetrico(s =>
                {
                    var o = new Vector3(s * 2.2f, 2.0f, 0f);
                    c.Revolucion(Mat.Gris, o, Eje.Z, 14, new Vector2(0.05f, -2.0f), new Vector2(0.55f, -1.2f), new Vector2(0.6f, 1.1f), new Vector2(0.05f, 2.0f));
                    c.Anillo(Mat.Rojo, o, 0.595f, 0.1f, Eje.Z, 14, 5);
                    c.Caja(chapa, new Vector3(s * 1.5f, 2.3f, 0f), new Vector3(1.0f, 0.16f, 1.0f), 0.05f);
                });
            else if (tipo == "sonda")
            {
                c.Barra(Mat.Metal, new Vector3(1.0f, 1.8f, 3.6f), new Vector3(1.35f, 1.8f, 8.3f), 0.09f, 10);
                c.Cono(Mat.MetalOscuro, new Vector3(1.365f, 1.8f, 8.5f), 0.09f, 0.22f, 0.4f, Eje.Z, 12);
                c.Cilindro(Mat.MetalOscuro, new Vector3(0f, Piso - 0.05f, 4.6f), 0.4f, 0.25f, Eje.Y, 14);
                c.Esfera(Mat.Negro, new Vector3(0f, Piso - 0.35f, 4.6f), 0.36f, 14, 7);
            }
        }
    }
}
