// VFXFinal · WP-10 · contrato v2-SP
using System;
using System.Collections.Generic;

namespace DaVinci.VFXFinal.Core
{
    /// <summary>
    /// <see cref="ICueScalers"/> por tabla: a lo sumo un escalador y una prueba de cierre por tipo de cue. Se arma al
    /// instalar (quien conoce las cues: el servicio de ajustes, WP-14) y después sólo se consulta. Consultar no asigna
    /// memoria: diccionario por <see cref="Type"/> y delegados ya creados (lo verifica
    /// <c>GatedCueBusTests.Publish_DoesNotAllocateInSteadyState</c>). Un tipo sin escalador pasa sin cambios; un tipo
    /// sin prueba de cierre nunca es cierre.
    /// </summary>
    public sealed class CueScalerTable : ICueScalers
    {
        private readonly Dictionary<Type, Delegate> _scalers = new Dictionary<Type, Delegate>();
        private readonly Dictionary<Type, Delegate> _releases = new Dictionary<Type, Delegate>();

        /// <summary>Cantidad de tipos con escalador.</summary>
        public int ScalerCount => _scalers.Count;

        /// <summary>Cantidad de tipos con prueba de cierre.</summary>
        public int ReleaseCount => _releases.Count;

        /// <summary>Registra el escalador de <typeparamref name="T"/>. Dos para el mismo tipo es un error.</summary>
        public CueScalerTable Scale<T>(CueScaler<T> scaler) where T : struct, ICue
        {
            if (scaler == null)
            {
                throw new ArgumentNullException(nameof(scaler));
            }

            if (_scalers.ContainsKey(typeof(T)))
            {
                throw new InvalidOperationException("CueScalerTable: ya hay un escalador para " + typeof(T).Name + ".");
            }

            _scalers.Add(typeof(T), scaler);
            return this;
        }

        /// <summary>Registra la prueba de cierre de <typeparamref name="T"/>. Dos para el mismo tipo es un error.</summary>
        public CueScalerTable Release<T>(CueReleaseTest<T> isRelease) where T : struct, ICue
        {
            if (isRelease == null)
            {
                throw new ArgumentNullException(nameof(isRelease));
            }

            if (_releases.ContainsKey(typeof(T)))
            {
                throw new InvalidOperationException("CueScalerTable: ya hay una prueba de cierre para " + typeof(T).Name + ".");
            }

            _releases.Add(typeof(T), isRelease);
            return this;
        }

        /// <summary>true si <paramref name="cueType"/> tiene escalador.</summary>
        public bool HasScaler(Type cueType) => cueType != null && _scalers.ContainsKey(cueType);

        /// <summary>true si <paramref name="cueType"/> tiene prueba de cierre.</summary>
        public bool HasRelease(Type cueType) => cueType != null && _releases.ContainsKey(cueType);

        public bool TryScale<T>(in T cue, float intensity, out T scaled) where T : struct, ICue
        {
            if (_scalers.TryGetValue(typeof(T), out Delegate scaler))
            {
                scaled = ((CueScaler<T>)scaler)(in cue, intensity);
                return true;
            }

            scaled = cue;
            return false;
        }

        public bool IsRelease<T>(in T cue) where T : struct, ICue
        {
            return _releases.TryGetValue(typeof(T), out Delegate test) && ((CueReleaseTest<T>)test)(in cue);
        }
    }
}
