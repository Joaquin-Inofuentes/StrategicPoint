using UnityEngine;

namespace SP.Operacion
{
    // Bug #033 (2026-12-14): el HALCON de la azotea tiene 3 estados. En "Recargando" queda quieto y se le iluminan los LATERALES: cada lateral es un
    // collider hijo con este componente. Un impacto (bala o explosion) sobre un lateral iluminado le saca MUCHA vida (FactorDePuntoDebil); sobre el
    // resto del casco, el dano de siempre (resistente). Projectile fija 'EnCurso' mientras reparte el golpe y HelicopteroEnemigo.AjusteDeDano lo lee.
    public class PuntoDebilDelHalcon : MonoBehaviour
    {
        public HelicopteroEnemigo Dueno;
        public Renderer Luz;
        public Collider Cuerpo;

        // Golpe en curso: lo pone Projectile alrededor de Vehicle.TakeDamage / Explode cuando lo tocado es un lateral.
        public static PuntoDebilDelHalcon EnCurso { get; set; }

        public bool Iluminado => Dueno != null && Dueno.PuntosDebilesActivos;
    }
}
