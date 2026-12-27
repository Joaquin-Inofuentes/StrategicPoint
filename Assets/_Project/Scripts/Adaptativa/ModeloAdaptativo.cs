using UnityEngine;

namespace SP.Adaptativa
{
    // Lo que se midio del jugador en un periodo. Sin estado ni escena: lo usan la partida y las pruebas simuladas.
    public struct Muestra
    {
        public float Vida;              // fraccion media de vida del soldado manejado (0..1)
        public int Caidas;              // veces que cayo el soldado manejado
        public int CaidasDeEscuadra;    // companieros caidos
        public int Tiros, Aciertos;
        public float SegundosSinDano;
        public float Recursos;          // municion y botiquines (0..1); negativo = no se mide

        // Sin tiros, golpes recibidos ni caidas (cinematica, caminata) no hay nada que juzgar.
        public bool HayCombate(float periodo) => Tiros > 0 || Caidas > 0 || CaidasDeEscuadra > 0 || SegundosSinDano < periodo;
    }

    public struct Factores
    {
        public float Cantidad, Agresividad, Punteria, Ayuda;
        public static Factores Neutros => new Factores { Cantidad = 1f, Agresividad = 1f, Punteria = 1f, Ayuda = 1f };
        public override string ToString() => $"cantidad x{Cantidad:0.00}, agresividad x{Agresividad:0.00}, punteria x{Punteria:0.00}, ayuda x{Ayuda:0.00}";
    }

    // Controlador integral sobre un puntaje suavizado, con banda muerta, paso maximo y limites. Nivel -1 (lo mas suave) a +1.
    public sealed class ControladorAdaptativo
    {
        public const float Suavizado = 0.4f;      // peso de la muestra nueva
        public const float BandaMuerta = 0.1f;    // puntaje suavizado que no mueve nada
        public const float Ganancia = 0.12f;
        public const float PasoMaximo = 0.08f;
        public const float VidaBuscada = 0.6f, PunteriaEsperada = 0.25f;

        public float Nivel { get; private set; }
        public float PuntajeSuavizado { get; private set; }

        public void Reiniciar() { Nivel = 0f; PuntajeSuavizado = 0f; }

        // > 0: al jugador le sobra; < 0: le cuesta.
        public static float Puntaje(in Muestra m)
        {
            float s = 1.1f * (Mathf.Clamp01(m.Vida) - VidaBuscada);
            if (m.SegundosSinDano > 15f) s += 0.15f;
            s -= 0.6f * m.Caidas + 0.08f * Mathf.Min(m.CaidasDeEscuadra, 4);
            if (m.Tiros >= 10) s += Mathf.Clamp(0.6f * (Mathf.Clamp01((float)m.Aciertos / m.Tiros) - PunteriaEsperada), -0.2f, 0.2f);
            if (m.Recursos >= 0f) s += 0.3f * (Mathf.Clamp01(m.Recursos) - 0.5f);
            return Mathf.Clamp(s, -1f, 1f);
        }

        // Devuelve cuanto cambio el nivel.
        public float Evaluar(in Muestra m)
        {
            PuntajeSuavizado = Mathf.Lerp(PuntajeSuavizado, Puntaje(m), Suavizado);
            float exceso = Mathf.Sign(PuntajeSuavizado) * Mathf.Max(0f, Mathf.Abs(PuntajeSuavizado) - BandaMuerta);
            float antes = Nivel;
            Nivel = Mathf.Clamp(Nivel + Mathf.Clamp(Ganancia * exceso, -PasoMaximo, PasoMaximo), -1f, 1f);
            return Nivel - antes;
        }

        // La ayuda solo existe por debajo de cero: jugar bien nunca castiga al jugador.
        public static Factores De(float nivel)
        {
            nivel = Mathf.Clamp(nivel, -1f, 1f);
            return new Factores
            {
                Cantidad = 1f + 0.25f * nivel,
                Agresividad = 1f + 0.2f * nivel,
                Punteria = 1f + 0.2f * nivel,
                Ayuda = 1f + 0.35f * Mathf.Max(0f, -nivel),
            };
        }
    }
}
