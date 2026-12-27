using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Pegotes balisticos y manchas. E: modo (coreografia), pegotes, gotas, manchas. La mancha copia la figura del salpicon.
    [FamiliaMil("salpicadura_barro", "Agua, barro, nieve y clima")]
    public sealed class Familia_SalpicaduraBarro : FamiliaFx
    {
        public override string Uso => "Salpicadura de barro: pisada, rueda, impacto en terreno blando";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            var modo = p.S("modo", "corona");
            float r = p.F("radio", 1f), v = p.F("vel", 4f), vida = p.F("vida", 0.9f), dur = p.F("dur", 0f);
            string color = p.S("color", "barro");

            var pegotes = Paso(TipoDePaso.Chorro, "Barro", color, p.N("pegotes", 30) * 2);
            pegotes.Forma = modo; pegotes.Radio = r; pegotes.Velocidad = v; pegotes.Tamano = 0.27f * r; pegotes.Vida = vida * 1.2f;
            pegotes.Duracion = dur; pegotes.Pulsos = p.N("pulsos", 1);
            pasos.Add(pegotes);

            var gotas = Paso(TipoDePaso.Chorro, "Gota", color, p.N("gotas", 24) * 2);
            gotas.Forma = modo; gotas.Radio = r; gotas.Velocidad = v * 1.35f; gotas.Tamano = 0.13f * r; gotas.Vida = vida;
            gotas.Duracion = dur; gotas.Pulsos = p.N("pulsos", 1);
            pasos.Add(gotas);

            var manchas = Sello("charco", color, r * p.F("mancha", 0.7f) * 1.15f, vida, p.N("manchas", 1));
            manchas.Patron = "m_" + modo; manchas.Radio = r; manchas.Retardo = p.F("cae", 0.18f);
            pasos.Add(manchas);
        }

        protected override Vector3 EnPatron(PasoFx p, string patron, int i, int n, ref AzarFx azar, out Vector3 fuera)
        {
            if (!patron.StartsWith("m_")) return base.EnPatron(p, patron, i, n, ref azar, out fuera);
            fuera = new Vector3(1f, 0f, 0f);
            float u = n <= 1 ? 0f : i / (n - 1f);
            switch (patron.Substring(2))
            {
                case "direccional": return new Vector3(0.5f + 2.2f * u, 0f, (i % 2 == 0 ? 0.12f : -0.12f) * u);
                case "rueda": return new Vector3(-0.4f - 2f * u, 0f, 0f);
                case "rasante": return Plano((u - 0.5f) * 1.6f) * (1.6f + 0.5f * (i % 2));
                case "rosario": return new Vector3(u * 4f - 2f, 0f, i % 2 == 0 ? 0.25f : -0.25f);
                case "pisada": return new Vector3(u * 0.9f - 0.45f, 0f, i % 2 == 0 ? 0.3f : -0.3f);
                case "estrella": return Plano(i * Tau / n) * 1.5f;
                case "lluvia": return Plano(i * Aureo) * (1.6f * Mathf.Sqrt((i + 0.5f) / n));
                default: return Plano(i * Tau / Mathf.Max(1, n)) * 1.1f;
            }
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            float u = i / (float)Mathf.Max(1, n), r = p.Radio, v = p.Velocidad * azar.Entre(0.75f, 1.1f);
            var ruido = azar.EnEsfera();
            pos = ruido * (0.08f * r); pos.y = 0.05f;
            switch (p.Forma)
            {
                case "corona": vel = (Plano(i * Aureo) * 0.75f + new Vector3(0f, 0.9f, 0f) + ruido * 0.12f) * v; pos += Plano(i * Aureo) * (0.4f * r); break;
                case "direccional": vel = new Vector3(azar.Entre(0.6f, 1.1f), azar.Entre(0.3f, 0.85f), azar.Entre(-0.2f, 0.2f)) * v; break;
                case "columna": vel = new Vector3(ruido.x * 0.14f, azar.Entre(0.7f, 1.6f), ruido.z * 0.14f) * v; break;
                case "rueda":
                {
                    float a = azar.Entre(0.1f, 0.42f) * Mathf.PI;
                    vel = new Vector3(-Mathf.Cos(a), Mathf.Sin(a) * 1.25f, ruido.z * 0.06f) * (v * 1.2f);
                    pos = new Vector3(0f, 0.2f * r, ruido.z * 0.1f);
                    break;
                }
                case "doble":
                    if (i % 3 != 0) { vel = (Plano(i * Aureo) * 1.2f + new Vector3(0f, 0.3f, 0f)) * v; }
                    else { vel = new Vector3(ruido.x * 0.25f, 1.7f, ruido.z * 0.25f) * v; }
                    break;
                case "rasante":
                {
                    var d = Plano(azar.Entre(-0.7f, 0.7f));
                    vel = (d * 1.4f + new Vector3(0f, azar.Entre(0.1f, 0.3f), 0f)) * v; pos = d * (0.2f * r);
                    break;
                }
                case "rosario":
                    pos = new Vector3((u * 4f - 2f) * r, 0.05f, (((int)(u * 5f)) % 2 == 0 ? 0.25f : -0.25f) * r);
                    vel = new Vector3(ruido.x * 0.35f, azar.Entre(0.5f, 1f), ruido.z * 0.35f) * v;
                    break;
                case "pisada":
                {
                    float lado = i % 2 == 0 ? 1f : -1f;
                    pos = new Vector3(azar.Entre(-0.6f, 0.6f) * r, 0.05f, lado * 0.3f * r);
                    vel = new Vector3(ruido.x * 0.2f, azar.Entre(0.2f, 0.5f), lado * azar.Entre(0.5f, 1f)) * v;
                    break;
                }
                case "estrella":
                {
                    var d = Plano((i % 5) * Tau / 5f);
                    float f = 0.3f + 0.9f * ((i / 5) % 6) / 5f;
                    vel = (d * f + new Vector3(0f, f * 0.7f, 0f)) * v; pos = d * (0.15f * r);
                    break;
                }
                default:    // lluvia: pegotes que caen repartidos
                    pos = Plano(i * Aureo) * (1.6f * r * Mathf.Sqrt(u)) + new Vector3(0f, azar.Entre(1.6f, 2.8f) * r, 0f);
                    vel = new Vector3(0.25f, -0.8f, 0f) * v;
                    break;
            }
        }
    }
}
