using System.Collections.Generic;
using UnityEngine;

namespace SP.Efectos
{
    public enum CalidadDeCampo { Baja, Media, Alta }

    // Lo que declara cada efecto (regla R6), a calidad alta. Escalado() lo ajusta a la calidad actual.
    public readonly struct TopeDeEfecto
    {
        public readonly int Particulas, Instancias;
        public readonly float Distancia;

        public TopeDeEfecto(int particulas, int instancias, float distancia)
        {
            Particulas = particulas;
            Instancias = instancias;
            Distancia = distancia;
        }

        public TopeDeEfecto Escalado(float factor) => new TopeDeEfecto(
            Particulas <= 0 ? 0 : Mathf.Max(1, Mathf.RoundToInt(Particulas * factor)),
            Instancias <= 0 ? 0 : Mathf.Max(1, Mathf.RoundToInt(Instancias * factor)),
            Distancia * Mathf.Lerp(0.6f, 1f, factor));
    }

    // Presupuesto global de SP.Efectos (7.C): particulas vivas, emisores activos y CPU por cuadro.
    public static class PresupuestoDeEfectos
    {
        public const int MaxParticulas = 6000;
        public const int MaxEmisores = 250;
        public const float MaxMsPorCuadro = 2f;

        static readonly List<ParticleSystem> sistemas = new List<ParticleSystem>(256);
        static int vivas;

        public static CalidadDeCampo Calidad { get; set; } = CalidadDeCampo.Alta;
        public static float Factor => Calidad == CalidadDeCampo.Baja ? 0.4f : Calidad == CalidadDeCampo.Media ? 0.7f : 1f;
        public static int TopeGlobalDeParticulas => Mathf.RoundToInt(MaxParticulas * Factor);
        public static int TopeGlobalDeEmisores => Mathf.RoundToInt(MaxEmisores * Factor);
        public static int ParticulasVivas => vivas;
        public static int EmisoresActivos { get; private set; }
        // Lo mide el director: cuanto tardo el ultimo Tick de todos los efectos.
        public static float MsDelUltimoCuadro { get; internal set; }

        // Cuantas particulas de las pedidas se pueden emitir ahora. Las concedidas se descuentan hasta el proximo Contar().
        public static int Conceder(int pedidas)
        {
            int n = Mathf.Clamp(pedidas, 0, Mathf.Max(0, TopeGlobalDeParticulas - vivas));
            vivas += n;
            return n;
        }

        public static bool AbrirEmisor()
        {
            if (EmisoresActivos >= TopeGlobalDeEmisores || vivas >= TopeGlobalDeParticulas) return false;
            EmisoresActivos++;
            return true;
        }

        public static void CerrarEmisor()
        {
            if (EmisoresActivos > 0) EmisoresActivos--;
        }

        // Todo ParticleSystem de SP.Efectos se anota para contar las particulas vivas de verdad.
        public static void Registrar(ParticleSystem ps)
        {
            if (ps != null) sistemas.Add(ps);
        }

        public static void Olvidar(ParticleSystem ps) => sistemas.Remove(ps);

        public static void Contar()
        {
            int total = 0;
            for (int i = sistemas.Count - 1; i >= 0; i--)
            {
                if (sistemas[i] == null) { sistemas.RemoveAt(i); continue; }
                total += sistemas[i].particleCount;
            }
            vivas = total;
        }

        // Distancia a la camara principal; sin camara (pruebas) todo esta en rango.
        public static bool EnRango(Vector3 punto, float distancia)
        {
            var camara = SP.Core.CamaraPrincipal.Actual;
            return camara == null || (camara.transform.position - punto).sqrMagnitude <= distancia * distancia;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Reiniciar()
        {
            sistemas.Clear();
            vivas = 0;
            EmisoresActivos = 0;
            MsDelUltimoCuadro = 0f;
            Calidad = CalidadDeCampo.Alta;
        }
    }
}
