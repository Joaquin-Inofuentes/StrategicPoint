using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace SP.Mil.Geo.Modelo
{
    public enum ClaseGeo { Prop, Estructura, Vegetacion, Roca, Modular }

    // Una geometría de entorno descrita solo con datos. Inmutable.
    public sealed class FichaGeo : IFichaMil
    {
        public string Id { get; }
        public string Familia { get; }
        public int Semilla { get; }
        public string Firma { get; }
        public IReadOnlyList<string> Etiquetas { get; }
        public ClaseGeo Clase { get; }
        public string Grupo { get; }
        public string Bioma { get; }
        public string Paleta { get; }
        public float Ancho { get; }
        public float Alto { get; }
        public float Fondo { get; }
        public bool Solida { get; }
        public bool Cobertura { get; }
        public IReadOnlyDictionary<string, string> E { get; }
        public IReadOnlyDictionary<string, string> D { get; }
        public IReadOnlyDictionary<string, string> C { get; }

        public FichaGeo(string id, string familia, string grupo, int semilla, ClaseGeo clase, string bioma, bool solida, bool cobertura,
            IReadOnlyDictionary<string, string> e, IReadOnlyDictionary<string, string> d, IReadOnlyDictionary<string, string> c, IReadOnlyList<string> etiquetas)
        {
            Id = id; Familia = familia; Grupo = grupo; Semilla = semilla; Clase = clase; Bioma = bioma; Solida = solida; Cobertura = cobertura;
            E = e; D = d; C = c; Etiquetas = etiquetas;
            Paleta = c.TryGetValue("paleta", out var p) ? p : "";
            Ancho = F("ancho", 1f); Alto = F("alto", 1f); Fondo = F("fondo", 1f);
            Firma = familia + "|" + string.Join(";", e.Keys.OrderBy(k => k, StringComparer.Ordinal).Select(k => k + "=" + e[k]));
        }

        bool Buscar(string clave, out string v) => E.TryGetValue(clave, out v) || D.TryGetValue(clave, out v) || C.TryGetValue(clave, out v);

        public string S(string clave, string porDefecto = "") => Buscar(clave, out var v) ? v : porDefecto;
        public int I(string clave, int porDefecto = 0) => Buscar(clave, out var v) && int.TryParse(v, NumberStyles.Integer, CultureInfo.InvariantCulture, out var i) ? i : porDefecto;
        public float F(string clave, float porDefecto = 0f) => Buscar(clave, out var v) && float.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out var f) ? f : porDefecto;
        public bool B(string clave, bool porDefecto = false) => Buscar(clave, out var v) ? v == "1" || v == "si" || v == "true" : porDefecto;
    }
}
