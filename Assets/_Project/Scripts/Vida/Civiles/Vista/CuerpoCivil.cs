using System.Collections.Generic;
using UnityEngine;
using SP.Enemigos;

namespace SP.Vida.Gente
{
    public enum Hueso { Cadera, Columna1, Columna2, Cuello, Cabeza, BrazoI, AnteI, ManoI, BrazoD, AnteD, ManoD, MusloI, CanillaI, PieI, MusloD, CanillaD, PieD, Objeto, Puesto, Telefono }

    // Esqueleto bipedo del civil (piernas: PataDeDosHuesos; brazos: IK 3D propia) + mallas fusionadas por hueso + clips.
    // Origen en el piso entre los pies, frente +Z. Posar es funcion pura de (clip, t, metros).
    public sealed partial class CuerpoCivil : ICuerpoVida
    {
        public FichaCivil Ficha { get; private set; }
        public FamiliaCivil Familia { get; private set; }
        public Transform Raiz { get; private set; }
        public Transform Modelo { get; private set; }
        readonly Transform[] hueso = new Transform[20];
        public Transform Nodo(Hueso h) => hueso[(int)h];
        PataDeDosHuesos pataI, pataD;
        readonly List<Transform> huesos = new List<Transform>(), apoyos = new List<Transform>();
        public IReadOnlyList<Transform> Huesos => huesos;
        public IReadOnlyList<Transform> Apoyos => apoyos;
        public float Alto => H;
        public float Radio => Mathf.Max(0.22f, AnchoHombros * 0.5f + 0.06f);

        // ---------------- medidas en metros (para Vestir)
        public float H, LPierna, AltoPie, LMuslo, LCanilla, LTorso, LBrazo, LAntebrazo, LMano, LCuello, HCabeza, AnchoHombros, AnchoCadera, Grosor, AnchoTorso, ProfTorso;
        public float AltoCadera => LPierna;
        public float AltoHombro => LPierna + LTorso - 0.02f * H;
        // ---------------- colores de la ficha
        public Color Piel, Ropa, Pantalon, Detalle, Pelo;
        // ---------------- objeto de oficio: puntos de agarre en su espacio local (metros)
        public Vector3 AgarreI, AgarreD;
        public bool TieneObjeto;

        readonly Pose pose = new Pose();

        // ---------------- armado
        struct Trozo { public Mesh malla; public Matrix4x4 m; public Color color; public bool luz; }
        readonly List<Trozo>[] trozos = new List<Trozo>[20];

        public void Pieza(Hueso h, Mesh malla, Color color, Vector3 pos, Vector3 rot = default, Vector3? escala = null, bool luz = false)
        {
            var l = trozos[(int)h] ?? (trozos[(int)h] = new List<Trozo>());
            l.Add(new Trozo { malla = malla, m = Matrix4x4.TRS(pos, Quaternion.Euler(rot), escala ?? Vector3.one), color = color, luz = luz });
        }
        // Atajos: caja (con bisel), cilindro, capsula, esfera y barra entre dos puntos.
        public void Caja(Hueso h, Color c, Vector3 pos, Vector3 tam, Vector3 rot = default, float bisel = 0f) => Pieza(h, MallaProcedural.Caja(tam, bisel), c, pos, rot);
        public void Cilindro(Hueso h, Color c, Vector3 pos, float radio, float alto, Vector3 rot = default, int lados = 8) => Pieza(h, MallaProcedural.Cilindro(radio, alto, lados), c, pos, rot);
        public void Cono(Hueso h, Color c, Vector3 pos, float radioBase, float radioTope, float alto, Vector3 rot = default, int lados = 10) => Pieza(h, MallaProcedural.TroncoDeCono(radioBase, radioTope, alto, lados), c, pos, rot);
        public void Capsula(Hueso h, Color c, Vector3 pos, float radio, float alto, Vector3 rot = default, int lados = 8) => Pieza(h, MallaProcedural.Capsula(radio, alto, lados, 2), c, pos, rot);
        public void Esfera(Hueso h, Color c, Vector3 pos, float radio, Vector3? escala = null, int lados = 10) => Pieza(h, MallaProcedural.Capsula(radio, radio * 2f, lados, 3), c, pos, default, escala);
        public void Aro(Hueso h, Color c, Vector3 pos, float radio, float grosor, Vector3 rot = default) => Pieza(h, MallaProcedural.Anillo(radio, grosor, 12), c, pos, rot);
        public void Barra(Hueso h, Color c, Vector3 a, Vector3 b, float radio, int lados = 6)
        {
            var d = b - a; float l = d.magnitude; if (l < 1e-4f) return;
            Pieza(h, MallaProcedural.Cilindro(radio, l, lados), c, (a + b) * 0.5f, Quaternion.FromToRotation(Vector3.up, d / l).eulerAngles);
        }

        static readonly Dictionary<string, Mesh> fusionadas = new Dictionary<string, Mesh>();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => fusionadas.Clear();

        void Fusionar()
        {
            for (int b = 0; b < trozos.Length; b++)
            {
                if (trozos[b] == null || hueso[b] == null) continue;
                for (int pasada = 0; pasada < 2; pasada++)
                {
                    bool luz = pasada == 1;
                    if (!trozos[b].Exists(t => t.luz == luz)) continue;
                    string clave = Ficha.Id + ":" + b + ":" + pasada + ":" + Ficha.Alto + ":" + string.Join(",", Ficha.Colores);
                    if (!fusionadas.TryGetValue(clave, out var m) || m == null) fusionadas[clave] = m = Unir(trozos[b], luz, clave);
                    var go = new GameObject("Malla" + (luz ? "Luz" : ""));
                    go.transform.SetParent(hueso[b], false);
                    go.AddComponent<MeshFilter>().sharedMesh = m;
                    var r = go.AddComponent<MeshRenderer>();
                    r.sharedMaterial = luz ? Paleta.Luz : Paleta.Material;
                    r.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off;
                }
                trozos[b] = null;
            }
        }

        static Mesh Unir(List<Trozo> lista, bool luz, string nombre)
        {
            var v = new List<Vector3>(); var n = new List<Vector3>(); var uv = new List<Vector2>(); var tri = new List<int>();
            foreach (var t in lista)
            {
                if (t.luz != luz) continue;
                int b = v.Count;
                var tv = t.malla.vertices; var tn = t.malla.normals; var tt = t.malla.triangles;
                var u = Paleta.Uv(t.color);
                var normal = t.m.inverse.transpose;
                bool espejo = t.m.determinant < 0f;
                for (int i = 0; i < tv.Length; i++) { v.Add(t.m.MultiplyPoint3x4(tv[i])); n.Add(normal.MultiplyVector(tn[i]).normalized); uv.Add(u); }
                for (int i = 0; i < tt.Length; i += 3) { tri.Add(b + tt[i]); tri.Add(b + tt[i + (espejo ? 2 : 1)]); tri.Add(b + tt[i + (espejo ? 1 : 2)]); }
            }
            var m = new Mesh { name = "CIV_" + nombre };
            m.SetVertices(v); m.SetNormals(n); m.SetUVs(0, uv); m.SetTriangles(tri, 0); m.RecalculateBounds();
            return m;
        }

        Transform Crear(Hueso h, Transform padre, Vector3 pos)
        {
            var t = KitDeEnemigo.Nodo(padre, h.ToString(), pos);
            hueso[(int)h] = t; return t;
        }

        public static CuerpoCivil Armar(FichaCivil f, FamiliaCivil familia, Transform padre)
        {
            var c = new CuerpoCivil { Ficha = f, Familia = familia };
            c.Medir();
            c.Raiz = new GameObject("CIV " + f.Id).transform;
            c.Raiz.SetParent(padre, false);
            c.Modelo = KitDeEnemigo.Nodo(c.Raiz, "Modelo", Vector3.zero);
            c.Esqueletar();
            c.Vestuario();
            familia?.Vestir(c);
            c.Fusionar();
            c.Nodo(Hueso.Puesto).gameObject.SetActive(false);
            c.Nodo(Hueso.Telefono).gameObject.SetActive(false);
            c.Posar(SP.Vida.Clips.Quieto, 0f, 0f);
            return c;
        }

        void Medir()
        {
            var f = Ficha;
            H = f.Alto;
            LPierna = f.Pierna * H; AltoPie = 0.042f * H;
            LMuslo = LCanilla = (LPierna - AltoPie) * 0.5f;
            LTorso = f.Torso * H; LCuello = f.Cuello * H; HCabeza = f.Cabeza * H;
            LBrazo = f.Brazo * H * 0.45f; LAntebrazo = f.Brazo * H * 0.42f; LMano = f.Brazo * H * 0.13f;
            AnchoHombros = f.Hombros * H; AnchoCadera = f.Cadera * H;
            switch (f.Complexion)
            {
                case "delgada": Grosor = 0.8f; break;
                case "atletica": Grosor = 1.08f; break;
                case "robusta": Grosor = 1.22f; break;
                case "corpulenta": Grosor = 1.45f; break;
                case "panzona": Grosor = 1.12f; break;
                default: Grosor = 1f; break;
            }
            AnchoTorso = AnchoHombros * 0.82f;
            ProfTorso = 0.11f * H * Grosor;
            Piel = Paleta.Hex(f.Colores[0]); Ropa = Paleta.Hex(f.Colores[1]); Pantalon = Paleta.Hex(f.Colores[2]); Detalle = Paleta.Hex(f.Colores[3]); Pelo = Paleta.Hex(f.Colores[4]);
        }

        void Esqueletar()
        {
            var cadera = Crear(Hueso.Cadera, Modelo, new Vector3(0f, LPierna, 0f));
            var c1 = Crear(Hueso.Columna1, cadera, Vector3.zero);
            var c2 = Crear(Hueso.Columna2, c1, new Vector3(0f, LTorso * 0.5f, 0f));
            var cuello = Crear(Hueso.Cuello, c2, new Vector3(0f, LTorso * 0.5f, 0f));
            Crear(Hueso.Cabeza, cuello, new Vector3(0f, LCuello, 0f));
            for (int i = 0; i < 2; i++)
            {
                float lado = i == 0 ? -1f : 1f;
                var b = Crear(i == 0 ? Hueso.BrazoI : Hueso.BrazoD, c2, new Vector3(AnchoHombros * 0.5f * lado, LTorso * 0.5f - 0.035f * H, 0f));
                var a = Crear(i == 0 ? Hueso.AnteI : Hueso.AnteD, b, new Vector3(0f, -LBrazo, 0f));
                Crear(i == 0 ? Hueso.ManoI : Hueso.ManoD, a, new Vector3(0f, -LAntebrazo, 0f));
                var p = new PataDeDosHuesos(cadera, i == 0 ? "PiernaI" : "PiernaD", new Vector3(AnchoCadera * 0.3f * lado, 0f, 0f), LMuslo, LCanilla);
                if (i == 0) pataI = p; else pataD = p;
                hueso[(int)(i == 0 ? Hueso.MusloI : Hueso.MusloD)] = p.Cadera;
                hueso[(int)(i == 0 ? Hueso.CanillaI : Hueso.CanillaD)] = p.Rodilla;
                hueso[(int)(i == 0 ? Hueso.PieI : Hueso.PieD)] = p.Pie;
                apoyos.Add(KitDeEnemigo.Nodo(p.Pie, "Apoyo", new Vector3(0f, -AltoPie, 0f)));
            }
            Crear(Hueso.Objeto, Modelo, Vector3.zero);
            Crear(Hueso.Puesto, Raiz, Vector3.zero);
            Crear(Hueso.Telefono, Nodo(Hueso.ManoD), new Vector3(0f, -LMano * 0.6f, 0.03f));
            huesos.Add(Modelo);
            for (int i = 0; i <= (int)Hueso.Objeto; i++) huesos.Add(hueso[i]);
            guardaP = new Vector3[huesos.Count]; guardaR = new Quaternion[huesos.Count];
            fijaP = new Vector3[huesos.Count]; fijaR = new Quaternion[huesos.Count]; ultima = new Quaternion[huesos.Count];
            esDeArriba = new bool[huesos.Count];
            for (int i = 0; i < huesos.Count; i++)
                for (int b = (int)Hueso.Columna1; b <= (int)Hueso.PieD; b++) if (huesos[i] == hueso[b]) esDeArriba[i] = true;
            for (int i = 0; i < huesos.Count; i++) if (huesos[i] == hueso[(int)Hueso.Objeto]) esDeArriba[i] = true;
        }

        // Cuerpo base: tronco, cabeza con cara, brazos, manos, piernas y calzado.
        void Vestuario()
        {
            float g = Grosor, t = LTorso, w = AnchoTorso, d = ProfTorso;
            float rBrazo = 0.022f * H * g, rPierna = 0.036f * H * g;
            var prendas = Ficha.Prendas;
            bool Lleva(string p) => System.Array.IndexOf(prendas, p) >= 0;
            bool shorts = Lleva("shorts"), mangaCorta = Lleva("mangacorta");

            Caja(Hueso.Cadera, Pantalon, new Vector3(0f, 0.02f * H, 0f), new Vector3(AnchoCadera, 0.09f * H, d * 0.95f), default, 0.02f * H);
            Caja(Hueso.Columna1, Ropa, new Vector3(0f, t * 0.27f, 0f), new Vector3((w + AnchoCadera) * 0.48f, t * 0.55f, d * 0.95f), default, 0.02f * H);
            float ancho2 = Ficha.Complexion == "atletica" ? w * 1.12f : w;
            Caja(Hueso.Columna2, Ropa, new Vector3(0f, t * 0.24f, 0f), new Vector3(ancho2, t * 0.52f, d), default, 0.03f * H);
            if (Ficha.Complexion == "panzona") Esfera(Hueso.Columna1, Ropa, new Vector3(0f, t * 0.22f, d * 0.3f), w * 0.36f, new Vector3(1.1f, 1f, 0.95f));
            Cilindro(Hueso.Cuello, Piel, new Vector3(0f, LCuello * 0.5f, 0f), 0.026f * H * Mathf.Min(g, 1.2f), LCuello + 0.02f * H);

            float r = HCabeza * 0.5f;
            Esfera(Hueso.Cabeza, Piel, new Vector3(0f, r, 0f), r, new Vector3(0.88f, 1f, 0.92f), 12);
            float cara = r * 0.86f;
            for (int i = -1; i <= 1; i += 2)
            {
                Caja(Hueso.Cabeza, Color.white, new Vector3(i * r * 0.32f, r * 1.08f, cara), new Vector3(r * 0.24f, r * 0.14f, r * 0.08f));
                Caja(Hueso.Cabeza, new Color(0.08f, 0.06f, 0.05f), new Vector3(i * r * 0.32f, r * 1.08f, cara + r * 0.05f), new Vector3(r * 0.1f, r * 0.11f, r * 0.05f));
                Caja(Hueso.Cabeza, Pelo, new Vector3(i * r * 0.33f, r * 1.26f, cara + r * 0.01f), new Vector3(r * 0.3f, r * 0.07f, r * 0.08f));
                Esfera(Hueso.Cabeza, Piel, new Vector3(i * r * 0.88f, r, 0f), r * 0.18f, new Vector3(0.5f, 1f, 0.8f), 8);
            }
            Caja(Hueso.Cabeza, Piel * 0.92f, new Vector3(0f, r * 0.86f, cara + r * 0.06f), new Vector3(r * 0.17f, r * 0.28f, r * 0.2f), default, r * 0.04f);
            Caja(Hueso.Cabeza, new Color(0.45f, 0.18f, 0.17f), new Vector3(0f, r * 0.55f, cara - r * 0.04f), new Vector3(r * 0.36f, r * 0.08f, r * 0.08f));

            for (int i = 0; i < 2; i++)
            {
                Hueso brazo = i == 0 ? Hueso.BrazoI : Hueso.BrazoD, ante = i == 0 ? Hueso.AnteI : Hueso.AnteD, mano = i == 0 ? Hueso.ManoI : Hueso.ManoD;
                float lado = i == 0 ? -1f : 1f;
                Esfera(brazo, Ropa, Vector3.zero, rBrazo * 1.3f, null, 8);
                Capsula(brazo, Ropa, new Vector3(0f, -LBrazo * 0.5f, 0f), rBrazo * 1.1f, LBrazo + rBrazo);
                Capsula(ante, mangaCorta ? Piel : Ropa, new Vector3(0f, -LAntebrazo * 0.5f, 0f), rBrazo * 0.95f, LAntebrazo + rBrazo);
                Caja(mano, Piel, new Vector3(0f, -LMano * 0.45f, 0f), new Vector3(rBrazo * 1.3f, LMano * 0.9f, rBrazo * 2f), default, rBrazo * 0.4f);
                Caja(mano, Piel, new Vector3(0f, -LMano * 0.3f, rBrazo * 1.2f), new Vector3(rBrazo * 0.6f, LMano * 0.45f, rBrazo * 0.6f), new Vector3(-30f, 0f, 0f), rBrazo * 0.15f);

                Hueso muslo = i == 0 ? Hueso.MusloI : Hueso.MusloD, canilla = i == 0 ? Hueso.CanillaI : Hueso.CanillaD, pie = i == 0 ? Hueso.PieI : Hueso.PieD;
                Capsula(muslo, Pantalon, new Vector3(0f, -LMuslo * 0.5f, 0f), rPierna, LMuslo + rPierna);
                Capsula(canilla, shorts ? Piel : Pantalon, new Vector3(0f, -LCanilla * 0.5f, 0f), rPierna * 0.82f, LCanilla + rPierna * 0.6f);
                var zapato = Detalle * 0.45f; zapato.a = 1f;
                Caja(pie, zapato, new Vector3(0f, -AltoPie * 0.45f, 0.028f * H), new Vector3(rPierna * 1.9f, AltoPie * 1.1f, 0.14f * H), default, AltoPie * 0.3f);
                if (Lleva("botas")) Cilindro(canilla, zapato, new Vector3(0f, -LCanilla * 0.78f, 0f), rPierna * 1.05f, LCanilla * 0.46f, default, 10);
                if (Lleva("guantes")) Caja(mano, Detalle, new Vector3(0f, -LMano * 0.5f, 0f), new Vector3(rBrazo * 1.7f, LMano * 1.05f, rBrazo * 2.4f), default, rBrazo * 0.5f);
                if (Lleva("rodilleras")) Caja(canilla, Detalle, new Vector3(0f, -0.01f * H, rPierna * 0.7f), new Vector3(rPierna * 1.9f, 0.07f * H, rPierna * 0.9f), default, 0.01f);
                if (Lleva("hombreras")) Esfera(brazo, Detalle, new Vector3(lado * rBrazo * 0.4f, 0f, 0f), rBrazo * 2.1f, new Vector3(1.2f, 0.7f, 1.1f), 8);
            }
            Prendas.Vestir(this);
            Caja(Hueso.Telefono, new Color(0.08f, 0.08f, 0.1f), Vector3.zero, new Vector3(0.075f, 0.15f, 0.012f), default, 0.004f);
            Pieza(Hueso.Telefono, MallaProcedural.Caja(new Vector3(0.062f, 0.125f, 0.004f)), Color.white, new Vector3(0f, 0f, -0.008f), default, null, true);
        }

        // ---------------- pose
        Vector3[] guardaP, fijaP; Quaternion[] guardaR, fijaR, ultima; bool[] esDeArriba;

        public void Mezclar(string clip, float t, float metros, float peso)
        {
            for (int i = 0; i < huesos.Count; i++) { guardaP[i] = huesos[i].localPosition; guardaR[i] = huesos[i].localRotation; }
            var i0 = Tobillo(pataI); var d0 = Tobillo(pataD);
            Posar(clip, t, metros);
            if (peso >= 1f) return;
            var i1 = Tobillo(pataI); var d1 = Tobillo(pataD);
            for (int i = 0; i < huesos.Count; i++)
            {
                huesos[i].localPosition = Vector3.Lerp(guardaP[i], huesos[i].localPosition, peso);
                huesos[i].localRotation = Quaternion.Slerp(guardaR[i], huesos[i].localRotation, peso);
            }
            // De pie, los tobillos van en linea recta de una pose a la otra y las piernas se resuelven de nuevo: el pie no se hunde.
            if (Quaternion.Angle(Modelo.localRotation, Quaternion.identity) > 20f) return;
            var cadera = Nodo(Hueso.Cadera);
            var ni = Vector3.Lerp(i0, i1, peso); var nd = Vector3.Lerp(d0, d1, peso);
            ni.y = Mathf.Max(ni.y, AltoPie); nd.y = Mathf.Max(nd.y, AltoPie);
            Pierna(pataI, -1f, ni - new Vector3(-AnchoCadera * 0.3f, AltoPie, 0f), cadera.localPosition, cadera.localRotation);
            Pierna(pataD, 1f, nd - new Vector3(AnchoCadera * 0.3f, AltoPie, 0f), cadera.localPosition, cadera.localRotation);
        }

        Vector3 Tobillo(PataDeDosHuesos p) => Modelo.InverseTransformPoint(p.Pie.position);

        // Pose mostrada, para mezclar desde ella al cambiar de clip.
        public void Guardar()
        {
            for (int i = 0; i < huesos.Count; i++) { fijaP[i] = huesos[i].localPosition; fijaR[i] = huesos[i].localRotation; }
        }
        public void Restaurar()
        {
            for (int i = 0; i < huesos.Count; i++) { huesos[i].localPosition = fijaP[i]; huesos[i].localRotation = fijaR[i]; }
        }

        // Tope de velocidad angular de todos los huesos y el objeto. Los clips solos ya cumplen: solo actua al cambiar de clip.
        bool conUltima;
        public void OlvidarGiro() => conUltima = false;
        public void LimitarGiro(float maximo)
        {
            for (int i = 0; i < huesos.Count; i++)
            {
                var h = huesos[i];
                if (!esDeArriba[i]) continue;
                if (conUltima) h.localRotation = Quaternion.RotateTowards(ultima[i], h.localRotation, maximo);
                ultima[i] = h.localRotation;
            }
            conUltima = true;
            // Si una pierna frenada dejo un pie bajo el piso, se levanta el cuerpo lo justo.
            if (Quaternion.Angle(Modelo.localRotation, Quaternion.identity) > 20f) return;
            float bajo = Mathf.Min(Modelo.InverseTransformPoint(pataI.Pie.position).y, Modelo.InverseTransformPoint(pataD.Pie.position).y) - AltoPie;
            if (bajo < -0.015f) Modelo.localPosition += new Vector3(0f, -bajo, 0f);
        }

        public void Aplicar(Pose p)
        {
            Modelo.localRotation = Quaternion.Euler(p.cuerpoX, 0f, p.cuerpoZ);
            Modelo.localPosition = new Vector3(0f, p.cuerpoY * H, p.cuerpoAvance * H);

            var cadera = Nodo(Hueso.Cadera);
            // Nunca del todo estirada (0.02): la IK de dos huesos salta cerca de la extension completa.
            var posCadera = new Vector3(p.caderaX * H, LPierna - (0.02f + 0.98f * Mathf.Clamp(p.bajar, 0f, 0.8f)) * (LPierna - AltoPie), p.caderaZ * H);
            var giroCadera = Quaternion.Euler(0f, p.caderaGiro, 0f);
            cadera.localPosition = posCadera; cadera.localRotation = giroCadera;
            Pierna(pataI, -1f, p.pieI * H, posCadera, giroCadera);
            Pierna(pataD, 1f, p.pieD * H, posCadera, giroCadera);

            float enc = Ficha.Encorvado * (1f - p.recto);
            var columna = Quaternion.Euler(p.inclinar * 0.5f + enc * 20f, p.girar * 0.5f, -p.ladear * 0.5f);
            Nodo(Hueso.Columna1).localRotation = columna; Nodo(Hueso.Columna2).localRotation = columna;
            Nodo(Hueso.Cuello).localRotation = Quaternion.Euler(-enc * 22f + p.cabezaX * 0.35f, p.cabezaY * 0.35f, 0f);
            Nodo(Hueso.Cabeza).localRotation = Quaternion.Euler(-enc * 10f + p.cabezaX * 0.65f, p.cabezaY * 0.65f, 0f);

            var obj = Nodo(Hueso.Objeto);
            bool porPorte = !p.objeto;
            if (porPorte)
            {
                float ai = p.adelanteI, ad = p.adelanteD, bi = p.abrirI, bd = p.abrirD, ci = p.codoI, cd = p.codoD;
                Portar(p);
                if (p.libre) { p.adelanteI = ai; p.adelanteD = ad; p.abrirI = bi; p.abrirD = bd; p.codoI = ci; p.codoD = cd; }
            }
            if (p.libre) p.agarraI = p.agarraD = false;
            bool enMano = p.objetoEnManoD || p.objetoEnManoI;
            if (!enMano) { obj.localPosition = p.objetoPos * H; obj.localRotation = Quaternion.Euler(p.objetoGiro); }

            Brazo(false, p.ikI || p.agarraI, p.agarraI ? ObjetoEnCuerpo(AgarreI) : p.manoI * H, p.adelanteI, p.abrirI, p.codoI, p.poloI);
            Brazo(true, p.ikD || p.agarraD, p.agarraD ? ObjetoEnCuerpo(AgarreD) : p.manoD * H, p.adelanteD, p.abrirD, p.codoD, p.poloD);

            if (enMano)
            {
                var mano = Nodo(p.objetoEnManoD ? Hueso.ManoD : Hueso.ManoI);
                var palma = mano.TransformPoint(new Vector3(0f, -LMano * 0.5f, 0f));
                obj.localPosition = Modelo.InverseTransformPoint(palma) + p.objetoPos * H;
                obj.localRotation = Quaternion.Euler(p.objetoGiro);
            }
            if (p.suelta > 0f && Cae)
            {
                // queda en el piso, en espacio de la raiz: no gira con el cuerpo que se cae
                bool empuja = Ficha.Porte == "empuja";
                var destino = Raiz.TransformPoint(empuja ? new Vector3(0f, LPierna + 0.02f * H, 0.45f * H) : new Vector3(0.3f * H, 0.05f * H, 0.12f * H));
                var giro = Raiz.rotation * (empuja ? Quaternion.identity : Quaternion.Euler(0f, 25f, 90f));
                obj.SetPositionAndRotation(Vector3.Lerp(obj.position, destino, p.suelta), Quaternion.Slerp(obj.rotation, giro, p.suelta));
            }
        }

        bool Cae => Ficha.Porte != "espalda" && Ficha.Porte != "pecho" && Ficha.Porte != "bandolera" && Ficha.Porte != "nada";

        Vector3 ObjetoEnCuerpo(Vector3 local)
        {
            var o = Nodo(Hueso.Objeto);
            return o.localPosition + o.localRotation * local;
        }

        public Vector3 PuntoEnCuerpo(Hueso h, Vector3 local) => Modelo.InverseTransformPoint(Nodo(h).TransformPoint(local));

        void Pierna(PataDeDosHuesos pata, float lado, Vector3 corrimiento, Vector3 posCadera, Quaternion giroCadera)
        {
            var objetivo = new Vector3(lado * AnchoCadera * 0.3f, AltoPie, 0f) + corrimiento;
            var rel = Quaternion.Inverse(giroCadera) * (objetivo - posCadera) - new Vector3(lado * AnchoCadera * 0.3f, 0f, 0f);
            float radial = Mathf.Sqrt(rel.x * rel.x + rel.y * rel.y);
            float rodar = Mathf.Atan2(rel.x, -rel.y) * Mathf.Rad2Deg;
            pata.Apoyar(rel.z, -radial);
            var flex = pata.Cadera.localRotation;
            pata.Cadera.localRotation = Quaternion.Euler(0f, 0f, rodar) * flex;
            pata.Pie.localRotation = Quaternion.Inverse(pata.Cadera.localRotation * pata.Rodilla.localRotation);   // planta paralela al piso
        }

        void Brazo(bool derecho, bool ik, Vector3 destino, float adelante, float abrir, float codo, Vector3 polo)
        {
            var hombro = Nodo(derecho ? Hueso.BrazoD : Hueso.BrazoI);
            var ante = Nodo(derecho ? Hueso.AnteD : Hueso.AnteI);
            var mano = Nodo(derecho ? Hueso.ManoD : Hueso.ManoI);
            mano.localRotation = Quaternion.identity;
            if (!ik)
            {
                hombro.localRotation = Quaternion.Euler(-adelante, 0f, derecho ? abrir : -abrir);
                ante.localRotation = Quaternion.Euler(-Mathf.Clamp(codo, 0f, 150f), 0f, 0f);
                return;
            }
            // IK de dos huesos en el espacio del cuerpo. La mano (palma) es la que llega al destino.
            var origen = Modelo.InverseTransformPoint(hombro.position);
            float a = LBrazo, b = LAntebrazo + LMano * 0.5f;
            var v = destino - origen;
            float dist = Mathf.Clamp(v.magnitude, Mathf.Abs(a - b) + 0.002f, a + b - 0.002f);
            var u = v.sqrMagnitude > 1e-8f ? v.normalized : Vector3.down;
            var n = polo - u * Vector3.Dot(polo, u);
            if (n.sqrMagnitude < 1e-4f) n = Vector3.back - u * Vector3.Dot(Vector3.back, u);
            n.Normalize();
            float cos = Mathf.Clamp((a * a + dist * dist - b * b) / (2f * a * dist), -1f, 1f);
            var codoP = origen + u * (a * cos) + n * (a * Mathf.Sqrt(1f - cos * cos));
            var fin = origen + u * dist;
            var d1 = (codoP - origen).normalized; var d2 = (fin - codoP).normalized;
            var eje = Vector3.Cross(u, n).normalized;   // eje de flexion: estable mientras no cambie el polo
            var r1 = Quaternion.LookRotation(Vector3.Cross(eje, -d1), -d1);
            var r2 = Quaternion.LookRotation(Vector3.Cross(eje, -d2), -d2);
            var mundo = Modelo.rotation;
            hombro.rotation = mundo * r1;
            ante.rotation = mundo * r2;
        }

        // Como se lleva el objeto cuando el clip no lo maneja (quieto, caminar, correr...).
        public void Portar(Pose p)
        {
            p.objeto = true; p.objetoEnManoD = p.objetoEnManoI = false;
            float hombro = AltoHombro / H, cad = LPierna / H, semi = AnchoHombros * 0.5f / H;
            float baja = -p.bajar * (LPierna - AltoPie) / H;
            switch (Ficha.Porte)
            {
                case "mano": p.objetoEnManoD = true; p.objetoPos = Vector3.zero; p.objetoGiro = Vector3.zero; p.abrirD = Mathf.Max(p.abrirD, 9f); break;
                case "manos": p.objetoPos = new Vector3(0f, cad + 0.07f + baja, 0.2f); p.objetoGiro = Vector3.zero; p.agarraI = p.agarraD = true; break;
                case "hombro": p.objetoPos = new Vector3(semi * 0.85f, hombro + 0.035f + baja, 0.07f); p.objetoGiro = new Vector3(-78f, 0f, 0f); p.agarraD = true; p.poloD = new Vector3(0.6f, -1f, 0f); break;
                case "cabeza": p.objetoPos = new Vector3(0f, hombro + Ficha.Cuello + Ficha.Cabeza + 0.01f + baja, 0f); p.objetoGiro = Vector3.zero; p.agarraD = true; p.poloD = new Vector3(1f, 0f, 0f); break;
                case "espalda": p.objetoPos = PuntoEnCuerpo(Hueso.Columna2, new Vector3(0f, LTorso * 0.2f, -ProfTorso * 0.5f - 0.02f * H)) / H; p.objetoGiro = new Vector3(p.inclinar + Ficha.Encorvado * 40f, 0f, 0f); break;
                case "pecho": p.objetoPos = PuntoEnCuerpo(Hueso.Columna2, new Vector3(0f, LTorso * 0.12f, ProfTorso * 0.5f + 0.02f * H)) / H; p.objetoGiro = new Vector3(p.inclinar + Ficha.Encorvado * 40f, 0f, 0f); break;
                case "bajobrazo": p.objetoPos = new Vector3(semi + 0.025f, cad + 0.13f + baja, 0.02f); p.objetoGiro = Vector3.zero; p.abrirD = 22f; p.adelanteD = 10f; p.codoD = 60f; break;
                case "bandolera": p.objetoPos = PuntoEnCuerpo(Hueso.Cadera, new Vector3(AnchoCadera * 0.55f + 0.04f * H, 0.02f * H, 0f)) / H; p.objetoGiro = Vector3.zero; p.abrirD = Mathf.Max(p.abrirD, 18f); break;
                case "empuja": p.objetoPos = new Vector3(0f, cad + 0.02f, 0.27f); p.objetoGiro = Vector3.zero; p.agarraI = p.agarraD = true; p.inclinar += 8f; break;
                case "arrastra": p.objetoPos = new Vector3(semi + 0.03f, cad - 0.02f + baja, -0.09f); p.objetoGiro = Vector3.zero; p.agarraD = true; break;
                case "baston": p.objetoPos = new Vector3(semi + 0.07f, cad + 0.02f + baja, 0.11f); p.objetoGiro = Vector3.zero; p.agarraD = true; break;
                case "vertical": p.objetoPos = new Vector3(semi + 0.08f, cad + 0.1f + baja, 0.1f); p.objetoGiro = Vector3.zero; p.agarraD = true; break;
                default: p.objetoPos = new Vector3(0f, -1f, 0f); break;
            }
        }

        // Suelta en el piso lo que se llevaba en las manos (rendirse, tirarse, caer); k = 0..1 cuanto ya cayo.
        public void Soltar(Pose p, float k)
        {
            if (!Cae) return;
            p.libre = true; p.suelta = k;
        }
    }
}
