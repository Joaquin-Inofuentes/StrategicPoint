# EX-05 · Cráteres del bombardeo (efecto 28)

**Ficha:** "Cráteres chamuscados que humean tras cada bombardeo." · Extra · Shader Graph Lit · loop de 8 s · captura a
5,0 s.

## Qué es

Cada explosión deja un cráter en el piso: borde levantado, centro negro chamuscado con rayos de eyección, brasas que se
enfrían en las grietas y un hilo de humo. Una explosión cerca de un cráter vivo lo agranda en vez de dejar otro. Es un
efecto **autónomo y posicional**: lo reutiliza EC-01 instanciando `Prefabs/Views/Ex05_CrateresView.prefab`.

## Cómo está hecho

### Malla y prefab

`M_Crater` (forja): disco de radio 1 con el anillo levantado 12 cm en r = 0,75 y el centro hundido 3,5 cm; UV0 planar
centrada en 0,5. El prefab `Prefabs/Views/Ex05_Crateres_Crater.prefab` lleva esa malla con `Materials/EX-05_Crater.mat`
y un **hilo de humo Shuriken** (`Materials/EX-05_Humo.mat`, que reutiliza `Shaders/PS_Humo.shadergraph` de PS-03).

### Shader Graph: `Shaders/EX-05_Crater.shadergraph` (URP Lit transparente alfa)

1. **Coordenadas polares** — Polar Coordinates sobre la UV0: radio (0 centro, 1 borde) y ángulo. *(trigonometría)*
2. **Rayos de eyección** — el ángulo pasa a radianes y se toma **coseno y seno** (un círculo sin costura); Gradient
   Noise sobre ese círculo varía sólo con el ángulo → rayos radiales, cortados con Smoothstep y apagados hacia el borde.
3. **Centro chamuscado** — el centro (r < 0,35, fundido hasta 0,7) o un rayo (Maximum) es Color Chamuscado; el resto,
   Color Tierra por el Tinte Superficie.
4. **Relieve fino** — `SGS_RuidoFBM` (terrones) menos los rayos (surcos), por Altura Relieve → **Normal From Height**
   (tangente) → NormalTS. La luz rasante de la estación marca el anillo de la malla y cada terrón.
5. **Brasas que se enfrían** — máscara con signo = ruido · zona interior − (1 − Calor) → `SGS_BordeIncandescente` da la
   banda encendida junto a cada corte; · Calor → `SGS_RampaCalor` → Emission. Con Calor 0 no queda nada.
6. **Superficie y borde** — Smoothness 0,12, Metallic 0; alfa = fundido del borde (r de 0,82 a 1) · **Opacidad**.

Sin desplazamiento de vértices: el relieve grueso está en la malla (checks: vertexDisplacement No).

Propiedades (11.3): Superficie (`Color Tierra`, `Color Chamuscado`, `Intensidad Rayos`, `Altura Relieve`,
`Densidad Rayos`) y Dinámico (código) (`Calor`, `Opacidad`, `Tinte Superficie`).

## Vista

- `Ex05_CrateresView` (vista de conjunto): por cada `CraterCue` activo alquila un `CraterDecalView` del pool (precalentar
  4, tope 20 = 16 del modelo + los que se están fundiendo; recicla el más viejo) en la posición del cue; si ese id ya se
  muestra, lo agranda (fusión). Cue inactivo → el cráter se funde. `ResetCue` y Unbind → todo al pool.
- `CraterDecalView` (`IPooledView`): radio dibujado = radio del cue · **0,45** (`RadiusFactor`, DECISIONES WP-13A);
  aparece escalando en 0,15 s (EaseOut) y crece en 0,3 s al fusionarse; se sube 3,6 cm por metro de radio para que el
  centro hundido no quede bajo el piso; orientado por la normal del cue. `_Calor` de 1 a 0 en `CoolSeconds` (6 s; una
  fusión vuelve a encender); humo que se apaga en 5 s y se ilumina desde abajo (`_BrilloFuego` = Calor · 0,45);
  `_Opacidad` de 1 a 0 en 1 s al reciclar; `_TinteSuperficie` por superficie. Todo por MaterialPropertyBlock y con
  el reloj del ámbito (el humo se avanza con `Simulate`).
- Config: `Data/ViewConfigs/Ex05_CrateresViewConfig.asset`.

## Controller

`Ex05_CrateresController` (C# puro):

| Hecho | Cue |
|---|---|
| `CraterCreated` | `CraterCue` activo (posición, normal, radio con escala 1, superficie); también al fusionar (mismo id) |
| `CraterRecycled` | `CraterCue` inactivo del reciclado, con sus últimos datos |

## Escenario y estación

Tarima con suelo de tierra (`SurfaceKind.Dirt`), luz rasante (spot bajo desde la izquierda) y la cámara más alta
(0; 4,2; −5,6 → 0; 0,3; 0,2, unos 7 m) para ver el piso. Modelos: Crater y Grenade (copia de la estación: radio de
fragmentación 2).

| Tiempo | Qué pasa |
|---|---|
| 0,5 | granada de fragmentación sobre el ancla "Crater_A" → cráter de radio 2 (0,9 m dibujado) |
| 2,5 | otra a 0,6 m → el mismo cráter crece a √(2² + 0,5·2²) = 2,45 (1,1 m) y las brasas se reavivan |
| 4,5 | una tercera sobre "Crater_B" → segundo cráter |
| 8,0 | reinicio |

**Cómo verlo:** fila 6, columna 5. En la captura (5,0 s): el cráter grande a la izquierda con brasas a media
intensidad, el nuevo a la derecha recién encendido y humeando.

## Cumplimiento de la consigna

| Check | Dónde |
|---|---|
| Método de cursada (Shader Graph Lit) | `EX-05_Crater.shadergraph`, URP Lit transparente |
| Dinámico por código | `_Calor`, `_Opacidad`, `_TinteSuperficie` (cráter) y `_Densidad`, `_BrilloFuego`, `_Semilla` (humo) por MaterialPropertyBlock |
| Desplazamiento de vértices | No (declarado No): el relieve viene de la malla y de Normal From Height |
| Trigonometría | Polar Coordinates (grupo 1), Cosine y Sine (grupo 2) |
| Operaciones vectoriales | No (declarado No) |
| Subgraphs | `SGS_RuidoFBM`, `SGS_BordeIncandescente`, `SGS_RampaCalor` |
| Sticky notes / propiedades | una nota por grupo (>= 80 caracteres), nombres según 11.3 |
| Assets propios | malla de la forja; sin texturas |
