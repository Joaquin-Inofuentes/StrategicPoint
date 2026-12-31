# Fase 3 — coordinación (31/12)

Pedido: `Docs/PEDIDO_FASE_3.md`. Encargos: `Docs/FASE_TOTAL/sub/encargos/sub40.md` a `sub43.md`.

## Qué entró

| Parte del pedido | Sesión | Rama y punta | Pruebas nuevas |
|---|---|---|---|
| 1 y 3. Pantalla inicial de tres botones, pregunta recordada, modos con reacción, animación de logro, mapas con récord y entrada directa, ESC un paso | sub40 | `claude/sub40-menu` eba50883 | `TOT-INICIO-*` (12 en total; 6 nuevas y 6 reescritas con su porqué) |
| 2 y 5. Carga con boxeador (clic puño, tecla patada, táctil izquierda/derecha), barra, mínimo 2,5 s, entra sola; transiciones con fundido y sonido | sub41 | `claude/sub41-carga` 5cceb93a | `TOT-CARGA-*` (8) |
| 4. Pausa única en todos los modos, pausa al perder el puntero o el foco, botón PAUSA táctil, CONFIGURACIONES con interruptor de estadísticas | sub42 | `claude/sub42-pausa` 5f1609ee | `TOT-PAUSA-*` (7) |
| 7 y 8. Métricas: bus → controlador → proxy → proveedores (Unity Analytics, registro local, falso); récord en cada fin de partida | sub43 | `claude/sub43-metricas` 4a2528be | `MET-*` (13) |

Contratos compartidos escritos antes de repartir (380a7601) para que las cuatro compilaran juntas: `SP.Core.Records`,
`SP.Core.PartidaActual`, `SP.Core.ConsentimientoDeMetricas`, `SP.Metricas.MetricasBus`, `SP.UI.Transiciones`.

Cada sesión dejó su informe con lo que hizo y lo que no: `sub40.md`, `sub41.md`, `sub42.md`, `sub43.md`. `Docs/METRICAS.md` lista los
14 eventos y sus parámetros; la sesión principal ya los dio de alta en el panel de Unity (46 parámetros, entorno `production`).

## Qué hubo que hacer al unir

- Cuatro conflictos de una línea en los HUD de catástrofes, Dominio y RTS: se conservó a la vez el fundido de sub41, el texto de
  récord de sub43 y la pausa común de sub42.
- Devuelto a sus dueñas y corregido: una prueba del menú que leía una partida guardada real del contenedor; REINICIAR de la pausa
  que cargaba la escena sin pasar por la carga; `pantalla_vista` con un parámetro fuera del catálogo de métricas; con la pausa
  abierta por pérdida del puntero, un clic fuera de los botones volvía a capturar el mouse; el MOBA mostraba su pantalla vieja de
  elegir héroe (ahora héroe y dificultad son filas de opción y el mapa entra directo).
- Correcciones pedidas por la sesión principal sobre las capturas: "PAUSA" ya no se mezcla con el cartel del capítulo (velo a 0,93);
  el botón EFECTOS VFX salió de la pausa (queda con F6 o `-efectosvfx`); tildes en COMANDO TÁCTICO y VOLVER AL MENÚ; la marca NUEVO
  solo en modos sin abrir; COOPERATIVO sin texto de desarrollo; textos y botones más grandes en celular vertical.

## Memoria del build de navegador (hallazgo y arreglo, 31/12 08:20 UTC)

**Qué pasaba.** En el navegador, antes de llegar al menú, la memoria del juego crecía en un segundo de 256 MB a 2.013 MB, con
el tope del build en 2.048 MB. Medido igual en los tres zips entregados (lista de 6, fase 2 y el ensayo de la fase 3). Viviendo
pegado al tope, cualquier carga pesada podía tirar `abort("OOM")`: en una corrida de hoy Sal Negra 1 cayó al cargar y en otra
idéntica no. En un celular real lo esperable es que ni arranque (no se probó en ninguno).

**Por qué.** Con un build con símbolos y un gancho en el crecimiento de memoria se ve la pila: `Resources.Load` de un material →
`Shader::VirtualRedirectTransfer` → `ShaderBinaryData::SetData` y `ShaderLab::SubProgram`. El sombreador Lit de URP lleva 62 MB
comprimidos de variantes (los sombreadores son 157 MB de los 448 MB de contenido) y, sin límite de bloques, Unity las expande
todas en memoria al cargar el primer material.

**Arreglo.** `BuildWeb.cs` pone para WebGL bloques de variantes de 4 MB y un máximo de 4 bloques expandidos a la vez
(`-bloquemb` y `-bloques` para probar otros valores); las variantes se expanden a medida que se usan. Solo cambia el build de
navegador; escritorio queda igual.

| Momento | Antes | Ahora |
|---|---|---|
| Menú inicial | 2.013 MB | 382 MB |
| Sal Negra 1 cargada y jugando | 2.047 MB (tope) | 749 MB |

Sin diferencias a la vista en menú, modos y Sal Negra 1. No medido: el costo en tiempo de expandir variantes en caliente
(tirones al ver un material por primera vez) ni el resto de los modos.
