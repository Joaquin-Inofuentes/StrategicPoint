using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Pared rasante que avanza. E: modo (forma del frente), nubes, granos, lenguas (cintas rasantes).
    [FamiliaMil("tormenta_arena", "Agua, barro, nieve y clima")]
    public sealed class Familia_TormentaArena : FamiliaFx
    {
        public override string Uso => "Tormenta de arena: frente de clima o habilidad de zona en desierto";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            var modo = p.S("modo", "muro");
            float r = p.F("radio", 3f), v = p.F("vel", 3f), vida = p.F("vida", 1.6f), dur = p.F("dur", 0.5f);
            string color = p.S("color", "arena");

            var nube = Paso(TipoDePaso.Chorro, "Polvo", color, p.N("nubes", 80));
            nube.Forma = modo; nube.Radio = r; nube.Velocidad = v; nube.Tamano = r * 0.18f; nube.Vida = vida; nube.Duracion = dur;
            nube.Pulsos = p.N("pulsos", 1); nube.Gravedad = -0.05f;
            pasos.Add(nube);

            var granos = Paso(TipoDePaso.Chorro, "Raya", color, p.N("granos", 60));
            granos.Forma = modo; granos.Radio = r; granos.Velocidad = v * 1.5f; granos.Tamano = 0.05f; granos.Vida = vida * 0.6f;
            granos.Duracion = dur; granos.Pulsos = nube.Pulsos;
            pasos.Add(granos);

            if (p.N("lenguas") > 0)
            {
                var c = Cinta("a_" + modo, color, r, vida * 0.8f, p.N("lenguas"));
                c.Tamano = 0.1f; c.Duracion = dur;
                pasos.Add(c);
            }
        }

        protected override Vector3 Camino(PasoFx p, int copia, float t)
        {
            float r = p.Radio, z = (copia - (p.Cuenta - 1) * 0.5f) * 0.5f * r;
            return new Vector3((t * 2.4f - 1.2f) * r, (0.08f + 0.07f * Mathf.Sin(t * Tau * 2f + copia)) * r, z + 0.12f * r * Mathf.Sin(t * Tau + copia * 2f));
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            float u = (i + 0.5f) / n, r = p.Radio, v = p.Velocidad * azar.Entre(0.85f, 1.15f);
            var ruido = azar.EnEsfera();
            float h = azar.U(), a = azar.Entre(-1f, 1f);
            vel = new Vector3(v, ruido.y * 0.15f, ruido.z * 0.2f);
            switch (p.Forma)
            {
                case "muro": pos = new Vector3(-r, h * 0.8f * r, a * 1.2f * r); break;
                case "curvo":
                {
                    var d = Plano(a * 1.5f);
                    pos = d * r + new Vector3(-0.6f * r, h * 0.5f * r, 0f);
                    vel = d * v;
                    break;
                }
                case "cuna": pos = new Vector3((0.3f - Mathf.Abs(a) * 1.8f) * r, h * 0.45f * r * (1.4f - Mathf.Abs(a)), a * 1.3f * r); break;
                case "olas":
                {
                    int s = Mathf.Min(2, (int)(u * 3f));
                    pos = new Vector3((-1.8f + 1.3f * s) * r, h * (0.25f + 0.25f * s) * r, a * 0.9f * r);
                    vel.x = v * 0.5f;
                    break;
                }
                case "cresta":
                    pos = new Vector3(-r + h * h * 0.9f * r, h * 1.8f * r, a * 0.8f * r);
                    vel = new Vector3(v * (0.3f + 1.6f * h), h > 0.7f ? -v * 0.6f : v * 0.2f, ruido.z * 0.2f);
                    break;
                case "gemelos":
                {
                    float lado = i % 2 == 0 ? 1f : -1f;
                    var d = Plano(i * Aureo);
                    pos = new Vector3(0f, h * 1.6f * r, lado * r) + d * (r * (0.15f + 0.4f * h));
                    vel = new Vector3(-d.z, 0.15f, d.x) * (v * 0.5f * lado) + new Vector3(v * 0.35f, 0f, 0f);
                    break;
                }
                case "lengua":
                    pos = new Vector3((-2.5f + h * 1.5f) * r, Mathf.Abs(ruido.y) * 0.15f * r, a * 0.22f * r * (0.3f + h));
                    vel = new Vector3(v * (1f + h), 0.1f, ruido.z * 0.1f);
                    break;
                case "haboob":
                {
                    var d = Plano(azar.U() * Tau);
                    float el = h * 1.5707963f;
                    pos = d * (Mathf.Cos(el) * 1.1f * r) + new Vector3(-0.8f * r, Mathf.Sin(el) * 1.1f * r, 0f);
                    vel = new Vector3(v * 0.7f, 0f, 0f) + d * (v * 0.15f);
                    break;
                }
                case "tenaza":
                {
                    float lado = i % 2 == 0 ? 1f : -1f;
                    pos = new Vector3(a * 1.1f * r, h * 0.55f * r, lado * 1.5f * r);
                    vel = new Vector3(ruido.x * 0.2f, ruido.y * 0.1f, -lado) * (v * 0.7f);
                    break;
                }
                default:    // anillo que se expande
                {
                    var d = Plano(i * Aureo);
                    pos = d * (0.6f * r) + new Vector3(0f, h * 0.35f * r, 0f);
                    vel = d * v;
                    break;
                }
            }
        }
    }
}
