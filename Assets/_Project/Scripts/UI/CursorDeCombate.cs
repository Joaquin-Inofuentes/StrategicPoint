using SP.Mensajeria;
using UnityEngine;
using UnityEngine.UI;
using SP.Presentation;

namespace SP.UI
{
    // El cursor del modo clasico (el anillo de AimUI y las marcas de MarcaDeImpacto) para los modos que no usan PlayerInputDriver:
    // secuencias de vehiculo y zombis en cooperativo. Cuelga del lienzo del HUD del modo y muestra: sobre que se apunta, impacto y
    // destruccion, municion restante o sobrecalentamiento.
    public sealed class CursorDeCombate : MonoBehaviour
    {
        const float Lado = 14f, Arco = 40f;
        static readonly Color SobreEnemigo = new Color(1f, 0.45f, 0.4f);
        static readonly Color Impactado = new Color(0.95f, 0.2f, 0.15f);
        static readonly Color Caliente = new Color(0.95f, 0.6f, 0.2f), Recalentado = new Color(1f, 0.2f, 0.12f);

        Image anillo;
        CirculoDeProgreso arco;
        Text texto;
        Color tinte = Color.white;
        float destello, duracion, pico = 1f;
        int balasVistas = int.MinValue, reservaVista = int.MinValue;

        public int Impactos { get; private set; }
        public int Destrucciones { get; private set; }
        public string Texto => texto.text;
        public float ProgresoDelArco => arco.gameObject.activeSelf ? arco.Relleno.fillAmount : 0f;
        public Image Anillo => anillo;

        public static CursorDeCombate Crear(Transform lienzo)
        {
            var raiz = new GameObject("CursorDeCombate", typeof(RectTransform)).GetComponent<RectTransform>();
            raiz.SetParent(lienzo, false);
            raiz.anchorMin = raiz.anchorMax = new Vector2(0.5f, 0.5f);
            raiz.sizeDelta = Vector2.zero;
            var c = raiz.gameObject.AddComponent<CursorDeCombate>();
            c.arco = CirculoDeProgreso.Construir(raiz, Arco, new Color(0f, 0f, 0f, 0.35f), Caliente);
            foreach (var i in c.arco.GetComponentsInChildren<Image>(true)) i.raycastTarget = false;
            c.arco.SetVisible(false);
            c.anillo = new GameObject("Anillo", typeof(RectTransform), typeof(Image), typeof(Outline)).GetComponent<Image>();
            c.anillo.transform.SetParent(raiz, false);
            c.anillo.sprite = AimUI.AnilloDeMira(); c.anillo.raycastTarget = false;
            c.anillo.rectTransform.sizeDelta = Vector2.one * Lado;
            var borde = c.anillo.GetComponent<Outline>();
            borde.effectColor = new Color(0f, 0f, 0f, 0.7f); borde.effectDistance = new Vector2(1.2f, -1.2f);
            c.texto = new GameObject("Municion", typeof(RectTransform), typeof(Text), typeof(Shadow)).GetComponent<Text>();
            c.texto.transform.SetParent(raiz, false);
            c.texto.font = FuentesBelicas.Para(0); c.texto.fontSize = 15; c.texto.alignment = TextAnchor.MiddleCenter; c.texto.raycastTarget = false;
            c.texto.horizontalOverflow = HorizontalWrapMode.Overflow; c.texto.verticalOverflow = VerticalWrapMode.Overflow;
            c.texto.rectTransform.anchoredPosition = new Vector2(0f, -36f);
            c.texto.rectTransform.sizeDelta = new Vector2(220f, 20f);
            c.texto.text = "";
            MarcaDeImpacto.Asegurar();
            return c;
        }

        public void Apuntando(bool sobreEnemigo) => tinte = sobreEnemigo ? SobreEnemigo : Color.white;

        // Un tiro propio dio en algo: las mismas rayas (y el mismo estallido de la baja) que en el modo clasico.
        public void Impacto(bool destruido)
        {
            Impactos++;
            if (destruido) Destrucciones++;
            destello = duracion = destruido ? 0.4f : 0.22f;
            pico = destruido ? 3.6f : 2.4f;
            var m = MarcaDeImpacto.Asegurar();
            if (m != null) m.Mostrar(destruido);
            if (destruido && Application.isPlaying) Suena.Ui(SfxKind.Swap, 0.6f, 0.95f);
        }

        // Arma que recalienta: el arco se llena alrededor de la mira.
        public void Calor(float k, bool recalentada)
        {
            arco.SetVisible(k > 0.02f);
            arco.SetProgreso(k);
            arco.Relleno.color = recalentada ? Recalentado : Caliente;
            string t = recalentada ? "RECALENTADA" : "";
            if (texto.text != t) texto.text = t;
            texto.color = Recalentado;
        }

        // Arma con cargador: balas / reserva bajo la mira; recargando, el arco avanza (recarga01 de 0 a 1; negativo: no recarga).
        public void Municion(int balas, int reserva, float recarga01)
        {
            bool recarga = recarga01 >= 0f;
            arco.SetVisible(recarga);
            if (recarga) { arco.SetProgreso(recarga01); arco.Relleno.color = Caliente; }
            if (balas != balasVistas || reserva != reservaVista)
            {
                balasVistas = balas; reservaVista = reserva;
                texto.text = balas + " / " + reserva;
            }
            texto.color = balas == 0 ? Recalentado : balas <= 6 ? Caliente : Color.white;
        }

        public void Avanzar(float dt)
        {
            destello = Mathf.Max(0f, destello - dt);
            float k = duracion > 0f ? destello / duracion : 0f;
            anillo.rectTransform.sizeDelta = Vector2.one * (Lado * Mathf.Lerp(1f, pico, k));
            anillo.color = Color.Lerp(tinte, destello > 0f ? Impactado : tinte, k);
        }

        void Update() => Avanzar(Time.unscaledDeltaTime);
    }
}
