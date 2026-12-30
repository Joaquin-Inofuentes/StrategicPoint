using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Torres altas armadas. E: torre(madera|celosia|hormigon|piedra|contenedores|mastil), cima(baranda|cabina|almenas|plato),
    // techo(ninguno|cono|plano|aguas|cupula), arma(ametralladora|canon|doble|lanzador), extra(foco|bandera|antena|sacos).
    [FamiliaMil("torres_defensivas", "torretas")]
    public sealed class Familia_TorresDefensivas : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            string torre = f.Texto("torre", "madera"), cima = f.Texto("cima", "baranda"), techo = f.Texto("techo", "ninguno"), arma = f.Texto("arma", "ametralladora"), extra = f.Texto("extra", "foco");
            float h = f.Num("alto", 4.5f);
            var chapa = Mat.Acento;
            float medio = 1.5f;   // semiancho de la plataforma
            if (torre == "madera" || torre == "celosia")
            {
                bool m = torre == "madera";
                var poste = m ? Mat.Madera : Mat.Metal; var riostra = m ? Mat.MaderaOscura : Mat.MetalOscuro;
                float abajo = m ? 1.45f : 1.7f, arriba = m ? 1.15f : 0.8f, r = m ? 0.14f : 0.09f;
                Vector3 P(float sx, float sz, float t) { float a = Mathf.Lerp(abajo, arriba, t); return new Vector3(sx * a, h * t, sz * a); }
                c.Simetrico(sx => c.Simetrico(sz =>
                {
                    c.Barra(poste, P(sx, sz, 0f), P(sx, sz, 1f), r, 6);
                    c.Caja(Mat.Hormigon, P(sx, sz, 0f) + new Vector3(0f, 0.12f, 0f), new Vector3(0.45f, 0.24f, 0.45f), 0.05f);
                }));
                int pisos = m ? 2 : 4;
                for (int i = 0; i < pisos; i++)
                {
                    float t0 = i / (float)pisos, t1 = (i + 1f) / pisos;
                    c.Simetrico(s =>
                    {
                        c.Barra(riostra, P(-1, s, t0 + 0.03f), P(1, s, t1 - 0.03f), r * 0.55f, 5); c.Barra(riostra, P(1, s, t0 + 0.03f), P(-1, s, t1 - 0.03f), r * 0.55f, 5);
                        c.Barra(riostra, P(s, -1, t0 + 0.03f), P(s, 1, t1 - 0.03f), r * 0.55f, 5); c.Barra(riostra, P(s, 1, t0 + 0.03f), P(s, -1, t1 - 0.03f), r * 0.55f, 5);
                        c.Barra(poste, P(-1, s, t1), P(1, s, t1), r * 0.6f, 5); c.Barra(poste, P(s, -1, t1), P(s, 1, t1), r * 0.6f, 5);
                    });
                }
            }
            else if (torre == "hormigon")
            {
                c.Revolucion(Mat.Hormigon, Vector3.zero, Eje.Y, 12, new Vector2(1.55f, 0f), new Vector2(1.5f, 0.5f), new Vector2(1.05f, 0.8f), new Vector2(0.9f, h - 0.6f), new Vector2(1.35f, h));
                for (int i = 0; i < 3; i++) c.Caja(Mat.Negro, new Vector3(0f, h * (0.35f + i * 0.2f), 0.99f - i * 0.02f), new Vector3(0.45f, 0.14f, 0.12f), 0.02f);
                c.Cilindro(chapa, new Vector3(0f, h * 0.78f, 0f), 1.0f, 0.3f, Eje.Y, 12);
                c.Caja(Mat.MetalOscuro, new Vector3(0f, 0.65f, -1.3f), new Vector3(0.75f, 1.3f, 0.35f), 0.04f);
            }
            else if (torre == "piedra")
            {
                c.Casco(Mat.Hormigon, 0f, (-1.45f, 2.9f, 0f, 0.45f, 0.08f), (1.45f, 2.9f, 0f, 0.45f, 0.08f));
                int n = (int)(h / 0.55f);
                float paso = h / n;
                for (int i = 0; i < n; i++)
                {
                    float a = Mathf.Lerp(2.55f, 2.15f, i / (float)n);
                    c.Caja(i % 2 == 0 ? Mat.Gris : Mat.Hormigon, new Vector3(0f, paso * (i + 0.5f), 0f), new Vector3(a, paso * 1.02f, a), 0.08f);
                }
                c.Caja(Mat.MaderaOscura, new Vector3(0f, 0.85f, 1.24f), new Vector3(0.8f, 1.35f, 0.15f), 0.05f);
                c.Simetrico(s => c.Caja(chapa, new Vector3(s * 0.6f, h * 0.68f, 1.13f), new Vector3(0.45f, 1.3f, 0.05f), 0.015f));
            }
            else if (torre == "contenedores")
            {
                float alto = h / 2f;
                for (int i = 0; i < 2; i++)
                {
                    var giro = new Vector3(0f, i * 90f, 0f);
                    var q = Quaternion.Euler(giro);
                    var o = new Vector3(0f, alto * (i + 0.5f), 0f);
                    c.Caja(i == 0 ? chapa : Mat.Metal, o, new Vector3(2.9f, alto * 0.96f, 1.9f), 0.06f, giro);
                    c.Simetrico(s => c.Repetir(6, k => c.Caja(Mat.MetalOscuro, o + q * new Vector3(-1.15f + k * 0.46f, 0f, s * 0.96f), new Vector3(0.12f, alto * 0.82f, 0.06f), 0f, giro)));
                    c.Simetrico(s => c.Caja(Mat.Amarillo, o + q * new Vector3(s * 1.46f, 0f, 0f), new Vector3(0.05f, alto * 0.7f, 0.12f), 0f, giro));
                }
            }
            else
            {
                c.Revolucion(Mat.Hormigon, Vector3.zero, Eje.Y, 8, new Vector2(1.3f, 0f), new Vector2(1.0f, 0.5f));
                c.Cono(Mat.Metal, new Vector3(0f, h * 0.5f, 0f), 0.55f, 0.35f, h, Eje.Y, 10);
                c.Repetir(3, i =>
                {
                    var d = Quaternion.Euler(0f, i * 120f + 60f, 0f) * new Vector3(0f, 0f, 1f);
                    c.Barra(chapa, d * 2f + new Vector3(0f, 0.1f, 0f), d * 0.42f + new Vector3(0f, h * 0.65f, 0f), 0.1f, 6);
                    c.Cilindro(Mat.MetalOscuro, d * 2f + new Vector3(0f, 0.1f, 0f), 0.25f, 0.2f, Eje.Y, 8);
                });
                for (int i = 1; i < 5; i++) c.Cilindro(Mat.MetalOscuro, new Vector3(0f, h * i / 5f, 0f), 0.6f - i * 0.045f, 0.12f, Eje.Y, 10);
            }
            // escalera trasera
            float zl = torre == "mastil" ? -0.75f : torre == "celosia" ? -1.45f : -1.6f;
            if (torre != "piedra")
            {
                var a = new Vector3(0f, 0f, zl - 0.25f); var b = new Vector3(0f, h, -medio + 0.05f);
                c.Simetrico(s => c.Barra(Mat.MetalOscuro, a + new Vector3(s * 0.28f, 0f, 0f), b + new Vector3(s * 0.28f, 0f, 0f), 0.04f, 5));
                int n = (int)(h / 0.35f);
                for (int i = 1; i < n; i++) { var p = a + (b - a) * (i / (float)n); c.Barra(Mat.Metal, p + new Vector3(-0.28f, 0f, 0f), p + new Vector3(0.28f, 0f, 0f), 0.025f, 5); }
            }
            // plataforma y parapeto
            float y = h + 0.18f;
            if (cima == "plato") { c.Cono(Mat.MetalOscuro, new Vector3(0f, h + 0.02f, 0f), 0.8f, 1.85f, 0.32f, Eje.Y, 14); medio = 1.6f; }
            else c.Caja(torre == "madera" ? Mat.MaderaOscura : Mat.MetalOscuro, new Vector3(0f, h + 0.09f, 0f), new Vector3(medio * 2f, 0.18f, medio * 2f), 0.04f);
            if (cima == "baranda")
            {
                c.Simetrico(sx => c.Simetrico(sz => c.Barra(chapa, new Vector3(sx * 1.4f, y, sz * 1.4f), new Vector3(sx * 1.4f, y + 0.85f, sz * 1.4f), 0.07f, 6)));
                c.Simetrico(s =>
                {
                    c.Caja(chapa, new Vector3(s * 1.4f, y + 0.82f, 0f), new Vector3(0.1f, 0.1f, 2.9f), 0.02f);
                    c.Caja(chapa, new Vector3(s * 1.4f, y + 0.4f, 0f), new Vector3(0.06f, 0.08f, 2.8f));
                    c.Caja(chapa, new Vector3(0f, y + 0.82f, s * 1.4f), new Vector3(2.9f, 0.1f, 0.1f), 0.02f);
                    c.Caja(chapa, new Vector3(0f, y + 0.4f, s * 1.4f), new Vector3(2.8f, 0.08f, 0.06f));
                });
            }
            else if (cima == "cabina")
            {
                c.Caja(chapa, new Vector3(0f, y + 0.4f, 1.4f), new Vector3(2.9f, 0.8f, 0.14f), 0.04f);
                c.Caja(chapa, new Vector3(0f, y + 0.4f, -1.4f), new Vector3(2.9f, 0.8f, 0.14f), 0.04f);
                c.Simetrico(s => c.Caja(chapa, new Vector3(s * 1.4f, y + 0.4f, 0f), new Vector3(0.14f, 0.8f, 2.7f), 0.04f));
                c.Simetrico(sx => c.Simetrico(sz => c.Caja(chapa, new Vector3(sx * 1.4f, y + 1.25f, sz * 1.4f), new Vector3(0.18f, 0.95f, 0.18f), 0.03f)));
                c.Simetrico(s => c.Caja(Mat.Vidrio, new Vector3(s * 1.4f, y + 1.15f, -0.35f), new Vector3(0.05f, 0.7f, 1.9f)));
            }
            else if (cima == "almenas")
            {
                c.Simetrico(s => c.Repetir(3, i =>
                {
                    float p = -1.2f + i * 1.2f;
                    c.Caja(Mat.Hormigon, new Vector3(p, y + 0.35f, s * 1.35f), new Vector3(0.55f, 0.7f, 0.3f), 0.07f);
                    c.Caja(Mat.Hormigon, new Vector3(s * 1.35f, y + 0.35f, p), new Vector3(0.3f, 0.7f, 0.55f), 0.07f);
                }));
                c.Simetrico(s => { c.Caja(chapa, new Vector3(0f, y + 0.16f, s * 1.35f), new Vector3(2.8f, 0.32f, 0.22f), 0.04f); c.Caja(chapa, new Vector3(s * 1.35f, y + 0.16f, 0f), new Vector3(0.22f, 0.32f, 2.8f), 0.04f); });
            }
            else
            {
                c.Repetir(10, i =>
                {
                    float g = i * 36f + 18f;
                    c.Caja(chapa, Quaternion.Euler(0f, g, 0f) * new Vector3(0f, y + 0.3f, 1.65f), new Vector3(1.0f, 0.65f, 0.1f), 0.03f, new Vector3(12f, g, 0f));
                });
            }
            // techo sobre cuatro postes
            float yt = y + 2.0f;
            if (techo != "ninguno")
            {
                c.Simetrico(sx => c.Simetrico(sz => c.Barra(Mat.MetalOscuro, new Vector3(sx * 1.25f, y, sz * 1.25f), new Vector3(sx * 1.25f, yt, sz * 1.25f), 0.06f, 6)));
                if (techo == "cono") c.Revolucion(chapa, new Vector3(0f, yt, 0f), Eje.Y, 8, new Vector2(1.95f, 0f), new Vector2(0f, 1.25f));
                else if (techo == "plano") { c.Caja(chapa, new Vector3(0f, yt + 0.08f, 0f), new Vector3(3.1f, 0.18f, 3.1f), 0.05f); c.Caja(Mat.MetalOscuro, new Vector3(0f, yt + 0.22f, -0.3f), new Vector3(1.4f, 0.14f, 1.4f), 0.04f); }
                else if (techo == "aguas") c.Frente(chapa, new[] { new Vector2(-1.85f, yt - 0.1f), new Vector2(0f, yt + 1.0f), new Vector2(1.85f, yt - 0.1f), new Vector2(1.85f, yt + 0.08f), new Vector2(0f, yt + 1.2f), new Vector2(-1.85f, yt + 0.08f) }, 3.2f);
                else { c.Cilindro(Mat.MetalOscuro, new Vector3(0f, yt + 0.06f, 0f), 1.8f, 0.14f, Eje.Y, 14); c.Cupula(chapa, new Vector3(0f, yt + 0.12f, 0f), 1.65f, 0.95f, 14, 4); }
            }
            // arma montada al frente
            float yg = y + 1.15f;
            c.Cilindro(Mat.MetalOscuro, new Vector3(0f, y + 0.5f, 0.6f), 0.16f, 1.0f, Eje.Y, 8);
            var (cab, cano) = c.Torreta(new Vector3(0f, y + 0.95f, 0.6f), new Vector3(0f, yg, 1.1f), arma == "ametralladora");
            float largo = arma == "canon" ? 1.9f : arma == "lanzador" ? 0.9f : 1.45f;
            c.En(cab, () =>
            {
                c.Caja(Mat.MetalOscuro, new Vector3(0f, yg, 0.7f), new Vector3(arma == "ametralladora" ? 0.3f : 0.55f, 0.36f, 0.85f), 0.07f);
                c.Caja(chapa, new Vector3(-0.4f, yg - 0.05f, 0.6f), new Vector3(0.28f, 0.34f, 0.45f), 0.04f);
                if (arma == "canon" || arma == "ametralladora")
                    c.Simetrico(s => c.Caja(Mat.Metal, new Vector3(s * 0.55f, yg, 1.15f), new Vector3(0.55f, 0.65f, 0.07f), 0.02f, new Vector3(0f, s * 18f, 0f)));
            });
            c.En(cano, () =>
            {
                float zc = 1.1f + largo * 0.5f;
                if (arma == "ametralladora") { c.Cilindro(Mat.Metal, new Vector3(0f, yg, zc), 0.06f, largo, Eje.Z, 8); c.Cilindro(Mat.MetalOscuro, new Vector3(0f, yg, 1.35f), 0.11f, 0.55f, Eje.Z, 8); }
                else if (arma == "canon") { c.Cilindro(Mat.Metal, new Vector3(0f, yg, zc), 0.13f, largo, Eje.Z, 10); c.Cilindro(Mat.MetalOscuro, new Vector3(0f, yg, 1.1f + largo), 0.2f, 0.3f, Eje.Z, 10); }
                else if (arma == "doble") c.Simetrico(s => { c.Cilindro(Mat.Metal, new Vector3(s * 0.2f, yg, zc), 0.08f, largo, Eje.Z, 8); c.Cilindro(Mat.MetalOscuro, new Vector3(s * 0.2f, yg, 1.1f + largo), 0.12f, 0.18f, Eje.Z, 8); });
                else
                {
                    c.Caja(chapa, new Vector3(0f, yg + 0.05f, 1.3f), new Vector3(1.1f, 0.62f, largo), 0.07f);
                    for (int i = 0; i < 6; i++) c.Cono(Mat.Rojo, new Vector3(-0.33f + (i % 3) * 0.33f, yg - 0.09f + (i / 3) * 0.28f, 1.3f + largo * 0.5f + 0.07f), 0.11f, 0.01f, 0.18f, Eje.Z, 8);
                }
            });
            c.Boca(new Vector3(0f, yg, 1.2f + largo));
            // remate
            float yr = techo == "ninguno" ? y : techo == "plano" ? yt + 0.28f : yt + 0.9f;
            if (extra == "foco")
            {
                var p = techo == "ninguno" ? new Vector3(1.3f, y + 1.35f, 1.3f) : new Vector3(1.55f, yt - 0.3f, 1.55f);
                c.Barra(Mat.MetalOscuro, techo == "ninguno" ? new Vector3(1.3f, y, 1.3f) : new Vector3(1.25f, yt - 0.35f, 1.25f), p, 0.06f, 6);
                c.Cono(Mat.MetalOscuro, p + new Vector3(0f, 0f, 0.15f), 0.18f, 0.34f, 0.42f, Eje.Z, 10);
                c.Cilindro(Mat.LuzAmbar, p + new Vector3(0f, 0f, 0.37f), 0.29f, 0.04f, Eje.Z, 10);
            }
            else if (extra == "bandera")
            {
                var p = techo == "ninguno" ? new Vector3(-1.3f, y, -1.3f) : new Vector3(0f, yr - 0.1f, 0f);
                float alto = techo == "ninguno" ? 2.8f : 1.6f;
                c.Barra(Mat.Metal, p, p + new Vector3(0f, alto, 0f), 0.05f, 6);
                c.Caja(Mat.Rojo, p + new Vector3(0.62f, alto - 0.35f, 0f), new Vector3(1.2f, 0.65f, 0.05f));
                c.Esfera(Mat.Amarillo, p + new Vector3(0f, alto + 0.05f, 0f), 0.11f, 8, 4);
            }
            else if (extra == "antena")
            {
                var p = techo == "ninguno" ? new Vector3(-1.3f, y, -1.3f) : new Vector3(-0.6f, yr - 0.35f, -0.6f);
                c.Barra(Mat.Metal, p, p + new Vector3(0f, 2.6f, 0f), 0.04f, 5);
                c.Repetir(3, i => c.Barra(Mat.Metal, p + new Vector3(-0.45f + i * 0.08f, 1.5f + i * 0.4f, 0f), p + new Vector3(0.45f - i * 0.08f, 1.5f + i * 0.4f, 0f), 0.025f, 4));
                c.Esfera(Mat.LuzRoja, p + new Vector3(0f, 2.65f, 0f), 0.09f, 6, 3);
            }
            else
            {
                for (int i = 0; i < 5; i++) c.Caja(Mat.Arena, new Vector3(-1.0f + i * 0.5f, y + 0.14f, 1.62f), new Vector3(0.5f, 0.28f, 0.36f), 0.11f);
                for (int i = 0; i < 4; i++) c.Caja(Mat.Tela, new Vector3(-0.75f + i * 0.5f, y + 0.4f, 1.62f), new Vector3(0.5f, 0.26f, 0.34f), 0.11f);
            }
            var luz = new Vector3(0f, h - 0.05f, medio + 0.03f);
            c.Caja(Mat.LuzRoja, luz, new Vector3(0.18f, 0.12f, 0.08f));
            var on = c.NuevoGrupo("Alerta", luz, Mov.Muestra);
            c.En(on, () => c.Esfera(Mat.LuzVerde, luz + new Vector3(0f, 0f, 0.07f), 0.15f, 8, 4));
            var rotos = c.NuevoGrupo("Restos", Vector3.zero, Mov.Dano);
            c.En(rotos, () => c.Repetir(6, i => c.Caja(Mat.MetalOscuro, new Vector3(c.Rango(-2.2f, 2.2f), 0.15f, c.Rango(-2.2f, 2.2f)), new Vector3(0.6f, 0.25f, 0.35f), 0f, new Vector3(0f, c.Rango(0f, 180f), 0f))));
            c.Colision(new Vector3(0f, h * 0.5f, 0f), new Vector3(2.4f, h, 2.4f));
            c.Colision(new Vector3(0f, y + 0.45f, 0f), new Vector3(3f, 0.9f, 3f));
        }
    }
}
