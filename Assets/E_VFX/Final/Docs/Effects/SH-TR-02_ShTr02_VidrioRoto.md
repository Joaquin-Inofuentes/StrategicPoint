# SH-TR-02 · Vidrio roto (N° 6)

**Qué es.** Una ventana de vidrio que refracta lo que tiene detrás. Cada impacto extiende una red de grietas desde el
punto golpeado y, al final, el paño estalla en esquirlas que vuelan, giran, caen y se desvanecen. Descripción de ficha:
"Vidrio que se agrieta desde el impacto y estalla."

## Cómo funciona

Malla: `M_Vidrio_Esquirlas` (forja WP-16c), un paño de 2 x 1,5 m cortado en 40 esquirlas convexas. Cada esquirla es un
abanico desde su centro y trae sus datos en la malla: UV1 (`mesh.uv2`) = centro de la esquirla en UV del paño, UV2.x
(`mesh.uv3`) = distancia normalizada al borde (0 en el borde, 1 en el centro) y color de vértice = cuatro números al azar
por esquirla. Por eso **las grietas que dibuja el shader son exactamente los bordes de las esquirlas que después vuelan**:
el estallido no "salta".

Grafo `Shaders/SH-TR-02_VidrioRoto.shadergraph`: URP Lit, transparente (alfa), dos caras, ZWrite apagado, sin sombras.

| Grupo | Qué hace |
|---|---|
| 1 · Datos de esquirla | Lee UV1 (centro), UV2.x (distancia al borde) y Vertex Color (azar por esquirla). |
| 2 · Grietas progresivas | `Distance(centro, Punto Impacto)`: la esquirla se agrieta si queda dentro de `Fractura x Radio Maximo` (Step). La línea es `1 - Smoothstep(0, Ancho Grieta, distanciaAlBorde)`. Con Fractura 0 no hay grietas. |
| 3 · Refracción | Scene Color (Opaque Texture) con la UV de pantalla desplazada por una inclinación base más una inclinación al azar por esquirla que aparece sólo en las agrietadas: el fondo se quiebra en las grietas. `Opacidad` mezcla con el tinte; las grietas toman `Color Grieta`. |
| 4 · Reflejo | Fresnel Effect (normal y vista en mundo) por `Color Reflejo`. Refracción + reflejo van a Emission (color base negro); suavidad 0,95 (0,4 en las grietas). El alfa se apaga al final del estallido. |
| 5 · Estallido (vértices) | Con `Estallido` 0..1, cada esquirla se aleja hacia el fondo y en dirección radial desde el impacto (Normalize), gira sobre su centro con Rotate About Axis (eje al azar) y cae en forma cuadrática. |

Propiedades: Superficie — Tinte Vidrio, Opacidad (0,15), Fuerza Refraccion (0,02), Color Grieta, Ancho Grieta (0,04),
Color Reflejo, Potencia Fresnel (4). Animación — Radio Maximo (1,5), Velocidad Estallido (3), Caida Estallido (2,5),
Giro Estallido (540°), Medida Pano (2; 1,5). Dinámico (código) — **Punto Impacto** (UV del paño), **Fractura** (0..1),
**Estallido** (0..1).

## Vista, controller y modelo

- Modelo: `DestructibleModel` (material Glass). La estación usa su propia copia del instalador
  (`Data/Installers/Effects/ShTr02_VidrioRoto_Destructible.asset`) con `PublishOnEveryHit = true`: la primera bala baja
  la integridad sin cambiar de etapa y, sin eso, no se vería.
- Controller `ShTr02_VidrioRotoController`: `DestructibleStageChanged` con material Glass → `GlassCrackCue` (fractura =
  1 − integridad; en la última etapa `Shatter = true`). `BulletImpactResolved` sobre vidrio → sube la fractura un poco
  (`BulletCrackStep`, sin estallar). La fractura nunca baja y, después del estallido, el vidrio se ignora.
- Vista `ShTr02_VidrioRotoView` (dirigida, `ITargetedView`): por cada paño objetivo (EntityLink + renderer) fija
  `_PuntoImpacto` con el primer golpe (punto de mundo → espacio objeto → UV), anima `_Fractura` en `CrackSeconds`
  (0,15 s) y `_Estallido` en `ShatterSeconds` (0,8 s); al terminar apaga el renderer. Todo por `MaterialDriver` y con el
  reloj del ámbito. `OnReset` limpia el bloque y vuelve a prender el paño.
- Prefab reutilizable: `Prefabs/Views/ShTr02_VidrioRotoView.prefab` (lo usa EC-03 para su ventana).

## Escenario (loop de 6 s, tarima)

Marco de madera con el paño y, detrás, franjas de colores, un barril y cajones (para que la refracción se note).
0,5 registra el vidrio (Glass, 30 de vida, 3 etapas); 1,0 bala de 10 (fractura 0,33); 2,2 bala de 10 (0,67); 3,5
explosión de 30 (estalla). Tecla E: otra bala en el mismo punto. Captura del héroe a 3,9 s: esquirlas en pleno vuelo.

## Cumplimiento de la consigna

| Check | Dónde |
|---|---|
| Desplazamiento de vértices | Grupo 5 (Position conectado) |
| Dinámico por código | `_Fractura`, `_Estallido`, `_PuntoImpacto` (MaterialDriver de la vista) |
| Método de cursada | Shader Graph URP Lit |
| Trigonometría | No (el giro usa Rotate About Axis) |
| Operaciones vectoriales | Distance, Normalize, Fresnel Effect, Rotate About Axis |
| Subgraphs | No (todo es propio del vidrio) |
| Sticky notes | Una por grupo, en castellano |
| Assets propios | Malla de la forja; sin texturas |

Limitación conocida: la Opaque Texture no tiene los objetos transparentes, así que lo transparente que está detrás del
vidrio no se refracta.
