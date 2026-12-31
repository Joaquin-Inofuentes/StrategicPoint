using System.Collections.Generic;
using TMPro;
using UnityEngine;
using S = SP.Zombis.Lienzo.Superficie;

namespace SP.Zombis
{
    // Segunda pasada sobre un nivel ya armado: arquitectura sobre cada pared y techo (marcos, pilares, cornisas, tejados, canos),
    // decorado propio de cada lugar (VestuarioZombi.Lugares) y todo junto en pocas mallas. Nada de esto choca.
    // Lo que anota el builder del nivel; el vestuario se arma al cargar la escena (asi no engorda los archivos de escena).
    [System.Serializable]
    public struct ParedVestida { public Vector3 A, B, Dentro; public float Alto; public Color Color; public bool Ventanas; }

    public static partial class VestuarioZombi
    {
        static readonly List<ParedVestida> paredes = new List<ParedVestida>();
        static readonly List<Vector4> techos = new List<Vector4>();      // x0, z0, x1, z1
        static readonly List<float> alturas = new List<float>();
        static readonly List<Vector3> rocas = new List<Vector3>();        // de a pares: desde, hasta

        static Atrezzo a;
        static System.Random azar;

        public static void Reiniciar() { paredes.Clear(); techos.Clear(); alturas.Clear(); rocas.Clear(); }
        public static void Anotar(Vector3 desde, Vector3 hasta, Vector3 dentro, float alto, Color color, bool ventanas) =>
            paredes.Add(new ParedVestida { A = desde, B = hasta, Dentro = dentro, Alto = alto, Color = color, Ventanas = ventanas });
        public static void AnotarTecho(float x0, float z0, float x1, float z1, float alto) { techos.Add(new Vector4(x0, z0, x1, z1)); alturas.Add(alto); }
        public static void AnotarRoca(Vector3 desde, Vector3 hasta) { rocas.Add(desde); rocas.Add(hasta); }

        // Guarda en el nivel lo anotado; VestuarioDeEscena lo arma al entrar.
        public static void Guardar(Transform arena, string tema)
        {
            var v = arena.gameObject.AddComponent<VestuarioDeEscena>();
            v.Tema = tema;
            v.Paredes = paredes.ToArray();
            v.Techos = techos.ToArray();
            v.Alturas = alturas.ToArray();
            v.Rocas = rocas.ToArray();
        }

        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        static float R(float x, float y) => x + (float)azar.NextDouble() * (y - x);
        static int N(int n) => azar.Next(n);
        static Color C(float r, float g, float b) => new Color(r, g, b);
        static float Rumbo(Vector3 d) => Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
        static Color Tono(Color c, float k) => new Color(Mathf.Clamp01(c.r * k), Mathf.Clamp01(c.g * k), Mathf.Clamp01(c.b * k));

        public static void Vestir(VestuarioDeEscena v)
        {
            var arena = v.transform; string tema = v.Tema;
            Reiniciar();
            paredes.AddRange(v.Paredes); techos.AddRange(v.Techos); alturas.AddRange(v.Alturas); rocas.AddRange(v.Rocas);
            a = new Atrezzo(1000 + tema.Length * 31 + tema[0]);
            azar = new System.Random(77 + tema[0] * 13 + tema.Length);
            Reservar(arena);
            CartelesDeUnaCara(arena);
            BuscarTechos(arena);
            Absorber(arena);
            foreach (var p in paredes) Fachada(p, tema);
            for (int i = 0; i < techos.Count; i++) Techo(techos[i], alturas[i]);
            Lugar(tema);
            var raiz = new GameObject("Decorado").transform;
            raiz.SetParent(arena, false);
            a.Lienzo.Emitir(raiz);
            RegistrarTechos();
            Debug.Log($"[Zombis] vestuario {tema}: {a.Lienzo.Piezas} piezas en {a.Lienzo.Dibujos} mallas");
        }

        // ------------------------------------------------------------ interiores (sub35)
        // "Si el jugador esta dentro de una casa, ocultar el techo": los techos de estos niveles son chapas sin choque (no las ve ningun rayo), asi
        // que se REGISTRAN: cada chapa "Techo..." queda con un TechoOcultable cuya zona es la casa de abajo, y el decorado que va encima o cuelga
        // de ella sale en mallas propias (Lienzo.GrupoDe) que se ocultan a la par. Lo evalua SP.Presentation.ControladorDeInteriores.
        public const float AltoDeCasa = 4.6f, CuelgaHasta = 0.9f, SobreElTecho = 8f, BordeDelTecho = 0.5f;
        static readonly List<MeshRenderer> chapas = new List<MeshRenderer>();
        public static IReadOnlyList<MeshRenderer> Chapas => chapas;

        public static bool EsChapaDeTecho(MeshRenderer r)
        {
            if (r == null || !r.enabled || !r.name.StartsWith("Techo", System.StringComparison.Ordinal) || r.name == "TechoDeFondo") return false;
            if (r.GetComponent<Collider>() != null) return false;   // un techo con choque lo encuentra el rayo del controlador
            var b = r.bounds;
            return b.size.y <= 0.6f && b.size.x >= 2f && b.size.z >= 2f;
        }

        static Transform arenaDeLosTechos;
        static void BuscarTechos(Transform arena)
        {
            arenaDeLosTechos = arena;
            chapas.Clear();
            foreach (var r in arena.GetComponentsInChildren<MeshRenderer>(false)) if (EsChapaDeTecho(r)) chapas.Add(r);
            a.Lienzo.GrupoDe = TechoDelLugar;
        }

        // 1 + indice de la chapa sobre la que esta (o de la que cuelga) una pieza de decorado; 0 si no es de ningun techo.
        static int TechoDelLugar(Vector3 p)
        {
            for (int i = 0; i < chapas.Count; i++)
            {
                var b = chapas[i].bounds;
                if (p.x < b.min.x + BordeDelTecho || p.x > b.max.x - BordeDelTecho || p.z < b.min.z + BordeDelTecho || p.z > b.max.z - BordeDelTecho) continue;
                if (p.y >= b.min.y - CuelgaHasta && p.y <= b.max.y + SobreElTecho) return i + 1;
            }
            return 0;
        }

        // Volumen de la casa bajo una chapa: del piso a la cara de abajo, hasta el eje de las paredes (la chapa vuela 0,2 m).
        public static Bounds ZonaBajo(Bounds chapa)
        {
            var z = new Bounds();
            z.SetMinMax(new Vector3(chapa.min.x + 0.2f, chapa.min.y - AltoDeCasa, chapa.min.z + 0.2f), new Vector3(chapa.max.x - 0.2f, chapa.min.y, chapa.max.z - 0.2f));
            return z;
        }

        static void RegistrarTechos()
        {
            var piezas = new List<Renderer>();
            // Piezas sueltas sin choque que el constructor del nivel puso sobre la chapa (faldones de teja, cumbreras): se van con ella.
            var sueltas = new List<MeshRenderer>();
            if (chapas.Count > 0)
                foreach (var r in arenaDeLosTechos.GetComponentsInChildren<MeshRenderer>(false))
                    if (r.enabled && !chapas.Contains(r) && r.GetComponent<Collider>() == null && r.GetComponentInParent<Rigidbody>() == null && !r.name.StartsWith("Atrezzo_", System.StringComparison.Ordinal)) sueltas.Add(r);
            for (int i = 0; i < chapas.Count; i++)
            {
                piezas.Clear();
                piezas.Add(chapas[i]);
                foreach (var par in a.Lienzo.EmitidosPorGrupo) if (par.Key == i + 1) piezas.Add(par.Value);
                var cb = chapas[i].bounds;
                foreach (var r in sueltas)
                {
                    var b = r.bounds; var c = b.center;
                    if (c.x < cb.min.x - 0.6f || c.x > cb.max.x + 0.6f || c.z < cb.min.z - 0.6f || c.z > cb.max.z + 0.6f) continue;
                    if (b.min.y >= cb.min.y - 0.3f && b.min.y <= cb.max.y + SobreElTecho && b.size.x < 40f && b.size.z < 40f) piezas.Add(r);
                }
                var t = chapas[i].GetComponent<SP.Presentation.TechoOcultable>();
                if (t == null) t = chapas[i].gameObject.AddComponent<SP.Presentation.TechoOcultable>();
                t.Definir(ZonaBajo(chapas[i].bounds), piezas.ToArray());
                SP.Presentation.TechoOcultable.Registrar(t);
            }
            a.Lienzo.GrupoDe = null;
        }

        // Carteles, cosas que se usan y puertas: el decorado no los tapa.
        static void Reservar(Transform arena)
        {
            foreach (var t in arena.GetComponentsInChildren<TextMeshPro>(true))
            {
                int largo = 1;
                foreach (var linea in t.text.Split('\n')) largo = Mathf.Max(largo, linea.Length);
                a.Reservar(t.transform.position, Mathf.Min(5f, largo * t.fontSize * 0.028f) + 0.3f);
            }
            foreach (Transform t in arena.parent != null ? arena.parent : arena.root) if (t != arena) a.Reservar(t.position, 1.4f);
            foreach (var go in arena.gameObject.scene.GetRootGameObjects())
                if (go.transform != arena && go.name != "Camara" && go.transform.position != Vector3.zero) a.Reservar(go.transform.position, 1.4f);
            foreach (var p in arena.GetComponentsInChildren<PuertaZombi>(true)) a.Reservar(p.transform.position, 2.2f);
        }

        // Un cartel se lee solo de frente: el material de TMP dibuja las dos caras y por detras salia en espejo.
        static readonly Dictionary<Material, Material> unaCara = new Dictionary<Material, Material>();
        static void CartelesDeUnaCara(Transform arena)
        {
            foreach (var t in arena.GetComponentsInChildren<TextMeshPro>(true))
            {
                if (!carteles.Contains(t)) { carteles.Add(t); alturasDeCartel.Add(t.transform.position.y); }
                var m = t.fontSharedMaterial;
                if (m == null || !m.HasProperty("_CullMode") || m.GetFloat("_CullMode") == 2f) continue;
                if (!unaCara.TryGetValue(m, out var copia) || copia == null)
                {
                    unaCara[m] = copia = new Material(m) { name = m.name + " (una cara)" };
                    copia.SetFloat("_CullMode", 2f);
                }
                t.fontSharedMaterial = copia;
            }
        }

        // De cerca un cartel grande no entra en la vista (se leia "ANT" o "MANUAL"): se achica y baja al arrimarse.
        public const float DistanciaPlenaDeCartel = 2.8f, DistanciaBajadoDelTodo = 1.8f, CartelMinimo = 0.45f;
        static readonly List<TextMeshPro> carteles = new List<TextMeshPro>();
        static readonly List<float> alturasDeCartel = new List<float>();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void OlvidarCarteles() { carteles.Clear(); alturasDeCartel.Clear(); unaCara.Clear(); }

        public static float EscalaDeCartel(float distancia) => Mathf.Clamp(distancia / DistanciaPlenaDeCartel, CartelMinimo, 1f);

        // Altura a la que se dibuja un cartel puesto en 'alto' visto desde 'ojos' a 'distancia' (en planta): nunca sube.
        public static float AlturaDeCartel(float alto, float ojos, float distancia)
        {
            float tope = ojos + Mathf.Max(0.3f, distancia * 0.42f);
            return alto <= tope ? alto : Mathf.Lerp(alto, tope, Mathf.InverseLerp(DistanciaPlenaDeCartel, DistanciaBajadoDelTodo, distancia));
        }

        public static void AjustarCarteles(Vector3 ojos)
        {
            for (int i = carteles.Count - 1; i >= 0; i--)
            {
                var t = carteles[i];
                if (t == null) { carteles.RemoveAt(i); alturasDeCartel.RemoveAt(i); continue; }
                var d = t.transform.position - ojos; d.y = 0f;
                float m = d.magnitude, k = EscalaDeCartel(m);
                var p = t.transform.position;
                float y = AlturaDeCartel(alturasDeCartel[i], ojos.y, m);
                if (Mathf.Abs(p.y - y) > 0.005f) t.transform.position = new Vector3(p.x, y, p.z);
                if (Mathf.Abs(t.transform.localScale.x - k) > 0.005f) t.transform.localScale = new Vector3(k, k, k);
            }
        }

        // Las piezas sueltas que ya habia (sin choque y que nadie mueve) pasan al mismo lienzo: cientos de dibujos menos.
        static readonly HashSet<string> Sueltas = new HashSet<string>
        {
            "Cornisa", "Zocalo", "Ventana", "Alfeizar", "Tabla", "Cristal", "Costra", "Papel", "Linea", "Borde", "Junta", "Bolsa",
            "Herramienta", "Frasco", "Pua", "Durmiente", "Riel", "Charco", "Liston", "Aro", "Marco", "Franja", "Lama", "Nervio",
            "CasaDeFondo", "TechoDeFondo", "Sierra", "Vara", "Matorral", "Chapa", "Poste", "Brazo", "Columna", "Cono", "Base",
            "Zona", "Carpeta", "Estalactita", "Gota", "Bordo", "Arbol", "Contrafuerte", "Brida", "Roca", "Piedra", "Monticulo"
        };

        static void Absorber(Transform arena)
        {
            var fuera = new List<GameObject>();
            foreach (Transform t in arena)
            {
                if (!Sueltas.Contains(t.name) || t.childCount > 0) continue;
                var r = t.GetComponent<MeshRenderer>(); var f = t.GetComponent<MeshFilter>();
                if (r == null || f == null || f.sharedMesh == null || !r.enabled || t.GetComponent<Collider>() != null || t.GetComponents<MonoBehaviour>().Length > 0) continue;
                var m = r.sharedMaterial;
                if (m == null || m.IsKeywordEnabled("_EMISSION") || r.sharedMaterials.Length != 1 || f.sharedMesh.subMeshCount != 1) continue;
                var s = m.HasProperty("_Smoothness") && m.GetFloat("_Smoothness") > 0.4f ? S.Brillo : S.Mate;
                a.Lienzo.Sumar(f.sharedMesh, t.localToWorldMatrix, m.color, s);
                fuera.Add(t.gameObject);
            }
            foreach (var go in fuera) { if (Application.isPlaying) Object.Destroy(go); else Object.DestroyImmediate(go); }
        }

        // ------------------------------------------------------------ paredes
        static void Fachada(ParedVestida p, string tema)
        {
            var d = p.B - p.A; float largo = d.magnitude;
            if (largo < 0.6f) return;
            var eje = d / largo;
            bool pueblo = p.Ventanas;
            // Punto de la cara 'n' de la pared: s a lo largo, altura y, cuanto sobresale.
            Vector3 P(Vector3 n, float s, float y, float sale) => p.A + eje * s + n * (0.2f + sale) + Vector3.up * y;
            Vector3 Medida(float a0, float alto, float fondo) => Mathf.Abs(eje.x) > 0.5f ? V(a0, alto, fondo) : V(fondo, alto, a0);
            var claro = Color.Lerp(p.Color, C(0.8f, 0.78f, 0.72f), 0.35f);
            var sombra = Tono(p.Color, 0.6f);

            // remate: albardillas desparejas para que el borde de arriba no sea una regla
            for (float s = 0.45f; s < largo - 0.3f; s += 0.9f)
                if (N(7) != 0) a.Caja(P(p.Dentro, s, p.Alto + 0.2f + (N(4) == 0 ? 0.04f : 0f), -0.2f), Medida(0.78f, R(0.07f, 0.16f), 0.5f), claro);

            if (pueblo)
            {
                Ventanas(p, eje, largo, claro, sombra, tema);
                if (p.Alto > 3.5f) Tejado(p, eje, largo);
            }

            int caras = pueblo ? 1 : 2;
            for (int k = 0; k < caras; k++)
            {
                var n = k == 0 ? p.Dentro : -p.Dentro;
                // zocalo y pilares
                a.Caja(P(n, largo * 0.5f, 0.3f, 0.015f), Medida(largo, 0.6f, 0.04f), sombra);
                if (!pueblo)
                {
                    for (float s = 0.2f; s < largo; s += 3.6f)
                    {
                        if (!a.Libre(P(n, s, 1.6f, 0f))) continue;
                        a.Caja(P(n, s, p.Alto * 0.5f, 0.05f), Medida(0.34f, p.Alto, 0.14f), Tono(p.Color, 0.8f));
                        a.Caja(P(n, s, p.Alto - 0.12f, 0.08f), Medida(0.46f, 0.18f, 0.2f), claro);
                    }
                    a.Caja(P(n, largo * 0.5f, p.Alto - 0.55f, 0.02f), Medida(largo, 0.08f, 0.05f), claro);
                }
                // manchas y revoque saltado con ladrillos a la vista
                for (float s = R(0.6f, 2.5f); s < largo - 0.8f; s += R(2.2f, 4.5f))
                {
                    float y = R(0.7f, p.Alto - 0.8f);
                    if (!a.Libre(P(n, s, y, 0f))) continue;
                    if (pueblo || N(2) == 0)
                        for (int fila = 0; fila < 4; fila++)
                            for (int i = 0; i < 3 - fila / 2; i++)
                                a.Caja(P(n, s + i * 0.25f + (fila % 2) * 0.12f - 0.3f, 0.66f + fila * 0.11f, 0.008f), Medida(0.22f, 0.09f, 0.012f), C(R(0.45f, 0.6f), 0.26f, 0.19f));
                    else
                        for (int i = 0; i < 3; i++)
                            a.Caja(P(n, s + R(-0.4f, 0.4f), y + R(-0.3f, 0.3f), 0.004f + i * 0.001f), Medida(R(0.3f, 0.8f), R(0.2f, 0.6f), 0.006f), Tono(p.Color, R(0.72f, 1.18f)));
                }
                // cosas colgadas segun el lugar
                for (float s = 1.4f; s < largo - 1f; s += 4.1f)
                {
                    float s2 = s + R(-0.5f, 0.5f);
                    if (pueblo) s2 = Hueco(largo, s2);
                    var q = P(n, s2, 1.55f, 0.02f);
                    if (!a.Libre(q, 0.3f)) continue;
                    Colgado(tema, q, n, eje, p.Alto, pueblo);
                }
                // desagote
                if (largo > 3f && a.Libre(P(n, 0.35f, 1.5f, 0f)))
                {
                    var metal = C(0.35f, 0.37f, 0.4f);
                    a.Vara(P(n, 0.35f, 0.25f, 0.07f), P(n, 0.35f, p.Alto + 0.05f, 0.07f), 0.05f, metal, 6);
                    a.Vara(P(n, 0.35f, 0.25f, 0.07f), P(n, 0.35f, 0.1f, 0.22f), 0.05f, metal, 6);
                    for (float y = 0.9f; y < p.Alto; y += 1.2f) a.Caja(P(n, 0.35f, y, 0.06f), Medida(0.14f, 0.04f, 0.1f), C(0.14f, 0.14f, 0.16f));
                }
                // lo que se junta al pie
                for (float s = 1f; s < largo - 0.6f; s += 2.4f)
                {
                    var q = P(n, s + R(-0.5f, 0.5f), 0f, 0.35f);
                    if (a.Libre(q, 0.4f)) AlPie(tema, q, n, eje);
                }
            }
        }

        // Corre 's' al hueco entre dos ventanas.
        static float Hueco(float largo, float s)
        {
            int n = Mathf.FloorToInt((largo - 1f) / 2.6f);
            if (n < 2) return s;
            float primero = (largo - (n - 1) * 2.6f) * 0.5f;
            int i = Mathf.Clamp(Mathf.RoundToInt((s - primero - 1.3f) / 2.6f), 0, n - 2);
            return primero + i * 2.6f + 1.3f;
        }

        static void Ventanas(ParedVestida p, Vector3 eje, float largo, Color claro, Color sombra, string tema)
        {
            var dentro = p.Dentro;
            var giro = V(0, Rumbo(dentro), 0);
            var lado = Quaternion.Euler(giro) * Vector3.right;
            int n = Mathf.FloorToInt((largo - 1f) / 2.6f);
            var postigo = N(2) == 0 ? C(0.22f, 0.36f, 0.3f) : C(0.42f, 0.25f, 0.18f);
            for (int i = 0; i < n; i++)
            {
                var c = p.A + eje * ((largo - (n - 1) * 2.6f) * 0.5f + i * 2.6f) + dentro * 0.25f;
                for (float y = 1.6f; y < p.Alto - 0.8f; y += 2.3f)
                {
                    var q = c + Vector3.up * y;
                    a.Caja(q + Vector3.up * 0.64f + dentro * 0.02f, V(1.35f, 0.14f, 0.12f), claro, giro);
                    foreach (float x in new[] { -0.59f, 0f, 0.59f }) a.Caja(q + lado * x, V(x == 0f ? 0.05f : 0.09f, 1.14f, 0.05f), claro, giro);
                    a.Caja(q + Vector3.up * 0.06f, V(1.14f, 0.05f, 0.05f), claro, giro);
                    if (N(3) == 0)
                        foreach (float x in new[] { -0.9f, 0.9f })
                        {
                            float tuerto = N(5) == 0 ? 9f : 0f;
                            a.Caja(q + lado * x, V(0.52f, 1.14f, 0.05f), postigo, V(0, giro.y, tuerto));
                            for (int k = -2; k <= 2; k++) a.Caja(q + lado * x + Vector3.up * k * 0.2f + dentro * 0.035f, V(0.44f, 0.04f, 0.02f), Tono(postigo, 0.7f), V(0, giro.y, tuerto));
                        }
                    if (y < 2f && p.Alto > 3.9f && N(5) == 0 && a.Libre(q + Vector3.up * 0.9f, 0.5f))
                        a.Toldo(q + Vector3.up * 0.95f - dentro * 0.04f, dentro, 1.7f, N(2) == 0 ? C(0.6f, 0.18f, 0.14f) : C(0.18f, 0.38f, 0.45f));
                    if (y > 2f && N(5) == 0)
                    {
                        a.Caja(q + Vector3.down * 0.68f + dentro * 0.22f, V(1.5f, 0.09f, 0.5f), sombra, giro);
                        for (int k = -3; k <= 3; k++) a.Vara(q + lado * k * 0.24f + dentro * 0.44f + Vector3.down * 0.66f, q + lado * k * 0.24f + dentro * 0.44f + Vector3.down * 0.05f, 0.014f, C(0.14f, 0.14f, 0.16f), 4);
                        a.Caja(q + dentro * 0.44f + Vector3.down * 0.04f, V(1.5f, 0.05f, 0.05f), C(0.14f, 0.14f, 0.16f), giro);
                    }
                }
                if (i < n - 1 && N(4) == 0 && p.Alto > 3.6f)
                {
                    var h = c + eje * 1.3f + Vector3.up * R(2.5f, p.Alto - 0.7f) - dentro * 0.06f;
                    if (a.Libre(h, 0.4f)) a.Aire(h, dentro);
                }
            }
        }

        // El fondo del edificio: losa o faldon de tejas con lo que suele haber arriba.
        static void Tejado(ParedVestida p, Vector3 eje, float largo)
        {
            var atras = -p.Dentro;
            var giro = V(0, Rumbo(p.Dentro), 0);
            var centro = (p.A + p.B) * 0.5f;
            if (N(2) == 0)
            {
                var teja = N(2) == 0 ? C(0.5f, 0.24f, 0.18f) : C(0.3f, 0.33f, 0.38f);
                var pie = centro + atras * 0.2f + Vector3.up * (p.Alto + 0.2f);
                a.Caja(pie + atras * 1.2f + Vector3.up * 0.55f, V(largo, 0.12f, 2.7f), teja, V(25f, giro.y, 0f));
                for (float s = -largo * 0.5f + 0.3f; s < largo * 0.5f; s += 0.6f)
                    a.Caja(pie + eje * s + atras * 1.2f + Vector3.up * 0.63f, V(0.1f, 0.07f, 2.7f), Tono(teja, 0.75f), V(25f, giro.y, 0f));
                a.Vara(p.A + atras * 2.6f + Vector3.up * (p.Alto + 1.4f), p.B + atras * 2.6f + Vector3.up * (p.Alto + 1.4f), 0.1f, Tono(teja, 0.6f));
                if (largo > 3f) a.Chimenea(centro + eje * R(-largo * 0.35f, largo * 0.35f) + atras * 1.6f + Vector3.up * (p.Alto + 0.5f));
            }
            else
            {
                a.Caja(centro + atras * 1.5f + Vector3.up * (p.Alto - 0.05f), V(largo, 0.2f, 2.7f), C(0.2f, 0.19f, 0.19f), giro, S.Mate);
                for (float s = 1f; s < largo - 0.6f; s += R(2.6f, 4.4f))
                {
                    var q = p.A + eje * s + atras * R(0.8f, 2f) + Vector3.up * (p.Alto + 0.05f);
                    switch (N(5))
                    {
                        case 0: a.TanqueDeTecho(q, R(0.45f, 0.65f)); break;
                        case 1: a.Antena(q, R(1.4f, 2.6f)); break;
                        case 2: a.Parabolica(q, Rumbo(p.Dentro) + R(-60f, 60f)); break;
                        case 3: a.Ventilacion(q); break;
                        default: a.Chimenea(q); break;
                    }
                }
            }
        }

        static void Techo(Vector4 t, float alto)
        {
            float x0 = t.x, z0 = t.y, x1 = t.z, z1 = t.w;
            bool enX = x1 - x0 < z1 - z0;
            var viga = C(0.34f, 0.24f, 0.16f);
            float corto = enX ? x1 - x0 : z1 - z0, medio = enX ? (x0 + x1) * 0.5f : (z0 + z1) * 0.5f;
            for (float s = (enX ? z0 : x0) + 1f; s < (enX ? z1 : x1) - 0.5f; s += 1.8f)
                a.Caja(enX ? V(medio, alto - 0.18f, s) : V(s, alto - 0.18f, medio), enX ? V(corto, 0.16f, 0.16f) : V(0.16f, 0.16f, corto), viga);
            var centro = V((x0 + x1) * 0.5f, alto - 0.25f, (z0 + z1) * 0.5f);
            a.Colgante(centro + V((x1 - x0) * 0.2f, 0, (z1 - z0) * 0.15f), 0.45f, C(0.9f, 0.7f, 0.4f));
            a.Caneria(0.06f, C(0.4f, 0.42f, 0.44f), V(x0 + 0.5f, alto - 0.35f, z0 + 0.5f), V(x1 - 0.5f, alto - 0.35f, z0 + 0.5f), V(x1 - 0.5f, alto - 0.35f, z1 - 0.5f));
            a.Ventilacion(V(x0 + 1.2f, alto + 0.08f, z0 + 1.2f));
            a.Antena(V(x1 - 1f, alto + 0.08f, z1 - 1f), 2.2f);
            if (corto > 6f) a.TanqueDeTecho(V(x1 - 2.2f, alto + 0.08f, z0 + 2f), 0.6f);
        }

        // ------------------------------------------------------------ lo que va en la pared y al pie, segun el lugar
        static void Colgado(string tema, Vector3 q, Vector3 n, Vector3 eje, float alto, bool pueblo)
        {
            var oscuro = C(0.14f, 0.14f, 0.16f);
            switch (N(tema == "mina" ? 2 : 7))
            {
                case 0:
                    a.Tablero(q, n);
                    break;
                case 1:
                    if (tema == "mina" || tema == "archivo" || tema == "represa" || tema == "olas_represa") { a.Valvula(q + V(0, -0.3f, 0), n, C(0.7f, 0.16f, 0.1f)); a.Caneria(0.07f, C(0.35f, 0.42f, 0.45f), q + n * 0.06f + V(0, -0.3f, 0) - eje * 1.6f, q + n * 0.06f + V(0, -0.3f, 0) + eje * 1.6f); }
                    else a.Grafiti(q + V(0, 0.1f, 0), n, N(2) == 0 ? C(0.75f, 0.14f, 0.12f) : C(0.85f, 0.86f, 0.8f));
                    break;
                case 2: case 3:
                    for (int i = 0; i <= N(3); i++) a.Afiche(q + eje * (i * 0.7f - 0.5f) + V(0, R(-0.12f, 0.12f), 0) + n * (0.002f * i), n);
                    break;
                case 4:
                    if (alto < 3f) break;
                    var y = V(0, 1.05f, 0);
                    a.Caja(q + y + n * 0.06f, V(0.14f, 0.2f, 0.14f), oscuro);
                    a.Vara(q + y + n * 0.06f, q + y + n * 0.3f + V(0, 0.08f, 0), 0.02f, oscuro, 4);
                    a.Cono(q + y + n * 0.34f, 0.12f, 0.05f, 0.12f, oscuro, 8);
                    a.Cono(q + y + n * 0.34f + V(0, -0.09f, 0), 0.06f, 0.05f, 0.07f, C(0.95f, 0.72f, 0.35f), 8, default, S.Luz);
                    break;
                case 5:
                    if (tema == "cuenca" || tema == "cordon" || tema == "via") a.Escalera(V(q.x, 0, q.z) - n * 0.02f, alto + 0.4f, n, C(0.55f, 0.3f, 0.15f));
                    else a.Hiedra(V(q.x, 0, q.z), n, R(1.2f, Mathf.Max(1.3f, alto - 0.3f)));
                    break;
                default:
                    a.Cable(q - eje * 1.8f + V(0, alto - 1.7f, 0) + n * 0.05f, q + eje * 1.8f + V(0, alto - 1.9f, 0) + n * 0.05f, R(0.15f, 0.5f));
                    a.Caja(q + V(0, alto - 1.8f, 0) + n * 0.04f, V(0.18f, 0.18f, 0.18f), oscuro);
                    break;
            }
        }

        static void AlPie(string tema, Vector3 q, Vector3 n, Vector3 eje)
        {
            float giro = Rumbo(n) + 90f;
            var verde = C(0.36f, 0.45f, 0.22f); var seco = C(0.58f, 0.5f, 0.28f);
            bool seca = tema == "cuenca" || tema == "via" || tema == "cordon" || tema == "olas_playa";
            if (tema != "mina" && tema != "archivo" && N(2) == 0) a.Mata(q - n * 0.2f + eje * R(-0.6f, 0.6f), R(0.18f, 0.42f), seca ? seco : verde);
            var madera = C(0.45f, 0.31f, 0.18f); var carton = C(0.6f, 0.46f, 0.28f); var sal = C(0.86f, 0.88f, 0.9f);
            int que = N(16);
            if (tema == "mina")
            {
                if (que < 3) a.Escombros(q, 0.5f, C(0.42f, 0.36f, 0.32f));
                else if (que == 3) a.Tablas(q);
                else if (que == 4) a.Tambor(q, C(0.5f, 0.28f, 0.14f));
                else if (que == 5) a.Cristales(q - n * 0.15f, R(0.14f, 0.3f), C(0.45f, 0.75f, 0.85f));
                else if (que == 6) a.Pila(q, giro, madera);
                else for (int i = 0; i < 4; i++) a.Piedra(q + eje * R(-0.8f, 0.8f) + n * R(-0.2f, 0.1f) + V(0, 0.08f, 0), R(0.08f, 0.2f), C(0.4f, 0.34f, 0.3f));
                return;
            }
            switch (que)
            {
                case 0: if (tema == "cuenca") a.Cristales(q - n * 0.15f, R(0.15f, 0.35f), sal, false); else a.Bolsas(q, 2 + N(4)); break;
                case 1: a.Tambor(q, N(2) == 0 ? C(0.18f, 0.36f, 0.55f) : C(0.52f, 0.28f, 0.14f), N(4) == 0); break;
                case 2: a.Caja3(q, R(0.35f, 0.6f), giro + R(-20f, 20f), tema == "pueblo" || tema == "archivo" ? carton : madera); break;
                case 3: a.Escombros(q, 0.55f, C(0.45f, 0.43f, 0.4f)); break;
                case 4:
                    if (tema == "cordon" || tema == "represa") a.Sacos(q, giro, 3, C(0.6f, 0.52f, 0.34f));
                    else if (tema == "cuenca") a.Sacos(q, giro, 3, sal);
                    else if (tema == "pueblo" || tema == "olas_estacion") a.Bicicleta(q - n * 0.05f, giro, N(2) == 0 ? C(0.66f, 0.17f, 0.12f) : C(0.18f, 0.36f, 0.55f));
                    else a.Neumaticos(q, 1 + N(3));
                    break;
                case 5: a.Bidon(q, giro + R(-30f, 30f), C(0.66f, 0.17f, 0.12f)); a.Bidon(q + eje * 0.42f, giro, C(0.36f, 0.4f, 0.22f)); break;
                case 6:
                    if (tema == "pueblo" || tema == "olas_estacion") { a.Cono(q + V(0, 0.2f, 0), 0.22f, 0.3f, 0.4f, C(0.62f, 0.3f, 0.2f), 9); a.Arbusto(q + V(0, 0.32f, 0), 0.24f, verde); }
                    else if (tema == "cordon") a.Valija(q, giro, C(0.35f, 0.22f, 0.14f));
                    else if (tema == "archivo") a.Silla(q + n * 0.2f, R(0f, 360f), C(0.3f, 0.32f, 0.36f), N(2) == 0);
                    else a.Pallet(q, giro, 1 + N(3));
                    break;
                case 7: a.Matafuego(q - n * 0.2f); break;
                case 8: if (seca) a.Arbusto(q, R(0.2f, 0.36f), seco); else a.Tablas(q); break;
            }
        }
    }
}
