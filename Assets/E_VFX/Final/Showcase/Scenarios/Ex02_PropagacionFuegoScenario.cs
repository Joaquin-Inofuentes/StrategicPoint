// VFXFinal · A3 · contrato v1
using System;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>
    /// Escenario de EX-02 (20 s, ficha 25) en la arena doble (24 x 12): 30 nodos inflamables en una grilla de 10 x 3
    /// (14 árboles, 8 arbustos y 8 matas de pasto; 2,4 m entre columnas y 3 m entre filas, con un desorden fijo), así
    /// cada nodo tiene vecinos a menos de 3,5 m (el radio de contagio) sólo entre los contiguos (misma fila o columna y,
    /// por el desorden, algunas diagonales).
    /// <list type="bullet">
    /// <item>0,0 clima de bosque (atmósfera de PP-02).</item>
    /// <item>0,5 registro de los 30 nodos (radio 0,6, combustible 1, umbral 0,2) y viento hacia +X (derecha de la
    /// estación) a 3 m/s.</item>
    /// <item>1,0 enciende el árbol del medio del borde de barlovento (columna 0); el fuego avanza a favor del viento unos
    /// 12 s con arcos de chispas en cada contagio.</item>
    /// <item>14,0 el viento gira hacia el fondo y amaina (2 m/s): lo que queda arde parejo.</item>
    /// </list>
    /// Tecla E: enciende, por turno, tres nodos lejos del frente (si ya ardían, el modelo lo ignora). Sólo publica
    /// comandos de dominio. Las posiciones salen de las anclas "Nodo_NN" que pone el builder con <see cref="NodeLocal"/>.
    /// </summary>
    public sealed class Ex02_PropagacionFuegoScenario : TimelineScenario
    {
        public const int Columns = 10;
        public const int Rows = 3;
        public const int NodeCount = Columns * Rows;

        public const float ColumnSpacing = 2.4f;
        public const float RowSpacing = 3f;
        public const float FirstColumnX = -10.5f;
        public const float FirstRowZ = -3f;
        public const float JitterStep = 0.15f;

        public const float NodeRadius = 0.6f;
        public const float NodeFuel = 1f;
        public const float NodeThreshold = 0.2f;

        public const float WeatherSeconds = 0f;
        public const float RegisterSeconds = 0.5f;
        public const float IgnitionSeconds = 1f;
        public const float WindTurnSeconds = 14f;

        public const float WindSpeed = 3f;
        public const float WindGustiness = 0.2f;
        public const float LateWindSpeed = 2f;
        public const float LateWindGustiness = 0.35f;

        /// <summary>Nodo que enciende el escenario a 1,0 s: columna 0 (barlovento), fila del medio.</summary>
        public static readonly int IgnitionNode = IndexOf(0, 1);

        /// <summary>Nodos que enciende la tecla E, por turno: fondo derecha, frente al centro, fondo al centro.</summary>
        public static readonly int[] InteractionNodes = { IndexOf(9, 2), IndexOf(5, 0), IndexOf(6, 2) };

        /// <summary>Tipo de cada nodo por fila (T árbol, B arbusto, G pasto): 14 árboles, 8 arbustos, 8 matas.</summary>
        private static readonly string[] KindRows =
        {
            "TGBTGTBGTB",
            "TBTGTBTTGT",
            "GTBTGBTGTB",
        };

        private readonly EntityId[] _ids = new EntityId[NodeCount];
        private readonly Vector3[] _positions = new Vector3[NodeCount];
        private Vector3 _right;
        private Vector3 _forward;
        private int _interactionTurn;

        /// <summary>Clase de vegetación de un nodo.</summary>
        public enum NodeKind
        {
            Tree,
            Bush,
            Grass,
        }

        /// <summary>Id del nodo <paramref name="index"/> en la vuelta en curso (None antes de Build).</summary>
        public EntityId IdOf(int index) => _ids[index];

        /// <summary>Posición de mundo del nodo <paramref name="index"/> en la vuelta en curso.</summary>
        public Vector3 PositionOf(int index) => _positions[index];

        /// <summary>Dirección del viento de 0,5 s (mundo).</summary>
        public Vector3 WindDirection => _right;

        public static int IndexOf(int column, int row)
        {
            return column * Rows + row;
        }

        public static int ColumnOf(int index) => index / Rows;

        public static int RowOf(int index) => index % Rows;

        /// <summary>Nombre del ancla y Key del EntityLink del nodo.</summary>
        public static string KeyOf(int index)
        {
            return "Nodo_" + index.ToString("00");
        }

        public static NodeKind KindOf(int index)
        {
            char c = KindRows[RowOf(index)][ColumnOf(index)];
            return c == 'T' ? NodeKind.Tree : c == 'B' ? NodeKind.Bush : NodeKind.Grass;
        }

        /// <summary>Centro del nodo en el piso, local a la estación (x a la derecha, z al fondo, y = 0).</summary>
        public static Vector3 NodeLocal(int index)
        {
            int column = ColumnOf(index);
            int row = RowOf(index);
            float jitter = ((column * 7 + row * 3) % 5) * JitterStep;
            return new Vector3(FirstColumnX + column * ColumnSpacing, 0f, FirstRowZ + row * RowSpacing + jitter);
        }

        protected override void Build()
        {
            Vector3 forward = Context.Anchors != null ? Context.Anchors.Forward : Vector3.forward;
            forward.y = 0f;
            _forward = forward.sqrMagnitude > 1e-6f ? forward.normalized : Vector3.forward;
            Vector3 right = Vector3.Cross(Vector3.up, _forward);
            _right = right.sqrMagnitude > 1e-6f ? right.normalized : Vector3.right;
            _interactionTurn = 0;

            for (int i = 0; i < NodeCount; i++)
            {
                string key = KeyOf(i);
                _ids[i] = Context.World.AddEntity(EntityKind.Flammable, key, NodeRadius);
                _positions[i] = Context.Anchors != null && Context.Anchors.Has(key)
                    ? Context.Anchors.Position(key)
                    : Context.World.PositionOf(_ids[i]);
            }

            At(WeatherSeconds, () => Context.Domain.Publish(new WeatherChangeRequested(LevelTheme.Forest, PrecipitationKind.None, 0f, 0f)));
            At(RegisterSeconds, Register);
            At(RegisterSeconds, () => Context.Domain.Publish(new WindChangeRequested(_right, WindSpeed, WindGustiness)));
            At(IgnitionSeconds, () => Ignite(IgnitionNode));
            At(WindTurnSeconds, () => Context.Domain.Publish(new WindChangeRequested(_forward, LateWindSpeed, LateWindGustiness)));
        }

        protected override void OnInteraction()
        {
            int node = InteractionNodes[_interactionTurn % InteractionNodes.Length];
            _interactionTurn++;
            Ignite(node);
        }

        private void Register()
        {
            for (int i = 0; i < NodeCount; i++)
            {
                Context.Domain.Publish(new FlammableRegistered(_ids[i], _positions[i], NodeRadius, NodeFuel, NodeThreshold));
            }
        }

        private void Ignite(int index)
        {
            if (index < 0 || index >= NodeCount)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }

            Context.Domain.Publish(new IgniteRequested(_ids[index], _positions[index], 0f, 1f));
        }
    }
}
