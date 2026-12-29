using System.Collections.Generic;
using UnityEngine;

namespace SP.Zombis
{
    public enum RitmoDelDirector { Subida, Pico, Descenso, Relajacion }

    // Director basico (solo quien tiene la autoridad): estima la intensidad de cada superviviente y alterna subida, pico, descenso y
    // relajacion; manda hordas desde fuera de la vista (casi siempre por detras, segun la distancia recorrida) y repone especiales.
    public sealed class DirectorZombi
    {
        public const float UmbralDePico = 0.65f, UmbralDeCalma = 0.3f, SegundosDePico = 4f, SegundosDeRelajacion = 30f, EntreTandas = 16f;
        public const float EnfriamientoDeEspecial = 45f, DistanciaMinima = 13f;

        public RitmoDelDirector Ritmo { get; private set; } = RitmoDelDirector.Relajacion;
        public readonly float[] Intensidad = new float[4];
        public bool Activo = true;
        public float Tamano = 1f;   // multiplica las hordas
        public int Tandas { get; private set; }
        public int Semilla { get; }

        readonly NivelZombi nivel;
        readonly System.Random azar;
        readonly int[] vida = new int[4];
        readonly List<Vector3> candidatos = new List<Vector3>();
        float reloj, proximaTanda = 6f, especial = EnfriamientoDeEspecial;
        int pendientes;
        float entreAparicion;
        bool porDetras = true;

        public DirectorZombi(NivelZombi nivel, int semilla)
        {
            this.nivel = nivel; Semilla = semilla; azar = new System.Random(semilla);
            reloj = SegundosDeRelajacion - 8f;   // la primera subida llega pronto
        }

        public void Reiniciar()
        {
            Ritmo = RitmoDelDirector.Relajacion; reloj = SegundosDeRelajacion - 10f; pendientes = 0; especial = EnfriamientoDeEspecial; proximaTanda = 6f;
            for (int i = 0; i < 4; i++) { Intensidad[i] = 0f; vida[i] = 0; }
        }

        public void SumarBaja(Vector3 posicion)
        {
            var s = nivel.Supervivientes;
            for (int i = 0; i < s.Count; i++)
                if (s[i].EnPie && (s[i].transform.position - posicion).sqrMagnitude < 36f) Intensidad[i] = Mathf.Min(1f, Intensidad[i] + 0.035f);
        }

        // Pide 'cuantos' infectados; salen de a uno.
        public void Horda(int cuantos) { pendientes = Mathf.Min(pendientes + Mathf.RoundToInt(cuantos * Tamano * SP.Adaptativa.Adaptacion.Cantidad), HordaZombi.Tope); Tandas++; porDetras = azar.NextDouble() < 0.75; }

        public float IntensidadMaxima()
        {
            float m = 0f;
            foreach (var i in Intensidad) m = Mathf.Max(m, i);
            return m;
        }

        public void Paso(float dt)
        {
            var s = nivel.Supervivientes;
            for (int i = 0; i < s.Count; i++)
            {
                int ahora = s[i].Salud.Current;
                if (ahora < vida[i]) Intensidad[i] = Mathf.Min(1f, Intensidad[i] + (vida[i] - ahora) / (float)Mathf.Max(1, s[i].Salud.MaxHealth) + (ahora == 0 ? 0.5f : 0f));
                else Intensidad[i] = Mathf.Max(0f, Intensidad[i] - 0.05f * dt);
                vida[i] = ahora;
            }

            entreAparicion -= dt;
            if (pendientes > 0 && entreAparicion <= 0f && nivel.Horda.EnUso.Count < HordaZombi.Tope)
            {
                if (ElegirAparicion(porDetras, out var p))
                {
                    var inf = nivel.Horda.Aparecer(p + new Vector3((float)azar.NextDouble() - 0.5f, 0f, (float)azar.NextDouble() - 0.5f));
                    if (inf != null) pendientes--;
                }
                entreAparicion = 0.25f;
            }
            if (!Activo) return;

            reloj += dt;
            float maxima = IntensidadMaxima();
            switch (Ritmo)
            {
                case RitmoDelDirector.Subida:
                    proximaTanda -= dt; especial -= dt;
                    if (proximaTanda <= 0f) { Horda(5 + azar.Next(4)); proximaTanda = EntreTandas / SP.Adaptativa.Adaptacion.Agresividad; }
                    if (especial <= 0f && nivel.EspecialesVivos() == 0 && ElegirAparicion(false, out var donde))
                    {
                        nivel.CrearEspecialAlAzar(azar, donde);
                        especial = EnfriamientoDeEspecial / SP.Adaptativa.Adaptacion.Agresividad;
                    }
                    if (maxima >= UmbralDePico || reloj > 45f) Pasar(RitmoDelDirector.Pico);
                    break;
                case RitmoDelDirector.Pico:
                    if (reloj >= SegundosDePico) Pasar(RitmoDelDirector.Descenso);
                    break;
                case RitmoDelDirector.Descenso:
                    if (maxima <= UmbralDeCalma) Pasar(RitmoDelDirector.Relajacion);
                    break;
                default:
                    if (reloj >= SegundosDeRelajacion) { Pasar(RitmoDelDirector.Subida); proximaTanda = 3f; }
                    break;
            }
        }

        void Pasar(RitmoDelDirector r) { Ritmo = r; reloj = 0f; }

        public bool ElegirAparicion(bool detras, out Vector3 punto)
        {
            float equipo = nivel.FlujoDelEquipo();
            var s = nivel.Supervivientes;
            candidatos.Clear();
            for (int pasada = 0; pasada < 2 && candidatos.Count == 0; pasada++)
                foreach (var t in nivel.Apariciones)
                {
                    Vector3 p = t.position;
                    float f = nivel.Flujo(p) - equipo;
                    if (pasada == 0 && (detras ? f > 4f || f < -45f : f < -4f || f > 45f)) continue;
                    if (Mathf.Abs(f) > 55f || nivel.EnElRefugio(p)) continue;
                    bool malo = false;
                    foreach (var q in s)
                    {
                        if (!q.Vivo) continue;
                        float d = (q.transform.position - p).magnitude;
                        if (d < DistanciaMinima || (d < 45f && Vision.Libre(q.transform.position + Vector3.up * 0.6f, p + Vector3.up * 1.4f))) { malo = true; break; }
                    }
                    if (!malo) candidatos.Add(p);
                }
            punto = candidatos.Count > 0 ? candidatos[azar.Next(candidatos.Count)] : default;
            return candidatos.Count > 0;
        }
    }
}
