using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using Unity.AI.Navigation;
using SP.Actors;
using SP.Core;
using SP.Efectos;
using SP.Presentation;
using SP.Vehicles;
using Curva = SP.EditorTools.KitDeTerreno.Curva;
using Tinta = SP.EditorTools.KitDeTerreno.Tinta;

namespace SP.EditorTools
{
    // "Que no sean tan cuadrados" para SC_Nivel3, 4, 5 y Dominio, sin tocar la logica ni mover objetivos.
    // Curvar (antes del vestidor): muros en arco, coberturas giradas, borde de roca irregular en vez de la pared recta,
    // rocas sueltas y el rio con orillas curvas. Modelar (despues del vestidor): Unity Terrain con lomas suaves y pintura,
    // todo lo que se juega queda plano en y = 0, vegetacion de borde y NavMesh final. Semilla fija.
    public static class SuavizadoDeNivel
    {
        public const string DirArte = "Assets/_Project/Art/Relieve";
        public const string Raiz = "Relieve";
        const float NivelDelAgua = -0.7f, BaseY = -5f, AltoTotal = 30f, Margen = 44f;

        sealed class Tema
        {
            public float MitadX, MitadZ, Relieve;
            public Color[] Capas;    // pares: base, manchas, camino, roca
            public bool Bosque, Rio;
            public List<(Curva curva, float medio)> Caminos = new List<(Curva, float)>();
            public List<(Vector2 centro, float radio)> Barro = new List<(Vector2, float)>();
        }

        static Vector2 V(float x, float z) => new Vector2(x, z);
        static Color C(float r, float g, float b) => new Color(r, g, b);
        static Curva Camino(params Vector2[] p) => new Curva(p, 1.5f);

        static Tema TemaDe(string escena)
        {
            switch (escena)
            {
                case "SC_Nivel3":
                {
                    var t = new Tema { MitadX = 45f, MitadZ = 110f, Relieve = 2.4f, Bosque = true, Rio = true,
                        Capas = new[] { C(0.22f, 0.32f, 0.15f), C(0.31f, 0.40f, 0.19f), C(0.33f, 0.31f, 0.16f), C(0.41f, 0.38f, 0.21f),
                                        C(0.31f, 0.23f, 0.15f), C(0.42f, 0.32f, 0.21f), C(0.35f, 0.34f, 0.31f), C(0.50f, 0.48f, 0.43f) } };
                    t.Caminos.Add((Camino(V(1, -108), V(-1.5f, -94), V(1.8f, -78), V(-2f, -62), V(1.2f, -47), V(0, -34), V(-1.8f, -18), V(1.5f, -4), V(0, 8)), 4.2f));
                    t.Caminos.Add((Camino(V(0, 39), V(1.5f, 50), V(-2f, 64), V(1f, 80), V(-4f, 96), V(2f, 108)), 4f));
                    t.Caminos.Add((Camino(V(0, -52), V(-12, -46), V(-24, -40), V(-31, -34), V(-27, -20), V(-12, -8), V(0, -2)), 1.3f));
                    t.Caminos.Add((Camino(V(1, 62), V(-14, 68), V(-25, 70)), 1.5f));
                    t.Caminos.Add((Camino(V(-1, 76), V(13, 82), V(25, 82)), 1.5f));
                    foreach (var z in new[] { -87f, -75f, -63f, -51f }) t.Barro.Add((V(z % 2 == 0 ? -1f : 1f, z), 5f));
                    return t;
                }
                case "SC_Nivel4":
                {
                    var t = new Tema { MitadX = 70f, MitadZ = 70f, Relieve = 1.9f,
                        Capas = new[] { C(0.25f, 0.22f, 0.19f), C(0.33f, 0.29f, 0.24f), C(0.19f, 0.17f, 0.15f), C(0.30f, 0.26f, 0.22f),
                                        C(0.39f, 0.35f, 0.29f), C(0.47f, 0.42f, 0.34f), C(0.36f, 0.30f, 0.25f), C(0.48f, 0.41f, 0.33f) } };
                    var r = Plano_Nivel4.Recorrido;
                    t.Caminos.Add((Camino(r), 2.8f));
                    t.Caminos.Add((Camino(V(0, -38), V(-18, -30), V(-32, -16), V(-30, -10)), 2.2f));
                    t.Caminos.Add((Camino(V(-40, -38), V(-42, -20), V(-30, -10), V(-20, 8), V(-24, 26), V(-8, 29)), 2f));
                    t.Caminos.Add((Camino(V(28, 2), V(40, 8), V(44, 22), V(30, 30)), 2f));
                    foreach (var c in new[] { V(-30, -8), V(28, 5), V(-8, 32) }) t.Barro.Add((c, 8f));   // manchas de combustible
                    return t;
                }
                case "SC_Nivel5":
                {
                    var t = new Tema { MitadX = 55f, MitadZ = 100f, Relieve = 2.8f, Bosque = true,
                        Capas = new[] { C(0.21f, 0.33f, 0.18f), C(0.30f, 0.41f, 0.21f), C(0.34f, 0.33f, 0.18f), C(0.43f, 0.39f, 0.23f),
                                        C(0.38f, 0.29f, 0.19f), C(0.49f, 0.39f, 0.26f), C(0.34f, 0.35f, 0.34f), C(0.49f, 0.49f, 0.45f) } };
                    t.Caminos.Add((Camino(V(2, -96), V(-3, -78), V(4, -60), V(-4, -42), V(3, -24), V(0, -8), V(0, -2)), 3f));
                    t.Caminos.Add((Camino(V(-3, -42), V(-13, -32), V(-20, -28)), 1.5f));
                    t.Caminos.Add((Camino(V(2, -24), V(14, -10), V(20, -6)), 1.5f));
                    return t;
                }
                case "SC_Dominio":
                {
                    var t = new Tema { MitadX = 80f, MitadZ = 80f, Relieve = 2.3f,
                        Capas = new[] { C(0.29f, 0.33f, 0.18f), C(0.39f, 0.41f, 0.22f), C(0.41f, 0.34f, 0.21f), C(0.50f, 0.41f, 0.26f),
                                        C(0.33f, 0.30f, 0.26f), C(0.42f, 0.38f, 0.32f), C(0.38f, 0.37f, 0.34f), C(0.52f, 0.50f, 0.45f) } };
                    // Cruce con curvas suaves que pasan por las cinco banderas; cada mitad es la otra girada 180 grados.
                    var ns = new[] { V(0, 0), V(1.8f, -18), V(0, -38), V(-2f, -52), V(0, -66), V(1.5f, -78) };
                    var eo = new[] { V(0, 0), V(-22, 1.8f), V(-48, 0), V(-64, -1.8f), V(-78, 0) };
                    foreach (var m in new[] { ns, eo })
                    {
                        t.Caminos.Add((Camino(m), 4.6f));
                        t.Caminos.Add((Camino(m.Select(p => -p).ToArray()), 4.6f));
                    }
                    foreach (float s in new[] { 1f, -1f })
                    {
                        t.Caminos.Add((Camino(V(0, -38) * s, V(-20, -30) * s, V(-34, -16) * s, V(-48, 0) * s), 1.6f));
                        t.Caminos.Add((Camino(V(0, -38) * s, V(18, -34) * s, V(34, -20) * s, V(48, 0) * s), 1.6f));
                        t.Barro.Add((V(-48, 14) * s, 8f));
                    }
                    return t;
                }
                default: return null;
            }
        }

        // ================================================================ azar estable
        // Igual para un punto y su espejo de 180 grados (Dominio).
        static float Hash(Vector2 p, int sal)
        {
            if (p.y < -0.05f || (Mathf.Abs(p.y) <= 0.05f && p.x < 0f)) p = -p;
            unchecked
            {
                int h = sal * 668265263;
                h = (h ^ Mathf.RoundToInt(p.x * 4f)) * 374761393;
                h = (h ^ Mathf.RoundToInt(p.y * 4f)) * 1274126177;
                h ^= h >> 13;
                return (h & 0xffff) / 65535f;
            }
        }

        static float Rango(System.Random a, float min, float max) => min + (float)a.NextDouble() * (max - min);
        static Vector2 Plano(Vector3 p) => new Vector2(p.x, p.z);

        static Transform RaizDelNivel(Scene s) => s.GetRootGameObjects().First(g => g.name.StartsWith("Nivel_")).transform;

        static List<T> Todos<T>(Scene s) where T : Component
            => s.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<T>(true)).ToList();

        // ================================================================ 1) curvar la geometria del plano
        public static void Curvar(string escena)
        {
            var t = TemaDe(escena);
            if (t == null) return;
            var s = SceneManager.GetActiveScene();
            var nivel = RaizDelNivel(s);
            KitDeTerreno.Carpeta(DirArte);
            var paleta = KitDeTerreno.MaterialDePaleta(DirArte);
            var mallas = new List<Mesh>();

            // El borde recto lo reemplaza la roca.
            var borde = new[] { "Ladera_", "Muro_Sur", "Muro_Norte", "Muro_Oeste", "Muro_Este" };
            foreach (var h in nivel.Cast<Transform>().ToList())
            {
                if (escena != "SC_Nivel4" && borde.Any(b => h.name.StartsWith(b))) UnityEngine.Object.DestroyImmediate(h.gameObject);
                else if (t.Rio && h.name.StartsWith("Agua_Rio")) UnityEngine.Object.DestroyImmediate(h.gameObject);
            }

            // Muros en arco (mismos extremos, el centro se corre).
            foreach (var h in nivel.Cast<Transform>().ToList())
            {
                string n = h.name;
                var p = h.position;
                if (escena == "SC_Nivel4" && (n.StartsWith("Muro_Sur") || n.StartsWith("Muro_Norte"))) Arquear(h, V(0f, p.z < 0f ? -1f : 1f), 2.6f);   // hacia afuera
                else if (escena == "SC_Nivel4" && (n == "Muro_Oeste" || n == "Muro_Este")) Arquear(h, V(Mathf.Sign(p.x), 0f), 3.2f);
                else if (n == "Muro_Barricada_2" || n == "Muro_Barricada_3") Arquear(h, V(0f, -1f), 2.4f);
                else if (escena == "SC_Dominio" && (n.StartsWith("Muro_Salida") || n.StartsWith("Muro_Cuartel"))) Arquear(h, V(0f, Mathf.Sign(p.z)), 1.4f);   // hacia el cuartel
            }

            // Coberturas y construcciones giradas: nada en angulo recto.
            foreach (var m in nivel.GetComponentsInChildren<ObstacleMarker>(true))
            {
                var h = m.transform;
                string n = h.name;
                if (Mathf.Abs(Mathf.DeltaAngle(0f, h.eulerAngles.y)) > 0.5f) continue;
                float tope = n == "Cobertura" ? 24f : n.StartsWith("Casa") || n.StartsWith("Contenedor") || n.StartsWith("Chatarra") || n.StartsWith("Ruina") || n.StartsWith("Caseta") || n.StartsWith("Sala") ? 13f : 0f;
                if (tope <= 0f) continue;
                if (escena == "SC_Dominio" && Mathf.Abs(h.position.x) < 6f) tope = 14f;   // el camino central sigue libre
                float u = Hash(Plano(h.position), 3);
                h.rotation = Quaternion.Euler(0f, (u < 0.5f ? -1f : 1f) * Mathf.Lerp(tope * 0.4f, tope, Mathf.Abs(u - 0.5f) * 2f), 0f);
            }

            var extras = new GameObject("Borde_Roca").transform;
            extras.SetParent(nivel, false);
            BordeDeRoca(extras, t, paleta, mallas);
            if (escena != "SC_Dominio") RocasSueltas(s, extras, t, escena, paleta, mallas);   // en Dominio la cobertura ya esta medida
            if (t.Rio) PuenteSobreElRio(extras, paleta, mallas);
            Guardar(mallas, DirArte + "/Mallas_Rocas_" + escena + ".asset");
            Physics.SyncTransforms();
        }

        static void Arquear(Transform muro, Vector2 afuera, float flecha)
        {
            var escala = muro.localScale;
            bool enX = escala.x >= escala.z;
            float largo = enX ? escala.x : escala.z, grueso = enX ? escala.z : escala.x;
            var centro = muro.position;
            var eje = enX ? Vector3.right : Vector3.forward;
            int n = Mathf.Max(1, Mathf.RoundToInt(largo / 5.5f));
            if (n < 2) return;
            flecha = Mathf.Min(flecha, largo * 0.09f);
            Vector3 P(int i)
            {
                float u = i / (float)n;
                return centro + eje * ((u - 0.5f) * largo) + new Vector3(afuera.x, 0f, afuera.y) * (flecha * Mathf.Sin(u * Mathf.PI));
            }
            for (int i = 0; i < n; i++)
            {
                Vector3 a = P(i), b = P(i + 1), d = b - a;
                var copia = UnityEngine.Object.Instantiate(muro.gameObject, muro.parent);
                copia.name = muro.name + "_" + (i + 1);
                copia.transform.position = (a + b) * 0.5f;
                copia.transform.rotation = Quaternion.Euler(0f, -Mathf.Atan2(d.z, d.x) * Mathf.Rad2Deg, 0f);
                copia.transform.localScale = new Vector3(d.magnitude, escala.y, grueso);
            }
            UnityEngine.Object.DestroyImmediate(muro.gameObject);
        }

        // Caja solida (sin hueco de NavMesh por dentro) con su dibujo de roca como hijo.
        static GameObject Penasco(Transform padre, string nombre, Vector3 pie, float yaw, Vector3 caja, Material mat, List<Mesh> mallas, int semilla)
        {
            var go = KitDeTerreno.Solido(padre, nombre, pie + Vector3.up * (caja.y * 0.5f), caja, Quaternion.Euler(0f, yaw, 0f));
            var azar = new System.Random(semilla);
            var m = new KitDeTerreno.Malla();
            bool larga = caja.x > caja.z * 1.6f;
            int bultos = larga ? 3 : 2;
            for (int i = 0; i < bultos; i++)
            {
                float u = larga ? (i - 1) * caja.x * 0.33f : (i == 0 ? 0f : caja.x * 0.25f);
                float alto = caja.y * (i == 0 || (larga && i == 1) ? Rango(azar, 0.62f, 0.85f) : Rango(azar, 0.45f, 0.7f));
                var radios = new Vector3(larga ? caja.x * 0.27f : caja.x * (i == 0 ? 0.62f : 0.4f), alto, caja.z * (i == 0 || larga ? Rango(azar, 0.6f, 0.78f) : 0.45f));
                m.Bulto(new Vector3(u, -caja.y * 0.5f + alto * 0.45f, Rango(azar, -0.15f, 0.15f) * caja.z), radios, azar, 0.2f,
                    azar.Next(5) == 0 ? Tinta.RocaClara : Tinta.Roca, Quaternion.Euler(Rango(azar, -10f, 10f), Rango(azar, -25f, 25f), Rango(azar, -10f, 10f)));
            }
            var hijo = new GameObject("Roca", typeof(MeshFilter), typeof(MeshRenderer));
            hijo.transform.SetParent(go.transform, false);
            hijo.transform.localScale = new Vector3(1f / caja.x, 1f / caja.y, 1f / caja.z);
            var malla = m.Construir(nombre);
            mallas.Add(malla);
            hijo.GetComponent<MeshFilter>().sharedMesh = malla;
            var r = hijo.GetComponent<MeshRenderer>();
            r.sharedMaterial = mat;
            r.lightProbeUsage = LightProbeUsage.Off;
            r.reflectionProbeUsage = ReflectionProbeUsage.Off;
            GameObjectUtility.SetStaticEditorFlags(hijo, StaticEditorFlags.BatchingStatic);
            return go;
        }

        static void Guardar(List<Mesh> mallas, string ruta)
        {
            AssetDatabase.DeleteAsset(ruta);
            for (int i = 0; i < mallas.Count; i++)
                if (i == 0) AssetDatabase.CreateAsset(mallas[i], ruta);
                else AssetDatabase.AddObjectToAsset(mallas[i], ruta);
        }

        // Contorno redondeado e irregular justo en el limite del piso: nunca entra mas de 2 m del limite.
        static void BordeDeRoca(Transform padre, Tema t, Material mat, List<Mesh> mallas)
        {
            float x = t.MitadX - 0.8f, z = t.MitadZ - 0.8f, r = 9f;
            var control = new List<Vector2>();
            void Lado(Vector2 a, Vector2 b, Vector2 fuera)
            {
                int n = Mathf.Max(1, Mathf.RoundToInt(Vector2.Distance(a, b) / 13f));
                for (int i = 0; i <= n; i++)
                {
                    var p = Vector2.Lerp(a, b, i / (float)n);
                    control.Add(p + fuera * (Hash(p, 11) * 2.6f));
                }
            }
            Lado(V(-x + r, -z), V(x - r, -z), V(0, -1)); control.Add(V(x - r * 0.3f, -z + r * 0.3f));
            Lado(V(x, -z + r), V(x, z - r), V(1, 0)); control.Add(V(x - r * 0.3f, z - r * 0.3f));
            Lado(V(x - r, z), V(-x + r, z), V(0, 1)); control.Add(V(-x + r * 0.3f, z - r * 0.3f));
            Lado(V(-x, z - r), V(-x, -z + r), V(-1, 0)); control.Add(V(-x + r * 0.3f, -z + r * 0.3f));
            var curva = new Curva(control, 1f, true);
            int tramos = Mathf.RoundToInt(curva.Largo / 4.5f);
            float paso = curva.Largo / tramos;
            for (int i = 0; i < tramos; i++)
            {
                Vector2 a = curva.En(i * paso), b = curva.En((i + 1) * paso), d = b - a, m = (a + b) * 0.5f;
                Penasco(padre, "Ladera_Roca_" + i, new Vector3(m.x, -0.1f, m.y), -Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg,
                    new Vector3(d.magnitude + 0.25f, 2.6f + 2f * Hash(m, 5), 1.8f), mat, mallas, 100 + i);
            }
        }

        // Puntos que la mision usa: nada nuevo puede caer encima.
        static List<Vector2> PuntosDeJuego(Scene s)
        {
            var l = new List<Vector2>();
            foreach (var x in Todos<Transform>(s))
                if (x.parent != null && (x.parent.name == "Marcadores" || x.parent.name.StartsWith("Ronda_") || x.parent.name == "Weapons")) l.Add(Plano(x.position));
            l.AddRange(Todos<Soldier>(s).Select(x => Plano(x.transform.position)));
            l.AddRange(Todos<Vehicle>(s).Select(x => Plano(x.transform.position)));
            return l;
        }

        // Grupos de rocas en las zonas vacias (lejos de objetivos, caminos y cobertura existente).
        static void RocasSueltas(Scene s, Transform padre, Tema t, string escena, Material mat, List<Mesh> mallas)
        {
            Physics.SyncTransforms();
            var puntos = PuntosDeJuego(s);
            var solidos = Todos<Collider>(s).Where(c => !c.isTrigger && c.name != "Ground" && c.GetComponentInParent<Soldier>() == null).Select(c => c.bounds).ToList();
            var azar = new System.Random(escena.GetHashCodeEstable());
            int grupos = 0, objetivo = Mathf.RoundToInt(t.MitadX * t.MitadZ / 420f);
            for (int intento = 0; intento < 1500 && grupos < objetivo; intento++)
            {
                var c = V(Rango(azar, -t.MitadX + 5f, t.MitadX - 5f), Rango(azar, -t.MitadZ + 7f, t.MitadZ - 7f));
                if (Mathf.Abs(c.x) < 11f) continue;                                  // corredor de avance y rutas de vehiculo
                if (t.Rio && c.y > 3f && c.y < 45f) continue;
                if (escena == "SC_Nivel5" && c.y > -8f && Mathf.Abs(c.x) < 50f) continue;   // la colina
                if (puntos.Any(p => (p - c).sqrMagnitude < 81f)) continue;
                if (t.Caminos.Any(k => k.curva.Distancia(c, 12f) < k.medio + 3.5f)) continue;
                var punto = new Vector3(c.x, 0.5f, c.y);
                if (solidos.Any(b => (b.ClosestPoint(punto) - punto).sqrMagnitude < 36f)) continue;
                for (int i = 0; i < 3; i++)
                {
                    var p = c + (i == 0 ? Vector2.zero : V(Rango(azar, -2.6f, 2.6f), Rango(azar, -2.6f, 2.6f)));
                    float ancho = i == 0 ? Rango(azar, 2f, 2.8f) : Rango(azar, 1f, 1.5f);
                    var go = Penasco(padre, "Roca_" + grupos + "_" + i, new Vector3(p.x, -0.1f, p.y), Rango(azar, 0f, 360f),
                        new Vector3(ancho, ancho * Rango(azar, 0.55f, 0.75f), ancho * Rango(azar, 0.7f, 1f)), mat, mallas, 900 + intento * 3 + i);
                    solidos.Add(go.GetComponent<BoxCollider>().bounds);
                }
                grupos++;
            }
        }

        static int GetHashCodeEstable(this string s)
        {
            int h = 17;
            foreach (var c in s) h = unchecked(h * 31 + c);
            return h;
        }

        // Tablero del puente de N3: ahora debajo hay un cauce, asi que necesita piso propio y pilotes.
        static readonly Vector3 CentroDePuente = new Vector3(0f, 0f, 24f);
        const float LargoDePuente = 36f, AnchoDePuente = 9.6f;

        static void PuenteSobreElRio(Transform padre, Material mat, List<Mesh> mallas)
        {
            var deck = new GameObject("Puente_Piso");
            deck.transform.SetParent(padre, false);
            deck.transform.position = CentroDePuente + Vector3.down * 0.25f;
            deck.transform.localScale = new Vector3(AnchoDePuente, 0.5f, LargoDePuente);
            deck.AddComponent<BoxCollider>();
            deck.AddComponent<PisoCaminable>();
            var m = new KitDeTerreno.Malla();
            int tablas = 24;
            for (int i = 0; i < tablas; i++)
                m.Caja(new Vector3(0f, -0.02f, -LargoDePuente * 0.5f + (i + 0.5f) * LargoDePuente / tablas), new Vector3(AnchoDePuente, 0.46f, LargoDePuente / tablas - 0.07f),
                    Quaternion.identity, i % 2 == 0 ? Tinta.Piedra : Tinta.Roca);
            foreach (float z in new[] { -9f, 0f, 9f })
                m.Caja(new Vector3(0f, -1.6f, z), new Vector3(6.5f, 2.8f, 1.3f), Quaternion.identity, Tinta.Roca);
            var hijo = new GameObject("Tablero", typeof(MeshFilter), typeof(MeshRenderer));
            hijo.transform.SetParent(deck.transform, false);
            hijo.transform.localScale = new Vector3(1f / AnchoDePuente, 2f, 1f / LargoDePuente);
            hijo.transform.localPosition = new Vector3(0f, 0.48f, 0f);   // el dibujo apenas bajo el piso (la franja del tablero va encima)
            var malla = m.Construir("Puente_Tablero_Dibujo");
            mallas.Add(malla);
            hijo.GetComponent<MeshFilter>().sharedMesh = malla;
            hijo.GetComponent<MeshRenderer>().sharedMaterial = mat;
        }

        // Cauce: centro y semiancho en funcion de x. En el puente (x = 0) va de z = 10,5 a 37,5.
        static float DistanciaAlRio(Vector2 p)
        {
            float abre = KitDeTerreno.Suave((Mathf.Abs(p.x) - 6f) / 14f);
            float centro = 24f + abre * (6.5f * Mathf.Sin(p.x * 0.085f) + 2f * Mathf.Sin(p.x * 0.23f));
            float semi = 13.5f + abre * (-2f + 2.2f * Mathf.Sin(p.x * 0.14f + 1.3f));
            return Mathf.Abs(p.y - centro) - semi;   // negativa = adentro del agua
        }

        // ================================================================ 2) terreno, borde vivo y NavMesh
        struct Llano
        {
            public Vector2 a, b;      // caja: centro y medio tamano; segmento: extremos
            public float r;
            public bool caja;
            public float Distancia(Vector2 p)
            {
                if (caja)
                {
                    var d = new Vector2(Mathf.Max(0f, Mathf.Abs(p.x - a.x) - b.x), Mathf.Max(0f, Mathf.Abs(p.y - a.y) - b.y));
                    return d.magnitude - r;
                }
                var ab = b - a;
                float k = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(1e-5f, ab.sqrMagnitude));
                return (p - a - ab * k).magnitude - r;
            }
        }

        static List<Llano> Llanos(Scene s, Transform nivel, Tema t, string escena)
        {
            var l = new List<Llano>();
            void Punto(Vector2 p, float r) => l.Add(new Llano { a = p, b = p, r = r });
            void Tramo(Vector2 a, Vector2 b, float r) => l.Add(new Llano { a = a, b = b, r = r });
            void Caja(Bounds b, float r) => l.Add(new Llano { a = Plano(b.center), b = Plano(b.extents), r = r, caja = true });

            foreach (var c in nivel.GetComponentsInChildren<Collider>(true))
                if (!c.isTrigger && c.name != "Puente_Piso" && !c.name.StartsWith("Ladera_Roca")) Caja(c.bounds, 1.2f);
            // los inactivos (cierres de N4) no tienen bounds: por transform
            foreach (var h in nivel.Cast<Transform>().Where(x => x.name.StartsWith("Cierre_"))) Caja(new Bounds(h.position, h.localScale), 2f);
            foreach (var p in PuntosDeJuego(s)) Punto(p, 3.2f);
            foreach (var x in Todos<Transform>(s))
                if (x.name.StartsWith("M_Bandera")) Punto(Plano(x.position), 12f);
                else if (x.name.StartsWith("M_Cuartel")) Caja(new Bounds(x.position, new Vector3(64f, 1f, 24f)), 0f);
                else if (x.name.StartsWith("Zona_") || x.name.StartsWith("Parche_")) Punto(Plano(x.position), 8f);
            foreach (var r in Todos<SP.Operacion.RampaCaminable>(s)) Tramo(Plano(r.abajo), Plano(r.arriba), r.anchoMedio + 1.5f);
            foreach (var sitio in VestidoDeContexto.Generar(escena, VestidoDeContexto.SemillaDe(escena)).Sitios) Punto(Plano(sitio.Centro), sitio.Radio + 1f);
            var ruta = Todos<Transform>(s).Where(x => x.name.StartsWith("M_Ruta_Vehiculo_")).OrderBy(x => x.name).ToList();
            for (int i = 0; i + 1 < ruta.Count; i++) Tramo(Plano(ruta[i].position), Plano(ruta[i + 1].position), 6f);
            if (escena == "SC_Nivel3") { Tramo(V(0, -108), V(0, 80), 7f); Tramo(V(-16, 74), V(16, 74), 6f); }
            if (escena == "SC_Nivel4") for (int i = 0; i + 1 < Plano_Nivel4.Recorrido.Length; i++) Tramo(Plano_Nivel4.Recorrido[i], Plano_Nivel4.Recorrido[i + 1], 3f);
            if (escena == "SC_Nivel5") Caja(new Bounds(new Vector3(0f, 0f, 41f), new Vector3(94f, 1f, 94f)), 1f);
            if (escena == "SC_Dominio")
                foreach (var k in t.Caminos.Take(4)) for (float d = 0f; d < k.curva.Largo; d += 6f) Tramo(k.curva.En(d), k.curva.En(d + 6f), 5f);
            return l;
        }

        static float Fuera(Vector2 p, Tema t) => Mathf.Max(Mathf.Abs(p.x) - t.MitadX, Mathf.Abs(p.y) - t.MitadZ);

        static KitDeTerreno.Campo ArmarAlturas(Tema t, List<Llano> llanos)
        {
            var campo = new KitDeTerreno.Campo(Mathf.Max(t.MitadX, t.MitadZ) * 2f + Margen * 2f, 513);
            campo.Modificar((p, _) =>
            {
                float n = Mathf.PerlinNoise(p.x * 0.055f + 17.3f, p.y * 0.055f + 5.1f) * 0.75f + Mathf.PerlinNoise(p.x * 0.13f + 2f, p.y * 0.13f + 40f) * 0.25f;
                float h = KitDeTerreno.Suave((n - 0.3f) / 0.4f) * t.Relieve;
                float d = float.MaxValue;
                foreach (var x in llanos) { d = Mathf.Min(d, x.Distancia(p)); if (d <= 0f) break; }
                h *= KitDeTerreno.Suave(d / 8f);
                float f = Fuera(p, t);
                if (f > 1.5f)   // lomas que cierran el horizonte
                    h += KitDeTerreno.Suave((f - 1.5f) / 24f) * (3.5f + 8f * Mathf.PerlinNoise(p.x * 0.033f + 9f, p.y * 0.033f));
                if (t.Rio && Fuera(p, t) < 30f)
                {
                    float r = DistanciaAlRio(p);
                    if (r < 0f) h = Mathf.Lerp(0f, -2.5f, KitDeTerreno.Suave(-r / 4f));
                    else h *= KitDeTerreno.Suave(r / 6f);
                }
                return h;
            });
            return campo;
        }

        static Vector4 Mezclar(Vector4 w, int capa, float cuanto)
        {
            w *= 1f - cuanto;
            w[capa] += cuanto;
            return w;
        }

        static Terrain Terreno(string escena, Tema t, KitDeTerreno.Campo campo)
        {
            var nombres = new[] { "Base", "Manchas", "Camino", "Roca" };
            var capas = new TerrainLayer[4];
            for (int i = 0; i < 4; i++)
                capas[i] = KitDeTerreno.CapaLisa(DirArte, nombres[i] + "_" + escena, t.Capas[i * 2], t.Capas[i * 2 + 1], 11f + i, escena.GetHashCodeEstable() + i);
            return KitDeTerreno.CrearTerreno(DirArte, escena, campo, BaseY, AltoTotal, capas, (p, h) =>
            {
                var w = new Vector4(1f, 0f, 0f, 0f);
                float manchas = Mathf.PerlinNoise(p.x * 0.06f + 3f, p.y * 0.06f + 9f);
                w = Mezclar(w, 1, KitDeTerreno.Suave((manchas - 0.45f) * 4f));
                float borde = (Mathf.PerlinNoise(p.x * 0.23f, p.y * 0.23f) - 0.5f) * 2.6f;
                float camino = 0f;
                foreach (var c in t.Caminos) camino = Mathf.Max(camino, KitDeTerreno.Suave((c.medio + 0.8f - (c.curva.Distancia(p, 14f) + borde)) / 1.8f));
                foreach (var b in t.Barro) camino = Mathf.Max(camino, KitDeTerreno.Suave((b.radio - (Vector2.Distance(p, b.centro) + borde * 2f)) / 2.5f) * 0.85f);
                w = Mezclar(w, 2, camino);
                float pendiente = Mathf.Abs(campo.En(p.x + 1f, p.y) - campo.En(p.x - 1f, p.y)) + Mathf.Abs(campo.En(p.x, p.y + 1f) - campo.En(p.x, p.y - 1f));
                float roca = Mathf.Max(KitDeTerreno.Suave((pendiente - 1.3f) / 0.9f), KitDeTerreno.Suave((h - 7f) / 3f));
                if (t.Rio) roca = Mathf.Max(roca, KitDeTerreno.Suave((2.2f - (DistanciaAlRio(p) + borde)) / 2f));
                return Mezclar(w, 3, roca);
            });
        }

        static void Arbol(KitDeTerreno.Mosaico mosaico, Vector3 pie, float e, bool pino, System.Random azar)
        {
            var m = mosaico.En(pie.x, pie.z);
            if (pino)
            {
                m.Prisma(pie, 0.22f * e, 0.16f * e, 1.4f * e, 5, Tinta.Tronco);
                for (int i = 0; i < 3; i++) m.Prisma(pie + Vector3.up * (1.1f + i * 1.25f) * e, (2.1f - i * 0.5f) * e, 0f, 2.2f * e, 7, Tinta.Pino);
                return;
            }
            var giro = Quaternion.Euler(0f, Rango(azar, 0f, 360f), 0f);
            m.Prisma(pie, 0.3f * e, 0.18f * e, 2.6f * e, 5, Tinta.Tronco);
            var hoja = azar.Next(2) == 0 ? Tinta.Pino : Tinta.Hoja1;
            m.Bulto(pie + Vector3.up * 3.4f * e, new Vector3(2f, 1.7f, 2f) * e, azar, 0.22f, hoja, giro);
            m.Bulto(pie + giro * new Vector3(0.9f, 4.3f, 0.3f) * e, new Vector3(1.3f, 1.2f, 1.3f) * e, azar, 0.22f, hoja, giro);
        }

        static void Vegetacion(Scene s, Transform raiz, Tema t, string escena, KitDeTerreno.Campo campo, Material paleta)
        {
            var azar = new System.Random(escena.GetHashCodeEstable() + 7);
            var mosaico = new KitDeTerreno.Mosaico(80f);
            Vector3 Suelo(Vector2 p, float sobre) => new Vector3(p.x, campo.En(p.x, p.y) + sobre, p.y);
            float mx = t.MitadX + 30f, mz = t.MitadZ + 30f;
            // monte y penas por fuera del limite
            int cuantos = Mathf.RoundToInt((mx * mz - t.MitadX * t.MitadZ) * 4f / (t.Bosque ? 52f : 80f));
            for (int i = 0, puestos = 0; i < cuantos * 6 && puestos < cuantos; i++)
            {
                var p = V(Rango(azar, -mx, mx), Rango(azar, -mz, mz));
                float f = Fuera(p, t);
                if (f < 3f || (t.Rio && DistanciaAlRio(p) < 2f)) continue;
                puestos++;
                if (azar.Next(9) == 0)
                    mosaico.En(p.x, p.y).Bulto(Suelo(p, 0.2f), new Vector3(Rango(azar, 1.2f, 2.8f), Rango(azar, 0.8f, 2f), Rango(azar, 1.2f, 2.6f)), azar, 0.28f, Tinta.Roca,
                        Quaternion.Euler(0f, Rango(azar, 0f, 360f), 0f));
                else Arbol(mosaico, Suelo(p, -0.25f), Rango(azar, 0.8f, 1.4f), azar.Next(10) < (t.Bosque ? 5 : 2), azar);
            }
            // dentro del mapa: matas y piedritas en grupos (bajas, sin colision), mas densas al pie de la cobertura
            var coberturas = Todos<ObstacleMarker>(s).Select(o => Plano(o.transform.position)).ToList();
            var fijos = Todos<Collider>(s).Where(c => !c.isTrigger && !(c is TerrainCollider) && c.name != "Ground" && c.GetComponentInParent<Soldier>() == null).Select(c => c.bounds).ToList();
            bool Tapado(Vector2 p) => fijos.Any(b => Mathf.Abs(p.x - b.center.x) < b.extents.x + 0.2f && Mathf.Abs(p.y - b.center.z) < b.extents.z + 0.2f);
            void Mata(Vector2 c, int n, float radio)
            {
                for (int k = 0; k < n; k++)
                {
                    var p = c + V(Rango(azar, -radio, radio), Rango(azar, -radio, radio));
                    if (Mathf.Abs(p.x) > t.MitadX - 2f || Mathf.Abs(p.y) > t.MitadZ - 2f || Tapado(p)) continue;
                    if (t.Rio && DistanciaAlRio(p) < 0.5f) continue;
                    if (t.Caminos.Any(x => x.curva.Distancia(p, 10f) < x.medio + 0.6f)) continue;
                    var m = mosaico.En(p.x, p.y);
                    var giro = Quaternion.Euler(0f, Rango(azar, 0f, 360f), 0f);
                    int cual = azar.Next(t.Bosque ? 6 : 8);
                    if (cual < 3)
                        for (int h = 0; h < 4; h++)
                            m.Prisma(Suelo(p + V(Rango(azar, -0.35f, 0.35f), Rango(azar, -0.35f, 0.35f)), -0.05f), 0.11f, 0f, Rango(azar, 0.25f, 0.5f), 3, t.Bosque ? Tinta.Junco : Tinta.Paja);
                    else if (cual == 3 && t.Bosque) m.Bulto(Suelo(p, 0.12f), new Vector3(0.6f, 0.36f, 0.6f) * Rango(azar, 0.7f, 1.2f), azar, 0.3f, Tinta.Pino, giro);
                    else m.Bulto(Suelo(p, 0.03f), new Vector3(0.34f, 0.18f, 0.28f) * Rango(azar, 0.5f, 1.3f), azar, 0.3f, Tinta.Roca, giro);
                }
            }
            foreach (var c in coberturas) if (Hash(c, 21) < 0.75f) Mata(c, 6, 2.4f);
            int grupos = Mathf.RoundToInt(t.MitadX * t.MitadZ * 4f / 130f);
            for (int i = 0; i < grupos; i++) Mata(V(Rango(azar, -t.MitadX, t.MitadX), Rango(azar, -t.MitadZ, t.MitadZ)), azar.Next(3, 9), 2f);
            var visual = new GameObject("Vegetacion").transform;
            visual.SetParent(raiz, false);
            mosaico.Instalar(visual, "Vegetacion", paleta, DirArte + "/Mallas_Vegetacion_" + escena + ".asset");
        }

        // Las terrazas de N5: faldon de roca irregular (solo dibujo) y la cima pintada como el suelo.
        static void Terrazas(Scene s, Transform raiz, Tema t, string escena, Material paleta)
        {
            var terrazas = Todos<Transform>(s).Where(x => x.name.StartsWith("Terraza_") && x.GetComponent<MeshRenderer>() != null).ToList();
            if (terrazas.Count == 0) return;
            var rampas = Todos<SP.Operacion.RampaCaminable>(s);
            var mosaico = new KitDeTerreno.Mosaico(80f);
            var azar = new System.Random(55);
            var pasto = Plano2(DirArte + "/M_Cima_" + escena + ".mat", (t.Capas[0] + t.Capas[2]) * 0.5f);
            var piedra = Plano2(DirArte + "/M_Talud_" + escena + ".mat", t.Capas[6]);
            foreach (var x in terrazas)
            {
                x.GetComponent<MeshRenderer>().sharedMaterial = piedra;
                var c = x.position; var e = x.localScale * 0.5f;
                float y0 = c.y - e.y, y1 = c.y + e.y;
                var tapa = GameObject.CreatePrimitive(PrimitiveType.Cube);
                tapa.name = "Cima_" + x.name;
                UnityEngine.Object.DestroyImmediate(tapa.GetComponent<Collider>());
                tapa.transform.SetParent(raiz, false);
                tapa.transform.position = new Vector3(c.x, y1 - 0.02f, c.z);
                tapa.transform.localScale = new Vector3(e.x * 2f - 0.1f, 0.07f, e.z * 2f - 0.1f);
                tapa.GetComponent<MeshRenderer>().sharedMaterial = pasto;
                var esquinas = new[] { new Vector3(-e.x, 0, -e.z), new Vector3(e.x, 0, -e.z), new Vector3(e.x, 0, e.z), new Vector3(-e.x, 0, e.z) };
                for (int i = 0; i < 4; i++)
                {
                    Vector3 a = esquinas[i], b = esquinas[(i + 1) % 4];
                    float largo = Vector3.Distance(a, b);
                    var cara = Quaternion.LookRotation(Vector3.Cross((b - a).normalized, Vector3.up));   // x local = a lo largo de la cara
                    for (float d = 0f; d < largo; d += Rango(azar, 1.1f, 1.7f))
                    {
                        var p = new Vector3(c.x, 0f, c.z) + Vector3.Lerp(a, b, d / largo);
                        if (rampas.Any(r => new Llano { a = Plano(r.abajo), b = Plano(r.arriba), r = r.anchoMedio + 1.6f }.Distancia(Plano(p)) < 0f)) continue;
                        for (int k = 0; k < 2; k++)
                            mosaico.En(p.x, p.z).Bulto(new Vector3(p.x, y0 + Rango(azar, 0.1f, 0.9f) + k * Rango(azar, 0.9f, 1.3f), p.z),
                                new Vector3(Rango(azar, 1f, 1.7f), Rango(azar, 0.7f, 1.2f), Rango(azar, 0.3f, 0.6f)), azar, 0.3f,
                                azar.Next(6) == 0 ? Tinta.RocaClara : Tinta.Roca, cara * Quaternion.Euler(Rango(azar, -8f, 8f), Rango(azar, -10f, 10f), Rango(azar, -25f, 25f)));
                        if (azar.Next(4) == 0) mosaico.En(p.x, p.z).Bulto(new Vector3(p.x, y1 - 0.1f, p.z), new Vector3(0.8f, 0.28f, 0.6f), azar, 0.3f, Tinta.Pino, cara);
                    }
                }
            }
            var go = new GameObject("Taludes").transform;
            go.SetParent(raiz, false);
            mosaico.Instalar(go, "Talud", paleta, DirArte + "/Mallas_Taludes_" + escena + ".asset");
        }

        static Material Plano2(string ruta, Color c)
        {
            var m = AssetDatabase.LoadAssetAtPath<Material>(ruta);
            if (m == null) { m = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(m, ruta); }
            m.SetColor("_BaseColor", c);
            m.SetFloat("_Smoothness", 0.03f);
            EditorUtility.SetDirty(m);
            return m;
        }

        // Fotos de planta y de los puntos propios de cada nivel:
        //   XVFB=1 ... -quit -executeMethod SP.EditorTools.SuavizadoDeNivel.CapturarDesdeCli -salida <carpeta>
        public static void CapturarDesdeCli()
        {
            var args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, "-salida");
            string salida = i >= 0 ? args[i + 1] : "Logs/relieve";
            foreach (var escena in NivelesNuevosBuilder.Escenas)
            {
                var s = EditorSceneManager.OpenScene(KitDePlano.Dir + escena + ".unity", OpenSceneMode.Single);
                for (int k = 0; k < 2; k++) LuzLegible.Aplicar(s);
                var t = TemaDe(escena);
                void Foto(string nombre, Vector3 desde, Vector3 hacia) => KitDeTerreno.Foto($"{salida}/{escena}_{nombre}.png", desde, hacia, 55f, 960, 540);
                Foto("aerea", new Vector3(t.MitadX * 0.9f, t.MitadZ * 1.1f, -t.MitadZ * 1.5f), new Vector3(0f, 0f, -t.MitadZ * 0.05f));
                if (escena == "SC_Nivel3") Foto("rio", new Vector3(20f, 14f, -8f), new Vector3(-6f, 0f, 30f));
                if (escena == "SC_Nivel4") Foto("patio", new Vector3(-6f, 20f, -48f), new Vector3(0f, 0f, 5f));
                if (escena == "SC_Nivel5") Foto("colina", new Vector3(34f, 22f, -34f), new Vector3(-4f, 3f, 32f));
                if (escena == "SC_Dominio") Foto("flanco", new Vector3(-36f, 9f, -52f), new Vector3(-30f, 0f, -10f));
            }
        }

        public static string Modelar(string escena)
        {
            var t = TemaDe(escena);
            if (t == null) return "";
            var s = SceneManager.GetActiveScene();
            var nivel = RaizDelNivel(s);
            Physics.SyncTransforms();
            var paleta = KitDeTerreno.MaterialDePaleta(DirArte);
            var raiz = new GameObject(Raiz).transform;

            var suelo = s.GetRootGameObjects().First(g => g.name == "Ground");
            var campo = ArmarAlturas(t, Llanos(s, nivel, t, escena));
            var terreno = Terreno(escena, t, campo);
            terreno.transform.SetParent(raiz, true);

            // El piso plano deja de verse y de chocar: el piso es el terreno. El objeto queda (guarda el NavMesh y el tamano del mapa).
            suelo.GetComponent<MeshRenderer>().enabled = false;
            UnityEngine.Object.DestroyImmediate(suelo.GetComponent<Collider>());

            // Lo que era plano y recto: barro y calzadas ahora van pintados.
            foreach (var h in nivel.Cast<Transform>())
                if ((h.name.StartsWith("Barro_") || h.name.StartsWith("Camino_")) && h.TryGetComponent<MeshRenderer>(out var mr)) mr.enabled = false;

            foreach (var go in s.GetRootGameObjects())
                if (go.name == VestidorDeNivel.NombreRaiz)
                {
                    foreach (var n in new[] { "Delantal", "Borde" })
                    {
                        var h = go.transform.Find(n);
                        if (h != null) UnityEngine.Object.DestroyImmediate(h.gameObject);
                    }
                    foreach (var n in new[] { "Luces", "Detalle" })
                    {
                        var g = go.transform.Find(n);
                        if (g == null) continue;
                        foreach (var h in g.Cast<Transform>().ToList())
                        {
                            float y = campo.En(h.position.x, h.position.z);
                            if (n == "Detalle" && y < -0.3f) { UnityEngine.Object.DestroyImmediate(h.gameObject); continue; }
                            if (y < -0.3f)   // farol en el rio: queda la luz, sin poste
                            {
                                foreach (var x in h.Cast<Transform>().ToList()) if (x.GetComponent<Light>() == null) UnityEngine.Object.DestroyImmediate(x.gameObject);
                                continue;
                            }
                            h.position += Vector3.up * y;
                        }
                    }
                }

            // Borde de roca en el minimapa.
            int capa = LayerMask.NameToLayer("Minimap");
            var matMapa = Plano2(DirArte + "/M_Mapa_Roca.mat", new Color(0.3f, 0.32f, 0.35f));
            matMapa.shader = Shader.Find("Universal Render Pipeline/Unlit");
            var mapa = new GameObject("MapaDelBorde").transform;
            mapa.SetParent(raiz, false);
            foreach (var h in nivel.GetComponentsInChildren<BoxCollider>(true).Where(c => c.name.StartsWith("Ladera_Roca")))
            {
                var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
                q.name = "Huella";
                UnityEngine.Object.DestroyImmediate(q.GetComponent<Collider>());
                q.transform.SetParent(mapa, false);
                q.transform.SetPositionAndRotation(new Vector3(h.transform.position.x, 1f, h.transform.position.z), Quaternion.Euler(90f, h.transform.eulerAngles.y, 0f));
                q.transform.localScale = new Vector3(h.transform.localScale.x, h.transform.localScale.z + 0.6f, 1f);
                q.layer = capa < 0 ? 8 : capa;
                var r = q.GetComponent<MeshRenderer>();
                r.sharedMaterial = matMapa;
                r.shadowCastingMode = ShadowCastingMode.Off;
                r.receiveShadows = false;
            }

            Terrazas(s, raiz, t, escena, paleta);
            Vegetacion(s, raiz, t, escena, campo, paleta);

            var datos = terreno.gameObject.AddComponent<SueloDeTerreno>();
            datos.terreno = terreno;
            datos.mitadJugable = t.MitadX;
            datos.mitadJugableZ = t.MitadZ;
            datos.nivelDelAgua = t.Rio ? NivelDelAgua : -100f;
            if (t.Rio)
            {
                datos.puentes = new[] { new SueloDeTerreno.Puente { centro = CentroDePuente, eje = Vector2.up, largo = LargoDePuente, ancho = AnchoDePuente } };
                var agua = GameObject.CreatePrimitive(PrimitiveType.Quad);
                agua.name = "Agua";
                UnityEngine.Object.DestroyImmediate(agua.GetComponent<Collider>());
                agua.transform.SetParent(raiz, false);
                agua.transform.SetPositionAndRotation(new Vector3(0f, NivelDelAgua, 24f), Quaternion.Euler(90f, 0f, 0f));
                agua.transform.localScale = new Vector3(t.MitadX * 2f + 56f, 48f, 1f);
                var mat = Plano2(DirArte + "/M_Agua.mat", new Color(0.13f, 0.36f, 0.48f));
                mat.SetFloat("_Smoothness", 0.7f);
                agua.GetComponent<MeshRenderer>().sharedMaterial = mat;
                agua.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
                float tope = NivelDelAgua - SueloDeTerreno.VadoMaximo;
                KitDeTerreno.VolumenNoCaminable(raiz, "Agua_NoCaminable", new Vector3(0f, (tope - 8f) * 0.5f, 24f), new Vector3(campo.Lado, tope + 8f, 60f));
            }
            // fuera del limite no hay NavMesh
            float ex = campo.Lado * 0.5f - t.MitadX, ez = campo.Lado * 0.5f - t.MitadZ;
            foreach (float l in new[] { -1f, 1f })
            {
                KitDeTerreno.VolumenNoCaminable(raiz, "Fuera_X", new Vector3(l * (t.MitadX + ex * 0.5f), 10f, 0f), new Vector3(ex, 40f, campo.Lado));
                KitDeTerreno.VolumenNoCaminable(raiz, "Fuera_Z", new Vector3(0f, 10f, l * (t.MitadZ + ez * 0.5f)), new Vector3(campo.Lado, 40f, ez));
            }

            // La niebla tapa todo a partir de 280 m (LuzLegible.FinDeNiebla): dibujar mas lejos no se ve.
            foreach (var cam in Todos<Camera>(s)) if (cam.targetTexture == null) cam.farClipPlane = AjusteDeRendimiento.PlanoLejano;

            Physics.SyncTransforms();
            var superficie = suelo.GetComponent<NavMeshSurface>();
            superficie.BuildNavMesh();
            NavService.Invalidate(); ActorRegistry.Invalidate();
            EditorUtility.SetDirty(datos);
            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(s);
            EditorSceneManager.SaveScene(s);
            return $"Relieve: terreno {campo.Lado:0} m.";
        }
    }
}
