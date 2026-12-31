using UnityEngine;
using UnityEngine.UI;
using SP.UI.Inicio;

namespace SP.UI.Carga
{
    // VISTA del minijuego de la carga: dibuja al boxeador y la bolsa con triangulos en la malla del propio elemento de interfaz
    // (dibujo original hecho por codigo, sin texturas ni material de terceros). Lee el modelo y nada mas: no decide nada.
    // La lamina mide 100 x 60 (la del Lapiz de las fichas), con el piso abajo, el boxeador a la izquierda y la bolsa a la derecha.
    public sealed class VistaDeBoxeo : MaskableGraphic
    {
        public ModeloDeBoxeo Modelo;

        static readonly Color Cielo = new Color(0.10f, 0.13f, 0.19f, 1f), CieloBajo = new Color(0.06f, 0.075f, 0.11f, 1f);
        static readonly Color Piso = new Color(0.17f, 0.15f, 0.14f, 1f), LineaDePiso = new Color(0.30f, 0.26f, 0.22f, 1f);
        static readonly Color Piel = new Color(0.90f, 0.72f, 0.56f, 1f), PielSombra = new Color(0.74f, 0.56f, 0.42f, 1f);
        static readonly Color Guante = new Color(0.86f, 0.20f, 0.17f, 1f), GuanteSombra = new Color(0.62f, 0.13f, 0.12f, 1f);
        static readonly Color Pantalon = new Color(1f, 0.80f, 0.24f, 1f), Vincha = new Color(0.20f, 0.55f, 0.85f, 1f);
        static readonly Color Calzado = new Color(0.16f, 0.17f, 0.20f, 1f), Hierro = new Color(0.52f, 0.55f, 0.62f, 1f);
        static readonly Color Cuero = new Color(0.55f, 0.24f, 0.16f, 1f), CueroClaro = new Color(0.72f, 0.36f, 0.22f, 1f), Costura = new Color(0.30f, 0.12f, 0.08f, 1f);

        // Geometria de la lamina (la usan tambien las pruebas).
        public const float GanchoX = 69f, GanchoY = 56f, Cadena = 7f, LargoDeBolsa = 27f, AnchoDeBolsa = 11f;
        public const float HombroX = 44f, HombroY = 38.5f, CaderaX = 41f, CaderaY = 23f, Brazo = 8f, Pierna = 10.5f;

        public int Triangulos { get; private set; }

        void Update()
        {
            // Solo se redibuja si algo se mueve.
            if (Modelo != null && (!Modelo.EnReposo || Modelo.Destello > 0f || Modelo.Sacudida > 0f || !quieto)) { quieto = Modelo.EnReposo; SetVerticesDirty(); }
        }
        bool quieto;

        // Punto de la bolsa a "largo" del gancho, con la bolsa girada (para saber donde pega el guante o el pie).
        public static Vector2 PuntoDeBolsa(float angulo, float largo, float costado = 0f)
        {
            float s = Mathf.Sin(angulo), c = Mathf.Cos(angulo);
            return new Vector2(GanchoX + s * largo + c * costado, GanchoY - c * largo + s * costado);
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            var m = Modelo ?? Reposo;
            var l = new Lapiz(vh, rectTransform.rect, false);
            Pintar(l, m);
            Triangulos = vh.currentIndexCount / 3;
        }
        static readonly ModeloDeBoxeo Reposo = new ModeloDeBoxeo();

        public static void Pintar(Lapiz l, ModeloDeBoxeo m)
        {
            l.Fondo(Cielo, CieloBajo);
            l.Franja(0f, 8f, Piso);
            l.Franja(7.4f, 8f, LineaDePiso);

            // Sacudida: todo el dibujo tiembla un instante con cada impacto.
            float tiembla = m.Sacudida * m.Sacudida;
            float sx = Mathf.Sin(m.Reloj * 71f) * 0.9f * tiembla, sy = Mathf.Cos(m.Reloj * 93f) * 0.6f * tiembla;

            // Soporte de la bolsa.
            l.Caja(GanchoX + 14f + sx, 8f, 2.4f, 50.5f, Hierro);
            l.Caja(GanchoX - 4f + sx, 57f + sy, 20.4f, 1.8f, Hierro);
            l.Linea(GanchoX + 14f + sx, 48f, GanchoX + 8f + sx, 57.5f + sy, 1.4f, Hierro);

            // Bolsa (gira sobre el gancho).
            float a = m.Angulo, grados = a * Mathf.Rad2Deg;
            var arriba = PuntoDeBolsa(a, Cadena); var centro = PuntoDeBolsa(a, Cadena + LargoDeBolsa * 0.5f); var abajo = PuntoDeBolsa(a, Cadena + LargoDeBolsa);
            l.Linea(GanchoX + sx, GanchoY + sy, arriba.x + sx, arriba.y + sy, 0.9f, Hierro);
            var cuero = Color.Lerp(Cuero, Color.white, m.Destello * 0.55f);
            l.Elipse(arriba.x + sx, arriba.y + sy, AnchoDeBolsa * 0.5f, AnchoDeBolsa * 0.28f, cuero);
            l.Elipse(abajo.x + sx, abajo.y + sy, AnchoDeBolsa * 0.5f, AnchoDeBolsa * 0.34f, cuero);
            l.CajaGirada(centro.x + sx, centro.y + sy, AnchoDeBolsa, LargoDeBolsa, grados, cuero);
            // brillo del lado del boxeador y dos costuras
            var brillo = PuntoDeBolsa(a, Cadena + LargoDeBolsa * 0.5f, -AnchoDeBolsa * 0.28f);
            l.CajaGirada(brillo.x + sx, brillo.y + sy, AnchoDeBolsa * 0.18f, LargoDeBolsa * 0.86f, grados, Color.Lerp(CueroClaro, Color.white, m.Destello * 0.5f));
            foreach (float f in new[] { 0.22f, 0.78f })
            {
                var p = PuntoDeBolsa(a, Cadena + LargoDeBolsa * f);
                l.CajaGirada(p.x + sx, p.y + sy, AnchoDeBolsa, 1.1f, grados, Costura);
            }

            // Boxeador. Extension 0 = guardia, 1 = golpe estirado.
            float e = m.Extension;
            bool punio = m.Pose == Golpe.Punio, patada = m.Pose == Golpe.Patada;
            float respira = Mathf.Sin(m.Reloj * 3.1f) * 0.35f;
            float empuje = punio ? e * 2.2f : patada ? -e * 2.6f : 0f;       // el torso acompaña el puño y se echa atras al patear
            var cadera = new Vector2(CaderaX + (patada ? e * 2.2f : empuje * 0.4f) + sx * 0.4f, CaderaY + respira * 0.3f);
            var hombro = new Vector2(HombroX + empuje + sx * 0.4f, HombroY + respira);
            var cabeza = new Vector2(hombro.x + 1.6f + empuje * 0.25f, hombro.y + 7.2f);

            // Pierna de atras (apoyo) y de adelante (la que patea).
            var pieAtras = new Vector2(CaderaX - 8f, 8.6f);
            var pieAdelante = new Vector2(CaderaX + 8f, 8.6f);
            if (patada)
            {
                var blanco = PuntoDeBolsa(m.Angulo, Cadena + LargoDeBolsa * 0.78f, -AnchoDeBolsa * 0.5f - 1.6f);
                pieAdelante = Vector2.Lerp(pieAdelante, blanco, Suave(e));
            }
            pieAtras = Miembro(l, cadera + new Vector2(-1.2f, 0f), pieAtras, Pierna, Pierna, false, 3.4f, PielSombra);
            l.Elipse(pieAtras.x + 1f, pieAtras.y, 3f, 1.5f, Calzado);

            // Brazo de atras (queda en guardia, o es el que pega si toca la mano izquierda).
            var guardiaAtras = new Vector2(hombro.x + 5.2f, hombro.y + 3.6f);
            var guardiaAdelante = new Vector2(hombro.x + 8.2f, hombro.y + 1.2f);
            var blancoDePunio = PuntoDeBolsa(m.Angulo, Cadena + LargoDeBolsa * 0.36f, -AnchoDeBolsa * 0.5f - 2.2f);
            bool pegaAtras = punio && m.ManoIzquierda;
            var manoAtras = pegaAtras ? Vector2.Lerp(guardiaAtras, blancoDePunio, Suave(e)) : guardiaAtras;
            var manoAdelante = punio && !pegaAtras ? Vector2.Lerp(guardiaAdelante, blancoDePunio, Suave(e)) : guardiaAdelante;
            manoAtras = Miembro(l, hombro, manoAtras, Brazo, Brazo, true, 2.8f, PielSombra);
            l.Circulo(manoAtras.x, manoAtras.y, 3f, GuanteSombra);

            // Torso, pantalon y cabeza.
            l.Linea(cadera.x, cadera.y, hombro.x, hombro.y + 1f, 7.2f, Piel);
            l.Circulo(hombro.x, hombro.y + 0.6f, 3.7f, Piel);
            l.Linea(cadera.x - 0.4f, cadera.y - 2.6f, cadera.x + 0.3f, cadera.y + 3.4f, 8.6f, Pantalon);
            l.Circulo(cabeza.x, cabeza.y, 4.4f, Piel);
            l.CajaGirada(cabeza.x, cabeza.y + 1.7f, 9f, 1.7f, -6f, Vincha);
            l.Caja(cabeza.x + 1.9f, cabeza.y - 0.2f, 1.1f, 1.1f, Calzado);   // ojo

            // Pierna y brazo de adelante.
            pieAdelante = Miembro(l, cadera + new Vector2(1.2f, 0f), pieAdelante, Pierna, Pierna, true, 3.6f, Piel);
            if (patada && e > 0.05f) l.Elipse(pieAdelante.x, pieAdelante.y, 2.9f, 1.9f, Calzado); else l.Elipse(pieAdelante.x + 1f, pieAdelante.y, 3f, 1.5f, Calzado);
            manoAdelante = Miembro(l, hombro, manoAdelante, Brazo, Brazo, false, 3f, Piel);
            l.Circulo(manoAdelante.x, manoAdelante.y, 3.2f, Guante);
            l.Circulo(manoAdelante.x + 0.9f, manoAdelante.y + 0.9f, 1.1f, Color.Lerp(Guante, Color.white, 0.35f));

            // Destello del impacto: estrella donde pego.
            if (m.Destello > 0.02f)
            {
                float d = m.Destello;
                var donde = m.UltimoImpacto == Golpe.Patada
                    ? PuntoDeBolsa(m.Angulo, Cadena + LargoDeBolsa * 0.78f, -AnchoDeBolsa * 0.5f)
                    : PuntoDeBolsa(m.Angulo, Cadena + LargoDeBolsa * 0.36f, -AnchoDeBolsa * 0.5f);
                float r = (m.UltimoImpacto == Golpe.Patada ? 8.5f : 6.5f) * (1.25f - d * 0.5f);
                l.Estrella(donde.x, donde.y, r, new Color(1f, 0.93f, 0.55f, d));
                l.Estrella(donde.x, donde.y, r * 0.5f, new Color(1f, 1f, 1f, d));
            }
        }

        static float Suave(float t) => t * t * (3f - 2f * t);

        // Brazo o pierna de dos tramos: de la raiz a la punta, doblando el codo (o la rodilla) hacia un lado.
        static Vector2 Miembro(Lapiz l, Vector2 raiz, Vector2 punta, float l1, float l2, bool doblaArriba, float grosor, Color color)
        {
            var d = punta - raiz;
            float dist = Mathf.Clamp(d.magnitude, 0.01f, l1 + l2 - 0.01f);
            var u = d.normalized;
            float a = (l1 * l1 - l2 * l2 + dist * dist) / (2f * dist);
            float h = Mathf.Sqrt(Mathf.Max(0f, l1 * l1 - a * a));
            var n = new Vector2(-u.y, u.x) * (doblaArriba ? 1f : -1f);
            var codo = raiz + u * a + n * h;
            var fin = raiz + u * dist;
            l.Linea(raiz.x, raiz.y, codo.x, codo.y, grosor, color);
            l.Linea(codo.x, codo.y, fin.x, fin.y, grosor * 0.9f, color);
            l.Circulo(codo.x, codo.y, grosor * 0.5f, color);
            l.Circulo(raiz.x, raiz.y, grosor * 0.5f, color);
            return fin;
        }
    }
}
