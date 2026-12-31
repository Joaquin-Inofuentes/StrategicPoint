using System;
using SP.Moba;

namespace SP.Tutorial.Modos
{
    // CRUCE DE VIAS (MOBA). Reglas: SimMoba y SimMoba.Cruce (tren con horario, convoy en el cruce, relevo entre heroes del
    // equipo, rangos a eleccion y torres en orden). Teclas: JuegoMoba.Entrada.
    public static class ModoMoba
    {
        public static void Iniciar(JuegoMoba j)
        {
            if (j.GetComponent<AutoPartidaMoba>() != null) return;   // bots contra bots: nadie a quien ensenar
            Enganche.Mostrar(j, Crear(j.Sim, () => j.Yo), Esquina.IzquierdaAlMedio, -90f, () => !j.Hud.FinalVisible && !j.Hud.TiendaAbierta);
        }

        // "yo" es funcion porque el relevo cambia de heroe en mitad de la partida.
        public static PrimerosPasos Crear(SimMoba sim, Func<UnidadHeroe> yo) => new PrimerosPasos("moba", "CRUCE", new[]
        {
            new Paso("MOVÉ A TU HEROE", "CLIC DERECHO EN EL SUELO Y CAMINA.", "RMB", () =>
            {
                var h = yo();
                var antes = h.Pos;
                return () =>
                {
                    if (yo() != h) { h = yo(); antes = h.Pos; return false; }
                    return (h.Pos - antes).magnitude > 6f;
                };
            }),
            new Paso("USÁ UNA HABILIDAD", "1 A 4 LANZAN HACIA EL CURSOR. GASTAN MANA Y RECARGAN.", "1 2 3 4", () =>
            {
                var h = yo();
                var antes = (float[])h.Esperas.Clone();
                return () =>
                {
                    if (yo() != h) { h = yo(); h.Esperas.CopyTo(antes, 0); return false; }
                    for (int i = 0; i < 4; i++)
                    {
                        if (h.Esperas[i] > antes[i] + 0.2f) return true;
                        antes[i] = h.Esperas[i];
                    }
                    return false;
                };
            }),
            new Paso("CUIDADO CON EL TREN", "PARTE EL MAPA Y ARROLLA. CUANDO AVISE, QUEDATE FUERA DE LA VIA.", "RMB", () =>
            {
                bool visto = false, limpio = true;
                return () =>
                {
                    var h = yo();
                    if (sim.TrenCerca)
                    {
                        visto = true;
                        if (sim.Tren == FaseDeTren.Paso && (!h.Viva || MapaMoba.DistanciaAVia(h.Pos) <= MapaMoba.MedioAnchoDeVia)) limpio = false;
                        return false;
                    }
                    if (!visto) return false;
                    bool vale = limpio;
                    visto = false; limpio = true;
                    return vale;
                };
            }),
            new Paso("DISPUTÁ EL CONVOY", "CUANDO LLEGUE AL CRUCE, ACERCATE. SI LO LLEVÁS, EL TREN TRAE REFUERZOS.", "RMB",
                () => () => sim.ConvoyActivo && yo().Viva && (yo().Pos - sim.ConvoyPos).magnitude < SimMoba.RadioDeEscolta),
            new Paso("MEJORA UNA HABILIDAD", "AL SUBIR DE NIVEL, SHIFT CON 1 A 4 ELIGE CUAL CRECE.", "Shift + 1", () =>
            {
                UnidadHeroe h = null;
                int antes = 0;
                int Rangos(UnidadHeroe x) => x.Rangos[0] + x.Rangos[1] + x.Rangos[2] + x.Rangos[3];
                return () =>
                {
                    if (yo() != h) { h = yo(); antes = Rangos(h); return false; }
                    return Rangos(h) > antes;
                };
            }),
            new Paso("RELEVO", "TAB PASA A MANEJAR A UN COMPAÑERO. EL OTRO SIGUE SOLO.", "Tab", () =>
            {
                var antes = yo();
                return () => yo() != antes;
            }),
            new Paso("DERRIBÁ UNA TORRE", "CAEN EN ORDEN. PEGALE CUANDO TUS SOLDADOS ATAJAN SUS DISPAROS.", "RMB",
                () => () => sim.TorresDerribadas[(int)yo().Bando] > 0),
        });
    }
}
