using UnityEngine;
using SP.Actors;
using SP.Core;

namespace SP.Efectos
{
    public enum TipoDeInfluencia { Humo, Fuego, Barro, Charco, Aceite, Luz, Ruido, Supresion, Peligro, Crater, Vegetacion, Vidrio }

    // Zonas que cambian la jugabilidad (D6): aca se guardan, se consultan y se aplica el dano del fuego. La IA (AiBrain),
    // los motores y las armas preguntan por las consultas de abajo. Sin zonas, o con Activa = false, todo devuelve el valor
    // neutro. Las zonas son cilindros (radio en el plano) en un arreglo fijo; la vision a traves del humo usa la esfera.
    public static class InfluenciaDeCampo
    {
        public const int Maximo = 256;

        public const float DanoDeFuegoPorSegundo = 8f, PulsoDeFuego = 0.25f;
        public const float FactorDeBarroAPie = 0.75f, FactorDeBarroEnVehiculo = 0.85f;
        public const float FactorDeDeteccionConLuz = 1.4f, FactorBajoSupresion = 0.7f;
        // A menos de esto el humo no tapa: se ven cara a cara.
        public const float DistanciaQueElHumoNoTapa = 2.5f;
        const float MargenDeRodeo = 0.5f, PasoDeAnticipo = 1f, AlturaMinimaDeZona = 2.5f, SegundosDeAceiteEncendido = 8f;
        const float RadioDeChapoteo = 14f, RadioDeExplosionAudible = 40f, RadioMaximoDePolvo = 3f, SegundosDePolvo = 2f;

        // Crater: se pisa mas lento y, agachado adentro, cubre (llega menos dano y cuesta mas verlo).
        public const float FactorDeCraterAPie = 0.85f, FactorDeCraterEnVehiculo = 0.8f, DanoEnCrater = 0.6f, DeteccionEnCrater = 0.7f, RadioMinimoDeCrater = 1.6f;
        // Vegetacion alta: esconde al que esta adentro, mas si se agacha; disparar lo delata unos segundos.
        public const float DeteccionEnVegetacionDePie = 0.65f, DeteccionEnVegetacionAgachado = 0.35f, SegundosDelatadoPorDisparar = 2f;
        // Vidrio roto: el estallido se oye y los pedazos crujen al pisarlos sin agacharse.
        public const float RadioDelEstallidoDeVidrio = 20f, RadioDeLosPedazos = 1.8f, RadioDelCrujido = 14f, SegundosDePedazos = 180f;

        struct Zona
        {
            public int Id;
            public TipoDeInfluencia Tipo;
            public Vector3 Centro;
            public float Radio, Resta;
            public bool Permanente;
        }

        static readonly Zona[] zonas = new Zona[Maximo];
        static int cantidad, proximoId;
        static float relojDeFuego;
        static float factorDeVision = 1f, factorDeOido = 1f;
        static readonly System.Collections.Generic.List<Soldier> quemados = new System.Collections.Generic.List<Soldier>(64);

        // Con false ninguna consulta encuentra nada: el juego se comporta como sin efectos (-sininfluencia la arranca apagada).
        public static bool Activa { get; set; } = ActivaDeFabrica();
        public static int Total => cantidad;

        // Modificadores de clima para todo el nivel (atmosfera densa, ceniza, lluvia, trueno). 1 = sin cambio.
        public static float FactorDeVision { get => Activa ? factorDeVision : 1f; set => factorDeVision = Mathf.Max(0f, value); }
        public static float FactorDeOido { get => Activa ? factorDeOido : 1f; set => factorDeOido = Mathf.Max(0f, value); }

        public const float OidoConLluvia = 0.7f, VisionConCeniza = 0.8f;

        // Lluvia de la tormenta de campo (la de clima del nivel se consulta sola).
        public static bool Lluvia { get; set; }

        // Lo que usa la IA: el factor base mas lo que quita el clima.
        public static float OidoEfectivo => FactorDeOido * (Activa && (Lluvia || DaVinci.VFXFinal.View.Effects.Ex06_ClimaView.AnyRaining) ? OidoConLluvia : 1f);
        public static float VisionEfectiva => FactorDeVision * (Activa && DaVinci.VFXFinal.View.Effects.Ex06_ClimaView.AnyAsh ? VisionConCeniza : 1f);

        // segundos <= 0: dura hasta Quitar. Devuelve un id (> 0). Con el arreglo lleno reemplaza la zona que antes vence.
        public static int Agregar(TipoDeInfluencia tipo, Vector3 centro, float radio, float segundos)
        {
            int i = cantidad < Maximo ? cantidad++ : LaQueAntesVence();
            zonas[i] = new Zona { Id = ++proximoId, Tipo = tipo, Centro = centro, Radio = radio, Resta = segundos, Permanente = segundos <= 0f };
            return proximoId;
        }

        public static bool Mover(int id, Vector3 centro, float radio)
        {
            int i = Indice(id);
            if (i < 0) return false;
            zonas[i].Centro = centro;
            zonas[i].Radio = radio;
            return true;
        }

        public static bool Quitar(int id)
        {
            int i = Indice(id);
            if (i < 0) return false;
            zonas[i] = zonas[--cantidad];
            return true;
        }

        public static bool Consultar(TipoDeInfluencia tipo, Vector3 punto)
        {
            if (!Activa) return false;
            for (int i = 0; i < cantidad; i++)
                if (zonas[i].Tipo == tipo && Contiene(zonas[i], punto, zonas[i].Radio)) return true;
            return false;
        }

        // Hay alguna zona de ese tipo en el nivel (atajo para no preguntar punto por punto).
        public static bool Hay(TipoDeInfluencia tipo)
        {
            if (!Activa) return false;
            for (int i = 0; i < cantidad; i++)
                if (zonas[i].Tipo == tipo) return true;
            return false;
        }

        // El humo tapa la linea entre dos cuerpos (salvo que esten casi pegados).
        public static bool TapaLaVision(Vector3 desde, Vector3 hasta) =>
            cantidad > 0 && (hasta - desde).sqrMagnitude > DistanciaQueElHumoNoTapa * DistanciaQueElHumoNoTapa
            && Cruza(TipoDeInfluencia.Humo, desde, hasta);

        public static float FactorDeVelocidadAPie(Vector3 punto) =>
            cantidad == 0 ? 1f : (Consultar(TipoDeInfluencia.Barro, punto) ? FactorDeBarroAPie : 1f)
                * (Consultar(TipoDeInfluencia.Crater, punto) ? FactorDeCraterAPie : 1f);

        public static float FactorDeVelocidadDeVehiculo(Vector3 punto) =>
            cantidad == 0 ? 1f : (Consultar(TipoDeInfluencia.Barro, punto) ? FactorDeBarroEnVehiculo : 1f)
                * (Consultar(TipoDeInfluencia.Crater, punto) ? FactorDeCraterEnVehiculo : 1f);

        // Dano que recibe un soldado agachado dentro de un crater.
        public static float FactorDeDanoRecibido(Vector3 punto, bool agachado) =>
            agachado && cantidad > 0 && Consultar(TipoDeInfluencia.Crater, punto) ? DanoEnCrater : 1f;

        public static bool EnVegetacionAlta(Vector3 punto) =>
            Activa && (SP.Core.Vegetacion.DentroSinRegla(punto) || (cantidad > 0 && Consultar(TipoDeInfluencia.Vegetacion, punto)));

        // Por cuanto se multiplica la distancia a la que se ve a alguien parado en 'punto'.
        public static float FactorDeOcultacion(Vector3 punto, bool agachado, float segundosDesdeSuDisparo)
        {
            if (!Activa || segundosDesdeSuDisparo < SegundosDelatadoPorDisparar) return 1f;
            float f = EnVegetacionAlta(punto) ? (agachado ? DeteccionEnVegetacionAgachado : DeteccionEnVegetacionDePie) : 1f;
            if (agachado && cantidad > 0 && Consultar(TipoDeInfluencia.Crater, punto)) f *= DeteccionEnCrater;
            return f;
        }

        public static void CraterNuevo(Vector3 punto, float radio, float segundos)
        {
            if (Activa && DirectorDeEfectos.Actual != null) Agregar(TipoDeInfluencia.Crater, punto, radio, segundos);
        }

        // El crater mas cercano a 'desde' dentro de 'alcance'.
        public static bool CraterCercano(Vector3 desde, float alcance, out Vector3 centro)
        {
            centro = Vector3.zero;
            if (!Activa) return false;
            float mejor = alcance * alcance;
            bool hay = false;
            for (int i = 0; i < cantidad; i++)
            {
                if (zonas[i].Tipo != TipoDeInfluencia.Crater) continue;
                float d = (zonas[i].Centro - desde).sqrMagnitude;
                if (d > mejor) continue;
                mejor = d; centro = zonas[i].Centro; hay = true;
            }
            return hay;
        }

        // Un vidrio se rompe: estallido audible y pedazos en el piso.
        public static void VidrioRoto(Vector3 punto, Vector3 alPiso)
        {
            if (!Activa || DirectorDeEfectos.Actual == null) return;
            Agregar(TipoDeInfluencia.Ruido, punto, RadioDelEstallidoDeVidrio, 1f);
            Agregar(TipoDeInfluencia.Vidrio, alPiso, RadioDeLosPedazos, SegundosDePedazos);
        }

        // Alguien pisa vidrio roto sin agacharse: cruje, a lo sumo una vez por segundo.
        public static void PisarVidrio(Vector3 punto, bool agachado, float dt, ref float reloj)
        {
            reloj -= dt;
            if (agachado || reloj > 0f || cantidad == 0 || !Consultar(TipoDeInfluencia.Vidrio, punto)) return;
            reloj = 1f;
            Agregar(TipoDeInfluencia.Ruido, punto, RadioDelCrujido, 1f);
        }

        // Los arbustos altos y los crateres que ya estan puestos en la escena (los terrenos usan su propio mapa de vegetacion).
        public static int RegistrarVegetacionYCrateres(Transform[] objetos)
        {
            int n = 0;
            foreach (var t in objetos)
            {
                if (t == null || cantidad >= Maximo - 64) break;   // queda lugar para las zonas del combate
                string nombre = t.name;
                if (nombre.StartsWith("P_Env_Arbusto_Grande", System.StringComparison.Ordinal) || nombre.StartsWith("P_Env_Arbusto_Medio", System.StringComparison.Ordinal))
                    Agregar(TipoDeInfluencia.Vegetacion, t.position, nombre.Contains("Grande") ? 1.8f : 1.3f, 0f);
                else if (nombre.StartsWith("P_Env_Crater", System.StringComparison.Ordinal))
                    Agregar(TipoDeInfluencia.Crater, t.position, RadioMinimoDeCrater, 0f);
                else continue;
                n++;
            }
            return n;
        }

        // Precision y cadencia del que dispara (supresion, lavado de rotor). 1 = sin cambio.
        public static float FactorDeCombate(Vector3 punto) =>
            cantidad > 0 && Consultar(TipoDeInfluencia.Supresion, punto) ? FactorBajoSupresion : 1f;

        static bool EsPeligrosa(TipoDeInfluencia t) => t == TipoDeInfluencia.Fuego || t == TipoDeInfluencia.Peligro;

        // Dentro de fuego o de una zona de peligro: 'salida' apunta (en el plano) hacia afuera.
        public static bool HaciaAfuera(Vector3 punto, out Vector3 salida)
        {
            salida = Vector3.zero;
            if (!Activa) return false;
            for (int i = 0; i < cantidad; i++)
            {
                if (!EsPeligrosa(zonas[i].Tipo) || !Contiene(zonas[i], punto, zonas[i].Radio)) continue;
                var radial = punto - zonas[i].Centro;
                radial.y = 0f;
                salida = radial.sqrMagnitude > 0.0001f ? radial.normalized : Vector3.right;
                return true;
            }
            return false;
        }

        // Corrige el rumbo de la IA para que no pise fuego ni peligro: adentro sale derecho; por llegar, lo bordea.
        public static Vector3 Rodear(Vector3 punto, Vector3 rumbo)
        {
            if (!Activa || cantidad == 0) return rumbo;
            var plano = new Vector3(rumbo.x, 0f, rumbo.z);
            float largo = plano.magnitude;
            if (largo < 0.0001f) return rumbo;
            if (HaciaAfuera(punto, out var salida)) return salida * largo;
            var dir = plano / largo;
            for (int i = 0; i < cantidad; i++)
            {
                if (!EsPeligrosa(zonas[i].Tipo)) continue;
                float borde = zonas[i].Radio + MargenDeRodeo;
                var radial = punto - zonas[i].Centro;
                radial.y = 0f;
                if (Vector3.Dot(dir, radial) >= 0f || !Contiene(zonas[i], punto + dir * PasoDeAnticipo, borde)) continue;
                float d = radial.magnitude;
                radial /= Mathf.Max(d, 0.0001f);
                var tangente = new Vector3(radial.z, 0f, -radial.x);
                if (Vector3.Dot(tangente, dir) < 0f) tangente = -tangente;
                dir = d < borde ? (tangente + radial * 0.5f).normalized : tangente;
            }
            return dir * largo;
        }

        // El ruido mas nuevo (posterior a 'desdeId') que alcanza al que escucha.
        public static bool RuidoNuevo(Vector3 oyente, int desdeId, out Vector3 centro, out int id)
        {
            centro = Vector3.zero;
            id = desdeId;
            if (!Activa) return false;
            float oido = SP.Ambiente.Oido.Factor(oyente);
            for (int i = 0; i < cantidad; i++)
            {
                if (zonas[i].Tipo != TipoDeInfluencia.Ruido || zonas[i].Id <= id || !Contiene(zonas[i], oyente, zonas[i].Radio * oido)) continue;
                id = zonas[i].Id;
                centro = zonas[i].Centro;
            }
            return id != desdeId;
        }

        // Alguien cruza un charco de pie: hace ruido. 'reloj' es del que camina y limita a un aviso por segundo.
        public static void Chapotear(Vector3 punto, float dt, ref float reloj)
        {
            reloj -= dt;
            if (reloj > 0f || cantidad == 0 || !Consultar(TipoDeInfluencia.Charco, punto)) return;
            reloj = 1f;
            Agregar(TipoDeInfluencia.Ruido, punto, RadioDeChapoteo, 1f);
        }

        // Enciende el aceite que toque el circulo.
        public static void Encender(Vector3 punto, float radio)
        {
            if (!Activa) return;
            for (int i = 0; i < cantidad; i++)
                if (zonas[i].Tipo == TipoDeInfluencia.Aceite && Contiene(zonas[i], punto, zonas[i].Radio + radio)) Prender(i);
        }

        // Una explosion del juego: prende aceite y, en escenas con efectos, levanta polvo que tapa la vista y hace ruido.
        public static void Explosion(Vector3 punto, float radio)
        {
            if (!Activa) return;
            Encender(punto, radio);
            if (DirectorDeEfectos.Actual == null) return;
            Agregar(TipoDeInfluencia.Humo, punto, Mathf.Min(radio * 0.5f, RadioMaximoDePolvo), SegundosDePolvo);
            Agregar(TipoDeInfluencia.Ruido, punto, RadioDeExplosionAudible, 1f);
        }

        // true si el segmento desde-hasta pasa por alguna zona de ese tipo (vision a traves del humo).
        public static bool Cruza(TipoDeInfluencia tipo, Vector3 desde, Vector3 hasta)
        {
            if (!Activa) return false;
            Vector3 d = hasta - desde;
            float largo2 = d.sqrMagnitude;
            for (int i = 0; i < cantidad; i++)
            {
                if (zonas[i].Tipo != tipo) continue;
                float t = largo2 > 0f ? Mathf.Clamp01(Vector3.Dot(zonas[i].Centro - desde, d) / largo2) : 0f;
                if ((desde + d * t - zonas[i].Centro).sqrMagnitude <= zonas[i].Radio * zonas[i].Radio) return true;
            }
            return false;
        }

        public static void Tick(float dt)
        {
            if (Activa && cantidad > 0)
            {
                PropagarAlAceite();
                Quemar(dt);
            }
            for (int i = cantidad - 1; i >= 0; i--)
            {
                if (zonas[i].Permanente) continue;
                zonas[i].Resta -= dt;
                if (zonas[i].Resta <= 0f) zonas[i] = zonas[--cantidad];
            }
        }

        public static void Limpiar()
        {
            cantidad = 0;
            relojDeFuego = 0f;
            factorDeVision = factorDeOido = 1f;
        }

        static bool Contiene(in Zona z, Vector3 punto, float radio)
        {
            float dx = punto.x - z.Centro.x, dz = punto.z - z.Centro.z;
            return dx * dx + dz * dz <= radio * radio && Mathf.Abs(punto.y - z.Centro.y) <= Mathf.Max(z.Radio, AlturaMinimaDeZona);
        }

        static void Prender(int i)
        {
            zonas[i].Tipo = TipoDeInfluencia.Fuego;
            zonas[i].Resta = SegundosDeAceiteEncendido;
            zonas[i].Permanente = false;
        }

        static void PropagarAlAceite()
        {
            for (int i = 0; i < cantidad; i++)
            {
                if (zonas[i].Tipo != TipoDeInfluencia.Aceite) continue;
                for (int j = 0; j < cantidad; j++)
                    if (zonas[j].Tipo == TipoDeInfluencia.Fuego && Contiene(zonas[j], zonas[i].Centro, zonas[i].Radio + zonas[j].Radio))
                    {
                        Prender(i);
                        break;
                    }
            }
        }

        // El fuego dana a cualquiera que este dentro (de cualquier bando), sin coeficientes: DanoDeFuegoPorSegundo exactos.
        static void Quemar(float dt)
        {
            if (!Hay(TipoDeInfluencia.Fuego)) { relojDeFuego = 0f; return; }
            relojDeFuego += dt;
            while (relojDeFuego >= PulsoDeFuego)
            {
                relojDeFuego -= PulsoDeFuego;
                // Se junta primero: morir puede dar de baja soldados mientras se recorre el registro.
                quemados.Clear();
                var todos = ActorRegistry.All;
                for (int i = 0; i < todos.Count; i++)
                {
                    var s = todos[i];
                    if (s != null && s.gameObject.activeInHierarchy && Consultar(TipoDeInfluencia.Fuego, s.transform.position)) quemados.Add(s);
                }
                int dano = Mathf.RoundToInt(DanoDeFuegoPorSegundo * PulsoDeFuego);
                for (int i = 0; i < quemados.Count; i++) quemados[i].Health.AplicarDanoDeGuion(dano);
                quemados.Clear();
            }
        }

        static bool ActivaDeFabrica() => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-sininfluencia") < 0;

        static int Indice(int id)
        {
            for (int i = 0; i < cantidad; i++)
                if (zonas[i].Id == id) return i;
            return -1;
        }

        static int LaQueAntesVence()
        {
            int mejor = 0;
            float menor = float.MaxValue;
            for (int i = 0; i < cantidad; i++)
                if (!zonas[i].Permanente && zonas[i].Resta < menor) { menor = zonas[i].Resta; mejor = i; }
            return mejor;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar()
        {
            Limpiar();
            proximoId = 0;
            quemados.Clear();
            Activa = ActivaDeFabrica();
        }
    }
}
