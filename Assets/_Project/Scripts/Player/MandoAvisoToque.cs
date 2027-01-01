using System;
using System.Collections.Generic;
using UnityEngine;
using SP.Actors;
using SP.Ai;
using SP.Combat;
using SP.CameraSystem;
using SP.Core;
using SP.UI;
using SP.Vehicles;
using SP.Presentation;
using SP.Interaction;

namespace SP.Player
{
    // Interactuables cerca o en la mira, [Q] tocada y los textos de ayuda.
    sealed class MandoAvisoToque : MandoAvisoContexto
    {
        internal MandoAvisoToque(IMandoAviso mando) : base(mando) { }

        string AccionContextualDeQ(AimResult aim) => m.AccionContextualDeQ(aim);

        static readonly Collider[] cercanos = new Collider[128];

        internal IInteractable ObjetivoInteractuable()
        {
            var aim = UltimaMira;
            if (aim.HitTransform != null)
            {
                var enMira = aim.HitTransform.GetComponentInParent<IInteractable>();
                if (enMira != null && enMira.CanInteract(m.Mando)) return enMira;
            }

            if (Brain == null || Brain.Current == null) return null;
            var origen = Brain.Current.transform.position;
            int cuantos = Physics.OverlapSphereNonAlloc(origen, interactRadius, cercanos, ~0, QueryTriggerInteraction.Collide);
            IInteractable mejor = null;
            float mejorDist = float.MaxValue;
            for (int i = 0; i < cuantos; i++)
            {
                var c = cercanos[i];
                var it = c.GetComponentInParent<IInteractable>();
                if (it == null || !it.CanInteract(m.Mando)) continue;
                float d = Vector3.Distance(origen, c.transform.position);
                if (d < mejorDist) { mejorDist = d; mejor = it; }
            }
            return mejor;
        }

        // Prompt de UI consistente: "[Q] " + GetPrompt(). Se muestra desde el
        // mismo lugar que ya arma el texto de instrucciones (BuildFpsInstruction
        // lo puede anteponer llamando a esto).
        internal string PromptDeInteraccion()
        {
            var it = ObjetivoInteractuable();
            return it == null ? null : "[Q] " + it.GetPrompt(m.Mando);
        }

        float ultimoToqueQ = -99f;

        // Registra un toque de [Q]; devuelve true si este es el SEGUNDO seguido dentro de la ventana.
        bool EsDobleToqueDeQ()
        {
            float ahora = Time.unscaledTime;
            if (ahora - ultimoToqueQ <= VentanaDobleToque) { ultimoToqueQ = -99f; return true; }
            ultimoToqueQ = ahora;
            return false;
        }

        Soldier ultimoEnemigoApuntado;
        float ultimoEnemigoEn = -99f;
        float ultimoToqueDeQEn = -99f;
        internal Soldier UltimoEnemigoApuntado => ultimoEnemigoApuntado;

        internal void RecordarEnemigoApuntado(AimResult r)
        {
            if (r.Type != AimTargetType.Enemy || r.Soldier == null) return;
            ultimoEnemigoApuntado = r.Soldier;
            ultimoEnemigoEn = Time.unscaledTime;
        }

        // Para los checks y el codigo de prueba: simula que se apunto a este enemigo hace 'haceSegundos'.
        internal void RecordarEnemigoApuntadoHace(Soldier s, float haceSegundos)
        {
            ultimoEnemigoApuntado = s;
            ultimoEnemigoEn = Time.unscaledTime - haceSegundos;
        }

        // Si lo apuntado ahora es "nada" (None/Ground/Cubrirse/Obstacle; NO aliados, caidos ni interactuables) y hace <= MargenDeQ
        // se apuntaba a un enemigo que sigue vivo, devuelve ESE enemigo como si se lo estuviera apuntando. 'consumir' lo olvida,
        // asi un segundo Q no lo vuelve a atacar.
        internal AimResult ConMargenDeQ(AimResult aim, bool consumir)
        {
            if (ultimoEnemigoApuntado == null) return aim;
            bool nada = aim.Type == AimTargetType.None || aim.Type == AimTargetType.Ground || aim.Type == AimTargetType.Cubrirse || aim.Type == AimTargetType.Obstacle;
            bool vigente = Time.unscaledTime - ultimoEnemigoEn <= MargenDeQ;
            var e = ultimoEnemigoApuntado;
            if (!nada || !vigente || e.Health == null || !e.Health.IsAlive || !e.gameObject.activeInHierarchy) return aim;
            if (consumir) ultimoEnemigoApuntado = null;
            return new AimResult { Type = AimTargetType.Enemy, Soldier = e, Point = e.transform.position, HitTransform = e.transform };
        }

        internal void AccionRapidaDeQ()
        {
            UltimaAccionRapida = null;
            var aim = aimCongelado ?? ultimoResultadoDeMira;
            // El margen solo vale para un toque SIMPLE: si el toque anterior fue hace menos de VentanaDobleToque es el doble toque
            // de SIGANME y manda la mira real (terreno = seguir), no el enemigo de hace un instante.
            bool toqueSimple = Time.unscaledTime - ultimoToqueDeQEn > VentanaDobleToque;
            ultimoToqueDeQEn = Time.unscaledTime;
            if (toqueSimple) aim = ConMargenDeQ(aim, true);
            UltimaAccionRapida = AccionContextualDeQ(aim);
            SesionLog.Evento(System.FormattableString.Invariant($"Q CONTEXTUAL: {UltimaAccionRapida ?? "(nada)"} · apuntando a {aim.Type}{(aim.Soldier != null ? ":" + aim.Soldier.DisplayName : "")} en ({aim.Point.x:0.0},{aim.Point.z:0.0})"));
            if (UltimaAccionRapida == null && EsDobleToqueDeQ() && SeguirTodosSiOSi() > 0) UltimaAccionRapida = "SEGUIR TODOS";
        }

        // Llamado desde el TAP de [Q] (ResolverGestoDeQ). Devuelve true si
        // encontro y ejecuto un interactuable -- en ese caso el llamador NO debe
        // hacer tambien el comportamiento previo (ciclar aliado / radial).
        internal bool TryInteractuarConMira()
        {
            var it = ObjetivoInteractuable();
            if (it == null) return false;
            it.Interact(m.Mando);
            return true;
        }

        float ayudaDelRadialVista;
        internal string SufijoDelRadial(bool seMuestra)
        {
            if (!seMuestra || ayudaDelRadialVista >= SegundosConAyudaDelRadial) return "";
            ayudaDelRadialVista += Time.deltaTime;
            return "  ·  [Q] mantener: radial de órdenes";
        }

        internal string BuildFpsInstruction(AimResult result)
        {
            // Pedido: "cuando apuntas a un aliado o enemigo te aparece una descripcion: quiero que no este" y "mucha menos UI". Al apuntar a
            // aliados, enemigos, vehiculos, obstaculos o el piso ya no sale texto; solo lo que cambia lo que hacés (torreta fija, caido).
            switch (result.Type)
            {
                case AimTargetType.Ally:
                case AimTargetType.Enemy:
                case AimTargetType.Vehicle:
                case AimTargetType.Cubrirse:
                case AimTargetType.Obstacle:
                case AimTargetType.Ground:
                    return "";
                case AimTargetType.Torreta:
                    return "[E] AMETRALLADORA FIJA";
                case AimTargetType.Caido:
                    return "[E] MANTENER 5 s: REANIMAR";
                default:
                    // Los atajos basicos solo al arrancar (despues estan en pausa > controles).
                    // Pulido: sin barra de atajos al arrancar (estan en pausa > controles y el tutorial los ensena).
                    return "";
            }
        }
    }
}
