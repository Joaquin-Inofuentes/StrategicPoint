using UnityEngine;
using SP.Vida.Fauna;

namespace SP.Secuencias
{
    // Tiburones: la aleta ronda adelante, se clava frente a la lancha (luz roja y sonido) y embiste por la linea en la que ibas en ese
    // momento. Se esquiva cambiando de linea o se lo baja a tiros. Si en el camino toca una bomba, la revienta.
    public sealed partial class MisionLancha
    {
        public const float AvisoDeTiburon = 1.1f, MordidaDeTiburon = 20f;
        const float AnchoDeMordida = 2f, Ronda = 2.4f, Embestida = 1.1f;

        sealed class Escualo { public CuerpoAnimal Cuerpo; public Transform Luz; }
        public int Embestidas { get; private set; }
        public int Mordidas { get; private set; }

        Blanco NuevoTiburon()
        {
            var t = Piezas.Nodo(raiz, "Tiburon");
            var agrandado = Piezas.Nodo(t, "Cuerpo");   // grande a proposito: de lejos lo que se tiene que leer es la aleta
            var cuerpo = PiezasReusadas.Animal(agrandado, "tiburones-01");
            agrandado.localScale = Vector3.one * 1.6f;
            var luz = Piezas.Bola(t, "Aviso", new Vector3(0f, 3.6f, 0f), 0.3f, Piezas.Luz("aviso", new Color(1f, 0.15f, 0.08f), 4f)).transform;
            return new Blanco { Tipo = "tiburon", SinDesgaste = true, T = t, Centro = new Vector3(0f, 1.5f, 0f), Radio = 1.6f, Vida = 6f, Persistente = true, Mover = MoverTiburon, Dato = new Escualo { Cuerpo = cuerpo, Luz = luz } };
        }

        // P: etapa (0 ronda, 1 aviso, 2 embestida); Q: tiempo en la etapa; X: linea elegida; Z: distancia adelante; V: ronda.
        void Tiburon(float lado, float demora)
        {
            var b = Tomar("tiburon");
            b.P = 0f; b.Q = -demora; b.X = lado; b.Z = 62f; b.V = new Vector3(lado, 0f, (float)azar.NextDouble() * 6f);
            ((Escualo)b.Dato).Luz.gameObject.SetActive(false);
            b.T.SetPositionAndRotation(Punto(Avance + b.Z, lado, -1.1f), Quaternion.Euler(0f, 180f, 0f));
            Sumar(b);
            Hud.Cartel("¡TIBURONES! MIRÁ LA ALETA", 2f);
        }

        void MoverTiburon(Blanco yo, float dt)
        {
            var e = (Escualo)yo.Dato;
            yo.Q += dt;
            float alto = -1.35f, giro = 180f, picada = 0f;
            if (yo.P == 0f)
            {
                yo.Z = Mathf.MoveTowards(yo.Z, 30f, 15f * dt);
                float x = yo.V.x + Mathf.Sin(yo.Edad * 1.6f + yo.V.z) * 3f;
                yo.X = Mathf.Clamp(x, -MedioRio + 1.5f, MedioRio - 1.5f);
                giro = 180f - Mathf.Cos(yo.Edad * 1.6f + yo.V.z) * 35f;
                if (yo.Q >= Ronda && yo.Z <= 30.5f)
                {
                    yo.P = 1f; yo.Q = 0f; yo.V.y = Lateral;
                    e.Luz.gameObject.SetActive(true);
                    SP.Mensajeria.Suena.Secuencia.AvisoEnemigo(true, yo.Posicion);
                    Hud.Cartel("¡TE EMBISTE! CAMBIÁ DE LINEA", 1.2f);
                }
            }
            else if (yo.P == 1f)
            {
                yo.X = Mathf.MoveTowards(yo.X, yo.V.y, 22f * dt);   // se pone en la linea por la que va a venir
                yo.Z = 28f; alto = -1.05f;
                e.Luz.localScale = Vector3.one * (1f + Mathf.PingPong(yo.Edad * 8f, 1f));
                if (yo.Q >= AvisoDeTiburon * SP.Adaptativa.Adaptacion.Ayuda) { yo.P = 2f; yo.Q = 0f; Embestidas++; }
            }
            else
            {
                float k = yo.Q / Embestida;
                yo.Z = Mathf.Lerp(28f, -9f, k); yo.X = yo.V.y;
                alto = -1.05f + Mathf.Sin(Mathf.Clamp01(k * 1.15f) * Mathf.PI) * 1.9f;
                picada = Mathf.Lerp(-22f, 30f, k);
                e.Luz.gameObject.SetActive(k < 0.55f);
                if (yo.V.x < 100f && yo.Z < 2.5f)
                {
                    yo.V.x = 100f;   // una sola mordida
                    if (Mathf.Abs(Lateral - yo.X) < AnchoDeMordida) { Mordidas++; Herir(MordidaDeTiburon * SP.Adaptativa.Adaptacion.Dano * Alivio); Salpicon(Punto(Avance + 2f, yo.X, 0.3f)); }
                    else Hud.Cartel("¡ESQUIVADO!", 0.8f);
                }
                if (k >= 1f) { Retirar(yo); return; }
            }
            yo.T.SetPositionAndRotation(Punto(Avance + yo.Z, yo.X, alto), Quaternion.Euler(picada, giro + RumboDelRio(Avance + yo.Z), 0f));
            e.Cuerpo?.Posar(yo.P == 2f ? SP.Vida.Clips.Atacar : SP.Vida.Clips.Caminar, yo.P == 2f ? yo.Q : yo.Edad, yo.Edad * 5f);
            if ((int)(yo.Edad * 20f) % 2 == 0) Particula(Punto(Avance + yo.Z + 3.4f, yo.X, 0.02f), 0.2f, 0.7f, 0.45f, Vector3.up * 0.6f, Piezas.Espuma);

            // Lo que muerde en el camino explota, y la onda es la misma que con un tiro.
            for (int i = 0; i < Blancos.Count; i++)
            {
                var b = Blancos[i];
                if (!b.Vivo || !EsBomba(b)) continue;
                var d = b.T.position - yo.T.position; d.y = 0f;
                if (d.sqrMagnitude > 2.4f * 2.4f) continue;
                BombasMordidas++;
                Destruir(b);
                if (yo.Vivo) Destruir(yo);
                return;
            }
        }

        void Salpicon(Vector3 p)
        {
            for (int k = 0; k < 8; k++) Particula(p, 0.3f, 1f, 0.5f, Quaternion.Euler(0f, k * 45f, 0f) * new Vector3(0f, 5f, 3f), Piezas.Espuma, 9f);
        }

        // Un tiburon que va derecho a la bomba mas cercana de adelante (si no hay, ronda como los demas).
        void TiburonALaBomba()
        {
            Blanco cual = null;
            foreach (var b in Blancos) if (b.Vivo && EsBomba(b) && b.T.position.z > Avance + 25f && (cual == null || b.T.position.z < cual.T.position.z)) cual = b;
            Tiburon(cual != null ? ((Mina)cual.Dato).X : Azar(-6f, 6f), 0f);
        }
    }
}
