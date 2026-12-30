using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using SP.Combat;
using SP.Enemigos;

namespace SP.Zombis
{
    // Infectado comun ("Salado"), liviano: sin Soldier, sin cobertura ni tactica. Persigue al superviviente vivo mas cercano por el NavMesh y
    // lo golpea con un aviso previo. La logica (Paso) la corre solo quien tiene la autoridad; la animacion (Update) es de cada maquina.
    public partial class Infectado : MonoBehaviour
    {
        public const int PrimerId = 1000000;   // fuera del rango de Soldier.Id
        public const int VidaMaxima = 60, Dano = 8;
        public const float Velocidad = 3.6f, Alcance = 1.4f, AvisoDeGolpe = 0.4f, Enfriamiento = 1.2f, Separacion = 0.7f;
        const float CadaCuantoRecalcula = 0.4f;

        // Los activos (vivos o cayendo): para la separacion y para que las pruebas no hagan busquedas de escena.
        public static readonly List<Infectado> Vivos = new List<Infectado>();

        public Health Salud { get; private set; }
        public virtual int VidaInicial => VidaMaxima;
        public virtual float Rapidez => Velocidad;
        public virtual float AlturaDeBlanco => 1.15f;               // adonde apuntan los bots, sobre los pies
        public virtual bool Ignorable => Velado > 0f;                 // los bots lo esquivan (no le disparan)
        public virtual int Mitigar(int dano, Vector3 desde) => Resguardo > 0f ? Mathf.Max(1, dano / 2) : dano;  // blindajes
        // Auras del bestiario (segundos que quedan; las descuenta CampoDePeligros): apuro, resguardo y vela.
        [System.NonSerialized] public float Aceleron, Resguardo, Velado;
        // Dormido: espera en el lugar hasta ver a alguien cerca, oir un ruido o recibir un tiro. El prototipo nace despierto.
        public bool Alerta = true;
        public float DistanciaDeDespertar = 12f;
        public float Fuerza = 1f, Prisa = 1f;   // equilibrio del capitulo
        public int Id { get => Anfitrion != null ? Anfitrion.Id : id; private set => id = value; }
        int id;
        public int Numero => id - PrimerId;   // el mismo en todas las maquinas
        public float Muerto { get; private set; }   // segundos desde que murio
        public void Renumerar(int indice) => Id = PrimerId + indice;   // al reusar uno retirado

        protected float Reloj => reloj;
        protected NavMeshPath camino;
        readonly Vector3[] esquinas = new Vector3[16];
        int cuantas, siguiente;
        float proximoCalculo, aviso, espera, reloj;
        protected CuerpoBipedo cuerpo;
        protected Transform modelo;

        public static Infectado Crear(Transform padre, int indice) => Crear<Infectado>(padre, indice, "Salado_" + indice);

        public static T Crear<T>(Transform padre, int indice, string nombre) where T : Infectado
        {
            var go = new GameObject(nombre);
            go.transform.SetParent(padre, false);
            var col = go.AddComponent<CapsuleCollider>();
            col.center = new Vector3(0f, 0.9f, 0f); col.height = 1.8f; col.radius = 0.3f;
            if (!ComoSoldados) go.AddComponent<Health>();
            var i = go.AddComponent<T>();
            i.Salud = go.GetComponent<Health>();
            i.Id = PrimerId + indice;
            i.camino = new NavMeshPath();
            i.ArmarModelo(indice);
            if (ComoSoldados) i.Encarnar(nombre);
            go.SetActive(false);
            return i;
        }

        // Silueta propia: encorvado, piel palida y costra de cristales de sal en la espalda.
        protected virtual void ArmarModelo(int indice)
        {
            modelo = KitDeEnemigo.Nodo(transform, "Modelo", Vector3.zero);
            var piel = KitDeEnemigo.Material("salado_piel", new Color(0.55f, 0.60f, 0.52f), 0.2f);
            var ropa = KitDeEnemigo.Material("salado_ropa", indice % 3 == 0 ? new Color(0.24f, 0.20f, 0.19f) : new Color(0.20f, 0.23f, 0.27f), 0.1f);
            cuerpo = ArmarCuerpo(modelo, ropa, piel, 0.36f);
            modelo.localScale = Vector3.one * (0.94f + (indice % 5) * 0.03f);
        }

        // El cuerpo de todo infectado: encorvado y con la costra de sal. Lo comparten Sal Negra y las olas con tu escuadra.
        public static CuerpoBipedo ArmarCuerpo(Transform modelo, Material ropa, Material piel, float ancho, float panza = 0f)
        {
            var sal = KitDeEnemigo.Material("salado_sal", new Color(0.92f, 0.90f, 0.86f), 0.75f);
            var cuerpo = new CuerpoBipedo(modelo, ropa, KitDeEnemigo.Caucho, piel, piel, 0.13f);
            SiluetaZombi.Redondear(cuerpo);
            SiluetaZombi.Persona(cuerpo, ancho, ropa, piel, panza);
            var cristal = MallaProcedural.TroncoDeCono(0.07f, 0.005f, 0.24f, 5);
            KitDeEnemigo.Pieza(cuerpo.Torso, "Costra1", cristal, sal, new Vector3(0.1f, 0.5f, -0.14f), new Vector3(-60f, 0f, -20f));
            KitDeEnemigo.Pieza(cuerpo.Torso, "Costra2", cristal, sal, new Vector3(-0.09f, 0.36f, -0.14f), new Vector3(-80f, 0f, 25f));
            cuerpo.Torso.localRotation = Quaternion.Euler(18f, 0f, 0f);
            return cuerpo;
        }

        public virtual void Aparecer(Vector3 posicion)
        {
            transform.SetPositionAndRotation(posicion, Quaternion.identity);
            Anclar(false);   // el que vuelve de la reserva no trae el corrimiento de su vida anterior
            gameObject.SetActive(true);
            modelo.localRotation = Quaternion.identity; modelo.localPosition = Vector3.zero;
            if (Salud == null) Salud = GetComponent<Health>();
            Salud.Initialize(Id, VidaInicial);
            Alerta = true;
            Solido(true); Alistar(true);
            Muerto = 0f; cuantas = 0; aviso = 0f; espera = 0f;
            Aceleron = Resguardo = Velado = 0f;
            proximoCalculo = (Id % 8) * CadaCuantoRecalcula / 8f;   // escalonado: no todos piden camino en el mismo cuadro
            if (!Vivos.Contains(this)) Vivos.Add(this);
        }

        // Un caido que vuelve a pararse (antes de que lo retiren).
        public virtual void Levantar(int vida)
        {
            Salud.Initialize(Id, vida);
            Muerto = 0f; aviso = 0f; espera = 1f; Alerta = true;
            Solido(true);
            modelo.localRotation = Quaternion.identity; modelo.localPosition = Vector3.zero;
        }

        // Empujon de un superviviente: lo corre hacia atras y le corta el zarpazo.
        public virtual void Empujar(Vector3 desde)
        {
            Vector3 d = transform.position - desde; d.y = 0f;
            Vector3 nueva = transform.position + d.normalized * 1.3f;
            if (NavMesh.SamplePosition(nueva, out var h, 0.8f, NavMesh.AllAreas)) transform.position = h.position;
            aviso = 0f; espera = Mathf.Max(espera, 1.4f); Alerta = true;
        }

        // Lo propio de cada especial que hay que ver en los clientes (un byte).
        public virtual byte DatoDeRed => 0;

        // Cliente en red: copia del estado del anfitrion (la posicion la pone quien llama).
        public virtual void Replicar(int vida, bool alerta, float muerto, byte dato, IReadOnlyList<SupervivienteZombi> equipo)
        {
            Salud.Replicar(vida); Alerta = alerta; Muerto = muerto;
            Solido(Salud.IsAlive);
        }

        public virtual void Retirar()
        {
            Vivos.Remove(this);
            Alistar(false);
            gameObject.SetActive(false);
        }

        public virtual void Paso(float dt, IReadOnlyList<SupervivienteZombi> objetivos)
        {
            if (!Salud.IsAlive)
            {
                if (Muerto == 0f) Solido(false);
                Muerto += dt;
                return;
            }
            espera -= dt;
            var objetivo = Cercano(objetivos);
            if (objetivo == null) { aviso = 0f; return; }
            if (!Alerta)
            {
                if (Salud.Current >= VidaInicial && (objetivo.transform.position - transform.position).sqrMagnitude > DistanciaDeDespertar * DistanciaDeDespertar) return;
                Alerta = true;
            }

            Vector3 pos = transform.position;
            Vector3 hacia = objetivo.transform.position - pos; hacia.y = 0f;
            float distancia = hacia.magnitude;
            Vector3 avance = Vector3.zero;

            if (distancia <= Alcance)
            {
                if (espera <= 0f)
                {
                    aviso += dt;
                    if (aviso >= AvisoDeGolpe * SP.Adaptativa.Adaptacion.Ayuda)
                    {
                        objetivo.Salud.TakeDamage(Mathf.RoundToInt(Dano * Fuerza * SP.Adaptativa.Adaptacion.Dano), Id);
                        aviso = 0f; espera = Enfriamiento / SP.Adaptativa.Adaptacion.Agresividad;
                    }
                }
            }
            else
            {
                aviso = 0f;
                avance = Rumbo(objetivo.transform.position, dt);
            }

            Mover(avance, hacia, distancia, dt);
        }

        // Direccion (plana) hacia la meta por el NavMesh.
        protected Vector3 Rumbo(Vector3 destino, float dt)
        {
            Vector3 pos = transform.position;
            proximoCalculo -= dt;
            if (proximoCalculo <= 0f) Recalcular(destino);
            Vector3 meta = destino;
            while (siguiente < cuantas)
            {
                Vector3 d = esquinas[siguiente] - pos; d.y = 0f;
                if (d.sqrMagnitude > 0.09f) { meta = esquinas[siguiente]; break; }
                siguiente++;
            }
            var avance = meta - pos; avance.y = 0f;
            return avance.normalized;
        }

        protected void Mover(Vector3 avance, Vector3 hacia, float distancia, float dt)
        {
            Vector3 pos = transform.position;
            Vector3 empuje = Vector3.zero;
            for (int i = 0; i < Vivos.Count; i++)
            {
                var otro = Vivos[i];
                if (otro == this || otro.Muerto > 0f) continue;
                Vector3 d = pos - otro.transform.position; d.y = 0f;
                float m2 = d.sqrMagnitude;
                if (m2 >= Separacion * Separacion || m2 < 0.0001f) continue;
                float m = Mathf.Sqrt(m2);
                empuje += d / m * (Separacion - m) / Separacion;
            }

            Vector3 paso = Vector3.ClampMagnitude(avance + empuje, 1f) * (Rapidez * Prisa * (Aceleron > 0f && !(this is SP.Bestiario.InfectadoDeBestiario) ? 1.4f : 1f) * dt);
            if (paso.sqrMagnitude > 0f)
            {
                Vector3 nueva = pos + paso;
                if (NavMesh.SamplePosition(nueva, out var h, 0.6f, NavMesh.AllAreas)) nueva = h.position;
                transform.position = nueva;
            }
            if (distancia > 0.05f) transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(avance.sqrMagnitude > 0f ? avance : hacia), 540f * dt);
        }

        void Recalcular(Vector3 meta)
        {
            proximoCalculo = CadaCuantoRecalcula;
            cuantas = 0; siguiente = 1;
            // El pivote del superviviente esta a la altura del pecho: se busca el piso debajo de cada punta.
            if (!NavMesh.SamplePosition(transform.position, out var a, 2f, NavMesh.AllAreas)) return;
            if (!NavMesh.SamplePosition(meta, out var b, 2f, NavMesh.AllAreas)) return;
            if (NavMesh.CalculatePath(a.position, b.position, NavMesh.AllAreas, camino)) cuantas = camino.GetCornersNonAlloc(esquinas);
        }

        protected SupervivienteZombi Cercano(IReadOnlyList<SupervivienteZombi> objetivos)
        {
            SupervivienteZombi mejor = null;
            float mejorD = float.MaxValue;
            for (int i = 0; i < objetivos.Count; i++)
            {
                var o = objetivos[i];
                if (o == null || o.Salud == null || !o.Salud.IsAlive) continue;
                if (SP.Vida.Plaga.EstadosDeVictima.Tiene(o, SP.Vida.Plaga.EstadoV.Marcado)) return o;   // [vida-zombis] la horda va por el marcado
                float d = (o.transform.position - transform.position).sqrMagnitude;
                if (d < mejorD) { mejorD = d; mejor = o; }
            }
            return mejor;
        }

        // Presentacion: piernas procedurales, brazos al frente, zarpazo y caida.
        protected virtual void Update()
        {
            if (cuerpo == null) return;
            float dt = Time.deltaTime;
            reloj += dt;
            if (!Salud.IsAlive)
            {
                float k = Mathf.Clamp01(Muerto / 0.5f);
                modelo.localRotation = Quaternion.Euler(-85f * k, 0f, 0f);
                modelo.localPosition = new Vector3(0f, 0.15f * k, 0f);
                return;
            }
            cuerpo.Caminar(transform.position, 0.15f, reloj, dt);
            float golpe = Mathf.Clamp01(aviso / AvisoDeGolpe);
            for (int i = 0; i < 2; i++)
                cuerpo.Brazos[i].Pose((Alerta ? -70f : 0f) - 70f * golpe + Mathf.Sin(reloj * (Alerta ? 5f : 1.3f) + i * 3f + Id) * 10f, -15f);
        }

        void OnDestroy() => Vivos.Remove(this);
    }
}
