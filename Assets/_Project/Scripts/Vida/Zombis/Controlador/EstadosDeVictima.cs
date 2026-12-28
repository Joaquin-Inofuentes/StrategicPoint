using System.Collections.Generic;
using SP.Red;
using SP.Zombis;
using UnityEngine;

namespace SP.Vida.Plaga
{
    // Cada estado cambia una magnitud que se puede medir en el superviviente (velocidad, punteria, cadencia, vida, curacion...).
    public enum EstadoV
    {
        Lento, Congelado, Pegado, Derribado, Resbaladizo, Atraido, TiempoLento,             // movimiento
        Cegado, Tinta, Sordo, HudApagado, MiraSacudida,                                     // sentidos
        ArmaTrabada, Desarmado, SinCuracion, VidaReducida, Vulnerable, Marcado, Infectado,  // combate
        Veneno, Sangrado, Parasitos, Quemado, Radiacion                                     // dano en el tiempo (mag = dano por segundo)
    }

    public static class EstadosDeVictima
    {
        public const int Cuantos = 24;

        sealed class Ficha
        {
            public readonly float[] Queda = new float[Cuantos], Mag = new float[Cuantos];
            public int Autor;
            public Vector3 Punto, Ultima, MoverPrevio;
            public float Resto, Reloj;
        }

        static readonly Dictionary<SupervivienteZombi, Ficha> fichas = new Dictionary<SupervivienteZombi, Ficha>();
        static readonly List<SupervivienteZombi> quitar = new List<SupervivienteZombi>();

        // Medicion (la prueba en Play y la huella): dano y estados que causo cada autor.
        public static readonly Dictionary<int, int> DanoPorAutor = new Dictionary<int, int>();
        public static readonly Dictionary<int, int> EstadosPorAutor = new Dictionary<int, int>();   // mascara de bits de EstadoV
        public static System.Action<Vector3> AlLevantarseInfectado;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Limpiar() { fichas.Clear(); DanoPorAutor.Clear(); EstadosPorAutor.Clear(); AlLevantarseInfectado = null; }

        static Ficha De(SupervivienteZombi v)
        {
            if (!fichas.TryGetValue(v, out var f)) fichas[v] = f = new Ficha { Ultima = v.transform.position };
            return f;
        }

        public static bool Tiene(SupervivienteZombi v, EstadoV e) => v != null && fichas.TryGetValue(v, out var f) && f.Queda[(int)e] > 0f;
        public static float Magnitud(SupervivienteZombi v, EstadoV e) => Tiene(v, e) ? fichas[v].Mag[(int)e] : 0f;
        public static float Queda(SupervivienteZombi v, EstadoV e) => Tiene(v, e) ? fichas[v].Queda[(int)e] : 0f;

        public static void Quitar(SupervivienteZombi v, EstadoV e) { if (fichas.TryGetValue(v, out var f)) f.Queda[(int)e] = 0f; }
        public static void Olvidar(SupervivienteZombi v) => fichas.Remove(v);

        // 'mag': factor de velocidad (Lento), dano por segundo (Veneno...), fraccion de vida maxima (VidaReducida). Los venenos se acumulan.
        public static void Aplicar(SupervivienteZombi v, EstadoV e, float segundos, float mag, int autor, Vector3 punto = default)
        {
            if (v == null || !v.Salud.IsAlive) return;
            var f = De(v);
            int i = (int)e;
            bool nuevo = f.Queda[i] <= 0f;
            f.Queda[i] = Mathf.Max(f.Queda[i], segundos);
            if (e == EstadoV.Veneno || e == EstadoV.Parasitos) f.Mag[i] = nuevo ? mag : Mathf.Min(f.Mag[i] + mag * 0.25f, mag * 3f);
            else f.Mag[i] = mag;
            f.Autor = autor; if (punto != default) f.Punto = punto;
            EstadosPorAutor.TryGetValue(autor, out var m); EstadosPorAutor[autor] = m | (1 << i);
        }

        // Todo el dano de la plaga pasa por aca: multiplica por lo que tenga puesto y lo anota.
        public static void Danar(SupervivienteZombi v, int dano, int autor)
        {
            if (v == null || dano <= 0 || !v.Salud.IsAlive) return;
            if (Tiene(v, EstadoV.Vulnerable)) dano = Mathf.CeilToInt(dano * (1f + Magnitud(v, EstadoV.Vulnerable)));
            if (Tiene(v, EstadoV.Marcado)) dano = Mathf.CeilToInt(dano * 1.3f);
            bool infectado = Tiene(v, EstadoV.Infectado);
            int antes = v.Salud.Current;
            v.Salud.TakeDamage(dano, autor);
            DanoPorAutor.TryGetValue(autor, out var t); DanoPorAutor[autor] = t + (antes - v.Salud.Current);
            if (infectado && !v.Salud.IsAlive) { AlLevantarseInfectado?.Invoke(v.transform.position); Quitar(v, EstadoV.Infectado); }
        }

        // La autoridad: vence estados y aplica los danos en el tiempo.
        public static void Paso(float dt)
        {
            quitar.Clear();
            foreach (var par in fichas)
            {
                var v = par.Key; var f = par.Value;
                if (v == null) { quitar.Add(v); continue; }
                Vector3 pos = v.transform.position;
                float movido = dt > 0f ? (pos - f.Ultima).magnitude / dt : 0f;
                f.Ultima = pos; f.Reloj += dt;
                float dps = 0f;
                for (int i = 0; i < Cuantos; i++)
                {
                    if (f.Queda[i] <= 0f) continue;
                    f.Queda[i] -= dt;
                    var e = (EstadoV)i;
                    if (e == EstadoV.Veneno || e == EstadoV.Parasitos || e == EstadoV.Quemado || e == EstadoV.Radiacion) dps += f.Mag[i];
                    else if (e == EstadoV.Sangrado) dps += f.Mag[i] * (movido > 0.5f ? 2.5f : 0.3f);
                    else if (e == EstadoV.VidaReducida)
                    {
                        int tope = Mathf.RoundToInt(v.Salud.MaxHealth * (1f - f.Mag[i]));
                        if (v.Salud.Current > tope) Danar(v, v.Salud.Current - tope, f.Autor);
                    }
                }
                if (dps <= 0f) continue;
                f.Resto += dps * dt;
                int entero = (int)f.Resto;
                if (entero > 0) { f.Resto -= entero; Danar(v, entero, f.Autor); }
            }
            for (int i = 0; i < quitar.Count; i++) fichas.Remove(quitar[i]);
        }

        // Enganche unico en SupervivienteZombi.Paso: lo que el estado le hace al mando de la victima.
        public static void Filtrar(SupervivienteZombi v, ref ComandoDeJugador c)
        {
            if (fichas.Count == 0 || !fichas.TryGetValue(v, out var f)) return;
            float t = f.Reloj;
            bool Hay(EstadoV e) => f.Queda[(int)e] > 0f;
            float M(EstadoV e) => f.Mag[(int)e];
            if (Hay(EstadoV.Atraido))
            {
                Vector3 d = f.Punto - v.transform.position; d.y = 0f;
                var local = Quaternion.Euler(0f, -c.Rumbo, 0f) * d.normalized;
                c.Mover = new Vector2(local.x, local.z) * M(EstadoV.Atraido) + c.Mover * 0.3f;
            }
            if (Hay(EstadoV.Resbaladizo)) { var m = Vector2.Lerp(new Vector2(f.MoverPrevio.x, f.MoverPrevio.y), c.Mover, 0.04f); c.Mover = m; }
            f.MoverPrevio = c.Mover;
            if (Hay(EstadoV.Lento)) c.Mover = Vector2.ClampMagnitude(c.Mover, 1f) * M(EstadoV.Lento);
            if (Hay(EstadoV.TiempoLento)) { c.Mover *= 0.5f; if (t % 0.48f > 0.13f) c.Disparar = false; }
            if (Hay(EstadoV.Congelado) || Hay(EstadoV.Pegado)) c.Mover = Vector2.zero;
            if (Hay(EstadoV.Congelado) || Hay(EstadoV.Derribado)) { c.Mover = Vector2.zero; c.Disparar = c.Recargar = c.Usar = c.Habilidad = c.Empujar = false; }
            if (Hay(EstadoV.MiraSacudida)) { c.Rumbo += Mathf.Sin(t * 23f) * 9f; c.Elevacion += Mathf.Sin(t * 31f) * 7f; }
            if (Hay(EstadoV.Cegado)) { c.Rumbo += Mathf.Sin(t * 3.1f) * 40f; c.Elevacion += Mathf.Sin(t * 2.3f) * 15f; }
            if (Hay(EstadoV.Tinta)) c.Rumbo += Mathf.Sin(t * 2.7f) * 12f;
            if (Hay(EstadoV.ArmaTrabada) && t % 0.48f > 0.13f) c.Disparar = false;
            if (Hay(EstadoV.Desarmado)) c.Disparar = c.Recargar = false;
            if (Hay(EstadoV.SinCuracion)) c.Habilidad = false;
            if (Hay(EstadoV.Parasitos) && c.Empujar) { f.Queda[(int)EstadoV.Parasitos] -= 1.5f; }
        }
    }
}
