using System.Linq;
using SP.Mil.Geo.Modelo;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SP.Mil.Geo.Controlador
{
    // Galería navegable: una fila por familia. WASD mueve, Q/E baja y sube, botón derecho mira, RePág/AvPág salta de familia.
    public sealed class GaleriaGeo : MonoBehaviour
    {
        public float velocidad = 14f;
        int familia; float rumbo, cabeceo = 24f;
        float[] filas = new float[0];

        void Start()
        {
            var catalogo = CatalogoGeo.Actual;
            filas = new float[catalogo.Familias.Count];
            float z = 0f;
            for (int i = 0; i < catalogo.Familias.Count; i++)
            {
                var fichas = catalogo.Familia(catalogo.Familias[i]).Where(f => !catalogo.EsVariante(f.Id)).ToList();
                if (fichas.Count == 0) continue;
                float fondo = fichas.Max(f => Mathf.Max(f.Fondo, f.Ancho)), x = 0f;
                z += fondo * 0.5f + 2f;
                filas[i] = z;
                foreach (var f in fichas)
                {
                    float paso = Mathf.Max(f.Ancho, f.Fondo) + 1.5f;
                    FabricaGeo.Actual.Crear(f.Id, new Vector3(x + paso * 0.5f, 0f, z), Quaternion.identity, transform);
                    x += paso;
                }
                Cartel(catalogo.Familias[i], new Vector3(-1.5f, 1.5f, z));
                z += fondo * 0.5f;
            }
            var suelo = GameObject.CreatePrimitive(PrimitiveType.Plane);
            suelo.name = "Suelo"; suelo.transform.SetParent(transform, false);
            suelo.transform.position = new Vector3(60f, -0.01f, z * 0.5f);
            suelo.transform.localScale = new Vector3(20f, 1f, z / 10f + 4f);
            suelo.GetComponent<MeshRenderer>().sharedMaterial = SP.Mil.Geo.Vista.VistaGeo.MaterialDe("tierra");
            IrA(0);
        }

        static void Cartel(string texto, Vector3 donde)
        {
            var t = new GameObject("Cartel " + texto).AddComponent<TextMesh>();
            t.text = texto; t.characterSize = 0.12f; t.fontSize = 48; t.anchor = TextAnchor.MiddleRight;
            t.transform.position = donde;
        }

        void IrA(int i)
        {
            if (filas.Length == 0) return;
            familia = (i + filas.Length) % filas.Length;
            var camara = SP.Core.CamaraPrincipal.Actual;
            if (camara != null) camara.transform.position = new Vector3(8f, 7f, filas[familia] - 14f);
        }

        void Update()
        {
            var t = Keyboard.current; var camara = SP.Core.CamaraPrincipal.Actual;
            if (t == null || camara == null) return;
            if (t.pageDownKey.wasPressedThisFrame) IrA(familia + 1);
            if (t.pageUpKey.wasPressedThisFrame) IrA(familia - 1);
            var raton = Mouse.current;
            if (raton != null && raton.rightButton.isPressed)
            {
                var d = raton.delta.ReadValue() * 0.12f;
                rumbo += d.x; cabeceo = Mathf.Clamp(cabeceo - d.y, -89f, 89f);
            }
            camara.transform.rotation = Quaternion.Euler(cabeceo, rumbo, 0f);
            var v = new Vector3((t.dKey.isPressed ? 1 : 0) - (t.aKey.isPressed ? 1 : 0), (t.eKey.isPressed ? 1 : 0) - (t.qKey.isPressed ? 1 : 0), (t.wKey.isPressed ? 1 : 0) - (t.sKey.isPressed ? 1 : 0));
            camara.transform.position += camara.transform.rotation * v * velocidad * (t.shiftKey.isPressed ? 3f : 1f) * Time.unscaledDeltaTime;
        }
    }

    // Se coloca en una copia de nivel: al cargar viste las zonas libres sin tocar el NavMesh.
    public sealed class VestidorDeZona : MonoBehaviour
    {
        public Vector3 centro, tamano = new Vector3(80f, 20f, 80f);
        public string[] biomas = { "militar", "ruina" };
        public int semilla = 7;
        public float densidad = 1.5f;
        public int Puestos { get; private set; }

        void Start() => Vestir();

        public int Vestir()
        {
            Puestos = 0;
            for (int i = 0; i < biomas.Length; i++)
                Puestos += DecoradorMil.Vestir(transform, new Bounds(centro, tamano), biomas[i], semilla + i * 101, densidad);
            return Puestos;
        }
    }
}
