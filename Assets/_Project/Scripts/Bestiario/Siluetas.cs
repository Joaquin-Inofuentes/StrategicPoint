using System.Collections.Generic;
using SP.Enemigos;
using SP.Zombis;
using UnityEngine;

namespace SP.Bestiario
{
    // Cuerpo armado por codigo de un tipo: silueta (familia) + adorno + paleta, con su animacion procedural. Sirve igual para el enemigo vivo,
    // el bestiario y el desfile. Origen en los pies, frente +Z.
    public sealed partial class CuerpoDeBestiario
    {
        public Transform Raiz;
        public float Alto, Radio;                    // para la capsula de colision y las camaras
        public Renderer Caparazon;                   // aro del escudo recargable (se apaga roto)
        public readonly List<Renderer> Ojos = new List<Renderer>();
        public Color Acento;

        Transform cabeza, lomo, frente, costado, tronco, nucleo;
        float grosor = 1f;
        CuerpoBipedo bipedo;
        readonly List<PataDeDosHuesos> patas = new List<PataDeDosHuesos>();
        readonly List<Vector3> apoyos = new List<Vector3>();   // x = z del pie, y = caida desde la cadera, z = desfase
        readonly List<Transform> segmentos = new List<Transform>(), alas = new List<Transform>(), tentaculos = new List<Transform>();
        Vector3 previa; bool conPrevia;
        float fase, marcha, giro;
        Resorte golpe;
        Silueta silueta;
        Material piel, ropa, acento, dura;

        public static readonly Dictionary<string, Color[]> Paletas = new Dictionary<string, Color[]>   // piel, ropa, dura, acento
        {
            { "salmuera", P(.70f,.78f,.76f, .24f,.38f,.40f, .92f,.93f,.90f, .30f,.90f,.80f) },
            { "oxido",    P(.60f,.46f,.36f, .45f,.20f,.08f, .30f,.24f,.20f, 1f,.45f,.10f) },
            { "brasa",    P(.30f,.20f,.18f, .12f,.08f,.08f, .55f,.16f,.06f, 1f,.28f,.02f) },
            { "ceniza",   P(.55f,.55f,.56f, .26f,.27f,.29f, .40f,.41f,.44f, 1f,.15f,.12f) },
            { "cal",      P(.90f,.88f,.82f, .80f,.78f,.72f, .98f,.97f,.92f, .55f,.70f,1f) },
            { "petroleo", P(.20f,.22f,.26f, .05f,.07f,.10f, .14f,.18f,.24f, .15f,.60f,1f) },
            { "violeta",  P(.56f,.46f,.66f, .26f,.12f,.38f, .70f,.62f,.80f, .80f,.25f,1f) },
            { "oliva",    P(.50f,.54f,.34f, .24f,.28f,.12f, .36f,.38f,.22f, .95f,.90f,.20f) },
            { "hueso",    P(.82f,.72f,.52f, .48f,.36f,.22f, .94f,.86f,.66f, 1f,.70f,.20f) },
            { "sangre",   P(.66f,.34f,.32f, .42f,.04f,.06f, .24f,.05f,.06f, 1f,.05f,.20f) },
            { "bilis",    P(.62f,.72f,.24f, .28f,.34f,.06f, .78f,.82f,.30f, .60f,1f,.05f) },
            { "barro",    P(.46f,.34f,.24f, .24f,.16f,.10f, .58f,.46f,.32f, 1f,.60f,.30f) },
            { "cobalto",  P(.44f,.56f,.80f, .06f,.16f,.52f, .66f,.72f,.86f, .30f,.55f,1f) },
            { "musgo",    P(.42f,.58f,.42f, .08f,.26f,.16f, .30f,.46f,.28f, .30f,1f,.40f) },
            { "oro",      P(.80f,.66f,.42f, .30f,.22f,.06f, .95f,.72f,.16f, 1f,.85f,.30f) },
        };

        static Color[] P(params float[] v)
        {
            var c = new Color[v.Length / 3];
            for (int i = 0; i < c.Length; i++) c[i] = new Color(v[i * 3], v[i * 3 + 1], v[i * 3 + 2]);
            return c;
        }

        public static CuerpoDeBestiario Armar(FichaDeEnemigo f, Transform padre)
        {
            var c = new CuerpoDeBestiario { silueta = f.Silueta };
            c.Raiz = KitDeEnemigo.Nodo(padre, "Cuerpo", Vector3.zero);
            var p = Paletas[f.Paleta];
            c.piel = KitDeEnemigo.Material("best_" + f.Paleta + "_piel", p[0], 0.25f);
            c.ropa = KitDeEnemigo.Material("best_" + f.Paleta + "_ropa", p[1], 0.1f);
            c.dura = KitDeEnemigo.Material("best_" + f.Paleta + "_dura", p[2], 0.55f, 0.25f);
            c.Acento = p[3];
            c.acento = KitDeEnemigo.Material("best_" + f.Paleta + "_acento", p[3] * 0.7f, 0.7f, 0f, p[3] * 1.8f);
            c.Forma();
            c.Colgar(f.Adorno);
            c.Marcas(f.Defensa);
            c.Senas(f);
            return c;
        }

        // ------------------------------------------------------------ piezas
        static Mesh Esf(float r) => MallaProcedural.Capsula(r, r * 2f, 10, 3);
        static Mesh Cono(float a, float b, float alto, int lados = 6) => MallaProcedural.TroncoDeCono(a, b, alto, lados);
        static Mesh Caja(float x, float y, float z) => MallaProcedural.Caja(new Vector3(x, y, z), Mathf.Min(x, Mathf.Min(y, z)) * 0.2f);
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        MeshRenderer Pz(Transform t, string n, Mesh m, Material mat, Vector3 pos, Vector3? rot = null, Vector3? esc = null) => KitDeEnemigo.Pieza(t, n, m, mat, pos, rot, esc);
        Transform Nd(Transform t, string n, Vector3 pos, Vector3? rot = null) => KitDeEnemigo.Nodo(t, n, pos, rot);

        void Ojo(Transform t, float x, float y, float z, float r = 0.035f) => Ojos.Add(Pz(t, "Ojo", Esf(r), acento, V(x, y, z)));
        void Ojos2(Transform t, float sep, float y, float z, float r = 0.035f) { Ojo(t, -sep, y, z, r); Ojo(t, sep, y, z, r); }
        void Anclas(Transform cab, Vector3 cabPos, Transform tor, Vector3 lomoPos, Vector3 frentePos, Vector3 costadoPos, float g)
        {
            cabeza = Nd(cab, "AnclaCabeza", cabPos); lomo = Nd(tor, "AnclaLomo", lomoPos);
            frente = Nd(tor, "AnclaFrente", frentePos); costado = Nd(tor, "AnclaCostado", costadoPos); grosor = g;
        }

        // Pata de dos huesos con piezas. apoyo: donde cae el pie respecto de la cadera.
        PataDeDosHuesos Pata(Transform padre, Vector3 pos, float a, float b, float g, float z, float caida, float desfase, bool adelante = true, Material mat = null)
        {
            var p = new PataDeDosHuesos(padre, "Pata" + patas.Count, pos, a, b);
            Pz(p.Cadera, "Hueso1", MallaProcedural.Capsula(g, a + g, 8, 2), mat ?? ropa, V(0f, -a * 0.5f, 0f));
            Pz(p.Rodilla, "Hueso2", MallaProcedural.Capsula(g * 0.75f, b + g, 8, 2), mat ?? ropa, V(0f, -b * 0.5f, 0f));
            Pz(p.Pie, "Pie", Caja(g * 2.2f, g, g * 3f), dura, V(0f, g * 0.5f, g * 0.8f));
            p.Apoyar(z, -caida, adelante);
            patas.Add(p); apoyos.Add(new Vector3(z, caida, adelante ? desfase : desfase + 100f));
            return p;
        }

        CuerpoBipedo Bipedo(float grueso, Material manga)
        {
            var b = bipedo = new CuerpoBipedo(Raiz, ropa, dura, manga, piel, grueso);
            SiluetaZombi.Redondear(b);
            return b;
        }

        void Forma()
        {
            switch (silueta)
            {
                case Silueta.Encorvado:
                {
                    var b = Bipedo(0.13f, piel);
                    SiluetaZombi.Persona(b, 0.38f, ropa, piel);
                    b.Torso.localRotation = Quaternion.Euler(20f, 0f, 0f);
                    Ojos2(b.Cabeza, 0.05f, 0.07f, 0.115f);
                    tronco = b.Torso;
                    Anclas(b.Cabeza, V(0f, 0.18f, 0f), b.Torso, V(0f, 0.45f, -0.16f), V(0f, 0.38f, 0.17f), V(0.34f, 0.12f, 0.12f), 1f);
                    Alto = 1.75f; Radio = 0.3f;
                    break;
                }
                case Silueta.Coloso:
                {
                    var b = Bipedo(0.24f, ropa);
                    SiluetaZombi.Persona(b, 0.78f, ropa, piel);
                    for (int i = 0; i < 2; i++)
                    {
                        float l = i == 0 ? -1f : 1f;
                        Pz(b.Torso, "Hombrera", Esf(0.19f), piel, V(0.42f * l, 0.55f, 0f));
                        Pz(b.Brazos[i].Pie, "Puno", Esf(0.15f), dura, Vector3.zero);
                    }
                    Ojos2(b.Cabeza, 0.05f, 0.07f, 0.115f);
                    tronco = b.Torso;
                    Anclas(b.Cabeza, V(0f, 0.2f, 0f), b.Torso, V(0f, 0.55f, -0.3f), V(0f, 0.35f, 0.31f), V(0.6f, 0.1f, 0.15f), 1.5f);
                    Raiz.localScale = Vector3.one * 1.45f; Alto = 2.55f; Radio = 0.65f;
                    break;
                }
                case Silueta.Zancas:
                {
                    tronco = Nd(Raiz, "Tronco", V(0f, 1.6f, 0f));
                    for (int i = 0; i < 2; i++) Pata(tronco, V(i == 0 ? -0.13f : 0.13f, 0f, 0f), 0.82f, 0.82f, 0.055f, 0f, 1.55f, i * 0.5f);
                    Pz(tronco, "Pecho", MallaProcedural.Capsula(0.14f, 0.6f, 10, 3), ropa, V(0f, 0.3f, 0f));
                    for (int i = 0; i < 2; i++)
                    {
                        float l = i == 0 ? -1f : 1f;
                        Pz(tronco, "Brazo", MallaProcedural.Capsula(0.035f, 1.1f, 6, 2), piel, V(0.22f * l, 0f, 0.05f), V(-8f, 0f, 8f * l));
                        Pz(tronco, "Garra", Cono(0.05f, 0.002f, 0.2f, 4), dura, V(0.3f * l, -0.62f, 0.13f), V(180f, 0f, 0f));
                    }
                    var cab = Nd(tronco, "Cabeza", V(0f, 0.72f, 0.06f));
                    Pz(cab, "Cara", MallaProcedural.Capsula(0.1f, 0.32f, 10, 3), piel, Vector3.zero);
                    Ojos2(cab, 0.045f, 0.04f, 0.095f);
                    Anclas(cab, V(0f, 0.17f, 0f), tronco, V(0f, 0.4f, -0.15f), V(0f, 0.28f, 0.16f), V(0.36f, -0.1f, 0.16f), 0.9f);
                    Alto = 2.55f; Radio = 0.3f;
                    break;
                }
                case Silueta.Rastrero:
                {
                    tronco = Nd(Raiz, "Tronco", V(0f, 0.34f, 0f));
                    Pz(tronco, "Pecho", MallaProcedural.Capsula(0.22f, 0.9f, 10, 3), ropa, V(0f, 0f, -0.05f), V(82f, 0f, 0f));
                    for (int i = 0; i < 2; i++)
                    {
                        float l = i == 0 ? -1f : 1f;
                        Pata(tronco, V(0.25f * l, 0.08f, 0.25f), 0.34f, 0.34f, 0.055f, 0.45f, 0.36f, i * 0.5f, false, piel);
                        Pz(tronco, "Munon", Cono(0.09f, 0.03f, 0.45f), piel, V(0.11f * l, -0.14f, -0.62f), V(-92f, 10f * l, 0f));
                    }
                    var cab = Nd(tronco, "Cabeza", V(0f, 0.1f, 0.48f));
                    Pz(cab, "Cara", Esf(0.15f), piel, Vector3.zero);
                    Ojos2(cab, 0.055f, 0.03f, 0.14f);
                    Anclas(cab, V(0f, 0.16f, 0f), tronco, V(0f, 0.22f, -0.12f), V(0f, -0.02f, 0.68f), V(0.42f, -0.08f, 0.15f), 0.85f);
                    Alto = 0.8f; Radio = 0.45f;
                    break;
                }
                case Silueta.Sabueso:
                {
                    tronco = Nd(Raiz, "Tronco", V(0f, 0.66f, 0f));
                    Pz(tronco, "Lomo", MallaProcedural.Capsula(0.21f, 1.0f, 10, 3), piel, Vector3.zero, V(90f, 0f, 0f));
                    Pz(tronco, "Pecho", Esf(0.25f), ropa, V(0f, 0f, 0.27f));
                    for (int i = 0; i < 4; i++)
                        Pata(tronco, V(i % 2 == 0 ? -0.18f : 0.18f, -0.05f, i < 2 ? 0.32f : -0.32f), 0.33f, 0.34f, 0.05f, 0f, 0.6f, i == 0 || i == 3 ? 0f : 0.5f, i < 2);
                    var cab = Nd(tronco, "Cabeza", V(0f, 0.2f, 0.56f));
                    Pz(cab, "Craneo", Esf(0.15f), piel, Vector3.zero);
                    Pz(cab, "Hocico", Caja(0.13f, 0.1f, 0.24f), dura, V(0f, -0.04f, 0.18f));
                    for (int i = 0; i < 2; i++) Pz(cab, "Oreja", Cono(0.05f, 0.002f, 0.16f, 4), ropa, V(i == 0 ? -0.09f : 0.09f, 0.16f, -0.02f));
                    Ojos2(cab, 0.065f, 0.05f, 0.13f);
                    Anclas(cab, V(0f, 0.16f, 0f), tronco, V(0f, 0.24f, -0.1f), V(0f, -0.02f, 0.55f), V(0.3f, 0f, 0.15f), 0.85f);
                    Alto = 1.15f; Radio = 0.4f;
                    break;
                }
                case Silueta.Arana:
                {
                    tronco = Nd(Raiz, "Tronco", V(0f, 0.55f, 0f));
                    Pz(tronco, "Abdomen", Esf(0.36f), ropa, V(0f, 0.08f, -0.3f), null, V(1f, 0.8f, 1.15f));
                    Pz(tronco, "Torax", Esf(0.23f), piel, V(0f, 0f, 0.14f));
                    for (int i = 0; i < 8; i++)
                    {
                        float l = i < 4 ? -1f : 1f, z = 0.28f - (i % 4) * 0.17f;
                        var eje = Nd(tronco, "Eje" + i, V(0.17f * l, 0f, z), V(0f, l * (45f + (i % 4) * 30f), 0f));
                        Pata(eje, Vector3.zero, 0.5f, 0.72f, 0.035f, 0.62f, 0.52f, (i % 4) * 0.25f + (i < 4 ? 0f : 0.5f), false, dura);
                    }
                    var cab = Nd(tronco, "Cabeza", V(0f, 0.04f, 0.36f));
                    Pz(cab, "Cara", Esf(0.13f), piel, Vector3.zero);
                    Ojos2(cab, 0.04f, 0.04f, 0.12f, 0.03f); Ojos2(cab, 0.085f, 0f, 0.1f, 0.022f);
                    for (int i = 0; i < 2; i++) Pz(cab, "Colmillo", Cono(0.03f, 0.002f, 0.17f, 4), dura, V(i == 0 ? -0.05f : 0.05f, -0.13f, 0.1f), V(180f, 0f, 0f));
                    Anclas(cab, V(0f, 0.14f, 0f), tronco, V(0f, 0.38f, -0.3f), V(0f, 0.02f, 0.5f), V(0.3f, 0.12f, 0.35f), 0.95f);
                    Alto = 1.0f; Radio = 0.55f;
                    break;
                }
                case Silueta.Gusano:
                {
                    tronco = Nd(Raiz, "Tronco", Vector3.zero);
                    for (int i = 0; i < 8; i++)
                    {
                        float r = 0.27f - i * 0.025f;
                        var s = Nd(tronco, "Seg" + i, V(0f, i == 0 ? 0.85f : i == 1 ? 0.55f : r, i == 0 ? 0.3f : i == 1 ? 0.2f : 0.3f - i * 0.27f));
                        Pz(s, "Anillo", Esf(r), i % 2 == 0 ? piel : ropa, Vector3.zero);
                        segmentos.Add(s);
                    }
                    var cab = segmentos[0];
                    Pz(cab, "Boca", MallaProcedural.Anillo(0.13f, 0.06f, 10), dura, V(0f, -0.03f, 0.27f), V(90f, 0f, 0f));
                    for (int i = 0; i < 6; i++) { float a = i * Mathf.PI / 3f; Pz(cab, "Diente", Cono(0.028f, 0.002f, 0.13f, 4), dura, V(Mathf.Cos(a) * 0.11f, -0.03f + Mathf.Sin(a) * 0.11f, 0.33f), V(90f, 0f, 0f)); }
                    Ojos2(cab, 0.11f, 0.14f, 0.21f);
                    Anclas(cab, V(0f, 0.27f, 0f), tronco, V(0f, 0.55f, -0.05f), V(0f, 0.55f, 0.55f), V(0.4f, 0.45f, 0.3f), 1f);
                    Alto = 1.2f; Radio = 0.45f;
                    break;
                }
                case Silueta.Bola:
                {
                    nucleo = Nd(Raiz, "Nucleo", V(0f, 0.6f, 0f));
                    Pz(nucleo, "Masa", Esf(0.55f), ropa, Vector3.zero);
                    for (int i = 0; i < 9; i++)
                    {
                        float a = i * 2.4f, y = 1f - (i + 0.5f) / 4.5f, r = Mathf.Sqrt(1f - y * y);
                        Pz(nucleo, "Bulto", Esf(0.16f), i % 3 == 0 ? dura : piel, V(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r) * 0.47f);
                    }
                    tronco = Nd(Raiz, "Tronco", V(0f, 0.6f, 0f));   // lo que no gira: ojos y adornos
                    Ojos2(tronco, 0.13f, 0.1f, 0.62f, 0.06f);
                    Anclas(tronco, V(0f, 0.66f, 0f), tronco, V(0f, 0.45f, -0.45f), V(0f, -0.15f, 0.66f), V(0.72f, 0f, 0.1f), 1.25f);
                    Alto = 1.25f; Radio = 0.6f;
                    break;
                }
                case Silueta.Medusa:
                {
                    tronco = Nd(Raiz, "Tronco", V(0f, 1.55f, 0f));
                    Pz(tronco, "Campana", MallaProcedural.Cupula(0.48f, 12, 4), piel, Vector3.zero);
                    Pz(tronco, "Borde", MallaProcedural.Anillo(0.46f, 0.08f, 14), dura, Vector3.zero);
                    Pz(tronco, "Vientre", Esf(0.22f), ropa, V(0f, -0.08f, 0f));
                    for (int i = 0; i < 7; i++)
                    {
                        float a = i * Mathf.PI * 2f / 7f;
                        var t = Nd(tronco, "Tentaculo" + i, V(Mathf.Sin(a) * 0.34f, -0.02f, Mathf.Cos(a) * 0.34f));
                        tentaculos.Add(t);
                        for (int k = 0; k < 3; k++)
                        {
                            Pz(t, "Tramo", MallaProcedural.Capsula(0.04f - k * 0.009f, 0.36f, 6, 2), k == 2 ? acento : ropa, V(0f, -0.17f, 0f));
                            t = Nd(t, "Union", V(0f, -0.32f, 0f)); tentaculos.Add(t);
                        }
                    }
                    Ojos2(tronco, 0.13f, 0.16f, 0.44f, 0.05f);
                    Anclas(tronco, V(0f, 0.5f, 0f), tronco, V(0f, 0.36f, -0.32f), V(0f, 0.02f, 0.5f), V(0.62f, -0.1f, 0f), 1f);
                    Alto = 2.1f; Radio = 0.5f;
                    break;
                }
                case Silueta.Avispon:
                {
                    tronco = Nd(Raiz, "Tronco", V(0f, 1.45f, 0f));
                    Pz(tronco, "Torax", Esf(0.2f), ropa, Vector3.zero);
                    Pz(tronco, "Abdomen", MallaProcedural.Capsula(0.19f, 0.6f, 10, 3), piel, V(0f, -0.14f, -0.38f), V(70f, 0f, 0f));
                    Pz(tronco, "Banda", MallaProcedural.Anillo(0.19f, 0.07f, 10), dura, V(0f, -0.14f, -0.38f), V(70f, 0f, 0f));
                    Pz(tronco, "Aguja", Cono(0.06f, 0.002f, 0.28f, 4), dura, V(0f, -0.27f, -0.74f), V(250f, 0f, 0f));
                    var cab = Nd(tronco, "Cabeza", V(0f, 0.04f, 0.26f));
                    Pz(cab, "Cara", Esf(0.13f), piel, Vector3.zero);
                    Ojos2(cab, 0.075f, 0.03f, 0.1f, 0.055f);
                    for (int i = 0; i < 4; i++)
                    {
                        float l = i % 2 == 0 ? -1f : 1f;
                        var a = Nd(tronco, "Ala" + i, V(0.08f * l, 0.15f, i < 2 ? 0.02f : -0.16f));
                        Pz(a, "Membrana", Caja(i < 2 ? 0.7f : 0.5f, 0.012f, i < 2 ? 0.24f : 0.17f), dura, V((i < 2 ? 0.37f : 0.27f) * l, 0f, -0.04f), V(0f, 20f * l, 0f));
                        alas.Add(a);
                    }
                    for (int i = 0; i < 6; i++) Pz(tronco, "Patita", MallaProcedural.Capsula(0.018f, 0.34f, 5, 1), dura, V(i % 2 == 0 ? -0.15f : 0.15f, -0.25f, 0.1f - (i / 2) * 0.11f), V(0f, 0f, i % 2 == 0 ? -25f : 25f));
                    Anclas(cab, V(0f, 0.14f, 0f), tronco, V(0f, 0.18f, -0.18f), V(0f, -0.08f, 0.38f), V(0.32f, -0.22f, 0.12f), 0.8f);
                    Alto = 1.9f; Radio = 0.4f;
                    break;
                }
                case Silueta.Raigon:
                {
                    tronco = Nd(Raiz, "Tronco", Vector3.zero);
                    for (int i = 0; i < 6; i++)
                        Pz(tronco, "Raiz", Cono(0.11f, 0.012f, 0.75f), ropa, V(Mathf.Sin(i * 1.05f) * 0.38f, 0.07f, Mathf.Cos(i * 1.05f) * 0.38f), V(92f, i * 60f, 0f));
                    var t = tronco;
                    for (int i = 0; i < 4; i++)
                    {
                        t = Nd(t, "Tallo" + i, V(0f, i == 0 ? 0f : 0.34f, 0f));
                        Pz(t, "Tramo", Cono(0.19f - i * 0.025f, 0.165f - i * 0.025f, 0.38f, 7), i % 2 == 0 ? ropa : piel, V(0f, 0.18f, 0f));
                        segmentos.Add(t);
                    }
                    var cab = Nd(t, "Cabeza", V(0f, 0.55f, 0.04f));
                    Pz(cab, "Bulbo", Esf(0.3f), piel, Vector3.zero);
                    for (int i = 0; i < 6; i++) { float a = i * Mathf.PI / 3f; Pz(cab, "Petalo", Cono(0.09f, 0.002f, 0.32f, 4), dura, V(Mathf.Cos(a) * 0.2f, Mathf.Sin(a) * 0.2f, 0.24f), V(Mathf.Sin(a) * -35f + 90f, Mathf.Cos(a) * 35f, 0f)); }
                    Ojo(cab, 0f, 0f, 0.3f, 0.09f);
                    Anclas(cab, V(0f, 0.32f, 0f), t, V(0f, 0.3f, -0.26f), V(0f, -0.35f, 0.28f), V(0.48f, -0.1f, 0.05f), 1.1f);
                    Alto = 1.9f; Radio = 0.45f;
                    break;
                }
                case Silueta.Jorobado:
                {
                    tronco = Nd(Raiz, "Tronco", V(0f, 0.62f, 0f));
                    for (int i = 0; i < 2; i++) Pata(tronco, V(i == 0 ? -0.24f : 0.24f, 0f, 0f), 0.3f, 0.3f, 0.11f, 0.02f, 0.56f, i * 0.5f);
                    Pz(tronco, "Vientre", Esf(0.32f), ropa, V(0f, 0.18f, 0.02f));
                    Pz(tronco, "Joroba", Esf(0.52f), piel, V(0f, 0.56f, -0.24f), null, V(1.05f, 1f, 0.95f));
                    var cab = Nd(tronco, "Cabeza", V(0f, 0.44f, 0.42f));
                    Pz(cab, "Cara", Esf(0.15f), piel, Vector3.zero);
                    Ojos2(cab, 0.055f, 0.02f, 0.14f);
                    for (int i = 0; i < 2; i++) Pz(tronco, "Brazo", MallaProcedural.Capsula(0.09f, 0.72f, 8, 2), ropa, V(i == 0 ? -0.48f : 0.48f, 0f, 0.15f), V(-14f, 0f, i == 0 ? -10f : 10f));
                    Anclas(cab, V(0f, 0.17f, 0f), tronco, V(0f, 1.05f, -0.3f), V(0f, 0.14f, 0.38f), V(0.66f, 0.02f, 0.28f), 1.35f);
                    Alto = 1.75f; Radio = 0.55f;
                    break;
                }
                case Silueta.Cabezon:
                {
                    tronco = Nd(Raiz, "Tronco", V(0f, 0.72f, 0f));
                    for (int i = 0; i < 2; i++) Pata(tronco, V(i == 0 ? -0.1f : 0.1f, 0f, 0f), 0.36f, 0.36f, 0.04f, 0f, 0.68f, i * 0.5f);
                    Pz(tronco, "Torso", MallaProcedural.Capsula(0.11f, 0.42f, 8, 2), ropa, V(0f, 0.16f, 0f));
                    for (int i = 0; i < 2; i++) Pz(tronco, "Brazo", MallaProcedural.Capsula(0.03f, 0.55f, 6, 1), piel, V(i == 0 ? -0.2f : 0.2f, 0.02f, 0.03f), V(0f, 0f, i == 0 ? -24f : 24f));
                    var cab = Nd(tronco, "Cabeza", V(0f, 0.8f, 0.02f));
                    Pz(cab, "Craneo", Esf(0.47f), piel, Vector3.zero);
                    Pz(cab, "Mandibula", Caja(0.4f, 0.11f, 0.2f), ropa, V(0f, -0.24f, 0.34f));
                    for (int i = 0; i < 4; i++) Pz(cab, "Diente", Cono(0.028f, 0.002f, 0.09f, 4), dura, V(-0.12f + 0.08f * i, -0.15f, 0.44f), V(180f, 0f, 0f));
                    Ojos2(cab, 0.15f, 0.05f, 0.44f, 0.07f);
                    Anclas(cab, V(0f, 0.5f, 0f), cab, V(0f, 0.3f, -0.4f), V(0f, -0.08f, 0.5f), V(0.66f, -0.3f, 0.05f), 1.2f);
                    Alto = 2.0f; Radio = 0.5f;
                    break;
                }
                case Silueta.Centauro:
                {
                    tronco = Nd(Raiz, "Tronco", V(0f, 0.82f, 0f));
                    Pz(tronco, "Grupa", MallaProcedural.Capsula(0.27f, 1.15f, 10, 3), ropa, V(0f, 0f, -0.2f), V(90f, 0f, 0f));
                    for (int i = 0; i < 4; i++)
                        Pata(tronco, V(i % 2 == 0 ? -0.22f : 0.22f, -0.08f, i < 2 ? 0.22f : -0.6f), 0.4f, 0.42f, 0.065f, 0f, 0.74f, i == 0 || i == 3 ? 0f : 0.5f, i < 2);
                    var alto = Nd(tronco, "Busto", V(0f, 0.1f, 0.3f));
                    Pz(alto, "Pecho", MallaProcedural.Capsula(0.19f, 0.72f, 10, 3), piel, V(0f, 0.34f, 0f));
                    for (int i = 0; i < 2; i++) Pz(alto, "Brazo", MallaProcedural.Capsula(0.055f, 0.62f, 8, 2), piel, V(i == 0 ? -0.3f : 0.3f, 0.28f, 0.1f), V(-30f, 0f, i == 0 ? -14f : 14f));
                    var cab = Nd(alto, "Cabeza", V(0f, 0.84f, 0.02f));
                    Pz(cab, "Cara", Esf(0.14f), piel, Vector3.zero);
                    Ojos2(cab, 0.05f, 0.02f, 0.13f);
                    Anclas(cab, V(0f, 0.16f, 0f), alto, V(0f, 0.42f, -0.24f), V(0f, 0.28f, 0.24f), V(0.48f, 0f, 0.3f), 1.15f);
                    Alto = 2.05f; Radio = 0.55f;
                    break;
                }
            }
        }

        // ------------------------------------------------------------ adornos
        void Colgar(Adorno a)
        {
            float g = grosor;
            switch (a)
            {
                case Adorno.Cristales:
                    for (int i = 0; i < 5; i++) Pz(lomo, "Cristal", Cono(0.075f * g, 0.004f, (0.42f - Mathf.Abs(i - 2) * 0.07f) * g, 5), dura, V((i - 2) * 0.1f * g, 0.08f, -0.02f), V(-30f, 0f, (2 - i) * 20f));
                    Pz(lomo, "Veta", Cono(0.04f * g, 0.004f, 0.3f * g, 5), acento, V(0.05f, 0.14f * g, -0.08f), V(-50f, 0f, -10f));
                    break;
                case Adorno.Campana:
                    Pz(cabeza, "Campana", Cono(0.24f * g, 0.08f * g, 0.3f * g, 10), dura, V(0f, 0.09f * g, 0f));
                    Pz(cabeza, "Asa", MallaProcedural.Anillo(0.05f * g, 0.025f, 8), dura, V(0f, 0.27f * g, 0f), V(90f, 0f, 0f));
                    Pz(cabeza, "Badajo", Esf(0.05f * g), acento, V(0f, -0.04f, 0.2f * g));
                    break;
                case Adorno.Cuernos:
                    for (int i = 0; i < 2; i++)
                    {
                        float l = i == 0 ? -1f : 1f;
                        Pz(cabeza, "Asta", Cono(0.07f * g, 0.04f * g, 0.3f * g), dura, V(0.17f * l * g, 0.02f, 0f), V(0f, 0f, -65f * l));
                        Pz(cabeza, "Punta", Cono(0.04f * g, 0.002f, 0.32f * g), dura, V(0.31f * l * g, 0.2f * g, 0.04f), V(20f, 0f, -12f * l));
                    }
                    break;
                case Adorno.Sacos:
                    Pz(lomo, "Saco", Esf(0.2f * g), acento, V(0f, 0.1f * g, -0.08f), null, V(0.85f, 1.15f, 0.85f));
                    Pz(lomo, "Saco", Esf(0.16f * g), piel, V(-0.22f * g, -0.04f, -0.04f));
                    Pz(lomo, "Saco", Esf(0.14f * g), piel, V(0.21f * g, -0.08f, -0.04f));
                    for (int i = 0; i < 3; i++) Pz(lomo, "Atadura", MallaProcedural.Anillo(0.07f * g, 0.025f, 8), dura, V((i - 1) * 0.22f * g, i == 1 ? 0.33f * g : 0.1f, -0.06f));
                    break;
                case Adorno.Puas:
                    for (int i = 0; i < 9; i++)
                    {
                        float x = (i % 3 - 1) * 55f, y = (i / 3 - 1) * 45f;
                        var n = Nd(lomo, "Pua", new Vector3((i % 3 - 1) * 0.12f * g, (i / 3 - 1) * 0.1f * g, 0f), V(-55f + y, 0f, -x));
                        Pz(n, "Espina", Cono(0.032f * g, 0.001f, 0.34f * g, 4), dura, V(0f, 0.17f * g, 0f));
                    }
                    break;
                case Adorno.Escudo:
                    Pz(frente, "Plancha", Caja(0.52f * g, 0.6f * g, 0.07f), dura, V(0f, -0.02f, 0.08f), V(-6f, 0f, 0f));
                    Pz(frente, "Mirilla", Caja(0.3f * g, 0.05f, 0.02f), acento, V(0f, 0.14f * g, 0.125f));
                    for (int i = 0; i < 4; i++) Pz(frente, "Remache", Esf(0.028f), ropa, V((i % 2 == 0 ? -0.2f : 0.2f) * g, (i < 2 ? 0.2f : -0.26f) * g, 0.12f));
                    break;
                case Adorno.Tubos:
                    for (int i = 0; i < 2; i++)
                    {
                        float l = i == 0 ? -1f : 1f;
                        Pz(lomo, "Tubo", MallaProcedural.Cilindro(0.08f * g, 0.62f * g, 8), dura, V(0.15f * l * g, 0.16f * g, -0.08f), V(-12f, 0f, -8f * l));
                        Pz(lomo, "Boca", MallaProcedural.Anillo(0.085f * g, 0.04f, 10), acento, V(0.19f * l * g, 0.47f * g, -0.14f), V(-12f, 0f, -8f * l));
                    }
                    Pz(lomo, "Caneria", MallaProcedural.Cilindro(0.04f * g, 0.34f * g, 6), ropa, V(0f, 0f, -0.08f), V(0f, 0f, 90f));
                    break;
                case Adorno.Antenas:
                    for (int i = 0; i < 2; i++)
                    {
                        float l = i == 0 ? -1f : 1f;
                        Pz(cabeza, "Varilla", MallaProcedural.Cilindro(0.016f * g, 0.55f * g, 5), dura, V(0.13f * l * g, 0.24f * g, -0.02f), V(0f, 0f, -28f * l));
                        Pz(cabeza, "Bulbo", Esf(0.055f * g), acento, V(0.26f * l * g, 0.49f * g, -0.02f));
                    }
                    break;
                case Adorno.Farol:
                    Pz(costado, "Vidrio", Esf(0.11f * g), acento, Vector3.zero);
                    Pz(costado, "Tapa", Cono(0.15f * g, 0.02f, 0.1f * g), dura, V(0f, 0.16f * g, 0f));
                    Pz(costado, "Base", MallaProcedural.Cilindro(0.12f * g, 0.04f, 8), dura, V(0f, -0.13f * g, 0f));
                    for (int i = 0; i < 4; i++) Pz(costado, "Reja", MallaProcedural.Cilindro(0.012f, 0.26f * g, 4), dura, V((i % 2 == 0 ? -0.09f : 0.09f) * g, 0f, (i < 2 ? -0.09f : 0.09f) * g));
                    Pz(costado, "Manija", MallaProcedural.Anillo(0.07f * g, 0.018f, 8), dura, V(0f, 0.26f * g, 0f), V(90f, 0f, 0f));
                    break;
                case Adorno.Cadenas:
                    for (int i = 0; i < 9; i++) Pz(costado, "Eslabon", MallaProcedural.Anillo(0.06f * g, 0.025f, 8), dura, V(i * 0.015f, 0.22f - i * 0.085f * g, 0.02f), V(90f, i % 2 * 90f, 0f));
                    Pz(costado, "Gancho", Cono(0.07f * g, 0.002f, 0.2f * g, 5), acento, V(0.14f, 0.12f - 9 * 0.085f * g, 0.02f), V(180f, 0f, 30f));
                    for (int i = 0; i < 4; i++) Pz(lomo, "Vuelta", MallaProcedural.Anillo(0.08f * g, 0.03f, 8), dura, V((i - 1.5f) * 0.12f * g, -i * 0.03f, 0.02f), V(90f, i % 2 * 70f, 0f));
                    break;
                case Adorno.Cola:
                {
                    var n = Nd(lomo, "Cola", V(0f, -0.15f * g, 0f), V(-70f, 0f, 0f));
                    for (int i = 0; i < 6; i++) Pz(n, "Vertebra", Esf((0.11f - i * 0.013f) * g), i % 2 == 0 ? piel : dura, V(0f, (0.1f + i * 0.14f) * g, -i * i * 0.012f * g));
                    Pz(n, "Aguijon", Cono(0.055f * g, 0.001f, 0.25f * g, 4), acento, V(0f, 0.98f * g, -0.38f * g), V(-35f, 0f, 0f));
                    break;
                }
                case Adorno.Hongos:
                    for (int i = 0; i < 4; i++)
                    {
                        var p = V((i - 1.5f) * 0.15f * g, (i % 2) * 0.12f * g, -0.04f - (i % 2) * 0.05f);
                        Pz(lomo, "Pie", MallaProcedural.Cilindro(0.035f * g, 0.2f * g, 6), piel, p + V(0f, 0.08f * g, 0f));
                        Pz(lomo, "Sombrero", MallaProcedural.Cupula((0.13f - (i % 2) * 0.03f) * g, 8, 3), i % 3 == 0 ? acento : dura, p + V(0f, 0.17f * g, 0f));
                    }
                    break;
                case Adorno.Corona:
                    Pz(cabeza, "Aro", MallaProcedural.Anillo(0.17f * g, 0.06f, 12), dura, V(0f, 0.04f, 0f));
                    for (int i = 0; i < 7; i++) { float r = i * Mathf.PI * 2f / 7f; Pz(cabeza, "Punta", Cono(0.038f * g, 0.001f, 0.2f * g, 4), i % 3 == 0 ? acento : dura, V(Mathf.Sin(r) * 0.17f * g, 0.16f * g, Mathf.Cos(r) * 0.17f * g)); }
                    break;
                case Adorno.Sierra:
                    Pz(costado, "Brazo", MallaProcedural.Cilindro(0.045f * g, 0.3f * g, 6), ropa, V(0f, 0f, -0.05f), V(90f, 0f, 0f));
                    Pz(costado, "Disco", MallaProcedural.Cilindro(0.25f * g, 0.035f, 14), dura, V(0f, 0f, 0.22f * g), V(0f, 0f, 90f));
                    Pz(costado, "Eje", Esf(0.055f * g), acento, V(0f, 0f, 0.22f * g));
                    for (int i = 0; i < 10; i++) { float r = i * Mathf.PI * 2f / 10f; Pz(costado, "Diente", Cono(0.04f * g, 0.001f, 0.12f * g, 4), dura, V(0f, Mathf.Sin(r) * 0.29f * g, 0.22f * g + Mathf.Cos(r) * 0.29f * g), V(90f - r * Mathf.Rad2Deg, 0f, 0f)); }
                    break;
                case Adorno.Mascara:
                    Pz(cabeza, "Careta", Caja(0.24f * g, 0.2f * g, 0.09f), dura, V(0f, -0.13f, 0.13f * g));
                    Pz(cabeza, "Filtro", MallaProcedural.Cilindro(0.07f * g, 0.14f * g, 8), ropa, V(0f, -0.17f, 0.22f * g), V(90f, 0f, 0f));
                    Pz(cabeza, "Rejilla", MallaProcedural.Anillo(0.065f * g, 0.02f, 8), acento, V(0f, -0.17f, 0.3f * g), V(90f, 0f, 0f));
                    Pz(cabeza, "Correa", MallaProcedural.Anillo(0.15f * g, 0.035f, 12), ropa, V(0f, -0.08f, 0f));
                    break;
                case Adorno.Velas:
                    for (int i = 0; i < 5; i++)
                    {
                        var p = V((i - 2) * 0.12f * g, -Mathf.Abs(i - 2) * 0.05f * g, -0.02f);
                        float h = (0.3f - Mathf.Abs(i - 2) * 0.05f) * g;
                        Pz(lomo, "Vela", MallaProcedural.Cilindro(0.032f * g, h, 6), dura, p + V(0f, h * 0.5f, 0f));
                        Pz(lomo, "Llama", Cono(0.038f * g, 0.001f, 0.11f * g, 5), acento, p + V(0f, h + 0.07f * g, 0f));
                    }
                    break;
            }
        }

        // La defensa se ve en el cuerpo, para poder leer el counter sin abrir el bestiario.
        void Marcas(Defensa d)
        {
            float g = grosor;
            switch (d)
            {
                case Defensa.Frente: Pz(frente, "Coraza", MallaProcedural.Cuna(new Vector3(0.42f * g, 0.34f * g, 0.14f * g)), dura, V(0f, -0.12f * g, 0.02f)); break;
                case Defensa.Caparazon: Caparazon = Pz(Raiz, "Caparazon", MallaProcedural.Anillo(Radio / Raiz.localScale.x * 1.25f, 0.035f, 18), acento, V(0f, Alto / Raiz.localScale.x * 0.5f, 0f)); break;
                case Defensa.Nuca: Pz(lomo, "Nuca", Esf(0.1f * g), acento, V(0f, 0.04f, -0.04f)); break;
                case Defensa.Espinas:
                    for (int i = 0; i < 6; i++) { float r = i * Mathf.PI / 3f; Pz(frente, "Espina", Cono(0.028f * g, 0.001f, 0.17f * g, 4), dura, V(Mathf.Sin(r) * 0.17f * g, Mathf.Cos(r) * 0.17f * g, 0.05f), V(90f, 0f, 0f)); }
                    break;
                case Defensa.Regenera:
                    for (int i = 0; i < 3; i++) Pz(frente, "Brote", Esf(0.04f * g), acento, V((i - 1) * 0.11f * g, (i % 2) * 0.1f * g - 0.08f, 0.02f));
                    break;
                case Defensa.Umbral: Pz(frente, "Placa", Caja(0.34f * g, 0.14f * g, 0.05f), dura, V(0f, 0.04f, 0.02f)); Pz(lomo, "Placa", Caja(0.4f * g, 0.18f * g, 0.06f), dura, V(0f, -0.12f * g, 0.02f)); break;
            }
        }

        // ------------------------------------------------------------ animacion
        public void Impacto() => golpe.Impulso(220f);

        // Camina segun lo recorrido; 'aviso' 0..1 es el amague del ataque; 'ira' acelera los movimientos de reposo.
        public void Animar(Vector3 posicion, float reloj, float dt, float aviso)
        {
            float metros = 0f;
            if (conPrevia) { var d = posicion - previa; d.y = 0f; metros = Mathf.Min(d.magnitude, 1f); }
            previa = posicion; conPrevia = true;
            Caminar(metros, reloj, dt, aviso);
        }

        public void Caminar(float metros, float reloj, float dt, float aviso)
        {
            fase = Mathf.Repeat(fase + metros / 0.9f, 1f);
            marcha = Mathf.MoveTowards(marcha, metros > 0.2f * dt ? 1f : 0f, 5f * dt);
            float retroceso = golpe.Tick(dt) * 0.6f;
            float respira = Mathf.Sin(reloj * 2.4f) * 0.015f;
            for (int i = 0; i < patas.Count; i++)
            {
                var a = apoyos[i];
                bool invertida = a.z >= 99f;
                var paso = AnimacionProcedural.Paso(fase + a.z, 0.35f, 0.14f);
                patas[i].Apoyar(a.x + paso.x * marcha, -a.y + paso.y * marcha, !invertida);
            }
            if (bipedo != null)
            {
                bipedo.Caminar(Vector3.forward * (fase * CuerpoBipedo.Zancada * 2f), 0.12f, reloj, dt);
                for (int i = 0; i < 2; i++) bipedo.Brazos[i].Pose(-50f - 110f * aviso + Mathf.Sin(reloj * 3f + i * 3f) * 10f, -18f);
                bipedo.Torso.localRotation = Quaternion.Euler((silueta == Silueta.Coloso ? 8f : 20f) - 30f * aviso - retroceso, 0f, 0f);
            }
            else if (tronco != null && silueta != Silueta.Gusano && silueta != Silueta.Raigon)
            {
                tronco.localRotation = Quaternion.Euler(-18f * aviso - retroceso, Mathf.Sin(reloj * 1.3f) * 3f, 0f);
                float baseY = silueta == Silueta.Zancas ? 1.6f : silueta == Silueta.Rastrero ? 0.34f : silueta == Silueta.Sabueso ? 0.66f : silueta == Silueta.Arana ? 0.55f
                    : silueta == Silueta.Bola ? 0.6f : silueta == Silueta.Medusa ? 1.55f : silueta == Silueta.Avispon ? 1.45f : silueta == Silueta.Jorobado ? 0.62f : silueta == Silueta.Cabezon ? 0.72f : 0.82f;
                bool vuela = silueta == Silueta.Medusa || silueta == Silueta.Avispon;
                tronco.localPosition = new Vector3(0f, baseY + respira + (vuela ? Mathf.Sin(reloj * 2f) * 0.1f : 0f), 0f);
            }
            for (int i = 0; i < alas.Count; i++) alas[i].localRotation = Quaternion.Euler(0f, 0f, (i % 2 == 0 ? -1f : 1f) * (15f + Mathf.Sin(reloj * 38f + i / 2) * 32f));
            for (int i = 0; i < tentaculos.Count; i++) tentaculos[i].localRotation = Quaternion.Euler(Mathf.Sin(reloj * 2.3f + i * 0.9f) * 14f - 55f * aviso * (i % 4 == 0 ? 1f : 0f), 0f, Mathf.Cos(reloj * 1.9f + i * 0.7f) * 10f);
            if (silueta == Silueta.Gusano)
                for (int i = 0; i < segmentos.Count; i++)
                {
                    var p = segmentos[i].localPosition;
                    p.x = Mathf.Sin((fase * 6.28f) + reloj * 2f - i * 0.8f) * 0.09f * Mathf.Min(1f, i * 0.4f);
                    if (i < 2) p.y = (i == 0 ? 0.85f : 0.55f) + Mathf.Sin(reloj * 2.6f - i) * 0.05f + (i == 0 ? 0.25f * aviso : 0f);
                    segmentos[i].localPosition = p;
                }
            if (silueta == Silueta.Raigon)
                for (int i = 0; i < segmentos.Count; i++)
                    segmentos[i].localRotation = Quaternion.Euler(Mathf.Sin(reloj * 1.4f + i * 0.6f) * 4f - 12f * aviso + retroceso * 0.3f, 0f, Mathf.Cos(reloj * 1.1f + i * 0.8f) * 4f);
            if (nucleo != null) { giro = Mathf.Repeat(giro + metros * 95f, 360f); nucleo.localRotation = Quaternion.Euler(giro, 0f, 0f); }
        }

        // Muerte: cada familia cae a su manera (k 0..1).
        public void Caer(float k)
        {
            k = Mathf.Clamp01(k); float s = Raiz.localScale.x;
            switch (silueta)
            {
                case Silueta.Medusa:
                case Silueta.Avispon:
                    Raiz.localRotation = Quaternion.Euler(40f * k, 200f * k, 60f * k); Raiz.localPosition = new Vector3(0f, -1.25f * k * k, 0f); break;
                case Silueta.Bola:
                case Silueta.Gusano:
                case Silueta.Arana:
                case Silueta.Rastrero:
                    Raiz.localScale = new Vector3(s, s * (1f - 0.65f * k), s); break;
                case Silueta.Raigon:
                    Raiz.localRotation = Quaternion.Euler(80f * k * k, 0f, 0f); break;
                case Silueta.Sabueso:
                case Silueta.Centauro:
                    Raiz.localRotation = Quaternion.Euler(0f, 0f, 88f * k); Raiz.localPosition = new Vector3(0f, 0.25f * k, 0f); break;
                default:
                    Raiz.localRotation = Quaternion.Euler(-86f * k * k, 0f, 0f); Raiz.localPosition = new Vector3(0f, 0.16f * k, 0f); break;
            }
        }

        public void Levantar(float escala) { Raiz.localRotation = Quaternion.identity; Raiz.localPosition = Vector3.zero; Raiz.localScale = Vector3.one * escala; }
    }
}
