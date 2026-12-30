using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using SP.Enemigos;

namespace SP.Secuencias
{
    // Modelos, terreno, efectos y sonidos de las misiones en vehiculo. Todo armado por codigo (original), sin assets propios.
    public static class Piezas
    {
        // Cache propia por clave: sin ella cada pedido armaba la cadena "sec_..." (basura en cada particula y cada tiro).
        static readonly Dictionary<string, Material> mates = new Dictionary<string, Material>(), luces = new Dictionary<string, Material>();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { mates.Clear(); luces.Clear(); cajas.Clear(); conos.Clear(); bolas.Clear(); }

        public static Material Mat(string clave, float r, float g, float b, float suavidad = 0.12f)
        {
            if (!mates.TryGetValue(clave, out var m) || m == null) mates[clave] = m = KitDeEnemigo.Material("sec_" + clave, new Color(r, g, b), suavidad);
            return m;
        }

        public static Material Luz(string clave, Color c, float fuerza = 2.5f)
        {
            if (!luces.TryGetValue(clave, out var m) || m == null) luces[clave] = m = KitDeEnemigo.Material("sec_luz_" + clave, c * 0.6f, 0.5f, 0f, c * fuerza);
            return m;
        }

        public static Material Tierra => Mat("tierra", 0.36f, 0.27f, 0.17f);
        public static Material Pasto => Mat("pasto", 0.17f, 0.25f, 0.11f);
        public static Material Tronco => Mat("tronco", 0.24f, 0.16f, 0.10f);
        public static Material Hoja => Mat("hoja", 0.08f, 0.20f, 0.11f);
        public static Material Hoja2 => Mat("hoja2", 0.15f, 0.27f, 0.10f);
        public static Material Roca => Mat("roca", 0.36f, 0.37f, 0.38f);
        public static Material Agua => Mat("agua", 0.05f, 0.20f, 0.26f, 0.88f);
        public static Material Espuma => Mat("espuma", 0.75f, 0.85f, 0.88f, 0.3f);
        public static Material Arena => Mat("arena", 0.55f, 0.46f, 0.30f);
        public static Material Acero => Mat("acero", 0.22f, 0.24f, 0.27f, 0.45f);
        public static Material Negro => Mat("negro", 0.04f, 0.04f, 0.05f, 0.25f);
        public static Material Oliva => Mat("oliva", 0.27f, 0.31f, 0.17f);
        public static Material Rojo => Mat("rojo", 0.55f, 0.10f, 0.07f, 0.4f);
        public static Material Naranja => Mat("naranja", 0.82f, 0.40f, 0.06f, 0.4f);
        public static Material Azul => Mat("azul", 0.09f, 0.22f, 0.40f, 0.4f);
        public static Material Piel => Mat("piel", 0.70f, 0.50f, 0.37f);
        public static Material Blanco => Mat("blanco", 0.80f, 0.80f, 0.76f);
        public static Material Madera => Mat("madera", 0.42f, 0.28f, 0.15f);

        public static void Borrar(UnityEngine.Object o)
        {
            if (o == null) return;
            if (Application.isPlaying) UnityEngine.Object.Destroy(o);
            else UnityEngine.Object.DestroyImmediate(o);
        }

        public static Transform Nodo(Transform padre, string nombre, Vector3 pos = default) => KitDeEnemigo.Nodo(padre, nombre, pos);

        // Las mallas se recuerdan por sus medidas: pedirlas de nuevo a MallaProcedural armaba la clave (basura) en cada pieza.
        static readonly Dictionary<(Vector3, float), Mesh> cajas = new Dictionary<(Vector3, float), Mesh>();
        static readonly Dictionary<(Vector3, int), Mesh> conos = new Dictionary<(Vector3, int), Mesh>();
        static readonly Dictionary<float, Mesh> bolas = new Dictionary<float, Mesh>();

        public static MeshRenderer Caja(Transform p, string n, Vector3 pos, Vector3 tam, Material m, Vector3? giro = null)
        {
            float bisel = Mathf.Min(tam.x, Mathf.Min(tam.y, tam.z)) * 0.18f;
            if (!cajas.TryGetValue((tam, bisel), out var malla) || malla == null) cajas[(tam, bisel)] = malla = MallaProcedural.Caja(tam, bisel);
            return KitDeEnemigo.Pieza(p, n, malla, m, pos, giro);
        }

        public static MeshRenderer Cono(Transform p, string n, Vector3 pos, float r0, float r1, float alto, Material m, Vector3? giro = null, int lados = 8)
        {
            var clave = (new Vector3(r0, r1, alto), lados);
            if (!conos.TryGetValue(clave, out var malla) || malla == null) conos[clave] = malla = MallaProcedural.TroncoDeCono(r0, r1, alto, lados);
            return KitDeEnemigo.Pieza(p, n, malla, m, pos, giro);
        }

        public static MeshRenderer Bola(Transform p, string n, Vector3 pos, float radio, Material m)
        {
            if (!bolas.TryGetValue(radio, out var malla) || malla == null) bolas[radio] = malla = MallaProcedural.Capsula(radio, radio * 2f, 9, 3);
            return KitDeEnemigo.Pieza(p, n, malla, m, pos);
        }

        // ------------------------------------------------------------ gente y vehiculos (mirando a +Z, origen en el piso)
        public static Transform Persona(Transform padre, Material ropa, bool sentado, Vector3 pos)
        {
            var t = Nodo(padre, "Persona", pos);
            var malla = SP.Tropa.HornoDeSoldados.Malla(SP.Tropa.ClaseDeTropa.Fusilero, sentado ? SP.Tropa.PoseHorneada.Sentado : SP.Tropa.PoseHorneada.Apuntando);
            if (malla != null)
            {
                KitDeEnemigo.Pieza(t, "Soldado", malla, SP.Tropa.HornoDeSoldados.Uniforme(Color.Lerp(ropa.color, Color.white, 0.4f)), Vector3.zero);
                Caja(t, "Arma", new Vector3(0.05f, sentado ? 0.45f : 1.3f, 0.45f), new Vector3(0.06f, 0.09f, 0.62f), Negro);
                return t;
            }
            float cadera = sentado ? 0.1f : 0.85f;
            for (int s = -1; s <= 1; s += 2)
            {
                if (sentado) Caja(t, "Muslo", new Vector3(s * 0.14f, cadera, 0.18f), new Vector3(0.17f, 0.17f, 0.45f), Negro);
                Caja(t, "Pierna", new Vector3(s * 0.14f, cadera - (sentado ? 0.22f : 0.43f), sentado ? 0.4f : 0f), new Vector3(0.17f, sentado ? 0.45f : 0.86f, 0.19f), Negro);
                Caja(t, "Brazo", new Vector3(s * 0.28f, cadera + 0.42f, 0.2f), new Vector3(0.12f, 0.12f, 0.5f), ropa, new Vector3(18f, -s * 8f, 0f));
            }
            Caja(t, "Torso", new Vector3(0f, cadera + 0.34f, 0f), new Vector3(0.44f, 0.62f, 0.27f), ropa);
            Bola(t, "Cabeza", new Vector3(0f, cadera + 0.82f, 0.03f), 0.15f, Piel);
            Bola(t, "Casco", new Vector3(0f, cadera + 0.89f, 0.02f), 0.165f, Acero);
            Caja(t, "Arma", new Vector3(0.1f, cadera + 0.4f, 0.5f), new Vector3(0.07f, 0.1f, 0.6f), Negro);
            return t;
        }

        public static Transform Moto(Transform padre, Material pintura, Material ropa, out Transform delantera, out Transform trasera)
        {
            var t = Nodo(padre, "Moto");
            delantera = Rueda(t, new Vector3(0f, 0.38f, 0.78f));
            trasera = Rueda(t, new Vector3(0f, 0.38f, -0.72f));
            Caja(t, "Motor", new Vector3(0f, 0.48f, 0f), new Vector3(0.32f, 0.3f, 0.6f), Acero);
            Caja(t, "Tanque", new Vector3(0f, 0.78f, 0.18f), new Vector3(0.36f, 0.26f, 0.55f), pintura);
            Caja(t, "Asiento", new Vector3(0f, 0.75f, -0.33f), new Vector3(0.28f, 0.14f, 0.6f), Negro);
            Caja(t, "Cola", new Vector3(0f, 0.8f, -0.75f), new Vector3(0.24f, 0.16f, 0.34f), pintura, new Vector3(-14f, 0f, 0f));
            Caja(t, "Horquilla", new Vector3(0f, 0.72f, 0.66f), new Vector3(0.2f, 0.72f, 0.09f), Acero, new Vector3(-20f, 0f, 0f));
            Caja(t, "Manubrio", new Vector3(0f, 1.08f, 0.52f), new Vector3(0.7f, 0.06f, 0.06f), Negro);
            Caja(t, "Faro", new Vector3(0f, 0.95f, 0.72f), new Vector3(0.18f, 0.14f, 0.1f), Luz("faro", new Color(1f, 0.95f, 0.75f)));
            Caja(t, "Escape", new Vector3(0.2f, 0.42f, -0.55f), new Vector3(0.1f, 0.1f, 0.75f), Acero);
            Persona(t, ropa, true, new Vector3(0f, 0.72f, -0.25f));
            return t;
        }

        static Transform Rueda(Transform p, Vector3 pos)
        {
            var eje = Nodo(p, "Rueda", pos);
            Cono(eje, "Goma", Vector3.zero, 0.38f, 0.38f, 0.16f, Negro, new Vector3(0f, 0f, 90f), 14);
            Caja(eje, "Rayo", Vector3.zero, new Vector3(0.18f, 0.5f, 0.07f), Acero);
            Caja(eje, "Rayo2", Vector3.zero, new Vector3(0.18f, 0.07f, 0.5f), Acero);
            return eje;
        }

        public static Transform Lancha(Transform padre, Material casco, float largo = 6f)
        {
            var t = Nodo(padre, "Lancha");
            Caja(t, "Casco", new Vector3(0f, 0.35f, -0.4f), new Vector3(2.3f, 0.6f, largo * 0.72f), casco);
            KitDeEnemigo.Pieza(t, "Proa", MallaProcedural.Cuna(new Vector3(0.6f, 2.3f, largo * 0.3f)), casco, new Vector3(0f, 0.35f, largo * 0.26f), new Vector3(0f, 0f, 90f));
            Caja(t, "Cubierta", new Vector3(0f, 0.67f, -0.4f), new Vector3(2.0f, 0.06f, largo * 0.68f), Madera);
            for (int s = -1; s <= 1; s += 2) Caja(t, "Borda", new Vector3(s * 1.1f, 0.82f, -0.4f), new Vector3(0.12f, 0.3f, largo * 0.72f), casco);
            Caja(t, "Motor", new Vector3(0f, 0.8f, -largo * 0.42f), new Vector3(0.7f, 0.7f, 0.5f), Negro);
            return t;
        }

        public static Transform Camion(Transform padre, Material pintura, bool conToldo)
        {
            var t = Nodo(padre, "Camion");
            Caja(t, "Chasis", new Vector3(0f, 0.8f, 0f), new Vector3(2.3f, 0.35f, 5.6f), Acero);
            Caja(t, "Cabina", new Vector3(0f, 1.65f, 1.9f), new Vector3(2.3f, 1.4f, 1.6f), pintura);
            Caja(t, "Vidrio", new Vector3(0f, 1.95f, 2.72f), new Vector3(2.0f, 0.55f, 0.05f), Azul);
            if (conToldo) Caja(t, "Toldo", new Vector3(0f, 1.8f, -0.9f), new Vector3(2.35f, 1.6f, 3.6f), Mat("lona", 0.45f, 0.42f, 0.27f));
            else
            {
                for (int s = -1; s <= 1; s += 2) Caja(t, "Baranda", new Vector3(s * 1.1f, 1.25f, -0.9f), new Vector3(0.12f, 0.6f, 3.6f), pintura);
                Persona(t, Rojo, false, new Vector3(0f, 0.95f, -0.9f));
            }
            for (int s = -1; s <= 1; s += 2)
                for (int k = -1; k <= 1; k++)
                    Cono(t, "Rueda", new Vector3(s * 1.15f, 0.52f, k * 1.9f), 0.52f, 0.52f, 0.4f, Negro, new Vector3(0f, 0f, 90f), 12);
            return t;
        }

        // ------------------------------------------------------------ terreno
        // Cinta que sigue el centro de la pista entre dos desplazamientos laterales, cada uno con su altura.
        public static void Cinta(Transform padre, string nombre, Func<float, float> centro, float z0, float z1, float x0, float y0, float x1, float y1, Material m, float paso = 6f)
        {
            var v = new List<Vector3>(); var tri = new List<int>();
            for (float z = z0; ; z += paso)
            {
                float zz = Mathf.Min(z, z1), c = centro(zz);
                v.Add(new Vector3(c + x0, y0, zz)); v.Add(new Vector3(c + x1, y1, zz));
                int n = v.Count;
                if (n >= 4) { tri.AddRange(new[] { n - 4, n - 2, n - 3, n - 3, n - 2, n - 1 }); }
                if (zz >= z1) break;
            }
            var malla = new Mesh { name = nombre, indexFormat = IndexFormat.UInt32, hideFlags = HideFlags.DontSave };
            malla.SetVertices(v); malla.SetTriangles(tri, 0); malla.RecalculateNormals(); malla.RecalculateBounds();
            KitDeEnemigo.Pieza(padre, nombre, malla, m, Vector3.zero);
        }

        // Junta muchas copias de unas mallas en una sola por material y por tramo, para no dibujar miles de objetos.
        public sealed class Sembrador
        {
            readonly Dictionary<(Material, int), List<CombineInstance>> partes = new Dictionary<(Material, int), List<CombineInstance>>();
            const float Tramo = 60f;

            public void Poner(Mesh malla, Material m, Vector3 pos, Quaternion giro, Vector3 escala)
            {
                var clave = (m, Mathf.FloorToInt(pos.z / Tramo));
                if (!partes.TryGetValue(clave, out var l)) partes[clave] = l = new List<CombineInstance>();
                l.Add(new CombineInstance { mesh = malla, transform = Matrix4x4.TRS(pos, giro, escala) });
            }

            public void Pino(Vector3 pie, float alto, System.Random azar)
            {
                var hoja = azar.Next(2) == 0 ? Hoja : Hoja2;
                var q = Quaternion.Euler(0f, azar.Next(360), 0f);
                Poner(MallaProcedural.TroncoDeCono(0.28f, 0.18f, 1f, 6), Tronco, pie + Vector3.up * alto * 0.2f, q, new Vector3(1f, alto * 0.4f, 1f));
                for (int i = 0; i < 3; i++)
                    Poner(MallaProcedural.TroncoDeCono(1f, 0f, 1f, 7), hoja, pie + Vector3.up * alto * (0.42f + i * 0.2f), q,
                        new Vector3(alto * (0.24f - i * 0.05f), alto * 0.34f, alto * (0.24f - i * 0.05f)));
            }

            public void Piedra(Vector3 pos, float r, System.Random azar) =>
                Poner(MallaProcedural.Capsula(1f, 2f, 6, 1), Roca, pos, Quaternion.Euler(azar.Next(40), azar.Next(360), azar.Next(40)), new Vector3(r, r * 0.7f, r * 1.1f));

            public void Cerrar(Transform padre)
            {
                foreach (var p in partes)
                {
                    var malla = new Mesh { name = "Sembrado", indexFormat = IndexFormat.UInt32, hideFlags = HideFlags.DontSave };
                    malla.CombineMeshes(p.Value.ToArray(), true, true);
                    KitDeEnemigo.Pieza(padre, "Sembrado", malla, p.Key.Item1, Vector3.zero);
                }
                partes.Clear();
            }
        }

        // ------------------------------------------------------------ sonido (sintetizado)
        static readonly Dictionary<string, AudioClip> sonidos = new Dictionary<string, AudioClip>();

        public static AudioClip Motor(string id)
        {
            if (sonidos.TryGetValue(id, out var c) && c != null) return c;
            const int hz = 22050;
            var d = new float[hz * 2];
            var r = new System.Random(id.Length * 131 + id[0]);
            float grave = 0f;
            float S(float f, float t) => Mathf.Sin(2f * Mathf.PI * f * t);
            for (int i = 0; i < d.Length; i++)
            {
                float t = i / (float)hz, ruido = (float)r.NextDouble() * 2f - 1f;
                grave = Mathf.Lerp(grave, ruido, 0.08f);
                if (id == "moto") d[i] = 0.22f * (Mathf.Repeat(t * 85f, 1f) - 0.5f) + 0.12f * S(170f, t) + 0.15f * grave;
                else if (id == "lancha") d[i] = 0.2f * (Mathf.Repeat(t * 55f, 1f) - 0.5f) + 0.45f * grave + 0.05f * ruido;
                else d[i] = (0.5f * grave + 0.2f * S(70f, t)) * (0.35f + 0.65f * Mathf.Pow(Mathf.Abs(S(6f, t)), 3f));
            }
            var clip = AudioClip.Create("sec_" + id, d.Length, 1, hz, false);
            clip.SetData(d, 0);
            return sonidos[id] = clip;
        }
    }
}
