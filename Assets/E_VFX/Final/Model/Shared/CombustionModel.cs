// VFXFinal · WP-13B · contrato v1
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Events.Domain.Ports;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Model
{
    /// <summary>Ajustes de <see cref="CombustionModel"/>. Un campo en 0 (o el struct sin inicializar) toma el valor por defecto.</summary>
    [Serializable]
    public struct CombustionSettings
    {
        [Tooltip("Quemado por segundo de un nodo con combustible 1 (el ritmo real es BurnRate / Fuel).")]
        public float BurnRate;

        [Tooltip("Segundos que tarda el calor en subir de 0 a 1 al encenderse.")]
        public float HeatRiseSeconds;

        [Tooltip("Segundos que tarda el calor en bajar de 1 a 0 después de consumirse.")]
        public float CoolSeconds;

        [Tooltip("Cambio mínimo de quemado o calor para publicar BurnProgressChanged.")]
        public float ProgressThreshold;

        [Tooltip("Distancia máxima (m, entre centros) a la que un nodo ardiendo contagia a otro.")]
        public float SpreadRadius;

        [Tooltip("Ritmo base de exposición al contagio por segundo (a distancia 0, calor 1, sin viento, combustible 1). Un nodo se enciende cuando su exposición acumulada llega a su resistencia (alrededor de 1).")]
        public float SpreadRatePerSecond;

        [Tooltip("Variación de la resistencia al contagio de cada nodo: resistencia = 1 ± SpreadJitter01 (sorteada con IRandom al registrarse).")]
        [Range(0f, 0.95f)]
        public float SpreadJitter01;

        [Tooltip("Quemado mínimo del nodo de origen para empezar a contagiar.")]
        [Range(0f, 1f)]
        public float SpreadMinBurn01;

        [Tooltip("Sesgo del viento: el ritmo se multiplica por exp(WindBias * fuerza * dot(viento, dirección al vecino)).")]
        public float WindBias;

        [Tooltip("Velocidad de viento (m/s) a la que el sesgo es pleno (fuerza 1).")]
        public float WindReferenceSpeed;

        [Tooltip("Cuánto acelera el contagio el combustible del vecino: factor 1 + FuelInfluence * (Fuel - 1).")]
        public float FuelInfluence;

        [Tooltip("Tope de nodos ardiendo a la vez. Los encendidos pedidos por encima del tope esperan turno; el contagio se frena.")]
        public int MaxBurning;

        [Tooltip("Intervalo (s) del daño por fuego a las entidades cercanas.")]
        public float DamageIntervalSeconds;

        [Tooltip("Daño por segundo del fuego (áreas plenas; junto a un nodo, escalado por su calor).")]
        public float FireDamagePerSecond;

        [Tooltip("Distancia (m) más allá del radio de un nodo ardiendo a la que todavía quema a las entidades.")]
        public float BurnDamageRadius;

        [Tooltip("Intensidad con la que un área de fuego enciende los inflamables (se compara con su umbral).")]
        [Range(0f, 1f)]
        public float AreaIgniteIntensity01;

        [Tooltip("Combustible de un nodo registrado con Fuel 0 o negativo.")]
        public float DefaultFuel;

        [Tooltip("Paso fijo (s) de la simulación: hace que el resultado no dependa del ritmo de cuadros.")]
        public float StepSeconds;

        public static CombustionSettings CreateDefault()
        {
            return new CombustionSettings
            {
                BurnRate = 0.154f,
                HeatRiseSeconds = 0.5f,
                CoolSeconds = 2f,
                ProgressThreshold = 0.02f,
                SpreadRadius = 3.5f,
                SpreadRatePerSecond = 1.2f,
                SpreadJitter01 = 0.25f,
                SpreadMinBurn01 = 0.1f,
                WindBias = 3f,
                WindReferenceSpeed = 3f,
                FuelInfluence = 0.5f,
                MaxBurning = 12,
                DamageIntervalSeconds = 0.5f,
                FireDamagePerSecond = 10f,
                BurnDamageRadius = 1f,
                AreaIgniteIntensity01 = 1f,
                DefaultFuel = 1f,
                StepSeconds = 0.05f,
            };
        }

        /// <summary>Copia con los campos en 0 (o inválidos) reemplazados por los valores por defecto.</summary>
        public CombustionSettings WithDefaults()
        {
            CombustionSettings d = CreateDefault();
            CombustionSettings s = this;
            if (!(s.BurnRate > 0f)) s.BurnRate = d.BurnRate;
            if (!(s.HeatRiseSeconds > 0f)) s.HeatRiseSeconds = d.HeatRiseSeconds;
            if (!(s.CoolSeconds > 0f)) s.CoolSeconds = d.CoolSeconds;
            if (!(s.ProgressThreshold > 0f)) s.ProgressThreshold = d.ProgressThreshold;
            if (!(s.SpreadRadius > 0f)) s.SpreadRadius = d.SpreadRadius;
            if (!(s.SpreadRatePerSecond > 0f)) s.SpreadRatePerSecond = d.SpreadRatePerSecond;
            if (!(s.SpreadJitter01 > 0f)) s.SpreadJitter01 = d.SpreadJitter01;
            if (!(s.SpreadMinBurn01 > 0f)) s.SpreadMinBurn01 = d.SpreadMinBurn01;
            if (!(s.WindBias > 0f)) s.WindBias = d.WindBias;
            if (!(s.WindReferenceSpeed > 0f)) s.WindReferenceSpeed = d.WindReferenceSpeed;
            if (!(s.FuelInfluence > 0f)) s.FuelInfluence = d.FuelInfluence;
            if (s.MaxBurning <= 0) s.MaxBurning = d.MaxBurning;
            if (!(s.DamageIntervalSeconds > 0f)) s.DamageIntervalSeconds = d.DamageIntervalSeconds;
            if (!(s.FireDamagePerSecond > 0f)) s.FireDamagePerSecond = d.FireDamagePerSecond;
            if (!(s.BurnDamageRadius > 0f)) s.BurnDamageRadius = d.BurnDamageRadius;
            if (!(s.AreaIgniteIntensity01 > 0f)) s.AreaIgniteIntensity01 = d.AreaIgniteIntensity01;
            if (!(s.DefaultFuel > 0f)) s.DefaultFuel = d.DefaultFuel;
            if (!(s.StepSeconds > 0f)) s.StepSeconds = d.StepSeconds;
            s.SpreadMinBurn01 = Mathf.Clamp01(s.SpreadMinBurn01);
            s.SpreadJitter01 = Mathf.Clamp(s.SpreadJitter01, 0f, 0.95f);
            s.AreaIgniteIntensity01 = Mathf.Clamp01(s.AreaIgniteIntensity01);
            return s;
        }
    }

    /// <summary>
    /// Combustión: grafo de nodos inflamables. Reglas (anexo B, sección 5):
    /// <list type="bullet">
    /// <item>Un nodo (<see cref="FlammableRegistered"/>) se enciende por <see cref="IgniteRequested"/> (por entidad o
    /// por zona Point + Radius) si la intensidad alcanza su umbral, o por un <see cref="FireAreaStarted"/> que lo
    /// alcance; publica <see cref="IgnitionStarted"/>.</item>
    /// <item>El quemado sube de 0 a 1 a ritmo <c>BurnRate / Fuel</c>; al llegar a 1 publica <see cref="BurnedOut"/>
    /// (una vez). El calor sube a 1 en <c>HeatRiseSeconds</c> al encender y, consumido, baja a 0 en
    /// <c>CoolSeconds</c>.</item>
    /// <item><see cref="BurnProgressChanged"/> sale cuando quemado o calor cambian 0,02 o más (y siempre en los
    /// extremos: quemado 1, calor 1 al encender, calor 0 al enfriar).</item>
    /// <item>Contagio: cada nodo ardiendo (con quemado mayor o igual a <c>SpreadMinBurn01</c>) expone a los vecinos a
    /// <c>SpreadRadius</c> o menos (distancia entre centros) con ritmo <c>λ = SpreadRate · (1 - d/R) · calor ·
    /// exp(WindBias · fuerza · dot(viento, dirección al vecino)) · (1 + FuelInfluence · (Fuel - 1))</c>, con
    /// fuerza = velocidad / WindReferenceSpeed (hasta 1). El vecino acumula la suma de los ritmos por el tiempo y se
    /// enciende al llegar a su resistencia, <c>1 ± SpreadJitter01</c>, sorteada con <see cref="IRandom"/> al
    /// registrarse: misma semilla, mismo incendio, con poca varianza (sin viento el frente avanza parejo). Publica
    /// <see cref="FireSpread"/> (desde el vecino que más aportó).</item>
    /// <item>Tope <c>MaxBurning</c> de nodos ardiendo a la vez: lo que se enciende por encima del tope (pedido o
    /// contagio) espera turno en orden de llegada; el contagio publica su FireSpread recién al encenderse.</item>
    /// <item>Daño por fuego (<see cref="DamageRequested"/> de tipo Fire) cada <c>DamageIntervalSeconds</c> a las
    /// entidades (vía <see cref="ISpatialQuery"/>) dentro de un área de fuego activa o junto a un nodo ardiendo; una
    /// vez por entidad e intervalo; nunca a los propios nodos inflamables (su daño viaja en BurnProgressChanged).
    /// Sin <see cref="ISpatialQuery"/> (constructor del contrato) no hay daño a entidades.</item>
    /// <item><see cref="EntityDespawned"/> quita el nodo sin publicar nada más.</item>
    /// </list>
    /// La simulación avanza en pasos fijos de <c>StepSeconds</c> (como máximo 40 por Tick).
    /// </summary>
    public sealed class CombustionModel : IDisposable, ITickable
    {
        private const int MaxStepsPerTick = 40;
        private const int HitBufferSize = 64;

        private readonly IDomainBus _domain;
        private readonly IClock _clock;
        private readonly IRandom _random;
        private readonly ISpatialQuery _spatial;
        private readonly CombustionSettings _settings;
        private readonly CompositeSubscription _subscriptions = new CompositeSubscription();

        private readonly List<Node> _nodes = new List<Node>();
        private readonly Dictionary<int, Node> _byId = new Dictionary<int, Node>();
        private readonly List<Node> _pending = new List<Node>();
        private readonly List<Node> _sources = new List<Node>();
        private readonly List<FireArea> _areas = new List<FireArea>();
        private readonly SpatialHit[] _hits = new SpatialHit[HitBufferSize];
        private readonly HashSet<int> _damagedThisInterval = new HashSet<int>();

        private Vector3 _windDirection;
        private float _windSpeed;
        private int _burningCount;
        private float _accumulator;
        private float _damageAccumulator;
        private int _stepIndex;
        private bool _needsCompaction;
        private bool _disposed;

        /// <summary>Constructor del contrato (anexo B): sin puerto espacial no hay daño por fuego a entidades.</summary>
        public CombustionModel(IDomainBus domain, IClock clock, IRandom random, CombustionSettings settings)
            : this(domain, clock, random, null, settings)
        {
        }

        /// <summary>Constructor completo: con <paramref name="spatial"/> el fuego daña a las entidades cercanas.</summary>
        public CombustionModel(IDomainBus domain, IClock clock, IRandom random, ISpatialQuery spatial, CombustionSettings settings)
        {
            _domain = domain ?? throw new ArgumentNullException(nameof(domain));
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
            _random = random ?? throw new ArgumentNullException(nameof(random));
            _spatial = spatial;
            _settings = settings.WithDefaults();

            _subscriptions.Add(_domain.Subscribe<FlammableRegistered>(OnFlammableRegistered));
            _subscriptions.Add(_domain.Subscribe<IgniteRequested>(OnIgniteRequested));
            _subscriptions.Add(_domain.Subscribe<WindChanged>(OnWindChanged));
            _subscriptions.Add(_domain.Subscribe<FireAreaStarted>(OnFireAreaStarted));
            _subscriptions.Add(_domain.Subscribe<EntityDespawned>(OnEntityDespawned));
        }

        public CombustionSettings Settings => _settings;

        /// <summary>Nodos ardiendo ahora (nunca más que <c>MaxBurning</c>).</summary>
        public int BurningCount => _burningCount;

        /// <summary>Nodos registrados.</summary>
        public int NodeCount => _nodes.Count;

        /// <summary>Áreas de fuego activas.</summary>
        public int ActiveAreaCount => _areas.Count;

        /// <summary>Quemado actual de un nodo (0 si no existe).</summary>
        public float Burn01Of(EntityId id)
        {
            return _byId.TryGetValue(id.Value, out Node node) ? node.Burn01 : 0f;
        }

        /// <summary>Calor actual de un nodo (0 si no existe).</summary>
        public float Heat01Of(EntityId id)
        {
            return _byId.TryGetValue(id.Value, out Node node) ? node.Heat01 : 0f;
        }

        /// <summary>true si el nodo se encendió alguna vez (ardiendo o consumido).</summary>
        public bool HasIgnited(EntityId id)
        {
            return _byId.TryGetValue(id.Value, out Node node)
                && (node.State == NodeState.Burning || node.State == NodeState.BurnedOut);
        }

        /// <summary>true si el nodo está ardiendo ahora.</summary>
        public bool IsBurning(EntityId id)
        {
            return _byId.TryGetValue(id.Value, out Node node) && node.State == NodeState.Burning;
        }

        public void Tick(float deltaTime)
        {
            if (_disposed || !(deltaTime > 0f))
            {
                return;
            }

            float step = _settings.StepSeconds;
            _accumulator += deltaTime;
            int steps = 0;
            while (_accumulator + 1e-6f >= step)
            {
                if (steps == MaxStepsPerTick)
                {
                    _accumulator = 0f;   // cuadro larguísimo: se descarta el atraso en vez de colgar el cuadro
                    break;
                }

                _accumulator -= step;
                steps++;
                Step(step);
            }
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            _subscriptions.Dispose();
        }

        // ------------------------------------------------------------------ handlers

        private void OnFlammableRegistered(in FlammableRegistered message)
        {
            if (message.Id.IsNone)
            {
                return;
            }

            if (!_byId.TryGetValue(message.Id.Value, out Node node))
            {
                node = new Node(message.Id);
                _byId.Add(message.Id.Value, node);
                _nodes.Add(node);
                float jitter = _settings.SpreadJitter01;
                node.Resistance = Mathf.Max(0.05f, 1f + jitter * (2f * _random.Value01() - 1f));
            }

            node.Position = message.Position;
            node.Radius = message.Radius > 0f ? message.Radius : 0f;
            node.Fuel = message.Fuel > 0f ? message.Fuel : _settings.DefaultFuel;
            node.Threshold = Mathf.Clamp01(message.IgnitionThreshold);
        }

        private void OnIgniteRequested(in IgniteRequested message)
        {
            float intensity = Mathf.Clamp01(message.Intensity01);
            if (!message.Target.IsNone)
            {
                if (_byId.TryGetValue(message.Target.Value, out Node target) && intensity >= target.Threshold)
                {
                    Ignite(target, message.Point);
                }

                return;
            }

            IgniteInside(message.Point, message.Radius > 0f ? message.Radius : 0f, intensity);
        }

        private void OnWindChanged(in WindChanged message)
        {
            Vector3 direction = new Vector3(message.Direction.x, 0f, message.Direction.z);
            _windDirection = direction.sqrMagnitude > 1e-8f ? direction.normalized : Vector3.zero;
            _windSpeed = message.Speed > 0f ? message.Speed : 0f;
        }

        private void OnFireAreaStarted(in FireAreaStarted message)
        {
            float radius = message.Radius > 0f ? message.Radius : 0f;
            _areas.Add(new FireArea(message.AreaId, message.Position, radius, _clock.Time + Mathf.Max(0f, message.DurationSeconds)));
            IgniteInside(message.Position, radius, _settings.AreaIgniteIntensity01);
        }

        private void OnEntityDespawned(in EntityDespawned message)
        {
            if (!_byId.TryGetValue(message.Id.Value, out Node node))
            {
                return;
            }

            if (node.State == NodeState.Burning)
            {
                _burningCount--;
            }

            // Se marca y se compacta al principio del próximo paso: el despawn puede llegar mientras se recorre la lista.
            _byId.Remove(message.Id.Value);
            node.State = NodeState.Removed;
            _needsCompaction = true;
        }

        private void CompactRemoved()
        {
            if (!_needsCompaction)
            {
                return;
            }

            _needsCompaction = false;
            _nodes.RemoveAll(IsRemoved);
            _pending.RemoveAll(IsRemoved);
        }

        private static bool IsRemoved(Node node)
        {
            return node.State == NodeState.Removed;
        }

        // ------------------------------------------------------------------ simulación

        private void Step(float dt)
        {
            _stepIndex++;
            CompactRemoved();
            AdvanceNodes(dt);
            PromotePending();
            Spread(dt);
            ExpireAreas();

            _damageAccumulator += dt;
            if (_damageAccumulator + 1e-6f >= _settings.DamageIntervalSeconds)
            {
                _damageAccumulator -= _settings.DamageIntervalSeconds;
                RefreshAreaIgnitions();
                ApplyFireDamage(_settings.DamageIntervalSeconds);
            }
        }

        private void AdvanceNodes(float dt)
        {
            for (int i = 0; i < _nodes.Count; i++)
            {
                Node node = _nodes[i];
                if (node.State == NodeState.Burning)
                {
                    node.Burn01 = Mathf.Min(1f, node.Burn01 + _settings.BurnRate / node.Fuel * dt);
                    bool heatTop = false;
                    if (node.Heat01 < 1f)
                    {
                        node.Heat01 = Mathf.Min(1f, node.Heat01 + dt / _settings.HeatRiseSeconds);
                        heatTop = node.Heat01 >= 1f;
                    }

                    if (node.Burn01 >= 1f)
                    {
                        node.State = NodeState.BurnedOut;
                        _burningCount--;
                        PublishProgress(node, true);
                        _domain.Publish(new BurnedOut(node.Id));
                    }
                    else
                    {
                        PublishProgress(node, heatTop);
                    }
                }
                else if (node.State == NodeState.BurnedOut && node.Heat01 > 0f)
                {
                    node.Heat01 = Mathf.Max(0f, node.Heat01 - dt / _settings.CoolSeconds);
                    PublishProgress(node, node.Heat01 <= 0f);
                }
            }
        }

        private void PromotePending()
        {
            while (_pending.Count > 0 && _burningCount < _settings.MaxBurning)
            {
                Node node = _pending[0];
                _pending.RemoveAt(0);
                if (node.State != NodeState.Pending)
                {
                    continue;
                }

                node.State = NodeState.Idle;
                Node source = node.SpreadSource;
                node.SpreadSource = null;
                if (Ignite(node, node.PendingPoint) && source != null)
                {
                    _domain.Publish(new FireSpread(source.Id, node.Id, source.Position, node.Position));
                }
            }
        }

        private void Spread(float dt)
        {
            _sources.Clear();
            for (int i = 0; i < _nodes.Count; i++)
            {
                Node node = _nodes[i];
                if (node.State == NodeState.Burning && node.IgnitedStep != _stepIndex && node.Burn01 >= _settings.SpreadMinBurn01)
                {
                    _sources.Add(node);
                }
            }

            int count = _nodes.Count;
            if (_sources.Count == 0 || count == 0)
            {
                return;
            }

            float radius = _settings.SpreadRadius;
            float radiusSq = radius * radius;
            float windStrength = Mathf.Clamp01(_windSpeed / _settings.WindReferenceSpeed);

            // El recorrido empieza en un nodo al azar en cada paso: si varios cruzan su resistencia en el mismo
            // paso y no hay lugar bajo el tope, ninguno gana por haberse registrado antes.
            int start = _random.Range(0, count);
            for (int k = 0; k < count; k++)
            {
                Node target = _nodes[(start + k) % count];
                if (target.State != NodeState.Idle)
                {
                    continue;
                }

                float fuelFactor = Mathf.Max(0.1f, 1f + _settings.FuelInfluence * (target.Fuel - 1f));
                Node best = null;
                float bestRate = 0f;
                float total = 0f;
                for (int s = 0; s < _sources.Count; s++)
                {
                    Node source = _sources[s];
                    Vector3 offset = target.Position - source.Position;
                    float distanceSq = offset.sqrMagnitude;
                    if (distanceSq > radiusSq)
                    {
                        continue;
                    }

                    float distance = Mathf.Sqrt(distanceSq);
                    Vector3 flat = new Vector3(offset.x, 0f, offset.z);
                    float alignment = flat.sqrMagnitude > 1e-8f ? Vector3.Dot(_windDirection, flat.normalized) : 0f;
                    float windFactor = Mathf.Exp(_settings.WindBias * windStrength * alignment);
                    float rate = _settings.SpreadRatePerSecond * (1f - distance / radius) * source.Heat01 * windFactor * fuelFactor;
                    total += rate;
                    if (best == null || rate > bestRate)
                    {
                        best = source;
                        bestRate = rate;
                    }
                }

                if (best == null)
                {
                    continue;
                }

                target.Exposure += total * dt;
                if (target.Exposure < target.Resistance)
                {
                    continue;
                }

                Vector3 toSource = best.Position - target.Position;
                float length = toSource.magnitude;
                Vector3 point = length > 1e-6f ? target.Position + toSource / length * Mathf.Min(target.Radius, length) : target.Position;
                if (Ignite(target, point))
                {
                    _domain.Publish(new FireSpread(best.Id, target.Id, best.Position, target.Position));
                }
                else if (target.State == NodeState.Pending)
                {
                    target.SpreadSource = best;   // tope lleno: espera turno y publica FireSpread al encenderse
                }
            }
        }

        private void ExpireAreas()
        {
            float now = _clock.Time;
            for (int i = _areas.Count - 1; i >= 0; i--)
            {
                if (now + 1e-5f >= _areas[i].EndTime)
                {
                    _areas.RemoveAt(i);
                }
            }
        }

        private void RefreshAreaIgnitions()
        {
            for (int i = 0; i < _areas.Count; i++)
            {
                IgniteInside(_areas[i].Position, _areas[i].Radius, _settings.AreaIgniteIntensity01);
            }
        }

        private void ApplyFireDamage(float interval)
        {
            if (_spatial == null)
            {
                return;
            }

            _damagedThisInterval.Clear();
            float fullAmount = _settings.FireDamagePerSecond * interval;
            for (int i = 0; i < _areas.Count; i++)
            {
                FireArea area = _areas[i];
                int found = _spatial.OverlapSphere(area.Position, area.Radius, _hits);
                for (int h = 0; h < found; h++)
                {
                    TryDamage(in _hits[h], area.Position, fullAmount);
                }
            }

            for (int i = 0; i < _nodes.Count; i++)
            {
                Node node = _nodes[i];
                if (node.State != NodeState.Burning || node.Heat01 <= 0f)
                {
                    continue;
                }

                int found = _spatial.OverlapSphere(node.Position, node.Radius + _settings.BurnDamageRadius, _hits);
                for (int h = 0; h < found; h++)
                {
                    TryDamage(in _hits[h], node.Position, fullAmount * node.Heat01);
                }
            }
        }

        private void TryDamage(in SpatialHit hit, Vector3 source, float amount)
        {
            if (hit.Id.IsNone || amount <= 0f || _byId.ContainsKey(hit.Id.Value) || !_damagedThisInterval.Add(hit.Id.Value))
            {
                return;
            }

            Vector3 offset = hit.Position - source;
            Vector3 direction = offset.sqrMagnitude > 1e-8f ? offset.normalized : Vector3.up;
            _domain.Publish(new DamageRequested(hit.Id, amount, DamageKind.Fire, hit.Position, direction, hit.Position, EntityId.None));
        }

        // ------------------------------------------------------------------ encendido

        private void IgniteInside(Vector3 point, float radius, float intensity)
        {
            for (int i = 0; i < _nodes.Count; i++)
            {
                Node node = _nodes[i];
                if (node.State != NodeState.Idle || intensity < node.Threshold)
                {
                    continue;
                }

                Vector3 offset = point - node.Position;
                float distance = offset.magnitude;
                if (distance > radius + node.Radius)
                {
                    continue;
                }

                Vector3 contact = distance > 1e-6f
                    ? node.Position + offset / distance * Mathf.Min(node.Radius, distance)
                    : node.Position;
                Ignite(node, contact);
            }
        }

        /// <summary>Enciende o pone en espera. Devuelve true sólo si quedó ardiendo ahora.</summary>
        private bool Ignite(Node node, Vector3 point)
        {
            if (node.State != NodeState.Idle)
            {
                return false;
            }

            if (_burningCount >= _settings.MaxBurning)
            {
                node.State = NodeState.Pending;
                node.PendingPoint = point;
                _pending.Add(node);
                return false;
            }

            node.State = NodeState.Burning;
            node.IgnitedStep = _stepIndex;
            _burningCount++;
            _domain.Publish(new IgnitionStarted(node.Id, point));
            return true;
        }

        private void PublishProgress(Node node, bool force)
        {
            float threshold = _settings.ProgressThreshold;
            if (!force
                && Mathf.Abs(node.Burn01 - node.LastBurn) < threshold
                && Mathf.Abs(node.Heat01 - node.LastHeat) < threshold)
            {
                return;
            }

            if (force && node.HasPublished && node.Burn01 == node.LastBurn && node.Heat01 == node.LastHeat)
            {
                return;
            }

            node.HasPublished = true;
            node.LastBurn = node.Burn01;
            node.LastHeat = node.Heat01;
            _domain.Publish(new BurnProgressChanged(node.Id, node.Burn01, node.Heat01));
        }

        private enum NodeState
        {
            Idle = 0,
            Pending = 1,
            Burning = 2,
            BurnedOut = 3,
            Removed = 4,
        }

        private sealed class Node
        {
            internal readonly EntityId Id;
            internal Vector3 Position;
            internal float Radius;
            internal float Fuel;
            internal float Threshold;
            internal NodeState State;
            internal float Burn01;
            internal float Heat01;
            internal float LastBurn;
            internal float LastHeat;
            internal bool HasPublished;
            internal int IgnitedStep;
            internal Vector3 PendingPoint;
            internal float Exposure;          // contagio acumulado (suma de ritmos por tiempo)
            internal float Resistance;        // exposición necesaria para encenderse; se sortea al registrarse
            internal Node SpreadSource;       // nodo que lo contagió, si espera turno por el tope

            internal Node(EntityId id)
            {
                Id = id;
            }
        }

        private readonly struct FireArea
        {
            internal readonly int AreaId;
            internal readonly Vector3 Position;
            internal readonly float Radius;
            internal readonly float EndTime;

            internal FireArea(int areaId, Vector3 position, float radius, float endTime)
            {
                AreaId = areaId;
                Position = position;
                Radius = radius;
                EndTime = endTime;
            }
        }
    }
}
