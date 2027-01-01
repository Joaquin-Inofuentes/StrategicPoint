using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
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
    // [E] mantenido segun la clase: el medico cura o reanima; asalto y francotirador afinan la punteria.
    sealed class MandoAPieHabilidad : MandoAPieContexto
    {
        readonly MandoAPieRevivir revivir;
        internal MandoAPieHabilidad(IMandoAPie mando, MandoAPieRevivir revivirParte) : base(mando) { revivir = revivirParte; }
        Soldier FindNearestDownedAlly() => revivir.FindNearestDownedAlly();
        bool TryRevivir(Soldier caido, bool sostenidoLoSuficiente) => revivir.TryRevivir(caido, sostenidoLoSuficiente);
        void MostrarEngranajeDeRevivir(float progreso01) => revivir.MostrarEngranajeDeRevivir(progreso01);

        float medicoAccionSegundos;
        float enfoqueSostenidoSegundos;
        float curacionAcumulada;
        CirculoDeProgreso circuloEnfoque;

        static readonly Color EnfoqueFondo = new Color(0f, 0f, 0f, 0.4f);
        static readonly Color EnfoqueRelleno = new Color(0.95f, 0.85f, 0.3f);

        internal void ActualizarHabilidadDeClase(AimResult result, bool ctrlSostenido, bool moviendoseMucho)
        {
            if (Brain.Current == null) return;

            switch (Brain.Current.Role)
            {
                case RoleType.Medic:
                    // #271: el medico NO cura ni revive por pasiva al agacharse cerca de alguien: solo con [E] MANTENIDO (accion pedida).
                    ActualizarHabilidadMedico(result, KeyBindings.IsHeld(KeyBindings.Interactuar, SostenerParaEspecial));
                    break;
                case RoleType.Assault:
                case RoleType.Sniper:
                    ActualizarEnfoquePrecision(result, ctrlSostenido, moviendoseMucho);
                    break;
                default:
                    // Cualquier otra clase (Flanker, etc.): sin habilidad de
                    // [Ctrl] todavia -- se asegura que no quede un enfoque
                    // viejo pegado si el jugador cambio de soldado.
                    Brain.Current.Weapon.SetEnfoque(0f);
                    if (circuloEnfoque != null) circuloEnfoque.SetVisible(false);
                    break;
            }
        }

        // --- Medico: curar / reanimar con [Ctrl] ---------------------
        float ultimoAvisoSinHeridos = -10f;
        void ActualizarHabilidadMedico(AimResult result, bool ctrlSostenido)
        {
            // Prioridad al caido, igual que el [E] generico de arriba: un
            // companero muerto importa mas que uno solo herido.
            var caido = result.Type == AimTargetType.Caido ? result.Soldier : FindNearestDownedAlly();
            if (caido != null)
            {
                if (!ctrlSostenido)
                {
                    medicoAccionSegundos = 0f;
                    if (circuloEnfoque != null) circuloEnfoque.SetVisible(false);
                    return;
                }
                // Ronda 13 (T5): cuenta desde que se apreta [E] (como el engranaje de UpdateRevivalHold), no 0,5 s despues.
                medicoAccionSegundos = Mathf.Max(medicoAccionSegundos + Time.deltaTime, KeyBindings.HeldSeconds(KeyBindings.Interactuar));
                MostrarEngranajeDeRevivir(Mathf.Clamp01(medicoAccionSegundos / TiempoDeReanimarMedico));
                AccionesEnCurso.Reportar(Brain.Current, "REVIVIENDO", caido.transform.position, medicoAccionSegundos / TiempoDeReanimarMedico, TiempoDeReanimarMedico - medicoAccionSegundos, caido.transform);   // ronda 13 (puntos 2 y 3)
                SetInstructionText("");
                if (medicoAccionSegundos >= TiempoDeReanimarMedico && TryRevivir(caido, true))
                {
                    medicoAccionSegundos = 0f;
                    EngranajeDeRevivir.Ocultar();
                    Feedback.Visual($"{caido.DisplayName} REANIMADO", caido.transform.position, Feedback.Ok, aviso: true, pulso: true);   // el sonido y los anillos los pone FeedbackDeRevivir (bug #089)
                }
                return;
            }

            // Sin caido a mano: si hay un herido (con vida pero no al
            // maximo) cerca o en la mira, se lo cura mientras se sostiene
            // [Ctrl]. En la mira tiene prioridad sobre el mas cercano --
            // apuntarle a proposito a un herido especifico entre varios.
            Soldier herido = (result.Type == AimTargetType.Ally && Herido(result.Soldier)) ? result.Soldier : FindNearestWoundedAlly();
            if (herido != null && ctrlSostenido)
            {
                medicoAccionSegundos = 0f;
                curacionAcumulada += CuracionMedicoPorSegundo * Time.deltaTime;
                int entero = Mathf.FloorToInt(curacionAcumulada);
                if (entero > 0)
                {
                    herido.Health.Heal(entero);
                    curacionAcumulada -= entero;
                }
                float frac = herido.Health.MaxHealth > 0 ? (float)herido.Health.Current / herido.Health.MaxHealth : 1f;
                MostrarCirculoEnfoque(Mathf.Clamp01(frac));
                AccionesEnCurso.Reportar(Brain.Current, "CURANDO", herido.transform.position, frac, (herido.Health.MaxHealth - herido.Health.Current) / CuracionMedicoPorSegundo, herido.transform);   // ronda 13 (puntos 2 y 3)
                SetInstructionText($"[E mantenido] Curando a {herido.DisplayName}...");
                if (herido.Health.Current >= herido.Health.MaxHealth)
                {
                    if (circuloEnfoque != null) circuloEnfoque.SetVisible(false);
                    Feedback.Accion(SfxKind.HealDone, $"{herido.DisplayName} CURADO", herido.transform.position, Feedback.Ok, aviso: true, pulso: false, volumen: 0.7f);
                }
                return;
            }

            // Gap de feedback: [E] al apretarse sin nadie herido ni caido cerca no respondia nada.
            // (ctrlSostenido ya es [E] mantenido, asi que se avisa una vez por mantenida, con 1,5 s de pausa).
            if (herido == null && ctrlSostenido && Time.time - ultimoAvisoSinHeridos > 1.5f) { ultimoAvisoSinHeridos = Time.time; RejectOrder("NADIE HERIDO CERCA"); }
            medicoAccionSegundos = 0f;
            curacionAcumulada = 0f;
            if (circuloEnfoque != null) circuloEnfoque.SetVisible(false);
        }

        // Aliado vivo pero no al maximo de vida, mas cercano -- mismo patron que FindNearestDownedAlly.
        Soldier FindNearestWoundedAlly()
        {
            if (Brain.Current == null) return null;
            Soldier best = null;
            float bestDist = interactRadius;
            var yo = Brain.Current;
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (s == null || s == yo || s.Team != yo.Team || s.Role == RoleType.Civilian || !s.gameObject.activeInHierarchy || !Herido(s)) continue;   // P7: tambien milicianos
                float d = Vector3.Distance(yo.transform.position, s.transform.position);
                if (d <= bestDist) { bestDist = d; best = s; }
            }
            return best;
        }

        // --- Asalto / Explosivos / Francotirador: punteria fina con [Ctrl] ---
        void ActualizarEnfoquePrecision(AimResult result, bool ctrlSostenido, bool moviendoseMucho)
        {
            // "apuntando" = el mismo ADS de siempre (click derecho sostenido, Rig.EstaConZoom).
            bool apuntando = Rig != null && Rig.EstaConZoom;
            bool activo = ctrlSostenido && apuntando && !moviendoseMucho;

            enfoqueSostenidoSegundos = activo
                ? Mathf.Min(TiempoDeEnfoqueMax, enfoqueSostenidoSegundos + Time.deltaTime)
                : 0f;

            float progreso01 = Mathf.Clamp01(enfoqueSostenidoSegundos / TiempoDeEnfoqueMax);
            Brain.Current.Weapon.SetEnfoque(progreso01);

            if (activo && progreso01 > 0.01f)
            {
                MostrarCirculoEnfoque(progreso01);
                // Ronda 13 (puntos 2 y 3): el "interactuable" del francotirador / asalto es lo que tiene en la mira.
                var puntoDeMira = result.Type != AimTargetType.None ? result.Point : Brain.Current.transform.position + Brain.Current.transform.forward * 6f;
                AccionesEnCurso.Reportar(Brain.Current, "AFINANDO PUNTERIA", puntoDeMira, progreso01, TiempoDeEnfoqueMax - enfoqueSostenidoSegundos, result.HitTransform);
                SetInstructionText(progreso01 >= 0.999f ? "[E mantenido] Punteria maxima" : "[E mantenido] Afinando la punteria...");
            }
            else if (circuloEnfoque != null) circuloEnfoque.SetVisible(false);
        }

        void MostrarCirculoEnfoque(float progreso01)
        {
            if (circuloEnfoque == null)
            {
                var canvasRoot = AimUiRef != null ? AimUiRef.transform.parent : null;
                if (canvasRoot == null) return;
                circuloEnfoque = CirculoDeProgreso.Construir(canvasRoot, 46f, EnfoqueFondo, EnfoqueRelleno);
                circuloEnfoque.gameObject.name = "CirculoEnfoque";
                var rt = (RectTransform)circuloEnfoque.transform;
                // Mismo anclaje vertical que el circulo de revivir pero del
                // otro lado del centro, para no superponerse si algun dia
                // coinciden en pantalla (dos jugadores distintos, replay, etc.).
                rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.24f);
                rt.anchoredPosition = Vector2.zero;
            }
            circuloEnfoque.SetVisible(true);
            circuloEnfoque.SetProgreso(progreso01);
        }
    }
}
