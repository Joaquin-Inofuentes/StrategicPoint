using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Mision;
using SP.Operacion;
using SP.Player;
using SP.Presentation;
using SP.UI;

namespace SP.Niveles
{
    // Maquina de fases de un nivel nuevo. El director concreto solo declara sus fases en DefinirFases().
    // La derrota por escuadra caida ya la resuelve EstadoDePartida (WorldSimulationDriver): aqui solo se registra el final.
    public abstract class DirectorDeNivelBase : MonoBehaviour, IGuiaDeNivel
    {
        public const float AlfaDeFondoDeVictoria = 0.55f;
        // Las asigna el plano (Editor) al cerrar la escena.
        public GameObject prefabEnemigo;
        public Transform raizMarcadores;
        public Transform raizEnemigos;
        public ZonaDeObjetivo zonaFinal;

        protected sealed class Fase
        {
            public string clave;
            public string texto;
            public Func<Vector3> punto;
            public Func<float, bool> cumplida;   // recibe dt; true = fase completa
            public Action alEntrar;
            public Action alForzar;              // deja el mundo coherente cuando se salta la fase
            public float limite;                 // segundos; 0 = sin limite
            public Action alRestaurar;           // punto de control: rehace el mundo de una fase ya cumplida (por defecto, alForzar)
            public bool sinPuntoDeControl;       // no se puede reanudar en esta fase (depende de la anterior)
            public string motivoAlAgotar = "SE ACABO EL TIEMPO";
        }

        readonly List<Fase> fases = new List<Fase>();
        int indice;
        bool iniciado;

        protected bool AccionEnPantalla;   // la fase muestra su propio aviso de [E] en este cuadro

        public bool Terminado { get; private set; }
        public bool Victoria { get; private set; }
        public float Reloj { get; private set; }
        public float TiempoRestante { get; private set; }
        public int EnemigosCreados { get; private set; }
        public string MotivoDeDerrota { get; private set; }
        public int CantidadDeFases => fases.Count;

        // Numero de la fase con esa clave (-1 si no existe; antes de Iniciar no hay fases).
        public int IndiceDeFase(string clave) => fases.FindIndex(f => f.clave == clave);

        protected abstract string ClaveDeNivel { get; }
        protected abstract int IdDeProgreso { get; }
        protected abstract void DefinirFases();
        protected virtual bool UsaCaza => true;   // Dominio no: la caza le sacaba los defensores al comandante rival
        // Cartel fijo, rombo, marca de minimapa y puntos de control (Dominio tiene su propio HUD).
        bool UsaGuiaDeNivel => !(this is SP.Dominio.DominioDirector);
        public bool GuiaVisible => UsaRombo;
        public virtual bool UsaRombo => UsaGuiaDeNivel;

        public string Clave => ClaveDeNivel + "/" + (FaseActual != null ? FaseActual.clave : Terminado ? (Victoria ? "victoria" : "derrota") : "?");
        public int FaseCruda => indice;
        public virtual string TituloDelObjetivo => "OBJETIVO " + (FaseCruda + 1) + "/" + CantidadDeFases;
        public virtual string TextoObjetivo => FaseActual != null ? FaseActual.texto : "";
        Fase FaseActual => indice >= 0 && indice < fases.Count ? fases[indice] : null;

        public Vector3 PuntoObjetivo()
        {
            var f = FaseActual;
            if (f != null && f.punto != null) return f.punto();
            return zonaFinal != null ? zonaFinal.transform.position : transform.position;
        }

        protected virtual void OnEnable() => GuiaDeNivel.Registrar(this);
        protected virtual void OnDisable()
        {
            GuiaDeNivel.Quitar(this);
            AvisoUnico.Fijo("nivel_reloj", null);
        }

        protected virtual void Start()
        {
            Iniciar();
            if (Application.isPlaying && UsaGuiaDeNivel) NivelHud.Crear(this);
        }
        protected virtual void Update() { if (!SP.Red.CampanaEnRed.SoyInvitado) Tick(Time.deltaTime); }

        public void Iniciar()
        {
            if (iniciado) return;
            iniciado = true;
            GuiaDeNivel.Registrar(this);
            EstadoDePartida.Reiniciar();   // tras un REINTENTAR no debe quedar la derrota anterior
            CazaDeEnemigos.Reiniciar();
            SP.Presentation.GameOutcomeController.NotaDeResultado = null;
            fases.Clear();
            indice = 0;
            DefinirFases();
            if (Application.isPlaying && UsaGuiaDeNivel && PuntoDeControlDeNivel.Consumir(gameObject.scene.name, out var punto) && punto.fase < fases.Count)
                Reanudar(punto);
            else
            {
                PuntoDeControlDeNivel.Olvidar();   // partida nueva: el punto de la anterior no vale
                EntrarEnFase();
            }
        }

        // REINTENTAR tras una derrota: se rehace el mundo de las fases cumplidas, la escuadra vuelve al lugar (viva y con municion llena) y sigue.
        public void Reanudar(PuntoDeControlDeNivel.Punto punto)
        {
            for (indice = 0; indice < punto.fase; indice++) (fases[indice].alRestaurar ?? fases[indice].alForzar)?.Invoke();
            ReubicarEscuadra(punto.posicion);
            Reloj = punto.reloj;   // el mejor tiempo cuenta la partida entera, no solo el ultimo intento
            AlReanudar(punto);
            EntrarEnFase();
            Avisar("PUNTO DE CONTROL", 3f);
        }

        protected virtual void AlReanudar(PuntoDeControlDeNivel.Punto punto) { }
        protected virtual void CompletarPunto(PuntoDeControlDeNivel.Punto punto) { }

        static void ReubicarEscuadra(Vector3 punto)
        {
            var todos = ActorRegistry.All;
            int n = 0;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (s == null || s.Team != TeamId.Player || s.Role == RoleType.Civilian) continue;
                var p = punto + new Vector3((n % 3 - 1) * 1.6f, 0f, -(n / 3) * 1.6f);
                n++;
                if (NavMesh.SamplePosition(p, out var hit, 3f, NavMesh.AllAreas)) p = hit.position;
                s.transform.position = p + Vector3.up * SoldierMotor.PivoteSobrePiso;
            }
            Physics.SyncTransforms();
        }

        void GuardarPunto()
        {
            if (!Application.isPlaying || !UsaGuiaDeNivel || indice <= 0 || FaseActual == null || FaseActual.sinPuntoDeControl) return;
            var d = PlayerInputDriver.Activo;
            var yo = d != null && d.Brain != null ? d.Brain.Current : null;
            if (yo == null) return;
            var pos = d.CurrentSeat.HasValue && d.Vehicle != null ? d.Vehicle.transform.position + Vector3.right * 3f : yo.transform.position - Vector3.up * SoldierMotor.PivoteSobrePiso;
            PuntoDeControlDeNivel.Guardar(gameObject.scene.name, TomarPunto(pos));
        }

        // Foto de la fase actual para REINTENTAR.
        public PuntoDeControlDeNivel.Punto TomarPunto(Vector3 posicion)
        {
            var punto = new PuntoDeControlDeNivel.Punto { fase = indice, posicion = posicion, reloj = Reloj };
            CompletarPunto(punto);
            return punto;
        }

        protected Fase AgregarFase(string clave, string texto, Func<Vector3> punto, Func<float, bool> cumplida)
        {
            var f = new Fase { clave = clave, texto = texto, punto = punto, cumplida = cumplida };
            fases.Add(f);
            return f;
        }

        // Todo asalto cierra con un remate: la reserva que sale cuando ya parece limpio.
        static readonly Especial[] Remate = { Especial.Ninguno, Especial.Dron, Especial.Ninguno, Especial.Fogonero, Especial.Ninguno };

        // Fase de asalto: limpiar un punto de enemigos (ver Asalto). El rombo senala al que quede.
        protected Fase FaseDeAsalto(string clave, string texto, Vector3 centro, params Especial[][] oleadas)
        {
            Asalto asalto = null;
            var conRemate = new List<Especial[]>(oleadas) { Remate }.ToArray();
            var f = AgregarFase(clave, texto, () => asalto != null ? asalto.Punto : centro, _ =>
            {
                if (asalto == null) return false;
                asalto.Tick();
                return asalto.Completo;
            });
            f.alEntrar = () => asalto = new Asalto("Enemigo_" + clave, centro, conRemate,
                (nombre, pos) => CrearEnemigo(nombre, pos, 180f, 160, centro), PosicionDelJugador);
            f.alForzar = () => { };
            return f;
        }

        static Vector3? PosicionDelJugador()
        {
            var d = PlayerInputDriver.Activo;
            var yo = d != null && d.Brain != null ? d.Brain.Current : null;
            return yo != null ? yo.transform.position : (Vector3?)null;
        }

        // Fase tipica: un soldado propio vivo llega a la zona.
        protected Fase FaseLlegar(string clave, string texto, ZonaDeObjetivo zona)
            => AgregarFase(clave, texto, () => zona != null ? zona.transform.position : transform.position, _ => zona != null && zona.HayAliado);

        public virtual void Tick(float dt)
        {
            if (!iniciado) Iniciar();
            if (Terminado) return;
            var outcome = GameOutcomeController.Activo;
            if (EstadoDePartida.Perdio || (outcome != null && outcome.IsShowing)) { Cerrar(false, "TODA LA ESCUADRA CAYO"); return; }

            Reloj += dt;
            AccionEnPantalla = false;
            SP.Ai.Goap.ActivadorGoap.Revisar(this, dt);
            if (UsaCaza) CazaDeEnemigos.Tick(dt);
            var f = FaseActual;
            if (f == null) return;
            if (f.cumplida != null && f.cumplida(dt)) { Avanzar(); return; }
            if (Terminado || f != FaseActual || f.limite <= 0f) return;
            TiempoRestante -= dt;
            if (TiempoRestante <= 0f) { Perder(f.motivoAlAgotar, CausaDeDerrota.TiempoAgotado); return; }
            // Con una accion de [E] en curso el reloj va corto: los dos fijos tienen que entrar en el mismo renglon.
            AvisoUnico.Fijo("nivel_reloj", (AccionEnPantalla ? "" : f.texto + " · ") + ProgresoDeNiveles.Formato(Mathf.Ceil(TiempoRestante)));
        }

        public void ForzarSiguiente()
        {
            Iniciar();
            if (Terminado) return;
            FaseActual?.alForzar?.Invoke();
            Avanzar();
        }

        // Cliente en red: pasa de fase sin completar nada (el mundo llega replicado).
        protected void SiguienteSinEfectos() => Avanzar();

        // Lo que agrega el nivel a la pantalla de resultado (null = nada).
        protected virtual string NotaDeVictoria => null;

        void Avanzar()
        {
            if (Terminado) return;
            indice++;
            if (indice >= fases.Count) Ganar();
            else EntrarEnFase();
        }

        void EntrarEnFase()
        {
            var f = FaseActual;
            if (f == null) return;
            AvisoUnico.Fijo("nivel_reloj", null);
            Avisar(f.texto, 4f);
            GameLog.Line($"[Nivel] Fase {Clave}: {f.texto}");
            GuardarPunto();
            f.alEntrar?.Invoke();
            TiempoRestante = f.limite;   // alEntrar puede haber fijado el limite
        }

        public void Ganar()
        {
            if (Terminado) return;
            indice = fases.Count;
            Cerrar(true, null);
            PuntoDeControlDeNivel.Olvidar();
            if (Application.isPlaying) ProgresoDeNiveles.Completar(IdDeProgreso, Reloj);
            // A01 (punto 12): el fondo verde liso no dejaba ver nada; queda la escena congelada detras de un velo.
            if (NotaDeVictoria != null) GameOutcomeController.NotaDeResultado = NotaDeVictoria;
            if (GameOutcomeController.Activo != null)
            {
                OcultarHud(RosterView.Activo, GameOutcomeController.Activo.transform);
                OcultarHud(WeaponStatusView.Activo, GameOutcomeController.Activo.transform);
                GameOutcomeController.Activo.ShowVictory(true, AlfaDeFondoDeVictoria);
            }
        }

        // Con el velo translucido el HUD se veia detras del resultado. Si la pantalla cuelga de ese mismo objeto, no se toca.
        static void OcultarHud(Component vista, Transform resultado)
        {
            if (vista == null || resultado.IsChildOf(vista.transform)) return;
            var g = vista.GetComponent<CanvasGroup>();
            if (g == null) g = vista.gameObject.AddComponent<CanvasGroup>();
            g.alpha = 0f;
        }

        public void Perder(string motivo, CausaDeDerrota causa = CausaDeDerrota.ObjetivoFallido)
        {
            if (Terminado) return;
            Cerrar(false, motivo);
            EstadoDePartida.RegistrarDerrotaExterna(causa);
            if (GameOutcomeController.Activo != null) GameOutcomeController.Activo.ShowDefeat(motivo);
        }

        // Fase 3: el nivel que lleva su propia cuenta (infectados, olas) fija aca el puntaje y las bajas del fin de partida
        // (SP.Metricas.Partida.FijarPuntaje) antes de que aparezca la pantalla de resultado.
        protected virtual void AntesDelResultado(bool victoria) { }

        void Cerrar(bool victoria, string motivo)
        {
            Terminado = true;
            Victoria = victoria;
            MotivoDeDerrota = motivo;
            AntesDelResultado(victoria);
            AvisoUnico.Fijo("nivel_reloj", null);
            GameLog.Line(victoria ? $"[Nivel] {ClaveDeNivel}: victoria" : $"[Nivel] {ClaveDeNivel}: derrota ({motivo})");
        }

        // Enemigos del arranque: esperan a que se cierre el briefing o a que el jugador pase la linea z (en las comprobaciones, ya).
        protected bool Despertar(float z)
        {
            if (!Application.isPlaying || Reloj >= SP.UI.BriefingDeNivel.Segundos) return true;
            var d = PlayerInputDriver.Activo;
            return d != null && d.Brain != null && d.Brain.Current != null && d.Brain.Current.transform.position.z > z;
        }

        protected static void Avisar(string mensaje, float segundos) => AvisoUnico.Mostrar(mensaje, segundos, new Color(1f, 0.9f, 0.4f), AvisoUnico.PrioridadAlta);

        // Marcador del plano (M_Inicio, M_Obj_1, ...); null si no existe.
        public Transform Marcador(string nombre)
        {
            if (raizMarcadores != null) foreach (Transform hijo in raizMarcadores) if (hijo.name == nombre) return hijo;
            return null;
        }

        // Alta de un enemigo en juego (mismos numeros que MisionDirector.CrearEnemigo). Con destino, avanza hacia alli.
        public Soldier CrearEnemigo(string nombre, Vector3 pos, float yaw = 180f, int vida = 180, Vector3? destino = null,
            SP.Tropa.ClaseDeTropa clase = SP.Tropa.ClaseDeTropa.SinDefinir)
        {
            var s = SP.Tropa.FabricaDeSoldados.Crear(new SP.Tropa.PedidoDeSoldado
            {
                Prefab = prefabEnemigo, Padre = raizEnemigos, Nombre = nombre, Bando = TeamId.Enemy, Clase = clase, Rol = RoleType.Enemy, Vida = vida,
                Punto = pos, Rumbo = Quaternion.Euler(0f, yaw, 0f), RadioDeMalla = 4f, Vision = 22f, Ataque = 13f,
            });
            if (s == null) return null;
            Dificultad.AjustarVida(s);
            if (s.Brain != null && destino.HasValue) s.Brain.SetPatrolRoute(new[] { destino.Value, pos });
            if (destino.HasValue) CazaDeEnemigos.Marcar(new[] { s });
            EnemigosCreados++;
            return s;
        }
    }
}
