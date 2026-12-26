# Arquitectura del showcase de efectos (Assets/E_VFX/Final)

Contrato v1. Fuente normativa: plan, sección 4, y anexo B. Este documento resume lo que hay que saber para escribir
código que encaje; si algo de acá contradice al anexo B, manda el anexo B.

## 1. La idea en una línea

Un **modelo** decide qué pasa en el juego y lo anuncia como **hecho**; un **controller** traduce ese hecho en una
orden de presentación (**cue**); una **vista** ejecuta el cue sin saber de dónde salió. Cada capa vive en su propio
assembly y el compilador impide que se salteen.

```
 escenario (Fase 1) / adaptador legacy (Fase 2)
            |  comandos (GrenadeThrown, DamageRequested...)
            v
   +------------------ IDomainBus (uno por ámbito) ------------------+
        |  comandos                      ^ hechos            | hechos
        v                                |                   v
     MODEL  ------- estado y reglas -----+              CONTROLLER   (decide qué se ve, cuándo y cuánto)
                                                             |  cues (ExplosionBurstCue, ScreenShockCue...)
                                                             v
   +-------------------- ICueBus (uno por ámbito) ------------------+
        |                |                  |                |
      VIEW material    VIEW VFX Graph     VIEW post        VIEW audio / luz
```

## 2. Capas y assemblies

Las referencias van por **nombre** (nunca GUID) y en un solo sentido. "+ paquetes" son los de Unity.

| Assembly | Referencia a | Notas |
|---|---|---|
| `DaVinci.VFXFinal.Core` | nada | `noEngineReferences: true`: C# puro, sin UnityEngine |
| `…Events.Domain` | Core | comandos, hechos y puertos (`Ports/`) |
| `…Events.Cues` | Core | los 37 cues |
| `…Model` | Core, Events.Domain | reglas; sin MonoBehaviour, Time, Random de Unity, Physics… |
| `…Controller` | Core, Events.Domain, Events.Cues | ni Model ni View; no toca GameObjects |
| `…Config.Gameplay` | Core, Model | ScriptableObject que envuelven los Settings del Model |
| `…Config.View` | Core | parámetros de vistas |
| `…Catalog` | Core | los 29 efectos (datos de ficha) |
| `…Rendering` | + URP Core, URP Universal | renderer features propios |
| `…View` | Core, Events.Cues, Config.View, Rendering + URP, VFX, TMP | ni Model, ni Controller, ni Events.Domain |
| `…Composition` | Core, Events.*, Model, Controller, View, Config.*, Rendering | arma cada ámbito |
| `…Showcase` | Core, Events.*, Catalog, Composition, View, Config.View, Rendering + TMP, URP | nadie lo referencia |
| `…Editor` (sólo editor) | los 12 de runtime, GraphAuthoring + URP, URP Editor, VFX, TMP | builders, validadores, captura |
| `Unity.VisualEffectGraph.EditorTests` (sólo editor) | Core, Catalog + Shader Graph/VFX/URP editor | DSL de grafos; ver `Editor/GraphAuthoring/LEEME.md` |
| `…Tests.EditMode` (sólo editor) | los 12 de runtime, Editor, GraphAuthoring, TestRunner + paquetes | NUnit, `UNITY_INCLUDE_TESTS` |
| `…Tests.PlayMode` | los 12 de runtime, TestRunner + paquetes | NUnit, `UNITY_INCLUDE_TESTS` |

Las 16 definiciones están en los `.asmdef` de cada carpeta y `ArchitectureTests.Asmdefs_MatchReferenceMatrix` las
compara campo por campo contra la tabla del anexo B, sección 1. Una carpeta de assembly sin código propio todavía
tiene un `AssemblyInfo.cs` marcador (sólo comentarios): el dueño de la carpeta lo puede borrar con su primer `.cs`.

## 3. Core

### 3.1 Bus tipado (`Core/Bus`)

- Mensajes: `readonly struct` que implementan `IDomainCommand` o `IDomainEvent` (dominio) o `ICue` (presentación).
  Los handlers son `MessageHandler<T>(in T message)`. `IDomainBus` sólo acepta mensajes de dominio e `ICueBus` sólo
  cues: el compilador no deja mezclarlos.
- `Subscribe` devuelve un `ISubscription`; `Dispose` la da de baja. `CompositeSubscription` junta varias y las
  libera en orden inverso.
- Reglas (anexo B, 2.1), cada una con su test en `Tests/EditMode/Core/BusTests.cs`:

| Regla | Qué garantiza |
|---|---|
| B1 | entrega síncrona, en orden de suscripción |
| B2 | publicar dentro de un handler no reentra: se encola y se entrega al terminar el despacho actual, en orden de publicación (a lo ancho) |
| B3 | como máximo 256 mensajes encadenados por publicación raíz; después un solo `ILog.Error` y se descarta el resto |
| B4 | la excepción de un handler se registra y no corta a los demás |
| B5 | suscribirse o darse de baja durante un despacho es seguro y rige desde el próximo mensaje |
| B6 | `Publish` no asigna memoria en régimen (canal por tipo, arreglos y colas circulares) |
| B7 | un solo hilo: usar el bus desde otro hilo lanza `InvalidOperationException` (siempre, no sólo en editor) |
| B8 | `Dispose` de una suscripción es idempotente |

- `IBusDiagnostics` (lo implementan `DomainBus` y `CueBus`): cantidad de suscripciones, mensajes despachados y un
  evento `Published` por mensaje despachado (antes de sus handlers). Es para tests y herramientas, no para lógica.

### 3.2 Tiempo y planificación (`Core/Time`)

- `IClock` (`Time`, `DeltaTime`, `Frame`): el único reloj que ven Model, Controller y View. En escena lo da
  Composition; en tests, `ManualClock` (`Advance(dt)`, `Reset()`).
- `IScheduler`: `After(segundos, acción)`, `Every(intervalo, acción)`, `CancelAll()`. `Scheduler` es un `ITickable`:
  en cada `Tick` corre lo vencido en orden de vencimiento (empates por orden de alta). Lo que una acción agenda
  durante un `Tick` espera al siguiente, salvo que ya esté vencido por más de un cuadro (así una cadena atrasada se
  pone al día sin bucles en el mismo cuadro). Lo anidado se mide desde el vencimiento de la acción que lo agenda (sin
  deriva), `Every` se reprograma desde su vencimiento anterior, las excepciones se registran y siguen las demás, y
  hay un tope de 10000 ejecuciones por `Tick` con un error en el log.

### 3.3 Azar, log, pool y primitivas

- `IRandom` / `XorShiftRandom(semilla)`: determinista por semilla (las capturas son reproducibles). `Value01` en
  [0, 1), `Range(float)` con ambos extremos incluidos, `Range(int)` con máximo excluido y sin sesgo.
- `ILog` (`Info`, `Warn`, `Error`); `NullLog` lo descarta todo; `ListLog` lo guarda para los tests.
- `PoolState`, `OverflowPolicy` y `PoolSettings`: el contrato de configuración de los pools de vistas (el pool en sí
  es un servicio de Composition, nunca un singleton).
- `EntityId` (0 = ninguno) y todos los enums compartidos (`Primitives/Enums.cs`).

## 4. Eventos (`Events/`)

- `Events/Domain/Commands`: 16 comandos (entradas). `Events/Domain/Facts`: 24 hechos (salidas de los modelos).
- `Events/Domain/Ports`: `ISpatialQuery`, `ISurfaceProbe`, `IViewerProbe` y los structs `SpatialHit` y `RayHit`.
  Los modelos preguntan al mundo sólo por estos puertos (mocks en Fase 1, adaptadores en Fase 2).
- `Events/Cues`: 37 cues. Un cue describe **qué** mostrar (posición, escala, intensidad 0..1, color), nunca cómo.
- Todos son `readonly struct` con campos `public readonly` y un constructor con todos los campos en el orden del
  anexo B (`ResetCue` no tiene campos). Un archivo por mensaje.

## 5. Controllers

`Controller/Base/ControllerBase` recibe `IDomainBus`, `ICueBus`, `IClock` e `ILog`. `On<T>(handler)` suscribe al
bus de dominio y guarda la suscripción; `Dispose` (idempotente) las libera todas y llama a `OnDispose`. Un controller
de efecto hereda de esta base, escucha hechos y publica cues. Controllers compartidos ya incluidos:

- `WindCueController`: `WindChanged` → `WindCue` con fuerza `saturate(Speed / MaxSpeed)` (`MaxSpeed` por defecto
  10); no republica si nada cambió al menos 0,01.
- `SoundCueController`: `ShellIncoming` → `ShellWhistle`, `ExplosionOccurred` → `ExplosionNear`, `GrenadeBounced` →
  `GrenadeBounce`, `DestructibleDestroyed` → `Collapse`, `SignalFlareStarted` → `Flare`, en la posición del hecho.

## 6. Reglas que verifica `ArchitectureTests`

Los chequeos de texto ignoran comentarios y literales de texto (pero sí revisan el código dentro de `{...}` en las
cadenas interpoladas). `_Spikes/` no se revisa.

| Test | Regla |
|---|---|
| `Asmdefs_MatchReferenceMatrix` | los 16 asmdef coinciden con la tabla; no hay asmdef de más ni `.asmref` |
| `Asmdefs_UseNamesNotGuids` | ninguna referencia `GUID:` |
| `Model_HasNoForbiddenApis` | Model sin `Time`, `Random` ni `Debug` de Unity, `Mathf.PerlinNoise`, `Quaternion.Euler`/`LookRotation`, `AnimationCurve`, `Physics`, `GameObject`, `Transform`, `MonoBehaviour`, `ScriptableObject`, `UnityEngine.Rendering` |
| `View_DoesNotKnowDomain` | View no nombra `Events.Domain`, `Model` ni `Controller` |
| `Controller_DoesNotKnowViewOrModel` | Controller no nombra `View`, `Model`, `GameObject` ni `MonoBehaviour` |
| `NoGlobalLookups` | sin `Find*ObjectOfType`, `GameObject.Find`, `Resources.Load`, `SendMessage`, `BroadcastMessage` (salvo `IntegrationLegacy/` y `Tests/`) |
| `NoMutableStatics` | sólo `static readonly` o `const`; sin propiedades estáticas con setter ni eventos estáticos |
| `NoSingletons` | ningún `Instance`/`Current`/`Default` estático que devuelva su propio tipo |
| `Messages_AreReadonlyStructs` y `Messages_HaveConstructorWithAllFieldsInOrder` | forma de los mensajes |
| `Views_InheritCueViewBehaviour` | todo MonoBehaviour de `View.Effects` hereda `CueViewBehaviour` o implementa `IPooledView` |
| `EveryEffect_HasFullSlice` (`[Category("Slices")]`) | cada seed tiene sus 10 archivos de rebanada (anexo C, 6.1) |
| `Seeds_MatchSchema` | 29 seeds válidos contra `Seeds/Shared/effect.schema.json`, códigos y números únicos, descripción de hasta 10 palabras |
| `ShaderGlobals_OnlyFromAllowedTypes` | `Shader.SetGlobal*` sólo en `CameraShaderGlobals`, `Rendering/Outline/` y `WindGlobalsView` |
| `Views_DoNotInstantiateMaterials` | en View, sin `.material(s)`, sin asignar `sharedMaterial(s)` y sin `new Material(` (salvo `BloodPoolDecalView`) |
| `Views_UseContextClock` | en `View/Effects/`, sin `Time.*` de Unity |
| `NoStrayScripts` | ningún `.cs` fuera de una carpeta con asmdef (salvo `IntegrationLegacy/`) |
| `GeneratedFolders_OnlyGenerated` | sin `.cs` en `Shaders/`, `VFXGraphs/`, `Textures/`, `Meshes/`, `Materials/`, `Audio/`, `Prefabs/`, `Data/`, `Scenes/` |

## 7. Agregar un efecto

Un efecto nuevo es una **rebanada**: un seed más sus 10 archivos (controller, view, config de vista, instalador,
escenario, builder de grafos, builder de assets, test EditMode, test PlayMode y doc). No se edita ningún archivo
existente: si falta un mensaje, se pide un cue o hecho nuevo (cambio aditivo, ver `CONTRATOS_CHANGELOG.md`).

## 8. Verificar sin Unity

- Compilación sombra: `D:\Temp\vfx\tools\shadow\Unity.props` (netstandard2.1, C# 9, avisos como errores). Core se
  compila sin ninguna referencia a Unity.
- Tests de EditMode sin Unity: `D:\Temp\vfx\tools\shadow\runner\` (VfxTestRunner, ver su `LEEME.md`). Corre los
  tests de Core y de los controllers; `ArchitectureTests` también corre fuera de Unity si se define
  `VFXFINAL_ARCH_ROOT` y se le da el doble de `JsonUtility` de la sombra de WP-10.
- Fuera de Unity sólo funcionan las partes administradas de UnityEngine (`Vector3`, `Color`, `Mathf`…). Un método que
  llame a una API nativa (por ejemplo `Application.dataPath`) ni siquiera se puede compilar en ese runtime: hay que
  aislar esa llamada en un método propio con `[MethodImpl(MethodImplOptions.NoInlining)]`.
