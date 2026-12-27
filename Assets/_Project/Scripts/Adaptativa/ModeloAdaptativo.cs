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
        public float DanoPorMinuto;     // en vidas completas
        public int Botiquines;          // usados en el periodo
        public float RitmoDeObjetivo;   // tiempo de referencia / tiempo real del objetivo cumplido; 0 = ninguno

        // Sin tiros, golpes recibidos ni caidas (cinematica, caminata) no hay nada que juzgar.
        public bool HayCombate(float periodo) => Tiros > 0 || Caidas > 0 || CaidasDeEscuadra > 0 || SegundosSinDano < periodo;
    }

    public struct Factores
    {
        public float Dano;          // dano enemigo
        public float Cantidad;      // tamano de tandas y especiales
        public float Agresividad;   // ritmo de tandas, especiales, golpes, granadas y reaccion
        public float Punteria;      // divide el error de punteria enemigo
        public float Ayuda;         // reposicion (curas, precios) y duracion de los avisos; nunca baja de 1
        public static Factores Neutros => new Factores { Dano = 1f, Cantidad = 1f, Agresividad = 1f, Punteria = 1f, Ayuda = 1f };
        public override string ToString() => $"dano=x{Dano:0.00} cantidad=x{Cantidad:0.00} ritmo=x{Agresividad:0.00} punteria=x{Punteria:0.00} ayuda=x{Ayuda:0.00}";
    }

    // Controlador proporcional + integral sobre un puntaje suavizado, con banda muerta, histeresis, paso maximo y limites.
    // La parte proporcional amortigua: la vida de la escuadra acumula, y un integrador solo se pasaba de largo una y otra vez.
    // Nivel -1 (lo mas suave) a +1.
    public sealed class ControladorAdaptativo
    {
        public const float Suavizado = 0.5f;      // peso de la muestra nueva
        public const float BandaMuerta = 0.05f;   // puntaje suavizado que no mueve nada
        public const float Proporcional = 0.3f, Integral = 0.04f;
        // Una caida sigue pesando en las evaluaciones siguientes (se va un 10% por periodo): con la vida sola, al que caia en las olas
        // se le subia la dificultad porque entre caidas estaba sano.
        public const float MemoriaDeCaidas = 0.9f;
        public const float Histeresis = 0.12f;    // cambios pedidos menores que esto no se aplican (evita el temblor)
        public const float PasoMaximo = 0.06f;
        public const float VidaBuscada = 0.8f, PunteriaEsperada = 0.25f;
        // Cuanto sube cada palanca en el nivel +1. Calibrado con bots: mas que esto le quitaba partidas al experto (TOT-DDA-JUSTA).
        public const float SubeDano = 0.4f, SubeCantidad = 0.15f, SubeRitmo = 0.1f;

        // Las ganancias con las que se midio una tabla de calibracion: si cambian, las pruebas que la leen fallan.
        public static string Huella => string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0}/{1}/{2}/{3}/{4}/{5}/{6}/{7}/{8}/{9}/{10}/{11}",
            Suavizado, BandaMuerta, Proporcional, Integral, MemoriaDeCaidas, Histeresis, PasoMaximo, VidaBuscada, PunteriaEsperada, SubeDano, SubeCantidad, SubeRitmo);

        public float Nivel { get; private set; }
        public float PuntajeSuavizado { get; private set; }
        float acumulado, susto;

        public void Reiniciar() { Nivel = 0f; PuntajeSuavizado = 0f; acumulado = 0f; susto = 0f; }

        // > 0: al jugador le sobra; < 0: le cuesta.
        public static float Puntaje(in Muestra m)
        {
            float s = 1.6f * (Mathf.Clamp01(m.Vida) - VidaBuscada);
            if (m.SegundosSinDano > 15f) s += 0.15f;
            s -= 0.6f * m.Caidas + 0.15f * Mathf.Min(m.CaidasDeEscuadra, 4);
            if (m.Tiros >= 10) s += Mathf.Clamp(0.6f * (Mathf.Clamp01((float)m.Aciertos / m.Tiros) - PunteriaEsperada), -0.2f, 0.2f);
            if (m.Recursos >= 0f) s += 0.3f * (Mathf.Clamp01(m.Recursos) - 0.5f);
            s -= Mathf.Clamp(0.25f * (m.DanoPorMinuto - 0.6f), 0f, 0.2f) + 0.1f * Mathf.Min(m.Botiquines, 2);
            if (m.RitmoDeObjetivo > 0f) s += Mathf.Clamp(0.2f * (m.RitmoDeObjetivo - 1f), -0.15f, 0.15f);
            return Mathf.Clamp(s, -1f, 1f);
        }

        // Devuelve cuanto cambio el nivel.
        public float Evaluar(in Muestra m)
        {
            susto = Mathf.Max(susto * MemoriaDeCaidas, Mathf.Min(0.6f, 0.6f * m.Caidas + 0.2f * m.CaidasDeEscuadra));
            PuntajeSuavizado = Mathf.Lerp(PuntajeSuavizado, Mathf.Clamp(Puntaje(m) - susto, -1f, 1f), Suavizado);
            float exceso = Mathf.Sign(PuntajeSuavizado) * Mathf.Max(0f, Mathf.Abs(PuntajeSuavizado) - BandaMuerta);
            float antes = Nivel;
            acumulado = Mathf.Clamp(acumulado + Integral * exceso, -1f, 1f);
            float pedido = Mathf.Clamp(acumulado + Proporcional * exceso, -1f, 1f);
            if (Mathf.Abs(pedido - Nivel) > Histeresis || pedido <= -1f) Nivel = Mathf.Clamp(Nivel + Mathf.Clamp(pedido - Nivel, -PasoMaximo, PasoMaximo), -1f, 1f);
            return Nivel - antes;
        }

        // La ayuda solo existe por debajo de cero: jugar bien nunca castiga al jugador.
        public static Factores De(float nivel)
        {
            nivel = Mathf.Clamp(nivel, -1f, 1f);
            return new Factores
            {
                Dano = 1f + (nivel > 0f ? SubeDano : 0.3f) * nivel,   // x0,7 a x1,4
                Cantidad = 1f + (nivel > 0f ? SubeCantidad : 0.25f) * nivel,
                Agresividad = 1f + (nivel > 0f ? SubeRitmo : 0.2f) * nivel,
                Punteria = 1f + (nivel > 0f ? SubeRitmo : 0.2f) * nivel,
                Ayuda = 1f + 0.35f * Mathf.Max(0f, -nivel),
            };
        }
    }
}
