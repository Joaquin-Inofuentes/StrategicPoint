// VFXFinal · Fase Coherencia · P2.11: impactos, escombros, sangre, trazadoras y vidrio · contrato v2-SP
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using UnityEngine;
using V = DaVinci.VFXFinal.Integration.SP.Variantes.VarianteEfectos;

namespace DaVinci.VFXFinal.Integration.SP.Variantes
{
    public static class VariantesImpacto
    {
        public static void Registrar(V v)
        {
            v.Agregar<ImpactCue>(Impacto);
            v.Agregar<DebrisBurstCue>(Escombros);
            v.Agregar<GlassCrackCue>(Vidrio);
            v.Agregar<BloodSplatterCue>(Salpicadura);
            v.Agregar<BloodDripCue>(Escurrida);
            v.Agregar<BloodPoolCue>(Charco);
            v.Agregar<TracerCue>(Trazadora);
        }

        /// <summary>EX-03: limpio, rasante, doble, ráfaga de tres o rebote. Los extra quedan a centímetros.</summary>
        private static void Impacto(V v, string efecto, float k, in ImpactCue c, ICueBus bus)
        {
            uint s = V.Semilla(1, c.Point);
            int forma = V.Indice(s, 0, 5);
            float giro = V.Elegir(s, 1, -40f, -20f, 20f, 40f);
            Vector3 lado = Vector3.Cross(c.Normal, Mathf.Abs(c.Normal.y) > 0.9f ? Vector3.right : Vector3.up).normalized;
            Vector3 normal = forma == 1 ? (c.Normal + lado * 0.6f).normalized
                : forma == 4 ? (c.Normal - lado * 0.9f).normalized
                : c.Normal;
            var principal = new ImpactCue(c.Point, normal, c.Surface);
            bus.Publish(in principal);
            if (forma == 2 || forma == 3)
            {
                var extra = new ImpactCue(c.Point + lado * V.Elegir(s, 2, 0.05f, 0.09f), V.Desviar(c.Normal, giro, 0.2f), c.Surface);
                bus.Publish(in extra);
            }

            if (forma == 3)
            {
                var tercero = new ImpactCue(c.Point - lado * 0.07f, V.Desviar(c.Normal, -giro, 0.5f), c.Surface);
                bus.Publish(in tercero);
            }
        }

        /// <summary>PS-02: cuatro tamaños de ráfaga y dirección propia; lluvia asienta el polvo.</summary>
        private static void Escombros(V v, string efecto, float k, in DebrisBurstCue c, ICueBus bus)
        {
            uint s = V.Semilla(2, c.Position);
            float cantidad = c.Amount01 * V.Elegir(s, 0, 0.55f, 0.8f, 1f, 1.3f) * (v.Lluvia > 0f ? 0.85f : 1f);
            Vector3 dir = V.Desviar(c.Direction, V.Elegir(s, 1, -30f, -12f, 12f, 30f), V.Elegir(s, 2, 0f, 0.25f, 0.6f));
            var r = new DebrisBurstCue(c.Position, dir, c.Material, Mathf.Clamp01(cantidad), c.Hot);
            bus.Publish(in r);
        }

        /// <summary>SH-TR-02: telaraña chica o grande, centro corrido y esquirlas hacia distinto lado.</summary>
        private static void Vidrio(V v, string efecto, float k, in GlassCrackCue c, ICueBus bus)
        {
            uint s = V.Semilla(3, c.WorldPoint);
            Vector3 corrido = new Vector3(V.Elegir(s, 0, -0.05f, 0f, 0.05f), V.Elegir(s, 1, -0.04f, 0f, 0.04f), 0f);
            var r = new GlassCrackCue(c.Target, c.WorldPoint + corrido, Mathf.Clamp01(c.Crack01 * V.Elegir(s, 2, 0.75f, 0.9f, 1f, 1.25f)),
                c.Shatter, V.Desviar(c.Direction, V.Elegir(s, 3, -25f, 0f, 25f), V.Elegir(s, 4, 0f, 0.3f)));
            bus.Publish(in r);
        }

        /// <summary>PS-04: cono, lateral, alto o abierto (doble).</summary>
        private static void Salpicadura(V v, string efecto, float k, in BloodSplatterCue c, ICueBus bus)
        {
            uint s = V.Semilla(4, c.Position);
            int forma = V.Indice(s, 0, 4);
            float cantidad = Mathf.Clamp01(c.Amount01 * V.Elegir(s, 1, 0.6f, 1f, 1.25f, 1.5f));
            Vector3 dir = forma == 1 ? V.Desviar(c.Direction, V.Elegir(s, 2, -55f, 55f))
                : forma == 2 ? V.Desviar(c.Direction, 0f, 0.9f)
                : c.Direction;
            var r = new BloodSplatterCue(c.Position, dir, cantidad);
            bus.Publish(in r);
            if (forma == 3)
            {
                var extra = new BloodSplatterCue(c.Position, V.Desviar(c.Direction, V.Elegir(s, 3, -35f, 35f), 0.2f), cantidad * 0.5f);
                bus.Publish(in extra);
            }
        }

        /// <summary>SH-OP-04: cuánto mancha y dónde arranca el chorreo.</summary>
        private static void Escurrida(V v, string efecto, float k, in BloodDripCue c, ICueBus bus)
        {
            uint s = V.Semilla(5, c.WorldPoint);
            Vector3 corrido = new Vector3(0f, V.Elegir(s, 0, -0.08f, -0.03f, 0.03f, 0.08f), 0f);
            var r = new BloodDripCue(c.Target, c.WorldPoint + corrido, c.Normal,
                Mathf.Clamp01(c.Amount01 * V.Elegir(s, 1, 0.65f, 0.85f, 1.1f, 1.35f) * (v.Lluvia > 0f ? 0.7f : 1f)));
            bus.Publish(in r);
        }

        /// <summary>SH-TR-04: cuatro tamaños; en pendiente corre más rápido y llega más lejos; lluvia y ceniza lo apagan.</summary>
        private static void Charco(V v, string efecto, float k, in BloodPoolCue c, ICueBus bus)
        {
            uint s = V.Semilla(6, c.PoolId);
            float pendiente = Mathf.Clamp01((1f - c.Normal.y) * 4f);
            float radio = c.Radius * V.Elegir(s, 0, 0.75f, 0.95f, 1.2f, 1.4f) * (1f + pendiente * 0.3f)
                * (v.Lluvia > 0f ? 0.8f : 1f) * (v.Ceniza > 0f ? 0.9f : 1f);
            float crece = c.GrowSeconds * V.Elegir(s, 1, 0.7f, 1f, 1.4f) * (1f - pendiente * 0.4f);
            var r = new BloodPoolCue(c.PoolId, c.Position, c.Normal, radio, crece, c.Active);
            bus.Publish(in r);
        }

        /// <summary>EX-04: cuatro velocidades (estela corta a larga); con lluvia o ceniza se ve pasar más lento.</summary>
        private static void Trazadora(V v, string efecto, float k, in TracerCue c, ICueBus bus)
        {
            uint s = V.Semilla(7, c.End);
            float velocidad = c.Speed * V.Elegir(s, 0, 0.7f, 0.85f, 1f, 1.2f) * (v.Lluvia > 0f || v.Ceniza > 0f ? 0.85f : 1f);
            var r = new TracerCue(c.Origin, c.End, velocidad);
            bus.Publish(in r);
        }
    }
}
