using System.Collections.Generic;
using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Operacion;
using SP.Presentation;
using SP.Vehicles;

namespace SP.Enemigos
{
    // Ayudas comunes de los enemigos nuevos (plan de coherencia 7.E), sacadas del patron de PerroEnemigo: un Soldier enemigo anfitrion (asi lo ven las
    // balas, los aliados, el minimapa y los conteos) con el cerebro anulado, el cuerpo humano oculto y un modelo propio armado por codigo.
    public static class KitDeEnemigo
    {
        public const float AvisoMinimo = 0.8f;   // todo ataque se anuncia (sonido + luz) al menos este tiempo antes

        // Estetica comun: acero oscuro y verde oliva; cada enemigo suma un solo acento emisivo.
        public static readonly Color AceroOscuro = new Color(0.31f, 0.33f, 0.36f);
        public static readonly Color AceroClaro = new Color(0.36f, 0.38f, 0.40f);
        public static readonly Color VerdeOliva = new Color(0.25f, 0.28f, 0.16f);
        public static readonly Color Goma = new Color(0.06f, 0.06f, 0.07f);
        public static readonly Color AcentoRojo = new Color(1f, 0.12f, 0.08f);
        public static readonly Color AcentoNaranja = new Color(1f, 0.45f, 0.05f);
        public static readonly Color AcentoAmbar = new Color(1f, 0.70f, 0.10f);
        public static readonly Color AcentoCian = new Color(0.45f, 0.75f, 0.85f);
        public static readonly Color AcentoAmarillo = new Color(1f, 0.90f, 0.15f);
        public static readonly Color AcentoVioleta = new Color(0.65f, 0.25f, 1f);
        // Codigo de colores del juego: cian = aliado y ambar = objetivo, asi que ningun enemigo los usa.
        public static readonly Color AcentoBlancoFrio = new Color(0.86f, 0.90f, 1f);
        public static readonly Color AcentoBermellon = new Color(1f, 0.28f, 0.08f);
        public static readonly Color AcentoMagenta = new Color(1f, 0.15f, 0.62f);

        static readonly Dictionary<string, Material> materiales = new Dictionary<string, Material>();
        static readonly Dictionary<string, int> creados = new Dictionary<string, int>();
        static MaterialPropertyBlock bloque;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { materiales.Clear(); creados.Clear(); bloque = null; }

        // -------------------------------------------------------------- conversion
        // Solo un soldado enemigo vivo y comun (ni perro, pesado, escudero ni otro enemigo del kit).
        public static bool PuedeConvertir(Soldier s) =>
            s != null && s.Team == TeamId.Enemy && s.Health != null && s.Health.IsAlive
            && s.GetComponent<EnemigoDeCampo>() == null && s.GetComponent<PerroEnemigo>() == null
            && s.GetComponent<EnemigoPesado>() == null && s.GetComponent<EnemigoEscudero>() == null;

        // Lo que hace cada X.Aplicar(s): respeta el tope simultaneo (null = el soldado queda comun), renombra con el prefijo que despacha
        // SoldierClasses y agrega el componente. En Play el modelo se arma solo dos cuadros despues; fuera de Play (checks) en el acto.
        public static T Convertir<T>(Soldier s, string prefijo, int tope) where T : EnemigoDeCampo
        {
            if (s != null) { var ya = s.GetComponent<T>(); if (ya != null) return ya; }
            if (!PuedeConvertir(s) || EnemigoDeCampo.CuantosVivos<T>() >= tope) return null;
            creados.TryGetValue(prefijo, out int n);
            creados[prefijo] = ++n;
            s.gameObject.name = prefijo + "_" + n;
            var e = s.gameObject.AddComponent<T>();
            e.Registrar();
            if (!Application.isPlaying) e.Montar();
            return e;
        }

        // -------------------------------------------------------------- cuerpo anfitrion
        public static void AnularCerebro(Soldier s)
        {
            if (s == null || s.Brain == null) return;
            s.Brain.enabled = false; s.Brain.Anulado = true;   // el WorldSimulationDriver ticka los cerebros a mano: apagar el componente no alcanza
        }

        // Apaga animador y renderers humanos (llamar ANTES de armar el modelo). En 'rebeldes' quedan los que otros sistemas vuelven a prender
        // (malla del cuerpo y arma: SetBodyVisible), para apagarlos de nuevo cada cuadro. El rombo y los iconos del minimapa no se tocan.
        public static void OcultarCuerpoHumano(Soldier s, List<Renderer> rebeldes = null, List<Renderer> ocultados = null)
        {
            if (s == null) return;
            var anim = s.GetComponentInChildren<Animator>(true); if (anim != null) anim.enabled = false;
            var arma = s.Weapon != null ? s.Weapon.WeaponVisualRenderer : null;
            foreach (var r in s.GetComponentsInChildren<Renderer>(true))
            {
                if (r == null || UnitLocatorCylinder.EsMarcador(r, s.transform)) continue;
                r.enabled = false;
                ocultados?.Add(r);
                if (rebeldes != null && (r is SkinnedMeshRenderer || r == arma || r.transform == s.transform || r.name == "WeaponVisual")) rebeldes.Add(r);
            }
        }

        // Caja (o capsula) del tamano del enemigo. altoDelPiso = separacion entre los pies y el fondo de la caja (0 = apoyada).
        public static void AjustarColision(Soldier s, Vector3 tam, float altoDelPiso = 0f)
        {
            if (s == null) return;
            float y = -SoldierMotor.PivoteSobrePiso + altoDelPiso + tam.y * 0.5f;
            var c = s.GetComponent<Collider>();
            var e = s.transform.lossyScale;
            var local = new Vector3(tam.x / Mathf.Max(0.0001f, e.x), tam.y / Mathf.Max(0.0001f, e.y), tam.z / Mathf.Max(0.0001f, e.z));
            if (c is BoxCollider caja) { caja.size = local; caja.center = new Vector3(0f, y / Mathf.Max(0.0001f, e.y), 0f); }
            else if (c is CapsuleCollider cap) { cap.radius = Mathf.Max(local.x, local.z) * 0.5f; cap.height = local.y; cap.center = new Vector3(0f, y / Mathf.Max(0.0001f, e.y), 0f); }
        }

        // La caja de headshot se crea a demanda sobre el hueso humano oculto: se la lleva a la cabeza del modelo nuevo, o se apaga si no tiene.
        public static void UsarCabeza(Soldier s, Transform cabeza, float lado = HitboxCabeza.Lado * HitboxCabeza.FactorDeCaja)
        {
            var h = HitboxCabeza.De(s);
            if (h == null || h.Caja == null) return;
            if (cabeza == null) { h.Caja.enabled = false; return; }
            h.transform.SetParent(cabeza, false);
            h.transform.localPosition = Vector3.zero; h.transform.localRotation = Quaternion.identity; h.transform.localScale = Vector3.one;
            var e = cabeza.lossyScale;
            h.Caja.enabled = true; h.Caja.center = Vector3.zero;
            h.Caja.size = new Vector3(lado / Mathf.Max(0.0001f, Mathf.Abs(e.x)), lado / Mathf.Max(0.0001f, Mathf.Abs(e.y)), lado / Mathf.Max(0.0001f, Mathf.Abs(e.z)));
        }

        // -------------------------------------------------------------- materiales y piezas
        // Compartido por clave (una sola instancia para todos los enemigos). Los cambios por instancia van con Iluminar (MaterialPropertyBlock).
        public static Material Material(string clave, Color color, float suavidad = 0.3f, float metalico = 0f, Color? emision = null)
        {
            if (materiales.TryGetValue(clave, out var m) && m != null) return m;
            var shader = Shader.Find("Universal Render Pipeline/Lit"); if (shader == null) shader = Shader.Find("Standard");
            m = new Material(shader) { name = "MAT_Enemigo_" + clave };
            m.color = color;
            m.SetColor("_BaseColor", color); m.SetFloat("_Smoothness", suavidad); m.SetFloat("_Metallic", metalico);
            if (emision.HasValue) { m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", emision.Value); }
            materiales[clave] = m; return m;
        }

        public static Material Acero => Material("acero", AceroOscuro, 0.45f, 0.5f);
        public static Material Metal => Material("metal", AceroClaro, 0.6f, 0.7f);
        public static Material Oliva => Material("oliva", VerdeOliva, 0.2f);
        public static Material Caucho => Material("goma", Goma, 0.15f);
        public static Material Luz(Color acento) => Material("luz_" + ColorUtility.ToHtmlStringRGB(acento), acento * 0.6f, 0.8f, 0f, acento * 2.5f);

        // Intensidad de la luz de UNA pieza sin clonar el material (parpadeos de aviso).
        public static void Iluminar(Renderer r, Color acento, float intensidad)
        {
            if (r == null) return;
            if (bloque == null) bloque = new MaterialPropertyBlock();
            r.GetPropertyBlock(bloque);
            bloque.SetColor("_EmissionColor", acento * intensidad);
            r.SetPropertyBlock(bloque);
        }

        public static Transform Nodo(Transform padre, string nombre, Vector3 pos, Vector3? rot = null)
        {
            var t = new GameObject(nombre).transform;
            t.SetParent(padre, false); t.localPosition = pos;
            if (rot.HasValue) t.localRotation = Quaternion.Euler(rot.Value);
            return t;
        }

        // Pieza visual sin collider. Las mallas de MallaProcedural ya vienen con su tamano; 'escala' solo para estirarlas.
        public static MeshRenderer Pieza(Transform padre, string nombre, Mesh malla, Material mat, Vector3 pos, Vector3? rot = null, Vector3? escala = null)
        {
            var t = Nodo(padre, nombre, pos, rot);
            if (escala.HasValue) t.localScale = escala.Value;
            t.gameObject.AddComponent<MeshFilter>().sharedMesh = malla;
            var mr = t.gameObject.AddComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            // Escenas horneadas de noche: las piezas nuevas tampoco usan las sondas (si no, el modelo sale negro).
            if (LuzLegible.SinSondas) mr.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off;
            return mr;
        }

        // -------------------------------------------------------------- sentidos y dano
        public static Soldier BuscarBlanco(Vector3 desde, float rango, bool civiles = true)
        {
            Soldier mejor = null; float md = rango * rango;
            foreach (var s in ActorRegistry.All)
            {
                if (s == null || s.Team != TeamId.Player || s.Health == null || !s.Health.IsAlive || !s.gameObject.activeInHierarchy || s.Encarcelado || (!civiles && s.Role == RoleType.Civilian)) continue;
                float d = (s.transform.position - desde).sqrMagnitude;
                if (d < md) { md = d; mejor = s; }
            }
            return mejor;
        }

        static readonly RaycastHit[] golpes = new RaycastHit[16];

        // Nada solido entre los dos puntos, sin contar soldados ni las partes de 'propio'.
        public static bool LineaLibre(Vector3 desde, Vector3 hasta, Transform propio = null)
        {
            var d = hasta - desde; float largo = d.magnitude;
            if (largo < 0.01f) return true;
            int n = Physics.RaycastNonAlloc(desde, d / largo, golpes, largo, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++)
            {
                var t = golpes[i].collider.transform;
                if ((propio != null && t.IsChildOf(propio)) || t.GetComponentInParent<Soldier>() != null) continue;
                return false;
            }
            return true;
        }

        static readonly List<Soldier> afectados = new List<Soldier>();

        // Dano de area con caida lineal hasta la mitad en el borde. atacanteId = id del enemigo (no dana a sus companeros) o -1 (dana a todos).
        // Con 'vehiculos' tambien pega a los del jugador como explosion. Devuelve cuantos recibieron dano.
        public static int DanarEnRadio(Vector3 centro, float radio, int dano, int atacanteId, bool vehiculos = true)
        {
            afectados.Clear();
            foreach (var s in ActorRegistry.All)
                if (s != null && s.Health != null && s.Health.IsAlive && s.gameObject.activeInHierarchy && (s.transform.position - centro).sqrMagnitude <= radio * radio)
                    afectados.Add(s);
            int n = 0;
            foreach (var s in afectados)   // copia: un muerto puede cambiar el registro
            {
                if (!LineaLibre(centro + Vector3.up * 0.3f, s.transform.position, s.transform)) continue;
                int antes = s.Health.Current;
                s.Health.TakeDamage(Caida(centro, s.transform.position, radio, dano), atacanteId);
                if (s.Health.Current < antes) n++;
            }
            if (!vehiculos) return n;
            bool previo = Vehicle.DanoDeExplosionEnCurso;
            Vehicle.DanoDeExplosionEnCurso = true;
            try
            {
                for (int i = Vehicle.Todos.Count - 1; i >= 0; i--)
                {
                    var v = Vehicle.Todos[i];
                    if (v == null || v.IsDestroyed || v.Bando != TeamId.Player) continue;
                    float borde = radio + 2f;   // el casco sobresale del pivote
                    if ((v.transform.position - centro).sqrMagnitude > borde * borde) continue;
                    v.TakeDamage(Caida(centro, v.transform.position, borde, dano), atacanteId, centro);
                    n++;
                }
            }
            finally { Vehicle.DanoDeExplosionEnCurso = previo; }
            return n;
        }

        static int Caida(Vector3 centro, Vector3 punto, float radio, int dano) =>
            Mathf.Max(1, Mathf.RoundToInt(dano * Mathf.Lerp(1f, 0.5f, Vector3.Distance(centro, punto) / radio)));
    }

    // Base de los enemigos nuevos. La maquina de estados va en Pensar(dt) y la animacion en Animar(dt): todo avanza con Tick(dt) (sin Time.time),
    // asi se puede simular sin graficos.
    public abstract class EnemigoDeCampo : MonoBehaviour
    {
        static readonly List<EnemigoDeCampo> vivos = new List<EnemigoDeCampo>();
        public static IReadOnlyList<EnemigoDeCampo> Vivos => vivos;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => vivos.Clear();

        public static int CuantosVivos<T>() where T : EnemigoDeCampo
        {
            int n = 0;
            for (int i = vivos.Count - 1; i >= 0; i--)
            {
                var e = vivos[i];
                if (e == null) { vivos.RemoveAt(i); continue; }
                if (e is T && !e.Muerto && (e.Soldado == null || e.Soldado.Health == null || e.Soldado.Health.IsAlive)) n++;
            }
            return n;
        }

        internal void Registrar()
        {
            if (Soldado == null) Soldado = GetComponent<Soldier>();
            if (!vivos.Contains(this)) vivos.Add(this);
        }

        public Soldier Soldado { get; private set; }
        public Soldier Blanco { get; protected set; }
        public Transform Modelo { get; private set; }   // origen en los pies, frente +Z
        public bool Montado { get; private set; }
        public bool Muerto { get; private set; }
        public float Reloj { get; private set; }        // segundos simulados desde que se monto
        public float TiempoMuerto { get; private set; }
        public float InicioDelAviso { get; private set; } = -1f;
        public float AnticipacionDelUltimoAtaque { get; private set; }
        public int Avisos { get; private set; }
        public int Ataques { get; private set; }
        public bool Avisando => InicioDelAviso >= 0f;

        public abstract int VidaBase { get; }
        public abstract IconoDeEnemigo Icono { get; }   // el mismo en el rombo y en el minimapa
        // Las luces que avisan un ataque son siempre del rojo enemigo; el acento propio queda como detalle en reposo.
        protected Color ColorDeAviso(Color propio) => Avisando ? KitDeEnemigo.AcentoRojo : propio;
        protected virtual Vector3 TamanoDeColision => new Vector3(0.7f, 1.7f, 0.7f);
        protected virtual float AlturaDeColision => 0f;
        protected virtual float SegundosDeMuerte => 2f;

        protected virtual void ConstruirModelo(Transform raiz) { }
        protected virtual Transform CabezaDelModelo => null;   // null = sin headshot
        protected virtual void Pensar(float dt) { }
        protected virtual void Animar(float dt) { }
        protected virtual void AlRecibirImpacto(int dano) { }
        protected virtual void AlMorir() { }
        protected virtual void AnimarMuerte(float dt) => AnimacionProcedural.Desplome(Modelo, TiempoMuerto, 0.45f, 88f, Vector3.forward, 0.25f);
        protected virtual void AlLiberar() { }   // soltar lineas, luces, proyectiles o minas propias
        protected virtual void AlDestruir() { }   // el cuerpo se borra: lo que quedo suelto en la escena

        // Dominio: punto al que lo mandaron. Camina hacia alli mientras no tenga rivales cerca; el dron vuela y el mortero es fijo.
        public const float VelocidadDeMarcha = 2.8f, RadioDeCombateEnMarcha = 35f;
        public Vector3? DestinoDeMarcha { get; set; }
        bool marchando;

        bool DebeMarchar()
        {
            if (!DestinoDeMarcha.HasValue || this is EnemigoDron || this is EnemigoMortero) return false;
            var d = DestinoDeMarcha.Value - transform.position; d.y = 0f;
            // Histeresis: sale a marchar lejos del puesto y para al llegar.
            marchando = d.magnitude > (marchando ? 3f : 9f) && KitDeEnemigo.BuscarBlanco(transform.position, RadioDeCombateEnMarcha) == null;
            return marchando;
        }

        [SP.Tropa.SeConserva] readonly List<Renderer> rebeldes = new List<Renderer>();
        [SP.Tropa.SeConserva] readonly List<Renderer> humanos = new List<Renderer>();   // todo lo del cuerpo humano que se oculto al montar
        int vidaVista, maximoVisto; bool liberado;
        // Para volver a la reserva ya armado: de que prefab salio y que clase de especial es (0: no vuelve, se destruye como siempre).
        [SP.Tropa.SeConserva] internal GameObject PrefabDeReserva;
        [SP.Tropa.SeConserva] internal int ClaseDeReserva;
        NavMeshPathCache camino;

        System.Collections.IEnumerator Start()
        {
            yield return null; yield return null;   // despues de los Start de Soldier/AiBrain/SoldierLook, que pisan vida y arsenal
            Montar();
        }

        public void Montar()
        {
            if (Montado) return;
            // Murio antes de montarse (dos cuadros despues de crearlo): inicializarle la vida lo resucitaba.
            Registrar();
            if (Soldado == null || Soldado.Health == null) return;
            if (Soldado.Health.MaxHealth > 0 && !Soldado.Health.IsAlive) return;
            Soldado.Health.Initialize(Soldado.Id, VidaBase);
            vidaVista = Soldado.Health.Current; maximoVisto = Soldado.Health.MaxHealth;
            KitDeEnemigo.AnularCerebro(Soldado);
            KitDeEnemigo.OcultarCuerpoHumano(Soldado, rebeldes, humanos);
            KitDeEnemigo.AjustarColision(Soldado, TamanoDeColision, AlturaDeColision);
            if (Soldado.Motor != null) Soldado.Motor.FactorDeClase = 1f;
            Modelo = KitDeEnemigo.Nodo(transform, "Modelo", new Vector3(0f, -SoldierMotor.PivoteSobrePiso, 0f));
            ConstruirModelo(Modelo);
            KitDeEnemigo.UsarCabeza(Soldado, CabezaDelModelo);
            var icono = RoleIconFactory.WorldIconTextureForEnemy(Icono);
            if (Soldado.TryGetComponent<UnitLocatorCylinder>(out var rombo)) rombo.PonerIcono(icono);
            if (Application.isPlaying) MinimapIcon.PonerIconoDeTipo(Soldado.transform, icono);
            Montado = true;
            FotoParaLaReserva();
        }

        // La foto con la que vuelve de la reserva: ya montado y sin haber hecho nada todavia.
        internal void FotoParaLaReserva()
        {
            if (Montado && !Muerto && PrefabDeReserva != null && ClaseDeReserva != 0) SP.Tropa.ReservaDeSoldados.MarcarEspecial(Soldado, PrefabDeReserva, ClaseDeReserva);
        }

        // Sale de la reserva: FotoDeSoldado.Restaurar ya lo dejo como en la foto (modelo en su pose, cuerpo humano oculto, relojes en cero) y
        // la fabrica le dio identidad nueva. Falta lo que Montar hace despues del alta y no es armar el modelo.
        internal void Rearmar()
        {
            Registrar();
            if (Soldado == null || Soldado.Health == null) return;
            Soldado.Health.Initialize(Soldado.Id, VidaBase);
            vidaVista = Soldado.Health.Current; maximoVisto = Soldado.Health.MaxHealth;
            KitDeEnemigo.AnularCerebro(Soldado);
            for (int i = 0; i < humanos.Count; i++) if (humanos[i] != null) humanos[i].enabled = false;
            if (Soldado.Motor != null) Soldado.Motor.FactorDeClase = 1f;
            KitDeEnemigo.UsarCabeza(Soldado, CabezaDelModelo);
            var icono = RoleIconFactory.WorldIconTextureForEnemy(Icono);
            if (Soldado.TryGetComponent<UnitLocatorCylinder>(out var rombo)) rombo.PonerIcono(icono);
            if (Application.isPlaying) MinimapIcon.PonerIconoDeTipo(Soldado.transform, icono);
            AlRearmar();
        }

        protected virtual void AlRearmar() { }

        // Lo guardan en la reserva: suelta lo que tenga (como al destruirse) y deja de contar entre los vivos.
        internal void AlGuardarEnReserva()
        {
            vivos.Remove(this);
            if (Montado && !liberado) { liberado = true; AlLiberar(); }
        }

        void Update() => Tick(Time.deltaTime);

        public void Tick(float dt)
        {
            if (!Montado || liberado || dt <= 0f || Soldado == null || Soldado.Health == null) return;
            Reloj += dt;
            if (!Soldado.Health.IsAlive)
            {
                if (!Muerto) { Muerto = true; TiempoMuerto = 0f; CancelarAviso(); vivos.Remove(this); AlMorir(); }
                TiempoMuerto += dt;
                AnimarMuerte(dt);
                if (TiempoMuerto >= SegundosDeMuerte) { liberado = true; AlLiberar(); }
                return;
            }
            int vida = Soldado.Health.Current;
            // un cambio de maximo es la dificultad reescalando la vida, no un impacto
            if (vida < vidaVista && Soldado.Health.MaxHealth == maximoVisto) AlRecibirImpacto(vidaVista - vida);
            vidaVista = vida; maximoVisto = Soldado.Health.MaxHealth;
            if (DebeMarchar()) { CancelarAviso(); Avanzar(DestinoDeMarcha.Value, VelocidadDeMarcha, dt, 240f); }
            else Pensar(dt);
            Animar(dt);
        }

        void LateUpdate()
        {
            if (liberado) return;
            foreach (var r in rebeldes) if (r != null && r.enabled) r.enabled = false;
        }

        void OnDestroy()
        {
            vivos.Remove(this);
            if (Montado && !liberado) { liberado = true; AlLiberar(); }
            AlDestruir();
        }

        // -------------------------------------------------------------- aviso y ataque
        // Empieza el aviso (sonido; la luz la pone el enemigo en Animar mientras Avisando). Repetirlo mientras dura no hace nada.
        protected void Avisar(SfxKind sonido, float volumen = 1f)
        {
            if (Avisando) return;
            InicioDelAviso = Reloj; Avisos++;
            if (Application.isPlaying) SP.Mensajeria.Suena.En(sonido, transform.position + Vector3.up, volumen, 1f);
        }

        protected void CancelarAviso() => InicioDelAviso = -1f;

        // True (una vez) cuando el aviso ya duro lo pedido, nunca menos de AvisoMinimo: recien ahi se ataca.
        protected bool Disparar(float anticipacion = KitDeEnemigo.AvisoMinimo)
        {
            if (!Avisando || Reloj - InicioDelAviso < Mathf.Max(anticipacion, KitDeEnemigo.AvisoMinimo)) return false;
            AnticipacionDelUltimoAtaque = Reloj - InicioDelAviso;
            InicioDelAviso = -1f; Ataques++;
            return true;
        }

        // -------------------------------------------------------------- movimiento a pie (los voladores mueven el transform: Motor.Move los bajaria)
        protected void Mirar(Vector3 dir, float dt, float gradosPorSegundo = 360f)
        {
            dir.y = 0f; if (dir.sqrMagnitude < 0.0001f) return;
            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(dir.normalized), gradosPorSegundo * dt);
        }

        // Camina por la malla hacia la meta a 'velocidad' m/s con el motor del soldado.
        protected void Avanzar(Vector3 meta, float velocidad, float dt, float gradosPorSegundo = 360f)
        {
            if (camino == null) camino = new NavMeshPathCache();
            var dir = camino.SiguientePunto(transform.position, meta) - transform.position; dir.y = 0f;
            if (dir.sqrMagnitude < 0.0004f) return;
            Mirar(dir, dt, gradosPorSegundo);
            var motor = Soldado.Motor; if (motor == null) return;
            motor.SpeedMultiplier = 1f; motor.FactorDeBuff = 1f;
            float baseMs = motor.MoveSpeed; if (baseMs < 0.01f) return;
            motor.SpeedMultiplier = velocidad / baseMs;
            motor.Move(transform.forward * (Vector3.Angle(transform.forward, dir) < 70f ? 1f : 0.25f), dt);
        }
    }
}
