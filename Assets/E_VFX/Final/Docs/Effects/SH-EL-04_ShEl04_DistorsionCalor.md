# SH-EL-04 · Distorsión de calor (N° 12)

**Qué es.** El aire caliente sobre el fuego ondula lo que está detrás: un cuadro invisible que mira a la cámara y
refracta la escena con un ruido que sube. Aparece con un área de fuego, con un nodo combustible encendido y, por un
momento, después de una explosión.

## Cómo funciona

Grafo `Shaders/SH-EL-04_DistorsionCalor.shadergraph`: URP Unlit, transparente con mezcla alfa, dos caras, ZWrite apagado,
sin sombras, sobre `M_Quad` (forja). Lee la **Opaque Texture** (la cámara del showcase la pide en `ConfigureCamera`).
No toca vértices: el giro hacia la cámara lo hace `BillboardY` en C#.

| Grupo | Qué hace |
|---|---|
| 1 · Ruido que sube | Dos `SGS_Panner` (escalas Escala Ruido x (1; 0,7) y x (1,7; 1,2), velocidades hacia abajo por Velocidad Ascenso) → dos Gradient Noise centrados: corrimiento en x y en y. |
| 2 · Máscara | `SGS_MascaraRadial` (Radio Mascara, borde irregular, Suavidad Borde; el radio polar vale 1 en el borde del cuadro) x degradado vertical (Smoothstep abajo y arriba) x `SGS_ProfundidadSuave` x Intensidad. |
| 3 · Refracción | Scene Color en (posición de pantalla + ruido x Fuerza Distorsion x máscara x clamp(Distancia Referencia / profundidad)). La profundidad sale de la w de Screen Position Raw: la Fuerza vale tal cual para un cuadro a Distancia Referencia de la cámara y, más lejos, el corrimiento en pantalla baja en proporción. |
| 4 · Salida | Color = escena corrida; alfa = saturate(máscara x 4). |

Propiedades: Distorsión — Fuerza Distorsion (0..0,1; 0,02), Escala Ruido (0,5..12; 4), Velocidad Ascenso (0..5; 1,2),
Suavidad Borde (0,01..1; 0,5), Radio Mascara (0,2..1; 0,5), Distancia Referencia (7), Distancia Fundido (0,4). Dinámico
(código) — **Intensidad** (0 por defecto en el material: un cuadro recién alquilado no distorsiona hasta que la vista
escribe).

Material `SH-EL-04_DistorsionCalor.mat` (ola 5): Fuerza 0,03, Escala Ruido 12, Suavidad Borde 0,45, Radio Mascara 0,85,
Distancia Referencia 3,5 y cola de render **Transparent-1 (2999)**. Con eso, en la estación (cuadro a ~5,2 m) el
corrimiento medio es de ~6 px a 1080p y el máximo de ~19 px: las franjas finas tiemblan sin romperse. La cola 2999 hace
que el cuadro se dibuje antes que las llamas y el humo (cola 3000): ordenado por distancia, el cuadro quedaba más cerca
de la cámara que las llamas del bidón y las tapaba con la escena opaca. Lo comparten EC-01, EC-02 y EX-02 (usan el mismo
prefab de vista). La cola sale de **`_QueueOffset` = -1** (Sorting Priority): URP recalcula la cola de los materiales de
Shader Graph en modo Auto (cola de la superficie + `_QueueOffset`) y una cola fijada a mano volvía a 3000 (INT-5, L43).

## Vista, controller y modelo

- Modelos: `GrenadeModel` (la incendiaria publica el área y su final) y `CombustionModel` (nodos). La estación usa una
  copia de la granada (`ShEl04_DistorsionCalor_Grenade.asset`: radio 0,7, 4,5 s).
- Controller `ShEl04_DistorsionCalorController` (con el `IScheduler` del ámbito): área encendida/apagada → `HeatHazeCue`
  on/off (SourceId 2^24 + área); `ExplosionOccurred` (potencia ≥ 0,1) → distorsión pasajera de radio x 0,6 que se apaga
  sola a los 1,5 s (la llamada agendada se cancela al liberar el controller); `IgnitionStarted`/`BurnedOut` de un nodo
  → distorsión sobre su posición registrada (radio x 1,6, fuerza 0,7).
- Vista `ShEl04_DistorsionCalorView`: un `HeatHazeQuadView` del pool por fuente (tope 8, recicla el más viejo; detecta
  reciclados por `Generation`), ubicado a `HeightOffset` (1,2 m) sobre la fuente, ancho 4,6 x radio y alto 4 x radio
  con tope de 3,6 m (valores de la config generada; los de la clase son 2 y 2,2).
- `HeatHazeQuadView` (IPooledView): fundidos de 0,5 s con el reloj del ámbito, fuerza suavizada, escribe `_Intensidad`
  por `MaterialDriver` sólo si cambió. El prefab trae `BillboardY`.
- Prefabs: `Prefabs/Views/ShEl04_DistorsionCalor_Cuadro.prefab`, `Prefabs/Views/ShEl04_DistorsionCalorView.prefab`.

## Escenario (loop de 6 s, tarima)

Bidón cortado (M_Barril a media altura) con hollín, delante de un tablero de 3,2 m con **24 franjas** verticales de alto
contraste (13,3 cm; ola 5, antes 8 de 40 cm). Cámara más cerca que la estándar: (0; 1,6; -5) mirando a (0; 1,35; 0,5).
0,5 se enciende el área de fuego en el bidón (la incendiaria además deja 1,5 s de distorsión pasajera más grande); 5,0
el área termina y la distorsión se funde en 0,5 s. Si SH-TR-03 está generado, la estación suma sus llamas (prefab de
vista + instalador) para que el fuego se vea. Tecla E: otra incendiaria. Captura del héroe a 2,5 s.

**Cómo verlo (héroe, 2,5 s):** sobre el bidón las franjas finas ondulan suave (siguen siendo franjas, con los bordes
temblando), con más fuerza abajo y apagándose hacia arriba; el fuego de SH-TR-03 se ve entero delante del tablero (la
llama del centro sale de la boca del bidón). En el final (5,8 s) el tablero vuelve a estar quieto y sin fuego.

## Cumplimiento de la consigna

| Check | Dónde |
|---|---|
| Desplazamiento de vértices | No (seed): el giro es BillboardY en C# |
| Dinámico por código | `_Intensidad` (MaterialDriver de cada cuadro) |
| Método de cursada | Shader Graph URP Unlit |
| Trigonometría | No (seed): ningún nodo trigonométrico en el grafo propio |
| Operaciones vectoriales | No (seed): ninguno en el grafo propio |
| Subgraphs | SGS_Panner (x2), SGS_MascaraRadial, SGS_ProfundidadSuave |
| Sticky notes | Una por grupo, en castellano |
| Assets propios | Malla de la forja; sin texturas |

Limitación: la Opaque Texture no tiene lo transparente (llamas, humo): el aire caliente no ondula las llamas que tiene
detrás, sólo lo opaco. Con la cola 2999 esas llamas se dibujan encima del cuadro (sin ondular) en vez de borrarse.

## Ola 5 (W5_H2): por qué cambió

La revisión (REV-A §12) vio las franjas derretidas como una lámpara de lava: INT-3 había subido la fuerza a 0,14 (fuera
del rango 0..0,1) para pasar el 1 % de la captura, porque la máscara radial tenía el radio fijo en 0,5 (distorsión
llena sólo a 0,1 del centro del cuadro) y el tablero tenía 8 bordes. Ahora la fuerza vuelve a 0,03 con ruido 12, y el
cambio de la captura sale de más bordes (24 franjas), de la cámara más cerca y de una máscara que cubre el tablero
(Radio Mascara 0,85). De paso, el fuego deja de verse cortado (cola 2999).
