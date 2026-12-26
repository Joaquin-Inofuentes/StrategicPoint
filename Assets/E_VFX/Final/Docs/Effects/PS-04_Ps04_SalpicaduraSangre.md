# PS-04 · Salpicadura de sangre (N° 19)

**Qué es.** Cada golpe sobre un soldado suelta un chorro de gotas en la dirección del golpe, un instante de bruma roja
y, cuando las gotas tocan el piso, manchas acostadas que se oscurecen y se borran. Más daño, más sangre: el disparo de
20 deja una salpicadura chica y el de 50 una grande. Todo es procedural: sin texturas.

## Cómo funciona

Grafo de partículas `VFXGraphs/PS-04_SalpicaduraSangre.vfx` (VFX Graph, tres sistemas en espacio local, eventos
`Salpicar` y `Manchar`):

| Grupo | Sistema | Qué hace |
|---|---|---|
| 1 · Gotas | Gotas (96) | Ráfaga de `CantidadGotas` desde `OrigenGotas` (esfera de 5 cm) con velocidad al azar por componente dentro de la caja `VelocidadMin..VelocidadMax`; vida 0,8–1,3 s, tamaño 2,5–5 cm estirado x2,6 a lo largo de la velocidad (Orient AlongVelocity). Gravity (`Gravedad`), Drag 0,15 y Collision Plane en `PuntoSuelo` con pérdida de vida 1: la gota muere al tocar el piso. |
| 2 · Bruma | Bruma (16) | Con el mismo evento, `CantidadBruma` quads grandes (25–45 cm) casi quietos (Drag 3). `EdadBruma` los borra en 0,35 s. |
| 3 · Manchas | Manchas (32) | Evento `Manchar`: `CantidadManchas` manchas dentro de la elipse `CentroManchas` / `EscalaManchas` (esfera de radio 1 aplastada en Y), acostadas sobre el piso con SetAttribute de los ejes (axisX, axisY, axisZ), vida `DuracionManchas`; `EdadManchas` las oscurece y las borra. |

Shader Graph `Shaders/VFX_Sangre2.shadergraph` (URP Unlit, transparente alfa, dos caras, Support VFX Graph), usado por las
tres salidas:

| Grupo | Qué hace |
|---|---|
| 1 · Gota procedural | `SGS_MascaraRadial` (subgraph compartido) sobre las UV del quad: gota de borde irregular. `Irregularidad` baja en las gotas en vuelo (redondas) y sube en manchas y bruma (charquitos). |
| 2 · Brillo falso | Normal de un domo sobre el quad (UV centradas, z = 1 − Length): Normalize y Dot Product con una luz fija, elevado a 10, da el punto húmedo sin luces ni texturas. |
| 3 · Color y oscurecido | `Color Particula` (lo fija la salida con `ColorSangre` o `ColorBruma`) se oscurece con `Edad Normalizada` (Lerp hasta 1 − `Oscurecido`), suma el brillo; el alfa se borra en el último 20 % de la edad (Smoothstep). |

Propiedades del Shader Graph: Dinámico (código) — **Edad Normalizada**, **Color Particula**. Forma — Irregularidad,
Brillo, Oscurecido. Cada salida del VFX las fija con valores propios.

Como un Shader Graph no lee la edad de cada partícula sin operadores, la edad la anima la vista por instancia del VFX:
cada salpicadura es una instancia del pool con sus propias propiedades expuestas.

## Vista, controller y modelo

- Modelos: `VitalsModel` (vida del maniquí, publica `DamageApplied`) y `BallisticsModel` (en la estación, para que E/clic
  y otros escenarios con balas también salpiquen por `BulletImpactResolved`).
- Controller `Ps04_SalpicaduraSangreController`: `DamageApplied` sobre Player, Soldier o Enemy con daño de bala,
  explosión o golpe → `BloodSplatterCue` en el punto del golpe, con la dirección del golpe normalizada (nula → +Z) y
  cantidad = max(0,1; saturate(daño / 60)). `BulletImpactResolved` en carne sin entidad → cantidad 0,5 (con entidad no
  se duplica: ese golpe ya llega como `DamageApplied`). Fuego y caída no salpican.
- Vista `Ps04_SalpicaduraSangreView`, la misma clase en dos papeles:
  - **Director** (`Prefabs/Views/Ps04_SalpicaduraSangreView.prefab`): escucha el cue, calcula el plan
    (`Ps04_SalpicaduraSangrePlan`, puro y probado sin Unity) y alquila del pool del ámbito un emisor en el suelo,
    debajo del golpe, sin rotación. El suelo es la altura del director (o un valor fijo de la config).
  - **Emisor** (`Prefabs/Views/Ps04_SalpicaduraSangre_Emisor.prefab`, instancia del pool): fija las propiedades del VFX,
    envía `Salpicar` un cuadro después de activarse, `Manchar` al cumplirse el tiempo de vuelo medio y anima
    `EdadBruma`/`EdadManchas` con el reloj del ámbito. Vuelve al pool al terminar (≈ 3 s). Si el reloj del ámbito se
    queda quieto (pausa, estación dormida), pausa el VFX.
- Plan: la caja de velocidades rodea a dirección × velocidad media (de `SpeedMin` a `SpeedMax` a lo largo, apertura
  `SpreadDegrees` a lo ancho, un poco más rápido con más daño). Las manchas van donde cae la parábola de la velocidad
  media; la elipse cubre la dispersión de las 8 esquinas de la caja.
- Config `Data/ViewConfigs/Ps04_SalpicaduraSangreViewConfig.asset`: cantidades (14–60 gotas, 8 de bruma, 4–18 manchas),
  velocidades, apertura, gravedad, tiempos, colores y pool (2 precalentados, máximo 6, recicla la más vieja).
- Prefab reutilizable: `Prefabs/Views/Ps04_SalpicaduraSangreView.prefab` (EC-04 lo usa por ruta); responde a cues en
  cualquier posición.

## Escenario (loop de 4 s, tarima)

Maniquí de pie sobre un piso claro (para que la sangre oscura se lea), registrado como soldado con 1000 de vida (no
muere). 0,5 s: bala de 20 en el pecho hacia el fondo (salpicadura chica, cantidad 0,33). 2,2 s: bala de 50 en diagonal
hacia atrás a la izquierda (salpicadura grande, 0,83). Tecla E o clic: bala de 35 en una dirección al azar. Captura del
héroe a 2,5 s: las gotas del segundo golpe en el aire y las manchas del primero en el piso.

## Cumplimiento de la consigna

| Check | Dónde |
|---|---|
| Método de cursada | VFX Graph con salida Shader Graph |
| Dinámico por código | Propiedades expuestas del VFX y eventos `Salpicar`/`Manchar` desde la vista |
| Trigonometría | No |
| Operaciones vectoriales | Length, Normalize, Dot Product (grupo 2 del Shader Graph) |
| Subgraphs | `SGS_MascaraRadial` |
| Sticky notes | Una por grupo en los dos grafos, en castellano |
| Assets propios | Sin texturas; mallas del maniquí de la forja |

Limitaciones conocidas: las manchas no siguen superficies inclinadas (se acuestan en el plano del suelo de la vista);
la cantidad de gotas por evento se fija al enviar, así que dos golpes en el mismo cuadro usan dos emisores.
