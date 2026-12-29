using System;
using UnityEngine;
using SP.Actors;
using SP.Ai;
using SP.Core;

namespace SP.Player
{
    // Ronda 13 (puntos 1 y 8): UNICO camino para revivir a un soldado caido. Lo usan la tecla [E], la habilidad del
    // medico ([Ctrl]), PedidoDeCuracion (orden de reanimar y reanimacion automatica en calma), RescateAutomatico y el
    // EstadoDePartida. Ver AiBrain.Revivir.cs: reponer solo la vida dejaba el cerebro con el estado de antes de morir.
    public static class Reanimacion
    {
        // Lo escuchan SelectionController (devuelve al revivido a la seleccion de RTS) y la presentacion.
        public static event Action<Soldier> Revivido;

        // Fase zombis: caida y reanimacion se consultan aca, sin PlayerInputDriver (sirve para cualquier jugador o bot).
        public static bool EstaCaido(Soldier s) =>
            s != null && s.Role != SP.Combat.RoleType.Civilian && s.Health != null && !s.Health.IsAlive && !s.Health.MuerteDefinitiva && s.gameObject.activeInHierarchy;

        // El caido del mismo bando mas cercano a 'yo' dentro de 'radio' metros (null si no hay). 'filtro' opcional.
        public static Soldier CaidoMasCercano(Soldier yo, float radio, Predicate<Soldier> filtro = null)
        {
            if (yo == null) return null;
            Soldier mejor = null;
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (s == yo || !EstaCaido(s) || s.Team != yo.Team || (filtro != null && !filtro(s))) continue;
                float d = Vector3.Distance(yo.transform.position, s.transform.position);
                if (d <= radio) { radio = d; mejor = s; }
            }
            return mejor;
        }

        // fraccionDeVida 1 = vida completa (lo normal). Devuelve false si no habia nadie caido que revivir.
        public static bool Ejecutar(Soldier caido, float fraccionDeVida = 1f)
        {
            if (caido == null || caido.Health == null || caido.Health.IsAlive || caido.Health.MuerteDefinitiva) return false;
            if (SP.Red.Sesion.EnRed && SP.Red.CoopDeCampana.PedirRevivir(caido)) return false;   // invitado: lo hace el anfitrion

            // WP11: antes era Initialize(id, vida): con fraccion < 1 (la escuadra revive "a mitad de vida") el MAXIMO quedaba partido a la mitad
            // para siempre (50 de 50 en lugar de 50 de 100). Se reinicia con el maximo y recien despues se baja la vida actual.
            int max = caido.Health.MaxHealth;
            int vida = Mathf.Max(1, Mathf.RoundToInt(max * Mathf.Clamp01(fraccionDeVida)));
            caido.Health.Initialize(caido.Id, max);
            caido.RestoDeCaida = -1f;
            if (vida < max) caido.Health.RestaurarVida(vida);
            caido.Motor.ResetMotionState();
            caido.SetBodyVisible(true);

            // Bug #230/#231 ("se entierran al ser revividos"): al morir el pivote baja a y=0 (collider apagado) y el revivido quedaba con la
            // base del collider 0,8 m bajo el piso. Se enciende el collider y se lo apoya de nuevo en el piso (ignora cuerpos y triggers).
            var colRevivido = caido.GetComponent<Collider>();
            if (colRevivido != null && !colRevivido.enabled) colRevivido.enabled = true;
            ApoyoEnElPiso.Apoyar(caido.transform);

            // El cuerpo que el jugador manejaba al morir sigue "poseido" mientras la camara esta en RTS o en otro soldado:
            // se suelta para que la IA vuelva a obedecer. Si el jugador lo sigue manejando en primera persona (camara de
            // muerte, se vuelve a FPS solo) se conserva.
            var brain = caido.Brain;
            if (brain != null)
            {
                bool loManejaEnFps = AjustesDeEscuadra.Lider == caido;
                bool soltar = brain.IsPossessedByPlayer && !loManejaEnFps && !SP.Red.CampanaEnRed.EsDeOtroJugador(caido) && caido.gameObject.activeInHierarchy;
                brain.ResetearTrasRevivir(soltar);
            }

            Revivido?.Invoke(caido);
            return true;
        }
    }
}
