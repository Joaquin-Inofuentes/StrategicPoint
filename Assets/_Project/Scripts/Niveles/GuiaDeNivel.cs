using UnityEngine;

namespace SP.Niveles
{
    // Contrato generico de "objetivo actual" de los niveles nuevos: lo leen el piloto automatico (grabador) y el puente VFX
    // sin conocer a cada director.
    public interface IGuiaDeNivel
    {
        string Clave { get; }            // "N3/llegar": cambia con cada objetivo
        int FaseCruda { get; }           // indice de la fase actual (0..n-1); n al ganar
        string TextoObjetivo { get; }
        Vector3 PuntoObjetivo();
        bool Terminado { get; }
        bool Victoria { get; }
        void ForzarSiguiente();          // completa la fase actual (piloto trabado y pruebas)
    }

    // Registro del director activo de la escena (null en las escenas que no son de estos niveles).
    public static class GuiaDeNivel
    {
        public static IGuiaDeNivel Actual { get; private set; }

        public static void Registrar(IGuiaDeNivel guia) => Actual = guia;
        public static void Quitar(IGuiaDeNivel guia) { if (ReferenceEquals(Actual, guia)) Actual = null; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Reiniciar() => Actual = null;
    }

    // Ids de ProgresoDeNiveles de los niveles nuevos. PROVISORIO: cuando ProgresoDeNiveles declare IdNivel3..IdDominio, usar esos.
    public static class IdsDeNivelNuevo
    {
        public const int Nivel3 = 2, Nivel4 = 3, Nivel5 = 4, Dominio = 5;
    }
}
