using System.Collections.Generic;
using UnityEngine;

namespace SP.Presentation
{
    // G1 (#77, 2026-12-15): "tire los muros y hay unas barritas arriba de las entradas: quitalas". Un dintel (la viga sobre el hueco de una puerta) se apoya
    // en los dos tabiques de al lado; al derrumbarse un tabique el dintel quedaba colgando en el aire. Tras CADA derrumbe se revisan los dinteles cercanos:
    // al que se le quedo sin apoyo en alguno de sus dos extremos se le baja tambien (se parte en trozos chicos, igual que el muro que lo sostenia).
    public static class CascadaDeApoyos
    {
        public static int DintelesCaidos { get; private set; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { DintelesCaidos = 0; }

        static readonly Collider[] buf = new Collider[128];
        static readonly Collider[] bufApoyo = new Collider[24];
        static readonly List<ObstacleMarker> pendientes = new List<ObstacleMarker>();
        public const float AlcanceHorizontal = 7f;

        // c.name crea un string nuevo en cada llamada (y esto corre sobre decenas de colliders por derrumbe): el resultado se guarda por instancia.
        static readonly Dictionary<Collider, bool> esDintelCache = new Dictionary<Collider, bool>(512);
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ReiniciarCache() { esDintelCache.Clear(); }
        public static bool EsDintel(Collider c)
        {
            if (c == null) return false;
            if (esDintelCache.TryGetValue(c, out bool v)) return v;
            v = c.name.IndexOf("Dintel", System.StringComparison.OrdinalIgnoreCase) >= 0;
            if (esDintelCache.Count > 8192) esDintelCache.Clear();
            esDintelCache[c] = v;
            return v;
        }

        public static void TrasDerrumbe(Bounds tapa)
        {
            if (!Application.isPlaying || tapa.size == Vector3.zero) return;
            int n = Physics.OverlapBoxNonAlloc(tapa.center, tapa.extents + new Vector3(AlcanceHorizontal, 4f, AlcanceHorizontal), buf, Quaternion.identity, ~(1 << Fragmentador.LayerSinRayos), QueryTriggerInteraction.Ignore);   // sin los trozos en vuelo
            pendientes.Clear();
            for (int i = 0; i < n; i++)
            {
                var c = buf[i];
                if (!EsDintel(c) || !c.enabled) continue;
                var m = c.GetComponentInParent<ObstacleMarker>();
                if (m == null || m.IsCollapsed || !m.EsDestruible || pendientes.Contains(m)) continue;
                if (SinApoyoEnUnExtremo(c)) pendientes.Add(m);
            }
            var lista = pendientes.ToArray();
            foreach (var m in lista)
            {
                if (m == null || m.IsCollapsed) continue;
                m.Demoler(tapa.center, 4f);
                DintelesCaidos++;
            }
        }

        // true si el dintel no se apoya en algo solido en alguno de sus dos extremos (a lo largo de su lado mayor).
        public static bool SinApoyoEnUnExtremo(Collider c)
        {
            var b = c.bounds;
            bool largoX = b.size.x >= b.size.z;
            // Un dintel sobre una puerta se apoya de COSTADO en los tabiques de al lado (o de abajo, si va sobre dos pilares): se prueba una caja pegada a
            // cada cara de extremo (casi toda su altura) y otra justo debajo de cada extremo.
            Vector3 c1, h1, c2, h2, d1, d2, hd = new Vector3(0.2f, 0.25f, 0.2f);
            float yMed = b.center.y, yBajo = b.min.y - 0.1f, hy = Mathf.Max(0.2f, b.extents.y * 0.8f);
            if (largoX)
            {
                h1 = h2 = new Vector3(0.15f, hy, b.extents.z + 0.05f);
                c1 = new Vector3(b.min.x - 0.12f, yMed, b.center.z); c2 = new Vector3(b.max.x + 0.12f, yMed, b.center.z);
                d1 = new Vector3(b.min.x + 0.15f, yBajo, b.center.z); d2 = new Vector3(b.max.x - 0.15f, yBajo, b.center.z);
            }
            else
            {
                h1 = h2 = new Vector3(b.extents.x + 0.05f, hy, 0.15f);
                c1 = new Vector3(b.center.x, yMed, b.min.z - 0.12f); c2 = new Vector3(b.center.x, yMed, b.max.z + 0.12f);
                d1 = new Vector3(b.center.x, yBajo, b.min.z + 0.15f); d2 = new Vector3(b.center.x, yBajo, b.max.z - 0.15f);
            }
            bool extremo1 = Apoyado(c1, h1, c) || Apoyado(d1, hd, c);
            bool extremo2 = Apoyado(c2, h2, c) || Apoyado(d2, hd, c);
            return !extremo1 || !extremo2;
        }

        static bool Apoyado(Vector3 p, Vector3 mitad, Collider yo)
        {
            int n = Physics.OverlapBoxNonAlloc(p, mitad, bufApoyo, Quaternion.identity, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++)
            {
                var o = bufApoyo[i];
                if (o == null || o == yo || !o.enabled) continue;
                if (o.transform.IsChildOf(yo.transform) || yo.transform.IsChildOf(o.transform)) continue;
                var rb = o.attachedRigidbody; if (rb != null && !rb.isKinematic) continue;
                if (o.GetComponentInParent<Fragmento>() != null || o.GetComponentInParent<SP.Actors.Soldier>() != null || o.GetComponentInParent<SP.Vehicles.Vehicle>() != null) continue;
                var mk = o.GetComponentInParent<ObstacleMarker>(); if (mk != null && mk.IsCollapsed) continue;
                if (EsDintel(o)) continue;   // otro dintel no sostiene a este
                return true;
            }
            return false;
        }
    }
}
