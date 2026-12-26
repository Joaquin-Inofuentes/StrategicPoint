// VFXFinal · A3 · contrato v1
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Controller.Effects
{
    /// <summary>
    /// Ajustes de presentación de <see cref="ShTr03_LlamasController"/>. Los serializa el instalador; un campo en 0 (o el
    /// struct sin inicializar) toma el valor de <see cref="CreateDefault"/>.
    /// </summary>
    [Serializable]
    public struct ShTr03_LlamasControllerSettings
    {
        [Tooltip("Alto (m) de la llama central de un área de fuego = radio del área por este factor.")]
        public float CenterSizeScale;

        [Tooltip("Alto mínimo de las llamas del anillo, como fracción del radio del área.")]
        public float RingSizeMin;

        [Tooltip("Alto máximo de las llamas del anillo, como fracción del radio del área.")]
        public float RingSizeMax;

        [Tooltip("Llamas del anillo por metro de radio del área.")]
        public float RingFlamesPerMeter;

        [Tooltip("Mínimo de llamas en el anillo.")]
        public int RingMin;

        [Tooltip("Máximo de llamas en el anillo.")]
        public int RingMax;

        [Tooltip("Distancia mínima de una llama del anillo al centro, como fracción del radio.")]
        public float RingRadiusMin;

        [Tooltip("Distancia máxima de una llama del anillo al centro, como fracción del radio.")]
        public float RingRadiusMax;

        [Tooltip("Intensidad mínima (0..1) de las llamas del anillo.")]
        public float RingIntensityMin;

        [Tooltip("Intensidad máxima (0..1) de las llamas del anillo.")]
        public float RingIntensityMax;

        [Tooltip("Alto de la llama de un nodo combustible = radio registrado por este factor.")]
        public float EntitySizeScale;

        [Tooltip("Alto de la llama de un nodo del que no se conoce el radio.")]
        public float DefaultEntitySize;

        [Tooltip("Intensidad con la que nace la llama de un nodo al encenderse (después la sigue el calor).")]
        public float IgnitionIntensity;

        [Tooltip("Cambio mínimo de intensidad de una llama de nodo para volver a publicar.")]
        public float MinIntensityStep;

        [Tooltip("Con el nodo consumido y el calor por debajo de esto, la llama se apaga.")]
        public float OffHeat;

        /// <summary>Valores de la ficha 7 (fogón de radio 1,2: una central de 1,3 m y 5 alrededor).</summary>
        public static ShTr03_LlamasControllerSettings CreateDefault()
        {
            return new ShTr03_LlamasControllerSettings
            {
                CenterSizeScale = 1.1f,
                RingSizeMin = 0.5f,
                RingSizeMax = 0.8f,
                RingFlamesPerMeter = 4f,
                RingMin = 3,
                RingMax = 10,
                RingRadiusMin = 0.3f,
                RingRadiusMax = 0.75f,
                RingIntensityMin = 0.6f,
                RingIntensityMax = 0.95f,
                EntitySizeScale = 2.2f,
                DefaultEntitySize = 1f,
                IgnitionIntensity = 0.35f,
                MinIntensityStep = 0.03f,
                OffHeat = 0.05f,
            };
        }

        /// <summary>Copia con los campos en 0 (o inválidos) reemplazados por los valores por defecto.</summary>
        public ShTr03_LlamasControllerSettings WithDefaults()
        {
            ShTr03_LlamasControllerSettings d = CreateDefault();
            ShTr03_LlamasControllerSettings s = this;
            if (!(s.CenterSizeScale > 0f)) s.CenterSizeScale = d.CenterSizeScale;
            if (!(s.RingSizeMin > 0f)) s.RingSizeMin = d.RingSizeMin;
            if (!(s.RingSizeMax >= s.RingSizeMin)) s.RingSizeMax = Mathf.Max(s.RingSizeMin, d.RingSizeMax);
            if (!(s.RingFlamesPerMeter > 0f)) s.RingFlamesPerMeter = d.RingFlamesPerMeter;
            if (s.RingMin <= 0) s.RingMin = d.RingMin;
            if (s.RingMax < s.RingMin) s.RingMax = Mathf.Max(s.RingMin, d.RingMax);
            if (!(s.RingRadiusMin > 0f)) s.RingRadiusMin = d.RingRadiusMin;
            if (!(s.RingRadiusMax >= s.RingRadiusMin)) s.RingRadiusMax = Mathf.Max(s.RingRadiusMin, d.RingRadiusMax);
            if (!(s.RingIntensityMin > 0f)) s.RingIntensityMin = d.RingIntensityMin;
            if (!(s.RingIntensityMax >= s.RingIntensityMin)) s.RingIntensityMax = Mathf.Max(s.RingIntensityMin, d.RingIntensityMax);
            if (!(s.EntitySizeScale > 0f)) s.EntitySizeScale = d.EntitySizeScale;
            if (!(s.DefaultEntitySize > 0f)) s.DefaultEntitySize = d.DefaultEntitySize;
            if (!(s.IgnitionIntensity > 0f)) s.IgnitionIntensity = d.IgnitionIntensity;
            if (!(s.MinIntensityStep > 0f)) s.MinIntensityStep = d.MinIntensityStep;
            if (!(s.OffHeat > 0f)) s.OffHeat = d.OffHeat;
            return s;
        }
    }

    /// <summary>
    /// SH-TR-03 · Llamas (ficha 7). Traduce el fuego del dominio en <see cref="FlameCue"/> (una llama = un id):
    /// <list type="bullet">
    /// <item><see cref="FireAreaStarted"/> -> una llama central y un anillo al azar (IRandom del ámbito) repartido en el
    /// radio; <see cref="FireAreaEnded"/> apaga todas las de esa área.</item>
    /// <item><see cref="IgnitionStarted"/> / <see cref="BurnProgressChanged"/> / <see cref="BurnedOut"/> de un nodo
    /// combustible -> una llama sobre el nodo (posición y radio de su <see cref="FlammableRegistered"/>) con intensidad =
    /// calor; se apaga al consumirse.</item>
    /// </list>
    /// Ids: los nodos usan el valor de su EntityId; las áreas, <see cref="AreaFlameIdBase"/> + área x
    /// <see cref="AreaFlameStride"/> + índice. El viento llega a las vistas por el <see cref="WindCue"/> compartido.
    /// </summary>
    public sealed class ShTr03_LlamasController : ControllerBase
    {
        /// <summary>Primer id de llama de las áreas (los nodos usan su EntityId, que es menor).</summary>
        public const int AreaFlameIdBase = 1 << 24;

        /// <summary>Ids reservados por área.</summary>
        public const int AreaFlameStride = 64;

        private readonly ShTr03_LlamasControllerSettings _settings;
        private readonly IRandom _random;
        private readonly Dictionary<int, Node> _nodes = new Dictionary<int, Node>();
        private readonly Dictionary<int, List<Flame>> _areas = new Dictionary<int, List<Flame>>();

        public ShTr03_LlamasController(IDomainBus domain, ICueBus cues, IClock clock, ILog log, IRandom random,
            ShTr03_LlamasControllerSettings settings)
            : base(domain, cues, clock, log)
        {
            _random = random ?? throw new ArgumentNullException(nameof(random));
            _settings = settings.WithDefaults();
            On<FlammableRegistered>(OnRegistered);
            On<FireAreaStarted>(OnAreaStarted);
            On<FireAreaEnded>(OnAreaEnded);
            On<IgnitionStarted>(OnIgnition);
            On<BurnProgressChanged>(OnBurnProgress);
            On<BurnedOut>(OnBurnedOut);
        }

        /// <summary>Ajustes efectivos.</summary>
        public ShTr03_LlamasControllerSettings Settings => _settings;

        /// <summary>Llamas encendidas ahora (áreas + nodos), para tests.</summary>
        public int ActiveFlames
        {
            get
            {
                int count = 0;
                foreach (List<Flame> flames in _areas.Values)
                {
                    count += flames.Count;
                }

                foreach (Node node in _nodes.Values)
                {
                    if (node.Lit)
                    {
                        count++;
                    }
                }

                return count;
            }
        }

        /// <summary>Cantidad de llamas del anillo para un área de <paramref name="radius"/> metros.</summary>
        public static int RingCount(float radius, in ShTr03_LlamasControllerSettings settings)
        {
            int wanted = Mathf.RoundToInt(Mathf.Max(0f, radius) * settings.RingFlamesPerMeter);
            return Mathf.Clamp(wanted, settings.RingMin, Mathf.Min(settings.RingMax, AreaFlameStride - 1));
        }

        /// <summary>Id de la llama <paramref name="index"/> del área <paramref name="areaId"/>.</summary>
        public static int AreaFlameId(int areaId, int index)
        {
            int slot = ((areaId % 4096) + 4096) % 4096;
            return AreaFlameIdBase + slot * AreaFlameStride + index;
        }

        private void OnRegistered(in FlammableRegistered command)
        {
            if (command.Id.IsNone)
            {
                return;
            }

            if (_nodes.TryGetValue(command.Id.Value, out Node node))
            {
                node.Position = command.Position;
                node.Radius = command.Radius;
            }
            else
            {
                _nodes[command.Id.Value] = new Node { Position = command.Position, Radius = command.Radius };
            }
        }

        private void OnAreaStarted(in FireAreaStarted fact)
        {
            EndArea(fact.AreaId, fact.Position);
            float radius = Mathf.Max(0.05f, fact.Radius);
            var flames = new List<Flame>();
            flames.Add(new Flame(AreaFlameId(fact.AreaId, 0), fact.Position));
            Cues.Publish(new FlameCue(flames[0].Id, fact.Position, radius * _settings.CenterSizeScale, 1f, true));

            int ring = RingCount(radius, _settings);
            float angleStep = Mathf.PI * 2f / ring;
            float angle0 = _random.Range(0f, Mathf.PI * 2f);
            for (int i = 0; i < ring; i++)
            {
                float angle = angle0 + angleStep * i + _random.Range(-0.3f, 0.3f) * angleStep;
                float distance = radius * _random.Range(_settings.RingRadiusMin, _settings.RingRadiusMax);
                var position = fact.Position + new Vector3(Mathf.Cos(angle) * distance, 0f, Mathf.Sin(angle) * distance);
                float size = radius * _random.Range(_settings.RingSizeMin, _settings.RingSizeMax);
                float intensity = _random.Range(_settings.RingIntensityMin, _settings.RingIntensityMax);
                var flame = new Flame(AreaFlameId(fact.AreaId, i + 1), position);
                flames.Add(flame);
                Cues.Publish(new FlameCue(flame.Id, position, size, intensity, true));
            }

            _areas[fact.AreaId] = flames;
        }

        private void OnAreaEnded(in FireAreaEnded fact)
        {
            EndArea(fact.AreaId, fact.Position);
        }

        private void EndArea(int areaId, Vector3 position)
        {
            if (!_areas.TryGetValue(areaId, out List<Flame> flames))
            {
                return;
            }

            _areas.Remove(areaId);
            for (int i = 0; i < flames.Count; i++)
            {
                Cues.Publish(new FlameCue(flames[i].Id, flames[i].Position, 0f, 0f, false));
            }
        }

        private void OnIgnition(in IgnitionStarted fact)
        {
            if (fact.Id.IsNone)
            {
                return;
            }

            Node node = NodeOf(fact.Id, fact.Point);
            node.Lit = true;
            node.Intensity = _settings.IgnitionIntensity;
            Publish(fact.Id, node, true);
        }

        private void OnBurnProgress(in BurnProgressChanged fact)
        {
            if (fact.Id.IsNone || !_nodes.TryGetValue(fact.Id.Value, out Node node) || !node.Lit)
            {
                return;
            }

            float heat = Mathf.Clamp01(fact.Heat01);
            if (fact.Burn01 >= 0.999f && heat <= _settings.OffHeat)
            {
                Extinguish(fact.Id, node);
                return;
            }

            if (Mathf.Abs(heat - node.Intensity) < _settings.MinIntensityStep)
            {
                return;
            }

            node.Intensity = heat;
            Publish(fact.Id, node, true);
        }

        private void OnBurnedOut(in BurnedOut fact)
        {
            if (!fact.Id.IsNone && _nodes.TryGetValue(fact.Id.Value, out Node node) && node.Lit)
            {
                Extinguish(fact.Id, node);
            }
        }

        private void Extinguish(EntityId id, Node node)
        {
            node.Lit = false;
            node.Intensity = 0f;
            Publish(id, node, false);
        }

        private Node NodeOf(EntityId id, Vector3 fallbackPosition)
        {
            if (!_nodes.TryGetValue(id.Value, out Node node))
            {
                node = new Node { Position = fallbackPosition, Radius = 0f };
                _nodes[id.Value] = node;
            }

            return node;
        }

        private void Publish(EntityId id, Node node, bool active)
        {
            float size = node.Radius > 0f ? node.Radius * _settings.EntitySizeScale : _settings.DefaultEntitySize;
            Cues.Publish(new FlameCue(id.Value, node.Position, size, node.Intensity, active));
        }

        protected override void OnDispose()
        {
            _nodes.Clear();
            _areas.Clear();
        }

        private sealed class Node
        {
            public Vector3 Position;
            public float Radius;
            public bool Lit;
            public float Intensity;
        }

        private readonly struct Flame
        {
            public readonly int Id;
            public readonly Vector3 Position;

            public Flame(int id, Vector3 position)
            {
                Id = id;
                Position = position;
            }
        }
    }
}
