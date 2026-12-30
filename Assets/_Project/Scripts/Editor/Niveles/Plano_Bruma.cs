using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using Unity.AI.Navigation;
using SP.Combat;
using SP.Core;
using SP.Dominio;
using SP.Presentation;
using Curva = SP.EditorTools.KitDeTerreno.Curva;
using Tinta = SP.EditorTools.KitDeTerreno.Tinta;

namespace SP.EditorTools
{
    // DOMINIO en CIUDADELA BRUMA: recorte de 400x400 m jugables del mapa 08 de Mapas_RTS (celdas 90..190 x 214..314) sobre Unity
    // Terrain. De los datos salen el relieve, las casas, los campos y los arboles; el rio, los caminos, las banderas y los cuarteles
    // son curvas propias, simetricas por giro de 180 grados, para que la partida sea pareja. Reproducible (semilla fija). CLI:
    //   -batchmode -quit -executeMethod SP.EditorTools.Plano_Bruma.GenerarDesdeCli          (requiere git lfs pull de Mapas_RTS)
    //   XVFB=1 ... -quit -executeMethod SP.EditorTools.Plano_Bruma.CapturarDesdeCli -salida <carpeta>
    public static class Plano_Bruma
    {
        public const string Escena = "SC_DominioBruma";
        public const float MitadJugable = 200f, LadoDelTerreno = 480f, NivelDelAgua = -0.7f, AlturaDePuente = 0.5f;
        const float BaseY = -5f, AltoTotal = 30f, MedioCamino = 4.5f, RadioDeIsla = 19f;
        const int CeldaX = 140, CeldaY = 264;   // celda del mapa 08 que queda en el origen
        const string DirDatos = "Mapas_RTS/datos/08";
        public const string DirArte = "Assets/_Project/Art/Bruma";

        static Vector2 V(float x, float z) => new Vector2(x, z);

        // Orden de ReglasDeDominio: A (lado aliado), B (oeste), C (centro, en la isla), D (este), E (lado rival).
        public static readonly Vector2[] Banderas = { V(70, -70), V(-125, -30), V(0, 0), V(125, 30), V(-70, 70) };
        static readonly string[] NombresDeBandera = { "MOLINO", "GRANJA", "PLAZA", "ATALAYA", "CAPILLA" };
        public static readonly Vector2 CuartelAliado = V(140, -140), CuartelRival = V(-140, 140);

        // ---------------------------------------------------------------- geometria de partida
        static Curva rio;
        static List<Curva> caminos;
        static List<(Vector2 centro, Vector2 eje, float largo)> puentes;
        static System.Random azar;

        static void ArmarGeometria()
        {
            azar = new System.Random(808);
            var mitad = new[] { V(40, 34), V(56, 72), V(84, 96), V(128, 108), V(176, 124), V(250, 162) };
            var control = new List<Vector2>();
            for (int i = mitad.Length - 1; i >= 0; i--) control.Add(-mitad[i]);
            control.Add(Vector2.zero);
            control.AddRange(mitad);
            rio = new Curva(control);

            var medios = new[]
            {
                new[] { V(140, -140), V(113, -120), V(90, -93), V(70, -70), V(46, -52), V(27, -28), V(12, -12), V(0, 0) },
                new[] { V(140, -140), V(163, -100), V(153, -30), V(125, 30), V(103, 54), V(83, 70), V(70, 85), V(57, 100), V(36, 112), V(-8, 109), V(-45, 93), V(-70, 70) },
                new[] { V(70, -70), V(102, -48), V(122, -10), V(125, 30) },
            };
            caminos = new List<Curva>();
            foreach (var m in medios)
            {
                caminos.Add(new Curva(m));
                caminos.Add(new Curva(m.Select(p => -p).ToArray()));
            }

            var eje = V(1, -1).normalized;                       // puentes de la isla, sobre el eje entre cuarteles
            var normal = V(rio.Tangente(Cruce()).y, -rio.Tangente(Cruce()).x);
            var flanco = rio.En(Cruce());
            puentes = new List<(Vector2, Vector2, float)>
            {
                (eje * 24.5f, eje, 25f), (-eje * 24.5f, -eje, 25f),
                (flanco, normal, 36f), (-flanco, -normal, 36f)
            };
        }

        static float Cruce() { rio.Distancia(V(70, 85), out float s); return s; }

        // Semiancho del agua a una distancia r del centro: se abre alrededor de la isla.
        static float SemiAncho(Vector2 p) => 11f + 20f * Mathf.Exp(-(p.sqrMagnitude) / (34f * 34f));

        // Distancia con signo al agua (negativa = adentro del cauce). La isla central queda fuera del agua.
        public static float DistanciaAlAgua(Vector2 p, out bool isla)
        {
            float d = rio.Distancia(p, 80f) - SemiAncho(p);
            float enIsla = RadioDeIsla - p.magnitude;
            isla = enIsla > d;
            return Mathf.Max(d, enIsla);
        }
        static float DistanciaAlAgua(Vector2 p) => DistanciaAlAgua(p, out _);

        static float DistanciaACamino(Vector2 p)
        {
            float d = float.PositiveInfinity;
            foreach (var c in caminos) d = Mathf.Min(d, c.Distancia(p, 30f));
            return d;
        }

        static float DistanciaAPuente(Vector2 p)
        {
            float mejor = float.PositiveInfinity;
            foreach (var q in puentes)
            {
                var d = p - q.centro;
                float u = Mathf.Max(0f, Mathf.Abs(Vector2.Dot(d, q.eje)) - q.largo * 0.5f);
                float v = Mathf.Max(0f, Mathf.Abs(d.x * q.eje.y - d.y * q.eje.x) - 5f);
                mejor = Mathf.Min(mejor, Mathf.Sqrt(u * u + v * v));
            }
            return mejor;
        }

        // ---------------------------------------------------------------- datos del mapa 08
        [Serializable] class Objeto { public string tipo; public int x, y, w, d; public float alto_m; }
        [Serializable] class Mapa { public Objeto[] objetos; }

        static Color32[] Leer(string archivo)
        {
            string ruta = Path.Combine(Application.dataPath, "..", DirDatos, archivo);
            var t = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            if (!t.LoadImage(File.ReadAllBytes(ruta)) || t.width != 512) throw new InvalidOperationException(ruta + " no es un PNG de 512 (¿falta git lfs pull?)");
            var px = t.GetPixels32();
            UnityEngine.Object.DestroyImmediate(t);
            return px;
        }

        static Vector2 DeCelda(float cx, float cy) => new Vector2((cx - CeldaX) * 4f, (CeldaY - cy) * 4f);
        static int IndiceDeCelda(int cx, int cy) => (511 - cy) * 512 + cx;

        static KitDeTerreno.Campo ArmarAlturas()
        {
            var alturas = Leer("alturas.png");
            var campo = new KitDeTerreno.Campo(LadoDelTerreno, 513);
            campo.Modificar((p, _) =>
            {
                float fx = Mathf.Clamp(CeldaX + p.x / 4f, 0f, 510f), fy = Mathf.Clamp(CeldaY - p.y / 4f, 0f, 510f);
                int x = (int)fx, y = (int)fy;
                float g = Mathf.Lerp(Mathf.Lerp(alturas[IndiceDeCelda(x, y)].r, alturas[IndiceDeCelda(x + 1, y)].r, fx - x),
                    Mathf.Lerp(alturas[IndiceDeCelda(x, y + 1)].r, alturas[IndiceDeCelda(x + 1, y + 1)].r, fx - x), fy - y);
                return 2.2f + (g - 80f) * 0.085f;
            });
            campo.Suavizar(9f, 3);
            campo.Modificar((p, h) =>
            {
                h += (Mathf.PerlinNoise(p.x * 0.022f + 31f, p.y * 0.022f + 7f) - 0.5f) * 2.2f;
                h = Mathf.Clamp(h, 0.45f, 8.5f);
                // lomas fuera del area jugable: cierran el horizonte
                float borde = Mathf.Max(Mathf.Abs(p.x), Mathf.Abs(p.y));
                return h + KitDeTerreno.Suave((borde - 198f) / 36f) * (6f + 5f * Mathf.PerlinNoise(p.x * 0.03f, p.y * 0.03f));
            });

            // caminos: perfil parejo y, sobre los puentes, a la altura del tablero
            float? EnPuente(Vector2 p) => DistanciaAPuente(p) < 7f || DistanciaAlAgua(p) < 5f ? AlturaDePuente : (float?)null;
            var perfiles = caminos.Select(c => campo.Perfil(c, 10f, 0.11f, EnPuente)).ToList();
            for (int i = 0; i < caminos.Count; i++) campo.Nivelar(caminos[i], perfiles[i], MedioCamino + 1f, 9f);
            for (int i = 0; i < Banderas.Length; i++) campo.Aplanar(Banderas[i], 13f, 12f, i == ReglasDeDominio.BanderaC ? AlturaDePuente : Mathf.Max(0.6f, campo.En(Banderas[i].x, Banderas[i].y)));
            foreach (var q in new[] { CuartelAliado, CuartelRival }) campo.Aplanar(q, 36f, 16f, Mathf.Max(0.8f, campo.En(q.x, q.y)));

            // cauce y orillas: la playa queda a 0,35 (0,5 el tablero) y el fondo a -2,6
            campo.Modificar((p, h) =>
            {
                float d = DistanciaAlAgua(p, out bool isla);
                if (d >= 0f) return Mathf.Lerp(0.38f, h, KitDeTerreno.Suave(d / (isla ? 5f : 13f)));
                return Mathf.Lerp(0.38f, -2.6f, KitDeTerreno.Suave(-d / 5.5f));
            });
            return campo;
        }

        // ---------------------------------------------------------------- ocupacion
        static readonly List<(Vector2 p, float r)> ocupado = new List<(Vector2, float)>();

        static bool Libre(Vector2 p, float r, float deCamino = 2f, float deAgua = 3f, float hueco = 4.4f)
        {
            if (Mathf.Abs(p.x) > MitadJugable - r - 1f || Mathf.Abs(p.y) > MitadJugable - r - 1f) return false;
            foreach (var b in Banderas) if (Vector2.Distance(p, b) < 14f + r) return false;
            if (Vector2.Distance(p, CuartelAliado) < 38f + r || Vector2.Distance(p, CuartelRival) < 38f + r) return false;
            if (DistanciaAlAgua(p) < r + deAgua || DistanciaAPuente(p) < r + 6f) return false;
            if (DistanciaACamino(p) < MedioCamino + r + deCamino) return false;
            foreach (var o in ocupado) if (Vector2.Distance(p, o.p) < o.r + r + hueco) return false;
            return true;
        }

        static float Azar(float a, float b) => a + (float)azar.NextDouble() * (b - a);

        // ---------------------------------------------------------------- piezas
        static KitDeTerreno.Campo alturas;
        static KitDeTerreno.Mosaico mosaico;
        static Transform colisiones;
        static float Suelo(float x, float z) => alturas.En(x, z);
        static Vector3 AlSuelo(Vector2 p, float sobre = 0f) => new Vector3(p.x, Suelo(p.x, p.y) + sobre, p.y);

        static void Casa(Vector2 p, float yaw, float w, float d, bool dosPisos)
        {
            var giro = Quaternion.Euler(0f, yaw, 0f);
            float piso = float.MaxValue;
            foreach (float a in new[] { -0.5f, 0.5f })
                foreach (float b in new[] { -0.5f, 0.5f })
                {
                    var e = giro * new Vector3(a * w, 0f, b * d);
                    piso = Mathf.Min(piso, Suelo(p.x + e.x, p.y + e.z));
                }
            float alto = dosPisos ? 5.6f : 3.1f;
            var baseC = new Vector3(p.x, piso - 0.1f, p.y);
            var m = mosaico.En(p.x, p.y);
            var pared = (Tinta)azar.Next(0, 4);
            var techo = (Tinta)((int)Tinta.Techo1 + azar.Next(0, 3));
            m.Caja(baseC + Vector3.up * (alto * 0.5f), new Vector3(w, alto, d), giro, pared);
            m.Caja(baseC + Vector3.up * 0.3f, new Vector3(w + 0.16f, 0.6f, d + 0.16f), giro, Tinta.Piedra);
            float cumbrera = Mathf.Min(w, d) * Azar(0.34f, 0.46f);
            m.Techo(baseC + Vector3.up * alto, w + 0.7f, d + 0.8f, cumbrera, giro, techo, pared);
            if (azar.Next(3) > 0) m.Caja(baseC + giro * new Vector3(w * 0.28f, alto + cumbrera * 0.75f, -d * 0.14f), new Vector3(0.55f, 1.2f, 0.55f), giro, Tinta.Roca);
            // puerta y ventanas (la puerta mira a +Z local: la calle)
            foreach (float lado in new[] { 1f, -1f })
            {
                if (lado > 0f) m.Caja(baseC + giro * new Vector3(Azar(-0.2f, 0.2f) * w, 1.1f, lado * (d * 0.5f + 0.03f)), new Vector3(1.1f, 2.2f, 0.08f), giro, Tinta.Puerta);
                for (int piso_ = 0; piso_ < (dosPisos ? 2 : 1); piso_++)
                    foreach (float x in new[] { -0.32f, 0.32f })
                        m.Caja(baseC + giro * new Vector3(x * w, 1.6f + piso_ * 2.5f, lado * (d * 0.5f + 0.02f)), new Vector3(0.9f, 1f, 0.07f), giro, Tinta.Vidrio);
            }
            KitDeTerreno.Solido(colisiones, "Casa", baseC + Vector3.up * (alto * 0.5f + 0.2f), new Vector3(w, alto + 0.4f, d), giro);
            ocupado.Add((p, Mathf.Sqrt(w * w + d * d) * 0.5f));
        }

        static void Arbol(Vector2 p, float escala, bool conColision)
        {
            var m = mosaico.En(p.x, p.y);
            var pie = AlSuelo(p, -0.2f);
            var giro = Quaternion.Euler(0f, Azar(0f, 360f), 0f);
            if (azar.Next(10) < 4)
            {
                m.Prisma(pie, 0.22f * escala, 0.16f * escala, 1.4f * escala, 5, Tinta.Tronco);
                for (int i = 0; i < 3; i++)
                    m.Prisma(pie + Vector3.up * (1.1f + i * 1.25f) * escala, (2.1f - i * 0.5f) * escala, 0f, 2.2f * escala, 7, Tinta.Pino);
            }
            else
            {
                m.Prisma(pie, 0.3f * escala, 0.18f * escala, 2.6f * escala, 5, Tinta.Tronco);
                int r = azar.Next(12);
                var hoja = r < 6 ? Tinta.Hoja1 : r < 10 ? Tinta.Hoja2 : Tinta.Hoja3;
                m.Bulto(pie + Vector3.up * 3.5f * escala, new Vector3(2f, 1.7f, 2f) * escala, azar, 0.22f, hoja, giro);
                m.Bulto(pie + giro * new Vector3(0.9f, 4.4f, 0.3f) * escala, new Vector3(1.3f, 1.2f, 1.3f) * escala, azar, 0.22f, hoja, giro);
            }
            if (!conColision) return;
            KitDeTerreno.Solido(colisiones, "Tronco", pie + Vector3.up * (1.3f * escala), new Vector3(0.55f * escala, 2.6f * escala, 0.55f * escala), giro);
            ocupado.Add((p, 0.4f));
        }

        static void Arbusto(Vector2 p, float escala, Tinta t)
            => mosaico.En(p.x, p.y).Bulto(AlSuelo(p, 0.2f * escala), new Vector3(0.9f, 0.55f, 0.9f) * escala, azar, 0.3f, t, Quaternion.Euler(0f, Azar(0f, 360f), 0f));

        static void Roca(Vector2 p, float escala, bool conColision)
        {
            var giro = Quaternion.Euler(Azar(-12f, 12f), Azar(0f, 360f), Azar(-12f, 12f));
            var radios = new Vector3(Azar(0.9f, 1.4f), Azar(0.6f, 1f), Azar(0.8f, 1.2f)) * escala;
            mosaico.En(p.x, p.y).Bulto(AlSuelo(p, radios.y * 0.3f), radios, azar, 0.28f, azar.Next(2) == 0 ? Tinta.Roca : Tinta.RocaClara, giro);
            if (!conColision) return;
            KitDeTerreno.Solido(colisiones, "Roca", AlSuelo(p, radios.y * 0.5f), new Vector3(radios.x * 1.4f, radios.y * 1.4f, radios.z * 1.4f), Quaternion.Euler(0f, giro.eulerAngles.y, 0f));
            ocupado.Add((p, Mathf.Max(radios.x, radios.z) * 0.8f));
        }

        // ---------------------------------------------------------------- decorado
        static readonly List<(Vector2 centro, float radio, float fase)> campos = new List<(Vector2, float, float)>();

        static float RadioDeCampo((Vector2 centro, float radio, float fase) c, float ang)
            => c.radio * (1f + 0.16f * Mathf.Sin(ang * 2f + c.fase) + 0.09f * Mathf.Sin(ang * 3f - c.fase * 2f));

        static bool EnCampo(Vector2 p, out float borde)
        {
            foreach (var c in campos)
            {
                var d = p - c.centro;
                borde = RadioDeCampo(c, Mathf.Atan2(d.y, d.x)) - d.magnitude;
                if (borde > -2f) return true;
            }
            borde = -99f;
            return false;
        }

        // Los campos salen de las manchas de cultivo del mapa 08 (superficie 3-5), con contorno curvo.
        static void Campos()
        {
            campos.Clear();
            var sup = Leer("superficie.png");
            var visto = new HashSet<int>();
            var manchas = new List<(Vector2 centro, int n)>();
            for (int cy = 214; cy < 314; cy++)
                for (int cx = 90; cx < 190; cx++)
                {
                    int s0 = sup[IndiceDeCelda(cx, cy)].r;
                    if (s0 < 3 || s0 > 5 || !visto.Add(cy * 512 + cx)) continue;
                    var pila = new Stack<Vector2Int>(); pila.Push(new Vector2Int(cx, cy));
                    var suma = Vector2.zero; int n = 0;
                    while (pila.Count > 0)
                    {
                        var c = pila.Pop(); suma += DeCelda(c.x, c.y); n++;
                        foreach (var v in new[] { Vector2Int.left, Vector2Int.right, Vector2Int.up, Vector2Int.down })
                        {
                            var q = c + v;
                            if (q.x < 90 || q.x >= 190 || q.y < 214 || q.y >= 314) continue;
                            if (sup[IndiceDeCelda(q.x, q.y)].r == s0 && visto.Add(q.y * 512 + q.x)) pila.Push(q);
                        }
                    }
                    if (n >= 25) manchas.Add((suma / n, n));
                }
            var candidatos = manchas.OrderByDescending(m => m.n).Select(m => (m.centro, radio: Mathf.Clamp(Mathf.Sqrt(m.n / Mathf.PI) * 4f, 11f, 19f))).ToList();
            candidatos.AddRange(new[] { (V(120, -65), 14f), (V(-118, 68), 14f), (V(30, -110), 17f), (V(-30, 150), 17f), (V(165, 65), 15f), (V(-165, -60), 15f), (V(-60, -150), 18f), (V(60, 160), 18f) });
            foreach (var (centro, radio) in candidatos)
            {
                if (campos.Count >= 9) break;
                if (!Libre(centro, radio * 1.2f, 1f, 2f, 2f) || campos.Any(c => Vector2.Distance(c.centro, centro) < c.radio + radio + 12f)) continue;
                campos.Add((centro, radio, Azar(0f, 6f)));
            }
        }

        static void CercosDeCampos()
        {
            foreach (var c in campos)
            {
                var control = new List<Vector2>();
                for (int i = 0; i < 10; i++)
                {
                    float a = i * Mathf.PI * 2f / 10f;
                    control.Add(c.centro + V(Mathf.Cos(a), Mathf.Sin(a)) * RadioDeCampo(c, a));
                }
                var curva = new Curva(control, 1f, true);
                float g = Azar(0f, curva.Largo);
                var huecos = new[] { V(g, 9f), V(Mathf.Repeat(g + curva.Largo * 0.5f, curva.Largo), 9f) };
                KitDeTerreno.Cerco(curva, huecos, Suelo, mosaico, colisiones);
                // surcos y fardos
                for (float z = -c.radio; z <= c.radio; z += 2.6f)
                    for (float x = -c.radio; x <= c.radio; x += 1.7f)
                    {
                        var p = c.centro + V(x + Mathf.Sin(z * 0.2f) * 1.5f, z);
                        if (Vector2.Distance(p, c.centro) > c.radio * 0.74f) continue;
                        mosaico.En(p.x, p.y).Prisma(AlSuelo(p, -0.05f), 0.32f, 0f, Azar(0.35f, 0.6f), 4, c.fase > 3f ? Tinta.Paja : Tinta.Junco);
                    }
                ocupado.Add((c.centro, c.radio * 1.05f));
            }
        }

        static void Pueblo()
        {
            var lector = JsonUtility.FromJson<Mapa>(File.ReadAllText(Path.Combine(Application.dataPath, "..", DirDatos, "mapa.json")));
            int casas = 0;
            // 1) casas en hilera a los dos lados de los caminos, en los tramos de pueblo
            var barrios = new[] { V(108, -55), V(-108, 55), V(62, -88), V(-62, 88), V(150, -5), V(-150, 5), V(20, 115), V(-20, -115) };
            foreach (var c in caminos)
                for (float s = 6f; s < c.Largo; s += 12.5f)
                    foreach (float lado in new[] { 1f, -1f })
                    {
                        var en = c.En(s);
                        if (!barrios.Any(b => Vector2.Distance(b, en) < 34f) || casas >= 70 || azar.Next(100) < 18) continue;
                        var t = c.Tangente(s);
                        var n = V(-t.y, t.x) * lado;
                        float w = Azar(5.5f, 8.5f), d = Azar(4.5f, 6.5f);
                        float r = Mathf.Sqrt(w * w + d * d) * 0.5f;
                        var p = en + n * (MedioCamino + d * 0.5f + Azar(3f, 5.5f));
                        if (!Libre(p, r, -1f, 3f, 3.5f) || DistanciaACamino(p) < MedioCamino + d * 0.5f + 2f || EnCampo(p, out _)) continue;
                        float yaw = Mathf.Atan2(-n.x, -n.y) * Mathf.Rad2Deg + Azar(-9f, 9f);
                        Casa(p, yaw, w, d, azar.Next(5) == 0);
                        casas++;
                    }
            // 2) las casas del mapa 08 que caen en lugar libre, mirando al camino mas cercano
            foreach (var o in lector.objetos)
            {
                if (!(o.tipo == "CASA" || o.tipo == "COMERCIO" || o.tipo == "CASA ABANDONADA") || casas >= 110) continue;
                var p = DeCelda(o.x + o.w * 0.5f, o.y + o.d * 0.5f) + V(Azar(-2.5f, 2.5f), Azar(-2.5f, 2.5f));
                float w = Mathf.Clamp(o.w * 2.8f * Azar(0.9f, 1.15f), 5f, 9f), d = Mathf.Clamp(o.d * 2.6f * Azar(0.9f, 1.15f), 4.5f, 7f);
                if (!Libre(p, Mathf.Sqrt(w * w + d * d) * 0.5f, 1.5f, 3f, 4f)) continue;
                var mira = p;
                float mejor = float.MaxValue;
                foreach (var c in caminos) { float dist = c.Distancia(p, out float s, 200f); if (dist < mejor) { mejor = dist; mira = c.En(s); } }
                var hacia = mira - p;
                Casa(p, Mathf.Atan2(hacia.x, hacia.y) * Mathf.Rad2Deg + Azar(-14f, 14f), w, d, o.alto_m > 6.5f);
                casas++;
            }
            // cercos curvos de jardin junto a algunas casas
            var propias = ocupado.Where(o => o.r > 3f && o.r < 6f).ToList();
            for (int i = 0; i < propias.Count; i += 4)
            {
                var (p, r) = propias[i];
                float a0 = Azar(0f, 6.28f);
                var control = new List<Vector2>();
                bool ok = true;
                for (int k = 0; k < 5; k++)
                {
                    var q = p + V(Mathf.Cos(a0 + k * 0.55f), Mathf.Sin(a0 + k * 0.55f)) * (r + 2.6f);
                    ok &= DistanciaACamino(q) > MedioCamino + 2f && DistanciaAlAgua(q) > 3f && !Banderas.Any(b => Vector2.Distance(q, b) < 14f)
                          && !ocupado.Any(o => o.p != p && Vector2.Distance(q, o.p) < o.r + 3f);
                    control.Add(q);
                }
                if (ok) KitDeTerreno.Cerco(new Curva(control, 1f), Array.Empty<Vector2>(), Suelo, mosaico, colisiones);
            }
            // arboles del mapa 08
            foreach (var o in lector.objetos)
            {
                if (o.tipo != "BOSQUE" && o.tipo != "ARBOL DE PLAZA") continue;
                var p = DeCelda(o.x + 0.5f, o.y + 0.5f) + V(Azar(-2f, 2f), Azar(-2f, 2f));
                if (Libre(p, 0.4f, 1.5f, 1.5f) && !EnCampo(p, out _)) Arbol(p, Azar(0.8f, 1.25f), true);
            }
        }

        static void Naturaleza()
        {
            // bosquecillos
            int arboles = 0;
            for (int intento = 0; intento < 900 && arboles < 230; intento++)
            {
                var c = V(Azar(-190f, 190f), Azar(-190f, 190f));
                if (!Libre(c, 2f, 3f, 2f) || EnCampo(c, out _)) continue;
                int n = azar.Next(3, 9);
                for (int i = 0; i < n * 3 && n > 0; i++)
                {
                    var p = c + V(Azar(-13f, 13f), Azar(-13f, 13f));
                    if (!Libre(p, 0.4f, 2f, 1.5f) || EnCampo(p, out _)) continue;
                    Arbol(p, Azar(0.75f, 1.35f), true); n--; arboles++;
                }
            }
            // monte del borde (fuera del area jugable: sin colisiones)
            for (int i = 0; i < 1700; i++)
            {
                var p = V(Azar(-236f, 236f), Azar(-236f, 236f));
                float borde = Mathf.Max(Mathf.Abs(p.x), Mathf.Abs(p.y));
                if (borde < 203f || DistanciaAlAgua(p) < 2f) continue;
                Arbol(p, Azar(0.9f, 1.6f), false);
            }
            // rocas en tierra
            int rocas = 0;
            for (int i = 0; i < 1500 && rocas < 45; i++)
            {
                var p = V(Azar(-190f, 190f), Azar(-190f, 190f));
                float e = Azar(0.7f, 1.8f);
                if (!Libre(p, e * 1.2f, 2.5f, 1f) || EnCampo(p, out _)) continue;
                Roca(p, e, true); rocas++;
            }
            // piedras en el agua y juncos en las orillas
            for (float s = 0f; s < rio.Largo; s += 2.4f)
                foreach (float lado in new[] { 1f, -1f })
                {
                    var t = rio.Tangente(s);
                    var n = V(-t.y, t.x) * lado;
                    var eje = rio.En(s);
                    var p = eje + n * (SemiAncho(eje) + Azar(-3f, 0.5f));
                    float d = DistanciaAlAgua(p);
                    if (DistanciaAPuente(p) < 4f || DistanciaACamino(p) < MedioCamino + 2f || Banderas.Any(b => Vector2.Distance(p, b) < 12f)) continue;
                    if (d < -2.6f) continue;
                    if (d < -1.8f) { if (azar.Next(4) == 0) Roca(p, Azar(0.4f, 1.1f), false); }
                    else if (azar.Next(3) == 0)
                        for (int k = 0; k < 4; k++)
                        {
                            var q = p + V(Azar(-1f, 1f), Azar(-1f, 1f));
                            mosaico.En(q.x, q.y).Prisma(AlSuelo(q, -0.1f), 0.12f, 0f, Azar(0.7f, 1.4f), 3, Tinta.Junco);
                        }
                }
            // matas y flores
            for (int i = 0; i < 900; i++)
            {
                var p = V(Azar(-196f, 196f), Azar(-196f, 196f));
                if (DistanciaAlAgua(p) < 2f || DistanciaACamino(p) < MedioCamino + 1.5f || EnCampo(p, out _)) continue;
                if (Banderas.Any(b => Vector2.Distance(p, b) < 8f)) continue;
                if (i % 6 == 0) for (int k = 0; k < 5; k++) Arbusto(p + V(Azar(-2f, 2f), Azar(-2f, 2f)), 0.22f, k % 2 == 0 ? Tinta.Flor : Tinta.Paja);
                else Arbusto(p, Azar(0.4f, 1f), i % 3 == 0 ? Tinta.Hoja2 : Tinta.Hoja1);
            }
        }

        // ---------------------------------------------------------------- banderas y cuarteles
        static void Sacos(Vector2 centro, float radio, float desde, float hasta, Material mat)
        {
            int n = Mathf.Max(1, Mathf.RoundToInt(radio * (hasta - desde) * Mathf.Deg2Rad / 1.9f));
            for (int i = 0; i < n; i++)
            {
                float a = Mathf.Lerp(desde, hasta, (i + 0.5f) / n) * Mathf.Deg2Rad;
                var p = centro + V(Mathf.Cos(a), Mathf.Sin(a)) * radio;
                if (DistanciaACamino(p) < MedioCamino + 1f || DistanciaAlAgua(p) < 2f) continue;
                var c = KitDePlano.Cubo("Cobertura", "Cobertura", p.x, p.y, 1.95f, 1.15f, 0.8f, Suelo(p.x, p.y) - 0.12f, true, 300, 90f - a * Mathf.Rad2Deg);
                c.GetComponent<MeshRenderer>().sharedMaterial = mat;
                ocupado.Add((p, 1f));
            }
        }

        // Dos pares de sacos enfrentados DENTRO del radio de captura, fuera del eje de los caminos. Las banderas espejo
        // (A-E, B-D, y C consigo misma) buscan los mismos angulos girados 180 grados.
        static void Parapetos(int id, Material mat)
        {
            float giro = id == ReglasDeDominio.BanderaD || id == ReglasDeDominio.BanderaE ? 180f : 0f;
            int pares = 0;
            for (int paso = 0; paso < 18 && pares < 2; paso++)
            {
                float a = (giro + 15f + paso * 10f) * Mathf.Deg2Rad;
                var d = V(Mathf.Cos(a), Mathf.Sin(a)) * 5f;
                bool libre = true;
                foreach (var p in new[] { Banderas[id] + d, Banderas[id] - d })
                    libre &= DistanciaACamino(p) >= 3f && DistanciaAlAgua(p) >= 2f && !ocupado.Any(o => Vector2.Distance(o.p, p) < o.r + 1.2f);
                if (!libre) continue;
                foreach (var p in new[] { Banderas[id] + d, Banderas[id] - d })
                {
                    var c = KitDePlano.Cubo("Cobertura", "Cobertura", p.x, p.y, 1.95f, 1.15f, 0.8f, Suelo(p.x, p.y) - 0.12f, true, 300, 90f - Mathf.Atan2(p.y - Banderas[id].y, p.x - Banderas[id].x) * Mathf.Rad2Deg);
                    c.GetComponent<MeshRenderer>().sharedMaterial = mat;
                    ocupado.Add((p, 1f));
                }
                pares++;
            }
        }

        // Sacos a mitad del tablero (uno por lado, escalonados: queda un paso de 7 m para el blindado) y en las dos cabeceras.
        static void CoberturaDePuente(Vector2 centro, Vector2 eje, float largo, Material mat)
        {
            var lado = V(-eje.y, eje.x);
            float yaw = 90f - Mathf.Atan2(eje.y, eje.x) * Mathf.Rad2Deg;
            void Poner(Vector2 p, float y)
            {
                var c = KitDePlano.Cubo("Cobertura", "Cobertura", p.x, p.y, 1.95f, 1.15f, 0.8f, y, true, 300, yaw);
                c.GetComponent<MeshRenderer>().sharedMaterial = mat;
                ocupado.Add((p, 1f));
            }
            foreach (float s in new[] { -1f, 1f })
            {
                Poner(centro + eje * (3f * s) + lado * (3.6f * s), AlturaDePuente - 0.05f);
                var cabecera = centro + eje * ((largo * 0.5f + 2.5f) * s) + lado * (6.5f * s);
                if (DistanciaAlAgua(cabecera) >= 1.5f) Poner(cabecera, Suelo(cabecera.x, cabecera.y) - 0.12f);
            }
        }

        static void Hito(int id, Vector2 p)
        {
            var sitio = p + (id == ReglasDeDominio.BanderaC ? V(-7f, -7f) : V(8.5f, 8.5f) * (id < 2 ? -1f : 1f));
            var m = mosaico.En(sitio.x, sitio.y);
            var pie = AlSuelo(sitio, -0.15f);
            Vector3 solido;
            switch (id)
            {
                case ReglasDeDominio.BanderaA:   // molino
                    m.Prisma(pie, 2.2f, 1.5f, 7f, 8, Tinta.Pared1); m.Prisma(pie + Vector3.up * 7f, 1.9f, 0f, 2f, 8, Tinta.Techo1);
                    for (int i = 0; i < 4; i++) m.Caja(pie + new Vector3(0f, 6f, 0f) + Quaternion.Euler(0f, 0f, 45f + i * 90f) * Vector3.up * 2.6f + new Vector3(0f, 0f, -1.9f), new Vector3(0.7f, 4.6f, 0.12f), Quaternion.Euler(0f, 0f, 45f + i * 90f), Tinta.MaderaClara);
                    solido = new Vector3(3.8f, 7f, 3.8f); break;
                case ReglasDeDominio.BanderaB:   // silo de la granja
                    m.Prisma(pie, 1.8f, 1.8f, 6f, 10, Tinta.Techo1); m.Prisma(pie + Vector3.up * 6f, 1.9f, 0f, 1.3f, 10, Tinta.Metal);
                    solido = new Vector3(3.2f, 6f, 3.2f); break;
                case ReglasDeDominio.BanderaC:   // fuente de la plaza
                    m.Prisma(pie, 2.4f, 2.4f, 0.9f, 10, Tinta.Piedra); m.Prisma(pie + Vector3.up * 0.9f, 1.9f, 1.9f, 0.08f, 10, Tinta.Vidrio);
                    m.Prisma(pie + Vector3.up * 0.9f, 0.4f, 0.25f, 2.6f, 6, Tinta.RocaClara);
                    solido = new Vector3(3.8f, 1.2f, 3.8f); break;
                case ReglasDeDominio.BanderaD:   // atalaya
                    foreach (var e in new[] { V(-1.3f, -1.3f), V(1.3f, -1.3f), V(-1.3f, 1.3f), V(1.3f, 1.3f) }) m.Caja(pie + new Vector3(e.x, 3f, e.y), new Vector3(0.35f, 6f, 0.35f), Quaternion.identity, Tinta.Madera);
                    m.Caja(pie + Vector3.up * 6.2f, new Vector3(3.6f, 0.4f, 3.6f), Quaternion.identity, Tinta.MaderaClara);
                    m.Techo(pie + Vector3.up * 8f, 3.8f, 3.8f, 1.4f, Quaternion.identity, Tinta.Techo2, Tinta.Madera);
                    foreach (var e in new[] { V(-1.6f, -1.6f), V(1.6f, 1.6f), V(-1.6f, 1.6f), V(1.6f, -1.6f) }) m.Caja(pie + new Vector3(e.x, 7.2f, e.y), new Vector3(0.2f, 1.6f, 0.2f), Quaternion.identity, Tinta.Madera);
                    solido = new Vector3(3f, 6.4f, 3f); break;
                default:                          // capilla
                    m.Caja(pie + Vector3.up * 2f, new Vector3(5f, 4f, 4f), Quaternion.identity, Tinta.Pared3);
                    m.Techo(pie + Vector3.up * 4f, 5.4f, 4.6f, 1.8f, Quaternion.identity, Tinta.Techo2, Tinta.Pared3);
                    m.Caja(pie + new Vector3(-1.8f, 4f, 0f), new Vector3(1.6f, 8f, 1.6f), Quaternion.identity, Tinta.Pared1);
                    m.Prisma(pie + new Vector3(-1.8f, 8f, 0f), 1.25f, 0f, 2.6f, 4, Tinta.Techo1);
                    m.Caja(pie + new Vector3(0.6f, 1.2f, 2.03f), new Vector3(1.3f, 2.4f, 0.08f), Quaternion.identity, Tinta.Puerta);
                    solido = new Vector3(5.2f, 4.4f, 4.2f); break;
            }
            KitDeTerreno.Solido(colisiones, "Hito_" + NombresDeBandera[id], pie + Vector3.up * (solido.y * 0.5f), solido, Quaternion.identity);
            ocupado.Add((sitio, Mathf.Max(solido.x, solido.z) * 0.6f));
        }

        static void Base(Vector2 c, float g, Tinta color)
        {
            // carpas y pertrechos detras del punto de salida (g = +1 aliado, -1 rival)
            foreach (var (dx, dz, w, d) in new[] { (-14f, -22f, 9f, 6f), (4f, -24f, 8f, 6f), (22f, -12f, 6f, 8f) })
            {
                var p = c + V(dx, dz) * g;
                if (Mathf.Abs(p.x) > MitadJugable - 6f || Mathf.Abs(p.y) > MitadJugable - 6f) continue;
                var pie = AlSuelo(p, -0.15f);
                var giro = Quaternion.Euler(0f, dx > 10f ? 90f : 0f, 0f);
                var m = mosaico.En(p.x, p.y);
                float largo = Mathf.Max(w, d), fondo = Mathf.Min(w, d);
                m.Caja(pie + Vector3.up * 0.9f, new Vector3(largo, 1.8f, fondo), giro, Tinta.Lona);
                m.Techo(pie + Vector3.up * 1.8f, largo + 0.4f, fondo + 0.4f, 1.6f, giro, Tinta.Lona, Tinta.Lona);
                m.Caja(pie + Vector3.up * 1.84f, new Vector3(largo + 0.5f, 0.2f, fondo + 0.5f), giro, color);
                KitDeTerreno.Solido(colisiones, "Carpa", pie + Vector3.up * 1.4f, new Vector3(largo, 2.8f, fondo), giro);
                ocupado.Add((p, largo * 0.55f));
            }
        }

        // ---------------------------------------------------------------- generacion
        [MenuItem("Strategic Point/Nivel/Generar Dominio Ciudadela Bruma")]
        public static void GenerarMenu() => Debug.Log(Generar());

        public static void GenerarDesdeCli()
        {
            int codigo = 0;
            try { Debug.Log("[Bruma] " + Generar()); }
            catch (Exception e) { Debug.LogException(e); codigo = 1; }
            if (Application.isBatchMode) EditorApplication.Exit(codigo);
        }

        public static string Generar()
        {
            ArmarGeometria();
            ocupado.Clear();
            KitDeTerreno.Carpeta(DirArte);
            alturas = ArmarAlturas();
            var salida = AlSuelo(CuartelAliado);

            KitDePlano.Base("Bruma", MitadJugable * 2f, MitadJugable * 2f, salida);
            var escena = EditorSceneManager.GetActiveScene();
            QuitarLoDeLaBase(escena);
            var raiz = KitDePlano.Raiz;
            colisiones = new GameObject("Colisiones").transform; colisiones.SetParent(raiz, false);
            var visual = new GameObject("Paisaje").transform; visual.SetParent(raiz, false);
            mosaico = new KitDeTerreno.Mosaico(80f);

            var paleta = KitDeTerreno.MaterialDePaleta(DirArte);
            foreach (var d in UnityEngine.Object.FindObjectsByType<SP.Player.PlayerInputDriver>(FindObjectsInactive.Include)) { d.Vehicle = null; EditorUtility.SetDirty(d); }
            if (KitDePlano.Blindado != null) UnityEngine.Object.DestroyImmediate(KitDePlano.Blindado.gameObject);
            foreach (var i in UnityEngine.Object.FindObjectsByType<MinimapIcon>(FindObjectsInactive.Include))
                if (i != null && i.Target == null) UnityEngine.Object.DestroyImmediate(i.gameObject);

            // ---- banderas, coberturas y cuarteles (antes que el decorado, para que les haga lugar)
            var sacos = KitDePlano.Mat("Bruma_Sacos", new Color(0.64f, 0.56f, 0.38f));
            var banderas = new Bandera[ReglasDeDominio.CantidadDeBanderas];
            for (int i = 0; i < banderas.Length; i++)
            {
                var p = AlSuelo(Banderas[i]);
                char letra = ReglasDeDominio.Letra(i);
                var g = new GameObject("Bandera_" + letra);
                g.transform.SetParent(raiz, false);
                g.transform.position = p;
                var b = g.AddComponent<Bandera>();
                b.id = i;
                b.zocalo = Cilindro(g.transform, "Zocalo", new Vector3(0f, 0.08f, 0f), new Vector3(3.4f, 0.06f, 3.4f), KitDePlano.MatDe("Objetivo"));
                Cilindro(g.transform, "Mastil", new Vector3(0f, 3f, 0f), new Vector3(0.18f, 3f, 0.18f), KitDePlano.MatDe("Torreta"));
                KitDePlano.Letrero(letra + "  " + NombresDeBandera[i], p.x, p.z, p.y + 7.5f, 1.4f);
                KitDePlano.Marcador("M_Bandera_" + letra, p.x, p.z, p.y);
                KitDePlano.Marcador("M_Obj_" + (i + 1), p.x, p.z, p.y);
                banderas[i] = b;
                Hito(i, Banderas[i]);
                Sacos(Banderas[i], 8f, 10f, 80f, sacos);
                Sacos(Banderas[i], 8f, 190f, 260f, sacos);
                Parapetos(i, sacos);
            }

            var cuarteles = new Cuartel[2];
            var bando = new[] { "Aliado", "Enemigo" };
            for (int k = 0; k < 2; k++)
            {
                float g = k == 0 ? 1f : -1f;
                var centro = k == 0 ? CuartelAliado : CuartelRival;
                var t = KitDePlano.Marcador("M_Cuartel_" + bando[k], centro.x, centro.y, Suelo(centro.x, centro.y));
                var c = new GameObject("Cuartel_" + bando[k]).AddComponent<Cuartel>();
                c.transform.SetParent(raiz, false);
                c.transform.position = t.position;
                c.bando = k == 0 ? TeamId.Player : TeamId.Enemy;
                c.entregas = new Transform[4];
                float[] xs = { -9f, -3f, 3f, 9f };
                for (int i = 0; i < 4; i++) { var p = centro + V(xs[i], 8f) * g; c.entregas[i] = KitDePlano.Marcador($"M_Entrega_{bando[k]}_{i + 1}", p.x, p.y, Suelo(p.x, p.y)); }
                c.entregasVehiculo = new Transform[3];
                float[] xv = { -18f, 18f, -28f };
                for (int i = 0; i < 3; i++) { var p = centro + V(xv[i], -2f) * g; c.entregasVehiculo[i] = KitDePlano.Marcador($"M_Entrega_{bando[k]}_Vehiculo_{i + 1}", p.x, p.y, Suelo(p.x, p.y)); }
                cuarteles[k] = c;
                Base(centro, g, k == 0 ? Tinta.Techo3 : Tinta.Techo1);
                Sacos(centro, 27f, k == 0 ? 68f : 248f, k == 0 ? 100f : 280f, sacos);
                Sacos(centro, 27f, k == 0 ? 170f : 350f, k == 0 ? 202f : 382f, sacos);
            }

            var puentesDeSuelo = puentes.Select(q => KitDeTerreno.Puente(q.centro, q.eje, q.largo, 10f, AlturaDePuente, mosaico, colisiones, -2.8f)).ToArray();
            foreach (var q in puentes) CoberturaDePuente(q.centro, q.eje, q.largo, sacos);

            Campos();
            Pueblo();
            CercosDeCampos();
            Naturaleza();
            mosaico.Instalar(visual, "Paisaje", paleta, DirArte + "/Mallas_Paisaje.asset");

            var terreno = Terreno(raiz);
            Agua(visual);
            var suelo = terreno.gameObject.AddComponent<SueloDeTerreno>();
            suelo.terreno = terreno; suelo.nivelDelAgua = NivelDelAgua; suelo.mitadJugable = MitadJugable; suelo.puentes = puentesDeSuelo;

            var superficie = terreno.gameObject.AddComponent<NavMeshSurface>();
            superficie.collectObjects = CollectObjects.All;
            superficie.useGeometry = UnityEngine.AI.NavMeshCollectGeometry.PhysicsColliders;
            superficie.overrideVoxelSize = true; superficie.voxelSize = 0.22f;
            superficie.overrideTileSize = true; superficie.tileSize = 256;
            superficie.minRegionArea = 12f;
            float tope = NivelDelAgua - SueloDeTerreno.VadoMaximo;
            KitDeTerreno.VolumenNoCaminable(colisiones, "Agua_NoCaminable", new Vector3(0f, (tope - 14f) * 0.5f, 0f), new Vector3(LadoDelTerreno, tope + 14f, LadoDelTerreno));
            float fuera = (LadoDelTerreno * 0.5f - MitadJugable);
            foreach (float s in new[] { -1f, 1f })
            {
                KitDeTerreno.VolumenNoCaminable(colisiones, "Borde_X", new Vector3(s * (MitadJugable + fuera * 0.5f), 10f, 0f), new Vector3(fuera, 60f, LadoDelTerreno));
                KitDeTerreno.VolumenNoCaminable(colisiones, "Borde_Z", new Vector3(0f, 10f, s * (MitadJugable + fuera * 0.5f)), new Vector3(LadoDelTerreno, 60f, fuera));
            }

            KitDePlano.Marcador("M_Inicio", CuartelAliado.x, CuartelAliado.y, salida.y);
            KitDePlano.Marcador("M_Extraccion", 0f, 0f, Suelo(0f, 0f));
            var meta = KitDePlano.ZonaObjetivo("Zona_Central", 0f, 0f, ReglasDeDominio.RadioDeCaptura, Suelo(0f, 0f) - 0.02f);
            var director = KitDePlano.Director<DominioDirector>(meta);
            director.banderas = banderas;
            director.cuartelAliado = cuarteles[0];
            director.cuartelEnemigo = cuarteles[1];
            director.idDeProgreso = ProgresoDeNiveles.IdBruma;
            director.prefabAliado = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/P_Soldier_Ally.prefab");
            director.prefabVehiculo = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/P_Vehicle_Blindado.prefab");
            director.barro = new Vector3[0];
            EditorUtility.SetDirty(director);

            // Los parches cuadrados de la base (zona aliada y objetivo) no van sobre el terreno: las banderas ya marcan el lugar.
            foreach (var go in escena.GetRootGameObjects())
                foreach (var t in go.GetComponentsInChildren<Transform>(true))
                    if (t != null && (t.name == "Zona_Aliada" || t.name == "Parche_Zona_Central")) UnityEngine.Object.DestroyImmediate(t.gameObject);
            Iluminar(escena);
            AssetDatabase.SaveAssets();
            string resumen = KitDePlano.Cerrar(Escena, $"Ciudadela Bruma: {ocupado.Count} obstaculos, {campos.Count} campos, {puentesDeSuelo.Length} puentes.");
            RegistrarEnBuild();
            return resumen;
        }

        static MeshRenderer Cilindro(Transform padre, string nombre, Vector3 pos, Vector3 escala, Material mat)
        {
            var c = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            c.name = nombre;
            UnityEngine.Object.DestroyImmediate(c.GetComponent<Collider>());
            c.transform.SetParent(padre, false);
            c.transform.localPosition = pos;
            c.transform.localScale = escala;
            var r = c.GetComponent<MeshRenderer>();
            r.sharedMaterial = mat;
            return r;
        }

        // El piso plano de la base, su post-proceso de noche y sus luces puntuales no van en este nivel.
        static void QuitarLoDeLaBase(UnityEngine.SceneManagement.Scene escena)
        {
            foreach (var go in escena.GetRootGameObjects())
            {
                if (go.name == "Ground" || go.name == "PostProceso_Noche") { UnityEngine.Object.DestroyImmediate(go); continue; }
                if (go.name != "Environment") continue;
                foreach (var l in go.GetComponentsInChildren<Light>(true))
                    if (l != null && l.type != LightType.Directional) l.gameObject.SetActive(false);
            }
        }

        static Terrain Terreno(Transform raiz)
        {
            var capas = new[]
            {
                KitDeTerreno.Capa(DirArte, "Pasto", new Color(0.30f, 0.44f, 0.17f), new Color(0.45f, 0.58f, 0.23f), 9f, 1),
                KitDeTerreno.Capa(DirArte, "Campo", new Color(0.55f, 0.52f, 0.25f), new Color(0.72f, 0.64f, 0.34f), 7f, 2),
                KitDeTerreno.Capa(DirArte, "Tierra", new Color(0.55f, 0.43f, 0.29f), new Color(0.68f, 0.56f, 0.39f), 6f, 3),
                KitDeTerreno.Capa(DirArte, "Arena", new Color(0.62f, 0.58f, 0.47f), new Color(0.78f, 0.73f, 0.60f), 8f, 4)
            };
            var t = KitDeTerreno.CrearTerreno(DirArte, "Bruma", alturas, BaseY, AltoTotal, capas, (p, h) =>
            {
                var w = new Vector4(1f, 0f, 0f, 0f);
                float manchas = Mathf.PerlinNoise(p.x * 0.035f + 3f, p.y * 0.035f + 9f);
                w = Mezclar(w, 1, KitDeTerreno.Suave((manchas - 0.52f) * 4f) * 0.65f);
                if (EnCampo(p, out float borde)) w = Mezclar(w, 1, KitDeTerreno.Suave((borde + 1f) / 2f));
                float tierra = 0f;
                foreach (var b in Banderas) tierra = Mathf.Max(tierra, KitDeTerreno.Suave((11f - Vector2.Distance(p, b)) / 4f));
                foreach (var c in new[] { CuartelAliado, CuartelRival }) tierra = Mathf.Max(tierra, KitDeTerreno.Suave((26f - Vector2.Distance(p, c)) / 10f) * 0.8f);
                float camino = DistanciaACamino(p) + (Mathf.PerlinNoise(p.x * 0.2f, p.y * 0.2f) - 0.5f) * 2.2f;
                tierra = Mathf.Max(tierra, KitDeTerreno.Suave((MedioCamino + 0.7f - camino) / 1.6f));
                w = Mezclar(w, 2, tierra);
                w = Mezclar(w, 3, KitDeTerreno.Suave((2.8f - DistanciaAlAgua(p)) / 2.2f));
                return w;
            });
            t.transform.SetParent(raiz, true);
            return t;
        }

        static Vector4 Mezclar(Vector4 w, int capa, float cuanto)
        {
            w *= 1f - cuanto;
            w[capa] += cuanto;
            return w;
        }

        static void Agua(Transform padre)
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(DirArte + "/M_Agua.mat");
            if (mat == null) { mat = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(mat, DirArte + "/M_Agua.mat"); }
            mat.SetColor("_BaseColor", new Color(0.16f, 0.46f, 0.55f));
            mat.SetFloat("_Smoothness", 0.72f);
            mat.SetFloat("_Metallic", 0f);
            EditorUtility.SetDirty(mat);
            var agua = GameObject.CreatePrimitive(PrimitiveType.Quad);
            agua.name = "Agua";
            UnityEngine.Object.DestroyImmediate(agua.GetComponent<Collider>());
            agua.transform.SetParent(padre, false);
            agua.transform.SetPositionAndRotation(new Vector3(0f, NivelDelAgua, 0f), Quaternion.Euler(90f, 0f, 0f));
            agua.transform.localScale = new Vector3(LadoDelTerreno, LadoDelTerreno, 1f);
            var r = agua.GetComponent<MeshRenderer>();
            r.sharedMaterial = mat;
            r.shadowCastingMode = ShadowCastingMode.Off;
        }

        // Manana clara con bruma suave (valores por encima de los minimos de LuzLegible: queda como se ve en el editor).
        static void Iluminar(UnityEngine.SceneManagement.Scene escena)
        {
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.62f, 0.66f, 0.75f);
            RenderSettings.ambientIntensity = 1f;
            var cielo = AssetDatabase.LoadAssetAtPath<Material>(DirArte + "/M_Cielo.mat");
            if (cielo == null) { cielo = new Material(Shader.Find("Skybox/Procedural")); AssetDatabase.CreateAsset(cielo, DirArte + "/M_Cielo.mat"); }
            cielo.SetFloat("_SunSize", 0.035f); cielo.SetFloat("_AtmosphereThickness", 1f); cielo.SetFloat("_Exposure", 1.6f);
            cielo.SetColor("_SkyTint", new Color(0.68f, 0.7f, 0.72f)); cielo.SetColor("_GroundColor", new Color(0.72f, 0.77f, 0.8f));
            EditorUtility.SetDirty(cielo);
            RenderSettings.skybox = cielo;
            RenderSettings.defaultReflectionMode = DefaultReflectionMode.Skybox;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = new Color(0.75f, 0.81f, 0.86f);
            RenderSettings.fogStartDistance = 180f;
            RenderSettings.fogEndDistance = 900f;

            Light sol = null;
            foreach (var go in escena.GetRootGameObjects())
                foreach (var l in go.GetComponentsInChildren<Light>(true))
                {
                    if (l.type != LightType.Directional) continue;
                    if (sol == null) sol = l; else l.gameObject.SetActive(false);
                }
            if (sol != null)
            {
                sol.color = new Color(1f, 0.93f, 0.8f);
                sol.intensity = 1.3f;
                sol.shadows = LightShadows.Hard;
                sol.shadowStrength = 0.5f;
                sol.transform.rotation = Quaternion.Euler(52f, -38f, 0f);
                RenderSettings.sun = sol;
            }
            foreach (var go in escena.GetRootGameObjects())
                foreach (var cam in go.GetComponentsInChildren<Camera>(true))
                    if (cam.targetTexture == null) { cam.clearFlags = CameraClearFlags.Skybox; cam.farClipPlane = Mathf.Min(Mathf.Max(cam.farClipPlane, 650f), 900f); }
            DynamicGI.UpdateEnvironment();
        }

        static void RegistrarEnBuild()
        {
            string ruta = KitDePlano.Dir + Escena + ".unity";
            var lista = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            if (lista.Exists(x => x.path == ruta)) return;
            lista.Add(new EditorBuildSettingsScene(ruta, true));
            EditorBuildSettings.scenes = lista.ToArray();
            AssetDatabase.SaveAssets();
        }

        // ---------------------------------------------------------------- fotos
        public static void CapturarDesdeCli()
        {
            var args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, "-salida");
            string salida = i >= 0 ? args[i + 1] : "Logs/bruma";
            int codigo = 0;
            try { Capturar(salida); }
            catch (Exception e) { Debug.LogException(e); codigo = 1; }
            if (Application.isBatchMode) EditorApplication.Exit(codigo);
        }

        public static void Capturar(string salida)
        {
            var escena = EditorSceneManager.OpenScene(KitDePlano.Dir + Escena + ".unity", OpenSceneMode.Single);
            SueloDeTerreno s = null;
            foreach (var go in escena.GetRootGameObjects()) if (s == null) s = go.GetComponentInChildren<SueloDeTerreno>(true);
            Vector3 P(float x, float z, float sobre) => new Vector3(x, s.Altura(new Vector3(x, 0f, z)) + sobre, z);
            KitDeTerreno.Foto(salida + "/bruma_cenital.png", P(20f, -20f, 90f), P(20f, -19.5f, 0f), 60f);
            KitDeTerreno.Foto(salida + "/bruma_aerea.png", new Vector3(190f, 165f, -235f), new Vector3(-10f, 0f, 10f), 50f);
            KitDeTerreno.Foto(salida + "/bruma_tactica_centro.png", P(20f, -62f, 48f), P(0f, -2f, 0f));
            KitDeTerreno.Foto(salida + "/bruma_tactica_pueblo.png", P(125f, -105f, 36f), P(105f, -50f, 0f));
            KitDeTerreno.Foto(salida + "/bruma_jugador_cuartel.png", P(147f, -152f, 3.6f), P(100f, -100f, 1f), 60f);
            KitDeTerreno.Foto(salida + "/bruma_jugador_puente.png", P(46f, -50f, 3.2f), P(0f, 0f, 1.5f), 60f);
            KitDeTerreno.Foto(salida + "/bruma_jugador_rio.png", P(96f, 52f, 5f), P(40f, 80f, 0f), 60f);
        }
    }
}
