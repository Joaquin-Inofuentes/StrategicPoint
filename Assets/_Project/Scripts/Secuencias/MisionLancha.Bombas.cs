using UnityEngine;

namespace SP.Secuencias
{
    // Bombas del rio: las minas de siempre y los barriles que suelta la bombardera (y La Urraca). Las reviente un tiro, un tiburon, otra
    // bomba o el casco propio, la onda tambien les pega a las lanchas enemigas que tengan cerca.
    public sealed partial class MisionLancha
    {
        public const float RadioDeMina = 5.5f, RadioDeBomba = 8f, DanoDeMina = 7f, DanoDeBomba = 12f;
        const float AvisoDeSuelta = 0.9f, EntreBombas = 2.6f;

        public int EnemigosPorBomba { get; private set; }   // lanchas enemigas alcanzadas por una onda
        public int BombasMordidas { get; private set; }     // reventadas por un tiburon

        static bool EsBomba(Blanco b) => b.Tipo == "mina" || b.Tipo == "bomba";
        static bool EsLancha(Blanco b) => b.Tipo == "escolta" || b.Tipo == "bombardera" || b.Tipo == "urraca";

        void Reventar(Blanco yo)
        {
            var m = (Mina)yo.Dato;
            m.Tocada = true;
            bool grande = m.Bomba;
            var p = yo.Posicion;
            float radio = grande ? RadioDeBomba : RadioDeMina;
            // Columna de agua y anillo de espuma del tamano real de la onda: se ve a quien alcanza.
            if (grande) Explosion(p, 3f);
            Particula(p, 1f, radio * 0.55f, 0.5f, Vector3.up * 7f, Piezas.Espuma);
            for (int k = 0; k < 10; k++)
            {
                var d = Quaternion.Euler(0f, k * 36f, 0f) * Vector3.forward;
                Particula(p + d, 0.5f, 1.3f, 0.45f, d * (radio / 0.45f) + Vector3.up * 1.5f, Piezas.Espuma);
            }
            int antes = EnemigosPorBomba;
            foreach (var b in Blancos) if (b.Vivo && EsLancha(b) && (b.Posicion - p).sqrMagnitude <= (radio + b.Radio) * (radio + b.Radio)) EnemigosPorBomba++;
            OndaExpansiva.Golpear(Blancos, p, radio, grande ? DanoDeBomba : DanoDeMina, yo, destruirPorOnda ??= Destruir, marcarPorOnda ??= x => Hud.Cursor.Impacto(x));
            if (EnemigosPorBomba > antes) Hud.Cartel("¡LA BOMBA LE PEGO A ELLOS!", 1.4f);
        }
        System.Action<Blanco> destruirPorOnda;
        System.Action<bool> marcarPorOnda;

        Blanco NuevaBomba()
        {
            var t = Piezas.Nodo(raiz, "Bomba");
            PiezasReusadas.Mil(t, "barriles-01", 1.35f, new Vector3(0f, -0.35f, 0f));
            Piezas.Bola(t, "Luz", new Vector3(0f, 1.15f, 0f), 0.24f, Piezas.Luz("mina", new Color(1f, 0.2f, 0.1f), 3f));
            Piezas.Cono(t, "Aro", new Vector3(0f, 0.05f, 0f), 1.25f, 1.1f, 0.12f, Piezas.Naranja, null, 14);
            return new Blanco { Tipo = "bomba", T = t, Centro = new Vector3(0f, 0.5f, 0f), Radio = 1f, Vida = 2f, Mover = MoverMina, AlMorir = Reventar };
        }

        // Lancha ancha y naranja con la popa cargada de barriles: va adelante, prende la baliza y suelta. No tira.
        Blanco NuevaBombardera()
        {
            var t = Piezas.Lancha(raiz, Piezas.Naranja, 6.5f);
            t.name = "Bombardera";
            Piezas.Persona(t, Piezas.Rojo, true, new Vector3(0f, 0.9f, 1f));
            for (int s = -1; s <= 1; s += 2) PiezasReusadas.Mil(t, "barriles-01", 1f, new Vector3(s * 0.6f, 0.7f, -1.4f));
            Piezas.Caja(t, "Rampa", new Vector3(0f, 0.75f, -2.9f), new Vector3(1.8f, 0.08f, 1.1f), Piezas.Acero, new Vector3(-22f, 0f, 0f));
            var baliza = Piezas.Bola(t, "Baliza", new Vector3(0f, 2.6f, 0f), 0.4f, Piezas.Luz("aviso", new Color(1f, 0.15f, 0.08f), 4f)).transform;
            return new Blanco { Tipo = "bombardera", T = t, Centro = new Vector3(0f, 1.2f, 0f), Radio = 1.8f, Vida = 14f, Persistente = true, Mover = MoverBombardera, Dato = baliza };
        }

        // P: carril; Q: cuanto falta para soltar; X: donde salio; V.x: fase.
        void Bombardera(float carril)
        {
            var b = Tomar("bombardera");
            b.Z = Avance + 95f; b.X = Avance; b.P = carril; b.Q = 2.2f; b.V = new Vector3((float)azar.NextDouble() * 6f, 0f, 0f);
            b.T.SetPositionAndRotation(Punto(b.Z, carril), Quaternion.identity);
            Sumar(b);
            Hud.Cartel("BOMBARDERA: REVENTÁ SUS BOMBAS CERCA DE ELLOS", 2.6f);
        }

        void MoverBombardera(Blanco yo, float dt)
        {
            yo.Z = Mathf.MoveTowards(yo.Z, Avance + 34f, (velocidad + 14f) * dt);
            if (Avance - yo.X > 260f) yo.P = Mathf.MoveTowards(yo.P, Mathf.Sign(yo.P) * (MedioRio - 1.5f), 3f * dt);   // se abre y se deja pasar
            bool seVa = Avance - yo.X > 300f;
            if (seVa) yo.Z -= (velocidad + 18f) * dt;
            float x = Mathf.Clamp(yo.P + (seVa ? 0f : Mathf.Sin(yo.Edad * 0.7f + yo.V.x) * 5f), -MedioRio + 1.5f, MedioRio - 1.5f);
            yo.T.SetPositionAndRotation(Punto(yo.Z, x, Mathf.Sin(yo.Edad * 3.5f) * 0.08f), Quaternion.Euler(0f, RumboDelRio(yo.Z), -Mathf.Cos(yo.Edad * 0.7f + yo.V.x) * 7f));
            if (yo.Z < Avance - 8f) { Retirar(yo); return; }
            Estela(Punto(yo.Z - 3.4f, x, 0.05f));
            yo.Q -= dt;
            var baliza = (Transform)yo.Dato;
            bool avisa = yo.Q < AvisoDeSuelta && !seVa;
            baliza.localScale = Vector3.one * (avisa ? 1f + Mathf.PingPong(yo.Edad * 9f, 1f) : 0.35f);
            if (yo.Q > 0f || seVa) return;
            yo.Q = EntreBombas;
            Sembrar(MinaSuelta(yo.Z - 4.5f, x, true));
        }
    }
}
