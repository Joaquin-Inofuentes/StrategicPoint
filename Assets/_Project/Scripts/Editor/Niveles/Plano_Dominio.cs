using UnityEditor;
using UnityEngine;
using SP.Combat;
using SP.Dominio;
using SP.Player;
using SP.Presentation;

namespace SP.EditorTools
{
    // Plano de DOMINIO: CRUCE DE CAMINOS, 160x160. Todo se coloca de a pares girados 180 grados (aliado al sur, rival al norte).
    public static class Plano_Dominio
    {
        const string Escena = "SC_Dominio";
        const string PrefabAliado = "Assets/_Project/Prefabs/P_Soldier_Ally.prefab";
        const string PrefabVehiculo = "Assets/_Project/Prefabs/P_Vehicle_Blindado.prefab";

        public static string Generar()
        {
            float zc = MapaDeDominio.ZDeCuartel;
            KitDePlano.Base("Dominio", MapaDeDominio.Lado, MapaDeDominio.Lado, new Vector3(0f, 0f, -zc));

            // Sin el blindado de la base: los vehiculos se compran.
            if (KitDePlano.Blindado != null) Object.DestroyImmediate(KitDePlano.Blindado.gameObject);
            foreach (var d in Object.FindObjectsByType<PlayerInputDriver>(FindObjectsInactive.Include)) { d.Vehicle = null; EditorUtility.SetDirty(d); }
            foreach (var i in Object.FindObjectsByType<MinimapIcon>(FindObjectsInactive.Include))
                if (i != null && i.Target == null) Object.DestroyImmediate(i.gameObject);

            // Cruce de caminos: dos rutas anchas para vehiculos, sin solidos a menos de 6 m del eje.
            Calzada("Camino_NS", 0f, 0f, 10f, 156f, 0.04f);
            Calzada("Camino_EO", 0f, 0f, 156f, 10f, 0.05f);

            // Perimetro.
            float m = MapaDeDominio.Lado * 0.5f - 1f;
            KitDePlano.Muro("Muro_Sur", -80f, 80f, -m, 4f);
            KitDePlano.Muro("Muro_Norte", -80f, 80f, m, 4f);
            KitDePlano.MuroZ("Muro_Oeste", -78f, 78f, -m, 4f);
            KitDePlano.MuroZ("Muro_Este", -78f, 78f, m, 4f);

            foreach (float g in new[] { 1f, -1f }) Mitad(g);

            var bando = new[] { "Aliado", "Enemigo" };
            var cuarteles = new Cuartel[2];
            for (int k = 0; k < 2; k++)
            {
                float g = k == 0 ? 1f : -1f;
                KitDePlano.Zona("Zona_Cuartel_" + bando[k], k == 0 ? "ZonaAliada" : "ZonaEnemiga", 0f, -zc * g, 40f, 12f, 0.02f);
                var t = KitDePlano.Marcador("M_Cuartel_" + bando[k], 0f, -zc * g);
                var c = new GameObject("Cuartel_" + bando[k]).AddComponent<Cuartel>();
                c.transform.SetParent(KitDePlano.Raiz, false);
                c.transform.position = t.position;
                c.bando = k == 0 ? TeamId.Player : TeamId.Enemy;
                c.entregas = new Transform[4];
                float[] xs = { -16f, -11f, 11f, 16f };   // detras de los muros de salida: ninguna bandera las ve
                for (int i = 0; i < 4; i++) c.entregas[i] = KitDePlano.Marcador($"M_Entrega_{bando[k]}_{i + 1}", xs[i] * g, -(zc - 5f) * g);
                c.entregasVehiculo = new Transform[3];
                float[] xv = { -18f, 18f, -28f };
                for (int i = 0; i < 3; i++) c.entregasVehiculo[i] = KitDePlano.Marcador($"M_Entrega_{bando[k]}_Vehiculo_{i + 1}", xv[i] * g, -(zc + 2f) * g);
                cuarteles[k] = c;
            }

            var banderas = new Bandera[ReglasDeDominio.CantidadDeBanderas];
            for (int i = 0; i < banderas.Length; i++)
            {
                var p = MapaDeDominio.Bandera(i);
                char letra = ReglasDeDominio.Letra(i);
                var g = new GameObject("Bandera_" + letra);
                g.transform.SetParent(KitDePlano.Raiz, false);
                g.transform.position = p;
                var b = g.AddComponent<Bandera>();
                b.id = i;
                b.zocalo = Cilindro(g.transform, "Zocalo", new Vector3(0f, 0.08f, 0f), new Vector3(3f, 0.04f, 3f), KitDePlano.MatDe("Objetivo"));
                Cilindro(g.transform, "Mastil", new Vector3(0f, 3f, 0f), new Vector3(0.18f, 3f, 0.18f), KitDePlano.MatDe("Torreta"));
                KitDePlano.Letrero(letra.ToString(), p.x, p.z, 7.5f, 2f);
                KitDePlano.Marcador("M_Bandera_" + letra, p.x, p.z);
                KitDePlano.Marcador("M_Obj_" + (i + 1), p.x, p.z);
                banderas[i] = b;
            }

            KitDePlano.Marcador("M_Inicio", 0f, -zc);
            KitDePlano.Marcador("M_Extraccion", 0f, 0f);

            var meta = KitDePlano.ZonaObjetivo("Zona_Central", 0f, 0f, ReglasDeDominio.RadioDeCaptura);
            var director = KitDePlano.Director<DominioDirector>(meta);
            director.banderas = banderas;
            director.cuartelAliado = cuarteles[0];
            director.cuartelEnemigo = cuarteles[1];
            director.prefabAliado = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabAliado);
            director.prefabVehiculo = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabVehiculo);
            director.barro = new[] { new Vector3(-48f, 0f, 14f), new Vector3(48f, 0f, -14f) };
            EditorUtility.SetDirty(director);

            return KitDePlano.Cerrar(Escena, "Cruce de caminos: 5 banderas y dos cuarteles.");
        }

        // Media pieza del mapa; g = -1 la gira 180 grados.
        static void Mitad(float g)
        {
            void Cubo(string n, string tipo, float x, float z, float w, float h, float d, int vida = 999999) => KitDePlano.Cubo(n, tipo, x * g, z * g, w, h, d, 0f, true, vida);
            void Cob(float x, float z, bool horizontal) => KitDePlano.Cob(x * g, z * g, horizontal);

            // Cuartel: muro bajo con dos salidas anchas y el camino libre.
            Cubo("Muro_Cuartel_O", "Muro", -34f, -58f, 14f, 2.4f, 1.2f);
            Cubo("Muro_Cuartel_E", "Muro", 34f, -58f, 14f, 2.4f, 1.2f);
            // Pantalla de salida: tapa las entregas desde la bandera propia y el centro (contra el hostigamiento de la base).
            Cubo("Muro_Salida_O", "Muro", -13f, -55f, 16f, 2.6f, 1f);
            Cubo("Muro_Salida_E", "Muro", 13f, -55f, 16f, 2.6f, 1f);

            // Cobertura DENTRO del radio de captura (A/E, B/D y C): tomar un puesto no es quedar al descubierto.
            Cob(-4.5f, -36f, false); Cob(4.5f, -41f, false);
            Cob(-45f, -4.5f, true); Cob(-51f, 4.5f, true);
            Cob(-4.5f, -4f, false); Cob(4.5f, -4f, false);
            // Chatarra al borde de los caminos: corta los tiros de punta a punta.
            Cubo("Chatarra_NS", "Contenedor", -4.5f, -19f, 1.6f, 2.2f, 4f);
            Cubo("Chatarra_EO", "Contenedor", -25f, 3.8f, 4f, 2.2f, 1.6f);

            // Bandera propia (A o E) y la central.
            Cob(-9f, -34f, true); Cob(9f, -42f, true); Cob(-10f, -43f, false); Cob(10f, -33f, false);
            Cob(-9f, -8f, true); Cob(8f, -10f, false);
            KitDePlano.Erizo(-14f * g, -14f * g);

            // Casas y contenedores en los cuadrantes: cortan las lineas de tiro largas.
            Cubo("Casa_O", "Casa", -26f, -22f, 9f, 3.5f, 7f);
            Cubo("Casa_E", "Casa", 24f, -26f, 7f, 3.5f, 9f);
            Cubo("Contenedor_O", "Contenedor", -38f, -46f, 8f, 2.8f, 3f);
            Cubo("Contenedor_E", "Contenedor", 40f, -48f, 3f, 2.8f, 8f);
            Cubo("Ruina_Muro_1", "Brecha", -20f, -38f, 6f, 2.6f, 0.8f, 600);
            Cubo("Ruina_Muro_2", "Brecha", 20f, -10f, 0.8f, 2.6f, 6f, 600);
            Cob(-34f, -12f, false); Cob(34f, -12f, false); Cob(16f, -46f, true); Cob(-52f, -30f, true); Cob(52f, -30f, true);

            // Flancos B (colina con rampas) y D (losa de ruinas): misma planta, distinto material.
            string tipo = g > 0f ? "Altura" : "Casa";
            KitDePlano.Macizo(KitDePlano.Cubo(g > 0f ? "Colina_B" : "Ruinas_D", tipo, -64f * g, 0f, 10f, 2f, 14f, 0f, false));
            KitDePlano.Rampa("Rampa_Flanco_Sur", -64f * g, -13f * g, 5f, 6f, 2f, g > 0f ? 0f : 180f);
            KitDePlano.Rampa("Rampa_Flanco_Norte", -64f * g, 13f * g, 5f, 6f, 2f, g > 0f ? 180f : 0f);
            Cob(-42f, -7f, true); Cob(-54f, 8f, false);
            Cubo("Parapeto_Flanco", "Cobertura", -48f, -10f, 4f, 1.2f, 1f, 500);
            KitDePlano.Zona(g > 0f ? "Barro_B" : "Barro_D", "Contenedor", -48f * g, 14f * g, 14f, 10f, 0.01f);
        }

        static void Calzada(string nombre, float x, float z, float ancho, float largo, float alto)
        {
            var c = KitDePlano.Cubo(nombre, "Piso", x, z, ancho, alto, largo, 0f, false);
            Object.DestroyImmediate(c.GetComponent<Collider>());
            c.GetComponent<MeshRenderer>().sharedMaterial = KitDePlano.Mat("Calzada", new Color(0.24f, 0.23f, 0.22f));
        }

        static MeshRenderer Cilindro(Transform padre, string nombre, Vector3 pos, Vector3 escala, Material mat)
        {
            var c = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            c.name = nombre;
            Object.DestroyImmediate(c.GetComponent<Collider>());
            c.transform.SetParent(padre, false);
            c.transform.localPosition = pos;
            c.transform.localScale = escala;
            var r = c.GetComponent<MeshRenderer>();
            r.sharedMaterial = mat;
            return r;
        }
    }
}
