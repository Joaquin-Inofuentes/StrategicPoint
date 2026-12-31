using UnityEngine;

namespace SP.Presentation
{
    // Fase 3: sonidos propios, hechos por codigo, del minijuego de la carga (puño y patada contra la bolsa) y de las transiciones
    // (paneles que entran y salen, cambio de escena, victoria y derrota). Nada descargado: capas de ruido filtrado y tonos.
    public static partial class SfxSintetico
    {
        // Puño: golpe seco y corto contra cuero.
        public static AudioClip BolsaPunio()
        {
            var b = Buffer(0.2f);
            Tono(b, 0f, 0.16f, 170f, 78f, 30f, 1f, 0.2f, 0.001f);
            Ruido(b, 0f, 0.05f, 0.55f, 0.8f, 0.985f, 70f, 0.7f, 7101, 0.0006f);
            Ruido(b, 0.004f, 0.11f, 0.93f, 0.99f, 0.999f, 34f, 0.5f, 7102, 0.001f);
            return Cerrar(b, "BolsaPunio", 0.8f);
        }

        // Patada: mas grave y larga, con el tiron de la cadena.
        public static AudioClip BolsaPatada()
        {
            var b = Buffer(0.38f);
            Tono(b, 0f, 0.3f, 120f, 46f, 15f, 1f, 0.25f, 0.001f);
            Ruido(b, 0f, 0.07f, 0.6f, 0.85f, 0.985f, 55f, 0.8f, 7111, 0.0006f);
            Ruido(b, 0.006f, 0.2f, 0.95f, 0.995f, 0.999f, 20f, 0.6f, 7112, 0.001f);
            Metal(b, 0.03f, 0.18f, ParcialesSeco, 38f, 0.07f, 7113, 0.3f);
            return Cerrar(b, "BolsaPatada", 0.9f);
        }

        // Soplo corto que sube (entra un panel) o baja (se va).
        public static AudioClip TransicionDePanel(bool entra)
        {
            var b = Buffer(0.2f);
            Ruido(b, 0f, 0.18f, entra ? 0.93f : 0.7f, entra ? 0.7f : 0.93f, 0.99f, 0f, 0.8f, entra ? 7121 : 7122, 0f, true);
            Tono(b, 0f, 0.12f, entra ? 420f : 620f, entra ? 640f : 400f, 22f, 0.22f, 0.1f, 0.008f);
            return Cerrar(b, entra ? "PanelEntra" : "PanelSale", 0.45f);
        }

        // Cambio de escena: barrido mas largo y grave (baja al salir, sube al entrar).
        public static AudioClip TransicionDeEscena(bool entra)
        {
            var b = Buffer(0.5f);
            Ruido(b, 0f, 0.46f, entra ? 0.985f : 0.8f, entra ? 0.8f : 0.985f, 0.995f, 0f, 0.9f, entra ? 7131 : 7132, 0f, true);
            Tono(b, 0f, 0.4f, entra ? 90f : 190f, entra ? 190f : 80f, 5f, 0.4f, 0.2f, 0.03f);
            return Cerrar(b, entra ? "EscenaEntra" : "EscenaSale", 0.5f);
        }

        // Victoria: tres notas que suben (acorde mayor) y quedan sonando. Derrota: dos notas que bajan y se apagan.
        public static AudioClip TransicionDeResultado(bool victoria)
        {
            var b = Buffer(victoria ? 1.1f : 1.2f);
            if (victoria)
            {
                Tono(b, 0f, 0.5f, 392f, 392f, 6f, 0.7f, 0.3f, 0.01f);
                Tono(b, 0.13f, 0.5f, 494f, 494f, 6f, 0.7f, 0.3f, 0.01f);
                Tono(b, 0.26f, 0.8f, 587f, 587f, 3.5f, 0.85f, 0.3f, 0.01f);
                Tono(b, 0.26f, 0.8f, 784f, 784f, 4f, 0.35f, 0.2f, 0.01f);
                Ruido(b, 0.26f, 0.5f, 0.3f, 0.5f, 0.9f, 7f, 0.12f, 7141, 0.002f);
            }
            else
            {
                Tono(b, 0f, 0.6f, 262f, 247f, 4f, 0.8f, 0.3f, 0.02f);
                Tono(b, 0.34f, 0.85f, 196f, 174f, 3f, 0.9f, 0.35f, 0.02f);
                Tono(b, 0.34f, 0.85f, 98f, 87f, 3f, 0.5f, 0.2f, 0.02f);
                Ruido(b, 0.34f, 0.6f, 0.97f, 0.995f, 0.999f, 5f, 0.3f, 7142, 0.01f);
            }
            return Cerrar(b, victoria ? "ResultadoVictoria" : "ResultadoDerrota", 0.6f);
        }
    }
}
