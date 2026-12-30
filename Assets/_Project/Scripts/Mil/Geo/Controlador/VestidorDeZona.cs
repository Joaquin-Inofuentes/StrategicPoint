using UnityEngine;

namespace SP.Mil.Geo.Controlador
{
    // Se coloca en una copia de nivel: al cargar viste las zonas libres sin tocar el NavMesh.
    public sealed class VestidorDeZona : MonoBehaviour
    {
        public Vector3 centro, tamano = new Vector3(80f, 20f, 80f);
        public string[] biomas = { "militar", "ruina" };
        public int semilla = 7;
        public float densidad = 3f;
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
