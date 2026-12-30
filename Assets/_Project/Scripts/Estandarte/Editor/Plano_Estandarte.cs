using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SP.Combat;
using SP.Dominio;
using SP.Efectos;
using SP.Estandarte;
using SP.Player;
using SP.Presentation;

namespace SP.EditorTools
{
    // Planos de CAPTURA LA BANDERA: PASO DEL RIO (tres puentes) y LA CANTERA (macizos y pasillos). Todo se coloca de a pares
    // girados 180 grados (aliado al sur, rival al norte): ningun bando tiene mejor mapa.
    //   Tools/Linux/unity_cola.sh bandera-planos -quit -executeMethod SP.EditorTools.Plano_Estandarte.GenerarTodos
    public static class Plano_Estandarte
    {
        public const string Carpeta = "Assets/_Project/Scenes/Estandarte";
        const string PrefabAliado = "Assets/_Project/Prefabs/P_Soldier_Ally.prefab";
        const string PrefabVehiculo = "Assets/_Project/Prefabs/P_Vehicle_Blindado.prefab";

        public const float Ancho = 120f, Largo = 160f, ZDeBandera = 56f, ZDeCuartel = 68f;

        public static string Ruta(string escena) => Carpeta + "/" + escena + ".unity";

        [MenuItem("SP/Niveles/Captura la bandera")]
        public static void GenerarTodos()
        {
            if (!AssetDatabase.IsValidFolder(Carpeta)) AssetDatabase.CreateFolder("Assets/_Project/Scenes", "Estandarte");
            Debug.Log(Generar(AjustesDeBandera.EscenaDeRio));
            Debug.Log(Generar(AjustesDeBandera.EscenaDeCantera));
            RegistrarEnElBuild();
        }

        public static void RegistrarEnElBuild()
        {
            var lista = new System.Collections.Generic.List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            foreach (var e in AjustesDeBandera.Escenas)
                if (!lista.Exists(s => s.path == Ruta(e))) lista.Add(new EditorBuildSettingsScene(Ruta(e), true));
            EditorBuildSettings.scenes = lista.ToArray();
            AssetDatabase.SaveAssets();
        }

        static string Generar(string escena)
        {
            bool rio = escena == AjustesDeBandera.EscenaDeRio;
            KitDePlano.Base(escena, Ancho, Largo, new Vector3(0f, 0f, -ZDeCuartel));
            if (KitDePlano.Blindado != null) Object.DestroyImmediate(KitDePlano.Blindado.gameObject);   // los vehiculos se compran
            foreach (var d in Object.FindObjectsByType<PlayerInputDriver>(FindObjectsInactive.Include)) { d.Vehicle = null; EditorUtility.SetDirty(d); }
            foreach (var i in Object.FindObjectsByType<MinimapIcon>(FindObjectsInactive.Include))
                if (i != null && i.Target == null) Object.DestroyImmediate(i.gameObject);

            float mx = Ancho * 0.5f - 1f, mz = Largo * 0.5f - 1f;
            KitDePlano.Muro("Muro_Sur", -Ancho * 0.5f, Ancho * 0.5f, -mz, 4f);
            KitDePlano.Muro("Muro_Norte", -Ancho * 0.5f, Ancho * 0.5f, mz, 4f);
            KitDePlano.MuroZ("Muro_Oeste", -mz + 1f, mz - 1f, -mx, 4f);
            KitDePlano.MuroZ("Muro_Este", -mz + 1f, mz - 1f, mx, 4f);
            var suelo = rio ? KitDePlano.Mat("Pasto", new Color(0.30f, 0.38f, 0.22f)) : KitDePlano.Mat("Tierra", new Color(0.55f, 0.43f, 0.30f));
            foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include))
                if (r.name == "Ground") r.sharedMaterial = suelo;

            foreach (float g in new[] { 1f, -1f }) { Base_(g); if (rio) MitadRio(g); else MitadCantera(g); }

            var cuarteles = new Cuartel[2];
            for (int k = 0; k < 2; k++)
            {
                float g = k == 0 ? 1f : -1f;
                string bando = k == 0 ? "Aliado" : "Enemigo";
                KitDePlano.Zona("Zona_Cuartel_" + bando, k == 0 ? "ZonaAliada" : "ZonaEnemiga", 0f, -ZDeCuartel * g, 36f, 12f, 0.02f);
                var c = new GameObject("Cuartel_" + bando).AddComponent<Cuartel>();
                c.transform.SetParent(KitDePlano.Raiz, false);
                c.transform.position = KitDePlano.Marcador("M_Cuartel_" + bando, 0f, -ZDeCuartel * g).position;
                c.bando = k == 0 ? TeamId.Player : TeamId.Enemy;
                c.entregas = new Transform[4];
                float[] xs = { -14f, -9f, 9f, 14f };
                for (int i = 0; i < 4; i++) c.entregas[i] = KitDePlano.Marcador($"M_Entrega_{bando}_{i + 1}", xs[i] * g, -(ZDeCuartel + 3f) * g);
                c.entregasVehiculo = new Transform[3];
                float[] xv = { -24f, 24f, -34f };
                for (int i = 0; i < 3; i++) c.entregasVehiculo[i] = KitDePlano.Marcador($"M_Entrega_{bando}_Vehiculo_{i + 1}", xv[i] * g, -(ZDeCuartel + 1f) * g);
                cuarteles[k] = c;
            }

            var pieAliado = KitDePlano.Marcador("M_Bandera_Aliada", 0f, -ZDeBandera);
            var pieEnemigo = KitDePlano.Marcador("M_Bandera_Enemiga", 0f, ZDeBandera);
            // Los cinco puestos de Dominio: solo dan nombre a las ordenes y cupo a la tienda (radio 0: nadie los toma).
            var puestos = new Bandera[ReglasDeDominio.CantidadDeBanderas];
            Vector3[] pos = { pieAliado.position, new Vector3(-38f, 0f, 0f), Vector3.zero, new Vector3(38f, 0f, 0f), pieEnemigo.position };
            for (int i = 0; i < puestos.Length; i++)
            {
                var g = new GameObject("Puesto_" + ReglasDeDominio.Letra(i));
                g.transform.SetParent(KitDePlano.Raiz, false);
                g.transform.position = pos[i];
                puestos[i] = g.AddComponent<Bandera>();
                puestos[i].id = i;
                puestos[i].radio = 0f;
            }

            KitDePlano.Marcador("M_Inicio", 0f, -ZDeCuartel);
            KitDePlano.Marcador("M_Extraccion", 0f, 0f);
            KitDePlano.Marcador("M_Obj_1", 0f, ZDeBandera);
            var meta = KitDePlano.ZonaObjetivo("Zona_Central", 0f, 0f, 5f);
            var director = KitDePlano.Director<BanderaDirector>(meta);
            director.banderas = puestos;
            director.cuartelAliado = cuarteles[0];
            director.cuartelEnemigo = cuarteles[1];
            director.baseAliada = pieAliado;
            director.baseEnemiga = pieEnemigo;
            director.materialAliado = KitDePlano.Mat("EstandarteAliado", new Color(0.10f, 0.65f, 0.80f));
            director.materialEnemigo = KitDePlano.Mat("EstandarteEnemigo", new Color(0.85f, 0.12f, 0.08f));
            director.prefabAliado = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabAliado);
            director.prefabVehiculo = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabVehiculo);
            director.barro = rio ? new[] { new Vector3(-38f, 0f, 9f), new Vector3(38f, 0f, -9f) } : new Vector3[0];
            director.carril = rio ? 38f : 34f;
            director.idDeProgreso = AjustesDeBandera.IdDeProgreso;
            EditorUtility.SetDirty(director);

            var resumen = KitDePlano.Cerrar("Estandarte/" + escena, rio ? "Paso del rio: tres puentes." : "La cantera: macizos y pasillos.");
            // Arte y luz con las piezas de los niveles (sin colliders: el NavMesh no cambia). El nombre elige el bioma.
            resumen += " " + VestidorDeNivel.Vestir(rio ? "Bandera_Rio" : "Bandera_Cantera_Ruta");
            Agua();
            return resumen;
        }

        // El vestidor no tiene pieza para agua: toma el rio por un parapeto. Se le saca ese arte y queda como agua.
        static void Agua()
        {
            var agua = Pintura("Agua", PaletaDeCampo.Agua * 0.7f);
            agua.SetFloat("_Smoothness", 0.85f);
            var escena = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            foreach (var raiz in escena.GetRootGameObjects())
                foreach (var t in raiz.GetComponentsInChildren<Transform>(true))
                {
                    if (t == null || !t.name.StartsWith("Rio_")) continue;
                    foreach (var nombre in new[] { VestidorDeNivel.NombreArte, VestidorDeNivel.NombreArteFijo })
                    {
                        var arte = t.Find(nombre);
                        if (arte != null) Object.DestroyImmediate(arte.gameObject);
                    }
                    var mr = t.GetComponent<MeshRenderer>();
                    if (mr != null) { mr.enabled = true; mr.sharedMaterial = agua; }
                }
            EditorSceneManager.MarkSceneDirty(escena);
            EditorSceneManager.SaveScene(escena);
        }

        static void Cubo(float g, string n, string tipo, float x, float z, float w, float h, float d, int vida = 999999)
            => KitDePlano.Cubo(n, tipo, x * g, z * g, w, h, d, 0f, true, vida);
        static void Cob(float g, float x, float z, bool horizontal) => KitDePlano.Cob(x * g, z * g, horizontal);

        // La base: muro con tres salidas y abrigo alrededor de la bandera.
        static void Base_(float g)
        {
            Cubo(g, "Muro_Base_O", "Muro", -18f, -46f, 14f, 2.4f, 1.2f);
            Cubo(g, "Muro_Base_E", "Muro", 18f, -46f, 14f, 2.4f, 1.2f);
            Cubo(g, "Muro_Base_Flanco_O", "Muro", -44f, -50f, 14f, 2.4f, 1.2f);
            Cubo(g, "Muro_Base_Flanco_E", "Muro", 44f, -50f, 14f, 2.4f, 1.2f);
            Cob(g, -6f, -53f, true); Cob(g, 6f, -53f, true);
            Cob(g, -8f, -59f, false); Cob(g, 8f, -59f, false);
            Cubo(g, "Barracon", "Casa", -28f, -66f, 10f, 3.5f, 6f);
            Cubo(g, "Deposito", "Contenedor", 40f, -66f, 8f, 2.8f, 3f);
        }

        // Media de PASO DEL RIO (la otra es el giro): el rio cruza en z=0 con un puente central y dos laterales.
        static void MitadRio(float g)
        {
            // Agua: baja y solida (no se cruza, se dispara por encima). Los huecos son los puentes: centro y x = +-38.
            Cubo(g, "Rio_Centro", "Agua", -19.5f, 0f, 29f, 0.35f, 9f);
            Cubo(g, "Rio_Orilla", "Agua", -51f, 0f, 16f, 0.35f, 9f);
            foreach (float x in new[] { -38f, 0f }) 
            {
                if (x == 0f && g < 0f) continue;
                KitDePlano.Zona("Puente", "Altura", x * g, 0f, 10f, 11f, 0.02f);
                foreach (float lado in new[] { -5.4f, 5.4f }) KitDePlano.Cubo("Baranda", "Contenedor", x * g + lado, 0f, 0.5f, 1.1f, 9f, 0f, true, 600);
            }
            Cob(g, -3f, -10f, true); Cob(g, 6f, -14f, false);
            Cob(g, -38f, -10f, true); Cob(g, -44f, -16f, false); Cob(g, 34f, -9f, true);
            Cubo(g, "Molino", "Casa", -22f, -18f, 9f, 4f, 8f);
            Cubo(g, "Granero", "Casa", 22f, -24f, 8f, 3.5f, 10f);
            Cubo(g, "Cabana", "Casa", 46f, -20f, 7f, 3f, 6f);
            Cubo(g, "Ruina", "Brecha", -8f, -28f, 8f, 2.4f, 0.8f, 600);
            Cubo(g, "Tapia", "Brecha", 10f, -36f, 6f, 2.4f, 0.8f, 600);
            Cubo(g, "Troncos", "Contenedor", -40f, -32f, 6f, 1.4f, 1.6f);
            Cob(g, -16f, -36f, true); Cob(g, 30f, -38f, true); Cob(g, -52f, -24f, true); Cob(g, 3f, -22f, false);
            KitDePlano.Erizo(-14f * g, -8f * g);
            for (int i = 0; i < 6; i++) Arbol(g, -54f + i * 2.5f * (i % 2), -40f + i * 5.5f);
            for (int i = 0; i < 5; i++) Arbol(g, 53f - (i % 2) * 3f, -36f + i * 6f);
        }

        // Media de LA CANTERA: macizo central partido, pasillos laterales con terrazas y maquinaria.
        static void MitadCantera(float g)
        {
            Cubo(g, "Roca_Central", "Torre", -9f, -7f, 12f, 4.5f, 9f);
            Cubo(g, "Roca_Flanco", "Torre", -30f, -18f, 9f, 3.8f, 18f);
            Cubo(g, "Roca_Borde", "Torre", 52f, -12f, 12f, 5f, 12f);
            Cubo(g, "Roca_Laja", "Torre", 24f, -12f, 16f, 2.8f, 3f);
            Cubo(g, "Roca_Laja_Sur", "Torre", 14f, -30f, 3f, 2.8f, 14f);
            Cubo(g, "Grua", "Contenedor", -16f, -30f, 8f, 2.8f, 3f);
            Cubo(g, "Camion_Volqueta", "Contenedor", 38f, -30f, 3f, 2.6f, 8f);
            Cubo(g, "Cinta", "Contenedor", -48f, -6f, 3f, 1.6f, 10f);
            Cubo(g, "Muro_Flojo", "Brecha", 0f, -18f, 7f, 2.4f, 0.8f, 600);
            Cob(g, 4f, -6f, false); Cob(g, -2f, -38f, true); Cob(g, 26f, -40f, true); Cob(g, -36f, -36f, false);
            Cob(g, -50f, -26f, true); Cob(g, 40f, -6f, true); Cob(g, 34f, -18f, false); Cob(g, -20f, -4f, false);
            KitDePlano.Erizo(19f * g, -3f * g);
            for (int i = 0; i < 7; i++) Piedra(g, -54f + (i % 3) * 2f, -44f + i * 6f, 1f + (i % 3) * 0.5f);
            for (int i = 0; i < 5; i++) Piedra(g, 52f - (i % 2) * 3f, -42f + i * 5f, 1.4f);
        }

        // Materiales propios, fuera de M_Blockout_*: el vestidor repinta de gris todo lo que tenga ese prefijo.
        static Material Pintura(string clave, Color c)
        {
            const string dir = "Assets/_Project/Materials/Estandarte";
            if (!AssetDatabase.IsValidFolder(dir)) AssetDatabase.CreateFolder("Assets/_Project/Materials", "Estandarte");
            string ruta = dir + "/M_Bandera_" + clave + ".mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(ruta);
            if (m != null) return m;
            m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "M_Bandera_" + clave };
            m.SetColor("_BaseColor", c);
            m.SetFloat("_Smoothness", 0.05f);
            AssetDatabase.CreateAsset(m, ruta);
            return m;
        }

        static void Arbol(float g, float x, float z)
        {
            Adorno(PrimitiveType.Cylinder, "Tronco", new Vector3(x * g, 1.2f, z * g), new Vector3(0.5f, 1.2f, 0.5f), Pintura("Tronco", new Color(0.30f, 0.21f, 0.14f)));
            Adorno(PrimitiveType.Sphere, "Copa", new Vector3(x * g, 3.2f, z * g), new Vector3(2.8f, 2.6f, 2.8f), Pintura("Copa", new Color(0.18f, 0.34f, 0.17f)));
        }

        static void Piedra(float g, float x, float z, float tam)
            => Adorno(PrimitiveType.Sphere, "Piedra", new Vector3(x * g, tam * 0.3f, z * g), new Vector3(tam * 2f, tam, tam * 1.6f), Pintura("Piedra", new Color(0.45f, 0.40f, 0.34f)));

        // Decorado sin collider, pegado a los bordes: no cambia caminos ni tiros.
        static void Adorno(PrimitiveType tipo, string nombre, Vector3 pos, Vector3 escala, Material mat)
        {
            var c = GameObject.CreatePrimitive(tipo);
            c.name = nombre;
            Object.DestroyImmediate(c.GetComponent<Collider>());
            c.transform.SetParent(KitDePlano.Hijo("Adornos"), false);
            c.transform.position = pos;
            c.transform.localScale = escala;
            c.GetComponent<MeshRenderer>().sharedMaterial = mat;
        }
    }
}
