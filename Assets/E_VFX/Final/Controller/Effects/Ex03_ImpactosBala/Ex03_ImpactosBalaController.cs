// VFXFinal · A6 · contrato v1
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;

namespace DaVinci.VFXFinal.Controller.Effects
{
    /// <summary>
    /// Controller de impactos de bala (EX-03, efecto 26): <see cref="BulletImpactResolved"/> con superficie distinta de
    /// <see cref="SurfaceKind.Flesh"/> -> <see cref="ImpactCue"/> (punto, normal normalizada, superficie). La carne la
    /// resuelve PS-04. Una normal nula (o inválida) se reemplaza por la opuesta a la bala, y si tampoco hay, por arriba.
    /// </summary>
    public sealed class Ex03_ImpactosBalaController : ControllerBase
    {
        public Ex03_ImpactosBalaController(IDomainBus domain, ICueBus cues, IClock clock, ILog log)
            : base(domain, cues, clock, log)
        {
            On<BulletImpactResolved>(OnImpact);
        }

        /// <summary>Cues publicados (diagnóstico y tests).</summary>
        public int PublishedCount { get; private set; }

        /// <summary>Impactos en carne ignorados.</summary>
        public int SkippedCount { get; private set; }

        private void OnImpact(in BulletImpactResolved fact)
        {
            if (fact.Surface == SurfaceKind.Flesh)
            {
                SkippedCount++;
                return;
            }

            var cue = new ImpactCue(fact.Point, SafeNormal(fact.Normal, fact.Direction), fact.Surface);
            PublishedCount++;
            Cues.Publish(in cue);
        }

        /// <summary>Normal normalizada; si es nula, la opuesta a la bala; si tampoco, (0, 1, 0).</summary>
        public static Vector3 SafeNormal(Vector3 normal, Vector3 bulletDirection)
        {
            if (TryNormalize(normal, out Vector3 n))
            {
                return n;
            }

            if (TryNormalize(new Vector3(-bulletDirection.x, -bulletDirection.y, -bulletDirection.z), out Vector3 back))
            {
                return back;
            }

            return new Vector3(0f, 1f, 0f);
        }

        private static bool TryNormalize(Vector3 v, out Vector3 result)
        {
            float sq = v.x * v.x + v.y * v.y + v.z * v.z;
            if (!(sq > 1e-10f) || float.IsInfinity(sq))
            {
                result = Vector3.zero;
                return false;
            }

            float inv = 1f / Mathf.Sqrt(sq);
            result = new Vector3(v.x * inv, v.y * inv, v.z * inv);
            return true;
        }
    }
}
