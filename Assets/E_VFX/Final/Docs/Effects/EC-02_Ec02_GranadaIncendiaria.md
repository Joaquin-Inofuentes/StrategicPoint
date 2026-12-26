# EC-02 · Granada incendiaria (`Ec02_GranadaIncendiaria`, N° 21, titular)

> "Granada que estalla, incendia el área y quema todo."

## Qué es

Un complejo en arena. Una granada incendiaria vuela en parábola dejando una estela de humo con la punta encendida.
Estalla y deja un charco de fuego de 2,5 m de radio durante 7 s. Lo que queda adentro se prende:

- los cajones de madera se carbonizan y contagian al vecino;
- las matas arden y se consumen;
- un soldado enemigo muere quemado y se disuelve;
- al final quedan brasas.

El complejo tiene dos grafos y tres vistas propias. El resto lo compone con nueve atómicos, reutilizando sus prefabs
de vista y sus instaladores, sin depender de sus clases.

## Cómo funciona

```
Escenario -> GrenadeThrown -> GrenadeModel -> GrenadeFlightStarted ----------------> GrenadeFlightCue (activo)
                                           -> ExplosionOccurred(Incendiaria) -------> GrenadeFlightCue (inactivo) + CameraShakeCue
                                           |    -> ExplosionModel: daño + IgniteRequested (atómicos: PS-01, SH-TR-01, SH-EL-04)
                                           -> FireAreaStarted / FireAreaEnded ------> FirePoolCue (+ SoundCue de fuego)
                                                -> CombustionModel: enciende, contagia, daña (atómicos: PS-03, SH-TR-03,
                                                   SH-EL-04, SH-OP-03, SH-TR-01, SH-EL-02)
VitalsModel -> DamageApplied(Fuego, soldado) ---------------------------------------> BurnVisualCue del soldado (vista SH-OP-03)
            -> DamageApplied(jugador) ----------------------------------------------> viñeta (controller de PP-03)
            -> EntityDied -> SoldierLifecycleModel -> SoldierStateChanged ----------> DissolveCue (controller de SH-EL-03)
```

### Controller (`Ec02_GranadaIncendiariaController`, ITickable)

| Hecho | Cue |
|---|---|
| `GrenadeFlightStarted` (incendiaria) | `GrenadeFlightCue` activo, con la gravedad de los ajustes. Vale 9,81, la misma que `GrenadeSettings.Gravity`, porque el hecho no la trae. |
| `ExplosionOccurred` (incendiaria) | `GrenadeFlightCue` inactivo de la granada en vuelo más cercana al estallido + `CameraShakeCue` leve (0,35, 0,45 s). |
| `FireAreaStarted` / `FireAreaEnded` | `FirePoolCue` activo e inactivo (el inactivo lleva el radio del área) + `SoundCue(FireLoop)` al encender. |
| `DamageApplied` de fuego sobre Soldier/Enemy/Ally | `BurnVisualCue` sobre ese soldado: el quemado suma la vida normalizada perdida, el calor queda en 1, el origen está en los pies. |
| `EntityDied` por fuego | el quemado sube a 0,95 como mínimo. |
| Tick | sin fuego nuevo durante 0,6 s, el calor del soldado baja a 0 en 1,5 s. |

El sonido del estallido y el de `GrenadeBounced` ya los publica el `SoundCueController` compartido, así que no se
duplican. El soldado no es un nodo inflamable: el CombustionModel lo daña, pero no le publica progreso de quemado. Por
eso es este controller el que traduce su daño de fuego en `BurnVisualCue`. Ese cue lo dibuja la vista de SH-OP-03 sobre
el material de SH-EL-03, que tiene `Quemado`.

### Vistas propias

- **`Ec02_GranadaIncendiariaView`**: escucha `GrenadeFlightCue`, `FirePoolCue` y `ResetCue`. Tiene dos pools: granadas
  (2/4) y charcos (1/4), los dos con `DropNew`. Al reiniciar devuelve todo.
- **`GrenadeProjectileView`** (pool):
  - Recorre la misma parábola analítica que el modelo, `p(t) = O + v·t + ½·g·t²`, con el reloj del ámbito. No integra
    por cuadro, así que llega al estallido aunque varíe el ritmo de cuadros.
  - El cuerpo (`M_Granada` a escala 2,4, para que se lea a 9 m) gira a 540 °/s sobre un eje sorteado.
  - La estela es un `TrailRenderer` con el material de `EC-02_EstelaGranada`.
  - Con el cue inactivo el cuerpo se oculta y `_Intensidad` de la estela baja a 0 en 0,45 s.
- **`FirePoolQuadView`** (pool):
  - Es un cuadro `M_Quad` tendido al ras del suelo que mide el diámetro del área × 1,3. Con Radio Charco 0,77, en unidades polares donde el
    borde del cuadro vale 1, el disco mide el radio del área y el borde irregular no llega al borde del cuadro.
  - Crece en 0,3 s con salida suave, arde, y con el cue inactivo se achica en 1,0 s. Si el cue no llega, se achica a
    la duración del área + 0,5 s.
  - Escribe `_Crecimiento`, `_Intensidad` y `_Semilla`.

ViewConfig (`Ec02_GranadaIncendiariaViewConfig`): `SpinDegreesPerSecond`, `PoolGrowSeconds` 0,3,
`PoolShrinkSeconds` 1,0, pools, escala de la granada, estela (tiempo, ancho, fundido), radio y altura del charco y
semilla.

### Grafo `Shaders/EC-02_EstelaGranada.shadergraph` (URP Unlit, transparente alfa, dos caras)

Pensado para un `TrailRenderer` en modo Stretch: UV0.x va a lo largo (0 en la granada) y UV0.y a lo ancho.

| Grupo | Qué hace |
|---|---|
| 1 · Coordenadas de la estela | `UV` -> `Split`. |
| 2 · Perfil que ondula | `Sine(u·Frecuencia - Time·Velocidad + Semilla)·Amplitud·u` corre el eje de la cinta; **`Length`** del desvío da la distancia al eje; `1 - Smoothstep(0,35, 1, d)`. |
| 3 · Brasa en la punta | `1 - Smoothstep(0, Largo Brasa, u)` por un núcleo angosto. |
| 4 · Humo que se disipa | `Power(saturate(1 - u), 1,5)` × bocanadas de `Simple Noise` × alfa del color de vértice (gradiente del trail). El Saturate (ola 5) no cambia nada con u en 0..1 y saca el aviso del compilador `pow(f, e) will not work for negative f`. |
| 5 · Salida transparente | Color = `Lerp(Color Humo, Color Brasa, brasa)`; alfa = (humo · Opacidad + brasa) · **Intensidad**. |

### Grafo `Shaders/EC-02_CharcoFuego.shadergraph` (URP Unlit, transparente aditivo)

| Grupo | Qué hace |
|---|---|
| 1 · Disco irregular que crece | **SGS_MascaraRadial** con Radio = Radio Charco · **Crecimiento**, Desfase = Semilla. |
| 2 · Llamas que avanzan hacia afuera | **Polar Coordinates** -> `Tiling And Offset` (la distancia corre con -Time·Velocidad Llamas) -> `Gradient Noise`: las manchas nacen en el centro y salen hacia el borde. |
| 3 · Núcleo y parpadeo | **Distance**(UV, 0,5)·2 da un centro más caliente; **Sine**(Time·Velocidad Parpadeo + Semilla) hace latir el charco. La UV entra sólo con X e Y (Split + Combine RG): entera es un Vector4 que el cuadro completa con (u, v, 0, 1) y hasta la ola 5 la distancia nunca bajaba de 1, así que el núcleo valía 0 (L42). |
| 4 · Calor y rampa | calor = máscara · (llamas·0,75 + núcleo·0,5) · parpadeo -> **SGS_RampaCalor** (Intensidad Calor 1,3). |
| 5 · Salida aditiva | color · Intensidad; alfa = calor · Intensidad (fuera del disco no suma nada). |

Propiedades (sección 11.3):

- Estela: Color Humo, Color Brasa, Largo Brasa, Opacidad Humo, Frecuencia Ondas, Velocidad Ondas, Amplitud Ondas,
  **Intensidad**, **Semilla**.
- Charco: Radio Charco, Suavidad Borde, Irregularidad, Intensidad Calor, Escala Ruido, Velocidad Llamas, Velocidad
  Parpadeo, **Crecimiento**, **Intensidad**, **Semilla**.

En negrita, las que escribe la vista por MaterialPropertyBlock. Los colores van en rango (LECCIONES L2: el showcase no
tiene bloom y un valor HDR se recorta a blanco). Color Brasa es (1; 0,48; 0,1), e Intensidad Calor queda en 1,3 para
que la rampa no se queme a blanco.

### Composición (atómicos reutilizados por prefab + instalador)

| Atómico | Para qué | Objetivos (`AddTargets`) |
|---|---|---|
| PS-01 `Ps01_ExplosionBombardeo` | bola de fuego, polvo y destello del estallido | posicional |
| PS-03 `Ps03_FuegoChispas` | fuego, chispas y humo del área y de cada inflamable | posicional |
| SH-TR-03 `ShTr03_Llamas` | tarjetas de llama en el área y sobre lo que arde | posicional |
| SH-EL-04 `ShEl04_DistorsionCalor` | bruma de calor sobre el área y el estallido | posicional |
| SH-OP-03 `ShOp03_Carbonizacion` | carbonización de los cajones y quemado de los soldados | 5 cajones + 2 soldados |
| SH-TR-01 `ShTr01_VegetacionViento` | empujón del estallido y quemado de las matas | 3 matas + 2 arbustos |
| SH-EL-02 `ShEl02_Brasas` | brasas que brillan y se enfrían al consumirse cada cajón | 4 lechos de astillas |
| PP-03 `Pp03_VinetaDano` | viñeta naranja de quemadura en la cámara principal (foco), sólo en los bordes y las esquinas | por cámara |
| SH-EL-03 `ShEl03_Disolucion` | disolución del soldado muerto (material del maniquí, con `Quemado`) | 2 soldados |

Detalles de la composición:

- **Materiales.** Se reutilizan `SH-OP-03_Cajon.mat` y `SH-TR-01_Pasto/Arbusto.mat` si existen. El maniquí usa
  `EC-02_Soldado.mat`, con el shader de SH-EL-03. Los lechos de brasas usan `EC-02_Brasas.mat`, con el de SH-EL-02.
- **Lechos de brasas.** Cada lecho lleva la misma clave de entidad que su cajón: el `HeatGlowCue` de su `BurnedOut` los
  enciende sin pisar el `_Calor` que la vista de SH-OP-03 escribe en el cajón.
- **Atómico faltante.** Si falta el prefab o el instalador de un atómico, el builder avisa y sigue sin él.
- **Vistas base agregadas.** La estación agrega `CameraShakeView` (con `Ec02_GranadaIncendiaria_Sacudida.asset`) y
  `SoundView` (con `Ec02_GranadaIncendiaria_Sonidos.asset`).
- **Viñeta de quemadura (ola 5).** El jugador invisible del borde arde de ~2,5 a ~10 s y PP-03 pone `Quemando` en 1
  todo ese tiempo. Antes la quemadura usaba el borde ancho de PP-03 y teñía de naranja ~60-80 % del cuadro y la ficha
  (REV-B §21). Desde EC-02 no se podía acotar: el radio está en el material compartido de la feature y la quemadura es
  todo o nada en el controller de PP-03. Se corrigió en el grafo de PP-03 (grupo 5): la quemadura queda en un anillo
  exterior (desde el 0,8 del radio polar, entera en las esquinas), con el 50 % central libre.

Modelos:

- `GrenadeModel`, `ExplosionModel`, `CombustionModel` y `VitalsModel`, todos por defecto.
- `SoldierLifecycleModel`, con una copia propia (`Ec02_GranadaIncendiaria_SoldierLifecycle.asset`: caída 0,3 s,
  sangrado 0,5 s, disolución 3 s). Este complejo no anima poses, así que el soldado empieza a disolverse 0,8 s después
  de morir.

## Escenario y estación (arena 12 x 12, loop 14 s, captura 4,5 s)

Cámara de la arena: ancla en (0; 4,2; -8,2) mirando a (0; 0,7; 0,6). Está más alta y atrás que la estándar para leer
el charco en el suelo y el arco completo. La ficha se ubica sola al frente a la derecha, a 4,5 m del ancla. Por eso no
hay nada que mirar detrás de ella: el soldado B y el arbusto 2 quedan por encima en el cuadro, a más de 11 grados de la
ficha (lo verifica `Layout_FitsArena_AndSeparatesContagion`).

| Elemento | Dónde (local) |
|---|---|
| Lanzador (detrás de sacos) | (-4,8; 1,5; -0,6) |
| Objetivo | (0,3; 0; 0,8) |
| Cajones A, B (apilado), C | (1,4; 0; 2,0), arriba de A, (-1,2; 0; 1,6): dentro del área |
| Cajón D | (3,9; 0; 2,4): fuera del área, a 2,5 m de A (contagio) |
| Cajón E | (-4,8; 0; 4,2): a más de 3,5 m de todo inflamable (no se prende) |
| Matas 1-3, arbusto 1 | dentro del área |
| Arbusto 2 | (4,9; 0; 1,3): fuera, se prende por contagio del cajón D |
| Soldado A (35 de vida) | pies en (-0,6; 0; -0,3): dentro del área |
| Soldado B (100 de vida) | pies en (4,4; 0; 0,3): fuera, junto al arbusto 2 |
| Jugador (invisible, 1000) | (0,2; 1; -1,9): en el borde cercano del área |
| Parapeto de sacos y 2 barriles | fondo |

Secuencia medida con los modelos reales (test `Sequence_FlightBurstFire` y corrida de diagnóstico):

| Tiempo | Qué pasa |
|---|---|
| 0,0 | alta de 10 inflamables, 2 soldados y el jugador |
| 0,5 | lanzamiento (mecha 1,6 s; la velocidad toca el suelo justo a los 1,6 s; arco de 3,9 m de alto) |
| **2,1** | estallido sobre el objetivo: charco, 7 nodos encendidos, sacudida, soldado A -4 |
| 2,5 – 5,5 | el soldado A pierde 5 de vida cada 0,5 s (se va quemando) |
| 3,95 | el cajón D se prende por contagio |
| **4,5** | **captura**: charco ardiendo, cajones carbonizándose, matas en llamas, soldado A quemado a medias, bruma, viñeta naranja en los bordes y las esquinas |
| 5,3 – 5,95 | las matas se consumen |
| 5,5 | el soldado A muere quemado; se disuelve de 6,3 a 9,3 |
| 6,4 | el arbusto 2 se prende por contagio; el soldado B se chamusca hasta los 10 s |
| 8,55 | se consumen los cajones A, B y C: brasas |
| 9,1 | fin del área: el charco se achica en 1 s |
| 10,3 – 10,45 | se consumen el arbusto 2 y el cajón D (brasas) |
| 14 | reinicio (el soldado B terminó con 36 % de quemado y 64 % de vida; el cajón E, intacto) |

E o clic lanza otra incendiaria con arco de 45 grados (`VelocityForArc`) hacia un punto a ±0,8 m del objetivo. Tiene
mecha de 3 s, así que estalla al tocar el suelo.

## Cómo verlo

Fila 5, columna 1 del showcase (arena). Con la estación enfocada, la viñeta de PP-03 también se ve en la cámara
principal. Fuera de foco no se ve, según la política de cámaras de las arenas que componen post-procesos.

## Cumplimiento de la consigna

| Check | Declarado | Dónde |
|---|---|---|
| Método de cursada | Sí | Compuesto: dos Shader Graph URP Unlit propios + los atómicos |
| Dinámico por código | Sí | `_Intensidad`/`_Semilla` (estela) y `_Crecimiento`/`_Intensidad`/`_Semilla` (charco) por MPB |
| Trigonometría | Sí | `Sine` en los dos grafos, `Polar Coordinates` en el charco (y dentro de SGS_MascaraRadial) |
| Operaciones vectoriales | Sí | `Length` (estela), `Distance` (charco) |
| Subgraphs | Sí | `SGS_MascaraRadial`, `SGS_RampaCalor` |
| Sticky notes | Sí | una nota de más de 80 caracteres por grupo |
| Propiedades prolijas | Sí | nombres de la sección 11.3, categorías Superficie / Animación / Dinámico (código) |
| Interacción | Sí | E o clic: otra incendiaria en arco de 45 grados |
| Assets propios | Sí | grafos, maniquí armado con las 11 piezas de la forja, `M_Granada` |
| Desplazamiento de vértices | Sí (ola 5) | los grafos propios no conectan Position, pero los compuestos sí (SH-TR-03, SH-TR-01, SH-EL-03); el validador mide la unión de propios y compuestos y el seed declara lo medido (D-INT-15) |

## Tests

- **EditMode (`Ec02_GranadaIncendiariaTests`, 14).**
  - Controller: datos del cue, gravedad del modelo, retiro de la granada más cercana, sacudida leve, charco con el
    mismo área, quemado creciente sólo con fuego sobre soldados, calor que se enfría, muerte por fuego, valores por
    defecto y baja.
  - Cuentas puras de las vistas:
    - **`View_ParabolaMatchesModel`**: la granada visual llega al estallido con menos de 0,15 m de error.
    - Fundido de la estela.
    - Fases del charco.
    - **`FirePool_EndsWithArea`**: el charco arranca a 2,1 s y termina a 9,1 s, con el mismo área.
  - Escenario: el lanzamiento toca el objetivo a la mecha; la interacción sale a 45° y estalla cerca del objetivo.
  - **`Sequence_FlightBurstFire`**, con los modelos reales:
    - orden granada -> estallido -> charco -> quemado -> fin del charco;
    - quemado de 0,6 o más dentro del área;
    - contagio a D y al arbusto 2; E en 0;
    - el soldado A recibe fuego, muere y se disuelve antes del reinicio; el B sobrevive chamuscado;
    - a lo sumo 12 nodos ardiendo.
  - Disposición: E lejos del contagio, D fuera del área, A dentro.
- **PlayMode (`Ec02_GranadaIncendiariaPlayTests`).**
  - Los casos estándar: neutro, cambia píxeles, propiedades, reinicio, log limpio y baja.
  - La granada sigue la parábola del cue y se retira con el inactivo; la estela se apaga y vuelve al pool.
  - El charco se achica y vuelve al pool.
  - Topes de los pools.
