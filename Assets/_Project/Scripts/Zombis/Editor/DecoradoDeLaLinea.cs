using UnityEngine;
using SP.Enemigos;
using B = SP.EditorTools.BuilderZombiNivel1;
using SP.Zombis;
using D = SP.EditorTools.DecoradoZombi;

namespace SP.EditorTools
{
    // Piezas de los capitulos 4 y 5 con siluetas curvas o irregulares: vagones, locomotora, techos, roca de mina, arcos de madera.
    public static class DecoradoDeLaLinea
    {
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        static float Azar(float a, float b) => a + (float)B.azar.NextDouble() * (b - a);

        static MeshRenderer Pieza(string nombre, Mesh m, Material mat, Vector3 pos, Vector3? giro = null, Vector3? escala = null, Transform padre = null) =>
            KitDeEnemigo.Pieza(padre != null ? padre : B.arena, nombre, m, mat, pos, giro, escala);

        public static void Vara(Vector3 a, Vector3 b, float radio, Material m) => D.Vara(a, b, radio, m);

        // Caja que solo frena: lo que se ve va aparte.
        static GameObject Tope(string nombre, Vector3 centro, Vector3 tam, float giro = 0f)
        {
            var g = B.Solido(nombre, centro, tam, B.Oscuro);
            g.transform.localRotation = Quaternion.Euler(0f, giro, 0f);
            g.GetComponent<Renderer>().enabled = false;
            return g;
        }

        public static void Via(float x, float z0, float z1, float trocha = 0.75f)
        {
            var riel = B.Mat("riel", new Color(0.45f, 0.42f, 0.42f), 0.7f);
            foreach (var s in new[] { -1f, 1f }) Pieza("Riel", MallaProcedural.Caja(V(0.09f, 0.1f, z1 - z0), 0.03f), riel, V(x + s * trocha, 0.14f, (z0 + z1) * 0.5f));
            for (float z = z0 + 0.4f; z < z1; z += 1.3f)
                Pieza("Durmiente", MallaProcedural.Caja(V(trocha * 2f + 0.9f, 0.08f, 0.34f), 0.02f), B.Madera, V(x, 0.05f, z), V(0, Azar(-4f, 4f), 0));
        }

        public static void Marca(Vector3 centro, float radio) =>
            Pieza("Marca", MallaProcedural.Anillo(radio, 0.14f, 28), B.Amarillo, centro, null, V(1f, 0.12f, 1f));

        public static void Rueda(Vector3 p, float radio)
        {
            Pieza("Rueda", MallaProcedural.Cilindro(radio, 0.22f, 14), B.Oscuro, p, V(0, 0, 90));
            Pieza("Cubo", MallaProcedural.Cilindro(radio * 0.35f, 0.28f, 8), B.Metal, p, V(0, 0, 90));
        }

        // Techo abovedado: media capsula acostada a lo largo de Z.
        public static void TechoCurvo(Vector3 baseDelTecho, float ancho, float largo, float alto, Material m)
        {
            const int tramos = 9;
            for (int i = 0; i < tramos; i++)
            {
                float a = Mathf.PI * (i + 0.5f) / tramos;
                var p = baseDelTecho + V(-Mathf.Cos(a) * ancho * 0.5f, Mathf.Sin(a) * alto, 0);
                float giro = Mathf.Atan2(Mathf.Cos(a) * alto, Mathf.Sin(a) * ancho * 0.5f) * Mathf.Rad2Deg;
                Pieza("Boveda", MallaProcedural.Caja(V(ancho * 1.7f / tramos, 0.14f, largo), 0.05f), m, p, V(0, 0, giro));
            }
        }

        public static void DosAguas(Vector3 baseDelTecho, float ancho, float largo, float alto)
        {
            var teja = B.Mat("teja_linea", new Color(0.33f, 0.15f, 0.11f));
            float pendiente = Mathf.Atan2(alto, ancho * 0.5f) * Mathf.Rad2Deg, faldon = Mathf.Sqrt(alto * alto + ancho * ancho * 0.25f);
            foreach (var s in new[] { -1f, 1f })
                Pieza("Faldon", MallaProcedural.Caja(V(faldon, 0.12f, largo), 0.04f), teja, baseDelTecho + V(s * ancho * 0.25f, alto * 0.5f, 0), V(0, 0, -s * pendiente));
            Pieza("Cumbrera", MallaProcedural.Cilindro(0.13f, largo + 0.2f, 8), B.Oscuro, baseDelTecho + V(0, alto, 0), V(90, 0, 0));
        }

        // Galpon abierto hacia el oeste.
        public static void Galpon(Vector3 centro, float ancho, float largo, Color color)
        {
            var m = B.Mat("galpon", color, 0.35f);
            B.Solido("Fondo", centro + V(ancho * 0.5f, 1.7f, 0), V(0.3f, 3.4f, largo), m);
            foreach (var s in new[] { -1f, 1f })
            {
                B.Solido("Lado", centro + V(0, 1.7f, s * largo * 0.5f), V(ancho, 3.4f, 0.3f), m);
                Pieza("Poste", MallaProcedural.Cilindro(0.12f, 3.4f, 8), B.Metal, centro + V(-ancho * 0.5f, 1.7f, s * largo * 0.5f));
                for (float x = -ancho * 0.5f + 0.4f; x < ancho * 0.5f; x += 0.7f)
                    Pieza("Acanalado", MallaProcedural.Cilindro(0.06f, 3.3f, 6), m, centro + V(x, 1.7f, s * (largo * 0.5f + 0.16f)));
            }
            DosAguas(centro + V(0, 3.4f, 0), ancho + 0.8f, largo + 0.6f, 1.7f);
        }

        // Chapa acanalada: barras redondas sobre un tope invisible.
        public static void Cerco(float x0, float z0, float x1, float z1, float alto)
        {
            var a = V(x0, 0, z0); var b = V(x1, 0, z1);
            var d = b - a; float largo = d.magnitude;
            bool enX = Mathf.Abs(d.x) > Mathf.Abs(d.z);
            Tope("Cerco", (a + b) * 0.5f + V(0, alto * 0.5f, 0), enX ? V(largo, alto, 0.3f) : V(0.3f, alto, largo));
            var m = B.Mat("cerco", new Color(0.3f, 0.27f, 0.25f), 0.45f);
            var oxido = B.Mat("cerco_oxido", new Color(0.37f, 0.2f, 0.11f), 0.2f);
            var caño = MallaProcedural.Cilindro(0.2f, alto, 6);
            for (float t = 0.2f; t < largo; t += 0.42f)
                Pieza("Chapa", caño, B.azar.Next(5) == 0 ? oxido : m, a + d / largo * t + V(0, alto * 0.5f + Azar(-0.08f, 0.08f), 0), V(Azar(-1.5f, 1.5f), 0, Azar(-1.5f, 1.5f)), V(1f, 1f, 0.5f));
            Vara(a + V(0, alto + 0.1f, 0), b + V(0, alto + 0.1f, 0), 0.04f, B.Metal);
        }

        // tipo 0: cerrado con techo curvo; 1: tanque; 2: tolva con sal.
        public static void Vagon(Vector3 p, float giro, int tipo, Color color)
        {
            var g = new GameObject("Vagon").transform;
            g.SetParent(B.arena, false); g.localPosition = p; g.localRotation = Quaternion.Euler(0f, giro, 0f);
            Tope("TopeDeVagon", p + V(0, 1.7f, 0), V(2.7f, 3.4f, 9.2f), giro);
            var m = B.Mat("vagon_" + ColorUtility.ToHtmlStringRGB(color), color, 0.35f);
            Pieza("Chasis", MallaProcedural.Caja(V(2.4f, 0.25f, 9.2f), 0.08f), B.Oscuro, V(0, 1.02f, 0), null, null, g);
            foreach (var z in new[] { -3.4f, -2.1f, 2.1f, 3.4f })
                foreach (var x in new[] { -0.95f, 0.95f })
                {
                    Pieza("Rueda", MallaProcedural.Cilindro(0.5f, 0.2f, 12), B.Oscuro, V(x, 0.55f, z), V(0, 0, 90), null, g);
                    Pieza("Cubo", MallaProcedural.Cilindro(0.18f, 0.26f, 8), B.Metal, V(x, 0.55f, z), V(0, 0, 90), null, g);
                }
            foreach (var z in new[] { -4.9f, 4.9f }) Pieza("Enganche", MallaProcedural.Capsula(0.14f, 0.8f, 8, 2), B.Metal, V(0, 1f, z), V(90, 0, 0), null, g);
            if (tipo == 1)
            {
                Pieza("Tanque", MallaProcedural.Capsula(1.3f, 8.8f, 16, 4), m, V(0, 2.4f, 0), V(90, 0, 0), null, g);
                foreach (var z in new[] { -2.6f, 0f, 2.6f }) Pieza("Zuncho", MallaProcedural.Anillo(1.32f, 0.08f, 20), B.Oscuro, V(0, 2.4f, z), V(90, 0, 0), null, g);
                Pieza("Domo", MallaProcedural.Cupula(0.55f, 10, 3), m, V(0, 3.65f, 0), null, null, g);
            }
            else if (tipo == 2)
            {
                foreach (var s in new[] { -1f, 1f })
                {
                    Pieza("Costado", MallaProcedural.Caja(V(0.14f, 1.9f, 8.8f), 0.05f), m, V(s * 1.25f, 2f, 0), V(0, 0, -s * 14f), null, g);
                    Pieza("Testero", MallaProcedural.Caja(V(2.6f, 1.6f, 0.14f), 0.05f), m, V(0, 2f, s * 4.4f), V(s * 16f, 0, 0), null, g);
                }
                for (int i = -2; i <= 2; i++) Pieza("Sal", MallaProcedural.TroncoDeCono(1.25f, 0.2f, 1.2f, 7), B.Sal, V(0, 2.9f, i * 1.7f), V(0, i * 37f, 0), null, g);
            }
            else
            {
                Pieza("Caja", MallaProcedural.Caja(V(2.6f, 2.2f, 8.8f), 0.18f), m, V(0, 2.25f, 0), null, null, g);
                Pieza("Techo", MallaProcedural.Capsula(1.3f, 9f, 14, 3), B.Metal, V(0, 3.3f, 0), V(90, 0, 0), V(1f, 1f, 0.4f), g);
                for (int i = -4; i <= 4; i++)
                    foreach (var s in new[] { -1.34f, 1.34f }) Pieza("Nervio", MallaProcedural.Cilindro(0.05f, 2.1f, 6), B.Oscuro, V(s, 2.25f, i * 1.05f), null, null, g);
                foreach (var s in new[] { -1.36f, 1.36f }) Pieza("Corredera", MallaProcedural.Caja(V(0.08f, 1.9f, 2f), 0.03f), B.Oscuro, V(s, 2.15f, 0.6f), null, null, g);
            }
        }

        public static Light Locomotora(Vector3 p)
        {
            var verde = B.Mat("loco", new Color(0.13f, 0.34f, 0.27f), 0.55f);
            Tope("TopeDeLocomotora", p + V(0, 1.8f, 0), V(3f, 3.6f, 13f));
            Pieza("Bastidor", MallaProcedural.Caja(V(2.8f, 0.4f, 12.6f), 0.12f), B.Oscuro, p + V(0, 1.15f, 0));
            foreach (var z in new[] { -4.6f, -3.1f, -1.6f, 2f, 3.5f, 5f })
                foreach (var x in new[] { -1.15f, 1.15f }) Rueda(p + V(x, 0.62f, z), z > 0 ? 0.6f : 0.68f);
            Pieza("Caldera", MallaProcedural.Capsula(1.15f, 8.6f, 18, 4), verde, p + V(0, 2.45f, -1.2f), V(90, 0, 0));
            foreach (var z in new[] { -4.2f, -2f, 0.2f, 2.2f }) Pieza("Zuncho", MallaProcedural.Anillo(1.17f, 0.09f, 22), B.Amarillo, p + V(0, 2.45f, z), V(90, 0, 0));
            Pieza("Chimenea", MallaProcedural.TroncoDeCono(0.28f, 0.45f, 1.1f, 12), B.Oscuro, p + V(0, 3.9f, -4.4f));
            Pieza("Domo", MallaProcedural.Cupula(0.55f, 12, 3), B.Amarillo, p + V(0, 3.5f, -1.8f));
            Pieza("Cabina", MallaProcedural.Caja(V(2.8f, 2.4f, 3.4f), 0.3f), verde, p + V(0, 2.55f, 4.4f));
            TechoCurvo(p + V(0, 3.75f, 4.4f), 3.2f, 3.9f, 0.6f, B.Oscuro);
            foreach (var x in new[] { -1.43f, 1.43f })
            {
                Pieza("Ventanilla", MallaProcedural.Caja(V(0.05f, 0.8f, 1.2f), 0.02f), B.VentanaEncendida, p + V(x, 3f, 4.2f));
                Vara(p + V(x, 1.6f, -5f), p + V(x, 1.6f, 2.4f), 0.06f, B.Amarillo);
                Vara(p + V(x * 0.92f, 0.62f, -4.6f), p + V(x * 0.92f, 0.62f, -1.6f), 0.07f, B.Metal);
            }
            Pieza("Miriñaque", MallaProcedural.Cuna(V(2.9f, 0.9f, 1.2f)), B.Rojo, p + V(0, 0.65f, -6.7f), V(0, 180, 0));
            Pieza("Faro", MallaProcedural.Capsula(0.3f, 0.7f, 12, 3), B.VentanaEncendida, p + V(0, 3.4f, -5.7f), V(90, 0, 0));
            B.Letrero("M-14  MERIDIANA", p + V(-1.46f, 2.1f, 4.4f), 90f, 0.24f, new Color(1f, 0.85f, 0.4f), 3f);
            var faro = B.Luz(p + V(0, 3.4f, -7f), new Color(1f, 0.9f, 0.6f), 3.5f, 18f);
            faro.name = "FaroDeLaLocomotora";
            return faro;
        }

        public static void MontonDeSal(Vector3 p, float radio)
        {
            Pieza("MontonDeSal", MallaProcedural.TroncoDeCono(radio, radio * 0.06f, radio * 0.85f, 9), B.Sal, p + V(0, radio * 0.42f, 0), V(0, Azar(0f, 40f), 0));
            Pieza("MontonDeSal", MallaProcedural.TroncoDeCono(radio * 0.6f, radio * 0.05f, radio * 0.55f, 7), B.Sal, p + V(radio * 0.6f, radio * 0.26f, radio * 0.3f), V(0, Azar(0f, 50f), 0));
            if (Mathf.Abs(p.x) < 30f) Tope("TopeDeSal", p + V(0, 0.5f, 0), V(radio * 1.2f, 1f, radio * 1.2f), 45f);
        }

        // ------------------------------------------------------------ mina
        static Material Piedra(int i) => B.Mat("roca" + i, i == 0 ? new Color(0.46f, 0.39f, 0.35f) : i == 1 ? new Color(0.38f, 0.35f, 0.40f) : new Color(0.54f, 0.45f, 0.38f));

        public static void Bloque(Transform padre, Vector3 pos, float radio)
        {
            var m = MallaProcedural.TroncoDeCono(radio, radio * 0.55f, radio * 1.5f, 5 + B.azar.Next(3));
            Pieza("Roca", m, Piedra(B.azar.Next(3)), pos, V(Azar(-22f, 22f), Azar(0f, 90f), Azar(-22f, 22f)), null, padre);
        }

        // Pared de roca de 'base' hacia arriba: tope recto invisible y bloques irregulares que la tapan.
        public static void Roca(float x0, float z0, float x1, float z1, float piso, float alto = 5.2f)
        {
            var a = V(x0, piso, z0); var b = V(x1, piso, z1);
            VestuarioZombi.AnotarRoca(a, b);
            var d = b - a; float largo = d.magnitude;
            bool enX = Mathf.Abs(d.x) > Mathf.Abs(d.z);
            Tope("Roca", (a + b) * 0.5f + V(0, alto * 0.5f, 0), enX ? V(largo + 0.6f, alto, 0.7f) : V(0.7f, alto, largo + 0.6f));
            for (float t = 0f; t <= largo; t += 0.9f)
            {
                var p = a + d / largo * t;
                for (float y = 0.5f; y < alto; y += 1.15f) Bloque(B.arena, p + V(Azar(-0.2f, 0.2f), y + Azar(-0.3f, 0.3f), Azar(-0.2f, 0.2f)), Azar(0.6f, 0.9f));
            }
        }

        // Cara del banco alto (el que sube el montacargas): bloques sobre el escalon.
        public static void Frente(float x0, float x1, float z, float alto)
        {
            for (float x = x0; x <= x1; x += 1f)
                for (float y = 0.4f; y < alto - 0.4f; y += 1.05f)
                    if (Mathf.Abs(x) > 1.9f) Bloque(B.arena, V(x, y, z + 0.1f), Azar(0.45f, 0.65f));
            for (float y = 0f; y < alto; y += 0.5f) Vara(V(-0.4f, y, z - 0.08f), V(0.4f, y, z - 0.08f), 0.04f, B.Madera);
        }

        // Entibado: dos puntales y un cabezal en arco.
        public static void Arco(float z, float medio, float piso, float alto)
        {
            var antes = V(-medio, piso + alto * 0.62f, z);
            foreach (var s in new[] { -1f, 1f }) Vara(V(s * medio, piso, z), V(s * medio, piso + alto * 0.62f, z), 0.17f, B.Madera);
            for (int i = 1; i <= 8; i++)
            {
                float a = Mathf.PI * i / 8f;
                var p = V(-Mathf.Cos(a) * medio, piso + alto * 0.62f + Mathf.Sin(a) * alto * 0.38f, z);
                Vara(antes, p, 0.15f, B.Madera);
                antes = p;
            }
        }

        public static void Estalactita(Vector3 p, float largo) =>
            Pieza("Estalactita", MallaProcedural.TroncoDeCono(largo * 0.22f, 0.01f, largo, 5), Piedra(B.azar.Next(3)), p, V(180f + Azar(-6f, 6f), Azar(0f, 90f), Azar(-6f, 6f)));

        public static void Lampara(Vector3 p)
        {
            Pieza("Lampara", MallaProcedural.Capsula(0.12f, 0.32f, 8, 2), B.VentanaEncendida, p);
            Pieza("Pantalla", MallaProcedural.TroncoDeCono(0.3f, 0.06f, 0.2f, 10), B.Oscuro, p + V(0, 0.24f, 0));
            Vara(p + V(0, 0.3f, 0), p + V(0, 1.4f, 0), 0.015f, B.Oscuro);
            B.Luz(p + V(0, -0.3f, 0), new Color(1f, 0.72f, 0.42f), 3.4f, 13f);
        }

        public static void Vagoneta(Vector3 p, float giro)
        {
            var g = new GameObject("Vagoneta").transform;
            g.SetParent(B.arena, false); g.localPosition = p; g.localRotation = Quaternion.Euler(0f, giro, 0f);
            var oxido = B.Mat("vagoneta", new Color(0.4f, 0.23f, 0.12f), 0.3f);
            Pieza("Batea", MallaProcedural.Revolucion(8, new Vector2(0.45f, 0f), new Vector2(0.75f, 0.35f), new Vector2(0.85f, 0.75f)), oxido, V(0, 0.45f, 0), null, V(1f, 1f, 1.3f), g);
            for (int i = 0; i < 6; i++) Pieza("Sal", MallaProcedural.TroncoDeCono(0.28f, 0.02f, 0.45f, 5), B.Sal, V(Azar(-0.4f, 0.4f), 1.15f, Azar(-0.6f, 0.6f)), V(0, i * 60f, 0), null, g);
            foreach (var x in new[] { -0.62f, 0.62f })
                foreach (var z in new[] { -0.55f, 0.55f }) Pieza("Rueda", MallaProcedural.Cilindro(0.24f, 0.12f, 10), B.Oscuro, V(x, 0.24f, z), V(0, 0, 90), null, g);
            Tope("TopeDeVagoneta", p + V(0, 0.65f, 0), V(1.6f, 1.3f, 2.1f), giro);
        }

        // Torno de mano: tambor con cuerda, caballete y manivela. Devuelve el punto de uso (se opera desde -Z).
        public static Transform Torno(Vector3 p)
        {
            var t = new GameObject("Torno").transform;
            t.SetParent(B.arena, false); t.localPosition = p;
            Pieza("Tambor", MallaProcedural.Cilindro(0.28f, 0.9f, 12), B.Madera, V(0, 0, 0.1f), V(0, 0, 90), null, t);
            Pieza("Cuerda", MallaProcedural.Cilindro(0.31f, 0.4f, 12), B.Mat("cuerda", new Color(0.6f, 0.5f, 0.3f)), V(0, 0, 0.1f), V(0, 0, 90), null, t);
            foreach (var x in new[] { -0.52f, 0.52f }) Pieza("Caballete", MallaProcedural.TroncoDeCono(0.14f, 0.07f, 1.2f, 6), B.Metal, V(x, -0.5f, 0.1f), null, null, t);
            Pieza("Manivela", MallaProcedural.Anillo(0.34f, 0.05f, 16), B.Rojo, V(0.68f, 0, 0.1f), V(0, 0, 90), null, t);
            return t;
        }
    }
}
