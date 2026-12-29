using System;
using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Core;

namespace SP.Presentation
{
    // AiStateChangedEvent se publicaba en cada cambio pero nadie lo consumia
    // visualmente del lado propio: el jugador no sabia si un soldado estaba
    // patrullando, persiguiendo o cumpliendo una orden sin ir a leerlo al
    // roster. Hermano de EnemyAlertIndicatorView, pero para el equipo
    // propio y con la paleta completa de estados, no solo alerta/no.
    public class SquadStateIndicatorView : MonoBehaviour
    {
        Soldier soldier;
        // Serializado a proposito: el hijo SquadStateIndicator es un
        // GameObject real que sobrevive un domain reload (recompilar un
        // script durante Play mode), pero un campo privado sin serializar
        // volvia a null y OnEnable construia un SEGUNDO cubo encima del que
        // ya estaba. Con cincuenta soldados eso son cincuenta cubos y
        // cincuenta materiales de mas por cada recarga.
        [SerializeField] Renderer markerRenderer;
        IDisposable sub;

        const string MarkerName = "SquadStateIndicator";

        static readonly Color IdleColor = new Color(0.55f, 0.58f, 0.62f);
        static readonly Color OrderColor = new Color(0.35f, 0.75f, 0.95f);
        static readonly Color CombatColor = new Color(0.95f, 0.35f, 0.2f);
        static readonly Color DeadColor = new Color(0.2f, 0.2f, 0.2f);

        // A partir de esta distancia de camara el indicador se apaga: con
        // cincuenta soldados en pantalla, cincuenta esferas lejanas son
        // ruido visual y coste de dibujado sin informacion legible.
        const float VisibleDistance = 55f;

        // El cubito de estado NO se muestra por defecto (pedido explicito:
        // con toda la escuadra a la vista eran tres cubos flotando siempre).
        // Solo se enciende para el aliado al que el jugador esta apuntando
        // -- con la mira en FPS o con el mouse en RTS. Quien apunta avisa
        // con Apuntar() cada frame que ve a un aliado; si deja de avisar
        // (cambio de vista, entro a un vehiculo) el cubito se apaga solo
        // tras VigenciaDeApuntado.
        const float VigenciaDeApuntado = 0.15f;
        static Soldier apuntado;
        static float apuntadoHasta;

        public static void Apuntar(Soldier aliado)
        {
            apuntado = aliado;
            apuntadoHasta = aliado != null ? Time.unscaledTime + VigenciaDeApuntado : 0f;
        }

        bool DebeVerse() => apuntado != null && apuntado == soldier && Time.unscaledTime <= apuntadoHasta;

        void OnEnable()
        {
            if (soldier == null) soldier = GetComponent<Soldier>();
            if (soldier == null || soldier.Team != TeamId.Player) { enabled = false; return; }

            // Doble red: el campo serializado cubre el domain reload, y la
            // busqueda por nombre cubre cualquier via en la que el campo se
            // pierda pero el hijo siga colgado (o quedarian dos cubos).
            if (markerRenderer == null)
            {
                var existing = transform.Find(MarkerName);
                if (existing != null)
                {
                    markerRenderer = existing.GetComponent<Renderer>();
                }
            }
            if (markerRenderer == null) BuildMarker();
            else markerRenderer.enabled = false;

            if (sub == null) sub = EventBus.Instance.Subscribe<AiStateChangedEvent>(OnStateChanged);
        }

        void OnDisable() { if (soldier == null || !soldier.ConservaSuscripciones) Soltar(); }   // en la reserva queda suscripto

        void Soltar() { sub?.Dispose(); sub = null; }

        void OnDestroy() => Soltar();

        void BuildMarker()
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = MarkerName;
            var col = go.GetComponent<Collider>();
            if (col != null)
            {
                if (Application.isPlaying) SP.Core.Decorado.SinColision(col);
                else DestroyImmediate(col);
            }
            go.transform.SetParent(transform, false);
            // Mas alto que el de enemigo (1.4) para que, cuando un aliado y
            // un enemigo se cruzan, no queden los dos a la misma altura.
            go.transform.localPosition = new Vector3(0f, 1.7f, 0f);
            go.transform.localScale = Vector3.one * 0.16f;

            markerRenderer = go.GetComponent<MeshRenderer>();
            markerRenderer.sharedMaterial = SafeMaterial.Compartido(IdleColor);
            markerRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            markerRenderer.enabled = false;
        }

        void Update()
        {
            if (markerRenderer == null) return;

            bool visible = DebeVerse();
            if (visible)
            {
                var cam = SP.Core.CamaraPrincipal.Actual;
                visible = cam == null
                    || Vector3.Distance(cam.transform.position, transform.position) <= VisibleDistance;
            }
            if (markerRenderer.enabled != visible) markerRenderer.enabled = visible;
        }

        void OnStateChanged(AiStateChangedEvent evt)
        {
            if (soldier == null || evt.ActorId != soldier.Id || markerRenderer == null) return;
            markerRenderer.sharedMaterial = SafeMaterial.Compartido(evt.NewState switch
            {
                "Chase" or "Attack" or "MovingToAttackOrder" => CombatColor,
                "MovingToOrder" => OrderColor,
                "Dead" => DeadColor,
                _ => IdleColor,
            });
        }
    }
}
