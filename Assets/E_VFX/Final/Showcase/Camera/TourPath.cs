// VFXFinal · WP-18 · contrato v1
using System;
using System.Collections.Generic;
using UnityEngine;

namespace DaVinci.VFXFinal.Showcase
{
    /// <summary>Parada del recorrido: el ancla de cámara de una estación.</summary>
    public readonly struct TourStop
    {
        public readonly int StationIndex;
        public readonly int Row;
        public readonly int Column;
        public readonly Vector3 Position;
        public readonly Quaternion Rotation;

        public TourStop(int stationIndex, int row, int column, Vector3 position, Quaternion rotation)
        {
            StationIndex = stationIndex;
            Row = row;
            Column = column;
            Position = position;
            Rotation = rotation;
        }
    }

    /// <summary>
    /// Recorrido automático en serpentina (plan, 8.1): la fila 0 de izquierda a derecha, la 1 de derecha a izquierda...
    /// Se detiene <see cref="DwellSeconds"/> en el ancla de cada estación. Para cambiar de fila sale por el pasillo
    /// lateral (más allá del extremo de la fila) y no atraviesa estaciones; al final vuelve al principio por el mismo
    /// pasillo. Cada tramo viaja a <see cref="Speed"/> m/s con aceleración y frenado suaves.
    /// </summary>
    [Serializable]
    public sealed class TourPath
    {
        /// <summary>Velocidad de viaje (m/s).</summary>
        public float Speed = 5f;

        /// <summary>Tiempo de detención en cada estación (s).</summary>
        public float DwellSeconds = 6f;

        /// <summary>Distancia del pasillo lateral más allá de la estación más externa (m).</summary>
        public float CorridorMargin = 8f;

        /// <summary>Duración mínima de un tramo (s).</summary>
        public float MinSegmentSeconds = 0.6f;

        [NonSerialized] private List<Waypoint> _pointList;
        [NonSerialized] private int _index;
        [NonSerialized] private float _time;
        [NonSerialized] private bool _travelling;
        [NonSerialized] private int _currentStation = -1;

        // Creada a demanda: no depende de que el deserializador de Unity corra los inicializadores de campo.
        private List<Waypoint> Points => _pointList ??= new List<Waypoint>();

        public int Count => Points.Count;

        /// <summary>Estación donde está detenido o de la que viene (-1 si el recorrido está vacío).</summary>
        public int CurrentStationIndex => _currentStation;

        public bool IsTravelling => _travelling;

        public void Build(IReadOnlyList<TourStop> stops)
        {
            Points.Clear();
            _index = 0;
            _time = 0f;
            _travelling = false;
            _currentStation = -1;
            if (stops == null || stops.Count == 0)
            {
                return;
            }

            var rows = new SortedDictionary<int, List<TourStop>>();
            float minX = float.PositiveInfinity;
            float maxX = float.NegativeInfinity;
            for (int i = 0; i < stops.Count; i++)
            {
                TourStop stop = stops[i];
                if (!rows.TryGetValue(stop.Row, out List<TourStop> row))
                {
                    row = new List<TourStop>();
                    rows.Add(stop.Row, row);
                }

                row.Add(stop);
                minX = Mathf.Min(minX, stop.Position.x);
                maxX = Mathf.Max(maxX, stop.Position.x);
            }

            float leftCorridor = minX - CorridorMargin;
            float rightCorridor = maxX + CorridorMargin;
            int rowOrder = 0;
            bool hasPrevious = false;
            Waypoint previous = default;
            float previousSide = rightCorridor;
            foreach (KeyValuePair<int, List<TourStop>> pair in rows)
            {
                List<TourStop> row = pair.Value;
                row.Sort(CompareByColumn);
                bool leftToRight = rowOrder % 2 == 0;
                for (int k = 0; k < row.Count; k++)
                {
                    TourStop stop = row[leftToRight ? k : row.Count - 1 - k];
                    var point = new Waypoint(stop.Position, stop.Rotation, stop.StationIndex);
                    if (hasPrevious && k == 0)
                    {
                        // Cambio de fila: salir al pasillo del lado en que terminó la fila anterior.
                        AddCorridor(previous, point, previousSide);
                    }

                    Points.Add(point);
                    previous = point;
                    hasPrevious = true;
                }

                previousSide = leftToRight ? rightCorridor : leftCorridor;
                rowOrder++;
            }

            if (Points.Count > 1)
            {
                // Vuelta al principio por el pasillo del lado en que terminó la última fila.
                AddCorridor(previous, Points[0], previousSide);
            }

            _currentStation = Points[0].StationIndex;
        }

        /// <summary>Se ubica detenido en la parada de esa estación (si no está en el recorrido, en la primera).</summary>
        public void JumpToStation(int stationIndex)
        {
            if (Points.Count == 0)
            {
                return;
            }

            _index = 0;
            for (int i = 0; i < Points.Count; i++)
            {
                if (Points[i].StationIndex == stationIndex)
                {
                    _index = i;
                    break;
                }
            }

            _time = 0f;
            _travelling = false;
            _currentStation = Points[_index].StationIndex >= 0 ? Points[_index].StationIndex : _currentStation;
        }

        public void Step(float deltaTime)
        {
            if (Points.Count < 2 || !(deltaTime > 0f))
            {
                return;
            }

            _time += deltaTime;
            for (int guard = 0; guard < Points.Count * 2; guard++)
            {
                if (!_travelling)
                {
                    float dwell = Points[_index].StationIndex >= 0 ? DwellSeconds : 0f;
                    if (_time < dwell)
                    {
                        return;
                    }

                    _time -= dwell;
                    _travelling = true;
                }

                float duration = SegmentSeconds(_index);
                if (_time < duration)
                {
                    return;
                }

                _time -= duration;
                _travelling = false;
                _index = Next(_index);
                if (Points[_index].StationIndex >= 0)
                {
                    _currentStation = Points[_index].StationIndex;
                }
            }
        }

        public void Evaluate(out Vector3 position, out Quaternion rotation)
        {
            if (Points.Count == 0)
            {
                position = Vector3.zero;
                rotation = Quaternion.identity;
                return;
            }

            Waypoint from = Points[_index];
            if (!_travelling || Points.Count < 2)
            {
                position = from.Position;
                rotation = from.Rotation;
                return;
            }

            Waypoint to = Points[Next(_index)];
            float t = Mathf.Clamp01(_time / SegmentSeconds(_index));
            float eased = t * t * (3f - 2f * t);
            position = Vector3.Lerp(from.Position, to.Position, eased);
            rotation = Quaternion.Slerp(from.Rotation, to.Rotation, eased);
        }

        private void AddCorridor(Waypoint from, Waypoint to, float corridorX)
        {
            Points.Add(new Waypoint(new Vector3(corridorX, from.Position.y, from.Position.z), from.Rotation, -1));
            Points.Add(new Waypoint(new Vector3(corridorX, to.Position.y, to.Position.z), to.Rotation, -1));
        }

        private float SegmentSeconds(int index)
        {
            float distance = Vector3.Distance(Points[index].Position, Points[Next(index)].Position);
            float speed = Speed > 0.01f ? Speed : 0.01f;
            float seconds = distance / speed;
            return seconds > MinSegmentSeconds ? seconds : MinSegmentSeconds;
        }

        private int Next(int index)
        {
            return index + 1 < Points.Count ? index + 1 : 0;
        }

        private static int CompareByColumn(TourStop a, TourStop b)
        {
            int byColumn = a.Column.CompareTo(b.Column);
            return byColumn != 0 ? byColumn : a.Position.x.CompareTo(b.Position.x);
        }

        private readonly struct Waypoint
        {
            public readonly Vector3 Position;
            public readonly Quaternion Rotation;

            /// <summary>-1 = punto de pasillo.</summary>
            public readonly int StationIndex;

            public Waypoint(Vector3 position, Quaternion rotation, int stationIndex)
            {
                Position = position;
                Rotation = rotation;
                StationIndex = stationIndex;
            }
        }
    }
}
