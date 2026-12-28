using UnityEngine;

namespace SP.Vida.Plaga
{
    // Proporciones (entre el alto): largo total, grosor, afinado de la cola (0..1), cabeza. Para lo que repta: eslabones que serpentean; el primero se yergue.
    public sealed class CuerpoPlagaCadena : CuerpoPlaga
    {
        public const int Eslabones = 9;
        public readonly Transform[] Cuerpo = new Transform[Eslabones];   // 0 = junto a la cabeza
        public Transform Mandibula;
        public float Paso_, Grosor, RadioCabeza;
        float afinado_;
        public float RadioDe(int i) => Grosor * 0.5f * (1f - afinado_ * i / Eslabones);

        public static CuerpoPlagaCadena Armar(FichaZombi f, Transform padre, Color piel, Color lomo)
        {
            var c = new CuerpoPlagaCadena();
            c.Iniciar(f, padre);
            var p = f.Proporciones;
            float largo = p[0] * c.Alto; c.Grosor = p[1] * c.Alto; float afinado = p[2]; c.RadioCabeza = p[3] * c.Alto * 0.5f;
            c.Piel = c.Color_(ColorUtility.ToHtmlStringRGB(piel), piel, 0.5f);
            c.Ropa = c.Color_(ColorUtility.ToHtmlStringRGB(lomo), lomo, 0.3f);
            c.Oscuro = c.Color_("oscuro", new Color(0.09f, 0.08f, 0.08f), 0.15f);
            c.Hueso_ = c.Color_("hueso", new Color(0.86f, 0.82f, 0.68f), 0.4f);
            c.afinado_ = afinado; c.Paso_ = largo / Eslabones; c.Zancada = largo * 0.25f; c.AltoDePie = 0f;
            c.Radio = Mathf.Clamp(c.Grosor, 0.25f, 0.8f);
            c.Cadera = c.Hueso(c.Raiz, "Base", new Vector3(0f, c.Grosor * 0.5f, largo * 0.4f));
            Transform anterior = c.Cadera;
            for (int i = 0; i < Eslabones; i++)
            {
                var e = c.Cuerpo[i] = c.Hueso(anterior, "Eslabon" + i, i == 0 ? Vector3.zero : new Vector3(0f, 0f, -c.Paso_));
                float r = c.Grosor * 0.5f * (1f - afinado * i / Eslabones);
                c.Pieza(e, Esfera(r), i % 2 == 0 ? c.Piel : c.Ropa, new Vector3(0f, 0f, -c.Paso_ * 0.5f), null, new Vector3(1f, 1f, Mathf.Max(1f, c.Paso_ * 0.75f / r)));
                c.apoyos.Add(e);
                anterior = e;
            }
            c.Columna = c.Cuerpo[2]; c.Pecho = c.Cuerpo[1];
            c.Cuello = c.Hueso(c.Cuerpo[0], "Cuello", Vector3.zero);
            c.Cabeza = c.Hueso(c.Cuello, "Cabeza", new Vector3(0f, c.Grosor * 0.2f, c.RadioCabeza));
            c.Mandibula = c.Hueso(c.Cabeza, "Mandibula", new Vector3(0f, -c.RadioCabeza * 0.4f, 0f));
            c.Pieza(c.Cabeza, Esfera(c.RadioCabeza), c.Piel, Vector3.zero);
            c.Pieza(c.Mandibula, Caja(c.RadioCabeza * 1.3f, c.RadioCabeza * 0.3f, c.RadioCabeza * 1.4f), c.Oscuro, new Vector3(0f, -c.RadioCabeza * 0.1f, c.RadioCabeza * 0.5f));
            for (int i = 0; i < 2; i++)
                c.Pieza(c.Cabeza, Esfera(c.RadioCabeza * 0.18f), c.Brillo(new Color(0.9f, 0.85f, 0.35f)), new Vector3((i == 0 ? -1f : 1f) * c.RadioCabeza * 0.45f, c.RadioCabeza * 0.3f, c.RadioCabeza * 0.85f));
            return c;
        }

        void Ondular(float fase, float amplitud)
        {
            float anterior = 0f;
            for (int i = 0; i < Eslabones; i++)
            {
                float yaw = Mathf.Sin(fase - i * 0.9f) * amplitud;
                Girar(Cuerpo[i], 0f, yaw - anterior);
                anterior = yaw;
            }
            Girar(Cuello, 0f, -Mathf.Sin(fase) * amplitud);
        }

        // Levanta la parte delantera sin despegar el resto.
        void Erguir(float grados)
        {
            Cadera.localPosition += Vector3.up * (Mathf.Sin(grados * Mathf.Deg2Rad) * Paso_ * 3f);
            Girar(Cuerpo[0], -grados); Girar(Cuerpo[3], grados); Girar(Cabeza, grados * 0.7f);
        }

        protected override void Parado(float t)
        {
            Ondular(t * 1.6f, 14f);
            Girar(Cabeza, Mathf.Sin(t * 1.3f) * 10f, Mathf.Sin(t * 0.8f) * 25f);
            Girar(Mandibula, 8f + Mathf.Sin(t * 3f) * 8f);
        }

        protected override void Marcha(float metros, float t, float carrera) { Ondular(metros / Zancada * Mathf.PI, 24f + 14f * carrera); Girar(Mandibula, 10f); }

        protected override void Golpe(float carga, float golpe, float t)
        {
            Erguir(35f * carga + 12f * golpe);
            Girar(Cabeza, -15f * carga + 30f * golpe + Mathf.Sin(t * 30f) * 5f * carga); Girar(Mandibula, 35f * carga + 50f * golpe);
            Cadera.localPosition += Vector3.forward * (Paso_ * 1.6f * golpe - Paso_ * 0.6f * carga);
        }

        protected override void Sacudon(float s) { Ondular(1.7f, 30f * s); Girar(Cabeza, -35f * s, 20f * s); }

        protected override void Caida(float k)
        {
            Ondular(2.5f, 28f * k);
            Girar(Cabeza, 0f, 0f, 120f * k); Girar(Mandibula, 40f * k);
            Cadera.localPosition += Vector3.down * (Grosor * 0.15f * k);
        }
    }
}
