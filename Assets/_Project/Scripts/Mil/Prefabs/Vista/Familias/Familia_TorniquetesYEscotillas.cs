using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Torniquetes, escotillas y tapas. E: tipo(tripode|molinete|aletas|redonda|sotano|alcantarilla|estanca|rejilla|torreon).
    [FamiliaMil("torniquetes_y_escotillas", "mecanismos")]
    public sealed class Familia_TorniquetesYEscotillas : IFamiliaDePieza
    {
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            switch (f.Texto("tipo", "tripode"))
            {
                case "molinete": Molinete(c); break;
                case "aletas": Aletas(c); break;
                case "redonda": Redonda(c); break;
                case "sotano": Sotano(c); break;
                case "alcantarilla": Alcantarilla(c); break;
                case "estanca": Estanca(c); break;
                case "rejilla": Rejilla(c); break;
                case "torreon": Torreon(c); break;
                default: Tripode(c); break;
            }
        }

        void Testigo(ConstructorDePieza c, Vector3 p, float r)
        {
            c.Esfera(Mat.LuzRoja, p, r, 8, 4);
            var g = c.NuevoGrupo("Luz", p, Mov.Muestra);
            c.En(g, () => c.Esfera(Mat.LuzVerde, p, r * 1.25f, 8, 4));
        }

        void Tripode(ConstructorDePieza c)
        {
            c.Casco(Mat.Acento, -0.42f, (-0.55f, 0.24f, 0.08f, 0.9f, 0.15f), (-0.35f, 0.3f, 0.08f, 1.05f, 0.2f), (0.35f, 0.3f, 0.08f, 1.05f, 0.2f), (0.55f, 0.24f, 0.08f, 0.9f, 0.15f));
            c.Caja(Mat.MetalOscuro, V(-0.42f, 0.05f, 0f), V(0.34f, 0.1f, 1.15f), 0.02f);
            c.Caja(Mat.Acero, V(-0.42f, 1.07f, 0f), V(0.3f, 0.04f, 0.75f), 0.012f);
            var centro = V(-0.19f, 0.86f, 0f);
            var eje = V(1f, 1f, 0f).normalized;
            var giro = c.NuevoGrupo("Aspas", centro, Mov.Rota, eje, 120f);
            c.En(giro, () =>
            {
                c.Revolucion(Mat.MetalOscuro, centro, eje, 10, new Vector2(0.11f, -0.1f), new Vector2(0.11f, 0.05f), new Vector2(0f, 0.11f));
                for (int i = 0; i < 3; i++)
                {
                    var d = Quaternion.AngleAxis(i * 120f, eje) * V(1f, -1f, 0f).normalized;
                    var dir = (d * 0.82f + eje * 0.58f).normalized;
                    c.Barra(Mat.Acero, centro, centro + dir * 0.6f, 0.028f, 8);
                    c.Esfera(Mat.Acero, centro + dir * 0.6f, 0.035f, 8, 4);
                }
            });
            // poste contrario y baranda
            c.Simetrico(t => c.Cilindro(Mat.Amarillo, V(0.55f, 0.52f, t * 0.45f), 0.04f, 1.04f, Eje.Y, 8));
            c.Barra(Mat.Amarillo, V(0.55f, 1.02f, -0.45f), V(0.55f, 1.02f, 0.45f), 0.04f, 8);
            c.Barra(Mat.Amarillo, V(0.55f, 0.55f, -0.45f), V(0.55f, 0.55f, 0.45f), 0.025f, 6);
            c.Caja(Mat.Negro, V(-0.42f, 0.8f, 0.56f), V(0.16f, 0.1f, 0.03f));
            Testigo(c, V(-0.42f, 1.12f, 0.3f), 0.035f);
        }

        void Molinete(ConstructorDePieza c)
        {
            c.Cilindro(Mat.Hormigon, V(0f, 0.04f, 0f), 0.95f, 0.08f, Eje.Y, 16);
            c.Cilindro(Mat.MetalOscuro, V(0f, 2.3f, 0f), 0.95f, 0.14f, Eje.Y, 16);
            // jaula a los lados
            foreach (var a in new[] { 55f, 90f, 125f, 235f, 270f, 305f })
            {
                float g = a * Mathf.PI / 180f; var p = V(Mathf.Sin(g) * 0.9f, 0f, Mathf.Cos(g) * 0.9f);
                c.Barra(Mat.Acento, p + V(0f, 0.08f, 0f), p + V(0f, 2.25f, 0f), 0.035f, 6);
            }
            c.Simetrico(s => c.Repetir(3, i =>
            {
                Vector3 P(float a) { float g = a * Mathf.PI / 180f; return V(s * Mathf.Sin(g) * 0.9f, 0.4f + i * 0.75f, Mathf.Cos(g) * 0.9f); }
                c.Barra(Mat.Acento, P(55f), P(90f), 0.025f, 5); c.Barra(Mat.Acento, P(90f), P(125f), 0.025f, 5);
            }));
            var rotor = c.NuevoGrupo("Rotor", V(0f, 1.1f, 0f), Mov.Rota, Vector3.up, 120f);
            c.En(rotor, () =>
            {
                c.Cilindro(Mat.Acero, V(0f, 1.16f, 0f), 0.06f, 2.16f, Eje.Y, 8);
                for (int k = 0; k < 3; k++)
                {
                    var q = Quaternion.Euler(0f, k * 120f, 0f);
                    for (int i = 0; i < 7; i++) c.Barra(Mat.Acero, V(0f, 0.3f + i * 0.27f, 0f), q * V(0f, 0.3f + i * 0.27f, 0.76f), 0.022f, 5);
                }
            });
            Testigo(c, V(0f, 2.43f, 0.7f), 0.07f);
        }

        void Aletas(ConstructorDePieza c)
        {
            c.Simetrico(s =>
            {
                c.Caja(Mat.Acento, V(s * 0.68f, 0.5f, 0f), V(0.26f, 0.96f, 1.3f), 0.09f);
                c.Caja(Mat.Negro, V(s * 0.68f, 0.995f, 0f), V(0.2f, 0.03f, 1.1f), 0.008f);
                c.Caja(Mat.MetalOscuro, V(s * 0.68f, 0.03f, 0f), V(0.3f, 0.06f, 1.36f), 0.012f);
                c.Caja(Mat.LuzCian, V(s * 0.68f, 1.02f, 0.4f), V(0.12f, 0.015f, 0.14f));
                var bis = V(s * 0.55f, 0.85f, 0f);
                var aleta = c.NuevoGrupo(s < 0 ? "AletaI" : "AletaD", bis, Mov.Rota, Vector3.up, s * 88f);
                c.En(aleta, () =>
                {
                    c.Frente(Mat.Vidrio, new[] { new Vector2(s * 0.55f, 0.45f), new Vector2(s * 0.12f, 0.6f), new Vector2(s * 0.02f, 0.85f), new Vector2(s * 0.02f, 1.2f), new Vector2(s * 0.2f, 1.42f), new Vector2(s * 0.55f, 1.3f) }, 0.035f);
                    c.Barra(Mat.Rojo, V(s * 0.53f, 1.3f, 0f), V(s * 0.2f, 1.42f, 0f), 0.025f, 6);
                    c.Barra(Mat.Rojo, V(s * 0.2f, 1.42f, 0f), V(s * 0.02f, 1.2f, 0f), 0.025f, 6);
                    c.Cilindro(Mat.Metal, V(s * 0.55f, 0.88f, 0f), 0.04f, 0.9f, Eje.Y, 8);
                });
            });
            Testigo(c, V(-0.68f, 1.05f, -0.42f), 0.04f);
        }

        void Volante(ConstructorDePieza c, Vector3 p, float r, Eje e)
        {
            c.Anillo(Mat.Rojo, p, r, r * 0.22f, e, 14, 5);
            for (int i = 0; i < 3; i++)
            {
                float g = i * Mathf.PI / 3f; float x = Mathf.Cos(g) * r, y = Mathf.Sin(g) * r;
                var d = e == Eje.Y ? V(x, 0f, y) : V(x, y, 0f);
                c.Barra(Mat.Rojo, p - d, p + d, r * 0.07f, 5);
            }
            c.Cilindro(Mat.MetalOscuro, p, r * 0.24f, r * 0.45f, e, 8);
        }

        void Redonda(ConstructorDePieza c)
        {
            c.Caja(Mat.Hormigon, V(0f, 0.06f, 0f), V(1.6f, 0.12f, 1.6f), 0.03f);
            c.Tubo(Mat.MetalOscuro, V(0f, 0.22f, 0f), 0.62f, 0.48f, 0.22f, Eje.Y, 16);
            c.Cilindro(Mat.Negro, V(0f, 0.14f, 0f), 0.48f, 0.04f, Eje.Y, 16);
            for (int i = 0; i < 8; i++) { float g = i * Mathf.PI / 4f; c.Cilindro(Mat.Acero, V(Mathf.Cos(g) * 0.55f, 0.34f, Mathf.Sin(g) * 0.55f), 0.03f, 0.04f, Eje.Y, 6); }
            var bis = V(0f, 0.38f, -0.62f);
            var tapa = c.NuevoGrupo("Tapa", bis, Mov.Rota, Vector3.right, -100f);
            c.En(tapa, () =>
            {
                c.Revolucion(Mat.Acento, V(0f, 0.34f, 0f), Eje.Y, 16, new Vector2(0.58f, 0f), new Vector2(0.58f, 0.09f), new Vector2(0.44f, 0.14f), new Vector2(0.15f, 0.18f), new Vector2(0f, 0.18f));
                Volante(c, V(0f, 0.63f, 0f), 0.26f, Eje.Y);
                c.Cilindro(Mat.Metal, V(0f, 0.56f, 0f), 0.04f, 0.14f, Eje.Y, 8);
                c.Caja(Mat.MetalOscuro, V(0f, 0.39f, -0.56f), V(0.3f, 0.07f, 0.2f), 0.015f);
            });
            c.Cilindro(Mat.Metal, bis, 0.05f, 0.44f, Eje.X, 8);
        }

        void Sotano(ConstructorDePieza c)
        {
            c.Simetrico(s => c.Perfil(Mat.Hormigon, new[] { new Vector2(-1.0f, 0f), new Vector2(1.0f, 0f), new Vector2(1.0f, 0.2f), new Vector2(-1.0f, 1.0f) }, 0.22f, s * 0.94f, 0.95f));
            c.Caja(Mat.Hormigon, V(0f, 0.6f, -1.05f), V(2.1f, 1.2f, 0.14f), 0.03f);
            c.Caja(Mat.Negro, V(0f, 0.08f, 0f), V(1.66f, 0.04f, 1.9f));
            float ang = Mathf.Atan2(0.8f, 2.0f) * Mathf.Rad2Deg;
            var giro = V(ang, 0f, 0f); var q = Quaternion.Euler(giro); var medio = V(0f, 0.65f, 0f);
            var eje = q * Vector3.forward;
            c.Simetrico(s =>
            {
                var bis = medio + V(s * 0.83f, 0f, 0f);
                var hoja = c.NuevoGrupo(s < 0 ? "HojaI" : "HojaD", bis, Mov.Rota, eje, s * -105f);
                c.En(hoja, () =>
                {
                    c.Caja(Mat.Acento, medio + q * V(s * 0.415f, 0f, 0f), V(0.81f, 0.08f, 2.08f), 0.02f, giro);
                    for (int i = -1; i <= 1; i++) c.Caja(Mat.MetalOscuro, medio + q * V(s * 0.415f, 0.05f, i * 0.75f), V(0.77f, 0.03f, 0.1f), 0.008f, giro);
                    c.Cable(Mat.Acero, 0.025f, 6, medio + q * V(s * 0.1f, 0.04f, -0.14f), medio + q * V(s * 0.1f, 0.14f, -0.1f), medio + q * V(s * 0.1f, 0.14f, 0.1f), medio + q * V(s * 0.1f, 0.04f, 0.14f));
                });
            });
        }

        void Alcantarilla(ConstructorDePieza c)
        {
            c.Caja(Mat.Hormigon, V(0f, 0.05f, 0f), V(1.7f, 0.1f, 1.7f), 0.025f);
            c.Tubo(Mat.MetalOscuro, V(0f, 0.12f, 0f), 0.54f, 0.42f, 0.06f, Eje.Y, 16);
            c.Cilindro(Mat.Negro, V(0f, 0.105f, 0f), 0.42f, 0.012f, Eje.Y, 16);
            var tapa = c.NuevoGrupo("Tapa", V(0f, 0.17f, 0f), Mov.Desliza, Vector3.right, 0.85f);
            c.En(tapa, () =>
            {
                c.Cilindro(Mat.Acento, V(0f, 0.17f, 0f), 0.47f, 0.05f, Eje.Y, 16);
                c.Anillo(Mat.MetalOscuro, V(0f, 0.2f, 0f), 0.35f, 0.035f, Eje.Y, 16, 4);
                for (int i = -2; i <= 2; i++) c.Caja(Mat.MetalOscuro, V(i * 0.11f, 0.2f, 0f), V(0.04f, 0.025f, 0.5f - Mathf.Abs(i) * 0.1f));
            });
            // escalera que asoma y valla de aviso
            c.Simetrico(s => c.Cable(Mat.Amarillo, 0.028f, 6, V(s * 0.2f, 0.12f, -0.36f), V(s * 0.2f, 0.95f, -0.36f), V(s * 0.2f, 1.02f, -0.5f), V(s * 0.2f, 0.1f, -0.66f)));
            c.Barra(Mat.Amarillo, V(-0.2f, 0.45f, -0.36f), V(0.2f, 0.45f, -0.36f), 0.018f, 5);
            c.Barra(Mat.Amarillo, V(-0.2f, 0.75f, -0.36f), V(0.2f, 0.75f, -0.36f), 0.018f, 5);
            c.Simetrico(s => { c.Cono(Mat.Naranja, V(s * 0.68f, 0.34f, 0.65f), 0.11f, 0.02f, 0.48f, Eje.Y, 8); c.Caja(Mat.Naranja, V(s * 0.68f, 0.115f, 0.65f), V(0.28f, 0.03f, 0.28f), 0.008f); c.Cilindro(Mat.Blanco, V(s * 0.68f, 0.35f, 0.65f), 0.07f, 0.08f, Eje.Y, 8); });
        }

        Vector2[] Ovalo(float cx, float cy, float a, float b)
        {
            var p = new Vector2[14];
            for (int i = 0; i < p.Length; i++)
            {
                float g = i * Mathf.PI * 2f / p.Length, x = Mathf.Cos(g), y = Mathf.Sin(g);
                p[i] = new Vector2(cx + Mathf.Sign(x) * Mathf.Sqrt(Mathf.Abs(x)) * a, cy + Mathf.Sign(y) * Mathf.Sqrt(Mathf.Abs(y)) * b);
            }
            return p;
        }

        void Estanca(ConstructorDePieza c)
        {
            // mamparo
            c.Caja(Mat.Gris, V(0f, 1.15f, -0.08f), V(1.7f, 2.3f, 0.12f), 0.03f);
            for (int i = -1; i <= 1; i += 2) c.Caja(Mat.MetalOscuro, V(i * 0.76f, 1.15f, 0f), V(0.1f, 2.3f, 0.08f), 0.015f);
            for (int i = 0; i < 6; i++) c.Simetrico(s => c.Cilindro(Mat.Acero, V(s * 0.76f, 0.2f + i * 0.38f, 0.05f), 0.025f, 0.03f, Eje.Z, 6));
            c.Frente(Mat.MetalOscuro, Ovalo(0f, 1.15f, 0.54f, 0.9f), 0.05f, -0.01f);
            c.Frente(Mat.Negro, Ovalo(0f, 1.15f, 0.44f, 0.8f), 0.02f, 0.02f);
            var bis = V(-0.56f, 1.15f, 0.08f);
            var puerta = c.NuevoGrupo("Puerta", bis, Mov.Rota, Vector3.up, -100f);
            c.En(puerta, () =>
            {
                c.Frente(Mat.Acento, Ovalo(0f, 1.15f, 0.5f, 0.86f), 0.1f, 0.09f, 0.94f);
                Volante(c, V(0.05f, 1.15f, 0.23f), 0.23f, Eje.Z);
                c.Simetrico(t => { c.Caja(Mat.MetalOscuro, V(-0.42f, 1.15f + t * 0.45f, 0.14f), V(0.26f, 0.09f, 0.06f), 0.015f); c.Caja(Mat.Acero, V(0.38f, 1.15f + t * 0.45f, 0.15f), V(0.2f, 0.06f, 0.05f), 0.012f); });
            });
            c.Cilindro(Mat.Metal, bis, 0.035f, 1.2f, Eje.Y, 8);
            Testigo(c, V(0.55f, 2.12f, 0.05f), 0.055f);
        }

        void Rejilla(ConstructorDePieza c)
        {
            c.Caja(Mat.Hormigon, V(0f, 0.65f, -0.35f), V(1.5f, 1.3f, 0.1f), 0.02f);
            c.Caja(Mat.Acero, V(0f, 0.6f, -0.18f), V(1.05f, 0.85f, 0.24f), 0.02f);
            c.Caja(Mat.Negro, V(0f, 0.6f, -0.055f), V(0.9f, 0.7f, 0.012f));
            c.Caja(Mat.Acero, V(0f, 1.2f, -0.18f), V(0.4f, 0.38f, 0.24f), 0.02f);
            for (int i = 0; i < 3; i++) c.Caja(Mat.MetalOscuro, V(0f, 1.09f + i * 0.11f, -0.18f), V(0.43f, 0.025f, 0.27f), 0.006f);
            var bis = V(0f, 0.18f, -0.02f);
            var g = c.NuevoGrupo("Reja", bis, Mov.Rota, Vector3.right, 85f);
            c.En(g, () =>
            {
                c.Simetrico(s => c.Caja(Mat.Acento, V(s * 0.49f, 0.6f, 0f), V(0.09f, 0.86f, 0.07f), 0.015f));
                c.Simetrico(s => c.Caja(Mat.Acento, V(0f, 0.6f + s * 0.385f, 0f), V(0.9f, 0.09f, 0.07f), 0.015f));
                for (int i = 0; i < 6; i++) c.Caja(Mat.Acento, V(0f, 0.3f + i * 0.12f, 0f), V(0.9f, 0.045f, 0.07f), 0f, V(35f, 0f, 0f));
                c.Simetrico(s => c.Simetrico(t => c.Cilindro(Mat.Laton, V(s * 0.49f, 0.6f + t * 0.385f, 0.045f), 0.025f, 0.02f, Eje.Z, 6)));
            });
            c.Cilindro(Mat.MetalOscuro, bis, 0.025f, 1.0f, Eje.X, 6);
        }

        void Torreon(ConstructorDePieza c)
        {
            c.Revolucion(Mat.Acento, V(0f, 0f, 0f), Eje.Y, 14, new Vector2(0.72f, 0f), new Vector2(0.72f, 0.1f), new Vector2(0.56f, 0.18f), new Vector2(0.52f, 1.05f), new Vector2(0.62f, 1.1f), new Vector2(0.62f, 1.18f), new Vector2(0f, 1.18f));
            c.Simetrico(s => c.Barra(Mat.Acero, V(s * 0.17f, 0.12f, 0.64f), V(s * 0.17f, 1.15f, 0.64f), 0.024f, 6));
            for (int i = 0; i < 4; i++) c.Barra(Mat.Acero, V(-0.17f, 0.3f + i * 0.25f, 0.64f), V(0.17f, 0.3f + i * 0.25f, 0.64f), 0.018f, 5);
            // baranda en herradura, abierta al frente
            for (int i = 1; i < 10; i++)
            {
                float g = i * Mathf.PI * 2f / 10f, h = (i + 1) * Mathf.PI * 2f / 10f;
                Vector3 P(float a, float y) => V(Mathf.Sin(a) * 0.68f, y, Mathf.Cos(a) * 0.68f);
                c.Barra(Mat.Amarillo, P(g, 1.1f), P(g, 1.65f), 0.022f, 5);
                if (i < 9) c.Barra(Mat.Amarillo, P(g, 1.65f), P(h, 1.65f), 0.025f, 5);
            }
            var bis = V(0f, 1.24f, -0.4f);
            c.Caja(Mat.Acero, V(0f, 1.21f, -0.41f), V(0.22f, 0.09f, 0.08f), 0.02f);   // bisagra entre tapa y cubierta
            var tapa = c.NuevoGrupo("Tapa", bis, Mov.Rota, Vector3.right, -80f);   // no llega a atravesar la baranda
            c.En(tapa, () =>
            {
                c.Cupula(Mat.MetalOscuro, V(0f, 1.2f, 0f), 0.42f, 0.2f, 14, 3);
                Volante(c, V(0f, 1.46f, 0f), 0.17f, Eje.Y);
            });
            Testigo(c, V(0.3f, 0.8f, 0.45f), 0.045f);
        }
    }
}
