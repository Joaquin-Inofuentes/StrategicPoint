using UnityEngine;
using SP.Niveles;

namespace SP.EditorTools
{
    // Plano de N5 LA ANTENA (7.G): 110 x 200 m. Al sur el valle (z -100..0) con dos nidos de francotirador de rampa trasera; al norte la
    // colina de 3 terrazas (alturas 3, 6 y 9) con la antena en la cima. Se sube por el sur; los frentes enemigos entran por N, E y O.
    // Solo geometria y marcadores: los enemigos los crea Nivel5_LaAntena en partida.
    public static class Plano_Nivel5
    {
        const float Paso = 3f, LargoDeRampa = 10f, AnchoDeRampa = 6f;

        public static string Generar()
        {
            KitDePlano.Base("Nivel5", 110f, 200f, new Vector3(0f, 0f, -88f));
            Valle();
            Colina();
            Cima();
            Marcadores();

            var cima = KitDePlano.ZonaObjetivo("Zona_Cima", 0f, 42f, 3f, 9f);
            cima.radio = 14f;
            cima.altura = 1.8f;   // la terraza de abajo (3 m menos) no cuenta como cima
            KitDePlano.Director<Nivel5_LaAntena>(cima);
            return KitDePlano.Cerrar("SC_Nivel5", "Valle, colina de 3 terrazas y antena.");
        }

        static void Valle()
        {
            KitDePlano.Letrero("LA ANTENA", 0f, -76f, 5f, 1.2f);
            // Sendero claro hasta la subida (se distingue el piso caminable de noche).
            KitDePlano.Zona("Sendero_Valle", "Piso", 0f, -47f, 2.4f, 78f, 0.04f);
            // Cobertura en zigzag cada 10 m: el avance bajo los laseres siempre tiene donde parar.
            for (int i = 0; i < 8; i++) KitDePlano.Cob(i % 2 == 0 ? -4f : 4f, -80f + i * 10f);
            KitDePlano.Cob(-16f, -60f, false); KitDePlano.Cob(16f, -48f, false);
            KitDePlano.Erizo(-10f, -30f); KitDePlano.Erizo(10f, -40f);
            Nido("Nido_1", -20f, -38f);
            Nido("Nido_2", 20f, -18f);
        }

        // Plataforma de 6x6 a 3 m con parapeto al sur y rampa por detras (norte).
        static void Nido(string nombre, float x, float z)
        {
            KitDePlano.Plataforma(nombre, x, z, 6f, 6f, Paso);
            Cubierta(x, z - 2.6f, Paso, 5f, 0.6f, 0.9f);
            KitDePlano.Rampa("Rampa_" + nombre, x, z + 3f + 8f, 3f, 8f, Paso, 180f);
        }

        static void Colina()
        {
            // Terrazas apiladas sin solaparse: cada una apoya sobre el techo de la anterior.
            Terraza("Terraza_1", 0f, 40f, 68f, 72f, 0f);
            Terraza("Terraza_2", 0f, 42f, 48f, 48f, Paso);
            Terraza("Terraza_3", 0f, 42f, 28f, 24f, Paso * 2f);

            // Sur: la subida del jugador (en zigzag).
            Subida("Rampa_Sur_1", 0f, 4f - LargoDeRampa, 0f, 0f);
            Subida("Rampa_Sur_2", -8f, 18f - LargoDeRampa, 0f, Paso);
            Subida("Rampa_Sur_3", 8f, 30f - LargoDeRampa, 0f, Paso * 2f);
            // Flecha al inicio de cada tramo de la subida sur.
            KitDePlano.Letrero("SUBÍ ▲", 0f, -7f, 2.6f, 1.2f);
            KitDePlano.Letrero("SUBÍ ▲", -8f, 7f, Paso + 2.6f, 1.2f);
            KitDePlano.Letrero("SUBÍ ▲", 8f, 19f, Paso * 2f + 2.6f, 1.2f);
            // Norte.
            Subida("Rampa_Norte_1", 0f, 76f + LargoDeRampa, 180f, 0f);
            Subida("Rampa_Norte_2", 8f, 66f + LargoDeRampa, 180f, Paso);
            Subida("Rampa_Norte_3", -8f, 54f + LargoDeRampa, 180f, Paso * 2f);
            // Este y oeste: escalera recta.
            for (int i = 0; i < 3; i++)
            {
                float borde = i == 0 ? 34f : i == 1 ? 24f : 14f;
                KitDePlano.Rampa("Rampa_Este_" + (i + 1), borde + LargoDeRampa, 40f, AnchoDeRampa, LargoDeRampa, Paso, 270f, Paso * i);
                KitDePlano.Rampa("Rampa_Oeste_" + (i + 1), -(borde + LargoDeRampa), 40f, AnchoDeRampa, LargoDeRampa, Paso, 90f, Paso * i);
            }

            // Cobertura de la subida.
            Cubierta(6f, 6f, Paso); Cubierta(-14f, 12f, Paso); Cubierta(18f, 9f, Paso);
            Cubierta(0f, 21f, Paso * 2f); Cubierta(14f, 22f, Paso * 2f); Cubierta(-17f, 26f, Paso * 2f);

            // Las dos posiciones de mortero en las esquinas de la primera terraza.
            foreach (float s in new[] { -1f, 1f })
            {
                Cubierta(28f * s, 16f, Paso);
                Cubierta(31.5f * s, 12f, Paso, 1f, 3f);
                Cubierta(28f * s, 8f, Paso, 1.2f, 0.8f, 0.6f);   // cajon de municion
            }
        }

        static void Cima()
        {
            KitDePlano.Cubo("Antena_Mastil", "Torre", 0f, 45f, 1.6f, 14f, 1.6f, Paso * 3f);
            KitDePlano.Cubo("Consola_Antena", "Objetivo", 0f, 43f, 1.4f, 1.1f, 0.6f, Paso * 3f);
            Cubierta(-6f, 36f, 9f); Cubierta(6f, 36f, 9f);
            Cubierta(-9f, 46f, 9f, 1f, 3f); Cubierta(9f, 44f, 9f, 1f, 3f);
            Cubierta(3f, 52f, 9f);
            KitDePlano.Torreta("Torreta_Sur", -11f, 33f, 180f, 9f);
            KitDePlano.Torreta("Torreta_Norte", 11f, 51f, 0f, 9f);
        }

        static void Marcadores()
        {
            KitDePlano.Marcador("M_Inicio", 0f, -88f);
            KitDePlano.Marcador("M_Obj_1", 0f, -9f);
            KitDePlano.Marcador("M_Antena", 0f, 41.5f, 9f);
            KitDePlano.Marcador("M_Extraccion", 0f, 41.5f, 9f);
            KitDePlano.Marcador("M_Nido_1", -20f, -38f, 3f, 180f);
            KitDePlano.Marcador("M_Nido_2", 20f, -18f, 3f, 180f);
            KitDePlano.Marcador("M_Mortero_1", -28f, 12f, 3f, 180f);
            KitDePlano.Marcador("M_Mortero_2", 28f, 12f, 3f, 180f);
            KitDePlano.Marcador("M_Torreta_1", -11f, 33f, 9f);
            KitDePlano.Marcador("M_Torreta_2", 11f, 51f, 9f);
            KitDePlano.Marcador("M_Frente_N", 0f, 92f, 0f, 180f);
            KitDePlano.Marcador("M_Frente_E", 49f, 40f, 0f, 270f);
            KitDePlano.Marcador("M_Frente_O", -49f, 40f, 0f, 90f);
            for (int i = 0; i < 3; i++)
            {
                float d = (i - 1) * 4f;
                KitDePlano.Marcador("M_Aparicion_norte_" + (i + 1), d, 93f, 0f, 180f);
                KitDePlano.Marcador("M_Aparicion_este_" + (i + 1), 49f, 40f + d, 0f, 270f);
                KitDePlano.Marcador("M_Aparicion_oeste_" + (i + 1), -49f, 40f + d, 0f, 90f);
            }
            KitDePlano.Marcador("M_Aparicion_valle_1", -7f, -40f, 0f, 180f);
            KitDePlano.Marcador("M_Aparicion_valle_2", 9f, -30f, 0f, 180f);
            KitDePlano.Marcador("M_Aparicion_valle_3", -2f, -18f, 0f, 180f);
            KitDePlano.Marcador("M_Aparicion_valle_4", 6f, -46f, 0f, 180f);   // dron del valle
            KitDePlano.Marcador("M_Aparicion_cima_1", -8f, 49f, 9f, 180f);
            KitDePlano.Marcador("M_Aparicion_cima_2", 7f, 49f, 9f, 180f);
            KitDePlano.Marcador("M_Aparicion_cima_3", -3f, 51f, 9f, 180f);
            // Los drones vuelan a 6 m sobre su punto: salen de las terrazas para quedar a tiro de la cima.
            KitDePlano.Marcador("M_Aparicion_dron_1", -28f, 48f, 3f);
            KitDePlano.Marcador("M_Aparicion_dron_2", 28f, 48f, 3f);
            KitDePlano.Marcador("M_Aparicion_dron_3", 0f, 72f, 3f);
            KitDePlano.Marcador("M_Aparicion_oficial_1", -4f, 72f, 3f, 180f);
            KitDePlano.Marcador("M_Ruta_Vehiculo_1", 8f, -90f);
            KitDePlano.Marcador("M_Ruta_Vehiculo_2", 8f, -12f);
        }

        // ---------------------------------------------------------------- piezas
        static void Terraza(string nombre, float x, float z, float w, float d, float y)
            => KitDePlano.Macizo(KitDePlano.Cubo(nombre, "Altura", x, z, w, Paso, d, y, false));

        static void Subida(string nombre, float x, float z, float rotY, float y0)
            => KitDePlano.Rampa(nombre, x, z, AnchoDeRampa, LargoDeRampa, Paso, rotY, y0);

        static void Cubierta(float x, float z, float y, float w = 3f, float d = 1f, float alto = 1.2f)
            => KitDePlano.Cubo("Cobertura", "Cobertura", x, z, w, alto, d, y, true, 300);
    }
}
