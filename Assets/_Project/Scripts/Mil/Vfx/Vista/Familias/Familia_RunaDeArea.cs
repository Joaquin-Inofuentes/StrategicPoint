using System.Collections.Generic;
using SP.Mil.Fx.Modelo;

namespace SP.Mil.Fx.Vista
{
    // PILOTO: habilidad de area con sello, columnas y cintas. E: puntas, columnas, giro (vueltas), malla, anillos.
    [FamiliaMil("runa_de_area", "Habilidades")]
    public sealed class Familia_RunaDeArea : FamiliaFx
    {
        public override string Uso => "Habilidad de area MOBA: marca, carga y estalla";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float r = p.F("radio", 2.5f), carga = p.F("carga", 0.8f);
            string color = p.S("color", "arcano");
            pasos.Add(Sello("runa_suelo", color, r * 2f, carga + 0.8f));
            var chispas = Paso(TipoDePaso.Chorro, "Estrella", color, p.N("chispas", 60));
            chispas.Patron = "estrella"; chispas.Lados = p.N("puntas", 5); chispas.Radio = r; chispas.Velocidad = 1.2f; chispas.Abanico = 0.05f;
            chispas.Tamano = 0.16f; chispas.Vida = 0.8f; chispas.Duracion = carga;
            pasos.Add(chispas);
            var cintas = Cinta(p.S("camino", "helice"), color, r, 1.2f, p.N("cintas", 3));
            cintas.Alto = p.F("alto", 2f); cintas.Lados = p.N("vueltas", 1); cintas.Duracion = carga; cintas.Tamano = 0.12f;
            pasos.Add(cintas);
            if (p.N("columnas") > 0)
            {
                var m = Malla(p.S("malla", "columna"), color, r * 0.85f, 0.7f, p.N("columnas"));
                m.Tamano = 0.18f; m.Alto = p.F("alto", 2f); m.Retardo = carga;
                pasos.Add(m);
            }
            for (int i = 0; i < p.N("anillos", 1); i++)
            {
                var a = Fig("Anillo", color, r * (1f + 0.35f * i), 0.45f);
                a.Retardo = carga + i * 0.12f;
                pasos.Add(a);
            }
            var l = Luz(color, r * 3f, 0.4f, carga);
            pasos.Add(l);
        }
    }
}
