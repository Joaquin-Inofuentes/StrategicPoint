using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Avion de helice o autogiro. E: ala(alta|baja|biplano|parasol|canard|flex|rotor), motor(nariz|empuje|bimotor), cola(convencional|te|doble|botalones|ve|ninguna),
    // tren(triciclo|cola|flotadores|carenado), cabina(cerrada|abierta|burbuja), armas(ninguna|metralleta), extra(ninguno|carga|tanques|radomo).
    [FamiliaMil("aviones_ligeros", "agua")]
    public sealed class Familia_AvionesLigeros : IFamiliaDePieza
    {
        const float Yf = 1.25f;   // eje del fuselaje

        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            string ala = f.Texto("ala", "alta"), motor = f.Texto("motor", "nariz"), cola = f.Texto("cola", "convencional");
            string tren = f.Texto("tren", "triciclo"), cabina = f.Texto("cabina", "cerrada"), extra = f.Texto("extra", "ninguno");
            float env = f.Num("envergadura", 8f);
            var chapa = Mat.Acento;
            bool nariz = motor == "nariz", flex = ala == "flex", canard = ala == "canard", boom = cola == "botalones";
            float zMorro = nariz ? 1.9f : 2.0f, zFin = boom || flex ? -1.0f : -3.0f;

            // ---- fuselaje
            if (flex)
            {
                c.Casco(chapa, 0f, (-0.8f, 0.55f, Yf - 0.45f, Yf - 0.05f, 0.25f), (0.3f, 0.8f, Yf - 0.55f, Yf + 0.05f, 0.28f), (1.3f, 0.6f, Yf - 0.45f, Yf, 0.3f), (1.8f, 0.15f, Yf - 0.25f, Yf - 0.1f, 0.3f));
                c.Barra(Mat.Metal, new Vector3(0f, Yf - 0.4f, -0.7f), new Vector3(0f, Yf + 1.55f, -0.1f), 0.06f);
                c.Barra(Mat.Metal, new Vector3(0f, Yf - 0.3f, 1.4f), new Vector3(0f, Yf + 1.55f, -0.1f), 0.045f);
            }
            else if (zFin > -2f)
                c.Casco(chapa, 0f, (zFin, 0.5f, Yf - 0.25f, Yf + 0.3f, 0.3f), (-0.2f, 0.95f, Yf - 0.45f, Yf + 0.45f, 0.3f), (1.1f, 0.85f, Yf - 0.45f, Yf + 0.3f, 0.3f), (zMorro, 0.35f, Yf - 0.2f, Yf + 0.05f, 0.3f));
            else
                c.Casco(chapa, 0f, (zFin, 0.14f, Yf + 0.05f, Yf + 0.3f, 0.25f), (-1.4f, 0.55f, Yf - 0.22f, Yf + 0.35f, 0.3f), (-0.2f, 0.95f, Yf - 0.45f, Yf + 0.45f, 0.28f), (1.1f, 0.9f, Yf - 0.45f, Yf + 0.35f, 0.3f), (zMorro, nariz ? 0.62f : 0.3f, Yf - (nariz ? 0.3f : 0.2f), Yf + (nariz ? 0.28f : 0.08f), 0.3f));
            // franja lateral
            c.Simetrico(s => c.Caja(Mat.Blanco, new Vector3(s * (flex ? 0.39f : 0.465f), Yf - 0.08f, 0.35f), new Vector3(0.05f, 0.12f, 1.2f), 0.015f));

            // ---- cabina y tripulacion
            if (cabina == "cerrada")
            {
                c.Casco(Mat.Vidrio, 0f, (-0.55f, 0.72f, Yf + 0.35f, Yf + 0.75f, 0.2f), (0.5f, 0.78f, Yf + 0.3f, Yf + 0.82f, 0.2f), (1.15f, 0.7f, Yf + 0.2f, Yf + 0.4f, 0.2f));
                c.Caja(chapa, new Vector3(0f, Yf + 0.82f, -0.03f), new Vector3(0.66f, 0.07f, 1.0f), 0.03f);
                c.Simetrico(s => c.Barra(chapa, new Vector3(s * 0.34f, Yf + 0.8f, 0.45f), new Vector3(s * 0.34f, Yf + 0.34f, 1.05f), 0.035f));
            }
            else
            {
                Butaca(c, new Vector3(0f, Yf + 0.4f, 0.25f));
                if (!flex && ala == "biplano") Butaca(c, new Vector3(0f, Yf + 0.4f, -0.75f));
                c.Caja(Mat.MetalOscuro, new Vector3(0f, Yf + (flex ? 0f : 0.43f), 0.25f), new Vector3(0.55f, 0.08f, 0.75f), 0.03f);
                if (cabina == "burbuja")
                {
                    c.Casco(Mat.Vidrio, 0f, (-0.45f, 0.4f, Yf + 0.4f, Yf + 0.65f, 0.35f), (0.1f, 0.66f, Yf + 0.4f, Yf + 1.12f, 0.42f), (0.6f, 0.62f, Yf + 0.35f, Yf + 1.05f, 0.42f), (1.15f, 0.3f, Yf + 0.3f, Yf + 0.45f, 0.35f));
                    c.Simetrico(s => c.Barra(Mat.MetalOscuro, new Vector3(s * 0.3f, Yf + 0.45f, -0.3f), new Vector3(s * 0.1f, Yf + 1.1f, 0.2f), 0.025f));
                }
                else c.Caja(Mat.Vidrio, new Vector3(0f, Yf + 0.62f, 0.68f), new Vector3(0.55f, 0.32f, 0.04f), 0.012f, new Vector3(-30f, 0f, 0f));
            }
            c.Asiento(new Vector3(0f, Yf + 0.25f, 0.25f));
            if (f.Entero("asientos", 1) > 1) c.Asiento(new Vector3(0f, Yf + 0.25f, -0.55f));

            // ---- alas
            float m = env * 0.5f;
            if (ala == "alta") { Ala(c, chapa, m, Yf + 0.92f, 0.1f, 1.25f, 0.85f); c.Simetrico(s => c.Barra(Mat.Metal, new Vector3(s * 0.4f, Yf - 0.3f, 0.2f), new Vector3(s * m * 0.55f, Yf + 0.9f, 0.1f), 0.04f)); c.Caja(chapa, new Vector3(0f, Yf + 0.62f, 0.05f), new Vector3(0.45f, 0.55f, 0.6f), 0.08f); }
            else if (ala == "baja") Ala(c, chapa, m, Yf - 0.3f, 0.25f, 1.45f, 0.65f);
            else if (ala == "parasol")
            {
                Ala(c, chapa, m, Yf + 1.55f, 0.15f, 1.3f, 1.3f);
                c.Simetrico(s => { c.Barra(Mat.Metal, new Vector3(s * 0.35f, Yf + 0.3f, 0.65f), new Vector3(s * 0.45f, Yf + 1.52f, 0.45f), 0.04f); c.Barra(Mat.Metal, new Vector3(s * 0.4f, Yf - 0.2f, -0.1f), new Vector3(s * m * 0.5f, Yf + 1.52f, -0.1f), 0.04f); });
            }
            else if (ala == "biplano")
            {
                Ala(c, chapa, m, Yf + 1.3f, 0.45f, 1.1f, 0.95f); Ala(c, chapa, m * 0.88f, Yf - 0.35f, 0.0f, 1.0f, 0.85f);
                c.Simetrico(s =>
                {
                    c.Barra(Mat.MetalOscuro, new Vector3(s * m * 0.65f, Yf - 0.33f, 0.3f), new Vector3(s * m * 0.65f, Yf + 1.3f, 0.75f), 0.045f);
                    c.Barra(Mat.MetalOscuro, new Vector3(s * m * 0.65f, Yf - 0.33f, -0.3f), new Vector3(s * m * 0.65f, Yf + 1.3f, 0.15f), 0.045f);
                    c.Barra(Mat.Metal, new Vector3(s * 0.3f, Yf + 0.35f, 0.6f), new Vector3(s * 0.4f, Yf + 1.3f, 0.7f), 0.035f);
                });
            }
            else if (canard)
            {
                c.Planta(chapa, new[] { new Vector2(0f, 0.45f), new Vector2(m, -1.3f), new Vector2(m, -1.9f), new Vector2(0f, -1.35f), new Vector2(-m, -1.9f), new Vector2(-m, -1.3f) }, 0.1f, Yf - 0.1f, 0.96f);
                c.Planta(chapa, new[] { new Vector2(-m * 0.42f, 1.45f), new Vector2(m * 0.42f, 1.45f), new Vector2(m * 0.42f, 1.75f), new Vector2(0f, 1.95f), new Vector2(-m * 0.42f, 1.75f) }, 0.07f, Yf - 0.05f, 0.96f);
                c.Simetrico(s => c.Perfil(chapa, new[] { new Vector2(-1.35f, Yf - 0.1f), new Vector2(-1.9f, Yf + 1.0f), new Vector2(-2.3f, Yf + 1.0f), new Vector2(-1.95f, Yf - 0.1f) }, 0.08f, s * m * 0.98f, 0.95f));
            }
            else if (flex)
            {
                c.Planta(chapa, new[] { new Vector2(0f, 1.5f), new Vector2(m, -0.9f), new Vector2(m * 0.95f, -1.25f), new Vector2(0f, -0.55f), new Vector2(-m * 0.95f, -1.25f), new Vector2(-m, -0.9f) }, 0.09f, Yf + 1.62f, 0.96f);
                c.Simetrico(s => { c.Barra(Mat.MetalOscuro, new Vector3(0f, Yf + 1.62f, 1.45f), new Vector3(s * m, Yf + 1.64f, -0.95f), 0.05f); c.Barra(Mat.Metal, new Vector3(0f, Yf + 1.6f, 0.3f), new Vector3(s * 0.65f, Yf + 0.35f, 0.75f), 0.03f); });
                c.Barra(Mat.Metal, new Vector3(-0.65f, Yf + 0.35f, 0.75f), new Vector3(0.65f, Yf + 0.35f, 0.75f), 0.035f);
            }
            else   // rotor de autogiro
            {
                var eje = new Vector3(0f, Yf + 1.75f, -0.25f);
                c.Barra(Mat.MetalOscuro, new Vector3(0f, Yf + 0.3f, -0.6f), eje, 0.08f);
                c.Barra(Mat.Metal, new Vector3(0f, Yf + 0.3f, -0.15f), new Vector3(0f, Yf + 1.2f, -0.4f), 0.045f);
                var rot = c.NuevoGrupo("Rotor", eje, Mov.Giro, Vector3.up, 4f);
                c.En(rot, () =>
                {
                    c.Cilindro(Mat.MetalOscuro, eje + new Vector3(0f, 0.06f, 0f), 0.16f, 0.18f, Eje.Y, 12);
                    for (int i = 0; i < 2; i++)
                    {
                        float a = 78f + i * 180f; var d = Quaternion.Euler(0f, a, 0f) * Vector3.right;
                        c.Caja(Mat.Goma, eje + d * (m * 0.52f) + new Vector3(0f, 0.1f, 0f), new Vector3(m, 0.05f, 0.24f), 0.015f, new Vector3(0f, a, 0f));
                        c.Caja(Mat.Blanco, eje + d * (m * 1.04f) + new Vector3(0f, 0.1f, 0f), new Vector3(0.22f, 0.055f, 0.25f), 0.015f, new Vector3(0f, a, 0f));
                    }
                });
            }

            // ---- motor(es)
            if (motor == "bimotor")
            {
                c.Simetrico(s =>
                {
                    float x = s * 1.6f, y = Yf + 0.78f;
                    c.Revolucion(Mat.MetalOscuro, new Vector3(x, y, 0f), Eje.Z, 16, new Vector2(0.14f, -0.6f), new Vector2(0.3f, 0.1f), new Vector2(0.34f, 0.85f), new Vector2(0.24f, 1.0f));
                    Helice(c, s < 0 ? "Helice_I" : "Helice_D", new Vector3(x, y, 1.08f), 0.75f, 3);
                });
                c.Revolucion(chapa, new Vector3(0f, Yf - 0.07f, zMorro), Eje.Z, 14, new Vector2(0.17f, -0.05f), new Vector2(0.12f, 0.2f), new Vector2(0f, 0.32f));
            }
            else if (motor == "nariz")
            {
                c.Revolucion(Mat.MetalOscuro, new Vector3(0f, Yf, zMorro), Eje.Z, 18, new Vector2(0.34f, -0.1f), new Vector2(0.36f, 0.1f), new Vector2(0.3f, 0.3f), new Vector2(0.2f, 0.32f));
                c.Simetrico(s => c.Repetir(3, i => c.Barra(Mat.Metal, new Vector3(s * 0.36f, Yf - 0.12f, zMorro - 0.12f - i * 0.17f), new Vector3(s * 0.42f, Yf - 0.3f, zMorro - 0.3f - i * 0.17f), 0.04f)));
                Helice(c, "Helice", new Vector3(0f, Yf, zMorro + 0.38f), 0.95f, ala == "biplano" ? 2 : 3);
            }
            else   // empuje
            {
                float ym = Yf + (ala == "parasol" ? 0.85f : flex ? 0.25f : 0.2f), zm = flex ? -0.95f : ala == "rotor" ? -0.95f : ala == "parasol" ? -0.35f : -1.15f;
                if (canard) zm = -3.05f;
                c.Barra(Mat.Metal, new Vector3(0f, Yf, Mathf.Max(zm, -1f)), new Vector3(0f, ym, zm), 0.09f);
                c.Revolucion(Mat.MetalOscuro, new Vector3(0f, ym, zm), Eje.Z, 16, new Vector2(0.12f, -0.3f), new Vector2(0.28f, -0.1f), new Vector2(0.3f, 0.35f), new Vector2(0.16f, 0.5f));
                c.Simetrico(s => c.Repetir(3, i => c.Caja(Mat.Metal, new Vector3(s * 0.3f, ym, zm + i * 0.13f), new Vector3(0.14f, 0.2f, 0.06f), 0.015f)));
                Helice(c, "Helice", new Vector3(0f, ym, zm - 0.4f), ala == "parasol" ? 0.85f : 0.78f, 3);
                c.Revolucion(chapa, new Vector3(0f, Yf - 0.07f, zMorro), Eje.Z, 14, new Vector2(0.15f, -0.05f), new Vector2(0.1f, 0.15f), new Vector2(0f, 0.25f));
            }

            // ---- cola
            if (cola == "convencional" || cola == "te")
            {
                c.Perfil(chapa, new[] { new Vector2(-2.2f, Yf + 0.25f), new Vector2(-2.85f, Yf + 1.35f), new Vector2(-3.25f, Yf + 1.35f), new Vector2(-3.05f, Yf + 0.15f) }, 0.09f, 0f, 0.95f);
                float yh = cola == "te" ? Yf + 1.36f : Yf + 0.2f;
                Ala(c, chapa, env * 0.19f, yh, cola == "te" ? -3.0f : -2.75f, 0.7f, 0.45f);
                c.Caja(Mat.Blanco, new Vector3(0f, Yf + 1.05f, -2.98f), new Vector3(0.11f, 0.18f, 0.4f), 0.02f);
            }
            else if (cola == "doble")
            {
                if (zFin > -2f) c.Simetrico(s => c.Barra(Mat.Metal, new Vector3(s * 0.25f, Yf, -0.8f), new Vector3(s * 0.55f, Yf + 0.2f, -2.7f), 0.055f));
                float a = zFin > -2f ? 0.95f : 1.15f;
                Ala(c, chapa, a, Yf + 0.2f, -2.75f, 0.65f, 0.65f);
                c.Simetrico(s => c.Perfil(chapa, new[] { new Vector2(-2.35f, Yf - 0.05f), new Vector2(-2.75f, Yf + 1.0f), new Vector2(-3.2f, Yf + 1.0f), new Vector2(-3.1f, Yf - 0.05f) }, 0.09f, s * a, 0.95f));
            }
            else if (boom)
            {
                c.Simetrico(s =>
                {
                    c.Revolucion(chapa, new Vector3(s * 1.15f, Yf - 0.15f, 0f), Eje.Z, 12, new Vector2(0.08f, -3.4f), new Vector2(0.17f, -0.6f), new Vector2(0.2f, 0.4f), new Vector2(0.05f, 0.9f));
                    c.Perfil(chapa, new[] { new Vector2(-2.8f, Yf - 0.15f), new Vector2(-3.15f, Yf + 0.95f), new Vector2(-3.55f, Yf + 0.95f), new Vector2(-3.4f, Yf - 0.15f) }, 0.09f, s * 1.15f, 0.95f);
                });
                Ala(c, chapa, 1.2f, Yf + 0.95f, -3.3f, 0.55f, 0.55f);
            }
            else if (cola == "ve")
            {
                c.Simetrico(s => c.Caja(chapa, new Vector3(s * 0.55f, Yf + 0.72f, -2.85f), new Vector3(1.5f, 0.07f, 0.6f), 0.025f, new Vector3(0f, s * 12f, s * 42f)));
            }

            // ---- tren de aterrizaje
            if (tren == "flotadores")
            {
                c.Simetrico(s =>
                {
                    c.Casco(Mat.Metal, s * 0.95f, (-1.8f, 0.18f, 0.18f, 0.38f, 0.3f), (-0.5f, 0.42f, 0.0f, 0.42f, 0.3f), (1.3f, 0.42f, 0.0f, 0.42f, 0.3f), (2.3f, 0.1f, 0.28f, 0.42f, 0.3f));
                    c.Caja(Mat.MetalOscuro, new Vector3(s * 0.95f, 0.43f, 0.2f), new Vector3(0.24f, 0.05f, 2.0f), 0.015f);
                    c.Barra(Mat.Metal, new Vector3(s * 0.95f, 0.4f, 0.9f), new Vector3(s * 0.35f, Yf - 0.25f, 0.7f), 0.05f);
                    c.Barra(Mat.Metal, new Vector3(s * 0.95f, 0.4f, -0.6f), new Vector3(s * 0.35f, Yf - 0.25f, -0.4f), 0.05f);
                });
                c.Barra(Mat.Metal, new Vector3(-0.95f, 0.4f, 0.9f), new Vector3(0.95f, 0.4f, 0.9f), 0.04f);
            }
            else
            {
                bool conCola = tren == "cola";
                float r = conCola ? 0.36f : 0.27f, zp = conCola ? 0.8f : -0.35f;
                c.Simetrico(s =>
                {
                    c.Rueda(s < 0 ? "Rueda_I" : "Rueda_D", new Vector3(s * 0.95f, r, zp), r, 0.18f);
                    c.Barra(Mat.Metal, new Vector3(s * 0.3f, Yf - 0.3f, zp), new Vector3(s * 0.86f, r, zp), 0.055f);
                    if (tren == "carenado") c.Casco(chapa, s * 0.95f, (zp - 0.5f, 0.08f, r, r + 0.14f, 0.3f), (zp - 0.1f, 0.3f, r * 0.8f, r * 2.3f, 0.35f), (zp + 0.4f, 0.14f, r, r + 0.22f, 0.3f));
                });
                if (conCola) { c.Rueda("Rueda_Cola", new Vector3(0f, 0.14f, -2.6f), 0.14f, 0.1f); c.Barra(Mat.Metal, new Vector3(0f, Yf, -2.45f), new Vector3(0f, 0.14f, -2.6f), 0.04f); }
                else { c.Rueda("Rueda_Morro", new Vector3(0f, 0.24f, 1.5f), 0.24f, 0.15f); c.Barra(Mat.Metal, new Vector3(0f, Yf - 0.25f, 1.4f), new Vector3(0f, 0.24f, 1.5f), 0.05f); }
            }

            // ---- extras
            if (extra == "carga")
            {
                c.Casco(Mat.Metal, 0f, (-0.9f, 0.3f, Yf - 0.72f, Yf - 0.45f, 0.3f), (-0.4f, 0.75f, Yf - 0.88f, Yf - 0.4f, 0.3f), (0.7f, 0.75f, Yf - 0.88f, Yf - 0.4f, 0.3f), (1.2f, 0.3f, Yf - 0.7f, Yf - 0.42f, 0.3f));
                c.Simetrico(s => c.Caja(Mat.MetalOscuro, new Vector3(s * 0.39f, Yf - 0.63f, 0.15f), new Vector3(0.04f, 0.3f, 0.6f), 0.01f));
            }
            else if (extra == "tanques")
                c.Simetrico(s => { c.Revolucion(Mat.Metal, new Vector3(s * m * 0.98f, Yf - 0.3f, -0.0f), Eje.Z, 14, new Vector2(0f, -0.9f), new Vector2(0.2f, -0.45f), new Vector2(0.22f, 0.45f), new Vector2(0f, 1.0f)); c.Caja(Mat.MetalOscuro, new Vector3(s * m * 0.98f, Yf - 0.3f, -0.6f), new Vector3(0.5f, 0.04f, 0.25f), 0.012f); });
            else if (extra == "radomo")
            {
                c.Barra(Mat.MetalOscuro, new Vector3(0f, Yf + 0.3f, -1.2f), new Vector3(0f, Yf + 1.0f, -1.3f), 0.07f);
                c.Revolucion(Mat.Blanco, new Vector3(0f, Yf + 1.1f, -1.3f), Eje.Y, 18, new Vector2(0.3f, -0.12f), new Vector2(0.75f, -0.02f), new Vector2(0.65f, 0.1f), new Vector2(0f, 0.2f));
            }

            // ---- luces, antena, escapes
            float yp = ala == "baja" ? Yf - 0.3f : ala == "parasol" ? Yf + 1.55f : ala == "biplano" ? Yf + 1.3f : ala == "alta" ? Yf + 0.92f : flex ? Yf + 1.63f : ala == "canard" ? Yf - 0.1f : Yf + 0.2f;
            float zpunta = canard ? -1.6f : flex ? -1.0f : ala == "biplano" ? 0.45f : 0.15f, xpunta = ala == "rotor" ? 0.5f : m;
            c.Esfera(Mat.Blanco, new Vector3(-xpunta, yp, zpunta), 0.08f, 10, 5);
            c.Esfera(Mat.Blanco, new Vector3(xpunta, yp, zpunta), 0.08f, 10, 5);
            if (!flex) c.Barra(Mat.MetalOscuro, new Vector3(0f, Yf + 0.3f, -0.75f), new Vector3(0f, Yf + 0.85f, -0.95f), 0.018f, 6);

            if (f.Texto("armas", "ninguna") == "metralleta")
            {
                // afuste ventral bajo el morro
                var piv = new Vector3(0f, Yf - 0.62f, 0.95f);
                c.Barra(Mat.MetalOscuro, new Vector3(0f, Yf - 0.3f, 0.95f), piv, 0.08f);
                var (pivote, cano) = c.Torreta(piv, piv + new Vector3(0f, 0f, 0.25f), true);
                c.En(pivote, () => { c.Caja(Mat.MetalOscuro, piv, new Vector3(0.24f, 0.2f, 0.55f), 0.05f); c.Caja(Mat.Metal, piv + new Vector3(0.19f, 0f, -0.05f), new Vector3(0.14f, 0.18f, 0.25f), 0.03f); });
                c.En(cano, () => c.Simetrico(s => { c.Tubo(Mat.Goma, piv + new Vector3(s * 0.06f, 0f, 0.8f), 0.035f, 0.018f, 1.1f, Eje.Z, 8); }));
                c.Boca(piv + new Vector3(0f, 0f, 1.4f));
            }
            c.Colision(new Vector3(0f, Yf, -0.4f), new Vector3(1.1f, 1.5f, 5.2f));
            if (!flex && ala != "rotor") c.Colision(new Vector3(0f, yp, 0f), new Vector3(env, 0.2f, 1.4f));
        }

        // ala simetrica trapezoidal centrada en zc, cuerda en raiz y punta.
        static void Ala(ConstructorDePieza c, Mat mat, float semi, float y, float zc, float raiz, float punta)
        {
            c.Planta(mat, new[]
            {
                new Vector2(-semi, zc - punta * 0.5f), new Vector2(0f, zc - raiz * 0.5f), new Vector2(semi, zc - punta * 0.5f),
                new Vector2(semi, zc + punta * 0.5f), new Vector2(0f, zc + raiz * 0.5f), new Vector2(-semi, zc + punta * 0.5f)
            }, 0.11f, y, 0.97f);
            c.Simetrico(s => c.Caja(Mat.Blanco, new Vector3(s * semi * 0.8f, y, zc), new Vector3(semi * 0.14f, 0.13f, punta * 0.7f), 0.02f));
        }

        static void Helice(ConstructorDePieza c, string nombre, Vector3 p, float radio, int palas)
        {
            var g = c.NuevoGrupo(nombre, p, Mov.Giro, Vector3.forward, 6f);
            c.En(g, () =>
            {
                c.Revolucion(Mat.Metal, p, Eje.Z, 12, new Vector2(0.13f, -0.08f), new Vector2(0.11f, 0.06f), new Vector2(0f, 0.22f));
                for (int i = 0; i < palas; i++)
                {
                    float a = 90f + i * 360f / palas; var d = Quaternion.Euler(0f, 0f, a) * Vector3.right;
                    c.Caja(Mat.Goma, p + d * (radio * 0.5f), new Vector3(radio, 0.14f, 0.035f), 0.012f, new Vector3(0f, 0f, a));
                    c.Caja(Mat.Blanco, p + d * (radio * 1.02f), new Vector3(0.1f, 0.145f, 0.04f), 0.01f, new Vector3(0f, 0f, a));
                }
            });
        }

        // butaca vacia (los tripulantes los pone el juego)
        static void Butaca(ConstructorDePieza c, Vector3 p)
        {
            c.Caja(Mat.MetalOscuro, p + new Vector3(0f, 0.08f, 0f), new Vector3(0.38f, 0.14f, 0.38f), 0.05f);
            c.Caja(Mat.Blanco, p + new Vector3(0f, 0.38f, -0.2f), new Vector3(0.4f, 0.5f, 0.11f), 0.04f, new Vector3(-10f, 0f, 0f));
            c.Caja(Mat.MetalOscuro, p + new Vector3(0f, 0.68f, -0.26f), new Vector3(0.22f, 0.16f, 0.1f), 0.04f);
        }
    }
}
