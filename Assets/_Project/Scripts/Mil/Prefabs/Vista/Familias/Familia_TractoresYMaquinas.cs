using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Maquinas de trabajo. E: maquina(tractor|cargadora|autoelevador|retro|cosechadora|aplanadora|niveladora|minicargadora|pulverizadora|volquete),
    // cabina(abierta|rops|cerrada|jaula), implemento(ninguno|arado|balas|cuchara|garras|cajas|zanjadora|sembradora), baliza(0|1), escape(vertical|trasero)
    [FamiliaMil("tractores_y_maquinas", "ruedas")]
    public sealed class Familia_TractoresYMaquinas : IFamiliaDePieza
    {
        ConstructorDePieza c;
        Mat chapa = Mat.Acento;

        void Par(string nombre, float x, float r, float z, float ancho, Mat llanta = Mat.Amarillo)
        {
            c.Simetrico(s =>
            {
                c.Rueda("Rueda_" + nombre + (s < 0 ? "I" : "D"), new Vector3(s * x, r, z), r, ancho, Mat.Goma, llanta, r > 0.6f ? 16 : 12);
                if (r > 0.6f)   // tacos de traccion
                    c.En(c.Plano.Buscar("Rueda_" + nombre + (s < 0 ? "I" : "D")), () => c.Repetir(12, i =>
                    {
                        float g = i * Mathf.PI / 6f;
                        c.Caja(Mat.Goma, new Vector3(s * x, r + Mathf.Sin(g) * r * 0.97f, z + Mathf.Cos(g) * r * 0.97f), new Vector3(ancho * 0.96f, 0.09f, 0.14f), 0.02f, new Vector3(90f - g * Mathf.Rad2Deg, 0f, 0f));
                    }));
            });
        }

        void Guarda(float x, float r, float z, float ancho, Mat m)
        {
            float a = r + 0.08f, b = r + 0.18f;
            c.Perfil(m, new[]
            {
                new Vector2(z - b, r), new Vector2(z - b * 0.72f, r + b * 0.72f), new Vector2(z - b * 0.3f, r + b), new Vector2(z + b * 0.3f, r + b), new Vector2(z + b * 0.72f, r + b * 0.72f),
                new Vector2(z + a * 0.7f, r + a * 0.7f), new Vector2(z + a * 0.28f, r + a * 0.96f), new Vector2(z - a * 0.28f, r + a * 0.96f), new Vector2(z - a * 0.7f, r + a * 0.7f), new Vector2(z - a, r)
            }, ancho, x);
        }

        void Cabina(string tipo, Vector3 base_, float ancho, float largo, float alto)
        {
            float hx = ancho * 0.5f, hz = largo * 0.5f, y = base_.y, z = base_.z;
            c.Caja(Mat.Cuero, new Vector3(0f, y + 0.22f, z - hz * 0.45f), new Vector3(0.45f, 0.14f, 0.4f), 0.05f);
            c.Caja(Mat.Cuero, new Vector3(0f, y + 0.55f, z - hz * 0.45f - 0.22f), new Vector3(0.45f, 0.55f, 0.12f), 0.05f);
            c.Barra(Mat.MetalOscuro, new Vector3(0f, y, z + hz * 0.6f), new Vector3(0f, y + 0.6f, z + hz * 0.3f), 0.04f);
            c.Anillo(Mat.Negro, new Vector3(0f, y + 0.62f, z + hz * 0.28f), 0.19f, 0.045f, Eje.Y, 14, 6);
            c.Asiento(new Vector3(0f, y + 0.3f, z - hz * 0.4f));
            if (tipo == "abierta") return;
            if (tipo == "rops")
            {
                c.Simetrico(s => c.Barra(Mat.MetalOscuro, new Vector3(s * hx, y - 0.1f, z - hz), new Vector3(s * hx * 0.9f, y + alto, z - hz), 0.055f));
                c.Barra(Mat.MetalOscuro, new Vector3(-hx * 0.9f, y + alto, z - hz), new Vector3(hx * 0.9f, y + alto, z - hz), 0.055f);
                c.Caja(chapa, new Vector3(0f, y + alto + 0.07f, z - hz * 0.4f), new Vector3(ancho, 0.08f, largo * 0.75f), 0.03f);
                return;
            }
            c.Simetrico(s => { for (int k = -1; k <= 1; k += 2) c.Barra(Mat.MetalOscuro, new Vector3(s * hx, y - 0.05f, z + k * hz), new Vector3(s * hx * 0.94f, y + alto, z + k * hz * 0.92f), 0.045f, 6); });
            c.Caja(tipo == "jaula" ? Mat.MetalOscuro : chapa, new Vector3(0f, y + alto + 0.06f, z), new Vector3(ancho * 1.08f, 0.13f, largo * 1.08f), 0.05f);
            if (tipo == "cerrada")
            {
                c.Caja(chapa, new Vector3(0f, y + 0.16f, z), new Vector3(ancho, 0.32f, largo), 0.05f);
                c.Simetrico(s => c.Caja(Mat.Vidrio, new Vector3(s * hx * 0.95f, y + alto * 0.62f, z), new Vector3(0.02f, alto * 0.62f, largo * 0.82f)));
                c.Caja(Mat.Vidrio, new Vector3(0f, y + alto * 0.62f, z + hz * 0.95f), new Vector3(ancho * 0.84f, alto * 0.62f, 0.02f));
                c.Caja(Mat.Vidrio, new Vector3(0f, y + alto * 0.62f, z - hz * 0.95f), new Vector3(ancho * 0.84f, alto * 0.62f, 0.02f));
            }
            else
            {
                c.Repetir(5, i => c.Barra(Mat.MetalOscuro, new Vector3(-hx + i * ancho / 4f, y + alto, z - hz), new Vector3(-hx + i * ancho / 4f, y + alto, z + hz), 0.03f, 6));
                c.Repetir(3, i => c.Barra(Mat.MetalOscuro, new Vector3(-hx, y + 0.3f + i * 0.35f, z - hz * 0.95f), new Vector3(hx, y + 0.3f + i * 0.35f, z - hz * 0.95f), 0.025f, 6));
            }
        }

        // Cuchara / balde: perfil en J extruido.
        void Cuchara(Mat m, float x, float y, float z, float ancho, float t)
        {
            c.Perfil(m, new[] { new Vector2(z, y + 0.65f * t), new Vector2(z - 0.05f * t, y + 0.15f * t), new Vector2(z + 0.15f * t, y), new Vector2(z + 0.75f * t, y), new Vector2(z + 0.75f * t, y + 0.07f * t), new Vector2(z + 0.2f * t, y + 0.1f * t), new Vector2(z + 0.08f * t, y + 0.22f * t), new Vector2(z + 0.1f * t, y + 0.65f * t) }, ancho, x);
            c.Simetrico(s => c.Perfil(m, new[] { new Vector2(z, y + 0.65f * t), new Vector2(z, y + 0.1f * t), new Vector2(z + 0.15f * t, y), new Vector2(z + 0.75f * t, y) }, 0.05f, x + s * ancho * 0.5f));
        }

        public void Armar(FichaDePieza f, ConstructorDePieza con, int lod)
        {
            c = con;
            string m = f.Texto("maquina", "tractor"), cab = f.Texto("cabina", "abierta"), imp = f.Texto("implemento", "ninguno"), esc = f.Texto("escape", "vertical");
            float largoCol = 4f, anchoCol = 2f, altoCol = 1.4f, yTecho = 2.4f, zTecho = -0.4f;

            if (m == "tractor")
            {
                float R = 0.85f, r = 0.45f;
                Par("T", 0.9f, R, -0.9f, 0.46f); Par("D", 0.72f, r, 1.25f, 0.26f);
                c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.72f, 0.2f), new Vector3(0.6f, 0.45f, 2.6f), 0.08f);
                c.Barra(Mat.MetalOscuro, new Vector3(-0.7f, r, 1.25f), new Vector3(0.7f, r, 1.25f), 0.08f);
                c.Barra(Mat.MetalOscuro, new Vector3(-0.85f, R, -0.9f), new Vector3(0.85f, R, -0.9f), 0.12f);
                c.Casco(chapa, 0f, (0.05f, 0.78f, 0.85f, 1.55f, 0.15f), (1.3f, 0.68f, 0.85f, 1.45f, 0.18f), (1.68f, 0.6f, 0.9f, 1.36f, 0.22f));
                c.Repetir(5, i => c.Caja(Mat.Negro, new Vector3(0f, 0.98f + i * 0.08f, 1.685f), new Vector3(0.4f, 0.04f, 0.03f)));
                c.Simetrico(s => { c.Cilindro(Mat.LuzAmbar, new Vector3(s * 0.33f, 1.36f, 1.6f), 0.08f, 0.08f, Eje.Z, 10); Guarda(s * 0.82f, R, -0.9f, 0.5f, chapa); });
                c.Caja(chapa, new Vector3(0f, 0.95f, -0.6f), new Vector3(1.05f, 0.14f, 1.3f), 0.04f);
                Cabina(cab, new Vector3(0f, 1.02f, -0.7f), 1.1f, 1.2f, 1.45f);
                yTecho = 2.6f; zTecho = -0.7f; largoCol = 3.6f; anchoCol = 2.3f;
            }
            else if (m == "cargadora")
            {
                float R = 0.75f;
                Par("T", 0.98f, R, -1.15f, 0.5f); Par("D", 0.98f, R, 1.15f, 0.5f);
                c.Casco(chapa, 0f, (-2.25f, 1.3f, 0.75f, 1.65f, 0.2f), (-1.9f, 1.45f, 0.6f, 1.85f, 0.1f), (-0.35f, 1.4f, 0.6f, 1.6f, 0.08f));
                c.Caja(chapa, new Vector3(0f, 0.95f, 0.75f), new Vector3(1.25f, 0.7f, 1.6f), 0.08f);
                c.Cilindro(Mat.MetalOscuro, new Vector3(0f, 0.9f, -0.15f), 0.22f, 1.0f, Eje.Y, 10);
                c.Simetrico(s =>
                {
                    Guarda(s * 0.98f, R, -1.15f, 0.54f, chapa);
                    c.Barra(chapa, new Vector3(s * 0.6f, 1.55f, 0.55f), new Vector3(s * 0.65f, 0.75f, 2.3f), 0.11f);
                    c.Barra(Mat.Acero, new Vector3(s * 0.45f, 0.9f, 0.9f), new Vector3(s * 0.55f, 1.1f, 1.75f), 0.055f);
                    c.Caja(chapa, new Vector3(s * 0.6f, 1.35f, 0.55f), new Vector3(0.2f, 0.45f, 0.35f), 0.05f);
                });
                c.Repetir(4, i => c.Caja(Mat.Negro, new Vector3(0f, 1.0f + i * 0.16f, -2.26f), new Vector3(0.9f, 0.08f, 0.03f)));
                if (imp == "garras")
                {
                    c.Barra(Mat.MetalOscuro, new Vector3(-0.9f, 0.6f, 2.35f), new Vector3(0.9f, 0.6f, 2.35f), 0.1f);
                    c.Repetir(2, i => { float x = i == 0 ? -0.6f : 0.6f; c.Cable(Mat.MetalOscuro, 0.08f, 8, new Vector3(x, 0.6f, 2.35f), new Vector3(x, 0.3f, 2.8f), new Vector3(x, 0.35f, 3.4f)); c.Cable(Mat.MetalOscuro, 0.07f, 8, new Vector3(x, 0.75f, 2.35f), new Vector3(x, 1.35f, 2.8f), new Vector3(x, 1.05f, 3.3f)); });
                    c.Repetir(3, i => c.Cilindro(Mat.Madera, new Vector3(0f, 0.6f + (i == 2 ? 0.34f : 0f), i == 0 ? 2.75f : i == 1 ? 3.15f : 2.95f), 0.21f, 3.0f, Eje.X, 10));
                }
                else Cuchara(Mat.MetalOscuro, 0f, 0.22f, 2.2f, 2.5f, 1.3f);
                Cabina(cab, new Vector3(0f, 1.65f, -0.65f), 1.15f, 1.15f, 1.3f);
                yTecho = 3.1f; zTecho = -0.65f; largoCol = 4.6f; anchoCol = 2.5f;
            }
            else if (m == "autoelevador")
            {
                Par("D", 0.6f, 0.38f, 0.65f, 0.3f); Par("T", 0.55f, 0.3f, -0.7f, 0.24f);
                c.Casco(chapa, 0f, (-1.25f, 1.1f, 0.4f, 1.15f, 0.3f), (-0.8f, 1.2f, 0.25f, 1.2f, 0.12f), (-0.35f, 1.2f, 0.25f, 0.85f, 0.08f), (0.85f, 1.2f, 0.3f, 0.85f, 0.08f));
                c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.7f, -1.24f), new Vector3(0.95f, 0.45f, 0.14f), 0.06f);
                c.Simetrico(s =>
                {
                    c.Caja(Mat.MetalOscuro, new Vector3(s * 0.45f, 1.45f, 1.05f), new Vector3(0.1f, 2.7f, 0.14f), 0.02f);
                    c.Caja(Mat.Acero, new Vector3(s * 0.28f, 0.45f, 1.18f), new Vector3(0.14f, 0.8f, 0.07f), 0.015f);
                    c.Perfil(Mat.Acero, new[] { new Vector2(1.16f, 0.02f), new Vector2(2.3f, 0.02f), new Vector2(2.3f, 0.04f), new Vector2(1.9f, 0.11f), new Vector2(1.16f, 0.11f) }, 0.15f, s * 0.28f);
                });
                c.Repetir(3, i => c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.4f + i * 1.15f, 1.07f), new Vector3(1.0f, 0.1f, 0.08f), 0.02f));
                c.Barra(Mat.Acero, new Vector3(0f, 0.3f, 0.98f), new Vector3(0f, 2.2f, 0.98f), 0.06f);
                if (imp == "cajas")
                {
                    c.Caja(Mat.Madera, new Vector3(0f, 0.17f, 1.75f), new Vector3(1.1f, 0.13f, 1.0f), 0.02f);
                    c.Caja(Mat.Arena, new Vector3(0f, 0.53f, 1.75f), new Vector3(1.0f, 0.58f, 0.9f), 0.05f);
                    c.Caja(Mat.Madera, new Vector3(0.1f, 1.06f, 1.72f), new Vector3(0.65f, 0.46f, 0.62f), 0.04f, new Vector3(0f, 14f, 0f));
                }
                Cabina(cab, new Vector3(0f, 0.86f, -0.1f), 1.05f, 1.15f, 1.35f);
                yTecho = 2.3f; zTecho = -0.1f; largoCol = 3.6f; anchoCol = 1.5f;
            }
            else if (m == "retro")
            {
                float R = 0.8f, r = 0.5f;
                Par("T", 0.9f, R, -0.7f, 0.42f); Par("D", 0.85f, r, 1.3f, 0.3f);
                c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.75f, 0.2f), new Vector3(0.9f, 0.4f, 2.8f), 0.08f);
                c.Casco(chapa, 0f, (0.2f, 1.0f, 0.9f, 1.65f, 0.15f), (1.65f, 0.85f, 0.9f, 1.45f, 0.2f));
                c.Caja(chapa, new Vector3(0f, 0.98f, -0.6f), new Vector3(1.3f, 0.16f, 1.6f), 0.04f);
                c.Simetrico(s => { Guarda(s * 0.86f, R, -0.7f, 0.46f, chapa); c.Barra(chapa, new Vector3(s * 0.56f, 1.3f, 0.5f), new Vector3(s * 0.6f, 0.55f, 2.25f), 0.08f); });
                Cuchara(Mat.MetalOscuro, 0f, 0.18f, 2.1f, 1.9f, 0.9f);
                Cabina(cab, new Vector3(0f, 1.05f, -0.45f), 1.15f, 1.15f, 1.45f);
                // brazo trasero excavador
                c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.85f, -1.55f), new Vector3(1.0f, 0.5f, 0.35f), 0.08f);
                c.Cable(chapa, 0.14f, 8, new Vector3(0f, 0.9f, -1.75f), new Vector3(0f, 2.5f, -2.45f), new Vector3(0f, 2.85f, -3.0f));
                c.Barra(chapa, new Vector3(0f, 2.85f, -3.0f), new Vector3(0f, 0.95f, -3.6f), 0.11f);
                c.Barra(Mat.Acero, new Vector3(0f, 1.05f, -1.8f), new Vector3(0f, 2.15f, -2.2f), 0.065f);
                c.Perfil(Mat.MetalOscuro, new[] { new Vector2(-3.75f, 1.05f), new Vector2(-3.45f, 1.0f), new Vector2(-3.0f, 0.55f), new Vector2(-3.15f, 0.3f), new Vector2(-3.65f, 0.4f) }, 0.6f);
                c.Simetrico(s => { c.Barra(Mat.MetalOscuro, new Vector3(s * 0.45f, 0.8f, -1.55f), new Vector3(s * 1.35f, 0.08f, -1.75f), 0.08f); c.Caja(Mat.MetalOscuro, new Vector3(s * 1.38f, 0.05f, -1.75f), new Vector3(0.36f, 0.1f, 0.36f), 0.03f); });
                yTecho = 2.65f; zTecho = -0.45f; largoCol = 5.8f; anchoCol = 2.3f;
            }
            else if (m == "cosechadora")
            {
                float R = 0.9f, r = 0.5f;
                Par("D", 1.15f, R, 0.9f, 0.55f); Par("T", 1.0f, r, -1.9f, 0.32f);
                c.Casco(chapa, 0f, (-2.7f, 1.3f, 1.2f, 2.0f, 0.2f), (-1.9f, 1.7f, 0.85f, 2.6f, 0.12f), (0.6f, 1.7f, 0.85f, 2.6f, 0.08f), (1.2f, 1.5f, 1.0f, 1.9f, 0.1f));
                c.Barra(Mat.MetalOscuro, new Vector3(-1.1f, r, -1.9f), new Vector3(1.1f, r, -1.9f), 0.1f);
                c.Caja(Mat.MetalOscuro, new Vector3(0f, r + 0.35f, -1.9f), new Vector3(0.6f, 0.6f, 0.4f), 0.08f);
                c.Cuna(chapa, new Vector3(0f, 0.85f, 1.75f), new Vector3(1.4f, 0.6f, 1.1f));
                c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.32f, 2.35f), new Vector3(3.9f, 0.12f, 0.75f), 0.03f);
                c.Simetrico(s =>
                {
                    c.Perfil(chapa, new[] { new Vector2(1.95f, 0.26f), new Vector2(3.15f, 0.2f), new Vector2(2.6f, 0.85f), new Vector2(1.95f, 0.85f) }, 0.12f, s * 1.98f);
                    c.Cilindro(Mat.Rojo, new Vector3(s * 1.75f, 0.8f, 2.75f), 0.4f, 0.05f, Eje.X, 6);
                });
                var molinete = c.NuevoGrupo("Molinete", new Vector3(0f, 0.8f, 2.75f), Mov.Giro, Vector3.right, 0.6f);
                c.En(molinete, () =>
                {
                    c.Cilindro(Mat.Acero, new Vector3(0f, 0.8f, 2.75f), 0.07f, 3.75f, Eje.X, 8);
                    c.Repetir(6, i => { float g = i * Mathf.PI / 3f, y = 0.8f + Mathf.Sin(g) * 0.36f, z = 2.75f + Mathf.Cos(g) * 0.36f; c.Barra(Mat.Rojo, new Vector3(-1.75f, y, z), new Vector3(1.75f, y, z), 0.035f, 6); });
                });
                c.Repetir(12, i => c.Cono(Mat.Acero, new Vector3(-1.75f + i * 0.318f, 0.3f, 2.85f), 0.05f, 0.004f, 0.32f, Eje.Z, 6));
                c.Cable(chapa, 0.14f, 10, new Vector3(-0.85f, 2.3f, -0.8f), new Vector3(-1.25f, 2.95f, -0.9f), new Vector3(-2.3f, 3.05f, -1.6f));
                c.Caja(Mat.MetalOscuro, new Vector3(0f, 2.68f, -1.0f), new Vector3(1.4f, 0.18f, 1.2f), 0.05f);
                Cabina(cab, new Vector3(0f, 1.95f, 1.2f), 1.25f, 1.05f, 1.25f);
                c.Caja(Mat.MetalOscuro, new Vector3(0f, 1.9f, 1.2f), new Vector3(1.35f, 0.14f, 1.15f), 0.03f);
                yTecho = 3.35f; zTecho = 1.2f; largoCol = 5.8f; anchoCol = 3.9f; altoCol = 2.2f;
            }
            else if (m == "aplanadora")
            {
                var g = c.NuevoGrupo("Rodillo", new Vector3(0f, 0.7f, 1.3f), Mov.Rueda, Vector3.right);
                c.En(g, () => { c.Cilindro(Mat.Acero, new Vector3(0f, 0.7f, 1.3f), 0.7f, 1.9f, Eje.X, 20); c.Simetrico(s => c.Cilindro(Mat.MetalOscuro, new Vector3(s * 0.97f, 0.7f, 1.3f), 0.22f, 0.08f, Eje.X, 10)); });
                Par("T", 0.85f, 0.65f, -1.0f, 0.55f);
                c.Simetrico(s => { c.Caja(chapa, new Vector3(s * 1.09f, 0.95f, 1.3f), new Vector3(0.14f, 0.6f, 0.3f), 0.04f); c.Caja(chapa, new Vector3(s * 1.09f, 1.3f, 0.75f), new Vector3(0.14f, 0.2f, 1.3f), 0.04f); });
                c.Caja(chapa, new Vector3(0f, 1.55f, 1.0f), new Vector3(2.32f, 0.22f, 0.8f), 0.08f);
                c.Casco(chapa, 0f, (-1.95f, 1.0f, 0.7f, 1.55f, 0.3f), (-1.4f, 1.1f, 0.55f, 1.7f, 0.12f), (-0.1f, 1.1f, 0.75f, 1.45f, 0.1f), (0.65f, 0.7f, 1.2f, 1.6f, 0.15f));
                Cabina(cab, new Vector3(0f, 1.5f, -0.6f), 1.15f, 1.0f, 1.35f);
                yTecho = 2.95f; zTecho = -0.6f; largoCol = 4f; anchoCol = 2.3f;
            }
            else if (m == "niveladora")
            {
                float R = 0.6f;
                Par("D", 0.95f, R, 2.7f, 0.34f); Par("M", 0.95f, R, -1.0f, 0.34f); Par("T", 0.95f, R, -2.3f, 0.34f);
                c.Cable(chapa, 0.16f, 8, new Vector3(0f, 0.9f, 2.75f), new Vector3(0f, 1.75f, 2.1f), new Vector3(0f, 1.75f, 0.1f), new Vector3(0f, 1.2f, -0.5f));
                c.Barra(Mat.MetalOscuro, new Vector3(-0.95f, R, 2.7f), new Vector3(0.95f, R, 2.7f), 0.08f);
                c.Casco(chapa, 0f, (-3.0f, 1.0f, 1.0f, 1.65f, 0.25f), (-2.5f, 1.2f, 0.85f, 1.85f, 0.12f), (-0.4f, 1.1f, 0.85f, 1.5f, 0.12f));
                c.Caja(Mat.MetalOscuro, new Vector3(0f, R, -1.65f), new Vector3(1.55f, 0.35f, 1.9f), 0.08f);
                c.Cilindro(Mat.MetalOscuro, new Vector3(0f, 0.95f, 0.8f), 0.6f, 0.14f, Eje.Y, 14);
                c.Caja(Mat.Acero, new Vector3(0f, 0.42f, 0.8f), new Vector3(3.0f, 0.55f, 0.1f), 0.02f, new Vector3(-12f, -28f, 0f));
                c.Simetrico(s => c.Barra(Mat.MetalOscuro, new Vector3(s * 0.35f, 0.95f, 0.8f), new Vector3(s * 0.55f, 0.5f, 0.8f + s * 0.3f), 0.06f));
                c.Barra(Mat.MetalOscuro, new Vector3(0f, 1.75f, 0.8f), new Vector3(0f, 0.95f, 0.8f), 0.12f);
                Cabina(cab, new Vector3(0f, 1.6f, -0.95f), 1.1f, 1.05f, 1.35f);
                yTecho = 3.05f; zTecho = -0.95f; largoCol = 6.2f; anchoCol = 2.6f;
            }
            else if (m == "minicargadora")
            {
                float r = 0.36f;
                Par("T", 0.72f, r, -0.55f, 0.28f); Par("D", 0.72f, r, 0.55f, 0.28f);
                c.Casco(chapa, 0f, (-1.15f, 1.0f, 0.45f, 1.15f, 0.15f), (-0.9f, 1.1f, 0.25f, 1.15f, 0.08f), (0.85f, 1.1f, 0.25f, 0.75f, 0.1f));
                c.Simetrico(s =>
                {
                    c.Caja(chapa, new Vector3(s * 0.66f, 1.05f, -0.8f), new Vector3(0.16f, 1.1f, 0.4f), 0.05f);
                    c.Cable(chapa, 0.085f, 8, new Vector3(s * 0.68f, 1.55f, -0.8f), new Vector3(s * 0.68f, 1.35f, 0.6f), new Vector3(s * 0.62f, 0.45f, 1.15f));
                    c.Barra(Mat.Acero, new Vector3(s * 0.66f, 0.8f, -0.55f), new Vector3(s * 0.68f, 1.4f, -0.15f), 0.045f);
                });
                if (imp == "zanjadora")
                {
                    c.Perfil(Mat.MetalOscuro, new[] { new Vector2(1.1f, 0.65f), new Vector2(1.35f, 0.75f), new Vector2(2.35f, 0.12f), new Vector2(2.15f, 0f) }, 0.14f);
                    c.Repetir(8, i => { float t = i / 7f; c.Caja(Mat.Acero, Vector3.Lerp(new Vector3(0f, 0.78f, 1.35f), new Vector3(0f, 0.18f, 2.35f), t), new Vector3(0.2f, 0.09f, 0.09f), 0f, new Vector3(32f, 0f, 0f)); });
                    c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.55f, 1.18f), new Vector3(1.3f, 0.4f, 0.1f), 0.03f);
                    c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.55f, 0.98f), new Vector3(0.55f, 0.28f, 0.36f), 0.05f);   // enganche al chasis
                }
                else Cuchara(Mat.MetalOscuro, 0f, 0.04f, 1.12f, 1.6f, 0.75f);
                Cabina(cab, new Vector3(0f, 0.8f, -0.1f), 1.0f, 1.0f, 1.2f);
                yTecho = 2.1f; zTecho = -0.1f; largoCol = 3f; anchoCol = 1.8f;
            }
            else if (m == "pulverizadora")
            {
                float R = 0.75f, x = 1.05f;
                Par("D", x, R, 1.5f, 0.2f); Par("T", x, R, -1.4f, 0.2f);
                c.Simetrico(s => { foreach (var z in new[] { 1.5f, -1.4f }) { c.Barra(Mat.MetalOscuro, new Vector3(s * (x - 0.16f), R, z), new Vector3(s * 0.7f, 1.6f, z), 0.08f); c.Barra(Mat.MetalOscuro, new Vector3(s * (x - 0.16f), R, z), new Vector3(s * x, R, z), 0.06f); } });
                c.Caja(Mat.MetalOscuro, new Vector3(0f, 1.6f, 0.05f), new Vector3(1.5f, 0.2f, 3.4f), 0.05f);
                c.Cilindro(Mat.Blanco, new Vector3(0f, 2.25f, -0.65f), 0.65f, 1.6f, Eje.Z, 16);
                c.Repetir(2, i => c.Anillo(chapa, new Vector3(0f, 2.25f, -1.1f + i * 0.9f), 0.66f, 0.09f, Eje.Z, 16, 6));
                c.Casco(chapa, 0f, (1.0f, 1.0f, 1.65f, 2.15f, 0.15f), (1.9f, 0.7f, 1.6f, 1.95f, 0.25f));
                c.Simetrico(s =>
                {
                    c.Barra(chapa, new Vector3(s * 0.3f, 1.75f, -1.75f), new Vector3(s * 4.0f, 1.6f, -1.95f), 0.045f, 6);
                    c.Barra(chapa, new Vector3(s * 0.3f, 1.25f, -1.75f), new Vector3(s * 4.0f, 1.4f, -1.95f), 0.045f, 6);
                    c.Repetir(6, i => { float t = (i + 0.5f) / 6f; var a = new Vector3(s * (0.3f + 3.7f * t), 1.75f - 0.15f * t, -1.75f - 0.2f * t); c.Barra(Mat.MetalOscuro, a, new Vector3(a.x, 1.02f + 0.35f * t, a.z), 0.03f, 6); c.Cono(Mat.Amarillo, new Vector3(a.x, 0.98f + 0.35f * t, a.z), 0.08f, 0.03f, 0.1f, Eje.Y, 6); });
                });
                c.Barra(Mat.MetalOscuro, new Vector3(0f, 1.25f, -1.75f), new Vector3(0f, 1.8f, -1.7f), 0.08f);
                Cabina(cab, new Vector3(0f, 2.1f, 0.8f), 1.1f, 1.0f, 1.2f);
                yTecho = 3.45f; zTecho = 0.8f; largoCol = 4.4f; anchoCol = 2.4f; altoCol = 2.2f;
            }
            else // volquete de obra
            {
                float R = 0.7f, r = 0.5f;
                Par("D", 0.95f, R, 0.9f, 0.5f); Par("T", 0.85f, r, -1.3f, 0.36f);
                c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.75f, -0.2f), new Vector3(0.9f, 0.4f, 2.8f), 0.08f);
                c.Perfil(chapa, new[] { new Vector2(0.15f, 1.0f), new Vector2(1.55f, 1.0f), new Vector2(2.35f, 2.0f), new Vector2(2.25f, 2.05f), new Vector2(1.45f, 1.18f), new Vector2(0.3f, 1.18f), new Vector2(0.15f, 2.0f), new Vector2(0.02f, 2.0f) }, 1.9f);
                c.Simetrico(s => c.Perfil(chapa, new[] { new Vector2(0.02f, 2.0f), new Vector2(0.15f, 1.0f), new Vector2(1.55f, 1.0f), new Vector2(2.35f, 2.0f) }, 0.09f, s * 0.95f));
                c.Perfil(Mat.Arena, new[] { new Vector2(0.25f, 1.15f), new Vector2(1.5f, 1.15f), new Vector2(2.05f, 1.85f), new Vector2(1.1f, 2.35f), new Vector2(0.2f, 1.9f) }, 1.7f, 0f, 0.6f);
                c.Casco(chapa, 0f, (-2.05f, 1.0f, 0.75f, 1.35f, 0.3f), (-1.65f, 1.2f, 0.65f, 1.45f, 0.12f), (-0.75f, 1.2f, 0.85f, 1.2f, 0.1f));
                Cabina(cab, new Vector3(0f, 1.3f, -0.75f), 1.0f, 0.95f, 1.35f);
                yTecho = 2.75f; zTecho = -0.75f; largoCol = 4.4f; anchoCol = 2.4f;
            }

            if (f.Si("baliza"))
            {
                float y = cab == "abierta" ? 1.9f : yTecho + 0.05f;
                if (cab == "abierta") c.Barra(Mat.MetalOscuro, new Vector3(0.4f, 0.9f, -1.0f), new Vector3(0.4f, y, -1.0f), 0.03f);
                float x = cab == "abierta" ? 0.4f : 0.3f, z = cab == "abierta" ? -1.0f : zTecho - 0.35f;
                c.Cilindro(Mat.MetalOscuro, new Vector3(x, y + 0.04f, z), 0.11f, 0.08f, Eje.Y, 10);
                var g = c.NuevoGrupo("Baliza", new Vector3(x, y + 0.16f, z), Mov.Giro, Vector3.up, 1.5f);
                c.En(g, () => c.Cupula(Mat.LuzAmbar, new Vector3(x, y + 0.07f, z), 0.1f, 0.18f, 10, 3));
            }
            float ye = m == "cosechadora" ? 2.5f : m == "pulverizadora" ? 2.0f : m == "minicargadora" || m == "autoelevador" ? 1.0f : 1.4f;
            Vector3 pe = m == "tractor" ? new Vector3(0.25f, ye, 0.6f) : m == "cargadora" ? new Vector3(0.5f, 1.75f, -1.7f) : m == "autoelevador" ? new Vector3(0.45f, ye, -1.0f) : m == "retro" ? new Vector3(0.3f, ye, 0.75f)
                : m == "cosechadora" ? new Vector3(0.6f, ye, -2.0f) : m == "aplanadora" ? new Vector3(0.35f, 1.55f, -1.5f) : m == "niveladora" ? new Vector3(0.35f, 1.7f, -2.4f) : m == "minicargadora" ? new Vector3(0.3f, ye, -1.0f)
                : m == "pulverizadora" ? new Vector3(0.3f, 1.9f, 1.5f) : new Vector3(0.45f, 1.25f, -1.7f);
            if (esc == "vertical")
            {
                c.Cilindro(Mat.MetalOscuro, pe + new Vector3(0f, 0.45f, 0f), 0.075f, 0.9f, Eje.Y, 10);
                c.Cilindro(Mat.Negro, pe + new Vector3(0f, 1.0f, 0f), 0.055f, 0.22f, Eje.Y, 8);
            }
            else c.Simetrico(s => c.Tubo(Mat.MetalOscuro, new Vector3(s * 0.3f, pe.y - 0.35f, pe.z - 0.25f), 0.09f, 0.06f, 0.4f, Eje.Z, 8));
            c.Colision(new Vector3(0f, altoCol * 0.5f, 0f), new Vector3(anchoCol, altoCol, largoCol));
        }
    }
}
