using UnityEngine;
using UnityEngine.UI;
using SP.UI.Inicio;

namespace SP.Rts
{
    // El dibujo grande de cada paso, con el mismo lapiz de las laminas del menu: raton o dedo segun con que se juega.
    public sealed class IconoDeTutorialRts : MaskableGraphic
    {
        static readonly Color Azul = new Color(0.30f, 0.62f, 0.98f), Rojo = new Color(0.94f, 0.28f, 0.22f), Verde = new Color(0.35f, 0.95f, 0.45f);
        static readonly Color Blanco = new Color(0.96f, 0.97f, 1f), Gris = new Color(0.40f, 0.45f, 0.54f), Oro = new Color(1f, 0.80f, 0.24f);

        PasoDeTutorialRts paso;
        bool tactil;

        public void Poner(PasoDeTutorialRts nuevo, bool conDedo) { paso = nuevo; tactil = conDedo; SetVerticesDirty(); }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            var l = new Lapiz(vh, rectTransform.rect, tactil);
            switch (paso)
            {
                case PasoDeTutorialRts.Seleccionar:
                    for (int i = 0; i < 3; i++) Soldado(l, 18f + i * 17f, 18f, Azul);
                    Recuadro(l, 6f, 10f, 62f, 52f);
                    if (tactil) Dedo(l, 66f, 18f); else Raton(l, 82f, 28f, false);
                    break;
                case PasoDeTutorialRts.Mover:
                    Soldado(l, 14f, 18f, Azul);
                    l.Flecha(24f, 30f, 45f, 24f, 4f, Blanco);
                    l.Elipse(58f, 18f, 13f, 7f, new Color(Verde.r, Verde.g, Verde.b, 0.35f));
                    l.Arco(58f, 18f, 10f, 2.5f, 0f, 360f, Verde);
                    if (tactil) Dedo(l, 60f, 20f); else Raton(l, 85f, 30f, true);
                    break;
                case PasoDeTutorialRts.Atacar:
                    Soldado(l, 12f, 18f, Azul);
                    l.Flecha(22f, 28f, 38f, 28f, 4f, Oro);
                    Soldado(l, 56f, 18f, Rojo);
                    l.Anillo(56f, 30f, 17f, 2.5f, Rojo);
                    l.Linea(56f, 52f, 56f, 43f, 2.5f, Rojo); l.Linea(56f, 8f, 56f, 17f, 2.5f, Rojo);
                    l.Linea(34f, 30f, 43f, 30f, 2.5f, Rojo); l.Linea(69f, 30f, 78f, 30f, 2.5f, Rojo);
                    if (tactil) Dedo(l, 66f, 18f); else Raton(l, 89f, 30f, true);
                    break;
            }
        }

        static void Soldado(Lapiz l, float x, float y, Color c)
        {
            l.Poli(c, x - 6f, y, x - 5f, y + 15f, x + 5f, y + 15f, x + 6f, y);
            l.Circulo(x, y + 20f, 4.5f, c);
        }

        // Lineas cortadas, como el recuadro de seleccion.
        static void Recuadro(Lapiz l, float x0, float y0, float x1, float y1)
        {
            for (float x = x0; x < x1; x += 10f) { float f = Mathf.Min(x + 6f, x1); l.Linea(x, y0, f, y0, 1.8f, Verde); l.Linea(x, y1, f, y1, 1.8f, Verde); }
            for (float y = y0; y < y1; y += 10f) { float f = Mathf.Min(y + 6f, y1); l.Linea(x0, y, x0, f, 1.8f, Verde); l.Linea(x1, y, x1, f, 1.8f, Verde); }
        }

        // El boton que hay que apretar va pintado.
        static void Raton(Lapiz l, float x, float y, bool derecho)
        {
            l.Elipse(x, y, 10f, 15f, Gris);
            l.Caja(derecho ? x + 0.8f : x - 7.8f, y + 2f, 7f, 10f, Oro);
            l.Linea(x, y + 1f, x, y + 15f, 1.2f, Blanco);
            l.Linea(x - 10f, y + 1f, x + 10f, y + 1f, 1.2f, Blanco);
        }

        // La punta del dedo cae en (x, y), con las ondas del toque.
        static void Dedo(Lapiz l, float x, float y)
        {
            l.Arco(x, y, 8f, 1.6f, 35f, 145f, Oro);
            l.Arco(x, y, 13f, 1.6f, 40f, 140f, Oro);
            l.Linea(x, y, x + 8f, y - 12f, 7f, Blanco);
            l.Circulo(x, y, 3.5f, Blanco);
            l.Elipse(x + 11f, y - 14f, 8f, 7f, Blanco);
        }
    }
}
