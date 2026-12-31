using UnityEngine;
using UnityEngine.UI;
using SP.UI.Inicio;

namespace SP.UI.Lobby
{
    // Medida y lugar de cada pieza para un lienzo dado (apaisado, 4:3 o celular parado).
    public sealed partial class PantallaDeLobby
    {
        Vector2 dispuesto;
        float altoDeFila;

        public void Disponer(Vector2 lienzo)
        {
            dispuesto = lienzo;
            float W = lienzo.x, H = lienzo.y, k = PiezasDeMenu.Escala(lienzo);
            bool vertical = PiezasDeMenu.EsVertical(lienzo);
            float margen = 14f * k, util = Mathf.Min(W - 32f, vertical ? W : 920f * k);
            float arriba = H * 0.5f - margen;
            Poner(titulo, 0f, arriba - 20f * k, util, 40f * k, 32f * k); arriba -= 44f * k;
            float altoSalir = PiezasDeMenu.AltoDeBoton * 0.8f * k, abajo = -H * 0.5f + margen;
            Poner(salir, 0f, abajo + altoSalir * 0.5f, Mathf.Min(util, 230f * k), altoSalir, 19f * k);
            Estilo.Icono(salir, "atras", 20f * k, 26f * k);
            abajo += altoSalir + 4f * k;
            Poner(aviso, 0f, abajo + 13f * k, util, 26f * k, 17f * k); abajo += 28f * k;

            Entrada(util, arriba, abajo, k, vertical);
            Codigo(util, arriba, abajo, k);
            Creador(util, arriba, abajo, k, vertical);
            Espera(util, arriba, abajo, k, vertical);
            foreach (var (t, esTitulo) in letras) if (t != null) Estilo.Letra(t, esTitulo);   // Poner vuelve a la fuente vieja
        }

        static void Poner(Text t, float x, float y, float w, float h, float cuerpo) => PiezasDeMenu.Poner(t, new Vector2(x, y), new Vector2(w, h), cuerpo);
        static void Poner(Button b, float x, float y, float w, float h, float cuerpo) => PiezasDeMenu.Poner(b, new Vector2(x, y), new Vector2(w, h), cuerpo);
        static void Poner(Graphic g, float x, float y, float w, float h) => PiezasDeMenu.Poner(g.rectTransform, new Vector2(x, y), new Vector2(w, h));

        void Entrada(float util, float arriba, float abajo, float k, bool vertical)
        {
            float altoNota = (vertical ? 48f : 26f) * k;
            Poner(nota, 0f, arriba - altoNota * 0.5f, util, altoNota, 16f * k);
            float w = Mathf.Min(util, 380f * k), h = 76f * k, ayuda = (vertical ? 40f : 24f) * k;
            float alto = (h + ayuda) * 2f + 20f * k + 52f * k + 24f * k, y = (arriba - altoNota + abajo) * 0.5f + alto * 0.5f;
            Poner(crear, 0f, y - h * 0.5f, w, h, 28f * k); y -= h;
            Poner(ayudaCrear, 0f, y - ayuda * 0.5f, util, ayuda, 15f * k); y -= ayuda + 10f * k;
            Poner(unirse, 0f, y - h * 0.5f, w, h, 26f * k); y -= h;
            Poner(ayudaUnirse, 0f, y - ayuda * 0.5f, util, ayuda, 15f * k); y -= ayuda + 10f * k;
            Poner(permitir, 0f, y - 21f * k, Mathf.Min(util, 300f * k), 42f * k, 15f * k); y -= 46f * k;
            Poner(teVen, 0f, y - 12f * k, util, 24f * k, 15f * k);
        }

        void Codigo(float util, float arriba, float abajo, float k)
        {
            float c = (arriba + abajo) * 0.5f, w = Mathf.Min(util, 320f * k);
            Poner(pideCodigo, 0f, c + 84f * k, util, 34f * k, 22f * k);
            PiezasDeMenu.Poner((RectTransform)codigo.transform, new Vector2(0f, c + 22f * k), new Vector2(w, 68f * k));
            var t = codigo.textComponent;
            PiezasDeMenu.Poner(t.rectTransform, Vector2.zero, new Vector2(w - 24f * k, 60f * k)); t.fontSize = Mathf.RoundToInt(44f * k);
            Poner(entrar, 0f, c - 56f * k, w, 64f * k, 24f * k);
        }

        void Creador(float util, float arriba, float abajo, float k, bool vertical)
        {
            float aire = 10f * k, izquierda = -util * 0.5f;
            if (!vertical)
            {
                float w1 = util * 0.31f, w2 = util * 0.27f, w3 = util - w1 - w2 - aire * 2f, h = arriba - abajo;
                CajaDePartida(izquierda + w1 * 0.5f, arriba, w1, h, k);
                CajaDeSala(izquierda + w1 + aire + w2 * 0.5f, arriba, w2, h - 74f * k, k, 40f * k);
                Poner(empezar, izquierda + w1 + aire + w2 * 0.5f, abajo + 32f * k, w2, 64f * k, 26f * k);
                CajaDeDisponibles(util * 0.5f - w3 * 0.5f, arriba, w3, h, k);
                return;
            }
            // Celular parado: que se juega, quien esta, a quien invitar y empezar, de arriba abajo.
            float hp = 138f * k, hs = 148f * k, he = 58f * k;
            CajaDePartida(0f, arriba, util, hp, k, true); arriba -= hp + aire * 0.5f;
            CajaDeSala(0f, arriba, util, hs, k, 24f * k); arriba -= hs + aire * 0.5f;
            Poner(empezar, 0f, abajo + he * 0.5f, util * 0.7f, he, 24f * k); abajo += he + aire * 0.5f;
            CajaDeDisponibles(0f, arriba, util, arriba - abajo, k);
        }

        void CajaDePartida(float x, float arriba, float w, float h, float k, bool apaisada = false)
        {
            Poner(cajaPartida, x, arriba - h * 0.5f, w, h);
            float m = 14f * k, lado = 40f * k;
            if (apaisada)
            {
                float hl = h - m * 2f, wl = Mathf.Min(hl * 1.4f, w * 0.34f), xt = x - w * 0.5f + m + wl, wt = w - wl - m * 3f, ct = xt + m + wt * 0.5f;
                Poner(lamina, x - w * 0.5f + m + wl * 0.5f, arriba - h * 0.5f, wl, hl);
                Poner(textoCodigo, ct, arriba - m - 12f * k, wt, 24f * k, 19f * k);
                Flechas(ct, arriba - h + m + 54f * k, wt, 33f * k, k, modoAntes, modo, modoDespues, 16f);
                Flechas(ct, arriba - h + m + 16.5f * k, wt, 33f * k, k, mapaAntes, mapa, mapaDespues, 15f);
                return;
            }
            float y = arriba - m;
            float altoLamina = Mathf.Min((w - m * 2f) / 1.4f, h - m * 2f - 38f * k - lado * 2f - 20f * k);
            Poner(lamina, x, y - altoLamina * 0.5f, w - m * 2f, altoLamina); y -= altoLamina + 6f * k;
            Flechas(x, y - lado * 0.5f, w - m * 2f, lado, k, modoAntes, modo, modoDespues, 17f); y -= lado + 6f * k;
            Flechas(x, y - lado * 0.5f, w - m * 2f, lado, k, mapaAntes, mapa, mapaDespues, 16f);
            Poner(textoCodigo, x, arriba - h + m + 17f * k, w - m * 2f, 34f * k, 25f * k);
        }

        void Flechas(float x, float y, float w, float h, float k, Button antes, Text texto, Button despues, float cuerpo)
        {
            float a = Mathf.Max(h, 38f * k);
            Poner(antes, x - w * 0.5f + a * 0.5f, y, a, h, 20f * k); Poner(despues, x + w * 0.5f - a * 0.5f, y, a, h, 20f * k);
            Poner(texto, x, y, w - a * 2f - 8f * k, h, cuerpo * k);
        }

        void CajaDeSala(float x, float arriba, float w, float h, float k, float fila)
        {
            Poner(cajaSala, x, arriba - h * 0.5f, w, h);
            float m = 16f * k, y = arriba - m;
            Poner(tituloSala, x, y - 11f * k, w - m * 2f, 22f * k, 17f * k); y -= 26f * k;
            foreach (var t in enSala) { Poner(t, x, y - fila * 0.5f, w - m * 2f, fila - 2f, 16f * k); y -= fila; }
        }

        void CajaDeDisponibles(float x, float arriba, float w, float h, float k)
        {
            Poner(cajaDisponibles, x, arriba - h * 0.5f, w, h);
            float m = 16f * k, pie = 48f * k, y = arriba - m;
            Poner(tituloDisponibles, x, y - 11f * k, w - m * 2f, 22f * k, 17f * k); y -= 28f * k;
            float altoZona = y - (arriba - h) - m - pie - 6f * k, anchoZona = w - m * 2f;
            PiezasDeMenu.Poner(zona, new Vector2(x, y - altoZona * 0.5f), new Vector2(anchoZona, altoZona));
            Poner(vacio, x, y - altoZona * 0.5f, anchoZona, Mathf.Min(altoZona, 80f * k), 15f * k);
            Poner(todos, x, arriba - h + m + pie * 0.5f, w - m * 2f, pie, 18f * k);
            altoDeFila = 44f * k;
            contenido.sizeDelta = new Vector2(0f, filas.Count * altoDeFila);
            for (int i = 0; i < filas.Count; i++)
            {
                var f = filas[i]; var rt = (RectTransform)f.Go.transform;
                rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 1f);
                rt.anchoredPosition = new Vector2(0f, -i * altoDeFila); rt.sizeDelta = new Vector2(anchoZona, altoDeFila - 4f * k);
                float wn = anchoZona * 0.45f, we = anchoZona * 0.53f - 8f * k, wb = 112f * k;
                Poner(f.Nombre, -anchoZona * 0.5f + 8f * k + wn * 0.5f, 0f, wn, altoDeFila - 8f * k, 16f * k);
                Poner(f.Estado, anchoZona * 0.5f - 8f * k - we * 0.5f, 0f, we, altoDeFila - 8f * k, 14f * k);
                Poner(f.Invitar, anchoZona * 0.5f - 6f * k - wb * 0.5f, 0f, wb, altoDeFila - 8f * k, 15f * k);
            }
        }

        void Espera(float util, float arriba, float abajo, float k, bool vertical)
        {
            float aire = 10f * k, h = arriba - abajo;
            float wb = vertical ? util : util * 0.62f, hb = vertical ? Mathf.Min(util * 0.6f, h * 0.5f) : Mathf.Min(h, wb * 0.6f);
            float wl = vertical ? util : util - wb - aire, hl = vertical ? h - hb - aire : hb;
            float xb = vertical ? 0f : -util * 0.5f + wb * 0.5f, xl = vertical ? 0f : util * 0.5f - wl * 0.5f, yb = arriba - hb * 0.5f, techo = vertical ? arriba - hb - aire : arriba;
            Boxeo.Colocar(new Vector2(xb, yb), new Vector2(wb, hb));
            Poner(cajaEspera, xl, techo - hl * 0.5f, wl, hl);
            float m = 16f * k, y = techo - m, fila = Mathf.Min(40f * k, (hl - m * 2f - 96f * k) / enEspera.Length);
            Poner(esperaTitulo, xl, y - 12f * k, wl - m * 2f, 24f * k, 18f * k); y -= 30f * k;
            foreach (var t in enEspera) { Poner(t, xl, y - fila * 0.5f, wl - m * 2f, fila - 2f, 17f * k); y -= fila; }
            Poner(esperaPartida, xl, techo - hl + m + 30f * k, wl - m * 2f, 60f * k, 15f * k);
        }
    }
}
