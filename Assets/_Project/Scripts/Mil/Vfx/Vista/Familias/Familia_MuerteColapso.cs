using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // El cuerpo se desmorona en polvo donde estaba. E: modo (plomo|talado|rodillas|ceniza|bestia|armadura|remolino|coloso|partido|yacente).
    // En los pasos propios: Patron = clase:, Forma = modo.
    [FamiliaMil("muerte_colapso", "Muertes, apariciones e infeccion")]
    public sealed class Familia_MuerteColapso : FamiliaFx
    {
        public override string Uso => "Muerte sin sangre: el cuerpo cae hecho polvo en su sitio";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            string modo = p.S("modo", "plomo");
            float r = p.F("radio", 1f), alto = p.F("alto", 1.8f);

            var caida = Paso(TipoDePaso.Chorro, p.S("capa", "Polvo"), p.S("color", "polvo"), p.N("granos", 140));
            caida.Patron = "c:"; caida.Forma = modo; caida.Radio = r; caida.Alto = alto; caida.Velocidad = p.F("vel", 1f);
            caida.Tamano = p.F("grano", 0.14f); caida.Vida = 0.7f; caida.Gravedad = 0.3f;
            caida.Duracion = p.F("dur", 0.4f); caida.Pulsos = p.N("fases", 1);
            pasos.Add(caida);

            var nube = Paso(TipoDePaso.Chorro, "Polvo", p.S("color", "polvo"), p.N("nube", 45));
            nube.Patron = "n:"; nube.Forma = modo; nube.Radio = r; nube.Alto = alto; nube.Velocidad = p.F("onda", 1.2f);
            nube.Tamano = 0.28f; nube.Vida = 1.3f; nube.Arrastre = 0.35f; nube.Retardo = p.F("golpe", 0.45f); nube.Duracion = 0.2f;
            pasos.Add(nube);

            if (p.N("restos") > 0)
            {
                var e = Paso(TipoDePaso.Chorro, "Esquirla", p.S("material", "piedra"), p.N("restos"));
                e.Patron = "r:"; e.Forma = modo; e.Radio = r; e.Alto = alto; e.Velocidad = 2.5f; e.Tamano = 0.12f; e.Vida = 0.9f; e.Retardo = 0.15f;
                pasos.Add(e);
            }
            if (p.B("aro"))
            {
                var a = Fig("Anillo", "polvo", r * 1.8f, 0.6f);
                a.Retardo = p.F("golpe", 0.45f);
                pasos.Add(a);
            }
            if (modo == "remolino")
            {
                var c = Cinta("embudo", "tierra", r, 1f, 3);
                c.Alto = alto; c.Duracion = 0.6f;
                pasos.Add(c);
            }
            var huella = Sello(p.S("huella", "charco"), "tierra", r * 1.5f, 1.6f);
            huella.Retardo = 0.3f;
            pasos.Add(huella);
            pasos.Add(Sonido("colapso"));
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            if (p.Patron != "c:" && p.Patron != "n:" && p.Patron != "r:") { base.Repartir(p, i, n, ref azar, out pos, out vel); return; }
            char clase = p.Patron[0];
            var e = azar.EnEsfera();
            float u = (i + 0.5f) / n, h = (i * 0.618034f) % 1f, r = p.Radio, alto = p.Alto, v = p.Velocidad * azar.Entre(0.6f, 1.2f);
            var plano = Plano(azar.U() * Tau);
            pos = new Vector3(e.x * 0.25f, h * alto, e.z * 0.18f);
            vel = new Vector3(e.x * 0.3f, -v, e.z * 0.3f);
            if (clase == 'n') { pos = plano * (r * 0.25f) + new Vector3(0f, 0.12f, 0f); vel = (plano + new Vector3(0f, 0.15f, 0f)) * v; }
            if (clase == 'r') { pos = new Vector3(0f, azar.U() * alto * 0.7f, 0f) + e * 0.15f; vel = (plano + new Vector3(0f, 0.6f, 0f)) * v; }
            switch (p.Forma)
            {
                case "talado":
                    // El cuerpo gira sobre los pies hacia +X.
                    if (clase == 'c') { pos = new Vector3(e.x * 0.15f, h * alto, e.z * 0.15f); vel = new Vector3(h * alto * 1.7f * v, -h * alto * v * 0.6f, 0f); }
                    else { pos.x += alto * 0.9f; if (clase == 'n') vel.x *= 0.4f; }
                    break;
                case "rodillas":
                    if (clase == 'c')
                    {
                        bool piernas = u < 0.4f;
                        float y = piernas ? h * alto * 0.45f : alto * (0.45f + h * 0.55f);
                        pos = new Vector3(e.x * (piernas ? 0.2f : 0.4f), y, e.z * 0.2f);
                        vel = piernas ? new Vector3(-v * 0.9f, -0.2f, e.z * 0.3f) : new Vector3(v * 0.5f, -v * 0.3f, v * 1.1f);
                    }
                    break;
                case "ceniza":
                {
                    // Estatua que se deshace desde la cabeza y apila un cono.
                    float y = (1f - u) * alto;
                    if (clase == 'c') { pos = new Vector3(e.x * 0.22f, y, e.z * 0.22f); vel = new Vector3(pos.x * 1.5f, -y * 0.9f * v, pos.z * 1.5f); }
                    if (clase == 'n') { float q = u; pos = Plano(i * Aureo) * (r * 0.7f * q) + new Vector3(0f, (1f - q) * r * 0.6f, 0f); vel = Plano(i * Aureo) * 0.15f; }
                    break;
                }
                case "bestia":
                    if (clase == 'c') { pos = new Vector3((h * 2f - 1f) * r * 1.3f, alto * 0.45f + e.y * 0.25f, e.z * 0.3f); if (u < 0.3f) pos = new Vector3((i % 2 == 0 ? -r : r) * 0.8f + e.x * 0.1f, h * alto * 0.4f, e.z * 0.3f); vel = new Vector3(e.x * 0.3f, -v * 0.5f, e.z * 0.8f); }
                    else if (clase == 'n') { pos = new Vector3((u * 2f - 1f) * r * 1.3f, 0.12f, 0f); vel = new Vector3(e.x * 0.2f, 0.15f, (i % 2 == 0 ? -1f : 1f)) * v; }
                    break;
                case "armadura":
                    if (clase == 'r') { pos = new Vector3(e.x * 0.3f, alto * (0.4f + 0.6f * h), e.z * 0.3f); vel = (Plano(u * Tau) * 1.2f + new Vector3(0f, 0.5f, 0f)) * v; }
                    break;
                case "remolino":
                {
                    float a = i * Aureo;
                    if (clase == 'c') { pos = Plano(a) * (r * (0.2f + h)) + new Vector3(0f, h * alto * 0.5f, 0f); var t = new Vector3(-Mathf.Sin(a), 0f, Mathf.Cos(a)); vel = (t * 1.8f - Plano(a) * 0.9f) * v + new Vector3(0f, -0.3f, 0f); }
                    else if (clase == 'n') { pos = Plano(a) * (r * 1.2f) + new Vector3(0f, 0.1f, 0f); vel = -Plano(a) * v; }
                    break;
                }
                case "coloso":
                    if (clase == 'c') { pos = new Vector3(e.x * r * 0.8f, h * alto, e.z * r * 0.5f); vel = new Vector3(pos.x * 0.6f, -v * 2f, pos.z * 0.6f); }
                    else if (clase == 'n') { pos = plano * r + new Vector3(0f, 0.2f + azar.U() * 0.5f, 0f); vel = plano * (v * 2f); }
                    break;
                case "partido":
                {
                    float lado = i % 2 == 0 ? -1f : 1f;
                    if (clase == 'c') { pos = new Vector3(lado * 0.15f, h * alto, e.z * 0.15f); vel = new Vector3(lado * v * (0.4f + h * 1.6f), -v * h, e.z * 0.2f); }
                    else { pos = new Vector3(lado * r * 1.3f, clase == 'r' ? alto * 0.3f : 0.15f, 0f) + e * 0.2f; if (clase == 'n') vel = new Vector3(e.x, 0.6f, e.z) * (v * 0.5f); }
                    break;
                }
                case "yacente":
                    // Ya en el suelo: se hunde a tramos de un extremo al otro.
                    pos = new Vector3((u * 2f - 1f) * r * 1.4f + e.x * 0.1f, clase == 'c' ? 0.4f + e.y * 0.15f : 0.1f, e.z * 0.3f);
                    vel = clase == 'c' ? new Vector3(0f, -v * 0.3f, e.z * 0.3f) : new Vector3(e.x * 0.2f, 1f, e.z * 0.3f) * (v * 0.6f);
                    break;
            }
        }

        protected override Vector3 Camino(PasoFx p, int copia, float t)
        {
            if (p.Forma != "embudo") return base.Camino(p, copia, t);
            float a = copia * Tau / Mathf.Max(1, p.Cuenta) + t * Tau * 1.5f;
            return Plano(a) * (p.Radio * (1.4f - 1.2f * t)) + new Vector3(0f, p.Alto * 0.7f * (1f - t), 0f);
        }
    }
}
