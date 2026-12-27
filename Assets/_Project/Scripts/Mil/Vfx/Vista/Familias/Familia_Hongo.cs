using System.Collections.Generic;
using SP.Mil.Fx.Modelo;

namespace SP.Mil.Fx.Vista
{
    // PILOTO: detonacion con columna y sombrero. E: columna (pisos), corona (particulas del sombrero), lados, anillos, brasas.
    [FamiliaMil("explosion_hongo", "Explosiones")]
    public sealed class Familia_Hongo : FamiliaFx
    {
        public override string Uso => "Detonacion grande: deposito de municion, bomba";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float r = p.F("radio", 2f), alto = p.F("alto", 3f);
            var bola = Paso(TipoDePaso.Bola, "Fuego", "fuego", p.N("bola", 40));
            bola.Radio = r * 0.3f; bola.Velocidad = r; bola.Tamano = r * 0.4f; bola.Vida = 0.6f;
            pasos.Add(bola);
            var columna = Paso(TipoDePaso.Chorro, "Humo", p.S("humo", "humo"), p.N("columna", 40));
            columna.Patron = "columna"; columna.Radio = r * 0.25f; columna.Alto = alto; columna.Velocidad = 0.6f; columna.Tamano = r * 0.35f;
            columna.Vida = 1.8f; columna.Duracion = 0.4f; columna.Retardo = 0.05f; columna.Subida = 0.5f;
            pasos.Add(columna);
            var corona = Paso(TipoDePaso.Corona, "Humo", p.S("humo", "humo"), p.N("corona", 36));
            corona.Patron = p.N("lados") >= 3 ? "poligono" : "aro"; corona.Lados = p.N("lados"); corona.Radio = r * p.F("sombrero", 0.6f); corona.Alto = 0f;
            corona.Velocidad = 0.7f; corona.Abanico = 0.2f; corona.Tamano = r * 0.4f; corona.Vida = 1.6f; corona.Retardo = 0.45f; corona.Subida = alto * 1.4f;
            corona.Arrastre = 0.5f;
            pasos.Add(corona);
            // Brasa que sigue encendida dentro del sombrero (opcional: sin "ardor" la ficha queda igual).
            if (p.N("ardor") > 0)
            {
                var f = Paso(TipoDePaso.Corona, "Fuego", "fuego", p.N("ardor"));
                f.Patron = corona.Patron; f.Lados = corona.Lados; f.Radio = corona.Radio * 0.85f; f.Velocidad = 0.5f; f.Abanico = 0.3f;
                f.Tamano = r * 0.26f; f.Vida = 1.1f; f.Retardo = 0.5f; f.Subida = corona.Subida; f.Arrastre = 0.5f;
                pasos.Add(f);
            }
            for (int i = 0; i < p.N("anillos", 1); i++)
            {
                var a = Fig("Anillo", "fuegoclaro", r * (1.4f + i * 0.7f), 0.5f);
                a.Retardo = i * 0.15f;
                pasos.Add(a);
            }
            if (p.N("brasas") > 0)
            {
                var b = Paso(TipoDePaso.Bola, "Chispa", "brasa", p.N("brasas"));
                b.Radio = 0.2f; b.Velocidad = r * 3f; b.Tamano = p.F("grano", 0.07f); b.Vida = 1.2f; b.Subida = 2f;
                pasos.Add(b);
            }
            pasos.Add(Sello("crater", "hollin", r * 1.6f, 2f));
            pasos.Add(Luz("fuego", r * 4f, 0.5f));
            pasos.Add(Sonido("explosion"));
        }
    }
}
