using System.Collections.Generic;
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

        // Color de la marca que deja un vehiculo (7.B): rgb = tono del suelo removido, a = cuanto tapa lo de abajo. La
        // textura de la cinta le pone el surco oscuro y los bordes levantados, por eso no se lee como pintura.
        public static Color HuellaDe(SuperficieDeCampo superficie)
        {
            switch (superficie)
            {
                case SuperficieDeCampo.Barro: return new Color(0.17f, 0.12f, 0.08f, 0.95f);
                case SuperficieDeCampo.Tierra: return new Color(0.42f, 0.34f, 0.23f, 0.88f);
                case SuperficieDeCampo.Pasto: return new Color(0.24f, 0.18f, 0.1f, 0.85f);
                case SuperficieDeCampo.Arena: return new Color(0.55f, 0.46f, 0.32f, 0.82f);
                case SuperficieDeCampo.Asfalto: return new Color(0.46f, 0.42f, 0.36f, 0.6f);
                case SuperficieDeCampo.Hormigon: return new Color(0.48f, 0.45f, 0.4f, 0.65f);
                case SuperficieDeCampo.Agua: return Mojado;
                default: return new Color(0.3f, 0.27f, 0.23f, 0.45f);   // metal y madera: apenas un roce
            }
        }

        // Huella mojada: la que sigue a un charco.
        public static readonly Color Mojado = new Color(0.1f, 0.095f, 0.095f, 0.92f);

        // Brillo humedo de la marca (0 seco .. 1 encharcado).
        public static float HumedadDe(SuperficieDeCampo superficie) =>
            superficie == SuperficieDeCampo.Barro ? 0.7f : superficie == SuperficieDeCampo.Agua ? 1f : superficie == SuperficieDeCampo.Pasto ? 0.25f : 0f;

        // Todos los colores de la paleta, para comprobar D2 (COH-CTX-02). Las luces pueden ir saturadas.
        public static IEnumerable<(string nombre, Color color, bool esLuz)> Todos()
        {
            yield return ("Enemigo", Enemigo, true);
            yield return ("Objetivo", Objetivo, true);
            yield return ("Aliado", Aliado, true);
            yield return ("Fuego", Fuego, true);
            yield return ("Barro", Barro, false);
            yield return ("Tierra", Tierra, false);
            yield return ("Polvo", Polvo, false);
            yield return ("Ceniza", Ceniza, false);
            yield return ("Humo", Humo, false);
            yield return ("Aceite", Aceite, false);
            yield return ("Agua", Agua, false);
            yield return ("Mojado", Mojado, false);
            foreach (SuperficieDeCampo s in System.Enum.GetValues(typeof(SuperficieDeCampo)))
            {
                yield return ("Superficie " + s, DeSuperficie(s), false);
                yield return ("Huella " + s, HuellaDe(s), false);
            }
        }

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
