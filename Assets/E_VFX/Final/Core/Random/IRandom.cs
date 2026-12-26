// VFXFinal · WP-10 · contrato v1
namespace DaVinci.VFXFinal.Core
{
    /// <summary>
    /// Azar determinista del ámbito (misma semilla, misma secuencia). Reemplaza a <c>UnityEngine.Random</c>, que
    /// es global y no se puede reproducir.
    /// </summary>
    public interface IRandom
    {
        /// <summary>Semilla con la que se creó.</summary>
        int Seed { get; }

        /// <summary>Valor en [0, 1).</summary>
        float Value01();

        /// <summary>Valor entre los dos extremos, ambos incluidos (si vienen invertidos, también funciona).</summary>
        float Range(float minInclusive, float maxInclusive);

        /// <summary>Entero en [min, max). Si max &lt;= min devuelve min.</summary>
        int Range(int minInclusive, int maxExclusive);
    }
}
