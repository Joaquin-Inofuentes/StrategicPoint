# PS-02 · Escombros y polvo por material (N° 17)

**Qué es.** Cuando algo se rompe, salen escombros con la forma y el color de su material: trozos de concreto con mucha
nube de polvo gris, astillas de madera largas con poco aserrín, terrones de tierra con nube marrón, esquirlas de metal
con lluvia de chispas y trozos de vidrio. Si la causa es una explosión o fuego, los trozos salen al rojo y se enfrían.
Descripción de ficha: "Escombros y polvo distintos según el material destruido."

## Cómo funciona

Grafo `VFXGraphs/PS-02_Escombros.vfx`, cuatro sistemas disparados por el mismo evento `Estallar`, todos en espacio de
mundo y con un plano de colisión a la altura del piso:

| Grupo | Qué hace |
|---|---|
| 1 · Trozos | `CantidadTrozos` mallas (`MallaEscombro`) en una esfera chica, lanzadas con Velocity from Direction: `FocoDireccion` mezcla la dirección del golpe con una al azar (la apertura del cono). Giran (ángulo y velocidad angular al azar, frenados por SetAttribute), caen con `Gravedad`, rebotan en `AlturaApoyoTrozos` con `Rebote` y se achican en el último 15 % de la vida (Size over Life). Salida de malla con el Shader Graph de SH-EL-02 (`SH-EL-02_Brasas`; tiene que ser opaco o con alpha clip: una salida de malla con un SG transparente no se ve): `ColorEscombro` es su color base y `CalorTrozos` lo pone al rojo. |
| 2 · Fragmentos | Quads chicos y rápidos con el Shader Graph propio `PS-02_Fragmento` (astilla procedural con dos facetas, sin textura), del color del material; caen, rebotan poco y el `Viento` los corre. |
| 3 · Chispas | Sólo si `CantidadChispas` > 0 (el metal siempre; cualquier material si la ráfaga viene caliente). Quads aditivos `VFX_Chispa` (compartido), rápidos, de vida corta, con rebote. |
| 4 · Polvo | Quads `VFX_Humo` (compartido) del color del material: salen despacio, frenan con Drag, suben apenas, se expanden con Size over Life y el viento los arrastra. Cantidad, densidad (alfa de `ColorPolvo`) y vida (`VidaPolvoMin`..`VidaPolvoMax`, 2 a 4 s) según el material. |

`PS-02_Fragmento.shadergraph` (URP Unlit, transparente, Support VFX Graph): la UV del quad centrada y estirada da la
silueta (Length + Smoothstep); Normalize + Dot Product + Remap sombrean dos facetas; el alfa se apaga en el último 40 %
de la vida según `Edad Normalizada` (la escribe la vista).

**Una instancia por familia.** La malla de una salida de VFX no puede cambiar por evento, así que el prefab de vista
tiene cinco instancias del mismo `.vfx` (Concrete, Wood, Dirt, Metal, Glass), cada una con su `MallaEscombro` y colores
fijados al enlazarse desde `Ps02_EscombrosViewConfig` (un `Ps02_DebrisProfile` por familia: malla de la forja
`M_Escombro_Concreto_A`, `M_Astilla_Madera`, `M_Terron_Tierra`, `M_Esquirla_Metal`; colores; cantidades de trozos,
fragmentos, polvo y chispas; velocidades; foco; gravedad; rebote; escalas; vida del polvo).

**Ola 5: por qué el polvo no se veía (REV-B §17).** Tres cosas juntas:
1. `VFX_Humo` (compartido) corta cada partícula con Smoothstep(edad, edad + 0,2) sobre ruido x forma y aclara el color
   hacia gris (0,7) con la `Edad Normalizada`. La vista le pasaba la edad real: a la mitad de la vida ya no quedaba casi
   nada y lo poco que quedaba era gris claro. Ahora la vista sostiene esa edad baja (0 → 0,15) durante el 70 % de la vida
   y recién después la sube a 0,85 (`Ps02_EscombrosMath.DustShaderAge`; `DustHoldFraction`, `DustHoldAge`,
   `DustEndAge` en la config): la nube queda densa y del color del material, y se deshace al final.
2. El color iba como `Vector4` sin pasar a lineal (L27): un marrón 0,45/0,36/0,26 se veía beige claro, casi el gris del
   muro. Ahora `ColorPolvo` va en lineal (`Ps02_EscombrosMath.ToLinear`) y `DustColor` es el color que se ve.
3. La vida era fija (2,3–2,8 s) y el héroe (4,3 s) caía con la nube del concreto (0,5 s) ya muerta. Ahora cada material
   tiene su vida, de 2 a 4 s (propiedades `VidaPolvoMin`/`VidaPolvoMax`).

| Material | Polvo (color que se ve, densidad) | Cantidad | Vida |
|---|---|---|---|
| Concreto | gris claro 0,8/0,78/0,74, 85 % | 22 | 3,4–4 s |
| Madera | beige 0,76/0,62/0,42, 55 % | 8 | 2,4–3 s |
| Tierra | marrón 0,5/0,37/0,24, 85 % | 20 | 3,2–3,8 s |
| Metal | humo oscuro 0,24/0,23/0,22, 50 % | 6 | 2,6–3,2 s |
| Vidrio | blancuzco 0,88/0,92/0,95, 30 % | 4 | 2–2,6 s |

Además concreto y vidrio salen más despacio (máximo 6,5 y 5,5 m/s; antes 8): las esquirlas de vidrio salían por arriba
del cuadro y un trozo de concreto caía delante de la tarima. El concreto sale más hacia arriba (foco 0,7).

## Vista, controller y modelo

- Modelo: `DestructibleModel` (instalador compartido de modelos).
- Controller `Ps02_EscombrosController`: `DestructibleStageChanged` → `DebrisBurstCue` en el punto del golpe; la cantidad
  sale del salto de etapas (`StageMinAmount` para una etapa, más si saltan varias juntas); la dirección es contra el golpe
  e inclinada hacia arriba (`UpBias`); caliente si la causa es explosión o fuego. La última etapa no emite aparte:
  `DestructibleDestroyed` da la ráfaga grande (cantidad 1, hacia arriba) y así no se duplica.
- Vista `Ps02_EscombrosView`: con cada `DebrisBurstCue` elige la instancia del material (Grass y Snow → Dirt; Flesh y
  Water no emiten), fija origen, dirección, cantidades (escaladas por `Amount01`, con un mínimo de `MinAmountFactor`), la
  altura del piso (su propia Y de mundo) y manda `Estallar`. Después escribe por cuadro la edad normalizada de
  fragmentos, chispas y polvo y el calor de los trozos (el DSL de VFX no tiene operadores de edad; usa el reloj del
  ámbito). Oculta los objetos de origen que estén a menos de `HideSourceRadius` de la ráfaga. `WindCue` empuja polvo y
  fragmentos. `OnReset` reinicia las instancias (0 partículas) y vuelve a mostrar los objetos.
- Prefab reutilizable: `Prefabs/Views/Ps02_EscombrosView.prefab` (lo usan EC-01 y EC-03: el polvo nuevo también se ve ahí).

## Escenario (loop de 6 s, tarima)

Cinco pedestales con un bloque de cada material encima (concreto, madera, tierra, metal, vidrio). Cada bloque se
registra con 10 de vida y 2 etapas y un golpe de 10 lo destruye: 0,5 concreto, 1,7 madera, 2,9 tierra, 4,1 metal por
explosión (trozos al rojo y chispas), 5,0 vidrio (`Ps02_EscombrosScenario.BreakSeconds`).

Capturas (ola 5): **héroe a 3,4 s** (antes 4,3), tres nubes vivas de tres colores: la gris clara del concreto (2,9 s de
vida, todavía densa) sobre el primer pedestal, la beige de la madera (1,7 s) sobre el segundo y la marrón de la tierra
recién salida (0,5 s) sobre el tercero, con los terrones en el aire; trozos de concreto y astillas en el piso; metal y
vidrio enteros. **Final a 5,8 s**: el metal ya estalló (trozos todavía tibios, humo oscuro), el vidrio en esquirlas con
un velo blancuzco, y lo que queda de la nube de tierra deshaciéndose.

## Cumplimiento de la consigna

| Check | Dónde |
|---|---|
| Dinámico por código | La vista fija origen, dirección, cantidades, mallas, colores, edades y calor por instancia |
| Método de cursada | VFX Graph (con Shader Graph en las salidas) |
| Operaciones vectoriales | `PS-02_Fragmento`: Length, Normalize, Dot Product |
| Subgraphs | Los Shader Graph compartidos de chispa y humo |
| Sticky notes | Una por sistema en el VFX y una por grupo en el Shader Graph, en castellano |
| Assets propios | Mallas de la forja; sin texturas |

Limitaciones: el polvo sale en una sola ráfaga (sin emisión breve posterior); el calor de los trozos y la edad del polvo
los baja la vista para toda la instancia, no cada partícula por su edad (las que tienen menos vida se van un poco antes,
ya en la parte en que la nube se deshace).
