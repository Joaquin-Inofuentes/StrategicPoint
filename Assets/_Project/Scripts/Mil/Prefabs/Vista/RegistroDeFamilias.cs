using System;
using System.Collections.Generic;
using System.Reflection;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Familias descubiertas por reflexion: no hay registro central que editar.
    public static class RegistroDeFamilias
    {
        static Dictionary<string, (FamiliaMilAttribute datos, IFamiliaDePieza familia)> todas;

        public static IReadOnlyDictionary<string, (FamiliaMilAttribute datos, IFamiliaDePieza familia)> Todas
        {
            get
            {
                if (todas != null) return todas;
                todas = new Dictionary<string, (FamiliaMilAttribute, IFamiliaDePieza)>(StringComparer.Ordinal);
                foreach (var t in typeof(RegistroDeFamilias).Assembly.GetTypes())
                {
                    if (t.IsAbstract || !typeof(IFamiliaDePieza).IsAssignableFrom(t)) continue;
                    var a = t.GetCustomAttribute<FamiliaMilAttribute>();
                    if (a != null) todas[a.Nombre] = (a, (IFamiliaDePieza)Activator.CreateInstance(t));
                }
                return todas;
            }
        }

        public static PlanoDePieza Planear(FichaDePieza f, int lod = 0)
        {
            if (f == null || !Todas.TryGetValue(f.Familia, out var x)) return null;
            var c = new ConstructorDePieza(f.Semilla, lod);
            x.familia.Armar(f, c, lod);
            return c.Cerrar();
        }
    }
}
