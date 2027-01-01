using SP.Mensajeria;
using System.Collections.Generic;
using SP.Enemigos;
using SP.Zombis;
using UnityEngine;
using UnityEngine.AI;

namespace SP.Vida.Plaga
{
    // Un zombi de la plaga en la partida: un Infectado cuyo cuerpo y ataque salen de su ficha. La logica (Paso) la corre la autoridad.
    public sealed class ZombiVida : Infectado, IConductaVida, IMedible
    {
        static FichaZombi porArmar;

        public FichaZombi Ficha { get; private set; }
        public CuerpoPlaga Cuerpo { get; private set; }
        public AtaqueZombi Ataque { get; private set; }
        public IReadOnlyList<SupervivienteZombi> Objetivos { get; private set; } = new SupervivienteZombi[0];
        public string Estado { get; private set; } = Vida.Clips.Quieto;
        public int Ataques { get; private set; }
        public float Metros { get; private set; }
        public int Fase { get; private set; }          // 0 libre, 1 aviso, 2 golpe
        public float Recarga;
        public bool Invisible;                          // lo pone el ataque: los bots no le apuntan
        public float Aturdido;
        public Vector3 Destino;                         // destino forzado (pruebas): si es != 0 camina hasta ahi y no ataca
        public bool Corriendo;
        public bool SinAtaque;                          // pruebas
        public SupervivienteZombi Carnada;              // pruebas: a quien apunta, aunque haya otros mas cerca
        public float AlturaExtra;                       // saltos y cavados: corre el modelo

        float reloj, tFase, tClip, dano, sinMezcla, metrosDeClip;
        int vidaVista;
        Vector3 posPrevia, blancoFijo;
        string clip = Vida.Clips.Quieto;
        bool murio;

        public float Aguante = 1f;                      // en partida: aguantan mas que en el banco
        public override int VidaInicial => Mathf.RoundToInt(Ficha.Vida * Aguante);
        public float Apuro = 1f;
        public override float Rapidez => Ficha.Velocidad * Apuro * (Ataque != null ? Ataque.FactorDeVelocidad : 1f);
        public override float AlturaDeBlanco => GetComponent<CapsuleCollider>().center.y;
        public override bool Ignorable => base.Ignorable || Invisible;
        public override int Mitigar(int d, Vector3 desde) => base.Mitigar(Ataque.Mitigar(d, desde), desde);
        // En el cliente el ataque no avanza: se devuelve el dato que llego.
        int datoReplicado = -1;
        public override byte DatoDeRed => datoReplicado >= 0 ? (byte)datoReplicado : (byte)(Fase | (Ataque.Dato << 2));

        public static ZombiVida Crear(Transform padre, FichaZombi ficha, int indice)
        {
            porArmar = ficha;
            var z = Infectado.Crear<ZombiVida>(padre, 3000 + indice, "Plaga_" + ficha.Id + "_" + indice);
            porArmar = null;
            return z;
        }

        protected override void ArmarModelo(int indice)
        {
            Ficha = porArmar;
            modelo = KitDeEnemigo.Nodo(transform, "Modelo", Vector3.zero);
            Cuerpo = (CuerpoPlaga)FabricaZombi.Actual.Armar(Ficha, modelo);
            Ataque = Familias.Todas[Ficha.Familia].CrearAtaque(Ficha);
            Ataque.Yo = this;
            Cuerpo.Aviso = Ataque.Aviso;
            var c = GetComponent<CapsuleCollider>();
            float alto = Ficha.Esqueleto == Esqueleto.Cadena ? Mathf.Max(0.6f, Cuerpo.Alto * 0.5f) : Cuerpo.Alto;
            c.radius = Mathf.Min(Cuerpo.Radio, alto * 0.5f); c.height = Mathf.Max(alto, c.radius * 2f); c.center = new Vector3(0f, c.height * 0.5f, 0f);
        }

        public override void Aparecer(Vector3 posicion)
        {
            base.Aparecer(posicion);
            datoReplicado = -1;
            Fase = 0; tFase = tClip = dano = reloj = 0f; Recarga = 1f; Ataques = 0; Metros = metrosDeClip = 0f; Invisible = false; Aturdido = 0f; AlturaExtra = 0f;
            Destino = Vector3.zero; Corriendo = false; murio = false; vidaVista = Salud.Current; posPrevia = posicion; clip = Estado = Vida.Clips.Quieto;
            modelo.gameObject.SetActive(true);
            Ataque.Reiniciar();
            Cuerpo.Posar(clip, 0f, 0f);
        }

        public override void Levantar(int vida) { base.Levantar(vida); Fase = 0; murio = false; vidaVista = vida; }

        public override void Empujar(Vector3 desde)
        {
            base.Empujar(desde);
            Fase = 0; Recarga = Mathf.Max(Recarga, 1f);
        }

        public void Estimular(Estimulo que, Vector3 origen, float intensidad)
        {
            Alerta = true;
            if (que == Estimulo.Dano) dano = CuerpoPlaga.SegundosDeDano;
        }

        public void Paso(float dt) => Paso(dt, Objetivos);

        public override void Paso(float dt, IReadOnlyList<SupervivienteZombi> objetivos)
        {
            Objetivos = objetivos;
            if (Salud.Current < vidaVista)
            {
                int d = vidaVista - Salud.Current;
                Alerta = true; dano = CuerpoPlaga.SegundosDeDano;
                if (Salud.IsAlive) Ataque.AlHerido(d);
            }
            vidaVista = Salud.Current;
            if (!Salud.IsAlive)
            {
                if (!murio) { murio = true; Fase = 0; Invisible = false; GetComponent<Collider>().enabled = false; Ataque.AlMorir(); }
                Muerto_(dt, objetivos);
                return;
            }
            Recarga -= dt; dano -= dt;
            Ataque.Paso(dt);
            if (Aturdido > 0f) { Aturdido -= dt; Fase = 0; return; }
            var blanco = Carnada != null && Carnada.Salud.IsAlive ? Carnada : Cercano(objetivos);
            if (Destino != Vector3.zero) { Caminar(Destino, dt); return; }
            if (blanco == null) { Fase = 0; return; }
            if (!Alerta)
            {
                if ((blanco.transform.position - transform.position).sqrMagnitude > DistanciaDeDespertar * DistanciaDeDespertar) return;
                Alerta = true;
            }
            Vector3 hacia = blanco.transform.position - transform.position; hacia.y = 0f;
            float distancia = hacia.magnitude;
            if (Fase == 1)
            {
                tFase += dt;
                if (Ataque.SigueApuntando) blancoFijo = blanco.transform.position;
                Mirar(blancoFijo - transform.position, dt);
                if (tFase >= Ataque.Aviso) { Fase = 2; Ataques++; Ataque.Iniciar(blancoFijo); Sonar("revienta", 0.5f); }
                return;
            }
            if (Fase == 2)
            {
                tFase += dt;
                if (Ataque.Mover(dt, blanco)) return;
                if (tFase >= Ataque.Aviso + CuerpoPlaga.SegundosDeGolpe + CuerpoPlaga.SegundosDeRecuperacion) { Fase = 0; Recarga = Ataque.Enfriamiento; }
                return;
            }
            if (Ataque.Mover(dt, blanco)) return;
            bool linea = Vision.Libre(transform.position + Vector3.up, blanco.transform.position);
            if (!SinAtaque && Ataque.Disparador == Disparador.Cercania && Recarga <= 0f && Ataque.Puede(distancia, linea))
            {
                Fase = 1; tFase = 0f; blancoFijo = blanco.transform.position;
                Ataque.AlAvisar(blancoFijo);
                Sonar("zumbido", 0.6f);
                return;
            }
            // Sin verlo no alcanza con estar cerca: sigue caminando (si no, se quedaba trabado detras de una pared).
            if (distancia > Mathf.Max(0.9f, Ataque.Distancia) || (Ataque.NecesitaLinea && !linea && distancia > 0.9f)) Caminar(blanco.transform.position, dt);
            else Mirar(hacia, dt);
        }

        // Muerto: el cuerpo cae; lo que el ataque dejo (charcos, huevos) lo mueve CampoDeEfectos.
        void Muerto_(float dt, IReadOnlyList<SupervivienteZombi> objetivos) => base.Paso(dt, objetivos);

        public void Caminar(Vector3 meta, float dt)
        {
            var avance = Rumbo(meta, dt);
            var d = meta - transform.position; d.y = 0f;
            if (avance == Vector3.zero) avance = d.normalized;
            Mover(avance * (Corriendo ? 1f : Destino != Vector3.zero ? 0.7f : 0.82f), d, d.magnitude, dt);   // de caceria va mas rapido que de paseo
        }

        public void Mirar(Vector3 hacia, float dt)
        {
            hacia.y = 0f;
            if (hacia.sqrMagnitude > 0.01f) transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(hacia), 360f * dt);
        }

        void Sonar(string id, float volumen)
        {
            if (Application.isPlaying) Suena.DelMotor(SonidosZombi.Clip(id), transform.position, volumen * SonidosZombi.Volumen);
        }

        // En un cliente de red: se copia la vida y la fase; el cuerpo se anima igual.
        public override void Replicar(int vida, bool alerta, float muerto, byte dato, IReadOnlyList<SupervivienteZombi> equipo)
        {
            base.Replicar(vida, alerta, muerto, dato, equipo);
            datoReplicado = dato;
            int fase = dato & 3;
            if (fase == 1 && Fase != 1) { tFase = 0f; Sonar("zumbido", 0.6f); }
            Fase = fase;
        }

        protected override void Update()
        {
            if (Cuerpo == null) return;
            Animar(Time.deltaTime);
        }

        // Presentacion: elige el clip segun lo que pasa y mezcla 0,15 s al cambiar.
        public void Animar(float dt)
        {
            reloj += dt;
            var d = transform.position - posPrevia; d.y = 0f; posPrevia = transform.position;
            float avance = Mathf.Min(d.magnitude, 1f);
            Metros += avance;
            bool anda = dt > 0f && avance / dt > 0.25f;
            string nuevo = !Salud.IsAlive ? Vida.Clips.Morir : Fase > 0 ? Vida.Clips.Atacar : dano > 0f ? Vida.Clips.Dano :
                anda ? (avance / dt > Ficha.Velocidad * 0.85f ? Vida.Clips.Correr : Vida.Clips.Caminar) : !Alerta ? Ficha.ClipPropio : Vida.Clips.Quieto;
            if (nuevo != clip) { clip = Estado = nuevo; tClip = 0f; sinMezcla = 0.15f; }
            tClip += dt; metrosDeClip += avance;
            if (Fase == 1 && Salud.IsAlive && !Sesion_) tClip = tFase;
            float t = clip == Vida.Clips.Quieto || clip == Ficha.ClipPropio ? reloj : tClip;
            float peso = 1f;
            if (sinMezcla > 0f) { peso = Mathf.Clamp01(dt / sinMezcla); sinMezcla -= dt; }
            Cuerpo.Mezclar(clip, t, metrosDeClip, peso);
            // El NavMesh queda unos centimetros sobre el piso: el modelo baja hasta apoyar.
            proximoPiso -= dt;
            if (proximoPiso <= 0f) { proximoPiso = 0.2f; desnivel = Desnivel(); }
            modelo.localPosition = new Vector3(0f, -desnivel, 0f);
            // Al mezclar dos poses un pie puede quedar bajo el piso: se levanta el cuerpo lo que falte.
            if (Salud.IsAlive)
            {
                float piso = transform.position.y - desnivel, falta = 0f;
                var apoyos = Cuerpo.Apoyos;
                var cadena = Cuerpo as CuerpoPlagaCadena;
                for (int i = 0; i < apoyos.Count; i++) falta = Mathf.Max(falta, piso - (apoyos[i].position.y - (cadena != null ? cadena.RadioDe(i) : Cuerpo.AltoDePie)));
                if (falta > 0.01f) Cuerpo.Raiz.localPosition += Vector3.up * falta;
            }
            if (AlturaExtra != 0f) Cuerpo.Raiz.localPosition += Vector3.up * AlturaExtra;
        }

        float proximoPiso, desnivel;
        static readonly RaycastHit[] bajo = new RaycastHit[8];

        float Desnivel()
        {
            int n = Physics.RaycastNonAlloc(transform.position + Vector3.up * 0.5f, Vector3.down, bajo, 1f, ~0, QueryTriggerInteraction.Ignore);
            float mejor = float.MaxValue;
            for (int i = 0; i < n; i++)
            {
                var c = bajo[i].collider;
                if (c is CharacterController || c.TryGetComponent<Infectado>(out _)) continue;
                mejor = Mathf.Min(mejor, bajo[i].distance);
            }
            return mejor == float.MaxValue ? 0f : Mathf.Clamp(mejor - 0.5f, -0.1f, 0.15f);
        }

        static bool Sesion_ => SP.Red.Sesion.EnRed && !SP.Red.Sesion.TengoAutoridad;

        public void Medir(IDictionary<string, float> salida)
        {
            salida["metros"] = Metros; salida["ataques"] = Ataques;
            EstadosDeVictima.DanoPorAutor.TryGetValue(Id, out var d); salida["dano"] = d;
            EstadosDeVictima.EstadosPorAutor.TryGetValue(Id, out var e); salida["estados"] = e;
        }
    }
}
