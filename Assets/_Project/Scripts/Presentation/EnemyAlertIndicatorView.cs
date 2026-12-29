using System;
using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Core;

namespace SP.Presentation
{
    // Marca sobre la cabeza del enemigo que dice si ya te detecto o no.
    // Sin esto no habia forma de saber, antes de que empiece a disparar,
    // si un enemigo estaba patrullando tranquilo o ya venia directo hacia
    // vos -- la decision de atacar o rodear depende de esa diferencia.
    public class EnemyAlertIndicatorView : MonoBehaviour
    {
        Soldier soldier;
        // Serializado a proposito: el hijo AlertIndicator es un GameObject
        // real que sobrevive un domain reload (recompilar un script durante
        // Play mode), pero un campo privado sin serializar volvia a null y
        // OnEnable construia una SEGUNDA esfera encima de la que ya estaba.
        // Con cincuenta enemigos eso son cincuenta esferas y cincuenta
        // materiales de mas por cada recarga.
        [SerializeField] Renderer markerRenderer;
        // El material lo creamos nosotros en runtime: hay que guardarlo
        // para poder liberarlo en OnDestroy (ver abajo).
        [SerializeField] Material ownedMaterial;
        IDisposable sub;

        const string MarkerName = "AlertIndicator";

        // Bug #44 (2026-12-14): el usuario pidio eliminar las esferitas rojas/grises sobre la cabeza de los enemigos en TODO el nivel de Operacion.
        // El componente y su estado (latidos, altura, color) siguen vivos para la logica y los checks, pero el renderer de la esfera nunca se dibuja en Operacion.
        public static bool EsferaVisible
        {
            get
            {
                var sc = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
                return !sc.name.StartsWith("SC_Operacion");
            }
        }
        bool? visibleCache;
        bool Permitida { get { if (!visibleCache.HasValue) visibleCache = EsferaVisible; return visibleCache.Value; } }
        void Mostrar(bool v) { if (markerRenderer != null) markerRenderer.enabled = v && Permitida; }

        static readonly Color AlertColor = new Color(0.95f, 0.2f, 0.15f);
        static readonly Color UnawareColor = new Color(0.6f, 0.6f, 0.65f, 0.5f);
        public static Color ColorDeAlerta => AlertColor;
        public static readonly Color ColorDeRecarga = new Color(1f, 0.62f, 0.12f);

        // R19 (punto 2a): el pesado sube el marcador sobre su cabeza (antes quedaba a 1,4 m: dentro del pecho del modelo x2). Sin Find: se expone el hijo.
        public Transform Marcador => markerRenderer != null ? markerRenderer.transform : null;
        Vector3 escalaBase = Vector3.one * 0.18f;
        public Vector3 EscalaBase => escalaBase;

        // Pone el marcador a alturaLocal (m sobre el pivote) con un tamano en MUNDO, compensando la escala no uniforme de la raiz (el pesado es 1,5 x 1 x 1,5).
        public void Recolocar(float alturaSobrePivote, float tamanoEnMundo)
        {
            var m = Marcador; if (m == null) return;
            var ls = transform.lossyScale;
            float sx = Mathf.Abs(ls.x) > 1e-4f ? ls.x : 1f, sy = Mathf.Abs(ls.y) > 1e-4f ? ls.y : 1f, sz = Mathf.Abs(ls.z) > 1e-4f ? ls.z : 1f;
            m.localPosition = new Vector3(0f, alturaSobrePivote / sy, 0f);
            escalaBase = new Vector3(tamanoEnMundo / sx, tamanoEnMundo / sy, tamanoEnMundo / sz);
            m.localScale = escalaBase;
        }

        // R19 (punto 9): latido del marcador cuando el enemigo REACCIONA a un golpe (lo dispara ReaccionAlDano) o cuando el pesado recarga.
        // Crece x2,6 y vuelve en DuracionDelLatido con el color pedido; despues retoma el color de su estado.
        public const float DuracionDelLatido = 0.6f, CrecimientoDelLatido = 1.6f;
        float latido = -1f; Color colorDelLatido;
        public bool Latiendo => latido >= 0f;
        public int Latidos { get; private set; }
        public void Pulsar(Color c)
        {
            if (dead || markerRenderer == null) return;
            latido = 0f; colorDelLatido = c; Latidos++;
            Mostrar(true);
            PintarMarcador(c);
        }

        void TickLatido(float dt)
        {
            if (latido < 0f || markerRenderer == null) return;
            latido += dt;
            float k = Mathf.Clamp01(latido / DuracionDelLatido);
            markerRenderer.transform.localScale = escalaBase * (1f + CrecimientoDelLatido * Mathf.Sin(k * Mathf.PI));
            if (k >= 1f)
            {
                latido = -1f;
                markerRenderer.transform.localScale = escalaBase;
                PintarMarcador(alerted ? AlertColor : UnawareColor);
            }
        }

        // A partir de esta distancia de camara el indicador se apaga: con
        // cincuenta enemigos en pantalla, cincuenta esferas lejanas son
        // ruido visual y coste de dibujado sin informacion legible. El
        // chequeo de distancia es lo caro, asi que se throttlea; el
        // parpadeo, que si tiene que verse fluido, sigue por frame.
        const float VisibleDistance = 55f;
        const float LodCheckInterval = 0.25f;
        float lodTimer;

        void OnEnable()
        {
            dead = false;
            if (soldier == null) soldier = GetComponent<Soldier>();
            if (soldier == null || soldier.Team != TeamId.Enemy) { enabled = false; return; }

            // Doble red: el campo serializado cubre el domain reload, y la
            // busqueda por nombre cubre cualquier via en la que el campo se
            // pierda pero el hijo siga colgado (o quedarian dos esferas).
            if (markerRenderer == null)
            {
                var existing = transform.Find(MarkerName);
                if (existing != null)
                {
                    markerRenderer = existing.GetComponent<Renderer>();
                }
            }
            if (markerRenderer == null) BuildMarker(); else if (!Permitida) markerRenderer.enabled = false;
            else if (latido < 0f) escalaBase = markerRenderer.transform.localScale;   // R19: el latido vuelve a la escala que tenia

            if (sub == null) sub = EventBus.Instance.Subscribe<AiStateChangedEvent>(OnStateChanged);
        }

        void OnDisable() { if (soldier == null || !soldier.ConservaSuscripciones) Soltar(); }   // en la reserva queda suscripto

        void Soltar() { sub?.Dispose(); sub = null; }

        // Destruir el GameObject NO libera el Material creado en runtime:
        // queda huerfano hasta cambiar de escena. Mismo criterio que ya
        // aplica KillFeedbackDirector.SilhouetteFlash con su silueta.
        void OnDestroy()
        {
            Soltar();
            if (ownedMaterial == null) return;
            // El constructor de escena agrega este componente en Edit mode,
            // donde Destroy no esta permitido (mismo patron que SelectionRingFx).
            if (Application.isPlaying) Destroy(ownedMaterial);
            else DestroyImmediate(ownedMaterial);
            ownedMaterial = null;
        }

        void BuildMarker()
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = MarkerName;
            var col = go.GetComponent<Collider>();
            if (col != null)
            {
                if (Application.isPlaying) SP.Core.Decorado.SinColision(col);
                else DestroyImmediate(col);
            }
            go.transform.SetParent(transform, false);
            go.transform.localPosition = new Vector3(0f, 1.4f, 0f);
            go.transform.localScale = Vector3.one * 0.18f;

            markerRenderer = go.GetComponent<MeshRenderer>();
            markerRenderer.sharedMaterial = SafeMaterial.Compartido(UnawareColor);
            markerRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            if (!Permitida) markerRenderer.enabled = false;
        }

        // R15 (feedback visual): EnemyAlertIndicatorView lanzaba NullReferenceException cada vez que un enemigo cambiaba de estado o parpadeaba con poca vida
        // (12 veces en una corrida de capturas) porque el material del marcador puede estar ya destruido. Un solo lugar que escribe el color y lo tolera.
        void PintarMarcador(Color c)
        {
            if (markerRenderer == null) return;
            markerRenderer.sharedMaterial = SafeMaterial.Compartido(c);
        }

        // El parpadeo de vida baja pasa por infinitos colores: ese si usa un material propio, creado recien la primera vez.
        void PintarDegradado(Color c)
        {
            if (markerRenderer == null) return;
            if (ownedMaterial == null) ownedMaterial = SafeMaterial.Create(c);
            ownedMaterial.color = c;
            markerRenderer.sharedMaterial = ownedMaterial;
        }

        bool alerted;
        bool dead;

        void OnStateChanged(AiStateChangedEvent evt)
        {
            if (soldier == null || evt.ActorId != soldier.Id || markerRenderer == null) return;

            // BUG REAL: a diferencia de su hermano SquadStateIndicatorView
            // (que si distingue "Dead" con su propio color), este marcador
            // no tenia caso para el estado Muerto y caia al default
            // (UnawareColor) -- un enemigo recien eliminado mostraba la
            // esfera de "todavia no te vio" flotando sobre el cadaver
            // durante los ~2s hasta que CubeFxReactor apaga los renderers,
            // exactamente lo opuesto de lo que en verdad paso. El marcador
            // deja de tener sentido al morir: se apaga directo.
            if (evt.NewState == "Dead")
            {
                dead = true;
                if (latido >= 0f) { latido = -1f; markerRenderer.transform.localScale = escalaBase; }
                Mostrar(false);
                return;
            }
            Mostrar(true);

            alerted = evt.NewState == "Chase" || evt.NewState == "Attack" || evt.NewState == "MovingToAttackOrder";
            PintarMarcador(alerted ? AlertColor : UnawareColor);
        }

        // Por debajo de este umbral la marca parpadea: es la respuesta a la
        // decision mas frecuente del combate -- gastar otra bala en este o
        // pasar al siguiente. Antes no habia forma de saberlo sin apuntarle
        // y leer el panel.
        public const float LowHealthFraction = 0.3f;
        static readonly Color DyingColor = new Color(1f, 0.95f, 0.3f);
        public bool IsBlinkingLowHealth { get; private set; }

        void Update()
        {
            if (dead || markerRenderer == null || soldier == null || soldier.Health == null) return;
            if (latido >= 0f) { TickLatido(Time.deltaTime); return; }   // R19: durante el latido manda su color (el LOD y el parpadeo esperan)

            // Parte cara (distancia a camara + lectura de vida): a intervalo
            // fijo, no por frame. Con cincuenta enemigos esto era el grueso
            // del coste y la vida no cambia lo bastante rapido como para
            // que se note el retardo de un cuarto de segundo.
            lodTimer -= Time.deltaTime;
            if (lodTimer <= 0f)
            {
                lodTimer = LodCheckInterval;

                var cam = SP.Core.CamaraPrincipal.Actual;
                if (cam != null)
                {
                    bool visible = Vector3.Distance(cam.transform.position, transform.position) <= VisibleDistance;
                    if (markerRenderer.enabled != (visible && Permitida)) Mostrar(visible);
                }

                float frac = soldier.Health.MaxHealth > 0 ? (float)soldier.Health.Current / soldier.Health.MaxHealth : 1f;
                bool dying = soldier.Health.IsAlive && frac <= LowHealthFraction;
                if (IsBlinkingLowHealth != dying)
                {
                    IsBlinkingLowHealth = dying;
                    // Al salir del parpadeo hay que devolver el color del
                    // estado, o queda pegado en el ultimo tono del parpadeo.
                    if (!dying) PintarMarcador(alerted ? AlertColor : UnawareColor);
                }
            }

            // El parpadeo si es por frame: throttlearlo a 4 Hz lo convertiria
            // en un titileo a saltos y se pierde el efecto. Los que no
            // parpadean o estan apagados por LOD no escriben color nunca.
            if (!IsBlinkingLowHealth || !markerRenderer.enabled) return;

            float k = (Mathf.Sin(Time.time * 12f) + 1f) * 0.5f;
            PintarDegradado(Color.Lerp(alerted ? AlertColor : UnawareColor, DyingColor, k));
        }
    }
}
