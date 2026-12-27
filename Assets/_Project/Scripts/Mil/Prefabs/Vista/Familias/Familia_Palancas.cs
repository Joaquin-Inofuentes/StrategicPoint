using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Palancas e interruptores. E: montaje(poste|pared|piso|consola), mando(palanca|volante|boton|doble), indicadores(0..3), jaula, cables(0..3).
    [FamiliaMil("palancas", "mecanismos")]
    public sealed class Familia_Palancas : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            string montaje = f.Texto("montaje", "poste"), mando = f.Texto("mando", "palanca");
            float y = montaje == "poste" ? 1.05f : montaje == "pared" ? 1.1f : montaje == "consola" ? 0.92f : 0.14f;
            var chapa = Mat.Acento;
            if (montaje == "poste")
            {
                c.Cilindro(Mat.Hormigon, new Vector3(0f, 0.05f, 0f), 0.24f, 0.1f, Eje.Y, 12);
                c.Cilindro(Mat.MetalOscuro, new Vector3(0f, y * 0.5f, 0f), 0.06f, y, Eje.Y, 10);
                c.Caja(chapa, new Vector3(0f, y, 0f), new Vector3(0.36f, 0.3f, 0.22f), 0.05f);
            }
            else if (montaje == "pared")
            {
                c.Caja(Mat.Hormigon, new Vector3(0f, 0.9f, -0.17f), new Vector3(0.9f, 1.8f, 0.14f), 0.02f);
                c.Caja(chapa, new Vector3(0f, y, -0.02f), new Vector3(0.5f, 0.62f, 0.18f), 0.04f);
                c.Simetrico(sx => c.Simetrico(sy => c.Cilindro(Mat.Metal, new Vector3(sx * 0.2f, y + sy * 0.26f, 0.075f), 0.018f, 0.015f, Eje.Z, 8)));
            }
            else if (montaje == "consola")
            {
                c.Perfil(chapa, new[] { new Vector2(-0.3f, 0f), new Vector2(0.3f, 0f), new Vector2(0.3f, 0.75f), new Vector2(0.12f, 0.95f), new Vector2(-0.3f, 1.05f) }, 0.9f, 0f, 0.94f);
                c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.04f, 0f), new Vector3(0.98f, 0.08f, 0.68f), 0.02f);
                c.Repetir(5, i => c.Caja(Mat.Negro, new Vector3(-0.3f + i * 0.15f, 0.4f, 0.305f), new Vector3(0.05f, 0.34f, 0.015f), 0.004f));
            }
            else
            {
                c.Caja(Mat.Hormigon, new Vector3(0f, 0.04f, 0f), new Vector3(0.8f, 0.08f, 0.8f), 0.025f);
                c.Caja(chapa, new Vector3(0f, 0.14f, 0f), new Vector3(0.36f, 0.14f, 0.5f), 0.04f);
            }
            float zf = montaje == "pared" ? 0.075f : montaje == "poste" ? 0.11f : montaje == "consola" ? 0.0f : 0f;
            float yf = montaje == "consola" ? 1.01f : y;
            if (mando == "palanca" || mando == "doble")
            {
                int n = mando == "doble" ? 2 : 1;
                for (int i = 0; i < n; i++)
                {
                    float x = n == 1 ? 0f : (i == 0 ? -0.11f : 0.11f);
                    var eje = new Vector3(x, yf, zf);
                    c.Cilindro(Mat.MetalOscuro, eje, 0.045f, 0.07f, Eje.X, 10);
                    var brazo = c.NuevoGrupo("Brazo" + i, eje, Mov.Rota, Vector3.right, 80f);
                    c.En(brazo, () =>
                    {
                        var punta = eje + Quaternion.Euler(-40f, 0f, 0f) * new Vector3(0f, 0.34f, 0f);
                        // Al piso arranca echada hacia atras (si no, al accionarla se hunde); en el resto, hacia el frente.
                        punta.z = eje.z + (montaje == "piso" ? -1f : 1f) * Mathf.Abs(punta.z - eje.z);
                        c.Barra(Mat.Metal, eje, punta, 0.022f);
                        c.Esfera(Mat.Rojo, punta, 0.055f, 10, 6);
                    });
                }
            }
            else if (mando == "volante")
            {
                var eje = new Vector3(0f, yf, zf + 0.12f);
                if (montaje == "consola") eje = new Vector3(0f, yf + 0.14f, zf);
                bool horizontal = montaje == "consola" || montaje == "piso";
                if (montaje == "piso") eje = new Vector3(0f, 0.42f, 0f);
                var rueda = c.NuevoGrupo("Volante", eje, Mov.Rota, horizontal ? Vector3.up : Vector3.forward, 270f);
                c.En(rueda, () =>
                {
                    var e = horizontal ? Eje.Y : Eje.Z;
                    c.Anillo(Mat.Rojo, eje, 0.2f, 0.045f, e, 18, 6);
                    c.Repetir(3, i => { float g = i * Mathf.PI * 2f / 3f; var d = horizontal ? new Vector3(Mathf.Cos(g), 0f, Mathf.Sin(g)) : new Vector3(Mathf.Cos(g), Mathf.Sin(g), 0f); c.Barra(Mat.Metal, eje, eje + d * 0.2f, 0.016f, 6); });
                    c.Cilindro(Mat.MetalOscuro, eje, 0.045f, 0.06f, e, 10);
                });
                c.Barra(Mat.MetalOscuro, horizontal ? new Vector3(eje.x, eje.y - 0.3f, eje.z) : new Vector3(eje.x, eje.y, zf - 0.02f), eje, 0.035f);
            }
            else
            {
                bool arriba = montaje == "consola" || montaje == "piso";
                var centro = arriba ? new Vector3(0f, montaje == "piso" ? 0.24f : 1.02f, 0f) : new Vector3(0f, y, zf + 0.02f);
                var e = arriba ? Eje.Y : Eje.Z;
                c.Anillo(Mat.Amarillo, centro, 0.1f, 0.04f, e, 16, 6);
                var boton = c.NuevoGrupo("Boton", centro, Mov.Desliza, arriba ? Vector3.down : Vector3.back, 0.04f);
                c.En(boton, () => c.Cilindro(Mat.Rojo, centro + (arriba ? Vector3.up : Vector3.forward) * 0.03f, 0.078f, 0.06f, e, 14));
            }
            int luces = f.Entero("indicadores", 0);
            float yl = montaje == "pared" ? y + 0.37f : montaje == "poste" ? y + 0.19f : montaje == "consola" ? 0.66f : 0.24f;
            float zl = montaje == "consola" ? 0.31f : montaje == "piso" ? 0.2f : 0f;
            for (int i = 0; i < luces; i++)
            {
                var p = new Vector3((i - (luces - 1) * 0.5f) * 0.11f, yl, zl);
                c.Cilindro(Mat.MetalOscuro, p, 0.035f, 0.035f, montaje == "consola" ? Eje.Z : Eje.Y, 10);
                c.Cupula(Mat.LuzRoja, p + (montaje == "consola" ? new Vector3(0f, 0f, 0.02f) : new Vector3(0f, 0.018f, 0f)), 0.028f, 0.03f, 8, 3);
                var on = c.NuevoGrupo("Luz" + i, p, Mov.Muestra);
                c.En(on, () => c.Esfera(Mat.LuzVerde, p + (montaje == "consola" ? new Vector3(0f, 0f, 0.035f) : new Vector3(0f, 0.035f, 0f)), 0.033f, 8, 4));
            }
            if (f.Si("jaula"))
            {
                if (montaje == "piso")
                    // Arcos de proteccion apoyados sobre la placa, a los lados del mando.
                    c.Simetrico(s => c.Cable(Mat.Amarillo, 0.018f, 6, new Vector3(s * 0.3f, 0.06f, -0.3f), new Vector3(s * 0.3f, 0.52f, -0.24f), new Vector3(s * 0.3f, 0.52f, 0.24f), new Vector3(s * 0.3f, 0.06f, 0.3f)));
                else
                {
                    c.Simetrico(s => c.Cable(Mat.Amarillo, 0.018f, 6, new Vector3(s * 0.3f, y - 0.3f, zf), new Vector3(s * 0.3f, y + 0.05f, zf + 0.3f), new Vector3(s * 0.3f, y + 0.42f, zf + 0.3f), new Vector3(s * 0.3f, y + 0.45f, zf - 0.05f)));
                    // Travesano que une los dos arcos al poste.
                    c.Barra(Mat.Amarillo, new Vector3(-0.3f, y - 0.3f, zf), new Vector3(0.3f, y - 0.3f, zf), 0.018f, 6);
                    c.Barra(Mat.MetalOscuro, new Vector3(0f, y - 0.3f, 0f), new Vector3(0f, y - 0.3f, zf), 0.03f, 6);
                }
            }
            int cables = f.Entero("cables", 0);
            for (int i = 0; i < cables; i++)
            {
                float x = -0.1f + i * 0.1f;
                c.Cable(i % 2 == 0 ? Mat.Negro : Mat.Amarillo, 0.016f, 6, new Vector3(x, y - 0.1f, -0.08f), new Vector3(x * 2.4f, y * 0.55f, -0.16f - i * 0.02f), new Vector3(x * 4f, 0.03f, -0.22f - i * 0.05f));
            }
        }
    }
}
