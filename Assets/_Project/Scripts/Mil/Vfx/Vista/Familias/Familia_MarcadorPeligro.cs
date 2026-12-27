using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Aviso en el suelo que parpadea. E: figura, pulsos, lados, copias, poste, sello, malla, extra.
    [FamiliaMil("marcador_peligro", "Avisos y marcadores")]
    public sealed class Familia_MarcadorPeligro : FamiliaFx
    {
        public override string Uso => "Aviso parpadeante de zona peligrosa: artilleria entrante, minas, area de impacto";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float r = p.F("radio", 2f), dur = p.F("dur", 1.8f);
            string color = p.S("color", "rojo"), figura = p.S("figura", "cruz");
            int pulsos = p.N("pulsos", 4);

            var borde = Paso(TipoDePaso.Chorro, p.S("capa", "Brillo"), color, p.N("puntos", 40) * pulsos);
            borde.Patron = figura; borde.Lados = p.N("lados", 4); borde.Radio = r; borde.Alto = p.F("alto", 0.05f);
            borde.Velocidad = 0f; borde.Tamano = p.F("grano", 0.32f); borde.Vida = dur / pulsos * 1.05f; borde.Duracion = dur; borde.Pulsos = pulsos;
            borde.Giro = p.F("giro"); borde.Subida = p.F("subida"); borde.Abanico = p.F("abanico", 0.3f); borde.Forma = p.S("salida", "");
            if (borde.Cuenta > 330) borde.Cuenta = 330;
            pasos.Add(borde);

            int sellos = p.N("sellos");
            if (sellos > 0)
                for (int k = 0; k < pulsos; k++)
                {
                    var s = Sello(p.S("sello", "cruz_suelo"), color, p.F("tamSello", r), dur / pulsos * 0.9f, sellos);
                    s.Retardo = dur * k / pulsos; s.Radio = p.F("selloEn", 1f) * r; s.Giro = p.F("selloGiro");
                    pasos.Add(s);
                }

            for (int i = 0; i < p.N("aros"); i++)
            {
                var a = Fig("Anillo", color, r * (1f - i * 0.28f), 0.45f);
                a.Retardo = i * p.F("desfase", 0.2f); a.Velocidad = p.F("converge") > 0f ? -1f : 1f;
                pasos.Add(a);
            }
            if (p.N("sectores") > 0)
            {
                var s = Fig("Sector", color, r * 1.1f, dur * 0.8f, p.N("sectores"));
                s.Abanico = p.F("apertura", 0.4f); s.Giro = p.F("giro");
                pasos.Add(s);
            }
            if (p.N("postes") > 0)
            {
                var m = Malla(p.S("malla", "columna"), color, r, dur * 0.85f, p.N("postes"));
                m.Patron = p.N("postes") > 1 ? "aro" : ""; m.Tamano = p.F("grosor", 0.12f); m.Alto = p.F("altoPoste", 1.5f); m.Giro = p.F("giro");
                if (p.N("postes") == 1) m.Radio = p.F("ancho", 1f);
                m.Subida = p.F("sube");
                pasos.Add(m);
            }
            if (p.N("baliza") > 0)
            {
                var c = Cinta("vertical", color, r * p.F("balizaEn", 1f), dur * 0.5f, p.N("baliza"));
                c.Alto = p.F("altoBaliza", 4f); c.Tamano = 0.12f; c.Duracion = 0.3f; c.Giro = p.F("giro");
                pasos.Add(c);
            }
            pasos.Add(Luz(color, r * 2.5f, 0.4f));
            pasos.Add(Sonido("alarma"));
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            // Cada pulso redibuja la figura completa: se indexa dentro del pulso.
            int porPulso = Mathf.Max(1, n / Mathf.Max(1, p.Pulsos)), j = i % porPulso, pulso = i / porPulso;
            float u = j / (float)porPulso;
            float r = p.Radio;
            if (p.Patron == "exclamacion")
            {
                // barra vertical y punto, de pie sobre el centro
                float h = u < 0.75f ? 0.4f + u / 0.75f * 0.9f : 0.08f;
                pos = new Vector3((j % 2 == 0 ? -0.06f : 0.06f) * r, h * r * 1.4f, 0f);
            }
            else if (p.Patron == "cinta")
            {
                // dos vallas paralelas
                float x = (j / 2) / (float)Mathf.Max(1, porPulso / 2 - 1) * 2f - 1f;
                pos = new Vector3(x * r, p.Alto, (j % 2 == 0 ? -0.35f : 0.35f) * r);
            }
            else if (p.Patron == "galones")
            {
                // hileras en V que avanzan una por pulso
                float x = u * 2f - 1f;
                pos = new Vector3(x * r * 0.7f, p.Alto, ((pulso % 3) - 1) * r * 0.7f - Mathf.Abs(x) * r * 0.6f);
            }
            else if (p.Patron == "barrido")
            {
                // radio que gira: cada pulso ocupa otro angulo
                pos = Plano((pulso / (float)p.Pulsos + p.Giro) * Tau) * (r * u) + new Vector3(0f, p.Alto, 0f);
            }
            else
            {
                var q = EnPatron(p, p.Patron, j, porPulso, ref azar, out _);
                pos = q * r;
                pos.y += p.Alto;
                if (p.Forma == "crece") { float k = 0.4f + 0.6f * (pulso + 1f) / p.Pulsos; pos.x *= k; pos.z *= k; }
            }
            vel = Vector3.zero;
        }
    }
}
