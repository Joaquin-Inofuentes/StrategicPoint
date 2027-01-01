using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using SP.Core;
using SP.Player;
using SP.Presentation;
using SP.Vehicles;

namespace SP.UI
{
    // Retículo + prompt contextual: "F: Poseer a X" o "T: Ir aquí".
    // También resalta el retículo cuando el disparo del jugador impacta.
    public class AimUI : MonoBehaviour
    {
        Text promptText;
        Image crosshair;
        Color crosshairBaseColor = Color.white;
        Vector2 crosshairBaseSize = new Vector2(28f, 28f);
        Vector2 crosshairSpriteSize = new Vector2(28f, 28f); // sizeDelta real de la Image, sin escala de usuario ni spread
        // Mira mas chica, a escala de los shooters de referencia (~18 px a 1080p en lugar de 28).
        const float FactorDeMira = 0.42f;
        float crosshairUserScale = 1f;
        float crosshairSpreadFraction;

        // La mirilla era un punto blanco fijo, sin forma de ajustar
        // tamaño ni color -- sobre fondos claros practicamente
        // desaparecia y no habia ninguna opcion para compensarlo.
        public void SetCrosshairScale(float scale)
        {
            crosshairUserScale = scale;
            RecomputeCrosshairSize();
        }

        // Multiplicador APARTE del de arriba: ese es la preferencia del
        // jugador (guardada en PlayerPrefs desde el menu de opciones), este
        // es puramente el zoom de mirilla con click derecho (CameraRig.
        // EstaConZoom). Pedido explicito: "la mirilla con click derecho
        // que tenga el doble de tamaño". Si compartieran el mismo campo,
        // activar/soltar el zoom pisaria la preferencia guardada del
        // jugador cada vez.
        float crosshairZoomMultiplier = 1f;
        public void SetCrosshairZoomScale(float multiplier)
        {
            crosshairZoomMultiplier = multiplier;
            RecomputeCrosshairSize();
        }

        // La mirilla antes no decia nada de la precision real del arma:
        // se veia igual de chica disparando en rafaga sostenida que
        // recien equipada. Ahora se abre con la dispersion real que
        // WeaponHolder aplica al proyectil (no es un efecto cosmetico
        // aparte), y se cierra sola al dejar de disparar.
        public void SetSpread01(float fraction)
        {
            crosshairSpreadFraction = Mathf.Clamp01(fraction);
            RecomputeCrosshairSize();
        }

        // Mira de cadera (sin apuntar) propia de cada arma: el mismo dibujo que la del zoom, en chico y con
        // borde oscuro para que se lea sobre cielo y pasto. lado = tamano en px del sprite.
        Sprite cruceteActual;
        public void SetCrosshairStyle(Sprite sprite, float lado)
        {
            if (crosshair == null || sprite == null || cruceteActual == sprite) return;
            cruceteActual = sprite;
            crosshair.sprite = sprite;
            crosshairSpriteSize = new Vector2(lado, lado);
            if (crosshair.GetComponent<UnityEngine.UI.Outline>() == null)
            {
                var o = crosshair.gameObject.AddComponent<UnityEngine.UI.Outline>();
                o.effectColor = new Color(0f, 0f, 0f, 0.7f);
                o.effectDistance = new Vector2(1.2f, -1.2f);
            }
            RecomputeCrosshairSize();
        }

        // Con el zoom activo manda la reticula de MirillaView: la base se apaga.
        public void SetBaseCrosshairHidden(bool hidden)
        {
            if (crosshair != null && crosshair.enabled == hidden) crosshair.enabled = !hidden;
        }

        public Color CurrentAimTintColor => currentAimTint;

        static Sprite anilloConPunto;
        static Sprite AnilloConPunto()
        {
            if (anilloConPunto != null) return anilloConPunto;
            const int n = 1024; const float k = n / 64f;   // mismas medidas que la de 64 px, a 1024 y con mipmaps
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, true) { filterMode = FilterMode.Trilinear, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
            var px = new Color32[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float r = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(n * 0.5f, n * 0.5f));
                    float a = Mathf.Max(Mathf.Clamp01(1.6f * k - Mathf.Abs(r - 22f * k) + 0.5f), Mathf.Clamp01(5f * k - r + 0.5f));
                    px[y * n + x] = new Color32(255, 255, 255, (byte)(a * 255f));
                }
            tex.SetPixels32(px); tex.Apply(true);
            anilloConPunto = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
            anilloConPunto.hideFlags = HideFlags.HideAndDontSave;
            return anilloConPunto;
        }

        // La mira con punto (1024 px, pixel por pixel) y el anillo de progreso se creaban al apuntar por primera vez a algo:
        // 70 ms y 4,2 MB en un cuadro de juego (medido en nivel 5). Se crean al armar el HUD, que es parte de la carga.
        static void PrepararFormas()
        {
            AnilloConPunto();
            CirculoDeProgreso.Precalentar();
        }

        public bool FormaInteractuable { get; private set; }
        void MostrarFormaInteractuable(bool si)
        {
            if (crosshair == null || si == FormaInteractuable) return;
            FormaInteractuable = si;
            crosshair.sprite = si ? AnilloConPunto() : (cruceteActual != null ? cruceteActual : crosshair.sprite);
        }

        void RecomputeCrosshairSize()
        {
            crosshairBaseSize = crosshairSpriteSize * crosshairUserScale * crosshairZoomMultiplier + Vector2.one * (crosshairSpreadFraction * 9f);
        }

        // Pedido explicito: "a donde apunto que sea un circulo para saber
        // donde impactara el disparo" -- antes la Image no tenia sprite
        // asignado, asi que uGUI la dibujaba como un cuadrado blanco
        // solido (la textura de relleno por defecto). Un anillo (no un
        // disco relleno) para que el circulo marque el area de impacto
        // sin tapar del todo lo que hay debajo. Mismo patron que
        // SP.UI.CirculoDeProgreso.Disco(): una textura chica generada una
        // sola vez y cacheada, con el borde suavizado para que no se vea
        // dentada a este tamaño.
        static Sprite anilloCache;
        public static Sprite AnilloDeMira()
        {
            if (anilloCache != null) return anilloCache;
            const int lado = 1024;
            const float grosor = 7f * (lado / 64f);
            var tex = new Texture2D(lado, lado, TextureFormat.RGBA32, true) { filterMode = FilterMode.Trilinear, wrapMode = TextureWrapMode.Clamp };
            float radioExterior = lado * 0.5f;
            float radioInterior = radioExterior - grosor;
            var centro = new Vector2(radioExterior, radioExterior);
            var pixeles = new Color32[lado * lado];
            for (int y = 0; y < lado; y++)
            {
                for (int x = 0; x < lado; x++)
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), centro);
                    float alfaBordeExterior = Mathf.Clamp01(radioExterior - d);
                    float alfaBordeInterior = Mathf.Clamp01(d - radioInterior);
                    float alfa = Mathf.Min(alfaBordeExterior, alfaBordeInterior);
                    pixeles[y * lado + x] = new Color32(255, 255, 255, (byte)(alfa * 255f));
                }
            }
            tex.SetPixels32(pixeles);
            tex.Apply(true);
            tex.hideFlags = HideFlags.HideAndDontSave;

            anilloCache = Sprite.Create(tex, new Rect(0f, 0f, lado, lado), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
            anilloCache.name = "AnilloDeMira";
            anilloCache.hideFlags = HideFlags.HideAndDontSave;
            return anilloCache;
        }

        // El tinte real de cada frame lo recalcula UpdateFromAimResult a
        // partir de crosshairBaseColor (llamado cada frame en FPS), asi
        // que no hace falta reaplicar el color a mano aca: el proximo
        // frame ya lo toma.
        public void SetCrosshairColor(Color color) => crosshairBaseColor = color;
        int watchedShooterId = -1;
        IDisposable damageSub;
        IDisposable environmentHitSub;

        public string CurrentPrompt { get; private set; } = "";
        public bool IsVisible => promptText != null && promptText.gameObject.activeSelf;

        // Aviso bajo la mirilla cuando el arma no puede disparar por
        // municion: antes el disparo simplemente no salia y no habia
        // ninguna señal de por que -- el jugador podia pensar que el
        // juego no registro el click.
        Text ammoWarningText;
        public void BindAmmoWarning(Text text) => ammoWarningText = text;

        // B2: la recarga como circulo sobre la mira. WeaponStatusView ya
        // muestra una barra recta en la esquina del HUD -- esto es la
        // MISMA fraccion (ReadinessFraction01), pero donde el jugador ya
        // tiene puesta la vista mientras apunta, no en un panel aparte.
        const string ReloadCircleName = "CirculoRecarga";
        const float ReloadCircleDiameter = 34f;
        static readonly Color ReloadCircleFondo = new Color(0f, 0f, 0f, 0.35f);
        static readonly Color ReloadCircleRelleno = new Color(0.95f, 0.6f, 0.2f);

        CirculoDeProgreso circuloRecarga;

        // Comun a B2 (recarga) y B3 (vida del enemigo): un circulo
        // concentrico con la mirilla, auto-construido la primera vez que
        // se necesita. Diametros distintos para que, si algun dia
        // coinciden encendidos a la vez (recargando mientras se le sigue
        // apuntando a un enemigo), no queden exactamente superpuestos.
        CirculoDeProgreso EnsureCentralCircle(ref CirculoDeProgreso campo, Transform canvasRoot, string nombre, float diametro, Color colorFondo, Color colorRelleno)
        {
            if (campo != null) return campo;
            var t = canvasRoot.Find(nombre);
            if (t != null)
            {
                campo = t.GetComponent<CirculoDeProgreso>();
                return campo;
            }
            campo = CirculoDeProgreso.Construir(canvasRoot, diametro, colorFondo, colorRelleno);
            campo.gameObject.name = nombre;
            var rt = (RectTransform)campo.transform;
            if (crosshair != null)
            {
                // Mismo anclaje y centro que la mirilla: el circulo tiene
                // que quedar concentrico con ella, no en otro lugar de la
                // pantalla.
                rt.anchorMin = crosshair.rectTransform.anchorMin;
                rt.anchorMax = crosshair.rectTransform.anchorMax;
                rt.pivot = crosshair.rectTransform.pivot;
                rt.anchoredPosition = crosshair.rectTransform.anchoredPosition;
            }
            campo.SetVisible(false);
            return campo;
        }

        // Llamado cada frame en FPS junto a UpdateAmmoWarning. Solo se ve
        // mientras se esta recargando -- fuera de eso no aporta nada que
        // el jugador necesite mirar en medio de la mira.
        public void UpdateReloadCircle(SP.Combat.WeaponHolder weapon)
        {
            if (weapon == null) return;
            var canvasRoot = transform.parent;
            if (canvasRoot == null) return;
            EnsureCentralCircle(ref circuloRecarga, canvasRoot, ReloadCircleName, ReloadCircleDiameter, ReloadCircleFondo, ReloadCircleRelleno);
            if (circuloRecarga == null) return;
            circuloRecarga.SetVisible(weapon.IsReloading);
            if (weapon.IsReloading) circuloRecarga.SetProgreso(weapon.ReadinessFraction01);
        }

        // B3: la vida del enemigo bajo la mira, como circulo. Solo
        // mientras se le apunta -- UpdateFromAimResult es quien decide
        // eso y llama a este metodo con el resultado.
        const string EnemyHealthCircleName = "CirculoVidaEnemigo";
        const float EnemyHealthCircleDiameter = 84f;
        static readonly Color EnemyHealthCircleFondo = new Color(0f, 0f, 0f, 0.55f);
        static readonly Color EnemyHealthCircleRelleno = new Color(0.9f, 0.25f, 0.2f);

        CirculoDeProgreso circuloVidaEnemigo;

        void UpdateEnemyHealthCircle(AimResult result)
        {
            var canvasRoot = transform.parent;
            if (canvasRoot == null) return;
            EnsureCentralCircle(ref circuloVidaEnemigo, canvasRoot, EnemyHealthCircleName, EnemyHealthCircleDiameter, EnemyHealthCircleFondo, EnemyHealthCircleRelleno);
            if (circuloVidaEnemigo == null) return;

            bool show = result.Type == AimTargetType.Enemy && result.Soldier != null && result.Soldier.Health != null;
            circuloVidaEnemigo.SetVisible(show);
            // Ronda 16: MaxHealth 0 daba NaN/Infinito en el anillo.
            if (show) circuloVidaEnemigo.SetProgreso(result.Soldier.Health.MaxHealth > 0 ? (float)result.Soldier.Health.Current / result.Soldier.Health.MaxHealth : 0f);
        }

        public void UpdateAmmoWarning(SP.Combat.WeaponHolder weapon)
        {
            if (ammoWarningText == null || weapon == null) return;
            ammoWarningText.gameObject.SetActive(false);   // va al texto unico de abajo al centro
            if (weapon.IsReloading) { ammoWarningText.text = "RECARGANDO"; AvisoUnico.Fijo("municion", "RECARGANDO", new Color(1f, 0.75f, 0.3f)); }
            else if (weapon.CurrentAmmo <= 0) { ammoWarningText.text = "SIN MUNICION"; AvisoUnico.Fijo("municion", "SIN MUNICION", new Color(1f, 0.4f, 0.3f)); }
            else AvisoUnico.QuitarFijo("municion");
        }

        // La mirilla/cartel/paneles de info son puramente de puntería a
        // pie (FPS). En RTS o manejando un vehículo, nadie los actualiza
        // (nada llama UpdateFromAimResult ahí) y quedaban congelados con
        // lo último que se apuntó a pie -- un punto blanco fijo en medio
        // de la vista táctica, a veces con un cartel tipo "[F] Poseer a
        // X" de un aliado que ya ni está en pantalla.
        public void SetVisible(bool visible)
        {
            if (crosshair != null) crosshair.gameObject.SetActive(visible);
            if (!visible)
            {
                if (promptText != null) promptText.gameObject.SetActive(false);
                if (soldierInfoPanel != null) soldierInfoPanel.SetActive(false);
                if (vehicleInfoPanel != null) vehicleInfoPanel.SetActive(false);
                if (ammoWarningText != null) ammoWarningText.gameObject.SetActive(false);
                circuloRecarga?.SetVisible(false);
                circuloVidaEnemigo?.SetVisible(false);
                CurrentPrompt = "";
            }
        }

        public void Bind(Text prompt, Image cross)
        {
            promptText = prompt;
            crosshair = cross;
            if (cross != null)
            {
                cross.sprite = AnilloDeMira();
                PrepararFormas();
                crosshairBaseColor = cross.color;
                crosshairSpriteSize = cross.rectTransform.sizeDelta * FactorDeMira;
                RecomputeCrosshairSize();
            }
        }

        // Panel de info al apuntar a un aliado: vida, arma y especialidad.
        Text soldierInfoText;
        GameObject soldierInfoPanel;
        public void BindSoldierInfo(GameObject panel, Text info)
        {
            soldierInfoPanel = panel;
            soldierInfoText = info;
        }

        // Panel de info al apuntar a un vehículo: 4 cuadrados de asiento
        // (verde = libre, gris oscuro = ocupado), en el mismo orden que
        // VehicleSeatRole: Driver, Passenger1, Passenger2, Gunner.
        static readonly VehicleSeatRole[] SeatOrder =
        {
            VehicleSeatRole.Driver, VehicleSeatRole.Passenger1, VehicleSeatRole.Passenger2, VehicleSeatRole.Gunner
        };
        GameObject vehicleInfoPanel;
        Image[] seatSquares;
        public void BindVehicleInfo(GameObject panel, Image[] squares)
        {
            vehicleInfoPanel = panel;
            seatSquares = squares;
        }

        // Se llama explícitamente al construir la UI, no depende de OnEnable
        // (Bind/Initialize se llaman a mano en editor al armar la escena).
        public void Initialize()
        {
            damageSub?.Dispose();
            damageSub = EventBus.Instance.Subscribe<DamageTakenEvent>(OnDamage);
            environmentHitSub?.Dispose();
            environmentHitSub = EventBus.Instance.Subscribe<EnvironmentHitEvent>(OnEnvironmentHit);
        }

        // `damageSub` y todas las referencias de abajo no sobreviven al
        // domain reload al entrar en Play mode (la escena se construyó en
        // editor): la suscripción a EventBus se pierde y los campos quedan
        // null. Como OnDamage nunca se dispararía para re-suscribirse solo,
        // hace falta un punto de entrada garantizado tras el reload:
        // OnEnable. Ojo: Crosshair/PromptText/SoldierInfoPanel/
        // VehicleInfoPanel son HERMANOS de este objeto bajo el Canvas, no
        // hijos — GetComponentInChildren no los encuentra, hay que buscarlos
        // por nombre desde el padre.
        void OnEnable()
        {
            if (damageSub == null) Initialize();

            var canvasRoot = transform.parent;
            if (canvasRoot == null) return;

            if (promptText == null)
            {
                var t = canvasRoot.Find("PromptText");
                if (t != null) promptText = t.GetComponent<Text>();
            }
            // El cartel de [F] Poseer era texto pelado sobre el terreno:
            // claro sobre claro, justo donde aparece. Ver SP.UI.FondoOpaco,
            // que es el MISMO fondo que usan los demas carteles.
            FondoOpaco.Poner(promptText);
            if (promptText != null && promptText.fontSize > 20) promptText.fontSize = 20;   // el cartel era enorme
            if (crosshair == null)
            {
                var t = canvasRoot.Find("Crosshair");
                if (t != null)
                {
                    crosshair = t.GetComponent<Image>();
                    if (crosshair != null)
                    {
                        crosshair.sprite = AnilloDeMira();
                        PrepararFormas();
                        crosshairBaseColor = crosshair.color;
                        crosshairSpriteSize = crosshair.rectTransform.sizeDelta * FactorDeMira;
                        RecomputeCrosshairSize();
                    }
                }
            }
            if (soldierInfoPanel == null)
            {
                var t = canvasRoot.Find("SoldierInfoPanel");
                if (t != null)
                {
                    soldierInfoPanel = t.gameObject;
                    soldierInfoText = t.GetComponentInChildren<Text>(true);
                }
            }
            if (vehicleInfoPanel == null)
            {
                var t = canvasRoot.Find("VehicleInfoPanel");
                if (t != null)
                {
                    vehicleInfoPanel = t.gameObject;
                    var squares = t.GetComponentsInChildren<Image>(true).Skip(1).Take(4).ToArray();
                    if (squares.Length == SeatOrder.Length)
                    {
                        seatSquares = squares;
                    }
                    else
                    {
                        seatSquares = null;
                        Debug.LogWarning($"[AimUI] VehicleInfoPanel tiene {squares.Length} Image hijas tras el fondo (se esperaban {SeatOrder.Length}); el panel de asientos de vehiculo no se puede armar de forma confiable y queda desactivado.");
                    }
                }
            }
            if (ammoWarningText == null)
            {
                var t = canvasRoot.Find("AmmoWarningText");
                if (t != null) ammoWarningText = t.GetComponent<Text>();
            }
        }

        // Ronda 16: si se desactiva a mitad de un flash la corrutina muere antes de bajar `flashing`, y Update() no volvia a escribir
        // nunca el tamano ni el color de la mira.
        void OnDisable() { flashing = false; }

        void OnDestroy()
        {
            damageSub?.Dispose();
            environmentHitSub?.Dispose();
        }

        // A quién mirar para saber si "mi" disparo impactó.
        public void SetWatchedShooter(int soldierId) => watchedShooterId = soldierId;

        static readonly Color EnemyHitColor = new Color(0.95f, 0.2f, 0.15f);
        static readonly Color VehicleHitColor = new Color(0.3f, 0.55f, 0.95f);
        static readonly Color ObstacleHitColor = new Color(0.75f, 0.75f, 0.78f);
        static readonly Color GroundHitColor = new Color(0.55f, 0.42f, 0.28f);

        // Tinte suave y permanente de la mirilla mientras se sostiene la
        // puntería sobre algo (no el flash de "le pegué", que es aparte):
        // así el jugador sabe qué tiene bajo la mira sin tener que leer el
        // cartel de texto. Vuelve al color base apenas deja de apuntarle.
        static readonly Color AllyTint = new Color(0.4f, 0.85f, 1f);
        static readonly Color EnemyTint = new Color(1f, 0.45f, 0.4f);
        static readonly Color VehicleTint = new Color(0.5f, 0.7f, 1f);
        static readonly Color ObstacleTint = new Color(0.85f, 0.85f, 0.85f);
        // Bug #041: interactuable (panel, computadora, arma en el piso, caido, torreta) = mira dorada; el engranaje va sobre el objeto.
        static readonly Color InteractTint = new Color(1f, 0.82f, 0.15f);
        // B5: un obstaculo con ObstacleMarker aguanta disparos y se puede
        // derrumbar (F1-F3, G1) -- uno sin ese componente (un Muro, por
        // ejemplo) es pared fija. Antes los dos se veian identicos bajo
        // la mira, sin ninguna forma de saber cual convenia tirotear.
        static readonly Color DestructibleTint = new Color(0.9f, 0.15f, 0.1f);

        // B5: "cada tipo late a una frecuencia distinta" -- un pulso
        // continuo e independiente del flash de impacto, para que se
        // note a simple vista que clase de cosa hay bajo la mira incluso
        // sin leer el cartel. 0 = no pulsa (piso, nada).
        public float CurrentPulseFrequency { get; private set; }

        static float PulseFrequencyFor(AimTargetType type) => type switch
        {
            AimTargetType.Ally => 1.2f,
            AimTargetType.Enemy => 2.4f,
            AimTargetType.Vehicle => 1.8f,
            AimTargetType.Obstacle => 3.2f,
            _ => 0f,
        };

        // Bug #065: la baja la comunica MarcaDeImpacto (rojo/dorado, 8 rayas y anillo). El flash de la mira conserva el pico de
        // tamaño pero pasa a blanco: el amarillo de antes competia con el dorado del headshot y con el rojo de la marca.
        static readonly Color KillMarkerColor = new Color(1f, 1f, 1f);
        static readonly Color CriticalMarkerColor = new Color(1f, 0.45f, 0.05f);
        // Que fraccion de la vida maxima hace de un impacto un "critico".
        // Impacto, critico y baja son tres sucesos con consecuencias muy
        // distintas para la decision del jugador (seguir tirandole o pasar
        // al siguiente) y producian la misma señal exacta.
        const float CriticalDamageFraction = 0.3f;

        void OnDamage(DamageTakenEvent evt)
        {
            if (!Application.isPlaying || crosshair == null || evt.AttackerId != watchedShooterId) return;
            if (!isActiveAndEnabled) return;   // Ronda 16: la suscripcion sigue viva con la vista desactivada y StartCoroutine tiraria error
            StopAllCoroutines();

            // Herir y matar producian exactamente la misma señal -- el
            // jugador no podia distinguir "le pegue" de "lo mate" sin
            // mirar aparte. RemainingHealth ya viaja en el mismo evento
            // de daño que produjo la baja, no hace falta esperar un
            // EntityDiedEvent separado (que ademas no lleva quien mato).
            bool isKill = evt.RemainingHealth <= 0;
            var victim = SP.Core.ActorRegistry.FindById(evt.TargetId);
            int maxHp = victim != null && victim.Health != null ? victim.Health.MaxHealth : 100;
            bool isCritical = !isKill && maxHp > 0 && evt.Amount >= maxHp * CriticalDamageFraction;

            var markerColor = isKill ? KillMarkerColor : isCritical ? CriticalMarkerColor : EnemyHitColor;
            StartCoroutine(FlashHitMarker(markerColor, isKill, isCritical));

            // Cada nivel tambien suena distinto: en pleno combate la señal
            // sonora llega antes que la visual.
            //
            // ESTE SE QUEDA EN PlayOneShot2D, no migra a AudioDirector.
            // El tono critico ES el pitch: es SfxKind.Hit a 1.7, o sea el
            // mismo clip del impacto normal subido de tono, y esa es toda
            // la diferencia entre "le pegue" y "le pegue fuerte". El
            // director fija el pitch el mismo (NextPitch, la variacion por
            // instancia del item 191) y no expone ningun parametro para
            // pedirlo: pasar por PlayUi haria sonar el critico igual que un
            // impacto comun y la senal desapareceria. Ojo, ademas, con
            // PlayOneShot: no captura el pitch, lo lee en vivo cada frame
            // -- por eso hace falta un AudioSource propio y no basta con
            // subirle el pitch a uno compartido.
            if (isCritical) SP.Mensajeria.Suena.Tono2D(GenericSfx.Get(SfxKind.Hit), 0.5f, 1.7f, "CritTone");
            if (isKill)
            {
                // Este si migra: no depende del pitch. Antes era un
                // PlayClipAtPoint posicional plantado en la camara, o sea
                // un 2D mal hecho y ademas un GameObject nuevo por baja.
                // Canal Ui y prioridad casi maxima: confirmar una baja es
                // la informacion que mas cambia la decision siguiente del
                // jugador (dejar de tirarle y buscar otro blanco).
                SP.Mensajeria.Suena.Ui(SfxKind.Swap, 0.6f, 0.95f);
            }
        }

        void OnEnvironmentHit(EnvironmentHitEvent evt)
        {
            if (!Application.isPlaying || crosshair == null || evt.ShooterId != watchedShooterId) return;
            if (!isActiveAndEnabled) return;   // Ronda 16: idem OnDamage
            Color color = evt.Kind switch
            {
                EnvironmentHitKind.Vehicle => VehicleHitColor,
                EnvironmentHitKind.Ground => GroundHitColor,
                _ => ObstacleHitColor,
            };
            StopAllCoroutines();
            StartCoroutine(FlashHitMarker(color, false));
        }

        bool flashing;

        // El pulso continuo de B5: un latido suave de tamaño, aparte del
        // flash de impacto (que ya maneja su propio tamaño mientras dura).
        // BUG REAL: este Update() era el UNICO lugar que aplicaba
        // crosshairBaseSize al RectTransform de verdad -- SetSpread01,
        // SetCrosshairScale y SetCrosshairZoomScale solo tocan el CAMPO,
        // no el tamaño en pantalla. Con "return" temprano cuando no hay
        // pulso (CurrentPulseFrequency<=0, el caso normal: apuntando al
        // piso, al cielo o a nada), un cambio de escala -- el doble de
        // tamaño del zoom con click derecho, pedido explicito -- nunca
        // llegaba a verse salvo que justo hubiera un aliado/enemigo/
        // vehiculo/obstaculo bajo la mira. Ahora SIEMPRE escribe el
        // tamaño base (con el pulso encima solo si corresponde), asi el
        // tamaño de mira refleja el estado real en todo momento.
        void Update()
        {
            if (crosshair == null || flashing) return;
            float k = CurrentPulseFrequency > 0f ? (Mathf.Sin(Time.time * CurrentPulseFrequency) + 1f) * 0.5f : 0f;
            crosshair.rectTransform.sizeDelta = crosshairBaseSize * (1f + k * 0.15f);
        }

        // isKill agranda mas el flash y lo sostiene mas tiempo: la misma
        // logica de "impacto" pero con mas peso, para que una baja se
        // LEA como algo mas importante que un impacto cualquiera, no
        // solo un color distinto.
        IEnumerator FlashHitMarker(Color flashColor, bool isKill, bool isCritical = false)
        {
            flashing = true;
            // Tres tamaños y tres duraciones, no dos: el critico tiene que
            // leerse como algo intermedio y no confundirse con ninguno de
            // los extremos.
            float peakMultiplier = isKill ? 3.6f : isCritical ? 3.0f : 2.4f;
            float duration = isKill ? 0.4f : isCritical ? 0.3f : 0.22f;

            crosshair.color = flashColor;
            crosshair.rectTransform.sizeDelta = crosshairBaseSize * peakMultiplier;

            float t = 0f;
            while (t < duration)
            {
                t += Time.unscaledDeltaTime;
                float k = t / duration;
                crosshair.rectTransform.sizeDelta = Vector2.Lerp(crosshairBaseSize * peakMultiplier, crosshairBaseSize, k);
                // Vuelve al tinte de lo que se esté apuntando ahora (no al
                // blanco base): si seguís apuntando al mismo enemigo apenas
                // le pegaste, el flash debe apagarse hacia el rojo tenue de
                // "hay un enemigo ahí", no a blanco neutro.
                crosshair.color = Color.Lerp(flashColor, currentAimTint, k);
                yield return null;
            }

            crosshair.rectTransform.sizeDelta = crosshairBaseSize;
            crosshair.color = currentAimTint;
            flashing = false;
        }

        Color currentAimTint;
        public const float DistanciaMaximaCartelObstaculo = 25f;

        public void UpdateFromAimResult(AimResult result)
        {
            switch (result.Type)
            {
                case AimTargetType.Ally:
                    // Pedido explicito: sin cartel de texto -- el rombo con
                    // engranaje de InteractGearMarker (PlayerInputDriver.
                    // ActualizarPromptContextual) ya avisa que es interactuable.
                    CurrentPrompt = "";
                    currentAimTint = AllyTint;
                    break;
                case AimTargetType.Enemy:
                    // Pedido explicito: sacar el cartel de "atacar" -- molesta.
                    // El tinte rojo de la mira ya avisa que hay un enemigo
                    // encima; [F]/[Q] siguen funcionando igual, solo que sin
                    // texto tapando pantalla.
                    CurrentPrompt = "";
                    currentAimTint = EnemyTint;
                    break;
                case AimTargetType.Vehicle:
                    // Antes ofrecía "[G] subir" igual sobre una carcasa
                    // destruida -- Vehicle.Mount() ya lo rechaza en
                    // silencio, pero el cartel no avisaba nada, como si
                    // sí fuera a funcionar.
                    CurrentPrompt = "";
                    currentAimTint = result.Vehicle == null ? VehicleTint : result.Vehicle.IsDestroyed ? ObstacleTint : (result.Vehicle.Bando == SP.Combat.TeamId.Enemy ? EnemyTint : VehicleTint);   // bug #071: vehiculo enemigo = mira roja
                    break;
                case AimTargetType.Obstacle:
                    // Destructible = tiene ObstacleMarker (F1-F3, G1 ya lo
                    // usan como "esto se puede derrumbar"). Sin ese
                    // componente es pared fija: no vale la pena gastar
                    // municion contra ella.
                    bool esDestructible = result.HitTransform != null
                        && result.HitTransform.GetComponent<SP.Presentation.ObstacleMarker>() != null;
                    CurrentPrompt = "";
                    currentAimTint = esDestructible ? DestructibleTint : ObstacleTint;
                    break;
                case AimTargetType.Ground:
                    // Pedido explicito: "q se vea solo cuando apunto a algo.
                    // Ya se sabe q con T iran a esa posicion. Asi omites
                    // pisos" -- el piso raso es el estado por default de la
                    // mira (todo lo que no sea aliado/enemigo/vehiculo/
                    // obstaculo cae aca), asi que el cartel quedaba prendido
                    // casi todo el tiempo de juego, tapando pantalla por una
                    // accion que el jugador ya sabe que existe. Ahora el
                    // piso no dispara cartel -- el anillo de la mira ya
                    // marca el punto de impacto sin hacer falta el texto.
                    CurrentPrompt = "";
                    currentAimTint = crosshairBaseColor;
                    break;
                case AimTargetType.Interactuar:
                case AimTargetType.Recoger:
                case AimTargetType.Caido:
                case AimTargetType.Torreta:
                    CurrentPrompt = "";
                    currentAimTint = InteractTint;
                    break;
                default:
                    CurrentPrompt = "";
                    currentAimTint = crosshairBaseColor;
                    break;
            }

            // Bugs #208/#211/#213: al apuntar a algo interactuable la mira cambia de FORMA (anillo con punto), no solo de color.
            bool interactuable = result.Type == AimTargetType.Interactuar || result.Type == AimTargetType.Recoger || result.Type == AimTargetType.Caido
                || result.Type == AimTargetType.Torreta || result.Type == AimTargetType.Cubrirse || result.Type == AimTargetType.Radio
                || (result.Type == AimTargetType.Ally)
                || (result.Type == AimTargetType.Vehicle && result.Vehicle != null && !result.Vehicle.IsDestroyed && result.Vehicle.Bando != SP.Combat.TeamId.Enemy)
                || (result.Type == AimTargetType.Obstacle && result.HitTransform != null && result.HitTransform.GetComponent<SP.Presentation.ObstacleMarker>() != null);
            // #264: algo interactuable tambien cambia el COLOR de la mira (dorado), no solo la forma.
            if (interactuable && result.Type != AimTargetType.Enemy && (currentAimTint == ObstacleTint || currentAimTint == crosshairBaseColor)) currentAimTint = InteractTint;
            MostrarFormaInteractuable(interactuable);

            // Mejora pedida: "si te acercas a un enemigo q aparezca para apretar F para
            // cuchillo". Es POR PROXIMIDAD (el arco/alcance real de WeaponHolder.TryMelee),
            // no por puntería de la mira -- por eso se suma DESPUÉS del switch de arriba en
            // vez de ser un caso mas de AimTargetType: un enemigo puede estar al lado tuyo
            // sin que el rayo de la mira lo toque (mirando al piso, a otro aliado, etc.).
            // Solo se agrega si el cartel de arriba no dice ya algo mas especifico sobre ESE
            // enemigo (el de "[Q] radial: atacar" ya lo cubre) para no duplicar informacion.
            if (result.Type != AimTargetType.Enemy)
            {
                var driver = PlayerInputDriver.Activo;
                var arma = driver != null && driver.Brain != null && driver.Brain.Current != null ? driver.Brain.Current.Weapon : null;
                // Con el arma trabada (agarrado por un zombi, o con un bulto) el cuchillo no sale: no se lo promete. Agarrado, [F] es el forcejeo.
                if (arma != null && !arma.Trabada && arma.KnifeCooldownRemaining <= 0f && arma.HayObjetivoDeCuchilloCerca())
                {
                    CurrentPrompt = string.IsNullOrEmpty(CurrentPrompt) ? "[F] CUCHILLO" : CurrentPrompt + " · [F] CUCHILLO";
                    currentAimTint = EnemyTint;
                }
            }

            CurrentPulseFrequency = PulseFrequencyFor(result.Type);

            if (promptText != null)
            {
                promptText.text = CurrentPrompt;
                promptText.gameObject.SetActive(false);   // va al texto unico de abajo al centro
            }
            if (string.IsNullOrEmpty(CurrentPrompt)) AvisoUnico.QuitarFijo("mira"); else AvisoUnico.Fijo("mira", CurrentPrompt, new Color(1f, 0.82f, 0.3f));

            // La mirilla en sí misma lleva el tinte de qué hay debajo (no
            // solo el cartel de texto), salvo mientras un flash de impacto
            // está en curso -- ese ya la termina dejando en este mismo
            // tinte al apagarse.
            if (crosshair != null && !flashing) crosshair.color = currentAimTint;

            UpdateSoldierInfo(result);
            UpdateVehicleInfo(result);
            UpdateEnemyHealthCircle(result);
        }

        void UpdateSoldierInfo(AimResult result)
        {
            // Pedido: apuntar a un aliado o enemigo ya NO muestra la descripcion (nombre, vida, arma, clase, estado).
            if (soldierInfoPanel != null) soldierInfoPanel.SetActive(false);
            if (true) return;
            if (soldierInfoPanel == null) return;

            bool show = (result.Type == AimTargetType.Ally || result.Type == AimTargetType.Enemy) && result.Soldier != null;
            soldierInfoPanel.SetActive(show);
            if (!show || soldierInfoText == null) return;

            var s = result.Soldier;
            string tag = result.Type == AimTargetType.Enemy ? "[Enemigo] " : "";
            // El estado de IA es justamente lo que decide si conviene tomar
            // el control ahora o dejarlo pelear -- el panel mostraba vida,
            // arma y rol, pero no eso.
            string state = s.Brain != null ? StateLabel(s.Brain.State) : "-";
            soldierInfoText.text = $"{tag}{NombresVisibles.Limpiar(s.DisplayName)}   ·   Vida {s.Health.Current}/{s.Health.MaxHealth}   ·   Arma {SP.Combat.WeaponCatalog.Get(s.Weapon.CurrentWeaponKind).DisplayName}   ·   {s.ClassName}   ·   {state}";
        }

        static string StateLabel(SP.Ai.AiState state) => state switch
        {
            SP.Ai.AiState.Patrol => "Patrullando",
            SP.Ai.AiState.Idle => "En reposo",
            SP.Ai.AiState.MovingToOrder => "Cumpliendo orden",
            SP.Ai.AiState.Follow => "Siguiendo",
            SP.Ai.AiState.MovingToAttackOrder => "Yendo a atacar",
            SP.Ai.AiState.Chase => "Persiguiendo",
            SP.Ai.AiState.Attack => "En combate",
            SP.Ai.AiState.Dead => "Caido",
            _ => state.ToString(),
        };

        public const float DistanciaParaVerAsientos = 12f;

        void UpdateVehicleInfo(AimResult result)
        {
            if (vehicleInfoPanel == null) return;

            bool show = result.Type == AimTargetType.Vehicle && result.Vehicle != null;
            // Bug #056: "cuando apunto a un vehiculo no deberian aparecerme sus slots hasta que este cerca". Los asientos
            // solo importan si se puede subir: vehiculo propio, entero y a menos de DistanciaParaVerAsientos del soldado.
            if (show)
            {
                var yo = SP.Player.PlayerInputDriver.Activo != null && SP.Player.PlayerInputDriver.Activo.Brain != null ? SP.Player.PlayerInputDriver.Activo.Brain.Current : null;
                var v = result.Vehicle;
                show = yo != null && !v.IsDestroyed && v.PuedeAbordar(yo)
                    && (v.transform.position - yo.transform.position).sqrMagnitude <= DistanciaParaVerAsientos * DistanciaParaVerAsientos;
            }
            vehicleInfoPanel.SetActive(show);
            if (!show || seatSquares == null) return;

            var vehicle = result.Vehicle;
            // Una carcasa destruida no tiene "asientos libres" que
            // mostrar en verde -- confundía, parecía que todavía se
            // podía subir. Todos los cuadros en rojo apagado en vez.
            for (int i = 0; i < seatSquares.Length && i < SeatOrder.Length; i++)
            {
                if (vehicle.IsDestroyed) { seatSquares[i].color = new Color(0.45f, 0.15f, 0.15f); continue; }
                bool free = vehicle.IsSeatFree(SeatOrder[i]);
                seatSquares[i].color = free ? new Color(0.35f, 0.85f, 0.4f) : new Color(0.15f, 0.15f, 0.16f);
            }
        }
    }
}
