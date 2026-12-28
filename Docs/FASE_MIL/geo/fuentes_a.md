# Fuentes A: geometría procedural (Geo)

Clones `--depth 1` en `/tmp/claude-0/s/209134053932/scratchpad/repos_a/`. No se ejecutó ni instaló nada. No se copió código: solo ideas. Lectura parcial (fragmentos y firmas), no auditoría completa; "firmas" = solo nombres de métodos o archivos.

## Aprovechables

| Repo (github.com/…) @ commit | Licencia | Leído | Técnica |
|---|---|---|---|
| Syomus/ProceduralToolkit @7817fc51e4 (ficha 44) | MIT | `ProceduralRoofs.cs`, `OffsetPolygon`, firmas de `MeshDraft*`, `StraightSkeletonGenerator` | Techos: polígono con alero (offset por bisectriz); altura de cada vértice = distancia a su alero x tan(pendiente), sobre las caras del straight skeleton; hastial con 3 triángulos; bandas entre anillos para borde y alero. Vale para cualquier planta, no solo rectángulos |
| methusalah/SplineMesh @57dcbc6815 | MIT | `MeshBender.cs`, `ExtrusionSegment.cs` | Barrido: perfil 2D con normal y U propios (una arista dura = vértice duplicado), V = distancia recorrida x escala, muestreo a paso fijo. Deformar un módulo por la curva: Once / Repeat (floor(largo/módulo)) / Stretch; cache de muestras por distancia |
| federicocasares/unity-plumber @9df3a7a40c | MIT | `PipeMeshGenerator.cs` (parcial) | Tubería por polilínea: quitar puntos colineales, acortar cada tramo en el radio de codo, codo como arco con centro en el cruce de las paralelas, tapas. Evitar su reasignación por vértice más cercano (puede retorcer): usar marcos transportados |
| mattatz/unity-procedural-tree @05374e1d9f | MIT | `ProceduralTree.cs` | Árbol recursivo: rama Catmull-Rom con curvatura aleatoria, marcos de Frenet, radio atenuado por generación hasta 0 en la punta, hijas entre 50 % y 100 % del largo (la última continúa el eje), ángulo creciente hacia las puntas, RNG propio con semilla. LOD: bajar `radialSegments`/`heightSegments`/generaciones |
| Warwlock/MTree @625bdc413e | MIT | firmas de `MTree.cs`, `LeafFunction.cs` (parcial) | Árbol por pasadas (tronco, raíces, crecer, dividir, ramas, hojas); hojas solo en ramas bajo un radio máximo, con filtro por peso y "override normals"; `Simplify` por ángulo y radio |
| Bhavishya222/Pinwheel-Rock-Studio @18fa47de89 | MIT (0 estrellas; herramienta de editor) | `BuildSingleLobeData`, `BuildFacetedMesh`, armado de LOD | Roca: icoesfera, recortes contra 0-18 planos de clivaje (caras planas), ruido fBm mezclado con ridged según angulosidad, estratos (seno radial + terrazas en Y), tapa plana, agujas por afinado con la altura, apoyar en y=0, cúmulos de lóbulos; AO/curvatura en color de vértice; mezcla de normal plana y suave; LOD regenerando con menos subdivisiones (0.38/0.14/0.02) |
| asadal12/CityBuilderToolkit @8c685acb47 | MIT | `FacadeGenerator.GenerateWindowBay`, `Polygon2D.OffsetPolygon`, firmas | Vano de ventana: antepecho + dintel + alféizar saliente + vidrio hundido + jambas; balcón por probabilidad; plantas L/U/T; inglete limitado a 3x el offset (evita púas) |
| Unity-Technologies/com.unity.probuilder @ff96670351 | Unity Companion License (no libre: solo ideas) | `Bevel.cs` (parcial), `Smoothing.cs`, `Arch.cs` (parcial) | Bisel: limitar el ancho por la arista más corta, deslizar aristas, puentear, rellenar la esquina. Suavizado: agrupar caras vecinas si las normales en la arista compartida quedan bajo el umbral de ángulo. Arco: dos semielipses (exterior e interior) extruidas, con grados variables |
| yoeven/Low_Poly_Procedural_Trees_and_Vegetations_Project @490db5742b | MIT (incluye parte de ProceduralToolkit) | `TreeData.cs`, `RockGenerator.cs` (parcial) | Follaje low-poly: primitiva (icosaedro, dodecaedro, prisma) con ruido 3D, probabilidad y escala aleatorias; roca = primitiva desplazada con simplex de 3 octavas. Sus colores aleatorios libres no sirven (usar paleta) |

## Referencia de consulta (poco aporte directo)

| Repo @ commit | Licencia | Leído | Nota |
|---|---|---|---|
| gradientspace/geometry3Sharp @ece3364931 | BSL-1.0 | firmas | Cilindro generalizado, revolución curva x curva, rect redondeado, marching cubes, `Reducer`/`Remesher`. Sobredimensionado para props |
| eliemichel/BMeshUnity @448252f7c3 | MIT | firmas | Malla con caras n-gonales, `Subdivide`, `SquarifyQuads` |
| Whinarn/UnityMeshSimplifier @53fdb31226 | MIT | opciones y firmas | Decimado cuadrático. §6 pide LOD bajando `lados`: no usar |
| Nice-Wolf-Studio/unity-claude-skills @a149d3e995 | MIT | inicio de `unity-procedural-gen/SKILL.md` | Semilla reproducible y presupuestos; nada de mallas de props |
| Besty0728/Unity-Skills @d4e718d0b7 | MIT | inicio de `probuilder/reference/modeling.md` | Escala humana (puerta 2,2 m, pasillo 1,5 m) y descomposición de muebles; el resto es control remoto del editor |
| AK-Saigyouji/Procedural-Cave-Generator @da21e0adbf | MIT | firmas | Cueva por marching squares + contorno + muros; Unity antiguo (2018) |
| LazySquirrelLabs/sphere_generator @4759bbb7cd | MIT | firmas | Cubo-esfera, icoesfera y UV-esfera |

## Descartados

- radiatoryang/hedera @cf723ccb3d (hiedra): GPL-2.0. Se clonó, se vio la licencia y no se leyó el código.
- Sin clonar, por metadatos de GitHub: GPL-3.0 (paternostrox/AdaptableTrees, manaporkun/Automatic-LOD-Generator); sin licencia declarada (nickhall/Unity-Procedural, LukasKuppers/unity-spline-extrusion, rossborchers/ProceduralTrees, VladimirKobranov/configurator-unity-building).
- No se encontró ninguna skill de agente específica de modelado low-poly en C# (búsqueda corta, limitada además por el cupo de la API de GitHub).

## Orden sugerido para `MallasMil`

1. Barrido con marcos transportados, perfil con aristas duras y tapas (SplineMesh, plumber).
2. Offset de polígono con inglete limitado + bandas entre anillos: loft, cornisas, techos (ProceduralToolkit, CityBuilder).
3. Roca por planos de clivaje + ruido (Rock Studio).
4. Árbol recursivo con LOD por parámetros (mattatz).
5. Vano de fachada hundido como detalle secundario (CityBuilder).
