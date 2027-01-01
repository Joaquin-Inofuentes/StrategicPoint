using UnityEngine;

namespace SP.Ai
{
    // Bug #087 ("un aliado herido se manda al muere"): antes un aliado con poca vida seguia cargando contra el enemigo (Herido solo
    // servia para disparar en marcha) y, si pedia curacion, PedidoDeCuracion lo plantaba al descubierto a esperar al medico.
    //
    // Ahora, un aliado de IA con menos del 40 % de vida que esta en combate (con blanco o bajo fuego) se REPLIEGA:
    //   - si hay un medico vivo a 45 m o menos que no este del lado del enemigo, camina hacia el (encuentro a 2 m) y le pide curacion;
    //   - si no, elige una cobertura que no lo acerque al blanco (la eleccion ponderada, con "sentido" herido = retroceder) y va ahi;
    //   - mientras camina va mirando al blanco y le devuelve rafagas (retrocede disparando); en la cobertura se queda agachado y pelea
    //     desde ahi; no persigue ni ataca a campo abierto hasta recuperarse (55 %) o hasta 4 s sin combate.
    // Respeta lo que el jugador fijo a proposito: ALTO, cobertura ordenada, orden de atacar o de ir, subir a un vehiculo, el "siganme" forzado.
    public partial class AiBrain
    {
        internal const float RadioDeCoberturaDeRepliegue = 15f;
        public const float VidaDeRepliegue = 0.40f;
        public const float VidaParaTerminarRepliegue = 0.55f;
        public const float VidaCritica = 0.25f;
        public const float RadioDelMedico = 45f;
        public const float DistanciaDeEncuentro = 2f;   // menos que PedidoDeCuracion.AlcanceDeCuracion (2,5): si el medico no llega (cobertura en el NavMesh) el herido cierra la distancia

        internal bool enRepliegue, yendoAlMedico, repliegueEsCobertura;
        internal Vector3 repliegueDestino;
        internal Collider repliegueDueno;
        internal float relojDestinoRepliegue, ultimaAmenazaT, proximoPedidoAlMedico, proximoAnuncioDeHerido;

        public bool EnRepliegue => enRepliegue;
        public bool YendoAlMedico => enRepliegue && yendoAlMedico;
        public int Repliegues { get; internal set; }
        public Vector3 DestinoDeRepliegue => repliegueDestino;



    }
}
