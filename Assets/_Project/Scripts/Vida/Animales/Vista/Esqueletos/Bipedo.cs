using UnityEngine;

namespace SP.Vida.Fauna
{
    // Proporciones (/alto): pierna, torso, brazo, cuello, cabeza, ancho de hombros, ancho de cadera, encorvado (grados/100).
    // Huesos: cadera, columna1, columna2, cuello, cabeza, mandibula, pierna0/1_a/b/c, brazo0/1_a/b/c, cola1..4 (con 'rabo').
    public sealed class Bipedo : EsqueletoAnimal
    {
        readonly Transform[] a = new Transform[4], b = new Transform[4], mano = new Transform[4];
        readonly float[] l1 = new float[4], l2 = new float[4];
        readonly Vector3[] pie = new Vector3[2];
        Transform cadera, col1, col2, cuello, cabeza, mandibula;
        readonly Transform[] cola = new Transform[4];
        float H, pierna, brazo, yc, encorvado, hombros;
        bool nudillos;
        FichaAnimal f;

        public override void Construir(CuerpoAnimal c, FichaAnimal ficha)
        {
            f = ficha; H = f.Alto; nudillos = f.Marcha == "nudillos";
            pierna = f.P(0) * H; float torso = f.P(1) * H; brazo = f.P(2) * H; float cu = f.P(3) * H, cab = f.P(4) * H;
            hombros = f.P(5) * H; float anchoC = f.P(6) * H; encorvado = f.P(7) * 100f;
            c.U = pierna; yc = pierna * 0.93f;
            float prof = hombros * 0.34f * f.Buscar("cuerpo").NSeguro(0, 1f);
            cadera = c.Hueso("cadera", c.Modelo, new Vector3(0f, yc, 0f));
            col1 = c.Hueso("columna1", cadera, Vector3.zero, new Vector3(encorvado * 0.6f, 0f, 0f));
            col2 = c.Hueso("columna2", col1, new Vector3(0f, torso * 0.5f, 0f), new Vector3(encorvado * 0.4f, 0f, 0f));
            c.Elip(cadera, 0, new Vector3(anchoC * 0.55f, torso * 0.2f, prof * 0.85f));
            c.Tubo(col1, 0, Vector3.zero, new Vector3(0f, torso * 0.52f, 0f), anchoC * 0.44f, hombros * 0.36f);
            c.Elip(col2, 0, new Vector3(hombros * 0.52f, torso * 0.34f, prof), new Vector3(0f, torso * 0.27f, 0f));
            c.Elip(col2, 1, new Vector3(hombros * 0.34f, torso * 0.25f, prof * 0.4f), new Vector3(0f, torso * 0.24f, prof * 0.7f));
            var pz = f.Buscar("panza"); if (pz != null) { float k = pz.N(0, 1f); c.Elip(col1, 0, new Vector3(anchoC * 0.6f * k, torso * 0.28f * k, prof * 1.1f * k), new Vector3(0f, torso * 0.22f, prof * 0.25f)); }
            cuello = c.Hueso("cuello", col2, new Vector3(0f, torso * 0.5f, prof * 0.15f), new Vector3(-encorvado * 0.4f, 0f, 0f));
            c.Tubo(cuello, 0, Vector3.zero, new Vector3(0f, cu * 1.1f, 0f), cab * 0.28f, cab * 0.24f);
            cabeza = c.Hueso("cabeza", cuello, new Vector3(0f, cu + cab * 0.3f, 0f), new Vector3(-encorvado * 0.6f, 0f, 0f));
            float d = cab * 0.85f;
            c.Elip(cabeza, 0, new Vector3(d * 0.5f, d * 0.55f, d * 0.5f));
            var hoc = f.Buscar("hocico");
            float lh = d * hoc.NSeguro(0, 0.3f), gh = d * hoc.NSeguro(1, 0.28f);
            c.Elip(cabeza, 1, new Vector3(gh, gh * 0.75f, lh * 0.7f + gh * 0.3f), new Vector3(0f, -d * 0.18f, d * 0.4f + lh * 0.4f));
            for (int i = -1; i <= 1; i += 2) c.Elip(cabeza, 2, Vector3.one * d * 0.07f, new Vector3(i * d * 0.2f, d * 0.08f, d * 0.47f));
            mandibula = c.Hueso("mandibula", cabeza, new Vector3(0f, -d * 0.32f, d * 0.15f));
            c.Elip(mandibula, 1, new Vector3(gh * 0.85f, gh * 0.3f, gh * 0.7f + lh * 0.3f), new Vector3(0f, -gh * 0.1f, d * 0.28f + lh * 0.3f));
            c.Punta(cabeza, new Vector3(0f, -d * 0.2f, d * 0.6f + lh));
            Adornos.Cabeza(c, f, cabeza, d);

            var rb = f.Buscar("rabo");
            if (rb != null)
            {
                float largo = rb.N(0, 0.6f) * H;
                Transform padre = cadera; var pos = new Vector3(0f, 0f, -prof * 0.7f);
                for (int i = 0; i < 4; i++)
                {
                    cola[i] = c.Hueso("cola" + (i + 1), padre, pos, new Vector3(i == 0 ? -30f : 14f, 0f, 0f));
                    c.Tubo(cola[i], 0, Vector3.zero, new Vector3(0f, 0f, -largo * 0.27f), H * 0.035f, H * 0.025f);
                    padre = cola[i]; pos = new Vector3(0f, 0f, -largo * 0.25f);
                }
                c.Punta(padre, pos);
            }

            float g = Mathf.Max(hombros * 0.14f, H * 0.035f) * f.Buscar("patas").NSeguro(0, 1f);
            for (int i = 0; i < 4; i++)
            {
                bool esPierna = i < 2; float lado = i % 2 == 0 ? -1f : 1f;
                float total = esPierna ? pierna : brazo;
                l1[i] = total * 0.5f; l2[i] = total * 0.5f;
                string n = (esPierna ? "pierna" : "brazo") + (i % 2);
                var padre = esPierna ? cadera : col2;
                a[i] = c.Hueso(n + "_a", padre, esPierna ? new Vector3(lado * anchoC * 0.42f, 0f, 0f) : new Vector3(lado * hombros * 0.54f, torso * 0.4f, 0f));
                b[i] = c.Hueso(n + "_b", a[i], new Vector3(0f, -l1[i], 0f));
                mano[i] = c.Hueso(n + "_c", b[i], new Vector3(0f, -l2[i], 0f));
                c.Tubo(a[i], 0, new Vector3(0f, g * 0.5f, 0f), new Vector3(0f, -l1[i], 0f), g * (esPierna ? 1.25f : 1.1f), g * 0.8f);
                c.Tubo(b[i], 0, Vector3.zero, new Vector3(0f, -l2[i], 0f), g * 0.85f, g * 0.65f);
                if (esPierna) { c.Elip(mano[i], 1, new Vector3(g, g * 0.55f, g * 2f), new Vector3(0f, g * 0.55f, g * 0.9f)); c.Apoyo(mano[i], Vector3.zero); pie[i] = new Vector3(lado * anchoC * 0.55f, 0f, 0f); }
                else
                {
                    float m = g * f.Buscar("manos").NSeguro(0, 1f);
                    c.Elip(mano[i], 1, new Vector3(m * 0.8f, m, m * 0.7f), new Vector3(0f, -m * 0.5f, 0f));
                    if (nudillos) c.Apoyo(mano[i], new Vector3(0f, -m * 1.5f, 0f)); else c.Punta(mano[i], new Vector3(0f, -m * 1.5f, 0f));
                }
            }
        }

        public override void Base(CuerpoAnimal c, string clip, float t, float metros, Postura p)
        {
            p.Apoyado[2] = p.Apoyado[3] = nudillos;
            switch (clip)
            {
                case Clips.Quieto:
                    p.Dy = 0.01f * Marchas.Seno(t / 3f); p.Lomo = 2f * Marchas.Seno(t / 3f); p.Cabeza = 7f * Marchas.Seno(t / 4f); p.CabezaGiro = 25f * Marchas.Seno(t / 5.5f);
                    p.AlaSube = 6f * Marchas.Seno(t / 3f); p.ColaOnda = 10f; p.ColaFase = t / 3f;
                    break;
                case Clips.Caminar: Andar(c, metros, false, p); break;
                case Clips.Correr: Andar(c, metros, true, p); break;
                case Clips.Atacar:
                {
                    Marchas.Ataque(t, out var prep, out var g);
                    p.Cabeceo = -10f * prep + 18f * g; p.Dz = -0.08f * prep + 0.14f * g; p.Dy = -0.07f * prep;
                    p.AlaSube = 130f * prep + 30f * g; p.AlaBarrido = -20f * prep + 70f * g; p.Boca = 30f * g + 10f * prep; p.Cabeza = -10f * prep + 8f * g;
                    p.Apoyado[2] = p.Apoyado[3] = false; p.AlaPliegue = 0f;
                    break;
                }
                case Clips.Dano:
                {
                    float k = Marchas.Sacudida(t) * 1.6f;
                    p.Cabeza = -25f * k; p.Cabeceo = -10f * k; p.Alabeo = 7f * k; p.AlaSube = 45f * Mathf.Abs(k); p.Boca = 30f * Mathf.Abs(k);
                    break;
                }
                case Clips.Morir:
                {
                    float k = Mathf.SmoothStep(0f, 1f, t / 0.9f);
                    p.Cabeza = 30f * k; p.Lomo = -10f * k; p.AlaSube = 30f * k; p.Boca = 25f * k; p.Apoyado[2] = p.Apoyado[3] = false;
                    break;
                }
                default:
                {
                    float o = Marchas.Seno(t / 1.4f);
                    if (f.Reaccion == "ataca" || f.Reaccion == "embiste") { p.AlaPliegue = 0f; p.Cabeceo = -8f; p.AlaSube = 60f + 45f * o; p.Boca = 28f; p.Apoyado[2] = p.Apoyado[3] = false; }
                    else if (f.Reaccion == "huye") { p.CabezaGiro = 60f * o; p.Cabeza = -10f; p.Dy = -0.08f; p.AlaSube = 20f; }
                    else if (f.Reaccion == "congela") { p.Dy = -0.14f; p.Cabeza = -14f + o; p.Cabeceo = 12f; }
                    else { p.Cabeza = 10f * o; p.CabezaGiro = 20f * o; p.Cabeceo = 6f * o; }
                    break;
                }
            }
        }

        void Andar(CuerpoAnimal c, float metros, bool corre, Postura p)
        {
            Marchas.Ciclo(pierna, corre ? f.VelCorre : f.VelPaso, corre ? 0.42f : 0.62f, corre ? 0.7f : 0.55f, out var ciclo, out var rec, out var apoyo);
            float fase = metros / ciclo, ola = Marchas.Seno(fase);
            for (int i = 0; i < 2; i++)
            {
                bool planta = Marchas.Pie(fase + i * 0.5f, rec, apoyo, pierna * (corre ? 0.25f : 0.14f), out var z, out var y);
                p.Pie[i] = new Vector3(0f, y / c.U, z / c.U); p.Apoyado[i] = planta;
                if (nudillos)
                {
                    planta = Marchas.Pie(fase + i * 0.5f + 0.5f, rec, apoyo, brazo * 0.12f, out z, out y);
                    p.Pie[2 + i] = new Vector3(0f, y / c.U, z / c.U); p.Apoyado[2 + i] = planta;
                }
            }
            p.Dy = -0.05f - 0.025f * Mathf.Abs(ola) * (corre ? 2f : 1f); p.Alabeo = 3f * ola; p.Giro = 6f * ola;
            p.Cabeceo = corre ? 12f : 3f; p.AlaBarrido = (corre ? 45f : 25f) * ola; p.ColaOnda = 14f; p.ColaFase = fase;
        }

        // AlaSube / AlaBarrido mueven los brazos cuando no apoyan: elevacion lateral-frontal y balanceo (la derecha usa AlaDesfase).
        public override void Aplicar(CuerpoAnimal c, Postura p)
        {
            float u = c.U;
            cadera.localPosition = new Vector3(p.Dx * u, yc + p.Dy * u, p.Dz * u);
            cadera.localRotation = Quaternion.Euler(p.Cabeceo, p.Giro, p.Alabeo);
            col1.localRotation *= Quaternion.Euler(-p.Lomo * 0.5f, -p.Giro * 0.8f, 0f);
            col2.localRotation *= Quaternion.Euler(-p.Lomo * 0.5f, -p.Giro * 0.8f, 0f);
            cuello.localRotation *= Quaternion.Euler(p.Cuello, p.CuelloGiro, 0f);
            cabeza.localRotation *= Quaternion.Euler(p.Cabeza, p.CabezaGiro, p.CabezaAlabeo);
            mandibula.localRotation = Quaternion.Euler(p.Boca, 0f, 0f);
            if (cola[0] != null)
                for (int i = 0; i < 4; i++) cola[i].localRotation *= Quaternion.Euler(p.Cola * 0.25f, p.ColaOnda * Marchas.Seno(p.ColaFase - i * 0.15f), 0f);
            var raiz = c.Modelo; var rot = raiz.rotation;
            for (int i = 0; i < 4; i++)
            {
                float lado = i % 2 == 0 ? -1f : 1f;
                if (i < 2)
                {
                    var suelo = raiz.TransformPoint(pie[i] + p.Pie[i] * u);
                    Marchas.Resolver(a[i], b[i], l1[i], l2[i], suelo, rot * new Vector3(lado * 0.15f, 0f, 1f), rot);
                    mano[i].rotation = rot;
                    continue;
                }
                if (nudillos && (p.Apoyado[i] || p.Pie[i].y > 0f))
                {
                    var hombro = raiz.InverseTransformPoint(a[i].position);
                    float m = -mano[i].localPosition.y;
                    float alcance = f.Buscar("patas").NSeguro(0, 1f) * Mathf.Max(hombros * 0.14f, H * 0.035f) * f.Buscar("manos").NSeguro(0, 1f) * 1.5f;
                    var meta = new Vector3(hombro.x + lado * hombros * 0.08f, alcance, hombro.z + H * 0.03f) + p.Pie[i] * u;
                    Marchas.Resolver(a[i], b[i], l1[i], l2[i], raiz.TransformPoint(meta), rot * new Vector3(lado, 0f, -0.6f), rot);
                    mano[i].rotation = rot;
                }
                else
                {
                    float sube = p.AlaSube + (i == 3 ? p.AlaDesfase : 0f), atras = p.AlaBarrido * (i == 2 ? 1f : -1f);
                    if (p.AlaPliegue < 0.5f) atras = -Mathf.Abs(p.AlaBarrido);
                    a[i].rotation = rot * Quaternion.Euler(atras, 0f, 0f) * Quaternion.Euler(0f, 0f, lado * (10f + sube));
                    b[i].localRotation = Quaternion.Euler(-15f - p.Pinza, 0f, 0f);
                }
            }
        }
    }
}
