using UnityEngine;

namespace SP.Vida.Plaga
{
    public static class VistaExplosivo
    {
        static readonly Color Piel = new Color(0.62f, 0.44f, 0.38f), Ropa = new Color(0.3f, 0.16f, 0.12f), Carga = new Color(1f, 0.25f, 0.05f);

        public static CuerpoPlaga Armar(FichaZombi f, Transform padre)
        {
            switch (f.Ataque)
            {
                default:
                {
                    // Kamikaze: panza hinchada llena de gas, cargas atadas al pecho y la cabeza chica.
                    var c = CuerpoPlagaBipedo.Armar(f, padre, Piel, Ropa, 0.9f);
                    c.Estilo = EstiloDeGolpe.Estallar; c.BrazosAlFrente = false;
                    var panza = c.Senal(c.Columna, CuerpoPlaga.Esfera(c.AnchoHombros * 0.68f), Carga, new Vector3(0f, c.LargoTorso * 0.3f, c.Grosor * 1.3f));
                    var lata = c.Color_("lata", new Color(0.35f, 0.33f, 0.2f), 0.5f);
                    for (int i = -1; i <= 1; i++)
                    {
                        c.Pieza(c.Pecho, CuerpoPlaga.Cono(c.Grosor * 0.45f, c.Grosor * 0.45f, c.LargoTorso * 0.5f, 8), lata, new Vector3(i * c.Grosor * 1.2f, c.LargoTorso * 0.35f, c.Grosor * 1.25f));
                        c.Senal(c.Pecho, CuerpoPlaga.Esfera(c.Grosor * 0.2f), Carga, new Vector3(i * c.Grosor * 1.2f, c.LargoTorso * 0.66f, c.Grosor * 1.25f));
                    }
                    c.ClipPropioFn = (b, t) => { float g = Mathf.Sin(t * 7f); panza.transform.localScale = Vector3.one * (1f + 0.12f * g); CuerpoPlaga.Girar(b.Columna, -10f, 0f, 9f * Mathf.Sin(t * 3.5f)); var bb = (CuerpoPlagaBipedo)b; for (int i = 0; i < 2; i++) { CuerpoPlaga.Girar(bb.Brazos[i].Cadera, -45f + 10f * g); CuerpoPlaga.Girar(bb.Brazos[i].Rodilla, -95f); } };
                    return c;
                }
            }
        }
    }
}
