using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Estrellas sobre la cabeza. E: orbita (modo), estrellas, estela (cinta), suelo (mareo en el piso).
    [FamiliaMil("estado_aturdido", "Estados sobre unidades")]
    public sealed class Familia_EstadoAturdido : FamiliaFx
    {
        public override string Uso => "Unidad aturdida: estrellas orbitando la cabeza";
        public override bool Sigue => true;

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            string modo = p.S("modo", "corona"), color = p.S("color", "amarillo");
            float r = p.F("radio", 0.5f), alto = p.F("alto", 2f), dur = p.F("dur", 2.4f);
            var e = Paso(TipoDePaso.Chorro, p.S("capa", "Estrella"), color, p.N("particulas", 190));
            e.Patron = modo; e.Lados = p.N("estrellas", 3); e.Radio = r; e.Alto = alto; e.Giro = p.F("vueltas", 2f);
            e.Duracion = dur; e.Vida = p.F("estela", 0.3f); e.Tamano = p.F("tam", 0.17f); e.Velocidad = 0f;
            pasos.Add(e);
            if (p.B("cinta"))
            {
                var c = Cinta("circulo", color, r, dur, 1);
                c.Alto = alto - 0.12f; c.Duracion = dur * 0.4f; c.Tamano = 0.04f;
                pasos.Add(c);
            }
            if (p.B("suelo")) pasos.Add(Sello("espiral_suelo", color, r * 3f, dur));
            if (p.B("golpe"))
            {
                var a = Fig("Anillo", "blanco", r * 1.8f, 0.35f);
                pasos.Add(a);
            }
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            int s = i % Mathf.Max(1, p.Lados);
            float u = i / (float)Mathf.Max(1, n), f = s / (float)Mathf.Max(1, p.Lados), r = p.Radio, h = p.Alto;
            float a = (u * p.Giro + f) * Tau;
            vel = azar.EnEsfera() * 0.05f;
            var c = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * r;
            switch (p.Patron)
            {
                case "doble":       // dos coronas que giran en contra, una sobre otra
                    pos = (s % 2 == 0) ? new Vector3(c.x, h, c.z) : new Vector3(c.x * 0.55f, h + r * 1.1f, -c.z * 0.55f); break;
                case "inclinada": pos = new Vector3(c.x, h + c.x * 0.75f, c.z); break;
                case "ocho": pos = new Vector3(Mathf.Sin(a) * r * 1.5f, h + Mathf.Sin(a * 2f) * r * 0.55f, Mathf.Sin(a * 2f) * r * 0.3f); break;
                case "subida":      // espiral que se abre hacia arriba, en oleadas
                {
                    float v = (u * 3f + f) % 1f;
                    pos = new Vector3(Mathf.Cos(v * Tau * 1.5f + f * Tau) * r * (0.3f + 1.4f * v), h - 0.3f + v * 1.5f, Mathf.Sin(v * Tau * 1.5f + f * Tau) * r * (0.3f + 1.4f * v));
                    break;
                }
                case "atomo":       // tres orbitas cruzadas
                {
                    var q = new Vector3(Mathf.Cos(a) * r, Mathf.Sin(a) * r, 0f);
                    pos = s % 3 == 0 ? new Vector3(q.x, h + q.y, 0f) : s % 3 == 1 ? new Vector3(0f, h + q.y, q.x) : new Vector3(q.x, h, q.y);
                    break;
                }
                case "pajaritos": pos = new Vector3(c.x, h + Mathf.Abs(Mathf.Sin(a * 2.5f)) * r * 1.2f, c.z); break;
                case "estallido":   // golpe: salen disparadas y caen
                {
                    float g = i * Aureo;
                    pos = new Vector3(0f, h, 0f);
                    vel = new Vector3(Mathf.Cos(g) * r * 3f, 1.5f + (s % 3) * 0.8f, Mathf.Sin(g) * r * 3f) * azar.Entre(0.8f, 1.1f);
                    break;
                }
                case "remolino":    // embudo que baja hasta la coronilla
                {
                    float v = (u * 2f + f) % 1f, rr = r * (1.7f - 1.5f * v);
                    pos = new Vector3(Mathf.Cos(a * 2f) * rr, h + (1f - v) * 1.3f - 0.1f, Mathf.Sin(a * 2f) * rr);
                    break;
                }
                case "pendulo":     // vaiven en media luna delante de la cara
                {
                    float x = Mathf.Sin(a) * 1.4f;
                    pos = new Vector3(Mathf.Sin(x) * r * 1.6f, h + 0.5f - Mathf.Cos(x) * r * 1.3f, 0.3f);
                    break;
                }
                default: pos = new Vector3(c.x, h, c.z); break;    // corona
            }
        }
    }
}
