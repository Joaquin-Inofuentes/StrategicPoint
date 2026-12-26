# Registro de cambios de los contratos

Contrato vigente: **v2-SP** (Fase 2 sobre StrategicPoint, WP-10), aditivo sobre v1. `EffectCatalog.ContractVersion`
vale **1** mientras `Seeds/` tenga sólo las 29 semillas de esquema 1 (así lo exige `PipelineTests`) y **2** en cuanto
entra a `Seeds/` una semilla de esquema 2 (`CatalogBuilder.ContractVersionFor`).

Cómo se cambia (anexo B): después de G1 sólo entran cambios **aditivos** (un campo nuevo al final con un valor por
defecto neutro, o un mensaje nuevo). Los hace sólo ARQ, cada uno sube la versión y se anota acá. La única ventana
para cambios no aditivos es el gate G3 (versión 2, anexo C). Los pedidos llegan en `contractChangeRequests` del
`MANIFEST.json` de cada paquete. En la Fase 2 SP el dueño del contrato es WP-10 durante la ola 2; después, el
coordinador (los pedidos van a `COORD\`).

## v2-SP (ola 2 de la Fase 2 SP, WP-10)

Fuente: `plan2_sp\ANEXO_D_ARQUITECTURA_E_INTEGRACION.md`, sección 6 (y `plan2\ANEXO_C…`, secciones 5, 8 y 9),
ajustado por los hallazgos de `staging\F2SP\S01\INFORME.md`. El detalle (campos, quién publica, quién escucha) está
en `COORD\CONTRATO_V2_SP.md`; los tests lo congelan (`Tests/Game/EditMode/Contract/ContractV2Tests.cs`).

### Contenido

| Parte | Qué agrega |
|---|---|
| Assemblies | `DaVinci.VFXFinal.Bridge`, `.Settings`, `.Audio` (`Audio/Runtime/`), `.Game.UI`, `.Tests.Game.EditMode`, `.Tests.Game.PlayMode` (anexo D SP, 2.1). `Integration/SP/` va **sin** asmdef (Assembly-CSharp). La matriz parte de la de G1 (Showcase con `Unity.InputSystem`, PED-P5-01; GPUDriven en Rendering, Editor y Tests.EditMode, P1) |
| Core, enums | 21 enums nuevos y valores al final de dos de v1: `LevelTheme.Road = 2`; `SoundId` 11 a 37 (los 27 del anexo E SP, 4.2) |
| Core, puertos | `IEffectTuning`, `ICueScalers`, `ICueGateObserver`, `ITextProvider`, `IAchievementStore` (`Core/Ports/`) |
| Core, puertos (G2a) | `IAudioVolume` (`MasterVolume`) e `IScreenShakeScale` (`ShakeScale`), aditivos, aprobados por el coordinador por los pedidos 1 y 2 de WP-14; los implementa `SettingsService`. Los consumidores (servicio de sonido, controller del temblor) todavía no los leen |
| Core, compuerta | `CueScalerTable`, `CueScaler<T>`, `CueReleaseTest<T>` (`Core/Bus/`); `EffectRoster` y `EffectRosterEntry` (`Core/Primitives/`, los 39 efectos) |
| Events.Domain | 16 comandos (3 del v2 anterior + los 13 que publica sólo el puente), 16 hechos (14 + `LevelSegmentChanged`, `SubObjectiveCompleted`), puerto `IEntityLocator` |
| Events.Cues | 15 cues (los 11 de logro, `SoundLoopCue`, `EffectTuningCue`, `OutlineStyleCue`, `CursadaPostCue`), puerto `IAudioSink` (`Events/Cues/Ports/`) |
| Composition | `IEffectInstaller`, `Services/GatedCueBus`, `Services/GatedInstallContext` (interno); `ScopeBuilder` arma la compuerta |
| Catálogo | `EffectCategory.Logro`; `EffectDefinition.SchemaVersion`, `.Tuning` (`EffectTuningDefaults`), `.Game` (`GameUsage`); `EffectCatalog.FindByNumber`; `FichaText.CategoryLabel`, `.ControlLabel`; esquema 2 de semillas; `SeedImporter.LoadCatalogV2`; 10 semillas de logro en `Seeds/Logros/`; `Seeds/Shared/uso_en_juego.json` |

Nada de v1 cambia de forma: los mensajes y enums de v1 quedan con sus campos y valores; los tests de Fase 1 dan lo
mismo con y sin v2-SP (comparación test por test en la sombra, sobre la copia en G1: 1149 de 1149 iguales).

### Decisiones e interpretaciones

- **Compuerta.** Sin `IEffectTuning` registrado en el ámbito no se crea nada: el instalador recibe el mismo contexto
  y el mismo bus que en Fase 1. Con ajustes, cada instalador de efecto (`EffectInstallerAsset` o `IEffectInstaller`)
  recibe un `GatedCueBus` con su código: apagado o intensidad ≤ 0 = no publica (salvo `ResetCue` y las cues que
  `ICueScalers.IsRelease` declara de cierre, para que nada quede prendido); intensidad ≠ 1 = escalador del tipo si
  lo hay; NaN = 1; `Subscribe` va directo al bus del ámbito. No asigna memoria al publicar.
- **El sonido propio de un efecto** lo publica su controller (pasa por su compuerta). `GameSoundController` queda
  para los sonidos sin efecto dueño.
- **Hallazgos de S01:** el juego publica `HeadshotEvent` antes que el daño y la muerte (el modelo de atribución recibe
  `HitZoneResolved` primero); hay eventos de instancia (`CargaExplosiva.AlPlantar/AlExplotar`,
  `OperacionTerminal.Completado`, `HelicopteroEnemigo.AlDerribarse`, `TanqueJefe.AlRendirse`,
  `MisionDirector.CambioDeFase`, `Health.Revivido`): `SubObjectiveObserved` lleva `Stage`, `Subject` e `Instigator`;
  no hay evento de fin de carga de sector: `WorldResyncRequested(SectorLoaded)` desde el único punto de entrada;
  `MunicionPickup` no publica nada: `PickupKind.Ammo` y una sonda; las explosiones de proyectil no tienen evento y
  toda explosión publica `EnvironmentHitEvent(Ground)`: `ExplosionSource` y deduplicación en `Bridge/`;
  `EnvironmentHitEvent` sale antes de que el juego asigne el último collider: la superficie se clasifica por prefab
  en `Bridge/`, no por material.
- **Semillas de logro.** Esperan en `Seeds/Logros/` (los lectores de Fase 1 miran sólo `Seeds/*.effect.json`, así
  las 29 de Fase 1 siguen intactas en G2). Cuando la rebanada de un logro está completa (ola 3), su semilla sube a
  `Seeds/` y `EveryEffect_HasFullSlice` le pide la rebanada de logro.
- **Valores nuevos de enum:** siempre al final; `AchievementId` es un bit de `UnlockedMask` (máximo 31, contiguos).

## v1 (congelada)

### Contenido

| Parte | Qué fija |
|---|---|
| Assemblies | los 16 `.asmdef` del anexo B, sección 1, con referencias por nombre |
| Core, bus | `IMessage`, `IDomainMessage`, `IDomainCommand`, `IDomainEvent`, `ICue`, `MessageHandler<T>`, `ISubscription`, `IDomainBus`, `ICueBus`, `IBusDiagnostics`, `DomainBus`, `CueBus`, `CompositeSubscription`; reglas B1 a B8 |
| Core, tiempo | `IClock`, `ITickable`, `IScheduledCall`, `IScheduler`, `Scheduler`, `ManualClock` |
| Core, resto | `IRandom`, `XorShiftRandom`, `ILog`, `NullLog`, `ListLog`, `PoolState`, `OverflowPolicy`, `PoolSettings`, `EntityId` y los 11 enums de `Primitives/Enums.cs` con sus valores numéricos |
| Events.Domain | 16 comandos, 24 hechos, puertos `ISpatialQuery`, `ISurfaceProbe`, `IViewerProbe` y structs `SpatialHit`, `RayHit` |
| Events.Cues | 37 cues |
| Controller | `ControllerBase`; compartidos `WindCueController` y `SoundCueController` con sus settings |

Los campos de cada mensaje, su orden y sus tipos son exactamente los del anexo B (secciones 3 y 4). Los valores de
los enums no se renumeran nunca: un valor nuevo va al final.

### Agregados respecto del texto del anexo B (son parte de v1)

| Dónde | Agregado | Motivo |
|---|---|---|
| `Scheduler` | `int PendingCount { get; }` | tests y diagnóstico |
| `ManualClock` | `Advance(0)` es válido (cuadro en pausa); negativo, NaN o infinito lanzan `ArgumentOutOfRangeException` | el anexo no lo define |
| `ListLog` | `Infos`, `Warnings`, `Errors` (`IReadOnlyList<string>`), `Count`, `HasError(fragmento)`, `Clear()` | el anexo sólo lo nombra |
| `PoolSettings` | constructor `(prewarm, max, overflow, maxLifetimeSeconds)` | comodidad; los campos siguen públicos y serializables |
| `ControllerBase` | `protected virtual void OnDispose()`, llamado una vez después de liberar las suscripciones; `On<T>` después de `Dispose` lanza `ObjectDisposedException` | liberar recursos propios del controller |
| `WindCueControllerSettings` | `const float DefaultMaxSpeed = 10`, constructor `(maxSpeed)`, `CreateDefault()` | `default(struct)` trae `MaxSpeed = 0`: el controller lo reemplaza por 10 y avisa con `Warn` |
| `WindCueController` | `const float MinChange = 0.01f` | la regla de limitación de frecuencia del anexo B, sección 6 |
| `SoundCueControllerSettings` | `Volume01`, `Pitch`, constructor `(volume01, pitch)`, `CreateDefault()` = (1, 1) | `default(struct)` se toma como "sin configurar": (1, 1) con un `Warn` |

### Interpretaciones (donde el anexo deja margen)

- **B3**: el tope de 256 cuenta todos los mensajes encolados durante una misma publicación raíz (no la profundidad de
  anidamiento). Al superarlo hay **un** `ILog.Error` por publicación raíz y se descarta todo lo que se siga publicando
  hasta que termine ese despacho.
- **B7**: el chequeo de hilo se hace siempre (también fuera del editor) en `Publish` y `Subscribe`, porque Core no ve
  `UNITY_EDITOR` de forma confiable. El hilo dueño es el que creó el bus. `Dispose` no se chequea.
- **B5**: cada despacho recorre una foto de los handlers. Un handler dado de baja durante un despacho igual recibe el
  mensaje en curso; uno agregado no lo recibe, pero sí los mensajes que se encolen en ese despacho.
- La publicación raíz se copia antes de despachar: reasignar la variable pasada por `in` no cambia lo que ven los
  handlers.
- `IBusDiagnostics.Published` se dispara una vez por mensaje despachado, antes de sus handlers; `PublishedCount`
  cuenta lo mismo. Los mensajes descartados por B3 no cuentan. Si un oyente de `Published` lanza, se registra y el
  despacho sigue.
- **Scheduler**: "vencida por más de un cuadro" es `vencimiento < Time - DeltaTime` del `Tick` en curso. Lo agendado
  dentro de una acción se mide desde el vencimiento de esa acción (tiempo virtual, sin deriva) y `Every` se reprograma
  desde su vencimiento anterior. `After` con negativo cuenta como 0; NaN o infinito lanzan; `Every` exige intervalo
  mayor que 0. Tope: 10000 ejecuciones por `Tick`, con un `ILog.Error`. `Tick` reentrante se rechaza con un error.
- **XorShiftRandom**: xorshift128 sembrado con splitmix32 (la semilla 0 también sirve). `Value01` tiene 24 bits de
  resolución. La secuencia de la semilla 12345 está fijada en `RandomTests`: cambiar el algoritmo es un cambio de
  contrato (las capturas dejan de ser reproducibles).
- **CompositeSubscription**: `Dispose` libera en orden inverso, deja la colección vacía y reutilizable, y si una baja
  lanza, igual libera las demás y relanza la primera excepción.
- **WindCueController**: `Direction` va normalizada, `Strength01 = saturate(Speed / MaxSpeed)` y `Gust01` saturado
  (NaN cuenta como 0). Se republica sólo si la fuerza, la ráfaga o alguna componente de la dirección cambió al menos
  0,01 respecto del último cue enviado.

### Pedidos de cambio abiertos (para ARQ, antes de G1)

1. `DaVinci.VFXFinal.Editor` no referencia `Unity.RenderPipelines.Core.Runtime` (la tabla del anexo B lo omite), pero
   `Editor/Rendering/VolumeProfileBuilder.cs` va a usar `VolumeProfile` y `VolumeComponent`, que viven en ese
   assembly. Sin la referencia, Unity no compila ese archivo. Propuesta: agregarla (aditivo).
2. `DaVinci.VFXFinal.Rendering` no referencia Core según la tabla del anexo B, pero el plan (4.2) dice
   "Rendering <- Core + URP" y el outline por categorías necesita `OutlineCategory` (Core). Propuesta: agregar
   `DaVinci.VFXFinal.Core` a Rendering (aditivo; no crea ciclos).
3. A confirmar por quien escriba Showcase: si usa `Volume` o tipos de URP que exponen interfaces de
   `Unity.RenderPipelines.Core.Runtime`, también le hace falta esa referencia.
