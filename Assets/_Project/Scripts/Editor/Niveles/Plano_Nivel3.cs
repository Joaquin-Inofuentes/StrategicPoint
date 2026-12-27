using UnityEditor;
using UnityEngine;
using SP.Niveles;
using SP.Presentation;

namespace SP.EditorTools
{
    // Plano de N3 PUENTE CORTADO (7.G): valle de 90 x 220 m que se recorre de sur (z = -110) a norte.
    //   z -98  salida de la escuadra y el blindado
    //   z -90..-48  camino embarrado con coberturas, restos y minas
    //   z -34  barricada de lado a lado (tramo debil al centro, paso de infanteria en x = -31)
    //   z   8..40   rio; solo se cruza por el puente (9 m), con 3 pilares y sus cargas
    //   z  50  zona a asegurar; z 72 patrulla del tanque enemigo
    // Nombres para el vestidor: Ladera_*, Muro_Barricada_*, Barricada_Debil, Agua_Rio_*, Barro_Camino_*, Puente_*, Carga_*, Camion_Quemado_*.
    public static class Plano_Nivel3
    {
        public const string Escena = "SC_Nivel3";

        public static string Generar()
        {
            KitDePlano.Base("Nivel3", 90f, 220f, new Vector3(0f, 0f, -98f));

            // Laderas del valle: fijas (sin ObstacleMarker, el blindado no las aplasta).
            Fijo("Ladera_Oeste", "Muro", -44f, 0f, 2f, 5f, 216f);
            Fijo("Ladera_Este", "Muro", 44f, 0f, 2f, 5f, 216f);

            // ---- tramo 1: camino embarrado
            for (int i = 0; i < 7; i++)
                KitDePlano.Zona("Barro_Camino_" + (i + 1), "Barro", i % 2 == 0 ? -0.8f : 0.8f, -87f + i * 6f, 8f, 6f);
            float[] zBarro = { -85f, -76f, -67f, -58f, -51f };
            for (int i = 0; i < zBarro.Length; i++) KitDePlano.Marcador("M_Barro_" + (i + 1), i % 2 == 0 ? -1f : 1f, zBarro[i]);
            KitDePlano.Marcador("M_Charco_1", 2.5f, -80f);
            KitDePlano.Marcador("M_Charco_2", -2.5f, -62f);
            KitDePlano.Marcador("M_Charco_3", 2f, -47f);

            // Coberturas alternadas a los costados (una cada 7 m) y dos camiones volcados.
            for (int i = 0; i < 7; i++) KitDePlano.Cob(i % 2 == 0 ? -9.5f : 7f, -86f + i * 7f);   // al oeste, fuera del sendero
            KitDePlano.Cubo("Camion_Quemado_1", "Contenedor", -12f, -68f, 2.6f, 2.2f, 6f, 0f, true, 700, 20f);
            KitDePlano.Cubo("Camion_Quemado_2", "Contenedor", 12f, -55f, 2.6f, 2.2f, 6f, 0f, true, 700, -35f);
            float[,] minas = { { 3.5f, -70f }, { 0f, -63f }, { 4f, -55f }, { 0.5f, -50f } };
            for (int i = 0; i < minas.GetLength(0); i++) KitDePlano.Marcador("M_Mina_" + (i + 1), minas[i, 0], minas[i, 1]);

            // ---- barricada (z = -34): tramos fijos, paso de infanteria de 2,2 m y tramo debil de 10 m
            Fijo("Muro_Barricada_1", "Muro", -37.6f, -34f, 10.8f, 4f, 2f);
            Fijo("Muro_Barricada_2", "Muro", -17.5f, -34f, 25f, 4f, 2f);
            Fijo("Muro_Barricada_3", "Muro", 24f, -34f, 38f, 4f, 2f);
            var debil = KitDePlano.Cubo("Barricada_Debil", "Brecha", 0f, -34f, 10f, 3.2f, 1.6f, 0f, true, 400);
            KitDePlano.Cob(-9f, -40f); KitDePlano.Cob(9f, -40f);

            // ---- entre la barricada y el rio
            KitDePlano.Cob(-6f, -26f); KitDePlano.Cob(6f, -18f); KitDePlano.Cob(-6f, -10f); KitDePlano.Cob(6f, -2f); KitDePlano.Cob(-6f, 4f);

            // ---- rio y puente (z 8..40)
            Fijo("Agua_Rio_Oeste", "Agua", -23.875f, 24f, 38.25f, 0.4f, 32f);
            Fijo("Agua_Rio_Este", "Agua", 23.875f, 24f, 38.25f, 0.4f, 32f);
            KitDePlano.Zona("Puente_Tablero", "Altura", 0f, 24f, 8.4f, 32f);
            Fijo("Puente_Parapeto_Oeste", "Muro", -4.5f, 24f, 0.5f, 1.1f, 32f);
            Fijo("Puente_Parapeto_Este", "Muro", 4.5f, 24f, 0.5f, 1.1f, 32f);
            float[] lado = { -1f, 1f, -1f };
            float[] zCarga = { 14f, 24f, 35f };
            var cargas = new Transform[zCarga.Length];
            for (int i = 0; i < zCarga.Length; i++)
            {
                Fijo("Puente_Pilar_" + (i + 1), "Torre", lado[i] * 3.3f, zCarga[i], 1.4f, 5f, 1.4f);
                var c = KitDePlano.Cubo("Carga_" + (i + 1), "Carga", lado[i] * 2.3f, zCarga[i], 0.5f, 0.6f, 0.8f, 0f, false);
                Object.DestroyImmediate(c.GetComponent<Collider>());
                cargas[i] = c.transform;
                KitDePlano.Marcador("M_Carga_" + (i + 1), lado[i] * 2.3f, zCarga[i]);
            }
            KitDePlano.Cob(1.5f, 19f); KitDePlano.Cob(-1.5f, 30f);
            // Una cobertura por punto de accion, del lado contrario a cada carga (el tanque tira desde el norte).
            KitDePlano.Cob(1.6f, 11.5f); KitDePlano.Cob(-1.6f, 21.5f); KitDePlano.Cob(1.6f, 32.5f);
            // Carril libre de minas, visible (el vestidor le pone material de camino). 4 m: el blindado entra con holgura.
            KitDePlano.Zona("Sendero_Seguro", "Piso", -5.2f, -60f, 4f, 30f, 0.04f);

            // ---- otra orilla
            KitDePlano.Cob(-6f, 46f); KitDePlano.Cob(6f, 46f); KitDePlano.Cob(-8f, 55f, false); KitDePlano.Cob(8f, 55f, false);
            KitDePlano.Cob(-16f, 50f); KitDePlano.Cob(16f, 56f); KitDePlano.Cob(0f, 62f);
            KitDePlano.Cubo("Casa_Puesto_1", "Casa", -30f, 70f, 8f, 3.5f, 6f);
            KitDePlano.Cubo("Casa_Puesto_2", "Casa", 30f, 82f, 8f, 3.5f, 6f);
            KitDePlano.TanqueEnemigo("Tanque_Enemigo", 0f, 74f, 180f, new[] { new Vector2(-12f, 74f), new Vector2(12f, 74f) });

            // ---- zonas, marcadores y apariciones
            var camino = KitDePlano.ZonaObjetivo("Zona_Camino", 0f, -43f, 6f);
            var orilla = KitDePlano.ZonaObjetivo("Zona_Asegurar", 0f, 50f, 8f);
            KitDePlano.Marcador("M_Inicio", 0f, -98f);
            KitDePlano.Marcador("M_Obj_1", 0f, -43f);
            KitDePlano.Marcador("M_Obj_2", 0f, -36f);
            KitDePlano.Marcador("M_Obj_3", 0f, 9f);
            KitDePlano.Marcador("M_Obj_4", 0f, 50f);
            KitDePlano.Marcador("M_Extraccion", 0f, 50f);
            KitDePlano.Marcador("M_Barricada", 0f, -34f);
            KitDePlano.Marcador("M_Tanque_Enemigo", 0f, 74f, 0f, 180f);
            KitDePlano.Marcador("M_Mortero_1", -16f, 52f, 0f, 180f);
            KitDePlano.Marcador("M_Mortero_2", 19f, 62f, 0f, 180f);
            Apariciones("camino", new[] { new Vector2(-15f, -62f), new Vector2(14f, -60f), new Vector2(-12f, -46f), new Vector2(13f, -45f), new Vector2(-20f, -48f) });
            Apariciones("dron", new[] { new Vector2(17f, -64f), new Vector2(-17f, -55f) });
            Apariciones("barricada", new[] { new Vector2(-11f, -15f), new Vector2(9f, -13f), new Vector2(0f, -7f), new Vector2(4f, -11f) });
            Apariciones("rio", new[] { new Vector2(-10f, 47f), new Vector2(10f, 48f), new Vector2(-18f, 56f), new Vector2(15f, 57f) });
            Apariciones("norte", new[] { new Vector2(-14f, 86f), new Vector2(10f, 92f), new Vector2(-22f, 94f), new Vector2(18f, 96f), new Vector2(0f, 98f) });
            float[] zRuta = { -90f, -40f, 8f, 50f };
            for (int i = 0; i < zRuta.Length; i++) KitDePlano.Marcador("M_Ruta_Vehiculo_" + (i + 1), 0f, zRuta[i]);

            KitDePlano.Letrero("PUENTE CORTADO", 0f, -82f, 5f, 1.2f);
            KitDePlano.Letrero("BARRICADA", 0f, -35.2f, 4.6f, 1.2f);
            KitDePlano.Letrero("PASO A PIE", -31f, -35.5f, 4.8f, 1.2f);
            KitDePlano.Letrero("PUENTE", 0f, 7f, 5f, 1.2f);

            var d = KitDePlano.Director<Nivel3_PuenteCortado>(orilla);
            d.zonaCamino = camino;
            d.barricada = debil.GetComponent<ObstacleMarker>();
            d.cargas = cargas;
            d.blindado = KitDePlano.Blindado;
            EditorUtility.SetDirty(d);
            return KitDePlano.Cerrar(Escena, "Puente Cortado: camino, barricada, puente con 3 cargas y otra orilla.");
        }

        // Estructura fija: corta el NavMesh pero no es un obstaculo rompible (ni las balas ni el blindado la tiran).
        static void Fijo(string nombre, string tipo, float x, float z, float ancho, float alto, float largo)
            => LevelBlockoutBuilder.AgregarVolumenNoCaminable(KitDePlano.Cubo(nombre, tipo, x, z, ancho, alto, largo, 0f, false));

        static void Apariciones(string zona, Vector2[] puntos)
        {
            for (int i = 0; i < puntos.Length; i++) KitDePlano.Marcador($"M_Aparicion_{zona}_{i + 1}", puntos[i].x, puntos[i].y, 0f, 180f);
        }
    }
}
