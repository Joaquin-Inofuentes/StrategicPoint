using UnityEngine;
using UnityEngine.AI;
using SP.Actors;

namespace SP.Rts
{
    // Camina esquina por esquina sobre el NavMesh, mirando adonde se le diga. La ruta y su buffer se reusan: no pide memoria por cuadro.
    public sealed class CaminoDeCombate
    {
        const float SegundosEntreRutas = 1f, LlegadaAEsquina = 0.25f;
        readonly NavMeshPath ruta = new NavMeshPath();
        readonly Vector3[] esquinas = new Vector3[24];
        int cuantas, siguiente;
        Vector3 destinoDeLaRuta;
        float edad = SegundosEntreRutas;

        public void Ir(Transform cuerpo, SoldierMotor motor, Vector3 destino, Vector3? mira, float dt)
        {
            var pos = cuerpo.position;
            edad += dt;
            if (edad >= SegundosEntreRutas || (destino - destinoDeLaRuta).sqrMagnitude > 0.25f) Calcular(pos, destino);
            while (siguiente < cuantas - 1 && Plano(esquinas[siguiente] - pos).sqrMagnitude < LlegadaAEsquina * LlegadaAEsquina) siguiente++;
            var hacia = Plano((siguiente < cuantas - 1 ? esquinas[siguiente] : destino) - pos);
            float falta = hacia.magnitude;
            if (falta < 0.01f) return;
            float paso = Mathf.Max(motor.MoveSpeed * dt, 0.0001f);
            motor.Move(hacia / falta * Mathf.Min(1f, falta / paso), dt);
            motor.LookTowards(mira ?? pos + hacia, dt);
        }

        void Calcular(Vector3 pos, Vector3 destino)
        {
            edad = 0f;
            destinoDeLaRuta = destino;
            cuantas = 0;
            siguiente = 1;
            var piso = pos + Vector3.down * SoldierMotor.PivoteSobrePiso;
            if (!NavMesh.SamplePosition(piso, out var desde, 2f, NavMesh.AllAreas) || !NavMesh.SamplePosition(new Vector3(destino.x, piso.y, destino.z), out var hasta, 2f, NavMesh.AllAreas)) return;
            if (NavMesh.CalculatePath(desde.position, hasta.position, NavMesh.AllAreas, ruta)) cuantas = ruta.GetCornersNonAlloc(esquinas);
        }

        public string Describir() => $"ruta={ruta.status} esq={cuantas} i={siguiente} s=({(siguiente < cuantas ? esquinas[siguiente].x : 0):0.0},{(siguiente < cuantas ? esquinas[siguiente].z : 0):0.0})";
        static Vector3 Plano(Vector3 v) { v.y = 0f; return v; }
    }
}
