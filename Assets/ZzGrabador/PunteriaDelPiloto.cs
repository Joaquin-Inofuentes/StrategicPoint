using System.Collections.Generic;

// Punteria firme del piloto de grabacion.
//
// El defecto que corrige (pedido del usuario al ver el video v8: "se mueve erraticamente, como que intenta apuntarle a dos
// al mismo tiempo y falla"): el piloto elegia en CADA cuadro al enemigo mas cercano con linea de tiro. Con dos enemigos a
// distancia parecida, o con uno cuya linea de tiro parpadea, el blanco cambiaba cuadro por medio: la camara iba y venia
// entre los dos, nunca quedaba a menos de 6 grados de ninguno y no disparaba. Lo mismo pasaba en el borde de los 22 m,
// donde alternaba entre apuntar al enemigo y girar hacia el camino.
//
// La regla nueva es la de una persona: se queda con el blanco que tiene hasta que muere, se va de alcance o deja de verse
// un rato; solo lo cambia por otro claramente mas cercano. Y entra y sale del combate con margen, no en una raya.
//
// No tiene nada de Unity: se prueba en GRAB-PUNTERIA-01 con las mismas situaciones que hacian oscilar a la regla vieja.
public sealed class PunteriaDelPiloto
{
    public const int Nadie = int.MinValue;

    /// <summary>El blanco nuevo tiene que estar a menos de esta fraccion de la distancia del actual para quitarle el lugar.</summary>
    public const float VentajaParaCambiar = 0.6f;
    /// <summary>Segundos que se sostiene un blanco que dejo de verse (cruza un arbol, se asoma un borde).</summary>
    public const float GraciaSinLinea = 0.75f;
    /// <summary>El blanco que ya se tiene vale hasta un poco mas alla del alcance: no se suelta en la raya.</summary>
    public const float MargenDeAlcance = 1.15f;
    /// <summary>Se deja de caminar para pelear a menos de esto...</summary>
    public const float EntrarEnCombate = 22f;
    /// <summary>...y no se vuelve a caminar hasta que el blanco se aleja mas que esto.</summary>
    public const float SalirDeCombate = 28f;

    public struct Candidato
    {
        public int Id; public float Distancia; public bool Visible;
        public Candidato(int id, float distancia, bool visible) { Id = id; Distancia = distancia; Visible = visible; }
    }

    /// <summary>Blanco actual, o Nadie.</summary>
    public int Actual { get; private set; } = Nadie;
    /// <summary>Veces que se paso de un blanco vivo a otro (no cuenta tomar el primero ni reemplazar al que murio o se perdio).</summary>
    public int Cambios { get; private set; }
    /// <summary>Veces que se tomo un blanco, por cualquier motivo.</summary>
    public int Tomas { get; private set; }
    public bool Peleando { get; private set; }

    float sinLinea;

    /// <summary>
    /// Elige el blanco de este cuadro. <paramref name="candidatos"/>: enemigos vivos hasta alcance x MargenDeAlcance, se vean o no.
    /// </summary>
    public int Elegir(IReadOnlyList<Candidato> candidatos, float alcance, float dt)
    {
        int iActual = -1, iMejor = -1;
        for (int i = 0; i < candidatos.Count; i++)
        {
            var c = candidatos[i];
            if (c.Id == Actual && c.Distancia <= alcance * MargenDeAlcance) iActual = i;
            if (c.Visible && c.Distancia <= alcance && (iMejor < 0 || c.Distancia < candidatos[iMejor].Distancia)) iMejor = i;
        }

        if (iActual >= 0)
        {
            var actual = candidatos[iActual];
            sinLinea = actual.Visible ? 0f : sinLinea + dt;
            if (sinLinea <= GraciaSinLinea)
            {
                // Se sostiene. Solo lo desplaza otro que se ve y esta claramente mas cerca.
                if (iMejor >= 0 && iMejor != iActual && candidatos[iMejor].Distancia < actual.Distancia * VentajaParaCambiar)
                { Actual = candidatos[iMejor].Id; sinLinea = 0f; Cambios++; Tomas++; }
                return Actual;
            }
        }

        // No habia blanco, murio, se fue de alcance o lleva demasiado sin verse: el mas cercano que se ve.
        int nuevo = iMejor >= 0 ? candidatos[iMejor].Id : Nadie;
        if (nuevo != Nadie && nuevo != Actual) Tomas++;
        Actual = nuevo; sinLinea = 0f;
        if (Actual == Nadie) Peleando = false;
        return Actual;
    }

    /// <summary>Con el blanco a esta distancia, ¿se pelea (quieto, apuntando) o se sigue caminando? Con margen entre entrar y salir.</summary>
    public bool EnCombate(float distanciaAlBlanco)
    {
        if (Actual == Nadie) { Peleando = false; return false; }
        if (Peleando) { if (distanciaAlBlanco > SalirDeCombate) Peleando = false; }
        else if (distanciaAlBlanco <= EntrarEnCombate) Peleando = true;
        return Peleando;
    }

    /// <summary>Grados de giro por cuadro a partir de los cuales ir para un lado y volver al cuadro siguiente es un vaiven.</summary>
    public const float GiroDeVaiven = 8f;
    public static bool EsVaiven(float giroAnterior, float giro)
        => (giroAnterior > GiroDeVaiven && giro < -GiroDeVaiven) || (giroAnterior < -GiroDeVaiven && giro > GiroDeVaiven);

    public void Soltar() { Actual = Nadie; sinLinea = 0f; Peleando = false; }
}
