using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Disparo contra madera: astillas largas que giran (cintas con trayectoria que voltea y mallas-astilla) y aserrin.
    // E: forma (hacia donde saltan), astillas, giros, aserrin (reparto), clavadas (astillas que quedan erguidas), veta.
    [FamiliaMil("impacto_madera", "Impactos")]
    public sealed class Familia_ImpactoMadera : FamiliaFx
    {
        public override string Uso => "Impacto de bala o metralla contra madera: cajas, puertas, troncos";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float r = p.F("radio", 0.6f), alto = p.F("alto", 0.6f);
            var astillas = Cinta("#" + p.S("forma", "estallido"), "madera", r, p.F("vida", 0.7f), p.N("astillas", 7));
            astillas.Lados = p.N("giros", 3); astillas.Alto = alto; astillas.Tamano = p.F("grosor", 0.05f);
            pasos.Add(astillas);

            var trozos = Paso(TipoDePaso.Chorro, "Gota", "madera", p.N("trozos", 14) * 3);
            trozos.Patron = "#" + p.S("forma", "estallido"); trozos.Radio = r * 0.1f; trozos.Velocidad = r * 4f; trozos.Tamano = 0.11f;
            trozos.Vida = 0.6f; trozos.Lados = astillas.Lados;
            pasos.Add(trozos);

            var aserrin = Paso(TipoDePaso.Bola, "Polvo", p.S("color", "arena"), p.N("aserrin", 14));
            aserrin.Patron = p.S("nube", "disco"); aserrin.Radio = r * p.F("ancho", 0.4f); aserrin.Alto = p.F("altonube", 0.15f);
            aserrin.Velocidad = 0.4f; aserrin.Abanico = 0.3f; aserrin.Tamano = r * 0.2f; aserrin.Vida = 0.9f; aserrin.Arrastre = 0.5f;
            pasos.Add(aserrin);

            if (p.N("clavadas") > 0)
            {
                var m = Malla("cristal", "madera", r * 0.5f, 0.9f, p.N("clavadas"));
                m.Patron = p.S("disposicion", "aro"); m.Tamano = r * 0.08f; m.Alto = r * p.F("largo", 0.8f); m.Abanico = p.F("inclina", 0.6f);
                pasos.Add(m);
            }
            if (p.B("veta")) pasos.Add(Sello("quemadura", "tierra", r, 1.1f));
            pasos.Add(Sonido("impacto_madera"));
        }

        // Azimut y elevacion de la pieza i de n segun la forma.
        static void Rumbo(string forma, int i, int n, out float azim, out float elev, out float largo)
        {
            float u = (i + 0.5f) / Mathf.Max(1, n);
            largo = 0.75f + 0.25f * ((i * 3) % 4) / 3f;
            switch (forma)
            {
                case "#abanico": azim = 0f; elev = 0.15f + u * (Mathf.PI - 0.3f); break;
                case "#lado": azim = (u - 0.5f) * 1.2f; elev = 0.25f + 0.3f * (i % 3); break;
                case "#partida": azim = (i & 1) * Mathf.PI + (u - 0.5f) * 0.3f; elev = 0.12f + 0.25f * ((i / 2) % 3); break;
                case "#surtidor": azim = i * Aureo; elev = 1.15f + 0.3f * ((i % 3) / 2f); break;
                case "#plano": azim = u * Tau; elev = 0.08f; break;
                case "#cruz": azim = (i % 4) * Mathf.PI * 0.5f + 0.78f; elev = 0.35f + 0.5f * (i / 4); break;
                case "#lluvia": azim = Mathf.PI * 0.5f + (u - 0.5f) * 1.6f; elev = 1.1f; largo *= 1.2f; break;
                case "#tridente": azim = ((i % 3) - 1) * 1.1f - Mathf.PI * 0.5f; elev = 0.45f; largo = 0.45f + 0.55f * u; break;
                case "#escalera": azim = Mathf.PI; elev = 0.1f + 1.3f * u; largo = 0.35f + 0.65f * u; break;
                default: azim = i * Aureo; elev = 0.35f + 0.8f * ((i % 4) / 3f); break;
            }
        }

        static Vector3 Dir(float azim, float elev) => new Vector3(Mathf.Cos(elev) * Mathf.Cos(azim), Mathf.Sin(elev), Mathf.Cos(elev) * Mathf.Sin(azim));

        // Trayectoria que cae y voltea: el punto da vueltas alrededor de la linea de vuelo.
        protected override Vector3 Camino(PasoFx p, int copia, float t)
        {
            Rumbo(p.Forma, copia, p.Cuenta, out var azim, out var elev, out var largo);
            var d = Dir(azim, elev);
            var lado = Plano(azim + Mathf.PI * 0.5f);
            var arriba = Vector3.Cross(d, lado);
            float a = t * Tau * p.Lados + copia, amp = p.Radio * 0.035f * Mathf.Sin(t * Mathf.PI);
            var q = d * (p.Radio * largo * (0.65f + 0.55f * t)) + (lado * Mathf.Cos(a) + arriba * Mathf.Sin(a)) * amp;
            q.y -= p.Alto * t * t * p.Radio;
            if (p.Forma == "#lluvia") q.y = 4f * p.Alto * t * (1f - t * 0.85f);
            return q;
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            if (p.Patron == null || !p.Patron.StartsWith("#")) { base.Repartir(p, i, n, ref azar, out pos, out vel); return; }
            Rumbo(p.Patron, i, n, out var azim, out var elev, out var largo);
            pos = azar.EnEsfera() * p.Radio;
            vel = Dir(azim + azar.Entre(-0.1f, 0.1f), elev + azar.Entre(-0.1f, 0.1f)) * (p.Velocidad * largo * azar.Entre(0.6f, 1.1f));
        }
    }
}
