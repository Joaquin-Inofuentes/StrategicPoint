// VFXFinal · cursada dentro del juego (G-D) · CU-04: destello de las luces del patrullero (vista)
using DaVinci.VFXFinal.Cursada.Model;
using UnityEngine;

namespace DaVinci.VFXFinal.Cursada.View
{
    /// <summary>Alterna halo y luz puntual de los dos lados de la barra según <see cref="CursadaPatrolBlink"/>.</summary>
    public sealed class CursadaPatrolLights : MonoBehaviour
    {
        private const string ColorProperty = "_Color";

        private Material[] _glow;
        private Light[] _lights;
        private Color[] _colors;
        private CursadaOutpostSettings _settings;

        public void Bind(Material[] glow, Light[] lights, Color[] colors, CursadaOutpostSettings settings)
        {
            _glow = glow;
            _lights = lights;
            _colors = colors;
            _settings = settings;
        }

        private void Update()
        {
            if (_settings == null)
            {
                return;
            }

            for (int i = 0; i < _colors.Length; i++)
            {
                float level = CursadaPatrolBlink.Level(Time.time, _settings.BlinkHz, i == 1);
                if (_glow[i] != null)
                {
                    _glow[i].SetColor(ColorProperty, _colors[i] * (_settings.GlowIntensity * level));
                }

                if (_lights[i] != null)
                {
                    _lights[i].intensity = _settings.LightIntensity * level;
                }
            }
        }
    }
}
