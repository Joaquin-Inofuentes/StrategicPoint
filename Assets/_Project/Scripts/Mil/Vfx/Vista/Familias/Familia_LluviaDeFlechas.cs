using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Flechas que caen sobre un dibujo en el suelo, dejan astas clavadas y polvo.
    // E: dibujo (modo), descargas, marca, clavadas, polvo.
    [FamiliaMil("lluvia_de_flechas", "Habilidades de area")]
    public sealed class Familia_LluviaDeFlechas : FamiliaFx
    {
        public override string Uso => "Habilidad de area: descarga de flechas sobre una zona";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float r = p.F("radio", 3f), alto = p.F("alto", 6f), dur = p.F("caida", 0.9f), v = p.F("velocidad", 14f);
            float vuelo = alto / v;
            string modo = p.S("modo", "andanada");
            int flechas = p.N("flechas", 90);

            string marca = p.S("marca", "aro_suelo");
            if (marca != "no") pasos.Add(Sello(marca, p.S("aviso", "rojo"), r * 2f, dur + vuelo + 0.3f));

            var caen = Paso(TipoDePaso.Lluvia, "Raya", p.S("color", "madera"), flechas);
            caen.Forma = modo; caen.Radio = r; caen.Alto = alto; caen.Velocidad = v; caen.Abanico = p.F("sesgo", 0.15f);
            caen.Tamano = 0.2f; caen.Vida = vuelo * 0.95f; caen.Duracion = dur; caen.Pulsos = p.N("descargas", 1) > 1 ? p.N("descargas") : 1;
            pasos.Add(caen);

            if (p.N("clavadas") > 0)
            {
                var c = Paso(TipoDePaso.Lluvia, "Cuadro", "madera", p.N("clavadas"));
                c.Forma = modo; c.Patron = "clavada"; c.Radio = r; c.Alto = p.F("asta", 0.6f); c.Abanico = caen.Abanico; c.Gravedad = -0.6f;
                c.Tamano = 0.09f; c.Vida = 1.1f; c.Duracion = dur; c.Retardo = vuelo; c.Pulsos = caen.Pulsos;
                pasos.Add(c);
            }
            if (p.N("polvo") > 0)
            {
                var d = Paso(TipoDePaso.Corona, "Polvo", "polvo", p.N("polvo"));
                d.Forma = modo; d.Patron = "impacto"; d.Radio = r; d.Velocidad = 0.6f; d.Tamano = 0.3f; d.Vida = 0.6f;
                d.Duracion = dur; d.Retardo = vuelo; d.Pulsos = caen.Pulsos;
                pasos.Add(d);
            }
        }

        // Punto de impacto en radio 1; u = avance de la descarga.
        static Vector3 Blanco(string modo, int i, float u, ref AzarFx azar)
        {
            float a = azar.U() * Tau, q = Mathf.Sqrt(azar.U());
            var disco = Plano(a) * q;
            switch (modo)
            {
                case "corredor": return new Vector3(u * 2.6f - 1.3f, 0f, azar.Entre(-0.22f, 0.22f));
                case "cerco": return Plano(i * Aureo) * azar.Entre(0.9f, 1.05f);
                case "cuna": { float x = azar.U(); return new Vector3(x * 2f - 1f, 0f, ((i & 1) == 0 ? 1f : -1f) * x * 0.8f); }
                case "espiral": return Plano(u * Tau * 1.6f) * (0.15f + 0.85f * u) + disco * 0.1f;
                case "triple": return Plano((int)(u * 2.999f) * Tau / 3f) * 0.75f + disco * 0.28f;
                case "cruz": return Plano((i % 4) * Tau / 4f) * azar.U() + disco * 0.07f;
                case "cuadricula": return new Vector3((i % 5) * 0.5f - 1f, 0f, ((i / 5) % 5) * 0.5f - 1f);
                case "centro": return disco * 0.25f;
                case "crece": return Plano(a) * Mathf.Max(0.05f, u);
                case "muralla": return new Vector3((int)(u * 2.999f) - 1f + azar.Entre(-0.06f, 0.06f), 0f, azar.Entre(-1f, 1f));
                default: return disco;
            }
        }

        // Direccion desde el blanco hacia donde vino la flecha.
        static Vector3 Origen(string modo, int i, float sesgo, Vector3 q)
        {
            if (modo == "tenaza") return new Vector3((i & 1) == 0 ? sesgo : -sesgo, 1f, 0f).normalized;
            if (modo == "cerco") return (new Vector3(0f, 1f, 0f) - q.normalized * sesgo).normalized;
            if (modo == "centro") return new Vector3(q.x * sesgo * 4f, 1f, q.z * sesgo * 4f).normalized;
            return new Vector3(sesgo, 1f, 0f).normalized;
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            float u = i / (float)Mathf.Max(1, n);
            var q = Blanco(p.Forma, i, u, ref azar);
            var origen = Origen(p.Forma, i, p.Abanico, q);
            var suelo = q * p.Radio;
            if (p.Patron == "clavada")
            {
                pos = suelo + origen * (p.Alto * azar.U()); vel = Vector3.zero;
            }
            else if (p.Patron == "impacto")
            {
                pos = suelo; vel = (azar.EnEsfera() + new Vector3(0f, 0.8f, 0f)) * p.Velocidad;
            }
            else
            {
                pos = suelo + origen * (p.Alto / origen.y); vel = -origen / origen.y * p.Velocidad;
            }
        }
    }
}
