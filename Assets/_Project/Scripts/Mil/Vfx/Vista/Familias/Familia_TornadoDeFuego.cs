using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Tornado de fuego. E: perfil del embudo, hebras, torbellinos, sentido de llenado, cintas, anillo, lluvia de brasas.
    // En pasos propios: Forma = perfil, Velocidad = vueltas, Lados = hebras, Abanico = x del torbellino, Gravedad libre = 0,
    // Giro = z del torbellino, Subida = inclinacion.
    [FamiliaMil("tornado_de_fuego", "Fuego, humo y brasas")]
    public sealed class Familia_TornadoDeFuego : FamiliaFx
    {
        public override string Uso => "Columna de fuego en helice que asciende";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float r = p.F("radio", 1.2f), alto = p.F("alto", 3f), vueltas = p.F("vueltas", 3f), dobla = p.F("dobla");
            string perfil = p.S("perfil", "embudo"), sentido = p.S("sentido", "sube");
            int torres = p.N("torres", 1), hebras = p.N("hebras", 2);
            for (int k = 0; k < torres; k++)
            {
                var c = torres == 1 ? Vector3.zero : Plano(k * Tau / torres) * p.F("separa", 1.5f);
                var f = Torre(sentido, perfil, "Fuego", "fuego", p.N("llamas", 280) / torres, r, alto, vueltas, hebras, c, dobla);
                f.Tamano = p.F("grano", 0.2f); f.Vida = p.F("vida", 0.8f); f.Duracion = 1.6f;
                pasos.Add(f);
                for (int h = 0; h < p.N("cintas"); h++)
                {
                    var t = Cinta("torno", "fuegoclaro", r, 1.8f);
                    t.Patron = perfil; t.Alto = alto; t.Velocidad = vueltas; t.Lados = p.N("cintas"); t.Pulsos = h; t.Abanico = c.x; t.Giro = c.z; t.Subida = dobla;
                    pasos.Add(t);
                }
            }
            if (p.B("aro"))
            {
                var a = Fig("Anillo", "brasa", r * 2.2f, 0.7f, 3);
                a.Retardo = 0.1f;
                pasos.Add(a);
                pasos.Add(Sello("espiral_suelo", "brasa", r * 3f, 2.2f));
            }
            if (p.N("brasas") > 0)
            {
                var b = Paso(TipoDePaso.Chorro, "Chispa", "brasa", p.N("brasas"));
                b.Patron = "lanza"; b.Radio = r; b.Alto = alto; b.Tamano = 0.07f; b.Vida = 1.1f; b.Duracion = 1.4f; b.Retardo = 0.4f; b.Velocidad = 3.5f;
                pasos.Add(b);
            }
            pasos.Add(Luz("fuego", r * 5f, 2f));
            pasos.Add(Sonido("fuego"));
        }

        static PasoFx Torre(string sentido, string perfil, string capa, string paleta, int n, float r, float alto, float vueltas, int hebras, Vector3 c, float dobla)
        {
            var s = Paso(TipoDePaso.Chorro, capa, paleta, n);
            s.Patron = sentido; s.Forma = perfil; s.Radio = r; s.Alto = alto; s.Velocidad = vueltas; s.Lados = hebras; s.Abanico = c.x; s.Giro = c.z; s.Subida = dobla;
            return s;
        }

        static float Ancho(string perfil, float h)
        {
            switch (perfil)
            {
                case "cono": return 1.2f - h;
                case "cilindro": return 0.4f;
                case "reloj": return 0.15f + Mathf.Abs(h - 0.5f) * 1.8f;
                case "barril": return 0.15f + Mathf.Sin(h * Mathf.PI) * 0.95f;
                case "pisos": return 1.1f - Mathf.Floor(h * 4f) * 0.25f;
                case "aguja": return 0.14f;
                default: return 0.12f + h * 0.95f;
            }
        }

        static Vector3 Espira(string perfil, float h, float a, float r, float alto, float dobla, float x, float z) =>
            new Vector3(x + Mathf.Sin(h * Mathf.PI * 1.6f) * dobla, h * alto, z) + Plano(a) * (r * Ancho(perfil, h));

        protected override Vector3 Camino(PasoFx p, int copia, float t) =>
            Espira(p.Patron, t, t * Tau * p.Velocidad + p.Pulsos * Tau / Mathf.Max(1, p.Lados), p.Radio, p.Alto, p.Subida, p.Abanico, p.Giro);

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            if (p.Patron == "lanza")
            {
                float a0 = i * Aureo;
                pos = Plano(a0) * p.Radio + new Vector3(0f, p.Alto * azar.Entre(0.8f, 1f), 0f);
                vel = Plano(a0 + 1.2f) * p.Velocidad * azar.Entre(0.6f, 1f) + new Vector3(0f, azar.Entre(0f, 1.5f), 0f);
                return;
            }
            if (p.Patron != "sube" && p.Patron != "baja" && p.Patron != "lleno") { base.Repartir(p, i, n, ref azar, out pos, out vel); return; }
            float u = (i + 0.5f) / n, h = u;
            if (p.Patron == "baja") h = 1f - u;
            if (p.Patron == "lleno") h = (u * 7f) % 1f;
            if (p.Forma == "pisos") h = Mathf.Floor(h * 4f) / 4f + 0.08f;
            int hebra = i % Mathf.Max(1, p.Lados);
            float giro = p.Abanico < 0f ? -1f : 1f;
            float a = giro * (h * Tau * p.Velocidad) + hebra * Tau / Mathf.Max(1, p.Lados);
            if (p.Forma == "pisos") a = i * Aureo;
            pos = Espira(p.Forma, h, a, p.Radio, p.Alto, p.Subida, p.Abanico, p.Giro) + azar.EnEsfera() * 0.06f;
            vel = Plano(a + giro * Mathf.PI * 0.5f) * 0.9f + new Vector3(0f, p.Patron == "baja" ? -0.3f : 0.6f, 0f);
            vel.y -= p.Subida;    // la base suma Subida, que aqui es la inclinacion
        }
    }
}
