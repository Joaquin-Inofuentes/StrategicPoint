# SH-EL-03 · Disolución del soldado caído (N° 11, titular de "shader a elección")

**Qué es.** "El soldado caído se disuelve con borde incandescente." Cuando el ciclo de vida del soldado entra en
*Disolviendo*, el cuerpo se deshace: un recorte con forma de ruido avanza desde un lado (por defecto desde arriba), con
un borde naranja que brilla sobre el corte, una franja gris de ceniza justo antes, y los vértices de esa franja se
desprenden y suben. Al terminar no queda cuerpo ni sombra. El material es el del maniquí completo: uniforme con
camuflaje y trama de tela procedurales, y la capa de sangre de SH-OP-04 (`SGS_CapaSangre`).

## Archivos

| Capa | Archivo |
|---|---|
| Controller | `Controller/Effects/ShEl03_Disolucion/ShEl03_DisolucionController.cs` (+ struct de ajustes) |
| Vista | `View/Effects/ShEl03_Disolucion/ShEl03_DisolucionView.cs` (`CueViewBehaviour` + `ITargetedView`) |
| Config | `Config/View/Effects/ShEl03_DisolucionViewConfig.cs` (+ `ShEl03_DisolucionCurves`) |
| Instalador | `Composition/Installers/Effects/ShEl03_DisolucionInstaller.cs` (Order 100) |
| Escenario | `Showcase/Scenarios/ShEl03_DisolucionScenario.cs` y `...ScenarioAsset.cs` |
| Grafo | `Editor/GraphBuilders/Effects/ShEl03_DisolucionGraphs.cs` |
| Assets | `Editor/AssetBuilders/Effects/ShEl03_DisolucionAssets.cs` |
| Tests | `Tests/EditMode/Effects/ShEl03_DisolucionTests.cs` (14 puros + 3 de grafo que necesitan Unity), `Tests/PlayMode/Effects/ShEl03_DisolucionPlayTests.cs` (8) |

Assets generados: `Shaders/SH-EL-03_Disolucion.shadergraph`, `Materials/SH-EL-03_Soldado.mat` (limpio; el que usa
EC-04), `Materials/SH-EL-03_SoldadoHerido.mat` (herida fija en el pecho, sólo para el torso de la estación),
`Data/ViewConfigs/ShEl03_DisolucionViewConfig.asset`, `Data/Installers/Effects/ShEl03_DisolucionInstaller.asset`,
`Data/Installers/Effects/ShEl03_Disolucion_SoldierLifecycle.asset` (copia propia del instalador del modelo),
`Data/Scenarios/ShEl03_DisolucionScenario.asset`, `Prefabs/Views/ShEl03_DisolucionView.prefab` (sin objetivos) y la
estación.

## Grafo `SH-EL-03_Disolucion`, por grupos

URP Lit, opaco con **alpha clip** (umbral 0,5), **dos caras**, proyecta sombras (el recorte también recorta la sombra).

**1 · Uniforme.** Sobre la posición en objeto, `SGS_RuidoFBM` (escala `Escala Camuflaje`) da las manchas de camuflaje
por umbrales: Step 0,52 pasa de Color Uniforme a Color Secundario y Step 0,66 a un verde oscuro (uniforme × 0,55). La
trama de tela: `max(|Fraction(x·140) − 0,5|, |Fraction(y·140) − 0,5|)` modula el color entre 88 y 100 %. **Quemado**
lleva el uniforme a casi negro (× 0,08) — lo escriben los complejos de fuego (EC-02, EC-04).

**2 · Sangre.** `SGS_CapaSangre` (ver la doc de SH-OP-04) con Posición y Normal en objeto y el uniforme como Color
Superficie. Sus dinámicas (`_PuntoImpacto`, `_Escurrido`, `_Secado`, `_Cantidad`) las escribe
`ShOp04_SangreEscurridaView` (en EC-04). En esta estación la herida es fija, del material del torso.

**3 · Máscara de disolución.**
`m = SGS_RuidoFBM(posObjeto · Escala Ruido) · 0,6 + saturate(0,5 − Dot(posMundo − Centro, Dirección) · Escala Gradiente) · 0,4`.
Umbral `= Disolucion · 1,2 − 0,1`; `resto = m − umbral` (positivo sobrevive). Con Disolucion 0 el resto es ≥ 0,1 (no
se recorta nada); con 1 es < 0 en todo el cuerpo.

**4 · Borde incandescente.** `SGS_BordeIncandescente(resto, Ancho Borde)`: `Recorte` va a Alpha y `Borde` (banda del
lado que sobrevive) × 0,85 entra como Calor a `SGS_RampaCalor` (Intensidad Borde 1,5), teñido por Color Borde, a
Emission. Valores en rango (lección L2: sin bloom en la captura, un HDR alto se recorta a blanco): el pico da
(1,0; 0,47; 0,12), naranja saturado. Apagado si Disolucion es 0.

**5 · Vértices.** `Posición += Normal · Empuje Borde · banda + arribaObjeto · Elevacion Ceniza · banda²`, con
`arribaObjeto = Transform(mundo → objeto, dirección)(0, 1, 0)`: la franja del borde se desprende y sube aunque el cuerpo
esté tendido (EC-04).

**6 · Ceniza.** Banda tres veces más ancha que el borde (`1 − Smoothstep(0, 3·Ancho, resto)`, × 0,85): el color vira a
gris (0,32; 0,31; 0,30) y la suavidad baja a 0,05. Sólo con Disolucion > 0.

### Propiedades

| Categoría | Visible (referencia) | Defecto |
|---|---|---|
| Uniforme | Color Uniforme (`_ColorUniforme`), Color Secundario (`_ColorSecundario`), Escala Camuflaje (`_EscalaCamuflaje`), Suavidad Uniforme (`_SuavidadUniforme`) | oliva, arena, 3, 0,25 |
| Disolución | Escala Ruido (`_EscalaRuido`, 1..40), Escala Gradiente (`_EscalaGradiente`), Ancho Borde (`_AnchoBorde`, 0,005..0,3), Color Borde (`_ColorBorde`, HDR), Intensidad Borde (`_IntensidadBorde`), Empuje Borde (`_EmpujeBorde`, 0..0,3), Elevacion Ceniza (`_ElevacionCeniza`, 0..1) | 12, 0,6, 0,06, (1; 0,55; 0,25), 1,5, 0,05, 0,25 |
| Sangre | Color Sangre Fresca, Color Sangre Seca, Densidad Chorros (2..40), Largo Maximo, Radio Mancha | como SH-OP-04_Cuerpo: 28, 0,55, 0,10 |
| Dinámico (código) | **Disolucion** (`_Disolucion`), **Direccion Disolucion** (`_DireccionDisolucion`, mundo), **Centro Disolucion** (`_CentroDisolucion`, mundo), **Quemado** (`_Quemado`), Punto Impacto, Escurrido, Secado, Cantidad | 0, (0,1,0), (0,1,0), 0, 0... |

## Controller

`ShEl03_DisolucionController` (C# puro). Sólo `SoldierStateChanged` con estado **Dissolving** publica
`DissolveCue(id, StateSeconds, dirección, Reverse = false)`. Dirección: `Vector3.up` por defecto (la cabeza se va
primero) o, con `UseDeathDirection`, la horizontal de la muerte normalizada (vertical pura → arriba). Si el estado llega
sin segundos usa `FallbackSeconds` (3).

## Vista

`ShEl03_DisolucionView` (`CueViewBehaviour` + `ITargetedView`; objetivos = raíces de cuerpos, serializados o agregados
con `StationBuilder.AddTargets`). Por objetivo toma su `EntityLink` y todos los renderers (un `MaterialDriver` cada uno)
y recuerda sombras y visibilidad originales. Al `DissolveCue` de su entidad anima, con `Context.Clock`,
`_Disolucion = (t / duración)^Ease` (o `1 −` eso si es inverso) y escribe `_DireccionDisolucion` y
`_CentroDisolucion` = centro de los bounds de todos los renderers del cuerpo (así el gradiente cruza el cuerpo entero
y no cada pieza por separado). Desde `DisableShadowsAt` (0,9) pone `ShadowCastingMode.Off`; en 1 apaga los renderers.
`ResetCue`/`OnUnbind` limpian sus propiedades y devuelven sombras y renderers como estaban.

| Config | Defecto |
|---|---|
| Ease | 1,4 |
| DisableShadowsAt | 0,9 |
| FallbackSeconds | 3 |
| MinWriteStep | 0,002 |

## Escenario y estación (6 s, tarima)

Tres maniquíes de la forja de pie, de frente, a 0,75 m uno de otro (el central es el de la ficha; los otros dos dan
área a la captura: un cuerpo solo a 7 m ocupaba ~1,5 % del cuadro). Cámara cerrada (2,8 m delante, a 1 m de altura
sobre la tarima). Instaladores: `VitalsModel` (decide la muerte), la copia propia de `SoldierLifecycleModel` (caída
0,8 s, sangrado 0,8 s, disolución 3,0 s) y el del efecto. Línea de tiempo: 0,3 alta de los tres; 0,5 / 0,6 / 0,7 daño
letal de bala en el pecho (izquierda, centro, derecha); el central se disuelve de 2,2 a 5,2 (los otros 0,1 s antes y
después); los tres quedan *Retirados* antes de 6.

## Cómo verlo

Showcase → estación SH-EL-03. Captura en 3,7 s: los tres cuerpos con cabeza, casco y hombros ya recortados en forma
de ruido y agujeros salpicados en el pecho (Disolucion ≈ 0,38 en el central, `(1,5/3)^1,4`), borde naranja brillante
sobre cada corte, franja gris debajo, piernas y cadera enteras, sombras recortadas en el piso. Final (5,8 s): tarima
vacía.

## Cumplimiento de la consigna

- **Checks:** V sí (`Vertex.Position` conectado, grupo 5), D sí (Disolucion, Direccion/Centro Disolucion, Quemado y la
  sangre por MPB), T no (sin trigonometría en el grafo ni en sus subgraphs), X sí (Dot Product en el grupo 3; Distance
  dentro de SGS_CapaSangre), subgraphs sí (4).
- **Aceptación (a):** Disolucion 0 no recorta nada (resto ≥ 0,1). **(b):** con 0,5 el umbral es 0,5 y la máscara (ruido
  60 % + gradiente 40 %) se reparte alrededor de 0,5: deja aproximadamente la mitad (a verificar en Unity). **(c):** en 1
  la vista apaga renderers y sombras. **(d):** banda emisiva naranja (1,0; 0,47; 0,12) de 0,06 de máscara. **(e):** el
  lado hacia donde apunta la dirección se va primero (`0,5 − Dot`), así el centroide de lo que queda se corre en sentido
  contrario (con arriba: baja).
- **Tests de ficha:** `Controller_OnlyOnDissolvingState`, `Graph_VertexPositionConnected` (EditMode, con Unity),
  `View_RestoresShadowsOnReset` (PlayMode).

## Desvíos respecto de la ficha (decididos)

- La ficha escribe `Dot(PosObjeto, Dirección) · Escala + 0,5` y una dirección en objeto. El maniquí son 12 piezas con su
  propio espacio objeto: el gradiente iría pieza por pieza. Acá va en **mundo** respecto de `Centro Disolucion` (lo pone
  la vista) y con el signo invertido (`0,5 − Dot`) para cumplir la aceptación (e).
- El ruido de la máscara sigue en objeto (el patrón queda pegado al cuerpo que cae).
- Estación con tres maniquíes en vez de uno, y cámara cerrada, para el umbral de captura (lección L4).
- Emisión en rango en vez de HDR alto (lección L2).
