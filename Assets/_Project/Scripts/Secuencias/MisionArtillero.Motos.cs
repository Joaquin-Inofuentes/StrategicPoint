using UnityEngine;
using SP.Mil.Piezas.Vista;

namespace SP.Secuencias
{
    // Motos: llegan en grupo y rapido desde atras, zigzaguean entre la via y la ruta, y tiran. Poca vida, blanco movedizo.
    // Camioneta bomba: baliza roja y barriles; va derecho al ultimo camion. Si revienta antes, se lleva a los que tenga cerca.
    public sealed partial class MisionArtillero
    {
        public const float DanoDeCamionBomba = 22f, OndaDeCamionBomba = 11f;
        public int CamionesBombaQueLlegaron { get; private set; }
        static readonly string[] modelosDeMoto = { "motos-06", "motos-01", "motos-05" };
        int motoSiguiente, motosSueltas;

        Blanco NuevaMoto()
        {
            var t = Piezas.Nodo(raiz, "MotoEnemiga");
            string id = modelosDeMoto[motoSiguiente++ % modelosDeMoto.Length];
            var v = PiezasReusadas.Mil(t, id, 1.35f);
            Piezas.Persona(t, Piezas.Rojo, true, new Vector3(0f, 0.95f, -0.3f)).localScale = Vector3.one * 1.2f;
            return new Blanco { Tipo = "moto", T = t, Centro = new Vector3(0f, 1.2f, 0f), Radio = 1.6f, Vida = 5f, Cadencia = 3.2f, Dano = 9f, Alcance = 115f, Persistente = true, Mover = MoverMoto, Dato = v };
        }

        // P: carril base; Q: puesto respecto del convoy; X: lateral; V.x: fase; V.y: lateral anterior.
        void Motos(int cuantas, float carril)
        {
            Hud.Cartel("¡MOTOS DESDE ATRAS!", 2f);
            for (int k = 0; k < cuantas; k++)
            {
                var b = Tomar("moto");
                b.Z = Avance - 95f - k * 9f; b.P = carril - k * 2.5f; b.Q = 26f - k * 14f; b.X = b.P;
                b.V = new Vector3((float)azar.NextDouble() * 6f, b.X, 0f);
                b.AlEscoltado = ++motosSueltas % 3 != 0;
                b.T.position = Punto(b.Z, b.X);
                Sumar(b);
            }
        }

        void MoverMoto(Blanco yo, float dt)
        {
            bool seVa = yo.Edad > 21f;   // si nadie la baja, se cansa y se adelanta
            float meta = Avance + (seVa ? 260f : yo.Q + Mathf.Sin(yo.Edad * 0.8f + yo.V.x) * 12f);
            yo.Z = Mathf.MoveTowards(yo.Z, meta, (Velocidad + 17f) * dt);
            if (seVa && yo.Z > Avance + 230f) { Retirar(yo); return; }
            yo.X = yo.P + Mathf.Sin(yo.Edad * 1.5f + yo.V.x) * 4.5f;
            float vira = dt > 0f ? (yo.X - yo.V.y) / dt : 0f; yo.V.y = yo.X;
            float rumbo = Mathf.Atan2(Centro(yo.Z + 2f) - Centro(yo.Z - 2f), 4f) * Mathf.Rad2Deg;
            yo.T.SetPositionAndRotation(Punto(yo.Z, yo.X), Quaternion.Euler(0f, rumbo + vira * 2.5f, -vira * 3.5f));
            if (yo.Dato is VistaPiezaMil v) v.Tick(dt, 18f);
            if ((int)(yo.Edad * 14f) % 2 == 0) Particula(Punto(yo.Z - 1.6f, yo.X, 0.3f), 0.3f, 1.3f, 0.5f, Vector3.up, Piezas.Mat("polvo", 0.55f, 0.45f, 0.3f));
        }

        Blanco NuevoCamionBomba()
        {
            var t = Piezas.Camion(raiz, Piezas.Naranja, false);
            t.name = "CamionBomba";
            for (int k = 0; k < 2; k++) PiezasReusadas.Mil(t, "barriles-03", 1.1f, new Vector3(0f, 1f, -0.4f - k * 1.5f), 1);
            var baliza = Piezas.Bola(t, "Baliza", new Vector3(0f, 3.1f, 1.7f), 0.5f, Piezas.Luz("aviso", new Color(1f, 0.15f, 0.08f), 4f)).transform;
            return new Blanco { Tipo = "camion bomba", T = t, Centro = new Vector3(0f, 1.6f, 0f), Radio = 2.5f, Vida = 18f, Persistente = true, Mover = MoverCamionBomba, AlMorir = ReventarCamion, Dato = baliza };
        }

        // Arranca lejos por la banquina: tarda unos 9 s en llegar al ultimo camion.
        void CamionBomba()
        {
            var b = Tomar("camion bomba");
            b.Z = Avance - 95f; b.X = -26f;
            b.T.position = Punto(b.Z, b.X);
            Sumar(b);
            Hud.Cartel("¡CAMION BOMBA! REVENTALO ANTES DE QUE LLEGUE", 3f);
            SP.Mensajeria.Suena.Secuencia.AvisoEnemigo(true, b.Posicion);
        }

        void MoverCamionBomba(Blanco yo, float dt)
        {
            float destino = Avance - 12f;   // el ultimo camion del convoy
            yo.Z = Mathf.MoveTowards(yo.Z, destino, (Velocidad + 9.5f) * dt);
            float cerca = Mathf.Clamp01(1f - (destino - yo.Z) / 45f);
            yo.X = Mathf.MoveTowards(yo.X, Mathf.Lerp(-22f, 0f, cerca), 7f * dt);
            float rumbo = Mathf.Atan2(Centro(yo.Z + 2f) - Centro(yo.Z - 2f), 4f) * Mathf.Rad2Deg;
            yo.T.SetPositionAndRotation(Punto(yo.Z, yo.X), Quaternion.Euler(0f, rumbo + cerca * 16f, 0f));
            ((Transform)yo.Dato).localScale = Vector3.one * (1f + Mathf.PingPong(yo.Edad * (3f + cerca * 9f), 1f));
            if ((int)(yo.Edad * 12f) % 2 == 0) Particula(Punto(yo.Z - 3.2f, yo.X, 0.4f), 0.4f, 1.6f, 0.5f, Vector3.up, Piezas.Mat("polvo", 0.55f, 0.45f, 0.3f));
            if (yo.X < -3.5f || yo.Z < destino - 1f) return;
            CamionesBombaQueLlegaron++;
            Explosion(yo.Posicion, 5f);
            HerirEscoltado(DanoDeCamionBomba / 0.7f * SP.Adaptativa.Adaptacion.Dano * Alivio);
            Hud.Cartel("EL CAMION BOMBA LLEGO AL CONVOY", 2.2f);
            Retirar(yo);
        }

        void ReventarCamion(Blanco yo)
        {
            Explosion(yo.Posicion, 5f);
            OndaExpansiva.Golpear(Blancos, yo.Posicion, OndaDeCamionBomba, 14f, yo, destruirPorOnda ??= Destruir, marcarPorOnda ??= x => Hud.Cursor.Impacto(x));
        }
        System.Action<Blanco> destruirPorOnda;
        System.Action<bool> marcarPorOnda;
    }
}
