using UnityEngine;

namespace SP.Core
{
    // C2 (2026-12-14): "todos los coeficientes de dificultad, sin excepcion". La vida solo se escalaba al arrancar la partida y en
    // MisionDirector.CrearEnemigo: los refuerzos clonados en la Operacion, los pesados, escuderos, perros, helicopteros jefe y tanques
    // (que reinician su vida con Health.Initialize) nacian con la vida SIN escalar. Este vigilante repasa cada medio segundo a todos
    // los soldados y vehiculos y escala a los que todavia no lo estan (Dificultad.EscalarVida es idempotente).
    public class DificultadVigilante : MonoBehaviour
    {
        public const float Segundos = 1.0f;   // 2026-12-15: 0,5 -> 1 s (la pasada ya no barre la escena, pero igual no hace falta mas)
        float proximo;
        public static int Pasadas { get; private set; }
        public static int Ajustados { get; private set; }

        public static DificultadVigilante Asegurar()
        {
            var v = FindFirstObjectByType<DificultadVigilante>();
            if (v != null) return v;
            var go = new GameObject("DificultadVigilante");
            return go.AddComponent<DificultadVigilante>();
        }

        void Update()
        {
            if (!Dificultad.Activa || Time.time < proximo) return;
            proximo = Time.time + Segundos;
            Pasadas++;
            Ajustados += Dificultad.AjustarTodo();
        }
    }
}
