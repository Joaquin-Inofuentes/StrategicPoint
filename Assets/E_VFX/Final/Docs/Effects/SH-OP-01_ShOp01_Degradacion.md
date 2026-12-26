# SH-OP-01 · Degradación de destruibles (N° 1, titular)

> "Muros que se agrietan, se queman y pierden material."

Shader Graph **URP Lit opaco** con alpha clip y dos caras: `Shaders/SH-OP-01_Degradacion.shadergraph`. Un muro que
pierde vida se agrieta, deja ver el interior, se quema y termina con huecos; cada golpe le deja una abolladura real
(desplazamiento de vértices).

## Cómo funciona el grafo (por grupos)

| Grupo | Qué hace | Por qué |
|---|---|---|
| 1 · Campo de daño | `daño = saturate((1 - Integridad) x 0,8 + (FBM - 0,5) x 0,9 x saturate((1 - Integridad) x 4) + impacto x (0,3 + FBM x 0,5))`. `impacto` = el mayor (Maximum) de 4 caídas `Smoothstep(0, 1, saturate((w - Distance(posición objeto, xyz)) / max(w; 0,001)))`. FBM = `SGS_RuidoFBM` sobre UV0. | Un solo número 0..1 maneja todas las capas. El ruido sólo pesa si ya hay daño: intacto = idéntico al material base. Con `w = 0` (lugar vacío) la caída es 0 en todos lados. |
| 2 · Grietas | `SGS_GrietasVoronoi` (Densidad Grietas, ancho 0,01) x `Smoothstep(0,08; 0,45; daño)`. | Las grietas aparecen con el primer daño y siguen la forma irregular del campo, no una grilla pareja. |
| 3 · Capas | Revoque (Color Base) → interior (Color Interior) por `Smoothstep(0,42; 0,6; daño)`; quemado (Color Quemado) por `saturate(Quemado x 2 - FBM)`; las grietas oscurecen un 85 %. | Tres Lerp encadenados; el hollín avanza en manchas. |
| 4 · Pérdida de material | `alfa = 1 - Smoothstep(0,82; 0,95; daño) x Perdida Material`, umbral 0,5. | Donde el daño casi llega a 1 el muro desaparece (recorte). |
| 5 · Relieve | Normal From Height de `(1 - grietas) - interior x 0,4` (fuerza 0,03); suavidad de 0,28 a 0,06 en lo expuesto o quemado. | Grietas hundidas y borde del revoque roto. |
| 6 · Vértices | `Posición - Normal x Profundidad Abolladura x (suma de las 4 caídas)` en espacio objeto. | Abolladura real hacia adentro en cada golpe (la malla tiene 32 x 24 divisiones). |

Nodos fuera de cursada (con sticky note en su grupo): Distance, Maximum; Voronoi y Absolute van dentro de
`SGS_GrietasVoronoi` (con sus notas). Todos los grupos tienen nota de 80 caracteres o más.

### Propiedades

| Nombre visible | Referencia | Tipo | Valor | Categoría |
|---|---|---|---|---|
| Color Base | `_ColorBase` | Color | (0,60; 0,58; 0,54) | Superficie |
| Color Interior | `_ColorInterior` | Color | (0,46; 0,30; 0,22) | Superficie |
| Color Quemado | `_ColorQuemado` | Color | (0,07; 0,06; 0,055) | Superficie |
| Escala Ruido | `_EscalaRuido` | Range 1..20 | 6 | Superficie |
| Densidad Grietas | `_DensidadGrietas` | Range 1..30 | 12 | Superficie |
| Profundidad Abolladura | `_ProfundidadAbolladura` | Range 0..0,3 | 0,08 | Superficie |
| Perdida Material | `_PerdidaMaterial` | Range 0..1 | 1 | Superficie |
| Integridad (D) | `_Integridad` | Range 0..1 | 1 | Dinámico (código) |
| Quemado (D) | `_Quemado` | Range 0..1 | 0 | Dinámico (código) |
| Impacto 0..3 (D) | `_Impacto0`..`_Impacto3` | Vector4 | 0 | Dinámico (código): xyz en espacio objeto, w = radio |

## MVC

- **Modelos** (compartidos, no se crean): `DestructibleModel` (integridad y etapas) y `CombustionModel` (quemado). La
  estación usa una copia propia del instalador del destruible, `Data/Installers/Effects/ShOp01_Degradacion_Destructible.asset`,
  con `PublishOnEveryHit = true`: cada bala publica `DestructibleStageChanged` aunque no cambie la etapa, así cada golpe
  deja su marca.
- **Controller** `ShOp01_DegradacionController`: `DestructibleRegistered` da de alta el destruible (sin cue);
  `DestructibleStageChanged` → `SurfaceDamageCue` con integridad, etapa, punto y radio según la causa (bala 0,35 m,
  explosión 1,0 m, resto 0,45 m; el fuego publica radio 0 = sin marca nueva); `BurnProgressChanged` de un destruible →
  `SurfaceDamageCue` con el quemado nuevo. Sin golpe nuevo no repite si integridad y quemado cambian menos de 0,01.
  Ajustes en `ShOp01_DegradacionControllerSettings` (los serializa `ShOp01_DegradacionInstaller`).
- **Vista** `ShOp01_DegradacionView` (`ITargetedView`): objetivos = objetos con `EntityLink` y renderers. Escucha
  `SurfaceDamageCue` (compara `Target` con el `EntityLink`) y `ResetCue`. Lleva `_Integridad` y `_Quemado` al valor
  nuevo en `SmoothSeconds` (rampa lineal desde lo que se ve), guarda las marcas en un anillo de 4 lugares (la quinta pisa
  a la primera) que se abren de 0 a su radio, y pasa el punto de mundo a espacio objeto de cada renderer. Escribe con
  `MaterialDriver` sólo mientras algo se anima. `ResetCue` limpia lo suyo: el muro vuelve a estar intacto.
- **Config** `ShOp01_DegradacionViewConfig`: `SmoothSeconds` 0,25; `MaxImpacts` 4; `ImpactRadius` 0,45 (radio mínimo de
  una marca, para que se lea a 7 m).

## Escenario y estación (8 s, tarima)

Muro `M_Muro_Panel` de 3 x 2,2 m sobre la tarima (base en z = 0,6), de frente a la cámara; ancla y entidad "Muro" en el
centro de su cara.

| t (s) | Comando | Qué se ve |
|---|---|---|
| 0,5 | `DestructibleRegistered` (Concrete, 100, 4 etapas) + `FlammableRegistered` | muro intacto |
| 1,0 / 1,8 / 2,6 | `DamageRequested` bala de 12 | tres marcas: revoque saltado, interior rojizo, abolladura, grietas finas |
| 4,0 | explosión de 45 abajo a la derecha | integridad 0,19: grietas en todo el muro, interior expuesto, primeros huecos junto al golpe |
| 5,0 | `IgniteRequested` en la esquina inferior izquierda | empieza el hollín |
| 6,0 | golpe de 40 | integridad 0: el muro se agujerea (35-40 % de huecos) y sigue quemándose |
| 8,0 | reinicio (ResetCue) | muro intacto |

E o clic: una bala más en un punto al azar (`OnInteraction`).

## Cómo verlo

Escena `Scenes/VFX_Showcase.unity`, tecla 1 (fila SH-OP), estación SH-OP-01. Captura del catálogo a los 5,5 s.

## Cumplimiento de la consigna

| Check | Dónde |
|---|---|
| Desplazamiento de vértices | grupo 6: `Vertex.Position` conectado (abolladura) |
| Dinámico por código | `_Integridad`, `_Quemado`, `_Impacto0..3` escritas por la vista con MaterialPropertyBlock |
| Método de cursada | Shader Graph URP Lit |
| Trigonometría | No (no hay Sine/Cosine/Tangent/Arctangent2/Polar Coordinates) |
| Operaciones vectoriales | Distance (grupo 1, cuatro veces) |
| Subgraphs | `SGS_RuidoFBM`, `SGS_GrietasVoronoi` |
| Sticky notes | una por grupo (80+ caracteres) |
| Propiedades prolijas | nombres de la sección 11.3 |
| Assets propios | malla de la forja `M_Muro_Panel`, sin texturas |

Tests: `Tests/EditMode/Effects/ShOp01_DegradacionTests.cs` (controller, anillo, rampa, escenario con los modelos
reales; el grafo en Unity) y `Tests/PlayMode/Effects/ShOp01_DegradacionPlayTests.cs` (los 6 casos de la vista aislada +
recorte con integridad 0 y oscurecido con quemado 1).
