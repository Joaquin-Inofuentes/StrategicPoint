using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Muro vertical de llamas en grilla. E: planta (traza del muro), perfil (altura), orden de encendido, columnas, filas.
    // En el paso propio: Forma = planta, Lados = columnas * 100 + filas, Giro = perfil, Velocidad = orden.
    [FamiliaMil("pared_de_fuego", "Fuego, humo y brasas")]
    public sealed class Familia_ParedDeFuego : FamiliaFx
    {
        public override string Uso => "Barrera de fuego que corta el paso";

        static readonly string[] perfiles = { "parejo", "almenas", "puerta", "escalera", "pico" };
        static readonly string[] ordenes = { "todo", "sube", "barre", "centro", "cae" };

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float ancho = p.F("ancho", 3f), alto = p.F("alto", 2f);
            var m = Paso(TipoDePaso.Chorro, "Fuego", "fuego", p.N("llamas", 280));
            m.Patron = "muro"; m.Forma = p.S("planta", "plana"); m.Radio = ancho; m.Alto = alto;
            m.Lados = p.N("columnas", 10) * 100 + p.N("filas", 5);
            m.Giro = System.Array.IndexOf(perfiles, p.S("perfil", "parejo"));
            m.Velocidad = System.Array.IndexOf(ordenes, p.S("orden", "todo"));
            m.Tamano = p.F("grano", 0.22f); m.Vida = p.F("vida", 0.7f); m.Duracion = 1.8f;
            pasos.Add(m);
            if (p.N("chispas") > 0)
            {
                var c = Paso(TipoDePaso.Chorro, "Chispa", "brasa", p.N("chispas"));
                c.Patron = "cresta"; c.Forma = m.Forma; c.Radio = ancho; c.Alto = alto; c.Giro = m.Giro; c.Tamano = 0.07f; c.Vida = 0.9f; c.Duracion = 1.8f; c.Velocidad = 1.8f;
                pasos.Add(c);
            }
            if (p.B("sello")) pasos.Add(Sello("quemadura", "hollin", ancho * 1.6f, 2.6f));
            pasos.Add(Luz("fuego", ancho * 2f, 2f));
            pasos.Add(Sonido("fuego"));
        }

        static Vector3 Traza(PasoFx p, int i, float s)
        {
            float r = p.Radio;
            switch (p.Forma)
            {
                case "curva": return new Vector3(Mathf.Cos(s * 1.5f) * r - r * 0.5f, 0f, Mathf.Sin(s * 1.5f) * r);
                case "cuadro":
                case "triangulo":
                {
                    int lados = p.Forma == "cuadro" ? 4 : 3;
                    float t = (s + 1f) * 0.5f * lados;
                    int c = Mathf.Min((int)t, lados - 1);
                    return Vector3.Lerp(Plano(c * Tau / lados + 0.78f), Plano((c + 1) * Tau / lados + 0.78f), t - c) * r;
                }
                case "doble": return new Vector3(s * r, 0f, i % 2 == 0 ? -r * 0.45f : r * 0.45f);
                case "onda": return new Vector3(s * r, 0f, Mathf.Sin(s * Tau) * r * 0.4f);
                default: return new Vector3(s * r, 0f, 0f);
            }
        }

        static float Altura(int perfil, int col, float s)
        {
            switch (perfil)
            {
                case 1: return col % 2 == 0 ? 1f : 0.35f;
                case 2: return Mathf.Abs(s) < 0.34f ? 0.12f : 1f;
                case 3: return 0.2f + 0.8f * (s + 1f) * 0.5f;
                case 4: return 0.15f + 0.85f * (1f - Mathf.Abs(s));
                default: return 1f;
            }
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            if (p.Patron == "cresta")
            {
                float s0 = azar.U() * 2f - 1f;
                pos = Traza(p, i, s0) + new Vector3(0f, p.Alto * Altura((int)p.Giro, i, s0), 0f);
                var e0 = azar.EnEsfera();
                vel = new Vector3(e0.x * 0.5f, p.Velocidad * azar.Entre(0.4f, 1.2f), e0.z * 0.5f);
                return;
            }
            if (p.Patron != "muro") { base.Repartir(p, i, n, ref azar, out pos, out vel); return; }
            int cols = Mathf.Max(2, p.Lados / 100), filas = Mathf.Max(2, p.Lados % 100), orden = (int)p.Velocidad;
            float u = (i + 0.5f) / n;
            int col = (i * 7 + i / cols) % cols, fila = (i / cols) % filas;
            if (orden == 1) fila = Mathf.Min(filas - 1, (int)(u * filas));
            if (orden == 2) col = Mathf.Min(cols - 1, (int)(u * cols));
            if (orden == 3) col = Mathf.Clamp(Mathf.RoundToInt((cols - 1) * 0.5f + (i % 2 == 0 ? -1f : 1f) * u * (cols - 1) * 0.5f), 0, cols - 1);
            if (orden == 4) fila = filas - 1 - Mathf.Min(filas - 1, (int)(u * filas));
            float s = col / (float)(cols - 1) * 2f - 1f;
            float h = fila / (float)(filas - 1) * Altura((int)p.Giro, col, s);
            pos = Traza(p, i, s) + new Vector3(0f, 0.1f + h * p.Alto, 0f) + azar.EnEsfera() * 0.07f;
            vel = new Vector3(0f, orden == 4 ? -0.5f : 0.35f, 0f) + azar.EnEsfera() * 0.12f;
        }
    }
}
