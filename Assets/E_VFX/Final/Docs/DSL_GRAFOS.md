# DSL de grafos: Shader Graph (WP-16a)

Superficie **congelada** (contrato v1) del DSL que arma Shader Graphs y subgraphs por código. Vive en
`Editor/GraphAuthoring/ShaderGraph/` (assembly amigo `Unity.VisualEffectGraph.EditorTests`, namespace
`DaVinci.VFXFinal.GraphAuthoring`). El DSL de VFX Graph está en `DSL_GRAFOS_VFX.md`.

Versiones validadas: Unity 2022.3.5f1, URP 14.0.8, Shader Graph 14.0.8. Ningún tipo interno de los paquetes aparece
en una firma pública: los builders (`DaVinci.VFXFinal.Editor`) sólo ven lo de abajo.

---

## 1. Superficie pública exacta

```csharp
public static class Sg
{
    public static SgGraph  NewGraph(string assetPath, SgTarget target);   // "Assets/....shadergraph"
    public static SgGraph  NewSubGraph(string assetPath);                 // "Assets/....shadersubgraph"
    public static SgReport Inspect(string assetPath);                     // lee un grafo ya importado, no escribe
}

public sealed class SgTarget
{
    public static SgTarget UrpLit(Action<SgSurface> options);            // options puede ser null (opaco)
    public static SgTarget UrpUnlit(Action<SgSurface> options);
    public static SgTarget UrpDecal();                                    // = UrpDecal(true, true, true, false)
    public static SgTarget UrpDecal(bool affectsBaseColor, bool affectsNormal, bool affectsMaos, bool affectsEmission);
    public static SgTarget UrpFullscreen(SgFullscreenBlend blend);
    public string Describe();
}

public sealed class SgSurface        // por defecto: opaco, ZTest LEqual, ZWrite Auto, una cara, proyecta y recibe sombras
{
    public SgSurface Opaque();
    public SgSurface Transparent(SgBlend blend);
    public SgSurface AlphaClip(bool on);
    public SgSurface TwoSided(bool on);
    public SgSurface ZTest(SgZTest test);
    public SgSurface ZWrite(SgZWrite write);
    public SgSurface CastShadows(bool on);
    public SgSurface ReceiveShadows(bool on);
    public SgSurface SupportVfxGraph(bool on);   // m_SupportVFX: el grafo se puede usar como salida de VFX Graph
}

public enum SgBlend           { Alpha, Premultiply, Additive, Multiply }
public enum SgFullscreenBlend { None, Alpha, Premultiply, Additive, Multiply }
public enum SgZTest           { /* = UnityEngine.Rendering.CompareFunction: Less, Greater, LEqual, GEqual, Equal, NotEqual, Always... */ }
public enum SgZWrite          { Auto, On, Off }
public enum SgType            { Float, Vector2, Vector3, Vector4, Color, Texture2D, Boolean }

public sealed class SgGraph
{
    public SgStage Vertex   { get; }    // Position, Normal, Tangent
    public SgStage Fragment { get; }    // BaseColor, NormalTS, Metallic, Smoothness, Emission, Occlusion, Alpha, AlphaClipThreshold (+ NormalAlpha, MAOSAlpha en Decal)
    public string  Path     { get; }

    // Propiedades del blackboard (expuestas: referencia "_PascalCase")
    public SgProperty Float(string displayName, string reference, float value);
    public SgProperty Range(string displayName, string reference, float value, float min, float max);
    public SgProperty Color(string displayName, string reference, Color value, bool hdr);
    public SgProperty Vector(string displayName, string reference, Vector4 value);
    public SgProperty Texture(string displayName, string reference, Texture2D value);
    public SgProperty Boolean(string displayName, string reference, bool value);
    public SgProperty Global(string reference, SgType type);                       // NO expuesta: "_VFX_PascalCase", se fija con Shader.SetGlobal*
    public SgProperty Global(string displayName, string reference, SgType type);

    public IDisposable Category(string name);           // categoría del blackboard (using)
    public IDisposable Group(string numberedTitle);     // "1 · Máscara": todo nodo creado dentro pertenece al grupo (using, sin anidar)
    public void        Sticky(string title, string body);   // nota sobre el grupo actual (body >= 80 caracteres)

    public SgNode Node(string nodeType);                                         // clase del nodo: "MultiplyNode" (o "Multiply")
    public SgPort SubGraph(string assetPath, params (string input, SgPort value)[] inputs);      // primera salida
    public SgNode SubGraphNode(string assetPath, params (string input, SgPort value)[] inputs);  // para salidas por nombre
    public SgPort Constant(float value);
    public SgPort Constant(Vector4 value);
    public void   Connect(SgPort from, SgNode to, string inputName);

    public void Output(string name, SgPort value);                // sólo subgraphs; tipo deducido
    public void Output(string name, SgPort value, SgType type);   // sólo subgraphs; tipo explícito

    public SgReport Save();
}

public sealed class SgNode
{
    public string   TypeName    { get; }
    public string   DisplayName { get; }
    public string[] InputNames  { get; }
    public string[] OutputNames { get; }
    public SgPort Out();                                  // primera salida
    public SgPort Out(string outputName);
    public SgNode In(string inputName, SgPort value);
    public SgNode In(string inputName, float value);      // constante escrita en el slot (no crea nodo)
    public SgNode In(string inputName, Vector4 value);
    public SgNode Set(string field, object value);        // propiedad/campo del nodo; acepta "conversion.from"; enums por texto
}

public sealed class SgPort     { public SgNode Node { get; } public bool IsConstant { get; } }
public sealed class SgProperty { public SgPort Port { get; } public string DisplayName { get; } public string Reference { get; } public bool Exposed { get; } }
public sealed class SgStage    { public SgStage Set(string blockName, SgPort value); /* + atajos Position, Normal, Tangent, BaseColor, NormalTS,
                                  Metallic, Smoothness, Emission, Occlusion, Alpha, AlphaClipThreshold */ }

public static class SgNaming   // devuelven null si está bien, o el motivo
{
    public static string CheckDisplayName(string name);
    public static string CheckExposedReference(string reference);
    public static string CheckGlobalReference(string reference);
    public static string CheckOutputName(string name);
    public static string CheckGroupTitle(string title);
    public static string DisplayFromReference(string reference);   // "_VelocidadViento" -> "Velocidad Viento"
}

[Serializable] public sealed class SgReport
{
    public string AssetPath, Target; public bool IsSubGraph, SupportsVfx, VertexPositionConnected;
    public int Nodes, Groups, StickyNotes, SubGraphs, Errors, Warnings;
    public string[] NodeTypes, NodeNames, PropertyNames, PropertyReferences, GlobalReferences, Outputs, SubGraphPaths, GroupTitles,
                    NonCursadaNodes, NonCursadaNodesWithoutNote, NamingViolations, ErrorMessages, WarningMessages;
    public string ToJson(bool pretty = true);
}
```

Notas de comportamiento:

- `SgProperty.Port`: **cada lectura** crea un nodo de propiedad nuevo, dentro del grupo abierto en ese momento (así cada
  grupo tiene sus propias propiedades y no hay cables cruzando bandas).
- `Fragment.Normal(...)` conecta el bloque `NormalTS`; `Vertex.Normal(...)` el bloque de vértice `Normal`.
- Conectar un bloque que el target no tiene activo **lanza en el momento** con la lista de bloques activos
  (ej. `Alpha` en un opaco: hace falta `Transparent(...)` o `AlphaClip(true)`).
- `Sg.NewGraph`/`NewSubGraph` no escriben nada. Sólo `Save()` escribe.

## 2. Qué hace `Save()`

1. **Valida** y, si algo falla, lanza `InvalidOperationException` con **todos** los motivos y **no escribe**:
   - nodo fuera de un grupo (bloques y la salida del subgraph no cuentan);
   - nombre visible de propiedad: 3–32 caracteres, cada palabra con mayúscula, no un nombre por defecto
     (`Float`, `Vector1..4`, `Color`, `Texture2D`, `Texture`, `Boolean`, `Property`, `Out`, `Value`, `In`, ni sufijo `(n)`);
   - referencia expuesta `^_[A-Z][A-Za-z0-9]*$` y sin prefijo `_VFX_`; global `^_VFX_[A-Z][A-Za-z0-9]*$`;
   - título de grupo `^\d+ · .+` (número, espacio, punto medio, espacio, texto);
   - salidas de subgraph en PascalCase (3–32), sin `Out_`; subgraph sin salidas.
2. **Acomoda** (sección 4).
3. **Escribe** con `FileUtilities.WriteShaderGraphToDisk` (mismo path = mismo `.meta` = mismo GUID; crea carpetas con
   `AssetDatabase.CreateFolder`), **reimporta** sincrónico y
4. **devuelve** el `SgReport`: `Errors` = mensajes de error de `ShaderUtil.GetShaderMessages` + errores de validación del
   grafo + shader de error; `NonCursadaNodesWithoutNote` = nodos fuera de la lista de cursada (Anexo B §12, o
   `Seeds/Shared/nodos_cursada.json` si existe) que están en un grupo **sin** sticky de al menos 80 caracteres.

## 3. Ejemplos completos

El código que se ejecutó y validó en Unity está en `Editor/GraphAuthoring/Samples/DslSamples.cs` (muestras),
`Editor/GraphBuilders/Shared/SharedSubGraphs.cs` y `SharedParticleGraphs.cs`; los ejemplos de abajo son versiones resumidas.

### 3.1 Lit opaco con desplazamiento de vértices (muestra `DSL_LitOndulado`)

```csharp
var g = Sg.NewGraph("Assets/E_VFX/Final/Shaders/_Muestras/DSL_LitOndulado.shadergraph", SgTarget.UrpLit(null));
SgProperty amp, freq, tint;
using (g.Category("Onda"))
{
    amp  = g.Range("Amplitud", "_Amplitud", 0.08f, 0f, 0.3f);
    freq = g.Float("Frecuencia", "_Frecuencia", 6f);
}
using (g.Category("Color")) tint = g.Color("Color Base", "_ColorBase", new Color(0.2f, 0.5f, 1f), false);

using (g.Group("1 · Onda en Y"))
{
    g.Sticky("Desplazamiento", "Seno de (posición Y por frecuencia + tiempo) por la amplitud, sumado a lo largo de la normal: la superficie ondula sin texturas.");
    var pos   = g.Node("PositionNode").Set("Space", "Object");
    var split = g.Node("SplitNode").In("In", pos.Out());
    var phase = g.Node("AddNode").In("A", g.Node("MultiplyNode").In("A", split.Out("G")).In("B", freq.Port).Out())
                                 .In("B", g.Node("TimeNode").Out("Time"));
    var wave  = g.Node("MultiplyNode").In("A", g.Node("SineNode").In("In", phase.Out()).Out()).In("B", amp.Port);
    var disp  = g.Node("MultiplyNode").In("A", g.Node("NormalVectorNode").Set("Space", "Object").Out()).In("B", wave.Out());
    g.Vertex.Position(g.Node("AddNode").In("A", pos.Out()).In("B", disp.Out()).Out());
}
using (g.Group("2 · Superficie"))
{
    g.Sticky("Color", "El color base sale de la propiedad Color Base; metálico 0 y suavidad 0,5 fijos para que la onda se lea con la luz.");
    g.Fragment.BaseColor(tint.Port).Metallic(g.Constant(0f)).Smoothness(g.Constant(0.5f));
}
SgReport r = g.Save();   // r.Errors == 0, r.VertexPositionConnected == true
```

### 3.2 Subgraph propio y su uso

```csharp
var s = Sg.NewSubGraph("Assets/E_VFX/Final/Shaders/_Muestras/SGM_Ondas.shadersubgraph");
var f = s.Float("Frecuencia", "_Frecuencia", 4f);
var v = s.Float("Velocidad", "_Velocidad", 1f);
using (s.Group("1 · Ondas"))
{
    s.Sticky("Bandas", "Seno de UV.x por la frecuencia más el tiempo por la velocidad, llevado a 0..1; Inversa es 1 menos la onda (dos salidas).");
    // ... nodos ...
    s.Output("Onda", onda);       // PascalCase
    s.Output("Inversa", inversa);
}
s.Save();

// En otro grafo: las entradas se nombran por el NOMBRE VISIBLE de la propiedad del subgraph
var onda = g.SubGraph(".../SGM_Ondas.shadersubgraph", ("Frecuencia", g.Constant(8f)), ("Velocidad", g.Constant(2f)));
var n    = g.SubGraphNode(".../SGM_Ondas.shadersubgraph");   // n.Out("Inversa")
```

### 3.3 Transparente, ZTest, Fullscreen, Decal, VFX

```csharp
SgTarget.UrpUnlit(s => s.Transparent(SgBlend.Additive).CastShadows(false));                    // aditivo
SgTarget.UrpUnlit(s => s.Transparent(SgBlend.Alpha).ZTest(SgZTest.Greater).ZWrite(SgZWrite.Off)); // rayos X
SgTarget.UrpLit(s => s.AlphaClip(true).TwoSided(true));                                          // recorte a dos caras
SgTarget.UrpUnlit(s => s.Transparent(SgBlend.Additive).SupportVfxGraph(true));                  // salida de VFX Graph
SgTarget.UrpFullscreen(SgFullscreenBlend.Alpha);   // leer la imagen: g.Node("UniversalSampleBufferNode").Set("bufferType", "BlitSource")
SgTarget.UrpDecal();                               // bloques: BaseColor, Alpha, NormalTS, NormalAlpha, Metallic, Occlusion, Smoothness, MAOSAlpha
var niebla = g.Global("_VFX_ColorNiebla", SgType.Color);   // no expuesta, la fija el código
```

## 4. Reglas de acomodo (automáticas en `Save`)

- **Columnas de 320 px** por profundidad de dependencia: un nodo va una columna a la derecha de su entrada más profunda;
  las fuentes (propiedades, constantes, UV, Time...) se corren a la columna anterior a su primer consumidor.
- **Grupos = bandas horizontales**, de arriba hacia abajo en el orden en que se declararon. Dentro de la banda, los nodos de
  una misma columna se apilan (alto estimado 64 + 24 por fila de puerto + 30).
- **Sticky arriba de su grupo**, ancho mínimo 560 px; los previews se guardan colapsados.
- Contextos Vertex/Fragment a la derecha de la última columna.

## 5. Nodos comunes (clase, puertos, `Set`)

Nombre a pasar a `Node(...)`: la clase (`"MultiplyNode"`) o sin sufijo (`"Multiply"`). Puertos por **nombre visible**.
`*` = no está en la lista de cursada: el grupo necesita sticky >= 80 caracteres. Catálogo completo (203 clases con todos
sus puertos y campos): `D:\Temp\vfx\out\reports\dsl_nodes.json` (lo genera `DslSamples.Run`).

| Clase | Nombre | Entradas | Salidas | `Set` útiles |
|---|---|---|---|---|
| `AddNode` / `SubtractNode` / `MultiplyNode` / `DivideNode` / `PowerNode` | Add… | A, B | Out | |
| `OneMinusNode` / `SaturateNode` / `NormalizeNode` | | In | Out | |
| `SineNode`* / `CosineNode`* / `AbsoluteNode`* / `FractionNode`* / `LengthNode`* / `NegateNode`* | | In | Out | |
| `MaximumNode`* / `MinimumNode`* / `DistanceNode`* / `Arctangent2Node`* | | A, B | Out | |
| `DotProductNode` | Dot Product | A, B | Out | |
| `ClampNode` | Clamp | In, Min, Max | Out | |
| `RemapNode` | Remap | In, In Min Max, Out Min Max | Out | |
| `LerpNode` | Lerp | A, B, T | Out | |
| `StepNode` | Step | Edge, In | Out | |
| `SmoothstepNode` | Smoothstep | Edge1, Edge2, In | Out | |
| `ExponentialNode`* | Exponential | In | Out | `exponentialBase` BaseE/Base2 |
| `CombineNode` | Combine | R, G, B, A | RGBA, RGB, RG | |
| `SplitNode` | Split | In | R, G, B, A | |
| `TimeNode` | Time | | Time, Sine Time, Cosine Time, Delta Time, Smooth Delta | |
| `UVNode` | UV | | Out | `uvChannel` UV0..UV3 |
| `PositionNode` | Position | | Out | `Space` Object/View/World/Tangent/AbsoluteWorld |
| `NormalVectorNode` | Normal Vector | | Out | `Space` |
| `ViewDirectionNode`* | View Direction | | Out | `Space` |
| `ScreenPositionNode` | Screen Position | | Out | `screenSpaceType` Default/Raw/Center/Tiled/Pixel |
| `SceneDepthNode` | Scene Depth | UV | Out | `depthSamplingMode` Linear01/Raw/Eye |
| `SceneColorNode` | Scene Color | UV | Out | |
| `UniversalSampleBufferNode` | URP Sample Buffer | UV | Output | `bufferType` NormalWorldSpace/MotionVectors/BlitSource |
| `TilingAndOffsetNode` | Tiling And Offset | UV, Tiling, Offset | Out | |
| `PolarCoordinatesNode` | Polar Coordinates | UV, Center, Radial Scale, Length Scale | Out | |
| `GradientNoiseNode` / `NoiseNode` (Simple Noise) | | UV, Scale | Out | `hashType` |
| `VoronoiNode`* | Voronoi | UV, AngleOffset, CellDensity | Out, Cells | |
| `FresnelNode`* | Fresnel Effect | Normal, View Dir, Power | Out | |
| `SampleTexture2DNode` | Sample Texture 2D | Texture, UV, Sampler | RGBA, R, G, B, A | `textureType` Default/Normal |
| `Texture2DPropertiesNode`* | Texture Size | Texture | Width, Height, Texel Width, Texel Height | |
| `NormalFromHeightNode` | Normal From Height | In, Strength | Out | `outputSpace` Tangent/World |
| `NormalBlendNode` | Normal Blend | A, B | Out | `blendMode` Default/Reoriented |
| `TransformNode`* | Transform | In | Out | `conversion.from`, `conversion.to`, `conversionType` |
| `RotateAboutAxisNode`* | Rotate About Axis | In, Axis, Rotation | Out | `unit` Radians/Degrees |
| `CameraNode`* | Camera | | Position, Direction, Orthographic, Near Plane, Far Plane, Z Buffer Sign, Width, Height | |
| `ObjectNode`* | Object | | Position, Scale, World Bounds Min, World Bounds Max, Bounds Size | |
| `VertexColorNode`* | Vertex Color | | Out | |
| `ComparisonNode`* | Comparison | A, B | Out | `comparisonType` Equal/…/GreaterOrEqual |
| `BranchNode`* | Branch | Predicate, True, False | Out | |
| `DitherNode` | Dither | In, Screen Position | Out | |
| `IsFrontFaceNode` | Is Front Face | | Out | |
| `BlendNode` | Blend | Base, Blend, Opacity | Out | `blendMode` |

Constantes: `In("B", 0.5f)` / `In("Offset", new Vector4(...))` escriben el valor en el slot (no crean nodos);
`g.Constant(...)` devuelve un puerto constante que se puede pasar a varios lugares (también se escribe en el slot de destino).

## 6. Errores típicos

| Mensaje | Causa / arreglo |
|---|---|
| `Save(...) rechazado: Nodo fuera de grupo: Multiply` | Crear los nodos dentro de `using (g.Group("N · ..."))`. |
| `... nombre por defecto` / `cada palabra con mayúscula` | Nombre visible tipo "Float" o "velocidad": usar "Velocidad Viento". |
| `El bloque Fragment.Alpha no está activo en UrpUnlit(Opaco...)` | Falta `Transparent(...)` o `AlphaClip(true)` en el target. |
| `Sticky(...) fuera de un grupo` | La nota va dentro del `using` del grupo. |
| `Los grupos no se anidan` | Cerrar un grupo antes de abrir otro. |
| `No existe el nodo "X"` / `no tiene la entrada "Y". Entradas: ...` | Revisar la tabla de arriba o `dsl_nodes.json`. |
| Subgraph: entrada no encontrada | Las entradas se nombran por el nombre VISIBLE de la propiedad del subgraph ("Coordenadas UV"). |
| `Output` con nombre "Color", "Out" | Nombres por defecto rechazados: "ColorCalor". |
| `NonCursadaNodesWithoutNote` no vacío | Agregar `Sticky` >= 80 caracteres al grupo que usa Voronoi, Fresnel, Sine... |
| Material magenta en una captura | El shader está bien (Errors 0); `EditorSceneManager.NewScene` descarga materiales sin referencia: usar `HideFlags.HideAndDontSave`. |

## 7. Subgraphs compartidos `SGS_*` (contrato)

Los genera `DaVinci.VFXFinal.Editor.Shared.SharedSubGraphs.BuildAll(ILog)` en `Shaders/SubGraphs/`
(`SharedSubGraphs.PathOf(nombre)` da la ruta; constantes `SharedSubGraphs.Panner`, etc.). Entradas por nombre visible
(referencia entre paréntesis), con su valor por defecto; `Vector4` acepta UV en `.xy`. Las salidas se piden por nombre con
`SubGraphNode(...).Out("Nombre")`; `SubGraph(...)` devuelve la primera.

| Subgraph | Entradas | Salidas | Qué hace |
|---|---|---|---|
| `SGS_Panner` | Coordenadas UV (`_CoordenadasUV`) V4 0; Velocidad V4 (0.1,0); Escala V4 (1,1) | **UvDesplazado** (V2) | Tiling And Offset(UV, Escala, Time x Velocidad). |
| `SGS_RuidoFBM` | Coordenadas UV V4 0; Escala F 8; Persistencia Range 0.5 [0,1] | **Ruido** (F 0..1) | 3 octavas de Gradient Noise (x1, x2, x4) normalizadas. |
| `SGS_UVMundoXZ` | Escala F 1; Desplazamiento V4 0 | **UvMundo** (V2) | posición mundo .xz x Escala + Desplazamiento. |
| `SGS_GrietasVoronoi` | Coordenadas UV V4 0; Densidad F 6; Ancho F 0.02; Desorden F 2 | **Grietas** (F, líneas), Celdas (F), Distancia (F) | Bordes de celdas Voronoi (3 evaluaciones desplazadas por Ancho). |
| `SGS_RampaCalor` | Calor Range 0.5 [0,1]; Intensidad F 4 | **ColorCalor** (V3 HDR) | negro → rojo → naranja → blanco cálido, x Calor x Intensidad. |
| `SGS_BordeIncandescente` | Mascara F 0 (con signo); Ancho F 0.08 | **Borde** (F), Recorte (F) | Borde = (1 - smoothstep(0, Ancho, M)) x step(0, M); Recorte = step(0, M). |
| `SGS_Parpadeo` | Velocidad F 6; Semilla F 0; Intensidad Range 0.5 [0,1] | **Parpadeo** (F en [1-I, 1]) | Seno + Simple Noise en el tiempo. |
| `SGS_VientoDesplazamiento` | Posicion V4 0; Direccion V4 (1,0,0); Frecuencia F 0.6; Velocidad F 1.5; Fuerza F 0.2; Rafaga F 0; Flexibilidad F 1 | **Desplazamiento** (V3) | Dir x (sin f x 0.5 + sin(2.3f + 1.7) x 0.25 + Rafaga) x Fuerza x Flex², f = dot(pos.xz, dir.xz) x Frec + Time x Vel. Para Vertex.Position. |
| `SGS_ProfundidadSuave` | Distancia F 0.5 | **Fundido** (F) | saturate((Scene Depth Eye - Screen Position Raw.w) / Distancia): partículas suaves contra la geometría. Transparentes. |
| `SGS_MascaraRadial` | Coordenadas UV V4 0; Radio F 0.7; Suavidad F 0.15; Irregularidad F 0.15; Frecuencia F 8; Desfase F 0 | **Mascara** (F), Radial (F), Angulo (F) | Disco de borde irregular en coordenadas polares centradas en 0.5. |
| `SGS_Dilatar8` | Textura (`_Textura`) Texture2D; Coordenadas UV V4 0; Radio F 1 (px) | **Centro** (V4), Dilatado (V4) | Máximo de 8 muestras (cruz + diagonales x 0.707) usando el tamaño de texel. Sólo fragmento. |
| `SGS_PosicionMundoDesdeProfundidad` | Profundidad Ojo (`_ProfundidadOjo`) F 1 | **PosicionMundo** (V3), DireccionVista (V3) | Reconstruye la posición mundo desde profundidad de ojo (cámara + dirección normalizada). |
| `SGS_Vineta` | Centro V4 (0.5,0.5); Radio F 0.55; Suavidad F 0.45; Aspecto F 1.7778; Intensidad Range 1 [0,1] | **Vineta** (F) | smoothstep(R, R + S, length((uvPantalla - C) x (aspecto, 1))) x I. Fullscreen. |

Referencias de las entradas: `_` + nombre sin espacios (`Coordenadas UV` → `_CoordenadasUV`).

Shader Graphs de partículas compartidos (`SharedParticleGraphs.BuildAll(ILog)`, Unlit transparentes con Support VFX Graph):
`Shaders/VFX_Fuego` (aditivo), `VFX_Humo` (alfa), `VFX_Chispa` (aditivo); propiedades que alimenta la salida del VFX:
`_EdadNormalizada` (Range 0..1) y `_ColorParticula` (Color HDR, su alfa multiplica).

## 8. Cómo se validó (Unity 2022.3.5f1, batch, `unity_run.ps1`)

- `DslSamples.Run` (`-executeMethod DaVinci.VFXFinal.GraphAuthoring.Samples.DslSamples.Run`): 7 muestras en
  `Shaders/_Muestras/`, 0 errores de shader, reporte `out/reports/dsl_samples.json`, fotos en `evidencia/dsl/`.
- `SharedBatch.BuildSubGraphs` / `BuildParticleGraphs`: 13 `SGS_*` y 3 `VFX_*` con 0 errores; muestra
  `DSL_UsaCompartidos` con 5 SGS.
- Tests EditMode `Tests/EditMode/GraphAuthoring/SgDslTests.cs` (filtro `GraphAuthoring`).
- Decal: compila (0 errores) pero no tiene foto: necesita el Decal Renderer Feature (WP-17). Fullscreen: la foto se hace
  con un blit manual, el mapeo de UV de esa foto no es el de un Full Screen Pass real.
