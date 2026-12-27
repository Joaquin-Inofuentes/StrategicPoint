using UnityEngine;

namespace SP.Vida.Plaga
{
    public static class VistaHumo
    {
        static readonly Color Piel = new Color(0.38f, 0.37f, 0.36f), Ropa = new Color(0.14f, 0.13f, 0.13f), Brasa = new Color(1f, 0.45f, 0.1f);

        public static CuerpoPlaga Armar(FichaZombi f, Transform padre)
        {
            switch (f.Ataque)
            {
                default:
                {
                    // Fumigeno: tres chimeneas que le salen de la espalda.
                    var c = CuerpoPlagaBipedo.Armar(f, padre, Piel, Ropa, 1.15f);
                    c.Estilo = EstiloDeGolpe.Rugir;
                    var hierro = c.Color_("hollin", new Color(0.1f, 0.1f, 0.11f), 0.4f);
                    for (int i = 0; i < 3; i++)
                    {
                        float x = (i - 1) * c.AnchoHombros * 0.36f, alto = c.Alto * (0.3f - 0.05f * Mathf.Abs(i - 1));
                        c.Pieza(c.Pecho, CuerpoPlaga.Cono(c.Grosor * 0.55f, c.Grosor * 0.75f, alto, 8), hierro, new Vector3(x, c.LargoTorso * 0.45f + alto * 0.35f, -c.Grosor * 1.4f), new Vector3(-12f, 0f, -(i - 1) * 12f));
                        c.Senal(c.Pecho, CuerpoPlaga.Aro(c.Grosor * 0.7f, 0.04f), Brasa, new Vector3(x * 1.25f, c.LargoTorso * 0.45f + alto * 0.86f, -c.Grosor * 1.4f - alto * 0.16f), new Vector3(-12f, 0f, -(i - 1) * 12f));
                    }
                    var humo = new Transform[4];
                    for (int i = 0; i < humo.Length; i++)
                    {
                        humo[i] = c.Hueso(c.Pecho, "Humo" + i, new Vector3(0f, c.LargoTorso * 0.5f + c.Alto * 0.3f, -c.Grosor * 2f));
                        c.Pieza(humo[i], CuerpoPlaga.Esfera(c.Grosor * 0.55f), c.Color_("humo", new Color(0.55f, 0.55f, 0.57f), 0.05f), Vector3.zero);
                    }
                    c.Extras.Add((b, clip, t, m) =>
                    {
                        for (int i = 0; i < humo.Length; i++)
                        {
                            float k = Mathf.Repeat(t * 0.5f + i * 0.25f, 1f);
                            humo[i].localPosition += new Vector3(Mathf.Sin(i * 2f + t) * 0.12f * k, k * 0.55f, -0.1f * k);
                            humo[i].localScale = Vector3.one * (clip == Vida.Clips.Morir ? 0.01f : 0.35f + 0.9f * k);
                        }
                    });
                    c.ClipPropioFn = (b, t) => { float g = Mathf.Sin(t * 2.4f); CuerpoPlaga.Girar(b.Pecho, 14f * g); CuerpoPlaga.Girar(b.Cabeza, 18f * g, 0f, 10f * Mathf.Sin(t * 9f)); var bb = (CuerpoPlagaBipedo)b; CuerpoPlaga.Girar(bb.Brazos[1].Cadera, -60f - 20f * g); CuerpoPlaga.Girar(bb.Brazos[1].Rodilla, -80f); };
                    return c;
                }
            }
        }
    }
}
