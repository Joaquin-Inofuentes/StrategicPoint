using System.Collections.Generic;
using UnityEngine;

namespace SP.Mision
{
    // El que tiene que seguir al jugador y no avanza. Defecto real visto jugando la campana (n1, fase Escapar): el civil rescatado quedaba
    // parado contra un objeto que la malla no conoce (un barril junto a una casa) aunque el camino figurara libre; el jugador seguia y a
    // los 25 s lejos la mision se perdia por "PERDISTE AL CIVIL". Mismo criterio que el aliado trabado de la Operacion: si lleva un rato
    // sin moverse y lejos del jugador, se lo corre unos metros por el camino.
    public sealed class VigiaDeRezago
    {
        public const float DistanciaMinima = 8f;   // mas cerca que esto ya esta "con" el jugador: quieto es normal
        public const float RadioDeQuieto = 0.75f;  // menos que esto en la ventana no es avanzar
        public const float Segundos = 6f;
        public const float Corrida = 3f;

        Vector3 ancla;
        float quieto;
        bool conAncla;

        public void Reiniciar() { conAncla = false; quieto = 0f; }

        // true una vez cada 'Segundos' mientras siga lejos y sin moverse.
        public bool Tick(Vector3 seguidor, Vector3 lider, float dt)
        {
            if (!conAncla || Plano(seguidor, ancla) > RadioDeQuieto || Plano(seguidor, lider) <= DistanciaMinima)
            {
                ancla = seguidor; conAncla = true; quieto = 0f;
                return false;
            }
            quieto += dt;
            if (quieto < Segundos) return false;
            quieto = 0f;
            return true;
        }

        public enum Remedio { Nada, RepetirLaOrden, Correr }

        // Que se hace con el seguidor trabado. Correrlo de golpe solo vale cuando el jugador no lo esta mirando (ni a el ni al lugar donde
        // apareceria): a la vista se lo veia saltar 3 m. Tampoco sin camino por la malla: la recta de respaldo podia dejarlo dentro de una
        // pared. En esos casos se le repite la orden de seguir y sigue a pie. Y si esta quieto con motivo (caido, subido a un vehiculo), nada.
        public static Remedio Decidir(bool aLaVista, bool hayCamino, bool quietoConMotivo)
        {
            if (quietoConMotivo) return Remedio.Nada;
            return aLaVista || !hayCamino ? Remedio.RepetirLaOrden : Remedio.Correr;
        }

        // Si la camara tiene ese punto en pantalla y sin nada solido en el medio (lo que este a menos de 'margen' del punto no cuenta:
        // es el propio cuerpo que se mira).
        public static bool LoVe(Camera camara, Vector3 punto, float margen = 1.2f)
        {
            if (camara == null) return false;
            var v = camara.WorldToViewportPoint(punto);
            if (v.z <= 0f || v.x < 0f || v.x > 1f || v.y < 0f || v.y > 1f) return false;
            Vector3 ojo = camara.transform.position, d = punto - ojo;
            float largo = d.magnitude;
            if (largo <= margen) return true;
            return !Physics.Raycast(ojo, d / largo, largo - margen, ~0, QueryTriggerInteraction.Ignore);
        }

        // El punto que queda a 'metros' caminando por la poligonal (o su final, si es mas corta).
        public static Vector3 PuntoEnLaRuta(IReadOnlyList<Vector3> esquinas, float metros)
        {
            if (esquinas == null || esquinas.Count == 0) return Vector3.zero;
            for (int i = 1; i < esquinas.Count; i++)
            {
                float tramo = Vector3.Distance(esquinas[i - 1], esquinas[i]);
                if (tramo >= metros) return Vector3.MoveTowards(esquinas[i - 1], esquinas[i], metros);
                metros -= tramo;
            }
            return esquinas[esquinas.Count - 1];
        }

        static float Plano(Vector3 a, Vector3 b) { a.y = 0f; b.y = 0f; return Vector3.Distance(a, b); }
    }
}
