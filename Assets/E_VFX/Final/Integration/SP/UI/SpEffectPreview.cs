// VFXFinal · WP-26 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Game.UI;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Integration.SP.UI
{
    /// <summary>
    /// "Probar" de los efectos que se pueden disparar solos: delante de la cámara, a unos doce metros. Los de logro
    /// publican su cue (lo ve su vista) y los de explosión publican <c>ExplosionObserved</c> (lo ve el modelo espejo y de
    /// ahí salen los efectos). El resto —persistentes, de pantalla y los que dependen de un soldado o un objeto del
    /// juego— se ven sólo jugando: el botón queda apagado. Con el efecto apagado el controller ni llega acá.
    /// </summary>
    public sealed class SpEffectPreview : IEffectPreview
    {
        private const float Distance = 12f;

        private ICueBus _cues;
        private IDomainBus _domain;

        public SpEffectPreview(ICueBus cues, IDomainBus domain)
        {
            Bind(cues, domain);
        }

        /// <summary>
        /// Cambia los buses. El ámbito se arma de nuevo en cada escena principal y al encender la integración, y el panel
        /// vive entre escenas: el arranque le pasa los del ámbito vivo, o null y null si no hay puente (G3-01).
        /// </summary>
        public void Bind(ICueBus cues, IDomainBus domain)
        {
            _cues = cues;
            _domain = domain;
        }

        public bool CanPreview(string effectCode)
        {
            return KindOf(effectCode) != Recipe.None && (_cues != null || _domain != null);
        }

        public PreviewResult Preview(string effectCode)
        {
            Recipe recipe = KindOf(effectCode);
            Camera camera = Camera.main;
            if (recipe == Recipe.None || camera == null)
            {
                return PreviewResult.NotAvailable;
            }

            Vector3 point = PointAhead(camera);
            switch (recipe)
            {
                case Recipe.Shell:
                    return Explode(ExplosionKind.Shell, point);
                case Recipe.Incendiary:
                    return Explode(ExplosionKind.Incendiary, point);
                case Recipe.HitMarker:
                    return Send(new HitMarkerCue(HitZone.Body, false, 1f));
                case Recipe.Headshot:
                    return Send(new HeadshotBurstCue(point, -camera.transform.forward));
                case Recipe.KillConfirm:
                    return Send(new KillConfirmCue(point, 85, true, false));
                case Recipe.MultiKill:
                    return Send(new MultiKillCue(3));
                case Recipe.Pickup:
                    return Send(new PickupAbsorbCue(point, EntityId.None, PickupKind.Medkit));
                case Recipe.Banner:
                    return Send(new MissionBannerCue(BannerKind.MissionComplete, 1, 125f, 12, 4, 1800));
                case Recipe.Medal:
                    return Send(new MedalToastCue(AchievementId.PrimeraSangre, MedalTier.Gold));
                case Recipe.Victory:
                    return Send(new VictoryFinaleCue(point, 5000));
                default:
                    return PreviewResult.NotAvailable;
            }
        }

        private enum Recipe
        {
            None = 0,
            Shell,
            Incendiary,
            HitMarker,
            Headshot,
            KillConfirm,
            MultiKill,
            Pickup,
            Banner,
            Medal,
            Victory,
        }

        private static Recipe KindOf(string code)
        {
            switch (code)
            {
                case "PS-01":
                case "PS-02":
                case "EX-05":
                case "SH-EL-02":
                case "SH-EL-04":
                case "PP-01":
                    return Recipe.Shell;
                case "PS-03":
                case "SH-TR-03":
                    return Recipe.Incendiary;
                case "LG-01": return Recipe.HitMarker;
                case "LG-02": return Recipe.Headshot;
                case "LG-03": return Recipe.KillConfirm;
                case "LG-05": return Recipe.MultiKill;
                case "LG-07": return Recipe.Pickup;
                case "LG-08": return Recipe.Banner;
                case "LG-09": return Recipe.Medal;
                case "LG-10": return Recipe.Victory;
                default: return Recipe.None;
            }
        }

        private static Vector3 PointAhead(Camera camera)
        {
            Vector3 flat = camera.transform.forward;
            flat.y = 0f;
            flat = flat.sqrMagnitude > 0.0001f ? flat.normalized : Vector3.forward;
            Vector3 point = camera.transform.position + flat * Distance;
            if (Physics.Raycast(point + Vector3.up * 30f, Vector3.down, out RaycastHit hit, 80f))
            {
                return hit.point;
            }

            point.y = camera.transform.position.y - 1.5f;
            return point;
        }

        private PreviewResult Explode(ExplosionKind kind, Vector3 point)
        {
            if (_domain == null)
            {
                return PreviewResult.NotAvailable;
            }

            var command = new ExplosionObserved(ExplosionSource.Charge, kind, point, Vector3.up, 6f, 0.9f, SurfaceKind.Dirt,
                EntityId.None, EntityId.None);
            _domain.Publish(in command);
            return PreviewResult.Fired;
        }

        private PreviewResult Send<T>(T cue) where T : struct, ICue
        {
            if (_cues == null)
            {
                return PreviewResult.NotAvailable;
            }

            _cues.Publish(in cue);
            return PreviewResult.Fired;
        }
    }
}
