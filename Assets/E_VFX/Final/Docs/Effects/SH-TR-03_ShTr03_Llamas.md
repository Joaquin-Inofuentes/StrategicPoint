# SH-TR-03 · Llamas (N° 7)

**Qué es.** Llamas procedurales en tarjetas cruzadas: lenguas que suben, ondulan, se deshilachan, se inclinan con el
viento y crecen o bajan con la intensidad. Las enciende un área de fuego (granada incendiaria, fogón) o un nodo
combustible que se prende (árboles de EX-02).

## Cómo funciona

Malla: `M_Llama_Cruz` (forja), tres cuadros verticales a 0, 60 y 120 grados, 1 m de alto, pivote en la base, v hacia
arriba. No hay texturas: todo es ruido.

Grafo `Shaders/SH-TR-03_Llamas.shadergraph`: URP Unlit, transparente **aditivo**, dos caras, ZWrite apagado, sin sombras.

| Grupo | Qué hace |
|---|---|
| 1 · UV que sube | Dos `SGS_Panner` (escala 1,2 x 0,8 lenta y 2,4 x 1,6 rápida) corren las UV hacia abajo: el ruido sube con Velocidad Ascenso. La Fase de cada llama corre el inicio. |
| 2 · Ruido | `SGS_RuidoFBM` sobre cada capa, mezcla 60/40; el ruido centrado corre la u por Distorsion x v (la base firme, la punta ondea). |
| 3 · Forma | saturate((1 − v^Afinado) − \|u − 0,5\| x 2 x Ancho Llama) x ruido x 1,6 → Smoothstep (borde deshilachado); Smoothstep sobre v borra la base. |
| 4 · Degradado | Calor = saturate(cuerpo x 1,5 − v x 0,45) x Intensidad → `SGS_RampaCalor` (Brillo Llama 1,3) + degradado Nucleo → Medio → Punta por la altura escalado por el calor, x 0,6. Valores en rango: el showcase no tiene bloom (lo que pasa de 1 se recorta). |
| 5 · Vértices | x += Sine(Tiempo x Frecuencia Onda + v x 4 + Fase x 2π) x Amplitud Onda x v²; inclinación por viento con `SGS_VientoDesplazamiento` (globals, Flexibilidad = v) pasada a objeto con Transform; alto x Lerp(0,35; 1; Intensidad). |
| 6 · Fundido y salida | `SGS_ProfundidadSuave` contra el piso; \|Dot(normal, vista normalizada)\| apaga las tarjetas de canto; alfa = forma x fundidos x Intensidad. |

Propiedades: Color y forma — Color Nucleo, Color Medio, Color Punta (HDR, con valores <= 1), Brillo Llama (1,3), Ancho Llama, Afinado (1,8).
Animación — Velocidad Ascenso (1,6), Escala Ruido (3), Distorsion (0,25), Frecuencia Onda (5), Amplitud Onda (0,12),
Inclinacion Viento (0,5), Distancia Fundido. Dinámico (código) — **Intensidad**, **Fase** y los globals de viento.

## Vista, controller y modelo

- Modelos: `CombustionModel` (nodos) y `GrenadeModel` (áreas: la incendiaria publica `FireAreaStarted` y, a los
  `FireSeconds`, `FireAreaEnded`). La estación usa una copia de la granada (`ShTr03_Llamas_Grenade.asset`: radio 1,2,
  4,5 s) y el `WindModel` por defecto para el viento lateral.
- Controller `ShTr03_LlamasController` (con el `IRandom` del ámbito): un área → una llama central (alto = radio x 1,1)
  y un anillo de `RingCount` llamas (4 por metro de radio, entre 3 y 10) a distancias y ángulos al azar acotados;
  `FireAreaEnded` las apaga. Un nodo que se enciende → una llama sobre su posición registrada (alto = radio x 2,2) con
  intensidad = calor (umbral 0,03); al consumirse y enfriarse (o con `BurnedOut`) se apaga. Ids: nodos = EntityId,
  áreas = 2^24 + área x 64 + índice.
- Vista `ShTr03_LlamasView`: una `FlameCardView` del pool por llama (prewarm 8, tope 32, recicla la más vieja; el
  manager detecta tarjetas recicladas por su `Generation`). Fase y giro al azar del ámbito. Viento suavizado que pasa a
  cada tarjeta. `ResetCue` devuelve todas.
- `FlameCardView` (IPooledView): fundido de entrada 0,4 s, de salida 0,8 s (recién ahí `IsFinished`), intensidad
  suavizada, escribe `_Intensidad`, `_Fase` y el viento por `MaterialDriver` sólo si algo cambió.
- Prefabs: `Prefabs/Views/ShTr03_Llamas_Tarjeta.prefab` y `Prefabs/Views/ShTr03_LlamasView.prefab` (EX-02 lo reutiliza).

## Escenario (loop de 6 s, tarima)

Fogón: leños en estrella, dos apoyados y un anillo de piedras sobre ceniza. 0,0 calma; 0,3 se enciende el área (r 1,2,
dura 4,5 s); 2,5 viento lateral (6 m/s, ráfagas 0,4); 4,8 el área termina y las llamas se apagan en 0,8 s.
Tecla E: otra incendiaria. Captura del héroe a 3,5 s: seis llamas inclinadas por el viento.

## Cumplimiento de la consigna

| Check | Dónde |
|---|---|
| Desplazamiento de vértices | Grupo 5 (Position conectado) |
| Dinámico por código | `_Intensidad`, `_Fase`, globals de viento (MaterialDriver de cada tarjeta) |
| Método de cursada | Shader Graph URP Unlit |
| Trigonometría | Sine (ondulación) |
| Operaciones vectoriales | Dot Product, Normalize |
| Subgraphs | SGS_Panner, SGS_RuidoFBM, SGS_RampaCalor, SGS_VientoDesplazamiento, SGS_ProfundidadSuave |
| Sticky notes | Una por grupo, en castellano |
| Assets propios | Malla de la forja; sin texturas |

Limitación: aditivo sin orden; con muchas llamas superpuestas el núcleo satura a blanco (es lo esperable con Bloom).
