// VFXFinal · Fase Coherencia · P2.12: fuego, explosión, humo, clima y calor · contrato v2-SP
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using UnityEngine;
using V = DaVinci.VFXFinal.Integration.SP.Variantes.VarianteEfectos;

namespace DaVinci.VFXFinal.Integration.SP.Variantes
{
    public static class VariantesFuego
    {
        /// <summary>Separa los ids de los gemelos de humo de los ids del juego.</summary>
        public const int IdDeGemelo = 100000000;

        /// <summary>Cada cuánto cambia el régimen de clima y atmósfera.</summary>
        public const float SegundosDeRegimen = 45f;

        public static void Registrar(V v)
        {
            v.Agregar<ExplosionBurstCue>(Explosion);
            v.Agregar<CraterCue>(Crater);
            v.Agregar<FireFxCue>(Fuego);
            v.Agregar<FlameCue>(Llama);
            v.Agregar<FirePoolCue>(Incendiaria);
            v.Agregar<FireSpreadCue>(Propagacion);
            v.Agregar<BurnVisualCue>(Carbonizacion);
            v.Agregar<HeatGlowCue>(Brasas);
            v.Agregar<HeatHazeCue>(Calor);
            v.Agregar<SignalSmokeCue>(Humo);
            v.Agregar<AtmosphereCue>(Atmosfera);
            v.Agregar<PrecipitationCue>(Clima);
            v.Agregar<CameraShakeCue>(Sacudida);
        }

        /// <summary>
        /// PS-01: el tipo (cañón, granada, incendiaria, barril) y la superficie son los del juego; varían tamaño, eje y,
        /// sobre tierra, pasto o agua, una segunda columna corrida.
        /// </summary>
        private static void Explosion(V v, string efecto, float k, in ExplosionBurstCue c, ICueBus bus)
        {
            uint s = V.Semilla(20, c.Position);
            float escala = c.Scale * V.Elegir(s, 0, 0.85f, 1f, 1.15f, 1.3f);
            Vector3 lado = Quaternion.AngleAxis(V.Indice(s, 1, 8) * 45f, Vector3.up) * Vector3.forward;
            Vector3 eje = (c.Normal + lado * V.Elegir(s, 2, 0f, 0.15f, 0.35f)).normalized;
            var r = new ExplosionBurstCue(c.Kind, c.Position, eje, escala, c.Surface);
            bus.Publish(in r);
            bool columna = c.Surface == SurfaceKind.Dirt || c.Surface == SurfaceKind.Grass || c.Surface == SurfaceKind.Water;
            if (columna && V.Indice(s, 3, 3) == 0)
            {
                var eco = new ExplosionBurstCue(c.Kind, c.Position + lado * escala, Vector3.up, escala * 0.45f, c.Surface);
                bus.Publish(in eco);
            }
        }

        /// <summary>EX-05: cráter chico, medio o grande.</summary>
        private static void Crater(V v, string efecto, float k, in CraterCue c, ICueBus bus)
        {
            uint s = V.Semilla(21, c.CraterId);
            var r = new CraterCue(c.CraterId, c.Position, c.Normal, c.Radius * V.Elegir(s, 0, 0.8f, 0.95f, 1.1f, 1.3f), c.Surface, c.Active);
            bus.Publish(in r);
        }

        /// <summary>PS-03: fuego bajo y ancho, alto o vivo; la lluvia lo aplaca.</summary>
        private static void Fuego(V v, string efecto, float k, in FireFxCue c, ICueBus bus)
        {
            uint s = V.Semilla(22, c.FireId);
            var r = new FireFxCue(c.FireId, c.Position, c.Radius * V.Elegir(s, 0, 0.8f, 1f, 1.2f, 1.4f),
                Mathf.Clamp01(c.Intensity01 * V.Elegir(s, 1, 0.75f, 0.9f, 1.15f) * (1f - 0.3f * v.Lluvia)), c.Active);
            bus.Publish(in r);
        }

        /// <summary>SH-TR-03: altura de llama por foco.</summary>
        private static void Llama(V v, string efecto, float k, in FlameCue c, ICueBus bus)
        {
            uint s = V.Semilla(23, c.FlameId);
            var r = new FlameCue(c.FlameId, c.Position, c.Size * V.Elegir(s, 0, 0.7f, 0.9f, 1.15f, 1.4f) * (1f - 0.2f * v.Lluvia),
                Mathf.Clamp01(c.Intensity01 * V.Elegir(s, 1, 0.8f, 1f, 1.15f)), c.Active);
            bus.Publish(in r);
        }

        /// <summary>EC-02: contorno del charco de fuego (la duración es del juego).</summary>
        private static void Incendiaria(V v, string efecto, float k, in FirePoolCue c, ICueBus bus)
        {
            uint s = V.Semilla(24, c.AreaId);
            var r = new FirePoolCue(c.AreaId, c.Position, c.Radius * V.Elegir(s, 0, 0.9f, 0.97f, 1.04f, 1.12f), c.DurationSeconds, c.Active);
            bus.Publish(in r);
        }

        /// <summary>EX-02: arco alto, rasante o doble.</summary>
        private static void Propagacion(V v, string efecto, float k, in FireSpreadCue c, ICueBus bus)
        {
            uint s = V.Semilla(25, c.To);
            Vector3 alto = Vector3.up * V.Elegir(s, 0, -0.2f, 0f, 0.35f, 0.7f);
            var r = new FireSpreadCue(c.From + alto, c.To);
            bus.Publish(in r);
            if (V.Indice(s, 1, 3) == 0 && v.Lluvia <= 0f)
            {
                var chispa = new FireSpreadCue(c.From, c.To + new Vector3(V.Elegir(s, 2, -0.5f, 0.5f), 0.3f, V.Elegir(s, 3, -0.5f, 0.5f)));
                bus.Publish(in chispa);
            }
        }

        /// <summary>SH-OP-03: de dónde arranca la mancha de hollín y qué tan caliente queda.</summary>
        private static void Carbonizacion(V v, string efecto, float k, in BurnVisualCue c, ICueBus bus)
        {
            uint s = V.Semilla(26, c.Target);
            Vector3 corrido = new Vector3(V.Elegir(s, 0, -0.4f, 0f, 0.4f), V.Elegir(s, 1, -0.3f, 0f, 0.3f), V.Elegir(s, 2, -0.4f, 0f, 0.4f));
            var r = new BurnVisualCue(c.Target, Mathf.Clamp01(c.Burn01 * V.Elegir(s, 3, 0.85f, 1f, 1.1f)),
                Mathf.Clamp01(c.Heat01 * V.Elegir(s, 4, 0.7f, 0.95f, 1.2f)), c.WorldOrigin + corrido);
            bus.Publish(in r);
        }

        /// <summary>SH-EL-02: brasas tibias o vivas, que se enfrían antes o después (la lluvia las enfría rápido).</summary>
        private static void Brasas(V v, string efecto, float k, in HeatGlowCue c, ICueBus bus)
        {
            uint s = V.Semilla(27, c.Target);
            var r = new HeatGlowCue(c.Target, Mathf.Clamp01(c.Heat01 * V.Elegir(s, 0, 0.7f, 0.9f, 1.15f)),
                c.CoolSeconds * V.Elegir(s, 1, 0.7f, 1f, 1.4f) * (1f - 0.35f * v.Lluvia));
            bus.Publish(in r);
        }

        /// <summary>SH-EL-04: tamaño y fuerza de la columna de calor.</summary>
        private static void Calor(V v, string efecto, float k, in HeatHazeCue c, ICueBus bus)
        {
            uint s = V.Semilla(28, c.SourceId);
            var r = new HeatHazeCue(c.SourceId, c.Position, c.Radius * V.Elegir(s, 0, 0.8f, 1f, 1.2f, 1.45f),
                Mathf.Clamp01(c.Strength01 * V.Elegir(s, 1, 0.75f, 1f, 1.2f) * (1f - 0.4f * v.Lluvia)), c.Active);
            bus.Publish(in r);
        }

        /// <summary>EX-01: el color dice el uso y no cambia; varían los penachos (1 a 3) y cómo se abren.</summary>
        private static void Humo(V v, string efecto, float k, in SignalSmokeCue c, ICueBus bus)
        {
            uint s = V.Semilla(29, c.FlareId);
            bus.Publish(in c);
            int gemelos;
            if (c.Active)
            {
                gemelos = V.Indice(s, 0, 3);
                v.Gemelos[c.FlareId] = gemelos;
            }
            else
            {
                v.Gemelos.TryGetValue(c.FlareId, out gemelos);
                v.Gemelos.Remove(c.FlareId);
            }

            for (int i = 1; i <= gemelos; i++)
            {
                Vector3 lado = Quaternion.AngleAxis(V.Indice(s, i, 8) * 45f, Vector3.up) * Vector3.forward;
                var penacho = new SignalSmokeCue(c.FlareId + i * IdDeGemelo, c.Position + lado * V.Elegir(s, i + 3, 0.35f, 0.6f, 0.9f),
                    c.Color, c.Active);
                bus.Publish(in penacho);
            }
        }

        /// <summary>Régimen (0..3) del tramo de tiempo actual.</summary>
        private static uint Regimen(V v, int tipo, int extra) => V.Semilla(tipo, Mathf.FloorToInt(v.Segundos() / SegundosDeRegimen), extra);

        /// <summary>PP-02: cuatro densidades por tramo; la lluvia limpia el polvo.</summary>
        private static void Atmosfera(V v, string efecto, float k, in AtmosphereCue c, ICueBus bus)
        {
            uint s = Regimen(v, 30, (int)c.Theme);
            var r = new AtmosphereCue(c.Theme, Mathf.Clamp01(c.Density01 * V.Elegir(s, 0, 0.75f, 0.95f, 1.15f, 1.35f)),
                Mathf.Clamp01(c.Dust01 * V.Elegir(s, 1, 0.8f, 1f, 1.3f) * (1f - 0.5f * v.Lluvia)), c.BlendSeconds);
            bus.Publish(in r);
        }

        /// <summary>EX-06: llovizna, lluvia, cerrada o tormenta (y lo mismo en ceniza), con viento que rola.</summary>
        private static void Clima(V v, string efecto, float k, in PrecipitationCue c, ICueBus bus)
        {
            uint s = Regimen(v, 31, (int)c.Kind);
            float intensidad = Mathf.Clamp01(c.Intensity01 * V.Elegir(s, 0, 0.55f, 0.85f, 1.1f, 1.4f));
            v.Lluvia = c.Kind == PrecipitationKind.Rain ? intensidad : 0f;
            v.Ceniza = c.Kind == PrecipitationKind.Ash ? intensidad : 0f;
            var r = new PrecipitationCue(c.Kind, intensidad, V.Desviar(c.Wind, V.Elegir(s, 1, -25f, -10f, 10f, 25f)));
            bus.Publish(in r);
        }

        /// <summary>EC-01 / EC-02: golpe seco o temblor largo.</summary>
        private static void Sacudida(V v, string efecto, float k, in CameraShakeCue c, ICueBus bus)
        {
            uint s = V.Semilla(32, c.WorldPosition);
            var r = new CameraShakeCue(c.WorldPosition, Mathf.Clamp01(c.Strength01 * V.Elegir(s, 0, 0.8f, 1f, 1.2f)),
                c.DurationSeconds * V.Elegir(s, 1, 0.75f, 1f, 1.35f));
            bus.Publish(in r);
        }
    }
}
