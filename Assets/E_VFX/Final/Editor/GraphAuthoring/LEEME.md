# Editor/GraphAuthoring: por qué el assembly se llama `Unity.VisualEffectGraph.EditorTests`

Esta carpeta tiene su propio asmdef, `Unity.VisualEffectGraph.EditorTests.asmdef`, con:

- `name`: `Unity.VisualEffectGraph.EditorTests`
- `rootNamespace`: `DaVinci.VFXFinal.GraphAuthoring` (todo el código de acá usa ese namespace)
- `includePlatforms`: `["Editor"]` (no entra nunca en un build)

## El motivo

El DSL que arma Shader Graphs y VFX Graphs por código necesita tipos internos de los paquetes
(`GraphData`, `AbstractMaterialNode`, `GroupData`, el modelo de VFX, etc.). Esos tipos son `internal`.
Los paquetes le abren sus internos a un assembly con ese nombre exacto, en las dos versiones que usa el proyecto:

| Paquete | Archivo | 14.0.8 (Unity 2022.3) | 17.6 (Unity 6000.6) |
|---|---|---|---|
| `com.unity.shadergraph` | `Editor/AssemblyInfo.cs` | sí | sí (línea 10) |
| `com.unity.visualeffectgraph` | `Editor/PackageInfo.cs` y `Runtime/PackageInfo.cs` | sí | sí (línea 3 de cada uno) |
| `com.unity.render-pipelines.universal` | `Editor/AssemblyInfo.cs` | no | sí (línea 8) |

El atributo es `[assembly: InternalsVisibleTo("Unity.VisualEffectGraph.EditorTests")]`. Ese nombre lo usan los tests
internos de Unity, que no vienen con el paquete, así que en este proyecto no existe otro assembly que se llame igual.
Al ponerle ese nombre al nuestro, el compilador nos deja usar los internos sin reflexión ni parches a los paquetes. Es
el assembly "amigo". URP lo abre recién en 17.6: el DSL sigue leyendo el target de URP por reflexión
(`SgInternals.CreateTarget`) para compilar igual en 2022.

## Unity 2022.3 y Unity 6: dos clases de compatibilidad

El mismo código compila con Shader Graph y VFX Graph 14.0.8 y con 17.6. Lo que cambia entre versiones está encerrado
en dos clases, con dos cuerpos separados por `#if UNITY_6000_0_OR_NEWER`; el resto del DSL no lleva `#if`:

- `ShaderGraph/SgCompat.cs`: `GraphData.AddNode` de 17.6 abre la vista previa según la preferencia del usuario, y el
  Unlit de URP 17 trae dos opciones nuevas ("Default Decal Blending" y "Default SSAO", que se piden con
  `SgSurface.DefaultDecalBlending` y `SgSurface.DefaultSsao`; en URP 14 no existen).
- `Vfx/VfxCompat.cs`: `GetOrCreateGraph` ya no existe (grafo nuevo con `CreateGraph`), `VFXCoordinateSpace` pasó a
  ser `VFXSpace`, `VFXGraph.explicitCompile` ya no existe, las formas de posición y colisión son un setting de
  `PositionShape` / `CollisionShape` (los nombres de 14.0.8 como `PositionSphere` o `CollisionPlane` se traducen solos,
  con la misma migración que hace el paquete), las salidas con Shader Graph son la salida compuesta
  `VFXComposedParticleOutput`, y en 17.6 el reporte suma los errores que el paquete registra en los modelos.

`Vfx.Describe(ruta)` escribe un texto canónico de un .vfx (sin posiciones ni ids) para comparar un efecto regenerado
con el DSL contra el mismo efecto de Fase 1 actualizado por importación. El batch `Samples/DslDescribe.Run` lo escribe
para cada ruta de la variable `DSL_DESCRIBIR` y, para los Shader Graphs, escribe el JSON de `Sg.Inspect`. El batch
`Samples/DslResave.Run` vuelve a grabar en el formato actual los grafos de `DSL_REGRABAR` (respaldo: clonar un grafo
actualizado y editarlo a mano; ver el INFORME de WP-P3).

## Lo que NO es

- **No es un assembly de tests.** No referencia NUnit, no define `UNITY_INCLUDE_TESTS` y no tiene tests. El
  nombre termina en `EditorTests` sólo por la regla de arriba.
- No es parte del build del juego: es sólo de editor.

## Reglas para quien escriba código acá

1. Namespace `DaVinci.VFXFinal.GraphAuthoring` (y subnamespaces).
2. Los tipos internos de Shader Graph o VFX Graph **no pueden aparecer en ninguna firma pública** del DSL.
   Lo público usa sólo tipos propios (`SgGraph`, `SgNode`, `VfxGraph`...) y tipos de UnityEngine (`Color`,
   `Vector4`, `Texture2D`, `Mesh`). Así el resto del proyecto (el assembly `DaVinci.VFXFinal.Editor`) usa el
   DSL sin enterarse de los internos.
3. Si se actualiza Shader Graph o VFX Graph, verificar primero que los `InternalsVisibleTo` sigan ahí, y poner en
   `SgCompat` / `VfxCompat` (no en el resto del código) lo que cambie.
4. No renombrar este asmdef ni crear otro con el mismo nombre (los asmdef son de WP-10).

Referencias del asmdef: `DaVinci.VFXFinal.Core`, `DaVinci.VFXFinal.Catalog`, `Unity.ShaderGraph.Editor`,
`Unity.VisualEffectGraph.Editor`, `Unity.VisualEffectGraph.Runtime`, `Unity.RenderPipelines.Core.Editor`,
`Unity.RenderPipelines.Universal.Editor`, `Unity.RenderPipelines.Universal.Runtime`. Son las mismas en Unity 6: la
compilación sombra con las DLL de 6000.6.2f1 no pide ninguna más.
