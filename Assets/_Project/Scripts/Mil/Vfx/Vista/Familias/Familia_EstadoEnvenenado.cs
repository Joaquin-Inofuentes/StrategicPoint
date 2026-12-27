using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    [FamiliaMil("estado_envenenado", "Estados sobre unidades")]
    public sealed class Familia_EstadoEnvenenado : FamiliaFx
    {
        public override string Uso => "Unidad envenenada: burbujas toxicas que suben en un patron reconocible";
        public override bool Sigue => true;


        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            float u = (i + 0.5f) / n, h = p.Alto, r = p.Radio;
            var j = azar.EnEsfera();
            vel = new Vector3(0f, p.Velocidad * azar.Entre(0.85f, 1.15f), 0f);
            switch (p.Patron)
            {
                case "helice1": pos = Plano(u * Tau * 2.5f) * r + new Vector3(0f, h * u, 0f); vel *= 0.15f; break;
                case "helice2": pos = Plano(u * Tau * 1.2f + (i % 2) * Mathf.PI) * (r * 1.7f) + new Vector3(0f, h * u, 0f); vel *= 0.1f; break;
                case "chimenea": pos = new Vector3(j.x * r, h * (0.3f + 0.8f * u), j.z * r); vel.y *= 1.4f; break;
                case "tres": { int k = i % 3; pos = Plano(k * Tau / 3f + 0.3f) * (r * 2.2f) + j * 0.07f; vel.y *= 0.6f + k * 0.7f; break; }
                case "anillos": pos = Plano(i * Aureo) * (r * 1.6f) + new Vector3(0f, 0.1f, 0f); vel.y = p.Velocidad * 1.3f; break;
                case "nube": pos = new Vector3(j.x * r * 2f, h + j.y * 0.3f, j.z * r * 2f); vel = j * 0.15f; break;
                case "copa": { var d = Plano(i * Aureo); pos = d * 0.1f; vel = d * p.Velocidad * 0.9f + new Vector3(0f, p.Velocidad * 1.3f, 0f); break; }
                case "serpenteo": pos = new Vector3(Mathf.Sin(u * Tau * 2f) * r * 2.5f, h * u, 0f) + j * 0.05f; vel *= 0.1f; break;
                case "charco": { var d = Plano(azar.U() * Tau); pos = d * (r * 3.5f * Mathf.Sqrt(azar.U())); vel.y *= 0.3f; break; }
                case "cinturon": { var d = Plano(u * Tau); pos = d * (r * 2.2f) + new Vector3(0f, h * 0.5f + Mathf.Sin(u * Tau * 3f) * 0.3f, 0f); vel = new Vector3(-d.z, 0.1f, d.x) * p.Velocidad; break; }
                default: base.Repartir(p, i, n, ref azar, out pos, out vel); break;
            }
        }

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float alto = p.F("alto", 1.8f), r = p.F("radio", 0.4f), dur = p.F("dur", 2f);
            string c = p.S("color", "toxico"), forma = p.S("forma", "helice1");
            var b = Paso(TipoDePaso.Chorro, "Burbuja", c, p.N("burbujas", 120));
            b.Patron = forma; b.Radio = r; b.Alto = alto; b.Velocidad = 0.8f; b.Tamano = 0.3f; b.Vida = 0.9f; b.Duracion = dur; b.Pulsos = p.N("pulsos", 1);
            pasos.Add(b);
            var brillo = Paso(TipoDePaso.Chorro, "Brillo", c, 30);
            brillo.Patron = forma; brillo.Radio = r; brillo.Alto = alto; brillo.Velocidad = 0.8f; brillo.Tamano = 0.17f; brillo.Vida = 0.6f; brillo.Duracion = dur;
            brillo.Pulsos = b.Pulsos;
            pasos.Add(brillo);
            if (p.N("charco") == 1) pasos.Add(Sello("charco", c, r * 4f, dur));
            for (int i = 0; i < p.N("vahos"); i++)
            {
                var v = Paso(TipoDePaso.Corona, "Niebla", "infeccion", 14);
                v.Radio = r; v.Velocidad = 0.4f; v.Abanico = 0.1f; v.Tamano = 0.28f; v.Vida = 0.9f; v.Retardo = i * dur * 0.4f;
                pasos.Add(v);
            }
        }
    }
}
