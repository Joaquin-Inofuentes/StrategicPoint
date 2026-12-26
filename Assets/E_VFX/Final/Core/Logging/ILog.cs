// VFXFinal · WP-10 · contrato v1
namespace DaVinci.VFXFinal.Core
{
    /// <summary>
    /// Registro del ámbito. Core, Model y Controller no ven <c>UnityEngine.Debug</c>: escriben acá y Composition
    /// lo conecta con la consola de Unity (<c>UnityLog</c>). Los tests usan <see cref="ListLog"/>.
    /// </summary>
    public interface ILog
    {
        void Info(string message);

        void Warn(string message);

        void Error(string message);
    }
}
