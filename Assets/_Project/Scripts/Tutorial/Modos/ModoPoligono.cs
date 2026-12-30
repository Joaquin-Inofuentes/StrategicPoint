using UnityEngine;
using SP.Bestiario;
using SP.Zombis.Olas;

namespace SP.Tutorial.Modos
{
    // POLIGONO del bestiario (BestiarioPoligono): un solo tipo, siempre vuelve, la escuadra no muere y no corren las olas.
    public static class ModoPoligono
    {
        public static void Iniciar(ArenaDeOlas a) =>
            Enganche.Mostrar(a, Crear(a), Esquina.IzquierdaAlMedio, 0f, () => BestiarioPoligono.Activo);

        public static PrimerosPasos Crear(ArenaDeOlas a)
        {
            bool Vivo() => a.Especiales.Exists(e => e is InfectadoDeBestiario && e.Salud.IsAlive);
            // Cuenta una baja cuando habia uno en pie y deja de haberlo.
            System.Func<bool> Baja()
            {
                bool habia = false;
                return () =>
                {
                    bool hay = Vivo();
                    if (hay) { habia = true; return false; }
                    return habia;
                };
            }
            return new PrimerosPasos("poligono", "POLIGONO", new[]
            {
                new Paso("LEE LA FICHA", "ARRIBA A LA DERECHA DICE COMO GANARLE. ESPERA A QUE APAREZCA.", "MOUSE",
                    () => () => Vivo()),
                new Paso("TOMA DISTANCIA", "MOVETE Y MIRA COMO SE ACERCA Y COMO AVISA ANTES DE PEGAR.", "W A S D", () =>
                {
                    var antes = a.Supervivientes[0].transform.position;
                    return () => (a.Supervivientes[0].transform.position - antes).magnitude > 3f;
                }),
                new Paso("BAJALO", "USA LA RESPUESTA DE LA FICHA.", "LMB", Baja),
                new Paso("OTRA VEZ", "VUELVE SOLO. PROBA HASTA QUE TE SALGA SIN QUE TE TOQUE.", "LMB", Baja),
            });
        }
    }
}
