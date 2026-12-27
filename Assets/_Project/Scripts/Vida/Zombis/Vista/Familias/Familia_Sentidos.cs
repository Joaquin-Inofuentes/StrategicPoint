using UnityEngine;

namespace SP.Vida.Plaga
{
    public static class VistaSentidos
    {
        static readonly Color Piel = new Color(0.72f, 0.72f, 0.66f), Ropa = new Color(0.34f, 0.36f, 0.42f), Destello = new Color(1f, 0.98f, 0.75f);

        public static CuerpoPlaga Armar(FichaZombi f, Transform padre)
        {
            switch (f.Ataque)
            {
                default:
                {
                    // Cegador: cabeza tapada por un gran plato reflector con un foco en el medio.
                    var c = CuerpoPlagaBipedo.Armar(f, padre, Piel, Ropa);
                    c.Estilo = EstiloDeGolpe.Rugir;
                    var cromo = c.Color_("cromo", new Color(0.75f, 0.76f, 0.8f), 0.85f);
                    var plato = c.Hueso(c.Cabeza, "Plato", new Vector3(0f, c.RadioCabeza * 0.9f, c.RadioCabeza * 0.6f), new Vector3(90f, 0f, 0f));
                    c.Pieza(plato, CuerpoPlaga.Cono(c.RadioCabeza * 0.7f, c.RadioCabeza * 2.6f, c.RadioCabeza * 0.9f, 12), cromo, new Vector3(0f, c.RadioCabeza * 0.45f, 0f));
                    c.Senal(plato, CuerpoPlaga.Esfera(c.RadioCabeza * 0.8f), Destello, new Vector3(0f, c.RadioCabeza * 1.0f, 0f));
                    for (int i = 0; i < 8; i++)
                    {
                        var q = Quaternion.Euler(0f, i * 45f, 0f);
                        c.Pieza(plato, CuerpoPlaga.Caja(0.05f, 0.05f, c.RadioCabeza * 1.2f), c.Oscuro, q * new Vector3(0f, c.RadioCabeza * 0.95f, c.RadioCabeza * 3f), new Vector3(0f, i * 45f, 0f));
                    }
                    c.Extras.Add((b, clip, t, m) => { if (clip == Vida.Clips.Atacar) plato.localScale = Vector3.one * (1f + 0.35f * Mathf.Clamp01(t / b.Aviso)); });
                    c.ClipPropioFn = (b, t) => { CuerpoPlaga.Girar(b.Cabeza, 0f, 50f * Mathf.Sin(t * 1.2f)); CuerpoPlaga.Girar(plato, 0f, t * 140f); var bb = (CuerpoPlagaBipedo)b; CuerpoPlaga.Girar(bb.Brazos[0].Cadera, -130f, 0f, -20f); CuerpoPlaga.Girar(bb.Brazos[0].Rodilla, -60f); };
                    return c;
                }
            }
        }
    }
}
