using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace SP.Mil.Piezas.Modelo
{
    public enum ClaseDePieza { Arma, Vehiculo, Interactuable, Destructible, Objetivo, Desplegable }

    // Ficha inmutable de una pieza. Fila: id|semilla|E:clave=valor;...|D:clave=valor;...|C:clave=valor;...|etiquetas
    public sealed class FichaDePieza : IFichaMil
    {
        public string Id { get; }
        public string Familia { get; }
        public int Semilla { get; }
        public string Firma { get; }
        public IReadOnlyList<string> Etiquetas { get; }
        public ClaseDePieza Clase { get; }
        public string Paleta { get; }
        public IReadOnlyDictionary<string, string> E { get; }
        public IReadOnlyDictionary<string, string> D { get; }
        public IReadOnlyDictionary<string, string> C { get; }

        public FichaDePieza(string id, string familia, int semilla, ClaseDePieza clase,
            IReadOnlyDictionary<string, string> e, IReadOnlyDictionary<string, string> d, IReadOnlyDictionary<string, string> c, IReadOnlyList<string> etiquetas)
        {
            Id = id; Familia = familia; Semilla = semilla; Clase = clase; E = e; D = d; C = c; Etiquetas = etiquetas;
            Paleta = c.TryGetValue("paleta", out var p) ? p : "Oliva";
            Firma = familia + "|" + string.Join(";", e.Keys.OrderBy(k => k, StringComparer.Ordinal).Select(k => k + "=" + e[k]));
        }

        // ---- lectura de parametros: busca en E, despues en D, despues en C ----
        public string Texto(string clave, string def = "")
        {
            if (E.TryGetValue(clave, out var v)) return v;
            if (D.TryGetValue(clave, out v)) return v;
            return C.TryGetValue(clave, out v) ? v : def;
        }
        public bool Tiene(string clave) => E.ContainsKey(clave) || D.ContainsKey(clave) || C.ContainsKey(clave);
        public float Num(string clave, float def)
        {
            var t = Texto(clave, null);
            return t != null && float.TryParse(t, NumberStyles.Float, CultureInfo.InvariantCulture, out var f) && !float.IsNaN(f) && !float.IsInfinity(f) ? f : def;
        }
        public int Entero(string clave, int def) => (int)Math.Round(Num(clave, def));
        public bool Si(string clave) { var t = Texto(clave, "0"); return t == "1" || t == "si" || t == "true"; }
    }
}
