# Showcase: cómo se arma una estación

Guía para las rebanadas. Marco: WP-18 (`Showcase/`, `Editor/Showcase/`). Contrato: anexo B 9 + contrato v1.1 C.

## 1. Piezas

| Pieza | Qué hace |
|---|---|
| `ShowcaseCompositionRoot` | lista de estaciones y cámara principal; inicializa cada estación |
| `StationRoot` | dueña del loop de UNA estación: ámbito, escenario, progreso, política de cámaras |
| `ShowcaseDirector` | modos, foco (siempre hay una enfocada), pausa, reinicio; implementa `IShowcaseCommandSink` |
| `ShowcaseInput` | único lector de `UnityEngine.Input`; manda comandos al director |
| `StationActivityPolicy` | Activa / Reducida / Dormida |
| `ShowcaseCameraRig` | Selector, Tour (serpentina) y Libre; la cámara cuelga de un `Pivote` |
| `MockWorld` | mundo simulado y puertos `ISpatialQuery`, `ISurfaceProbe`, `IViewerProbe` de la estación |
| `FichaView` | la placa 3D, armada sólo desde el `EffectDefinition` |

## 2. Estructura de una estación

```
<C>_<S>_Station      StationRoot + SceneCompositionRoot(autoBuild=false, autoTick=false) + MockWorld
  Utileria/          utilería estática (tarima, fondo, muros...)
  Anclas/            StationAnchors: Transforms con nombre ("Centro", "Objetivo", "Suelo", "Camara", los tuyos)
  Vistas/            ViewScope: TODAS las vistas del efecto (la escena agrega acá la Ficha)
  Monitor/           sólo Kind = Monitor: CamaraMonitor (renderer 2, RT 960 x 540) + Pantalla 4,8 x 2,7
    Diorama/         lo que ve la cámara del monitor
```

Espacio local: origen en el centro, a nivel del suelo; +Z hacia el fondo; la cámara mira desde -Z.

| Kind | Lo que ya trae | `FloorHeight` | Ancla "Camara" |
|---|---|---|---|
| Tarima | tarima 6 x 6 x 0,3 + fondo 6 x 3,5 en z = +3 | 0,3 | (0; 1,7; -7) mirando a (0; 1,2; 0) |
| Arena | losa 12 x 12 (24 x 12 si `Span` = 2), tope en 0 | 0 | igual; Span 2: (0; 3,5; -13) mirando a (0; 1; 0) |
| Monitor | tarima sin fondo, pantalla, marco, diorama con piso 12 x 12 y fondo | 0 (piso del diorama) | igual, mirando al centro de la pantalla |

En **Monitor** el efecto se arma dentro del diorama (`b.Diorama`, en `StationBuilder.DioramaOffset(columna)`, 400 m detrás
de la grilla). Las anclas "Centro", "Objetivo" y "Suelo" ya están ahí; para las tuyas sumá `b.ContentOrigin`.
Las posiciones de dominio son SIEMPRE de mundo: `Context.Anchors.Position("Muro")` ya devuelve mundo.

## 3. La estación de una rebanada (`Editor/AssetBuilders/Effects/<S>Assets.cs`)

```csharp
// VFXFinal · <WP> · contrato v1
using DaVinci.VFXFinal.Composition.Installers;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Editor.Showcase;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.Effects
{
    public sealed class ShOp01DegradacionAssets : IEffectAssetBuilder
    {
        public string EffectCode => "SH-OP-01";
        public int Order => 100;

        public void Build(IAssetBuildContext context)
        {
            Material muro = context.Material("Materials/SH-OP-01_Muro.mat", "Shaders/SH-OP-01_Degradacion.shadergraph", m => { });
            var config = context.Data<ShOp01DegradacionViewConfig>("Data/ViewConfigs/ShOp01_DegradacionViewConfig.asset", c => { });
            var installer = context.Data<ShOp01DegradacionInstaller>("Data/Installers/Effects/ShOp01_DegradacionInstaller.asset", i => { });
            var scenario = context.Data<ShOp01DegradacionScenarioAsset>("Data/Scenarios/ShOp01_DegradacionScenario.asset", s => { });

            StationBuilder b = context.Station(EffectCode);          // ya trae tarima, fondo, anclas, ViewScope y MockWorld
            Vector3 lugar = b.ContentOrigin + new Vector3(0f, b.FloorHeight, 1f);
            b.Anchor("Muro", lugar + new Vector3(0f, 1.2f, 0f));     // el escenario lo busca por nombre
            GameObject pared = b.Prop("Muro", context.Mesh("M_Muro_Panel"), muro, lugar, Vector3.zero, Vector3.one);
            b.Entity(pared, "Muro");                                  // MockWorld.AddEntity(.., "Muro", ..) le asigna el Id

            var view = b.View<ShOp01DegradacionView>("Degradacion", Vector3.zero);   // hijo de Vistas/
            view.Configure(config, pared.GetComponent<MeshRenderer>());               // el método que tu vista exponga

            b.Installers(
                context.ModelInstaller<DestructibleModelInstaller>(),
                context.ModelInstaller<VitalsModelInstaller>(),
                installer);                                           // + WindCueInstaller y SoundCueInstaller (siempre)
            b.Scenario(scenario);
            b.Ground(SurfaceKind.Concrete, b.FloorHeight);
            b.Save();                                                 // Prefabs/Stations/SH-OP-01_ShOp01_Degradacion_Station.prefab
        }
    }
}
```

Reglas: nada de `Find*` ni `Resources.Load`; todo por referencias serializadas que deja el builder. Si tu builder falla a
mitad, `b.Discard()`. `b.CameraAnchor(pos, mirarA)` cambia el encuadre (la ficha se ubica sola respecto de esa ancla).
El builder construye en una escena de previsualización: no toca la escena abierta. No agregues cámaras propias salvo el
monitor que ya trae; para las cámaras del ámbito, ver la sección 6.

## 4. El escenario (`Showcase/Scenarios/<S>Scenario.cs`)

El escenario es el mock del juego: sólo publica **comandos de dominio** en `Context.Domain` (lo mismo que harán los
adaptadores en Fase 2). Dura exactamente `LoopSeconds`; al terminar, `StationRoot` hace `End` -> `Teardown` (ResetCue a
las vistas, ámbito nuevo, `MockWorld.Clear`) -> `Build` -> `Begin`, y `Build()` se vuelve a llamar: cada vuelta arranca de
cero (mismos Id, misma semilla).

```csharp
// VFXFinal · <WP> · contrato v1
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;

namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    public sealed class ShOp01DegradacionScenario : TimelineScenario
    {
        private EntityId _muro;
        private Vector3 _punto;

        protected override void Build()
        {
            _muro = Context.World.AddEntity(EntityKind.Destructible, "Muro", 1.5f);
            _punto = Context.Anchors.Position("Muro");
            Context.Domain.Publish(new DestructibleRegistered(_muro, SurfaceKind.Concrete, 100f, 4, _punto));

            At(1.0f, Golpe);
            At(2.5f, Golpe);
            At(4.0f, Golpe);
            At(6.0f, Golpe);      // la última acción, siempre < LoopSeconds (lo verifica tu test con LastCueSeconds)
        }

        protected override void OnInteraction()
        {
            Golpe();              // E o clic: repite la acción principal
        }

        private void Golpe()
        {
            Vector3 direccion = Context.Anchors.Forward;
            Context.Domain.Publish(new DamageRequested(_muro, 25f, DamageKind.Explosion, _punto, direccion, _punto, EntityId.None));
        }
    }

    public sealed class ShOp01DegradacionScenarioAsset : ScenarioAsset
    {
        public override string EffectCode => "SH-OP-01";
        public override IShowcaseScenario Create() => new ShOp01DegradacionScenario();
    }
}
```

- `At(segundos, acción)` sólo dentro de `Build()`. Orden por tiempo; a igual tiempo, el de declaración. `Tick` dispara
  cada acción una sola vez por vuelta. `OnTick(loopTime, dt)` para movimiento continuo; `OnEnd()` al cerrar la vuelta.
- Azar: `Context.Random` (determinista). Tiempo: `loopTime` o `Context.Clock`; nunca `Time.*`.
- `Context.World`: `AddEntity`, `SetGround`, `SetSurfaceAt`, `PositionOf`, `SetPosition`. Raycast contra esferas y suelo.
- Test mínimo (EditMode): `Begin` con un `ScenarioContext` de Core (`DomainBus`, `ManualClock`, `Scheduler`,
  `XorShiftRandom`) y `LastCueSeconds < LoopSeconds`; ver `Tests/EditMode/Showcase/TimelineScenarioTests.cs`.

## 5. Controles

| Tecla | Acción |
|---|---|
| Tab | Ver todos / Uno por uno |
| Flechas (o A / D) | estación siguiente / anterior (da la vuelta) |
| 1 a 9 | primera estación de la fila (SH-OP, SH-TR, SH-EL, PP, PS, EC, EX y, desde WP-27, las dos filas de logro: 8 = LG-01 a LG-05, 9 = LG-06 a LG-10) |
| Espacio | pausar o reanudar los loops (la cámara sigue) |
| R | reiniciar el loop de la enfocada |
| E o clic | `TriggerInteraction` de la enfocada |
| T | recorrido automático (si estabas en Uno por uno, pasa a Ver todos) |
| C | cámara libre: WASD, Q / Z bajar / subir, Shift rápido, botón derecho + mouse; las flechas siguen navegando |
| F | mostrar u ocultar fichas |
| H | ayuda en pantalla |

Los tests no usan teclado: `IShowcaseCommandSink.Execute(ShowcaseCommand, arg)`, o la API del director (`Focus`,
`SetMode`, `Step(dt)` con `AutoStep = false`, `Paused`, `Stations`, `Focused`, `MainCamera`, `Rig`).

## 6. Actividad y cámaras

- **Uno por uno**: sólo corre la enfocada; las demás quedan **Dormidas** en su estado de reinicio (ámbito recién
  construido, vistas tras ResetCue, escenario sin empezar).
- **Ver todos**: corren todas; las que están a más de 45 m o fuera de cuadro, **Reducidas** (paso cada 3 cuadros con el
  delta acumulado: el loop dura lo mismo).
- Lista de cámaras del ámbito (`Context.Cameras` en tus vistas):
  - Tarima, o arena sin post proceso compuesto: [principal] siempre.
  - Monitor (PP-01/02/03): [monitor] siempre; + principal si está enfocada en Uno por uno (el PP a pantalla completa).
  - Arena que compone un PP (EC-01, EC-02; `Composes` con "PP-..."): [principal] sólo si está enfocada; si no, [].
- `Primary` es la primera de la lista (el observador de `IViewerProbe`). Una vista de PP escribe en
  `Context.Cameras.GlobalsOf(cam)` para cada cámara de la lista, nunca en una cámara que no esté en ella.

## 7. Estación PENDIENTE

Si no existe `Prefabs/Stations/<C>_<S>_Station.prefab`, la escena pone una estación estándar con utilería gris y el
cartel "PENDIENTE"; la ficha muestra "PENDIENTE" mientras `EffectDefinition.Integrated` sea false. Esa estación corre su
loop sin escenario (la barra de la ficha avanza igual).

## 8. Estaciones de logro (filas 7 y 8, WP-27)

Con el catálogo v2 el showcase tiene **39 estaciones**: las 29 de siempre (filas 0 a 6) y los diez efectos de logro
LG-01 a LG-10 (números 30 a 39) en dos filas de cinco: fila 7 = LG-01 a LG-05 y fila 8 = LG-06 a LG-10, columnas 0 a 4
(tipos del anexo D: Monitor, Tarima, Arena, Monitor, Arena / Arena, Arena, Arena, Tarima, Arena). Las teclas 8 y 9 saltan
a la primera estación de cada fila. La ficha es la de siempre (código, N° 30 a 39, nombre, duración, las diez marcas de
la consigna, descripción de hasta 10 palabras), con banda turquesa para la categoría Logro.

**Cómo entra una rebanada de logro sin tocar el showcase.** Todo sale del catálogo (`LogroStationRegistry`):

1. El pipeline lee `Seeds/` y `Seeds/Logros/` (`LogroCatalogSource`): da igual dónde esté la semilla y tienen que estar
   los 39 códigos de `EffectRoster`.
2. La rebanada deja `Prefabs/Stations/<C>_<S>_Station.prefab` (con `StationBuilder`, como cualquier efecto): la escena
   usa esa estación y el catálogo la marca integrada. Sin el prefab la estación queda PENDIENTE (sección 7).
3. Si la rebanada deja `Data/Scenarios/<S>Scenario.asset`, ese es el mock. Si no, la escena asigna el **guion de
   respaldo** (`LogroGuionScenario`, un asset por efecto en `Data/Scenarios/Logros/`): publica los comandos del contrato
   v2-SP (`HitZoneResolved` + `DamageObserved`, `DeathObserved`, `StreakObserved`, `MultiKillObserved`,
   `ObjectivePhaseObserved`, `PickupCollected`) para que los modelos espejo de WP-11 produzcan los hechos y el controller
   del efecto publique sus cues. Necesita esos modelos instalados en el ámbito de la estación; E o clic repite la acción.
4. Regenerar la escena (`GenerateAll` o `GenerateOnly`) y listo: el registro anota en el log una línea por logro
   (PENDIENTE, escenario propio, guion de respaldo).

La sonda del ejecutable (`-vfxSmoke`) verifica los 39 códigos, las filas 0 a 8, la fila, columna y ficha de cada logro y
lista los pendientes (`pendingLogros`); con `-vfxSmokeRequireLogros` un logro pendiente es un problema. El build de humo
(`ShowcaseSmokeBuild`) anota cuántos efectos tiene el catálogo y cuáles de logro siguen pendientes, y con
`-vfxRequireLogros` no construye si no son 39 o si alguno sigue pendiente.
