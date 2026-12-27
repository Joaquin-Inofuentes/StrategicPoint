using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Lanzadores de varios tubos. E: tubos(dos_h|dos_v|triangulo|cuatro|seis|seis_aro|siete|nueve), envoltura(zunchos|caja|tambor|placas),
    // carga(cohetes|tapas|vacio), agarre(doble|culata|asa|palas), apoyo(no|hombrera|bipode|tripode), mira(caja|tubo|aro|pantalla).
    [FamiliaMil("lanzacohetes_multiples", "pesadas")]
    public sealed class Familia_LanzacohetesMultiples : IFamiliaDePieza
    {
        public void Armar(FichaDePieza f, ConstructorDePieza c, int lod)
        {
            float largo = f.Num("largo", 0.8f), r = f.Num("calibre", 0.055f);
            var cuerpo = Mat.Acento; var osc = Mat.MetalOscuro;
            string disp = f.Texto("tubos", "cuatro");
            float d = r * 2.12f;
            Vector2[] pos;
            if (disp == "dos_h") pos = new[] { new Vector2(-0.5f, 0f), new Vector2(0.5f, 0f) };
            else if (disp == "dos_v") pos = new[] { new Vector2(0f, -0.5f), new Vector2(0f, 0.5f) };
            else if (disp == "triangulo") pos = new[] { new Vector2(-0.5f, -0.3f), new Vector2(0.5f, -0.3f), new Vector2(0f, 0.57f) };
            else if (disp == "cuatro") pos = new[] { new Vector2(-0.5f, -0.5f), new Vector2(0.5f, -0.5f), new Vector2(-0.5f, 0.5f), new Vector2(0.5f, 0.5f) };
            else if (disp == "seis") pos = new[] { new Vector2(-1f, -0.5f), new Vector2(0f, -0.5f), new Vector2(1f, -0.5f), new Vector2(-1f, 0.5f), new Vector2(0f, 0.5f), new Vector2(1f, 0.5f) };
            else if (disp == "nueve") pos = new[] { new Vector2(-1f, -1f), new Vector2(0f, -1f), new Vector2(1f, -1f), new Vector2(-1f, 0f), new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(-1f, 1f), new Vector2(0f, 1f), new Vector2(1f, 1f) };
            else
            {
                int n = 6; pos = new Vector2[disp == "siete" ? 7 : 6];
                for (int i = 0; i < n; i++) { float g = i * Mathf.PI * 2f / n; pos[i] = new Vector2(Mathf.Cos(g), Mathf.Sin(g)) * (disp == "siete" ? 1f : 1.2f); }
                if (disp == "siete") pos[6] = Vector2.zero;
            }
            float mx = 0f, my = 0f;
            for (int i = 0; i < pos.Length; i++) { pos[i] *= d; mx = Mathf.Max(mx, Mathf.Abs(pos[i].x) + r); my = Mathf.Max(my, Mathf.Abs(pos[i].y) + r); }
            float rmax = 0f; foreach (var p in pos) rmax = Mathf.Max(rmax, p.magnitude + r);
            float z0 = -largo * 0.45f, z1 = z0 + largo;
            string env = f.Texto("envoltura", "zunchos");
            var matTubo = env == "zunchos" || env == "placas" ? cuerpo : osc;
            string carga = f.Texto("carga", "cohetes");
            var cohetes = c.NuevoGrupo("Cohetes", new Vector3(0f, 0f, z1));
            int lados = pos.Length > 6 ? 8 : 10;
            foreach (var p in pos)
            {
                c.Tubo(matTubo, new Vector3(p.x, p.y, (z0 + z1) * 0.5f), r, r * 0.78f, largo, Eje.Z, lados);
                c.Tubo(osc, new Vector3(p.x, p.y, z1 - 0.015f), r * 1.05f, r * 0.78f, 0.035f, Eje.Z, lados);
                if (carga == "cohetes")
                    c.En(cohetes, () => c.Revolucion(Mat.Rojo, new Vector3(p.x, p.y, z1), Eje.Z, lados - 2, new Vector2(r * 0.74f, -0.05f), new Vector2(r * 0.74f, 0.035f), new Vector2(0f, 0.035f + r * 2.2f)));
                if (carga == "tapas") c.Cilindro(Mat.Amarillo, new Vector3(p.x, p.y, z1 + 0.012f), r * 0.9f, 0.025f, Eje.Z, lados);
                if (carga == "vacio") c.Cilindro(Mat.Negro, new Vector3(p.x, p.y, z1 - 0.06f), r * 0.80f, 0.01f, Eje.Z, 10);
            }
            float abajo = my, arriba = my, lado = mx;
            if (env == "zunchos")
            {
                foreach (var z in new[] { z0 + largo * 0.18f, z0 + largo * 0.75f })
                {
                    if (disp == "seis_aro" || disp == "siete") c.Tubo(osc, new Vector3(0f, 0f, z), rmax + 0.014f, rmax - 0.014f, 0.05f, Eje.Z, 18);
                    else c.Caja(osc, new Vector3(0f, 0f, z), new Vector3(Mathf.Max(0.04f, mx * 2f - r), Mathf.Max(0.04f, my * 2f - r), 0.05f), 0.014f);
                }
                if (disp == "seis_aro") c.Cilindro(osc, new Vector3(0f, 0f, (z0 + z1) * 0.5f), r * 0.8f, largo * 0.8f, Eje.Z, 10);
                if (disp == "seis_aro" || disp == "siete") { abajo = arriba = lado = rmax; }
            }
            else if (env == "caja")
            {
                c.Caja(cuerpo, new Vector3(0f, 0f, (z0 + z1) * 0.5f - 0.02f), new Vector3(mx * 2f + 0.03f, my * 2f + 0.03f, largo * 0.86f), r * 0.45f);
                c.Simetrico(s => c.Caja(osc, new Vector3(0f, 0f, (z0 + z1) * 0.5f + s * largo * 0.32f), new Vector3(mx * 2f + 0.055f, my * 2f + 0.055f, 0.04f), 0.012f));
                abajo = arriba = my + 0.02f; lado = mx + 0.02f;
            }
            else if (env == "tambor")
            {
                c.Cilindro(cuerpo, new Vector3(0f, 0f, z0 + largo * 0.40f), rmax + 0.012f, largo * 0.60f, Eje.Z, 18);
                c.Simetrico(s => c.Tubo(osc, new Vector3(0f, 0f, z0 + largo * (0.40f + s * 0.28f)), rmax + 0.028f, rmax, 0.045f, Eje.Z, 18));
                abajo = arriba = lado = rmax + 0.015f;
            }
            else
            {
                c.Simetrico(s => c.Perfil(osc, new[] { new Vector2(z0 + largo * 0.12f, -my - 0.01f), new Vector2(z0 + largo * 0.90f, -my - 0.01f), new Vector2(z0 + largo * 0.72f, my + 0.03f), new Vector2(z0 + largo * 0.30f, my + 0.03f) }, 0.022f, s * (mx + 0.008f)));
                c.Caja(osc, new Vector3(0f, -my - 0.012f, z0 + largo * 0.5f), new Vector3(mx * 2f + 0.03f, 0.03f, largo * 0.7f), 0.008f);
                abajo = my + 0.025f; lado = mx + 0.02f;
            }
            c.Boca(new Vector3(0f, 0f, z1 + 0.05f));
            void Puno(float z, float x, bool gatillo)
            {
                c.Perfil(Mat.Negro, new[] { new Vector2(z - 0.028f, -abajo + 0.014f), new Vector2(z + 0.028f, -abajo + 0.014f), new Vector2(z + 0.002f, -abajo - 0.135f), new Vector2(z - 0.050f, -abajo - 0.125f) }, 0.040f, x, 0.82f);
                if (gatillo) c.Cable(osc, 0.006f, 6, new Vector3(x, -abajo, z + 0.090f), new Vector3(x, -abajo - 0.055f, z + 0.070f), new Vector3(x, -abajo - 0.055f, z));
            }
            c.Caja(osc, new Vector3(0f, -abajo + 0.005f, 0.06f), new Vector3(0.07f, 0.05f, 0.30f), 0.01f);
            string agarre = f.Texto("agarre", "doble");
            if (agarre == "doble") { Puno(-0.02f, 0f, true); Puno(0.17f, 0f, false); }
            else if (agarre == "culata")
            {
                Puno(0f, 0f, true);
                c.Perfil(Mat.Negro, new[] { new Vector2(-0.06f, -abajo + 0.01f), new Vector2(-0.46f, -abajo - 0.02f), new Vector2(-0.47f, -abajo - 0.17f), new Vector2(-0.41f, -abajo - 0.17f), new Vector2(-0.26f, -abajo - 0.06f), new Vector2(-0.06f, -abajo - 0.035f) }, 0.055f, 0f, 0.82f);
            }
            else if (agarre == "asa")
            {
                Puno(0f, 0f, true);
                c.Cable(Mat.Negro, 0.016f, 8, new Vector3(0f, arriba - 0.01f, -0.14f), new Vector3(0f, arriba + 0.10f, -0.10f), new Vector3(0f, arriba + 0.10f, 0.12f), new Vector3(0f, arriba - 0.01f, 0.16f));
            }
            else
            {
                float zp = z0 - 0.07f;
                c.Barra(osc, new Vector3(0f, -abajo, z0 + 0.08f), new Vector3(0f, -abajo, zp), 0.022f);
                c.Barra(osc, new Vector3(-0.17f, -abajo, zp), new Vector3(0.17f, -abajo, zp), 0.017f);
                c.Simetrico(s => c.Cilindro(Mat.Goma, new Vector3(s * 0.17f, -abajo, zp), 0.028f, 0.12f, Eje.Y, 8));
            }
            string apoyo = f.Texto("apoyo", "no");
            if (apoyo == "hombrera")
                c.Perfil(Mat.Goma, new[] { new Vector2(-0.30f, -abajo + 0.01f), new Vector2(-0.09f, -abajo + 0.01f), new Vector2(-0.11f, -abajo - 0.06f), new Vector2(-0.18f, -abajo - 0.02f), new Vector2(-0.28f, -abajo - 0.095f), new Vector2(-0.32f, -abajo - 0.07f) }, 0.12f, 0f, 0.85f);
            else if (apoyo == "bipode")
                c.Simetrico(s =>
                {
                    var pie = new Vector3(s * (lado + 0.14f), -abajo - 0.26f, z1 - 0.10f);
                    c.Barra(osc, new Vector3(s * lado * 0.7f, -abajo * 0.7f, z1 - 0.16f), pie, 0.015f);
                    c.Caja(Mat.Goma, pie, new Vector3(0.04f, 0.022f, 0.09f), 0.006f);
                });
            else if (apoyo == "tripode")
            {
                float piso = -abajo - 0.50f;
                c.Cilindro(osc, new Vector3(0f, -abajo - 0.05f, 0.08f), 0.05f, 0.09f, Eje.Y, 10);
                foreach (var p in new[] { new Vector3(-0.38f, piso, 0.38f), new Vector3(0.38f, piso, 0.38f), new Vector3(0f, piso, -0.34f) })
                {
                    c.Barra(osc, new Vector3(0f, -abajo - 0.07f, 0.08f), p, 0.025f);
                    c.Cilindro(osc, p, 0.045f, 0.03f, Eje.Y, 8);
                }
            }
            string mira = f.Texto("mira", "caja");
            float xm = -lado - 0.04f;
            // base de la mira: el tubo mas a la izquierda y mas alto, para que el soporte siempre toque algo
            var ancla = pos[0]; foreach (var p in pos) if (p.x < ancla.x - 0.001f || (p.x < ancla.x + 0.001f && p.y > ancla.y)) ancla = p;
            if (mira == "caja")
            {
                c.Caja(osc, new Vector3(xm, arriba * 0.3f, 0.06f), new Vector3(0.085f, 0.11f, 0.16f), 0.018f);
                c.Cilindro(Mat.Vidrio, new Vector3(xm, arriba * 0.3f, 0.145f), 0.028f, 0.012f, Eje.Z, 10);
            }
            else if (mira == "tubo")
            {
                c.Tubo(Mat.Negro, new Vector3(xm, arriba * 0.6f, 0.04f), 0.038f, 0.028f, 0.26f, Eje.Z, 12);
                c.Caja(osc, new Vector3(-lado, arriba * 0.6f, 0.04f), new Vector3(0.05f, 0.03f, 0.08f), 0.006f);
            }
            else if (mira == "aro")
            {
                float za = z0 + largo * 0.75f;
                c.Barra(osc, new Vector3(ancla.x, ancla.y, za), new Vector3(xm - 0.03f, arriba + 0.07f, za), 0.010f);
                c.Anillo(osc, new Vector3(xm - 0.03f, arriba + 0.135f, za), 0.070f, 0.014f, Eje.Z, 16, 5);
                c.Barra(osc, new Vector3(xm - 0.10f, arriba + 0.135f, za), new Vector3(xm + 0.04f, arriba + 0.135f, za), 0.005f, 5);
            }
            else
            {
                c.Barra(osc, new Vector3(ancla.x, ancla.y, -0.05f), new Vector3(xm - 0.04f, arriba + 0.04f, -0.05f), 0.012f);
                c.Caja(osc, new Vector3(xm - 0.05f, arriba + 0.09f, -0.05f), new Vector3(0.15f, 0.11f, 0.035f), 0.012f);
                c.Caja(Mat.LuzCian, new Vector3(xm - 0.05f, arriba + 0.09f, -0.071f), new Vector3(0.12f, 0.08f, 0.008f));
            }
        }
    }
}
