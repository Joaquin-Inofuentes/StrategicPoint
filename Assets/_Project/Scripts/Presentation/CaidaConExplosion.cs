using SP.Mensajeria;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SP.Actors;
using SP.Core;
using SP.Mensajeria;

namespace SP.Presentation
{
    // G1 (#66, 2026-12-15): "quedo flotando lo de arriba: deberia caerse y explotar en la caida". Cuando cae el soporte de algo elevado (la pata de un
    // reflector con su plataforma, barandas y lampara; quien este arriba) lo de arriba NO se queda en el aire ni se apaga de golpe: se suelta del escenario,
    // cae con gravedad inclinandose, y al tocar el piso explota (estruendo, onda, bola de fuego) y se parte en trozos CHICOS (Fragmentador: tope por rotura).
    public static class CaidaConExplosion
    {
        public static int Caidas { get; private set; }
        public static int Aterrizajes { get; private set; }
        public const float Gravedad = 20f, GradosDeInclinacion = 28f, SegundosMaximos = 4f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { Caidas = 0; Aterrizajes = 0; }

        // 'pivote' es el padre de todo lo que cae (ya reunido por quien llama). 'ocupante' (opcional) muere con la caida y baja con la estructura.
        public static void Soltar(Transform pivote, Soldier ocupante, Vector3 centroDeLaBase)
        {
            if (pivote == null) return;
            Caidas++;
            pivote.gameObject.AddComponent<EstructuraEnCaida>();
            pivote.SetParent(null, true);
            foreach (var c in pivote.GetComponentsInChildren<Collider>(true)) c.enabled = false;
            if (ocupante != null)
            {
                var d = SP.Player.PlayerInputDriver.Activo; var yo = d != null && d.Brain != null ? d.Brain.Current : null;
                SP.Operacion.TorreDestruible.Matar(ocupante, yo != null ? yo.Id : -1);
                ocupante.transform.SetParent(pivote, true);
            }
            if (!Application.isPlaying) { pivote.gameObject.SetActive(false); return; }
            var corredor = new GameObject("CaidaDeEstructura_" + pivote.name).AddComponent<EstructuraEnCaida>();
            corredor.StartCoroutine(Caer(corredor, pivote, ocupante, centroDeLaBase));
        }

        static float PisoDe(List<Renderer> rs)
        {
            float y = float.MaxValue;
            foreach (var r in rs) if (r != null && r.enabled) y = Mathf.Min(y, r.bounds.min.y);
            return y == float.MaxValue ? 0f : y;
        }

        static IEnumerator Caer(EstructuraEnCaida corredor, Transform pivote, Soldier ocupante, Vector3 centro)
        {
            var rs = new List<Renderer>(pivote.GetComponentsInChildren<Renderer>(false));
            rs.RemoveAll(r => r is ParticleSystemRenderer || r is TrailRenderer || r is LineRenderer);
            var azar = new Vector3(Random.Range(-1f, 1f), 0f, Random.Range(-1f, 1f)); if (azar.sqrMagnitude < 0.05f) azar = Vector3.right;
            var eje = Vector3.Cross(Vector3.up, azar.normalized);
            var pivoteDeGiro = centro + Vector3.up * 1f;
            float v = 0f, t = 0f;
            while (pivote != null && t < SegundosMaximos)
            {
                float dt = Mathf.Min(Time.deltaTime, 0.05f); t += dt;
                v += Gravedad * dt;
                float bajar = v * dt, piso = PisoDe(rs);
                bool aterrizo = piso - bajar <= 0.05f;
                if (aterrizo) bajar = Mathf.Max(0f, piso - 0.05f);
                pivote.position += Vector3.down * bajar;
                pivote.RotateAround(pivoteDeGiro, eje, GradosDeInclinacion * dt);
                if (aterrizo) break;
                yield return null;
            }
            if (pivote != null)
            {
                var punto = new Vector3(pivote.position.x, 0.3f, pivote.position.z);
                var b = new Bounds(pivote.position, Vector3.zero); bool primero = true;
                foreach (var r in rs) if (r != null) { if (primero) { b = r.bounds; primero = false; } else b.Encapsulate(r.bounds); }
                var c = primero ? punto : new Vector3(b.center.x, Mathf.Max(0.5f, b.min.y + 0.5f), b.center.z);
                Suena.En(SfxKind.Explosion, c, 1f, 1f);
                Dibuja.Choque.SpawnExplosion(c, 4.2f, false);
                Dibuja.Choque.SpawnShockwaveRing(new Vector3(c.x, 0.3f, c.z), new Color(0.85f, 0.8f, 0.7f), 6f, 0.7f);
                int cuantas = 0;
                foreach (var r in rs)
                {
                    if (r == null || !r.gameObject.activeInHierarchy || r.GetComponent<TextMesh>() != null) continue;
                    var s = r.transform.lossyScale;
                    if (Mathf.Max(s.x, Mathf.Max(s.y, s.z)) < 0.9f) continue;
                    if (cuantas++ >= 6) break;
                    Fragmentador.Romper(r.transform, c, 6f, 8);
                    r.gameObject.SetActive(false);
                }
                if (ocupante != null)
                {
                    ocupante.transform.SetParent(null, true);   // el cadaver queda en el piso, no se va con el pivote
                    var ang = ocupante.transform.eulerAngles;
                    ocupante.transform.rotation = Quaternion.Euler(0f, ang.y, 0f);
                    ApoyoEnElPiso.Apoyar(ocupante.transform);
                }
                Aterrizajes++;
                pivote.gameObject.SetActive(false);
            }
            if (corredor != null) Object.Destroy(corredor.gameObject);
        }
    }
}
