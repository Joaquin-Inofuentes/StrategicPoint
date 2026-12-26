// VFXFinal · A4 · contrato v1
using System.Collections.Generic;
using System.Globalization;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using UnityEngine;

namespace DaVinci.VFXFinal.View.Effects
{
    /// <summary>
    /// Vista de la destrucción por etapas (EC-03). Dirigida (<see cref="ITargetedView"/>): cada objetivo es la raíz de un
    /// muro prefracturado con <see cref="EntityLink"/> y, como hijos, las piezas de la forja
    /// (<c>M_Muro_Prefracturado_E{etapa}_{nn}</c>: la etapa sale del nombre). Con <see cref="DestructionStageCue"/> de su
    /// muro suelta las piezas de esa etapa y de las anteriores que falten: salen hacia el frente del muro, inclinadas por el
    /// golpe, giran, rebotan en el piso y se acuestan (<see cref="FallingPiece"/>, cinemática propia con el reloj del
    /// ámbito, sin <c>Rigidbody</c>). En el colapso (última etapa) cae todo y queda la pila. Desde
    /// <c>RubbleRevealStage</c> muestra los "restos" asignados (la pila de escombros calientes que maneja SH-EL-02).
    /// <c>OnReset</c> devuelve cada pieza a su pose y oculta los restos.
    /// </summary>
    public sealed class Ec03_DestruccionEtapasView : CueViewBehaviour, ITargetedView
    {
        /// <summary>Prefijo de los nombres de las piezas (el número que sigue es la etapa).</summary>
        public const string PiecePrefix = "M_Muro_Prefracturado_E";

        [SerializeField] private Ec03_DestruccionEtapasViewConfig config;
        [SerializeField] private List<GameObject> targets = new List<GameObject>();

        [Tooltip("Restos (pila de escombros calientes): ocultos hasta RubbleRevealStage.")]
        [SerializeField] private List<Renderer> rubble = new List<Renderer>();

        private readonly List<Wall> _walls = new List<Wall>();
        private readonly List<int> _justReleased = new List<int>();

        /// <summary>Config asignada.</summary>
        public Ec03_DestruccionEtapasViewConfig Config => config;

        /// <summary>Objetivos serializados.</summary>
        public IReadOnlyList<GameObject> Targets => targets;

        /// <summary>Cantidad de muros enlazados.</summary>
        public int WallCount => _walls.Count;

        /// <summary>Para builders: asigna la config.</summary>
        public void Configure(Ec03_DestruccionEtapasViewConfig viewConfig)
        {
            config = viewConfig;
            MarkDirtyInEditor();
        }

        /// <summary>Para builders: restos que aparecen desde <c>RubbleRevealStage</c>.</summary>
        public void SetRubble(Renderer[] renderers)
        {
            rubble.Clear();
            if (renderers != null)
            {
                for (int i = 0; i < renderers.Length; i++)
                {
                    if (renderers[i] != null && !rubble.Contains(renderers[i]))
                    {
                        rubble.Add(renderers[i]);
                    }
                }
            }

            MarkDirtyInEditor();
        }

        public void AddTarget(GameObject target)
        {
            if (target == null || targets.Contains(target))
            {
                return;
            }

            targets.Add(target);
            MarkDirtyInEditor();
        }

        public void ClearTargets()
        {
            targets.Clear();
            MarkDirtyInEditor();
        }

        /// <summary>Etapa mostrada del muro <paramref name="wall"/>.</summary>
        public int StageOf(int wall)
        {
            return wall >= 0 && wall < _walls.Count ? _walls[wall].Stage : 0;
        }

        /// <summary>Piezas del muro <paramref name="wall"/> (para tests).</summary>
        public IReadOnlyList<FallingPiece> PiecesOf(int wall)
        {
            return wall >= 0 && wall < _walls.Count ? _walls[wall].Pieces : new List<FallingPiece>();
        }

        /// <summary>Piezas sueltas del muro <paramref name="wall"/>.</summary>
        public int ReleasedCount(int wall)
        {
            int count = 0;
            IReadOnlyList<FallingPiece> pieces = PiecesOf(wall);
            for (int i = 0; i < pieces.Count; i++)
            {
                if (pieces[i].Released)
                {
                    count++;
                }
            }

            return count;
        }

        /// <summary>true si los restos están a la vista.</summary>
        public bool RubbleVisible { get; private set; }

        /// <summary>Etapa de una pieza según su nombre (<c>..._E{etapa}_{nn}</c>); 0 si no es una pieza.</summary>
        public static int StageFromName(string objectName)
        {
            if (string.IsNullOrEmpty(objectName))
            {
                return 0;
            }

            int at = objectName.IndexOf(PiecePrefix, System.StringComparison.Ordinal);
            if (at < 0)
            {
                return 0;
            }

            int start = at + PiecePrefix.Length;
            int end = start;
            while (end < objectName.Length && char.IsDigit(objectName[end]))
            {
                end++;
            }

            return end > start && int.TryParse(objectName.Substring(start, end - start), NumberStyles.Integer, CultureInfo.InvariantCulture, out int stage)
                ? stage
                : 0;
        }

        /// <summary>
        /// ¿Se suelta una pieza de etapa <paramref name="pieceStage"/> (de 1 a <paramref name="pieceStages"/>) cuando el
        /// destruible llega a la etapa <paramref name="stage"/> de <paramref name="stageCount"/>? Con 4 etapas y piezas 1..3 es
        /// <c>pieceStage &lt;= stage</c>; con otra cantidad se reparte proporcional.
        /// </summary>
        public static bool ReleasesAt(int pieceStage, int pieceStages, int stage, int stageCount)
        {
            if (pieceStage <= 0 || stage <= 0)
            {
                return false;
            }

            int last = Mathf.Max(1, stageCount - 1);
            if (stage >= last)
            {
                return true;
            }

            return pieceStage * last <= stage * Mathf.Max(1, pieceStages);
        }

        protected override void OnBind()
        {
            _walls.Clear();
            if (config == null)
            {
                Context.Log.Error(name + ": falta Ec03_DestruccionEtapasViewConfig.");
            }

            for (int t = 0; t < targets.Count; t++)
            {
                GameObject target = targets[t];
                EntityLink link = target != null ? target.GetComponent<EntityLink>() : null;
                if (link == null)
                {
                    Context.Log.Warn(name + ": el objetivo " + (target != null ? target.name : "(nulo)") + " no tiene EntityLink; se ignora.");
                    continue;
                }

                var wall = new Wall(link);
                MeshFilter[] filters = target.GetComponentsInChildren<MeshFilter>(true);
                for (int i = 0; i < filters.Length; i++)
                {
                    MeshFilter filter = filters[i];
                    int stage = StageFromName(filter.gameObject.name);
                    if (stage <= 0 || filter.sharedMesh == null)
                    {
                        continue;
                    }

                    Transform piece = filter.transform;
                    Bounds bounds = filter.sharedMesh.bounds;
                    Vector3 scale = piece.lossyScale;
                    wall.Pieces.Add(new FallingPiece(wall.Pieces.Count, stage, piece.position, piece.rotation,
                        Vector3.Scale(bounds.center, scale), Vector3.Scale(bounds.extents, scale)));
                    wall.Transforms.Add(piece);
                    wall.MaxPieceStage = Mathf.Max(wall.MaxPieceStage, stage);
                }

                if (wall.Pieces.Count == 0)
                {
                    Context.Log.Warn(name + ": el muro " + target.name + " no tiene piezas " + PiecePrefix + "*.");
                }

                wall.Center = target.transform.position;
                wall.Outward = -target.transform.forward;
                _walls.Add(wall);
            }

            Listen<DestructionStageCue>(OnStage);
            OnReset();
        }

        protected override void OnReset()
        {
            for (int w = 0; w < _walls.Count; w++)
            {
                Wall wall = _walls[w];
                wall.Stage = 0;
                for (int i = 0; i < wall.Pieces.Count; i++)
                {
                    wall.Pieces[i].Reset();
                    wall.ReleaseTimes[i] = 0f;
                    Write(wall, i);
                }
            }

            ShowRubble(false);
        }

        protected override void OnUnbind()
        {
            OnReset();
        }

        private void OnStage(in DestructionStageCue cue)
        {
            if (config == null)
            {
                return;
            }

            float now = Context.Clock.Time;
            for (int w = 0; w < _walls.Count; w++)
            {
                Wall wall = _walls[w];
                if (!wall.Link.Matches(cue.Target) || cue.Stage <= wall.Stage)
                {
                    continue;   // nunca retrocede
                }

                wall.Stage = cue.Stage;
                bool collapse = cue.Stage >= cue.StageCount - 1;
                ReleaseFor(wall, cue, now);
                if (cue.Stage >= config.RubbleRevealStage || collapse)
                {
                    ShowRubble(true);
                }
            }
        }

        private void ReleaseFor(Wall wall, in DestructionStageCue cue, float now)
        {
            Ec03_ReleaseTuning tuning = Ec03_ReleaseTuning.From(config);
            int released = Ec03_DestruccionEtapasRelease.ReleaseStage(wall.Pieces, wall.MaxPieceStage, wall.Center, wall.Outward,
                cue.Stage, cue.StageCount, cue.Direction, cue.Cause, tuning, _justReleased);
            for (int k = 0; k < released; k++)
            {
                wall.ReleaseTimes[_justReleased[k]] = now;
            }
        }

        private void Update()
        {
            if (!IsBound || config == null)
            {
                return;
            }

            float now = Context.Clock.Time;
            for (int w = 0; w < _walls.Count; w++)
            {
                Wall wall = _walls[w];
                FallingPieceSettings settings = SettingsFor();
                for (int i = 0; i < wall.Pieces.Count; i++)
                {
                    FallingPiece piece = wall.Pieces[i];
                    if (!piece.Released || (piece.Resting && wall.Written[i]))
                    {
                        continue;
                    }

                    piece.AdvanceTo(now - wall.ReleaseTimes[i], settings);
                    Write(wall, i);
                }
            }
        }

        /// <summary>Ajustes de la cinemática (piso = la Y de mundo de esta vista: el builder la apoya en el piso).</summary>
        public FallingPieceSettings SettingsFor()
        {
            FallingPieceSettings s = FallingPieceSettings.CreateDefault(transform.position.y);
            if (config != null)
            {
                s.Gravity = config.Gravity;
                s.Bounce = config.Bounce;
                s.Friction = config.Friction;
                s.SettleSpeed = config.SettleSpeed;
                s.SettleSeconds = config.SettleSeconds;
                s.MaxSeconds = config.RubbleLingerSeconds;
            }

            return s;
        }

        private static void Write(Wall wall, int i)
        {
            Transform piece = wall.Transforms[i];
            if (piece != null)
            {
                piece.SetPositionAndRotation(wall.Pieces[i].Position, wall.Pieces[i].Rotation);
            }

            wall.Written[i] = wall.Pieces[i].Resting;
        }

        private void ShowRubble(bool visible)
        {
            RubbleVisible = visible;
            for (int i = 0; i < rubble.Count; i++)
            {
                if (rubble[i] != null)
                {
                    rubble[i].enabled = visible;
                }
            }
        }

        private void MarkDirtyInEditor()
        {
#if UNITY_EDITOR
            UnityEditor.EditorUtility.SetDirty(this);
            UnityEditor.PrefabUtility.RecordPrefabInstancePropertyModifications(this);
#endif
        }

        /// <summary>Estado de un muro enlazado.</summary>
        private sealed class Wall
        {
            public readonly EntityLink Link;
            public readonly List<FallingPiece> Pieces = new List<FallingPiece>();
            public readonly List<Transform> Transforms = new List<Transform>();
            public int Stage;
            public int MaxPieceStage;
            public Vector3 Center;
            public Vector3 Outward = Vector3.back;
            private float[] _releaseTimes = new float[0];
            private bool[] _written = new bool[0];

            public Wall(EntityLink link)
            {
                Link = link;
            }

            public float[] ReleaseTimes
            {
                get
                {
                    if (_releaseTimes.Length != Pieces.Count)
                    {
                        _releaseTimes = new float[Pieces.Count];
                    }

                    return _releaseTimes;
                }
            }

            public bool[] Written
            {
                get
                {
                    if (_written.Length != Pieces.Count)
                    {
                        _written = new bool[Pieces.Count];
                    }

                    return _written;
                }
            }
        }
    }

    /// <summary>Valores de la config que usa el reparto de impulsos (struct puro: se prueba sin Unity).</summary>
    public struct Ec03_ReleaseTuning
    {
        public float PieceImpulse;
        public float UpImpulse;
        public float LateralSpread;
        public float SpinDegreesPerSecond;
        public float FireImpulseScale;
        public float ExplosionImpulseScale;
        public float StaggerSeconds;
        public float CollapseSpreadSeconds;
        public int Seed;

        /// <summary>Los mismos valores iniciales que <see cref="Ec03_DestruccionEtapasViewConfig"/>.</summary>
        public static Ec03_ReleaseTuning CreateDefault()
        {
            return new Ec03_ReleaseTuning
            {
                PieceImpulse = 2.2f,
                UpImpulse = 1.4f,
                LateralSpread = 0.5f,
                SpinDegreesPerSecond = 260f,
                FireImpulseScale = 0.35f,
                ExplosionImpulseScale = 1.8f,
                StaggerSeconds = 0.08f,
                CollapseSpreadSeconds = 0.35f,
                Seed = 22,
            };
        }

        public static Ec03_ReleaseTuning From(Ec03_DestruccionEtapasViewConfig config)
        {
            if (config == null)
            {
                return CreateDefault();
            }

            return new Ec03_ReleaseTuning
            {
                PieceImpulse = config.PieceImpulse,
                UpImpulse = config.UpImpulse,
                LateralSpread = config.LateralSpread,
                SpinDegreesPerSecond = config.SpinDegreesPerSecond,
                FireImpulseScale = config.FireImpulseScale,
                ExplosionImpulseScale = config.ExplosionImpulseScale,
                StaggerSeconds = config.StaggerSeconds,
                CollapseSpreadSeconds = config.CollapseSpreadSeconds,
                Seed = config.Seed,
            };
        }
    }

    /// <summary>Qué piezas suelta una etapa y con qué impulso, giro y demora (C# puro, determinista por semilla).</summary>
    public static class Ec03_DestruccionEtapasRelease
    {
        /// <summary>
        /// Suelta las piezas que corresponden a <paramref name="stage"/> y todavía están en el muro. Salen hacia
        /// <paramref name="outward"/> (el frente del muro) desviadas un poco por el golpe, se abren hacia los costados y suben
        /// un poco; fuego = impulso chico, explosión = grande. Escalonadas de arriba hacia abajo; en el colapso, las altas
        /// primero. Devuelve cuántas soltó y deja sus índices en <paramref name="released"/>.
        /// </summary>
        public static int ReleaseStage(IList<FallingPiece> pieces, int maxPieceStage, Vector3 wallCenter, Vector3 outward, int stage,
            int stageCount, Vector3 hitDirection, DamageKind cause, in Ec03_ReleaseTuning tuning, List<int> released)
        {
            released?.Clear();
            if (pieces == null || pieces.Count == 0)
            {
                return 0;
            }

            bool collapse = stage >= stageCount - 1;
            float scale = cause == DamageKind.Explosion ? tuning.ExplosionImpulseScale
                : cause == DamageKind.Fire ? tuning.FireImpulseScale : 1f;
            Vector3 front = outward.sqrMagnitude > 1e-8f ? outward.normalized : Vector3.back;
            Vector3 hit = new Vector3(hitDirection.x, 0f, hitDirection.z);
            Vector3 push = hit.sqrMagnitude > 1e-8f ? (front + hit.normalized * 0.35f) : front;
            push = push.sqrMagnitude > 1e-8f ? push.normalized : front;

            float top = float.MinValue;
            float bottom = float.MaxValue;
            for (int i = 0; i < pieces.Count; i++)
            {
                float y = pieces[i].StartPosition.y;
                top = Mathf.Max(top, y);
                bottom = Mathf.Min(bottom, y);
            }

            float height = Mathf.Max(0.01f, top - bottom);
            int rank = 0;
            for (int i = 0; i < pieces.Count; i++)
            {
                FallingPiece piece = pieces[i];
                if (piece.Released || !Ec03_DestruccionEtapasView.ReleasesAt(piece.Stage, maxPieceStage, stage, stageCount))
                {
                    continue;
                }

                float r0 = FallingPieceMath.Hash01(tuning.Seed, piece.Index, 0);
                float r1 = FallingPieceMath.Hash01(tuning.Seed, piece.Index, 1);
                float r2 = FallingPieceMath.Hash01(tuning.Seed, piece.Index, 2);
                float r3 = FallingPieceMath.Hash01(tuning.Seed, piece.Index, 3);
                Vector3 offset = piece.StartPosition - wallCenter;
                Vector3 lateral = new Vector3(offset.x, 0f, offset.z) * tuning.LateralSpread;
                Vector3 velocity = push * (tuning.PieceImpulse * scale * (0.6f + 0.8f * r0))
                    + lateral * scale
                    + Vector3.up * (tuning.UpImpulse * Mathf.Min(1.2f, scale) * (0.4f + 0.8f * r1));
                var axis = new Vector3(r2 - 0.5f, r3 - 0.5f, 0.6f * (r0 - 0.5f));
                float spin = tuning.SpinDegreesPerSecond * (0.4f + 0.6f * r1) * Mathf.Clamp(scale, 0.3f, 1.5f);
                float delay = collapse
                    ? (1f - (piece.StartPosition.y - bottom) / height) * tuning.CollapseSpreadSeconds + 0.05f * r3
                    : rank * tuning.StaggerSeconds;
                piece.Release(velocity, axis, spin, delay);
                released?.Add(i);
                rank++;
            }

            return rank;
        }
    }
}