using UnityEngine;
using SP.Presentation;
using static SP.CameraSystem.CameraRig;

namespace SP.CameraSystem
{
    // Vista tactica: entrar y salir, guardar el encuadre, orbitar y acotar al mapa.
    internal sealed class CameraRigVista : CameraRigContexto
    {
        readonly CameraRigTransicion transicion;

        internal CameraRigVista(CameraRig m, CameraRigTransicion transicion) : base(m)
        { this.transicion = transicion; }

        void CancelTransition() => transicion.CancelTransition();

        // Orbita la camara RTS alrededor del punto del suelo que esta en el CENTRO de la pantalla
        // (rtsFocusPoint): el giro cambia el yaw y la inclinacion sube/baja la camara sobre esa
        // esfera. La distancia al foco se conserva (la altura se recalcula), asi el punto central
        // no se corre ni se acerca/aleja mientras se orbita.
        internal void OrbitarRts(float deltaYaw, float deltaInclinacion)
        {
            rtsYaw += deltaYaw;
            float inclinacion = rtsInclinacionAdelante;
            float distancia = rtsCurrentHeight / Mathf.Max(0.05f, Mathf.Cos(inclinacion * Mathf.Deg2Rad));
            inclinacion = Mathf.Clamp(inclinacion + deltaInclinacion, InclinacionOrbitaMin, InclinacionOrbitaMax);
            rtsInclinacionAdelante = inclinacion;
            float altura = Mathf.Clamp(distancia * Mathf.Cos(inclinacion * Mathf.Deg2Rad), rtsMinHeight, AlturaMaximaRts);
            rtsCurrentHeight = altura;
            rtsTargetHeight = altura;
        }

        internal void MostrarRutas(bool visibles)
        {
            if (rutasVisibles == visibles) return;
            rutasVisibles = visibles;
            AplicarRutasEnCamara();
        }

        internal void AplicarRutasEnCamara()
        {
            if (cam == null) return;
            int layer = LayerMask.NameToLayer(PatrolRouteLine.LayerName);
            if (layer < 0) return;
            if (rutasVisibles && verEsferasDeWaypoints) cam.cullingMask |= (1 << layer);
            else cam.cullingMask &= ~(1 << layer);
        }

        // Deriva la posicion de la camara a partir de DONDE mira (foco en
        // el suelo) y de QUE TAN ALTO esta -- inverso de "la camara esta en
        // (x,height,z) mirando con rtsLookEuler, ¿que punto del suelo cae
        // en el centro de pantalla?". Con picado puro (90°) la camara vive
        // justo encima del foco; con picado angulado (el caso real ahora)
        // tiene que vivir ademas retrasada en Z, si no el foco queda
        // arriba/abajo del centro de la pantalla en vez de en el medio.
        // #90: altura del piso sobre el que mira la camara RTS: 0, salvo en la AZOTEA de la mansion (el soldado activo esta en el techo y el foco cae sobre el edificio).
        internal float PisoRtsBajoElFoco()
        {
            if (SP.Core.SueloDeTerreno.Activo != null) return SP.Core.SueloDeTerreno.Activo.Altura(rtsFocusPoint);
            if (!SP.Operacion.MansionGeometria.Dentro(rtsFocusPoint, 0f)) return 0f;
            var d = SP.Player.PlayerInputDriver.Activo; var s = d != null && d.Brain != null ? d.Brain.Current : null;
            if (s == null) return 0f;
            float techo = SP.Operacion.MansionGeometria.Nivel(3);
            return s.transform.position.y - 0.8f >= techo - 1f ? techo : 0f;
        }

        internal Vector3 RtsCameraPositionFor(Vector3 focus, float height)
        {
            Vector3 forward = Quaternion.Euler(RtsLookEuler) * Vector3.forward;
            float descenso = -forward.y; // positivo: cuanto mira hacia abajo
            if (descenso < 0.01f) return focus + Vector3.up * height; // picado casi nulo: evita dividir por ~0
            float t = height / descenso;
            return focus - forward * t;
        }

        internal void SetMode(ControlMode mode, Vector3? rtsFallbackCenter = null)
        {
            if (RtsForzado && mode == ControlMode.Fps && Mode == ControlMode.Rts) return;
            adsBlend = 0f;   // al cambiar de vista se pierde el encuadre de mira: no se arrastra un apuntado colgado
            bool wasRts = Mode == ControlMode.Rts;
            bool goingToRts = mode == ControlMode.Rts;

            // Guardar la vista RTS justo antes de dejarla, no al entrar:
            // es la unica forma de capturar el ultimo estado real (paneo,
            // zoom) que el jugador dejo, en vez de un valor viejo.
            if (wasRts && !goingToRts)
            {
                savedRtsFocus = rtsFocusPoint;
                savedRtsHeight = rtsCurrentHeight;
                savedRtsYaw = rtsYaw;
                savedRtsInclinacion = rtsInclinacionAdelante;
            }

            Mode = mode;
            // Volver a FPS con el FOV que habia quedado a mitad de zoom de
            // RTS (o viceversa) se veria como un salto -- cada modo arranca
            // con su FOV de reposo, y el lerp de LateUpdate (solo en FPS)
            // se encarga de la mirilla desde ahi.
            if (cam != null) cam.fieldOfView = normalFov;

            SP.UI.CapasDeHud.ActivarModo(mode);

            // BUG REAL encontrado jugando: el [TAB] normal (el 99% de las
            // veces que se entra a RTS) llama ToggleMode()/SetMode(mode) SIN
            // fallback -- antes esta condicion exigia rtsFallbackCenter.HasValue
            // para hacer CUALQUIER cosa, asi que en ese camino la camara nunca
            // tocaba posicion NI rotacion: se quedaba con rtsFocusPoint=(0,0,0)
            // y rtsCurrentHeight=0 (los defaults de C#, nunca inicializados en
            // Awake/OnEnable), y LateUpdate la mandaba a esa altura 0 en el
            // origen del mundo mirando para donde la habia dejado FPS -- la
            // camara terminaba enterrada en el piso mirando al cielo (el
            // "tunel de estrellas" que se ve en RTS). Ahora SIEMPRE se llama
            // a RestoreOrSetRtsView, con el fallback explicito si lo hay o la
            // posicion actual de la camara si no -- y esa funcion ya sabe
            // preferir la vista RTS guardada de la sesion si existe.
            if (goingToRts && !wasRts)
                RestoreOrSetRtsView(rtsFallbackCenter ?? transform.position);
        }

        // Si hay una vista RTS guardada, la restaura en vez de recentrar
        // en `center`. Se usa en vez de llamar a SetRtsView directo desde
        // los puntos que alternan modo, para que "volver a RTS" y
        // "entrar a RTS por primera vez o tras la muerte" puedan pedir
        // explicitamente cual de las dos quieren.
        internal void RestoreOrSetRtsView(Vector3 fallbackCenter)
        {
            CancelTransition();
            if (savedRtsFocus.HasValue && savedRtsHeight > 0f)
            {
                rtsFocusPoint = savedRtsFocus.Value;
                rtsCurrentHeight = savedRtsHeight;
                rtsTargetHeight = savedRtsHeight;
                rtsYaw = savedRtsYaw;
                if (savedRtsInclinacion >= 0f) rtsInclinacionAdelante = savedRtsInclinacion;
                transform.rotation = Quaternion.Euler(RtsLookEuler);
                transform.position = RtsCameraPositionFor(rtsFocusPoint, rtsCurrentHeight);
                // El objetivo de paneo suavizado debe re-sincronizarse con
                // el foco recien restaurado -- si no, el primer Pan()
                // arrancaria el lerp desde donde haya quedado el objetivo
                // de la sesion RTS anterior (o de FPS), un salto visible.
                panTargetInitialized = false;
            }
            else if (!AplicarPoseInicialRts())
            {
                SetRtsView(fallbackCenter);
            }
        }

        // Primera entrada a RTS: si hay marcador de pose inicial, la camara nace donde el jugador lo puso.
        // Devuelve false (y no toca nada) si esta apagado, no hay marcador o ya se uso una vez.
        bool AplicarPoseInicialRts()
        {
            if (poseInicialRtsConsumida || !usarPoseInicialRts || rtsPoseInicial == null) return false;
            poseInicialRtsConsumida = true;

            Vector3 pos = rtsPoseInicial.position;
            Vector3 euler = rtsPoseInicial.eulerAngles;
            rtsInclinacionAdelante = Mathf.Clamp(90f - Mathf.DeltaAngle(0f, euler.x), 0f, 75f);
            rtsYaw = euler.y;

            float altura = Mathf.Clamp(pos.y, rtsMinHeight, AlturaMaximaRts);
            Vector3 forward = Quaternion.Euler(RtsLookEuler) * Vector3.forward;
            float descenso = -forward.y;
            // El foco es donde el rayo de la camara toca el suelo; si la pose no mira hacia abajo, el punto de abajo.
            Vector3 foco = descenso > 0.01f ? pos + forward * (pos.y / descenso) : new Vector3(pos.x, 0f, pos.z);
            foco = new Vector3(foco.x, 0f, foco.z);
            AcotarAlMapa(ref foco);

            CancelTransition();
            rtsFocusPoint = foco;
            rtsCurrentHeight = altura;
            rtsTargetHeight = altura;
            transform.rotation = Quaternion.Euler(RtsLookEuler);
            transform.position = RtsCameraPositionFor(rtsFocusPoint, rtsCurrentHeight);
            panTargetInitialized = false;
            return true;
        }

        // Muestra en el editor de donde va a salir la camara RTS (frustum del marcador).
        internal void OnDrawGizmosSelected()
        {
            if (rtsPoseInicial == null || !usarPoseInicialRts) return;
            Gizmos.color = new Color(1f, 0.85f, 0.2f, 1f);
            Gizmos.matrix = Matrix4x4.TRS(rtsPoseInicial.position, rtsPoseInicial.rotation, Vector3.one);
            Gizmos.DrawFrustum(Vector3.zero, normalFov, 25f, 0.3f, 16f / 9f);
            Gizmos.matrix = Matrix4x4.identity;
        }

        // Bug #049: "siempre que cambie de FPS a RTS deberia estar centrado entre los 3". Conserva el zoom, el giro y la
        // inclinacion que el jugador dejo, pero el foco pasa al centro de la escuadra, con altura suficiente para que entren
        // todos (radio = el soldado mas alejado del centro).
        internal void CentrarRtsEn(Vector3 foco, float radio)
        {
            if (Mode != ControlMode.Rts) return;
            CancelTransition();
            foco = new Vector3(foco.x, 0f, foco.z);
            AcotarAlMapa(ref foco);
            rtsFocusPoint = foco;
            float altura = Mathf.Clamp(Mathf.Max(rtsCurrentHeight, radio * 2.4f + 18f), rtsMinHeight, AlturaMaximaRts);
            rtsCurrentHeight = altura;
            rtsTargetHeight = altura;
            transform.rotation = Quaternion.Euler(RtsLookEuler);
            transform.position = RtsCameraPositionFor(rtsFocusPoint, rtsCurrentHeight);
            panTargetInitialized = false;
        }

        internal void SetRtsView(Vector3 center)
        {
            CancelTransition();
            rtsFocusPoint = new Vector3(center.x, 0f, center.z);
            rtsCurrentHeight = rtsHeight;
            rtsTargetHeight = rtsHeight;
            transform.rotation = Quaternion.Euler(RtsLookEuler);
            transform.position = RtsCameraPositionFor(rtsFocusPoint, rtsCurrentHeight);
            panTargetInitialized = false;
        }

        // BUG REAL: el limite era un cuadrado fijo de +-mapHalfExtent (90)
        // centrado en el ORIGEN, y el terreno de esta escena no es ni
        // cuadrado ni esta centrado ahi: mide 58 x 160 y su centro cae en
        // (4.4, 57.7). O sea que la camara podia irse 60 metros fuera del
        // piso por el oeste -- pantalla vacia, sin nada con que orientarse
        // para volver -- y en cambio se frenaba 47 metros ANTES del borde
        // norte, que si es terreno jugable.
        //
        // Ahora se acota al terreno de verdad, medido por NavService desde
        // los colliders de la escena. El campo serializado queda como
        // respaldo para una escena sin colliders.

        internal void AcotarAlMapa(ref Vector3 punto)
        {
            if (LimiteDePaneoRts.HasValue)
            {
                var r = LimiteDePaneoRts.Value;
                punto.x = Mathf.Clamp(punto.x, r.xMin, r.xMax);
                punto.z = Mathf.Clamp(punto.z, r.yMin, r.yMax);
                return;
            }
            if (SP.Core.NavService.TryArea(out var limites))
            {
                // Bug #203 ("hay un bloqueo de movimiento de camara molesto que me limita, quitalo"): el paneo ya no se frena en el borde del
                // terreno; queda un margen de 400 m solo para no perderse en el infinito.
                const float MargenLibre = MargenLibrePublico;
                punto.x = Mathf.Clamp(punto.x, limites.min.x - MargenLibre, limites.max.x + MargenLibre);
                punto.z = Mathf.Clamp(punto.z, limites.min.z - MargenLibre, limites.max.z + MargenLibre);
                return;
            }
            punto.x = Mathf.Clamp(punto.x, -mapHalfExtent, mapHalfExtent);
            punto.z = Mathf.Clamp(punto.z, -mapHalfExtent, mapHalfExtent);
        }
    }
}
