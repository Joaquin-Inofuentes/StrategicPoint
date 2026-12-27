using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Algo emerge del suelo. E: modo (brote|surco|corona|taladro|garras|grieta|losa|geiser|triple|ondas) y sus conteos.
    // En los pasos propios: Patron = clase:, Forma = modo.
    [FamiliaMil("aparicion_suelo", "Muertes, apariciones e infeccion")]
    public sealed class Familia_AparicionSuelo : FamiliaFx
    {
        public override string Uso => "Aparicion desde el suelo: zapador, criatura, torreta enterrada";

        static PasoFx Propio(string capa, string paleta, int cuenta, string clase, string forma, float radio, float vel, float tam, float vida)
        {
            var q = Paso(TipoDePaso.Chorro, capa, paleta, cuenta);
            q.Patron = clase; q.Forma = forma; q.Radio = radio; q.Velocidad = vel; q.Tamano = tam; q.Vida = vida;
            return q;
        }

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            string modo = p.S("modo", "brote");
            float r = p.F("radio", 1f), alto = p.F("alto", 2f), v = p.F("vel", 4f);
            float sale = modo == "surco" ? 0.8f : 0.1f;

            var tierra = Propio("Barro", "tierra", p.N("tierra", 90), "t:", modo, r, v, 0.16f, 0.9f);
            tierra.Duracion = p.F("dur", 0.4f); tierra.Pulsos = p.N("pulsos", 1); tierra.Retardo = sale; tierra.Alto = alto;
            if (modo == "surco") { tierra.Retardo = 0f; tierra.Duracion = 1f; }
            pasos.Add(tierra);

            var polvo = Propio("Polvo", "polvo", p.N("polvo", 50), "n:", modo, r, v * 0.3f, 0.3f, 1.2f);
            polvo.Retardo = sale; polvo.Arrastre = 0.3f; polvo.Duracion = 0.3f; polvo.Alto = alto;
            pasos.Add(polvo);

            if (p.N("bulto") > 0)
            {
                var b = Propio("Niebla", "barro", p.N("bulto"), "b:", modo, r, alto, 0.35f, 1.2f);
                b.Retardo = sale + 0.15f; b.Alto = alto; b.Duracion = 0.4f;
                pasos.Add(b);
            }
            if (p.N("mallas") > 0)
            {
                var m = Malla(p.S("malla", "pinchos"), p.S("material", "piedra"), r, 1.3f, p.N("mallas"));
                m.Patron = p.S("orden", "aro"); m.Tamano = p.F("ancho", 0.3f); m.Alto = p.F("altomalla", 1f); m.Retardo = sale;
                if (p.N("mallas") == 1) m.Radio = p.F("ancho", 0.3f) * 2f;
                m.Subida = p.F("sube");
                pasos.Add(m);
            }
            if (p.N("cintas") > 0)
            {
                var c = Cinta(modo, p.S("trazo", "tierra"), r, 1.2f, p.N("cintas"));
                c.Alto = alto; c.Duracion = 0.6f; c.Lados = p.N("vueltas", 2); c.Retardo = sale;
                if (modo == "surco") { c.Retardo = 0f; c.Duracion = 0.8f; }
                pasos.Add(c);
            }
            for (int i = 0; i < p.N("anillos"); i++)
            {
                var a = Fig("Anillo", "polvo", r * (1.2f + 0.8f * i), 0.6f);
                a.Retardo = sale + i * 0.25f;
                pasos.Add(a);
            }
            pasos.Add(Sello(p.S("huella", "crater"), "tierra", r * 2f, 2f));
            pasos.Add(Sonido("emerge"));
        }

        static Vector3 Monticulo(int k, float r) => Plano(k * Tau / 3f + 0.4f) * (r * 1.7f);

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            if (p.Patron != "t:" && p.Patron != "n:" && p.Patron != "b:") { base.Repartir(p, i, n, ref azar, out pos, out vel); return; }
            char clase = p.Patron[0];
            var e = azar.EnEsfera();
            var arriba = new Vector3(0f, 1f, 0f);
            float u = (i + 0.5f) / n, r = p.Radio, v = p.Velocidad * azar.Entre(0.55f, 1.15f);
            var plano = Plano(azar.U() * Tau);
            pos = plano * (r * Mathf.Sqrt(azar.U()) * 0.5f);
            vel = (arriba + plano * 0.5f + e * 0.2f).normalized * v;
            if (clase == 'n') { pos = plano * (r * 0.5f) + arriba * 0.1f; vel = (plano + arriba * 0.25f) * v; }
            if (clase == 'b') { pos = new Vector3(e.x * r * 0.3f, u * p.Alto * 0.6f, e.z * r * 0.3f); vel = arriba * (p.Velocidad * 0.5f); }
            switch (p.Forma)
            {
                case "surco":
                {
                    // El rastro avanza desde -X hasta el centro y alli brota.
                    bool viaja = u < 0.65f;
                    float x = viaja ? -r * 3.5f * (1f - u / 0.65f) : 0f;
                    if (clase == 't') { pos = new Vector3(x, 0f, e.z * 0.15f); vel = viaja ? new Vector3(e.x * 0.3f, v * 0.45f, (i % 2 == 0 ? -1f : 1f) * v * 0.25f) : (arriba + plano * 0.35f) * v; }
                    break;
                }
                case "corona":
                    if (clase == 't') { pos = Plano(u * Tau) * r; vel = (arriba * 0.8f + Plano(u * Tau) * 0.6f) * v; }
                    break;
                case "taladro":
                {
                    float a = u * Tau * 4f;
                    var t = new Vector3(-Mathf.Sin(a), 0f, Mathf.Cos(a));
                    if (clase == 't') { pos = Plano(a) * (r * (0.3f + 0.7f * u)); vel = (t * 0.9f + arriba * (1f - u * 0.6f) + Plano(a) * 0.2f) * v; }
                    if (clase == 'b') { pos = Plano(a) * (r * 0.5f * (1f - u)) + arriba * (u * p.Alto); vel = t * 0.6f + arriba * 0.8f; }
                    break;
                }
                case "garras":
                {
                    int m = i % 6;
                    var c = Plano(m * Aureo) * (r * (0.5f + 0.25f * m));
                    pos = c + e * 0.12f;
                    if (clase == 't') vel = (arriba + new Vector3(e.x, 0f, e.z) * 0.4f) * (v * (0.5f + 0.1f * m));
                    if (clase == 'n') { pos.y = 0.1f; vel = plano * (v * 0.5f); }
                    break;
                }
                case "grieta":
                {
                    float x = (u * 2f - 1f) * r * 2.5f;
                    float lado = i % 2 == 0 ? -1f : 1f;
                    pos = new Vector3(x, 0f, Mathf.Sin(u * 17f) * 0.2f);
                    if (clase == 't') vel = new Vector3(e.x * 0.2f, 0.8f * (1f - Mathf.Abs(u - 0.5f)), lado * 0.6f) * v;
                    if (clase == 'n') vel = new Vector3(0f, 0.35f, lado) * v;
                    if (clase == 'b') { pos = new Vector3(x * 0.6f, azar.U() * p.Alto * 0.3f, 0f); }
                    break;
                }
                case "losa":
                {
                    float t = u * 4f; int c = (int)t; t -= c;
                    var q = Vector3.Lerp(Plano((c + 0.5f) * Tau / 4f), Plano((c + 1.5f) * Tau / 4f), t) * (r * 1.2f);
                    if (clase == 't') { pos = q; vel = new Vector3(e.x * 0.1f, v * 0.55f, e.z * 0.1f); }
                    if (clase == 'n') { pos = q + arriba * 0.1f; vel = q.normalized * v; }
                    break;
                }
                case "geiser":
                    if (clase == 't') { pos = e * 0.15f; vel = (arriba + e * 0.1f) * (v * 1.3f); }
                    if (clase == 'b') { pos = new Vector3(e.x * 0.2f, u * p.Alto, e.z * 0.2f); }
                    break;
                case "triple":
                {
                    int k = Mathf.Min(2, i * 3 / n);
                    var c = Monticulo(k, r);
                    pos = c + e * 0.2f;
                    if (clase == 't') vel = (arriba + new Vector3(e.x, 0f, e.z) * 0.55f) * (v * (0.7f + 0.3f * k));
                    if (clase == 'n') { pos.y = 0.1f; vel = plano * (v * 0.8f); }
                    if (clase == 'b') { pos = c + new Vector3(e.x * 0.2f, azar.U() * p.Alto * 0.5f, e.z * 0.2f); }
                    break;
                }
                case "ondas":
                {
                    int k = Mathf.Min(2, i * 3 / n);
                    var d = Plano((i * 3 % n) / (float)n * Tau);
                    if (clase == 't') { pos = d * (r * (0.5f + 0.9f * k)); vel = (arriba * 0.55f + d * 0.25f) * v; }
                    if (clase == 'n') { pos = d * (r * 0.4f) + arriba * 0.1f; vel = d * (v * 2.5f); }
                    break;
                }
            }
        }

        protected override Vector3 Camino(PasoFx p, int copia, float t)
        {
            float f = copia * Tau / Mathf.Max(1, p.Cuenta);
            switch (p.Forma)
            {
                case "surco": return new Vector3(-p.Radio * 3.5f * (1f - t), 0.08f + Mathf.PingPong(t * 6f, 0.25f), (copia - (p.Cuenta - 1) * 0.5f) * 0.4f);
                case "taladro": return Plano(t * Tau * p.Lados + f) * (p.Radio * (1f - t * 0.8f)) + new Vector3(0f, p.Alto * t, 0f);
                case "grieta": return new Vector3((t * 2f - 1f) * p.Radio * 2.5f, 0.05f, Mathf.PingPong(t * 7f + copia, 1f) * 0.4f - 0.2f + (copia - (p.Cuenta - 1) * 0.5f) * 0.3f);
                case "garras": { var c = Plano(copia * Aureo) * (p.Radio * (0.5f + 0.25f * copia)); return c + Plano(copia * Aureo) * (0.5f * t * t) + new Vector3(0f, p.Alto * 0.5f * Mathf.Sin(t * Mathf.PI * 0.7f), 0f); }
                default: return base.Camino(p, copia, t);
            }
        }
    }
}
