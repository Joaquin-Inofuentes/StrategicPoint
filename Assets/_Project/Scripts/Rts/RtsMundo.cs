using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using SP.Combat;
using SP.Enemigos;

namespace SP.Rts
{
    // Construye con codigo el escenario y los modelos del RTS (formas propias, nada importado).
    public static class RtsMundo
    {
        public static Color ColorDe(TeamId b) => b == TeamId.Player ? new Color(0.2f, 0.55f, 0.95f) : new Color(0.92f, 0.22f, 0.16f);

        static Material Mat(string clave, Color c, float suavidad = 0.08f, Color? emision = null) => KitDeEnemigo.Material("rts_" + clave, c, suavidad, 0f, emision);

        public static NavMeshDataInstance Escenario(RtsMapa mapa, Transform raiz)
        {
            var suelo = Mat("suelo_" + mapa.Nombre, mapa.Suelo);
            Cubo(raiz, "Suelo", new Vector3(0f, -0.5f, 0f), new Vector3(RtsMapa.Medio * 2f, 1f, RtsMapa.Medio * 2f), suelo, true);
            var azar = new System.Random(mapa.Nombre.Length * 97);
            // Manchas de terreno.
            var mancha = Mat("mancha_" + mapa.Nombre, mapa.Suelo * 0.86f);
            for (int i = 0; i < 70; i++)
                KitDeEnemigo.Pieza(raiz, "Mancha", MallaProcedural.Cilindro(1.2f + (float)azar.NextDouble() * 3.5f, 0.02f, 9), mancha,
                    new Vector3((float)azar.NextDouble() * 120f - 60f, 0.005f + i * 0.0001f, (float)azar.NextDouble() * 120f - 60f));
            var piedra = Mat("piedra_" + mapa.Nombre, mapa.Piedra);
            var cima = Mat("cima_" + mapa.Nombre, mapa.Piedra * 1.25f);
            foreach (var r in mapa.Rocas)
            {
                Cubo(raiz, "Roca", r.Centro, r.Tam, piedra, true);
                for (int i = 0; i < 4 && r.Tam.y >= ModeloDeCobertura.AltoQueTapaElTiro; i++)
                {
                    float x = ((float)azar.NextDouble() - 0.5f) * r.Tam.x * 0.6f, z = ((float)azar.NextDouble() - 0.5f) * r.Tam.z * 0.6f;
                    float t = 1f + (float)azar.NextDouble() * 1.8f;
                    KitDeEnemigo.Pieza(raiz, "Canto", MallaProcedural.Caja(new Vector3(t, t * 0.6f, t), 0.2f), i % 2 == 0 ? cima : piedra,
                        new Vector3(r.Centro.x + x, r.Tam.y, r.Centro.z + z), new Vector3(0f, (float)azar.NextDouble() * 90f, (float)azar.NextDouble() * 14f - 7f));
                }
            }
            var borde = Mat("borde", new Color(0.14f, 0.14f, 0.15f));
            for (int i = 0; i < 4; i++)
            {
                var d = Quaternion.Euler(0f, 90f * i, 0f) * Vector3.forward;
                Cubo(raiz, "Borde", d * (RtsMapa.Medio + 1f) + Vector3.up * 1f, i % 2 == 0 ? new Vector3(RtsMapa.Medio * 2f + 4f, 2f, 2f) : new Vector3(2f, 2f, RtsMapa.Medio * 2f + 4f), borde, true);
            }

            var fuentes = new List<NavMeshBuildSource>
            {
                Fuente(new Vector3(0f, -0.5f, 0f), new Vector3(RtsMapa.Medio * 2f, 1f, RtsMapa.Medio * 2f), 0)
            };
            foreach (var r in mapa.Rocas) fuentes.Add(Fuente(r.Centro + Vector3.up * 0.5f, r.Tam + Vector3.up, 1));   // 1 = no caminable
            var datos = NavMeshBuilder.BuildNavMeshData(NavMesh.GetSettingsByID(0), fuentes, new Bounds(Vector3.zero, new Vector3(140f, 16f, 140f)), Vector3.zero, Quaternion.identity);
            return NavMesh.AddNavMeshData(datos);
        }

        static NavMeshBuildSource Fuente(Vector3 centro, Vector3 tam, int area) => new NavMeshBuildSource
        { shape = NavMeshBuildSourceShape.Box, size = tam, transform = Matrix4x4.Translate(centro), area = area };

        public static GameObject Cubo(Transform padre, string nombre, Vector3 centro, Vector3 tam, Material m, bool solido)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
            g.name = nombre;
            g.transform.SetParent(padre, false);
            g.transform.localPosition = centro;
            g.transform.localScale = tam;
            g.GetComponent<Renderer>().sharedMaterial = m;
            if (!solido) Quitar(g.GetComponent<Collider>());
            return g;
        }

        public static void Quitar(Object o)
        {
            if (o == null) return;
            if (Application.isPlaying) Object.Destroy(o); else Object.DestroyImmediate(o);
        }

        public static GameObject Veta(Transform padre, Yacimiento y)
        {
            var g = new GameObject(y.Tipo == TipoDeRecurso.Chatarra ? "Chatarra" : "Combustible");
            g.transform.SetParent(padre, false);
            g.transform.position = y.Punto;
            var t = g.transform;
            var azar = new System.Random((int)(y.Punto.x * 31 + y.Punto.z));
            if (y.Tipo == TipoDeRecurso.Chatarra)
            {
                var oxido = Mat("oxido", new Color(0.62f, 0.42f, 0.16f), 0.4f, new Color(0.14f, 0.08f, 0f));
                var metal = Mat("metal", new Color(0.55f, 0.58f, 0.62f), 0.55f);
                for (int i = 0; i < 11; i++)
                    KitDeEnemigo.Pieza(t, "Resto", MallaProcedural.Caja(new Vector3(0.5f + (float)azar.NextDouble(), 0.35f, 0.4f + (float)azar.NextDouble() * 0.6f), 0.04f), i % 3 == 0 ? metal : oxido,
                        new Vector3((float)azar.NextDouble() * 2.4f - 1.2f, 0.2f + i * 0.09f, (float)azar.NextDouble() * 2.4f - 1.2f),
                        new Vector3((float)azar.NextDouble() * 40f - 20f, (float)azar.NextDouble() * 180f, (float)azar.NextDouble() * 40f - 20f));
            }
            else
            {
                var bidon = Mat("bidon", new Color(0.1f, 0.42f, 0.3f), 0.45f);
                var aro = Mat("aro", new Color(0.3f, 0.9f, 0.55f), 0.2f, new Color(0.1f, 0.6f, 0.3f));
                for (int i = 0; i < 5; i++)
                {
                    var p = new Vector3(Mathf.Cos(i * 1.26f) * 1.1f, 0.6f, Mathf.Sin(i * 1.26f) * 1.1f);
                    KitDeEnemigo.Pieza(t, "Bidon", MallaProcedural.Cilindro(0.45f, 1.2f, 10), bidon, p);
                    KitDeEnemigo.Pieza(t, "Aro", MallaProcedural.Cilindro(0.47f, 0.1f, 10), aro, p + Vector3.up * 0.3f);
                }
                KitDeEnemigo.Pieza(t, "Torre", MallaProcedural.TroncoDeCono(0.5f, 0.15f, 3f, 6), bidon, new Vector3(0f, 1.5f, 0f));
            }
            Obstaculo(g, new Vector3(2.6f, 2f, 2.6f));
            return g;
        }

        static void Obstaculo(GameObject g, Vector3 tam)
        {
            var caja = g.AddComponent<BoxCollider>();
            caja.center = new Vector3(0f, tam.y * 0.5f, 0f); caja.size = tam;
            var o = g.AddComponent<NavMeshObstacle>();
            o.center = caja.center; o.size = tam; o.carving = true;
        }

        // Cada edificio tiene silueta propia; la banda superior lleva el color del bando.
        public static Transform Edificio(GameObject g, TipoDeEdificio tipo, TeamId bando, out Transform cabezal)
        {
            var f = RtsCatalogo.De(tipo);
            float l = f.Lado, h = f.Alto;
            Obstaculo(g, new Vector3(l, h, l));
            var m = new GameObject("Modelo").transform;
            m.SetParent(g.transform, false);
            var color = Mat("bando_" + bando, ColorDe(bando), 0.3f, ColorDe(bando) * 0.25f);
            var pared = Mat("pared", new Color(0.46f, 0.46f, 0.42f));
            var oscuro = Mat("oscuro", new Color(0.17f, 0.18f, 0.2f), 0.3f);
            var techo = Mat("techo_" + bando, Color.Lerp(ColorDe(bando), new Color(0.2f, 0.2f, 0.22f), 0.55f), 0.2f);
            cabezal = null;
            Transform P(string n, Mesh malla, Material mat, float x, float y, float z, Vector3? giro = null, Transform padre = null)
                => KitDeEnemigo.Pieza(padre ?? m, n, malla, mat, new Vector3(x, y, z), giro).transform;
            Mesh C(float x, float y, float z, float bisel = 0.08f) => MallaProcedural.Caja(new Vector3(x, y, z), bisel);
            P("Losa", C(l, 0.2f, l), oscuro, 0f, 0.1f, 0f);
            switch (tipo)
            {
                case TipoDeEdificio.Centro:
                    P("Base", C(l * 0.86f, h * 0.55f, l * 0.86f, 0.3f), pared, 0f, h * 0.3f, 0f);
                    P("Banda", C(l * 0.88f, 0.35f, l * 0.88f), color, 0f, h * 0.55f, 0f);
                    P("Torre", C(l * 0.42f, h * 0.45f, l * 0.42f, 0.2f), techo, -l * 0.14f, h * 0.78f, -l * 0.14f);
                    P("Antena", MallaProcedural.Cilindro(0.08f, 2.4f, 6), oscuro, -l * 0.14f, h + 1.1f, -l * 0.14f);
                    P("Luz", C(0.35f, 0.35f, 0.35f), color, -l * 0.14f, h + 2.4f, -l * 0.14f);
                    P("Helipuerto", MallaProcedural.Cilindro(1.3f, 0.08f, 16), oscuro, l * 0.2f, h * 0.6f, l * 0.2f);
                    P("Puerta", C(1.6f, 1.3f, 0.2f), oscuro, 0f, 0.75f, -l * 0.43f);
                    break;
                case TipoDeEdificio.Deposito:
                    for (int i = 0; i < 5; i++) P("Cajon", C(1.2f, 0.9f, 1.2f), i % 2 == 0 ? pared : techo, (i % 3 - 1) * 1.05f, 0.65f + (i > 2 ? 0.9f : 0f), i > 2 ? 0f : (i % 2) * 0.8f - 0.4f);
                    P("Mastil", MallaProcedural.Cilindro(0.07f, 2.4f, 6), oscuro, 1.4f, 1.3f, 1.4f);
                    P("Bandera", C(0.8f, 0.45f, 0.06f), color, 1.0f, 2.25f, 1.4f);
                    break;
                case TipoDeEdificio.Vivienda:
                    P("Casa", C(l * 0.8f, h * 0.5f, l * 0.8f), pared, 0f, h * 0.27f, 0f);
                    P("Techo", MallaProcedural.TroncoDeCono(l * 0.62f, 0.2f, h * 0.5f, 4), techo, 0f, h * 0.75f, 0f, new Vector3(0f, 45f, 0f));
                    P("Franja", C(l * 0.82f, 0.2f, l * 0.82f), color, 0f, h * 0.5f, 0f);
                    break;
                case TipoDeEdificio.Cuartel:
                    P("Nave", C(l * 0.9f, h * 0.5f, l * 0.66f), pared, 0f, h * 0.28f, 0f);
                    P("Boveda", MallaProcedural.Cilindro(l * 0.3f, l * 0.9f, 10), techo, 0f, h * 0.5f, 0f, new Vector3(0f, 0f, 90f));
                    P("Franja", C(l * 0.92f, 0.3f, 0.2f), color, 0f, h * 0.45f, -l * 0.34f);
                    for (int i = -1; i <= 1; i++) P("Saco", C(1f, 0.4f, 0.5f, 0.15f), oscuro, i * 1.4f, 0.4f, -l * 0.44f);
                    break;
                case TipoDeEdificio.Fabrica:
                    P("Nave", C(l * 0.9f, h * 0.6f, l * 0.8f), pared, 0f, h * 0.32f, 0f);
                    for (int i = -1; i <= 1; i++) P("Diente", C(l * 0.9f, 0.5f, l * 0.2f), techo, 0f, h * 0.68f, i * l * 0.26f, new Vector3(18f, 0f, 0f));
                    for (int i = 0; i < 2; i++) P("Chimenea", MallaProcedural.TroncoDeCono(0.45f, 0.35f, 2.6f, 8), oscuro, l * 0.3f - i * 1.4f, h + 0.4f, l * 0.3f);
                    P("Porton", C(3f, 1.8f, 0.2f), oscuro, 0f, 1f, -l * 0.41f);
                    P("Franja", C(3.4f, 0.3f, 0.25f), color, 0f, 2.05f, -l * 0.41f);
                    break;
                case TipoDeEdificio.Arsenal:
                    P("Bunker", MallaProcedural.TroncoDeCono(l * 0.55f, l * 0.36f, h * 0.65f, 6), pared, 0f, h * 0.35f, 0f);
                    P("Cupula", MallaProcedural.Cupula(l * 0.26f, 12, 4), techo, 0f, h * 0.68f, 0f);
                    P("Anillo", MallaProcedural.Anillo(l * 0.38f, 0.12f, 16), color, 0f, h * 0.7f, 0f);
                    P("Parabola", MallaProcedural.TroncoDeCono(0.1f, 0.8f, 0.3f, 12), color, l * 0.25f, h + 0.3f, 0f, new Vector3(0f, 0f, -35f));
                    break;
                default:
                    P("Pie", MallaProcedural.TroncoDeCono(1.1f, 0.75f, 1.1f, 8), pared, 0f, 0.65f, 0f);
                    P("Aro", MallaProcedural.Cilindro(0.82f, 0.18f, 10), color, 0f, 1.2f, 0f);
                    cabezal = new GameObject("Cabezal").transform;
                    cabezal.SetParent(m, false);
                    cabezal.localPosition = new Vector3(0f, 1.55f, 0f);
                    P("Cuerpo", C(1.1f, 0.6f, 1.1f, 0.15f), oscuro, 0f, 0f, 0f, null, cabezal);
                    P("Canon", C(0.2f, 0.2f, 1.6f, 0.04f), oscuro, 0f, 0f, 1.1f, null, cabezal);
                    break;
            }
            return m;
        }
    }
}
