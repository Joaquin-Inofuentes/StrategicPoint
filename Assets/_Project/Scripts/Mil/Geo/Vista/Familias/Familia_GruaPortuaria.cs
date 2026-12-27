using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    // Grúas de puerto. E: tipo (portico|pluma|torre|derrick|pescante|titan|rtg|movil|flotante|doble), contrapeso, carga (nada|contenedor|gancho|red)
    [FamiliaMil("grua_portuaria", "puerto")]
    public sealed class Familia_GruaPortuaria : IFamiliaGeo
    {
        ConstructorGeo c;
        string acero, pintura;
        const string Cable = "acero_oscuro";

        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        void Barra(string m, Vector3 a, Vector3 b, float r) => c.Tubo(m, new[] { a, b }, r, 6);

        // Viga reticulada de a hasta b: 4 cordones y diagonales en zigzag.
        void Reticula(string m, Vector3 a, Vector3 b, float anchoA, float anchoB, int n, float r)
        {
            var t = (b - a).normalized;
            var lado = Vector3.Cross(Mathf.Abs(t.y) > 0.95f ? Vector3.forward : Vector3.up, t).normalized;
            var arr = Vector3.Cross(t, lado).normalized;
            Vector3 P(float k, int sx, int sy) { float w = Mathf.Lerp(anchoA, anchoB, k) * 0.5f; return Vector3.Lerp(a, b, k) + lado * sx * w + arr * sy * w; }
            for (int sx = -1; sx <= 1; sx += 2)
                for (int sy = -1; sy <= 1; sy += 2) Barra(m, P(0f, sx, sy), P(1f, sx, sy), r);
            for (int s = -1; s <= 1; s += 2)
                using (c.Detalle())
                {
                    var z1 = new Vector3[n + 1]; var z2 = new Vector3[n + 1];
                    for (int i = 0; i <= n; i++) { z1[i] = P(i / (float)n, s, i % 2 == 0 ? -1 : 1); z2[i] = P(i / (float)n, i % 2 == 0 ? -1 : 1, s); }
                    c.Tubo(m, z1, r * 0.55f, 4); c.Tubo(m, z2, r * 0.55f, 4);
                }
        }

        void Carga(string tipo, Vector3 desde, float largoCable)
        {
            var p = desde + Vector3.down * largoCable;
            Barra(Cable, desde, p, 0.05f);
            if (tipo == "contenedor")
            {
                c.Caja(Cable, p, V(1.6f, 0.2f, 3f), 0.04f);
                c.Caja("oxido", p + V(0f, -1.1f, 0f), V(2.4f, 2.2f, 5.8f), 0.06f);
                using (c.Detalle()) for (int i = -3; i <= 3; i++) c.Caja("oxido", p + V(0f, -1.1f, i * 0.75f), V(2.52f, 2f, 0.14f), 0.02f);
            }
            else if (tipo == "red")
            {
                c.Esfera("lona", p + V(0f, -1.1f, 0f), V(1f, 1.1f, 1f), default, 10);
                using (c.Detalle()) c.Toro(Cable, p + V(0f, -1.1f, 0f), 1f, 0.05f, default, 14, 4);
            }
            else
            {
                c.Caja(pintura, p, V(0.45f, 0.6f, 0.45f), 0.08f);
                c.Toro(Cable, p + V(0f, -0.55f, 0f), 0.28f, 0.08f, V(90f, 0f, 0f), 12, 5, 270f);
            }
        }

        void Cabina(Vector3 centro, Vector3 tam)
        {
            c.Caja(pintura, centro, tam, 0.12f);
            using (c.Detalle()) c.Caja("vidrio", centro + V(0f, tam.y * 0.12f, tam.z * 0.5f), V(tam.x * 0.8f, tam.y * 0.45f, 0.08f), 0.02f);
        }

        public void Armar(FichaGeo f, ConstructorGeo cc, int lod)
        {
            c = cc;
            string tipo = f.S("tipo", "portico"), carga = f.S("carga", "gancho");
            int contra = f.I("contrapeso", 1);
            float W = f.Ancho, H = f.Alto, D = f.Fondo;
            pintura = c.Mat("m1", "pintura_amarilla"); acero = Cable;

            if (tipo == "portico")
            {
                float x = W * 0.5f, z = D * 0.16f, hp = H * 0.66f;
                for (int sx = -1; sx <= 1; sx += 2)
                {
                    for (int sz = -1; sz <= 1; sz += 2)
                    {
                        c.Caja(pintura, V(sx * x, hp * 0.5f + 0.4f, sz * z), V(0.7f, hp - 0.4f, 0.7f), 0.1f);
                        c.Caja(Cable, V(sx * x, 0.35f, sz * z), V(0.9f, 0.7f, 1.8f), 0.2f);
                    }
                    c.Caja(pintura, V(sx * x, hp, 0f), V(0.8f, 0.9f, z * 2f + 0.8f), 0.1f);
                    c.Caja(pintura, V(sx * x, hp * 0.3f, 0f), V(0.5f, 0.5f, z * 2f), 0.08f);
                    Barra(acero, V(sx * x, hp * 0.3f, -z), V(sx * x, hp, z), 0.16f);
                    c.ColisionCaja(V(sx * x, hp * 0.5f, 0f), V(1f, hp, z * 2f + 1f));
                }
                for (int sx = -1; sx <= 1; sx += 2)
                {
                    c.Caja(pintura, V(sx * x * 0.45f, hp + 0.7f, D * 0.15f), V(0.5f, 0.8f, D), 0.1f);
                    Barra(pintura, V(sx * x * 0.45f, hp + 1f, z * 0.3f), V(0f, H, z * 0.3f), 0.25f);
                    Barra(Cable, V(0f, H, z * 0.3f), V(sx * x * 0.45f, hp + 1.1f, D * 0.62f), 0.07f);
                    Barra(Cable, V(0f, H, z * 0.3f), V(sx * x * 0.45f, hp + 1.1f, -D * 0.33f), 0.07f);
                }
                c.Caja(pintura, V(0f, hp, -z), V(W, 0.7f, 0.6f), 0.1f);
                c.Caja(pintura, V(0f, hp, z), V(W, 0.7f, 0.6f), 0.1f);
                c.Caja(acero, V(0f, hp + 1.8f, -D * 0.25f), V(W * 0.55f, 1.6f, D * 0.18f), 0.2f);
                c.Caja(acero, V(0f, hp + 0.9f, D * 0.36f), V(W * 0.5f, 0.3f, 1.4f), 0.05f);
                Cabina(V(0f, hp + 0.1f, D * 0.36f), V(1.6f, 1.4f, 2f));
                Carga(carga, V(0f, hp - 0.5f, D * 0.36f), hp * 0.38f);
            }
            else if (tipo == "pluma")
            {
                float x = W * 0.5f, hp = H * 0.28f;
                for (int sx = -1; sx <= 1; sx += 2)
                    for (int sz = -1; sz <= 1; sz += 2)
                    {
                        Barra(pintura, V(sx * x, 0.3f, sz * x), V(sx * x * 0.45f, hp, sz * x * 0.45f), 0.3f);
                        c.Caja(Cable, V(sx * x, 0.3f, sz * x), V(0.8f, 0.6f, 1.2f), 0.18f);
                    }
                c.Caja(acero, V(0f, hp, 0f), V(W * 0.62f, 0.6f, W * 0.62f), 0.12f);
                c.Cilindro(Cable, V(0f, hp + 0.6f, 0f), W * 0.24f, 0.7f, default, 18);
                Cabina(V(0f, hp + 2.4f, -0.6f), V(3f, 3f, 4.6f));
                if (contra > 0) c.Caja(Cable, V(0f, hp + 1.8f, -3.6f), V(2.8f, 1.8f, 1.6f), 0.2f);
                Vector3 pie = V(0f, hp + 3.4f, 1.2f), punta = V(0f, H, D * 0.5f), mast = V(0f, hp + 7f, -1.4f);
                Reticula(pintura, pie, punta, 1.6f, 0.5f, 10, 0.12f);
                Barra(pintura, V(0f, hp + 3.8f, -1f), mast, 0.2f);
                Barra(Cable, mast, punta, 0.06f);
                Barra(Cable, mast, V(0f, hp + 2.4f, -3.4f), 0.06f);
                c.Toro(acero, punta, 0.35f, 0.1f, V(0f, 0f, 90f), 12, 5);
                Carga(carga, punta + V(0f, -0.2f, 0.3f), H * 0.42f);
                c.ColisionCaja(V(0f, hp * 0.5f, 0f), V(W, hp, W));
                c.ColisionCaja(V(0f, hp + 2.2f, -0.8f), V(3f, 3.4f, 5f));
            }
            else if (tipo == "torre")
            {
                float ht = H * 0.84f, largo = D * 0.72f, atras = D * 0.28f;
                c.Caja("hormigon", V(0f, 0.35f, 0f), V(W, 0.7f, W), 0.08f);
                Reticula(pintura, V(0f, 0.6f, 0f), V(0f, ht, 0f), 1.5f, 1.5f, 16, 0.13f);
                c.Cilindro(Cable, V(0f, ht + 0.25f, 0f), 1f, 0.5f, default, 16);
                Reticula(pintura, V(0f, ht + 1f, 0.6f), V(0f, ht + 1f, largo), 0.9f, 0.7f, 14, 0.09f);
                Reticula(pintura, V(0f, ht + 1f, -0.6f), V(0f, ht + 1f, -atras), 0.9f, 0.9f, 5, 0.09f);
                Barra(pintura, V(0f, ht + 0.5f, 0f), V(0f, H, 0f), 0.25f);
                Barra(Cable, V(0f, H, 0f), V(0f, ht + 1.4f, largo * 0.72f), 0.05f);
                Barra(Cable, V(0f, H, 0f), V(0f, ht + 1.4f, -atras), 0.05f);
                for (int i = 0; i < contra; i++) c.Caja("hormigon", V(0f, ht + 0.6f, -atras + 0.5f + i * 0.9f), V(1.4f, 1.6f, 0.8f), 0.08f);
                Cabina(V(1.2f, ht + 0.3f, 0.3f), V(1.2f, 1.4f, 1.4f));
                c.Caja(acero, V(0f, ht + 0.4f, largo * 0.66f), V(0.9f, 0.3f, 1f), 0.05f);
                Carga(carga, V(0f, ht + 0.3f, largo * 0.66f), H * 0.4f);
                c.ColisionCaja(V(0f, ht * 0.5f, 0f), V(1.7f, ht, 1.7f));
            }
            else if (tipo == "derrick")
            {
                c.Caja("hormigon", V(0f, 0.3f, 0f), V(2.6f, 0.6f, 2.6f), 0.08f);
                c.Tronco(pintura, V(0f, H * 0.5f, 0f), 0.45f, 0.28f, H - 0.6f, default, 12);
                Vector3 pie = V(0f, 1.6f, 0.5f), punta = V(0f, H * 0.7f, D * 0.6f);
                Reticula(pintura, pie, punta, 0.8f, 0.4f, 9, 0.09f);
                Barra(Cable, V(0f, H - 0.4f, 0f), punta, 0.06f);
                for (int s = -1; s <= 1; s += 2)
                {
                    Vector3 ancla = V(s * W * 0.5f, 0.3f, -D * 0.4f);
                    Barra(acero, V(0f, H - 0.4f, 0f), ancla, 0.11f);
                    c.Caja("hormigon", ancla, V(1.4f, 0.7f, 1.4f), 0.1f);
                    Barra(Cable, V(0f, 0.3f, 0f), ancla, 0.1f);
                }
                c.Cilindro(Cable, V(0f, 1.1f, -0.7f), 0.45f, 1.4f, V(0f, 0f, 90f), 14);
                c.Cupula(acero, V(0f, H - 0.35f, 0f), 0.4f, 0.4f, default, 12);
                Carga(carga, punta, H * 0.4f);
                c.ColisionCaja(V(0f, H * 0.5f, 0f), V(1f, H, 1f));
            }
            else if (tipo == "pescante")
            {
                float r = D * 0.75f;
                c.Cilindro("hormigon", V(0f, 0.25f, 0f), W * 0.5f, 0.5f, default, 20);
                c.Tronco(pintura, V(0f, H * 0.36f, 0f), 0.3f, 0.22f, H * 0.68f, default, 16);
                var curva = new Vector3[9];
                for (int i = 0; i < 9; i++) { float g = i / 8f * Mathf.PI * 0.5f; curva[i] = V(0f, H * 0.68f + Mathf.Sin(g) * H * 0.32f, (1f - Mathf.Cos(g)) * r); }
                c.Tubo(pintura, curva, 0.22f, 12, 0.13f);
                Barra(acero, V(0f, H * 0.35f, 0.2f), curva[4], 0.09f);
                c.Toro(Cable, V(0f, H * 0.68f, 0f), 0.27f, 0.06f, default, 16, 6);
                c.Cilindro(acero, V(0f, 1.3f, 0.35f), 0.22f, 0.8f, V(0f, 0f, 90f), 14);
                c.Toro(Cable, V(0.55f, 1.3f, 0.35f), 0.3f, 0.035f, V(0f, 0f, 90f), 16, 5);
                Barra(Cable, V(0.3f, 1.3f, 0.35f), V(0.6f, 1.3f, 0.35f), 0.05f);
                c.Toro(acero, curva[8] + V(0f, -0.15f, 0f), 0.2f, 0.07f, V(0f, 0f, 90f), 12, 6);
                Carga(carga, curva[8] + V(0f, -0.2f, 0.18f), H * 0.45f);
                c.ColisionCapsula(V(0f, H * 0.4f, 0f), 0.35f, H * 0.8f);
            }
            else if (tipo == "titan")
            {
                float hp = H * 0.62f;
                c.Tronco("hormigon", V(0f, hp * 0.5f, 0f), W * 0.5f, W * 0.34f, hp, default, 12);
                c.Cilindro(Cable, V(0f, hp + 0.4f, 0f), W * 0.38f, 0.8f, default, 20);
                Reticula(pintura, V(0f, hp + 2.2f, -D * 0.34f), V(0f, hp + 2.2f, D * 0.66f), 2.6f, 2.4f, 16, 0.2f);
                Reticula(pintura, V(0f, hp + 3.4f, 0f), V(0f, H, 0f), 2.4f, 0.8f, 6, 0.16f);
                Barra(Cable, V(0f, H, 0f), V(0f, hp + 3.4f, D * 0.55f), 0.09f);
                Barra(Cable, V(0f, H, 0f), V(0f, hp + 3.4f, -D * 0.32f), 0.09f);
                for (int i = 0; i < contra; i++) c.Caja("hormigon", V(0f, hp + 2.2f, -D * 0.34f + i * 1.7f), V(3.4f, 3f, 1.5f), 0.15f);
                Cabina(V(1.8f, hp + 2f, 1.4f), V(1.4f, 2f, 2.2f));
                c.Caja(acero, V(0f, hp + 0.8f, D * 0.5f), V(2f, 0.5f, 1.8f), 0.1f);
                Carga(carga, V(0f, hp + 0.6f, D * 0.5f), hp * 0.5f);
                c.ColisionCaja(V(0f, hp * 0.5f, 0f), V(W * 0.85f, hp, W * 0.85f));
            }
            else if (tipo == "rtg")
            {
                float x = W * 0.5f, z = D * 0.5f;
                for (int sx = -1; sx <= 1; sx += 2)
                {
                    for (int sz = -1; sz <= 1; sz += 2)
                    {
                        c.Caja(pintura, V(sx * x, H * 0.5f + 0.5f, sz * z * 0.8f), V(0.5f, H - 1.4f, 0.5f), 0.08f);
                        c.Cilindro(Cable, V(sx * x, 0.65f, sz * z * 0.8f), 0.65f, 0.5f, V(0f, 0f, 90f), 16, 0.12f);
                    }
                    c.Caja(acero, V(sx * x, 1.35f, 0f), V(0.6f, 0.5f, D), 0.1f);
                    c.Caja(pintura, V(sx * x, H - 0.4f, 0f), V(0.5f, 0.5f, D * 0.85f), 0.08f);
                    c.ColisionCaja(V(sx * x, H * 0.5f, 0f), V(0.8f, H, D));
                }
                for (int sz = -1; sz <= 1; sz += 2) c.Caja(pintura, V(0f, H - 0.3f, sz * z * 0.45f), V(W + 0.6f, 0.9f, 0.45f), 0.1f);
                c.Caja(acero, V(W * 0.15f, H + 0.35f, 0f), V(2f, 0.5f, D * 0.55f), 0.1f);
                Cabina(V(W * 0.15f + 1.3f, H - 0.4f, 0f), V(1.2f, 1.3f, 1.6f));
                c.Caja(Cable, V(-x, 2.1f, 0f), V(1f, 1.1f, D * 0.35f), 0.15f);
                Carga(carga, V(W * 0.05f, H + 0.2f, 0f), H * 0.36f);
            }
            else if (tipo == "movil")
            {
                float z = D * 0.5f;
                c.Caja(pintura, V(0f, 1.25f, 0f), V(2.4f, 0.7f, D), 0.15f);
                for (int i = 0; i < 4; i++)
                    for (int s = -1; s <= 1; s += 2)
                        c.Cilindro(Cable, V(s * 1.15f, 0.65f, -z + 1f + i * (D - 2f) / 3f), 0.65f, 0.55f, V(0f, 0f, 90f), 14, 0.14f);
                Cabina(V(0f, 2.3f, z - 0.9f), V(2.4f, 1.5f, 1.7f));
                for (int s = -1; s <= 1; s += 2)
                    for (int t = -1; t <= 1; t += 2)
                    {
                        Barra(acero, V(s * 1f, 1.1f, t * z * 0.62f), V(s * W * 0.5f, 1.1f, t * z * 0.62f), 0.14f);
                        Barra(acero, V(s * W * 0.5f, 1.2f, t * z * 0.62f), V(s * W * 0.5f, 0.1f, t * z * 0.62f), 0.12f);
                        c.Cilindro(Cable, V(s * W * 0.5f, 0.1f, t * z * 0.62f), 0.4f, 0.2f, default, 12);
                    }
                c.Caja(pintura, V(0f, 2.2f, -z * 0.45f), V(2.1f, 1.3f, 2.4f), 0.2f);
                if (contra > 0) c.Caja(Cable, V(0f, 2.3f, -z + 0.3f), V(2.5f, 1.4f, 0.8f), 0.25f);
                Vector3 pie = V(0f, 3f, -z * 0.45f), punta = V(0f, H, z * 0.9f), m = Vector3.Lerp(pie, punta, 0.55f);
                Barra(pintura, pie, m, 0.45f);
                Barra(acero, m, punta, 0.3f);
                Barra(Cable, V(0f, 1.8f, -z * 0.1f), Vector3.Lerp(pie, punta, 0.3f), 0.2f);
                c.Toro(Cable, punta, 0.3f, 0.1f, V(0f, 0f, 90f), 12, 5);
                Carga(carga, punta + V(0f, -0.2f, 0.3f), H * 0.45f);
                c.ColisionCaja(V(0f, 1.6f, 0f), V(2.6f, 3f, D));
            }
            else if (tipo == "flotante")
            {
                c.Caja("acero_oscuro", V(0f, 1f, 0f), V(W, 2f, D * 0.75f), 0.5f);
                c.Caja(acero, V(0f, 2.05f, 0f), V(W - 0.5f, 0.2f, D * 0.75f - 0.5f), 0.06f);
                for (int i = -2; i <= 2; i++)
                    for (int s = -1; s <= 1; s += 2)
                        c.Toro(Cable, V(s * (W * 0.5f + 0.1f), 1.3f, i * D * 0.13f), 0.45f, 0.16f, V(0f, 0f, 90f), 10, 5);
                Vector3 cima = V(0f, H, D * 0.55f);
                for (int s = -1; s <= 1; s += 2)
                {
                    Reticula(pintura, V(s * W * 0.36f, 2.1f, D * 0.22f), cima + V(s * 0.5f, 0f, 0f), 0.8f, 0.5f, 8, 0.12f);
                    Barra(pintura, V(s * W * 0.3f, 2.1f, -D * 0.25f), cima + V(s * 0.5f, 0f, 0f), 0.18f);
                }
                Barra(acero, cima + V(-0.8f, 0f, 0f), cima + V(0.8f, 0f, 0f), 0.25f);
                Cabina(V(-W * 0.2f, 3.4f, -D * 0.2f), V(2.6f, 2.6f, 2.8f));
                c.Cilindro(Cable, V(W * 0.2f, 2.7f, -D * 0.2f), 0.7f, 2.2f, V(0f, 0f, 90f), 16);
                Carga(carga, cima + V(0f, -0.2f, 0.2f), H * 0.5f);
                c.ColisionCaja(V(0f, 1.1f, 0f), V(W, 2.2f, D * 0.75f));
            }
            else
            {
                // doble: brazo articulado (pluma + pico) sobre pedestal cilíndrico
                float hp = H * 0.34f;
                c.Cilindro(pintura, V(0f, 0.4f, 0f), W * 0.5f, 0.8f, default, 20);
                c.Tronco(acero, V(0f, hp * 0.5f + 0.4f, 0f), W * 0.3f, W * 0.22f, hp, default, 16);
                Cabina(V(0f, hp + 1.6f, -0.4f), V(2.6f, 2.4f, 3.4f));
                if (contra > 0) c.Cilindro(Cable, V(0f, hp + 1.7f, -2.6f), 1.2f, 2.4f, V(0f, 0f, 90f), 16);
                Vector3 pie = V(0f, hp + 2.6f, 0.8f), codo = V(0f, H, D * 0.12f), pico = V(0f, H * 0.86f, D * 0.72f);
                Reticula(pintura, pie, codo, 1.3f, 0.7f, 8, 0.12f);
                Reticula(pintura, codo, pico, 0.7f, 0.3f, 7, 0.09f);
                Barra(pintura, codo, codo + V(0f, -0.3f, -D * 0.22f), 0.18f);
                Barra(Cable, codo + V(0f, -0.3f, -D * 0.22f), V(0f, hp + 2.8f, -1.6f), 0.07f);
                Carga(carga, pico, H * 0.5f);
                c.ColisionCaja(V(0f, hp * 0.5f, 0f), V(W * 0.7f, hp, W * 0.7f));
            }
        }
    }
}
