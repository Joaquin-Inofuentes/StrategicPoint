// VFXFinal · WP-18 · contrato v1
using System.Collections.Generic;
using UnityEngine;

namespace DaVinci.VFXFinal.Showcase
{
    /// <summary>
    /// Cámara principal del showcase. Jerarquía: este objeto -> <c>Pivote</c> (lo mueve el rig) -> cámara principal
    /// (con CameraShakeReceiver: la sacudida mueve la cámara dentro del pivote, sin pelearse con el rig).
    /// Modos: Selector (viaja suave al ancla "Camara" de la estación enfocada), Tour (serpentina, <see cref="TourPath"/>)
    /// y Libre (<see cref="FreeCameraController"/>). No tiene Update: lo avanza el director con <see cref="Step"/>.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ShowcaseCameraRig : MonoBehaviour
    {
        [SerializeField] private Transform pivot;
        [SerializeField] private Camera mainCamera;

        [Tooltip("Duración del viaje del selector entre estaciones (s).")]
        [SerializeField, Min(0.05f)] private float travelSeconds = 1.4f;

        [Tooltip("Duración de la transición al cambiar de modo (s).")]
        [SerializeField, Min(0.05f)] private float modeBlendSeconds = 1f;

        [SerializeField] private TourPath tour = new TourPath();
        [SerializeField] private FreeCameraController free = new FreeCameraController();

        private readonly List<TourStop> _stops = new List<TourStop>();
        private CameraRigMode _mode = CameraRigMode.Selector;
        private Vector3 _targetPosition;
        private Quaternion _targetRotation = Quaternion.identity;
        private Vector3 _fromPosition;
        private Quaternion _fromRotation = Quaternion.identity;
        private float _blend = 1f;
        private float _blendSeconds = 1f;
        private Vector3 _freeMove;
        private Vector2 _freeLook;
        private bool _freeFast;

        public CameraRigMode Mode => _mode;

        public Camera MainCamera => mainCamera;

        /// <summary>El Transform que mueve el rig (padre de la cámara principal).</summary>
        public Transform Pivot => pivot != null ? pivot : transform;

        public TourPath Tour => tour;

        public FreeCameraController Free => free;

        /// <summary>Viajando entre poses (selector o transición de modo, o tramo del recorrido).</summary>
        public bool IsTravelling => _blend < 1f || (_mode == CameraRigMode.Tour && tour.IsTravelling);

        /// <summary>Estación donde está (o de la que viene) el recorrido.</summary>
        public int TourStationIndex => tour.CurrentStationIndex;

        public Vector3 Position => Pivot.position;

        public Quaternion Rotation => Pivot.rotation;

        /// <summary>Para builders.</summary>
        public void Configure(Transform cameraPivot, Camera camera)
        {
            pivot = cameraPivot;
            mainCamera = camera;
        }

        /// <summary>Arma el recorrido con las anclas de cámara de las estaciones (en el orden de la lista del director).</summary>
        public void Initialize(IReadOnlyList<StationRoot> stations)
        {
            _stops.Clear();
            if (stations != null)
            {
                for (int i = 0; i < stations.Count; i++)
                {
                    StationRoot station = stations[i];
                    if (station == null)
                    {
                        continue;
                    }

                    station.GetCameraPose(out Vector3 position, out Quaternion rotation);
                    _stops.Add(new TourStop(i, station.Row, station.Column, position, rotation));
                }
            }

            tour.Build(_stops);
            _targetPosition = Pivot.position;
            _targetRotation = Pivot.rotation;
        }

        public void SetMode(CameraRigMode mode, int focusedStationIndex)
        {
            if (mode == _mode)
            {
                return;
            }

            _mode = mode;
            switch (mode)
            {
                case CameraRigMode.Tour:
                    tour.JumpToStation(focusedStationIndex);
                    StartBlend(modeBlendSeconds);
                    break;
                case CameraRigMode.Free:
                    free.Begin(Pivot.position, Pivot.rotation);
                    _blend = 1f;
                    break;
                default:
                    StartBlend(travelSeconds);
                    break;
            }
        }

        /// <summary>Nuevo destino del selector: el ancla "Camara" de la estación.</summary>
        public void FocusOn(StationRoot station, bool instant)
        {
            if (station == null)
            {
                return;
            }

            station.GetCameraPose(out _targetPosition, out _targetRotation);
            if (_mode != CameraRigMode.Selector)
            {
                return;
            }

            if (instant)
            {
                Snap(_targetPosition, _targetRotation);
            }
            else
            {
                StartBlend(travelSeconds);
            }
        }

        /// <summary>Pone el pivote en esa pose sin transición.</summary>
        public void Snap(Vector3 position, Quaternion rotation)
        {
            _blend = 1f;
            Pivot.SetPositionAndRotation(position, rotation);
            if (_mode == CameraRigMode.Free)
            {
                free.Begin(position, rotation);
            }
        }

        /// <summary>Entrada de la cámara libre para el próximo paso (el giro se acumula hasta consumirse).</summary>
        public void SetFreeInput(Vector3 move, Vector2 lookDelta, bool fast)
        {
            _freeMove = move;
            _freeLook += lookDelta;
            _freeFast = fast;
        }

        public void Step(float deltaTime)
        {
            if (float.IsNaN(deltaTime) || deltaTime < 0f)
            {
                deltaTime = 0f;
            }

            Vector3 position;
            Quaternion rotation;
            switch (_mode)
            {
                case CameraRigMode.Tour:
                    tour.Step(deltaTime);
                    tour.Evaluate(out position, out rotation);
                    break;
                case CameraRigMode.Free:
                    free.Step(deltaTime, _freeMove, _freeLook, _freeFast);
                    _freeLook = Vector2.zero;
                    position = free.Position;
                    rotation = free.Rotation;
                    break;
                default:
                    position = _targetPosition;
                    rotation = _targetRotation;
                    break;
            }

            if (_blend < 1f)
            {
                _blend = Mathf.Min(1f, _blend + deltaTime / _blendSeconds);
                float eased = _blend * _blend * (3f - 2f * _blend);
                position = Vector3.Lerp(_fromPosition, position, eased);
                rotation = Quaternion.Slerp(_fromRotation, rotation, eased);
            }

            Pivot.SetPositionAndRotation(position, rotation);
        }

        private void StartBlend(float seconds)
        {
            _fromPosition = Pivot.position;
            _fromRotation = Pivot.rotation;
            _blendSeconds = seconds > 0.05f ? seconds : 0.05f;
            _blend = 0f;
        }
    }
}
