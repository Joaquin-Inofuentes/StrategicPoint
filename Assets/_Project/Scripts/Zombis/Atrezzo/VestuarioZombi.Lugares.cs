using UnityEngine;
using S = SP.Zombis.Lienzo.Superficie;

namespace SP.Zombis
{
    // Lo propio de cada lugar. Las piezas grandes van contra las paredes, en altura o fuera de la zona que se camina.
    public static partial class VestuarioZombi
    {
        static readonly Color Seco = new Color(0.58f, 0.5f, 0.28f), Verde = new Color(0.34f, 0.44f, 0.23f), Grava = new Color(0.42f, 0.4f, 0.37f),
            Palo = new Color(0.34f, 0.24f, 0.16f), Fierro = new Color(0.34f, 0.36f, 0.4f), Oxido = new Color(0.52f, 0.28f, 0.14f), SalBlanca = new Color(0.86f, 0.88f, 0.92f);

        // Menudencias en el piso: piedras, matas, hojas secas y papeles.
        static void Suelo(float x0, float z0, float x1, float z1, int piedras, int matas, int hojas, Color piedra, float y = 0f)
        {
            for (int i = 0; i < piedras; i++) a.Piedra(V(R(x0, x1), y + 0.015f, R(z0, z1)), R(0.025f, 0.08f), Tono(piedra, R(0.75f, 1.2f)));
            for (int i = 0; i < matas; i++)
            {
                var p = V(R(x0, x1), y, R(z0, z1));
                if (a.Libre(p, 0.3f)) a.Mata(p, R(0.12f, 0.3f), N(2) == 0 ? Seco : Verde);
            }
            for (int i = 0; i < hojas; i++) a.Hojarasca(V(R(x0, x1), y, R(z0, z1)), N(3) == 0 ? C(0.75f, 0.73f, 0.66f) : C(R(0.35f, 0.55f), R(0.25f, 0.36f), 0.14f));
        }

        // Postes con cables, de punta a punta.
        static void Linea(Color color, params Vector3[] pies)
        {
            for (int i = 0; i < pies.Length; i++)
            {
                var p = pies[i];
                a.Vara(p, p + V(0, 7f, 0), 0.13f, color, 7);
                a.Caja(p + V(0, 6.7f, 0), V(1.6f, 0.1f, 0.12f), color);
                if (i == 0) continue;
                foreach (float x in new[] { -0.7f, 0f, 0.7f }) a.Cable(pies[i - 1] + V(x, 6.75f, 0), p + V(x, 6.75f, 0), 0.6f);
            }
        }

        // Cosas sueltas lejos, para que el horizonte no quede vacio.
        static void Monte(float x0, float z0, float x1, float z1, int arboles, int pinos, int cactus)
        {
            for (int i = 0; i < arboles; i++) a.Arbol(V(R(x0, x1), 0, R(z0, z1)), R(4f, 7f));
            for (int i = 0; i < pinos; i++) a.Pino(V(R(x0, x1), 0, R(z0, z1)), R(4f, 8f));
            for (int i = 0; i < cactus; i++) a.Cactus(V(R(x0, x1), 0, R(z0, z1)), R(1.4f, 2.8f));
        }

        static void Casita(Vector3 p, float giro, float ancho, float alto, Color color)
        {
            var q = Quaternion.Euler(0, giro, 0);
            a.Caja(p + V(0, alto * 0.5f, 0), V(ancho, alto, ancho * 0.8f), color, V(0, giro, 0));
            var teja = N(2) == 0 ? C(0.45f, 0.22f, 0.17f) : C(0.28f, 0.3f, 0.35f);
            foreach (float s in new[] { -1f, 1f }) a.Caja(p + q * V(s * ancho * 0.26f, alto + ancho * 0.14f, 0), V(ancho * 0.6f, 0.14f, ancho * 0.9f), teja, V(0, giro, -s * 28f));
            for (int i = -1; i <= 1; i++)
                a.Caja(p + q * V(i * ancho * 0.28f, alto * 0.55f, -ancho * 0.41f), V(ancho * 0.14f, alto * 0.24f, 0.05f), N(3) == 0 ? C(0.85f, 0.62f, 0.3f) : C(0.12f, 0.15f, 0.2f), V(0, giro, 0), N(3) == 0 ? S.Luz : S.Brillo);
            a.Chimenea(p + q * V(ancho * 0.25f, alto + 0.1f, 0.2f));
        }

        static void Lugar(string tema)
        {
            switch (tema)
            {
                case "pueblo": Pueblo(); break;
                case "cordon": Cordon(); break;
                case "archivo": Archivo(); break;
                case "via": Via(); break;
                case "mina": Mina(); break;
                case "cuenca": Cuenca(); break;
                case "represa": Represa(); break;
                default: Arena(tema); break;
            }
        }

        static void Pueblo()
        {
            Suelo(-6.6f, 9f, 6.6f, 46f, 260, 30, 220, Grava);
            Suelo(-6f, 47f, 59f, 77f, 420, 60, 320, Grava);
            // cables de vereda a vereda y banderines de la fiesta que no se hizo
            foreach (float z in new[] { 12f, 22.5f, 35f, 45f }) { a.Cable(V(-6.8f, 5.2f, z), V(6.8f, 5.4f, z + R(-1.5f, 1.5f)), 0.5f); a.Cable(V(-6.8f, 4.7f, z + 0.4f), V(6.8f, 4.6f, z + 1.2f), 0.8f); }
            a.Guirnalda(V(-6.8f, 4.4f, 17f), V(6.8f, 4.4f, 19f), 0.7f, false);
            a.Guirnalda(V(-6.8f, 4.4f, 37f), V(6.8f, 4.2f, 35f), 0.7f, false);
            a.Guirnalda(V(-6.8f, 4.4f, 60f), V(8f, 5.2f, 69f), 0.9f, true);
            a.Guirnalda(V(8f, 5.2f, 69f), V(22f, 4.6f, 46.4f), 0.9f, true);
            a.Guirnalda(V(8f, 5.2f, 69f), V(24f, 4.6f, 77.6f), 0.9f, false);
            a.Vara(V(8, 0, 69.9f), V(8, 5.3f, 69f), 0.06f, Fierro);
            foreach (var p in new[] { V(-5.2f, 0, 75.8f), V(11f, 0, 76.4f), V(29.5f, 0, 76.6f), V(58.4f, 0, 76.4f), V(58.6f, 0, 57f), V(-5.6f, 0, 64f) }) a.Arbol(p, R(4f, 5.5f));
            a.Banco(V(14, 0, 77.1f), 180f); a.Banco(V(20, 0, 77.1f), 180f); a.Banco(V(-6.3f, 0, 72), 90f); a.Banco(V(13, 0, 46.8f), 0f);
            foreach (var p in new[] { V(17, 0, 77f), V(-6.3f, 0, 68), V(33f, 0, 46.8f) }) a.Arbusto(p, 0.45f, Verde);
            // senales, carros, lo que quedo de la evacuacion
            a.Senal(V(-6.3f, 0, 11.6f), 0f, C(0.15f, 0.35f, 0.6f));
            a.Senal(V(6.3f, 0, 45f), 0f, C(0.75f, 0.15f, 0.1f), 1);
            a.Senal(V(29f, 0, 53f), 90f, C(0.9f, 0.66f, 0.1f), 2);
            a.CarroDeCompras(V(46.4f, 0, 63.2f), 40f); a.CarroDeCompras(V(5.9f, 0, 33.6f), 100f);
            foreach (var p in new[] { V(-1.2f, 0, 22f), V(3.4f, 0, 25f), V(10, 0, 60.4f), V(22, 0, 54.4f), V(1, 0, 65f) }) a.Valija(p, R(0f, 360f), N(2) == 0 ? C(0.35f, 0.22f, 0.14f) : C(0.2f, 0.3f, 0.45f));
            foreach (var p in new[] { V(-1.8f, 0, 34f), V(2.2f, 0, 12f), V(16, 0, 55.6f) }) { a.Escombros(p, 0.5f, Grava); a.Tablas(p + V(0.8f, 0, 0.5f)); }
            // surtidores: matafuegos, conos y carteles de precio
            foreach (var x in new[] { 31.4f, 44.6f }) { a.Matafuego(V(x, 0, 61.4f)); a.Cono_(V(x, 0, 68f)); }
            foreach (var p in new[] { V(35.6f, 0, 61.5f), V(40.2f, 0, 68.4f) }) a.Cono_(p);
            a.Neumaticos(V(47.4f, 0, 63.4f), 4); a.Tambor(V(47.4f, 0, 72.6f), Oxido);
            // el pueblo sigue detras de las fachadas
            foreach (var p in new[] { V(-20, 0, 14), V(-21, 0, 40), V(-19, 0, 52), V(17, 0, 14), V(18, 0, 28), V(17, 0, 39), V(-20, 0, 70), V(68, 0, 52), V(69, 0, 72), V(14, 0, 90), V(62, 0, 90), V(-8, 0, 90) })
                Casita(p + V(R(-1f, 1f), 0, R(-2f, 2f)), p.x < 0 ? -90f : p.x > 60 ? 90f : p.z > 80 ? 0f : 90f, R(5f, 7f), R(3.6f, 5.2f), C(R(0.3f, 0.5f), R(0.28f, 0.38f), R(0.26f, 0.36f)));
            a.TanqueDeTecho(V(-11, 6f, 57), 1.5f);
            foreach (var x in new[] { -12.4f, -9.6f }) foreach (var z in new[] { 55.6f, 58.4f }) a.Vara(V(x, 0, z), V(x, 6f, z), 0.12f, Fierro);
            Linea(Palo, V(12, 0, 84), V(30, 0, 94), V(50, 0, 94), V(68, 0, 86), V(68, 0, 62), V(68, 0, 40));
            Monte(-40, 4, -24, 96, 14, 8, 0); Monte(20, 6, 42, 38, 8, 6, 0); Monte(72, 30, 90, 96, 10, 8, 0); Monte(-20, 92, 70, 112, 12, 14, 0);
        }

        static void Cordon()
        {
            Suelo(-21f, 9f, 21f, 67f, 520, 130, 160, Grava);
            Suelo(-13f, 69f, 13f, 93f, 200, 30, 60, Grava);
            // alambre de puas sobre el perimetro y el porton
            foreach (float x in new[] { -22f, 22f }) a.Concertina(V(x, 3.95f, 8), V(x, 3.95f, 68));
            foreach (float x in new[] { -14f, 14f }) a.Concertina(V(x, 3.95f, 68), V(x, 3.95f, 106));
            a.Concertina(V(-22, 4.55f, 68), V(-4.6f, 4.55f, 68)); a.Concertina(V(4.6f, 4.55f, 68), V(22, 4.55f, 68));
            foreach (var z in new[] { 14f, 44f, 72f, 90f })
                foreach (var x in new[] { -5.4f, 5.4f }) if (N(3) != 0) a.Cono_(V(x + R(-0.2f, 0.2f), 0, z + R(-2f, 2f)));
            a.Valla(V(-6.4f, 0, 66.6f), 0f); a.Valla(V(6.4f, 0, 66.6f), 0f); a.Valla(V(-6.2f, 0, 48f), 90f); a.Valla(V(6.2f, 0, 20f), 90f);
            foreach (var p in new[] { V(-21.3f, 0, 34), V(21.3f, 0, 36), V(-21.3f, 0, 64), V(21.3f, 0, 20) }) a.Jersey(p, 90f);
            a.Senal(V(5.8f, 0, 12f), 0f, C(0.15f, 0.35f, 0.6f)); a.Senal(V(-5.8f, 0, 40f), 0f, C(0.75f, 0.15f, 0.1f), 1); a.Senal(V(5.8f, 0, 56f), 0f, C(0.9f, 0.66f, 0.1f), 2);
            a.Senal(V(-5.8f, 0, 76f), 0f, C(0.2f, 0.45f, 0.25f));
            // lo que se llevaba la gente
            foreach (var p in new[] { V(-3.8f, 0, 19f), V(4f, 0, 26f), V(-4.1f, 0, 33.4f), V(-1f, 0, 39f), V(4.4f, 0, 39.4f), V(-5.6f, 0, 56f), V(1.2f, 0, 21.4f), V(3.6f, 0, 51f) })
            {
                a.Valija(p, R(0f, 360f), C(R(0.2f, 0.5f), R(0.2f, 0.35f), R(0.14f, 0.45f)));
                if (N(2) == 0) a.Valija(p + V(0.5f, 0, 0.2f), R(0f, 360f), C(0.35f, 0.22f, 0.14f));
            }
            a.Bicicleta(V(-21.5f, 0, 22f), 0f, C(0.18f, 0.36f, 0.55f)); a.CarroDeCompras(V(4.8f, 0, 47f), 20f);
            foreach (var p in new[] { V(-21.2f, 0, 58f), V(21.2f, 0, 66f), V(-13.2f, 0, 100f), V(13.2f, 0, 72f) }) a.Pila(p, p.x < 0 ? 90f : -90f, C(0.36f, 0.4f, 0.22f));
            // focos, guirnalda de obra y antena del puesto
            foreach (var z in new[] { 24f, 52f }) { a.Guirnalda(V(-21.8f, 3.7f, z), V(-6f, 4.6f, z + 3f), 0.7f, true); a.Vara(V(-6f, 0, z + 3f), V(-6f, 4.6f, z + 3f), 0.06f, Fierro); }
            a.Antena(V(-18, 3.4f, 30), 4f); a.Parabolica(V(-12, 3.4f, 38), 40f); a.TanqueDeTecho(V(-17, 3.4f, 36), 0.7f);
            foreach (var x in new[] { -25f, 25f })
                foreach (var z in new[] { 20f, 58f, 92f })
                {
                    a.Vara(V(x, 0, z), V(x, 9f, z), 0.14f, Fierro);
                    a.Caja(V(x, 9.1f, z), V(0.3f, 0.4f, 1.2f), Fierro);
                    a.Caja(V(x - Mathf.Sign(x) * 0.18f, 9.1f, z), V(0.05f, 0.3f, 1f), C(0.9f, 0.92f, 0.85f), default, S.Luz);
                }
            // campamento y cola de vehiculos del otro lado de la pared
            foreach (var p in new[] { V(-33, 0, 14), V(-32, 0, 30), V(33, 0, 22), V(32, 0, 62) }) Casita(p, p.x < 0 ? -90f : 90f, 5f, 3f, C(0.3f, 0.34f, 0.24f));
            for (int i = 0; i < 7; i++) a.Vehiculo(V(R(-2f, 2f), 0, -8f - i * 6f), R(-8f, 8f), C(R(0.2f, 0.6f), R(0.2f, 0.5f), R(0.2f, 0.5f)), i % 3 == 2 ? 2 : i % 2);
            a.Vehiculo(V(-27, 0, 48), 8f, C(0.7f, 0.55f, 0.12f), 2, true); a.Vehiculo(V(27, 0, 44), 190f, C(0.3f, 0.34f, 0.2f), 1);
            Monte(-48, 0, -36, 120, 12, 14, 0); Monte(36, 0, 48, 120, 12, 14, 0); Monte(-26, 110, 26, 126, 8, 10, 0);
        }

        static void Archivo()
        {
            Suelo(-17f, 9f, 17f, 19f, 90, 30, 90, Grava);
            var papel = C(0.8f, 0.78f, 0.68f);
            for (int i = 0; i < 520; i++) a.Hojarasca(V(R(-17f, 17f), R(0f, 0.012f), R(21f, 56f)), Tono(papel, R(0.75f, 1.05f)));
            // cabriadas a la vista sobre el hall, con lamparas colgando
            var viga = C(0.36f, 0.27f, 0.18f);
            for (float z = 24f; z <= 56f; z += 6.4f)
            {
                a.Caja(V(0, 4.9f, z), V(36f, 0.16f, 0.16f), viga);
                for (float x = -16f; x <= 12f; x += 4f) { a.Vara(V(x, 4.9f, z), V(x + 2f, 6.1f, z), 0.05f, viga); a.Vara(V(x + 2f, 6.1f, z), V(x + 4f, 4.9f, z), 0.05f, viga); }
                a.Caja(V(0, 6.1f, z), V(32f, 0.1f, 0.1f), viga);
                foreach (var x in new[] { -12f, -2.5f, 2.5f, 12f }) a.Colgante(V(x, 4.82f, z), R(0.5f, 1f), N(3) == 0 ? C(0.5f, 0.8f, 0.9f) : C(0.9f, 0.7f, 0.4f));
            }
            for (float x = -16f; x <= 16f; x += 8f) a.Cable(V(x, 4.9f, 24f), V(x + R(-2f, 2f), 4.9f, 56f), R(0.3f, 0.9f));
            a.Caneria(0.14f, C(0.3f, 0.42f, 0.46f), V(-17.5f, 3.4f, 9f), V(-17.5f, 3.4f, 59f));
            a.Caneria(0.14f, Oxido, V(17.5f, 3.1f, 9f), V(17.5f, 3.1f, 59f));
            foreach (var p in new[] { V(-16.8f, 0, 30f), V(-16.8f, 0, 22f), V(16.8f, 0, 52f), V(16.8f, 0, 23f), V(16.8f, 0, 29f) }) a.Escritorio(p, p.x < 0 ? 90f : -90f);
            foreach (var p in new[] { V(-15.4f, 0, 30f), V(15.6f, 0, 23f), V(-9, 0, 23f), V(13.6f, 0, 40f), V(-7.6f, 0, 52f), V(3.4f, 0, 52f) }) a.Silla(p, R(0f, 360f), C(0.28f, 0.32f, 0.4f), N(2) == 0);
            foreach (var p in new[] { V(-17.3f, 0, 37f), V(17.3f, 0, 57f), V(-4.6f, 0, 58.6f) }) a.Pila(p, p.x < 0 ? 90f : -90f, C(0.6f, 0.46f, 0.28f));
            // el patio de carga
            a.Vehiculo(V(-25, 0, 16), 0f, C(0.22f, 0.3f, 0.42f), 1); a.Vehiculo(V(25, 0, 30), 180f, C(0.6f, 0.58f, 0.52f), 2, true);
            a.Pallet(V(-15, 0, 18.8f), 4f, 4); a.Pallet(V(14.8f, 0, 18.8f), -6f, 3);
            a.Guirnalda(V(-17.8f, 3.8f, 14f), V(17.8f, 3.8f, 14f), 0.9f, true);
            a.TanqueDeTecho(V(-14, 4.5f, 21.6f), 1f); a.TanqueDeTecho(V(13, 4.5f, 21.6f), 0.8f);
            a.Antena(V(8, 4.5f, 21.2f), 3f); a.Parabolica(V(-6, 4.5f, 21.2f), 160f, 0.8f);
            foreach (var p in new[] { V(-30, 0, 30), V(-31, 0, 52), V(30, 0, 14), V(31, 0, 50), V(-30, 0, 78) }) Casita(p, p.x < 0 ? -90f : 90f, R(6f, 8f), R(5f, 8f), C(R(0.34f, 0.44f), 0.25f, 0.2f));
            Monte(-46, 0, -36, 100, 12, 6, 0); Monte(36, 0, 46, 100, 12, 6, 0);
        }

        static void Via()
        {
            Suelo(-26f, 10f, 26f, 102f, 1100, 120, 120, C(0.36f, 0.33f, 0.3f));
            // porticos de la catenaria
            for (float z = 20f; z <= 100f; z += 16f)
            {
                foreach (var x in new[] { -14.5f, 14.5f }) { a.Vara(V(x, 0, z), V(x, 7.2f, z), 0.14f, Fierro, 7); a.Caja(V(x, 0.2f, z), V(0.6f, 0.4f, 0.6f), C(0.45f, 0.44f, 0.42f)); }
                a.Vara(V(-14.5f, 6.9f, z), V(14.5f, 6.9f, z), 0.08f, Fierro); a.Vara(V(-14.5f, 7.3f, z), V(14.5f, 7.3f, z), 0.05f, Fierro);
                for (float x = -14f; x < 14f; x += 2f) a.Vara(V(x, 6.9f, z), V(x + 1f, 7.3f, z), 0.03f, Fierro, 4);
                foreach (var x in new[] { -9f, 0f, 9f })
                {
                    a.Vara(V(x, 6.9f, z), V(x, 6.3f, z), 0.025f, Fierro, 4);
                    if (z < 100f) a.Cable(V(x, 6.3f, z), V(x, 6.3f, z + 16f), 0.15f);
                }
            }
            // durmientes, rieles de repuesto, ruedas y pallets contra el alambrado
            foreach (var z in new[] { 12f, 40f, 55f, 86f, 100f })
                foreach (var x in new[] { -26.8f, 26.8f })
                {
                    if (N(2) == 0) { for (int i = 0; i < 9; i++) a.Caja(V(x + (i % 3 - 1) * 0.3f, 0.1f + 0.18f * (i / 3), z), V(0.26f, 0.17f, 2.4f), Tono(Palo, R(0.7f, 1.1f))); }
                    else { a.Neumaticos(V(x, 0, z), 3); a.Pallet(V(x, 0, z + 1.6f), R(-20f, 20f), 3); }
                }
            foreach (var p in new[] { V(-5, 0, 22f), V(4.6f, 0, 57f), V(-4.8f, 0, 70f), V(12, 0, 98f) }) a.Tablas(p);
            foreach (var p in new[] { V(-4.4f, 0, 12f), V(4.4f, 0, 34f), V(-4.4f, 0, 84f) }) a.Senal(p, 0f, N(2) == 0 ? C(0.9f, 0.66f, 0.1f) : C(0.75f, 0.15f, 0.1f), 2);
            a.Guirnalda(V(-13f, 5f, 29f), V(12.4f, 4.2f, 29f), 0.8f, true);
            // depositos y silos detras del cierre
            var chapa = C(0.34f, 0.3f, 0.28f);
            foreach (var p in new[] { V(-40, 0, 24), V(-42, 0, 58), V(40, 0, 70), V(41, 0, 100), V(40, 0, 16) }) Casita(p, p.x < 0 ? -90f : 90f, R(9f, 13f), R(5f, 7f), Tono(chapa, R(0.8f, 1.2f)));
            foreach (var p in new[] { V(36, 0, 48), V(36, 0, 56), V(-36, 0, 88) })
            {
                a.Cono(p + V(0, 5f, 0), 2.6f, 2.6f, 10f, C(0.55f, 0.53f, 0.5f), 12);
                a.Cono(p + V(0, 10.8f, 0), 2.7f, 0.3f, 1.6f, Oxido, 12);
                for (float y = 2f; y < 10f; y += 2f) a.Cono(p + V(0, y, 0), 2.66f, 2.66f, 0.12f, Fierro, 12);
                a.Escalera(p + V(p.x > 0 ? -2.6f : 2.6f, 0, 0), 10f, p.x > 0 ? Vector3.left : Vector3.right, Oxido);
            }
            Monte(-58, 0, -46, 120, 10, 0, 8); Monte(46, 0, 58, 120, 10, 0, 8);
        }

        static void Mina()
        {
            var roca = C(0.38f, 0.32f, 0.28f); var madera = C(0.46f, 0.32f, 0.18f); var celeste = C(0.45f, 0.8f, 0.9f);
            Suelo(-12f, 9f, 12f, 33f, 260, 0, 0, roca); Suelo(-5.5f, 34f, 5.5f, 57f, 150, 0, 0, roca); Suelo(-10f, 58f, 10f, 73f, 140, 0, 0, roca);
            Suelo(-10f, 75f, 10f, 99f, 220, 0, 0, roca, 4f);
            // pie de cada pared de roca: piedras, estalagmitas y vetas de sal que alumbran
            for (int r = 0; r < rocas.Count; r += 2)
            {
                Vector3 desde = rocas[r], hasta = rocas[r + 1];
                var d = hasta - desde; float largo = d.magnitude; var eje = d / largo; var lado = Vector3.Cross(Vector3.up, eje);
                for (float s = 0.8f; s < largo; s += 1.5f)
                    foreach (var k in new[] { -1f, 1f })
                    {
                        var p = desde + eje * (s + R(-0.4f, 0.4f)) + lado * k * R(0.75f, 1f);
                        if (!a.Libre(p, 0.4f)) continue;
                        int que = N(12);
                        if (que < 4) a.Piedra(p + V(0, 0.12f, 0), R(0.15f, 0.36f), Tono(roca, R(0.8f, 1.2f)));
                        else if (que < 6) for (int i = 0; i < 3; i++) { float h = R(0.25f, 0.8f); a.Cono(p + eje * R(-0.3f, 0.3f) + V(0, h * 0.5f, 0), h * 0.18f, 0.01f, h, Tono(roca, 1.1f), 6); }
                        else if (que == 6) a.Cristales(p, R(0.16f, 0.3f), celeste);
                        else if (que == 7) a.Cristales(p + V(0, R(1.2f, 2.8f), 0) - lado * k * 0.35f, R(0.1f, 0.18f), celeste);
                        else if (que == 8) a.Escombros(p, 0.45f, roca);
                    }
                // cable con lamparitas a lo largo de la galeria
                var alto = V(0, 3.1f, 0) + lado * 0.8f;
                if (largo > 5f)
                {
                    a.Cable(desde + alto, hasta + alto, 0.25f);
                    for (float s = 2f; s < largo - 1f; s += 4f) a.Cono(desde + eje * s + alto + V(0, -0.3f, 0), 0.07f, 0.05f, 0.12f, C(1f, 0.72f, 0.35f), 8, default, S.Luz);
                }
            }
            // tablestacas y vigas en las galerias
            foreach (float z in new[] { 13f, 21f, 29f }) for (float x = -5f; x <= 5f; x += 2.5f) a.Caja(V(x, 5.25f, z + R(-0.2f, 0.2f)), V(0.14f, 0.1f, 2.6f), Tono(madera, R(0.7f, 1.1f)), V(0, R(-8f, 8f), 0));
            foreach (float z in new[] { 36.5f, 42f, 47.5f, 53f }) for (float x = -2f; x <= 2f; x += 1f) a.Caja(V(x, 4.25f, z + 1.4f), V(0.12f, 0.08f, 3f), Tono(madera, R(0.7f, 1.1f)), V(0, R(-6f, 6f), 0));
            a.Caneria(0.32f, C(0.42f, 0.46f, 0.4f), V(-12.4f, 3.9f, 9f), V(-12.4f, 3.9f, 33f));
            for (float z = 11f; z < 33f; z += 3f) a.Cono(V(-12.4f, 3.9f, z), 0.36f, 0.36f, 0.14f, Oxido, 10, V(90, 0, 0));
            a.Caneria(0.1f, Oxido, V(5.3f, 3.6f, 34f), V(5.3f, 3.6f, 57f));
            // dinamita, herramientas, jaulas de explosivos
            foreach (var p in new[] { V(-12f, 0, 31f), V(12f, 0, 10.5f), V(-9.6f, 0, 60f) })
            {
                a.Caja3(p, 0.6f, 12f, C(0.62f, 0.2f, 0.12f));
                for (int i = 0; i < 5; i++) a.Vara(p + V(-0.18f + i * 0.09f, 0.66f, -0.2f), p + V(-0.18f + i * 0.09f, 0.66f, 0.2f), 0.035f, C(0.75f, 0.18f, 0.12f), 6);
                a.Tambor(p + V(0.8f, 0, 0), Oxido);
            }
            foreach (var p in new[] { V(-12.5f, 0, 13f), V(12.4f, 0, 26f), V(-9.8f, 0, 70f), V(9.8f, 0, 60f) })
                for (int i = 0; i < 3; i++)
                {
                    var pie = p + V(0, 0, i * 0.35f); var punta = pie + V(p.x < 0 ? -0.3f : 0.3f, 1.2f, 0);
                    a.Vara(pie, punta, 0.028f, madera, 5);
                    a.Vara(punta + V(0, 0, -0.22f), punta + V(0, 0, 0.22f), 0.035f, Fierro, 5);
                }
            a.Carretilla(V(-11.8f, 0, 27.5f), 180f, Oxido); a.Carretilla(V(9.6f, 0, 66f), 0f, Oxido);
        }

        static void Cuenca()
        {
            Suelo(-28f, 9f, 28f, 82f, 900, 90, 0, SalBlanca);
            Suelo(-22f, 86f, 22f, 120f, 200, 0, 60, Grava);
            foreach (var p in new[] { V(-24, 0, 20), V(19, 0, 37), V(-27, 0, 66), V(27.6f, 0, 74), V(-18, 0, 12), V(16, 0, 79), V(-2, 0, 42) })
            {
                for (int i = 0; i < 4; i++) a.Cristales(p + V(R(-1.2f, 1.2f), 0, R(-1.2f, 1.2f)), R(0.16f, 0.45f), SalBlanca, false);
            }
            foreach (var p in new[] { V(-28.6f, 0, 12f), V(-28.6f, 0, 32f), V(28.6f, 0, 20f), V(28.6f, 0, 58f), V(-28.6f, 0, 80f) })
            {
                a.Sacos(p, 90f, 4, C(0.82f, 0.82f, 0.78f)); a.Pallet(p + V(0, 0, 2.2f), R(-10f, 10f), 2); a.Sacos(p + V(0, 0.34f, 2.2f), 90f, 2, C(0.82f, 0.82f, 0.78f));
            }
            foreach (var p in new[] { V(-6, 0, 14f), V(6.4f, 0, 47f), V(-5, 0, 76f) }) a.Senal(p, 0f, C(0.9f, 0.66f, 0.1f), 2);
            foreach (var p in new[] { V(-19f, 0, 29f), V(13f, 0, 41f), V(-3f, 0, 61f), V(19f, 0, 71f) }) { a.Arbusto(p, 0.4f, Seco); a.Mata(p + V(0.9f, 0, 0.4f), 0.45f, Seco); }
            a.Alambrado(V(-8.6f, 0, 9f), V(-19f, 0, 9.4f), 1.6f, Oxido); a.Alambrado(V(8.6f, 0, 9f), V(19f, 0, 9.4f), 1.6f, Oxido);
            // patio de la estacion: canos, valvulas, tableros y faroles
            a.Caneria(0.3f, C(0.3f, 0.46f, 0.52f), V(-23.4f, 0.6f, 86f), V(-23.4f, 0.6f, 120f));
            a.Caneria(0.3f, Oxido, V(23.4f, 1.4f, 86f), V(23.4f, 1.4f, 120f));
            foreach (var z in new[] { 92f, 102f, 114f })
            {
                a.Valvula(V(-23.1f, 0.9f, z), Vector3.right, C(0.75f, 0.16f, 0.1f)); a.Valvula(V(23.1f, 1.7f, z), Vector3.left, C(0.9f, 0.66f, 0.1f));
                a.Vara(V(-23.4f, 0, z + 3f), V(-23.4f, 0.6f, z + 3f), 0.08f, Fierro); a.Vara(V(23.4f, 0, z + 3f), V(23.4f, 1.4f, z + 3f), 0.08f, Fierro);
            }
            foreach (var x in new[] { -13f, 13f })
                foreach (var z in new[] { 86.4f, 108f })
                {
                    a.Vara(V(x, 0, z), V(x, 5.4f, z), 0.1f, Fierro);
                    a.Caja(V(x, 5.45f, z), V(0.7f, 0.18f, 0.35f), Fierro); a.Caja(V(x, 5.33f, z), V(0.55f, 0.06f, 0.26f), C(0.95f, 0.85f, 0.6f), default, S.Luz);
                }
            a.Guirnalda(V(-13f, 5.2f, 86.4f), V(13f, 5.2f, 86.4f), 0.5f, true);
            a.Cable(V(-13f, 5.4f, 108f), V(13f, 5.4f, 108f), 0.7f);
            a.Pila(V(-22.4f, 0, 98f), 90f, C(0.36f, 0.4f, 0.22f)); a.Pila(V(22.4f, 0, 110f), -90f, C(0.45f, 0.31f, 0.18f));
            for (int i = 0; i < 6; i++) a.Tambor(V(-22.6f + (i % 2) * 0.7f, 0, 118f - (i / 2) * 0.7f), i % 3 == 0 ? C(0.18f, 0.36f, 0.55f) : Oxido);
            // camiones de la salinera detras de los farallones y postes de fondo
            foreach (var p in new[] { V(-36, 0, 22), V(-37, 0, 50), V(36, 0, 38), V(35, 0, 70) }) a.Vehiculo(p, R(-30f, 30f), C(0.7f, 0.52f, 0.1f), 1, N(2) == 0);
            Linea(Palo, V(34, 0, 6), V(34, 0, 28), V(34, 0, 54), V(34, 0, 82));
            Monte(-52, 0, -38, 130, 6, 0, 16); Monte(38, 0, 52, 130, 6, 0, 16);
        }

        static void Represa()
        {
            Suelo(-11f, 9f, 11f, 37f, 260, 50, 90, Grava);
            Suelo(-28f, 40f, 28f, 57f, 280, 50, 70, Grava);
            Suelo(-28f, 60f, 28f, 85f, 220, 0, 0, Grava);
            // barandas de la explanada y del dique
            foreach (var z in new[] { 85.6f }) for (float x = -27f; x < 27f; x += 2f)
            {
                if (Mathf.Abs(x) < 4f) continue;
                a.Vara(V(x, 0, z), V(x, 1.1f, z), 0.04f, C(0.9f, 0.66f, 0.1f));
                a.Vara(V(x, 1.1f, z), V(x + 2f, 1.1f, z), 0.035f, C(0.9f, 0.66f, 0.1f));
                a.Vara(V(x, 0.6f, z), V(x + 2f, 0.6f, z), 0.025f, C(0.9f, 0.66f, 0.1f));
            }
            a.Caneria(0.34f, C(0.3f, 0.46f, 0.52f), V(-29.2f, 0.7f, 60f), V(-29.2f, 0.7f, 84f));
            a.Caneria(0.34f, Oxido, V(29.2f, 1.6f, 60f), V(29.2f, 1.6f, 84f));
            foreach (var z in new[] { 63f, 77f }) { a.Valvula(V(-28.8f, 1f, z), Vector3.right, C(0.75f, 0.16f, 0.1f)); a.Valvula(V(28.8f, 1.9f, z), Vector3.left, C(0.9f, 0.66f, 0.1f)); }
            foreach (var x in new[] { -16f, -8f, 8f, 16f })
                foreach (var z in new[] { 44f, 61f, 80f })
                {
                    a.Vara(V(x, 0, z), V(x, 4.6f, z), 0.08f, Fierro);
                    a.Caja(V(x, 4.66f, z), V(0.6f, 0.16f, 0.3f), Fierro); a.Caja(V(x, 4.55f, z), V(0.48f, 0.06f, 0.22f), C(0.8f, 0.88f, 1f), default, S.Luz);
                }
            for (float x = -16f; x < 16f; x += 8f) a.Cable(V(x, 4.6f, 80f), V(x + 8f, 4.6f, 80f), 0.4f);
            a.Guirnalda(V(-11.8f, 4.6f, 16f), V(11.8f, 4.6f, 16f), 0.9f, true); a.Guirnalda(V(-11.8f, 4.6f, 32f), V(11.8f, 4.6f, 32f), 0.9f, true);
            foreach (var p in new[] { V(-5.4f, 0, 14f), V(5.2f, 0, 30f), V(-5.4f, 0, 45f) }) a.Senal(p, 0f, C(0.2f, 0.4f, 0.65f));
            foreach (var p in new[] { V(-6, 0, 22f), V(6, 0, 35f) }) { a.Jersey(p + V(Mathf.Sign(p.x) * 5f, 0, 0), 90f); }
            a.Vehiculo(V(-19, 0, 24f), 0f, C(0.36f, 0.4f, 0.22f), 1); a.Vehiculo(V(19, 0, 16f), 20f, C(0.6f, 0.58f, 0.52f), 0, true);
            // pinos en la quebrada y torres de alta tension sobre las rocas
            foreach (var lado in new[] { -1f, 1f })
            {
                for (int i = 0; i < 30; i++) a.Pino(V(lado * R(15.5f, 20f), 0, R(2f, 36f)), R(3.5f, 7f));
                for (int i = 0; i < 26; i++) a.Pino(V(lado * R(33f, 38f), 0, R(38f, 88f)), R(4f, 9f));
                var t = V(lado * 30f, 0, 24f);
                foreach (float x in new[] { -1.6f, 1.6f })
                    foreach (float z in new[] { -1.6f, 1.6f }) a.Vara(t + V(x, 0, z), t + V(x * 0.25f, 18f, z * 0.25f), 0.14f, Fierro);
                for (float y = 3f; y < 18f; y += 3f) { float k = 1.6f * (1f - 0.75f * y / 18f); a.Vara(t + V(-k, y, -k), t + V(k, y + 1.5f, k), 0.06f, Fierro); a.Vara(t + V(k, y, -k), t + V(-k, y + 1.5f, k), 0.06f, Fierro); }
                a.Caja(t + V(0, 17f, 0), V(6f, 0.18f, 0.18f), Fierro);
                a.Cable(t + V(-2.8f, 17f, 0), V(lado * 24f, 14f, 92f), 3f); a.Cable(t + V(2.8f, 17f, 0), V(lado * 30f, 14f, 92f), 3f);
                for (int i = 0; i < 40; i++) a.Junco(V(lado * R(24f, 29f), 0, R(40f, 56f)));
            }
            Monte(-60, -12, -44, 100, 0, 30, 0); Monte(44, -12, 60, 100, 0, 30, 0); Monte(-30, -22, 30, -8, 4, 18, 0);
        }

        // Arenas de la supervivencia: el patio es de 40 x 40; afuera, un anillo de lo que corresponda (dejando libres las cuatro entradas).
        static void Arena(string tema)
        {
            bool playa = tema == "olas_playa", represa = tema == "olas_represa";
            var piedra = playa ? C(0.4f, 0.34f, 0.28f) : Grava;
            Suelo(-19f, -19f, 19f, 19f, 420, 45, playa ? 40 : 110, piedra);
            Suelo(-40f, -40f, 40f, 40f, 500, 260, 0, piedra);
            for (int lado = 0; lado < 4; lado++)
            {
                var q = Quaternion.Euler(0, 90f * lado, 0);
                Vector3 P(float x, float y, float z) => q * V(x, y, z);
                if (represa && lado % 2 == 1) continue;                       // ahi esta el embalse
                if (represa && lado == 0) continue;                           // y ahi el dique
                a.Concertina(P(-19.6f, 3.05f, 20f), P(-2.6f, 3.05f, 20f));
                a.Concertina(P(2.6f, 3.05f, 20f), P(19.6f, 3.05f, 20f));
                foreach (float x in new[] { -30f, -19f, 19f, 30f })
                {
                    var p = P(x + R(-2f, 2f), 0, R(28f, 34f));
                    if (playa && N(2) == 0)
                    {
                        var c = C(R(0.2f, 0.55f), R(0.2f, 0.35f), R(0.1f, 0.3f));
                        for (int k = 0; k <= N(3); k++)
                        {
                            a.Caja(p + V(0, 1.3f + 2.6f * k, 0), V(6f, 2.55f, 2.5f), Tono(c, 1f - 0.12f * k), V(0, 90f * lado + R(-6f, 6f), 0), S.Mate, true);
                            for (float s = -2.6f; s <= 2.6f; s += 0.52f) a.Caja(p + q * V(s, 1.3f + 2.6f * k, -1.28f), V(0.12f, 2.3f, 0.06f), Tono(c, 0.7f - 0.08f * k), V(0, 90f * lado, 0));
                        }
                    }
                    else Casita(p, 90f * lado, R(6f, 9f), R(4f, 7f), playa ? C(0.34f, 0.26f, 0.22f) : C(R(0.32f, 0.48f), R(0.3f, 0.4f), R(0.3f, 0.4f)));
                }
                foreach (float x in new[] { -13f, 13f })
                {
                    var p = P(x + R(-2f, 2f), 0, R(23.5f, 26f));
                    if (playa) { a.Pallet(p, R(0f, 90f), 4); a.Tambor(p + V(1.4f, 0, 0), Oxido); a.Tambor(p + V(1.4f, 0, 0.8f), Oxido); }
                    else a.Arbol(p, R(4f, 6f));
                }
                Linea(Palo, P(-34f, 0, 25f), P(-12f, 0, 25f));
                a.Vehiculo(P(R(12f, 17f), 0, 23f), 90f * lado + 90f + R(-20f, 20f), C(R(0.2f, 0.6f), R(0.2f, 0.4f), R(0.2f, 0.45f)), N(2), true);
            }
            for (int i = 0; i < 24; i++)
            {
                float ang = i * 15f * Mathf.Deg2Rad;
                var p = V(Mathf.Sin(ang) * R(40f, 46f), 0, Mathf.Cos(ang) * R(40f, 46f));
                if (represa && (Mathf.Abs(p.x) > 32f || p.z > 34f)) continue;
                if (tema == "olas_estacion") a.Arbol(p, R(5f, 8f)); else if (represa) a.Pino(p, R(6f, 10f)); else a.Cactus(p, R(2f, 3.5f));
            }

            if (tema == "olas_estacion")
            {
                a.CarroDeCompras(V(-10, 0, 12f), 25f); a.CarroDeCompras(V(-18.6f, 0, 11f), 80f);
                foreach (float x in new[] { -12f, 12f }) { a.Matafuego(V(x + 0.6f, 0, 1f)); a.Cono_(V(x - Mathf.Sign(x) * 1.6f, 0, 0.4f)); a.Cono_(V(x - Mathf.Sign(x) * 1.6f, 0, 9.6f)); }
                a.Pila(V(18.6f, 0, 8f), -90f, C(0.6f, 0.46f, 0.28f)); a.Neumaticos(V(18.8f, 0, -8f), 4); a.Neumaticos(V(18.1f, 0, -8.8f), 3);
                for (int i = 0; i < 6; i++) a.Cono(V(-19f, 0.35f, -10f - i * 0.5f), 0.2f, 0.2f, 0.7f, C(0.75f, 0.35f, 0.1f), 10, default, S.Brillo);
                a.Senal(V(-4f, 0, 18.8f), 0f, C(0.15f, 0.35f, 0.6f)); a.Senal(V(18.8f, 0, 4f), 90f, C(0.75f, 0.15f, 0.1f), 1);
                a.Guirnalda(V(-12f, 4.2f, 10f), V(-19.6f, 2.9f, 19.4f), 0.4f, true); a.Guirnalda(V(-12f, 4.2f, 0f), V(12f, 4.2f, 0f), 1f, false);
                a.TanqueDeTecho(V(-15.5f, 3.25f, 16f), 0.8f); a.Aire(V(-10.5f, 2.6f, 12.5f), Vector3.back); a.Antena(V(-11f, 3.25f, 17f), 2.4f); a.Ventilacion(V(-13f, 3.25f, 14f));
                a.Caja(V(-13.5f, 3.28f, 15f), V(9.4f, 0.14f, 5.4f), C(0.2f, 0.22f, 0.24f));
                a.Toldo(V(-13.5f, 2.75f, 12.46f), Vector3.back, 8.6f, C(0.6f, 0.18f, 0.14f));
            }
            else if (playa)
            {
                foreach (var p in new[] { V(-18.6f, 0, -6f), V(18.6f, 0, 15f), V(-18.6f, 0, 17f) }) { a.Pallet(p, 90f, 5); a.Tambor(p + V(0, 0, 1.3f), C(0.18f, 0.36f, 0.55f)); }
                for (int i = 0; i < 12; i++) a.Caja(V(9f + (i % 3) * 0.32f, 0.1f + 0.19f * (i / 3), -18.6f), V(0.28f, 0.18f, 2.2f), Tono(Palo, R(0.7f, 1.1f)), V(0, 90f, 0));
                a.Carretilla(V(-9f, 0, 18.6f), 90f, Oxido); a.Carretilla(V(18.4f, 0, -2f), 30f, Oxido);
                foreach (var p in new[] { V(-3.6f, 0, 18.8f), V(18.8f, 0, -5f), V(-18.8f, 0, 6f) }) a.Senal(p, p.x > 10 ? 90f : p.x < -10 ? -90f : 0f, C(0.9f, 0.66f, 0.1f), 2);
                a.Guirnalda(V(-17f, 5.2f, 3f), V(17f, 5.2f, -17f), 1.2f, true);
            }
            else
            {
                foreach (float x in new[] { -19f, 19f })
                    for (float z = -17f; z <= 17f; z += 34f) { a.Valvula(V(x, 1.1f, z * 0.5f), x < 0 ? Vector3.right : Vector3.left, C(0.75f, 0.16f, 0.1f)); }
                a.Caneria(0.26f, C(0.3f, 0.46f, 0.52f), V(-19.4f, 2.3f, -19f), V(-19.4f, 2.3f, -3f));
                a.Caneria(0.26f, Oxido, V(19.4f, 1.9f, 3f), V(19.4f, 1.9f, 19f));
                for (float x = -32f; x <= 32f; x += 2.5f)
                {
                    a.Vara(V(x, 14f, 38.6f), V(x, 15.2f, 38.6f), 0.08f, C(0.9f, 0.66f, 0.1f));
                    if (x < 32f) a.Vara(V(x, 15.2f, 38.6f), V(x + 2.5f, 15.2f, 38.6f), 0.07f, C(0.9f, 0.66f, 0.1f));
                }
                for (int i = -3; i <= 3; i++) a.Caja(V(i * 8f, 13f, 38.3f), V(0.5f, 0.5f, 0.3f), C(1f, 0.85f, 0.55f), default, S.Luz);
                for (int i = 0; i < 50; i++) { a.Junco(V((i % 2 == 0 ? -1f : 1f) * R(30f, 33f), 0, R(-36f, 34f))); }
                a.Guirnalda(V(-17f, 5f, 17f), V(17f, 5f, 17f), 1.2f, true);
                foreach (var p in new[] { V(-18.6f, 0, 16f), V(18.6f, 0, -17f), V(-18.6f, 0, -9f) }) { a.Pila(p, p.x < 0 ? 90f : -90f, C(0.36f, 0.4f, 0.22f)); }
                for (int i = 0; i < 6; i++) a.Tambor(V(9f + i * 0.75f, 0, -18.8f), i % 2 == 0 ? C(0.18f, 0.36f, 0.55f) : C(0.9f, 0.66f, 0.1f));
            }
        }
    }
}
