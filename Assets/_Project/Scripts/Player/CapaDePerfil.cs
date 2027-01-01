using UnityEngine;
using UnityEngine.UI;

namespace SP.Player
{
    // Dibuja los botones de un perfil dentro del lienzo de MandoTactilVista (es parte del mismo mando, no otro).
    public sealed class CapaDePerfil
    {
        readonly RectTransform raiz;
        Image[] fondos = new Image[0];
        PerfilTactil armado;
        public readonly MandoDePerfil Mando = new MandoDePerfil();
        static readonly Color Fondo = new Color(0.06f, 0.08f, 0.10f, 0.50f), Apretado = new Color(1f, 0.82f, 0.22f, 0.65f);

        public CapaDePerfil(Transform lienzo, string nombre)
        {
            raiz = (RectTransform)new GameObject(nombre, typeof(RectTransform)).transform;
            raiz.SetParent(lienzo, false);
            raiz.anchorMin = Vector2.zero; raiz.anchorMax = Vector2.one; raiz.offsetMin = raiz.offsetMax = Vector2.zero;
        }

        // Corre todos los botones hacia abajo (para un segundo perfil que no pise al primero).
        public void Bajar(float cuanto)
        {
            for (int i = 0; i < fondos.Length; i++) fondos[i].rectTransform.anchoredPosition = Mando.Centro[i] -= new Vector2(0f, cuanto);
        }

        public void Acomodar(PerfilTactil p, DisposicionTactil d)
        {
            Mando.Acomodar(p, d);
            if (armado != p) Armar(p);
            for (int i = 0; i < fondos.Length; i++)
            {
                var rt = fondos[i].rectTransform;
                rt.anchoredPosition = Mando.Centro[i]; rt.sizeDelta = Vector2.one * (2f * Mando.Radio[i]);
                var tx = fondos[i].GetComponentInChildren<Text>();
                tx.fontSize = Mathf.Max(9, Mathf.RoundToInt(Mando.Radio[i] * (tx.text.Length > 8 ? 0.28f : 0.36f)));
            }
        }

        void Armar(PerfilTactil p)
        {
            armado = p;
            for (int i = raiz.childCount - 1; i >= 0; i--)
            {
                var v = raiz.GetChild(i).gameObject;
                v.SetActive(false);
                if (Application.isPlaying) Object.Destroy(v); else Object.DestroyImmediate(v);
            }
            fondos = new Image[p.Botones.Length];
            for (int i = 0; i < fondos.Length; i++)
            {
                var go = new GameObject("Perfil " + p.Botones[i].Rotulo, typeof(RectTransform), typeof(Image));
                go.transform.SetParent(raiz, false);
                var img = go.GetComponent<Image>();
                img.sprite = IconosTactiles.Disco(); img.color = Fondo; img.raycastTarget = false;
                var rt = img.rectTransform;
                rt.anchorMin = rt.anchorMax = Vector2.zero; rt.pivot = new Vector2(0.5f, 0.5f);
                var t = new GameObject("Rotulo", typeof(RectTransform), typeof(Text)).GetComponent<Text>();
                t.transform.SetParent(go.transform, false);
                var tr = t.rectTransform; tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = tr.offsetMax = Vector2.zero;
                t.font = SP.Presentation.FuentesBelicas.Para(12); t.text = p.Botones[i].Rotulo; t.alignment = TextAnchor.MiddleCenter;
                t.color = Color.white; t.raycastTarget = false;
                t.horizontalOverflow = HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow;
                fondos[i] = img;
            }
        }

        public void Mostrar(bool si) { if (raiz.gameObject.activeSelf != si) raiz.gameObject.SetActive(si); if (!si) Mando.Soltar(); }

        public void Pintar()
        {
            for (int i = 0; i < fondos.Length && i < Mando.Apretado.Length; i++) fondos[i].color = Mando.Apretado[i] ? Apretado : Fondo;
        }
    }
}
