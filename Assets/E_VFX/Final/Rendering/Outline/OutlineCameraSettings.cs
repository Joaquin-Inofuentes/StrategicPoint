// VFXFinal · WP-17 · contrato v1
using UnityEngine;

namespace DaVinci.VFXFinal.Rendering
{
    /// <summary>
    /// Datos del outline para UNA cámara. Lo llena <c>OutlineRigView</c> con <see cref="Report"/> cada cuadro; lo lee
    /// <see cref="SilhouetteOutlineFeature"/> con <see cref="ActiveTargetsFor"/>. Sin reporte reciente la feature no
    /// encola ninguna pasada (costo cero en reposo). La feature no conoce vistas ni modelos.
    /// </summary>
    [RequireComponent(typeof(Camera)), DisallowMultipleComponent]
    public sealed class OutlineCameraSettings : MonoBehaviour
    {
        /// <summary>Objetivos reportados en el cuadro <see cref="LastReportFrame"/>. 0 = la feature no encola nada.</summary>
        [System.NonSerialized]
        public int ActiveTargets;

        /// <summary>Estilo del último reporte (lo último que llegó en el cuadro gana).</summary>
        [System.NonSerialized]
        public OutlineFrameData Data = OutlineFrameData.CreateDefault();

        public const int FirstRenderingLayerBit = 8;
        public const int CategoryCount = 6;

        private int _lastReportFrame;
        private bool _hasReport;

        /// <summary>Cuadro del último <see cref="Report"/>; <c>int.MinValue</c> si nunca se reportó.</summary>
        public int LastReportFrame => _hasReport ? _lastReportFrame : int.MinValue;

        /// <summary>
        /// Bit de Rendering Layer de la categoría (1..6 -> <c>1u &lt;&lt; (8 + categoría - 1)</c>, bits 8 a 13).
        /// Fuera de rango devuelve 0 (no enciende nada). Función pura.
        /// </summary>
        public static uint LayerMaskOf(int categoryIndex)
        {
            if (categoryIndex < 1 || categoryIndex > CategoryCount)
            {
                return 0u;
            }

            return 1u << (FirstRenderingLayerBit + categoryIndex - 1);
        }

        /// <summary>
        /// Bit 14: cuerpo que NO se tiñe (el soldado que maneja el jugador). P1 lo marca como "visible" en el stencil y el
        /// relleno de lo oculto no lo pinta aunque esté delante de un objetivo.
        /// </summary>
        public const uint ExcludedLayerMask = 1u << (FirstRenderingLayerBit + CategoryCount);

        /// <summary>Unión de los bits de las 6 categorías (bits 8 a 13 = <c>0x3F00</c>).</summary>
        public static uint AllCategoriesMask => ((1u << CategoryCount) - 1u) << FirstRenderingLayerBit;

        /// <summary>
        /// Reporta objetivos activos para el cuadro <paramref name="frame"/>. Varias vistas en el mismo cuadro SUMAN
        /// objetivos; el estilo es el del último reporte. Un reporte de otro cuadro reemplaza la cuenta.
        /// Valores negativos cuentan como 0.
        /// </summary>
        public void Report(int frame, int activeTargets, in OutlineFrameData data)
        {
            int count = activeTargets > 0 ? activeTargets : 0;
            if (_hasReport && frame == _lastReportFrame)
            {
                ActiveTargets += count;
            }
            else
            {
                ActiveTargets = count;
                _lastReportFrame = frame;
                _hasReport = true;
            }

            Data = data;
        }

        /// <summary>
        /// Cuadro de render con el que compara la feature (<c>Time.frameCount</c>). Las vistas de <c>View/Effects</c> no
        /// pueden leer <c>Time</c> (regla Views_UseContextClock) y el <c>IClock.Frame</c> del ámbito es otro contador:
        /// por eso reportan con este valor o con <see cref="ReportNow"/>.
        /// </summary>
        public static int CurrentFrame => Time.frameCount;

        /// <summary><see cref="Report"/> con el cuadro de render actual (<see cref="CurrentFrame"/>).</summary>
        public void ReportNow(int activeTargets, in OutlineFrameData data)
        {
            Report(CurrentFrame, activeTargets, in data);
        }

        /// <summary>
        /// Objetivos vigentes para <paramref name="frame"/>: los del último reporte si fue de ese cuadro o del anterior;
        /// si no, 0 (un rig que dejó de reportar apaga el outline sin tener que avisar).
        /// </summary>
        public int ActiveTargetsFor(int frame)
        {
            if (!_hasReport)
            {
                return 0;
            }

            if (frame == _lastReportFrame || frame - 1 == _lastReportFrame)
            {
                return ActiveTargets;
            }

            return 0;
        }

        /// <summary>Olvida el último reporte (la feature vuelve a costo cero).</summary>
        public void ClearReport()
        {
            _hasReport = false;
            ActiveTargets = 0;
        }

        private void OnDisable()
        {
            ClearReport();
        }
    }
}
