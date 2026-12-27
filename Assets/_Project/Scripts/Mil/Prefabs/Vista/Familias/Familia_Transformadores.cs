using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Transformadores y alta tension. E: tipo(tanque|poste|gabinete|seco|redondo|portico|caja|condensadores|gemelos),
    // aisladores(0..4), radiadores(0..2), conservador, cerco, ventilador, base(losa|patines|ruedas|patas).
    // Al romperse: aisladores y tapas desaparecen (Oculta); quedan munones, hollin y chispas (Dano).
    [FamiliaMil("transformadores", "destructibles")]
    public sealed class Familia_Transformadores : IFamiliaDePieza
    {
        ConstructorDePieza c; Grupo entero, roto;

        public void Armar(FichaDePieza f, ConstructorDePieza con, int lod)
        {
            c = con;
            entero = c.NuevoGrupo("Intacto", Vector3.zero, Mov.Oculta);
            roto = c.NuevoGrupo("Restos", Vector3.zero, Mov.Dano);
            string tipo = f.Texto("tipo", "tanque"), baseT = f.Texto("base", "losa");
            int ais = f.Entero("aisladores", 3), rad = f.Entero("radiadores", 0);
            var p = Mat.Acento;

            if (tipo == "tanque")
            {
                float y0 = Base(baseT, 1.7f, 1.2f);
                c.Caja(p, new Vector3(0f, y0 + 0.55f, 0f), new Vector3(1.15f, 1.1f, 0.8f), 0.08f);
                c.Caja(Mat.MetalOscuro, new Vector3(0f, y0 + 1.13f, 0f), new Vector3(1.25f, 0.08f, 0.9f), 0.02f);
                Radiadores(rad, 0.57f, y0 + 0.55f, 0.85f, 0.62f);
                for (int i = 0; i < ais; i++) Aislador(new Vector3((i - (ais - 1) * 0.5f) * 0.36f, y0 + 1.17f, 0.16f), 0.5f);
                if (f.Si("conservador"))
                {
                    c.Cilindro(p, new Vector3(0f, y0 + 1.55f, -0.28f), 0.17f, 0.95f, Eje.X, 12);
                    c.Simetrico(s => c.Barra(Mat.MetalOscuro, new Vector3(s * 0.3f, y0 + 1.15f, -0.28f), new Vector3(s * 0.3f, y0 + 1.45f, -0.28f), 0.03f, 6));
                }
                Rayo(new Vector3(0f, y0 + 0.6f, 0.41f), 0.5f);
                Danos(new Vector3(0.2f, y0 + 0.75f, 0.41f), y0 + 1.2f, 0.95f);
            }
            else if (tipo == "poste")
            {
                Base(baseT, 0.8f, 0.8f);
                c.Cilindro(Mat.Madera, new Vector3(0f, 1.9f, -0.15f), 0.13f, 3.7f, Eje.Y, 8);
                c.Caja(Mat.MetalOscuro, new Vector3(0f, 2.1f, 0.1f), new Vector3(0.5f, 0.07f, 0.5f), 0.01f);
                c.Barra(Mat.MetalOscuro, new Vector3(0f, 1.6f, -0.05f), new Vector3(0f, 2.1f, 0.3f), 0.03f, 6);
                c.Cilindro(p, new Vector3(0f, 2.55f, 0.22f), 0.33f, 0.82f, Eje.Y, 14);
                c.Cilindro(Mat.MetalOscuro, new Vector3(0f, 2.99f, 0.22f), 0.36f, 0.07f, Eje.Y, 14);
                c.Caja(Mat.Madera, new Vector3(0f, 3.55f, -0.04f), new Vector3(1.5f, 0.12f, 0.12f), 0.02f);
                for (int i = 0; i < ais; i++)
                {
                    float x = (i - (ais - 1) * 0.5f) * 0.3f;
                    Aislador(new Vector3(x, 3.0f, 0.22f), 0.22f);
                    c.En(entero, () => c.Cable(Mat.MetalOscuro, 0.015f, 5, new Vector3(x, 3.22f, 0.22f), new Vector3(x * 2.2f, 3.3f, 0.1f), new Vector3(x * 2.5f, 3.62f, -0.04f)));
                }
                Rayo(new Vector3(0f, 2.55f, 0.56f), 0.35f);
                Danos(new Vector3(0.05f, 2.7f, 0.55f), 3.02f, 0.6f);
            }
            else if (tipo == "gabinete")
            {
                float y0 = Base(baseT, 1.8f, 1.3f);
                c.Caja(p, new Vector3(0f, y0 + 0.5f, -0.1f), new Vector3(1.5f, 1.0f, 0.75f), 0.07f);
                c.Cuna(p, new Vector3(0f, y0 + 1.08f, -0.05f), new Vector3(1.56f, 0.18f, 0.95f));
                c.Caja(Mat.MetalOscuro, new Vector3(0f, y0 + 0.5f, 0.28f), new Vector3(1.3f, 0.82f, 0.02f));
                c.En(entero, () => c.Simetrico(s =>
                {
                    c.Caja(p, new Vector3(s * 0.33f, y0 + 0.5f, 0.31f), new Vector3(0.63f, 0.84f, 0.05f), 0.015f);
                    c.Caja(Mat.Acero, new Vector3(s * 0.08f, y0 + 0.5f, 0.355f), new Vector3(0.04f, 0.18f, 0.03f), 0.008f);
                    for (int i = 0; i < 3; i++) c.Caja(Mat.MetalOscuro, new Vector3(s * 0.4f, y0 + 0.2f + i * 0.08f, 0.34f), new Vector3(0.3f, 0.03f, 0.02f));
                }));
                c.En(entero, () => Rayo(new Vector3(0.33f, y0 + 0.68f, 0.345f), 0.3f));
                Radiadores(rad, 0.75f, y0 + 0.45f, 0.7f, 0.55f);
                c.En(roto, () =>
                {
                    c.Caja(p, new Vector3(-0.7f, y0 + 0.4f, 0.5f), new Vector3(0.6f, 0.82f, 0.05f), 0.015f, new Vector3(0f, -55f, 8f));
                    c.Cable(Mat.Rojo, 0.025f, 5, new Vector3(-0.2f, y0 + 0.8f, 0.3f), new Vector3(0f, y0 + 0.45f, 0.5f), new Vector3(0.1f, y0 + 0.15f, 0.45f));
                    c.Cable(Mat.Amarillo, 0.025f, 5, new Vector3(0.3f, y0 + 0.7f, 0.3f), new Vector3(0.2f, y0 + 0.4f, 0.42f), new Vector3(0.45f, y0 + 0.2f, 0.4f));
                });
                Danos(new Vector3(0.1f, y0 + 0.55f, 0.36f), y0 + 1.15f, 0.9f);
            }
            else if (tipo == "seco")
            {
                float y0 = Base(baseT, 1.7f, 0.9f);
                c.Caja(Mat.MetalOscuro, new Vector3(0f, y0 + 0.09f, 0f), new Vector3(1.55f, 0.18f, 0.35f), 0.02f);
                c.Caja(Mat.MetalOscuro, new Vector3(0f, y0 + 1.15f, 0f), new Vector3(1.55f, 0.18f, 0.35f), 0.02f);
                for (int i = 0; i < 3; i++)
                {
                    float x = (i - 1) * 0.5f;
                    c.Caja(Mat.Acero, new Vector3(x, y0 + 0.62f, 0f), new Vector3(0.14f, 0.9f, 0.16f));
                    c.Revolucion(p, new Vector3(x, y0 + 0.62f, 0f), Eje.Y, 9, new Vector2(0.14f, -0.42f), new Vector2(0.23f, -0.38f), new Vector2(0.23f, 0.38f), new Vector2(0.14f, 0.42f));
                    c.Cilindro(Mat.Acero, new Vector3(x, y0 + 0.45f, 0f), 0.236f, 0.04f, Eje.Y, 10);
                    c.Cilindro(Mat.Acero, new Vector3(x, y0 + 0.8f, 0f), 0.236f, 0.04f, Eje.Y, 10);
                    if (i < ais) Aislador(new Vector3(x, y0 + 1.24f, 0f), 0.28f);
                }
                if (f.Si("ventilador"))
                {
                    c.Caja(Mat.MetalOscuro, new Vector3(-0.92f, y0 + 0.5f, 0f), new Vector3(0.16f, 0.62f, 0.62f));
                    var v = c.NuevoGrupo("Aspas", new Vector3(-1.02f, y0 + 0.5f, 0f), Mov.Giro, Vector3.right, 3f);
                    c.En(v, () => { c.Cilindro(Mat.Acero, new Vector3(-1.02f, y0 + 0.5f, 0f), 0.07f, 0.06f, Eje.X, 8); for (int i = 0; i < 4; i++) c.Caja(Mat.Acero, new Vector3(-1.02f, y0 + 0.5f, 0f) + Quaternion.Euler(i * 90f, 0f, 0f) * new Vector3(0f, 0.15f, 0f), new Vector3(0.02f, 0.22f, 0.1f), 0f, new Vector3(i * 90f, 0f, 0f)); });
                    for (int i = 0; i < 8; i++)
                        c.Caja(Mat.Acero, new Vector3(-1.02f, y0 + 0.5f, 0f) + Quaternion.Euler(i * 45f, 0f, 0f) * new Vector3(0f, 0.29f, 0f), new Vector3(0.05f, 0.04f, 0.25f), 0f, new Vector3(i * 45f, 0f, 0f));
                }
                Danos(new Vector3(0f, y0 + 0.7f, 0.24f), y0 + 1.25f, 0.85f);
            }
            else if (tipo == "redondo")
            {
                float y0 = Base(baseT, 1.7f, 1.7f);
                c.Cilindro(p, new Vector3(0f, y0 + 0.65f, 0f), 0.55f, 1.3f, Eje.Y, 16);
                c.Cupula(Mat.MetalOscuro, new Vector3(0f, y0 + 1.3f, 0f), 0.57f, 0.22f, 14, 3);
                c.Anillo(Mat.MetalOscuro, new Vector3(0f, y0 + 0.2f, 0f), 0.56f, 0.07f, Eje.Y, 14, 3);
                for (int k = 0; k < rad * 4; k++)
                {
                    float g = k * 360f / (rad * 4) + 22.5f;
                    var q = Quaternion.Euler(0f, g, 0f);
                    for (int j = -1; j <= 1; j++)
                        c.Caja(Mat.Acero, q * new Vector3(j * 0.09f, 0f, 0.7f) + new Vector3(0f, y0 + 0.65f, 0f), new Vector3(0.035f, 0.95f, 0.26f), 0f, new Vector3(0f, g, 0f));
                    c.Barra(Mat.MetalOscuro, q * new Vector3(0f, 0f, 0.5f) + new Vector3(0f, y0 + 1.05f, 0f), q * new Vector3(0f, 0f, 0.8f) + new Vector3(0f, y0 + 1.05f, 0f), 0.035f, 5);
                }
                for (int i = 0; i < ais; i++) Aislador(Quaternion.Euler(0f, i * 360f / Mathf.Max(1, ais), 0f) * new Vector3(0f, 0f, 0.28f) + new Vector3(0f, y0 + 1.46f, 0f), 0.55f);
                Rayo(new Vector3(0f, y0 + 0.75f, 0.56f), 0.42f);
                Danos(new Vector3(0.1f, y0 + 0.5f, 0.56f), y0 + 1.5f, 1.0f);
            }
            else if (tipo == "portico")
            {
                Base(baseT, 4.2f, 1.6f);
                c.Simetrico(s =>
                {
                    for (int k = -1; k <= 1; k += 2)
                    {
                        c.Barra(Mat.Acero, new Vector3(s * 1.9f, 0.1f, k * 0.45f), new Vector3(s * 1.7f, 3.9f, k * 0.12f), 0.05f, 5);
                    }
                    for (int i = 0; i < 4; i++)
                    {
                        float a = 0.2f + i * 0.9f, b = a + 0.9f;
                        c.Barra(Mat.Acero, new Vector3(s * (1.9f - a * 0.05f), a, 0.44f - a * 0.085f), new Vector3(s * (1.9f - b * 0.05f), b, -0.44f + b * 0.085f), 0.022f, 5);
                    }
                });
                c.Caja(p, new Vector3(0f, 3.9f, 0f), new Vector3(3.9f, 0.18f, 0.3f), 0.02f);
                c.Caja(p, new Vector3(0f, 3.35f, 0f), new Vector3(3.5f, 0.1f, 0.14f), 0.01f);
                for (int i = 0; i < ais; i++)
                {
                    float x = (i - (ais - 1) * 0.5f) * 1.0f;
                    Aislador(new Vector3(x, 3.98f, 0f), 0.5f);
                    c.En(entero, () =>
                    {
                        for (int k = 0; k < 4; k++) c.Cilindro(Mat.Vidrio, new Vector3(x, 3.22f - k * 0.14f, 0f), 0.11f, 0.07f, Eje.Y, 8);
                        c.Cable(Mat.MetalOscuro, 0.02f, 5, new Vector3(x, 3.3f, 0f), new Vector3(x, 2.7f, 0f), new Vector3(x * 0.7f, 1.3f, 0.1f));
                    });
                }
                c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.65f, 0f), new Vector3(2.0f, 1.1f, 0.85f), 0.08f);
                Radiadores(rad, 1.0f, 0.65f, 0.8f, 0.7f);
                Rayo(new Vector3(0f, 0.7f, 0.44f), 0.55f);
                Danos(new Vector3(0.3f, 0.8f, 0.44f), 1.25f, 1.4f);
            }
            else if (tipo == "caja")
            {
                float y0 = Base(baseT, 1.2f, 0.7f);
                c.Caja(p, new Vector3(0f, y0 + 0.45f, 0f), new Vector3(0.85f, 0.9f, 0.34f), 0.05f);
                c.Caja(Mat.MetalOscuro, new Vector3(0f, y0 + 0.94f, 0.04f), new Vector3(0.98f, 0.07f, 0.48f), 0.015f, new Vector3(12f, 0f, 0f));
                c.Caja(Mat.MetalOscuro, new Vector3(0f, y0 + 0.45f, 0.175f), new Vector3(0.7f, 0.76f, 0.01f));
                c.En(entero, () => { c.Caja(p, new Vector3(0f, y0 + 0.45f, 0.2f), new Vector3(0.74f, 0.8f, 0.04f), 0.01f); Rayo(new Vector3(0f, y0 + 0.5f, 0.23f), 0.48f); });
                for (int i = 0; i < ais; i++) Aislador(new Vector3((i - (ais - 1) * 0.5f) * 0.28f, y0 + 0.98f, -0.04f), 0.24f);
                c.Simetrico(s => c.Cable(Mat.MetalOscuro, 0.045f, 6, new Vector3(s * 0.25f, y0 + 0.05f, -0.05f), new Vector3(s * 0.3f, y0 - 0.25f, -0.18f), new Vector3(s * 0.6f, 0.06f, -0.25f)));
                c.En(roto, () =>
                {
                    c.Caja(p, new Vector3(0.55f, y0 + 0.4f, 0.42f), new Vector3(0.7f, 0.8f, 0.04f), 0.01f, new Vector3(0f, 65f, -10f));
                    c.Cable(Mat.Rojo, 0.025f, 5, new Vector3(0f, y0 + 0.7f, 0.18f), new Vector3(-0.1f, y0 + 0.4f, 0.4f), new Vector3(0.05f, y0 + 0.1f, 0.35f));
                });
                Danos(new Vector3(-0.15f, y0 + 0.55f, 0.24f), y0 + 1.0f, 0.7f);
            }
            else if (tipo == "condensadores")
            {
                float y0 = Base(baseT, 2.2f, 1.0f);
                c.Simetrico(s => c.Simetrico(k => c.Caja(Mat.Acero, new Vector3(s * 0.95f, y0 + 0.85f, k * 0.25f), new Vector3(0.07f, 1.7f, 0.07f))));
                for (int n = 0; n < 2; n++)
                {
                    float y = y0 + 0.2f + n * 0.8f;
                    c.Caja(Mat.MetalOscuro, new Vector3(0f, y, 0f), new Vector3(2.0f, 0.07f, 0.58f), 0.01f);
                    for (int i = 0; i < 5; i++)
                    {
                        float x = -0.72f + i * 0.36f;
                        c.Caja(p, new Vector3(x, y + 0.3f, 0f), new Vector3(0.28f, 0.52f, 0.34f), 0.04f);
                        c.En(entero, () => c.Cilindro(Mat.Blanco, new Vector3(x, y + 0.61f, 0f), 0.04f, 0.12f, Eje.Y, 6));
                    }
                }
                for (int i = 0; i < ais; i++) Aislador(new Vector3((i - (ais - 1) * 0.5f) * 0.8f, y0 + 1.72f, 0f), 0.34f);
                c.Caja(Mat.Acero, new Vector3(0f, y0 + 1.68f, 0f), new Vector3(2.0f, 0.07f, 0.3f));
                Danos(new Vector3(0f, y0 + 0.5f, 0.18f), y0 + 1.75f, 1.0f);
            }
            else // gemelos
            {
                float y0 = Base(baseT, 3.0f, 1.3f);
                c.Simetrico(s =>
                {
                    c.Caja(p, new Vector3(s * 0.75f, y0 + 0.5f, 0f), new Vector3(0.85f, 1.0f, 0.75f), 0.14f);
                    c.Cilindro(Mat.MetalOscuro, new Vector3(s * 0.75f, y0 + 1.04f, 0f), 0.32f, 0.1f, Eje.Y, 12);
                    for (int i = 0; i < ais; i++) Aislador(new Vector3(s * 0.75f + (i - (ais - 1) * 0.5f) * 0.25f, y0 + 1.08f, 0f), 0.42f);
                    Rayo(new Vector3(s * 0.75f, y0 + 0.55f, 0.385f), 0.36f);
                });
                c.En(entero, () => c.Simetrico(k => c.Cable(Mat.Acero, 0.028f, 6, new Vector3(-0.75f, y0 + 1.52f, k * 0.05f), new Vector3(0f, y0 + 1.75f, k * 0.12f), new Vector3(0.75f, y0 + 1.52f, k * 0.05f))));
                c.Caja(Mat.Hormigon, new Vector3(0f, y0 + 0.75f, 0f), new Vector3(0.16f, 1.5f, 1.1f), 0.03f);
                Danos(new Vector3(0.75f, y0 + 0.7f, 0.39f), y0 + 1.1f, 1.3f);
            }

            if (f.Si("cerco"))
            {
                float w = 1.45f, d = 1.15f;
                c.Simetrico(s =>
                {
                    for (int i = 0; i < 4; i++) c.Caja(Mat.Acero, new Vector3(s * w, 0.55f, -d + i * d * 2f / 3f), new Vector3(0.07f, 1.1f, 0.07f));
                    for (int j = 0; j < 2; j++) c.Caja(Mat.Acero, new Vector3(s * w, 0.5f + j * 0.5f, 0f), new Vector3(0.035f, 0.05f, d * 2f));
                    c.Caja(Mat.Acero, new Vector3(s * w * 0.33f, 0.55f, -d), new Vector3(0.07f, 1.1f, 0.07f));
                });
                for (int j = 0; j < 2; j++) c.Caja(Mat.Acero, new Vector3(0f, 0.5f + j * 0.5f, -d), new Vector3(w * 2f, 0.05f, 0.035f));
                c.En(entero, () =>
                {
                    for (int j = 0; j < 2; j++) c.Caja(Mat.Acero, new Vector3(0f, 0.5f + j * 0.5f, d), new Vector3(w * 2f, 0.05f, 0.035f));
                    for (int i = 0; i < 9; i++) c.Caja(Mat.Acero, new Vector3(-w + i * w / 4f, 0.55f, d), new Vector3(0.035f, 1.1f, 0.035f));
                    c.Caja(Mat.Amarillo, new Vector3(0f, 0.75f, d + 0.04f), new Vector3(0.45f, 0.35f, 0.03f), 0.008f);
                });
                c.En(roto, () =>
                {
                    c.Simetrico(s => c.Caja(Mat.Acero, new Vector3(s * 0.85f, 0.06f, d + 0.3f), new Vector3(1.0f, 0.04f, 0.05f), 0f, new Vector3(0f, s * 20f, 0f)));
                    c.Caja(Mat.Amarillo, new Vector3(0.1f, 0.03f, d + 0.35f), new Vector3(0.45f, 0.03f, 0.35f), 0f, new Vector3(0f, 25f, 0f));
                });
            }
        }

        float Base(string tipo, float ancho, float fondo)
        {
            if (tipo == "patines")
            {
                c.Simetrico(s => c.Perfil(Mat.MetalOscuro, new[] { new Vector2(-fondo * 0.55f, 0.14f), new Vector2(-fondo * 0.45f, 0f), new Vector2(fondo * 0.45f, 0f), new Vector2(fondo * 0.55f, 0.14f) }, 0.14f, s * ancho * 0.33f));
                return 0.14f;
            }
            if (tipo == "ruedas")
            {
                c.Simetrico(s => c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.03f, s * 0.38f), new Vector3(ancho, 0.06f, 0.08f)));
                c.Simetrico(s => c.Simetrico(k => c.Cilindro(Mat.Acero, new Vector3(s * 0.42f, 0.16f, k * 0.38f), 0.11f, 0.09f, Eje.Z, 10)));
                c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.23f, 0f), new Vector3(1.1f, 0.1f, 0.9f), 0.02f);
                return 0.28f;
            }
            if (tipo == "patas")
            {
                c.Simetrico(s =>
                {
                    c.Caja(Mat.MetalOscuro, new Vector3(s * 0.35f, 0.3f, 0f), new Vector3(0.09f, 0.6f, 0.09f), 0.01f);
                    c.Caja(Mat.Hormigon, new Vector3(s * 0.35f, 0.05f, 0f), new Vector3(0.24f, 0.1f, 0.3f), 0.02f);
                });
                return 0.55f;
            }
            c.Caja(Mat.Hormigon, new Vector3(0f, 0.07f, 0f), new Vector3(ancho, 0.14f, fondo), 0.03f);
            return 0.14f;
        }

        void Radiadores(int lados, float x, float y, float alto, float fondo)
        {
            if (lados <= 0) return;
            for (int s = -1; s <= 1; s += 2)
            {
                if (lados == 1 && s > 0) break;
                for (int i = 0; i < 4; i++) c.Caja(Mat.Acero, new Vector3(s * (x + 0.19f), y, -fondo * 0.5f + i * fondo / 3f), new Vector3(0.28f, alto, 0.045f), 0.012f);
                for (int j = -1; j <= 1; j += 2) c.Barra(Mat.MetalOscuro, new Vector3(s * (x - 0.02f), y + j * alto * 0.38f, 0f), new Vector3(s * (x + 0.28f), y + j * alto * 0.38f, 0f), 0.035f, 6);
            }
        }

        // Aislador de porcelana con faldones; al romperse queda el munon y los trozos.
        void Aislador(Vector3 p, float alto)
        {
            float r = 0.04f + alto * 0.08f;
            c.Cilindro(Mat.MetalOscuro, p + new Vector3(0f, 0.02f, 0f), r * 1.1f, 0.05f, Eje.Y, 8);
            c.En(entero, () =>
            {
                c.Revolucion(Mat.Blanco, p, Eje.Y, 7, new Vector2(r * 0.5f, 0.03f), new Vector2(r, alto * 0.25f), new Vector2(r * 0.45f, alto * 0.42f), new Vector2(r, alto * 0.62f),
                    new Vector2(r * 0.35f, alto * 0.8f), new Vector2(r * 0.35f, alto));
            });
            c.En(roto, () => c.Cono(Mat.MetalOscuro, p + new Vector3(0f, alto * 0.14f, 0f), r * 0.6f, r * 0.2f, alto * 0.22f, Eje.Y, 5));
        }

        void Rayo(Vector3 p, float alto)
        {
            float h = alto * 0.5f;
            c.Frente(Mat.Amarillo, new[] { new Vector2(p.x - h * 1.05f, p.y - h * 0.75f), new Vector2(p.x + h * 1.05f, p.y - h * 0.75f), new Vector2(p.x, p.y + h) }, 0.02f, p.z);
            c.Frente(Mat.MetalOscuro, new[] { new Vector2(p.x + h * 0.15f, p.y + h * 0.5f), new Vector2(p.x - h * 0.3f, p.y - h * 0.1f), new Vector2(p.x, p.y - h * 0.1f), new Vector2(p.x - h * 0.15f, p.y - h * 0.65f),
                new Vector2(p.x + h * 0.32f, p.y + h * 0.05f), new Vector2(p.x + h * 0.02f, p.y + h * 0.05f) }, 0.02f, p.z + 0.008f);
        }

        // Hollin, chispas y trozos.
        void Danos(Vector3 herida, float tope, float radio)
        {
            c.En(roto, () =>
            {
                c.Frente(Mat.MetalOscuro, new[] { new Vector2(herida.x - 0.24f, herida.y - 0.05f), new Vector2(herida.x - 0.05f, herida.y - 0.2f), new Vector2(herida.x + 0.06f, herida.y - 0.08f), new Vector2(herida.x + 0.26f, herida.y - 0.1f),
                    new Vector2(herida.x + 0.1f, herida.y + 0.07f), new Vector2(herida.x + 0.15f, herida.y + 0.25f), new Vector2(herida.x - 0.07f, herida.y + 0.1f) }, 0.015f, herida.z + 0.035f);
                var a = new Vector3(herida.x * 0.5f, tope, herida.z * 0.5f);
                c.Cable(Mat.LuzCian, 0.016f, 5, a, a + new Vector3(0.12f, 0.2f, 0.05f), a + new Vector3(0.04f, 0.24f, 0.08f), a + new Vector3(0.24f, 0.48f, 0.1f));
                c.Cable(Mat.LuzCian, 0.012f, 5, a, a + new Vector3(-0.16f, 0.14f, 0.1f), a + new Vector3(-0.13f, 0.24f, 0.12f), a + new Vector3(-0.3f, 0.3f, 0.15f));
                for (int i = 0; i < 6; i++)
                {
                    float x = c.Rango(-radio, radio), z = c.Rango(radio * 0.6f, radio);
                    c.Caja(i % 2 == 0 ? Mat.Acero : Mat.MetalOscuro, new Vector3(x, 0.05f, z), new Vector3(c.Rango(0.08f, 0.2f), 0.07f, c.Rango(0.07f, 0.14f)), 0f, new Vector3(0f, c.Rango(0f, 180f), c.Rango(-15f, 15f)));
                }
            });
        }
    }
}
