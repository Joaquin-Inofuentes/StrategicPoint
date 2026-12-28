using UnityEngine;

namespace SP.Vida.Gente
{
    // Escena SC_Vida_Plaza: todos los civiles del catalogo en ruedas alrededor de la plaza, con su rutina.
    public sealed class PlazaCiviles : MonoBehaviour
    {
        public float primerRadio = 6f, entreRuedas = 3.5f;

        void Start()
        {
            var fabrica = new FabricaCiviles();
            var todos = fabrica.Catalogo.Todos;
            RefugiosCiviles.Puntos.Clear();
            for (int i = 0; i < 4; i++) RefugiosCiviles.Puntos.Add(Quaternion.Euler(0f, i * 90f + 45f, 0f) * Vector3.forward * 30f);
            int puesto = 0; float radio = primerRadio;
            for (int i = 0; i < todos.Count; i++)
            {
                int caben = Mathf.FloorToInt(2f * Mathf.PI * radio / 3f);
                if (puesto >= caben) { puesto = 0; radio += entreRuedas; caben = Mathf.FloorToInt(2f * Mathf.PI * radio / 3f); }
                var giro = Quaternion.Euler(0f, puesto * 360f / caben, 0f);
                var pos = transform.position + giro * Vector3.forward * radio;
                var go = fabrica.Crear(todos[i].Id, pos, giro * Quaternion.Euler(0f, 180f, 0f), transform);
                var c = go.GetComponent<CivilVida>();
                c.Ruta = new[] { pos + giro * Vector3.forward * 1.5f };
                puesto++;
            }
        }

        void OnDestroy() => RefugiosCiviles.Puntos.Clear();
    }
}
