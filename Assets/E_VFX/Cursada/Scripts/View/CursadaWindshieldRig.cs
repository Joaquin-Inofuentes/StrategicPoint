// VFXFinal · WP-28 · efectos de cursada (U-03) · transparente: parabrisas con lluvia y polvo, y limpiaparabrisas (Cristal)
using UnityEngine;

namespace DaVinci.VFXFinal.Cursada.View
{
    /// <summary>
    /// Parabrisas: un cuadro con el material de la cursada (copia) cuya textura de despeje es una textura propia que
    /// dibuja una cámara auxiliar que sólo ve el brazo del limpiaparabrisas (<see cref="WiperPendulum"/>).
    /// </summary>
    public sealed class CursadaWindshieldRig : MonoBehaviour
    {
        public const string ClearTextureProperty = "_Texture2D";

        private RenderTexture _clear;
        private Material _glass;
        private Material _blade;
        private Material _bladeVisible;
        private Material _wiped;
        private Camera _main;
        private int _mainMask;

        public static CursadaWindshieldRig Create(Camera main, Material glass, Material wiperMask, Vector3 position, Quaternion rotation, int layer, float scale = 1f)
        {
            var go = new GameObject("VFXF_Cursada_Parabrisas");
            go.transform.SetPositionAndRotation(position, rotation);
            go.transform.localScale = Vector3.one * scale;
            var rig = go.AddComponent<CursadaWindshieldRig>();
            rig._main = main;
            rig._mainMask = CursadaLayers.Hide(main, layer);
            rig.Setup(glass, wiperMask, layer, scale);
            return rig;
        }

        private void Setup(Material glass, Material wiperMask, int layer, float scale)
        {
            _clear = new RenderTexture(512, 512, 16, RenderTextureFormat.ARGB32) { name = "VFXF_Cursada_ParabrisasRT" };

            var pane = GameObject.CreatePrimitive(PrimitiveType.Quad);
            pane.name = "VFXF_Cursada_Vidrio";
            RemoveCollider(pane);
            pane.transform.SetParent(transform, false);
            pane.transform.localScale = new Vector3(2.4f, 1.4f, 1f);
            if (glass != null)
            {
                _glass = new Material(glass) { name = "VFXF_Cursada_ParabrisasMat" };
                if (_glass.HasProperty(ClearTextureProperty))
                {
                    _glass.SetTexture(ClearTextureProperty, _clear);
                }

                if (_glass.HasProperty("_Color"))
                {
                    _glass.SetColor("_Color", new Color(0.42f, 0.36f, 0.27f, 0f));   // polvo, no escarcha
                }

                pane.GetComponent<MeshRenderer>().sharedMaterial = _glass;
            }

            // Brazo del limpiaparabrisas: sólo lo ve la cámara auxiliar (capa propia); la cámara del juego la excluye de su máscara mientras vive el rig.
            var pivot = new GameObject("VFXF_Cursada_LimpiaPivote");
            pivot.layer = layer;
            pivot.transform.SetParent(transform, false);
            pivot.transform.localPosition = new Vector3(0f, -0.6f, 0.05f);
            var pendulum = pivot.AddComponent<WiperPendulum>();
            pendulum.maxAngle = 55f;
            pendulum.useSmoothing = false;   // barrido parejo, extremo a extremo
            pendulum.sweepSpeed = 85f;
            pendulum.doPauseCenter = false;
            pendulum.doPauseEnds = true;
            pendulum.pauseAtEnd = 0.35f;
            var arm = GameObject.CreatePrimitive(PrimitiveType.Cube);
            arm.name = "VFXF_Cursada_LimpiaBrazo";
            RemoveCollider(arm);
            arm.layer = layer;
            arm.transform.SetParent(pivot.transform, false);
            arm.transform.localPosition = new Vector3(0f, 0.6f, 0f);
            arm.transform.localScale = new Vector3(0.12f, 1.3f, 0.02f);
            if (wiperMask != null)
            {
                _blade = new Material(wiperMask) { name = "VFXF_Cursada_LimpiaMascara" };
                // Gris medio: en la máscara el vidrio usa el canal rojo como opacidad, así la pasada se ve y despeja.
                Tint(_blade, new Color(0.22f, 0.24f, 0.28f, 1f));
                arm.GetComponent<MeshRenderer>().sharedMaterial = _blade;
            }

            // Lo barrido: la suciedad vuelve de a poco, de afuera hacia adentro, hasta la próxima pasada.
            var trail = new GameObject("VFXF_Cursada_LimpiaBarrido");
            trail.layer = layer;
            trail.transform.SetParent(transform, false);
            trail.transform.localPosition = new Vector3(0f, -0.6f, 0.08f);
            if (wiperMask != null)
            {
                _wiped = new Material(wiperMask) { name = "VFXF_Cursada_LimpiaBarridoMat" };
                Tint(_wiped, new Color(0f, 0f, 0f, 1f));
                trail.AddComponent<WiperTrail>().Configure(pivot.transform, _wiped, 1.25f);
            }

            // Escobilla visible para el jugador (la de la máscara sólo la ve la cámara auxiliar), por delante del vidrio.
            var blade = GameObject.CreatePrimitive(PrimitiveType.Cube);
            blade.name = "VFXF_Cursada_Escobilla";
            RemoveCollider(blade);
            blade.transform.SetParent(pivot.transform, false);
            blade.transform.localPosition = new Vector3(0f, 0.6f, -0.11f);
            blade.transform.localScale = new Vector3(0.05f, 1.2f, 0.03f);
            if (wiperMask != null)
            {
                _bladeVisible = new Material(wiperMask) { name = "VFXF_Cursada_LimpiaEscobilla" };
                Tint(_bladeVisible, new Color(0.02f, 0.02f, 0.025f, 1f));
                blade.GetComponent<MeshRenderer>().sharedMaterial = _bladeVisible;
            }

            // Marco del parabrisas: se lee como vidrio aun con el agua despejada.
            Frame(new Vector3(0f, 0.74f, 0f), new Vector3(2.56f, 0.08f, 0.08f));
            Frame(new Vector3(0f, -0.74f, 0f), new Vector3(2.56f, 0.08f, 0.08f));
            Frame(new Vector3(-1.24f, 0f, 0f), new Vector3(0.08f, 1.4f, 0.08f));
            Frame(new Vector3(1.24f, 0f, 0f), new Vector3(0.08f, 1.4f, 0.08f));

            var camObject = new GameObject("VFXF_Cursada_LimpiaCam");
            camObject.transform.SetParent(transform, false);
            camObject.transform.localPosition = new Vector3(0f, 0f, -3f);
            Camera cam = camObject.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 0.7f * scale;
            cam.aspect = 2.4f / 1.4f;
            cam.cullingMask = 1 << layer;
            cam.farClipPlane = 6f * Mathf.Max(1f, scale);
            cam.depth = _main != null ? _main.depth - 10f : -10f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0f, 0f, 0f, 0f);
            cam.allowHDR = false;
            cam.allowMSAA = false;
            cam.targetTexture = _clear;
        }

        // URP conserva "_Color" (blanco por defecto) en materiales que dibujan con "_BaseColor": se escriben los dos.
        private static void Tint(Material material, Color color)
        {
            material.SetColor("_BaseColor", color);
            material.SetColor("_Color", color);
        }

        private void Frame(Vector3 localPosition, Vector3 size)
        {
            var bar = GameObject.CreatePrimitive(PrimitiveType.Cube);
            bar.name = "VFXF_Cursada_Marco";
            RemoveCollider(bar);
            bar.transform.SetParent(transform, false);
            bar.transform.localPosition = localPosition;
            bar.transform.localScale = size;
            if (_bladeVisible != null)
            {
                bar.GetComponent<MeshRenderer>().sharedMaterial = _bladeVisible;
            }
        }

        private static void RemoveCollider(GameObject go)
        {
            Collider c = go.GetComponent<Collider>();
            if (c != null)
            {
                if (Application.isPlaying)
                {
                    Destroy(c);
                }
                else
                {
                    DestroyImmediate(c);
                }
            }
        }

        private void OnDestroy()
        {
            CursadaLayers.Restore(_main, _mainMask);
            if (_clear != null)
            {
                _clear.Release();
                Destroy(_clear);
            }

            if (_glass != null)
            {
                Destroy(_glass);
            }

            if (_blade != null)
            {
                Destroy(_blade);
            }

            if (_wiped != null)
            {
                Destroy(_wiped);
            }

            if (_bladeVisible != null)
            {
                Destroy(_bladeVisible);
            }
        }
    }
}
