using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Orbes que orbitan un eje que avanza. E: eje, orbes, vueltas, perfil del radio, plano, halos, final, sello.
    [FamiliaMil("proyectil_magico", "Proyectiles y estelas")]
    public sealed class Familia_ProyectilMagico : FamiliaFx
    {
        public override string Uso => "Hechizo en vuelo con orbes en orbita";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float largo = p.F("largo", 5f), vuelo = p.F("vuelo", 1.3f);
            string color = p.S("color", "arcano");
            int orbes = p.N("orbes", 2);
            PasoFx Tramo(string capa, string paleta, int cuenta, string rol, float tam, float vida)
            {
                var s = Paso(TipoDePaso.Espiral, capa, paleta, cuenta);
                s.Patron = rol; s.Forma = p.S("eje", "recto") + "," + p.S("perfil", "fijo") + "," + p.S("plano", "frente");
                s.Radio = largo; s.Alto = p.F("orbita", 1f); s.Lados = p.N("vueltas", 3); s.Giro = orbes;
                s.Tamano = tam; s.Vida = vida; s.Duracion = vuelo;
                pasos.Add(s);
                return s;
            }
            Tramo("Brillo", color, 220, "orbe", 0.28f, p.F("dura", 0.6f));
            Tramo("Brillo", color, 45, "nucleo", 0.5f, 0.22f);
            Tramo("Estrella", "blanco", 14, "nucleo", 0.3f, 0.14f);
            if (p.N("halos") > 0)
            {
                var h = Tramo("Runa", color, p.N("halos") * 24, "halo", 0.22f, 0.7f);
                h.Lados = p.N("halos"); h.Gravedad = 0.05f;
            }
            if (p.B("final"))
            {
                var f = Tramo("Rombo", color, 45, "nova", 0.32f, 0.6f);
                f.Retardo = vuelo; f.Duracion = 0f;
            }
            if (p.B("sello")) pasos.Add(Sello("runa_suelo", color, largo * 0.35f, vuelo + 0.4f));
            pasos.Add(Luz(color, 4f, 0.4f));
        }

        static Vector3 Eje(string eje, float L, float t)
        {
            float x = L * t, y = 1.5f, z = 0f;
            switch (eje)
            {
                case "arco": y = 0.5f + L * 0.4f * 4f * t * (1f - t); break;
                case "sube": x = L * 0.7f * t; y = 0.5f + L * 0.7f * t * t; break;
                case "curva": z = L * 0.4f * Mathf.Sin(t * Mathf.PI); break;
                case "baja": y = 0.3f + L * 0.55f * (1f - t); break;
                case "vertical": x = 0f; y = 0.3f + L * t; break;
            }
            return new Vector3(x, y, z);
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            var f = Partes(p.Forma, ',');
            vel = Vector3.zero;
            if (f.Length < 3) { base.Repartir(p, i, n, ref azar, out pos, out vel); return; }
            string eje = f[0], perfil = f[1], plano = f[2];
            float L = p.Radio, R = p.Alto;
            if (p.Patron == "halo")
            {
                int halos = Mathf.Max(1, p.Lados), h = Mathf.Min(halos - 1, i / 24);
                float a = (i % 24) * Tau / 24f;
                pos = Eje(eje, L, (h + 0.7f) / halos) + new Vector3(0f, Mathf.Sin(a), Mathf.Cos(a)) * R * 1.5f;
                return;
            }
            if (p.Patron == "nova")
            {
                var d = azar.EnEsfera().normalized;
                pos = Eje(eje, L, 1f); vel = d * L * 0.4f;
                return;
            }
            int m = Mathf.Max(1, Mathf.RoundToInt(p.Giro));
            if (p.Patron == "nucleo") { pos = Eje(eje, L, i / (float)Mathf.Max(1, n - 1)); return; }
            int orbe = i % m;
            float t = (i / m) / (float)Mathf.Max(1, n / m - 1);
            float r = R, fase = orbe * Tau / m, sentido = 1f;
            switch (perfil)
            {
                case "abre": r = R * 2f * t; break;
                case "cierra": r = R * 2f * (1f - t); break;
                case "pulsa": r = R * (0.2f + 1.3f * Mathf.Abs(Mathf.Sin(t * Mathf.PI * 3f))); break;
                case "huso": r = R * 1.8f * Mathf.Sin(t * Mathf.PI); break;
                case "contra": sentido = orbe % 2 == 0 ? 1f : -1f; r = R * (orbe % 2 == 0 ? 1.4f : 0.6f); break;
            }
            float ang = t * Tau * p.Lados * sentido + fase;
            var centro = Eje(eje, L, t);
            Vector3 o;
            if (plano == "planta") o = new Vector3(Mathf.Cos(ang), 0f, Mathf.Sin(ang)) * r;
            else if (plano == "cinta") o = new Vector3(0f, Mathf.Sin(ang), Mathf.Sin(ang) * 0.15f) * r;
            else if (plano == "cuadrada")
            {
                float q = Mathf.Repeat(ang / Tau, 1f) * 4f; int c = (int)q; q -= c;
                var a = Plano(c * Tau / 4f); var b = Plano((c + 1) * Tau / 4f);
                var v = Vector3.Lerp(a, b, q) * r * 1.3f;
                o = new Vector3(0f, v.x, v.z);
            }
            else o = new Vector3(0f, Mathf.Sin(ang), Mathf.Cos(ang)) * r;
            pos = centro + o;
        }
    }
}
