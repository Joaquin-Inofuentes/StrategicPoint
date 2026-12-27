using UnityEngine;
using SP.Enemigos;
using B = SP.EditorTools.BuilderZombiNivel1;

namespace SP.EditorTools
{
    // Piezas de decoracion compartidas por los capitulos (todas sin collider salvo que se diga): arboles secos, matorrales, postes con
    // cables, sacos, carpas, tanques, faldones de techo y montanas de fondo.
    public static class DecoradoZombi
    {
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        static float Azar(float a, float b) => a + (float)B.azar.NextDouble() * (b - a);

        static MeshRenderer Pieza(string nombre, Mesh m, Material mat, Vector3 pos, Vector3? giro = null, Transform padre = null) =>
            KitDeEnemigo.Pieza(padre != null ? padre : B.arena, nombre, m, mat, pos, giro);

        static Material Corteza => B.Mat("corteza", new Color(0.20f, 0.14f, 0.10f));
        static Material Seco => B.Mat("seco", new Color(0.36f, 0.31f, 0.17f));
        static Material Lona => B.Mat("lona_militar", new Color(0.27f, 0.30f, 0.19f));
        static Material Arpillera => B.Mat("arpillera", new Color(0.48f, 0.41f, 0.27f));
        static Material Teja => B.Mat("teja", new Color(0.30f, 0.14f, 0.11f));

        // Cilindro entre dos puntos (ramas, cables, riendas).
        public static void Vara(Vector3 a, Vector3 b, float radio, Material m, float puntaFina = 1f)
        {
            Vector3 d = b - a;
            var r = Pieza("Vara", MallaProcedural.TroncoDeCono(radio, radio * puntaFina, d.magnitude, 5), m, (a + b) * 0.5f);
            r.transform.localRotation = Quaternion.FromToRotation(Vector3.up, d.normalized);
        }

        public static void ArbolSeco(Vector3 p, float alto)
        {
            var copa = p + V(Azar(-0.3f, 0.3f), alto * 0.62f, Azar(-0.3f, 0.3f));
            Vara(p, copa, alto * 0.055f, Corteza, 0.6f);
            for (int i = 0; i < 6; i++)
            {
                float a = i * 1.05f + Azar(0f, 0.6f);
                var desde = Vector3.Lerp(p, copa, Azar(0.55f, 1f));
                var hasta = desde + V(Mathf.Cos(a) * alto * 0.28f, alto * Azar(0.12f, 0.36f), Mathf.Sin(a) * alto * 0.28f);
                Vara(desde, hasta, alto * 0.022f, Corteza, 0.2f);
                Vara(Vector3.Lerp(desde, hasta, 0.6f), hasta + V(Azar(-0.4f, 0.4f), Azar(0.1f, 0.5f), Azar(-0.4f, 0.4f)), alto * 0.01f, Corteza, 0.2f);
            }
        }

        public static void Matorral(Vector3 p, float radio)
        {
            for (int i = 0; i < 11; i++)
            {
                float a = i * 2.4f;
                Vara(p, p + V(Mathf.Cos(a) * radio * Azar(0.4f, 1f), radio * Azar(0.3f, 1.1f), Mathf.Sin(a) * radio * Azar(0.4f, 1f)), 0.025f, Seco, 0.1f);
            }
        }

        // Fila de postes con dos cables colgando.
        public static void Tendido(params Vector3[] pies)
        {
            for (int i = 0; i < pies.Length; i++)
            {
                var p = pies[i];
                Vara(p, p + V(0, 6.2f, 0), 0.14f, Corteza, 0.7f);
                Pieza("Cruceta", MallaProcedural.Caja(V(1.3f, 0.09f, 0.09f), 0.02f), Corteza, p + V(0, 5.9f, 0));
                if (i == 0) continue;
                foreach (var lado in new[] { -0.55f, 0.55f })
                {
                    Vector3 a = pies[i - 1] + V(lado, 5.95f, 0), b = p + V(lado, 5.95f, 0);
                    var medio = (a + b) * 0.5f - V(0, 0.55f, 0);
                    Vara(a, medio, 0.012f, B.Oscuro); Vara(medio, b, 0.012f, B.Oscuro);
                }
            }
        }

        public static void Sacos(Vector3 centro, float giro, int largo, int pisos = 2)
        {
            var q = Quaternion.Euler(0f, giro, 0f);
            for (int y = 0; y < pisos; y++)
                for (int i = 0; i < largo - y; i++)
                    Pieza("Saco", MallaProcedural.Capsula(0.2f, 0.72f, 8, 2), Arpillera, centro + q * V((i - (largo - y - 1) * 0.5f) * 0.66f, 0.19f + 0.33f * y, 0f), V(0, giro, 90f + Azar(-6f, 6f)));
            var muro = B.Solido("BarreraDeSacos", centro + V(0, 0.17f * pisos, 0), V(largo * 0.66f, 0.34f * pisos, 0.4f), Arpillera);
            muro.transform.localRotation = q;
            muro.GetComponent<Renderer>().enabled = false;
        }

        public static void Carpa(Vector3 p, float giro, float ancho = 4f, float largo = 5f)
        {
            var g = new GameObject("Carpa").transform;
            g.SetParent(B.arena, false); g.localPosition = p; g.localRotation = Quaternion.Euler(0f, giro, 0f);
            for (int lado = -1; lado <= 1; lado += 2)
                KitDeEnemigo.Pieza(g, "Faldon", MallaProcedural.Caja(V(ancho * 0.66f, 0.07f, largo), 0.02f), Lona, V(lado * ancho * 0.25f, 2.05f, 0), V(0, 0, -lado * 40f));
            KitDeEnemigo.Pieza(g, "Cumbrera", MallaProcedural.Cilindro(0.05f, largo + 0.2f, 6), B.Metal, V(0, 2.68f, 0), V(90, 0, 0));
            for (int i = 0; i < 4; i++)
                KitDeEnemigo.Pieza(g, "Parante", MallaProcedural.Cilindro(0.045f, 1.5f, 6), B.Metal, V((i % 2 == 0 ? -0.5f : 0.5f) * ancho, 0.75f, (i < 2 ? -0.48f : 0.48f) * largo));
        }

        public static void Tanque(Vector3 p, float radio)
        {
            for (int i = 0; i < 4; i++)
                Vara(p + V((i % 2 == 0 ? -1 : 1) * radio * 0.7f, 0, (i < 2 ? -1 : 1) * radio * 0.7f), p + V((i % 2 == 0 ? -1 : 1) * radio * 0.5f, 1.4f, (i < 2 ? -1 : 1) * radio * 0.5f), 0.06f, B.Metal);
            Pieza("Tanque", MallaProcedural.Capsula(radio, radio * 2.7f, 12, 3), B.Mat("tanque", new Color(0.35f, 0.42f, 0.45f), 0.4f), p + V(0, 1.4f + radio * 1.2f, 0));
        }

        public static void Montanas(float z, float x0, float x1)
        {
            var roca = B.Mat("sierra", new Color(0.10f, 0.11f, 0.17f));
            for (float x = x0; x <= x1; x += 19f)
            {
                float alto = Azar(10f, 22f);
                Pieza("Sierra", MallaProcedural.TroncoDeCono(Azar(14f, 20f), 1f, alto, 7), roca, V(x + Azar(-4f, 4f), alto * 0.5f - 0.5f, z + Azar(-8f, 8f)), V(0, Azar(0f, 90f), 0));
            }
        }

        // Techo a dos aguas sobre cada casa de fondo (dejan de ser cajas).
        public static void TechosADosAguas()
        {
            var casas = new System.Collections.Generic.List<Transform>();
            foreach (Transform t in B.arena) if (t.name == "CasaDeFondo") casas.Add(t);
            foreach (var c in casas)
            {
                if (B.azar.Next(3) == 0) { Tanque(c.localPosition + V(0, c.GetComponent<MeshFilter>().sharedMesh.bounds.extents.y + 0.2f, 0), 0.7f); continue; }
                var t = c.GetComponent<MeshFilter>().sharedMesh.bounds.size;
                var arriba = c.localPosition + V(0, t.y * 0.5f + 0.8f, 0);
                Pieza("Faldon", MallaProcedural.Cuna(V(t.x + 0.4f, 1.1f, t.z * 0.5f + 0.3f)), Teja, arriba + V(0, 0, (t.z * 0.5f + 0.3f) * 0.5f));
                Pieza("Faldon", MallaProcedural.Cuna(V(t.x + 0.4f, 1.1f, t.z * 0.5f + 0.3f)), Teja, arriba - V(0, 0, (t.z * 0.5f + 0.3f) * 0.5f), V(0, 180, 0));
            }
        }

        // Lo que se le agrega al pueblo del capitulo 1.
        public static void Pueblo()
        {
            TechosADosAguas();
            Tendido(V(-6.6f, 0, 12), V(-6.6f, 0, 24.5f), V(-6.6f, 0, 37), V(-6.6f, 0, 50), V(-6.6f, 0, 61));
            Tendido(V(12, 0, 46.8f), V(26, 0, 46.8f), V(40, 0, 46.8f), V(58.8f, 0, 56), V(58.8f, 0, 76));
            foreach (var p in new[] { V(-5.9f, 0, 57), V(6.2f, 0, 45), V(17, 0, 47.5f), V(58.5f, 0, 65), V(-4.5f, 0, 75.5f), V(13, 0, 76) }) ArbolSeco(p, Azar(4f, 6f));
            for (int i = 0; i < 34; i++)
            {
                bool calle = i < 16;
                var p = calle ? V((i % 2 == 0 ? -6.4f : 6.4f), 0, 10 + i * 2.4f) : V(Azar(-6f, 58f), 0, i % 2 == 0 ? Azar(46.6f, 47.8f) : Azar(76.6f, 77.6f));
                Matorral(p, Azar(0.25f, 0.6f));
            }
            Tanque(V(-10.5f, 3.4f, 28), 0.8f);
            Sacos(V(34, 0, 76.6f), 0f, 4); Sacos(V(46, 0, 76.6f), 0f, 4);
            // bancos, buzon, toldos y cordones de la calle
            foreach (var z in new[] { 15f, 35f })
            {
                Pieza("Banco", MallaProcedural.Caja(V(0.55f, 0.1f, 1.8f), 0.04f), Corteza, V(-6.2f, 0.45f, z));
                Pieza("Respaldo", MallaProcedural.Caja(V(0.1f, 0.5f, 1.8f), 0.04f), Corteza, V(-6.5f, 0.8f, z), V(0, 0, 10));
                Pieza("Buzon", MallaProcedural.Capsula(0.22f, 1f, 10, 3), B.Rojo, V(6.3f, 0.5f, z + 2f));
            }
            for (float z = 13f; z < 45f; z += 8f) Pieza("Toldo", MallaProcedural.Cuna(V(2.6f, 0.45f, 1f)), z % 16f > 8f ? Lona : Teja, V(6.4f, 2.9f, z + 2f), V(0, -90, 0));
            Montanas(160f, -60f, 130f);
        }
    }
}
