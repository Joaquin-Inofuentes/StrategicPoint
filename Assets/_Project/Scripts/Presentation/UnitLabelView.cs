using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using SP.Actors;
using SP.Combat;
using SP.Vehicles;

namespace SP.Presentation
{
    // C1: etiqueta al pie de cada unidad con su vida, su tipo (aliado /
    // enemigo / vehiculo / interactuable) y, si es montable, la ocupacion
    // (2/4). Solo se ve en RTS -- en FPS, a los pies de decenas de
    // soldados, seria puro ruido debajo de lo que ya muestra el HUD.
    //
    // Ya NO tiene LateUpdate propio: la recorre WorldUiDirector en el
    // mismo pase que HealthBarView y MinimapIcon.
    public class UnitLabelView : MonoBehaviour
    {
        Text label;
        Soldier soldier;
        Vehicle vehicle;
        ObstacleMarker obstaculo;
        bool bootstrapped;

        // Item 77 (28 canvases/65 graficos UI sin consolidar): mismo
        // tratamiento que HealthBarView.canvas -- esta vista tambien vive
        // sobre su propio Canvas ("UnitLabelCanvas"). En FPS (enRts ==
        // false) la etiqueta nunca se muestra, pero antes el componente
        // Canvas seguia SIEMPRE habilitado y Unity lo seguia considerando
        // para el CanvasUpdateRegistry aunque no tuviera nada visible que
        // dibujar. Se apaga solo el COMPONENTE Canvas (no el GameObject:
        // eso dispararia OnDisable y la borraria de WorldUiDirector) --
        // seguro y acotado a esta vista.
        Canvas canvas;

        // Solo para verificacion: que texto quedo puesto, y si el Text
        // hijo esta activo ahora mismo (visible en RTS, apagado en FPS).
        public string CurrentText => label != null ? label.text : null;
        public bool IsVisible => label != null && label.gameObject.activeSelf;

        void OnEnable()
        {
            Bootstrap();
            WorldUiDirector.Register(this);
        }

        void OnDisable() => WorldUiDirector.Unregister(this);

        void Start() => Bootstrap();

        public void Bootstrap()
        {
            if (bootstrapped) return;
            if (label == null) label = GetComponentInChildren<Text>(true);
            if (label == null) return;
            bootstrapped = true;
            if (canvas == null) canvas = GetComponent<Canvas>();
            soldier = GetComponentInParent<Soldier>();
            vehicle = soldier == null ? GetComponentInParent<Vehicle>() : null;
            obstaculo = (soldier == null && vehicle == null) ? GetComponentInParent<ObstacleMarker>() : null;
        }

        // Lo apaga el director cuando la etiqueta esta lejos o fuera de encuadre (mismo criterio que las barras de vida).
        public bool LodOk = true;
        int claveVista = int.MinValue;
        static int frameDeAltas = -1, altasEnElFrame;
        // Cada etiqueta tiene su propio Canvas: encender ~500 a la vez (entrar a RTS) reconstruia todos los canvases en un solo frame (100+ ms).
        public const int AltasPorFrame = 10;

        static bool HayCupoDeAlta()
        {
            if (!Application.isPlaying) return true;
            int f = Time.frameCount;
            if (f != frameDeAltas) { frameDeAltas = f; altasEnElFrame = 0; }
            if (altasEnElFrame >= AltasPorFrame) return false;
            altasEnElFrame++;
            return true;
        }

        // Lo llama WorldUiDirector una vez por frame, con si la camara
        // esta en RTS ahora mismo (CameraRig.Instance.Mode). Devuelve true
        // si quedo visible.
        public bool Tick(bool enRts)
        {
            if (!bootstrapped) Bootstrap();
            if (label == null) return false;

            int clave = 0;
            bool visible = enRts && LodOk && ClaveDeTexto(out clave);
            bool activo = label.gameObject.activeSelf;
            if (visible && !activo && !HayCupoDeAlta()) visible = false;   // las altas se reparten en varios frames
            if (activo != visible) label.gameObject.SetActive(visible);
            // El texto se arma solo si cambio algo (antes: un string nuevo por etiqueta y por frame, ~500 por frame).
            if (visible && (!activo || clave != claveVista)) { label.text = BuildText(); claveVista = clave; }
            // Item 77: apaga el Canvas propio cuando no toca mostrar nada
            // (fuera de RTS), no solo el Text hijo.
            if (canvas != null && canvas.enabled != visible) canvas.enabled = visible;
            return visible;
        }

        // Huella barata de lo que muestra el texto: si no cambia, no hace falta rearmar el string.
        bool ClaveDeTexto(out int clave)
        {
            clave = 0;
            if (soldier != null)
            {
                if (soldier.Health == null) return false;
                clave = (soldier.Health.Current << 12) ^ soldier.Health.MaxHealth ^ ((int)soldier.Team + 1) << 28;
                return true;
            }
            if (vehicle != null) { clave = vehicle.OccupantCount * 64 + vehicle.Capacity; return true; }
            if (obstaculo != null) { clave = (obstaculo.CurrentHealth << 12) ^ obstaculo.MaxHealth; return true; }
            return false;
        }

        string BuildText()
        {
            if (soldier != null)
            {
                if (soldier.Health == null) return null;
                // La clase (ASALTO, FLANQUEADOR, MEDICO...) en vez de un "Aliado" generico.
                string tipo = soldier.Team == TeamId.Player ? soldier.ClassName : "Enemigo " + soldier.ClassName;
                return $"{tipo}  {soldier.Health.Current}/{soldier.Health.MaxHealth}";
            }
            if (vehicle != null)
                return $"Vehiculo  {vehicle.OccupantCount}/{vehicle.Capacity}";
            if (obstaculo != null)
                return $"Interactuable  {obstaculo.CurrentHealth}/{obstaculo.MaxHealth}";
            return null;
        }

        // Distancia (en pantalla, hacia abajo) a la que baja la etiqueta: el anillo de seleccion mide ~1,8 m y el texto, que nacia
        // centrado en los pies, quedaba pisado por el circulo (bug "texto bajo el circulo de seleccion").
        const float BajadaBajoElAnillo = 1.45f;
        Vector3 posLocalBase; bool tieneBase;

        public void ApplyBillboard(Quaternion cameraRotation)
        {
            if (!tieneBase) { posLocalBase = transform.localPosition; tieneBase = true; }
            transform.localPosition = posLocalBase;
            transform.rotation = cameraRotation;
            // Sobre el suelo, hacia la camara: la parte baja de la pantalla en una vista inclinada. Bajar por el eje vertical de la camara
            // hundia el texto bajo el piso.
            var haciaLaCamara = cameraRotation * Vector3.back; haciaLaCamara.y = 0f;
            if (haciaLaCamara.sqrMagnitude < 0.0001f) haciaLaCamara = cameraRotation * Vector3.down;   // camara a plomo: el abajo de pantalla ya es horizontal
            haciaLaCamara.y = 0f;
            if (haciaLaCamara.sqrMagnitude > 0.0001f) transform.position += haciaLaCamara.normalized * BajadaBajoElAnillo;
        }

        // La raiz de cada unidad es un cubo primitivo de Unity, centrado en
        // su propio origen local (va de -0.5 a 0.5 en cada eje ANTES de
        // escalar): -0.5 en Y siempre cae justo en la cara de abajo, sea
        // cual sea la escala real de esa unidad (soldado, enemigo o
        // vehiculo) -- Unity aplica la escala del padre al transformar
        // este offset a mundo, asi que no hace falta conocerla aca.
        const float OffsetAlPieLocal = -0.5f;

        public static UnitLabelView Construir(Transform unidad)
        {
            var anchor = new GameObject(AnchorName).transform;
            anchor.SetParent(unidad, false);
            anchor.localPosition = new Vector3(0f, OffsetAlPieLocal, 0f);

            // Contrarresta una escala no uniforme del padre (el cubo del
            // soldado es 0.9x1.6x0.9, el del vehiculo 2.2x1.4x3.6): sin
            // esto el Canvas saldria deformado, mismo motivo que
            // HealthBarAnchor en HeadlessTestRunner.BuildHealthBar.
            var parentScale = unidad.localScale;
            anchor.localScale = new Vector3(
                parentScale.x != 0f ? 1f / parentScale.x : 1f,
                parentScale.y != 0f ? 1f / parentScale.y : 1f,
                parentScale.z != 0f ? 1f / parentScale.z : 1f);

            var canvasGO = new GameObject("UnitLabelCanvas", typeof(Canvas));
            canvasGO.transform.SetParent(anchor, false);
            canvasGO.transform.localScale = Vector3.one * 0.01f;
            var canvas = canvasGO.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            var canvasRt = canvasGO.GetComponent<RectTransform>();
            canvasRt.sizeDelta = new Vector2(160f, 20f);

            var textGO = new GameObject("Label", typeof(Text));
            textGO.transform.SetParent(canvasGO.transform, false);
            var text = textGO.GetComponent<Text>();
            text.font = SP.Presentation.FuentesBelicas.Para(11);
            text.alignment = TextAnchor.MiddleCenter;
            text.fontSize = 11;
            text.color = SP.UI.FondoOpaco.ColorDeTexto;
            var textRt = textGO.GetComponent<RectTransform>();
            textRt.anchorMin = Vector2.zero;
            textRt.anchorMax = Vector2.one;
            textRt.offsetMin = Vector2.zero;
            textRt.offsetMax = Vector2.zero;

            // Texto claro sobre el terreno claro del mapa es invisible --
            // el mismo bug ya medido y resuelto para el cartel de [F]
            // Poseer (ver FondoOpaco.cs). Sin esto la etiqueta se pone
            // bien pero no se ve nunca, en cualquier zoom de RTS.
            SP.UI.FondoOpaco.Poner(text);

            var view = canvasGO.AddComponent<UnitLabelView>();
            view.label = text;
            // El canvas queda activo (si no, OnEnable nunca corre y no se
            // registra en WorldUiDirector): quien se apaga/prende segun el
            // modo es el Text hijo, y eso ya lo resuelve el primer Tick().
            return view;
        }

        const string AnchorName = "UnitLabelAnchor";
        static readonly List<Soldier> copia = new List<Soldier>();

        // Si construye() en un padre que ya tiene su anchor, listo -- asi
        // llamarla dos veces (una escena recargada, una segunda corrida)
        // no deja dos etiquetas superpuestas en la misma unidad.
        static void ConstruirSiFalta(Transform unidad, ref int creadas)
        {
            if (unidad.Find(AnchorName) != null) return;
            Construir(unidad);
            creadas++;
        }

        // El que acaba de llegar: sin volver a barrer la escena ni repasar a todos.
        public static void Registrar(Component unidad) { int n = 0; if (unidad != null) ConstruirSiFalta(unidad.transform, ref n); }

        // Una etiqueta por Soldier, Vehicle y ObstacleMarker de la escena.
        // La real (SC_Gameplay) no la construye ningun test: se arma sola
        // al arrancar, igual que MinimapIcon.RegistrarObstaculos.
        // Un refuerzo solo: sin volver a barrer la escena entera (lo que hace RegistrarTodas al arrancar).
        public static void Registrar(Transform unidad) { int n = 0; if (unidad != null) ConstruirSiFalta(unidad, ref n); }

        public static int RegistrarTodas()
        {
            int creadas = 0;
            SP.Core.ActorRegistry.Rebarrer();   // incluye los que arrancan desactivados
            SP.Core.WorldSystemsRegistry.EnsurePopulated();
            copia.Clear(); copia.AddRange(SP.Core.ActorRegistry.All);   // copia reusada: se llama con cada refuerzo
            foreach (var s in copia)
                if (s != null) ConstruirSiFalta(s.transform, ref creadas);
            foreach (var v in SP.Core.WorldSystemsRegistry.Vehicles)
                if (v != null) ConstruirSiFalta(v.transform, ref creadas);
            foreach (var o in SP.Core.WorldSystemsRegistry.Obstacles)
                if (o != null) ConstruirSiFalta(o.transform, ref creadas);
            return creadas;
        }
    }
}
