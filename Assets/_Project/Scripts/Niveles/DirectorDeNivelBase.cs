using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Mision;
using SP.Operacion;
using SP.Presentation;
using SP.UI;

namespace SP.Niveles
{
    // Maquina de fases de un nivel nuevo. El director concreto solo declara sus fases en DefinirFases().
    // La derrota por escuadra caida ya la resuelve EstadoDePartida (WorldSimulationDriver): aqui solo se registra el final.
    public abstract class DirectorDeNivelBase : MonoBehaviour, IGuiaDeNivel
    {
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

        protected abstract string ClaveDeNivel { get; }
        protected abstract int IdDeProgreso { get; }
        protected abstract void DefinirFases();
        protected virtual bool UsaCaza => true;   // Dominio no: la caza le sacaba los defensores al comandante rival
        protected virtual CausaDeDerrota CausaAlPerder => CausaDeDerrota.TiempoAgotado;

        public string Clave => ClaveDeNivel + "/" + (FaseActual != null ? FaseActual.clave : Terminado ? (Victoria ? "victoria" : "derrota") : "?");
        public int FaseCruda => indice;
        public string TextoObjetivo => FaseActual != null ? FaseActual.texto : "";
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

        protected virtual void Start() => Iniciar();
        protected virtual void Update() => Tick(Time.deltaTime);

        public void Iniciar()
        {
            if (iniciado) return;
            iniciado = true;
            GuiaDeNivel.Registrar(this);
            EstadoDePartida.Reiniciar();   // tras un REINTENTAR no debe quedar la derrota anterior
            CazaDeEnemigos.Reiniciar();
            fases.Clear();
            indice = 0;
            DefinirFases();
            EntrarEnFase();
        }

        protected Fase AgregarFase(string clave, string texto, Func<Vector3> punto, Func<float, bool> cumplida)
        {
            var f = new Fase { clave = clave, texto = texto, punto = punto, cumplida = cumplida };
            fases.Add(f);
            return f;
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
            if (UsaCaza) CazaDeEnemigos.Tick(dt);
            var f = FaseActual;
            if (f == null) return;
            if (f.cumplida != null && f.cumplida(dt)) { Avanzar(); return; }
            if (Terminado || f != FaseActual || f.limite <= 0f) return;
            TiempoRestante -= dt;
            if (TiempoRestante <= 0f) { Perder(f.motivoAlAgotar); return; }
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
            f.alEntrar?.Invoke();
            TiempoRestante = f.limite;   // alEntrar puede haber fijado el limite
        }

        public void Ganar()
        {
            if (Terminado) return;
            indice = fases.Count;
            Cerrar(true, null);
            if (Application.isPlaying) ProgresoDeNiveles.Completar(IdDeProgreso, Reloj);
            if (GameOutcomeController.Activo != null) GameOutcomeController.Activo.ShowVictory();
        }

        public void Perder(string motivo)
        {
            if (Terminado) return;
            Cerrar(false, motivo);
            EstadoDePartida.RegistrarDerrotaExterna(CausaAlPerder);
            if (GameOutcomeController.Activo != null) GameOutcomeController.Activo.ShowDefeat(motivo);
        }

        void Cerrar(bool victoria, string motivo)
        {
            Terminado = true;
            Victoria = victoria;
            MotivoDeDerrota = motivo;
            AvisoUnico.Fijo("nivel_reloj", null);
            GameLog.Line(victoria ? $"[Nivel] {ClaveDeNivel}: victoria" : $"[Nivel] {ClaveDeNivel}: derrota ({motivo})");
        }

        protected static void Avisar(string mensaje, float segundos) => AvisoUnico.Mostrar(mensaje, segundos, new Color(1f, 0.9f, 0.4f), AvisoUnico.PrioridadAlta);

        // Marcador del plano (M_Inicio, M_Obj_1, ...); null si no existe.
        public Transform Marcador(string nombre)
        {
            if (raizMarcadores != null) foreach (Transform hijo in raizMarcadores) if (hijo.name == nombre) return hijo;
            return null;
        }

        // Alta de un enemigo en juego (mismos numeros que MisionDirector.CrearEnemigo). Con destino, avanza hacia alli.
        public Soldier CrearEnemigo(string nombre, Vector3 pos, float yaw = 180f, int vida = 180, Vector3? destino = null)
        {
            if (prefabEnemigo == null) return null;
            if (NavMesh.SamplePosition(pos, out var hit, 4f, NavMesh.AllAreas)) pos = hit.position;
            var go = Instantiate(prefabEnemigo, pos + Vector3.up * 0.8f, Quaternion.Euler(0f, yaw, 0f), raizEnemigos);
            go.name = nombre;
            var s = go.GetComponent<Soldier>();
            if (s == null) { Destroy(go); return null; }
            s.Configure(nombre, TeamId.Enemy, RoleType.Enemy, vida);
            s.Bootstrap();
            ApoyoEnElPiso.Apoyar(go.transform);
            if (s.Weapon != null && ProjectilePool.Activo != null) s.Weapon.SetPool(ProjectilePool.Activo);
            Dificultad.AjustarVida(s);
            if (s.Brain != null)
            {
                s.Brain.ConfigurarAlcances(22f, 13f);
                s.Brain.ReactivarNavegacion();
                if (destino.HasValue) s.Brain.SetPatrolRoute(new[] { destino.Value, pos });
            }
            if (destino.HasValue) CazaDeEnemigos.Marcar(new[] { s });
            EnemigosCreados++;
            return s;
        }
    }
}
