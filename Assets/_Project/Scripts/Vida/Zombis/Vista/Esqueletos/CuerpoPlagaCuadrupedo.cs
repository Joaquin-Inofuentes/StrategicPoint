using SP.Enemigos;
using UnityEngine;

namespace SP.Vida.Plaga
{
    // Proporciones (entre el alto): pata delantera, pata trasera, largo de lomo, cuello, cabeza, cola, ancho, separacion de patas (0 erguido .. 1 reptante).
    public sealed class CuerpoPlagaCuadrupedo : CuerpoPlaga
    {
        public readonly PataDeDosHuesos[] Patas = new PataDeDosHuesos[4];   // delantera I, delantera D, trasera I, trasera D
        public Transform Mandibula, Grupa;
        public readonly Transform[] Cola = new Transform[3];
        public float Lomo, Ancho, Grosor, RadioCabeza;
        float largoDel, largoTra, altoPelvis;

        public static CuerpoPlagaCuadrupedo Armar(FichaZombi f, Transform padre, Color piel, Color lomoColor, float grosor = 1f)
        {
            var c = new CuerpoPlagaCuadrupedo();
            c.Iniciar(f, padre);
            c.Construir(piel, lomoColor, grosor);
            return c;
        }

        void Construir(Color piel, Color lomoColor, float gordo)
        {
            var p = Ficha.Proporciones;
            largoDel = p[0] * Alto; largoTra = p[1] * Alto; Lomo = p[2] * Alto;
            float cuello = p[3] * Alto; RadioCabeza = p[4] * Alto * 0.5f; float cola = p[5] * Alto; Ancho = p[6] * Alto;
            float abre = p[7];
            Grosor = Mathf.Max(0.05f, Alto * 0.1f) * gordo;
            Piel = Color_(ColorUtility.ToHtmlStringRGB(piel), piel);
            Ropa = Color_(ColorUtility.ToHtmlStringRGB(lomoColor), lomoColor, 0.1f);
            Oscuro = Color_("oscuro", new Color(0.09f, 0.08f, 0.08f), 0.15f);
            Hueso_ = Color_("hueso", new Color(0.86f, 0.82f, 0.68f), 0.4f);
            AltoDePie = Alto * 0.05f;
            altoPelvis = AltoDePie + Mathf.Min(largoDel, largoTra) * 0.93f;
            Zancada = Mathf.Min(largoDel, largoTra) * 0.45f;
            Radio = Mathf.Clamp(Mathf.Max(Ancho * 0.6f, Grosor * 1.5f), 0.25f, 0.9f);

            Cadera = Hueso(Raiz, "Pelvis", new Vector3(0f, altoPelvis, -Lomo * 0.5f));
            Grupa = Cadera;
            Columna = Hueso(Cadera, "Lomo", Vector3.zero);
            Pecho = Hueso(Columna, "Pecho", new Vector3(0f, 0f, Lomo * 0.6f));
            Cuello = Hueso(Pecho, "Cuello", new Vector3(0f, Grosor * 0.6f, Lomo * 0.4f));
            Cabeza = Hueso(Cuello, "Cabeza", new Vector3(0f, cuello * 0.7f, cuello * 0.7f));
            Mandibula = Hueso(Cabeza, "Mandibula", new Vector3(0f, -RadioCabeza * 0.35f, RadioCabeza * 0.4f));
            Pieza(Columna, Caja(Ancho, Grosor * 2f, Lomo * 0.65f), Ropa, new Vector3(0f, 0f, Lomo * 0.28f));
            Pieza(Pecho, Caja(Ancho * 1.15f, Grosor * 2.4f, Lomo * 0.45f), Ropa, new Vector3(0f, Grosor * 0.1f, Lomo * 0.18f));
            Pieza(Cuello, Cono(Grosor * 0.8f, Grosor * 0.6f, cuello), Piel, new Vector3(0f, cuello * 0.35f, cuello * 0.35f), new Vector3(45f, 0f, 0f));
            Pieza(Cabeza, Caja(RadioCabeza * 1.5f, RadioCabeza * 1.3f, RadioCabeza * 2f), Piel, new Vector3(0f, 0f, RadioCabeza * 0.5f));
            Pieza(Mandibula, Caja(RadioCabeza * 1.2f, RadioCabeza * 0.35f, RadioCabeza * 1.6f), Oscuro, new Vector3(0f, -RadioCabeza * 0.2f, RadioCabeza * 0.4f));
            for (int i = 0; i < 2; i++)
                Pieza(Cabeza, Esfera(RadioCabeza * 0.17f), Brillo(new Color(0.9f, 0.85f, 0.35f)), new Vector3((i == 0 ? -1f : 1f) * RadioCabeza * 0.45f, RadioCabeza * 0.4f, RadioCabeza * 1.48f));
            Transform anterior = Cadera;
            for (int i = 0; i < 3; i++)
            {
                Cola[i] = Hueso(anterior, "Cola" + i, i == 0 ? new Vector3(0f, 0f, -Grosor) : new Vector3(0f, 0f, -cola / 3f));
                Pieza(Cola[i], Cono(Grosor * (0.5f - i * 0.13f), Grosor * (0.38f - i * 0.12f), cola / 3f), Piel, new Vector3(0f, 0f, -cola / 6f), new Vector3(-90f, 0f, 0f));
                anterior = Cola[i];
            }
            for (int i = 0; i < 4; i++)
            {
                bool del = i < 2; float lado = i % 2 == 0 ? -1f : 1f, largo = (del ? largoDel : largoTra) * 0.5f;
                var pata = Patas[i] = new PataDeDosHuesos(del ? Pecho : Cadera, "Pata" + i,
                    new Vector3(lado * (Ancho * 0.5f + abre * Alto * 0.2f), 0f, del ? Lomo * 0.28f : 0f), largo, largo);
                huesos.Add(pata.Cadera); huesos.Add(pata.Rodilla); huesos.Add(pata.Pie); apoyos.Add(pata.Pie);
                Pieza(pata.Cadera, Caja(Grosor * 0.9f, largo, Grosor), Piel, new Vector3(0f, -largo * 0.5f, 0f));
                Pieza(pata.Rodilla, Caja(Grosor * 0.6f, largo, Grosor * 0.6f), Piel, new Vector3(0f, -largo * 0.5f, 0f));
                Pieza(pata.Pie, Caja(Grosor * 0.9f, AltoDePie, Grosor * 1.4f), Oscuro, new Vector3(0f, -AltoDePie * 0.5f, Grosor * 0.3f));
            }
        }

        void Pisar(int i, float z, float altura, float cadera)
        {
            bool del = i < 2; float largo = (del ? largoDel : largoTra) * 0.5f;
            // Altura e inclinacion reales del hombro o la cadera: el lomo cabecea al galopar.
            var raizDePata = Patas[i].Cadera.parent;
            float alto = Raiz.InverseTransformPoint(Patas[i].Cadera.position).y;
            float cabeceo = Mathf.DeltaAngle(0f, (Quaternion.Inverse(Raiz.rotation) * raizDePata.rotation).eulerAngles.x);
            var meta = Quaternion.Euler(-cabeceo, 0f, 0f) * new Vector3(0f, -(alto - AltoDePie - altura), z);
            PataDeDosHuesos.Resolver(meta.z, meta.y, largo, largo, del, out float a, out float r);
            Patas[i].Pose(a, r);
            Patas[i].Pie.localRotation = Quaternion.Euler(-(a + r) - cabeceo, 0f, 0f);
        }

        void Base(float cadera) { var p = Cadera.localPosition; p.y = cadera; Cadera.localPosition = p; }

        protected override void Parado(float t)
        {
            float cadera = altoPelvis + Mathf.Sin(t * 2.4f) * Alto * 0.008f;
            Base(cadera);
            for (int i = 0; i < 4; i++) Pisar(i, 0f, 0f, cadera);
            Girar(Cabeza, Mathf.Sin(t * 1.1f) * 8f, Mathf.Sin(t * 0.7f) * 22f);
            Girar(Mandibula, 8f + Mathf.Sin(t * 3f) * 7f);
            for (int i = 0; i < 3; i++) Girar(Cola[i], 0f, Mathf.Sin(t * 2f - i) * 16f);
        }

        static readonly float[] Trote = { 0f, 0.5f, 0.5f, 0f }, Galope = { 0f, 0.12f, 0.5f, 0.62f };

        protected override void Marcha(float metros, float t, float carrera)
        {
            float zancada = Zancada * (1f + 0.4f * carrera);
            float fase = Mathf.Repeat(AnimacionProcedural.AvanceDeZancada(metros, zancada), 1f);
            float cadera = altoPelvis - Alto * (0.04f + 0.03f * carrera) - Mathf.Abs(Mathf.Sin(fase * Mathf.PI * 2f)) * Alto * 0.025f;
            Base(cadera);
            Girar(Columna, Mathf.Sin(fase * Mathf.PI * 4f) * 4f * carrera, Mathf.Sin(fase * Mathf.PI * 2f) * 7f);
            for (int i = 0; i < 4; i++)
            {
                var paso = AnimacionProcedural.Paso(fase + (carrera > 0.5f ? Galope[i] : Trote[i]), zancada, Alto * (0.1f + 0.12f * carrera));
                Pisar(i, paso.x, paso.y, cadera);
            }
            Girar(Cabeza, Mathf.Sin(fase * Mathf.PI * 4f) * 7f);
            for (int i = 0; i < 3; i++) Girar(Cola[i], -10f * carrera, Mathf.Sin(fase * Mathf.PI * 2f - i) * 22f);
        }

        protected override void Golpe(float carga, float golpe, float t)
        {
            switch (Estilo)
            {
                case EstiloDeGolpe.Escupir: case EstiloDeGolpe.Rugir: case EstiloDeGolpe.Canalizar:
                    Girar(Cuello, -30f * carga + 15f * golpe); Girar(Cabeza, -25f * carga + 25f * golpe + Mathf.Sin(t * 28f) * 4f * carga); Girar(Mandibula, 30f * carga + 45f * golpe); break;
                case EstiloDeGolpe.Pisoton:
                    Girar(Columna, -24f * carga + 12f * golpe); Girar(Patas[0].Cadera, -60f * carga); Girar(Patas[1].Cadera, -60f * carga); Girar(Patas[0].Rodilla, 50f * carga); Girar(Patas[1].Rodilla, 50f * carga); break;
                case EstiloDeGolpe.Barrido:
                    Girar(Columna, 0f, 30f * carga - 45f * golpe); for (int i = 0; i < 3; i++) Girar(Cola[i], 0f, 55f * carga - 70f * golpe); break;
                case EstiloDeGolpe.Estallar:
                    Columna.localScale *= 1f + 0.3f * carga + 0.5f * golpe; Girar(Cabeza, Mathf.Sin(t * 45f) * 10f * carga); break;
                default:
                    Cadera.localPosition += new Vector3(0f, -Alto * 0.07f * carga, -Alto * 0.1f * carga + Alto * 0.25f * golpe);
                    Girar(Cuello, 25f * carga - 20f * golpe); Girar(Mandibula, 25f * carga + 40f * golpe);
                    Girar(Patas[0].Cadera, -20f * carga - 40f * golpe); Girar(Patas[1].Cadera, -20f * carga - 40f * golpe); break;
            }
        }

        protected override void Sacudon(float s) { Girar(Columna, -10f * s, 18f * s); Girar(Cabeza, -30f * s, 20f * s); Girar(Cola[0], 25f * s); }

        // Se vuelca de costado.
        protected override void Caida(float k)
        {
            Raiz.localRotation = Quaternion.Euler(0f, 0f, 90f * k);
            Raiz.localPosition = new Vector3(altoPelvis * k, Ancho * 0.6f * k, 0f);
            Girar(Cabeza, 25f * k); Girar(Mandibula, 25f * k);
            for (int i = 0; i < 4; i++) Girar(Patas[i].Cadera, (i < 2 ? -25f : 25f) * k);
        }
    }
}
