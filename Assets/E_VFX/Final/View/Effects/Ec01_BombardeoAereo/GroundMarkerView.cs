// VFXFinal · A8 · contrato v1
using DaVinci.VFXFinal.Config.View;
using UnityEngine;

namespace DaVinci.VFXFinal.View.Effects
{
    /// <summary>
    /// Una marca en el piso de EC-01 (vive en el pool de <see cref="Ec01_BombardeoAereoView"/>): un quad horizontal con
    /// el material <c>EC-01_MarcadorPiso</c>. Encendida, lleva <c>_Progreso</c> de 0 a 1 hasta el impacto previsto (los
    /// anillos se cierran hacia el centro); retirada, baja <c>_Opacidad</c> a 0 y queda terminada. Escribe sólo con
    /// <see cref="MaterialDriver"/>; el tiempo sale de <c>Context.Clock</c>.
    /// </summary>
    public sealed class GroundMarkerView : CueViewBehaviour, IPooledView
    {
        private static readonly int ProgresoId = Shader.PropertyToID("_Progreso");
        private static readonly int OpacidadId = Shader.PropertyToID("_Opacidad");
        private static readonly int ColorMarcaId = Shader.PropertyToID("_ColorMarca");

        [Tooltip("Renderer del quad de la marca (hijo horizontal de 1 x 1 m).")]
        [SerializeField]
        private Renderer quad;

        private MaterialDriver _driver;
        private Color _color = Color.white;
        private float _fadeSeconds = 0.3f;
        private float _shownAt;
        private float _secondsToImpact;
        private float _retiredAt;
        private bool _shown;
        private bool _retiring;
        private bool _finished = true;

        /// <summary>Id de la marca (el índice del proyectil) mientras está alquilada; -1 libre.</summary>
        public int MarkerId { get; private set; } = -1;

        /// <summary>Avance escrito ahora (0..1).</summary>
        public float Progress { get; private set; }

        /// <summary>Opacidad escrita ahora (0..1).</summary>
        public float Opacity { get; private set; }

        /// <summary>true entre <see cref="Show"/> y <see cref="Retire"/>.</summary>
        public bool IsActive => _shown && !_retiring;

        /// <summary>Para builders: el renderer del quad.</summary>
        public void Configure(Renderer quadRenderer)
        {
            quad = quadRenderer;
        }

        /// <summary>Enciende la marca: radio en metros y segundos que faltan para el impacto.</summary>
        public void Show(int markerId, float radius, float secondsToImpact, Color color, float fadeSeconds)
        {
            MarkerId = markerId;
            _color = color;
            _fadeSeconds = fadeSeconds > 0.01f ? fadeSeconds : 0.01f;
            _secondsToImpact = secondsToImpact > 0f ? secondsToImpact : 0f;
            _shownAt = IsBound ? Context.Clock.Time : 0f;
            _shown = true;
            _retiring = false;
            _finished = false;
            float diameter = Mathf.Max(0.1f, radius * 2f);
            transform.localScale = new Vector3(diameter, 1f, diameter);
            Progress = 0f;
            Opacity = 1f;
            Write();
        }

        /// <summary>El proyectil cayó: la marca se apaga en el tiempo de fundido y queda terminada.</summary>
        public void Retire()
        {
            if (!_shown || _retiring)
            {
                return;
            }

            _retiring = true;
            _retiredAt = IsBound ? Context.Clock.Time : 0f;
            Progress = 1f;
        }

        /// <summary>Avanza la animación con el reloj del ámbito (lo llama <see cref="Ec01_BombardeoAereoView"/> en su Update).</summary>
        public void Step()
        {
            if (!IsBound || !_shown || _finished)
            {
                return;
            }

            float now = Context.Clock.Time;
            if (_retiring)
            {
                Opacity = Ec01_BombardeoAereoMath.MarkerFade(now, _retiredAt, _fadeSeconds);
                if (Opacity <= 0f)
                {
                    _finished = true;
                }
            }
            else
            {
                Progress = Ec01_BombardeoAereoMath.MarkerProgress(now, _shownAt, _secondsToImpact);
            }

            Write();
        }

        public void OnRent()
        {
            _finished = false;
            _shown = false;
            _retiring = false;
            MarkerId = -1;
        }

        public bool IsFinished => _finished;

        public void OnReturn()
        {
            _shown = false;
            _retiring = false;
            _finished = true;
            MarkerId = -1;
            Progress = 0f;
            Opacity = 0f;
            _driver?.Clear();
        }

        protected override void OnBind()
        {
            if (quad == null)
            {
                quad = GetComponentInChildren<Renderer>(true);
            }

            _driver = quad != null ? new MaterialDriver(quad) : null;
            if (_driver == null)
            {
                Context.Log.Warn(name + ": GroundMarkerView sin renderer; la marca no se dibuja.");
            }
        }

        protected override void OnReset()
        {
            // Fin del loop: terminada; el pool la devuelve en su próximo Tick (Ec01_BombardeoAereoView además la devuelve ya).
            _finished = true;
            _shown = false;
            _driver?.Clear();
        }

        protected override void OnUnbind()
        {
            _driver?.Clear();
            _driver = null;
        }

        private void Write()
        {
            if (_driver == null)
            {
                return;
            }

            _driver.SetFloat(ProgresoId, Progress);
            _driver.SetFloat(OpacidadId, Opacity);
            _driver.SetColor(ColorMarcaId, _color);
            _driver.Apply();
        }
    }
}
