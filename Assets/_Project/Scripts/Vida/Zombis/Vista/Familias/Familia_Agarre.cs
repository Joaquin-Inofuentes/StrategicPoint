using UnityEngine;

namespace SP.Vida.Plaga
{
    public static class VistaAgarre
    {
        static readonly Color Piel = new Color(0.55f, 0.42f, 0.52f), Ropa = new Color(0.2f, 0.16f, 0.24f), Carne = new Color(0.9f, 0.2f, 0.4f);

        public static CuerpoPlaga Armar(FichaZombi f, Transform padre)
        {
            switch (f.Ataque)
            {
                default:
                {
                    // Lengua: cuello larguisimo y la lengua enroscada que cuelga hasta la cintura.
                    var c = CuerpoPlagaBipedo.Armar(f, padre, Piel, Ropa, 0.75f);
                    c.Estilo = EstiloDeGolpe.Escupir; c.BrazosAlFrente = false;
                    var lengua = new Transform[6];
                    Transform ant = c.Cabeza;
                    for (int i = 0; i < lengua.Length; i++)
                    {
                        lengua[i] = c.Hueso(ant, "Lengua" + i, i == 0 ? new Vector3(0f, c.RadioCabeza * 0.2f, c.RadioCabeza * 0.9f) : new Vector3(0f, -c.Alto * 0.075f, 0f));
                        c.Senal(lengua[i], CuerpoPlaga.Cono(0.05f - i * 0.004f, 0.055f - i * 0.004f, c.Alto * 0.08f), Carne, new Vector3(0f, -c.Alto * 0.037f, 0f));
                        ant = lengua[i];
                    }
                    c.Extras.Add((b, clip, t, m) => { for (int i = 0; i < lengua.Length; i++) CuerpoPlaga.Girar(lengua[i], clip == Vida.Clips.Atacar ? (i == 0 ? -80f * Mathf.Clamp01(t / b.Aviso) : 0f) : Mathf.Sin(t * 2.5f - i * 0.8f) * 14f, 0f, Mathf.Sin(t * 1.9f - i) * 9f); });
                    c.ClipPropioFn = (b, t) => { CuerpoPlaga.Girar(b.Cuello, 20f * Mathf.Sin(t * 1.4f), 0f, 28f * Mathf.Sin(t * 1.1f)); for (int i = 0; i < lengua.Length; i++) CuerpoPlaga.Girar(lengua[i], -28f - 25f * Mathf.Sin(t * 5f - i)); };
                    return c;
                }
            }
        }
    }
}
