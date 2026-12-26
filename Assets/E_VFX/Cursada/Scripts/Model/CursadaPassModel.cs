// VFXFinal · WP-28 · efectos de cursada (U-03)
using System;
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Cursada.Model
{
    /// <summary>
    /// Estado de las pasadas de cursada: intensidad pedida y mostrada por pasada. La mostrada alcanza a la pedida con
    /// velocidad limitada (el equivalente al lerp de <c>DitheMod</c> de la cursada). Sin motor, sin asignaciones por cuadro.
    /// </summary>
    public sealed class CursadaPassModel
    {
        public const int PassCount = 2;
        private const float Epsilon = 0.0005f;

        private readonly float[] _target = new float[PassCount];
        private readonly float[] _shown = new float[PassCount];
        private readonly float _smoothSpeed;

        public CursadaPassModel(CursadaPassSettings settings)
        {
            if (settings == null)
            {
                throw new ArgumentNullException(nameof(settings));
            }

            _smoothSpeed = settings.SmoothSpeed;
        }

        /// <summary>Pide una intensidad (0..1) para una pasada; apagada equivale a 0.</summary>
        public void Request(CursadaPass pass, bool on, float amount01)
        {
            int i = Index(pass);
            _target[i] = on ? CursadaPassMapping.Clamp01(amount01) : 0f;
        }

        public float Target(CursadaPass pass)
        {
            return _target[Index(pass)];
        }

        public float Shown(CursadaPass pass)
        {
            return _shown[Index(pass)];
        }

        public bool Visible(CursadaPass pass)
        {
            return _shown[Index(pass)] > Epsilon;
        }

        /// <summary>Avanza la intensidad mostrada; devuelve true si alguna cambió.</summary>
        public bool Step(float deltaTime)
        {
            if (float.IsNaN(deltaTime) || float.IsInfinity(deltaTime) || deltaTime < 0f)
            {
                deltaTime = 0f;
            }

            bool changed = false;
            for (int i = 0; i < PassCount; i++)
            {
                float goal = _target[i];
                float current = _shown[i];
                if (current == goal)
                {
                    continue;
                }

                float next;
                if (_smoothSpeed <= 0f)
                {
                    next = goal;
                }
                else
                {
                    float step = _smoothSpeed * deltaTime;
                    next = goal > current ? Math.Min(goal, current + step) : Math.Max(goal, current - step);
                }

                if (Math.Abs(next - goal) <= Epsilon)
                {
                    next = goal;
                }

                if (next != current)
                {
                    _shown[i] = next;
                    changed = true;
                }
            }

            return changed;
        }

        private static int Index(CursadaPass pass)
        {
            int i = (int)pass;
            if (i < 0 || i >= PassCount)
            {
                throw new ArgumentOutOfRangeException(nameof(pass), pass, "Pasada de cursada desconocida.");
            }

            return i;
        }
    }
}
