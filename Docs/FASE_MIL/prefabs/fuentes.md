# Fuentes de técnica para los ~1000 prefabs (armas, vehículos, interactuables, props militares)

Fecha de consulta: 2026-12-27. Complementa `Docs/INVESTIGACION_REPOS.md` (52 fichas); no repite esas fichas.

Método: `git clone --depth 1` (hooks desactivados) en el scratchpad de la sesión, o lectura web. No se ejecutó, instaló ni compiló nada. "Leído" indica los archivos abiertos, casi siempre fragmentos: no es una auditoría de seguridad ni de todo el repositorio. **No se copió código al proyecto**; lo que se usa son ideas, reescritas en C# propio. Si más adelante se copia código, conservar el aviso de licencia.

## Generación de mallas (librerías y ejemplos)

| Repo | Leído | Licencia (archivo) | Se usa / se descarta |
|---|---|---|---|
| [Syomus/ProceduralToolkit](https://github.com/Syomus/ProceduralToolkit) (ya en la ficha 44) | `MeshDraft.cs` (API y bandas), `Samples/Chairs/ChairGenerator.cs` | MIT | USAR idea: borrador de malla que se suma, mueve, pinta y convierte al final; bandas entre anillos (`AddFlatQuadBand`); generador = `Config` + listas de constructores intercambiables por parte (patas, respaldo, apoyabrazos) |
| [jasonsturges/three-low-poly](https://github.com/jasonsturges/three-low-poly) | Árbol de `src`, fragmentos de `BevelConvexGeometry`, `MiteredPrism`, `Loft`, `RepeatAlongPath` | ISC | USAR idea (portar a C#): bisel/chaflán de sólidos convexos (1 segmento = chaflán); viga con extremos en inglete; loft entre anillos con tapa por normal de Newell; repetición a paso fijo o anclada a vértices (orugas, remaches, barandas) |
| [dondi3go/Plasticine](https://github.com/dondi3go/Plasticine) (2018) | `RoundBoxBuilder.cs`, firmas de `PrimitiveBuilder` | MIT | Referencia: caja redondeada como pila de rectángulos redondeados (radio y lados) |
| [gradientspace/geometry3Sharp](https://github.com/gradientspace/geometry3Sharp) | Lista de generadores y operaciones, cabecera de `GenCylGenerators.cs` y `MeshBoolean.cs` | Boost 1.0 | Referencia: barrido de un perfil 2D por un camino 3D (su tapa en abanico falla con perfiles cóncavos). No sumar la librería entera: es mucho para este uso |
| [unitycoder/pb_csg](https://github.com/unitycoder/pb_csg) | `CSG.cs` (API) | MIT | DESCARTAR por ahora: booleanas sobre GameObjects; para troneras y vanos es más limpio construir el hueco con anillos |
| [dahliaT/PrimMesher](https://github.com/dahliaT/PrimMesher) (2018) | Cabecera y firmas de `PrimMesher.cs` | BSD 3 cláusulas (en la cabecera) | Referencia: extrusión con afinado y torsión |
| [highnet/UnityMesh](https://github.com/highnet/UnityMesh) | README, lista de `src` | MIT | DESCARTAR: solo cubo y quad |
| [Unity-Technologies/com.unity.probuilder](https://github.com/Unity-Technologies/com.unity.probuilder) | `LICENSE.md` (inicio) | Unity Companion License | No se usa: el kit propio (`MallaProcedural`) alcanza y no hace falta otra dependencia |
| [gcalcedo/low-poly-mesher](https://github.com/gcalcedo/low-poly-mesher) | Lista de archivos | Sin licencia | DESCARTAR |
| [p-svacha/MeshBuilderLib](https://github.com/p-svacha/MeshBuilderLib) | Lista de archivos | Sin licencia | DESCARTAR |

## Armas y vehículos

| Repo | Leído | Licencia | Se usa / se descarta |
|---|---|---|---|
| [frontiermods/gunsmith](https://github.com/frontiermods/gunsmith) (mod de juego, sin mallas) | README, guía de armado AR-15 | MIT | USAR idea: árbol de piezas con dependencias (receptor > empuñadura, culata, cañón > guardamano, boca, miras). Sirve como gramática de variantes `E` |
| [abdelfattahradwan/Random-Weapon-Generator-For-Unity](https://github.com/abdelfattahradwan/Random-Weapon-Generator-For-Unity) | `RuntimeWeaponGenerator.cs` (inicio) | MIT | DESCARTAR: genera nombres y estadísticas, no geometría |
| [mengto/skills](https://github.com/mengto/skills) (`model-procedural-3d-cars`) | `SKILL.md`, parte de `body-sections.mjs` | MIT | USAR idea: puntos duros en una tabla (largo, trocha, ejes, radio de rueda, zócalo, parabrisas, techo); carrocería por estaciones; paso de rueda recortado desde el borde inferior; la pintura es lo último que distingue dos modelos |

## Skills y agentes de modelado por código (no se instaló ninguno)

| Repo | Leído | Licencia | Se usa / se descarta |
|---|---|---|---|
| [scottstts/Threejs-Awesome-Graphics-Agent-Skills](https://github.com/scottstts/Threejs-Awesome-Graphics-Agent-Skills) | `threejs-procedural-geometry`: `SKILL.md`, buena parte de `geometry-craft-workflow.md`, inicio de `vehicle-loft-and-projector-contract.md` | MIT | La fuente más útil. USAR: contrato de medidas antes de los vértices; una sola fuente por cota de encastre; relieve mínimo para evitar z-fighting; detalle según píxeles; bisel por clase de tamaño; auditorías (degenerados, coplanares, piezas flotantes). No copiar sus 890 000 triángulos: nuestro tope es 8000 |
| [linegel/threejs-complete-set-of-skill](https://github.com/linegel/threejs-complete-set-of-skill) | `threejs-object-sculptor/SKILL.md` (primeras 90 líneas) | ISC | USAR idea: masas > partes > microdetalle; listar "anclas de identidad" (rasgos cuya pérdida cambia qué es el objeto) |
| [vinhhien112/Three.js-Object-Sculptor-Codex-Plugin](https://github.com/vinhhien112/Three.js-Object-Sculptor-Codex-Plugin) | `SKILL.md` (inicio) | MIT | Referencia: fases bloque > forma > aspecto con revisión por render. El flujo desde imagen no aplica |
| [hoainho/img2threejs](https://github.com/hoainho/img2threejs) | README (inicio), lista de carpetas | Apache-2.0 | DESCARTAR: parte de fotos y ofrece servicios externos |
| [CloudAI-X/threejs-skills](https://github.com/CloudAI-X/threejs-skills) | Índice de `threejs-geometry/SKILL.md` | MIT | DESCARTAR: uso básico de la API de three.js |
| [PlayableIntelligence/game-creator](https://github.com/PlayableIntelligence/game-creator) | Secciones de `game-3d-assets/SKILL.md` | Dudosa: sin archivo LICENSE; README dice MIT y `package.json` ISC | DESCARTAR: la geometría por código es su último recurso; pide claves de servicios |
| [spritecook/skills](https://github.com/spritecook/skills) | README (inicio) | MIT | DESCARTAR: generación por servicio pago |
| [simota/agent-skills](https://github.com/simota/agent-skills) | Lista, inicio de `forge/SKILL.md` | MIT | DESCARTAR: la skill "clay" que citaba el buscador no está en el clon |
| [jasonkneen/tiny-world-builder](https://github.com/jasonkneen/tiny-world-builder) | Solo `LICENSE` | AGPL-3.0 | DESCARTAR (copyleft) |
| [Andrew1326/dominations](https://github.com/Andrew1326/dominations) | README, inicio de `tank.py` y `parts.py` | Sin licencia | DESCARTAR: nada de ese código ni de sus medidas entra en la guía |

## Referencias de arte

| Fuente | Licencia | Uso |
|---|---|---|
| [KayKit Dungeon Remastered](https://github.com/KayKit-Game-Assets/KayKit-Dungeon-Remastered-1.0) (solo `LICENSE.txt`; no se abrieron modelos) | CC0 | Posible referencia visual de estilo "chunky"; no es militar |
| [RE-SS3D, guía de forma](https://github.com/RE-SS3D/.gitbook/blob/main/Art%20Guide/3d/modeling/shape.md) | No declarada en la página | Ideas: exagerar lo que define el objeto, agrandar lo pequeño importante, revisar de lejos |
| [80.lv, consejos de armas](https://80.lv/articles/weapon-art-tips-for-design-texturing-and-presentation) | Artículo | Uno o dos rasgos que sobresalgan; rebajes para contraste; un valor distinto por cara; las armas suelen quedar demasiado finas |
| [Sketchfab, flujo de silueta](https://sketchfab.com/blogs/community/a-silhouette-workflow-for-game-asset-modeling/) | Artículo | Perfil lateral 2D > cortes > extrusión > espejo |
| [Game Developer, low poly](https://www.gamedeveloper.com/design/how-to-make-low-poly-look-good) | Artículo | Caras planas, color plano, presupuesto según tamaño e importancia |

Huecos: no apareció un generador abierto de mallas de armas ni de vehículos militares con licencia permisiva en las búsquedas hechas; las familias hay que escribirlas propias.

## Guía de modelado para autores

Las proporciones son criterio propio de estilo para este juego (no salen de una norma ni se probaron aún en pantalla). Ajustarlas con los atlas de las 3 familias piloto.

### Método (todas las familias)
1. Primero la tabla de puntos duros (largo, alto, ancho, ejes, línea de boca, agarre); las piezas derivan de ella, sin mover nada "a ojo".
2. Orden: 3-5 masas primarias > 4-10 piezas secundarias > detalle. Reparto orientativo de triángulos 50/35/15.
3. Elegir 1-2 anclas de identidad por familia y exagerarlas 1,2-1,5x (cargador, tambor, antena, escudo).
4. Variar en `E` lo que cambia la silueta: cantidad, módulo presente/ausente, perfil, tipo de rodaje. El color no cuenta.
5. Probar la silueta negra en perfil, planta y 3/4: si dos fichas no se distinguen a 64x64, cambiar masas, no detalles.
6. Operación según la forma: sección constante = extrusión de perfil; eje = `Revolucion`; sección variable = loft de anillos; tubo/cable = barrido; hueco = anillo exterior+interior.
7. Bisel en lo que mide más de 10 cm (5-10 % del lado menor, 1 corte); sin bisel en piezas chicas.
8. Nada coplanar: pieza aplicada sobresale 3-5 mm o se hunde 2-5 mm; rendija visible de 5 mm o más; nada flota.
9. Detalle menor a 2 cm: omitirlo o engrosarlo. Hueco que deba verse desde arriba: 4 cm o más.
10. Lados de cilindro: perno 6, cañón 8, rueda 10-12, cúpula o tanque 12-16. Modelar mitad y espejar, cuidando el sentido de las caras.

### Armas (300-2500 triángulos)
- Armazón: receptor + cañón + empuñadura + cargador + culata + mira + boca; cada uno es un eje `E`.
- Engrosar respecto del real: ancho 1,3-1,6x, empuñadura y guardamonte 1,3x, diámetro de cañón 1,5x (nunca menos de 3 cm).
- Clase legible por largo y masa: pistola 0,25 m; subfusil 0,55; fusil 0,9; francotirador 1,2 (cañón 45 % del largo); ametralladora 1,1 con caja o tambor; lanzacohetes = tubo de 12-18 cm de diámetro.
- Perfil asimétrico y con espacio negativo: hueco de culata, curva del cargador, separación mira-receptor.
- Vista en primera persona: la cara superior y la izquierda llevan el relieve (riel, palanca, recámara); 3 valores (cuerpo oscuro, mueble medio, metal claro).
- Cuerpo y piezas móviles (cargador, cerrojo) en nodos separados para animar recarga; punto de boca definido.

### Vehículos (1500-8000 triángulos)
- Fijar primero eje-eje, trocha y radio de rueda; rueda 1,2-1,4x la real, voladizos cortos, paso de rueda con 4-6 cm de holgura.
- Carrocería por 5-8 estaciones (semiancho, techo, hombro, zócalo) con loft; la cabina es la misma superficie, no una caja encima.
- Frente inequívoco desde arriba: glacis o capó inclinado, faros al frente, escape y carga atrás.
- Tanque: casco 55 % del alto, torreta 45 %; torreta 50-60 % del largo del casco; cañón que sobresalga 25-40 %; orugas 20-25 % del ancho cada una, perfil de 8-10 puntos.
- Orugas: banda extruida + 4-6 ruedas + tacos a paso fijo (tacos solo en LOD0).
- Identidad por tipo: camión = caja con lona; todoterreno = jaula y rueda de auxilio; blindado 6x6 = casco en cuña; artillería = tubo largo elevado y patas.
- Color de bando en una superficie grande visible desde arriba (techo de torreta, capó).

### Interactuables y props (150-1500 triángulos)
- Que se lea la función: la parte que se usa (palanca, pantalla, tapa, manija) es 1,3-2x, de color de acento y mira al jugador, entre 0,8 y 1,4 m de alto.
- Estados distintos en silueta, no solo en color: tapa abierta/cerrada, palanca arriba/abajo, antena plegada/desplegada.
- Cajas de suministro: cuerpo + tapa + 2 zunchos + 2 asas; el contenido se anuncia con un símbolo en relieve en la tapa.
- Variar por construcción (patas, travesaños, tapa, herrajes) como constructores intercambiables, con proporciones 1:1, 2:1 o 3:1 claramente distintas.
- Base ancha y apoyada (pivote en y=0), peso visual abajo; colisión de 1-3 primitivas.
