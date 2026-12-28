using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    [FamiliaMil("grito_de_guerra", "Habilidades de area")]
    public sealed class Familia_GritoDeGuerra : FamiliaFx
    {
        public override string Uso => "Grito de guerra: onda que anima aliados o amedrenta enemigos en sectores o arcos";


        PasoFx Arco(List<PasoFx> pasos, string capa, string color, int n, float r, float centro, float abertura, float vel, float retardo, float y = 0.3f)
        {
            var a = Paso(TipoDePaso.Corona, capa, color, n);
            a.Patron = "abanico"; a.Radio = r; a.Abanico = abertura; a.Giro = centro; a.Lados = 0; a.Velocidad = vel; a.Tamano = 0.2f; a.Vida = 0.7f;
            a.Retardo = retardo; a.Alto = y; a.Arrastre = 0.3f;
            pasos.Add(a);
            return a;
        }

        // "abanico": arco de Abanico vueltas centrado en Giro (0.25 = al frente), a la altura Alto.
        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            if (p.Patron != "abanico") { base.Repartir(p, i, n, ref azar, out pos, out vel); return; }
            var d = Plano((p.Giro + ((i + 0.5f) / n - 0.5f) * p.Abanico) * Tau);
            pos = d * p.Radio + new Vector3(0f, p.Alto, 0f);
            vel = d * p.Velocidad * azar.Entre(0.92f, 1.08f);
        }

        static PasoFx Sector(List<PasoFx> pasos, string color, float r, float centro, float angulo, float retardo)
        {
            var s = Fig("Sector", color, r, 0.55f);
            s.Giro = centro; s.Abanico = angulo / 120f; s.Retardo = retardo;
            pasos.Add(s);
            return s;
        }

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float r = p.F("radio", 3f);
            string c = p.S("color", "naranja");
            int ondas = p.N("ondas", 3);
            switch (p.S("forma", "cono"))
            {
                case "cono":
                    Sector(pasos, c, r, 0.25f, 60f, 0f);
                    for (int k = 0; k < ondas; k++) Arco(pasos, "Raya", c, 22, 0.4f, 0.25f, 0.17f, r * 1.7f, k * 0.18f, 0.9f);
                    break;
                case "circular":
                    for (int k = 0; k < ondas; k++) { var a = Fig("Anillo", c, r * (0.6f + 0.25f * k), 0.6f); a.Retardo = k * 0.2f; pasos.Add(a); }
                    Arco(pasos, "Polvo", "polvo", 60, 0.3f, 0f, 1f, r * 1.3f, 0f, 0.1f);
                    break;
                case "tridente":
                    for (int k = 0; k < 3; k++)
                    {
                        float g = 0.25f + k / 3f;
                        Sector(pasos, c, r, g, 45f, 0f);
                        for (int j = 0; j < ondas; j++) Arco(pasos, "Chispa", c, 12, 0.5f, g, 0.12f, r * (1f + 0.45f * j), j * 0.1f);
                    }
                    break;
                case "doble_frente":
                    for (int k = 0; k < ondas; k++)
                    {
                        Arco(pasos, "Luna", c, 20, r * 0.25f, 0.25f, 0.35f, r * 1.1f, k * 0.25f, 0.6f);
                        Arco(pasos, "Luna", c, 20, r * 0.25f, 0.75f, 0.35f, r * 1.1f, k * 0.25f + 0.12f, 0.6f);
                    }
                    break;
                case "megafono":
                    for (int k = 0; k < ondas + 2; k++)
                    {
                        var a = Cinta("arco", c, r * (0.2f + 0.2f * k), 0.5f, 1);
                        a.Abanico = 0.28f; a.Giro = 0.25f; a.Alto = 0.4f + 0.45f * k; a.Subida = 0.3f; a.Retardo = k * 0.14f; a.Tamano = 0.16f;
                        pasos.Add(a);
                    }
                    Arco(pasos, "Brillo", c, 24, 0.2f, 0.25f, 0.2f, r * 0.8f, 0f, 1.2f).Subida = r * 0.5f;
                    break;
                case "estallido":
                {
                    var e = Paso(TipoDePaso.Corona, "Raya", c, 98);
                    e.Patron = "cruz"; e.Lados = p.N("puntas", 7); e.Radio = r * 0.9f; e.Velocidad = r * 0.8f; e.Abanico = 0f; e.Tamano = 0.18f; e.Vida = 0.6f; e.Arrastre = 0.3f;
                    pasos.Add(e);
                    var s = Sello("grieta", c, r, 1f); pasos.Add(s);
                    break;
                }
                case "rugido_espiral":
                    for (int k = 0; k < ondas; k++)
                    {
                        var a = Cinta("espiral", c, r, 0.9f, 1);
                        a.Lados = 2; a.Giro = k / (float)ondas; a.Alto = 1.4f; a.Duracion = 0.45f; a.Tamano = 0.18f;
                        pasos.Add(a);
                    }
                    break;
                case "estandarte":
                {
                    var cup = Fig("Cupula", c, r * 0.7f, 0.7f); cup.Retardo = 0.25f; pasos.Add(cup);
                    var col = Paso(TipoDePaso.Chorro, "Raya", c, 70);
                    col.Patron = "punto"; col.Velocidad = 6f; col.Abanico = 0.04f; col.Duracion = 0.45f; col.Vida = 0.6f; col.Tamano = 0.22f;
                    pasos.Add(col);
                    var m = Malla("cono", c, r * 0.25f, 0.8f); m.Alto = r * 1.2f; pasos.Add(m);
                    break;
                }
                case "punta_de_lanza":
                    for (int k = -1; k <= 1; k += 2)
                    {
                        var a = Cinta("radial", c, r * 1.3f, 0.9f, 1);
                        a.Giro = 0.25f + k * 0.06f; a.Alto = 0.2f; a.Duracion = 0.3f; a.Tamano = 0.2f;
                        pasos.Add(a);
                    }
                    for (int j = 0; j < ondas; j++) Arco(pasos, "Triangulo", c, 8 + j * 4, r * (0.3f + 0.35f * j), 0.25f, 0.12f, 1.2f, j * 0.2f, 0.4f);
                    break;
                default:    // barrido: sectores encadenados
                {
                    int n = p.N("sectores", 4);
                    for (int k = 0; k < n; k++)
                    {
                        float g = k / (float)(n + 1);
                        Sector(pasos, c, r * (0.55f + 0.45f * k / n), g, 55f, k * 0.22f);
                        Arco(pasos, "Estrella", c, 10, r * 0.4f, g, 0.13f, r * 0.9f, k * 0.22f);
                    }
                    break;
                }
            }
            pasos.Add(Luz(c, r * 2f, 0.35f));
            pasos.Add(Sonido("grito"));
        }
    }
}
