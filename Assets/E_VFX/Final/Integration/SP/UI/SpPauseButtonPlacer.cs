// VFXFinal · WP-26 · contrato v2-SP
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace DaVinci.VFXFinal.Integration.SP.UI
{
    /// <summary>
    /// Ubica el botón "EFECTOS VFX" cada vez que la pausa se muestra: debajo del último elemento visible de la columna si
    /// entra en la pantalla y, si no, a la derecha del botón que se clonó (CONTROLES), en su misma fila. En la Operación el
    /// juego reacomoda la columna al abrir la pausa (GUARDAR, CARGAR y la nota de guardado; P10 del juego) después de
    /// activar el panel, y otra vez al guardar desde la pausa; con partida guardada la columna llega al borde inferior.
    /// Por eso la cuenta no se hace al clonar: se pide para la pasada de lienzos del cuadro al mostrarse la pausa y al tocar
    /// cualquier otro botón de la columna. Sin bucle (I-7): una cuenta por pedido. G3-05 (Integrador).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class SpPauseButtonPlacer : MonoBehaviour, ICanvasElement
    {
        /// <summary>Separación con lo de al lado y con el borde de la pantalla (unidades del lienzo de la pausa).</summary>
        public const float Gap = 6f;

        /// <summary>Ancho mínimo a la derecha de CONTROLES; con menos, se queda debajo aunque no entre entero.</summary>
        public const float MinSideWidth = 160f;

        private readonly Vector3[] _corners = new Vector3[4];
        private readonly List<Button> _watched = new List<Button>();
        private UnityAction _request;
        private float _width = -1f;

        /// <summary>El botón clonado (CONTROLES): fila y borde derecho para la ubicación al costado.</summary>
        public RectTransform Source { get; set; }

        public void Rebuild(CanvasUpdate executing)
        {
            if (executing == CanvasUpdate.PostLayout)
            {
                Place();
            }
        }

        public void LayoutComplete()
        {
        }

        public void GraphicUpdateComplete()
        {
        }

        public bool IsDestroyed()
        {
            return this == null;
        }

        /// <summary>Debajo del borde inferior más bajo de los hermanos visibles con gráfico o, si no entra, al costado de CONTROLES.</summary>
        public void Place()
        {
            var rect = transform as RectTransform;
            var panel = rect != null ? rect.parent as RectTransform : null;
            if (panel == null)
            {
                return;
            }

            if (_width < 0f)
            {
                _width = rect.rect.width;
            }

            float lowest = float.MaxValue;
            for (int i = 0; i < panel.childCount; i++)
            {
                var sibling = panel.GetChild(i) as RectTransform;
                if (sibling == null || sibling == rect || !sibling.gameObject.activeInHierarchy || sibling.GetComponent<Graphic>() == null)
                {
                    continue;
                }

                Bounds(panel, sibling, out float yMin, out _, out _);
                lowest = Mathf.Min(lowest, yMin);
            }

            if (lowest == float.MaxValue)
            {
                return;
            }

            Rect screen = ScreenIn(panel);
            float height = rect.rect.height;
            float bottomBelow = lowest - Gap - height;
            Vector3 local = rect.localPosition;
            if (bottomBelow >= screen.yMin + Gap || Source == null || !Source.gameObject.activeInHierarchy)
            {
                rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, _width);
                rect.localPosition = new Vector3(Source != null ? Source.localPosition.x : local.x, bottomBelow + height * rect.pivot.y, local.z);
                return;
            }

            Bounds(panel, Source, out float sourceBottom, out float sourceTop, out float sourceRight);
            float width = Mathf.Min(_width, screen.xMax - Gap - (sourceRight + Gap * 2f));
            if (width < MinSideWidth)
            {
                rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, _width);
                rect.localPosition = new Vector3(local.x, bottomBelow + height * rect.pivot.y, local.z);
                return;
            }

            rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
            float left = sourceRight + Gap * 2f;
            float middle = (sourceBottom + sourceTop) * 0.5f;
            rect.localPosition = new Vector3(left + width * rect.pivot.x, middle + height * (rect.pivot.y - 0.5f), local.z);
        }

        /// <summary>Lo que se ve del lienzo raíz, en coordenadas del panel de la pausa.</summary>
        private Rect ScreenIn(RectTransform panel)
        {
            Canvas canvas = panel.GetComponentInParent<Canvas>();
            var root = canvas != null ? canvas.rootCanvas.transform as RectTransform : null;
            if (root == null)
            {
                return panel.rect;
            }

            root.GetWorldCorners(_corners);
            Vector3 a = panel.InverseTransformPoint(_corners[0]);
            Vector3 b = panel.InverseTransformPoint(_corners[2]);
            return Rect.MinMaxRect(Mathf.Min(a.x, b.x), Mathf.Min(a.y, b.y), Mathf.Max(a.x, b.x), Mathf.Max(a.y, b.y));
        }

        private void Bounds(RectTransform panel, RectTransform target, out float yMin, out float yMax, out float xMax)
        {
            target.GetWorldCorners(_corners);
            yMin = float.MaxValue;
            yMax = float.MinValue;
            xMax = float.MinValue;
            for (int c = 0; c < 4; c++)
            {
                Vector3 p = panel.InverseTransformPoint(_corners[c]);
                yMin = Mathf.Min(yMin, p.y);
                yMax = Mathf.Max(yMax, p.y);
                xMax = Mathf.Max(xMax, p.x);
            }
        }

        private void OnEnable()
        {
            _request = Request;
            Transform panel = transform.parent;
            if (panel != null)
            {
                for (int i = 0; i < panel.childCount; i++)
                {
                    Button button = panel.GetChild(i).GetComponent<Button>();
                    if (button != null && button.transform != transform)
                    {
                        button.onClick.AddListener(_request);
                        _watched.Add(button);
                    }
                }
            }

            Request();
        }

        private void OnDisable()
        {
            for (int i = 0; i < _watched.Count; i++)
            {
                if (_watched[i] != null)
                {
                    _watched[i].onClick.RemoveListener(_request);
                }
            }

            _watched.Clear();
            CanvasUpdateRegistry.UnRegisterCanvasElementForRebuild(this);
        }

        private void Request()
        {
            CanvasUpdateRegistry.RegisterCanvasElementForLayoutRebuild(this);
        }
    }
}
