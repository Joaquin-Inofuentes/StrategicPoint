using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Gotas ritmicas desde el techo. E: disposicion, fuentes, gotas, salpica (corona|surtidor|anillo|burbujas|niebla), charco, chorro, sesgo.
    [FamiliaMil("gotera", "Entorno vivo e interactuables")]
    public sealed class Familia_Gotera : FamiliaFx
    {
        public override string Uso => "Techo que gotea: cuevas, bunkers, canerias rotas";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float h = p.F("alto", 2.5f), r = p.F("radio", 1f), periodo = p.F("periodo", 0.6f), desfase = p.F("desfase"), sesgo = p.F("sesgo");
            string disp = p.S("disposicion", "una"), salpica = p.S("salpica", "corona"), agua = p.S("color", "agua");
            int fuentes = p.N("fuentes", 1), gotas = p.N("gotas", 3), chorro = p.N("chorro", 1);
            float caida = Mathf.Sqrt(2f * h / 9.81f);

            PasoFx Nuevo(string capa, string patron, int porFuente, float retardo)
            {
                var s = Paso(TipoDePaso.Chorro, capa, agua, fuentes * porFuente);
                s.Patron = patron + ":" + disp; s.Lados = fuentes; s.Radio = r; s.Alto = h; s.Retardo = retardo;
                if (desfase > 0f && fuentes > 1) { s.Pulsos = fuentes; s.Duracion = desfase * fuentes; }
                pasos.Add(s);
                return s;
            }

            for (int g = 0; g < gotas; g++)
            {
                float t = g * periodo;
                var gota = Nuevo("Gota", "gota", chorro * 3, t);
                gota.Tamano = p.F("grosor", 0.2f); gota.Vida = caida * 1.1f; gota.Velocidad = sesgo;
                float golpe = t + caida;
                if (salpica == "corona")
                {
                    var s = Nuevo("Gota", "corona", 8, golpe);
                    s.Tamano = 0.11f; s.Vida = 0.6f; s.Velocidad = p.F("fuerza", 1.6f);
                }
                else if (salpica == "surtidor")
                {
                    var s = Nuevo("Gota", "surtidor", 7, golpe);
                    s.Tamano = 0.11f; s.Vida = 0.7f; s.Velocidad = p.F("fuerza", 3f);
                }
                else if (salpica == "burbujas")
                {
                    var s = Nuevo("Burbuja", "burbuja", 6, golpe);
                    s.Tamano = 0.24f; s.Vida = 1.2f; s.Velocidad = 0.5f;
                }
                else if (salpica == "niebla")
                {
                    var s = Nuevo("Niebla", "niebla", 5, golpe);
                    s.Tamano = 0.6f; s.Vida = 1.4f; s.Velocidad = 0.6f; s.Paleta = "humoclaro";
                }
                if (salpica == "anillo" || p.B("ondas"))
                    for (int j = 0; j < fuentes; j++)
                    {
                        var o = Fig("Anillo", agua, p.F("onda", 0.5f), 1f, 1);
                        o.Retardo = golpe + j * desfase;
                        // Con varias fuentes, un anillo en cada una (Giro lleva la separacion; la figura mide 0.4 * Radio).
                        if (fuentes > 1) { o.Patron = "fuente:" + disp; o.Cuenta = fuentes; o.Giro = r; o.Radio = p.F("onda", 0.5f) * 2.5f; j = fuentes; }
                        pasos.Add(o);
                    }
            }
            if (p.B("charco"))
            {
                var c = Sello("charco", agua == "agua" ? "aguaoscura" : agua, p.F("charcotam", 1f), gotas * periodo + 0.6f, p.N("charcos", 1));
                c.Retardo = caida; c.Patron = "fuente:" + disp; c.Radio = r; c.Giro = r;
                pasos.Add(c);
            }
            if (p.B("techo"))
            {
                var m = Sello("quemadura", "aguaoscura", r * 1.4f, gotas * periodo + caida);
                pasos.Add(m);
                var cano = Malla("toro", "metal", r * 0.6f, gotas * periodo + caida);
                cano.Subida = 0.001f; cano.Alto = 0.3f;
                pasos.Add(cano);
            }
            pasos.Add(Sonido("gota", caida));
        }

        static Vector3 Fuente(string disp, int j, int n, float r)
        {
            switch (disp)
            {
                case "hilera": return new Vector3((n <= 1 ? 0f : j / (n - 1f) * 2f - 1f) * r, 0f, 0f);
                case "corro": return Plano(j * Tau / n) * r;
                case "disperso": return Plano(j * Aureo) * (r * Mathf.Sqrt((j + 0.3f) / n));
                case "diagonal": return new Vector3(1f, 0f, 1f) * ((j / Mathf.Max(1f, n - 1f) * 2f - 1f) * r);
                case "ele": return j < (n + 1) / 2 ? new Vector3(j * r * 0.7f, 0f, 0f) : new Vector3(0f, 0f, (j - (n + 1) / 2 + 1) * r * 0.7f);
                default: return Vector3.zero;
            }
        }

        // Anillos y charcos caen justo debajo de cada fuente.
        protected override Vector3 EnPatron(PasoFx p, string patron, int i, int n, ref AzarFx azar, out Vector3 fuera)
        {
            if (!patron.StartsWith("fuente:")) return base.EnPatron(p, patron, i, n, ref azar, out fuera);
            fuera = new Vector3(1f, 0f, 0f);
            return Fuente(Recorte(patron, 7), i, n, p.Giro) / Mathf.Max(0.01f, p.Radio);
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            var partes = Partes(p.Patron, ':');
            int fuentes = Mathf.Max(1, p.Lados), por = Mathf.Max(1, n / fuentes), j = i / por, k = i % por;
            var f = Fuente(partes[1], j, fuentes, p.Radio);
            var suelo = new Vector3(f.x, 0f, f.z);
            float a = k * Tau / por + azar.U() * 0.3f;
            switch (partes[0])
            {
                case "gota":
                    pos = new Vector3(f.x - p.Velocidad * 0.5f, p.Alto + f.y + k * 0.09f, f.z);
                    vel = new Vector3(p.Velocidad, 0f, 0f);
                    break;
                case "corona": pos = suelo + Plano(a) * 0.05f; vel = (Plano(a) + new Vector3(0f, 1.1f, 0f)) * p.Velocidad * 0.7f; break;
                case "surtidor": pos = suelo; vel = (Plano(a) * 0.15f + new Vector3(0f, azar.Entre(0.5f, 1f), 0f)) * p.Velocidad; break;
                case "burbuja": pos = suelo + Plano(a) * azar.Entre(0.05f, 0.35f); vel = new Vector3(0f, p.Velocidad * azar.Entre(0.3f, 1f), 0f); break;
                default: pos = suelo + Plano(a) * 0.15f; vel = Plano(a) * p.Velocidad + new Vector3(0f, 0.1f, 0f); break;
            }
        }
    }
}
