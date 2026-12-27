using System.Collections.Generic;
using SP.Mil.Fx.Modelo;

namespace SP.Mil.Fx.Vista
{
    // PILOTO y plantilla: chispazo contra chapa. E: brazos (abanicos de chispas), patron, onda (0/1), esquirlas.
    [FamiliaMil("impacto_metal", "Impactos")]
    public sealed class Familia_ImpactoMetal : FamiliaFx
    {
        public override string Uso => "Impacto de bala o metralla contra metal";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float r = p.F("radio", 0.4f), v = p.F("vel", 6f);
            var chispas = Paso(TipoDePaso.Chorro, "Chispa", p.S("color", "chispa"), p.N("chispas", 30));
            chispas.Patron = p.S("patron", "aro"); chispas.Lados = p.N("brazos", 5);
            chispas.Radio = r * 0.2f; chispas.Velocidad = v; chispas.Abanico = p.F("abanico", 0.4f); chispas.Tamano = 0.05f; chispas.Vida = 0.45f;
            pasos.Add(chispas);
            if (p.N("esquirlas") > 0)
            {
                var e = Paso(TipoDePaso.Bola, "Esquirla", "metal", p.N("esquirlas"));
                e.Radio = 0.1f; e.Velocidad = v * 0.5f; e.Tamano = 0.09f; e.Vida = 0.8f; e.Subida = 1.5f;
                pasos.Add(e);
            }
            if (p.B("onda")) pasos.Add(Fig("Anillo", "fuegoclaro", r * 1.5f, 0.3f));
            var brillo = Paso(TipoDePaso.Chorro, "Brillo", "fuegoclaro", 1);
            brillo.Velocidad = 0f; brillo.Tamano = r; brillo.Vida = 0.12f;
            pasos.Add(brillo);
            if (p.B("luz")) pasos.Add(Luz("fuegoclaro", 3f, 0.15f));
        }
    }
}
