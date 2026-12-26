# SH-TR-04 · Charco de sangre (N° 8)

**Qué es.** "Charco de sangre que se expande y se seca." Cuando un soldado queda *Muerto*, bajo su cuerpo tendido
aparece un charco proyectado sobre el piso con un **decal de URP**: crece con borde irregular y lóbulos, el borde se
abulta como un líquido (menisco) y después se seca: vira al marrón, pierde brillo y deja una aureola más clara en el
borde. Sigue el relieve del piso (en la estación, un escalón de 5 cm).

## Archivos

| Capa | Archivo |
|---|---|
| Controller | `Controller/Effects/ShTr04_CharcoSangre/ShTr04_CharcoSangreController.cs` (+ struct de ajustes) |
| Vistas | `View/Effects/ShTr04_CharcoSangre/ShTr04_CharcoSangreView.cs` (de conjunto: pool) y `BloodPoolDecalView.cs` (cada charco, `IPooledView`) |
| Config | `Config/View/Effects/ShTr04_CharcoSangreViewConfig.cs` (+ `ShTr04_CharcoSangreCurves`) |
| Instalador | `Composition/Installers/Effects/ShTr04_CharcoSangreInstaller.cs` (Order 100) |
| Escenario | `Showcase/Scenarios/ShTr04_CharcoSangreScenario.cs` y `...ScenarioAsset.cs` |
| Grafo | `Editor/GraphBuilders/Effects/ShTr04_CharcoSangreGraphs.cs` |
| Assets | `Editor/AssetBuilders/Effects/ShTr04_CharcoSangreAssets.cs` |
| Tests | `Tests/EditMode/Effects/ShTr04_CharcoSangreTests.cs` (17 puros + 1 de grafo con Unity), `Tests/PlayMode/Effects/ShTr04_CharcoSangrePlayTests.cs` (11) |

Assets generados: `Shaders/SH-TR-04_CharcoSangre.shadergraph`, `Materials/SH-TR-04_Charco.mat` (plantilla),
`Data/ViewConfigs/ShTr04_CharcoSangreViewConfig.asset`, `Data/Installers/Effects/ShTr04_CharcoSangreInstaller.asset`,
`Data/Installers/Effects/ShTr04_CharcoSangre_SoldierLifecycle.asset` (copia propia: caída 1,0 s, sangrado 20 s),
`Data/Scenarios/ShTr04_CharcoSangreScenario.asset`, `Prefabs/Views/ShTr04_CharcoSangre_Decal.prefab` (DecalProjector +
BloodPoolDecalView), `Prefabs/Views/ShTr04_CharcoSangreView.prefab` (vista de conjunto, la reutiliza EC-04) y la
estación.

## Grafo `SH-TR-04_CharcoSangre`, por grupos

Target **URP Decal** que afecta color base, normal y MAOS (suavidad). La UV es la de la cara de la caja del
`DecalProjector`.

**1 · Polares.** `Polar Coordinates` (centro 0,5; 0,5): X = radio (0 en el centro, 1 en el borde del cuadrado
inscripto), Y = ángulo de −0,5 a 0,5. `giro = ángulo + 0,5`.

**2 · Borde irregular.** Ruido del ángulo **sin costura**: `Lerp(ruido(a + 1), ruido(a), giro)` vale lo mismo en
a = −0,5 y en a = 0,5. Dos octavas de Simple Noise (escalas 7 y 19, pesos 0,7 y 0,3, con Semilla en la otra
coordenada). `borde = Crecimiento · 0,92 · (1 − Irregularidad · ruido)`; `cuerpo = 1 − Smoothstep(borde − Suavidad Borde,
borde, radio)`. Lóbulos: `SGS_MascaraRadial` (radio Crecimiento · 0,8, irregularidad × 0,8, frecuencia 23, desfase =
Semilla) unido con `Maximum`. Todo × `Step(0,001; Crecimiento)`: con Crecimiento 0 no hay ni un píxel.

**3 · Menisco.** `Normal From Height` (tangente, fuerza 0,03) sobre `máscara · Altura Menisco · Lerp(1; 0,35; Secado)`:
el borde agarra luz; seco, se aplana.

**4 · Color y secado.** `Lerp(fresca, seca, Secado)`; suavidad `Lerp(0,92; 0,25; Secado)`. Aureola: con Secado, una
banda `1 − Smoothstep(0; 0,08; borde − radio)` vira a `seca × 1,8` (más clara) al 70 %.

**5 · Alfa.** `máscara × Opacidad` a Alpha, NormalAlpha y MAOSAlpha.

### Propiedades

| Categoría | Visible (referencia) | Defecto |
|---|---|---|
| Sangre | Color Sangre Fresca (`_ColorSangreFresca`), Color Sangre Seca (`_ColorSangreSeca`) | (0,28; 0,01; 0,012), (0,12; 0,045; 0,025) |
| Forma | Irregularidad (`_Irregularidad`, 0..1), Suavidad Borde (`_SuavidadBorde`, 0,001..0,2), Altura Menisco (`_AlturaMenisco`, 0..1), Opacidad (`_Opacidad`, 0..1), Semilla (`_Semilla`) | 0,35, 0,03, 0,4, 0,95, 0 |
| Dinámico (código) | **Crecimiento** (`_Crecimiento`, 0..1), **Secado** (`_Secado`, 0..1) | 0, 0 |

## Controller

`ShTr04_CharcoSangreController` (C# puro; recibe `IScheduler`, `IRandom` y, si hay, `ISpatialQuery`). En
`SoldierStateChanged`:
- **Dead** → `BloodPoolCue(id del soldado, punto, normal, radio, GrowSeconds 4, activo)`. Punto: posición + dirección
  horizontal de la caída × `BodyCenterOffset` (1 m: el centro del cuerpo tendido), bajado al piso con un rayo hacia
  abajo (saltea entidades); sin puerto espacial, a la altura de la posición. Radio = 0,6 × azar(0,8 a 1,2).
- **Gone** → después de `LingerSeconds` (6) el mismo cue **inactivo**. Si el soldado reaparece (`EntitySpawned`) se
  cancela el apagado pendiente.

## Vistas

**`ShTr04_CharcoSangreView`** (conjunto): en `OnBind` precalienta el pool de `BloodPoolDecalView` (`Pool`: 4
precalentados, tope 12, `RecycleOldest`). Por cue activo alquila un decal (o reusa el del mismo id si sigue vivo) y lo
arranca; con el cue inactivo lo funde. `OnReset` olvida los ids (cada decal se corta con su propio `ResetCue` y el
pool lo devuelve).

**`BloodPoolDecalView`** (cada charco, `CueViewBehaviour` + `IPooledView`): **la única vista autorizada a instanciar
materiales**. `DecalProjector` no acepta `MaterialPropertyBlock`, así que en `OnBind` (el pool enlaza al crear la
instancia, o sea al precalentar) copia la plantilla en un material propio y lo asigna al proyector; lo destruye en
`OnDestroy` (al cerrar el ámbito el pool destruye sus instancias). `Begin` orienta la caja hacia el piso
(`LookRotation(−normal)`), la ubica `ProjectionAbove` (8 cm) por encima y le da `2 · radio / 0,92` de lado y
`ProjectionDepth + ProjectionAbove` de profundidad; anima `_Crecimiento = 1 − (1 − t)²` (salida suave) en los segundos
del cue y después `_Secado` (smoothstep en `DrySeconds`); `FadeOut` baja `fadeFactor` en `FadeSeconds` y la deja
terminada.

| Config | Defecto | Showcase |
|---|---|---|
| Pool | 4 / 12 / RecycleOldest | igual |
| DrySeconds | 30 | 2 |
| ProjectionDepth | 0,5 | 0,5 |
| ProjectionAbove | 0,08 | 0,08 |
| FadeSeconds | 1,5 | 1,5 |

## Escenario y estación (8 s, tarima)

Un maniquí tendido de espaldas con la cabeza hacia +X (material `SH-OP-04_Cuerpo`) y, al costado del torso, un
escalón de 5 cm (`M_Placa` acostada, material de pared de SH-OP-04). Cámara en picada y cercana. Instaladores:
`VitalsModel`, la copia propia de `SoldierLifecycleModel` (caída 1,0 s; sangrado 20 s para que no se disuelva dentro del
loop) y el del efecto. 0,5: alta del soldado y daño letal hacia +X; 1,5: *Muerto* → el charco crece hasta 5,5 bajo el
torso, su borde sube al escalón; se seca de 5,5 a 7,5; 8 reinicio.

## Cómo verlo

Showcase → estación SH-TR-04. Captura en 5,5 s: charco rojo oscuro muy brillante de ~1,2 m bajo el torso, borde
irregular con lóbulos y reflejo en el menisco, que se monta sobre el escalón del costado sin salirse de su volumen.
Final (7,8 s): el mismo charco marrón mate con aureola más clara.

## Cumplimiento de la consigna

- **Checks:** V no, D sí (Crecimiento y Secado los escribe la vista; Semilla también), T sí (Polar Coordinates en el
  grupo 1), X no (ninguna operación vectorial, tampoco en SGS_MascaraRadial), subgraphs sí.
- **Aceptación (a):** `Step(0,001; Crecimiento)` → 0 píxeles con Crecimiento 0. **(b):** el borde es lineal en
  Crecimiento → área ∝ Crecimiento² (área(1)/área(0,5) = 4) y el crecimiento es monótono (test). **(c):** irregularidad
  0,35 con dos octavas + lóbulos: desvío del radio por ángulo ~9 % o más del radio medio (estimado). **(d):** el decal
  se proyecta en la caja (8 cm arriba, 50 cm abajo) y sigue el escalón. **(e):** secado: marrón y suavidad 0,25.
- **Tests de ficha:** `Pool_OwnsOneMaterialPerInstance`, `Scope_Dispose_DestroysMaterials`, `Renderer_HasDecalFeature`
  (PlayMode).

## Desvíos respecto de la ficha (decididos)

- "Piso de baldosas": la estación usa la tarima del showcase (no hay malla ni grafo de baldosas en la forja; un grafo
  extra quedaría fuera de `graphs` del seed).
- El charco se centra 1 m hacia donde cayó el cuerpo (bajo el torso), no en la posición del soldado.
