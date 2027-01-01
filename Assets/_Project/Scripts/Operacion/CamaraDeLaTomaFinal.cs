using System;
using System.Collections.Generic;
using UnityEngine;
using SP.Actors;
using SP.Core;

namespace SP.Operacion
{
    // Donde se para la camara de la toma final de la extraccion: pruebas de solidos, de vision y de piso. Sin efectos ni estado de la toma.
    sealed class CamaraDeLaTomaFinal
    {
        readonly Func<Transform> heliActual;
        readonly List<Soldier> tiradoresFinales;

        internal CamaraDeLaTomaFinal(Func<Transform> heliActual, List<Soldier> tiradoresFinales)
        {
            this.heliActual = heliActual;
            this.tiradoresFinales = tiradoresFinales;
        }

        Transform heli => heliActual();

        static readonly RaycastHit[] bufferPiso = new RaycastHit[8];

        internal static bool PisoBajo(Vector3 desde, out float y)
        {
            int n = Physics.RaycastNonAlloc(new Vector3(desde.x, desde.y + 4f, desde.z), Vector3.down, bufferPiso, 14f, ~0, QueryTriggerInteraction.Ignore);
            float mejor = float.MaxValue; y = 0f; bool hay = false;
            for (int i = 0; i < n; i++)
            {
                var c = bufferPiso[i].collider;
                if (c == null || c.GetComponentInParent<Soldier>() != null) continue;
                if (bufferPiso[i].distance < mejor) { mejor = bufferPiso[i].distance; y = bufferPiso[i].point.y; hay = true; }
            }
            return hay;
        }

        // Bug #002 (Sheets, Victoria): "Tapado por bloqueo". La camara de la toma final en la azotea se ponia 12 m detras del helipuerto sin mirar que
        // habia ahi; con ciertos rumbos caia pegada a la caseta de una torre de escalera (Torre E) y un bloque llenaba todo el cuadro. Ahora se
        // prueban varias posiciones (distancia y desplazamiento lateral) y se elige la primera que no este sobre una torre, ni metida en un solido,
        // ni con el campo de vision tapado a 7 m al frente; si ninguna sirve se queda con la de mas campo libre.
        internal Vector3 ElegirCamaraDeLaAzotea(Vector3 heliBase, Vector3 atras, Vector3 lateral)
        {
            Vector3 mejor = Vector3.zero; int mejorLibres = -1;
            foreach (float dist in new[] { 12f, 9f, 15f, 6f })
                foreach (float lat in new[] { 2.5f, -2.5f, 0f, 6f, -6f, 10f, -10f })
                {
                    var p = heliBase + atras * dist + lateral * lat;
                    p.x = Mathf.Clamp(p.x, MansionGeometria.X0 + 1.5f, MansionGeometria.X1 - 1.5f);
                    p.z = Mathf.Clamp(p.z, MansionGeometria.Z0 + 1.5f, MansionGeometria.Z1 - 1.5f);
                    p.y = heliBase.y + 1.7f;
                    if (MansionGeometria.EnTorre(p, out _, 3.5f)) continue;
                    bool metida = false;
                    foreach (var c in Physics.OverlapSphere(p, 1.2f, ~0, QueryTriggerInteraction.Ignore))
                        if (NavService.BlocksMovement(c)) { metida = true; break; }
                    if (metida) continue;
                    var rot = RotacionHaciaElHeli(p, heli.position);
                    int libres = 0;
                    for (int gx = -2; gx <= 2; gx++)
                        for (int gy = -1; gy <= 1; gy++)
                        {
                            var dir = rot * Quaternion.Euler(gy * 12f, gx * 13f, 0f) * Vector3.forward;
                            if (SolidoEntre(p, p + dir * 7f) < 0f) libres++;
                        }
                    if (libres > mejorLibres) { mejorLibres = libres; mejor = p; }
                    if (libres >= 14) return p;
                }
            if (mejorLibres >= 0) return mejor;
            var pos = heliBase + atras * 12f + lateral * 2.5f;
            pos.x = Mathf.Clamp(pos.x, MansionGeometria.X0 + 1.5f, MansionGeometria.X1 - 1.5f);
            pos.z = Mathf.Clamp(pos.z, MansionGeometria.Z0 + 1.5f, MansionGeometria.Z1 - 1.5f);
            pos.y = heliBase.y + 1.7f;
            return pos;
        }

        static readonly RaycastHit[] bufferVista = new RaycastHit[16];

        // Distancia al primer solido de verdad (pared, casa, auto; ni el piso ni actores) entre a y b, o -1 si el camino esta libre.
        static float SolidoEntre(Vector3 a, Vector3 b)
        {
            var d = b - a; float dist = d.magnitude;
            if (dist < 0.01f) return -1f;
            int n = Physics.RaycastNonAlloc(a, d / dist, bufferVista, dist, ~0, QueryTriggerInteraction.Ignore);
            float mejor = -1f;
            for (int i = 0; i < n; i++)
            {
                var h = bufferVista[i];
                if (h.normal.y > 0.7f && h.point.y < a.y - 0.3f) continue;   // el piso no tapa el cuadro
                if (!NavService.BlocksMovement(h.collider)) continue;
                if (mejor < 0f || h.distance < mejor) mejor = h.distance;
            }
            return mejor;
        }

        // Una camara es libre si no esta metida en un solido (< 0,9 m) y tiene el campo de vision libre 7 m al frente (13 de 15 rayos).
        // Ademas cuenta cuantos tiradores se ven sin nada en el medio y en cuantos de 5 instantes de la salida del helicoptero (los 4 s de toma) se lo ve.
        internal static bool CamaraFinalLibre(Vector3 pos, Vector3 heliBase, Vector3 rumbo, List<Soldier> tiradores, out int visibles, out int heliVisto, out int rayosLibres)
        {
            visibles = 0; heliVisto = 0; rayosLibres = 0;
            foreach (var c in Physics.OverlapSphere(pos, 0.9f, ~0, QueryTriggerInteraction.Ignore))
                if (NavService.BlocksMovement(c)) return false;
            // instantes de la toma: el helicoptero lleva ~2 s de avance al corte y se achica hasta ~6 s
            var puntosHeli = new Vector3[5];
            for (int i = 0; i < 5; i++) puntosHeli[i] = OperacionDirector.PosicionDeSalida(heliBase, rumbo, 2.2f + 2f + i, 2.2f, out _);
            var rot = RotacionHaciaElHeli(pos, puntosHeli[1]);
            int bloqueados = 0;
            for (int gx = -2; gx <= 2; gx++)
                for (int gy = -1; gy <= 1; gy++)
                {
                    var dir = rot * Quaternion.Euler(gy * 12f, gx * 13f, 0f) * Vector3.forward;
                    if (SolidoEntre(pos, pos + dir * 7f) >= 0f) bloqueados++;
                }
            rayosLibres = 15 - bloqueados;
            for (int i = 0; i < 5; i++) if (SolidoEntre(pos, puntosHeli[i]) < 0f) heliVisto++;
            var fwd = rot * Vector3.forward;
            if (tiradores != null)
                foreach (var s in tiradores)
                {
                    if (s == null || !s.gameObject.activeInHierarchy) continue;
                    var pecho = s.transform.position + Vector3.up * 1.2f;
                    if (Vector3.Angle(fwd, pecho - pos) > 30f) continue;
                    float tapa = SolidoEntre(pos, pecho);
                    if (tapa < 0f || tapa > (pecho - pos).magnitude - 0.6f) visibles++;
                }
            return rayosLibres >= 13;
        }

        // Prueba posiciones a 1,2 m del piso alrededor del grupo (4 distancias x 11 giros), sobre terreno caminable, y devuelve la de mejor cuadro:
        // helicoptero visto durante la toma, mas tiradores a la vista, cerca del grupo.
        internal bool ElegirCamaraFinal(Vector3 centro, Vector3 haciaGrupo, Vector3 heliBase, Vector3 rumbo, out Vector3 mejor, out int mejorVis, out int mejorHeli)
        {
            mejor = default; mejorVis = 0; mejorHeli = 0; bool hay = false; float mejorPuntaje = float.MinValue;
            float[] distancias = { 3.8f, 6f, 9f, 13f };
            float[] giros = { 0f, 20f, -20f, 40f, -40f, 65f, -65f, 90f, -90f, 125f, -125f };
            foreach (float dist in distancias)
                foreach (float giro in giros)
                {
                    var p = centro + Quaternion.Euler(0f, giro, 0f) * haciaGrupo * dist;
                    p.y = centro.y;
                    if (!UnityEngine.AI.NavMesh.SamplePosition(p, out var nh, 1.5f, UnityEngine.AI.NavMesh.AllAreas) || OperacionDirector.Plano(nh.position, p).magnitude > 1.5f) continue;   // no sobre techos ni dentro de casas
                    if (PisoBajo(p, out float piso)) p.y = piso + OperacionDirector.AlturaDeCamaraFinal; else p.y = centro.y - 0.8f + OperacionDirector.AlturaDeCamaraFinal;
                    if (!CamaraFinalLibre(p, heliBase, rumbo, tiradoresFinales, out int vis, out int heliVis, out int libres)) continue;
                    float puntaje = heliVis * 4f + vis * 5f + libres * 0.1f - dist * 0.25f - Mathf.Abs(giro) * 0.04f;
                    if (vis == 0 && tiradoresFinales.Count > 0) puntaje -= 6f;
                    if (puntaje > mejorPuntaje) { mejorPuntaje = puntaje; mejor = p; mejorVis = vis; mejorHeli = heliVis; hay = true; }
                }
            return hay;
        }

        // Ultimo recurso: los tiradores reales quedaron entre casas sin lugar para la camara; se los pone en fila sobre el NavMesh detras del helipuerto.
        internal Vector3 ReubicarTiradoresEnFila(Vector3 punto0, Vector3 lateral, Vector3 atras)
        {
            var suma = Vector3.zero; int n = 0;
            for (int i = 0; i < tiradoresFinales.Count; i++)
            {
                var s = tiradoresFinales[i]; if (s == null) continue;
                var deseada = punto0 + lateral * ((i - 1) * 3.4f);
                if (!UnityEngine.AI.NavMesh.SamplePosition(deseada, out var h, 8f, UnityEngine.AI.NavMesh.AllAreas)) continue;
                s.transform.position = new Vector3(h.position.x, h.position.y, h.position.z);
                ApoyoEnElPiso.Apoyar(s.transform);
                suma += s.transform.position; n++;
            }
            return n > 0 ? suma / n : Vector3.zero;
        }

        // Mira al helicoptero pero sin levantar tanto la camara: queda abajo del encuadre y los tiradores entran en cuadro.
        internal static Quaternion RotacionHaciaElHeli(Vector3 pos, Vector3 heliPos)
        {
            var d = heliPos - pos;
            var plano = new Vector3(d.x, 0f, d.z);
            float elev = Mathf.Atan2(d.y, Mathf.Max(0.1f, plano.magnitude)) * Mathf.Rad2Deg;
            float cabeceo = Mathf.Clamp(elev * 0.6f, 0f, 22f);
            float yaw = plano.sqrMagnitude > 0.01f ? Mathf.Atan2(plano.x, plano.z) * Mathf.Rad2Deg : 0f;
            return Quaternion.Euler(-cabeceo, yaw, 0f);
        }
    }
}
