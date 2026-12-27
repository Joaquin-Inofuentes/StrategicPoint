using UnityEngine;
using SP.Ambiente;

namespace SP.Tutorial.Modos
{
    // Lo comun de los niveles con clima (NivelAmbiente): moverse y tirar.
    static class PasosDeAmbiente
    {
        public static void Mostrar(NivelAmbiente n, PrimerosPasos t)
        {
            if (n.Automatico || n.GetComponent<AutoPartidaAmbiente>() != null) return;
            Enganche.Mostrar(n, t, Esquina.ArribaIzquierda, 40f, () => n.Estado == EstadoAmbiente.Jugando);
        }

        public static Paso Caminar(NivelAmbiente n) => new Paso("MOVETE", "WASD PARA CAMINAR, SHIFT PARA CORRER. EL MOUSE MIRA.", "W A S D", () =>
        {
            var antes = n.Jugador.transform.position;
            return () => (n.Jugador.transform.position - antes).magnitude > 4f;
        });

        public static Paso Disparar(NivelAmbiente n) => new Paso("DISPARA", "CLIC IZQUIERDO TIRA Y R RECARGA. EL VIENTO DESVIA LAS BALAS.", "LMB R",
            () => () => n.Jugador.Balas < JugadorAmbiente.Cargador);
    }

    // Playa de maniobras (NivelVias): trenes, dos balizas que blindan al helicoptero, derribarlo y salir.
    public static class ModoVias
    {
        public static void Iniciar(NivelVias n) => PasosDeAmbiente.Mostrar(n, Crear(n));

        public static PrimerosPasos Crear(NivelVias n) => new PrimerosPasos("vias", "TRENES", new[]
        {
            PasosDeAmbiente.Caminar(n),
            PasosDeAmbiente.Disparar(n),
            new Paso("CRUZA LA PRIMERA VIA", "CUANDO SUENE LA ALARMA NO CRUCES: EL TREN MATA.", "W",
                () => () => n.Jugador.transform.position.z > NivelVias.Vias[0] + 4f),
            new Paso("CORTA UNA BALIZA", "DOS BALIZAS BLINDAN AL HELICOPTERO. PARATE AL LADO Y MANTENE E.", "E",
                () => () => n.Balizas >= 1),
            new Paso("CORTA LA OTRA", "ESTA DEL OTRO LADO, DESPUES DE LA SEGUNDA VIA.", "E",
                () => () => n.Balizas >= 2),
            new Paso("DERRIBA EL HELICOPTERO", "SIN BLINDAJE, TIRALE. DESPUES VE A LA SALIDA DEL NORTE.", "LMB",
                () => () => n.Heli.Derribado),
        });
    }

    // Ojo del temporal (NivelTemporal): huracan con rafagas, tornado, tres bidones, generador y helicoptero aliado.
    public static class ModoTemporal
    {
        public static void Iniciar(NivelTemporal n) => PasosDeAmbiente.Mostrar(n, Crear(n));

        public static PrimerosPasos Crear(NivelTemporal n) => new PrimerosPasos("temporal", "TEMPORAL", new[]
        {
            PasosDeAmbiente.Caminar(n),
            new Paso("CARGA UN BIDON", "PARATE AL LADO Y MANTENE E. HACEN FALTA TRES.", "E",
                () => () => n.Bidones >= 1),
            new Paso("AGUANTA UNA RAFAGA", "CUANDO AVISE, PONETE DETRAS DE UNA PARED. LEJOS DEL TORNADO.", "W A S D", () =>
            {
                float cubierto = -1f;
                return () =>
                {
                    var h = n.Huracan;
                    bool rafaga = h.Fase == FaseDelHuracan.Rafaga;
                    if (rafaga) { if (h.ACubierto(n.Jugador.Salud)) cubierto = 1f; return false; }
                    return cubierto > 0f;   // la rafaga termino y estuvo a cubierto
                };
            }),
            new Paso("JUNTA LOS TRES", "LLENA EL GENERADOR CON LOS TRES BIDONES.", "E",
                () => () => n.Bidones >= 3),
            new Paso("ENCENDE LA BALIZA", "EL GENERADOR ESTA AL NORTE. MANTENE E.", "E",
                () => () => n.Encendido),
            new Paso("SUBITE AL HELICOPTERO", "AGUANTA HASTA QUE ATERRICE Y LLEGA A LA PISTA.", "W A S D",
                () => () => n.Estado == EstadoAmbiente.Ganado),
        });
    }
}
