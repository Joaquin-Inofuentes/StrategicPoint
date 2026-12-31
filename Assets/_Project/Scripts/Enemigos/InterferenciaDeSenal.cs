using UnityEngine;
using UnityEngine.UI;
using SP.CameraSystem;
using SP.Player;
using SP.UI;

namespace SP.Enemigos
{
    // Interferencia del Oficial Inhibidor sobre lo que ve el jugador: estatica en el minimapa y, en la vista tactica, en toda la pantalla.
    // El pixelado (CU-07) lo publica InterferenciaDelOficial desde el puente VFX.
    public sealed class InterferenciaDeSenal : MonoBehaviour
    {
        static InterferenciaDeSenal instancia;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => instancia = null;

        // 0..1 en el punto que mira el jugador (el foco en vista tactica, su soldado si no).
        public static float DelJugador()
        {
            var rig = CameraRig.Instance;
            if (rig != null && rig.Mode == ControlMode.Rts) return EnemigoOficial.InterferenciaEn(rig.RtsFoco);
            var d = PlayerInputDriver.Activo;
            var yo = d != null && d.Brain != null ? d.Brain.Current : null;
            return yo != null ? EnemigoOficial.InterferenciaEn(yo.transform.position) : 0f;
        }

        public static void Asegurar()
        {
            if (instancia == null && Application.isPlaying) instancia = new GameObject("SP_InterferenciaDeSenal").AddComponent<InterferenciaDeSenal>();
        }

        Texture2D ruido;
        GUIStyle letrero;
        RawImage sobreElMinimapa;
        float fuerza;

        void Awake()
        {
            var azar = new System.Random(7);
            ruido = new Texture2D(64, 64, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Point };
            var p = new Color32[64 * 64];
            for (int y = 0; y < 64; y++)
                for (int x = 0; x < 64; x++)
                {
                    byte v = (byte)azar.Next(40, 255);
                    p[y * 64 + x] = new Color32((byte)(v * 3 / 4), (byte)(v / 3), v, (byte)(y % 7 == 0 ? 255 : azar.Next(0, 200)));
                }
            ruido.SetPixels32(p); ruido.Apply();
        }

        Rect Corrimiento(float escala) => new Rect(Random.value, Random.value, escala, escala);

        void Update()
        {
            fuerza = Mathf.MoveTowards(fuerza, DelJugador(), 2f * Time.unscaledDeltaTime);
            var mapa = MinimapFollow.Activo;
            var marco = mapa != null ? mapa.MinimapRect : null;
            if (sobreElMinimapa == null && marco != null && fuerza > 0f)
            {
                var go = new GameObject("Interferencia", typeof(RectTransform), typeof(RawImage));
                var rt = (RectTransform)go.transform;
                rt.SetParent(marco, false);
                rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
                sobreElMinimapa = go.GetComponent<RawImage>();
                sobreElMinimapa.texture = ruido; sobreElMinimapa.raycastTarget = false;
                // Sin rotulo la estatica violeta parecia un material roto (se reporto como tal al ver los videos).
                var letra = new GameObject("Rotulo", typeof(RectTransform), typeof(Text), typeof(Outline)).GetComponent<Text>();
                letra.transform.SetParent(rt, false);
                letra.rectTransform.anchorMin = new Vector2(0f, 0f); letra.rectTransform.anchorMax = new Vector2(1f, 0f);
                letra.rectTransform.pivot = new Vector2(0.5f, 0f); letra.rectTransform.sizeDelta = new Vector2(0f, 24f);
                letra.font = SP.Presentation.FuentesBelicas.Para(0); letra.fontSize = 13; letra.alignment = TextAnchor.MiddleCenter;
                letra.color = Color.white; letra.text = "SEÑAL INTERFERIDA"; letra.raycastTarget = false;
                letra.GetComponent<Outline>().effectColor = Color.black;
            }
            if (sobreElMinimapa == null) return;
            sobreElMinimapa.enabled = fuerza > 0f;
            if (fuerza <= 0f) return;
            sobreElMinimapa.uvRect = Corrimiento(2f);
            sobreElMinimapa.color = new Color(1f, 1f, 1f, Mathf.Lerp(0.3f, 0.9f, fuerza));
        }

        void OnGUI()
        {
            var rig = CameraRig.Instance;
            if (SP.Presentation.Pausa.Abierta || fuerza <= 0f || Event.current.type != EventType.Repaint || rig == null || rig.Mode != ControlMode.Rts) return;
            var previo = GUI.color;
            GUI.color = new Color(1f, 1f, 1f, 0.22f * fuerza);
            GUI.DrawTextureWithTexCoords(new Rect(0f, 0f, Screen.width, Screen.height), ruido, Corrimiento(6f));
            GUI.color = new Color(0.8f, 0.5f, 1f, 0.9f);
            if (letrero == null) letrero = new GUIStyle(GUI.skin.label) { font = SP.Presentation.FuentesBelicas.Para(0), fontSize = 18, alignment = TextAnchor.MiddleCenter };
            GUI.Label(new Rect(Screen.width * 0.5f - 140f, 68f, 280f, 30f), "SEÑAL INTERFERIDA", letrero);
            GUI.color = previo;
        }

        void OnDestroy()
        {
            if (ruido != null) Destroy(ruido);
            if (sobreElMinimapa != null) Destroy(sobreElMinimapa.gameObject);
        }
    }
}
