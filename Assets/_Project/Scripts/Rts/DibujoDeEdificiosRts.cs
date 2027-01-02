using UnityEngine;
using SP.UI.Inicio;

namespace SP.Rts
{
    // Silueta de cada edificio y de cada mejora.
    public static class DibujoDeEdificiosRts
    {
        static readonly Color Azul = new Color(0.40f, 0.70f, 1f), Verde = new Color(0.38f, 0.95f, 0.48f), Blanco = new Color(0.95f, 0.96f, 1f),
            Gris = new Color(0.55f, 0.60f, 0.68f), Oro = new Color(1f, 0.80f, 0.24f), Oscuro = new Color(0.12f, 0.14f, 0.18f), Rojo = new Color(0.96f, 0.32f, 0.26f);

        public static void Pintar(Lapiz l, TipoDeEdificio t)
        {
            switch (t)
            {
                case TipoDeEdificio.Centro:
                    l.Caja(24f, 6f, 52f, 24f, Gris); l.Caja(32f, 30f, 20f, 14f, Azul); l.Linea(42f, 44f, 42f, 58f, 3f, Blanco); l.Estrella(64f, 45f, 10f, Oro); l.Caja(44f, 6f, 12f, 14f, Oscuro);
                    break;
                case TipoDeEdificio.Deposito:
                    for (int i = 0; i < 3; i++) Cajon(l, 24f + i * 18f, 6f);
                    Cajon(l, 33f, 24f); Cajon(l, 51f, 24f);
                    break;
                case TipoDeEdificio.Vivienda:
                    l.Caja(32f, 6f, 36f, 26f, Gris); l.Tri(26f, 32f, 74f, 32f, 50f, 55f, Azul); l.Caja(44f, 6f, 12f, 16f, Oscuro);
                    break;
                case TipoDeEdificio.Cuartel:
                    l.Caja(24f, 6f, 52f, 22f, Gris); l.Elipse(50f, 28f, 26f, 16f, Azul); l.Caja(24f, 14f, 52f, 14f, Gris); l.Estrella(50f, 42f, 8f, Blanco); l.Caja(43f, 6f, 14f, 16f, Oscuro);
                    break;
                case TipoDeEdificio.Fabrica:
                    l.Caja(22f, 6f, 56f, 22f, Gris);
                    for (int i = 0; i < 3; i++) l.Tri(22f + i * 14f, 28f, 22f + i * 14f, 42f, 36f + i * 14f, 28f, Azul);
                    l.Caja(66f, 28f, 9f, 26f, Gris); l.Circulo(74f, 55f, 5f, Blanco); l.Caja(40f, 6f, 20f, 15f, Oscuro);
                    break;
                case TipoDeEdificio.Arsenal:
                    l.Poli(Gris, 24f, 6f, 34f, 30f, 66f, 30f, 76f, 6f); l.Elipse(50f, 30f, 16f, 14f, Azul); l.Caja(24f, 22f, 52f, 8f, Gris);
                    l.Linea(50f, 44f, 64f, 56f, 4f, Blanco); l.Circulo(65f, 56f, 5f, Oro);
                    break;
                default:
                    l.Poli(Gris, 34f, 6f, 40f, 28f, 60f, 28f, 66f, 6f); l.Caja(36f, 28f, 26f, 16f, Azul); l.Linea(56f, 37f, 80f, 37f, 6f, Blanco);
                    break;
            }
        }

        static void Cajon(Lapiz l, float x, float y)
        {
            l.Caja(x, y, 16f, 16f, Oro); l.Linea(x + 2f, y + 2f, x + 14f, y + 14f, 2.5f, Oscuro); l.Linea(x + 2f, y + 14f, x + 14f, y + 2f, 2.5f, Oscuro);
        }

        public static void Mejora(Lapiz l, Mejora m)
        {
            switch (m)
            {
                case Rts.Mejora.Municion1: case Rts.Mejora.Municion2:
                    Bala(l, 40f); if (m == Rts.Mejora.Municion2) Bala(l, 58f);
                    break;
                case Rts.Mejora.Blindaje1: case Rts.Mejora.Blindaje2:
                    DibujoDeIconosRts.Escudo(l, 50f, 30f, 1f, Azul);
                    l.Caja(36f, 30f, 28f, 6f, Blanco); if (m == Rts.Mejora.Blindaje2) l.Caja(39f, 18f, 22f, 6f, Blanco);
                    break;
                case Rts.Mejora.Cosecha: Cajon(l, 28f, 10f); l.Flecha(60f, 12f, 60f, 52f, 8f, Verde); break;
                case Rts.Mejora.Marcha: l.Poli(Gris, 32f, 10f, 32f, 46f, 46f, 46f, 48f, 24f, 66f, 20f, 66f, 10f); l.Flecha(54f, 38f, 80f, 38f, 5f, Verde); break;
                case Rts.Mejora.Optica: l.Elipse(50f, 30f, 28f, 16f, Blanco); l.Circulo(50f, 30f, 10f, Azul); l.Circulo(50f, 30f, 4f, Oscuro); break;
                default: l.Caja(44f, 6f, 30f, 30f, Gris); l.Linea(26f, 50f, 56f, 20f, 5f, Oro); l.Circulo(57f, 20f, 10f, Rojo); break;
            }
        }

        static void Bala(Lapiz l, float x)
        {
            l.Caja(x - 6f, 10f, 12f, 28f, Oro); l.Elipse(x, 38f, 6f, 14f, Gris); l.Caja(x - 8f, 6f, 16f, 6f, Oro);
        }
    }
}
