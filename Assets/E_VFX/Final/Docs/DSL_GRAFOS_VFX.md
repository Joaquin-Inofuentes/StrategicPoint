# DSL de grafos: VFX Graph (WP-16b)

Superficie **congelada** (contrato v1, Anexo B 11.3 + agregados) del DSL que arma `.vfx` por código. Vive en
`Editor/GraphAuthoring/Vfx/` (assembly amigo `Unity.VisualEffectGraph.EditorTests`, namespace
`DaVinci.VFXFinal.GraphAuthoring`). Validado con Unity 2022.3.5f1 + VFX Graph 14.0.8 + URP 14.0.8.

---

## 1. Superficie pública exacta

```csharp
public static class Vfx
{
    public static VfxGraph  NewGraph(string assetPath);   // "Assets/....vfx"; si existe, reemplaza el contenido y conserva el .meta
    public static VfxReport Inspect(string assetPath);    // lee un .vfx importado, no escribe
}

public sealed class VfxGraph
{
    public VfxProperty Exposed(string name, VfxType type, object defaultValue, string tooltip);  // name PascalCase: "CantidadRafaga"
    public VfxEvent    Event(string name);                                    // "Disparar" (mismo nombre = mismo evento)
    public VfxSystem   System(string name, int capacity, VfxSpace space);     // Initialize + Update enlazados; bounds automáticos
    public void        Group(string numberedTitle, params VfxSystem[] systems);   // "1 · Chispas"
    public void        Sticky(string title, string body, VfxSystem near);         // arriba del grupo de 'near' (body >= 80)
    public VfxReport   Save();
}

public sealed class VfxSystem
{
    public VfxSystem SpawnBurst(VfxValue count, VfxEvent onEvent);   // ráfaga única por evento (null = OnPlay)
    public VfxSystem SpawnRate(VfxValue rate);                       // partículas por segundo
    public VfxSystem StartOn(VfxEvent onEvent);                      // evento -> Start del spawn
    public VfxSystem StopOn(VfxEvent onEvent);                       // evento -> Stop del spawn
    public VfxSystem Init(string blockType, params (string slot, VfxValue value)[] slots);
    public VfxSystem Update(string blockType, params (string slot, VfxValue value)[] slots);
    public VfxSystem InitSet(string attribute, VfxValue value);               // SetAttribute fijo
    public VfxSystem InitRandom(string attribute, VfxValue a, VfxValue b);    // SetAttribute aleatorio (vector: PerComponent)
    public VfxSystem UpdateSet(string attribute, VfxValue value);
    public VfxSystem SubgraphBlock(string assetPath, VfxStage stage);        // .vfxblock existente
    public VfxSystem Bounds(Vector3 center, Vector3 size);                   // bounds manuales
    public VfxSystem OutputQuad(string shaderGraphPath, VfxBlend blend, Action<VfxOutput> setup);
    public VfxSystem OutputMesh(Mesh mesh, string shaderGraphPath, Action<VfxOutput> setup);
}

public sealed class VfxOutput
{
    public VfxOutput Set(string slot, VfxValue value);       // slot del contexto; propiedades del SG = su REFERENCIA ("_ColorParticula")
    public VfxOutput Block(string blockType, params (string slot, VfxValue value)[] slots);
    public VfxOutput Setting(string name, VfxValue value);   // ej. "sort", "cullMode"
}

public sealed class VfxValue    // implícito desde float, int, bool, Vector2/3/4, Color, string, Mesh, Texture2D, VfxProperty
{
    public static VfxValue Of(object value);   // para otros tipos de slot: Gradient, AnimationCurve...
}
public sealed class VfxProperty { public string Name { get; } public VfxType Type { get; } }
public sealed class VfxEvent    { public string Name { get; } }

public enum VfxType  { Float, Int, Bool, Vector2, Vector3, Vector4, Color, Texture2D, Mesh }
public enum VfxSpace { Local, World }
public enum VfxBlend { Alpha, Additive, Premultiply, Opaque }   // con Shader Graph manda la superficie del grafo
public enum VfxStage { Initialize, Update, Output }

[Serializable] public sealed class VfxReport
{
    public string AssetPath; public int Systems, Groups, StickyNotes, Subgraphs, Contexts, Blocks, Errors, Warnings;
    public string[] SystemNames, Events, ExposedProperties, OutputsShaderGraphs, BlockTypes, GroupTitles,
                    NamingViolations, ErrorMessages, WarningMessages;
    public string ToJson(bool pretty = true);
}
```

### Reglas de los bloques y slots

- `blockType` = **nombre de la clase** del paquete (`Editor/Models/Blocks/Implementations/`), sin distinguir mayúsculas.
- En la lista de slots, un nombre que empieza con **`@` es un setting** del bloque (se aplica antes que los slots, porque
  los settings cambian qué slots existen): `("@attribute", "lifetime")`, `("@Random", "Uniform")`, `("@Source", "Source")`.
  Enums por texto.
- Los slots aceptan **rutas con punto** hacia los campos: `"arcSphere.sphere.radius"`, `"Plane.position"`.
- Un `VfxProperty` como valor **conecta** el parámetro expuesto al slot (crea su nodo en el grafo).
- Bloque o slot inexistente: excepción en el momento, con la lista de slots válidos.

## 2. Qué hace `Save()`

1. **Valida** (lanza `InvalidOperationException` con todos los motivos, sin escribir): propiedades y eventos PascalCase
   sin espacios (3–32), títulos de grupo `N · Texto`, todo sistema en exactamente un grupo, todo sistema con spawn y con
   salida, notas con sistema de referencia y >= 80 caracteres, propiedades conectadas a algo.
2. **Acomoda**: cada sistema es una columna de 560 px (Evento, Spawn, Initialize, Update, salidas de arriba a abajo, con
   alto estimado por bloque); los grupos van de izquierda a derecha en el orden declarado; la nota arriba de su grupo; cada
   propiedad 300 px a la izquierda del primer contexto que la usa, dentro de su grupo.
3. **Escribe** (`UpdateSubAssets` + `VisualEffectResource.WriteAsset`), **compila** (`ImportAsset` sincrónico con
   `explicitCompile`) y devuelve el `VfxReport`. `Errors` = errores/excepciones logueados durante la importación +
   errores de los shaders y compute shaders generados (sub-assets del .vfx) + "no generó shaders".

Ojo: a diferencia de `Sg.NewGraph`, `Vfx.NewGraph` **crea el archivo vacío** si no existía (el modelo de VFX necesita su
recurso). Si `Save()` se rechaza, en disco queda ese .vfx vacío (o el contenido anterior si ya existía).

## 3. Ejemplo validado (muestra S2, `Samples/DslVfxSample.cs`)

```csharp
var g     = Vfx.NewGraph("Assets/E_VFX/Final/VFXGraphs/_Muestras/DSL_Chispas.vfx");
var tint  = g.Exposed("ColorChispa", VfxType.Color, new Color(4f, 2f, 0.6f, 1f), "Color HDR de las chispas.");
var count = g.Exposed("CantidadRafaga", VfxType.Float, 300f, "Partículas por cada evento Disparar.");
var fire  = g.Event("Disparar");

var sparks = g.System("Chispas", 1024, VfxSpace.World)
    .SpawnBurst(count, fire)
    .Init("PositionSphere", ("arcSphere.sphere.radius", 0.2f))
    .InitRandom("velocity", new Vector3(-2.5f, 2.5f, -2.5f), new Vector3(2.5f, 6f, 2.5f))
    .InitRandom("lifetime", 1.5f, 2.5f)
    .InitSet("size", 0.07f)
    .InitSet("color", new Color(1f, 0.8f, 0.5f))
    .Update("Gravity", ("Force", new Vector3(0f, -9.81f, 0f)))
    .Update("Drag", ("dragCoefficient", 0.6f))
    .Update("CollisionPlane", ("Plane.position", Vector3.zero), ("Plane.normal", Vector3.up), ("Bounce", 0.45f), ("Friction", 0.1f))
    .OutputQuad("Assets/E_VFX/Final/Shaders/_Muestras/DSL_ParticulaVfx.shadergraph", VfxBlend.Additive,
                o => o.Set("_ColorParticula", tint));

var shards = g.System("Esquirlas", 128, VfxSpace.World)
    .SpawnBurst(24f, fire)
    /* ... */
    .OutputMesh(Resources.GetBuiltinResource<Mesh>("Cube.fbx"), ".../DSL_MallaVfx.shadergraph",
                o => o.Set("_ColorParticula", new Color(0.6f, 1.2f, 3f, 1f)));

g.Group("1 · Chispas", sparks);
g.Group("2 · Esquirlas", shards);
g.Sticky("Ráfaga de chispas", "El evento Disparar suelta CantidadRafaga partículas ... (>= 80 caracteres)", sparks);
g.Sticky("Esquirlas", "... (>= 80 caracteres)", shards);
VfxReport r = g.Save();   // Systems 2, Groups 2, StickyNotes 2, Errors 0
```

En juego: `vfx.SetFloat("CantidadRafaga", 300); vfx.SendEvent("Disparar");` (o con `VFXEventAttribute`).

## 4. Bloques y slots validados

**Usados y compilados en la muestra (0 errores) y simulados en PlayMode:** `VFXSpawnerBurst`, `PositionSphere`,
`SetAttribute`, `Gravity`, `Drag`, `CollisionPlane`, `Orient`, salidas `VFXPlanarPrimitiveOutput` (quad) y `VFXMeshOutput`
(malla), ambas con Shader Graph propio.

| Bloque (`blockType`) | Contexto | Settings (`@`) | Slots |
|---|---|---|---|
| `VFXSpawnerBurst` (lo usa `SpawnBurst`) | Spawn | `repeat` Single/Periodic, `spawnMode` Constant/Random, `delayMode` | `Count` (float), `Delay` |
| `VFXSpawnerConstantRate` (lo usa `SpawnRate`) | Spawn | | `Rate` |
| `VFXSpawnerPeriodicBurst` | Spawn | | `nb` (V2), `period` (V2) |
| `SetAttribute` | Init/Update/Output | `attribute` (texto: position, velocity, lifetime, size, color, alpha, angle...), `Composition` Overwrite/Add/Multiply/Blend, `Source` Slot/Source, `Random` Off/Uniform/PerComponent, `channels` | Sin Random: el atributo con mayúscula (`Lifetime`, `Velocity`, `Color`...). Con Random: `A`, `B`. |
| `PositionSphere` | Init | `positionMode` Surface/Volume/…, `spawnMode` Random/Custom, `compositionPosition` | `arcSphere.sphere.radius`, `arcSphere.sphere.transform.position`, `arcSphere.arc` |
| `PositionAABox` | Init | igual que arriba | `Box.center`, `Box.size` |
| `PositionCircle` | Init | | `arcCircle.circle.radius`, `arcCircle.circle.transform.*`, `arcCircle.arc` |
| `PositionCone` | Init | `heightMode` | `arcCone.cone.baseRadius`, `.topRadius`, `.height`, `arcCone.arc` |
| `PositionLine` | Init | | `line.start`, `line.end` |
| `PositionTorus` | Init | | `arcTorus.torus.majorRadius`, `.minorRadius` |
| `VelocityRandomize` | Init | `speedMode` | `Speed`, `DirectionBlend` |
| `VelocityDirection` | Init | `speedMode` | `Direction` (V3), `Speed`, `DirectionBlend` |
| `Gravity` | Update | | `Force` (V3) |
| `Force` | Update | `Mode` Absolute/Relative | `Force` (V3) |
| `Drag` | Update | `UseParticleSize` | `dragCoefficient` |
| `Turbulence` | Update | `Mode`, `NoiseType` Value/Perlin/Cellular | `FieldTransform.*`, `Intensity`, `Drag`, `frequency`, `octaves`, `roughness`, `lacunarity` |
| `CollisionPlane` | Update | `mode` Solid/Inverted, `radiusMode` None/FromSize/Custom, `roughSurface` | `Plane.position`, `Plane.normal`, `Bounce`, `Friction`, `LifetimeLoss` |
| `CollisionSphere` | Update | igual | `sphere.radius`, `sphere.transform.position`, `Bounce`, `Friction`, `LifetimeLoss` |
| `ConformToSphere` | Update | | `Sphere.center`, `Sphere.radius`, `attractionSpeed`, `attractionForce`, `stickDistance`, `stickForce` |
| `ColorOverLife` | Update/Output | `mode` Color/Alpha/ColorAndAlpha, `ColorComposition`, `AlphaComposition` | `gradient` (usar `VfxValue.Of(new Gradient())`) |
| `Orient` (`OutputQuad` agrega FaceCameraPlane) | Output | `mode` FaceCameraPlane/FaceCameraPosition/AlongVelocity/…, `axes` | — |
| `FlipbookPlay` | Update | `mode` | `FrameRate` |

Catálogo completo de los 66 bloques del paquete con settings y slots por defecto:
`D:\Temp\vfx\out\reports\dsl_vfx_blocks.txt` (lo genera `DslVfxSample.Run`). Los slots de `SetAttribute` aparecen recién
después de fijar `@attribute`.

**Salidas:**

- `OutputQuad(sg, ...)`: el Shader Graph necesita `SupportVfxGraph(true)`; sus propiedades aparecen como slots del contexto
  con la **referencia** (`_ColorParticula`). Se pueden conectar a propiedades expuestas del VFX.
- `OutputMesh(mesh, sg, ...)`: probado con `Cube.fbx` incorporado y el SG opaco `DSL_MallaVfx` (sombreado por normal): se ve.
- Sin Shader Graph (`shaderGraphPath` null): usa el shader por defecto del VFX con `blend`.

## 5. Qué se probó y qué no

| Cosa | Estado |
|---|---|
| Evento propio + ráfaga + Init/Update + quad con SG propio + propiedades expuestas + grupos + notas | **Validado**: 0 errores; PlayMode `aliveParticleCount` = 324 (300 + 24); foto `evidencia/dsl/DSL_Chispas_playmode.png`. |
| Propiedad expuesta conectada al `Count` del burst | **Validado**: con `SetFloat("CantidadRafaga", 0)` viven exactamente 24 (sólo las esquirlas). |
| Salida de mallas con SG opaco | **Validado**: foto `DSL_Esquirlas_playmode.png` (cubos celestes sombreados). |
| Salida de mallas con el SG **transparente aditivo basado en UV** (el del quad) | **No se ve** (las partículas viven pero no se dibuja nada). Causa no aislada (UV de la malla o transparencia). Para mallas, usar un SG que no dependa de UV, u opaco. |
| Atributo de evento (`SetAttribute` color con `@Source = Source` + `SendEvent` con `VFXEventAttribute`) | **Validado sólo con la salida por defecto** (sin SG): cubos teñidos con el color del evento, foto `DSL_Esquirlas_sinSG_colorDelEvento.png`. Un SG no lee el atributo color de la partícula: hay que pasarlo por una propiedad del grafo (el DSL no tiene operadores "Get Attribute"). |
| `InitRandom` con vectores | Corregido: con `Random = Uniform` un solo número mezcla A y B y las partículas quedan en la recta A-B; ahora usa `PerComponent` para vectores. |
| `SubgraphBlock`, `StartOn`/`StopOn`, `SpawnRate`, `Bounds` | **No validados en Unity** (compilan; `SpawnRate` sólo se usó en tests de rechazo, que no compilan el VFX). El DSL no crea `.vfxblock`. |
| Simulación en Edit mode (`Simulate` + `Render` en batch) | No da partículas (0): la prueba firme es el test de PlayMode. |

## 6. Errores típicos

| Mensaje | Arreglo |
|---|---|
| `No existe el bloque "X"` | Nombre de clase del paquete (tabla de arriba o `dsl_vfx_blocks.txt`). |
| `... no tiene el slot "Y". Slots: ...` | Usar un nombre de la lista; para campos, ruta con punto. En `SetAttribute`, fijar antes `@attribute`. |
| `... no tiene el setting "Z". Settings: ...` | Los settings van con `@`. |
| `El Shader Graph ... no tiene Support VFX Graph activado` | `SgTarget.UrpUnlit(s => s.SupportVfxGraph(true))`. |
| `El sistema "S" no está en ningún grupo` | `g.Group("N · ...", s)`. |
| `Propiedad "color chispa": debe ser PascalCase` | `ColorChispa`. |
| `La propiedad "X" no está conectada a nada` | Usarla como valor de algún slot o borrarla. |

## 7. Tests

- EditMode `Tests/EditMode/GraphAuthoring/VfxDslTests.cs`: lectura de la muestra, propiedades visibles desde el componente,
  rechazos de `Save`, errores claros de bloque/slot.
- PlayMode `Tests/PlayMode/GraphAuthoring/VfxDslPlayModeTests.cs`: `SendEvent("Disparar")` y `aliveParticleCount > 0`;
  con `CantidadRafaga = 0`, exactamente 24. Deja las fotos en `D:\Temp\vfx\evidencia\dsl\`.
