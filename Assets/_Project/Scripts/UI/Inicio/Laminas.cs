using System;
using System.Collections.Generic;
using UnityEngine;

namespace SP.UI.Inicio
{
    // Todas las laminas del menu y de la pantalla de carga, dibujadas por codigo (formas planas, sin material de terceros).
    // "mini_<id de modo>" = miniatura de la tarjeta del modo; el resto son viñetas de "como se juega".
    public static class Laminas
    {
        static readonly Color Azul = new Color(0.30f, 0.62f, 0.98f), AzulOscuro = new Color(0.16f, 0.34f, 0.62f);
        static readonly Color Rojo = new Color(0.92f, 0.30f, 0.26f), RojoOscuro = new Color(0.55f, 0.16f, 0.14f);
        static readonly Color Verde = new Color(0.50f, 0.78f, 0.38f), VerdeOscuro = new Color(0.22f, 0.40f, 0.22f);
        static readonly Color Oro = new Color(1f, 0.80f, 0.24f), Blanco = new Color(0.96f, 0.97f, 1f), Gris = new Color(0.55f, 0.60f, 0.68f);
        static readonly Color Tinta = new Color(0.07f, 0.09f, 0.13f), Suelo = new Color(0.17f, 0.21f, 0.27f), Naranja = new Color(0.98f, 0.58f, 0.20f);
        static readonly Color Agua = new Color(0.16f, 0.36f, 0.56f), Madera = new Color(0.52f, 0.36f, 0.20f), Papel = new Color(0.93f, 0.88f, 0.74f);

        static Dictionary<string, Action<Lapiz>> tabla;
        static Dictionary<string, Action<Lapiz>> Tabla => tabla ?? (tabla = Armar());

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => tabla = null;

        public static bool Existe(string clave) => clave != null && Tabla.ContainsKey(clave);
        public static IEnumerable<string> Claves => Tabla.Keys;
        public static string Miniatura(string idDeModo) => "mini_" + idDeModo;

        public static void Pintar(string clave, Lapiz l)
        {
            if (clave != null && Tabla.TryGetValue(clave, out var pintar)) pintar(l);
        }

        static void Cielo(Lapiz l, Color arriba, Color abajo) { l.Fondo(arriba, abajo); }
        static void Piso(Lapiz l, float alto = 12f) => l.Franja(0f, alto, Suelo);
        static Color Oscuro(Color c, float k = 0.45f) => new Color(c.r * k, c.g * k, c.b * k, 1f);

        // Persona de pie: (x, y) son los pies; alto total h.
        static void Persona(Lapiz l, float x, float y, float h, Color c, bool arma = false, int mira = 1)
        {
            l.Caja(x - h * 0.15f, y, h * 0.12f, h * 0.34f, Oscuro(c, 0.7f));
            l.Caja(x + h * 0.03f, y, h * 0.12f, h * 0.34f, Oscuro(c, 0.7f));
            l.Poli(c, x - h * 0.19f, y + h * 0.30f, x - h * 0.22f, y + h * 0.68f, x + h * 0.22f, y + h * 0.68f, x + h * 0.19f, y + h * 0.30f);
            l.Circulo(x, y + h * 0.84f, h * 0.15f, c);
            if (arma) l.Caja(mira > 0 ? x + h * 0.05f : x - h * 0.55f, y + h * 0.50f, h * 0.50f, h * 0.09f, Tinta);
        }

        static void Zombi(Lapiz l, float x, float y, float h, int mira = -1)
        {
            Persona(l, x, y, h, Verde);
            float b = mira > 0 ? x + h * 0.12f : x - h * 0.52f;
            l.Caja(b, y + h * 0.56f, h * 0.40f, h * 0.08f, Verde);
            l.Caja(b, y + h * 0.44f, h * 0.40f, h * 0.08f, VerdeOscuro);
            l.Circulo(x + mira * h * 0.06f, y + h * 0.86f, h * 0.035f, Tinta);
        }

        static void Bandera(Lapiz l, float x, float y, float h, Color c)
        {
            l.Caja(x - h * 0.03f, y, h * 0.06f, h, Blanco);
            l.Tri(x + h * 0.03f, y + h, x + h * 0.03f, y + h * 0.55f, x + h * 0.62f, y + h * 0.78f, c);
        }

        static void Torre(Lapiz l, float x, float y, float h, Color c)
        {
            l.Poli(c, x - h * 0.24f, y, x - h * 0.17f, y + h * 0.78f, x + h * 0.17f, y + h * 0.78f, x + h * 0.24f, y);
            l.Caja(x - h * 0.26f, y + h * 0.78f, h * 0.52f, h * 0.12f, Oscuro(c, 0.75f));
            for (int i = 0; i < 3; i++) l.Caja(x - h * 0.26f + i * h * 0.20f, y + h * 0.90f, h * 0.12f, h * 0.10f, c);
        }

        static void Casa(Lapiz l, float x, float y, float w, float h, Color c)
        {
            l.Caja(x, y, w, h * 0.62f, c);
            l.Tri(x - w * 0.08f, y + h * 0.62f, x + w * 0.5f, y + h, x + w * 1.08f, y + h * 0.62f, Oscuro(c, 0.7f));
            l.Caja(x + w * 0.38f, y, w * 0.24f, h * 0.36f, Tinta);
        }

        static void Rombo(Lapiz l, float x, float y, float r, Color c)
        {
            l.Poli(c, x, y - r, x - r * 0.72f, y, x, y + r, x + r * 0.72f, y);
        }

        static void Tecla(Lapiz l, float x, float y, float lado, string letra, bool marcada = false)
        {
            l.Caja(x - lado * 0.5f, y - lado * 0.5f - lado * 0.10f, lado, lado, Oscuro(marcada ? Oro : Gris, 0.55f));
            l.Caja(x - lado * 0.5f, y - lado * 0.5f, lado, lado, marcada ? Oro : Blanco);
            l.Letra(x, y, lado * 0.86f, letra, Tinta);
        }

        // boton: 0 ninguno, 1 izquierdo, 2 derecho
        static void Mouse(Lapiz l, float x, float y, float h, int boton)
        {
            float w = h * 0.62f;
            l.Elipse(x, y + h * 0.30f, w * 0.5f, h * 0.30f, Blanco);
            l.Elipse(x, y + h * 0.66f, w * 0.5f, h * 0.34f, Blanco);
            l.Caja(x - w * 0.5f, y + h * 0.30f, w, h * 0.36f, Blanco);
            if (boton == 1) l.Poli(Rojo, x - w * 0.44f, y + h * 0.62f, x - w * 0.36f, y + h * 0.90f, x - w * 0.03f, y + h * 0.97f, x - w * 0.03f, y + h * 0.62f);
            if (boton == 2) l.Poli(Rojo, x + w * 0.03f, y + h * 0.62f, x + w * 0.03f, y + h * 0.97f, x + w * 0.36f, y + h * 0.90f, x + w * 0.44f, y + h * 0.62f);
            l.Caja(x - w * 0.02f, y + h * 0.60f, w * 0.04f, h * 0.38f, Tinta);
            l.Caja(x - w * 0.5f, y + h * 0.59f, w, h * 0.03f, Tinta);
        }

        static void Palanca(Lapiz l, float x, float y, float r)
        {
            l.Anillo(x, y, r, r * 0.14f, Blanco);
            l.Circulo(x + r * 0.30f, y + r * 0.30f, r * 0.48f, Oro);
        }

        static void BotonTactil(Lapiz l, float x, float y, float r, Color c)
        {
            l.Circulo(x, y, r, Oscuro(c, 0.6f));
            l.Circulo(x, y, r * 0.78f, c);
        }

        static void Mira(Lapiz l, float x, float y, float r, Color c)
        {
            l.Anillo(x, y, r, r * 0.16f, c);
            l.Caja(x - r * 1.4f, y - r * 0.07f, r * 0.9f, r * 0.14f, c); l.Caja(x + r * 0.5f, y - r * 0.07f, r * 0.9f, r * 0.14f, c);
            l.Caja(x - r * 0.07f, y - r * 1.4f, r * 0.14f, r * 0.9f, c); l.Caja(x - r * 0.07f, y + r * 0.5f, r * 0.14f, r * 0.9f, c);
        }

        static void Tilde(Lapiz l, float x, float y, float r, Color c)
        {
            l.Linea(x - r, y, x - r * 0.3f, y - r * 0.7f, r * 0.34f, c);
            l.Linea(x - r * 0.3f, y - r * 0.7f, x + r, y + r * 0.7f, r * 0.34f, c);
        }

        static void Cruz(Lapiz l, float x, float y, float r, Color c)
        {
            l.Linea(x - r, y - r, x + r, y + r, r * 0.36f, c);
            l.Linea(x - r, y + r, x + r, y - r, r * 0.36f, c);
        }

        static void Helicoptero(Lapiz l, float x, float y, float w, Color c)
        {
            l.Elipse(x, y, w * 0.30f, w * 0.16f, c);
            l.Caja(x - w * 0.62f, y - w * 0.03f, w * 0.40f, w * 0.06f, c);
            l.Tri(x - w * 0.66f, y - w * 0.03f, x - w * 0.66f, y + w * 0.16f, x - w * 0.54f, y + w * 0.02f, c);
            l.Caja(x - w * 0.50f, y + w * 0.20f, w * 1.0f, w * 0.035f, Blanco);
            l.Caja(x - w * 0.02f, y + w * 0.14f, w * 0.04f, w * 0.07f, Blanco);
            l.Elipse(x + w * 0.12f, y + w * 0.02f, w * 0.12f, w * 0.08f, Oscuro(c, 0.5f));
            l.Caja(x - w * 0.22f, y - w * 0.24f, w * 0.46f, w * 0.03f, Blanco);
        }

        static void Tornado(Lapiz l, float x, float y, float h)
        {
            for (int i = 0; i < 6; i++)
            {
                float t = i / 5f;
                l.Elipse(x + Mathf.Sin(t * 3.2f) * h * 0.08f, y + h * (0.08f + t * 0.84f), h * (0.07f + t * 0.30f), h * 0.085f, Color.Lerp(Gris, Blanco, t * 0.6f));
            }
        }

        static void Moto(Lapiz l, float x, float y, float w, Color c)
        {
            float r = w * 0.17f;
            l.Circulo(x - w * 0.32f, y + r, r, Tinta); l.Circulo(x - w * 0.32f, y + r, r * 0.45f, Gris);
            l.Circulo(x + w * 0.32f, y + r, r, Tinta); l.Circulo(x + w * 0.32f, y + r, r * 0.45f, Gris);
            l.Poli(c, x - w * 0.34f, y + r * 1.2f, x - w * 0.12f, y + r * 2.5f, x + w * 0.20f, y + r * 2.5f, x + w * 0.34f, y + r * 1.2f);
            l.Linea(x + w * 0.18f, y + r * 2.4f, x + w * 0.30f, y + r * 3.5f, w * 0.035f, Blanco);
            l.Circulo(x - w * 0.02f, y + r * 4.1f, r * 0.62f, Blanco);
            l.Poli(Blanco, x - w * 0.14f, y + r * 2.5f, x - w * 0.10f, y + r * 3.7f, x + w * 0.07f, y + r * 3.7f, x + w * 0.10f, y + r * 2.5f);
        }

        // Viñeta de controles a pie: izquierda moverse, derecha apuntar y disparar.
        static void ControlesAPie(Lapiz l)
        {
            Cielo(l, new Color(0.11f, 0.15f, 0.22f), new Color(0.07f, 0.09f, 0.14f));
            if (l.Tactil)
            {
                Palanca(l, 26f, 28f, 15f);
                BotonTactil(l, 74f, 28f, 12f, Rojo);
                Mira(l, 74f, 28f, 5f, Blanco);
                return;
            }
            Tecla(l, 26f, 40f, 11f, "W"); Tecla(l, 13f, 26f, 11f, "A"); Tecla(l, 26f, 26f, 11f, "S"); Tecla(l, 39f, 26f, 11f, "D");
            Mouse(l, 72f, 10f, 38f, 1);
            Mira(l, 90f, 44f, 4.5f, Rojo);
        }

        static Dictionary<string, Action<Lapiz>> Armar()
        {
            var t = new Dictionary<string, Action<Lapiz>>();

            // ---------------------------------------------------------------- miniaturas de modo
            t["mini_campana"] = l =>
            {
                Cielo(l, new Color(0.20f, 0.36f, 0.30f), new Color(0.10f, 0.20f, 0.16f)); Piso(l);
                Persona(l, 14f, 12f, 20f, AzulOscuro); Persona(l, 26f, 12f, 22f, AzulOscuro);
                Persona(l, 42f, 12f, 30f, Azul, true);
                l.Flecha(58f, 30f, 74f, 30f, 3f, Oro);
                Casa(l, 78f, 12f, 16f, 22f, Gris);
                Rombo(l, 86f, 46f, 7f, Oro);
            };
            t["mini_libreta"] = l =>
            {
                Cielo(l, new Color(0.34f, 0.26f, 0.14f), new Color(0.18f, 0.13f, 0.07f));
                l.CajaGirada(46f, 30f, 40f, 48f, -6f, Madera);
                l.CajaGirada(48f, 30f, 36f, 44f, -6f, Papel);
                for (int i = 0; i < 4; i++) l.CajaGirada(48f + i * 0.8f, 42f - i * 7f, 24f, 2.4f, -6f, Oscuro(Papel, 0.55f));
                l.CajaGirada(62f, 14f, 5f, 10f, -6f, Rojo);
                l.CajaGirada(80f, 30f, 5f, 34f, 28f, Oro); l.Tri(86.5f, 13.5f, 90f, 10f, 90.5f, 16f, Tinta);
                Tilde(l, 34f, 43f, 3f, VerdeOscuro); Tilde(l, 35f, 36f, 3f, VerdeOscuro);
            };
            t["mini_zombis"] = l =>
            {
                Cielo(l, new Color(0.16f, 0.10f, 0.20f), new Color(0.30f, 0.12f, 0.12f)); Piso(l);
                l.Circulo(80f, 46f, 9f, Papel); l.Circulo(77f, 48f, 2f, Oscuro(Papel, 0.8f)); l.Circulo(83f, 43f, 1.4f, Oscuro(Papel, 0.8f));
                Zombi(l, 22f, 12f, 30f, 1); Zombi(l, 46f, 12f, 36f, 1); Zombi(l, 70f, 12f, 27f, 1);
            };
            t["mini_cooperativo"] = l =>
            {
                Cielo(l, new Color(0.34f, 0.22f, 0.16f), new Color(0.18f, 0.11f, 0.08f)); Piso(l);
                Persona(l, 36f, 12f, 32f, Azul, true, -1); Persona(l, 60f, 12f, 32f, Naranja, true, 1);
                l.Anillo(44f, 50f, 5f, 1.8f, Blanco); l.Anillo(52f, 50f, 5f, 1.8f, Blanco);
                Zombi(l, 8f, 12f, 20f, 1); Zombi(l, 92f, 12f, 20f, -1);
            };
            t["mini_bandera"] = l =>
            {
                Cielo(l, new Color(0.46f, 0.36f, 0.14f), new Color(0.24f, 0.18f, 0.07f)); Piso(l);
                Casa(l, 6f, 12f, 18f, 22f, AzulOscuro);
                Bandera(l, 82f, 12f, 34f, Rojo);
                Persona(l, 60f, 12f, 22f, Azul);
                l.Arco(50f, 14f, 30f, 2.6f, 50f, 150f, Oro);
                l.Tri(24f, 27f, 33f, 32f, 26f, 38f, Oro);
            };
            t["mini_puestos"] = l =>
            {
                Cielo(l, new Color(0.36f, 0.24f, 0.42f), new Color(0.18f, 0.12f, 0.22f)); Piso(l);
                float[] xs = { 20f, 50f, 80f }; Color[] cs = { Azul, Gris, Rojo };
                for (int i = 0; i < 3; i++) { l.Elipse(xs[i], 12f, 12f, 3.4f, Oscuro(cs[i], 0.7f)); Bandera(l, xs[i] - 3f, 12f, i == 1 ? 36f : 28f, cs[i]); }
                l.Letra(20f, 5f, 10f, "A", Blanco); l.Letra(50f, 5f, 10f, "B", Blanco); l.Letra(80f, 5f, 10f, "C", Blanco);
            };
            t["mini_moba"] = l =>
            {
                Cielo(l, new Color(0.26f, 0.18f, 0.42f), new Color(0.13f, 0.09f, 0.22f));
                l.Linea(12f, 10f, 88f, 50f, 7f, Suelo); l.Linea(12f, 10f, 12f, 50f, 6f, Suelo); l.Linea(12f, 50f, 88f, 50f, 6f, Suelo);
                l.Linea(12f, 10f, 88f, 10f, 6f, Suelo); l.Linea(88f, 10f, 88f, 50f, 6f, Suelo);
                Torre(l, 14f, 6f, 18f, Azul); Torre(l, 86f, 38f, 18f, Rojo);
                Torre(l, 34f, 18f, 11f, Azul); Torre(l, 66f, 34f, 11f, Rojo);
                l.Circulo(50f, 30f, 5f, Oro); l.Anillo(50f, 30f, 8f, 1.4f, Blanco);
            };
            t["mini_rts"] = l =>
            {
                Cielo(l, new Color(0.12f, 0.30f, 0.26f), new Color(0.07f, 0.18f, 0.15f));
                Casa(l, 8f, 30f, 20f, 22f, Azul);
                l.Caja(36f, 36f, 12f, 9f, AzulOscuro); l.Caja(34f, 33f, 16f, 3f, Tinta);
                for (int i = 0; i < 4; i++) l.Circulo(22f + i * 9f, 16f + (i % 2) * 5f, 3f, Azul);
                l.Poli(Oro, 76f, 12f, 72f, 20f, 78f, 28f, 84f, 20f); l.Poli(Naranja, 86f, 10f, 83f, 16f, 88f, 22f, 92f, 16f);
                l.Linea(15f, 8f, 55f, 8f, 1.2f, Blanco); l.Linea(55f, 8f, 55f, 27f, 1.2f, Blanco); l.Linea(55f, 27f, 15f, 27f, 1.2f, Blanco); l.Linea(15f, 27f, 15f, 8f, 1.2f, Blanco);
                l.Flecha(58f, 40f, 82f, 46f, 2.2f, Rojo); Casa(l, 82f, 38f, 12f, 14f, Rojo);
            };
            t["mini_vehiculos"] = l =>
            {
                Cielo(l, new Color(0.16f, 0.30f, 0.44f), new Color(0.09f, 0.16f, 0.24f)); Piso(l, 10f);
                for (int i = 0; i < 5; i++) l.Caja(4f + i * 21f, 4f, 11f, 1.8f, Gris);
                Moto(l, 40f, 10f, 34f, Naranja);
                for (int i = 0; i < 3; i++) l.Caja(4f, 18f + i * 6f, 12f - i * 3f, 1.6f, Blanco);
                Helicoptero(l, 76f, 46f, 20f, VerdeOscuro);
            };
            t["mini_catastrofes"] = l =>
            {
                Cielo(l, new Color(0.14f, 0.26f, 0.34f), new Color(0.08f, 0.14f, 0.19f)); Piso(l);
                Tornado(l, 66f, 12f, 44f);
                Casa(l, 82f, 12f, 12f, 14f, Madera);
                Persona(l, 26f, 12f, 22f, Azul);
                l.Flecha(40f, 30f, 12f, 30f, 3f, Oro);
            };
            t["mini_historia"] = l =>
            {
                Cielo(l, new Color(0.30f, 0.24f, 0.12f), new Color(0.16f, 0.12f, 0.06f));
                l.Poli(Madera, 14f, 10f, 14f, 46f, 50f, 50f, 50f, 14f); l.Poli(Madera, 50f, 14f, 50f, 50f, 86f, 46f, 86f, 10f);
                l.Poli(Papel, 17f, 13f, 17f, 45f, 49f, 48f, 49f, 16f); l.Poli(Papel, 51f, 16f, 51f, 48f, 83f, 45f, 83f, 13f);
                for (int i = 0; i < 4; i++) l.Linea(22f, 40f - i * 6f, 45f, 42f - i * 6f, 1.8f, Oscuro(Papel, 0.55f));
                l.Circulo(67f, 36f, 6f, AzulOscuro); l.Poli(AzulOscuro, 58f, 18f, 60f, 28f, 74f, 28f, 76f, 18f);
            };
            t["mini_bestiario"] = l =>
            {
                Cielo(l, new Color(0.20f, 0.24f, 0.32f), new Color(0.10f, 0.12f, 0.17f)); Piso(l);
                Zombi(l, 34f, 12f, 38f, 1);
                l.Anillo(68f, 34f, 12f, 3f, Blanco); l.Linea(76f, 25f, 88f, 12f, 4.5f, Blanco);
                l.Circulo(68f, 34f, 10.4f, new Color(0.55f, 0.80f, 1f, 0.28f));
                l.Circulo(64f, 37f, 2.4f, Rojo); l.Circulo(72f, 37f, 2.4f, Rojo);
            };
            t["mini_galerias"] = l =>
            {
                Cielo(l, new Color(0.30f, 0.20f, 0.38f), new Color(0.15f, 0.10f, 0.20f)); Piso(l, 8f);
                float[] xs = { 8f, 38f, 68f };
                for (int i = 0; i < 3; i++) { l.Caja(xs[i], 18f, 24f, 28f, Oro); l.Caja(xs[i] + 2f, 20f, 20f, 24f, Tinta); }
                l.Estrella(20f, 32f, 8f, Naranja);
                Persona(l, 50f, 21f, 20f, Verde);
                l.Tri(72f, 22f, 80f, 40f, 88f, 22f, Azul); l.Circulo(84f, 38f, 3f, Blanco);
            };

            // [fase 3] El tutorial y las olas son modos propios de la lista.
            t["mini_tutorial"] = l =>
            {
                Cielo(l, new Color(0.14f, 0.30f, 0.42f), new Color(0.08f, 0.16f, 0.24f)); Piso(l);
                Persona(l, 26f, 12f, 30f, Azul, true);
                l.Anillo(74f, 34f, 13f, 2.4f, Blanco); l.Anillo(74f, 34f, 7f, 2.4f, Rojo); l.Circulo(74f, 34f, 2.4f, Oro);
                l.Flecha(42f, 34f, 58f, 34f, 3f, Oro);
                Tilde(l, 50f, 48f, 4f, Verde);
            };
            t["mini_olas"] = l =>
            {
                Cielo(l, new Color(0.22f, 0.12f, 0.10f), new Color(0.34f, 0.16f, 0.10f)); Piso(l);
                l.Caja(40f, 12f, 20f, 7f, Madera); l.Caja(43f, 19f, 14f, 5f, Madera);
                Persona(l, 50f, 24f, 22f, Azul, true);
                Zombi(l, 10f, 12f, 24f, 1); Zombi(l, 24f, 12f, 18f, 1); Zombi(l, 78f, 12f, 18f, -1); Zombi(l, 92f, 12f, 24f, -1);
                l.Estrella(50f, 52f, 5f, Oro);
            };

            // ---------------------------------------------------------------- viñetas de "como se juega"
            t["a_pie"] = ControlesAPie;
            t["marca"] = l =>
            {
                Cielo(l, new Color(0.13f, 0.22f, 0.20f), new Color(0.08f, 0.13f, 0.12f)); Piso(l);
                Persona(l, 22f, 12f, 30f, Azul, true);
                for (int i = 0; i < 4; i++) l.Circulo(42f + i * 8f, 16f, 1.6f, Oro);
                Rombo(l, 82f, 34f, 11f, Oro); l.Elipse(82f, 13f, 9f, 2.6f, Oscuro(Oro, 0.6f));
            };
            t["escuadra"] = l =>
            {
                Cielo(l, new Color(0.12f, 0.18f, 0.28f), new Color(0.07f, 0.10f, 0.16f)); Piso(l);
                Persona(l, 20f, 12f, 32f, Azul);
                l.Flecha(34f, 34f, 56f, 34f, 3f, Oro);
                Persona(l, 66f, 12f, 22f, AzulOscuro, true); Persona(l, 78f, 12f, 22f, AzulOscuro, true); Persona(l, 90f, 12f, 22f, AzulOscuro, true);
            };
            t["lista"] = l =>
            {
                Cielo(l, new Color(0.13f, 0.22f, 0.20f), new Color(0.08f, 0.13f, 0.12f));
                for (int i = 0; i < 3; i++)
                {
                    float y = 46f - i * 16f;
                    l.Caja(22f, y - 5f, 10f, 10f, Blanco); l.Caja(23.2f, y - 3.8f, 7.6f, 7.6f, Tinta);
                    if (i < 2) Tilde(l, 27f, y, 3.4f, Verde);
                    l.Caja(38f, y - 2f, i == 1 ? 30f : 40f, 4f, i < 2 ? Gris : Oro);
                }
            };
            t["no_caer"] = l =>
            {
                Cielo(l, new Color(0.26f, 0.12f, 0.12f), new Color(0.14f, 0.07f, 0.07f)); Piso(l);
                l.Caja(20f, 12f, 26f, 6f, Azul); l.Circulo(50f, 15f, 4.4f, Azul);
                Cruz(l, 74f, 34f, 9f, Rojo);
            };
            t["zombis_vienen"] = l =>
            {
                Cielo(l, new Color(0.16f, 0.10f, 0.20f), new Color(0.28f, 0.12f, 0.12f)); Piso(l);
                Persona(l, 18f, 12f, 30f, Azul, true);
                for (int i = 0; i < 3; i++) l.Caja(40f + i * 7f, 27f, 4f, 1.6f, Oro);
                Zombi(l, 68f, 12f, 30f); Zombi(l, 86f, 12f, 26f);
            };
            t["que_no_te_toquen"] = l =>
            {
                Cielo(l, new Color(0.26f, 0.12f, 0.12f), new Color(0.14f, 0.07f, 0.07f)); Piso(l);
                Persona(l, 34f, 12f, 30f, Azul); Zombi(l, 52f, 12f, 32f);
                Cruz(l, 80f, 36f, 8f, Rojo);
            };
            t["en_equipo"] = l =>
            {
                Cielo(l, new Color(0.30f, 0.20f, 0.15f), new Color(0.16f, 0.10f, 0.08f)); Piso(l);
                Persona(l, 34f, 12f, 34f, Azul, true, -1); Persona(l, 62f, 12f, 34f, Naranja, true, 1);
                l.Anillo(44f, 52f, 4.4f, 1.6f, Blanco); l.Anillo(51f, 52f, 4.4f, 1.6f, Blanco);
            };
            t["levantar"] = l =>
            {
                Cielo(l, new Color(0.14f, 0.24f, 0.18f), new Color(0.08f, 0.14f, 0.10f)); Piso(l);
                l.Caja(48f, 12f, 26f, 6f, Naranja); l.Circulo(78f, 15f, 4.4f, Naranja);
                Persona(l, 30f, 12f, 30f, Azul);
                l.Caja(57f, 30f, 6f, 18f, Verde); l.Caja(51f, 36f, 18f, 6f, Verde);
            };
            t["robar_bandera"] = l =>
            {
                Cielo(l, new Color(0.40f, 0.30f, 0.12f), new Color(0.22f, 0.16f, 0.06f)); Piso(l);
                Persona(l, 26f, 12f, 28f, Azul);
                l.Flecha(40f, 28f, 62f, 28f, 3f, Oro);
                l.Elipse(80f, 12f, 12f, 3f, RojoOscuro); Bandera(l, 78f, 12f, 36f, Rojo);
            };
            t["traer_bandera"] = l =>
            {
                Cielo(l, new Color(0.14f, 0.24f, 0.36f), new Color(0.08f, 0.13f, 0.20f)); Piso(l);
                Casa(l, 8f, 12f, 22f, 28f, AzulOscuro);
                Persona(l, 72f, 12f, 28f, Azul); Bandera(l, 80f, 26f, 26f, Rojo);
                l.Flecha(60f, 28f, 36f, 28f, 3f, Oro);
            };
            t["cuidar_bandera"] = l =>
            {
                Cielo(l, new Color(0.14f, 0.24f, 0.36f), new Color(0.08f, 0.13f, 0.20f)); Piso(l);
                l.Elipse(30f, 12f, 12f, 3f, AzulOscuro); Bandera(l, 28f, 12f, 36f, Azul);
                Persona(l, 52f, 12f, 26f, Azul, true);
                Persona(l, 86f, 12f, 24f, Rojo);
                Cruz(l, 72f, 40f, 5f, Rojo);
            };
            t["tomar_puesto"] = l =>
            {
                Cielo(l, new Color(0.30f, 0.20f, 0.36f), new Color(0.16f, 0.10f, 0.19f)); Piso(l);
                l.Elipse(56f, 12f, 30f, 5f, Oscuro(Azul, 0.6f)); l.Arco(56f, 12f, 30f, 1.6f, 0f, 180f, Azul);
                Bandera(l, 58f, 12f, 38f, Gris);
                Persona(l, 40f, 12f, 26f, Azul);
                l.Flecha(74f, 26f, 74f, 44f, 3f, Azul);
            };
            t["sumar_puntos"] = l =>
            {
                Cielo(l, new Color(0.30f, 0.20f, 0.36f), new Color(0.16f, 0.10f, 0.19f));
                l.Caja(12f, 36f, 76f, 9f, Tinta); l.Caja(13f, 37f, 56f, 7f, Azul);
                l.Caja(12f, 18f, 76f, 9f, Tinta); l.Caja(13f, 19f, 26f, 7f, Rojo);
                l.Estrella(80f, 52f, 6f, Oro);
            };
            t["comprar"] = l =>
            {
                Cielo(l, new Color(0.12f, 0.18f, 0.28f), new Color(0.07f, 0.10f, 0.16f)); Piso(l);
                if (l.Tactil) BotonTactil(l, 22f, 32f, 11f, Oro); else Tecla(l, 22f, 32f, 16f, "Ñ", true);
                l.Caja(40f, 30f, 10f, 3.4f, Blanco); l.Caja(43.3f, 26.7f, 3.4f, 10f, Blanco);
                Persona(l, 66f, 12f, 28f, Azul, true); Persona(l, 84f, 12f, 28f, Azul, true);
            };
            t["moba_mover"] = l =>
            {
                Cielo(l, new Color(0.22f, 0.16f, 0.36f), new Color(0.12f, 0.08f, 0.20f)); Piso(l);
                if (l.Tactil) { Palanca(l, 22f, 34f, 13f); } else Mouse(l, 20f, 14f, 36f, 2);
                l.Circulo(52f, 22f, 6f, Oro); l.Anillo(52f, 22f, 9f, 1.4f, Blanco);
                l.Flecha(62f, 24f, 84f, 30f, 3f, Oro); l.Anillo(88f, 31f, 4f, 1.2f, Verde);
            };
            t["moba_habilidades"] = l =>
            {
                Cielo(l, new Color(0.22f, 0.16f, 0.36f), new Color(0.12f, 0.08f, 0.20f));
                for (int i = 0; i < 4; i++)
                    if (l.Tactil) BotonTactil(l, 20f + i * 20f, 24f, 8f, i == 0 ? Oro : Azul); else Tecla(l, 20f + i * 20f, 24f, 14f, (i + 1).ToString(), i == 0);
                l.Estrella(20f, 48f, 6f, Oro);
            };
            t["moba_torres"] = l =>
            {
                Cielo(l, new Color(0.22f, 0.16f, 0.36f), new Color(0.12f, 0.08f, 0.20f)); Piso(l);
                l.Circulo(18f, 20f, 6f, Oro);
                for (int i = 0; i < 3; i++) l.Circulo(32f + i * 8f, 16f, 3f, Azul);
                l.Flecha(56f, 24f, 68f, 24f, 3f, Oro);
                Torre(l, 82f, 12f, 38f, Rojo); Cruz(l, 82f, 30f, 6f, Blanco);
            };
            t["tren"] = l =>
            {
                Cielo(l, new Color(0.30f, 0.14f, 0.12f), new Color(0.16f, 0.08f, 0.07f)); Piso(l, 10f);
                l.Caja(0f, 12f, 100f, 2f, Gris); for (int i = 0; i < 10; i++) l.Caja(3f + i * 10f, 9f, 3f, 3f, Madera);
                l.Caja(44f, 16f, 44f, 22f, Rojo); l.Poli(RojoOscuro, 88f, 16f, 88f, 38f, 96f, 30f, 98f, 16f);
                l.Caja(50f, 26f, 8f, 8f, Papel); l.Caja(64f, 26f, 8f, 8f, Papel); l.Circulo(54f, 15f, 4f, Tinta); l.Circulo(78f, 15f, 4f, Tinta);
                l.Tri(10f, 24f, 20f, 44f, 30f, 24f, Oro); l.Caja(19f, 30f, 2.4f, 8f, Tinta); l.Circulo(20.2f, 27.4f, 1.3f, Tinta);
            };
            t["rts_recursos"] = l =>
            {
                Cielo(l, new Color(0.12f, 0.28f, 0.24f), new Color(0.07f, 0.16f, 0.14f)); Piso(l);
                Casa(l, 6f, 12f, 22f, 26f, Azul);
                Persona(l, 46f, 12f, 20f, Azul); l.Caja(50f, 24f, 7f, 6f, Oro);
                l.Flecha(42f, 40f, 30f, 40f, 2.6f, Oro);
                l.Poli(Oro, 78f, 12f, 72f, 24f, 80f, 36f, 88f, 24f); l.Poli(Naranja, 90f, 12f, 86f, 20f, 92f, 28f, 97f, 20f);
            };
            t["rts_construir"] = l =>
            {
                Cielo(l, new Color(0.12f, 0.28f, 0.24f), new Color(0.07f, 0.16f, 0.14f)); Piso(l);
                Casa(l, 10f, 12f, 20f, 24f, Azul); Torre(l, 46f, 12f, 30f, Azul);
                l.Linea(64f, 12f, 64f, 34f, 1.2f, Blanco); l.Linea(64f, 34f, 90f, 34f, 1.2f, Blanco); l.Linea(90f, 34f, 90f, 12f, 1.2f, Blanco);
                l.Caja(74.5f, 16f, 5f, 14f, Verde); l.Caja(70f, 20.5f, 14f, 5f, Verde);
            };
            t["rts_atacar"] = l =>
            {
                Cielo(l, new Color(0.26f, 0.14f, 0.12f), new Color(0.14f, 0.08f, 0.07f)); Piso(l);
                Persona(l, 12f, 12f, 22f, Azul, true); Persona(l, 24f, 12f, 22f, Azul, true); Persona(l, 36f, 12f, 22f, Azul, true);
                l.Flecha(48f, 26f, 64f, 26f, 3f, Oro);
                Casa(l, 70f, 12f, 22f, 28f, Rojo); Cruz(l, 81f, 46f, 5f, Blanco);
            };
            t["veh_esquivar"] = l =>
            {
                Cielo(l, new Color(0.14f, 0.26f, 0.40f), new Color(0.08f, 0.14f, 0.22f)); Piso(l, 10f);
                if (l.Tactil) Palanca(l, 20f, 40f, 11f); else { Tecla(l, 13f, 42f, 12f, "A", true); Tecla(l, 29f, 42f, 12f, "D", true); }
                Moto(l, 46f, 10f, 28f, Naranja);
                l.Caja(80f, 10f, 12f, 12f, Madera); l.Tri(78f, 28f, 86f, 42f, 94f, 28f, Rojo);
                l.Arco(64f, 14f, 16f, 2.4f, 40f, 140f, Oro);
            };
            t["veh_disparar"] = l =>
            {
                Cielo(l, new Color(0.14f, 0.26f, 0.40f), new Color(0.08f, 0.14f, 0.22f)); Piso(l, 10f);
                if (l.Tactil) BotonTactil(l, 20f, 30f, 11f, Rojo); else Mouse(l, 18f, 12f, 36f, 1);
                Mira(l, 70f, 32f, 9f, Rojo);
                l.Caja(62f, 26f, 16f, 10f, RojoOscuro); l.Circulo(65f, 25f, 3f, Tinta); l.Circulo(75f, 25f, 3f, Tinta);
            };
            t["meta"] = l =>
            {
                Cielo(l, new Color(0.13f, 0.22f, 0.20f), new Color(0.08f, 0.13f, 0.12f)); Piso(l, 10f);
                l.Caja(70f, 10f, 2.4f, 40f, Blanco);
                for (int f = 0; f < 3; f++) for (int c = 0; c < 4; c++) l.Caja(72.4f + c * 5f, 34f + f * 5f, 5f, 5f, (f + c) % 2 == 0 ? Blanco : Tinta);
                Moto(l, 30f, 10f, 28f, Naranja);
                l.Flecha(48f, 24f, 64f, 24f, 3f, Oro);
            };
            t["escapar"] = l =>
            {
                Cielo(l, new Color(0.14f, 0.24f, 0.32f), new Color(0.08f, 0.13f, 0.18f)); Piso(l);
                Tornado(l, 74f, 12f, 42f);
                Persona(l, 34f, 12f, 26f, Azul);
                l.Flecha(24f, 44f, 8f, 44f, 3f, Oro);
            };
            t["resguardo"] = l =>
            {
                Cielo(l, new Color(0.14f, 0.24f, 0.32f), new Color(0.08f, 0.13f, 0.18f)); Piso(l);
                l.Caja(30f, 12f, 4f, 30f, Gris); l.Caja(66f, 12f, 4f, 30f, Gris); l.Caja(26f, 42f, 48f, 5f, Gris);
                l.Elipse(50f, 12f, 16f, 3f, Azul);
                Persona(l, 50f, 12f, 24f, Azul);
                for (int i = 0; i < 3; i++) l.Caja(78f + i * 3f, 30f + i * 7f, 18f - i * 3f, 1.6f, Blanco);
            };
            t["mantener_e"] = l =>
            {
                Cielo(l, new Color(0.12f, 0.18f, 0.28f), new Color(0.07f, 0.10f, 0.16f)); Piso(l);
                if (l.Tactil) BotonTactil(l, 24f, 34f, 12f, Oro); else Tecla(l, 24f, 34f, 18f, "E", true);
                l.Arco(24f, 34f, 17f, 2.4f, 90f, -180f, Verde);
                l.Caja(64f, 12f, 20f, 8f, Gris); l.Linea(74f, 18f, 84f, 40f, 3.4f, Blanco); l.Circulo(84f, 40f, 4f, Rojo);
            };
            t["leer"] = t["mini_historia"];
            t["personajes"] = l =>
            {
                Cielo(l, new Color(0.30f, 0.24f, 0.12f), new Color(0.16f, 0.12f, 0.06f));
                Color[] cs = { Azul, Naranja, Verde };
                for (int i = 0; i < 3; i++)
                {
                    float x = 22f + i * 28f;
                    l.Caja(x - 11f, 10f, 22f, 40f, Papel); l.Caja(x - 9f, 12f, 18f, 36f, Tinta);
                    l.Circulo(x, 36f, 6f, cs[i]); l.Poli(cs[i], x - 9f, 12f, x - 7f, 26f, x + 7f, 26f, x + 9f, 12f);
                }
            };
            t["mirar_enemigos"] = t["mini_bestiario"];
            t["trucos"] = l =>
            {
                Cielo(l, new Color(0.20f, 0.24f, 0.32f), new Color(0.10f, 0.12f, 0.17f)); Piso(l);
                Zombi(l, 26f, 12f, 34f, 1);
                l.Flecha(46f, 30f, 60f, 30f, 3f, Oro);
                l.Caja(66f, 14f, 26f, 34f, Papel);
                for (int i = 0; i < 4; i++) l.Caja(70f, 40f - i * 7f, i == 3 ? 10f : 18f, 2.4f, Oscuro(Papel, 0.5f));
            };
            t["recorrer"] = t["mini_galerias"];
            t["probar"] = l =>
            {
                Cielo(l, new Color(0.30f, 0.20f, 0.38f), new Color(0.15f, 0.10f, 0.20f));
                if (l.Tactil) BotonTactil(l, 22f, 30f, 12f, Oro); else Mouse(l, 18f, 12f, 36f, 1);
                l.Estrella(66f, 32f, 16f, Naranja); l.Estrella(66f, 32f, 8f, Oro);
                l.Circulo(88f, 48f, 2.4f, Blanco); l.Circulo(46f, 50f, 1.8f, Blanco); l.Circulo(86f, 14f, 1.8f, Blanco);
            };
            return t;
        }
    }
}
