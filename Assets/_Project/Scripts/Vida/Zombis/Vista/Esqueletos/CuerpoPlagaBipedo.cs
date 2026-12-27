using SP.Enemigos;
using UnityEngine;

namespace SP.Vida.Plaga
{
    // Proporciones (entre el alto): pierna, torso, brazo, cuello, cabeza, ancho de hombros, ancho de cadera, encorvado (0..1).
    public sealed class CuerpoPlagaBipedo : CuerpoPlaga
    {
        public readonly PataDeDosHuesos[] Patas = new PataDeDosHuesos[2];
        public readonly PataDeDosHuesos[] Brazos = new PataDeDosHuesos[2];
        public float LargoPierna, LargoTorso, LargoBrazo, AnchoHombros, AnchoCadera, RadioCabeza, Grosor;
        float encorvado, altoCadera;
        public bool BrazosAlFrente = true;
        public float Renguera;   // 0..1: la pierna izquierda arrastra

        public static CuerpoPlagaBipedo Armar(FichaZombi f, Transform padre, Color piel, Color ropa, float grosor = 1f)
        {
            var c = new CuerpoPlagaBipedo();
            c.Iniciar(f, padre);
            c.Construir(piel, ropa, grosor);
            return c;
        }

        void Construir(Color piel, Color ropa, float gordo)
        {
            var p = Ficha.Proporciones;
            LargoPierna = p[0] * Alto; LargoTorso = p[1] * Alto; LargoBrazo = p[2] * Alto;
            float cuello = p[3] * Alto; RadioCabeza = p[4] * Alto * 0.5f; AnchoHombros = p[5] * Alto; AnchoCadera = p[6] * Alto; encorvado = p[7] * 40f;
            Grosor = Mathf.Max(0.05f, Alto * 0.075f) * gordo;
            Piel = Color_(ColorUtility.ToHtmlStringRGB(piel), piel);
            Ropa = Color_(ColorUtility.ToHtmlStringRGB(ropa), ropa, 0.1f);
            Oscuro = Color_("oscuro", new Color(0.09f, 0.08f, 0.08f), 0.15f);
            Hueso_ = Color_("hueso", new Color(0.86f, 0.82f, 0.68f), 0.4f);

            AltoDePie = Alto * 0.04f;
            altoCadera = AltoDePie + LargoPierna * 0.96f;
            Zancada = LargoPierna * 0.45f;
            Radio = Mathf.Clamp(Mathf.Max(AnchoHombros * 0.55f, Grosor * 2f), 0.2f, 0.8f);

            Cadera = Hueso(Raiz, "Cadera", new Vector3(0f, altoCadera, 0f));
            Columna = Hueso(Cadera, "Columna", Vector3.zero);
            Pecho = Hueso(Columna, "Pecho", new Vector3(0f, LargoTorso * 0.5f, 0f));
            Cuello = Hueso(Pecho, "Cuello", new Vector3(0f, LargoTorso * 0.5f, 0f));
            Cabeza = Hueso(Cuello, "Cabeza", new Vector3(0f, cuello, 0f));
            Pieza(Cadera, Caja(AnchoCadera * 1.25f, Grosor * 1.2f, Grosor * 1.3f), Ropa, Vector3.zero);
            Pieza(Columna, Caja(Mathf.Lerp(AnchoCadera, AnchoHombros, 0.35f), LargoTorso * 0.56f, Grosor * 1.5f), Ropa, new Vector3(0f, LargoTorso * 0.27f, 0f));
            Pieza(Pecho, Caja(AnchoHombros * 0.92f, LargoTorso * 0.52f, Grosor * 1.8f), Ropa, new Vector3(0f, LargoTorso * 0.25f, 0f));
            Pieza(Cuello, Cono(Grosor * 0.45f, Grosor * 0.4f, cuello + 0.03f), Piel, new Vector3(0f, cuello * 0.5f, 0f));
            Pieza(Cabeza, Esfera(RadioCabeza), Piel, new Vector3(0f, RadioCabeza * 0.75f, 0f));
            Pieza(Cabeza, Caja(RadioCabeza * 1.2f, RadioCabeza * 0.35f, RadioCabeza * 0.5f), Oscuro, new Vector3(0f, RadioCabeza * 0.25f, RadioCabeza * 0.7f));
            for (int i = 0; i < 2; i++)
            {
                float lado = i == 0 ? -1f : 1f;
                Pieza(Cabeza, Esfera(RadioCabeza * 0.16f), Brillo(new Color(0.9f, 0.85f, 0.35f)), new Vector3(lado * RadioCabeza * 0.38f, RadioCabeza * 0.95f, RadioCabeza * 0.88f));

                float muslo = LargoPierna * 0.5f;
                var pata = Patas[i] = new PataDeDosHuesos(Cadera, i == 0 ? "PiernaI" : "PiernaD", new Vector3(lado * AnchoCadera * 0.5f, 0f, 0f), muslo, muslo);
                huesos.Add(pata.Cadera); huesos.Add(pata.Rodilla); huesos.Add(pata.Pie); apoyos.Add(pata.Pie);
                Pieza(pata.Cadera, Caja(Grosor, muslo, Grosor), Ropa, new Vector3(0f, -muslo * 0.5f, 0f));
                Pieza(pata.Rodilla, Caja(Grosor * 0.8f, muslo, Grosor * 0.8f), Ropa, new Vector3(0f, -muslo * 0.5f, 0f));
                Pieza(pata.Pie, Caja(Grosor, AltoDePie, Grosor * 1.9f), Oscuro, new Vector3(0f, -AltoDePie * 0.5f, Grosor * 0.4f));

                var brazo = Brazos[i] = new PataDeDosHuesos(Pecho, i == 0 ? "BrazoI" : "BrazoD", new Vector3(lado * (AnchoHombros * 0.5f + Grosor * 0.15f), LargoTorso * 0.42f, 0f), LargoBrazo * 0.5f, LargoBrazo * 0.5f);
                huesos.Add(brazo.Cadera); huesos.Add(brazo.Rodilla); huesos.Add(brazo.Pie);
                Pieza(brazo.Cadera, Caja(Grosor * 0.75f, LargoBrazo * 0.5f, Grosor * 0.75f), Ropa, new Vector3(0f, -LargoBrazo * 0.25f, 0f));
                Pieza(brazo.Rodilla, Caja(Grosor * 0.6f, LargoBrazo * 0.5f, Grosor * 0.6f), Piel, new Vector3(0f, -LargoBrazo * 0.25f, 0f));
                Pieza(brazo.Pie, Caja(Grosor * 0.75f, Grosor * 0.9f, Grosor * 0.55f), Piel, new Vector3(0f, -Grosor * 0.35f, 0f));
            }
        }

        // Apoya la suela i en (z adelante, altura sobre el piso) con la cadera a 'cadera' de alto; el pie queda plano.
        void Pisar(int i, float z, float altura, float cadera)
        {
            float largo = LargoPierna * 0.5f;
            PataDeDosHuesos.Resolver(z, -(cadera - AltoDePie - altura), largo, largo, true, out float a, out float r);
            Patas[i].Pose(a, r);
            Patas[i].Pie.localRotation = Quaternion.Euler(-(a + r), 0f, 0f);
        }

        void Base(float cadera, float inclinacion)
        {
            Cadera.localPosition = new Vector3(0f, cadera, 0f);
            Girar(Columna, inclinacion * 0.55f);
            Girar(Pecho, inclinacion * 0.45f);
            Girar(Cuello, -inclinacion * 0.5f);
        }

        protected override void Parado(float t)
        {
            float cadera = altoCadera + Mathf.Sin(t * 2.2f) * Alto * 0.006f;
            Base(cadera, encorvado);
            Girar(Cabeza, Mathf.Sin(t * 0.9f + Ficha.Semilla) * 8f, Mathf.Sin(t * 0.6f) * 18f, Mathf.Sin(t * 0.8f) * 6f);
            for (int i = 0; i < 2; i++)
            {
                Pisar(i, 0f, 0f, cadera);
                Brazos[i].Pose(-encorvado * 0.6f - 4f + Mathf.Sin(t * 1.5f + i * 2f) * 7f, -16f);
            }
        }

        protected override void Marcha(float metros, float t, float carrera)
        {
            float zancada = Zancada * (1f + 0.45f * carrera);
            float fase = Mathf.Repeat(AnimacionProcedural.AvanceDeZancada(metros, zancada), 1f);
            float cadera = altoCadera - LargoPierna * (0.05f + 0.05f * carrera) - Mathf.Abs(Mathf.Sin(fase * Mathf.PI * 2f)) * LargoPierna * 0.03f;
            Base(cadera, encorvado + 6f + 14f * carrera);
            Girar(Pecho, 0f, Mathf.Sin(fase * Mathf.PI * 2f) * (6f + 6f * carrera), Mathf.Sin(fase * Mathf.PI * 2f) * 4f);
            Girar(Cabeza, Mathf.Sin(fase * Mathf.PI * 4f) * 5f, 0f, Mathf.Sin(fase * Mathf.PI * 2f) * 5f);
            for (int i = 0; i < 2; i++)
            {
                var paso = AnimacionProcedural.Paso(fase + i * 0.5f, zancada, LargoPierna * (0.14f + 0.16f * carrera) * (i == 0 ? 1f - 0.7f * Renguera : 1f));
                Pisar(i, paso.x, paso.y, cadera);
                float s = Mathf.Sin((fase + i * 0.5f) * Mathf.PI * 2f);
                if (carrera < 0.5f && BrazosAlFrente) Brazos[i].Pose(-68f + s * 14f, -18f);
                else Brazos[i].Pose(s * (28f + 30f * carrera) - 10f, -20f - 45f * carrera);
            }
        }

        protected override void Golpe(float carga, float golpe, float t)
        {
            void Brazo(int i, float a, float r) { Girar(Brazos[i].Cadera, a); Girar(Brazos[i].Rodilla, r); }
            void Torso(float x, float y = 0f) { Girar(Columna, x * 0.6f, y * 0.6f); Girar(Pecho, x * 0.4f, y * 0.4f); }
            switch (Estilo)
            {
                case EstiloDeGolpe.Zarpazo: Torso(-12f * carga + 25f * golpe, 25f * carga - 30f * golpe); Brazo(0, -60f * carga - 70f * golpe, -20f * carga); Brazo(1, -150f * carga - 60f * golpe, -50f * carga); break;
                case EstiloDeGolpe.Escupir: Torso(-22f * carga + 32f * golpe); Girar(Cabeza, -30f * carga + 30f * golpe); Brazo(0, 35f * carga - 20f * golpe, -20f); Brazo(1, 35f * carga - 20f * golpe, -20f); break;
                case EstiloDeGolpe.Lanzar: Torso(-18f * carga + 30f * golpe, 35f * carga - 35f * golpe); Brazo(1, -190f * carga - 70f * golpe, -60f * carga); Brazo(0, -70f * carga, -20f); break;
                case EstiloDeGolpe.Pisoton:
                    Torso(-10f * carga + 34f * golpe); Brazo(0, -120f * carga - 30f * golpe, -30f); Brazo(1, -120f * carga - 30f * golpe, -30f);
                    Girar(Patas[1].Cadera, -75f * carga); Girar(Patas[1].Rodilla, 70f * carga); break;
                case EstiloDeGolpe.Canalizar:
                {
                    float temblor = Mathf.Sin(t * 30f) * 5f * (carga + golpe);
                    Torso(-12f * carga - 8f * golpe); Girar(Cabeza, -20f * (carga + golpe) + temblor);
                    for (int i = 0; i < 2; i++) { float lado = i == 0 ? -1f : 1f; Girar(Brazos[i].Cadera, -105f * (carga + golpe) + temblor, 0f, lado * (45f * carga + 15f * golpe)); Girar(Brazos[i].Rodilla, -25f * carga); }
                    break;
                }
                case EstiloDeGolpe.Rugir:
                    Torso(-28f * carga + 20f * golpe); Girar(Cabeza, -35f * (carga + golpe));
                    for (int i = 0; i < 2; i++) { float lado = i == 0 ? -1f : 1f; Girar(Brazos[i].Cadera, 30f * carga, 0f, lado * 70f * (carga + golpe)); }
                    break;
                case EstiloDeGolpe.Embestir:
                    Torso(48f * carga + 55f * golpe); Girar(Cuello, -30f * (carga + golpe)); Brazo(0, 40f * carga + 30f * golpe, -30f); Brazo(1, 40f * carga + 30f * golpe, -30f); break;
                case EstiloDeGolpe.Saltar:
                {
                    Cadera.localPosition += Vector3.up * (-LargoPierna * 0.25f * carga + LargoPierna * 0.45f * golpe);
                    for (int i = 0; i < 2; i++) Pisar(i, 0f, LargoPierna * 0.3f * golpe, altoCadera - LargoPierna * 0.25f * carga + LargoPierna * 0.45f * golpe);
                    Torso(35f * carga - 10f * golpe); Brazo(0, 50f * carga - 150f * golpe, -20f); Brazo(1, 50f * carga - 150f * golpe, -20f); break;
                }
                case EstiloDeGolpe.Estallar:
                {
                    float temblor = Mathf.Sin(t * 45f) * 9f * carga;
                    Torso(-20f * carga - 30f * golpe); Girar(Cabeza, temblor, temblor);
                    for (int i = 0; i < 2; i++) { float lado = i == 0 ? -1f : 1f; Girar(Brazos[i].Cadera, temblor, 0f, lado * (40f * carga + 85f * golpe)); }
                    Pecho.localScale *= 1f + 0.35f * carga + 0.5f * golpe;
                    break;
                }
                case EstiloDeGolpe.Barrido:
                    Torso(6f * golpe, 75f * carga - 85f * golpe);
                    for (int i = 0; i < 2; i++) Girar(Brazos[i].Cadera, -85f * (carga + golpe), 0f, (i == 0 ? -1f : 1f) * 25f);
                    break;
            }
        }

        protected override void Sacudon(float s)
        {
            Girar(Columna, -26f * s, 12f * s);
            Girar(Cabeza, -34f * s, 0f, 14f * s);
            Girar(Brazos[0].Cadera, 30f * s); Girar(Brazos[1].Cadera, 40f * s);
        }

        // Cae de espaldas y queda apoyado.
        protected override void Caida(float k)
        {
            Raiz.localRotation = Quaternion.Euler(-88f * k, 0f, 0f);
            Raiz.localPosition = new Vector3(0f, Grosor * 1.1f * k, 0f);
            Girar(Cuello, 20f * k); Girar(Columna, -encorvado * 0.55f * k); Girar(Pecho, -encorvado * 0.45f * k);
            for (int i = 0; i < 2; i++) { Girar(Brazos[i].Cadera, -25f * k, 0f, (i == 0 ? -1f : 1f) * 60f * k); Girar(Patas[i].Cadera, -12f * k * i); }
        }
    }
}
