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

    // Playa de maniobras (NivelVias): trenes, cuatro balizas que blindan al helicoptero, derribarlo, desviar el tren y salir.
    public static class ModoVias
    {
        public static void Iniciar(NivelVias n) => PasosDeAmbiente.Mostrar(n, Crear(n));

        public static PrimerosPasos Crear(NivelVias n) => new PrimerosPasos("vias", "TRENES", new[]
        {
            PasosDeAmbiente.Caminar(n),
            PasosDeAmbiente.Disparar(n),
            new Paso("CRUZA LA PRIMERA VIA", "CUANDO SUENE LA ALARMA NO CRUCES: EL TREN MATA.", "W",
                () => () => n.Jugador.transform.position.z > NivelVias.Vias[0] + 4f),
            new Paso("CORTA UNA BALIZA", "CUATRO BALIZAS BLINDAN AL HELICOPTERO. PARATE AL LADO Y MANTENE E.", "E",
                () => () => n.Balizas >= 1),
            new Paso("CORTA LAS CUATRO", "HAY DOS A CADA LADO DE LAS VIAS.", "E",
                () => () => n.Balizas >= 4),
            new Paso("DERRIBA EL HELICOPTERO", "SIN BLINDAJE, TIRALE.", "LMB",
                () => () => n.Heli.Derribado),
            new Paso("ACCIONA LAS AGUJAS", "DOS PALANCAS, UNA A CADA LADO. PARATE AL LADO Y MANTENE E.", "E",
                () => () => n.Palancas >= 2),
            new Paso("SOSTEN LA CABINA", "QUEDATE EN EL CUADRO AZUL HASTA QUE ENTRE EL TREN. DESPUES, AL NORTE.", "W A S D",
                () => () => n.CabinaAsegurada),
        });
    }

    // Ojo del temporal (NivelTemporal): huracan con rafagas, tornado, cinco bidones, generador y helicoptero aliado.
    public static class ModoTemporal
    {
        public static void Iniciar(NivelTemporal n) => PasosDeAmbiente.Mostrar(n, Crear(n));

        public static PrimerosPasos Crear(NivelTemporal n) => new PrimerosPasos("temporal", "TEMPORAL", new[]
        {
            PasosDeAmbiente.Caminar(n),
            new Paso("CARGA UN BIDON", "PARATE AL LADO Y MANTENE E. HACEN FALTA CINCO.", "E",
                () => () => n.Bidones >= 1),
            new Paso("BUSCA UN RESGUARDO", "LAS MARCAS AZULES: AHI NO ENTRAN NI EL VIENTO NI EL TORNADO.", "W A S D", () =>
            {
                bool adentro = false;
                return () =>
                {
                    if (n.Huracan.Fase == FaseDelHuracan.Rafaga) { adentro |= Resguardo.Dentro(n.Jugador.transform.position); return false; }
                    return adentro;   // la rafaga termino y la paso adentro
                };
            }),
            new Paso("APROVECHA EL OJO", "DESPUES DE VARIAS RAFAGAS EL VIENTO PARA UN RATO: AVANZA AHI.", "W A S D", () =>
            {
                Vector3? desde = null;
                return () =>
                {
                    if (n.Huracan.Fase != FaseDelHuracan.Ojo) { desde = null; return false; }
                    if (desde == null) desde = n.Jugador.transform.position;
                    return (n.Jugador.transform.position - desde.Value).magnitude > 6f;
                };
            }),
            new Paso("JUNTA LOS CINCO", "LLENA EL GENERADOR CON LOS CINCO BIDONES.", "E",
                () => () => n.Bidones >= 5),
            new Paso("ENCENDE LA BALIZA", "EL GENERADOR ESTA AL NORTE. MANTENE E.", "E",
                () => () => n.Encendido),
            new Paso("SUBITE AL HELICOPTERO", "AGUANTA HASTA QUE ATERRICE Y LLEGA A LA PISTA.", "W A S D",
                () => () => n.Estado == EstadoAmbiente.Ganado),
        });
    }
}
