using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Carga hueca: todo sale hacia un lado. E: modo (disposicion de los haces), chorro, metralla.
    // En los haces: Giro = rumbo (vueltas), Alto = elevacion (rad), Abanico = semiapertura (rad), Forma = seccion.
    [FamiliaMil("explosion_direccional", "Explosiones")]
    public sealed class Familia_ExplosionDireccional : FamiliaExplosiva
    {
        public override string Uso => "Carga hueca, mina direccional o brecha en un muro";

        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        static Vector3 Eje(float rumbo, float elev) => Plano(rumbo * Tau) * Mathf.Cos(elev) + V(0f, Mathf.Sin(elev), 0f);

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            if (string.IsNullOrEmpty(p.Forma)) { base.Repartir(p, i, n, ref azar, out pos, out vel); return; }
            if (p.Forma == "aro_x")    // aro perpendicular al eje del chorro (+X) que se abre
            {
                float g = i * Tau / n;
                var radial = V(0f, Mathf.Sin(g), Mathf.Cos(g));
                pos = radial * p.Radio; vel = radial * p.Velocidad;
                return;
            }
            float rumbo = p.Giro, elev = p.Alto, a = azar.U() * Tau, s = Mathf.Sqrt(azar.U());
            float dr, de;
            switch (p.Forma)
            {
                case "plano": dr = azar.Entre(-1f, 1f) * p.Abanico; de = azar.Entre(-0.04f, 0.04f); break;
                case "vertical": dr = azar.Entre(-0.04f, 0.04f); de = azar.Entre(-1f, 1f) * p.Abanico; break;
                case "hueco": dr = Mathf.Cos(a) * p.Abanico; de = Mathf.Sin(a) * p.Abanico; break;
                default: dr = Mathf.Cos(a) * s * p.Abanico; de = Mathf.Sin(a) * s * p.Abanico; break;    // cono
            }
            var dir = Eje(rumbo + dr / Tau, elev + de);
            pos = dir * (p.Radio * azar.U());
            vel = dir * (p.Velocidad * azar.Entre(0.45f, 1.15f));
        }

        static PasoFx Haz(string seccion, string capa, string color, int cuenta, float vel, float apertura, float tam, float vida, float rumbo = 0f, float elev = 0.15f, float t = 0f)
        {
            // La llama y la metralla tienen que seguir a la vista cuando el humo ya se abrio.
            if (capa == "Fuego") vida *= 1.6f;
            else if (capa == "Raya" || capa == "Chispa") { vida *= 1.6f; tam *= 1.7f; }
            else if (capa == "Humo") vida *= 0.85f;
            var q = Nube(TipoDePaso.Chorro, capa, color, cuenta, 0.2f, vel, tam, vida, t);
            q.Forma = seccion; q.Abanico = apertura; q.Giro = rumbo; q.Alto = elev; q.Arrastre = 0.3f;
            return q;
        }

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            var modo = p.S("modo", "dardo");
            float v = p.F("vel", 10f), ap = p.F("apertura", 0.4f);
            int n = p.N("chorro", 100), m = p.N("metralla", 60);
            switch (modo)
            {
                case "dardo":
                    pasos.Add(Haz("cono", "Fuego", "fuego", n, v, ap * 0.35f, 0.45f, 0.55f));
                    pasos.Add(Haz("cono", "Raya", "fuegoclaro", m, v * 2f, ap * 0.15f, 0.09f, 0.45f));
                    pasos.Add(Haz("hueco", "Humo", "humo", 40, v * 0.2f, 1.2f, 0.5f, 1.2f, 0.5f));
                    break;
                case "cono_ancho":
                    pasos.Add(Haz("cono", "Fuego", "fuego", n, v * 0.7f, ap * 2f, 0.55f, 0.6f, 0f, 0.6f));
                    pasos.Add(Haz("cono", "Humo", "humo", 60, v * 0.35f, ap * 1.6f, 0.7f, 1.3f, 0f, 0.6f, 0.08f));
                    pasos.Add(Haz("cono", "Esquirla", "metal", m, v, ap * 2f, 0.12f, 1f, 0f, 0.6f));
                    break;
                case "claymore":
                    pasos.Add(Haz("plano", "Raya", "chispa", n + m, v * 1.6f, ap * 2.5f, 0.09f, 0.5f, 0f, 0.05f));
                    pasos.Add(Haz("plano", "Polvo", "polvo", 80, v * 0.45f, ap * 2.5f, 0.45f, 1f, 0f, 0.02f, 0.05f));
                    var sec = Fig("Sector", "fuegoclaro", p.F("largo", 4f), 0.8f);
                    sec.Abanico = 1f;
                    pasos.Add(sec);
                    break;
                case "opuestos":
                    for (int s = 0; s < 2; s++)
                    {
                        pasos.Add(Haz("cono", "Fuego", "fuego", n / 2, v * 0.8f, ap * 0.6f, 0.45f, 0.6f, s * 0.5f));
                        pasos.Add(Haz("cono", "Chispa", "chispa", m / 2, v * 1.4f, ap * 0.5f, 0.08f, 0.6f, s * 0.5f, 0.2f));
                    }
                    pasos.Add(Nube(TipoDePaso.Chorro, "Humo", "humo", 30, 0.3f, 2f, 0.55f, 1.3f, 0.1f));
                    break;
                case "tridente":
                    for (int s = -1; s <= 1; s++)
                    {
                        float t = (s + 1) * p.F("intervalo", 0.05f);
                        pasos.Add(Haz("cono", "Fuego", "fuego", n / 3, v, ap * 0.2f, 0.4f, 0.55f, s * 0.14f, 0.15f, t));
                        var cin = Cinta("radial", "fuegoclaro", p.F("largo", 4.5f), 0.4f);
                        cin.Giro = s * 0.14f; cin.Alto = 0.3f; cin.Duracion = 0.15f; cin.Retardo = t; cin.Tamano = 0.12f;
                        pasos.Add(cin);
                    }
                    pasos.Add(Haz("plano", "Chispa", "brasa", m, v, 1.1f, 0.07f, 0.6f));
                    break;
                case "barrido":
                    for (int i = 0; i < 5; i++)
                    {
                        float rumbo = (i - 2) * 0.11f;
                        pasos.Add(Haz("cono", "Fuego", "fuego", n / 4, v * (0.55f + i * 0.2f), ap * 0.25f, 0.45f, 0.7f, rumbo, 0.12f, i * 0.11f));
                        pasos.Add(Haz("cono", "Humo", "humo", 10, v * 0.25f, ap * 0.3f, 0.5f, 1.1f, rumbo, 0.2f, i * 0.11f + 0.05f));
                    }
                    pasos.Add(Haz("cono", "Esquirla", "metal", m, v * 0.8f, 0.8f, 0.1f, 1f));
                    break;
                case "abanico_vertical":
                    pasos.Add(Haz("vertical", "Fuego", "fuego", n, v * 0.75f, ap * 2f, 0.4f, 0.65f, 0f, 0.8f));
                    pasos.Add(Haz("vertical", "Raya", "chispa", m, v * 1.5f, ap * 2.2f, 0.08f, 0.5f, 0f, 0.8f));
                    var muro = Cinta("vertical", "fuegoclaro", 0.1f, 0.3f);
                    muro.Alto = 2.5f; muro.Tamano = 0.2f;
                    pasos.Add(muro);
                    break;
                case "penetrante":
                {
                    float largo = p.F("largo", 5f);
                    pasos.Add(Haz("cono", "Raya", "blanco", m, v * 2.5f, 0.05f, 0.1f, 0.3f, 0f, 0f));
                    for (int i = 0; i < 4; i++)
                    {
                        float x = largo * (i + 0.5f) / 4f, t = i * 0.08f;
                        var aro = Nube(TipoDePaso.Corona, "Humo", "humoclaro", 20, 0.15f + i * 0.12f, 0.8f + i * 0.5f, 0.25f, 0.9f, t);
                        aro.Forma = "aro_x";
                        pasos.Add(En(aro, V(x, 0.6f, 0f)));
                    }
                    pasos.Add(En(Haz("cono", "Fuego", "fuego", n, v * 0.7f, ap * 1.5f, 0.4f, 0.55f, 0f, 0.1f, 0.3f), V(largo, 0.6f, 0f)));
                    var raya = Cinta("radial", "fuegoclaro", largo, 0.5f);
                    raya.Alto = 0.6f; raya.Duracion = 0.3f; raya.Tamano = 0.1f;
                    pasos.Add(raya);
                    break;
                }
                case "embudo_hueco":
                    pasos.Add(Haz("hueco", "Fuego", "fuego", n, v * 0.8f, ap, 0.3f, 0.7f, 0f, 0.35f));
                    pasos.Add(Haz("hueco", "Chispa", "chispa", m, v * 1.3f, ap * 1.7f, 0.08f, 0.6f, 0f, 0.35f, 0.08f));
                    break;
                case "brecha":
                    var disco = Sello("crater", "hollin", 2.5f, 2f);
                    pasos.Add(disco);
                    pasos.Add(Haz("cono", "Polvo", "polvo", n, v * 0.45f, ap * 1.8f, 0.6f, 1.3f, 0f, 0.3f));
                    var cascote = Haz("cono", "Esquirla", "piedra", m + 40, v * 0.8f, ap * 1.2f, 0.2f, 1.4f, 0f, 0.5f);
                    cascote.Arrastre = 0f;
                    pasos.Add(cascote);
                    pasos.Add(Haz("cono", "Fuego", "fuego", 40, v * 0.5f, ap, 0.45f, 0.4f, 0.5f, 0.3f));
                    for (int i = 1; i <= 3; i++) pasos.Add(En(Tras(Sello("quemadura", "hollin", 0.8f + i * 0.5f, 2f), i * 0.07f), V(i * 1.3f, 0f, 0f)));
                    break;
            }
            pasos.Add(Luz("fuego", 6f, 0.25f));
            pasos.Add(Sonido("explosion"));
        }
    }
}
