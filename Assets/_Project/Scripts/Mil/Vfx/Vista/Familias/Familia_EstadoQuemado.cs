using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    [FamiliaMil("estado_quemado", "Estados sobre unidades")]
    public sealed class Familia_EstadoQuemado : FamiliaFx
    {
        public override string Uso => "Unidad en llamas: fuego que se pega al cuerpo mientras dura el dano";
        public override bool Sigue => true;


        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            float u = (i + 0.5f) / n, h = p.Alto;
            vel = new Vector3(0f, p.Velocidad * azar.Entre(0.7f, 1.2f), 0f);
            var j = azar.EnEsfera();
            switch (p.Patron)
            {
                case "cuerpo": pos = Plano(i * Aureo) * p.Radio + new Vector3(0f, h * azar.U(), 0f); break;
                case "hombros": pos = new Vector3((i % 2 == 0 ? 1f : -1f) * (p.Radio * 1.2f) + j.x * 0.12f, h * 0.75f + j.y * 0.1f, j.z * 0.12f); break;
                case "trepa": pos = Plano(u * Tau * 3f + (i % 2) * Mathf.PI) * p.Radio + new Vector3(0f, h * u, 0f); vel *= 0.3f; break;
                case "pies": { var d = Plano(u * Tau); pos = d * (p.Radio * 1.8f); vel += d * -0.5f; break; }
                case "antorcha": pos = new Vector3(j.x * 0.18f, h + j.y * 0.1f, j.z * 0.18f); vel.y *= 1.6f; break;
                case "brazos": { float s = i % 2 == 0 ? 1f : -1f, t = azar.U(); pos = new Vector3(s * (0.3f + t * 0.9f), h * 0.75f - t * 0.6f, 0f) + j * 0.1f; break; }
                case "espalda": { float t = azar.U(); pos = new Vector3(j.x * 0.2f, h * 0.5f + j.y * 0.4f, -p.Radio - t * 0.2f); vel += new Vector3(0f, -0.3f, -1.4f); break; }
                case "focos": { int k = i % 5; pos = Plano(k * Aureo) * p.Radio + new Vector3(0f, h * (0.15f + 0.19f * ((k * 3) % 5)), 0f) + j * 0.08f; vel *= 0.5f; break; }
                case "aros": pos = Plano(i * Aureo) * (p.Radio * 1.6f) + new Vector3(0f, h * (i % 3) * 0.5f, 0f); vel *= 0.15f; break;
                case "estallido": { var d = Plano(i * Aureo); pos = d * p.Radio + new Vector3(0f, h * u, 0f); vel = d * p.Velocidad * 1.3f + new Vector3(0f, 0.4f, 0f); break; }
                default: base.Repartir(p, i, n, ref azar, out pos, out vel); break;
            }
        }

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float alto = p.F("alto", 1.8f), r = p.F("radio", 0.35f), dur = p.F("dur", 2f);
            string c = p.S("color", "fuego"), forma = p.S("forma", "cuerpo");
            var llamas = Paso(TipoDePaso.Chorro, "Fuego", c, p.N("llamas", 110));
            llamas.Patron = forma; llamas.Radio = r; llamas.Alto = alto; llamas.Velocidad = 0.9f; llamas.Tamano = forma == "espalda" ? 0.36f : 0.24f; llamas.Vida = 0.55f;
            llamas.Duracion = dur; llamas.Pulsos = p.N("pulsos", 1);
            pasos.Add(llamas);
            var chispas = Paso(TipoDePaso.Chorro, "Chispa", "chispa", 36);
            chispas.Patron = forma; chispas.Radio = r; chispas.Alto = alto; chispas.Velocidad = 1.6f; chispas.Tamano = 0.06f; chispas.Vida = 0.6f;
            chispas.Duracion = dur; chispas.Gravedad = -0.8f;
            pasos.Add(chispas);
            if (p.N("humo") > 0)
            {
                var h = Paso(TipoDePaso.Chorro, "Humo", "hollin", p.N("humo"));
                h.Patron = "antorcha"; h.Alto = alto; h.Velocidad = 0.6f; h.Tamano = 0.25f; h.Vida = 1f; h.Duracion = dur;
                pasos.Add(h);
            }
            for (int i = 0; i < p.N("lenguas"); i++)
            {
                var t = Cinta("helice", c, r * 1.3f, 0.8f, 1);
                t.Alto = alto; t.Lados = 2; t.Giro = i / (float)p.N("lenguas"); t.Retardo = i * 0.3f; t.Duracion = 0.6f; t.Tamano = 0.1f;
                pasos.Add(t);
            }
            if (p.N("brasero") == 1) pasos.Add(Sello("quemadura", "brasa", r * 4f, dur));
            pasos.Add(Luz(c, 2.5f, dur * 0.6f));
        }
    }
}
