using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Y es arriba y la ventana expulsa hacia +X.
    // E: modo (arco|doble|fuente|rueda|abanico|rasante|globo|caida|atras|cruz), vainas, rafagas, rebote, humo, eslabones.
    [FamiliaMil("casquillos", "Bocas de fuego")]
    public sealed class Familia_Casquillos : FamiliaFx
    {
        public override string Uso => "Vainas expulsadas por un arma automatica (normal = arriba)";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            string modo = p.S("modo", "arco"), color = p.S("color", "laton");
            int vainas = p.N("vainas", 20), rafagas = Mathf.Max(1, p.N("rafagas", 1));
            float v = p.F("vel", 3f), alto = p.F("alto", 1.2f), dur = p.F("ritmo", 0.6f);

            var c = Paso(TipoDePaso.Chorro, "Esquirla", color, vainas);
            c.Patron = modo; c.Alto = alto; c.Velocidad = v; c.Abanico = p.F("abanico", 0.12f); c.Tamano = 0.15f; c.Vida = 1f;
            c.Duracion = dur; c.Pulsos = rafagas > 1 ? rafagas : 1;
            if (modo == "caida") c.Tamano = 0.28f;
            pasos.Add(c);
            var brillo = Paso(TipoDePaso.Chorro, "Rombo", "oro", vainas / 2);
            brillo.Patron = modo; brillo.Alto = alto; brillo.Velocidad = v * 0.95f; brillo.Abanico = c.Abanico; brillo.Tamano = 0.11f; brillo.Vida = 0.6f;
            brillo.Gravedad = 1.2f; brillo.Duracion = dur; brillo.Pulsos = c.Pulsos;
            pasos.Add(brillo);
            if (p.N("rebote") > 0)
            {
                for (int k = 1; k <= p.N("rebote"); k++)
                {
                    var r = Paso(TipoDePaso.Chorro, "Esquirla", color, vainas / (k + 1));
                    r.Patron = "rebote_" + modo; r.Alto = alto; r.Velocidad = v; r.Abanico = 0.3f / k; r.Tamano = 0.14f; r.Vida = 0.45f;
                    r.Retardo = 0.55f + 0.32f * (k - 1); r.Duracion = dur; r.Pulsos = c.Pulsos;
                    pasos.Add(r);
                }
            }
            if (p.B("eslabones"))
            {
                var e = Paso(TipoDePaso.Chorro, "Cuadro", "metal", vainas);
                e.Patron = "atras"; e.Alto = alto; e.Velocidad = v * 0.5f; e.Abanico = 0.1f; e.Tamano = 0.11f; e.Vida = 0.7f; e.Gravedad = 0.6f;
                e.Duracion = dur; e.Pulsos = c.Pulsos;
                pasos.Add(e);
            }
            if (p.B("humo"))
            {
                var h = Paso(TipoDePaso.Chorro, "Humo", "humoclaro", 14);
                h.Patron = "boca"; h.Alto = alto; h.Velocidad = 0.6f; h.Abanico = 0.4f; h.Tamano = 0.22f; h.Vida = 0.9f; h.Duracion = dur;
                pasos.Add(h);
            }
            pasos.Add(Sonido("casquillo", 0.4f));
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            float v = p.Velocidad * azar.Entre(0.85f, 1.15f), u = i / (float)Mathf.Max(1, n);
            var ruido = azar.EnEsfera() * p.Abanico;
            pos = new Vector3(0f, p.Alto, 0f);
            var patron = p.Patron;
            if (patron == "boca") { vel = (new Vector3(0.3f, 1f, 0f) + ruido).normalized * v; return; }
            bool rebote = patron.StartsWith("rebote_");
            if (rebote) patron = patron.Substring(7);
            Vector3 d;
            switch (patron)
            {
                case "doble": d = new Vector3((i & 1) == 0 ? 1f : -1f, 0.9f, 0f); break;
                case "fuente": d = new Vector3(0.12f, 1.7f, 0f) + Plano(i * Aureo) * 0.3f; break;
                case "rueda": d = Plano(u * Tau) + new Vector3(0f, 0.6f, 0f); break;
                case "abanico": d = Plano((u - 0.5f) * Mathf.PI) + new Vector3(0f, 0.3f + 1.2f * (i % 3) * 0.5f, 0f); break;
                case "rasante": d = new Vector3(1.6f, 0.1f, azar.Entre(-0.2f, 0.2f)); break;
                case "globo": d = new Vector3(0.45f, 1.4f, 0f); v *= 1.35f; break;
                case "caida": d = new Vector3(0.18f, -0.4f, 0f); pos.x = azar.Entre(-0.45f, 0.45f); v *= 0.4f; break;
                case "atras": d = new Vector3(0.4f, 0.7f, -1f); break;
                case "cruz": d = Plano((i % 4) * Tau / 4f) + new Vector3(0f, 0.8f, 0f); break;
                default: d = new Vector3(1f, 0.8f, 0f); break;
            }
            vel = (d.normalized + ruido) * v;
            if (rebote)
            {
                // nace donde cayo (suelo) y salta corto hacia el mismo lado
                const float T = 0.55f;
                pos = new Vector3(vel.x * T, 0f, vel.z * T);
                vel = new Vector3(vel.x * 0.35f, 2f + azar.U(), vel.z * 0.35f);
            }
        }
    }
}
