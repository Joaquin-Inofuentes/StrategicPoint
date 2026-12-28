using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    [FamiliaMil("invocacion", "Habilidades de area")]
    public sealed class Familia_Invocacion : FamiliaFx
    {
        public override string Uso => "Invocacion: circulo ritual, pilares y una criatura de humo que se forma";


        // Silueta: segmentos (x0,y0,z0, x1,y1,z1, grosor) de cada criatura.
        static readonly float[][][] siluetas = new float[10][][];
        static float[][] Silueta(int cual)
        {
            int k = cual >= 0 && cual < 9 ? cual : 9;
            return siluetas[k] ?? (siluetas[k] = Armada(k));
        }

        static float[][] Armada(int cual)
        {
            switch (cual)
            {
                case 0: return new[] { S(0, .5f, 0, 0, 1.5f, 0, .35f), S(0, 2f, 0, 0, 2.1f, 0, .2f), S(-.45f, 1.5f, 0, -1.1f, .4f, 0, .14f), S(.45f, 1.5f, 0, 1.1f, .4f, 0, .14f), S(-.25f, .6f, 0, -.45f, 0, 0, .14f), S(.25f, .6f, 0, .45f, 0, 0, .14f) };    // golem
                case 1: return new[] { S(-1f, .2f, 0, -.3f, .2f, .5f, .15f), S(-.3f, .2f, .5f, .5f, .3f, -.3f, .17f), S(.5f, .3f, -.3f, .6f, 1.4f, 0, .17f), S(.6f, 1.4f, 0, .1f, 2.1f, 0, .15f), S(.1f, 2.1f, 0, -.4f, 1.9f, 0, .25f) };    // serpiente
                case 2: return new[] { S(0, .9f, 0, 0, 1.8f, 0, .2f), S(0, 1.6f, 0, -1.6f, 2.3f, 0, .1f), S(-1.6f, 2.3f, 0, -.9f, 1.1f, 0, .1f), S(0, 1.6f, 0, 1.6f, 2.3f, 0, .1f), S(1.6f, 2.3f, 0, .9f, 1.1f, 0, .1f) };    // alado
                case 3: return new[] { S(0, .6f, 0, 0, .7f, 0, .35f), S(0, .7f, 0, -1.4f, 0, -.9f, .07f), S(0, .7f, 0, 1.4f, 0, -.9f, .07f), S(0, .7f, 0, -1.6f, 0, 0, .07f), S(0, .7f, 0, 1.6f, 0, 0, .07f), S(0, .7f, 0, -1.4f, 0, .9f, .07f), S(0, .7f, 0, 1.4f, 0, .9f, .07f) };    // arana
                case 4: return new[] { S(-1.2f, 0, 0, -1.2f, .7f, 0, .28f), S(0, 0, 1.1f, 0, .7f, 1.1f, .28f), S(1.2f, 0, -.4f, 1.2f, .7f, -.4f, .28f) };    // tres diablillos
                case 5: return new[] { S(-.8f, .9f, 0, .7f, .9f, 0, .3f), S(.8f, 1.1f, 0, 1.35f, 1.5f, 0, .22f), S(-.7f, .8f, .2f, -.8f, 0, .2f, .09f), S(.6f, .8f, .2f, .7f, 0, .2f, .09f), S(-.8f, 1f, 0, -1.4f, 1.6f, 0, .08f) };    // bestia
                case 6: return new[] { S(0, 0, 0, -.5f, 1.2f, 0, .12f), S(-.5f, 1.2f, 0, -1.4f, 1.4f, 0, .09f), S(0, 0, 0, .3f, 1.6f, .3f, .12f), S(.3f, 1.6f, .3f, -.1f, 2.4f, 0, .09f), S(0, 0, 0, .9f, .7f, -.3f, .12f), S(.9f, .7f, -.3f, 1.3f, 1.8f, 0, .09f) };    // tentaculos
                case 7: return new[] { S(0, 0, 0, 0, 3f, 0, .22f), S(-.6f, 2.4f, 0, .6f, 2.4f, 0, .12f) };    // espectro alto
                case 8: return new[] { S(0, 1.5f, 0, 0, 1.55f, 0, .6f) };    // orbe
                default: return new[] { S(-.9f, 0, 0, -.9f, 1.6f, 0, .12f), S(-.9f, 1.6f, 0, 0, 2.3f, 0, .12f), S(0, 2.3f, 0, .9f, 1.6f, 0, .12f), S(.9f, 1.6f, 0, .9f, 0, 0, .12f) };    // portal
            }
        }
        static float[] S(float a, float b, float c, float d, float e, float f, float g) => new[] { a, b, c, d, e, f, g };

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            if (p.Patron != "criatura") { base.Repartir(p, i, n, ref azar, out pos, out vel); return; }
            var s = Silueta(p.Lados);
            var h = s[i % s.Length];
            int por = Mathf.Max(1, n / s.Length);
            float u = ((i / s.Length) % por + 0.5f) / por;
            pos = (Vector3.Lerp(new Vector3(h[0], h[1], h[2]), new Vector3(h[3], h[4], h[5]), u) + azar.EnEsfera() * h[6]) * p.Radio;
            vel = azar.EnEsfera() * p.Velocidad;
        }

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float r = p.F("radio", 1.2f), alto = p.F("alto", 2f);
            string c = p.S("color", "arcano");
            int criatura = p.N("criatura"), pilares = p.N("pilares", 4);
            pasos.Add(Sello("runa_suelo", c, r * 2.4f, 2.4f));
            if (pilares > 0)
            {
                var m = Malla(p.S("malla", "columna"), c, r * p.F("lejos", 1.5f), 1.3f, pilares);
                m.Tamano = 0.12f; m.Alto = alto; m.Patron = p.S("disposicion", "aro"); m.Lados = pilares; m.Giro = 0.125f;
                pasos.Add(m);
            }
            var humo = Paso(TipoDePaso.Bola, "Humo", p.S("humo", "sombra"), 130);
            humo.Patron = "criatura"; humo.Lados = criatura; humo.Radio = r; humo.Velocidad = 0.12f; humo.Tamano = r * 0.22f; humo.Vida = 1.5f;
            humo.Retardo = 0.5f; humo.Duracion = 0.35f; humo.Gravedad = 0.04f;
            pasos.Add(humo);
            var ojos = Paso(TipoDePaso.Bola, "Brillo", c, 50);
            ojos.Patron = "criatura"; ojos.Lados = criatura; ojos.Radio = r; ojos.Velocidad = 0.05f; ojos.Tamano = r * 0.1f; ojos.Vida = 1.1f; ojos.Retardo = 0.85f;
            pasos.Add(ojos);
            var a = Fig("Anillo", c, r * 1.6f, 0.5f); a.Retardo = 0.45f; pasos.Add(a);
            pasos.Add(Luz(c, r * 4f, 0.6f, 0.6f));
            pasos.Add(Sonido("invocacion"));
        }
    }
}
