using UnityEngine;
using SP.Moba;

namespace SP.Tutorial.Modos
{
    // BRECHA (MOBA). Reglas: DatosMoba y SimMoba (oleadas, golpe final, tienda solo en la fuente o caido, torres en orden).
    public static class ModoMoba
    {
        public static void Iniciar(JuegoMoba j)
        {
            if (j.GetComponent<AutoPartidaMoba>() != null) return;   // diez bots: nadie a quien ensenar
            Enganche.Mostrar(j, Crear(j.Sim, j.Yo), Esquina.IzquierdaAlMedio, -90f, () => !j.Hud.FinalVisible && !j.Hud.TiendaAbierta);
        }

        public static PrimerosPasos Crear(SimMoba sim, UnidadHeroe yo) => new PrimerosPasos("moba", "CRUCE DE VIAS", new[]
        {
            new Paso("MOVE A TU HEROE", "CLIC DERECHO EN EL SUELO Y CAMINA.", "RMB", () =>
            {
                var antes = yo.Pos;
                return () => (yo.Pos - antes).magnitude > 6f;
            }),
            new Paso("AVANZA ATACANDO", "APRETA A Y HACE CLIC EN EL CARRIL: VAS Y PELEAS CON LO QUE CRUCES.", "A + LMB", () => () => yo.Orden == Orden.Avanzar),
            new Paso("EL GOLPE FINAL", "DA VOS EL ULTIMO GOLPE A UN SOLDADO ENEMIGO: PAGA ORO.", "RMB", () =>
            {
                int antes = yo.Ultimos;
                return () => yo.Ultimos > antes;
            }),
            new Paso("USA UNA HABILIDAD", "1 2 3 4 APUNTAN HACIA EL CURSOR. GASTAN MANA Y RECARGAN.", "1 2 3 4", () =>
            {
                var antes = (float[])yo.Esperas.Clone();
                return () =>
                {
                    for (int i = 0; i < 4; i++)
                    {
                        if (yo.Esperas[i] > antes[i] + 0.2f) return true;
                        antes[i] = yo.Esperas[i];
                    }
                    return false;
                };
            }),
            new Paso("COMPRA UN OBJETO", "VOLVE A TU BASE CON B Y ABRI LA TIENDA CON P.", "B P", () =>
            {
                int antes = yo.Objetos.Count;
                return () => yo.Objetos.Count > antes || yo.Objetos.Count >= DatosMoba.Casillas;
            }),
            new Paso("DERRIBA UNA TORRE", "CAEN EN ORDEN. PEGALE CUANDO TUS SOLDADOS ATAJAN SUS DISPAROS.", "RMB",
                () => () => sim.TorresDerribadas[(int)yo.Bando] > 0),
        });
    }
}
