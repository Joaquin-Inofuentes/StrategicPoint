using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using SP.Core;
using SP.Efectos;

namespace SP.Vehicles
{
    // Desgaste visible y progresivo de un vehiculo (propio, aliado o enemigo): manchas de hollin, humo, chispas y fuego segun la vida.
    // Las manchas son la misma malla del casco dibujada otra vez con SP/Hollin (quedan pegadas a la superficie); humo, fuego y chispas
    // son tres ParticleSystem compartidos por todos los vehiculos, con tope fijo. Todo se arma en la carga (Precargar): sano no cuesta
    // nada y dañado solo emite, sin basura (WebGL).
    public sealed class DesgasteVisual : MonoBehaviour
    {
        public const string Prefijo = "Desgaste";
        // Fraccion de vida por debajo de la cual aparece cada tramo.
        public const float UmbralManchas = 0.75f, UmbralHumo = 0.55f, UmbralChispas = 0.35f, UmbralFuego = 0.2f;
        public const int MaxPiezasConHollin = 6, MaxHumo = 240, MaxFuego = 200, MaxChispas = 120;
        // La carcasa arde un rato y despues queda humeando.
        public const float SegundosDeFuegoDestruido = 8f;
        // Mas lejos que esto de la camara no emite (las laminas de capturas la agrandan).
        public static float DistanciaDeAnimacion = 220f;

        public static int TramoDe(float f) => f >= UmbralManchas ? 0 : f >= UmbralHumo ? 1 : f >= UmbralChispas ? 2 : f >= UmbralFuego ? 3 : 4;

        // De donde sale la vida (0..1) si nadie llama a Poner: el vehiculo del juego clasico.
        public Func<float> Fuente;
        public int Tramo { get; private set; }
        public float Fraccion { get; private set; } = 1f;
        public bool Armado => armado;

        bool armado, propio;
        Bounds caja;                 // del cuerpo, en el espacio local del vehiculo
        readonly List<MeshRenderer> hollin = new List<MeshRenderer>(MaxPiezasConHollin);
        float escala = 1f, proximaLectura, destruidoHace, deHumo, deFuego, deChispa;
        Vector3 antes, velocidad;
        bool huboCuadro;
        uint semilla = 2463534242u;

        static Material[] matBase;       // hollin leve, medio y fuerte
        static ParticleSystem humo, fuego, chispas;

        public static DesgasteVisual De(Transform t, bool propio = false)
        {
            if (t == null) return null;
            var d = t.GetComponent<DesgasteVisual>();
            if (d == null) { d = t.gameObject.AddComponent<DesgasteVisual>(); d.propio = propio; }
            return d;
        }

        // Crea durante la carga las piezas, materiales y emisores: en la partida el daño solo los prende, sin tiron al primer golpe.
        // Llamarla con el vehiculo ya modelado; repetirla no cuesta nada.
        public static DesgasteVisual Precargar(Transform t, bool propio = false)
        {
            var d = De(t, propio);
            if (d != null) { d.Armar(); Emisores(); }
            return d;
        }

        public void Poner(float fraccion)
        {
            Fraccion = Mathf.Clamp01(fraccion);
            if (Fraccion > 0f) destruidoHace = 0f;
            int tramo = TramoDe(Fraccion);
            if (tramo == Tramo) return;
            Tramo = tramo;
            if (tramo > 0) Armar();
            if (!armado) return;
            int nivel = Mathf.Min(tramo, 3) - 1;
            foreach (var r in hollin)
            {
                if (r == null) continue;
                r.enabled = tramo > 0;
                if (tramo > 0) r.sharedMaterials = Materiales(nivel, r.sharedMaterials.Length);
            }
            if (tramo < 2) deHumo = deFuego = deChispa = 0f;
        }

        // Cuanto hay de cada cosa ahora: piezas manchadas, humo y fuego (particulas por segundo) y chispas.
        public int Activos(string clase)
        {
            if (!armado) return 0;
            bool arde = Fraccion > 0f || destruidoHace < SegundosDeFuegoDestruido;
            if (clase == "manchas") { int n = 0; foreach (var r in hollin) if (r != null && r.enabled) n++; return n; }
            if (clase == "humo") return Tramo < 2 ? 0 : Tramo == 2 ? 5 : 9;
            if (clase == "chispas") return Tramo < 3 || !arde ? 0 : 7;
            return Tramo < 4 || !arde ? 0 : 24;
        }

        public static int ParticulasVivas => (humo != null ? humo.particleCount : 0) + (fuego != null ? fuego.particleCount : 0) + (chispas != null ? chispas.particleCount : 0);

        static void Emisores()
        {
            if (humo != null && fuego != null && chispas != null) return;
            var raiz = new GameObject("SP_Desgaste").transform;
            var disco = EmisorDeVehiculo.Disco;
            humo = Sistema(raiz, new RecetaDeParticulas { Nombre = "HumoDeDesgaste", Maximo = MaxHumo, VidaMin = 1.1f, VidaMax = 1.7f, TamanoMin = 0.5f, TamanoMax = 0.8f, CrecimientoFinal = 2.6f, Textura = disco });
            fuego = Sistema(raiz, new RecetaDeParticulas { Nombre = "FuegoDeDesgaste", Maximo = MaxFuego, VidaMin = 0.25f, VidaMax = 0.55f, TamanoMin = 0.45f, TamanoMax = 0.8f, CrecimientoFinal = 0.25f, Aditivo = true, Textura = disco });
            chispas = Sistema(raiz, new RecetaDeParticulas { Nombre = "ChispasDeDesgaste", Maximo = MaxChispas, VidaMin = 0.25f, VidaMax = 0.55f, TamanoMin = 0.05f, TamanoMax = 0.1f, Color = new Color(1f, 0.85f, 0.4f), Aditivo = true, Estirada = true, Gravedad = 1f });
        }

        static ParticleSystem Sistema(Transform padre, RecetaDeParticulas r)
        {
            r.Bucle = true;
            var s = FabricaDeParticulas.Crear(padre, r);
            s.Play();
            return s;
        }

        static Material[] Materiales(int nivel, int submallas)
        {
            submallas = Mathf.Clamp(submallas, 1, 4);
            if (matBase == null || matBase[0] == null)
            {
                var sombreador = RecursosCache.Cargar<Shader>("Shaders/SP_Hollin");
                matBase = new Material[3];
                for (int i = 0; i < 3; i++)
                {
                    matBase[i] = new Material(sombreador) { name = "SP_Hollin" + i, hideFlags = HideFlags.HideAndDontSave };
                    matBase[i].SetFloat("_Cantidad", 0.3f + 0.3f * i);
                }
            }
            var lista = new Material[submallas];
            for (int i = 0; i < submallas; i++) lista[i] = matBase[Mathf.Clamp(nivel, 0, 2)];
            return lista;
        }

        bool EsAjena(Transform t)
        {
            for (; t != null && t != transform; t = t.parent)
                if (t.name.StartsWith("Rombo", StringComparison.Ordinal) || t.name.Contains("Barra") || t.name.Contains("Minimap") || t.name.Contains("Locator")) return true;
            return false;
        }

        // Orugas y ruedas no se manchan: cambian de forma y giran.
        static bool EsDeRodado(string n) => n.Contains("Oruga") || n.Contains("Rueda") || n.Contains("Llanta") || n.Contains("Wheel") || n.Contains("Track");

        void Armar()
        {
            if (armado) return;
            armado = true;
            var piezas = new List<(MeshFilter f, float area)>();
            foreach (var f in GetComponentsInChildren<MeshFilter>(false))
            {
                var r = f.GetComponent<MeshRenderer>();
                if (r == null || !r.enabled || f.sharedMesh == null || f.name.StartsWith(Prefijo, StringComparison.Ordinal) || EsAjena(f.transform)) continue;
                var s = f.transform.lossyScale;
                var tam = Vector3.Scale(f.sharedMesh.bounds.size, new Vector3(Mathf.Abs(s.x), Mathf.Abs(s.y), Mathf.Abs(s.z)));
                if (Mathf.Max(tam.x, tam.y, tam.z) > 30f) continue;
                piezas.Add((f, tam.x * tam.y + tam.y * tam.z + tam.x * tam.z));
            }
            // Solo el cuerpo: antenas y adornos chicos estiraban la caja y el fuego salia en el aire.
            float mayor = 0f;
            foreach (var p in piezas) mayor = Mathf.Max(mayor, p.area);
            piezas.RemoveAll(p => p.area < mayor * 0.08f);
            piezas.Sort((a, b) => b.area.CompareTo(a.area));

            bool hay = false;
            caja = new Bounds(Vector3.zero, Vector3.one);
            foreach (var (f, _) in piezas)
            {
                var b = f.sharedMesh.bounds;
                for (int i = 0; i < 8; i++)
                {
                    var esquina = b.center + Vector3.Scale(b.extents, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
                    var p = transform.InverseTransformPoint(f.transform.TransformPoint(esquina));
                    if (!hay) { caja = new Bounds(p, Vector3.zero); hay = true; } else caja.Encapsulate(p);
                }
                if (hollin.Count >= MaxPiezasConHollin || EsDeRodado(f.name)) continue;
                // La misma malla, colgada de la pieza: se mueve con ella (la torreta gira con sus manchas).
                var go = new GameObject(Prefijo + "Mancha", typeof(MeshFilter), typeof(MeshRenderer));
                go.transform.SetParent(f.transform, false);
                go.GetComponent<MeshFilter>().sharedMesh = f.sharedMesh;
                var r = go.GetComponent<MeshRenderer>();
                r.sharedMaterials = Materiales(0, f.sharedMesh.subMeshCount);
                r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false;
                r.enabled = false;
                hollin.Add(r);
            }
            var esc = transform.lossyScale;
            var enMundo = Vector3.Scale(caja.size, new Vector3(Mathf.Abs(esc.x), Mathf.Abs(esc.y), Mathf.Abs(esc.z)));
            escala = Mathf.Clamp((enMundo.x + enMundo.z) * 0.16f, 0.35f, 1.8f) * (propio ? 0.6f : 1f);
            semilla = (uint)(name.Length * 397 + 11);
        }

        float Azar(float a, float b)
        {
            semilla ^= semilla << 13; semilla ^= semilla >> 17; semilla ^= semilla << 5;
            return a + (semilla % 1000u) / 1000f * (b - a);
        }

        // Punto sobre el techo del cuerpo (kx, kz en -1..1).
        Vector3 Techo(float kx, float kz) => transform.TransformPoint(caja.center + Vector3.Scale(caja.extents, new Vector3(kx, propio ? 0.2f : 0.75f, kz)));

        // En el vehiculo propio la camara mira por encima: el fuego y el humo salen por los costados para no tapar el blanco.
        float Costado(float a) => !propio ? Azar(-a, a) : (Azar(0f, 1f) < 0.5f ? -1f : 1f) * Azar(0.8f, 1.1f);

        static void Emitir(ParticleSystem s, Vector3 pos, Vector3 vel, float tamano, float vida, Color color) =>
            s.Emit(new ParticleSystem.EmitParams { position = pos, velocity = vel, startSize = tamano, startLifetime = vida, startColor = color, applyShapeToPosition = false }, 1);

        public void Animar(float dt)
        {
            if (!armado) return;
            if (Fraccion <= 0f) destruidoHace += dt;
            var pos = transform.position;
            // Lo que sale de un vehiculo en marcha hereda casi toda su velocidad: deja estela en vez de quedar clavado.
            var v = huboCuadro && dt > 0f ? (pos - antes) / dt : Vector3.zero;
            velocidad = v.sqrMagnitude > 3600f ? Vector3.zero : v;
            antes = pos; huboCuadro = true;
            if (Tramo < 2 || dt <= 0f) return;
            Emisores();
            bool arde = Fraccion > 0f || destruidoHace < SegundosDeFuegoDestruido;

            for (deHumo += dt * Activos("humo"); deHumo >= 1f; deHumo -= 1f)
            {
                float gris = Azar(0.16f, 0.3f);
                Emitir(humo, Techo(Costado(0.3f), Azar(-0.65f, -0.2f)), velocidad * 0.75f + new Vector3(Azar(-0.3f, 0.3f), Azar(1f, 1.7f), Azar(-0.3f, 0.3f)),
                    escala * Azar(0.45f, 0.75f), propio ? Azar(0.5f, 0.8f) : Azar(1.1f, 1.7f), new Color(gris, gris * 0.95f, gris * 0.9f, propio ? 0.45f : 0.7f));
            }
            if (!arde) return;
            for (deFuego += dt * Activos("llamas"); deFuego >= 1f; deFuego -= 1f)
                Emitir(fuego, Techo(Costado(0.55f), Azar(-0.7f, 0.15f)), velocidad + new Vector3(Azar(-0.2f, 0.2f), Azar(0.6f, 1.5f), Azar(-0.2f, 0.2f)),
                    escala * Azar(0.3f, 0.65f) * (propio ? 0.6f : 1f), Azar(0.25f, 0.55f), Azar(0f, 1f) < 0.6f ? new Color(1f, 0.42f, 0.05f, 0.9f) : new Color(1f, 0.75f, 0.15f, 0.9f));
            for (deChispa += dt * Activos("chispas"); deChispa >= 1f; deChispa -= 1f)
                Emitir(chispas, Techo(Azar(-0.8f, 0.8f), Azar(-0.8f, 0.8f)), velocidad + new Vector3(Azar(-2f, 2f), Azar(1f, 3.5f), Azar(-2f, 2f)),
                    escala * Azar(0.05f, 0.1f), Azar(0.25f, 0.55f), new Color(1f, 0.9f, 0.45f, 1f));
        }

        void Update()
        {
            if (Fuente != null && Time.time >= proximaLectura) { proximaLectura = Time.time + 0.2f; Poner(Fuente()); }
            if (Tramo < 2) { huboCuadro = false; return; }
            var cam = CamaraPrincipal.Actual;
            if (cam != null && (cam.transform.position - transform.position).sqrMagnitude > DistanciaDeAnimacion * DistanciaDeAnimacion) { huboCuadro = false; return; }
            Animar(Time.deltaTime);
        }

        void OnDisable() => huboCuadro = false;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { matBase = null; humo = fuego = chispas = null; DistanciaDeAnimacion = 220f; }
    }
}
