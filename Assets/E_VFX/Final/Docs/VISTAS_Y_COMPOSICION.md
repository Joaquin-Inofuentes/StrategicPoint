# Vistas y composición (View/Base, Composition)

Contrato v1 (anexo B 7.1, 7.2 y 8; contrato v1.1 A y B). Si algo de acá contradice al anexo B o al contrato v1.1,
mandan ellos. Esto es lo que necesita saber quien escribe una rebanada.

## 1. El ciclo de un ámbito

Un ámbito = una estación del showcase (o la escena de juego). Su `SceneCompositionRoot` hace:

```
Build()
  ScopeBuilder.Build(instaladores, puertos, seed)   buses, ManualClock, Scheduler, XorShiftRandom(seed),
                                                    puertos del PortsProviderBehaviour, instaladores por Order y Key
  hijo "Pool" nuevo bajo el ViewScope               ViewPoolService(pool, viewScope, scope.Clock, log)
  ViewContext(cues, clock, pools, cámaras vivas, ViewRegistry, XorShiftRandom(seed ^ ViewSeedSalt), UnityLog)
  viewScope.Bind(context)                           GetComponentsInChildren<ICueView>(true) SÓLO de su jerarquía

Tick(dt)     scope.Tick: Clock.Advance -> Scheduler.Tick -> tickables;  después pools.Tick
Teardown()   Publish(ResetCue) -> viewScope.Unbind -> pools.ReturnAll (+ destruye instancias) -> scope.Dispose
Rebuild()    Teardown + Build (el loop del showcase)
OnDestroy    Teardown si está construido
```

`scope.Dispose` libera lo entregado con `Own` en orden inverso (controllers antes que modelos, porque se instalan
después) y avisa si quedaron suscripciones vivas en algún bus. En una estación, `autoBuild` y `autoTick` están en
false: el director construye y avanza a mano.

## 2. Cómo se escribe una vista

```csharp
// VFXFinal · WP-xx · contrato v1
namespace DaVinci.VFXFinal.View.Effects
{
    public sealed class ShOp01View : CueViewBehaviour
    {
        private static readonly int DamageId = Shader.PropertyToID("_Dano");   // static readonly: permitido

        [SerializeField] private ShOp01ViewConfig config;    // todo número sale de acá
        [SerializeField] private Renderer target;
        [SerializeField] private EntityLink link;

        private MaterialDriver _driver;
        private float _from, _to, _startedAt;

        protected override void OnBind()                     // preparar acá, no en Awake (ver pool)
        {
            _driver = new MaterialDriver(target);
            Listen<SurfaceDamageCue>(OnDamage);               // se libera solo en Unbind
            OnReset();
        }

        protected override void OnReset()                    // exactamente como al inicio
        {
            _from = _to = 0f;
            _driver.Clear();
        }

        protected override void OnUnbind() => _driver?.Clear();

        private void OnDamage(in SurfaceDamageCue cue)
        {
            if (!link.Matches(cue.Target)) return;            // cue dirigido: comparar con el EntityLink
            _from = _to; _to = 1f - cue.Integrity01; _startedAt = Context.Clock.Time;
        }

        private void Update()
        {
            if (!IsBound) return;                             // obligatorio
            float t = Mathf.Clamp01((Context.Clock.Time - _startedAt) / config.BlendSeconds);
            _driver.SetFloat(DamageId, Mathf.Lerp(_from, _to, t));
            _driver.Apply();
        }
    }
}
```

Reglas (las verifica `ArchitectureTests` o el review):

- Hereda de `CueViewBehaviour` (o implementa `IPooledView`). Recibe todo por `Bind(in ViewContext)`; nunca busca nada
  (`FindObjectOfType`, `GameObject.Find`, `Resources.Load`, singletons, estáticos mutables: prohibidos).
- Tiempo: `Context.Clock` (nunca `Time.*` en `View/Effects`). Azar: `Context.Random`. Log: `Context.Log`.
- Materiales: `MaterialDriver` (MaterialPropertyBlock). Nunca `.material`, `.sharedMaterial =` ni `new Material(`.
  `Set*` anota, `Apply()` escribe (Get -> Set -> Set, conviviendo con otras vistas del mismo renderer), `Clear()` quita
  sólo lo suyo. Llamar `Clear()` en `OnReset`/`OnUnbind`.
- Post proceso: escribir en `Context.Cameras.GlobalsOf(cámara)` de CADA cámara de la lista (`SetFloat`, `SetVector`,
  `SetWorldPoint`...). Nunca `Shader.SetGlobal*` (sólo `CameraShaderGlobals`, `Rendering/Outline/` y `WindGlobalsView`).
  `CameraShaderGlobals` aplica sólo durante el dibujo de su cámara y vuelve todo a 0 al terminar: el neutro de un post
  proceso es "globals en 0". `SetWorldPoint` da xy = viewport, z = 1 si está delante, w = distancia.
- Cámaras: la lista es VIVA (`Context.Cameras` cambia sin reconstruir). No guardar cámaras: recorrer `Count`/`Get(i)`
  cuando hagan falta; `Primary` puede ser null.
- Enlace: también se enlazan las vistas inactivas (escuchan `ResetCue`). Una vista con `Update` vuelve temprano si
  `!IsBound`. `Listen<T>` sólo dentro de un enlace (normalmente en `OnBind`).
- Si sobreescribís `OnDestroy`: `protected override void OnDestroy() { base.OnDestroy(); ... }` (la base se desenlaza
  sola si la destruyen enlazada).
- Vista "de conjunto" que necesita a las "de objeto": `Context.Registry.Register(this)` en `OnBind`,
  `Unregister(this)` en `OnUnbind`, y la otra lee `Context.Registry.All<T>()`. La clave es el tipo exacto.
- Entidades: `EntityLink` (clave lógica serializada, Id asignado en runtime por el MockWorld). `link.Matches(id)`.
- No anidar `ViewScope`.

## 3. Pool (`Context.Pools`)

```csharp
Context.Pools.Prewarm(prefab, in settings);                       // en OnBind; se reparte en varios Tick
var v = Context.Pools.Rent(prefab, pos, rot, in settings);        // ¡puede ser null con DropNew!
```

- La clave es el prefab; los ajustes valen los de la primera llamada. `Max <= 0` es un error (se avisa).
- La vista de pool implementa `IPooledView`: `OnRent` (arrancar), `IsFinished` (por reloj o partículas vivas = 0),
  `OnReturn` (cortar y volver al inicio). El pool la devuelve en su Tick cuando `IsFinished`, o al vencer
  `MaxLifetimeSeconds`.
- Las instancias se crean en un contenedor inactivo: su `Awake` corre en el primer alquiler, pero `OnBind` corre al
  crearlas. Prepará la vista en `OnBind`.
- `OnReturn` puede llegar con la vista ya desenlazada (Teardown): no usar `Context` ahí.
- Ráfagas de VFX Graph: NO van al pool. Una sola `VisualEffect` en espacio de mundo y `SendEvent` con atributos.

## 4. Cómo se prueba una vista aislada (PlayMode)

```csharp
[Test]
public void Cue_DrivesDeclaredProperties()
{
    using var scope = new TestScope();                    // CueBus real, ManualClock, CueSpy, ListLog, pool
    using var rig = new CaptureRig();                     // cámara URP propia (renderer 2 si existe)
    if (!CaptureRig.UrpActive) Assert.Ignore("Sin URP.");
    scope.Cameras.Set(new[] { rig.Camera });
    var view = scope.Instantiate(prefab).GetComponent<ShOp01View>();   // o scope.AddView<T>("Vista")
    scope.Bind();

    Texture2D before = rig.Capture();
    scope.Publish(new SurfaceDamageCue(id, 0.3f, 2, punto, 1f, 0f));
    scope.Advance(1f);                                    // avanza el reloj y el pool (10 pasos)
    // las vistas con Update necesitan además cuadros reales: [UnityTest] + yield return null
    Texture2D after = rig.Capture();

    Assert.That(ImageProbe.ChangedFraction(before, after), Is.GreaterThan(umbralDelSeed));
    Assert.That(ImageProbe.MagentaFraction(after), Is.EqualTo(0f));
    scope.Unbind();
    Assert.That(scope.LiveSubscriptions, Is.EqualTo(0));
    Assert.That(scope.RentedCount, Is.EqualTo(0));
    Assert.That(scope.Log.Errors, Is.Empty);
}
```

- `ImageProbe`: `ChangedFraction` (diferencia RGB = mayor diferencia de canal), `MeanLuminance`, `FractionWhere`,
  `Centroid` (píxeles, origen abajo a la izquierda; (-1,-1) si no hay), `IsUniform` (captura negra o plana),
  `MagentaFraction` (shader roto), `Full`. Cada una tiene versión sobre `Color32[]` para probar sin Unity.
- `CaptureRig` apaga la compilación asíncrona de shaders en el editor; destruir las texturas de `Capture()` al terminar.
- `scope.Spy.Count<T>()` cuenta cues despachados.
- Casos mínimos por rebanada: plan, 6.3.

## 5. Instaladores

```csharp
public sealed class ShOp01Installer : EffectInstallerAsset
{
    public ShOp01ControllerSettings Settings = ShOp01ControllerSettings.CreateDefault();
    public override string Key => "ShOp01";
    public override int Order => 100;              // atómicos 100, complejos 150; modelos 0..99
    public override string EffectCode => "SH-OP-01";
    public override void Install(IInstallContext context)
    {
        if (!context.TryMarkInstalled(Key)) return;
        context.Own(new ShOp01Controller(context.Domain, context.Cues, context.Clock, context.Log, Settings));
        // si es ITickable: context.AddTickable(controller);
    }
}
```

- `ScopeBuilder` ordena por `Order` y después por `Key` (ordinal), descarta null (aviso) y claves repetidas (gana la
  primera de la lista; aviso si son assets distintos). Si un instalador lanza, libera lo armado y lanza
  `InvalidOperationException` con el instalador y la causa.
- Un efecto NO crea modelos: el modelo viene por su `ModelInstallerAsset` en la lista.
- Puertos: `context.Port<ISurfaceProbe>()` lanza si falta. El proveedor registra por interfaz:
  `registry.Register<ISurfaceProbe>(this)` (la clave es el tipo exacto).
- Compartidos (los agrega siempre el StationBuilder): `WindCueInstaller` (`WindChanged` -> `WindCue`) y
  `SoundCueInstaller` (hechos -> `SoundCue`). Las vistas compartidas de `View/Base`: `WindGlobalsView` (una por
  escena: globals `_VFX_VientoDireccion`, `_VFX_VientoFuerza`, `_VFX_VientoRafaga`), `CameraShakeView` (pide
  sacudida a cada cámara con `CameraShakeReceiver`), `SoundView` (AudioSource en pool por `SoundTable`) y
  `BillboardY` (gira sobre Y hacia `Cameras.Primary`).
- Para probar instaladores sin Unity: `ScopeBuilder.Build(IReadOnlyList<IInstaller>, IPortSource, seed, log)` con
  instaladores que implementan `IInstaller` (ver `Tests/EditMode/Composition/ScopeBuilderTests.cs`).
