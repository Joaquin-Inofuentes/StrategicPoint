using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using SP.Actors;
using SP.Combat;
using SP.Efectos;
using SP.Niveles;
using SP.Presentation;

namespace SP.EditorTools
{
    // Plano de N4 REFINERIA EN LLAMAS (140 x 140 m). Se entra por el sur, los 3 tanques estan en el patio y se sale por el
    // porton norte. Un divisor separa el patio nordeste: su paso corto se derrumba en la huida y queda el rodeo por el sur.
    public static class Plano_Nivel4
    {
        public const float Alto = 4.5f;

        // Recorrido principal (x, z): lo usan las comprobaciones de cobertura.
        public static readonly Vector2[] Recorrido =
        {
            new Vector2(0f, -58f), new Vector2(0f, -28f), new Vector2(-30f, -12f), new Vector2(28f, 0f),
            new Vector2(-8f, 27f), new Vector2(14f, 19f), new Vector2(30f, 30f), new Vector2(30f, 50f), new Vector2(30f, 63f),
        };

        public static string Generar()
        {
            KitDePlano.Base("Nivel4", 140f, 140f, new Vector3(0f, 0f, -58f));
            if (KitDePlano.Blindado != null) Object.DestroyImmediate(KitDePlano.Blindado.gameObject);   // infiltracion: a pie
            foreach (var icono in Object.FindObjectsByType<MinimapIcon>(FindObjectsInactive.Include))
                if (icono != null && icono.Target == null) Object.DestroyImmediate(icono.gameObject);

            // Perimetro: porton sur (x -6..6), brecha oeste (x -44..-36) y porton norte (x 24..36).
            KitDePlano.Muro("Muro_Sur_Oeste", -70f, -44f, -38f, Alto);
            KitDePlano.Muro("Muro_Sur_Centro", -36f, -6f, -38f, Alto);
            KitDePlano.Muro("Muro_Sur_Este", 6f, 70f, -38f, Alto);
            KitDePlano.Muro("Muro_Norte_Oeste", -70f, 24f, 55f, Alto);
            KitDePlano.Muro("Muro_Norte_Este", 36f, 70f, 55f, Alto);
            KitDePlano.MuroZ("Muro_Oeste", -37f, 54f, -55f, Alto);
            KitDePlano.MuroZ("Muro_Este", -37f, 54f, 55f, Alto);
            KitDePlano.MuroZ("Divisor_Sur", 24f, 38f, 12f, Alto);
            KitDePlano.MuroZ("Divisor_Norte", 46f, 54f, 12f, Alto);

            // Tanques de combustible con su punto de carga al sur.
            var centros = new[] { new Vector2(-30f, -5f), new Vector2(28f, 8f), new Vector2(-8f, 35f) };
            var tanques = new ObstacleMarker[3];
            var cargas = new Transform[3];
            for (int i = 0; i < 3; i++)
            {
                var c = centros[i];
                tanques[i] = KitDePlano.Cubo("Tanque_Combustible_" + (i + 1), "Contenedor", c.x, c.y, 9f, 7f, 9f).GetComponent<ObstacleMarker>();
                cargas[i] = KitDePlano.Cubo("Punto_Carga_" + (i + 1), "Objetivo", c.x, c.y - 5f, 0.8f, 0.9f, 0.5f, 0f, false).transform;
                KitDePlano.Marcador("M_Tanque_" + (i + 1), c.x, c.y);
                KitDePlano.Marcador("M_Obj_" + (i + 2), c.x, c.y - 5.6f);
            }

            // Cobertura cada 12 m o menos sobre el recorrido (fuera de la linea de paso).
            float[,] cob =
            {
                { -4f, -50f }, { 4f, -44f }, { -8f, -31f }, { 7f, -24f }, { -16f, -24f }, { -23f, -20f }, { -16f, -8f },
                { -3f, -9f }, { 8f, -1f }, { 19f, -5f }, { 17f, 8f }, { 4f, 14f }, { -7f, 21f }, { -18f, 27f },
                { 20f, 16f }, { 25f, 29f }, { 36f, 36f }, { 24f, 44f }, { 37f, 50f }, { 24f, 61f }, { -40f, 2f }, { 42f, -16f },
            };
            for (int i = 0; i < cob.GetLength(0); i++) KitDePlano.Cob(cob[i, 0], cob[i, 1], i % 3 != 2);

            // Tuberias bajas y depositos de servicio: cierran las esquinas sin tapar el paso.
            KitDePlano.Muro("Tuberia_Oeste", -52f, -40f, 24f, 1.2f, 1f, "Cobertura");
            KitDePlano.Muro("Tuberia_Este", 38f, 50f, -2f, 1.2f, 1f, "Cobertura");
            KitDePlano.Cubo("Sala_Bombas", "Casa", -42f, 40f, 10f, 4f, 8f);
            KitDePlano.Cubo("Caseta_Control", "Casa", 44f, 14f, 8f, 3.5f, 8f);

            var reflectores = new[] { new Vector3(-20f, -30f, 70f), new Vector3(20f, -30f, 290f), new Vector3(-46f, 14f, 100f), new Vector3(46f, 32f, 250f) };
            for (int i = 0; i < reflectores.Length; i++)
            {
                var r = reflectores[i];
                KitDePlano.Cubo("Poste_Reflector_" + (i + 1), "Torre", r.x, r.y, 0.6f, 7f, 0.6f);
                KitDePlano.Marcador("M_Reflector_" + (i + 1), r.x, r.y, 0f, r.z);
            }

            // Escombros que cierran caminos en la huida: 1 = porton sur, 2 = brecha oeste, 3 = paso del divisor.
            var cierres = new[]
            {
                Cierre(1, 0f, -38f, 12f, 2f),
                Cierre(2, -40f, -38f, 8f, 2f),
                Cierre(3, 12f, 42f, 2f, 8f),
            };

            var patrullas = new[]
            {
                KitDePlano.Enemigo("Enemigo_Centinela_1", RoleType.Enemy, -18f, -20f, 0f, KitDePlano.Rect(-18f, -18f, 5f, 3f), 120),
                KitDePlano.Enemigo("Enemigo_Centinela_2", RoleType.Enemy, 14f, -18f, 0f, KitDePlano.Rect(18f, -16f, 6f, 4f), 120),
                KitDePlano.Enemigo("Enemigo_Centinela_3", RoleType.Enemy, -44f, 6f, 0f, KitDePlano.Rect(-42f, 11f, 3f, 7f), 120),
                KitDePlano.Enemigo("Enemigo_Centinela_4", RoleType.Enemy, 2f, 16f, 0f, KitDePlano.Rect(2f, 19f, 5f, 3f), 120),
            };

            // Antorchas y fugas de CB-31: el vestidor pone el punto de la antorcha en cada chimenea.
            KitDePlano.Cubo("Chimenea_Antorcha_1", "Torre", -50f, 50f, 2.5f, 12f, 2.5f);
            KitDePlano.Cubo("Chimenea_Antorcha_2", "Torre", 50f, -31f, 2.5f, 10f, 2.5f);
            foreach (var c in centros) Fuga(c.x + 4.6f, 2.2f, c.y, Vector3.right);

            KitDePlano.Letrero("REFINERIA EN LLAMAS", 0f, -40f, 6f, 1.2f);
            KitDePlano.Letrero("BRECHA", -40f, -39f, 4f, 1.2f);
            KitDePlano.Letrero("SALIDA", 30f, 57f, 5.5f, 1.2f);

            var entrada = KitDePlano.ZonaObjetivo("Zona_Entrada", 0f, -28f, 6f);
            var salida = KitDePlano.ZonaObjetivo("Zona_Porton_Norte", 30f, 52f, 5f);
            var fin = KitDePlano.ZonaObjetivo("Zona_Extraccion", 30f, 63f, 5f);

            KitDePlano.Marcador("M_Inicio", 0f, -58f);
            KitDePlano.Marcador("M_Obj_1", 0f, -28f);
            KitDePlano.Marcador("M_Obj_5", 30f, 52f);
            KitDePlano.Marcador("M_Extraccion", 30f, 63f);
            KitDePlano.Marcador("M_Ruta_Vehiculo_1", 6f, -60f);
            KitDePlano.Marcador("M_Guardia_1", -20f, -1f);
            KitDePlano.Marcador("M_Guardia_2", 34f, 19f);
            KitDePlano.Marcador("M_Guardia_3", 3f, 36f);
            KitDePlano.Marcador("M_Aparicion_norte_1", -30f, 48f, 0f, 180f);
            KitDePlano.Marcador("M_Aparicion_norte_2", 46f, 48f, 0f, 180f);
            KitDePlano.Marcador("M_Aparicion_oeste_1", -50f, -10f, 0f, 90f);
            KitDePlano.Marcador("M_Aparicion_este_1", 48f, -22f, 0f, 270f);
            KitDePlano.Marcador("M_Baliza_1", -8f, -36f);
            KitDePlano.Marcador("M_Baliza_2", -8f, 46f);
            KitDePlano.Marcador("M_Baliza_3", 38f, 53f);
            float[,] fugas = { { -46f, -22f }, { -48f, 34f }, { -22f, 20f }, { 46f, -8f }, { 0f, 48f }, { 48f, 40f } };
            for (int i = 0; i < 6; i++) KitDePlano.Marcador("M_Fuga_" + (i + 1), fugas[i, 0], fugas[i, 1]);
            for (int i = 0; i < 3; i++)
            {
                var p = cierres[i].transform.position;
                KitDePlano.Marcador("M_Cierre_" + (i + 1), p.x, p.z);
            }

            var d = KitDePlano.Director<Nivel4_RefineriaEnLlamas>(fin);
            d.patrullas = patrullas;
            d.cargas = cargas;
            d.tanques = tanques;
            d.cierres = cierres;
            d.zonaEntrada = entrada;
            d.zonaSalida = salida;
            EditorUtility.SetDirty(d);
            return KitDePlano.Cerrar("SC_Nivel4", "Infiltrar, sabotear 3 tanques, huir y extraer.");
        }

        static void Fuga(float x, float y, float z, Vector3 direccion)
        {
            var g = new GameObject("PuntoDeVapor_Tanque");
            g.transform.SetParent(KitDePlano.Raiz, false);
            g.transform.SetPositionAndRotation(new Vector3(x, y, z), Quaternion.LookRotation(direccion + Vector3.up * 0.4f));
            var p = g.AddComponent<PuntoDeVapor>();
            p.tipo = TipoDeVapor.Fuga;
        }

        static GameObject Cierre(int n, float x, float z, float ancho, float fondo)
        {
            var c = KitDePlano.Cubo("Cierre_" + n, "Contenedor", x, z, ancho, 2.5f, fondo, 0f, false);
            var o = c.AddComponent<NavMeshObstacle>();
            o.shape = NavMeshObstacleShape.Box;
            o.size = Vector3.one;   // local: el cubo ya esta escalado
            o.carving = true;
            c.SetActive(false);
            return c;
        }
    }
}
