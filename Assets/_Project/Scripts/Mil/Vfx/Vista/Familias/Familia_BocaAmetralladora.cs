using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Rafaga pulsada con casquillos. Y es el eje del canon. E: pulsos, montaje, expulsion, fogonazo, trazadora, humo, eslabones.
    [FamiliaMil("boca_ametralladora", "Bocas de fuego")]
    public sealed class Familia_BocaAmetralladora : FamiliaFx
    {
        public override string Uso => "Rafaga de ametralladora con casquillos";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            int pulsos = p.N("pulsos", 6);
            float cadencia = p.F("cadencia", 0.09f), largo = p.F("largo", 1f), sep = p.F("separacion", 0.5f);
            string montaje = p.S("montaje", "simple");
            var bocas = new List<Vector3>();
            switch (montaje)
            {
                case "gemela": bocas.Add(new Vector3(-sep, 0f, 0f)); bocas.Add(new Vector3(sep, 0f, 0f)); break;
                case "cuadruple": for (int i = 0; i < 4; i++) bocas.Add(Plano((i + 0.5f) * Tau / 4f) * sep); break;
                case "rotativa": for (int i = 0; i < 6; i++) bocas.Add(Plano(i * Tau / 6f) * sep); break;
                default: bocas.Add(Vector3.zero); break;
            }
            for (int k = 0; k < pulsos; k++)
            {
                float t = k * cadencia;
                // la rotativa dispara un tubo por pulso; las gemelas alternan si se pide
                int primera = 0, ultima = bocas.Count;
                if (montaje == "rotativa" || p.B("alterna")) { primera = k % bocas.Count; ultima = primera + 1; }
                for (int b = primera; b < ultima; b++)
                {
                    var f = Paso(TipoDePaso.Chorro, "Fuego", "fuego", 10);
                    f.Forma = p.S("fogonazo", "lengua"); f.Radio = largo; f.Alto = bocas[b].x; f.Giro = bocas[b].z; f.Velocidad = 1.5f; f.Tamano = 0.25f; f.Vida = 0.22f; f.Retardo = t;
                    pasos.Add(f);
                    var n = Paso(TipoDePaso.Bola, "Brillo", "fuegoclaro", 1);
                    n.Patron = "boca"; n.Alto = bocas[b].x; n.Giro = bocas[b].z; n.Velocidad = 0f; n.Tamano = 0.4f; n.Vida = 0.18f; n.Retardo = t;
                    pasos.Add(n);
                }
            }
            var casq = Paso(TipoDePaso.Chorro, "Esquirla", "laton", pulsos * p.N("casquillos", 2));
            casq.Forma = p.S("expulsion", "derecha"); casq.Velocidad = p.F("fuerza", 2.5f); casq.Radio = montaje == "simple" ? 0.05f : sep;
            casq.Tamano = 0.11f; casq.Vida = 0.5f; casq.Duracion = pulsos * cadencia; casq.Pulsos = pulsos;
            pasos.Add(casq);
            if (p.B("eslabones"))
            {
                var e = Paso(TipoDePaso.Chorro, "Cuadro", "metal", pulsos * 2);
                e.Forma = "izquierda"; e.Velocidad = 1.2f; e.Radio = 0.05f; e.Tamano = 0.09f; e.Vida = 0.5f; e.Duracion = pulsos * cadencia; e.Pulsos = pulsos;
                pasos.Add(e);
            }
            if (p.N("trazadora") > 0)
            {
                var z = Paso(TipoDePaso.Chorro, "Raya", p.S("color", "amarillo"), p.N("trazadora"));
                z.Forma = "traza"; z.Radio = p.F("traza", largo * 3f); z.Velocidad = p.F("veltraza", 12f); z.Tamano = p.F("grosortraza", 0.14f); z.Vida = 0.25f; z.Duracion = pulsos * cadencia; z.Pulsos = pulsos;
                pasos.Add(z);
            }
            var humo = Paso(TipoDePaso.Chorro, "Humo", "humoclaro", p.N("humo", 14));
            humo.Forma = p.S("humoforma", "reguero"); humo.Radio = largo; humo.Velocidad = 0.6f; humo.Tamano = 0.13f; humo.Vida = 0.5f;
            humo.Duracion = pulsos * cadencia; humo.Retardo = 0.05f; humo.Arrastre = 0.4f;
            pasos.Add(humo);
            var luz = Luz("fuegoclaro", 3f, 0.08f);
            luz.Duracion = pulsos * cadencia; luz.Pulsos = pulsos;
            pasos.Add(luz);
            pasos.Add(Sonido("rafaga"));
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            float u = (i + 0.5f) / n, L = p.Radio, a = azar.U() * Tau;
            var boca = new Vector3(p.Alto, 0f, p.Giro);
            float x = azar.U();
            if (p.Patron == "boca") { pos = boca + new Vector3(0f, 0.1f, 0f); vel = Vector3.zero; return; }
            switch (p.Forma)
            {
                case "lengua": pos = boca + new Vector3(0f, L * u, 0f) + Plano(a) * (0.1f * L * (1f - u)); break;
                case "estrella": pos = boca + Plano((i % 4) * Tau / 4f) * (L * 0.6f * (i / 4 + 1f) * 0.5f); break;
                case "horquilla": pos = boca + new Vector3((i % 2 == 0 ? 1f : -1f) * L * u * 0.8f, L * u * 0.7f, 0f); break;
                case "bola": pos = boca + azar.EnEsfera() * (L * 0.3f) + new Vector3(0f, L * 0.3f, 0f); break;
                case "derecha":
                case "izquierda":
                case "abajo":
                case "ambos":
                case "atras":
                case "arriba":
                {
                    float lado = p.Forma == "izquierda" ? -1f : p.Forma == "ambos" ? (i % 2 == 0 ? 1f : -1f) : 1f;
                    var d = p.Forma == "abajo" ? new Vector3(0.15f, 0f, 1f) : p.Forma == "atras" ? new Vector3(0.3f, -1f, -0.5f) :
                        p.Forma == "arriba" ? new Vector3(0.2f, 0f, -1.3f) : new Vector3(lado, -0.25f, -0.6f);
                    pos = new Vector3(lado * p.Radio, -0.25f, 0f);
                    vel = (d + azar.EnEsfera() * 0.25f) * p.Velocidad;
                    return;
                }
                case "traza": pos = new Vector3(0f, L * x, 0f); vel = new Vector3(0f, p.Velocidad, 0f); return;
                case "reguero": pos = new Vector3(0f, L * x, 0f) + azar.EnEsfera() * 0.1f; vel = new Vector3(0f, p.Velocidad, 0f); return;
                case "copete": pos = new Vector3(0f, L * 0.7f, 0f) + azar.EnEsfera() * (0.35f * L); vel = new Vector3(0f, 0.3f, -1f) * p.Velocidad; return;
                case "cortina": pos = new Vector3((x * 2f - 1f) * L, L * 0.5f, 0f); vel = new Vector3(0f, p.Velocidad, 0f); return;
                case "remolino": pos = Plano(x * Tau) * (L * 0.5f) + new Vector3(0f, L * x, 0f); vel = Plano(x * Tau + 1.57f) * p.Velocidad; return;
                default: base.Repartir(p, i, n, ref azar, out pos, out vel); return;
            }
            vel = new Vector3(0f, p.Velocidad, 0f);
        }
    }
}
