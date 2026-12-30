using UnityEngine;
using SP.Actors;
using SP.Core;

namespace SP.Mil.Piezas.Controlador
{
    // Emplazamiento automatico: gira TurretPivot hacia el rival mas cercano dentro del alcance y dispara su ArmaMil.
    public sealed class TorretaMil : MonoBehaviour
    {
        ArmaMil arma; Transform pivote;

        public bool Asegurar()
        {
            if (arma == null) arma = GetComponent<ArmaMil>();
            if (arma == null || !arma.Asegurar()) return false;
            if (pivote == null) pivote = arma.Vista.Nodo("TurretPivot") ?? transform;
            return true;
        }

        void Update() { if (Application.isPlaying) Tick(Time.deltaTime); }

        public void Tick(float dt)
        {
            if (!Asegurar()) return;
            Soldier mejor = null; float md = arma.Datos.Alcance * arma.Datos.Alcance;
            foreach (var s in ActorRegistry.All)
            {
                if (s == null || s.Team == arma.Equipo || s.Health == null || !s.Health.IsAlive || !s.gameObject.activeInHierarchy) continue;
                float d = (s.transform.position - transform.position).sqrMagnitude;
                if (d < md) { md = d; mejor = s; }
            }
            if (mejor == null) return;
            var dir = mejor.transform.position - pivote.position; var plano = new Vector3(dir.x, 0f, dir.z);
            if (plano.sqrMagnitude < 0.01f) return;
            pivote.rotation = Quaternion.RotateTowards(pivote.rotation, Quaternion.LookRotation(plano), 180f * dt);
            if (Vector3.Angle(pivote.forward, plano) < 8f) arma.TryFire(arma.Vista.Boca.position, mejor.transform.position - arma.Vista.Boca.position);
            if (arma.Municion <= 0) arma.Recargar();
        }
    }
}
