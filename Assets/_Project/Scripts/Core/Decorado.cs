using UnityEngine;

namespace SP.Core
{
    // Los primitivos de Unity nacen con colisionador y Destroy recien lo saca al final del cuadro: mientras tanto es solido. Un icono del minimapa
    // de 156 m expulsaba del mapa a los soldados que daban un paso en ese cuadro. Todo lo que es solo dibujo pasa por aca.
    public static class Decorado
    {
        public static void SinColision(Collider c)
        {
            if (c == null) return;
            c.enabled = false;
            if (Application.isPlaying) Object.Destroy(c); else Object.DestroyImmediate(c);
        }
    }
}
