using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    [FamiliaMil("campo_gravitatorio", "Habilidades de area")]
    public sealed class Familia_CampoGravitatorio : FamiliaFx
    {
        public override string Uso => "Campo gravitatorio: orbitas que se cierran y arrastran todo al centro";


        static Vector3 Inclinar(Vector3 v, float inc, float rumbo)
        {
            float ci = Mathf.Cos(inc), si = Mathf.Sin(inc), cr = Mathf.Cos(rumbo), sr = Mathf.Sin(rumbo);
            v = new Vector3(v.x, v.y * ci - v.z * si, v.y * si + v.z * ci);
            return new Vector3(v.x * cr + v.z * sr, v.y, -v.x * sr + v.z * cr);
        }

        // Punto de la orbita: t en 0..1 la recorre mientras se cierra hacia el centro (Alto).
        static Vector3 Orbita(string forma, int copia, int copias, float t, float r, float alto)
        {
            float f = copia * Tau / Mathf.Max(1, copias), q = 1f - 0.85f * t;
            var centro = new Vector3(0f, alto, 0f);
            switch (forma)
            {
                case "galaxia": return centro + Plano(f + t * 4f) * (r * q);
                case "atomo": return centro + Inclinar(Plano(t * Tau * 1.6f) * (r * q), 1.15f, f * 0.5f);
                case "embudo": return Plano(f + t * 9f) * (r * q) + new Vector3(0f, alto * 2.2f * t, 0f);
                case "gemelas": return centro + Plano(f + t * 8f) * (r * q * 0.7f) + new Vector3(0f, (copia % 2 == 0 ? 1.6f : -1f) * r * (1f - t), 0f);
                case "giroscopo":
                {
                    var o = Plano(t * Tau) * (r * (1f - 0.3f * t));
                    if (copia % 3 == 1) o = new Vector3(o.x, o.z, 0f); else if (copia % 3 == 2) o = new Vector3(0f, o.x, o.z);
                    return centro + o;
                }
                case "cuadrado":
                {
                    float a = t * 8f + f * 4f / Tau; int k = (int)a;
                    return centro * (1f - t) + Vector3.Lerp(Plano((k + .5f) * Mathf.PI * .5f), Plano((k + 1.5f) * Mathf.PI * .5f), a - k) * (r * q);
                }
                case "petalos": return centro + Plano(f + t * 1.2f) * (r * Mathf.Sin(t * Mathf.PI)) + new Vector3(0f, Mathf.Sin(t * Tau) * r * 0.3f, 0f);
                case "jaula": return centro + Inclinar(new Vector3(Mathf.Sin(t * Mathf.PI), Mathf.Cos(t * Mathf.PI), 0f) * (r * (1f - 0.2f * t)), 0f, f + t);
                case "cometas": return centro + new Vector3((1f - t) * r * 2f * (copia % 2 == 0 ? 1f : -1f), Mathf.Sin(t * Mathf.PI) * r * 0.9f * (copia % 4 < 2 ? 1f : -1f), Mathf.Sin(t * Tau) * r * 0.3f);
                default: return Plano(f + t * 2f) * (r * q) + new Vector3(0f, alto * 2f * (1f - t) * (1f - t), 0f);    // cupula que cae
            }
        }

        protected override Vector3 Camino(PasoFx p, int copia, float t) => Orbita(p.Forma, copia, p.Cuenta, t, p.Radio, p.Alto);

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            if (p.Patron != "orbita") { base.Repartir(p, i, n, ref azar, out pos, out vel); return; }
            int copia = i % p.Lados;
            float t = ((i / p.Lados) + 0.5f) / Mathf.Max(1, n / p.Lados);
            pos = Orbita(p.Forma, copia, p.Lados, t * 0.85f, p.Radio, p.Alto);
            vel = (Orbita(p.Forma, copia, p.Lados, t * 0.85f + 0.12f, p.Radio, p.Alto) - pos) * p.Velocidad;
        }

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            string forma = p.S("forma", "galaxia"), c = p.S("color", "violeta");
            float r = p.F("radio", 2.5f), alto = p.F("alto", 1f);
            int orbitas = p.N("orbitas", 3);
            var cintas = Cinta(forma, c, r, 1.8f, orbitas);
            cintas.Alto = alto; cintas.Duracion = 1.2f; cintas.Tamano = 0.1f;
            pasos.Add(cintas);
            var granos = Paso(TipoDePaso.Espiral, p.S("capa", "Estrella"), c, p.N("granos", 160));
            granos.Forma = forma; granos.Patron = "orbita"; granos.Lados = orbitas; granos.Radio = r; granos.Alto = alto; granos.Velocidad = 1.4f;
            granos.Tamano = 0.18f; granos.Vida = 0.9f; granos.Duracion = 1.1f; granos.Pulsos = p.N("pulsos", 1);
            pasos.Add(granos);
            var nucleo = Malla("esfera", "sombra", r * 0.3f, 1.8f);
            var centro = Paso(TipoDePaso.Bola, "Brillo", c, 14);
            centro.Patron = "columna"; centro.Radio = 0.15f; centro.Alto = alto; centro.Velocidad = 0.05f; centro.Tamano = r * 0.12f; centro.Vida = 0.8f; centro.Retardo = 1f;
            if (p.N("nucleo") == 1) pasos.Add(nucleo);
            pasos.Add(centro);
            for (int i = 0; i < p.N("cierres"); i++)
            {
                var a = Fig("Anillo", c, r * (1f + 0.2f * i), 0.8f); a.Velocidad = -1f; a.Retardo = i * 0.35f; pasos.Add(a);
            }
            pasos.Add(Luz(c, r * 2f, 0.6f, 0.8f));
        }
    }
}
