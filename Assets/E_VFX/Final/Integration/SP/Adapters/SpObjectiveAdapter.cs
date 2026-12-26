// VFXFinal · WP-13 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Integration.SP.Bootstrap;
using DaVinci.VFXFinal.Integration.SP.Ports;
using global::SP.Actors;
using global::SP.Operacion;
using global::SP.Player;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Integration.SP.Adapters
{
    /// <summary>
    /// Sub-objetivos con aviso <b>estático</b> → <c>SubObjectiveObserved</c> (anexo D SP, 4):
    /// <list type="bullet">
    /// <item><c>TorreDestruible.Cayo</c> (<c>Operacion/TorreDestruible.cs:36</c>, en <c>:133</c>): torre.</item>
    /// <item><c>GeneradorDelCuartel.Cayo</c> (<c>Operacion/GeneradorDelCuartel.cs:19</c>, en <c>:59</c>): generador.</item>
    /// <item><c>ReflectorVigia.Roto</c> (<c>Operacion/ReflectorVigia.cs:46</c>, en <c>:357</c>): reflector.</item>
    /// <item><c>Reanimacion.Revivido</c> (<c>Player/Reanimacion.cs:15</c>, en <c>:48</c>): reanimación, con
    /// <c>Subject</c> = el soldado reanimado (PED-W11-05: <c>VitalsMirrorModel</c> lo vuelve a la vida). El juego no dice
    /// quién lo reanimó: sin autor.</item>
    /// </list>
    /// Los de instancia (cargas, terminal, helicópteros, tanque jefe) los engancha <see cref="SpInstanceHooks"/>. El
    /// índice de objetivo es el de la última fase observada.
    /// </summary>
    public sealed class SpObjectiveAdapter : IDisposable
    {
        private readonly SpBridgeContext _context;

        public SpObjectiveAdapter(SpBridgeContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            TorreDestruible.Cayo += OnTowerFell;
            GeneradorDelCuartel.Cayo += OnGeneratorFell;
            ReflectorVigia.Roto += OnSearchlightBroken;
            Reanimacion.Revivido += OnRevived;
        }

        public void Dispose()
        {
            TorreDestruible.Cayo -= OnTowerFell;
            GeneradorDelCuartel.Cayo -= OnGeneratorFell;
            ReflectorVigia.Roto -= OnSearchlightBroken;
            Reanimacion.Revivido -= OnRevived;
        }

        /// <summary>Publica un sub-objetivo con el índice de objetivo en curso.</summary>
        public static void Publish(SpBridgeContext context, SubObjectiveKind kind, SubObjectiveStage stage, EntityId subject,
            EntityId instigator, Vector3 position)
        {
            context.Commands.Publish(new SubObjectiveObserved(kind, stage, subject, instigator, context.ObjectiveIndex, position));
        }

        private void OnTowerFell(TorreDestruible tower)
        {
            Completed(SubObjectiveKind.Tower, tower);
        }

        private void OnGeneratorFell(GeneradorDelCuartel generator)
        {
            Completed(SubObjectiveKind.Generator, generator);
        }

        private void OnSearchlightBroken(ReflectorVigia searchlight)
        {
            Completed(SubObjectiveKind.Searchlight, searchlight);
        }

        private void OnRevived(Soldier soldier)
        {
            if (soldier != null)
            {
                Publish(_context, SubObjectiveKind.Revive, SubObjectiveStage.Completed, SpEntityIds.ForSoldier(soldier), EntityId.None,
                    soldier.transform.position);
            }
        }

        private void Completed(SubObjectiveKind kind, Component subject)
        {
            if (subject != null)
            {
                Publish(_context, kind, SubObjectiveStage.Completed, _context.Ids.For(subject), EntityId.None,
                    subject.transform.position);
            }
        }
    }
}
