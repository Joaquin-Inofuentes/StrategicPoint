using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using SP.Core;

namespace SP.Historia
{
    // Radio en plena mision: tarjeta chica con retrato, nombre y subtitulo. No frena ni tapa el juego.
    public sealed class RadioDeCampo : MonoBehaviour
    {
        public static readonly Vector2 Referencia = new Vector2(960f, 540f);
        public const float Ancho = 330f, Alto = 92f;

        readonly Queue<Linea> cola = new Queue<Linea>();
        RectTransform tarjeta;
        CanvasGroup grupo;
        RawImage retrato;
        Text nombre, texto;
        Image franja;
        AudioSource audioDeRadio;
        Linea actual;
        float reloj, duracion;
        bool hablando;

        public bool Ocupada => hablando || cola.Count > 0;
        public int Dichas { get; private set; }

        public static RadioDeCampo Crear()
        {
            var lienzo = UiDeHistoria.Lienzo("RadioDeCampo", 35, Referencia);
            lienzo.GetComponent<GraphicRaycaster>().enabled = false;
            var r = lienzo.gameObject.AddComponent<RadioDeCampo>();
            r.Armar();
            return r;
        }

        void Armar()
        {
            var fondo = UiDeHistoria.Caja(transform, "Tarjeta", new Color(0.03f, 0.05f, 0.07f, 0.86f));
            tarjeta = fondo.rectTransform;
            tarjeta.sizeDelta = new Vector2(Ancho, Alto);
            grupo = fondo.gameObject.AddComponent<CanvasGroup>();
            franja = UiDeHistoria.Caja(tarjeta, "Franja", Color.white);
            UiDeHistoria.Anclar(franja.rectTransform, 0f, 0f, 0.012f, 1f);
            retrato = UiDeHistoria.Figura(tarjeta, "Retrato", null);
            UiDeHistoria.Anclar(retrato.rectTransform, 0.035f, 0.07f, 0.225f, 0.93f);
            nombre = UiDeHistoria.Texto(tarjeta, "Nombre", "", 13, Color.white, TextAnchor.MiddleLeft, FontStyle.Bold);
            UiDeHistoria.Anclar(nombre.rectTransform, 0.255f, 0.74f, 0.98f, 0.96f);
            texto = UiDeHistoria.Texto(tarjeta, "Texto", "", 14, Color.white, TextAnchor.UpperLeft);
            UiDeHistoria.Anclar(texto.rectTransform, 0.255f, 0.05f, 0.98f, 0.73f);
            Colocar(false);
            grupo.alpha = 0f;
            if (Application.isPlaying) { audioDeRadio = gameObject.AddComponent<AudioSource>(); audioDeRadio.playOnAwake = false; audioDeRadio.spatialBlend = 0f; }
        }

        // Normalmente a la derecha, debajo del minimapa; en el tutorial ese lado lo ocupa la lista de pasos.
        public void Colocar(bool izquierda)
        {
            tarjeta.anchorMin = tarjeta.anchorMax = tarjeta.pivot = new Vector2(izquierda ? 0f : 1f, 1f);
            tarjeta.anchoredPosition = izquierda ? new Vector2(14f, -96f) : new Vector2(-14f, -202f);
        }

        public void Decir(Linea l) => cola.Enqueue(l);

        public void Callar() { SP.Sonido.VocesGrabadas.Callar(); cola.Clear(); hablando = false; grupo.alpha = 0f; }

        public void Tick(float dt)
        {
            if (!hablando)
            {
                if (cola.Count == 0) return;
                actual = cola.Dequeue();
                hablando = true; reloj = 0f; Dichas++;
                duracion = 3.5f + actual.Texto.Length * 0.06f;
                var p = GuionDeCampana.De(actual.Quien);
                nombre.text = "RADIO · " + p.Nombre; nombre.color = franja.color = Retratos.Acento(actual.Quien);
                if (audioDeRadio != null)
                {
                    audioDeRadio.PlayOneShot(SonidoDeRadio.Chasquido(), SonidoDeRadio.Volumen);
                    duracion = Mathf.Max(duracion, SP.Sonido.VocesGrabadas.Decir(actual.Texto, SP.Sonido.VocesGrabadas.Historia) + 0.6f);
                    SP.Sonido.SonidosDeHistoria.Radio(audioDeRadio, duracion);
                    GameLog.Line($"[Historia] radio {p.Nombre}: {actual.Texto}");
                }
            }
            reloj += dt;
            int letras = Mathf.Min(actual.Texto.Length, (int)(reloj * EscenaDeHistoria.LetrasPorSegundo));
            bool escribe = letras < actual.Texto.Length;
            texto.text = actual.Texto.Substring(0, letras) + (escribe ? "<color=#00000000>" + actual.Texto.Substring(letras) + "</color>" : "");
            retrato.texture = Retratos.De(actual.Quien, escribe && Mathf.Repeat(reloj, 0.24f) < 0.12f ? Gesto.Hablando : Gesto.Quieto);
            grupo.alpha = Mathf.Clamp01(Mathf.Min(reloj / 0.25f, (duracion - reloj) / 0.5f));
            if (reloj >= duracion) { hablando = false; grupo.alpha = 0f; }
        }

        // Para capturas: la linea entera y visible.
        public void Fijar(Linea l) { Callar(); Decir(l); Tick(0f); Tick(3f); grupo.alpha = 1f; }
    }
}
