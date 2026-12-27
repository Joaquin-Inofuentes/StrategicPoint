using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Rotura de cajas, barriles y vasijas. E: material, forma del estallido, trozos (capa), aros, duelas, polvo, contenido.
    [FamiliaMil("romper_objeto", "Entorno vivo e interactuables")]
    public sealed class Familia_RomperObjeto : FamiliaFx
    {
        public override string Uso => "Destruir cajas, barriles, vasijas y otros objetos fragiles";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float r = p.F("radio", 0.5f), h = p.F("alto", 1f), v = p.F("vel", 4f);
            string color = p.S("color", "madera");

            PasoFx Trozos(string capa, string paleta, int n, string forma, float tam, float vida)
            {
                var s = Paso(TipoDePaso.Chorro, capa, paleta, n);
                s.Patron = forma; s.Radio = r; s.Alto = h; s.Velocidad = v; s.Tamano = tam; s.Vida = vida;
                pasos.Add(s);
                return s;
            }

            Trozos(p.S("capa", "Cuadro"), color, p.N("trozos", 30), p.S("forma", "estallido"), p.F("tam", 0.26f), p.F("vida", 1.15f));
            if (p.N("astillas") > 0) Trozos("Esquirla", color, p.N("astillas"), "astillas", 0.13f, 0.95f);
            if (p.N("polvo") > 0)
            {
                var d = Trozos("Polvo", p.S("polvocolor", "polvo"), p.N("polvo"), p.S("polvoforma", "base"), 0.42f, 1.1f);
                d.Velocidad = p.F("polvovel", 1.5f); d.Arrastre = 0.4f;
            }
            if (p.S("contenido").Length > 0)
            {
                var c = Trozos(p.S("contenidocapa", "Gota"), p.S("contenido"), p.N("cantidad", 40), p.S("contenidoforma", "surtidor"), 0.17f, 1.15f);
                c.Velocidad = p.F("contenidovel", 4f); c.Retardo = 0.04f; c.Duracion = p.F("derrame"); c.Gravedad = p.F("peso");
            }
            if (p.N("aros") > 0)
            {
                var a = Cinta(p.S("aroforma", "aros"), "metal", r, 1.1f, p.N("aros"));
                a.Alto = h; a.Duracion = 0.05f; a.Tamano = 0.1f;
                pasos.Add(a);
            }
            if (p.N("piezas") > 0)
            {
                var m = Malla(p.S("pieza", "cubo"), color, r, p.F("piezavida", 1f), p.N("piezas"));
                m.Tamano = p.F("piezatam", 0.15f); m.Alto = p.F("piezaalto", 0.3f); m.Patron = p.S("piezapatron", "aro"); m.Abanico = p.F("vuelco", 0.8f); m.Subida = p.F("piezasube");
                pasos.Add(m);
            }
            if (p.S("sello").Length > 0) pasos.Add(Sello(p.S("sello"), p.S("sellocolor", color), p.F("sellotam", 1.6f), 1.3f));
            if (p.B("onda")) pasos.Add(Fig("Anillo", color, r * 3f, 0.3f));
            pasos.Add(Sonido("romper_" + p.S("material", "madera")));
        }

        protected override Vector3 Camino(PasoFx p, int copia, float t)
        {
            float r = p.Radio, a = t * Tau, h = p.Alto;
            float lado = copia % 2 == 0 ? 1f : -1f;
            if (p.Forma == "aros") return Plano(a) * (r * (1.1f + 0.35f * copia)) + new Vector3(0f, 0.08f + h * 0.4f * copia + Mathf.Sin(a + copia * 2f) * 0.18f, 0f);
            if (p.Forma == "aro_rueda") return new Vector3(lado * (r * 1.8f + copia * 0.4f) + Mathf.Cos(a) * r, r + Mathf.Sin(a) * r, (copia - 0.5f) * 0.6f);
            if (p.Forma == "tablas")
            {
                var d = Plano(copia * Aureo);
                var centro = d * (r * 1.8f) + new Vector3(0f, h * (0.3f + 0.2f * (copia % 4)), 0f);
                var eje = new Vector3(-d.z, lado * 0.8f, d.x).normalized;
                return centro + eje * ((t - 0.5f) * r * 1.4f);
            }
            return base.Camino(p, copia, t);
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            float r = p.Radio, h = p.Alto, v = p.Velocidad * azar.Entre(0.6f, 1.2f), u = i / (float)Mathf.Max(1, n), a = azar.U() * Tau;
            var caja = new Vector3(azar.Entre(-r, r), azar.U() * h, azar.Entre(-r, r));
            pos = caja;
            switch (p.Patron)
            {
                case "derrumbe": vel = new Vector3(pos.x, -0.5f, pos.z).normalized * (v * 0.35f); break;
                case "lateral": vel = new Vector3(v * azar.Entre(0.5f, 1.3f), v * azar.Entre(0f, 0.6f), azar.Entre(-0.8f, 0.8f)); break;
                case "corona": { var d = Plano(u * Tau); pos = d * r + new Vector3(0f, h * 0.5f, 0f); vel = d * v + new Vector3(0f, v * 0.3f, 0f); break; }
                case "surtidor": pos = new Vector3(caja.x * 0.4f, h * 0.5f, caja.z * 0.4f); vel = Plano(a) * (v * 0.3f) + new Vector3(0f, v, 0f); break;
                case "duelas": { var d = Plano((i % 8) * Tau / 8f); pos = d * r + new Vector3(0f, (i / 8) * h / Mathf.Max(1f, n / 8 - 1f), 0f); vel = d * (v * (0.3f + 0.7f * pos.y / Mathf.Max(0.1f, h))); break; }
                case "base": { var d = Plano(u * Tau); pos = d * r; pos.y = 0.1f; vel = d * v + new Vector3(0f, 0.3f, 0f); break; }
                case "nube": pos = caja * 0.8f; vel = azar.EnEsfera() * v + new Vector3(0f, v * 0.5f, 0f); break;
                case "charco": pos = new Vector3(0f, 0.1f, 0f); vel = Plano(a) * (v * azar.U()); vel.y = 0.2f; break;
                case "astillas": { var e = azar.EnEsfera().normalized; pos = new Vector3(0f, h * 0.5f, 0f); vel = e * (v * 1.6f); break; }
                default: { var e = azar.EnEsfera().normalized; e.y = Mathf.Abs(e.y); pos = new Vector3(0f, h * 0.5f, 0f) + e * r * 0.5f; vel = e * v; break; }
            }
        }
    }
}
