using UnityEngine;

namespace SP.Vida.Plaga
{
    // Acido: verdes enfermos. Cada tipo lleva a la vista de donde sale el acido.
    public static class VistaAcido
    {
        static readonly Color Piel = new Color(0.45f, 0.55f, 0.28f), Ropa = new Color(0.22f, 0.24f, 0.14f), Acido = new Color(0.55f, 1f, 0.1f);

        public static CuerpoPlaga Armar(FichaZombi f, Transform padre)
        {
            switch (f.Ataque)
            {
                default:
                {
                    // Escupidor: buche enorme colgando bajo la mandibula y joroba de saco.
                    var c = CuerpoPlagaBipedo.Armar(f, padre, Piel, Ropa);
                    c.Estilo = EstiloDeGolpe.Escupir;
                    var saco = c.Senal(c.Cuello, CuerpoPlaga.Esfera(c.RadioCabeza * 1.25f), Acido, new Vector3(0f, -c.RadioCabeza * 0.4f, c.RadioCabeza * 1.0f));
                    c.Pieza(c.Pecho, CuerpoPlaga.Esfera(c.Grosor * 2.1f), c.Piel, new Vector3(0f, c.LargoTorso * 0.3f, -c.Grosor * 1.6f));
                    for (int i = 0; i < 3; i++)
                        c.Senal(c.Pecho, CuerpoPlaga.Esfera(c.Grosor * 0.5f), Acido, new Vector3((i - 1) * c.Grosor * 1.4f, c.LargoTorso * (0.5f - 0.08f * (i % 2)), -c.Grosor * 2.9f));
                    c.ClipPropioFn = (b, t) => { float g = Mathf.Max(0f, Mathf.Sin(t * 3f)); CuerpoPlaga.Girar(b.Cabeza, -25f * g); CuerpoPlaga.Girar(b.Pecho, 10f * g); saco.transform.localScale = Vector3.one * (1f + 0.45f * Mathf.Sin(t * 6f) * Mathf.Sin(t * 6f)); };
                    return c;
                }
            }
        }
    }
}
