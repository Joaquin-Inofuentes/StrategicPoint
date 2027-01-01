using System;
using System.Collections.Generic;
using UnityEngine;
using SP.Actors;
using SP.Core;

namespace SP.Ai
{
    // Bug #086 ("los enemigos se solapan"): el NavMeshAgent solo planifica (sin evitacion, ver SyncAgentSettings) y NavService.BlocksMovement
    // deja a los soldados atravesarse, asi que todos los que convergen al mismo blanco terminaban uno encima del otro (medido en Resistir:
    // hasta 13 pares a menos de 0,7 m y un minimo de 0,00 m). Ahora cada soldado recibe un empuje lateral desde los del MISMO bando que
    // tiene a menos de RadioDeSeparacion, proporcional a cuanto se pisan, y lo aplica por Motor.Move (o sea por el Deslizador: no atraviesa
    // paredes). No se aplica a retenidos (curando/curados), ni a los montados o poseidos.
    public partial class AiBrain
    {
        public const float RadioDeSeparacion = 3.2f;   // bug #146 ("la IA enemiga se agrupa demasiado"): antes 1,5 m
        public const float RadioDeSeparacionEnCobertura = 1.8f;   // en su cobertura se separa menos (no se lo saca del punto), pero tampoco se queda apilado
        public const float RadioDeSeparacionSiguiendo = 1.0f;   // bug #303: menor que la ranura (1,3 m) y que la distancia entre dos aliados (2,6 m)
        public const float PesoDeSeparacion = 1.7f;
        public static bool SeparacionActiva = true;
        public static bool SeparacionAlSeguirActiva = true;   // bug #303: solo para medir el "antes" en el check (false = comportamiento viejo)

        static readonly List<Soldier> vecinosDeSeparacion = new List<Soldier>(8);
        Func<Soldier, bool> filtroDeSeparacion;
        Func<Soldier, bool> filtroSiguiendo;
        // Quien tiene un puesto fijo al que llegar (Kes reparando el blindado) no puede ser frenado ni corrido por este empuje: a 2,4 m de un
        // companero quieto el empuje igualaba al paso y no llegaba nunca. 0 = no se separa de nadie.
        public float TopeDeSeparacion { get; set; } = float.MaxValue;

        public int EmpujesDeSeparacion { get; private set; }
        float tUltimaSeparacion = -99f;   // la logica de cobertura no lo tironea de vuelta a su punto mientras se esta separando de un companero
        internal bool SeparandoseDeUnCompanero => Time.time - tUltimaSeparacion < 0.25f;

        void TickSeparacion(float dt)
        {
            if (!SeparacionActiva || self == null || self.Motor == null || Pasivo || MontadoEnVehiculo || IsPossessedByPlayer) return;
            var m = self.Motor;
            if (m.Retenido || m.Vaulting || m.IsJumping || m.Atado) return;

            if (filtroDeSeparacion == null)
            {
                filtroDeSeparacion = s => s != self && s.Team == self.Team && s.Health != null && s.Health.IsAlive && s.gameObject.activeInHierarchy
                                          && !(s.Brain != null && s.Brain.MontadoEnVehiculo);
                filtroSiguiendo = s => s != followTarget && filtroDeSeparacion(s);
            }
            var p = self.transform.position;
            // Bug #303: la ranura de "seguime" queda a 1,3 m del lider; con el radio comun (3,2 m, lider incluido) la separacion
            // empujaba a los aliados fuera de su ranura y oscilaban sin llegar. Siguiendo con ranura: ignora al lider y separa chico.
            bool siguiendoConRanura = SeparacionAlSeguirActiva && State == AiState.Follow && followTarget != null && followOffsetLocal.sqrMagnitude > 0.0001f;
            float radio = siguiendoConRanura ? RadioDeSeparacionSiguiendo : (enCobertura ? RadioDeSeparacionEnCobertura : RadioDeSeparacion);
            radio = Mathf.Min(radio, TopeDeSeparacion);
            if (radio <= 0f) return;
            SpatialGrid.QueryInRange(p, radio, vecinosDeSeparacion, siguiendoConRanura ? filtroSiguiendo : filtroDeSeparacion);
            if (vecinosDeSeparacion.Count == 0) return;

            Vector3 empuje = Vector3.zero;
            for (int i = 0; i < vecinosDeSeparacion.Count; i++)
            {
                var d = p - vecinosDeSeparacion[i].transform.position; d.y = 0f;
                float dist = d.magnitude;
                // Exactamente encima: una direccion fija por Id (no azarosa, asi dos corridas dan lo mismo).
                Vector3 dir = dist > 0.01f ? d / dist : new Vector3(Mathf.Cos(self.Id * 2.4f), 0f, Mathf.Sin(self.Id * 2.4f));
                empuje += dir * ((radio - Mathf.Min(dist, radio)) / radio * PesoDeSeparacion);
            }
            if (empuje.sqrMagnitude < 0.0001f) return;
            if (empuje.sqrMagnitude > 1f) empuje.Normalize();
            m.Move(empuje, dt);
            EmpujesDeSeparacion++;
            tUltimaSeparacion = Time.time;
        }
    }
}
