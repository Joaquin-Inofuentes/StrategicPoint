using UnityEngine;

namespace SP.Presentation
{
    // INTERIORES (modelo): las reglas, sin tocar la escena. "Si el jugador esta dentro de una casa o lugar, ocultar el techo (y lo que tape la camara)".
    // Un techo se oculta cuando el soldado que maneja el jugador esta debajo Y la camara mira desde arriba de ese techo; con la camara adentro
    // (primera persona, tercera persona baja) no se toca nada. Lo usa ControladorDeInteriores en todos los modos.
    public static class ReglasDeInteriores
    {
        public const float PeriodoDeSondeo = 0.1f;
        public const float AlturaDelPivote = 0.8f;   // del piso al origen del soldado
        public const float Retencion = 0.45f;        // un techo detectado sigue oculto este tiempo despues de dejar de tapar (sin parpadeo en la puerta)
        public const float CuerpoLibre = 1.5f;       // una pieza es "de techo" si empieza a mas de esto sobre los pies (una pared que nace en el piso no)
        public const float MargenDeCamara = 0.2f;    // la camara tiene que estar al menos esto por encima de la cara de abajo de la pieza
        public const float MargenAlEntrar = 0.1f;    // cuanto hay que meterse bajo un techo registrado para que se oculte...
        public const float MargenAlSalir = 0.7f;     // ...y cuanto hay que alejarse para que vuelva (histeresis)
        public const float MargenDeAlero = 0.35f;    // una pieza detectada tiene que cubrir al soldado al menos esto: caminar pegado a una pared bajo el alero no cuenta
        public const float AlcanceHaciaArriba = 16f;
        public const float CamaraPegada = 2.5f;      // primera persona: la camara esta en el soldado, no hay nada entre medio
        public const float AlturaDeVistaAlta = 8.6f; // techos sin zona (sala del centro de datos): se ocultan con la vista tactica o la camara alta

        // Los pies estan dentro del volumen techado? 'zona' va del piso a la cara de abajo del techo.
        public static bool BajoTecho(in Bounds zona, Vector3 pies, bool yaOculto)
        {
            float m = yaOculto ? MargenAlSalir : -MargenAlEntrar;
            var min = zona.min; var max = zona.max;
            if (pies.x < min.x - m || pies.x > max.x + m || pies.z < min.z - m || pies.z > max.z + m) return false;
            return pies.y >= min.y - 0.6f && pies.y <= max.y - 1f;   // parado sobre el techo no es "adentro"
        }

        // La caja de una pieza chata cubre al soldado (en planta)? Con la misma histeresis que una zona registrada.
        public static bool Cubre(in Bounds pieza, Vector3 pies, bool yaOculta)
        {
            float m = yaOculta ? MargenAlSalir : -MargenDeAlero;
            return pies.x >= pieza.min.x - m && pies.x <= pieza.max.x + m && pies.z >= pieza.min.z - m && pies.z <= pieza.max.z + m;
        }

        public static bool CamaraPorEncima(float caraDeAbajo, float alturaDeCamara) => alturaDeCamara > caraDeAbajo + MargenDeCamara;

        // Techo registrado con zona.
        public static bool OcultarRegistrado(in Bounds zona, Vector3 pies, bool hayNadie, Vector3 camara, bool camaraPegada, bool yaOculto) =>
            hayNadie && !camaraPegada && BajoTecho(zona, pies, yaOculto) && CamaraPorEncima(zona.max.y, camara.y);

        // Techo registrado sin zona (regla del bug #289): vista tactica o camara alta.
        public static bool OcultarPorVistaAlta(bool vistaTactica, bool hayCamara, float alturaDeCamara) =>
            vistaTactica || (hayCamara && alturaDeCamara > AlturaDeVistaAlta);

        // Pieza con collider encontrada sobre la cabeza o en la linea camara-soldado: es techo si esta ENTERA por encima del cuerpo y la camara la mira de arriba.
        public static bool EsTechoDetectado(float minYDeLaPieza, float piesY, float alturaDeCamara) =>
            minYDeLaPieza >= piesY + CuerpoLibre && CamaraPorEncima(minYDeLaPieza, alturaDeCamara);
    }
}
