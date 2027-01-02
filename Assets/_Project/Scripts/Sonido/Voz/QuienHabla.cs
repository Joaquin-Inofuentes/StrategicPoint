namespace SP.Sonido.Voz
{
    // Fase 8: quien puede hablar segun el modo. Es el unico lugar que lo decide; el controlador lo respeta.
    // En el RTS la unica voz es la de la tropa al recibir una orden de mover o atacar: los avisos quedan con su sonido
    // (SonidosDeRts). Sale de la escena activa, sin estado: al salir del RTS vuelve a hablar todo solo.
    public interface IQuienPuedeHablar
    {
        bool Dialogos { get; }   // anunciador, avisos leidos, radio e historia
        bool Ordenes { get; }    // el acuse de la unidad que recibe una orden
    }

    public sealed class QuienHabla : IQuienPuedeHablar
    {
        public static readonly IQuienPuedeHablar Todos = new QuienHabla(true), SoloOrdenes = new QuienHabla(false);

        public bool Dialogos { get; }
        public bool Ordenes => true;
        QuienHabla(bool dialogos) { Dialogos = dialogos; }

        public static IQuienPuedeHablar En(string escena) => escena == SP.Rts.RtsDirector.Escena ? SoloOrdenes : Todos;
        public static IQuienPuedeHablar EnLaEscenaActiva() => En(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }
}
