using UnityEngine;

namespace SP.Efectos
{
    // Biblia de contexto (D2): guerra nocturna. Rojo = enemigo/alarma, ambar = objetivo, cian = aliado.
    public static class PaletaDeCampo
    {
        public static readonly Color Enemigo = new Color(0.85f, 0.22f, 0.18f);
        public static readonly Color Objetivo = new Color(0.95f, 0.68f, 0.2f);
        public static readonly Color Aliado = new Color(0.25f, 0.75f, 0.82f);
        public static readonly Color Barro = new Color(0.2f, 0.14f, 0.09f);
        public static readonly Color Tierra = new Color(0.45f, 0.36f, 0.25f);
        public static readonly Color Polvo = new Color(0.55f, 0.48f, 0.38f);
        public static readonly Color Ceniza = new Color(0.4f, 0.39f, 0.38f);
        public static readonly Color Humo = new Color(0.22f, 0.22f, 0.23f);
        public static readonly Color Aceite = new Color(0.06f, 0.05f, 0.05f);
        public static readonly Color Agua = new Color(0.2f, 0.27f, 0.32f);
        public static readonly Color Fuego = new Color(1f, 0.52f, 0.14f);

        public static Color DeSuperficie(SuperficieDeCampo superficie)
        {
            switch (superficie)
            {
                case SuperficieDeCampo.Barro: return Barro;
                case SuperficieDeCampo.Pasto: return new Color(0.2f, 0.27f, 0.14f);
                case SuperficieDeCampo.Arena: return Polvo;
                case SuperficieDeCampo.Asfalto: return new Color(0.13f, 0.13f, 0.14f);
                case SuperficieDeCampo.Hormigon: return Ceniza;
                case SuperficieDeCampo.Metal: return Humo;
                case SuperficieDeCampo.Madera: return new Color(0.36f, 0.25f, 0.15f);
                case SuperficieDeCampo.Agua: return Agua;
                default: return Tierra;
            }
        }
    }
}
