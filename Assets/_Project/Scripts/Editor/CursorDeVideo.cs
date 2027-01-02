using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UI;

namespace SP.EditorTools
{
    // Raton y teclado simulados para el video: manda estados al Input System y dibuja el cursor, con un destello y un
    // letrero distinto para el clic izquierdo y el derecho. El lienzo lo recoge solo GrabadorDeJuego.
    public sealed class CursorDeVideo
    {
        const int CuadrosDeDestello = 20;
        static readonly Color Izquierdo = new Color(1f, 0.82f, 0.15f), Derecho = new Color(0.2f, 0.85f, 1f);

        readonly Mouse raton;
        readonly Keyboard teclado;
        readonly GameObject lienzo;
        readonly RawImage flecha, destello;
        readonly Text letrero;
        readonly List<MouseState> pendientes = new List<MouseState>();
        int boton = -1, desde = -1000;
        public Vector2 Posicion { get; private set; }

        public CursorDeVideo()
        {
            teclado = InputSystem.AddDevice<Keyboard>("TecladoDeVideo");
            raton = InputSystem.AddDevice<Mouse>("RatonDeVideo");
            raton.MakeCurrent(); teclado.MakeCurrent();
            InputSystem.onBeforeUpdate += Enviar;
            lienzo = new GameObject("CursorDeVideo", typeof(Canvas));
            var c = lienzo.GetComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = 32700;
            destello = Imagen("destello", Anillo(), new Vector2(0.5f, 0.5f), new Vector2(90f, 90f));
            flecha = Imagen("flecha", Flecha(), new Vector2(0f, 1f), new Vector2(34f, 48f));
            letrero = new GameObject("letrero", typeof(Text), typeof(Outline)).GetComponent<Text>();
            letrero.transform.SetParent(lienzo.transform, false);
            letrero.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            letrero.fontSize = 24; letrero.fontStyle = FontStyle.Bold; letrero.alignment = TextAnchor.MiddleLeft;
            letrero.raycastTarget = false;
            letrero.GetComponent<Outline>().effectColor = Color.black;
            var r = letrero.rectTransform; r.anchorMin = r.anchorMax = Vector2.zero; r.pivot = new Vector2(0f, 1f); r.sizeDelta = new Vector2(260f, 32f);
            Posicion = new Vector2(Screen.width * 0.6f, Screen.height * 0.35f);
            Dibujar();
        }

        RawImage Imagen(string nombre, Texture2D t, Vector2 pivote, Vector2 tam)
        {
            var i = new GameObject(nombre, typeof(RawImage)).GetComponent<RawImage>();
            i.transform.SetParent(lienzo.transform, false);
            i.texture = t; i.raycastTarget = false;
            var r = i.rectTransform; r.anchorMin = r.anchorMax = Vector2.zero; r.pivot = pivote; r.sizeDelta = tam;
            return i;
        }

        // Se llama cada cuadro: 'b' es el boton apretado (-1 ninguno).
        public void Poner(Vector2 p, int b = -1)
        {
            var s = new MouseState { position = p, delta = p - Posicion };
            if (b >= 0) s = s.WithButton((MouseButton)b);
            if (b >= 0 && b != boton) { desde = Time.frameCount; destello.color = b == 0 ? Izquierdo : Derecho; letrero.text = b == 0 ? "CLIC IZQUIERDO" : "CLIC DERECHO"; }
            boton = b; Posicion = p;
            pendientes.Add(s);
        }

        void Enviar()
        {
            if (InputState.currentUpdateType != InputUpdateType.Dynamic || pendientes.Count == 0) return;
            raton.MakeCurrent(); teclado.MakeCurrent();
            foreach (var s in pendientes) InputSystem.QueueStateEvent(raton, s);
            pendientes.Clear();
        }

        public void Dibujar()
        {
            var p = new Vector2(Posicion.x * GrabadorDeJuego.Ancho / Screen.width, Posicion.y * GrabadorDeJuego.Alto / Screen.height);
            flecha.rectTransform.anchoredPosition = p;
            int t = Time.frameCount - desde;
            bool ver = boton >= 0 || t < CuadrosDeDestello;
            destello.enabled = letrero.enabled = ver;
            if (!ver) return;
            destello.rectTransform.anchoredPosition = p;
            destello.rectTransform.localScale = Vector3.one * (0.5f + Mathf.Clamp01(t / (float)CuadrosDeDestello));
            letrero.color = destello.color;
            letrero.rectTransform.anchoredPosition = p + new Vector2(34f, -30f);
        }

        public void Quitar()
        {
            InputSystem.onBeforeUpdate -= Enviar;
            InputSystem.RemoveDevice(raton); InputSystem.RemoveDevice(teclado);
            if (lienzo != null) Object.Destroy(lienzo);
        }

        static Texture2D Anillo()
        {
            var t = new Texture2D(64, 64, TextureFormat.RGBA32, false);
            for (int y = 0; y < 64; y++)
                for (int x = 0; x < 64; x++)
                {
                    float r = new Vector2(x - 31.5f, y - 31.5f).magnitude;
                    t.SetPixel(x, y, new Color(1f, 1f, 1f, r > 31f ? 0f : r > 24f ? 0.95f : 0.25f));
                }
            t.Apply();
            return t;
        }

        // Punta de flecha blanca con borde negro, con el vertice arriba a la izquierda.
        static Texture2D Flecha()
        {
            var forma = new[] { new Vector2(1, 47), new Vector2(1, 10), new Vector2(10, 18), new Vector2(17, 2), new Vector2(24, 5), new Vector2(18, 20), new Vector2(31, 20) };
            bool Dentro(float x, float y)
            {
                bool si = false;
                for (int i = 0, j = forma.Length - 1; i < forma.Length; j = i++)
                    if (forma[i].y > y != forma[j].y > y && x < (forma[j].x - forma[i].x) * (y - forma[i].y) / (forma[j].y - forma[i].y) + forma[i].x) si = !si;
                return si;
            }
            var t = new Texture2D(34, 48, TextureFormat.RGBA32, false);
            for (int y = 0; y < 48; y++)
                for (int x = 0; x < 34; x++)
                {
                    bool d = Dentro(x, y), borde = !d || !Dentro(x - 2, y) || !Dentro(x + 2, y) || !Dentro(x, y - 2) || !Dentro(x, y + 2);
                    t.SetPixel(x, y, !d ? Color.clear : borde ? Color.black : Color.white);
                }
            t.Apply();
            return t;
        }
    }
}
