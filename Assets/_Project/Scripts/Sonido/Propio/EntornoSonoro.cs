using System.Collections.Generic;
using UnityEngine;

namespace SP.Sonido
{
    public enum Entorno { Exterior, BajoTecho, Interior }

    // sub37: el lugar donde suena algo le pone su cola. Un solo sistema para todos los modos y tambien para el navegador:
    // no usa AudioMixer, AudioReverbZone ni filtros del motor (WebGL no los tiene). La cola es OTRO clip, horneado una vez por
    // (sonido, entorno) con una red de retardos propia, y se reproduce por una voz aparte que se atenua mas despacio que el
    // sonido seco: de lejos llega mas eco que golpe. Sin asignaciones por cuadro: el lugar se consulta por celda de 4 m y se
    // recuerda 2,5 s; hornear reserva memoria solo la primera vez que un sonido suena en un entorno.
    public static class EntornoSonoro
    {
        public static bool Activo = true;
        public static bool ForzarSinFiltros;   // pruebas: comportarse como el navegador
        // AudioLowPassFilter (el filtro de distancia y de oclusion de AudioDirector) no existe en WebGL: ahi se usa el clip apagado.
        public static bool FiltrosNativos => !ForzarSinFiltros && Application.platform != RuntimePlatform.WebGLPlayer;

        // ------------------------------------------------------------ consulta del lugar
        public const float Celda = 4f, Vigencia = 2.5f, AlturaDeTecho = 40f, AlcanceDePared = 14f;
        struct Dato { public Entorno Lugar; public float Hasta; }
        static readonly Dictionary<long, Dato> celdas = new Dictionary<long, Dato>(512);
        static readonly RaycastHit[] golpes = new RaycastHit[8];
        static readonly Vector3[] lados = { Vector3.forward, Vector3.back, Vector3.left, Vector3.right };
        public static int Consultas, Mediciones;   // para medir el costo

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { techos.Clear(); indexado = repasado = false; celdas.Clear(); colas.Clear(); apagados.Clear(); sinCola.Clear(); raiz = null; Consultas = Mediciones = 0; Activo = !SonidosPropios.AntesPorEntorno; ForzarSinFiltros = false;
            Sonadas = 0; cuenta[0] = cuenta[1] = cuenta[2] = 0; conRastro = System.Environment.GetEnvironmentVariable("SP_SONIDO_LOG") == "1"; }

        public static void Olvidar() => celdas.Clear();

        // CONSULTA SIMPLE para otros sistemas: ¿hay techo sobre este punto? (sub35 hace el sistema de interiores; al unir se enchufa aca.)
        public static bool BajoTecho(Vector3 p) => De(p) != Entorno.Exterior;

        public static Entorno De(Vector3 p)
        {
            Consultas++;
            long clave = ((long)Mathf.FloorToInt(p.x / Celda) & 0x1FFFFF) | (((long)Mathf.FloorToInt(p.z / Celda) & 0x1FFFFF) << 21) | (((long)Mathf.FloorToInt(p.y / Celda) & 0xFFFF) << 42);
            float ahora = Time.realtimeSinceStartup;
            if (celdas.TryGetValue(clave, out var d) && d.Hasta > ahora) return d.Lugar;
            if (celdas.Count > 4000) celdas.Clear();
            d.Lugar = Medir(p); d.Hasta = ahora + Vigencia;
            celdas[clave] = d;
            return d.Lugar;
        }

        // Un rayo hacia arriba; solo si hay techo, cuatro a los lados. Techo y tres o mas paredes = interior; techo solo = bajo techo
        // (tunel, galpon abierto, alero); sin techo = exterior.
        public static Entorno Medir(Vector3 p)
        {
            Mediciones++;
            var desde = p + Vector3.up * 0.4f;
            if (!Tapa(desde, Vector3.up, AlturaDeTecho) && !BajoPiezaDeTecho(desde)) return Entorno.Exterior;
            int paredes = 0;
            desde.y += 0.8f;
            for (int i = 0; i < lados.Length; i++) if (Tapa(desde, lados[i], AlcanceDePared)) paredes++;
            return paredes >= 3 ? Entorno.Interior : Entorno.BajoTecho;
        }

        // Muchos niveles dibujan el techo como decorado "Techo..." SIN colisionador (visto en la grabacion de Sal Negra: adentro de
        // la comisaria todo salia "exterior"). Esas piezas se anotan una vez por escena (y otra vez a los 2 s, por los niveles que se
        // arman al empezar); consultar es recorrer una lista corta de cajas, sin rayos ni memoria nueva.
        static readonly List<Bounds> techos = new List<Bounds>(64);
        static bool indexado, repasado;
        static float escenaDesde;
        public static int TechosSinColisionador { get { if (!indexado) Indexar(); return techos.Count; } }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Enganchar()
        {
            UnityEngine.SceneManagement.SceneManager.sceneLoaded -= AlCargar;
            UnityEngine.SceneManagement.SceneManager.sceneLoaded += AlCargar;
        }

        static void AlCargar(UnityEngine.SceneManagement.Scene escena, UnityEngine.SceneManagement.LoadSceneMode modo)
        {
            indexado = repasado = false; escenaDesde = Time.realtimeSinceStartup; celdas.Clear();
        }

        public static void Indexar()
        {
            indexado = true;
            techos.Clear();
            foreach (var r in Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Exclude))
                if (r != null && r.name.StartsWith("Techo", System.StringComparison.Ordinal) && r.GetComponent<Collider>() == null) techos.Add(r.bounds);
        }

        static bool BajoPiezaDeTecho(Vector3 p)
        {
            if (!indexado) Indexar();
            else if (!repasado && Application.isPlaying && Time.realtimeSinceStartup - escenaDesde > 2f) { repasado = true; Indexar(); }
            for (int i = 0; i < techos.Count; i++)
            {
                var b = techos[i];
                if (p.x >= b.min.x && p.x <= b.max.x && p.z >= b.min.z && p.z <= b.max.z && b.max.y > p.y + 0.3f && b.min.y < p.y + AlturaDeTecho) return true;
            }
            return false;
        }

        static bool Tapa(Vector3 desde, Vector3 hacia, float alcance)
        {
            int n = Physics.RaycastNonAlloc(desde, hacia, golpes, alcance, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++)
            {
                var c = golpes[i].collider;
                if (c == null || c.attachedRigidbody != null || c is CharacterController) continue;   // vehiculos, escombros, gente
                if (c.GetComponentInParent<SP.Actors.Soldier>() != null) continue;
                return true;
            }
            return false;
        }

        // ------------------------------------------------------------ la cola horneada
        public const float SecoMaximo = 3.2f;              // lazos y camas no llevan cola
        public const int ColasMaximas = 260;
        public static readonly float[] Nivel = { 0.30f, 0.50f, 0.42f };          // volumen de la cola respecto del seco, por entorno
        public static readonly float[] Lejania = { 2.6f, 2.0f, 1.5f };          // la cola se atenua mas despacio (x distancia minima)
        static readonly Dictionary<AudioClip, AudioClip[]> colas = new Dictionary<AudioClip, AudioClip[]>();
        static readonly Dictionary<AudioClip, AudioClip> apagados = new Dictionary<AudioClip, AudioClip>();
        static readonly HashSet<AudioClip> sinCola = new HashSet<AudioClip>();
        public static int Horneadas => colas.Count;

        static bool Leer(AudioClip clip, out float[] mono)
        {
            mono = null;
            if (clip == null || clip.samples <= 0) return false;
            if (clip.loadState == AudioDataLoadState.Unloaded) clip.LoadAudioData();
            if (clip.loadState != AudioDataLoadState.Loaded) return false;
            int canales = Mathf.Max(1, clip.channels);
            var d = new float[clip.samples * canales];
            if (!clip.GetData(d, 0)) return false;
            if (canales == 1) { mono = d; return true; }
            mono = new float[clip.samples];
            for (int i = 0; i < mono.Length; i++) { float a = 0f; for (int c = 0; c < canales; c++) a += d[i * canales + c]; mono[i] = a / canales; }
            return true;
        }

        public static AudioClip Cola(AudioClip seco, Entorno lugar)
        {
            if (seco == null || sinCola.Contains(seco)) return null;
            if (colas.TryGetValue(seco, out var porLugar) && porLugar[(int)lugar] != null) return porLugar[(int)lugar];
            if (seco.length > SecoMaximo || (porLugar == null && colas.Count >= ColasMaximas)) { sinCola.Add(seco); return null; }
            if (!Leer(seco, out var m)) { if (seco.loadState == AudioDataLoadState.Failed) sinCola.Add(seco); return null; }
            // A media frecuencia: la cola no lleva agudos y ocupa la mitad.
            int paso = seco.frequency >= 30000 ? 2 : 1, sr = seco.frequency / paso;
            if (paso == 2) { var h2 = new float[m.Length / 2]; for (int i = 0; i < h2.Length; i++) h2[i] = 0.5f * (m[2 * i] + m[2 * i + 1]); m = h2; }
            var h = Hornear(m, sr, lugar);
            var clip = AudioClip.Create(seco.name + "~" + lugar, h.Length, 1, sr, false);
            clip.SetData(h, 0);
            if (porLugar == null) colas[seco] = porLugar = new AudioClip[3];
            porLugar[(int)lugar] = clip;
            return clip;
        }

        // Red de retardos (cuatro peines con perdida de agudos en el lazo + un pasa-todo). Devuelve SOLO la parte mojada.
        public static float[] Hornear(float[] seco, int sr, Entorno lugar)
        {
            float rt, apagado, escala, previo, extra;
            switch (lugar)
            {
                case Entorno.Interior: rt = 0.55f; apagado = 0.35f; escala = 0.7f; previo = 0.008f; extra = 0.7f; break;    // sala chica y dura
                case Entorno.BajoTecho: rt = 1.35f; apagado = 0.5f; escala = 1.5f; previo = 0.018f; extra = 1.5f; break;    // tunel o galpon
                default: rt = 0.9f; apagado = 0.72f; escala = 2.3f; previo = 0.0f; extra = 1.3f; break;                     // campo abierto
            }
            int n = seco.Length, total = n + (int)(extra * sr);
            var x = new float[total];
            if (lugar == Entorno.Exterior)
            {
                // Afuera no hay sala: vuelven rebotes sueltos y cada vez mas apagados (ladera, edificios lejanos).
                float[] ms = { 0.17f, 0.29f, 0.43f, 0.61f }, g = { 0.5f, 0.36f, 0.25f, 0.16f }, k = { 0.5f, 0.38f, 0.28f, 0.2f };
                for (int e = 0; e < ms.Length; e++)
                {
                    int d = (int)(ms[e] * sr); float lp = 0f;
                    for (int i = 0; i < n && i + d < total; i++) { lp += k[e] * (seco[i] - lp); x[i + d] += g[e] * lp; }
                }
            }
            else
            {
                int d0 = (int)(previo * sr);
                for (int i = 0; i < n; i++) x[i + d0] = seco[i];
            }
            var y = new float[total];
            float[] peines = { 0.0253f, 0.0269f, 0.0289f, 0.0307f };
            for (int p = 0; p < peines.Length; p++)
            {
                int d = Mathf.Max(8, (int)(peines[p] * escala * sr));
                float g = Mathf.Pow(10f, -3f * d / (rt * sr)), lp = 0f;
                var linea = new float[d]; int pos = 0;
                for (int i = 0; i < total; i++)
                {
                    float sale = linea[pos];
                    lp += (1f - apagado) * (sale - lp);
                    linea[pos] = x[i] + g * lp;
                    if (++pos >= d) pos = 0;
                    y[i] += 0.25f * sale;
                }
            }
            if (lugar == Entorno.BajoTecho)
            {
                // Eco de aleteo entre dos paredes paralelas.
                int d = (int)(0.061f * sr);
                for (int i = d; i < total; i++) y[i] += 0.42f * y[i - d];
            }
            if (lugar == Entorno.Exterior) for (int i = 0; i < total; i++) y[i] = 0.4f * y[i] + x[i];   // rebotes nitidos + bruma leve
            {
                int d = Mathf.Max(4, (int)(0.005f * sr)); const float g = 0.6f;
                var linea = new float[d]; int pos = 0;
                for (int i = 0; i < total; i++)
                {
                    float v = linea[pos], entra = y[i] + g * v;
                    linea[pos] = entra;
                    y[i] = v - g * entra;
                    if (++pos >= d) pos = 0;
                }
            }
            float pico = 0f; double media = 0;
            for (int i = 0; i < total; i++) media += y[i];
            float m0 = (float)(media / total);
            int fin = Mathf.Min(total, (int)(0.03f * sr));
            for (int i = 0; i < total; i++)
            {
                float v = y[i] - m0;
                if (i >= total - fin) v *= (total - i) / (float)fin;
                y[i] = v;
                float a = v < 0f ? -v : v; if (a > pico) pico = a;
            }
            if (pico > 0.9f) { float k2 = 0.9f / pico; for (int i = 0; i < total; i++) y[i] *= k2; }
            return y;
        }

        // Respaldo sin filtros del motor: el mismo sonido sin agudos (dos polos a 1,4 kHz), para lo lejano y lo tapado por una pared.
        public const float CorteDelApagado = 1400f, UmbralDeApagado = 3000f;
        public static AudioClip Apagado(AudioClip seco)
        {
            if (seco == null) return null;
            if (apagados.TryGetValue(seco, out var hecho) && hecho != null) return hecho;
            if (seco.length > 30f || !Leer(seco, out var m)) return null;
            Apagar(m, seco.frequency);
            var clip = AudioClip.Create(seco.name + "~apagado", m.Length, 1, seco.frequency, false);
            clip.SetData(m, 0);
            apagados[seco] = clip;
            return clip;
        }

        public static void Apagar(float[] m, int sr)
        {
            float a = 1f - Mathf.Exp(-2f * Mathf.PI * CorteDelApagado / sr), l1 = 0f, l2 = 0f;
            for (int i = 0; i < m.Length; i++) { l1 += a * (m[i] - l1); l2 += a * (l1 - l2); m[i] = l2; }
        }

        // ------------------------------------------------------------ reproduccion
        public const int Voces = 8;
        public const float VolumenMinimo = 0.03f;
        static GameObject raiz;
        static readonly AudioSource[] fuentes = new AudioSource[Voces];
        static readonly float[] hasta = new float[Voces], peso = new float[Voces];
        public static int Sonadas { get; private set; }
        static readonly int[] cuenta = new int[3];
        static bool conRastro;
        public static int SonadasEn(Entorno e) => cuenta[(int)e];
        public static Entorno UltimoLugar { get; private set; }

        // Afuera solo vuelve el eco de lo que se oye lejos (disparos, explosiones, avisos: alcance de 100 m o mas). Un paso o un
        // casquillo no rebota en una ladera: medido en la primera grabacion, con todo acompanado salian ~19 colas por segundo.
        public const float AlcanceConEcoExterior = 100f;
        public static bool LlevaCola(Entorno lugar, float alcance) => lugar != Entorno.Exterior || alcance >= AlcanceConEcoExterior;

        // Para los sonidos sin posicion (modo zombi en primera persona): el lugar es el del oyente.
        public static void AcompanarAlOyente(AudioClip seco, float volumen)
        {
            if (!Activo || !Application.isPlaying) return;
            var cam = SP.Core.CamaraPrincipal.Actual;
            // Alcance corto a proposito: a cielo abierto estos sonidos no llevan eco (ver LlevaCola); bajo techo o adentro, si.
            if (cam != null) Acompanar(seco, cam.transform.position, volumen, 30f, AlcanceConEcoExterior - 10f, AudioRolloffMode.Linear);
        }

        // Lo llama quien reproduce un sonido con posicion (AudioDirector, AudioTotal, voces, zombis): suma la cola del lugar.
        public static void Acompanar(AudioClip seco, Vector3 donde, float volumen, float min, float max, AudioRolloffMode caida, float tono = 1f, bool ignoraSordera = false)
        {
            if (!Activo || !Application.isPlaying || seco == null || volumen < VolumenMinimo) return;
            var lugar = De(donde);
            UltimoLugar = lugar;
            if (!LlevaCola(lugar, max)) return;
            var cola = Cola(seco, lugar);
            if (cola == null) return;
            if (raiz == null)
            {
                raiz = new GameObject("EntornoSonoro");
                for (int i = 0; i < Voces; i++)
                {
                    var g = new GameObject("Cola" + i);
                    g.transform.SetParent(raiz.transform, false);
                    var a = g.AddComponent<AudioSource>();
                    a.playOnAwake = false; a.dopplerLevel = 0f; a.spatialBlend = 1f; a.priority = 200;
                    fuentes[i] = a; hasta[i] = 0f; peso[i] = 0f;
                }
            }
            float ahora = Time.unscaledTime;
            int cual = -1;
            for (int i = 0; i < Voces; i++)
            {
                if (hasta[i] <= ahora) { cual = i; break; }
                if (cual < 0 || peso[i] < peso[cual]) cual = i;
            }
            if (hasta[cual] > ahora && peso[cual] > volumen) return;   // todas ocupadas con algo mas fuerte
            var f = fuentes[cual];
            if (f == null) { raiz = null; return; }
            f.transform.position = donde;
            f.clip = cola;
            f.volume = Mathf.Clamp01(volumen * Nivel[(int)lugar]);
            f.pitch = tono > 0f ? tono : 1f;
            f.rolloffMode = caida;
            f.minDistance = Mathf.Max(0.5f, min * Lejania[(int)lugar]);
            f.maxDistance = Mathf.Max(f.minDistance + 1f, max);
            f.ignoreListenerVolume = ignoraSordera;
            f.Play();
            hasta[cual] = ahora + cola.length / Mathf.Max(0.01f, f.pitch);
            peso[cual] = volumen;
            Sonadas++;
            cuenta[(int)lugar]++;
            // Rastro para las grabaciones del piloto (SP_SONIDO_LOG=1): una linea cada 40 colas, fuera de eso no escribe nada.
            if (conRastro && Sonadas % 40 == 0)
                Debug.Log($"[Entorno] colas={Sonadas} exterior={cuenta[0]} bajoTecho={cuenta[1]} interior={cuenta[2]} horneadas={Horneadas} consultas={Consultas} mediciones={Mediciones}");
        }
    }
}
