using System.Reflection;

namespace SP.EditorTools
{
    public static partial class ChecksCoherencia
    {
        static void EnsuciaAProposito() => SP.Ai.AiBrain.IAPausada = true;

        [Coherencia("COH-GUARDA-01 la guarda nombra a la comprobacion que deja un interruptor cambiado y lo restablece")]
        public static string Guarda01_NombraYRestablece()
        {
            var sucia = typeof(ChecksCoherencia).GetMethod(nameof(EnsuciaAProposito), BindingFlags.Static | BindingFlags.NonPublic);
            string falla = CorrerAislada("prueba", sucia);
            if (falla == null || !falla.Contains("AiBrain.IAPausada")) return "no la nombro: " + falla;
            return SP.Ai.AiBrain.IAPausada ? "no restablecio IAPausada" : null;
        }
    }
}
