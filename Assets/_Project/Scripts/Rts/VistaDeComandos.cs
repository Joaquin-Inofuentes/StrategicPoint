using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace SP.Rts
{
    // Los botones de orden: icono grande, la tecla chica en una esquina, el precio abajo y el nombre solo al pasar el raton
    // (con el dedo no hay como pasar: va chiquito en el boton).
    public sealed class VistaDeComandos
    {
        const int Columnas = 5, Botones = 15;
        const float Lado = 72f, Paso = 76f;

        sealed class Boton
        {
            public GameObject Raiz;
            public Image Fondo;
            public IconoRts Icono, Candado;
            public Text Tecla, Precio, Nombre;
            public string Texto;
            public System.Action Accion;
        }

        readonly List<Boton> botones = new List<Boton>(Botones);
        readonly RectTransform pista;
        readonly Text textoDePista;
        static readonly Dictionary<Key, string> teclas = new Dictionary<Key, string>();
        int sobre = -1;

        public RectTransform Panel(int i) => i >= 0 && i < botones.Count ? (RectTransform)botones[i].Raiz.transform : null;
        public string TextoDePista => pista.gameObject.activeSelf ? textoDePista.text : "";

        public VistaDeComandos(Transform lienzo)
        {
            for (int i = 0; i < Botones; i++) botones.Add(Armar(lienzo, i));
            pista = PiezasDeHud.Panel(lienzo, "Pista", new Vector2(1f, 0f), new Vector2(-194f, 242f), new Vector2(380f, 28f), 0.95f);
            pista.GetComponent<Image>().raycastTarget = false;
            textoDePista = PiezasDeHud.Texto(pista, "", 15, TextAnchor.MiddleCenter);
            pista.gameObject.SetActive(false);
        }

        Boton Armar(Transform lienzo, int i)
        {
            var pos = new Vector2(-42f - (Columnas - 1 - i % Columnas) * Paso, 42f + (Botones / Columnas - 1 - i / Columnas) * Paso);
            var p = PiezasDeHud.Panel(lienzo, "Comando" + i, new Vector2(1f, 0f), pos, new Vector2(Lado, Lado), 0.95f);
            var b = new Boton { Raiz = p.gameObject, Fondo = p.GetComponent<Image>() };
            p.gameObject.AddComponent<Button>().onClick.AddListener(() => b.Accion?.Invoke());
            p.gameObject.AddComponent<AlPasar>().Cambio = si => sobre = si ? i : sobre == i ? -1 : sobre;
            b.Icono = IconoRts.Crear(p, 50f, new Vector2(0f, 4f));
            b.Candado = IconoRts.Crear(p, 24f, new Vector2(20f, 2f));
            b.Candado.Poner("candado");
            b.Tecla = PiezasDeHud.Texto(p, "", 11, TextAnchor.UpperLeft);
            b.Tecla.rectTransform.offsetMin = new Vector2(3f, 0f); b.Tecla.rectTransform.offsetMax = new Vector2(0f, -1f);
            b.Tecla.color = new Color(1f, 0.86f, 0.4f);
            b.Precio = PiezasDeHud.Texto(p, "", 11, TextAnchor.LowerCenter);
            b.Precio.rectTransform.offsetMin = new Vector2(0f, 1f);
            b.Nombre = PiezasDeHud.Texto(p, "", 9, TextAnchor.UpperRight);
            b.Nombre.rectTransform.offsetMax = new Vector2(-2f, -1f);
            return b;
        }

        public void Pintar(List<Comando> l)
        {
            bool tactil = SP.Player.PerfilesEnPantalla.EsTactil;
            for (int i = 0; i < botones.Count; i++)
            {
                var b = botones[i];
                bool hay = i < l.Count;
                if (b.Raiz.activeSelf != hay) b.Raiz.SetActive(hay);
                if (!hay) { b.Accion = null; b.Texto = null; continue; }
                var x = l[i];
                b.Accion = x.Accion;
                b.Icono.Poner(x.Icono);
                var tinte = x.Activo ? Color.white : new Color(0.45f, 0.45f, 0.5f, 0.8f);
                b.Icono.canvasRenderer.SetColor(tinte);
                b.Fondo.color = x.Activo ? new Color(0.16f, 0.28f, 0.4f, 0.96f) : new Color(0.12f, 0.13f, 0.16f, 0.92f);
                b.Candado.gameObject.SetActive(x.Bloqueado);
                string tecla = tactil || x.Tecla == Key.None ? "" : NombreDe(x.Tecla);
                if (b.Tecla.text != tecla) b.Tecla.text = tecla;
                if ((object)b.Texto == x.Texto) continue;
                b.Texto = x.Texto;
                b.Precio.text = Precio(x.Precio);
                b.Nombre.text = tactil ? Corto(x.Texto) : "";
            }
            var activo = sobre >= 0 && sobre < l.Count && !tactil;
            if (pista.gameObject.activeSelf != activo) pista.gameObject.SetActive(activo);
            if (!activo) return;
            string t = l[sobre].Texto.Replace("\n", "  ·  ");
            if (textoDePista.text != t) textoDePista.text = t;
        }

        static string NombreDe(Key k) => teclas.TryGetValue(k, out var t) ? t : teclas[k] = k.ToString();

        // Chatarra en dorado y combustible en verde: sin letras.
        static string Precio(Costo c)
        {
            if (c.Chatarra == 0 && c.Combustible == 0) return "";
            return c.Combustible > 0 ? "<color=#ffcc3d>" + c.Chatarra + "</color> <color=#61f27a>" + c.Combustible + "</color>" : "<color=#ffcc3d>" + c.Chatarra + "</color>";
        }

        static string Corto(string texto)
        {
            int n = texto.IndexOf('\n');
            if (n >= 0) texto = texto.Substring(0, n);
            return texto.Length > 12 ? texto.Substring(0, 12) : texto;
        }
    }
}
