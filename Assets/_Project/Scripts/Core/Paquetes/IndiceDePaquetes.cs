using System;
using System.Collections.Generic;

namespace SP.Core
{
    // Que hay en cada archivo que se baja aparte en la version web. Lo escribe el build (PaquetesEnWeb) y lo lee PaquetesWeb.
    [Serializable]
    public sealed class IndiceDePaquetes
    {
        [Serializable] public sealed class Paquete { public string nombre, archivo; public long bytes; public bool deFondo; public List<string> carpetas = new List<string>(); }
        [Serializable] public sealed class Nivel { public string escena; public List<string> paquetes = new List<string>(); }

        public List<Paquete> paquetes = new List<Paquete>();
        public List<Nivel> niveles = new List<Nivel>();

        public Paquete Por(string nombre) => paquetes.Find(p => p.nombre == nombre);
        public Nivel De(string escena) => niveles.Find(n => n.escena == escena);

        // El paquete que trae un recurso ("Audio/Voces/v_01"): gana la carpeta mas larga. Nulo = viaja con el arranque.
        public Paquete DelRecurso(string ruta)
        {
            Paquete mejor = null; int largo = -1;
            foreach (var p in paquetes)
                foreach (var c in p.carpetas)
                    if (c.Length > largo && ruta.StartsWith(c, StringComparison.OrdinalIgnoreCase)) { mejor = p; largo = c.Length; }
            return mejor;
        }
    }
}
