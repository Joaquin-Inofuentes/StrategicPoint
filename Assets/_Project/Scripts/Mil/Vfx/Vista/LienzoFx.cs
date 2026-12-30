using UnityEngine;

// Vista de los efectos "mil". Nada aqui conoce al controlador ni al juego. La matematica de reparto usa solo codigo
// administrado (nada de Quaternion ni PerlinNoise) para que el arnes sin Unity la pueda correr.
namespace SP.Mil.Fx.Vista
{
    public readonly struct PedidoFx
    {
        public readonly Vector3 Punto, Normal;
        public readonly float Escala;
        public readonly Color? Tinte;
        public readonly Transform Sigue;
        public readonly int Variacion;     // semilla extra (medicion y bucles)
        public PedidoFx(Vector3 punto, Vector3 normal, float escala = 1f, Color? tinte = null, Transform sigue = null, int variacion = 0)
        {
            Punto = punto; Normal = normal; Escala = escala; Tinte = tinte; Sigue = sigue; Variacion = variacion;
        }
    }

    // Donde se dibuja: en juego sobre VfxNucleo + NucleoMil; en el arnes, sobre una simulacion en CPU.
    public interface ILienzoFx
    {
        void Particula(string capa, Vector3 pos, Vector3 vel, float tamano, float vida, Color color, float gravedad, float arrastre);
        void Figura(string forma, Vector3 pos, Vector3 giro, float radioIni, float radioFin, float vida, Color color, float angulo, float largo);
        void Rayo(Vector3 a, Vector3 b, Color color, float ancho, float vida, float quiebre);
        void Luz(Vector3 pos, Color color, float intensidad, float rango, float vida);
        void Cinta(Vector3[] puntos, Color color, float ancho, float vida, float revelado);
        void Malla(string forma, Vector3 pos, float giro, float inclinacion, Vector3 escalaIni, Vector3 escalaFin, float vida, Color color, float subida);
        void Sello(string textura, Vector3 pos, Vector3 normal, float tamano, float giro, float vida, Color color);
        void Sonido(string id, Vector3 pos);
    }
}
