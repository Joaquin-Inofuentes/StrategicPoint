# Pipeline de editor (WP-19)

Cómo se generan, validan, capturan y empaquetan los assets del showcase. Todo lo que hay en las carpetas generadas
(`Shaders/`, `VFXGraphs/`, `Materials/`, `Prefabs/`, `Data/`, `Textures/`, `Meshes/`, `Audio/`, `Scenes/`) sale de
acá: nadie lo escribe a mano.

Código: `Editor/Pipeline/` (entrada, orden, contextos, descubrimiento), `Editor/Catalog/` (seeds, catálogo,
validadores), `Editor/Build/ShowcaseSmokeBuild.cs`, `Editor/Capture/GraphShots.cs`, y los tests
`Tests/EditMode/Pipeline/PipelineTests.cs`, `Tests/PlayMode/Capture/ShowcaseCaptureTests.cs` y `PerfTests.cs`.

## 1. Cómo se corre cada cosa

Siempre con el protocolo de un solo Unity (anexo D): lock tomado, ruta explícita del ejecutable 2022.3.5f1,
`-projectPath` y `-logFile` entre comillas, `Start-Process -Wait -PassThru` y lectura del código de salida.

```powershell
$U = 'C:\Program Files\Unity\Hub\Editor\2022.3.5f1\Editor\Unity.exe'
$P = 'D:\Temp\vfx\DV_C4_Juego'
$OUT = 'D:\Temp\vfx\out'
# $Args = "-projectPath `"$P`" -logFile `"$log`" " + <lo de la tabla>
```

| ID | Qué | Argumentos (además de `-projectPath` y `-logFile`) | Salida |
|---|---|---|---|
| C2 | Generar todo | `-batchmode -quit -executeMethod DaVinci.VFXFinal.Editor.Pipeline.BatchEntry.GenerateAll` | 0 / 10 / 11 |
| C2b | Generar un efecto | `-batchmode -quit -executeMethod DaVinci.VFXFinal.Editor.Pipeline.BatchEntry.GenerateOnly -vfxOnly SH-TR-03` | 0 / 10 / 11 |
| C3 | Tests EditMode (incluye `PipelineTests`) | `-batchmode -runTests -testPlatform EditMode -assemblyNames DaVinci.VFXFinal.Tests.EditMode -testResults "$OUT\reports\editmode_<ts>.xml"` | 0 / 2 / 3 |
| C5 | Capturas del showcase | `-batchmode -runTests -testPlatform PlayMode -assemblyNames DaVinci.VFXFinal.Tests.PlayMode -testCategory "Capture" -testResults "$OUT\reports\capture_<ts>.xml" -vfxOut "$OUT\capturas\showcase"` (**sin** `-nographics`) | 0 / 2 / 3 |
| C6 | Rendimiento | como C5 con `-testCategory "Perf"` y `-vfxOut "$OUT\reports"` | 0 / 2 / 3 |
| C7 | Build de humo | `-batchmode -quit -executeMethod DaVinci.VFXFinal.Editor.Pipeline.BatchEntry.BuildShowcaseSmoke -vfxOut "$OUT\builds\humo_showcase"` | 0 / 12 |
| C8 | Validar sin regenerar | `-batchmode -quit -executeMethod DaVinci.VFXFinal.Editor.Pipeline.BatchEntry.ValidateAll` | 0 / 11 |
| C9 | Capturas de grafos (con ventana) | **sin** `-batchmode`: `-executeMethod DaVinci.VFXFinal.Editor.Pipeline.BatchEntry.CaptureGraphsInteractive -vfxOut "$OUT\capturas\grafos"` | 0 / 13 |

Códigos de `BatchEntry` (`ExitCodes.cs`): **0** correcto, **10** error de generación (un paso o un builder lanzó),
**11** error de validación (grafos con faltas, errores de shader/VFX o checks que mienten), **12** build, **13**
captura. Una excepción no atrapada da 1 (no debería pasar: todo método atrapa y traduce). Con `-runTests` Unity sale
solo: 0 verde, 2 tests fallidos, 3 error de ejecución.

Argumentos propios (los lee `CommandLineArgs` de `System.Environment.GetCommandLineArgs()`):

- `-vfxOnly <código>`: sólo `GenerateOnly`.
- `-vfxOut <carpeta>`: build de humo, capturas de grafos, capturas del showcase y rendimiento.
- `-vfxReports <carpeta>` (opcional): reemplaza `D:\Temp\vfx\out\reports` en los reportes de `BatchEntry`.

Uso manual: menú **VFXFinal > Generar todo** (la misma corrida que C2, sin cerrar el Editor; el resultado queda en la
consola y en el reporte).

## 2. Qué hace `GenerateAll`, paso por paso

Orden del contrato v1.1, D. Cada paso queda en el reporte con nombre, duración, conteos (ítems, creados,
actualizados, errores) y, si corresponde, un renglón por builder. La compilación asíncrona de shaders está apagada
durante toda la corrida (`ShaderUtil.allowAsyncCompilation = false`) y se restaura al final.

| Paso | Qué | Quién lo implementa |
|---|---|---|
| 00 Seeds | lee los 29 `Seeds/*.effect.json` (JsonUtility); un seed inválido corta con 10 | `SeedImporter` |
| 01 Mallas y audio compartidos | `SharedAssets.BuildAll(log)` + `Refresh` | WP-16c |
| 02 Subgraphs y grafos compartidos | `SharedSubGraphs.BuildAll(log)`; si existen, `SharedVfxSubGraphs` y `SharedParticleGraphs` (por reflexión) | WP-16a/c |
| 03 Grafos de efectos | todos los `IEffectGraphBuilder`, ordenados por código | rebanadas |
| 04 Importar y validar grafos | `Refresh` sincrónico; `GraphValidator` inspecciona todos los grafos y escribe `graphs.json` | WP-19 |
| 05 Instaladores | un asset por tipo concreto de `ModelInstallerAsset` (`Data/Installers/Models/<Tipo>.asset`) y por instalador compartido (`Data/Installers/Shared/<Tipo>.asset`); cargar o crear, dentro de `StartAssetEditing` | WP-19 |
| 06 Assets de efectos | todos los `IEffectAssetBuilder`, por `Order` (0, 100, 200) y código | rebanadas |
| 07 Renderer | `RendererDataBuilder.Build` + `UrpAssetPatcher.Apply` | WP-17 |
| 08 Catálogo | `Data/Catalog/EffectCatalog.asset` + una definición por seed; `Integrated` = existe el prefab de estación; `CatalogValidator` mide y escribe `Measured`; `catalog_checks.json` | WP-19 |
| 09 Fichas y escena | `FichaPrefabBuilder` si expone `Build(ILog)` o `Build(ILog, EffectCatalog)`; `ShowcaseSceneBuilder.Build(log, catalog)` | WP-18 |
| 10 Reporte | `generate_<fechahora>.json` | WP-19 |

Una excepción en cualquier paso corta la corrida (los pasos siguientes figuran como "no corrió"), el reporte nombra
el paso y el builder (`failedStep`, `failedBuilder`, `error` con la pila) y la salida es 10. Si todo corrió pero hay
faltas en los grafos o el catálogo miente, la salida es 11: la escena igual se genera, para poder mirar.

`GenerateOnly -vfxOnly X`: corre los mismos pasos, pero los pasos 03 y 06 sólo llaman a los builders con
`EffectCode == X`; y sólo los grafos y el efecto X pueden hacer fallar la validación (los demás se informan). Los
pasos compartidos son idempotentes, así que repetirlos no cambia nada.

`ValidateAll`: pasos 04 y 08 sin escribir assets (no toca `Measured`); escribe `graphs.json`, `catalog_checks.json`
y `validate_<fechahora>.json`.

Los builders de assemblies de tests (nombre `DaVinci.VFXFinal.Tests*` o que referencian NUnit) **no** corren en
`GenerateAll`: sólo los ven los tests que los piden.

## 3. Reglas para los builders

- **Idempotentes:** cargar o crear. Nunca borrar y recrear (se pierde el GUID y se rompen las referencias). Si en
  la ruta hay un asset de otro tipo, el contexto lanza en vez de borrarlo.
- Rutas **relativas a `Assets/E_VFX/Final/`** y dentro de una carpeta generada; el contexto lo verifica (también la
  extensión: `.mat`, `.asset`, `.prefab`, `.shadergraph`, `.shadersubgraph`, `.vfx`).
- No leen la escena abierta, no usan `Selection`, no abren ventanas. Sin `FindObjectOfType`, `GameObject.Find`,
  `Resources.Load`, singletons ni estáticos mutables.
- Constructor público vacío y sin estado entre corridas.
- Un grafo pedido al contexto tiene que quedar escrito (`Save()`); una estación pedida tiene que guardarse
  (`station.Save()`). Si no, el builder falla con un mensaje que lo dice.

### Contextos

`IGraphBuildContext`: `ShaderGraph(rel, target)`, `SubGraph(rel)`, `VfxGraph(rel)` (crean la carpeta y delegan en el
DSL `Sg` / `Vfx`), `SharedSubGraph("SGS_RampaCalor")` (ruta completa; lanza si todavía no existe, con el nombre del
dueño), `Log`.

`IAssetBuildContext`:

| Método | Qué hace |
|---|---|
| `Material(rel, grafoRel, setup)` | carga o crea el `.mat`; le asigna el shader importado del grafo (si cambió); corre `setup`; mismo GUID siempre |
| `Data<T>(rel, setup)` | carga o crea un ScriptableObject (configs, instaladores de efecto, escenarios) |
| `Prefab(rel, build)` | `build()` arma un GameObject temporal; se guarda con `PrefabUtility.SaveAsPrefabAsset` (conserva el GUID) y se destruye |
| `Mesh(nombre)` / `Audio(nombre)` | de la forja compartida (`SharedAssets.LoadMesh` / `LoadAudio`); lanzan si falta |
| `Texture(nombre)` | textura propia de `Textures/` por nombre de archivo |
| `Load<T>(rel)` | asset existente (por ejemplo un material de un atómico, desde un complejo); lanza si falta |
| `Station(código)` | `StationBuilder` armado según el seed, que se guarda en `Prefabs/Stations/<C>_<S>_Station.prefab` |
| `ModelInstaller<T>()` | `Data/Installers/Models/<Tipo>.asset` (cargado o creado) |
| `SharedInstaller<T>()` | `Data/Installers/Shared/<Tipo>.asset` (WindCueInstaller, SoundCueInstaller) |
| `Definition(código)` | la definición del catálogo, o null si todavía no existe |

`Station(código)` usa la definición del catálogo; en la primera corrida (todavía sin catálogo) la crea en su ruta
final `Data/Catalog/<C>_<S>.asset` desde el seed, con el mismo GUID que después completa el paso 08: así la
referencia que guarda el prefab de la estación nunca queda rota.

## 4. Ejemplo completo de una rebanada (SH-OP-01)

Los nombres de tipos de la rebanada (`ShOp01_Degradacion*`) son los del anexo C, 6.1. La superficie exacta del DSL
de grafos (por ejemplo cómo se escribe un bloque del vértice o del fragmento en `SgStage`) está en
`Docs/DSL_GRAFOS.md` (WP-16a); acá se muestra la forma.

### 4.1 `Editor/GraphBuilders/Effects/ShOp01_DegradacionGraphs.cs`

```csharp
// VFXFinal · WP-20 · contrato v1
using DaVinci.VFXFinal.GraphAuthoring;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.Effects
{
    public sealed class ShOp01_DegradacionGraphs : IEffectGraphBuilder
    {
        public string EffectCode => "SH-OP-01";

        public void Build(IGraphBuildContext context)
        {
            SgGraph graph = context.ShaderGraph("Shaders/SH-OP-01_Degradacion.shadergraph",
                SgTarget.UrpLit(surface => surface.Opaque().CastShadows(true)));

            SgProperty colorBase;
            SgProperty danio;
            using (graph.Category("Superficie"))
            {
                colorBase = graph.Color("Color Base", "_ColorBase", new Color(0.55f, 0.53f, 0.5f), false);
            }

            using (graph.Category("Dinámico (código)"))
            {
                danio = graph.Range("Danio", "_Danio", 0f, 0f, 1f);   // lo escribe la vista por MaterialPropertyBlock
            }

            using (graph.Group("1 · Máscara de grietas"))
            {
                graph.Sticky("Grietas por Voronoi",
                    "El subgraph SGS_GrietasVoronoi dibuja líneas de grieta; el umbral sube con el daño para que crezcan.");
                SgPort grietas = graph.SubGraph(context.SharedSubGraph("SGS_GrietasVoronoi"),
                    ("Umbral", danio.Port));
                SgNode mezcla = graph.Node("LerpNode");
                graph.Connect(colorBase.Port, mezcla, "A");
                graph.Connect(graph.Constant(new Vector4(0.05f, 0.05f, 0.05f, 1f)), mezcla, "B");
                graph.Connect(grietas, mezcla, "T");
                graph.Fragment.Set("BaseColor", mezcla.Out("Out"));   // forma exacta: Docs/DSL_GRAFOS.md
            }

            SgReport report = graph.Save();   // falla si queda un nodo sin grupo o un nombre fuera de convención
            context.Log.Info("SH-OP-01: " + report.Nodes + " nodos, " + report.Groups + " grupos.");
        }
    }
}
```

### 4.2 `Editor/AssetBuilders/Effects/ShOp01_DegradacionAssets.cs`

```csharp
// VFXFinal · WP-20 · contrato v1
using DaVinci.VFXFinal.Composition.Installers;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Editor.Showcase;
using DaVinci.VFXFinal.Showcase.Scenarios;
using DaVinci.VFXFinal.View.Effects;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.Effects
{
    public sealed class ShOp01_DegradacionAssets : IEffectAssetBuilder
    {
        public string EffectCode => "SH-OP-01";

        public int Order => 100;   // atómico

        public void Build(IAssetBuildContext context)
        {
            // 1 · Materiales: el shader sale del grafo generado en el paso 03. Mismo GUID en cada corrida.
            Material muro = context.Material("Materials/SH-OP-01_Degradacion.mat", "Shaders/SH-OP-01_Degradacion.shadergraph",
                m => m.SetColor("_ColorBase", new Color(0.55f, 0.53f, 0.5f)));

            // 2 · Config de la vista (Config/View/Effects/ShOp01_DegradacionViewConfig.cs).
            ShOp01_DegradacionViewConfig config = context.Data<ShOp01_DegradacionViewConfig>(
                "Data/ViewConfigs/ShOp01_DegradacionViewConfig.asset", c =>
                {
                    c.DamagePropertyName = "_Danio";
                    c.FadeSeconds = 0.25f;
                });

            // 3 · Instalador del efecto, con sus ajustes del controller.
            ShOp01_DegradacionInstaller installer = context.Data<ShOp01_DegradacionInstaller>(
                "Data/Installers/Effects/ShOp01_DegradacionInstaller.asset", i =>
                {
                    i.Settings = ShOp01_DegradacionControllerSettings.CreateDefault();
                    i.Settings.MinDamageStep = 0.05f;
                });

            // 4 · Escenario (Showcase/Scenarios/ShOp01_DegradacionScenario.cs).
            ShOp01_DegradacionScenarioAsset scenario = context.Data<ShOp01_DegradacionScenarioAsset>(
                "Data/Scenarios/ShOp01_DegradacionScenario.asset", null);

            // 5 · Prefab de vista (para las que se instancian por pool o se reutilizan en complejos).
            GameObject viewPrefab = context.Prefab("Prefabs/Views/ShOp01_DegradacionView.prefab", () =>
            {
                var root = new GameObject("ShOp01_DegradacionView");
                root.AddComponent<ShOp01_DegradacionView>().Configure(config);   // método propio de la vista para builders
                return root;
            });

            // 6 · Estación: tarima, fondo, anclas, ViewScope y MockWorld los arma StationBuilder según el seed.
            StationBuilder station = context.Station("SH-OP-01");
            station.Anchor("Muro", new Vector3(0f, station.FloorHeight, 1.5f));
            GameObject pared = station.Prop("Muro", context.Mesh("M_Muro_Panel"), muro,
                new Vector3(0f, station.FloorHeight, 1.5f), Vector3.zero, Vector3.one);
            station.Entity(pared, "Muro");   // el MockWorld le asigna el Id por la clave "Muro"

            ShOp01_DegradacionView view = station.View<ShOp01_DegradacionView>("Degradacion", Vector3.zero);
            view.Configure(config);
            view.Target(pared.GetComponent<MeshRenderer>());

            station.Installers(                                  // WindCue y SoundCue los agrega solo
                context.ModelInstaller<DestructibleModelInstaller>(),
                context.ModelInstaller<CombustionModelInstaller>(),
                installer);
            station.Scenario(scenario);
            station.Save();                                      // obligatorio: guarda el prefab (mismo GUID)
            context.Log.Info("SH-OP-01: estación lista (vista en " + viewPrefab.name + ").");
        }
    }
}
```

Notas del ejemplo:

- Los instaladores de modelos de `models` del seed se piden con `ModelInstaller<T>()`; el asset ya lo creó el paso
  05 (y sus ajustes, el builder de modelos de WP-13). Un efecto nunca crea un modelo.
- Un complejo (`Order => 200`) reutiliza assets de sus atómicos con `context.Load<Material>("Materials/...")` o
  `context.Load<GameObject>("Prefabs/Views/...")`; si el atómico no está integrado, `Load` lanza y nombra la ruta.
- Para probar sólo esta rebanada: C2b con `-vfxOnly SH-OP-01`, después C4b con `-testFilter "ShOp01_Degradacion"`.

## 5. El catálogo no puede mentir

`CatalogValidator` compara lo declarado en `checks` del seed con lo medido en los grafos del efecto (en un compuesto,
también los de los efectos que compone; en un VFX, también los Shader Graph de sus salidas):

| Check | Medido como |
|---|---|
| vertexDisplacement | algún grafo con `VertexPositionConnected` |
| dynamicByCode | algún grafo con propiedades o globales (sólo se exige si se declaró Yes; que la vista las escriba lo prueba el test de la rebanada) |
| cursadaMethod | el método y el asset coinciden: `.shadergraph` para los Shader Graph (y el target, si el DSL lo informa), `.vfx` para VfxGraph, `ParticleSystem` en la estación para Shuriken, algo compuesto para Compuesto |
| trigonometry | nodo Sine, Cosine, Tangent, Arctangent2 o Polar Coordinates |
| vectorOps | Dot Product, Cross Product, Normalize, Distance, Length, Reflection, Fresnel o Rotate About Axis |
| subgraphs | algún grafo con subgraphs |
| stickyNotes | hay notas y ningún nodo fuera de la lista de cursada queda sin la suya |
| cleanProperties | todos los nombres cumplen la sección 11.3 (`PropertyNaming`) |
| playerInteraction | no se mide desde los grafos (lo prueba el test de la estación): se copia lo declarado |
| ownAssets | ninguna textura, malla ni audio referenciado (recursivo, grafos + prefab de estación) fuera de `Assets/E_VFX/Final/` |

Lo medido es Yes si está presente; si no, NA cuando se declaró NA y No en otro caso. Cualquier diferencia es falla
(salida 11) con una línea clara por check en `catalog_checks.json`. Nombre de 32 caracteres y descripción de 10
palabras como máximo (con `FichaText.WordCount`) se exigen siempre; los checks, sólo en efectos integrados (los
pendientes muestran "PENDIENTE").

## 6. Reportes

| Archivo | Lo escribe | Contiene |
|---|---|---|
| `out\reports\generate_<fechahora>.json` | C2 / C2b | `kind`, `exitCode`, `failedStep`, `failedBuilder`, `error`; por paso: segundos, ítems, creados, actualizados, errores, mensajes; por builder: segundos, assets (`+` creado, `~` actualizado) |
| `out\reports\validate_<fechahora>.json` | C8 | lo mismo, sólo con los pasos 04 y 08 |
| `out\reports\graphs.json` | C2 / C8 | por grafo: nodos, grupos, sticky notes, subgraphs, sistemas, errores del DSL y del compilador, nodos fuera de cursada sin nota, propiedades y sus faltas de nombre, vértice conectado, faltas y avisos |
| `out\reports\catalog_checks.json` | C2 / C8 | por efecto: estado (ok, falla, pendiente), cada check declarado contra medido con el detalle, palabras de la descripción, largo del nombre |
| `<vfxOut>\build_report.json` y `out\reports\smoke_build_<fechahora>.json` | C7 | resultado, errores y avisos del build, tamaño, segundos |
| `<vfxOut>\PENDIENTES.md` | C9 | grafos a capturar con el esquema `<grafo>_completo.png`, `<grafo>_grupoNN.png`, `<grafo>_propiedades.png` |
| `<vfxOut>\<C>_<S>_{neutro,heroe,final,ficha}.png`, `<C>_<S>_captura.json`, `panoramica_todos.png`, `capturas.json` | C5 | 1920 x 1080; por estación: tiempos reales del loop, % de píxeles cambiados neutro→héroe y héroe→final, uniforme, magenta, errores de consola, problemas |
| `<vfxOut>\perf.json` | C6 | medio, p95 y máximo en "ver todos" (10 s) y por estación enfocada (2 s), con los topes del gate Q8 (16,6 / 33,3 ms); no falla por tiempo |

## 7. Capturas y rendimiento (PlayMode)

- `ShowcaseCaptureTests` (categoría `Capture`): carga `Scenes/VFX_Showcase.unity` con
  `EditorSceneManager.LoadSceneAsyncInPlayMode`, `Time.captureFramerate = 30`, compilación asíncrona apagada. Por
  estación: modo uno por uno, `Focus(i)`, `RestartLoop()`, avanza cuadros reales hasta 0,2 s (neutro),
  `captureAtSeconds` (héroe) y `LoopSeconds - 0,2` (final); renderiza la cámara principal desde el ancla "Camara"
  mirando a 1,2 m sobre el centro; después la ficha en primer plano (cámara frente a la placa, del lado del ancla). Al
  final, la panorámica en "ver todos". Falla si hubo errores en la consola o si una estación integrada no cumple sus
  umbrales (`capture.minChangedVsNeutral`, `capture.minChangedOverTime`), sale uniforme o con magenta.
- `PerfTests` (categoría `Perf`): mide en tiempo real (sin `captureFramerate`) y sólo informa.

## 8. Si algo falla

| Síntoma | Dónde mirar |
|---|---|
| Salida 10 | `generate_*.json`: `failedStep`, `failedBuilder` y `error`; el log tiene la pila completa |
| Salida 11 | `graphs.json` (faltas por grafo) y `catalog_checks.json` (checks que mienten) |
| "Falta el subgraph compartido SGS_X" | el subgraph lo genera WP-16c o la rebanada dueña: revisar que exista su builder |
| "pidió grafos que no quedaron escritos" | el builder no llamó `Save()` del grafo |
| "armó la estación ... pero no llamó Save()" | falta `station.Save()` al final del builder de assets |
| "En <ruta> ya hay un X y se esperaba Y" | dos builders usan la misma ruta para cosas distintas: corregir la ruta (nunca se borra) |
| Capturas negras o magenta | ver anexo D, 9; `graphs.json`; el log de la corrida |
