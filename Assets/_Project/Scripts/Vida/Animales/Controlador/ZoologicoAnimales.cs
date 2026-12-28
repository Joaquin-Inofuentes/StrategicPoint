using System.Collections.Generic;
using UnityEngine;

namespace SP.Vida.Fauna
{
    // Escena SC_Vida_Zoologico: todo el catalogo en corrales por grupo, cada uno haciendo su clip propio. Flechas o WASD mueven la camara.
    public sealed class ZoologicoAnimales : MonoBehaviour
    {
        const int Columnas = 12;
        public readonly List<AnimalVida> Animales = new List<AnimalVida>();
        Camera camara;
        float reloj;

        void Start()
        {
            var piso = GameObject.CreatePrimitive(PrimitiveType.Plane);
            piso.transform.localScale = new Vector3(20f, 1f, 60f); piso.transform.position = new Vector3(0f, 0f, 250f);
            piso.GetComponent<Renderer>().sharedMaterial = SP.Enemigos.KitDeEnemigo.Material("fauna_piso", new Color(0.36f, 0.42f, 0.33f), 0.02f);
            var sol = new GameObject("Sol").AddComponent<Light>(); sol.type = LightType.Directional; sol.intensity = 1.2f; sol.transform.rotation = Quaternion.Euler(48f, -35f, 0f);
            camara = new GameObject("CamaraZoo").AddComponent<Camera>(); camara.gameObject.AddComponent<AudioListener>(); camara.gameObject.tag = "MainCamera";
            camara.transform.position = new Vector3(0f, 9f, -14f); camara.transform.rotation = Quaternion.Euler(26f, 0f, 0f);
            var fab = new FabricaAnimales(); var cat = FabricaAnimales.Cargar();
            float z = 0f; string grupo = null; int col = 0;
            foreach (var f in cat.Todos)
            {
                if (cat.EsVariante(f.Id)) continue;
                var g = FamiliasAnimales.Por(f.Familia).Grupo;
                if (g != grupo) { if (grupo != null) z += 9f; grupo = g; col = 0; }
                else if (col == Columnas) { col = 0; z += 4f; }
                var go = fab.Crear(f.Id, new Vector3((col - (Columnas - 1) * 0.5f) * 3.2f, 0f, z), Quaternion.Euler(0f, 145f, 0f), transform);
                col++;
                var a = go.GetComponent<AnimalVida>(); a.Autonomo = false; a.Manual = true; Animales.Add(a);
            }
        }

        void Update()
        {
            reloj += Time.deltaTime;
            foreach (var a in Animales)
                if ((a.transform.position - camara.transform.position).sqrMagnitude < 60f * 60f)
                    a.Cuerpo.Posar(a.Ficha.ClipPropio, reloj, 0f);
            var k = UnityEngine.InputSystem.Keyboard.current;
            if (k == null) return;
            var d = Vector3.zero;
            if (k.wKey.isPressed || k.upArrowKey.isPressed) d.z += 1f;
            if (k.sKey.isPressed || k.downArrowKey.isPressed) d.z -= 1f;
            if (k.aKey.isPressed || k.leftArrowKey.isPressed) d.x -= 1f;
            if (k.dKey.isPressed || k.rightArrowKey.isPressed) d.x += 1f;
            camara.transform.position += d * 15f * Time.deltaTime;
        }
    }
}
