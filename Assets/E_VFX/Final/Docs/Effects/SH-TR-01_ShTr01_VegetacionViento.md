# SH-TR-01 · Vegetación con viento (N° 5)

**Qué es.** Pasto, arbustos y coníferas que se mecen con el viento global, se abren al paso de un caminante, se aplastan
con la onda de una explosión y, si se queman, se secan, se ennegrecen y se deshacen. Descripción de ficha: vegetación
movida por el viento global con empuje local.

## Cómo funciona

Mallas de la forja (WP-16c): `M_Pasto_Mata` (9 tarjetas), `M_Arbusto` (28 tarjetas) y `M_Arbol_Conifera` (2 submeshes:
follaje y tronco, por eso dos materiales). Color de vértice: R = flexibilidad (0 en la base, 1 en la punta), A = azar por
tarjeta. UV0: u de lado a lado, v de la base a la punta. No hay texturas: la hoja la dibuja el shader.

Grafo `Shaders/SH-TR-01_VegetacionViento.shadergraph`: URP Lit, transparente con mezcla alfa, alpha clip, ZWrite
forzado, dos caras, proyecta sombras. El mismo grafo sirve para los cuatro materiales (pasto, arbusto, follaje y tronco).

| Grupo | Qué hace |
|---|---|
| 1 · Forma de hoja | Medio ancho = Ancho Hoja x 0,5 x (1 − v^1,6); Smoothstep sobre \|u − 0,5\| (Absolute) da el borde. `Forma Hoja` en 0 lo apaga (tronco). |
| 2 · Color | Lerp Color Base → Color Punta por la flexibilidad; variación por tarjeta con el alfa del color de vértice. Contraluz: Dot(Main Light Direction, View Direction normalizada) al cubo, por Color Punta, a Emission. |
| 3 · Viento (vértices) | `SGS_VientoDesplazamiento` con los globals `_VFX_VientoDireccion/Fuerza/Rafaga` y la flexibilidad (la base no se mueve) + aleteo por tarjeta: Sine(Tiempo x 11 + azar x 2π). |
| 4 · Empuje | Normalize(pos − empujador) en XZ x saturate(1 − Distance / radio) x Fuerza Empuje x flexibilidad: abre un claro y aplasta. Radio en `_VFX_Empujador.w` (Maximum evita dividir por 0; Step lo apaga con radio 0). |
| 5 · Onda de explosión | Anillo de radio edad x Velocidad Onda: perfil (Cosine(clamp((d − radio)/Ancho) x π) + 1)/2, envolvente Exponential(−edad/Decaimiento), fuerza en `_VFX_ImpulsoOrigen.w`; empuja hacia afuera. |
| 6 · Quemado | `_Quemado` 0..1: dos Lerp (Color Seco, Color Carbon), Gradient Noise come el alfa, el contraluz se apaga y la planta se encoge hacia la base. |
| 7 · Salida | Suma de viento + empuje + onda en mundo → Transform (mundo → objeto) → escala Y por el encogido → Vertex Position. Fragmento: color, emisión, alfa, umbral `Corte Alfa`, suavidad. |

Propiedades: Superficie — Color Base, Color Punta, Variacion Color, Ancho Hoja (0,05..1), Forma Hoja, Corte Alfa (0,35),
Intensidad Contraluz, Suavidad. Animación — Frecuencia Viento (1,2), Velocidad Viento (2), Amplitud Viento (0,25),
Amplitud Aleteo, Fuerza Empuje (0,5), Velocidad Onda, Decaimiento Onda, Ancho Onda, Amplitud Onda (las cuatro de la onda
las escribe la vista desde su config). Quemado — Color Seco, Color Carbon, Encogido Quemado. Dinámico (código) —
**Quemado** y los globals `_VFX_VientoDireccion`, `_VFX_VientoFuerza`, `_VFX_VientoRafaga`, `_VFX_Empujador`,
`_VFX_ImpulsoOrigen`, `_VFX_ImpulsoTiempo`.

## Vista, controller y modelo

- Modelos: `WindModel` (viento), `CombustionModel` (quemado, se ve en EX-02) y, sólo en la estación, una copia del
  `GrenadeModel` (`Data/Installers/Effects/ShTr01_VegetacionViento_Grenade.asset`, fragmentación radio 4, fuerza 0,6):
  el escenario sólo publica comandos, así que la explosión del costado es una granada de mecha corta.
- Controller `ShTr01_VegetacionVientoController`: `ExplosionOccurred` → `FoliageImpulseCue` (radio x 2, fuerza saturada,
  ignora las débiles); `BurnProgressChanged` → `FoliageBurnCue` por entidad (no republica cambios menores a 0,01, salvo
  al llegar a 1). El `WindCue` lo publica el `WindCueController` compartido.
- Vista `ShTr01_VegetacionVientoView` (dirigida, `ITargetedView`): por planta un `MaterialDriver` por renderer. En modo
  `PerRenderer` (estación) escribe el viento suavizado por bloque; en modo `Global` (juego) no lo toca y lo pone
  `WindGlobalsView`. La onda usa la **edad** medida con el reloj del ámbito (se pausa y reinicia con la estación) y se
  apaga sola al pasar el radio del cue. `_Quemado` sólo en las plantas cuyo EntityLink coincide. Sólo escribe si algo
  cambió; neutro = sin bloque.
- `PusherMover`: el caminante (un terrón de la forja escalado) cruza el parche rodando con el reloj del ámbito.
- Prefab reutilizable: `Prefabs/Views/ShTr01_VegetacionVientoView.prefab` (lo usa EX-02 con sus árboles).

## Escenario (loop de 8 s, tarima)

Parche de 16 matas en grilla desordenada, 3 arbustos y una conífera chica. 0,0 viento suave (2,5 m/s); 0,5–7,0 el
caminante cruza; 3,0 ráfaga fuerte (8 m/s, ráfagas 0,9); 5,0 explosión al costado izquierdo (fuerza 0,6); 6,5 calma.
Tecla E: otra explosión. Captura del héroe a 5,3 s: la onda atravesando el parche.

## Cumplimiento de la consigna

| Check | Dónde |
|---|---|
| Desplazamiento de vértices | Grupos 3, 4, 5 y 7 (Position conectado) |
| Dinámico por código | `_Quemado` y los globals de viento, empujador e impulso (MaterialDriver de la vista) |
| Método de cursada | Shader Graph URP Lit |
| Trigonometría | Sine (aleteo), Cosine (perfil de la onda) |
| Operaciones vectoriales | Dot Product, Normalize, Distance |
| Subgraphs | SGS_VientoDesplazamiento |
| Sticky notes | Una por grupo, en castellano |
| Assets propios | Mallas de la forja; sin texturas |

Limitaciones: transparente con ZWrite forzado y alpha clip (el orden entre tarjetas lo resuelve el depth); en modo
`PerRenderer` sin cues el renderer lee los globals de la escena (cero si nadie los escribe).
