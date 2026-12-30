using UnityEngine;

// Como sigue el piloto de grabacion las esquinas de su camino.
//
// El defecto que corrige (video v9, Operacion: "giro de 180 grados cuadro por medio", 1 a 2 s por vez): el piloto corre con
// modo dios a 34 m/s, que a 12 cuadros por segundo son 2,8 m por cuadro, y daba una esquina por alcanzada solo si quedaba
// a menos de 0,8 m. Casi siempre la pasaba de largo sin caer en ese circulo: al cuadro siguiente la esquina quedaba atras,
// giraba 180 grados, corria otros 2,8 m, la volvia a pasar y giraba de nuevo. Asi hasta que el camino se recalculaba (una
// vez por segundo). Medido con el rastro por cuadro (-rastro): 753 vaivenes de camara en 6753 cuadros, todos caminando; en
// la plaza de la mansion, 369 de 852 cuadros. Como cada ida y vuelta mueve mas de 2 m, el aviso de traba tampoco saltaba:
// es tambien por lo que el piloto perdia el tiempo en Resistir.
//
// La regla nueva:
//  - una esquina que ya quedo atras (se cruzo su linea) esta pasada, aunque no se haya pisado;
//  - antes de una esquina cerrada, y antes de la ultima, el ultimo tramo se hace caminando (0,4 m por cuadro) y no corriendo,
//    para doblar en la esquina y no dos metros mas alla, contra la pared.
// Se prueba en GRAB-CAMINO-01 con las mismas situaciones que hacian ir y venir a la regla vieja.
public static class CaminoDelPiloto
{
    /// <summary>A menos de esto, en el plano, la esquina esta alcanzada (la regla de siempre).</summary>
    public const float RadioDeEsquina = 0.8f;
    /// <summary>Una esquina de otro piso no se da por pasada aunque se cruce su linea en el plano.</summary>
    public const float AlturaDelMismoPiso = 2.5f;
    /// <summary>Giro del camino en una esquina, en grados, a partir del cual se llega caminando.</summary>
    public const float GiroCerrado = 40f;
    /// <summary>Se deja de correr a esta cantidad de pasos de carrera de la esquina (la velocidad real varia un poco).</summary>
    public const float MargenDePaso = 1.35f;

    static Vector3 Plano(Vector3 v) { v.y = 0f; return v; }
    public static float DistanciaEnElPlano(Vector3 a, Vector3 b) => Plano(a - b).magnitude;

    /// <summary>¿Ya se cruzo la linea de la esquina i, viniendo de la anterior?</summary>
    public static bool Pasada(Vector3[] cs, int i, Vector3 pos)
    {
        if (i < 1 || i >= cs.Length) return false;
        if (Mathf.Abs(pos.y - cs[i].y) > AlturaDelMismoPiso) return false;
        var tramo = Plano(cs[i] - cs[i - 1]);
        if (tramo.sqrMagnitude < 0.0001f) return true;
        return Vector3.Dot(Plano(pos - cs[i]), tramo) > 0f;
    }

    /// <summary>La esquina a la que hay que ir desde <paramref name="pos"/>, partiendo de la que se seguia. La ultima no se saltea.</summary>
    public static int Esquina(Vector3[] cs, int esquina, Vector3 pos)
    {
        if (esquina < 1) esquina = 1;
        while (esquina < cs.Length - 1 && (DistanciaEnElPlano(cs[esquina], pos) < RadioDeEsquina || Pasada(cs, esquina, pos))) esquina++;
        return esquina;
    }

    /// <summary>¿Se llego al final del camino (se piso la ultima esquina o se la paso)?</summary>
    public static bool Terminado(Vector3[] cs, int esquina, Vector3 pos)
        => cs.Length < 2 || (esquina >= cs.Length - 1 && (DistanciaEnElPlano(cs[cs.Length - 1], pos) < RadioDeEsquina || Pasada(cs, cs.Length - 1, pos)));

    /// <summary>Grados que dobla el camino en la esquina i (180 en la ultima: ahi hay que frenar).</summary>
    public static float Giro(Vector3[] cs, int i)
    {
        if (i < 1 || i >= cs.Length - 1) return 180f;
        return Vector3.Angle(Plano(cs[i] - cs[i - 1]), Plano(cs[i + 1] - cs[i]));
    }

    /// <summary>
    /// ¿Se corre hacia la esquina, o se camina este tramo? <paramref name="pasoCorriendo"/>: metros que se avanzan por cuadro corriendo.
    /// </summary>
    public static bool Correr(Vector3[] cs, int esquina, Vector3 pos, float pasoCorriendo)
    {
        if (esquina < 1 || esquina >= cs.Length) return true;
        if (DistanciaEnElPlano(cs[esquina], pos) > pasoCorriendo * MargenDePaso) return true;
        return Giro(cs, esquina) < GiroCerrado;
    }
}
