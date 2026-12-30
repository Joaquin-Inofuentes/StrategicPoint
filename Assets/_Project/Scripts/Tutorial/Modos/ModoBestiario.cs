using SP.Bestiario;
using SP.Zombis.Olas;

namespace SP.Tutorial.Modos
{
    // BESTIARIO: la pantalla (familia, tipo, como ganarle) y la supervivencia con sus criaturas. Sigue de una escena a la otra.
    public static class ModoBestiario
    {
        public static void Iniciar(PantallaDeBestiario p) => Enganche.Mostrar(p, Crear(p, null), Esquina.DerechaAlMedio, 120f);

        public static void Iniciar(ArenaDeOlas a)
        {
            ReservaDeBestias.AlArmarLaArena(a.transform);   // la arena se esta armando: es el momento de armar las bestias
            if (a.Automatico) return;
            if (BestiarioPoligono.Activo) { ModoPoligono.Iniciar(a); return; }
            if (!BestiarioEnOlas.Activo) return;
            Enganche.Mostrar(a, Crear(null, a), Esquina.DerechaAlMedio, -20f, () => a.Estado != EstadoDeOlas.Terminada);
        }

        public static PrimerosPasos Crear(PantallaDeBestiario p, ArenaDeOlas a) => new PrimerosPasos("bestiario", "BESTIARIO", new[]
        {
            // Si se llego a las olas sin pasar por la lista, los pasos de la pantalla se dan por hechos.
            new Paso("ELEGÍ UNA FAMILIA", "LA COLUMNA DE LA IZQUIERDA AGRUPA POR FORMA DEL CUERPO.", "LMB", () =>
            {
                int antes = p != null ? p.Familia : 0;
                return () => a != null || p.Familia != antes;
            }),
            new Paso("ELEGÍ UN TIPO", "LEÉ COMO GANARLE: CADA UNO TIENE SU PUNTO DEBIL.", "LMB", () =>
            {
                var antes = p != null ? p.Elegida : null;
                return () => a != null || p.Elegida != antes;
            }),
            new Paso("PROBALOS EN OLAS", "TOCÁ JUGAR OLAS CON EL BESTIARIO.", "LMB",
                () => () => BestiarioEnOlas.Activo),
            new Paso("PREPARATE", "JUNTÁ ARMAS Y BARRICADAS: VA A LLEGAR LA OLA.", "W A S D E",
                () => () => a != null && a.Estado == EstadoDeOlas.Ola),
            new Paso("BAJÁ UNA CRIATURA", "USÁ LO QUE LEISTE. LAS DEL BESTIARIO SALEN ENTRE LA HORDA.", "LMB",
                () => () => a != null && a.Especiales.Exists(e => e is InfectadoDeBestiario && !e.Salud.IsAlive)),
            new Paso("SOBREVIVÍ LA OLA", "LIMPIALA ENTERA. LAS CHAPAS PAGAN ARREGLOS Y MUNICION.", "LMB E",
                () => () => a != null && a.Superadas > 0),
        }, reanudable: true);
    }
}
