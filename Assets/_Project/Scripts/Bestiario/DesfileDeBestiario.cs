using SP.Mensajeria;
using System.Collections.Generic;
using SP.Core;
using SP.Presentation;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SP.Bestiario
{
    // Escena de desfile (SC_Zombi_Desfile): los tipos formados por familia, una fila cada una; la camara las recorre.
    public sealed class DesfileDeBestiario : MonoBehaviour
    {
        public const string Escena = "SC_Zombi_Desfile";
        public const float Columna = 2.3f, Fila = 7f, SegundosPorFila = 5f;

        public Camera Camara;
        public readonly List<CuerpoDeBestiario> Cuerpos = new List<CuerpoDeBestiario>();
        float reloj;
        readonly List<GameObject> nombres = new List<GameObject>();
        TextMesh cartel;
        int filaMostrada = -1;

        void Start() { SP.Player.PerfilTactil.Usar(this, "atras"); Armar(); }

        public void Armar()
        {
            if (Cuerpos.Count > 0) return;
            var todos = CatalogoDeEnemigos.Todos;
            // Niebla: las filas de atras no se pisan con la que se esta mirando.
            RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Linear; RenderSettings.fogColor = new Color(0.07f, 0.09f, 0.13f);
            RenderSettings.fogStartDistance = 15f; RenderSettings.fogEndDistance = 26f;   // las filas de atras apenas se insinuan
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.34f, 0.36f, 0.42f);
            var piso = GameObject.CreatePrimitive(PrimitiveType.Plane);
            piso.transform.SetParent(transform, false);
            piso.transform.localPosition = new Vector3(0f, 0f, -45f);
            piso.transform.localScale = new Vector3(6f, 1f, 12f);
            piso.GetComponent<Renderer>().sharedMaterial = SP.Enemigos.KitDeEnemigo.Material("desfile_piso", new Color(0.13f, 0.14f, 0.16f), 0.1f);
            var sol = new GameObject("Sol").AddComponent<Light>();
            sol.transform.SetParent(transform, false);
            sol.type = LightType.Directional; sol.intensity = 1.3f; sol.transform.rotation = Quaternion.Euler(42f, 155f, 0f);
            if (Camara == null)
            {
                Camara = new GameObject("CamaraDeDesfile").AddComponent<Camera>();
                Camara.gameObject.AddComponent<AudioListener>();
                Camara.transform.SetParent(transform, false);
            }
            Camara.fieldOfView = 45f; Camara.clearFlags = CameraClearFlags.SolidColor; Camara.backgroundColor = new Color(0.07f, 0.09f, 0.13f);
            for (int i = 0; i < todos.Count; i++)
            {
                var lugar = SP.Enemigos.KitDeEnemigo.Nodo(transform, todos[i].Id, Lugar(i));
                Cuerpos.Add(CuerpoDeBestiario.Armar(todos[i], lugar));
                // En dos renglones los nombres largos: asi entran mas grandes sin pisarse.
                nombres.Add(Cartel(lugar, EnDosRenglones(todos[i].Nombre), new Vector3(0f, -0.1f, 1.7f), 0.062f, Color.white).gameObject);
            }
            cartel = Cartel(Camara.transform, "", new Vector3(0f, 0.31f, 1f), 0.008f, new Color(1f, 0.85f, 0.4f));
            cartel.transform.localRotation = Quaternion.identity;
            // sub06: las voces de llamada se sintetizan al armar; antes cada una se generaba al sonar la primera vez
            // (1,7 KB de basura por cuadro y su costo en pleno desfile).
            if (Application.isPlaying) foreach (var f in todos) Voces.Clip(f, 0);
            // Las voces se sintetizan al armar (hacerlo al sonar pedia 60 KB cada vez) y suenan por una sola fuente.
            carteles = new string[PantallaDeBestiario.Familias.Length];
            for (int f = 0; f < carteles.Length; f++) carteles[f] = PantallaDeBestiario.Familias[f] + $"   ({f * 8 + 1}-{f * 8 + 8} de {todos.Count})";
            voz = Camara.gameObject.AddComponent<AudioSource>();
            voz.playOnAwake = false; voz.spatialBlend = 0f;
            clips = new AudioClip[todos.Count];
            for (int i = 0; i < todos.Count; i++) clips[i] = Voces.Clip(todos[i], 0);
            Encuadrar(0f);
        }

        AudioSource voz;
        AudioClip[] clips;

        // Parte en el espacio mas cercano al medio los nombres que no entran en una columna.
        static string EnDosRenglones(string n)
        {
            if (n.Length <= 11) return n;
            int mejor = -1;
            for (int i = 0; i < n.Length; i++)
                if (n[i] == ' ' && (mejor < 0 || Mathf.Abs(i - n.Length / 2) < Mathf.Abs(mejor - n.Length / 2))) mejor = i;
            return mejor < 0 ? n : n.Substring(0, mejor) + "\n" + n.Substring(mejor + 1);
        }

        public static Vector3 Lugar(int i) => new Vector3((i % 8 - 3.5f) * Columna, 0f, -(i / 8) * Fila);

        static TextMesh Cartel(Transform padre, string texto, Vector3 pos, float tam, Color color)
        {
            var t = new GameObject("Cartel", typeof(TextMesh)).GetComponent<TextMesh>();
            t.transform.SetParent(padre, false);
            t.transform.localPosition = pos;
            t.transform.localRotation = Quaternion.Euler(35f, 180f, 0f);
            t.font = FuentesBelicas.Para(0);
            t.GetComponent<MeshRenderer>().sharedMaterial = t.font.material;
            t.fontSize = 64; t.characterSize = tam; t.anchor = TextAnchor.MiddleCenter; t.color = color; t.text = texto;
            return t;
        }

        // 'fila' continua: la camara mira la fila desde adelante.
        string[] carteles;

        public void Encuadrar(float fila)
        {
            Camara.transform.position = new Vector3(0f, 4.8f, -fila * Fila + 14f);
            Camara.transform.LookAt(new Vector3(0f, 1.7f, -fila * Fila));
            // Las filas ya vistas quedarian delante de la camara; los nombres (que se dibujan por encima de todo) solo en la fila mirada.
            for (int i = 0; i < Cuerpos.Count; i++)
            {
                Cuerpos[i].Raiz.gameObject.SetActive(i / 8 > fila - 0.6f);
                nombres[i].SetActive(Mathf.Abs(i / 8 - fila) < 0.12f);   // a mitad de camino entre dos filas, ninguno
            }
            int f = Mathf.Clamp(Mathf.RoundToInt(fila), 0, PantallaDeBestiario.Familias.Length - 1);
            if (f == filaMostrada || cartel == null) return;
            filaMostrada = f;
            if (carteles == null) carteles = new string[PantallaDeBestiario.Familias.Length];   // sub06: cada cartel se arma una vez
            cartel.text = carteles[f] ?? (carteles[f] = PantallaDeBestiario.Familias[f] + $"   ({f * 8 + 1}-{f * 8 + 8} de {CatalogoDeEnemigos.Todos.Count})");
        }

        // Los ocho de la fila mirada dicen su llamado, de a uno.
        int filaQueSuena = -1, porSonar;
        float proximaVozDeFila;

        void Presentar(int fila, float dt)
        {
            if (fila != filaQueSuena) { filaQueSuena = fila; porSonar = 0; proximaVozDeFila = 0.4f; }
            proximaVozDeFila -= dt;
            if (porSonar >= 8 || proximaVozDeFila > 0f) return;
            int i = fila * 8 + porSonar++;
            proximaVozDeFila = 0.5f;
            if (i < Cuerpos.Count && voz != null) Suena.UnaVez(voz, clips[i], 0.8f * SP.Zombis.SonidosZombi.Volumen);
        }

        void Update()
        {
            float dt = Time.deltaTime;
            reloj += dt;
            int filas = PantallaDeBestiario.Familias.Length;
            // Se queda en cada fila y pasa a la siguiente en el ultimo segundo.
            float t = Mathf.Repeat(reloj / SegundosPorFila, filas);
            Presentar(Mathf.FloorToInt(t), dt);
            Encuadrar(Mathf.Floor(t) + Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.8f, 1f, t - Mathf.Floor(t))));
            for (int i = 0; i < Cuerpos.Count; i++)
                if (Mathf.Abs(i / 8 - t) < 4f) Cuerpos[i].Caminar(1.1f * dt, reloj + i, dt, Mathf.Max(0f, Mathf.Repeat(reloj + i % 8 * 0.4f, 4f) - 3f));
            var k = Keyboard.current;
            var p = Gamepad.current;
            if ((k != null && k.escapeKey.wasPressedThisFrame) || (p != null && p.buttonEast.wasPressedThisFrame)) SceneLoader.Cargar("SC_MainMenu");
        }
    }
}
