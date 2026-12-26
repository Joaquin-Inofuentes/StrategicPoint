// VFXFinal · WP-11 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;

namespace DaVinci.VFXFinal.Tests.Game.EditMode.Models
{
    /// <summary>
    /// Espía del bus de dominio: guarda, en orden de entrega, los mensajes de los tipos que se le piden.
    /// <see cref="ForGameModels"/> sigue todos los hechos (y los pedidos de clima y viento) que publican los modelos de
    /// WP-11.
    /// </summary>
    public sealed class FactLog : IDisposable
    {
        private readonly IDomainBus _bus;
        private readonly CompositeSubscription _subscriptions = new CompositeSubscription();
        private readonly List<object> _messages = new List<object>();

        public FactLog(IDomainBus bus)
        {
            _bus = bus ?? throw new ArgumentNullException(nameof(bus));
        }

        /// <summary>Todos los mensajes recibidos, en orden.</summary>
        public IReadOnlyList<object> Messages => _messages;

        /// <summary>Nombres de tipo de los mensajes recibidos, en orden.</summary>
        public List<string> Names
        {
            get
            {
                var names = new List<string>(_messages.Count);
                foreach (object message in _messages)
                {
                    names.Add(message.GetType().Name);
                }

                return names;
            }
        }

        /// <summary>Un espía con todos los hechos de los modelos del juego.</summary>
        public static FactLog ForGameModels(IDomainBus bus)
        {
            return new FactLog(bus)
                .Track<DamageApplied>().Track<EntityDied>().Track<SoldierStateChanged>()
                .Track<ExplosionOccurred>().Track<GrenadeFlightStarted>().Track<GrenadeBounced>()
                .Track<DestructibleStageChanged>().Track<DestructibleDestroyed>()
                .Track<IgnitionStarted>().Track<BurnProgressChanged>().Track<FireSpread>().Track<BurnedOut>()
                .Track<FireAreaStarted>().Track<FireAreaEnded>()
                .Track<StreakChanged>().Track<StreakEnded>().Track<MultiKill>()
                .Track<ObjectiveActivated>().Track<ObjectiveCompleted>().Track<SubObjectiveCompleted>()
                .Track<MissionStarted>().Track<MissionCompleted>().Track<MissionFailed>().Track<GameWon>()
                .Track<LevelSegmentChanged>().Track<WeatherChangeRequested>().Track<WindChangeRequested>()
                .Track<HitConfirmed>().Track<KillConfirmed>().Track<ItemPickedUp>().Track<ScoreChanged>()
                .Track<AchievementUnlocked>();
        }

        /// <summary>Empieza a seguir los mensajes de tipo <typeparamref name="T"/>.</summary>
        public FactLog Track<T>() where T : struct, IDomainMessage
        {
            _subscriptions.Add(_bus.Subscribe<T>(Record));
            return this;
        }

        /// <summary>Los mensajes de tipo <typeparamref name="T"/>, en orden.</summary>
        public List<T> Of<T>() where T : struct
        {
            var result = new List<T>();
            foreach (object message in _messages)
            {
                if (message is T typed)
                {
                    result.Add(typed);
                }
            }

            return result;
        }

        /// <summary>Cuántos mensajes de tipo <typeparamref name="T"/> llegaron.</summary>
        public int Count<T>() where T : struct
        {
            int count = 0;
            foreach (object message in _messages)
            {
                if (message is T)
                {
                    count++;
                }
            }

            return count;
        }

        /// <summary>El último mensaje de tipo <typeparamref name="T"/> (falla si no hay).</summary>
        public T Last<T>() where T : struct
        {
            List<T> all = Of<T>();
            if (all.Count == 0)
            {
                throw new InvalidOperationException("No llegó ningún " + typeof(T).Name + ".");
            }

            return all[all.Count - 1];
        }

        public void Clear()
        {
            _messages.Clear();
        }

        public void Dispose()
        {
            _subscriptions.Dispose();
        }

        private void Record<T>(in T message) where T : struct, IDomainMessage
        {
            _messages.Add(message);
        }
    }
}
