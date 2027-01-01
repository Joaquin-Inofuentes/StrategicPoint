using UnityEngine;
using SP.Mil.Piezas.Vista;

namespace SP.Secuencias
{
    public enum LadoDeEntrada { Frente, Atras, Izquierda, Derecha, Arriba, Abajo }

    // Drones que llegan de cualquier lado, con el lado escrito en el cartel. Los tiradores se plantan delante de la puerta y recien ahi
    // disparan; los suicidas se quedan un momento titilando y se tiran contra donde estabas: se esquivan o se bajan.
    public sealed partial class MisionArtillero
    {
        // Por donde entra cada tanda (la puerta mira a -X: la izquierda del artillero es -Z y la derecha +Z).
        static readonly Vector3[] entradas =
        {
            new Vector3(-95f, 6f, 0f), new Vector3(45f, 17f, 0f), new Vector3(-20f, 4f, -90f), new Vector3(-20f, 4f, 90f), new Vector3(-24f, 48f, 0f), new Vector3(-40f, -24f, 0f)
        };
        static readonly string[] avisosDeDrones =
        {
            "¡DRONES DE FRENTE!", "¡DRONES POR ARRIBA, DESDE ATRAS!", "¡DRONES POR LA IZQUIERDA!", "¡DRONES POR LA DERECHA!", "¡DRONES DESDE ARRIBA!", "¡DRONES DESDE ABAJO!"
        };
        static readonly string[] avisosDeSuicidas = System.Array.ConvertAll(avisosDeDrones, x => x.Replace("DRONES", "SUICIDAS"));
        static readonly string[] nombresDeLado = { "drones_frente", "drones_atras", "drones_izquierda", "drones_derecha", "drones_arriba", "drones_abajo" };
        const float SaltoDeRotor = 16f;       // los de atras pasan por encima del rotor
        public const float VueloDeSuicida = 1.5f, EsperaDeSuicida = 1.3f, DanoDeSuicida = 24f;
        public int LadosVistos { get; private set; }   // un bit por rumbo
        public int UltimoLado { get; private set; }
        int proximoLado;
        readonly int[] ordenDeLados = { 0, 1, 2, 3, 4, 5 };

        void BarajarLados()
        {
            for (int i = ordenDeLados.Length - 1; i > 0; i--) { int j = azar.Next(i + 1); (ordenDeLados[i], ordenDeLados[j]) = (ordenDeLados[j], ordenDeLados[i]); }
        }

        static Blanco ConHelices(Transform raiz, string id, float escala, string tipo)
        {
            var t = Piezas.Nodo(raiz, tipo == "dron" ? "Dron" : "DronSuicida");
            var v = PiezasReusadas.Mil(t, id, escala, new Vector3(0f, -0.35f, 0f), 1);
            // Mira a la puerta (+X) con el ojo rojo adelante: se lee contra el valle.
            if (v != null) v.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
            Piezas.Bola(t, "Ojo", new Vector3(0.8f, 0f, 0f), 0.24f, Piezas.Luz("aviso", new Color(1f, 0.15f, 0.08f), 4f));
            return new Blanco { Tipo = tipo, T = t, Radio = 1.3f, Persistente = true, Dato = v };
        }

        Blanco NuevoDron()
        {
            var b = ConHelices(raiz, "drones_multirrotor-05", 1.5f, "dron");
            b.Vida = 4f; b.Cadencia = 2.8f; b.Dano = 16f; b.Alcance = 55f;
            b.Mover = MoverDron;
            return b;
        }

        Blanco NuevoSuicida()
        {
            var b = ConHelices(raiz, "drones_multirrotor-02", 2.6f, "suicida");
            Piezas.Bola(b.T, "Carga", new Vector3(0f, -0.5f, 0f), 0.4f, Piezas.Rojo);
            b.Vida = 3f; b.Mover = MoverSuicida;
            return b;
        }

        void Drones(int cuantos, bool suicidas)
        {
            int lado = ordenDeLados[proximoLado++ % ordenDeLados.Length];
            LadosVistos |= 1 << lado; UltimoLado = lado;
            Hud.Cartel((suicidas ? avisosDeSuicidas : avisosDeDrones)[lado], 2.4f);
            for (int k = 0; k < cuantos; k++)
            {
                var b = Tomar(suicidas ? "suicida" : "dron");
                // P: puesto en la tanda; Q: etapa; V: posicion respecto del artillero; X: tiempo en la etapa.
                b.P = k; b.X = 0f; b.Q = lado == (int)LadoDeEntrada.Atras ? -1f : 0f; b.Proyectil = false;
                b.V = entradas[lado] + new Vector3(-k * 5f, k * 3f, (k - 1) * 11f);
                b.T.SetPositionAndRotation(PosicionDelArtillero(Vector2.zero) + b.V, Quaternion.identity);
                Sumar(b);
            }
        }

        // Vuela hasta su puesto. Los de atras primero cruzan por encima. True cuando llego.
        bool Acercar(Blanco yo, Vector3 puesto, float dt)
        {
            if (yo.Q < 0f)
            {
                var cruce = new Vector3(-14f, SaltoDeRotor, puesto.z);
                yo.V = Vector3.MoveTowards(yo.V, cruce, 24f * dt);
                if ((yo.V - cruce).sqrMagnitude < 1f) yo.Q = 0f;
                return false;
            }
            float falta = Vector3.Distance(yo.V, puesto);
            yo.V = Vector3.MoveTowards(yo.V, puesto, Mathf.Clamp(falta, 5f, 24f) * dt);
            return falta < 1.5f;
        }

        void PonerDron(Blanco yo, Vector3 corrido, float dt)
        {
            var antes = yo.T.position;
            yo.T.position = PosicionDelArtillero(Esquiva * 0.3f) + yo.V + corrido;
            float costado = Mathf.Clamp((yo.T.position.z - antes.z) * 2f, -1f, 1f);
            yo.T.rotation = Quaternion.Euler(-costado * 12f, 0f, 6f);
            if (yo.Dato is VistaPiezaMil v) v.Tick(dt);
        }

        void MoverDron(Blanco yo, float dt)
        {
            float k = yo.P;
            bool llego = Acercar(yo, new Vector3(-22f - k * 5f, -4f + k * 2.5f, -8f + k * 9f), dt);
            if (!llego && yo.Aviso < 0f) yo.Reloj = Mathf.Max(yo.Reloj, 0.7f);   // no tira hasta estar a la vista
            PonerDron(yo, new Vector3(0f, Mathf.Sin(yo.Edad * 3f + k) * 1.2f, 0f), dt);
            if (yo.Edad > 20f) { Explosion(yo.Posicion, 1.2f); Retirar(yo); }
        }

        // Q: 0 viene, 1 titila, 2 se tira. X: tiempo en la etapa. Z y Apunte: adonde se tira.
        void MoverSuicida(Blanco yo, float dt)
        {
            float k = yo.P;
            if (yo.Q < 1f)
            {
                if (Acercar(yo, new Vector3(-24f - k * 4f, 3f - k * 5f, -12f + k * 13f), dt))
                {
                    yo.Q = 1f; yo.X = -k * 1.4f;   // de a uno: nunca dos juntos
                }
            }
            else if (yo.Q == 1f)
            {
                yo.X += dt;
                if (yo.X >= 0f && yo.X - dt < 0f) { Hud.Cartel("¡SE TIRA! CORRETE", 1.2f); SP.Mensajeria.Suena.Secuencia.AvisoEnemigo(true, yo.Posicion); }
                if (yo.X >= EsperaDeSuicida * SP.Adaptativa.Adaptacion.Ayuda) { yo.Q = 2f; yo.X = 0f; yo.Apunte = Esquiva; yo.Proyectil = true; yo.V += Esquiva3 * 0.3f; }
            }
            if (yo.Q < 2f)
            {
                float tiembla = yo.Q == 1f && yo.X > 0f ? 0.35f : 0f;
                PonerDron(yo, new Vector3(0f, Mathf.Sin(yo.Edad * 3f + k) * 0.8f + Mathf.Sin(yo.Edad * 50f) * tiembla, 0f), dt);
                return;
            }
            yo.X += dt;
            var destino = new Vector3(0f, yo.Apunte.y, yo.Apunte.x);
            yo.V = Vector3.MoveTowards(yo.V, destino, Vector3.Distance(yo.V, destino) * dt / Mathf.Max(0.05f, VueloDeSuicida - yo.X));
            yo.T.position = PosicionDelArtillero(Vector2.zero) + yo.V;
            if (yo.Dato is VistaPiezaMil v) v.Tick(dt);
            if ((int)(yo.Edad * 30f) % 2 == 0) Particula(yo.T.position, 0.35f, 0.9f, 0.4f, Vector3.left * 4f, Piezas.Luz("fuego", new Color(1f, 0.55f, 0.1f), 3f));
            if (yo.X < VueloDeSuicida - 0.12f) return;
            if (Vector2.Distance(Esquiva, yo.Apunte) < UmbralDeEsquiva) Herir(DanoDeSuicida * SP.Adaptativa.Adaptacion.Dano * Alivio);
            else Hud.Cartel("¡ESQUIVADO!", 0.8f);
            Explosion(yo.T.position + Vector3.left * 3f, 1.8f);
            Retirar(yo);
        }

        Vector3 Esquiva3 => new Vector3(0f, Esquiva.y, Esquiva.x);
    }
}
