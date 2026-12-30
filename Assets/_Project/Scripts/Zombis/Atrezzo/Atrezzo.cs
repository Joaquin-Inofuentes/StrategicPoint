using System.Collections.Generic;
using UnityEngine;
using SP.Enemigos;
using S = SP.Zombis.Lienzo.Superficie;

namespace SP.Zombis
{
    // Piezas de decorado armadas por codigo (originales) sobre un Lienzo. Ninguna choca ni tapa caminos: las grandes van contra las
    // paredes o fuera de la zona jugable.
    public sealed partial class Atrezzo
    {
        public readonly Lienzo Lienzo = new Lienzo();
        readonly System.Random azar;
        // Lugares que no se pueden tapar (carteles, cosas que se usan, puertas): centro y radio.
        readonly List<Vector4> reservas = new List<Vector4>();

        public Atrezzo(int semilla) => azar = new System.Random(semilla);

        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        float R(float a, float b) => a + (float)azar.NextDouble() * (b - a);
        int N(int n) => azar.Next(n);
        T Uno<T>(params T[] v) => v[azar.Next(v.Length)];
        static Color C(float r, float g, float b) => new Color(r, g, b);

        // ------------------------------------------------------------ colores
        static readonly Color Madera = C(0.45f, 0.31f, 0.18f), MaderaClara = C(0.62f, 0.48f, 0.28f), Metal = C(0.46f, 0.49f, 0.52f), Oscuro = C(0.14f, 0.14f, 0.16f),
            Goma = C(0.09f, 0.09f, 0.10f), Blanco = C(0.84f, 0.83f, 0.78f), Rojo = C(0.66f, 0.17f, 0.12f), Amarillo = C(0.90f, 0.66f, 0.10f), Naranja = C(0.92f, 0.42f, 0.08f),
            Azul = C(0.18f, 0.36f, 0.55f), Verde = C(0.25f, 0.45f, 0.25f), Oliva = C(0.36f, 0.40f, 0.22f), Oxido = C(0.52f, 0.28f, 0.14f), Hormigon = C(0.52f, 0.51f, 0.48f),
            Sal = C(0.88f, 0.90f, 0.93f), Pasto = C(0.46f, 0.44f, 0.22f), PastoVerde = C(0.31f, 0.43f, 0.22f), Corteza = C(0.28f, 0.20f, 0.14f), Ladrillo = C(0.55f, 0.27f, 0.19f),
            Carton = C(0.60f, 0.46f, 0.28f), Arpillera = C(0.60f, 0.52f, 0.34f), Vidrio = C(0.20f, 0.28f, 0.38f), LuzCalida = C(0.85f, 0.62f, 0.30f), LuzFria = C(0.45f, 0.72f, 0.80f);

        // ------------------------------------------------------------ primitivas
        Mesh Cubo => MallaProcedural.Caja(Vector3.one);
        static Mesh Tronco(float tope, int lados) => MallaProcedural.TroncoDeCono(1f, tope, 1f, lados);

        public void Caja(Vector3 p, Vector3 tam, Color c, Vector3 giro = default, S s = S.Mate, bool sombra = false) =>
            Lienzo.Sumar(Cubo, Matrix4x4.TRS(p, Quaternion.Euler(giro), tam), c, s, sombra);

        // Caja girada en Y: 'pos' local respecto de 'centro' (para armar muebles y vehiculos).
        void Local(Vector3 centro, float giro, Vector3 pos, Vector3 tam, Color c, float inclina = 0f, S s = S.Mate, bool sombra = false) =>
            Caja(centro + Quaternion.Euler(0f, giro, 0f) * pos, tam, c, V(inclina, giro, 0f), s, sombra);

        public void Cono(Vector3 p, float abajo, float arriba, float alto, Color c, int lados = 8, Vector3 giro = default, S s = S.Mate, bool sombra = false)
        {
            float tope = Mathf.Round(arriba / Mathf.Max(0.001f, abajo) * 20f) / 20f;
            Lienzo.Sumar(Tronco(tope, lados), Matrix4x4.TRS(p, Quaternion.Euler(giro), V(abajo, alto, abajo)), c, s, sombra);
        }

        public void Vara(Vector3 a, Vector3 b, float radio, Color c, int lados = 5, S s = S.Mate)
        {
            var d = b - a;
            if (d.sqrMagnitude < 1e-5f) return;
            Lienzo.Sumar(Tronco(1f, lados), Matrix4x4.TRS((a + b) * 0.5f, Quaternion.FromToRotation(Vector3.up, d.normalized), V(radio, d.magnitude, radio)), c, s);
        }

        void Aro(Vector3 p, float radio, float grosor, Color c, Vector3 giro = default, int lados = 12) =>
            Lienzo.Sumar(MallaProcedural.Anillo(radio, grosor, lados), Matrix4x4.TRS(p, Quaternion.Euler(giro), Vector3.one), c);

        public void Cable(Vector3 a, Vector3 b, float caida, float radio = 0.015f)
        {
            var antes = a;
            for (int i = 1; i <= 6; i++)
            {
                float k = i / 6f;
                var p = Vector3.Lerp(a, b, k) + Vector3.down * (caida * 4f * k * (1f - k));
                Vara(antes, p, radio, Oscuro, 3);
                antes = p;
            }
        }

        public void Reservar(Vector3 p, float radio) => reservas.Add(new Vector4(p.x, p.y, p.z, radio));

        public bool Libre(Vector3 p, float margen = 0f)
        {
            foreach (var r in reservas)
                if (new Vector2(p.x - r.x, p.z - r.z).magnitude < r.w + margen && Mathf.Abs(p.y - r.y) < 3f) return false;
            return true;
        }

        // ------------------------------------------------------------ vegetacion y suelo
        public void Mata(Vector3 p, float alto, Color c)
        {
            for (int i = 0; i < 7; i++)
            {
                float a = i * 0.9f + R(0f, 1f), r = R(0.02f, 0.16f);
                var pie = p + V(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r);
                Vara(pie, pie + V(Mathf.Cos(a) * alto * R(0.2f, 0.6f), alto * R(0.6f, 1.1f), Mathf.Sin(a) * alto * R(0.2f, 0.6f)), 0.012f, c, 3);
            }
        }

        public void Arbusto(Vector3 p, float radio, Color c)
        {
            for (int i = 0; i < 6; i++)
            {
                float a = i * 1.05f, d = i == 0 ? 0f : radio * 0.6f, t = radio * R(0.45f, 0.75f);
                Cono(p + V(Mathf.Cos(a) * d, t * 0.6f, Mathf.Sin(a) * d), t, t * 0.35f, t * 1.4f, Color.Lerp(c, Pasto, R(0f, 0.6f)), 6, V(R(-15f, 15f), R(0f, 90f), R(-15f, 15f)));
            }
        }

        public void Arbol(Vector3 p, float alto)
        {
            var copa = p + V(R(-0.4f, 0.4f), alto * 0.62f, R(-0.4f, 0.4f));
            Vara(p, copa, alto * 0.045f, Corteza);
            for (int i = 0; i < 6; i++)
            {
                float a = i * 1.05f + R(0f, 0.6f);
                var desde = Vector3.Lerp(p, copa, R(0.55f, 1f));
                var hasta = desde + V(Mathf.Cos(a) * alto * 0.28f, alto * R(0.12f, 0.36f), Mathf.Sin(a) * alto * 0.28f);
                Vara(desde, hasta, alto * 0.018f, Corteza, 4);
                Vara(Vector3.Lerp(desde, hasta, 0.6f), hasta + V(R(-0.4f, 0.4f), R(0.1f, 0.5f), R(-0.4f, 0.4f)), alto * 0.008f, Corteza, 3);
            }
        }

        public void Pino(Vector3 p, float alto)
        {
            Vara(p, p + V(0, alto * 0.3f, 0), alto * 0.04f, Corteza);
            var verde = Color.Lerp(C(0.16f, 0.29f, 0.22f), C(0.25f, 0.36f, 0.22f), R(0f, 1f));
            for (int i = 0; i < 3; i++)
                Cono(p + V(0, alto * (0.38f + 0.22f * i), 0), alto * (0.26f - 0.06f * i), 0.02f, alto * 0.34f, verde, 7, default, S.Mate, true);
        }

        public void Cactus(Vector3 p, float alto)
        {
            var c = C(0.30f, 0.43f, 0.24f);
            Cono(p + V(0, alto * 0.5f, 0), 0.17f, 0.14f, alto, c, 8, default, S.Mate, true);
            Cono(p + V(0, alto + 0.05f, 0), 0.14f, 0.03f, 0.12f, c);
            for (int s = -1; s <= 1; s += 2)
            {
                float h = alto * R(0.35f, 0.6f);
                Vara(p + V(0, h, 0), p + V(s * 0.42f, h, 0), 0.09f, c, 7);
                Vara(p + V(s * 0.42f, h - 0.04f, 0), p + V(s * 0.42f, h + alto * R(0.2f, 0.4f), 0), 0.09f, c, 7);
            }
        }

        public void Junco(Vector3 p)
        {
            for (int i = 0; i < 6; i++)
            {
                var pie = p + V(R(-0.3f, 0.3f), 0, R(-0.3f, 0.3f));
                var punta = pie + V(R(-0.15f, 0.15f), R(0.7f, 1.5f), R(-0.15f, 0.15f));
                Vara(pie, punta, 0.015f, PastoVerde, 3);
                if (i % 2 == 0) Vara(punta, punta + V(0, 0.2f, 0), 0.04f, Corteza, 5);
            }
        }

        public void Hiedra(Vector3 pie, Vector3 normal, float alto)
        {
            var lado = Vector3.Cross(Vector3.up, normal);
            float x = 0f;
            for (float y = 0.1f; y < alto; y += 0.16f)
            {
                x += R(-0.14f, 0.14f);
                for (int i = 0; i < 2; i++)
                {
                    var p = pie + lado * (x + R(-0.25f, 0.25f) * (1f - y / alto)) + Vector3.up * (y + R(-0.08f, 0.08f));
                    Caja(p + normal * 0.03f, V(0.12f, 0.1f, 0.02f), Color.Lerp(PastoVerde, Pasto, R(0f, 0.7f)), V(R(-20f, 20f), Rumbo(normal), R(0f, 90f)));
                }
            }
        }

        static float Rumbo(Vector3 d) => Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;

        public void Piedra(Vector3 p, float t, Color c, bool sombra = false) =>
            Cono(p, t, t * R(0.35f, 0.7f), t * R(0.8f, 1.5f), c, 5 + N(3), V(R(-30f, 30f), R(0f, 360f), R(-30f, 30f)), S.Mate, sombra);

        public void Escombros(Vector3 p, float radio, Color c)
        {
            for (int i = 0; i < 12; i++)
            {
                float a = R(0f, 6.28f), r = R(0f, radio);
                var q = p + V(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r);
                if (i % 3 == 0) Caja(q + V(0, 0.06f, 0), V(0.3f, 0.12f, 0.14f), Ladrillo, V(R(-15f, 15f), R(0f, 180f), R(-15f, 15f)));
                else Piedra(q + V(0, 0.05f, 0), R(0.07f, 0.22f) * (1f - 0.5f * r / Mathf.Max(0.1f, radio)), Color.Lerp(c, Oscuro, R(0f, 0.3f)));
            }
            Vara(p + V(-radio * 0.6f, 0.05f, 0), p + V(radio * 0.4f, 0.4f, radio * 0.3f), 0.025f, Oxido, 4);
        }

        public void Tablas(Vector3 p)
        {
            for (int i = 0; i < 4; i++) Caja(p + V(R(-0.3f, 0.3f), 0.03f + 0.035f * i, R(-0.3f, 0.3f)), V(R(1f, 1.7f), 0.04f, 0.14f), Uno(Madera, MaderaClara), V(0, R(0f, 180f), R(-4f, 4f)));
        }

        public void Hojarasca(Vector3 p, Color c) =>
            Caja(p + V(0, 0.012f + R(0f, 0.004f), 0), V(R(0.1f, 0.24f), 0.008f, R(0.1f, 0.3f)), c, V(0, R(0f, 360f), 0));

        // ------------------------------------------------------------ objetos
        public void Bolsas(Vector3 p, int n = 4)
        {
            for (int i = 0; i < n; i++)
            {
                var q = p + V(R(-0.4f, 0.4f), 0, R(-0.3f, 0.3f));
                var c = Uno(Oscuro, C(0.18f, 0.26f, 0.2f), C(0.26f, 0.26f, 0.3f));
                Cono(q + V(0, 0.19f, 0), 0.24f, 0.11f, 0.38f, c, 7, V(R(-8f, 8f), R(0f, 90f), R(-8f, 8f)), S.Brillo);
                Cono(q + V(0, 0.42f, 0), 0.05f, 0.09f, 0.1f, c, 6);
            }
        }

        public void Tambor(Vector3 p, Color c, bool tumbado = false)
        {
            var giro = tumbado ? V(90f, R(0f, 180f), 0f) : Vector3.zero;
            var centro = p + V(0, tumbado ? 0.3f : 0.45f, 0);
            Cono(centro, 0.3f, 0.3f, 0.9f, c, 10, giro, S.Brillo, true);
            var q = Quaternion.Euler(giro);
            foreach (float y in new[] { -0.3f, 0f, 0.3f }) Aro(centro + q * V(0, y, 0), 0.31f, 0.03f, Oscuro, giro, 10);
        }

        public void Neumaticos(Vector3 p, int n)
        {
            for (int i = 0; i < n; i++) Aro(p + V(R(-0.05f, 0.05f), 0.13f + 0.22f * i, R(-0.05f, 0.05f)), 0.3f, 0.2f, Goma);
        }

        public void Pallet(Vector3 p, float giro, int pisos = 1)
        {
            for (int k = 0; k < pisos; k++)
            {
                var c = p + V(0, k * 0.17f, 0);
                for (int i = -1; i <= 1; i++) Local(c, giro, V(i * 0.45f, 0.05f, 0), V(0.1f, 0.1f, 1f), Madera);
                for (int i = -2; i <= 2; i++) Local(c, giro, V(0, 0.12f, i * 0.22f), V(1.1f, 0.035f, 0.14f), MaderaClara);
            }
        }

        public void Caja3(Vector3 p, float lado, float giro, Color c)
        {
            Local(p, giro, V(0, lado * 0.5f, 0), V(lado, lado, lado), c, 0f, S.Mate, true);
            Local(p, giro, V(0, lado * 0.5f, 0), V(lado + 0.02f, lado * 0.14f, lado + 0.02f), Color.Lerp(c, Oscuro, 0.35f));
            Local(p, giro, V(0, lado + 0.005f, 0), V(lado * 0.16f, 0.01f, lado * 0.98f), Color.Lerp(c, Oscuro, 0.5f));
        }

        public void Pila(Vector3 p, float giro, Color c)
        {
            Caja3(p, 0.8f, giro, c);
            Caja3(p + Quaternion.Euler(0, giro, 0) * V(0.85f, 0, 0.05f), 0.65f, giro + R(-12f, 12f), c);
            Caja3(p + V(0, 0.8f, 0), 0.55f, giro + R(-30f, 30f), c);
        }

        public void Sacos(Vector3 p, float giro, int largo, Color c)
        {
            for (int y = 0; y < 3; y++)
                for (int i = 0; i < largo - y; i++)
                    Local(p, giro, V((i - (largo - y - 1) * 0.5f) * 0.62f, 0.13f + 0.24f * y, 0f), V(0.58f, 0.23f, 0.36f), Color.Lerp(c, Oscuro, R(0f, 0.18f)), R(-5f, 5f), S.Mate, true);
        }

        void Rueda(Vector3 centro, float giro, Vector3 pos, float radio, float ancho)
        {
            var p = centro + Quaternion.Euler(0f, giro, 0f) * pos;
            Cono(p, radio, radio, ancho, Goma, 10, V(0, giro, 90f));
            Cono(p, radio * 0.45f, radio * 0.45f, ancho + 0.03f, Metal, 8, V(0, giro, 90f), S.Brillo);
        }

        // Auto, camioneta (tipo 1) o colectivo (tipo 2); 'roto' los deja sin una rueda y con el capot abierto. Frente hacia +Z local.
        public void Vehiculo(Vector3 p, float giro, Color color, int tipo = 0, bool roto = false)
        {
            float largo = tipo == 2 ? 8.2f : 4f, alto = tipo == 2 ? 2.1f : 0.6f, ancho = tipo == 2 ? 2.3f : 1.8f;
            var vidrio = Vidrio;
            Local(p, giro, V(0, 0.55f + alto * 0.5f, 0), V(ancho, alto, largo), color, 0f, S.Brillo, true);
            Local(p, giro, V(0, 0.55f, 0), V(ancho + 0.08f, 0.2f, largo + 0.2f), Oscuro);
            if (tipo == 2)
            {
                for (float z = -3.3f; z <= 3f; z += 1.05f)
                    foreach (float x in new[] { -1.16f, 1.16f }) Local(p, giro, V(x, 2.05f, z), V(0.03f, 0.75f, 0.85f), N(4) == 0 ? Oscuro : vidrio, 0f, S.Brillo);
                Local(p, giro, V(0, 2.02f, 4.11f), V(2f, 0.9f, 0.03f), vidrio, 0f, S.Brillo);
                Local(p, giro, V(0, 2.73f, 0), V(2.1f, 0.16f, 7.8f), Blanco, 0f, S.Mate);
                Local(p, giro, V(0, 1.35f, 0), V(ancho + 0.03f, 0.18f, largo + 0.02f), Blanco);
            }
            else
            {
                float cz = tipo == 1 ? 0.55f : -0.25f, cl = tipo == 1 ? 1.5f : 2f;
                Local(p, giro, V(0, 1.4f, cz), V(1.66f, 0.55f, cl), vidrio, 0f, S.Brillo, true);
                Local(p, giro, V(0, 1.72f, cz), V(1.7f, 0.1f, cl * 0.82f), color, 0f, S.Brillo);
                foreach (float x in new[] { -0.84f, 0.84f })
                    foreach (float z in new[] { -cl * 0.46f, 0f, cl * 0.46f }) Local(p, giro, V(x, 1.4f, cz + z), V(0.08f, 0.58f, 0.09f), color);
                if (tipo == 1)
                {
                    foreach (float x in new[] { -0.85f, 0.85f }) Local(p, giro, V(x, 1.28f, -1.15f), V(0.1f, 0.3f, 1.7f), color);
                    Local(p, giro, V(0, 1.28f, -1.98f), V(1.8f, 0.3f, 0.08f), color);
                    Caja3(p + Quaternion.Euler(0, giro, 0) * V(-0.3f, 1.15f, -1.2f), 0.55f, giro + 20f, Carton);
                }
                if (roto) Local(p, giro, V(0, 1.55f, 1.75f), V(1.6f, 0.06f, 0.9f), color, -48f, S.Brillo);
            }
            foreach (float x in new[] { -ancho * 0.5f, ancho * 0.5f })
                foreach (float z in new[] { -largo * 0.33f, largo * 0.33f })
                {
                    if (roto && x > 0f && z > 0f) continue;
                    Rueda(p, giro, V(x, tipo == 2 ? 0.5f : 0.38f, z), tipo == 2 ? 0.5f : 0.38f, 0.26f);
                }
            foreach (float x in new[] { -ancho * 0.32f, ancho * 0.32f })
            {
                Local(p, giro, V(x, 0.85f, largo * 0.5f + 0.01f), V(0.28f, 0.14f, 0.04f), Blanco, 0f, S.Brillo);
                Local(p, giro, V(x, 0.85f, -largo * 0.5f - 0.01f), V(0.28f, 0.12f, 0.04f), Rojo, 0f, S.Brillo);
            }
            Hojarasca(p + Quaternion.Euler(0, giro, 0) * V(ancho, 0, R(-1f, 1f)), Metal);
        }

        public void Bicicleta(Vector3 p, float giro, Color c)
        {
            var q = Quaternion.Euler(0f, giro, 0f);
            Vector3 P(float z, float y) => p + q * V(0, y, z);
            foreach (float z in new[] { -0.52f, 0.52f }) Aro(P(z, 0.33f), 0.31f, 0.045f, Goma, V(0, giro, 90f), 14);
            Vara(P(-0.52f, 0.33f), P(-0.15f, 0.72f), 0.022f, c); Vara(P(-0.15f, 0.72f), P(0.38f, 0.74f), 0.022f, c);
            Vara(P(-0.15f, 0.72f), P(0.02f, 0.34f), 0.022f, c); Vara(P(0.02f, 0.34f), P(0.38f, 0.74f), 0.022f, c);
            Vara(P(-0.52f, 0.33f), P(0.02f, 0.34f), 0.018f, c); Vara(P(0.52f, 0.33f), P(0.36f, 0.9f), 0.022f, c);
            Caja(P(-0.18f, 0.8f), V(0.09f, 0.04f, 0.22f), Oscuro, V(0, giro, 0));
            Caja(P(0.36f, 0.92f), V(0.48f, 0.035f, 0.035f), Oscuro, V(0, giro, 0));
        }

        public void Carretilla(Vector3 p, float giro, Color c)
        {
            Local(p, giro, V(0, 0.45f, 0), V(0.65f, 0.28f, 0.9f), c, 0f, S.Mate, true);
            Rueda(p, giro, V(0, 0.18f, 0.55f), 0.18f, 0.1f);
            foreach (float x in new[] { -0.26f, 0.26f }) { Local(p, giro, V(x, 0.45f, -0.65f), V(0.05f, 0.05f, 0.55f), Madera); Local(p, giro, V(x, 0.18f, -0.35f), V(0.05f, 0.36f, 0.05f), Oscuro); }
        }

        public void CarroDeCompras(Vector3 p, float giro)
        {
            foreach (float y in new[] { 0.45f, 0.72f, 0.95f })
            {
                foreach (float x in new[] { -0.25f, 0.25f }) Local(p, giro, V(x, y, 0), V(0.025f, 0.025f, 0.8f), Metal, 0f, S.Brillo);
                foreach (float z in new[] { -0.4f, 0.4f }) Local(p, giro, V(0, y, z), V(0.52f, 0.025f, 0.025f), Metal, 0f, S.Brillo);
            }
            foreach (float x in new[] { -0.25f, 0.25f })
                foreach (float z in new[] { -0.36f, -0.12f, 0.12f, 0.36f }) Local(p, giro, V(x, 0.7f, z), V(0.02f, 0.5f, 0.02f), Metal);
            foreach (float x in new[] { -0.24f, 0.24f })
                foreach (float z in new[] { -0.32f, 0.32f }) { Local(p, giro, V(x, 0.26f, z), V(0.025f, 0.4f, 0.025f), Metal); Rueda(p, giro, V(x, 0.07f, z), 0.07f, 0.05f); }
            Local(p, giro, V(0, 1.06f, -0.47f), V(0.55f, 0.05f, 0.05f), Rojo);
        }

        public void Banco(Vector3 p, float giro)
        {
            foreach (float x in new[] { -0.75f, 0.75f }) { Local(p, giro, V(x, 0.23f, 0), V(0.08f, 0.46f, 0.45f), Oscuro); Local(p, giro, V(x, 0.66f, -0.2f), V(0.08f, 0.45f, 0.06f), Oscuro); }
            for (int i = 0; i < 3; i++) Local(p, giro, V(0, 0.47f, -0.14f + 0.14f * i), V(1.7f, 0.05f, 0.11f), Madera);
            for (int i = 0; i < 2; i++) Local(p, giro, V(0, 0.68f + 0.16f * i, -0.23f), V(1.7f, 0.11f, 0.05f), Madera);
        }

        public void Silla(Vector3 p, float giro, Color c, bool caida = false)
        {
            if (caida)
            {
                Local(p, giro, V(0, 0.06f, 0), V(0.45f, 0.08f, 0.5f), c);
                Local(p, giro, V(0, 0.28f, -0.22f), V(0.45f, 0.45f, 0.06f), c, -15f);
                for (int i = 0; i < 2; i++) Local(p, giro, V(i == 0 ? -0.18f : 0.18f, 0.06f, 0.45f), V(0.04f, 0.04f, 0.45f), Oscuro);
                return;
            }
            Local(p, giro, V(0, 0.46f, 0), V(0.45f, 0.07f, 0.45f), c);
            Local(p, giro, V(0, 0.76f, -0.2f), V(0.45f, 0.5f, 0.06f), c);
            foreach (float x in new[] { -0.18f, 0.18f })
                foreach (float z in new[] { -0.18f, 0.18f }) Local(p, giro, V(x, 0.22f, z), V(0.045f, 0.44f, 0.045f), Oscuro);
        }

        public void Escritorio(Vector3 p, float giro)
        {
            Local(p, giro, V(0, 0.76f, 0), V(1.5f, 0.06f, 0.75f), MaderaClara, 0f, S.Mate, true);
            Local(p, giro, V(-0.55f, 0.37f, 0), V(0.34f, 0.72f, 0.68f), Metal);
            Local(p, giro, V(0.7f, 0.37f, 0), V(0.05f, 0.72f, 0.68f), Metal);
            Local(p, giro, V(0.15f, 1.04f, 0.12f), V(0.46f, 0.34f, 0.06f), Oscuro);
            Local(p, giro, V(0.15f, 1.04f, 0.085f), V(0.4f, 0.28f, 0.01f), N(3) == 0 ? LuzFria : Vidrio, 0f, N(3) == 0 ? S.Luz : S.Brillo);
            Local(p, giro, V(0.15f, 0.8f, -0.15f), V(0.42f, 0.03f, 0.15f), Oscuro);
            Local(p, giro, V(-0.45f, 0.84f, 0), V(0.22f, 0.1f, 0.3f), Blanco);
        }

        public void Matafuego(Vector3 p)
        {
            Cono(p + V(0, 0.3f, 0), 0.11f, 0.11f, 0.55f, Rojo, 8, default, S.Brillo);
            Cono(p + V(0, 0.64f, 0), 0.05f, 0.03f, 0.13f, Oscuro, 6);
        }

        public void Valija(Vector3 p, float giro, Color c)
        {
            Local(p, giro, V(0, 0.2f, 0), V(0.55f, 0.4f, 0.22f), c, 0f, S.Brillo);
            Local(p, giro, V(0, 0.44f, 0), V(0.2f, 0.06f, 0.05f), Oscuro);
            Local(p, giro, V(0.12f, 0.2f, 0), V(0.05f, 0.42f, 0.24f), Oscuro);
        }

        public void Bidon(Vector3 p, float giro, Color c)
        {
            Local(p, giro, V(0, 0.24f, 0), V(0.34f, 0.48f, 0.17f), c, 0f, S.Brillo);
            Local(p, giro, V(-0.05f, 0.52f, 0), V(0.16f, 0.05f, 0.06f), c);
        }

        public void Cono_(Vector3 p)
        {
            Caja(p + V(0, 0.025f, 0), V(0.42f, 0.05f, 0.42f), Oscuro);
            Cono(p + V(0, 0.34f, 0), 0.16f, 0.03f, 0.6f, Naranja);
            Cono(p + V(0, 0.38f, 0), 0.11f, 0.085f, 0.1f, Blanco);
        }

        public void Valla(Vector3 p, float giro)
        {
            foreach (float x in new[] { -0.75f, 0.75f }) { Local(p, giro, V(x, 0.45f, 0.14f), V(0.06f, 0.95f, 0.06f), Metal, -16f); Local(p, giro, V(x, 0.45f, -0.14f), V(0.06f, 0.95f, 0.06f), Metal, 16f); }
            for (int k = 0; k < 2; k++)
                for (int i = 0; i < 6; i++) Local(p, giro, V(-0.75f + 0.3f * i, 0.55f + 0.3f * k, 0), V(0.3f, 0.16f, 0.04f), (i + k) % 2 == 0 ? Rojo : Blanco);
        }

        // Valla de hormigon (perfil en dos cuerpos).
        public void Jersey(Vector3 p, float giro)
        {
            Local(p, giro, V(0, 0.14f, 0), V(2f, 0.28f, 0.62f), Hormigon, 0f, S.Mate, true);
            Local(p, giro, V(0, 0.55f, 0), V(1.95f, 0.56f, 0.26f), Hormigon, 0f, S.Mate, true);
            Local(p, giro, V(0, 0.62f, 0), V(0.5f, 0.16f, 0.29f), Amarillo);
        }

        // Cartel en un poste: la cara mira a -Z local.
        public void Senal(Vector3 p, float giro, Color fondo, int forma = 0)
        {
            Local(p, giro, V(0, 1.1f, 0), V(0.09f, 2.2f, 0.09f), Metal);
            var c = p + V(0, 2.15f, 0) - Quaternion.Euler(0, giro, 0) * V(0, 0, 0.07f);
            if (forma == 1) Cono(c, 0.46f, 0.46f, 0.05f, fondo, 8, V(90, giro, 0));
            else if (forma == 2) Caja(c, V(0.7f, 0.7f, 0.05f), fondo, V(0, giro, 45f));
            else Caja(c, V(1.5f, 0.75f, 0.05f), fondo, V(0, giro, 0));
            for (int i = 0; i < 2; i++) Local(c, giro, V(0, 0.08f - 0.18f * i, -0.035f), V(forma == 0 ? 1.1f - 0.4f * i : 0.42f - 0.1f * i, 0.07f, 0.01f), forma == 2 ? Oscuro : Blanco);
        }

        public void Afiche(Vector3 p, Vector3 normal)
        {
            var giro = V(0, Rumbo(normal), R(-6f, 6f));
            var fondo = Uno(Blanco, Amarillo, C(0.78f, 0.7f, 0.55f), C(0.55f, 0.72f, 0.8f));
            Caja(p, V(0.6f, 0.85f, 0.015f), fondo, giro);
            var q = Quaternion.Euler(giro);
            Caja(p + q * V(0, 0.26f, 0.012f), V(0.46f, 0.14f, 0.006f), Uno(Rojo, Oscuro, Azul), giro);
            for (int i = 0; i < 4; i++) Caja(p + q * V(R(-0.06f, 0.06f), 0.04f - 0.11f * i, 0.012f), V(R(0.25f, 0.46f), 0.035f, 0.006f), Oscuro, giro);
        }

        public void Grafiti(Vector3 p, Vector3 normal, Color c)
        {
            var lado = Vector3.Cross(Vector3.up, normal);
            var antes = p;
            for (int i = 0; i < 7; i++)
            {
                var q = p + lado * (i * 0.22f - 0.7f) + Vector3.up * (i % 2 == 0 ? R(0.05f, 0.45f) : R(-0.4f, 0.05f));
                if (i > 0) Vara(antes, q, 0.025f, c, 3);
                antes = q;
            }
        }

        // ------------------------------------------------------------ instalaciones
        public void Antena(Vector3 p, float alto)
        {
            Vara(p, p + V(0, alto, 0), 0.025f, Metal, 4);
            for (int i = 0; i < 4; i++)
            {
                float y = alto - 0.18f * i, a = 0.45f - 0.07f * i;
                Vara(p + V(-a, y, 0), p + V(a, y, 0), 0.012f, Metal, 3);
            }
        }

        public void Parabolica(Vector3 p, float giro, float radio = 0.55f)
        {
            Vara(p, p + V(0, 0.6f, 0), 0.04f, Metal);
            Lienzo.Sumar(MallaProcedural.Revolucion(12, new Vector2(0.08f, 0f), new Vector2(0.6f, 0.08f), new Vector2(1f, 0.28f)),
                Matrix4x4.TRS(p + V(0, 0.65f, 0), Quaternion.Euler(60f, giro, 0f), Vector3.one * radio), Blanco, S.Brillo, false);
        }

        public void Aire(Vector3 p, Vector3 normal)
        {
            var giro = V(0, Rumbo(normal), 0);
            Caja(p + normal * 0.18f, V(0.85f, 0.55f, 0.34f), Blanco, giro, S.Mate, true);
            var q = Quaternion.Euler(giro);
            Cono(p + normal * 0.36f + q * V(0.14f, 0, 0), 0.2f, 0.2f, 0.02f, Oscuro, 10, V(90, giro.y, 0));
            for (int i = 0; i < 4; i++) Caja(p + normal * 0.36f + q * V(-0.26f, 0.18f - 0.12f * i, 0), V(0.22f, 0.04f, 0.02f), Metal, giro);
            Vara(p + q * V(-0.3f, -0.27f, 0) + normal * 0.06f, p + q * V(-0.3f, -0.9f, 0) + normal * 0.06f, 0.02f, Oscuro, 4);
        }

        public void TanqueDeTecho(Vector3 p, float radio)
        {
            foreach (float x in new[] { -1f, 1f })
                foreach (float z in new[] { -1f, 1f }) Vara(p + V(x * radio * 0.7f, 0, z * radio * 0.7f), p + V(x * radio * 0.6f, 0.6f, z * radio * 0.6f), 0.05f, Oscuro);
            Cono(p + V(0, 0.6f + radio * 0.8f, 0), radio, radio, radio * 1.6f, Uno(Oscuro, Azul, Metal), 10, default, S.Brillo, true);
            Cono(p + V(0, 0.6f + radio * 1.72f, 0), radio * 1.02f, radio * 0.25f, radio * 0.25f, Metal, 10);
        }

        public void Ventilacion(Vector3 p)
        {
            Caja(p + V(0, 0.3f, 0), V(0.8f, 0.6f, 0.8f), Metal, default, S.Brillo, true);
            Cono(p + V(0, 0.75f, 0), 0.22f, 0.22f, 0.35f, Oscuro, 8);
            Cono(p + V(0, 1f, 0), 0.4f, 0.08f, 0.18f, Metal, 8);
        }

        public void Chimenea(Vector3 p)
        {
            Caja(p + V(0, 0.45f, 0), V(0.5f, 0.9f, 0.5f), Ladrillo, default, S.Mate, true);
            Caja(p + V(0, 0.95f, 0), V(0.66f, 0.1f, 0.66f), Hormigon);
            Cono(p + V(0, 1.15f, 0), 0.1f, 0.1f, 0.3f, Oscuro, 8);
        }

        public void Concertina(Vector3 a, Vector3 b)
        {
            var d = b - a; float largo = d.magnitude; var eje = d / Mathf.Max(0.01f, largo);
            var giro = V(90f, Rumbo(eje), 0f);
            for (float t = 0.2f; t < largo; t += 0.42f) Aro(a + eje * t, 0.24f, 0.022f, Metal, giro, 9);
            Vara(a + V(0, 0.22f, 0), b + V(0, 0.22f, 0), 0.01f, Metal, 3);
        }

        public void Alambrado(Vector3 a, Vector3 b, float alto, Color c)
        {
            var d = b - a; float largo = d.magnitude; var eje = d / Mathf.Max(0.01f, largo);
            for (float t = 0f; t <= largo; t += 2.4f) Vara(a + eje * t, a + eje * t + V(0, alto, 0), 0.05f, c, 5);
            for (float y = alto * 0.25f; y <= alto; y += alto * 0.25f) Vara(a + V(0, y, 0), b + V(0, y, 0), 0.012f, c, 3);
        }

        public void CercaDeMadera(Vector3 a, Vector3 b)
        {
            var d = b - a; float largo = d.magnitude; var eje = d / Mathf.Max(0.01f, largo);
            for (float t = 0f; t <= largo; t += 0.34f)
                if (N(9) != 0) Caja(a + eje * t + V(0, 0.5f, 0), V(0.14f, R(0.85f, 1.05f), 0.04f), Uno(Madera, MaderaClara), V(0, Rumbo(eje) + 90f, R(-6f, 6f)));
            foreach (float y in new[] { 0.3f, 0.75f }) Vara(a + V(0, y, 0), b + V(0, y, 0), 0.035f, Madera, 4);
        }

        public void Caneria(float radio, Color c, params Vector3[] codos)
        {
            for (int i = 0; i < codos.Length; i++)
            {
                Cono(codos[i], radio * 1.35f, radio * 1.35f, radio * 2.4f, Metal, 8);
                if (i > 0) Vara(codos[i - 1], codos[i], radio, c, 8);
            }
        }

        public void Valvula(Vector3 p, Vector3 normal, Color c)
        {
            var giro = V(90f, Rumbo(normal), 0f);
            Vara(p, p + normal * 0.16f, 0.035f, Metal);
            Aro(p + normal * 0.18f, 0.18f, 0.04f, c, giro, 12);
            var lado = Vector3.Cross(Vector3.up, normal);
            Vara(p + normal * 0.18f - lado * 0.18f, p + normal * 0.18f + lado * 0.18f, 0.018f, c, 4);
            Vara(p + normal * 0.18f - V(0, 0.18f, 0), p + normal * 0.18f + V(0, 0.18f, 0), 0.018f, c, 4);
        }

        public void Tablero(Vector3 p, Vector3 normal)
        {
            var giro = V(0, Rumbo(normal), 0); var q = Quaternion.Euler(giro);
            Caja(p + normal * 0.1f, V(0.6f, 0.8f, 0.18f), Metal, giro, S.Brillo);
            Caja(p + normal * 0.2f + q * V(0, 0.22f, 0), V(0.4f, 0.12f, 0.02f), Amarillo, giro);
            for (int i = 0; i < 3; i++) Caja(p + normal * 0.2f + q * V(-0.14f + 0.14f * i, -0.05f, 0), V(0.06f, 0.06f, 0.02f), Uno(Verde, Rojo, LuzCalida), giro, S.Luz);
            Vara(p + V(0, 0.4f, 0) + normal * 0.08f, p + V(0, 1.2f, 0) + normal * 0.08f, 0.025f, Oscuro, 4);
        }

        public void Escalera(Vector3 pie, float alto, Vector3 normal, Color c)
        {
            var lado = Vector3.Cross(Vector3.up, normal) * 0.24f;
            var fuera = pie + normal * 0.14f;
            Vara(fuera - lado, fuera - lado + V(0, alto, 0), 0.03f, c, 4);
            Vara(fuera + lado, fuera + lado + V(0, alto, 0), 0.03f, c, 4);
            for (float y = 0.3f; y < alto; y += 0.32f) Vara(fuera - lado + V(0, y, 0), fuera + lado + V(0, y, 0), 0.018f, c, 4);
        }

        // Guirnalda de banderines o de lamparitas entre dos puntos.
        public void Guirnalda(Vector3 a, Vector3 b, float caida, bool luces)
        {
            Cable(a, b, caida, 0.01f);
            int n = Mathf.RoundToInt((b - a).magnitude / 0.6f);
            float rumbo = Rumbo(b - a);
            for (int i = 1; i < n; i++)
            {
                float k = (float)i / n;
                var p = Vector3.Lerp(a, b, k) + Vector3.down * (caida * 4f * k * (1f - k) + 0.14f);
                if (luces) Cono(p + V(0, 0.06f, 0), 0.04f, 0.06f, 0.1f, N(5) == 0 ? Oscuro : LuzCalida, 6, default, N(5) == 0 ? S.Mate : S.Luz);
                else Cono(p, 0.01f, 0.13f, 0.24f, Uno(Rojo, Amarillo, Azul, Blanco, Verde), 3, V(0, rumbo, 0));
            }
        }

        public void Toldo(Vector3 p, Vector3 normal, float ancho, Color c)
        {
            var giro = V(22f, Rumbo(normal), 0); var lado = Vector3.Cross(Vector3.up, normal);
            int n = Mathf.Max(2, Mathf.RoundToInt(ancho / 0.35f));
            for (int i = 0; i < n; i++)
            {
                var x = lado * ((i + 0.5f) / n - 0.5f) * ancho;
                var color = i % 2 == 0 ? c : Blanco;
                Caja(p + x + normal * 0.42f, V(ancho / n, 0.04f, 0.9f), color, giro, S.Mate, true);
                Caja(p + x + normal * 0.84f + V(0, -0.26f, 0), V(ancho / n * 0.92f, 0.16f, 0.025f), color, V(0, giro.y, 0));
            }
            foreach (float s in new[] { -0.48f, 0.48f }) Vara(p + lado * s * ancho + V(0, -0.55f, 0), p + lado * s * ancho + normal * 0.8f + V(0, -0.3f, 0), 0.02f, Metal, 4);
        }

        // Lampara de techo colgante (brilla, no ilumina).
        public void Colgante(Vector3 techo, float largo, Color luz)
        {
            var p = techo + V(0, -largo, 0);
            Vara(techo, p, 0.012f, Oscuro, 3);
            Cono(p, 0.28f, 0.07f, 0.18f, Oscuro, 8);
            Cono(p + V(0, -0.11f, 0), 0.12f, 0.08f, 0.08f, luz, 8, default, S.Luz);
        }

        // Cristales de sal grandes con luz propia tenue.
        public void Cristales(Vector3 p, float radio, Color c, bool brillan = true)
        {
            for (int i = 0; i < 5; i++)
            {
                float a = i * 1.26f, alto = radio * R(0.8f, 2.2f);
                var giro = V(Mathf.Sin(a) * 32f, R(0f, 60f), -Mathf.Cos(a) * 32f);
                Cono(p + V(Mathf.Cos(a) * radio * 0.5f, alto * 0.4f, Mathf.Sin(a) * radio * 0.5f), radio * 0.25f, 0.005f, alto, c, 5, giro, brillan ? S.Luz : S.Brillo);
            }
        }
    }
}
