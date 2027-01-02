using UnityEngine;

namespace SP.Rts
{
    // Lo que se ve sobre el mundo: cursor, recorridos y obras. No decide nada.
    public sealed class VistasDeRts : MonoBehaviour
    {
        RtsControles c;
        CursorRts cursor;
        LineasDeOrdenes lineas;
        ObrasRts obras;

        public void Iniciar(RtsControles controles)
        {
            c = controles;
            cursor = new CursorRts(c);
            lineas = new LineasDeOrdenes(c, transform);
            obras = new ObrasRts(c);
        }

        void LateUpdate()
        {
            if (c == null || c.Hud == null) return;
            var lienzo = c.Hud.Lienzo.transform;
            float escala = c.Hud.Lienzo.scaleFactor;
            cursor.Actualizar();
            obras.Actualizar(lienzo, c.Camara, escala);
            lineas.Actualizar(lienzo, c.Camara, escala);
        }

        void OnDisable() => cursor?.Poner(TipoDeCursor.Normal);

        void OnDestroy()
        {
            cursor?.Soltar();
            lineas?.Soltar();
            obras?.Soltar();
        }
    }
}
