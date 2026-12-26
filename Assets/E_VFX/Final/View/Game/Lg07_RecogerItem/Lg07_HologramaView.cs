// VFXFinal · WP-23 · contrato v2-SP
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.View.Game
{
    /// <summary>
    /// Una copia holográfica de LG-07 (vive en el pool de <see cref="Lg07_RecogerItemView"/>): malla del tipo de ítem con
    /// el material <c>VFXF_LG-07_Holograma</c>. Al empezar aparece (opacidad 0 -> 1); después <c>_Absorcion</c> va de 0
    /// a 1 y el shader lleva cada vértice a <c>_Destino</c> (la mano, en el mundo) con <c>SGS_AbsorberHaciaPunto</c>; al
    /// final se desvanece y queda terminada. Escribe sólo con <see cref="MaterialDriver"/>; el tiempo sale de
    /// <c>Context.Clock</c>. El objeto del juego no se toca: es una copia propia.
    /// </summary>
    public sealed class Lg07_HologramaView : CueViewBehaviour, IPooledView
    {
        private static readonly int DestinoId = Shader.PropertyToID("_Destino");
        private static readonly int AbsorcionId = Shader.PropertyToID("_Absorcion");
        private static readonly int ColorId = Shader.PropertyToID("_ColorHolograma");
        private static readonly int OpacidadId = Shader.PropertyToID("_Opacidad");
        private static readonly int RadioId = Shader.PropertyToID("_RadioReferencia");
        private static readonly int RetrasoId = Shader.PropertyToID("_Retraso");
        private static readonly int DensidadId = Shader.PropertyToID("_DensidadLineas");
        private static readonly int VelocidadId = Shader.PropertyToID("_VelocidadLineas");
        private static readonly int TemblorId = Shader.PropertyToID("_Temblor");

        [Tooltip("Malla de la copia (se reemplaza por la del tipo de ítem si la config la trae).")]
        [SerializeField] private MeshFilter meshFilter;

        [Tooltip("Renderer de la copia, con el material VFXF_LG-07_Holograma.")]
        [SerializeField] private MeshRenderer meshRenderer;

        private MaterialDriver _driver;
        private Mesh _defaultMesh;
        private float _startedAt;
        private float _materialize = Lg07_RecogerItemMath.DefaultMaterializeSeconds;
        private float _absorb = Lg07_RecogerItemMath.DefaultAbsorbSeconds;
        private float _delay = Lg07_RecogerItemMath.DefaultDelay;
        private float _extent = 0.5f;
        private bool _running;
        private bool _finished = true;

        /// <summary>Tipo del ítem que se está absorbiendo.</summary>
        public PickupKind Kind { get; private set; }

        /// <summary>Último <c>_Absorcion</c> escrito (0..1).</summary>
        public float Absorption { get; private set; }

        /// <summary>Última opacidad escrita (0..1).</summary>
        public float Opacity { get; private set; }

        /// <summary>Último destino escrito (mundo).</summary>
        public Vector3 Destination { get; private set; }

        /// <summary>Último radio de referencia escrito (espacio objeto).</summary>
        public float ReferenceRadius { get; private set; }

        /// <summary>Retraso efectivo de la vuelta en curso.</summary>
        public float Delay => _delay;

        /// <summary>true entre <see cref="Begin"/> y el final de la absorción.</summary>
        public bool IsRunning => _running;

        /// <summary>Malla que dibuja ahora.</summary>
        public Mesh CurrentMesh => meshFilter != null ? meshFilter.sharedMesh : null;

        /// <summary>Para builders y pruebas.</summary>
        public void Configure(MeshFilter filter, MeshRenderer renderer)
        {
            meshFilter = filter;
            meshRenderer = renderer;
        }

        /// <summary>Empieza la copia de un ítem; <paramref name="mesh"/> null = la malla del prefab.</summary>
        public void Begin(PickupKind kind, Mesh mesh, float scale, Color color, Lg07_RecogerItemViewConfig config)
        {
            Kind = kind;
            _materialize = config != null ? config.MaterializeSeconds : Lg07_RecogerItemMath.DefaultMaterializeSeconds;
            _absorb = config != null ? config.AbsorbSeconds : Lg07_RecogerItemMath.DefaultAbsorbSeconds;
            _delay = config != null ? config.Delay : Lg07_RecogerItemMath.DefaultDelay;
            float brightness = config != null ? config.Brightness : 1.6f;
            if (meshFilter != null)
            {
                meshFilter.sharedMesh = mesh != null ? mesh : _defaultMesh;
                _extent = meshFilter.sharedMesh != null ? meshFilter.sharedMesh.bounds.extents.magnitude : 0.5f;
            }

            transform.localScale = new Vector3(scale, scale, scale);
            _startedAt = IsBound ? Context.Clock.Time : 0f;
            _running = true;
            _finished = false;
            Absorption = 0f;
            Opacity = 0f;
            if (meshRenderer != null)
            {
                meshRenderer.enabled = true;
            }

            if (_driver != null)
            {
                _driver.SetColor(ColorId, color * brightness);
                _driver.SetFloat(RetrasoId, _delay);
                _driver.SetFloat(DensidadId, config != null ? config.LineDensity : Lg07_RecogerItemMath.DefaultLineDensity);
                _driver.SetFloat(VelocidadId, config != null ? config.LineSpeed : Lg07_RecogerItemMath.DefaultLineSpeed);
                _driver.SetFloat(TemblorId, config != null ? config.ShakeAmplitude : Lg07_RecogerItemMath.DefaultShakeAmplitude);
            }
        }

        /// <summary>Avanza con el reloj del ámbito hacia <paramref name="destination"/> (mundo). Lo llama la vista dueña.</summary>
        public void Step(Vector3 destination)
        {
            if (!IsBound || !_running)
            {
                return;
            }

            float elapsed = Context.Clock.Time - _startedAt;
            Absorption = Lg07_RecogerItemMath.Absorption01(elapsed, _materialize, _absorb);
            Opacity = Lg07_RecogerItemMath.Opacity01(elapsed, _materialize, _absorb);
            Destination = destination;
            float distance = Vector3.Distance(transform.InverseTransformPoint(destination), Vector3.zero);
            ReferenceRadius = Lg07_RecogerItemMath.ReferenceRadius(distance, _extent);
            if (_driver != null)
            {
                _driver.SetVector(DestinoId, new Vector4(destination.x, destination.y, destination.z, 1f));
                _driver.SetFloat(AbsorcionId, Absorption);
                _driver.SetFloat(OpacidadId, Opacity);
                _driver.SetFloat(RadioId, ReferenceRadius);
                _driver.Apply();
            }

            if (Lg07_RecogerItemMath.Finished(elapsed, _materialize, _absorb))
            {
                _running = false;
                _finished = true;
                if (meshRenderer != null)
                {
                    meshRenderer.enabled = false;
                }
            }
        }

        public void OnRent()
        {
            _running = false;
            _finished = false;
        }

        public bool IsFinished => _finished;

        public void OnReturn()
        {
            _running = false;
            _finished = true;
            Absorption = 0f;
            Opacity = 0f;
            _driver?.Clear();
            if (meshRenderer != null)
            {
                meshRenderer.enabled = false;
            }
        }

        protected override void OnBind()
        {
            if (meshFilter == null)
            {
                meshFilter = GetComponentInChildren<MeshFilter>(true);
            }

            if (meshRenderer == null)
            {
                meshRenderer = GetComponentInChildren<MeshRenderer>(true);
            }

            if (_defaultMesh == null && meshFilter != null)
            {
                _defaultMesh = meshFilter.sharedMesh;
            }

            _driver = meshRenderer != null ? new MaterialDriver(meshRenderer) : null;
            if (_driver == null)
            {
                Context.Log.Warn(name + ": Lg07_HologramaView sin renderer; la copia no se dibuja.");
            }
        }

        protected override void OnReset()
        {
            _running = false;
            _finished = true;
            _driver?.Clear();
            if (meshRenderer != null)
            {
                meshRenderer.enabled = false;
            }
        }

        protected override void OnUnbind()
        {
            _driver?.Clear();
            _driver = null;
        }
    }
}
