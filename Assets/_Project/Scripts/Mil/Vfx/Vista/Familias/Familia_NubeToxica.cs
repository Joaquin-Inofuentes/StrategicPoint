using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Nube toxica con silueta propia: la forma la da donde nace cada voluta. E: forma, n. D: radio, alto. C: color.
    [FamiliaMil("nube_toxica", "Muertes, apariciones e infeccion")]
    public sealed class Familia_NubeToxica : FamiliaFx
    {
        public override string Uso => "Nube de gas toxico con forma reconocible: granada, bidon roto, habilidad de veneno";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float r = p.F("radio", 2f), h = p.F("alto", 2f);
            string forma = p.S("forma", "domo"), c = p.S("color", "toxico");
            var nube = Paso(TipoDePaso.Bola, "Niebla", c, p.N("volutas", 110));
            nube.Patron = "#" + forma; nube.Lados = p.N("n", 3); nube.Radio = r; nube.Alto = h; nube.Velocidad = 0.15f;
            nube.Tamano = p.F("grano", 0.4f); nube.Vida = 3f; nube.Duracion = p.F("armado", 0.8f);
            pasos.Add(nube);
            var burbujas = Paso(TipoDePaso.Bola, "Burbuja", "acido", p.N("volutas", 110) / 4);
            burbujas.Patron = "#" + forma; burbujas.Lados = nube.Lados; burbujas.Radio = r; burbujas.Alto = h; burbujas.Velocidad = 0.3f;
            burbujas.Tamano = 0.1f; burbujas.Vida = 1.4f; burbujas.Duracion = 1.4f; burbujas.Retardo = 0.3f;
            pasos.Add(burbujas);
            if (forma == "domo") pasos.Add(Fig("Cupula", c, r, 2.4f));
            if (forma == "rosquilla") pasos.Add(Fig("Anillo", "acido", r * 1.3f, 1.4f, 2));
            if (forma == "reptante") pasos.Add(Sello("charco", c, r * 3f, 3f));
            pasos.Add(Luz(c, r * 2.5f, 0.8f));
            pasos.Add(Sonido("gas"));
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            if (p.Patron.Length < 2 || p.Patron[0] != '#') { base.Repartir(p, i, n, ref azar, out pos, out vel); return; }
            float u = (i + 0.5f) / n, r = p.Radio, h = p.Alto, a = i * Aureo;
            int lados = Mathf.Max(1, p.Lados);
            var j = azar.EnEsfera() * 0.12f;
            vel = azar.EnEsfera() * p.Velocidad;
            switch (p.Patron)
            {
                case "#domo":
                {
                    float y = u, rr = Mathf.Sqrt(1f - y * y);
                    pos = Plano(a) * (rr * r) + new Vector3(0f, y * h, 0f); break;
                }
                case "#rosquilla":
                    pos = Plano(u * Tau) * r + new Vector3(j.x, h * 0.5f + j.y * 2f, j.z); vel = Plano(u * Tau) * p.Velocidad * 3f; break;
                case "#calavera":   // craneo, dos cuencas vacias y mandibula, en el plano vertical
                {
                    if (u < 0.7f)
                    {
                        float q = Mathf.Sqrt(u / 0.7f), x = Mathf.Cos(a) * q, y = Mathf.Sin(a) * q;
                        float ex = Mathf.Abs(x) - 0.42f;
                        if (ex * ex + (y + 0.05f) * (y + 0.05f) < 0.1f) { x = Mathf.Cos(a); y = Mathf.Sin(a); }
                        pos = new Vector3(x * r, h + y * r, j.z);
                    }
                    else
                    {
                        float v = (u - 0.7f) / 0.3f;
                        pos = new Vector3((((i * 5) % 9) / 8f - 0.5f) * r * 1.1f, h - r * (1.15f + 0.45f * v), j.z);
                    }
                    vel = new Vector3(0f, 0.1f, 0f); break;
                }
                case "#seta":
                {
                    if (u < 0.35f) pos = new Vector3(j.x, u / 0.35f * h, j.z);
                    else { float q = Mathf.Sqrt((u - 0.35f) / 0.65f); pos = Plano(a) * (q * r) + new Vector3(0f, h + (1f - q * q) * r * 0.6f, 0f); }
                    vel = new Vector3(0f, 0.3f, 0f); break;
                }
                case "#muro":
                    pos = new Vector3((((i * 13) % n) / (float)n * 2f - 1f) * r * 1.8f, u * h, j.z); vel = new Vector3(0f, 0f, p.Velocidad * 2f); break;
                case "#tornado":
                {
                    float f = u * Tau * lados;
                    pos = Plano(f) * (r * (0.12f + 0.88f * u)) + new Vector3(0f, u * h * 2f, 0f);
                    vel = Plano(f + Mathf.PI * 0.5f) * 0.6f; break;
                }
                case "#brazos":   // lenguas de gas que se arrastran desde el centro
                {
                    int k = i % lados;
                    float q = (i / lados + 0.5f) / (float)Mathf.Max(1, n / lados);
                    var d = Plano(k * Tau / lados);
                    pos = d * (q * r * 1.7f) + Plano(k * Tau / lados + Mathf.PI * 0.5f) * (Mathf.Sin(q * Tau) * r * 0.3f) + new Vector3(0f, 0.25f, 0f);
                    vel = d * p.Velocidad * 2f; break;
                }
                case "#pisos":
                {
                    int k = i % lados;
                    float rr = r * (1f - k / (float)(lados + 1));
                    pos = Plano(a) * (rr * Mathf.Sqrt(azar.U())) + new Vector3(0f, k * h, 0f); break;
                }
                case "#gemelas":
                {
                    int k = i % lados;
                    float x = lados <= 1 ? 0f : (k / (float)(lados - 1) * 2f - 1f) * r * 1.6f;
                    pos = new Vector3(x, (i / lados) / (float)Mathf.Max(1, n / lados) * h * (k % 2 == 0 ? 2f : 1.2f), 0f) + j * 2f;
                    vel = new Vector3(0f, 0.3f, 0f); break;
                }
                case "#reptante":
                    pos = Plano(a) * (Mathf.Sqrt(u) * r * 1.4f) + new Vector3(0f, azar.U() * h * 0.15f, 0f); vel = Plano(a) * p.Velocidad * 2f; break;
                default:    // serpiente: onda que avanza
                {
                    float x = (u * 2f - 1f) * r * 2f;
                    pos = new Vector3(x, h + Mathf.Sin(u * Tau * lados) * r * 0.55f, j.z);
                    vel = new Vector3(0.2f, 0f, 0f); break;
                }
            }
            pos += j;
        }
    }
}
