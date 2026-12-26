// VFXFinal · WP-18 · contrato v1
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Showcase
{
    /// <summary>
    /// Raíz de la escena del showcase: tiene la lista de estaciones y la cámara principal (todo referenciado por el
    /// constructor de escena; nada de búsquedas globales) e inicializa cada estación, que construye su propio ámbito
    /// (buses, servicios, puertos mock, instaladores, vistas). Lo dispara el director o su propio Start, lo que ocurra
    /// primero.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ShowcaseCompositionRoot : MonoBehaviour
    {
        [SerializeField] private List<StationRoot> stations = new List<StationRoot>();
        [SerializeField] private Camera mainCamera;
        [SerializeField] private string logPrefix = "[Showcase]";

        private readonly List<StationRoot> _live = new List<StationRoot>();
        private ILog _log;
        private bool _initialized;

        /// <summary>Estaciones válidas, en el orden de la escena (fila, columna).</summary>
        public IReadOnlyList<StationRoot> Stations => _initialized ? (IReadOnlyList<StationRoot>)_live : stations;

        public Camera MainCamera => mainCamera;

        public bool IsInitialized => _initialized;

        public ILog Log => _log ??= new ShowcaseLog(logPrefix);

        /// <summary>Para builders.</summary>
        public void Configure(IReadOnlyList<StationRoot> stationList, Camera camera)
        {
            stations.Clear();
            if (stationList != null)
            {
                for (int i = 0; i < stationList.Count; i++)
                {
                    stations.Add(stationList[i]);
                }
            }

            mainCamera = camera;
        }

        /// <summary>Inicializa todas las estaciones (idempotente). Quedan Dormidas hasta que el director las active.</summary>
        public void Initialize()
        {
            if (_initialized)
            {
                return;
            }

            _initialized = true;
            ILog log = Log;
            _live.Clear();
            for (int i = 0; i < stations.Count; i++)
            {
                StationRoot station = stations[i];
                if (station == null)
                {
                    log.Warn("ShowcaseCompositionRoot: la estación " + i + " de la lista es nula; se saltea.");
                    continue;
                }

                _live.Add(station);
                station.Initialize(mainCamera, log);
            }

            log.Info("ShowcaseCompositionRoot: " + _live.Count + " estaciones inicializadas.");
        }

        private void Start()
        {
            Initialize();
        }

        /// <summary>Registro sobre la consola de Unity (Composition/Services/UnityLog cumple lo mismo para los ámbitos).</summary>
        private sealed class ShowcaseLog : ILog
        {
            private readonly string _prefix;

            public ShowcaseLog(string prefix)
            {
                _prefix = string.IsNullOrEmpty(prefix) ? string.Empty : prefix + " ";
            }

            public void Info(string message)
            {
                Debug.Log(_prefix + message);
            }

            public void Warn(string message)
            {
                Debug.LogWarning(_prefix + message);
            }

            public void Error(string message)
            {
                Debug.LogError(_prefix + message);
            }
        }
    }
}
