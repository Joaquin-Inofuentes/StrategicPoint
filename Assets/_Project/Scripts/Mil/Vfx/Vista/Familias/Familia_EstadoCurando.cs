using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Cruces y anillos que suben. E: modo, brazos, anillos (tubos que ascienden), sello de suelo, destello.
    [FamiliaMil("estado_curando", "Estados sobre unidades")]
    public sealed class Familia_EstadoCurando : FamiliaFx
    {
        public override string Uso => "Unidad curandose: cruces y anillos ascendentes";
        public override bool Sigue => true;

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            string modo = p.S("modo", "helice"), color = p.S("color", "vida");
            float r = p.F("radio", 0.6f), alto = p.F("alto", 2f), dur = p.F("dur", 2f);
            var c = Paso(TipoDePaso.Chorro, p.S("capa", "Cruz"), color, p.N("cruces", 120));
            c.Patron = modo; c.Radio = r; c.Alto = alto; c.Lados = p.N("brazos", 2); c.Duracion = dur; c.Vida = p.F("vida", 0.5f);
            c.Tamano = p.F("tam", 0.16f); c.Velocidad = p.F("vel", 0.4f);
            pasos.Add(c);
            for (int i = 0; i < p.N("anillos"); i++)
            {
                var a = Malla("toro", color, r * p.F("aro", 2.4f), 1f);
                a.Alto = 0.3f; a.Subida = alto * 0.8f; a.Retardo = i * dur / Mathf.Max(1, p.N("anillos"));
                pasos.Add(a);
            }
            if (p.S("sello") != "") pasos.Add(Sello(p.S("sello"), color, r * 3f, dur));
            if (p.B("destello"))
            {
                var d = Paso(TipoDePaso.Chorro, "Destello", "blanco", 1);
                d.Velocidad = 0f; d.Tamano = 0.8f; d.Vida = 0.3f; d.Retardo = dur * 0.8f;
                pasos.Add(d);
            }
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            int lados = Mathf.Max(1, p.Lados), s = i % lados;
            float u = i / (float)Mathf.Max(1, n), f = s / (float)lados, r = p.Radio, h = p.Alto, v = p.Velocidad;
            vel = new Vector3(0f, v, 0f);
            switch (p.Patron)
            {
                case "aro":         // anillo de cruces que escala el cuerpo, dos pasadas
                {
                    float y = (u * 2f) % 1f;
                    pos = Plano(i * Aureo) * r + Vector3.up * (y * h); vel = new Vector3(0f, 0.15f, 0f); break;
                }
                case "fuente":      // brota del pecho y cae en arco
                    pos = new Vector3(0f, h * 0.7f, 0f);
                    vel = Plano(i * Aureo) * (r * 2f) + Vector3.up * (v * 3f) - Vector3.up * (u * 0.5f); break;
                case "lluvia": pos = Plano(i * Aureo) * (r * Mathf.Sqrt(azar.U())) + Vector3.up * (h * 1.5f); vel = new Vector3(0f, -v * 3f, 0f); break;
                case "converge":    // del entorno hacia el pecho
                {
                    var d = azar.EnEsfera().normalized; d.y = Mathf.Abs(d.y) * 0.6f;
                    pos = new Vector3(0f, h * 0.5f, 0f) + d * (r * 2.6f); vel = -d * (r * 2.6f * 1.7f); break;
                }
                case "cruzgrande":  // una gran cruz que se dibuja y asciende
                {
                    float t = azar.U() * 2f - 1f;
                    var q = i % 2 == 0 ? new Vector3(t * r, 0f, 0f) : new Vector3(0f, t * r, 0f);
                    pos = q + Vector3.up * (h * 0.6f + u * r); vel = new Vector3(0f, v, 0f); break;
                }
                case "embudo":
                {
                    float y = (u * 3f + f) % 1f, a = y * Tau * 2f + f * Tau;
                    pos = Plano(a) * (r * (0.15f + 1.6f * y)) + Vector3.up * (y * h); break;
                }
                case "pilares": pos = Plano(f * Tau + 0.4f) * r + Vector3.up * (azar.U() * 0.2f); vel = new Vector3(0f, h * 1.8f, 0f); break;
                case "ola":         // ondas que se abren por el piso y levantan cruces
                {
                    float y = (u * 3f) % 1f;
                    pos = Plano(i * Aureo) * (r * (0.3f + 2f * y)) + Vector3.up * 0.1f; vel = new Vector3(0f, v * (0.3f + 2f * y), 0f); break;
                }
                case "latido":      // dos pulsos en forma de corazon delante del pecho
                {
                    float t = i * Aureo, e = 1f + 0.5f * ((u * 3f) % 1f);
                    float x = Mathf.Sin(t) * Mathf.Sin(t) * Mathf.Sin(t);
                    float y = (13f * Mathf.Cos(t) - 5f * Mathf.Cos(2f * t) - 2f * Mathf.Cos(3f * t) - Mathf.Cos(4f * t)) / 16f;
                    pos = new Vector3(x * r * e, h * 0.65f + y * r * e, 0.3f); vel = new Vector3(0f, v * 0.3f, 0f); break;
                }
                default:            // helice: hebras que trepan
                {
                    float y = (u * 2f) % 1f, a = y * Tau * 1.5f + f * Tau;
                    pos = Plano(a) * r + Vector3.up * (y * h); break;
                }
            }
        }
    }
}
