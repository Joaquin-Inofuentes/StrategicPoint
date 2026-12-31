using System.Collections.Generic;
using SP.Zombis;
using UnityEngine;
using UnityEngine.AI;

namespace SP.Bestiario
{
    // Un tipo del bestiario en la partida: un Infectado cuyo cuerpo, movimiento, ataque, defensa, habilidad y muerte salen de su ficha.
    public sealed partial class InfectadoDeBestiario : Infectado
    {
        struct Base { public int Vida; public float Velocidad, Fuerza; public Base(int v, float s, float f) { Vida = v; Velocidad = s; Fuerza = f; } }
        static readonly Base[] Bases =   // por silueta
        {
            new Base(90, 3.3f, 1f), new Base(320, 2.3f, 1.3f), new Base(110, 3.4f, 1f), new Base(80, 2.4f, 0.9f), new Base(70, 4.2f, 0.9f), new Base(120, 3.1f, 1f), new Base(130, 2.9f, 1f),
            new Base(150, 3.6f, 1.1f), new Base(90, 2.5f, 1f), new Base(60, 3.8f, 0.8f), new Base(200, 2.6f, 1f), new Base(220, 2.2f, 1.1f), new Base(130, 2.7f, 1f), new Base(240, 3.6f, 1.2f)
        };

        public static int VidaDeFamilia(Silueta s) => Bases[(int)s].Vida;
        public static float VelocidadDeFamilia(Silueta s) => Bases[(int)s].Velocidad;

        public struct DatosDeAtaque
        {
            public float Alcance, Minimo, Aviso, Enfriamiento; public int Dano;
            public DatosDeAtaque(float a, float m, float av, float e, int d) { Alcance = a; Minimo = m; Aviso = av; Enfriamiento = e; Dano = d; }
        }

        public static readonly DatosDeAtaque[] Ataques =   // en el orden del enum
        {
            new DatosDeAtaque(1.5f, 0f, 0.8f, 1.2f, 8),  new DatosDeAtaque(2.6f, 0f, 1.0f, 3f, 20),  new DatosDeAtaque(13f, 2f, 0.8f, 2.4f, 10), new DatosDeAtaque(2.2f, 0f, 1.0f, 9f, 30),
            new DatosDeAtaque(14f, 3f, 1.1f, 8f, 6),     new DatosDeAtaque(16f, 3f, 1.4f, 4f, 16),    new DatosDeAtaque(17f, 4f, 0.9f, 4.5f, 18), new DatosDeAtaque(6.5f, 0f, 0.8f, 5f, 4),
            new DatosDeAtaque(6.5f, 0f, 0.9f, 4f, 9),    new DatosDeAtaque(1.7f, 0f, 0.8f, 3f, 3),    new DatosDeAtaque(1.8f, 0f, 0.8f, 2.2f, 7),  new DatosDeAtaque(1.5f, 0f, 0.8f, 1.6f, 4)
        };

        // Para que la respuesta declarada se pueda cumplir: la embestida fija el rumbo a mitad del aviso y el salto en el ultimo cuarto
        // (moverse despues los esquiva) y el que esta clavado al piso gira despacio (se lo puede rodear).
        const float AvisoDeSalto = 0.6f, AvisoDeEmbestida = 1f; const float ApuntaEmbestida = 0.5f, ApuntaSalto = 0.75f, GiroDeFijo = 40f, GritoDeFijo = 8.25f;
        float Giro(float grados) => Ficha.Locomocion == Locomocion.Fijo ? GiroDeFijo : grados;

        public const float KitDeAviso = SP.Enemigos.KitDeEnemigo.AvisoMinimo;   // nada pega sin avisar al menos esto

        static FichaDeEnemigo porArmar;

        public float Mordida = 1f;   // cuanto pega respecto de lo normal (la supervivencia lo baja)
        public FichaDeEnemigo Ficha { get; private set; }
        public CuerpoDeBestiario Forma { get; private set; }
        public bool PorVolver => !Salud.IsAlive && Ficha.Muerte == Muerte.Renace && !renacio;
        public bool BajoTierra { get; private set; }
        public bool Oculto { get; private set; }
        public float Aturdido { get; private set; }
        public float Escudo { get; private set; }
        public float Amague { get; private set; }   // segundos del aviso de ataque en curso
        public bool Preparando => Amague > 0f || fase == 1 || avisoHabilidad > 0f;   // esta avisando algo
        public int Golpes { get; private set; }     // ataques ejecutados
        public int Usos { get; private set; }       // veces que actuo la habilidad
        public SupervivienteZombi Presa { get; private set; }

        float curando, espera, recargaHabilidad, avisoHabilidad, sinDano, carrera, rumboZigzag, especial, recargaEspecial, tope, ventana, espinas, mordida, escalaBase = 1f, proximaVoz;
        int rafaga, vidaVista, vidaAlAgarrar, zafadasDeLaPresa, esquivas, fase;   // fase de la locomocion especial: 0 libre, 1 aviso, 2 en curso
        bool renacio, murio;
        Vector3 direccion, salida, llegada, impulso, origenDeEspinas;
        LineRenderer linea;
        readonly HashSet<int> levantados = new HashSet<int>();

        DatosDeAtaque Datos { get { var a = Ataques[(int)Ficha.Ataque]; a.Dano = Ficha.Dano; return a; } }   // el dano es de la ficha; alcance y aviso, del ataque
        float Alcanza => Ficha.Locomocion == Locomocion.Fijo && Ficha.Ataque == Ataque.Grito ? GritoDeFijo   // llega a 8 m; a los 9 que pide la ficha, no
            : Datos.Alcance * (Ficha.Locomocion == Locomocion.Fijo && Datos.Alcance < 10f && Datos.Alcance > 3f ? 2f : 1f);
        Base De => Bases[(int)Ficha.Silueta];

        public int DanoDeAtaque => Datos.Dano;
        public override int VidaInicial => Ficha.Vida;
        // El centro de la capsula: a los rastreros y enanos el 1,15 fijo les pasaba por arriba.
        public override float AlturaDeBlanco => GetComponent<CapsuleCollider>().center.y;
        public override bool Ignorable => base.Ignorable || Oculto || BajoTierra;
        public float Furor => Ficha.Habilidad == Habilidad.Furia && Salud.Current * 2 < Salud.MaxHealth ? 1.7f : 1f;

        public override float Rapidez
        {
            get
            {
                float v = Ficha.Velocidad;
                switch (Ficha.Locomocion)
                {
                    case Locomocion.Corre: v *= 0.8f + 1.1f * carrera; break;
                    case Locomocion.Repta: v *= 0.85f; break;
                    case Locomocion.Acecha: v *= carrera > 0f ? 1.6f : 0.25f; break;
                    case Locomocion.Cava: v *= BajoTierra ? 1.5f : 1f; break;
                    case Locomocion.Zigzag: v *= 1.15f; break;
                    case Locomocion.Anida: v *= 1.25f; break;
                    case Locomocion.Fijo: return 0f;
                }
                return v * Furor * (Aceleron > 0f ? 1.4f : 1f);
            }
        }

        public static InfectadoDeBestiario Crear(Transform padre, FichaDeEnemigo ficha, int indice)
        {
            porArmar = ficha;
            var z = Infectado.Crear<InfectadoDeBestiario>(padre, indice, "Bestia_" + ficha.Id + "_" + indice);
            porArmar = null;
            return z;
        }

        protected override void ArmarModelo(int indice)
        {
            Ficha = porArmar;
            modelo = SP.Enemigos.KitDeEnemigo.Nodo(transform, "Modelo", Vector3.zero);
            Forma = CuerpoDeBestiario.Armar(Ficha, modelo);
            escalaBase = Forma.Raiz.localScale.x;
            var c = GetComponent<CapsuleCollider>();
            float alto = Forma.Alto, radio = Mathf.Min(Forma.Radio, alto * 0.5f);
            if (Ficha.Locomocion == Locomocion.Repta) { alto = Mathf.Min(alto, 0.8f); radio = Mathf.Min(radio, 0.4f); }   // blanco bajo
            c.radius = radio; c.height = Mathf.Max(alto, radio * 2f); c.center = new Vector3(0f, c.height * 0.5f, 0f);
            if (Ficha.Locomocion == Locomocion.Flota) { modelo.localPosition = Flotando; c.center += Flotando; }
        }

        Vector3 Flotando => new Vector3(0f, Forma.Alto > 1.8f ? 0.35f : 0.8f, 0f);
        Vector3 Pecho => transform.position + Vector3.up * Mathf.Max(0.6f, Forma.Alto * 0.65f);

        public override void Aparecer(Vector3 posicion)
        {
            base.Aparecer(posicion);
            modelo.localPosition = Ficha.Locomocion == Locomocion.Flota ? Flotando : Vector3.zero;
            Forma.Levantar(escalaBase);
            Soltar();
            espera = 0.5f; recargaHabilidad = 3f; avisoHabilidad = sinDano = carrera = especial = recargaEspecial = tope = ventana = espinas = mordida = curando = 0f;
            Aturdido = Amague = 0f; rafaga = esquivas = fase = Golpes = Usos = 0; renacio = murio = false; impulso = Vector3.zero;
            Aceleron = Resguardo = Velado = 0f; levantados.Clear();
            siesta = despertando = inmune = 0f; Dormir(Ficha.Locomocion == Locomocion.Anida);
            especialIman = ventana = rumboZigzag = 0f; ocultoPorVela = false; direccion = Vector3.zero; Dibujar();
            Escudo = Ficha.Defensa == Defensa.Caparazon ? 90f : 0f;
            vidaVista = Salud.Current; BajoTierra = Oculto = false;
            proximaVoz = 1f + Id % 7;
        }

        public override void Retirar() { Soltar(); Linea(false); base.Retirar(); }

        public override void Empujar(Vector3 desde)
        {
            Soltar(); Amague = 0f; rafaga = 0;
            if (Ficha.Locomocion == Locomocion.Fijo || Ficha.Silueta == Silueta.Coloso) { espera = Mathf.Max(espera, 0.8f); Alerta = true; return; }   // no se lo mueve
            base.Empujar(desde);
            espera = Mathf.Max(espera, 1.4f);
        }

        void Soltar() { if (Presa != null) { Presa.Soltado(this); Presa = null; espera = Datos.Enfriamiento; } }

        // ------------------------------------------------------------ defensa
        public override int Mitigar(int dano, Vector3 desde)
        {
            dano = base.Mitigar(dano, desde);
            Alerta = true;
            Vector3 d = desde - transform.position; d.y = 0f;
            float angulo = Vector3.Angle(transform.forward, d), dist = d.magnitude;
            if (inmune > 0f) return 0;
            float r = dano;
            switch (Ficha.Defensa)
            {
                case Defensa.Frente: if (angulo <= 70f) r *= 0.25f; break;
                case Defensa.Umbral: if (dano <= 40) r = dano / 3f; break;
                case Defensa.Caparazon: float a = Mathf.Min(Escudo, r); Escudo -= a; r -= a; break;
                case Defensa.Esquiva: if (++esquivas % 3 == 0) r = 0f; break;
                case Defensa.Lejania: if (dist > 10f) r *= 0.25f; break;
                case Defensa.Tope: r = Mathf.Min(r, 70f - tope); tope += r; break;
                case Defensa.Nuca: r *= angulo <= 90f ? 0.6f : 3f; break;
                case Defensa.Espinas: if (dist < 4f) { espinas = 3f; origenDeEspinas = desde; } break;
            }
            if (Aturdido > 0f) r *= 2f;
            if (Ficha.Defensa == Defensa.Pulso && r > 0f) inmune = SegundosCerrado;
            sinDano = 0f;
            return Mathf.Max(0, Mathf.RoundToInt(r));
        }

        // ------------------------------------------------------------ avance
        public override void Paso(float dt, IReadOnlyList<SupervivienteZombi> objetivos)
        {
            if (!Salud.IsAlive) { Morir(dt, objetivos); return; }
            espera -= dt; sinDano += dt; recargaHabilidad -= dt; recargaEspecial -= dt;
            ventana += dt; if (ventana >= 1f) { ventana = 0f; tope = 0f; }
            inmune -= dt;
            Defender(dt, objetivos);
            var o = Cercano(objetivos);
            if (o == null) { Amague = 0f; Soltar(); return; }
            Vector3 hacia = o.transform.position - transform.position; hacia.y = 0f;
            float dist = hacia.magnitude;
            if (!Alerta)
            {
                if (Salud.Current >= VidaInicial && dist > DistanciaDeDespertar) return;
                Alerta = true;
            }
            if (Dormido)
            {
                Herido(o);
                siesta += dt;
                if (despertando <= 0f && (dist <= RadioDeSiesta || Salud.Current < Salud.MaxHealth || siesta > SiestaMaxima)) { despertando = 0.0001f; Voces.Sonar(Ficha, 1, Pecho); }
                if (despertando <= 0f) return;
                despertando += dt;
                if (despertando < KitDeAviso) return;
                Dormir(false);
            }
            proximaVoz -= dt;
            if (proximaVoz <= 0f) { proximaVoz = 5f + Id % 5; Voces.Sonar(Ficha, 0, Pecho, 0.45f); }
            Herido(o);
            Ocultarse(dist);
            Habilidades(dt, o, objetivos, dist);
            if (especialIman > 0f) Atraer(dt, objetivos);
            Aturdido = Mathf.Max(0f, Aturdido - dt);
            if (Presa != null) { Arrastrando(dt, objetivos); return; }
            if (Aturdido > 0f) return;
            if (impulso.sqrMagnitude > 0.01f)   // empellon propio (evasion) decayendo
            {
                Desplazar(impulso * dt);
                impulso = Vector3.MoveTowards(impulso, Vector3.zero, 30f * dt);
            }
            if (Especial(dt, o, objetivos, hacia, dist)) return;
            if (Atacar(dt, o, objetivos, hacia, dist)) return;
            Acercarse(dt, o, hacia, dist);
        }

        // Hecho un bulto: aplastado hasta que despierta.
        void Dormir(bool si)
        {
            Dormido = si;
            modelo.localScale = si ? new Vector3(1.1f, 0.6f, 1.1f) : Vector3.one;
        }

        void Defender(float dt, IReadOnlyList<SupervivienteZombi> objetivos)
        {
            if (Ficha.Defensa == Defensa.Regenera && sinDano > 2f && Salud.Current < Salud.MaxHealth) { curando += dt; if (curando >= 0.5f) { curando = 0f; Salud.Heal(Mathf.Max(4, Salud.MaxHealth / 25)); } }
            if (Ficha.Defensa == Defensa.Caparazon && sinDano > 4f) Escudo = 90f;
            if (espinas > 0f)
            {
                foreach (var s in objetivos)
                    if (s.EnPie && CampoDePeligros.Plana(s.transform.position, origenDeEspinas) < 0.6f) { s.Salud.TakeDamage((int)espinas, Id); break; }
                espinas = 0f;
            }
        }

        // Reacciones a haber perdido vida desde el paso anterior.
        void Herido(SupervivienteZombi o)
        {
            if (Salud.Current < vidaVista)
            {
                Forma.Impacto();
                if (Ficha.Locomocion == Locomocion.Corre) carrera = 0f;
                if (Ficha.Habilidad == Habilidad.Evade && recargaEspecial <= 0f && Ficha.Locomocion != Locomocion.Fijo)
                {
                    Vector3 atras = transform.position - o.transform.position; atras.y = 0f;
                    impulso = atras.normalized * 12f; recargaEspecial = 3f; Usos++;
                }
            }
            vidaVista = Salud.Current;
        }

        void Ocultarse(float dist)
        {
            bool oculto = Ficha.Defensa == Defensa.Sigilo && dist > 7f && sinDano > 2f && Amague <= 0f;
            if (oculto == Oculto) return;
            Oculto = oculto;
            Dibujar();
        }

        // Oculto: solo quedan los ojos.
        void Dibujar()
        {
            foreach (var r in Forma.Raiz.GetComponentsInChildren<Renderer>(true)) r.enabled = !(Oculto || Velado > 0f) || Forma.Ojos.Contains(r);
        }

        void Desplazar(Vector3 delta)
        {
            var nueva = transform.position + delta;
            if (NavMesh.SamplePosition(nueva, out var h, 0.8f, NavMesh.AllAreas)) transform.position = h.position;
        }

        void Girar(Vector3 hacia, float grados)
        {
            hacia.y = 0f;
            if (hacia.sqrMagnitude > 0.001f) transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(hacia), grados);
        }

        bool Vigilado(IReadOnlyList<SupervivienteZombi> objetivos)
        {
            foreach (var s in objetivos)
            {
                if (!s.EnPie) continue;
                Vector3 d = transform.position - s.transform.position; d.y = 0f;
                if (d.magnitude < 25f && Vector3.Dot(s.transform.forward, d.normalized) > 0.55f) return true;
            }
            return false;
        }

        // ------------------------------------------------------------ locomocion especial (salto, embestida, parpadeo, excavacion, acecho)
        bool Especial(float dt, SupervivienteZombi o, IReadOnlyList<SupervivienteZombi> objetivos, Vector3 hacia, float dist)
        {
            switch (Ficha.Locomocion)
            {
                case Locomocion.Acecha:
                    carrera = Vigilado(objetivos) ? 0f : 1f;
                    return false;
                case Locomocion.Salta:
                    if (fase == 0 && recargaEspecial <= 0f && dist > 4f && dist < 12f && Amague <= 0f) { fase = 1; especial = 0f; llegada = o.transform.position - hacia.normalized * Mathf.Min(1.2f, Alcanza * 0.7f); }
                    if (fase == 1)
                    {
                        especial += dt;
                        if (especial < AvisoDeSalto * ApuntaSalto) { Girar(hacia, 720f * dt); llegada = o.transform.position - hacia.normalized * Mathf.Min(1.2f, Alcanza * 0.7f); }
                        if (especial < AvisoDeSalto) return true;
                        salida = transform.position;
                        if (NavMesh.SamplePosition(llegada, out var h, 2.5f, NavMesh.AllAreas)) llegada = h.position; else llegada = salida;
                        fase = 2; especial = 0f;
                    }
                    if (fase != 2) return false;
                    especial += dt / 0.7f;
                    transform.position = Vector3.Lerp(salida, llegada, especial) + Vector3.up * (Mathf.Sin(Mathf.Clamp01(especial) * Mathf.PI) * 2.2f);
                    if (especial >= 1f) { transform.position = llegada; fase = 0; recargaEspecial = 3.5f; }
                    return true;
                case Locomocion.Embiste:
                    if (fase == 0 && recargaEspecial <= 0f && dist > 4.5f && dist < 16f && Amague <= 0f && Vision.Libre(Pecho, o.transform.position)) { fase = 1; especial = 0f; direccion = hacia.normalized; Voces.Sonar(Ficha, 1, Pecho); }
                    if (fase == 1)
                    {
                        especial += dt;
                        if (especial < AvisoDeEmbestida * ApuntaEmbestida) { Girar(hacia, 360f * dt); direccion = hacia.normalized; }
                        if (especial < AvisoDeEmbestida) return true;
                        fase = 2; especial = 0f;
                    }
                    if (fase != 2) return false;
                    especial += dt;
                    var antes = transform.position;
                    Desplazar(direccion * (11f * dt));
                    foreach (var s in objetivos)
                        if (s.EnPie && CampoDePeligros.Plana(s.transform.position, transform.position) < Forma.Radio + 0.8f)
                        {
                            s.Salud.TakeDamage(Mathf.RoundToInt(15 * Fuerza), Id); s.Arrastrar(direccion * 2f); Golpes++;
                            fase = 0; recargaEspecial = 5f; return true;
                        }
                    if (especial >= 1.3f || CampoDePeligros.Plana(antes, transform.position) < 2f * dt) { fase = 0; recargaEspecial = 5f; Aturdido = 1.5f; }
                    return true;
                case Locomocion.Parpadea:
                    if (fase == 0 && recargaEspecial <= 0f && dist > Mathf.Max(3f, Alcanza * 0.8f) && Amague <= 0f) { fase = 1; especial = 0f; }
                    if (fase != 1) return false;
                    especial += dt;
                    if (especial < 0.45f) return true;
                    Desplazar(hacia.normalized * Mathf.Min(4.5f, dist - 1f));
                    fase = 0; recargaEspecial = 2.8f;
                    return true;
                case Locomocion.Cava:
                    float cerca = Mathf.Min(5f, Mathf.Max(1.4f, Alcanza * 0.7f));
                    if (!BajoTierra && recargaEspecial <= 0f && dist > cerca + 4f && Amague <= 0f) { Enterrar(true); fase = 0; }
                    if (!BajoTierra) return false;
                    if (fase == 0)
                    {
                        if (dist > cerca) { Mover(Rumbo(o.transform.position, dt), hacia, dist, dt); return true; }
                        fase = 1; especial = 0f; Voces.Sonar(Ficha, 1, transform.position);
                    }
                    especial += dt;
                    if (especial >= 0.8f) { Enterrar(false); fase = 0; recargaEspecial = 6f; }
                    return true;
                default: return false;
            }
        }

        void Enterrar(bool si)
        {
            BajoTierra = si;
            Solido(!si);
            modelo.localPosition = si ? new Vector3(0f, -Forma.Alto * 0.82f, 0f) : Vector3.zero;
        }

        void Acercarse(float dt, SupervivienteZombi o, Vector3 hacia, float dist)
        {
            if (Ficha.Locomocion == Locomocion.Fijo) { Girar(hacia, GiroDeFijo * dt); return; }
            bool aDistancia = Datos.Alcance > 3f;
            if (aDistancia && dist <= Alcanza * 0.8f && Vision.Libre(Pecho, o.transform.position)) { Girar(hacia, 360f * dt); carrera = Ficha.Locomocion == Locomocion.Corre ? 0f : carrera; return; }
            if (dist <= Datos.Alcance * 0.8f) { Girar(hacia, 360f * dt); return; }
            var rumbo = Rumbo(o.transform.position, dt);
            switch (Ficha.Locomocion)
            {
                case Locomocion.Corre: carrera = Mathf.Min(1f, carrera + dt / 2f); break;
                case Locomocion.Zigzag:
                    rumboZigzag += dt * 3.2f;
                    if (dist > 2.5f) rumbo = Quaternion.Euler(0f, Mathf.Sin(rumboZigzag + Id) * 55f, 0f) * rumbo;
                    break;
                case Locomocion.Flota:
                    if (Vision.Libre(transform.position + Vector3.up * 2.2f, o.transform.position + Vector3.up * 1.2f))
                    {
                        // Derecho al blanco por el aire: las barricadas no lo frenan. Pero sin salirse de la arena: tiene que quedar piso cerca.
                        var sobre = transform.position + hacia.normalized * (Rapidez * Prisa * dt);
                        if (NavMesh.SamplePosition(sobre, out _, 1.6f, NavMesh.AllAreas))
                        {
                            transform.position = sobre;
                            Girar(hacia, 360f * dt);
                            return;
                        }
                    }
                    break;
                case Locomocion.Rueda:
                    direccion = Vector3.MoveTowards(direccion, rumbo * 1.8f, 2.4f * dt);
                    Desplazar(direccion * (Rapidez * Prisa * dt));
                    if (direccion.sqrMagnitude > 0.01f) Girar(direccion, 120f * dt);
                    return;
            }
            Mover(rumbo, hacia, dist, dt);
        }

        // ------------------------------------------------------------ ataque
        bool Atacar(float dt, SupervivienteZombi o, IReadOnlyList<SupervivienteZombi> objetivos, Vector3 hacia, float dist)
        {
            var a = Datos;
            bool aDistancia = a.Alcance > 3f;
            // Demasiado cerca para lo suyo: se defiende a zarpazos.
            if (aDistancia && dist < a.Minimo && dist <= 1.6f)
            {
                if (espera <= 0f) { if (Amague <= 0f) Voces.Sonar(Ficha, 1, Pecho); Amague += dt; if (Amague >= KitDeAviso) { o.Salud.TakeDamage(Mathf.RoundToInt(6 * Fuerza), Id); Golpes++; Amague = 0f; espera = 1.3f; } }
                Girar(hacia, Giro(540f) * dt);
                return true;
            }
            if (rafaga > 0)
            {
                mordida += dt;
                if (mordida < 0.18f) return true;
                mordida = 0f; rafaga--;
                if (dist <= a.Alcance + 0.4f) o.Salud.TakeDamage(Pega(a.Dano), Id);
                return true;
            }
            bool aTiro = dist <= Alcanza && dist >= a.Minimo && (!aDistancia || Vision.Libre(Pecho, o.transform.position))
                && (Ficha.Ataque != Ataque.Cable || o.Agarrable);
            if (Amague <= 0f && (!aTiro || espera > 0f)) { Linea(false); return false; }
            if (Amague <= 0f) { Voces.Sonar(Ficha, 1, Pecho); SP.Vfx.VfxModos.AvisoDeAtaque(Ficha.Ataque, transform.position, o.transform.position, a.Aviso, Alcanza); }
            Amague += dt;
            // Cubrirse corta la carga del rayo (y la pierde: tiene que volver a tomar aire); el grito queda apuntado casi desde que empieza.
            if (Ficha.Ataque == Ataque.Rayo && !Vision.Libre(Pecho, o.transform.position)) { Amague = 0f; espera = a.Enfriamiento * 0.6f; Linea(false); return false; }
            if (Ficha.Ataque != Ataque.Grito || Amague < a.Aviso * 0.2f) Girar(hacia, Giro(360f) * dt);
            if (Ficha.Ataque == Ataque.Rayo) Linea(true, o.transform.position);
            if (Amague < a.Aviso + MargenDeRed()) return true;
            Amague = 0f; espera = a.Enfriamiento / Furor; Linea(false);
            Golpear(o, objetivos, hacia, dist);
            return true;
        }

        int Pega(int dano) => Mathf.Max(1, Mathf.RoundToInt(dano * Fuerza * De.Fuerza * Mordida * (Furor > 1f ? 1.3f : 1f)));

        void Golpear(SupervivienteZombi o, IReadOnlyList<SupervivienteZombi> objetivos, Vector3 hacia, float dist)
        {
            var a = Datos;
            Golpes++;
            var color = Forma.Acento;
            Vector3 suelo = o.transform.position; suelo.y = transform.position.y;
            switch (Ficha.Ataque)
            {
                case Ataque.Zarpa: if (dist <= a.Alcance + 0.3f) o.Salud.TakeDamage(Pega(a.Dano), Id); break;
                case Ataque.Mazazo:
                    foreach (var s in objetivos) if (s.EnPie && CampoDePeligros.Plana(s.transform.position, transform.position) <= a.Alcance + 0.6f) s.Salud.TakeDamage(Pega(a.Dano), Id);
                    CampoDePeligros.Crear(TipoDePeligro.Marca, transform.position, a.Alcance + 0.6f, 0.3f, 0, Id, color, 0.3f);
                    break;
                case Ataque.Escupe:
                    var desde = Pecho + transform.forward * (Forma.Radio + 0.2f);
                    CampoDePeligros.Crear(TipoDePeligro.Proyectil, desde, 0.75f, 3f, Pega(a.Dano), Id, color, 0f, (o.transform.position - desde).normalized * 12f);
                    break;
                case Ataque.Estalla:
                    foreach (var s in objetivos) if (s.EnPie && CampoDePeligros.Plana(s.transform.position, transform.position) <= 3.5f) s.Salud.TakeDamage(Pega(a.Dano), Id);
                    Salud.TakeDamage(Salud.Current, Id);
                    break;
                case Ataque.Cable:
                    if (o.GraciaDeAgarre > 0f) break;   // recien se solto forcejeando: el gancho no prende
                    if (!Vision.Libre(Pecho, o.transform.position)) break;   // si se cubrio durante el aviso, el gancho pega en la pared
                    Presa = o; vidaAlAgarrar = Salud.Current; zafadasDeLaPresa = o.Zafadas; mordida = 0f; espera = a.Enfriamiento;
                    o.Agarrado(this);
                    break;
                case Ataque.Rayo: if (Vision.Libre(Pecho, o.transform.position)) o.Salud.TakeDamage(Pega(a.Dano), Id); break;   // cortar la vista mientras carga lo anula
                case Ataque.Lluvia: CampoDePeligros.Crear(TipoDePeligro.Marca, suelo, 2.4f, 2f, Pega(a.Dano), Id, color, 1.4f); break;
                case Ataque.Rocia: CampoDePeligros.Crear(TipoDePeligro.Charco, suelo, 1.8f, 4.5f, Pega(a.Dano), Id, color); break;
                case Ataque.Grito:
                    foreach (var s in objetivos)
                    {
                        Vector3 d = s.transform.position - transform.position; d.y = 0f;
                        if (!s.EnPie || d.magnitude > Alcanza + 0.5f || Vector3.Angle(transform.forward, d) > 35f) continue;
                        s.Salud.TakeDamage(Pega(a.Dano), Id); s.Arrastrar(d.normalized * 2f);
                    }
                    break;
                case Ataque.Drena:
                    if (dist > a.Alcance + 0.3f) break;
                    o.Salud.TakeDamage(Pega(a.Dano) * 3, Id); Salud.Heal(Pega(a.Dano) * 4); espera = 1.5f / Furor;
                    break;
                case Ataque.Topetazo:
                    if (dist > a.Alcance + 0.4f) break;
                    o.Salud.TakeDamage(Pega(a.Dano), Id); o.Arrastrar(hacia.normalized * 3f);
                    break;
                case Ataque.Rafaga: rafaga = 3; mordida = 0f; break;
            }
        }

        void Arrastrando(float dt, IReadOnlyList<SupervivienteZombi> objetivos)
        {
            if (!Presa.EnPie || Presa.Zafadas != zafadasDeLaPresa || Salud.Current <= vidaAlAgarrar - 30) { Soltar(); Linea(false); return; }
            Vector3 d = transform.position - Presa.transform.position; d.y = 0f;
            if (d.magnitude > Forma.Radio + 1f) Presa.Arrastrar(d.normalized * (2.6f * dt));
            mordida += dt;
            if (mordida >= 1f) { mordida = 0f; Presa.Salud.TakeDamage(Pega(Datos.Dano), Id); }
            Girar(d * -1f, 360f * dt);
            Linea(true, Presa.transform.position);
        }

        void Linea(bool si, Vector3 hasta = default)
        {
            if (!si) { if (linea != null) linea.enabled = false; return; }
            if (linea == null)
            {
                linea = gameObject.AddComponent<LineRenderer>();
                linea.sharedMaterial = SP.Enemigos.KitDeEnemigo.Material("best_linea_" + Ficha.Paleta, Forma.Acento, 0.6f, 0f, Forma.Acento * 2f);
                linea.positionCount = 2;
            }
            linea.enabled = true;
            linea.widthMultiplier = Presa != null ? 0.07f : 0.02f + 0.05f * Mathf.Clamp01(Amague / Datos.Aviso);
            linea.SetPosition(0, Pecho); linea.SetPosition(1, hasta);
        }

        // ------------------------------------------------------------ habilidad
        void Habilidades(float dt, SupervivienteZombi o, IReadOnlyList<SupervivienteZombi> objetivos, float dist)
        {
            if (Velado > 0f != ocultoPorVela) { ocultoPorVela = Velado > 0f; Dibujar(); }
            if (avisoHabilidad > 0f)
            {
                avisoHabilidad += dt;
                if (Ficha.Habilidad == Habilidad.Bramido)
                {
                    if (avisoHabilidad < KitDeAviso) return;
                    avisoHabilidad = 0f; recargaHabilidad = 6f; Usos++;
                    Empellon(objetivos, transform.position, 14f, 3f);
                    return;
                }
                if (avisoHabilidad < 1.5f) return;
                avisoHabilidad = 0f; recargaHabilidad = 14f; Usos++;
                CampoDePeligros.AlPedirCrias?.Invoke(transform.position, 3);
                return;
            }
            if (recargaHabilidad > 0f) return;
            var vivos = Infectado.Vivos;
            switch (Ficha.Habilidad)
            {
                case Habilidad.Llama:
                    if (dist < 25f) { avisoHabilidad = 0.0001f; Voces.Sonar(Ficha, 0, Pecho, 1f); }
                    break;
                case Habilidad.Bramido:
                    if (dist < 14f) { avisoHabilidad = 0.0001f; Voces.Sonar(Ficha, 0, Pecho, 1f); }
                    break;
                case Habilidad.Cura:
                    recargaHabilidad = 1f;
                    foreach (var v in vivos)
                        if (v != this && v.Salud.IsAlive && v.Salud.Current < v.Salud.MaxHealth && CampoDePeligros.Plana(v.transform.position, transform.position) < 7f) { v.Salud.Heal(8); Usos++; }
                    break;
                case Habilidad.Acelera:
                case Habilidad.Escuda:
                case Habilidad.Vela:
                    recargaHabilidad = 0.5f;
                    foreach (var v in vivos)
                    {
                        if (v == this || !v.Salud.IsAlive || CampoDePeligros.Plana(v.transform.position, transform.position) > 7f) continue;
                        if (Ficha.Habilidad == Habilidad.Acelera) v.Aceleron = 1f;
                        else if (Ficha.Habilidad == Habilidad.Escuda) v.Resguardo = 1f;
                        else if (!(v is InfectadoDeBestiario b && b.Ficha.Habilidad == Habilidad.Vela)) v.Velado = 1f;
                        Usos++;
                    }
                    break;
                case Habilidad.Telarana:
                    if (dist > 14f) break;
                    var p = o.transform.position; p.y = transform.position.y;
                    CampoDePeligros.Crear(TipoDePeligro.Telarana, p, 2.2f, 5f, 0, Id, Color.white);
                    recargaHabilidad = 8f; Usos++;
                    break;
                case Habilidad.Iman:
                    if (dist > 12f) break;
                    especialIman = 2f; recargaHabilidad = 6f; Usos++;
                    break;
                case Habilidad.Mina:
                    CampoDePeligros.Crear(TipoDePeligro.Mina, transform.position, 1.3f, 30f, 14, Id, Forma.Acento, 1f);
                    recargaHabilidad = 7f; Usos++;
                    break;
                case Habilidad.Revive:
                    recargaHabilidad = 0.3f;
                    foreach (var v in vivos)
                        if (v != this && !v.Salud.IsAlive && v.Muerto > 0f && v.Muerto < 1.4f && !levantados.Contains(v.Id) && CampoDePeligros.Plana(v.transform.position, transform.position) < 9f)
                        {
                            levantados.Add(v.Id); v.Levantar(Mathf.Max(1, v.Salud.MaxHealth / 2)); Usos++; recargaHabilidad = 4f;
                            break;
                        }
                    break;
            }
        }

        float especialIman;
        float siesta, despertando, inmune;
        public bool Dormido { get; private set; }
        public const float RadioDeSiesta = 8.5f, SiestaMaxima = 20f, SegundosCerrado = 0.6f;
        bool ocultoPorVela;

        // Aparta a los que estan a menos de 'radio' del centro.
        static void Empellon(IReadOnlyList<SupervivienteZombi> objetivos, Vector3 centro, float radio, float metros)
        {
            foreach (var s in objetivos)
            {
                Vector3 d = s.transform.position - centro; d.y = 0f;
                if (s.EnPie && d.magnitude < radio && d.magnitude > 0.1f) s.Arrastrar(d.normalized * metros);
            }
        }

        // Lo saca de donde haya quedado (bajo tierra, dormido, a mitad de un salto) y lo pone en 'punto', ya despierto.
        public void Destrabar(Vector3 punto)
        {
            if (BajoTierra) Enterrar(false);
            if (Dormido) Dormir(false);
            fase = 0; Amague = 0f; Alerta = true;
            transform.position = punto;
        }

        // Se levanta (renacimiento o un levantador).
        public override void Levantar(int vida)
        {
            base.Levantar(vida);
            Forma.Levantar(escalaBase);
            modelo.localPosition = Ficha.Locomocion == Locomocion.Flota ? Flotando : Vector3.zero;
            murio = false; vidaVista = Salud.Current; Amague = 0f; fase = 0; espera = 1f;
        }

        // ------------------------------------------------------------ muerte
        void Morir(float dt, IReadOnlyList<SupervivienteZombi> objetivos)
        {
            if (!murio)
            {
                murio = true; Soltar(); Linea(false); Amague = avisoHabilidad = 0f; especialIman = 0f;
                if (BajoTierra) Enterrar(false);
                if (Dormido) Dormir(false);
                if (Oculto) { Oculto = false; Dibujar(); }
                Voces.Sonar(Ficha, 2, Pecho);
                SP.Vfx.VfxModos.Muerte(transform.position);
                Desatar(objetivos);
            }
            base.Paso(dt, objetivos);   // cuenta el tiempo muerto
            if (PorVolver && Muerto >= 1.2f) { renacio = true; Levantar(Salud.MaxHealth * 2 / 5); }
        }

        // La reaccion de muerte (una vez por vida).
        void Desatar(IReadOnlyList<SupervivienteZombi> objetivos)
        {
            Vector3 aqui = transform.position;
            var color = Forma.Acento;
            var vivos = Infectado.Vivos;
            switch (Ficha.Muerte)
            {
                case Muerte.Onda: CampoDePeligros.Crear(TipoDePeligro.Marca, aqui, 7f, 2f, 0, Id, color, KitDeAviso).Empuje = 3.5f; break;
                case Muerte.Explota: CampoDePeligros.Crear(TipoDePeligro.Marca, aqui, 3f, 2f, Mathf.RoundToInt(18 * Fuerza), Id, color, KitDeAviso); break;
                case Muerte.Charco: CampoDePeligros.Crear(TipoDePeligro.Charco, aqui, 2f, 6f, 3, Id, color); break;
                case Muerte.Brasas: CampoDePeligros.Crear(TipoDePeligro.Fuego, aqui, 2.4f, 5f, 3, Id, new Color(1f, 0.35f, 0.02f)); break;
                case Muerte.Trampa: CampoDePeligros.Crear(TipoDePeligro.Mina, aqui, 1.3f, 30f, 14, Id, color, 1f); break;
                case Muerte.Divide: CampoDePeligros.AlPedirCrias?.Invoke(aqui, 2); break;
                case Muerte.Alarido:
                    foreach (var v in vivos) if (v != this && v.Salud.IsAlive && CampoDePeligros.Plana(v.transform.position, aqui) < 20f) { v.Alerta = true; v.Aceleron = 4f; }
                    Voces.Sonar(Ficha, 0, Pecho, 1f);
                    break;
                case Muerte.Metralla:   // revienta despues del aviso y solo alcanza a quien no se cubrio
                    CampoDePeligros.Crear(TipoDePeligro.Marca, aqui, 6f, 2f, Mathf.RoundToInt(8 * Fuerza), Id, color, KitDeAviso).SoloALaVista = true;
                    break;
                case Muerte.Sana:
                    foreach (var v in vivos) if (v != this && v.Salud.IsAlive && CampoDePeligros.Plana(v.transform.position, aqui) < 8f) v.Salud.Heal(40);
                    CampoDePeligros.Crear(TipoDePeligro.Marca, aqui, 8f, 0.4f, 0, Id, new Color(0.3f, 1f, 0.4f), 0.4f);
                    break;
                case Muerte.Implosion:
                    foreach (var s in objetivos)
                    {
                        Vector3 d = aqui - s.transform.position; d.y = 0f;
                        if (s.EnPie && d.magnitude < 7f && d.magnitude > 0.6f) s.Arrastrar(d.normalized * Mathf.Min(2.5f, d.magnitude - 0.5f));
                    }
                    CampoDePeligros.Crear(TipoDePeligro.Marca, aqui, 1.4f, 1.2f, Mathf.RoundToInt(10 * Fuerza), Id, color, KitDeAviso);
                    break;
            }
        }

        // ------------------------------------------------------------ presentacion
        protected override void Update()
        {
            if (Forma == null) return;
            float dt = Time.deltaTime;
            tiempo += dt;
            if (!Salud.IsAlive) { Forma.Caer(Muerto / 0.55f); return; }
            float amague = Ficha.Locomocion == Locomocion.Embiste && fase == 1 ? especial : Amague / Mathf.Max(0.1f, Datos.Aviso);
            if (avisoHabilidad > 0f) amague = avisoHabilidad / 1.5f;
            Forma.Animar(transform.position, tiempo, dt, Mathf.Clamp01(amague));
            foreach (var r in Forma.Ojos) SP.Enemigos.KitDeEnemigo.Iluminar(r, amague > 0f || fase == 1 ? Color.red : Forma.Acento, amague > 0f || fase == 1 ? 4f + Mathf.PingPong(tiempo * 8f, 2f) : 1.8f);
            if (Forma.Caparazon != null) Forma.Caparazon.enabled = Escudo > 0f && !Oculto && Velado <= 0f;
        }

        float tiempo;

        // El iman tira de los supervivientes a pulsos.
        void Atraer(float dt, IReadOnlyList<SupervivienteZombi> objetivos)
        {
            especialIman -= dt;
            foreach (var x in objetivos)
            {
                if (!x.EnPie) continue;
                Vector3 d = transform.position - x.transform.position; d.y = 0f;
                if (d.magnitude < 12f && d.magnitude > 2f) x.Arrastrar(d.normalized * (1.6f * dt));
            }
        }
    }
}
