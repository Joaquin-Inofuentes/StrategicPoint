using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Dron multirrotor. E: rotores(3|4|6|8), disposicion(equis|cruz|hache|coaxial), cuerpo(placas|capsula|caja|disco|carguero),
    // guardas(ninguna|aros|jaula|conductos), tren(patines|patas|tacos|arana), carga(camara|caja|metralleta|bomba|lidar|rociador|reflector|canon), antena(0|1).
    [FamiliaMil("drones_multirrotor", "aire")]
    public sealed class Familia_DronesMultirrotor : IFamiliaDePieza
    {
        const float Y = 0.75f;   // plano de los brazos (modelo unitario, brazo = 1)
        float k;                  // escala

        Vector3 P(float x, float y, float z) => new Vector3(x, y, z) * k;

        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            k = f.Num("escala", 1f);
            var chapa = Mat.Acento;
            int n = f.Entero("rotores", 4);
            string disp = f.Texto("disposicion", "equis"), cuerpo = f.Texto("cuerpo", "placas"), guardas = f.Texto("guardas", "ninguna");
            int brazos = disp == "coaxial" ? n / 2 : n;
            float rr = brazos <= 3 ? 0.62f : brazos == 4 ? 0.55f : brazos == 6 ? 0.45f : 0.35f;
            if (disp == "hache") rr = n == 4 ? 0.55f : n == 6 ? 0.45f : 0.38f;
            float largo = disp == "hache" ? 1.0f : 1.05f;
            for (int i = 0; i < brazos; i++)
            {
                Vector3 extremo, origen;
                if (disp == "hache")
                {
                    int porLado = brazos / 2;
                    float x = i < porLado ? -1f : 1f, z = (i % porLado - (porLado - 1) * 0.5f) * (porLado == 2 ? 1.5f : porLado == 3 ? 1.05f : 0.85f);
                    extremo = new Vector3(x * largo, Y, z); origen = new Vector3(x * 0.55f, Y, z * 0.75f);
                    c.Barra(Mat.MetalOscuro, P(origen.x, origen.y, origen.z), P(extremo.x, extremo.y, extremo.z), 0.05f * k, 8);
                }
                else
                {
                    float g = (i * 360f / brazos + (disp == "cruz" || brazos == 3 ? 0f : 180f / brazos));
                    var d = Quaternion.Euler(0f, g, 0f) * Vector3.forward;
                    extremo = d * largo + Vector3.up * Y;
                    c.Barra(Mat.MetalOscuro, P(d.x * 0.2f, Y, d.z * 0.2f), P(extremo.x, Y, extremo.z), 0.06f * k, 8);
                    c.Caja(chapa, P(d.x * 0.62f, Y, d.z * 0.62f), P(0.14f, 0.14f, 0.3f), 0.03f * k, new Vector3(0f, g, 0f));
                }
                Motor(c, extremo, rr, "Rotor_" + i, i % 2 == 0 ? 1f : -1f, i * 37f, guardas, chapa);
                if (disp == "coaxial")
                {
                    var bajo = extremo + Vector3.down * 0.24f;
                    c.Cilindro(Mat.Metal, P(bajo.x, bajo.y + 0.06f, bajo.z), 0.11f * k, 0.14f * k, Eje.Y, 14);
                    Helice(c, bajo + Vector3.down * 0.05f, rr, "RotorBajo_" + i, i % 2 == 0 ? -1f : 1f, i * 37f + 90f);
                }
            }
            if (disp == "hache")
            {
                float zr = brazos == 4 ? 0.62f : brazos == 6 ? 0.85f : 1.05f;
                c.Simetrico(s => c.Caja(chapa, P(s * 0.55f, Y, 0f), P(0.15f, 0.15f, zr * 2f), 0.04f * k));
                foreach (var z in new[] { -0.3f, 0.3f }) c.Barra(Mat.MetalOscuro, P(-0.55f, Y, z), P(0.55f, Y, z), 0.05f * k, 8);
            }
            if (guardas == "jaula")
            {
                float r = largo + rr + 0.12f;
                Aro(c, Mat.Gris, new Vector3(0f, Y + 0.02f, 0f), r, 0.04f, 24);
                Aro(c, Mat.Gris, new Vector3(0f, Y + 0.52f, 0f), r * 0.72f, 0.035f, 20);
                for (int i = 0; i < 8; i++)
                {
                    var d = Quaternion.Euler(0f, i * 45f + 22.5f, 0f) * Vector3.forward;
                    c.Cable(Mat.Gris, 0.03f * k, 6, P(d.x * r, Y, d.z * r), P(d.x * r * 0.72f, Y + 0.52f, d.z * r * 0.72f), P(d.x * 0.1f, Y + 0.68f, d.z * 0.1f));
                }
            }
            Cuerpo(c, cuerpo, chapa);
            Tren(c, f.Texto("tren", "patines"), cuerpo);
            Carga(c, f.Texto("carga", "camara"), cuerpo, chapa);
            if (f.Si("antena"))
            {
                c.Barra(Mat.MetalOscuro, P(0f, Y + 0.1f, -0.3f), P(0f, Y + 0.95f, -0.45f), 0.022f * k, 6);
                c.Cilindro(Mat.Blanco, P(0f, Y + 0.98f, -0.455f), 0.16f * k, 0.08f * k, Eje.Y, 14);
                c.Cupula(Mat.Blanco, P(0f, Y + 1.02f, -0.455f), 0.16f * k, 0.07f * k, 14, 3);
            }
            c.Asiento(P(0f, Y, 0f));
            c.Colision(P(0f, Y - 0.05f, 0f), P(1.0f, 0.6f, 1.0f));
            c.Colision(P(0f, Y + 0.1f, 0f), P(2.4f, 0.15f, 2.4f));
        }

        void Aro(ConstructorDePieza c, Mat m, Vector3 o, float r, float grosor, int n)
        {
            for (int i = 0; i < n; i++)
            {
                var a = o + Quaternion.Euler(0f, i * 360f / n, 0f) * new Vector3(r, 0f, 0f);
                var b = o + Quaternion.Euler(0f, (i + 1) * 360f / n, 0f) * new Vector3(r, 0f, 0f);
                c.Barra(m, a * k, b * k, grosor * k, 5);
            }
        }

        void Motor(ConstructorDePieza c, Vector3 p, float rr, string nombre, float sentido, float fase, string guardas, Mat chapa)
        {
            c.Cilindro(Mat.Metal, P(p.x, p.y + 0.06f, p.z), 0.12f * k, 0.2f * k, Eje.Y, 14);
            c.Cilindro(chapa, P(p.x, p.y - 0.06f, p.z), 0.135f * k, 0.07f * k, Eje.Y, 14);
            c.Cilindro(p.z > 0.05f ? Mat.LuzVerde : Mat.LuzRoja, P(p.x, p.y - 0.11f, p.z), 0.05f * k, 0.04f * k, Eje.Y, 8);
            Helice(c, p + Vector3.up * 0.2f, rr, nombre, sentido, fase);
            if (guardas == "aros")
            {
                Aro(c, chapa, p + Vector3.up * 0.2f, rr + 0.05f, 0.03f, 16);
                for (int i = 0; i < 3; i++)
                {
                    var d = Quaternion.Euler(0f, i * 120f + 60f, 0f) * new Vector3(rr + 0.05f, 0f, 0f);
                    c.Barra(chapa, P(p.x, p.y - 0.06f, p.z), P(p.x + d.x, p.y + 0.2f, p.z + d.z), 0.022f * k, 5);
                }
            }
            else if (guardas == "conductos")
            {
                const int n = 16;
                for (int i = 0; i < n; i++)
                {
                    float a = i * 360f / n;
                    var d = Quaternion.Euler(0f, a, 0f) * new Vector3(0f, 0f, rr + 0.06f);
                    c.Caja(chapa, P(p.x + d.x, p.y + 0.16f, p.z + d.z), P((rr + 0.09f) * 6.283f / n, 0.24f, 0.07f), 0.015f * k, new Vector3(0f, a, 0f));
                }
                for (int i = 0; i < 3; i++)
                {
                    var d = Quaternion.Euler(0f, i * 120f, 0f) * new Vector3(rr + 0.05f, 0f, 0f);
                    c.Barra(Mat.MetalOscuro, P(p.x, p.y + 0.06f, p.z), P(p.x + d.x, p.y + 0.08f, p.z + d.z), 0.025f * k, 5);
                }
            }
        }

        void Helice(ConstructorDePieza c, Vector3 p, float rr, string nombre, float sentido, float fase)
        {
            var g = c.NuevoGrupo(nombre, p * k, Mov.Giro, Vector3.up, 20f * sentido);
            c.En(g, () =>
            {
                c.Cupula(Mat.MetalOscuro, P(p.x, p.y - 0.04f, p.z), 0.06f * k, 0.12f * k, 10, 3);
                for (int i = 0; i < 2; i++)
                {
                    float a = fase + i * 180f;
                    var q = Quaternion.Euler(0f, a, 0f);
                    var m = p + q * new Vector3(rr * 0.45f, 0f, 0f);
                    var t = p + q * new Vector3(rr * 0.92f, 0f, 0f);
                    c.Caja(Mat.Negro, P(m.x, m.y, m.z), P(rr * 0.9f, 0.022f, 0.13f), 0.007f * k, new Vector3(8f, a, 0f));
                    c.Caja(Mat.Amarillo, P(t.x, t.y, t.z), P(rr * 0.14f, 0.028f, 0.125f), 0.007f * k, new Vector3(8f, a, 0f));
                }
            });
        }

        void Cuerpo(ConstructorDePieza c, string tipo, Mat chapa)
        {
            if (tipo == "placas")
            {
                Vector2[] oct(float r) => new[] { new Vector2(-r * 0.4f, -r) * k, new Vector2(r * 0.4f, -r) * k, new Vector2(r, -r * 0.4f) * k, new Vector2(r, r * 0.4f) * k, new Vector2(r * 0.4f, r) * k, new Vector2(-r * 0.4f, r) * k, new Vector2(-r, r * 0.4f) * k, new Vector2(-r, -r * 0.4f) * k };
                c.Planta(chapa, oct(0.4f), 0.06f * k, (Y - 0.08f) * k, 0.92f);
                c.Planta(chapa, oct(0.36f), 0.05f * k, (Y + 0.14f) * k, 0.92f);
                for (int i = 0; i < 4; i++) { var d = Quaternion.Euler(0f, i * 90f + 45f, 0f) * new Vector3(0f, 0f, 0.32f); c.Cilindro(Mat.Metal, P(d.x, Y + 0.03f, d.z), 0.028f * k, 0.22f * k, Eje.Y, 8); }
                c.Caja(Mat.MetalOscuro, P(0f, Y + 0.25f, -0.03f), P(0.28f, 0.17f, 0.46f), 0.035f * k);
                c.Caja(Mat.Amarillo, P(0f, Y + 0.25f, -0.03f), P(0.3f, 0.185f, 0.07f), 0.012f * k);
                c.Caja(Mat.Negro, P(0f, Y + 0.03f, 0f), P(0.3f, 0.14f, 0.3f), 0.03f * k);
            }
            else if (tipo == "capsula")
            {
                c.Casco(chapa, 0f, (-0.62f * k, 0.18f * k, (Y - 0.02f) * k, (Y + 0.12f) * k, 0.3f), (-0.3f * k, 0.46f * k, (Y - 0.14f) * k, (Y + 0.24f) * k, 0.3f), (0.2f * k, 0.52f * k, (Y - 0.16f) * k, (Y + 0.26f) * k, 0.3f), (0.55f * k, 0.3f * k, (Y - 0.1f) * k, (Y + 0.14f) * k, 0.3f), (0.68f * k, 0.12f * k, (Y - 0.05f) * k, (Y + 0.04f) * k, 0.3f));
                c.Casco(Mat.Vidrio, 0f, (0.1f * k, 0.3f * k, (Y + 0.18f) * k, (Y + 0.29f) * k, 0.3f), (0.4f * k, 0.3f * k, (Y + 0.12f) * k, (Y + 0.25f) * k, 0.3f), (0.56f * k, 0.18f * k, (Y + 0.08f) * k, (Y + 0.16f) * k, 0.3f));
                c.Caja(Mat.MetalOscuro, P(0f, Y + 0.27f, -0.2f), P(0.24f, 0.07f, 0.36f), 0.025f * k);
            }
            else if (tipo == "caja")
            {
                c.Caja(chapa, P(0f, Y + 0.04f, 0f), P(0.68f, 0.34f, 0.82f), 0.07f * k);
                c.Caja(Mat.MetalOscuro, P(0f, Y + 0.23f, -0.05f), P(0.46f, 0.08f, 0.52f), 0.025f * k);
                for (int i = 0; i < 4; i++) c.Caja(Mat.Negro, P(0f, Y + 0.04f, -0.415f - 0.001f), P(0.44f, 0.03f, 0.02f) , 0f);
                for (int i = 0; i < 5; i++) c.Caja(Mat.Negro, P(0f, Y + 0.275f, -0.22f + i * 0.085f), P(0.38f, 0.02f, 0.035f), 0.005f * k);
                c.Caja(Mat.LuzCian, P(0f, Y + 0.06f, 0.412f), P(0.3f, 0.07f, 0.02f), 0f);
            }
            else if (tipo == "disco")
            {
                c.Revolucion(chapa, P(0f, Y, 0f), Eje.Y, 24, new Vector2(0.3f, -0.18f) * k, new Vector2(0.62f, -0.04f) * k, new Vector2(0.62f, 0.05f) * k, new Vector2(0.42f, 0.18f) * k);
                c.Cupula(Mat.Vidrio, P(0f, Y + 0.18f, 0f), 0.28f * k, 0.18f * k, 20, 4);
                Aro(c, Mat.MetalOscuro, new Vector3(0f, Y + 0.005f, 0f), 0.63f, 0.035f, 24);
                for (int i = 0; i < 6; i++) { var d = Quaternion.Euler(0f, i * 60f, 0f) * new Vector3(0f, 0f, 0.52f); c.Cilindro(Mat.LuzCian, P(d.x, Y + 0.11f, d.z), 0.04f * k, 0.05f * k, Eje.Y, 8); }
            }
            else
            {
                c.Caja(chapa, P(0f, Y + 0.18f, 0f), P(0.75f, 0.2f, 1.0f), 0.07f * k);
                c.Caja(chapa, P(0f, Y + 0.33f, 0.16f), P(0.48f, 0.18f, 0.46f), 0.07f * k);
                c.Simetrico(s =>
                {
                    c.Caja(Mat.MetalOscuro, P(s * 0.34f, Y - 0.16f, 0.42f), P(0.08f, 0.55f, 0.1f), 0.02f * k);
                    c.Caja(Mat.MetalOscuro, P(s * 0.34f, Y - 0.16f, -0.42f), P(0.08f, 0.55f, 0.1f), 0.02f * k);
                });
                c.Caja(Mat.LuzAmbar, P(0f, Y + 0.46f, 0.16f), P(0.1f, 0.08f, 0.1f), 0.02f * k);
            }
        }

        void Tren(ConstructorDePieza c, string tipo, string cuerpo)
        {
            float yb = cuerpo == "carguero" ? Y - 0.4f : Y - 0.1f;
            if (tipo == "patines")
                c.Simetrico(s =>
                {
                    c.Barra(Mat.MetalOscuro, P(s * 0.5f, 0.03f, -0.6f), P(s * 0.5f, 0.03f, 0.6f), 0.04f * k, 8);
                    foreach (var z in new[] { 0.35f, -0.35f }) c.Barra(Mat.MetalOscuro, P(s * 0.5f, 0.03f, z), P(s * 0.28f, yb, z * 0.7f), 0.035f * k, 8);
                });
            else if (tipo == "patas")
                for (int i = 0; i < 4; i++)
                {
                    var d = Quaternion.Euler(0f, i * 90f + 45f, 0f) * Vector3.forward;
                    c.Cable(Mat.MetalOscuro, 0.035f * k, 8, P(d.x * 0.3f, yb, d.z * 0.3f), P(d.x * 0.55f, yb - 0.1f, d.z * 0.55f), P(d.x * 0.65f, -0.1f, d.z * 0.65f));
                    c.Esfera(Mat.Goma, P(d.x * 0.65f, -0.1f, d.z * 0.65f), 0.07f * k, 10, 5);
                }
            else if (tipo == "arana")
                for (int i = 0; i < 4; i++)
                {
                    var d = Quaternion.Euler(0f, i * 90f + 45f, 0f) * Vector3.forward;
                    c.Cable(Mat.MetalOscuro, 0.055f * k, 8, P(d.x * 0.3f, yb, d.z * 0.3f), P(d.x * 0.85f, Y - 0.08f, d.z * 0.85f), P(d.x * 1.25f, -0.15f, d.z * 1.25f));
                    c.Cupula(Mat.Goma, P(d.x * 1.25f, -0.19f, d.z * 1.25f), 0.12f * k, 0.09f * k, 10, 3);
                }
            else
                for (int i = 0; i < 4; i++)
                {
                    var d = Quaternion.Euler(0f, i * 90f + 45f, 0f) * new Vector3(0f, 0f, 0.3f);
                    c.Cilindro(Mat.Goma, P(d.x, yb - 0.1f, d.z), 0.07f * k, 0.14f * k, Eje.Y, 10);
                }
        }

        void Carga(ConstructorDePieza c, string tipo, string cuerpo, Mat chapa)
        {
            float y = Y - 0.34f;
            c.Cilindro(Mat.Metal, P(0f, Y - 0.19f, 0.12f), 0.08f * k, 0.16f * k, Eje.Y, 10);
            if (tipo == "camara")
            {
                c.Simetrico(s => c.Caja(Mat.MetalOscuro, P(s * 0.17f, y, 0.2f), P(0.04f, 0.22f, 0.09f), 0.012f * k));
                c.Caja(Mat.MetalOscuro, P(0f, y + 0.11f, 0.17f), P(0.37f, 0.04f, 0.1f), 0.012f * k);
                c.Esfera(Mat.Negro, P(0f, y - 0.03f, 0.23f), 0.15f * k, 16, 8);
                c.Cilindro(Mat.Metal, P(0f, y - 0.03f, 0.37f), 0.08f * k, 0.09f * k, Eje.Z, 14);
                c.Cilindro(Mat.Vidrio, P(0f, y - 0.03f, 0.42f), 0.06f * k, 0.02f * k, Eje.Z, 14);
            }
            else if (tipo == "caja")
            {
                c.Caja(Mat.Madera, P(0f, y - 0.1f, 0f), P(0.5f, 0.34f, 0.5f), 0.035f * k);
                c.Caja(Mat.MetalOscuro, P(0f, y - 0.1f, 0f), P(0.1f, 0.36f, 0.52f), 0.012f * k);
                c.Caja(Mat.MetalOscuro, P(0f, y - 0.1f, 0f), P(0.52f, 0.36f, 0.1f), 0.012f * k);
                c.Simetrico(s => c.Barra(Mat.Negro, P(s * 0.22f, Y - 0.1f, 0f), P(s * 0.22f, y + 0.07f, 0f), 0.02f * k, 5));
            }
            else if (tipo == "bomba")
            {
                c.Revolucion(Mat.Oliva, P(0f, y - 0.1f, 0f), Eje.Z, 16, new Vector2(0.05f, -0.42f) * k, new Vector2(0.17f, -0.15f) * k, new Vector2(0.19f, 0.2f) * k, new Vector2(0.02f, 0.45f) * k);
                c.Cilindro(Mat.Amarillo, P(0f, y - 0.1f, 0.14f), 0.195f * k, 0.07f * k, Eje.Z, 16);
                c.Caja(Mat.MetalOscuro, P(0f, y - 0.1f, -0.38f), P(0.34f, 0.025f, 0.14f), 0f);
                c.Caja(Mat.MetalOscuro, P(0f, y - 0.1f, -0.38f), P(0.025f, 0.34f, 0.14f), 0f);
            }
            else if (tipo == "lidar")
            {
                c.Cilindro(Mat.MetalOscuro, P(0f, y + 0.07f, 0.12f), 0.22f * k, 0.08f * k, Eje.Y, 20);
                c.Cilindro(Mat.Blanco, P(0f, y - 0.06f, 0.12f), 0.19f * k, 0.18f * k, Eje.Y, 20);
                c.Cilindro(Mat.LuzCian, P(0f, y - 0.06f, 0.12f), 0.195f * k, 0.035f * k, Eje.Y, 20);
                c.Cupula(Mat.MetalOscuro, P(0f, y - 0.15f, 0.12f), 0.19f * k, -0.1f * k, 20, 4);
            }
            else if (tipo == "rociador")
            {
                c.Revolucion(Mat.Blanco, P(0f, y - 0.06f, 0f), Eje.Y, 18, new Vector2(0.16f, -0.22f) * k, new Vector2(0.32f, -0.12f) * k, new Vector2(0.32f, 0.12f) * k, new Vector2(0.18f, 0.2f) * k);
                c.Barra(Mat.Metal, P(-1.15f, y - 0.22f, 0f), P(1.15f, y - 0.22f, 0f), 0.03f * k, 8);
                c.Simetrico(s => { for (int i = 1; i <= 3; i++) c.Cono(Mat.Amarillo, P(s * i * 0.37f, y - 0.3f, 0f), 0.07f * k, 0.025f * k, 0.13f * k, Eje.Y, 8); });
            }
            else if (tipo == "reflector")
            {
                c.Revolucion(Mat.MetalOscuro, P(0f, y - 0.06f, 0.24f), Eje.Z, 18, new Vector2(0.1f, -0.18f) * k, new Vector2(0.27f, 0.14f) * k);
                c.Cilindro(Mat.LuzAmbar, P(0f, y - 0.06f, 0.39f), 0.23f * k, 0.03f * k, Eje.Z, 18);
                c.Simetrico(s => c.Caja(Mat.MetalOscuro, P(s * 0.27f, y + 0.02f, 0.2f), P(0.05f, 0.3f, 0.1f), 0.012f * k));
                c.Caja(Mat.MetalOscuro, P(0f, y + 0.16f, 0.2f), P(0.58f, 0.05f, 0.12f), 0.012f * k);
            }
            else
            {
                bool canon = tipo == "canon";
                var p = P(0f, y, 0.1f);
                var (piv, cano) = c.Torreta(p, p + P(0f, -0.03f, 0.2f), !canon);
                c.En(piv, () =>
                {
                    c.Caja(Mat.MetalOscuro, p, P(canon ? 0.36f : 0.24f, canon ? 0.26f : 0.18f, canon ? 0.62f : 0.46f), 0.05f * k);
                    c.Caja(Mat.Laton, p + P(canon ? 0.26f : 0.19f, -0.02f, -0.05f), P(0.13f, 0.18f, 0.24f), 0.025f * k);
                });
                c.En(cano, () =>
                {
                    float l = canon ? 1.25f : 0.85f;
                    c.Tubo(Mat.Negro, p + P(0f, -0.03f, 0.25f + l * 0.5f), (canon ? 0.08f : 0.04f) * k, (canon ? 0.05f : 0.022f) * k, l * k, Eje.Z, 12);
                    c.Cilindro(Mat.Metal, p + P(0f, -0.03f, 0.25f + l), (canon ? 0.11f : 0.055f) * k, 0.13f * k, Eje.Z, 10);
                });
                c.Boca(p + P(0f, -0.03f, 0.33f + (canon ? 1.25f : 0.85f)));
            }
        }
    }
}
