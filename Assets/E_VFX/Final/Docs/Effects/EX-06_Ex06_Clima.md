# EX-06 · Lluvia o ceniza (efecto 29)

**Ficha:** "Lluvia en el bosque, ceniza en la ciudad." · Extra · Shuriken · loop de 12 s · captura a 7,0 s.

## Qué es

El clima del nivel. En el bosque llueve: trazos finos que caen inclinados por el viento, salpican al tocar el piso y
dejan una bruma baja; el suelo y la maqueta se mojan (se oscurecen y brillan). En la ciudad cae ceniza: copos lentos que
se dan vuelta en el aire y se arremolinan, algunos todavía encendidos, y la maqueta se cubre de gris claro. El paso de
uno a otro es un fundido: durante un par de segundos conviven las últimas gotas y los primeros copos.

## Cómo está hecho

### Partículas (Shuriken, armadas por código)

Prefab `Prefabs/Views/Ex06_ClimaView.prefab` (lo arma `Ex06_ClimaAssets` con la API pública de `ParticleSystem`):

| Aparejo | Sistema | Módulos | Material |
|---|---|---|---|
| Lluvia | **Gotas** (máx. 2000) | caja de 6,5 x 6 m a 7 m de alto que emite hacia abajo a 13-15 m/s; **Stretched Billboard** (largo por velocidad); Velocity over Lifetime (viento); **Collision** contra el plano del piso (la gota muere al tocarlo); **Sub Emitters** (Collision, probabilidad 0,5) | `EX-06_Gotas` (PS_Lluvia) |
| Lluvia | **Salpicadura** (sub-emisor) | ráfaga de 2 gotitas por choque, media esfera hacia arriba, gravedad 1, 0,2-0,3 s | `EX-06_Salpicadura` (PS_Lluvia, Modo Bruma 0,4) |
| Lluvia | **Bruma** | caja baja (25 cm), quads de 1,2-2,2 m muy transparentes, Rotation over Lifetime | `EX-06_Bruma` (PS_Lluvia, Modo Bruma 1) |
| Ceniza | **Copos** (máx. 1000) | caja de 3 m de espesor entre 1,5 y 4,5 m; caen a 0,5-1,2 m/s sin gravedad; **Noise** fuerte; **Rotation over Lifetime**; color inicial al azar entre dos grises; Collision con el piso | `EX-06_Ceniza` (PS_Ceniza) |
| Ceniza | **Ascuas** (5 %) | lo mismo, más chicas | `EX-06_Ascuas` (PS_Ceniza, Modo Brasa 1) |

La vista avanza todo con `ParticleSystem.Simulate` desde el reloj del ámbito (pausa con la estación, semilla fija).

### Shader Graphs (URP Unlit transparentes alfa, sin texturas)

La edad llega por custom vertex streams (`UV0.z` = AgePercent) y el Color over Lifetime por el color de vértice.

`Shaders/PS_Lluvia.shadergraph`:

1. **Datos de la partícula** — UV, edad y color de vértice.
2. **Forma de gota o bruma** — `SGS_MascaraRadial`: un disco suave que el Stretched Billboard convierte en trazo; con
   Modo Bruma el disco es más chico, blando e irregular (bruma, salpicadura).
3. **Destello de la gota** — **seno** de (edad·12 + tiempo·velocidad) por un Smoothstep 0,6-1: cada gota brilla un
   instante. *(trigonometría)*
4. **Fundido con la escena** — `SGS_ProfundidadSuave`: la bruma y la salpicadura se funden contra el piso.
5. **Color y alfa** — Color Lluvia · color de vértice + destello; alfa · **Intensidad** (la escribe la vista).

`Shaders/PS_Ceniza.shadergraph`:

1. **Datos de la partícula**.
2. **Volteo del copo** — |**coseno**(tiempo·velocidad + edad·9)| (con piso 0,25) angosta la U: la laminita se pone de
   canto y vuelve, como si girara. *(trigonometría)*
3. **Forma del copo** — `SGS_MascaraRadial` de borde muy irregular; con Modo Brasa, un punto redondo.
4. **Ascua que titila** — `SGS_RampaCalor` (calor = forma · (1 - edad/2)) por `SGS_Parpadeo` (semilla = edad).
5. **Color y alfa** — gris que se aclara con la edad, o la brasa; alfa · **Intensidad**.

Propiedades (11.3): Superficie (`Color Lluvia`, `Brillo Reflejo`, `Suavidad Borde`, `Modo Bruma`, `Distancia Fundido`;
`Color Ceniza`, `Color Ceniza Clara`, `Color Brasa`, `Irregularidad`, `Modo Brasa`; sin HDR: el showcase no tiene
bloom), Animación
(`Velocidad Destello`, `Velocidad Volteo`, `Velocidad Parpadeo`) y Dinámico (código) (`Intensidad`).

## Vista

`Ex06_ClimaView` (también `ITargetedView`):

- `PrecipitationCue` fija el nivel pedido de cada aparejo (lluvia o ceniza = la intensidad, el otro 0). El nivel visible
  va hacia el pedido a ritmo constante: de 0 a 1 en `CrossfadeSeconds` (2 s). Emisión = tasa · nivel; `_Intensidad` del
  shader = Lerp(0,5, 1, nivel) por MaterialPropertyBlock.
- El viento del cue (dirección por fuerza) va a Velocity over Lifetime: 9 m/s por unidad en la lluvia, 3,5 en la
  ceniza, 1 en la bruma.
- `SurfaceWetnessCue` moja y encenaza la maqueta (objetivos agregados por el builder con `AddTargets`): `_BaseColor`
  del gris seco al mojado (oscuro) y hacia el gris ceniza; `_Smoothness` sube mojada y la ceniza la apaga. Suavizado
  de 1 s. Sin cue, la maqueta queda con su material.
- `FollowCamera` (apagado en el showcase): sigue a la cámara principal en XZ.
- `ResetCue`: niveles en 0, partículas borradas, maqueta neutra.
- Config: `Data/ViewConfigs/Ex06_ClimaViewConfig.asset`.

## Controller

`Ex06_ClimaController` (C# puro):

| Hecho | Cue |
|---|---|
| `WeatherChanged` | `PrecipitationCue` (tipo, intensidad, último viento) si cambió el tipo o la intensidad en 0,01 o más |
| `WindChanged` | reemite el `PrecipitationCue` con viento = dirección · saturate(velocidad / 10 m/s) |
| `WeatherChanged` | `SurfaceWetnessCue` (humedad; ceniza = intensidad si es City con ceniza; lluvia = intensidad si llueve), misma regla que SH-OP-02 |

## Escenario y estación

Tarima con media maqueta de bosque (izquierda: tres coníferas, dos arbustos, piso) y media de ciudad (derecha: tres
edificios de cajones escalados, sacos de arena, un barril, piso), en el gris de la utilería. Modelos: Weather y Wind.

| Tiempo | Qué pasa |
|---|---|
| 0,0 | bosque con lluvia 0,8 (inmediata) y viento de 3,5 m/s hacia +X: lluvia inclinada, la maqueta se moja |
| 6,0 | ciudad con ceniza 0,8 (mezcla de 0,2 s en el modelo): la vista funde lluvia -> ceniza en ~1,6 s |
| 7,0 | captura: conviven gotas y copos; la maqueta sigue mojada y se cubre de ceniza |
| 9,0 | ráfaga de 8 m/s: la ceniza deriva de costado |
| 12,0 | reinicio |

**Cómo verlo:** fila 6, columna 6.

## Cumplimiento de la consigna

| Check | Dónde |
|---|---|
| Método de cursada (Shuriken, como la nevada de cursada) | 5 `ParticleSystem` en el prefab de vista |
| Dinámico por código | `_Intensidad` por MaterialPropertyBlock; emisión y viento por la API de módulos; `_BaseColor`/`_Smoothness` de la maqueta |
| Trigonometría | `Sine` en PS_Lluvia (grupo 3), `Cosine` en PS_Ceniza (grupo 2) |
| Operaciones vectoriales | No (declarado No) |
| Subgraphs | `SGS_MascaraRadial`, `SGS_ProfundidadSuave`, `SGS_RampaCalor`, `SGS_Parpadeo` |
| Sticky notes / propiedades | una nota por grupo (>= 80 caracteres), nombres según 11.3 |
| Assets propios | sin texturas: todo procedural; mallas de la forja para la maqueta |
