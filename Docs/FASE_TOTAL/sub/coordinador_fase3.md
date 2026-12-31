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

## Verificación completa (31/12, 11:32 a 12:59 UTC, sobre el código a06276ba)

| Etapa | Resultado |
|---|---|
| Compilación | 0 errores |
| Suite | exit 0 |
| Tutoriales jugados | 64 pasos OK de 64 |
| Tipos de soldado jugados | 200 OK de 200 |
| Campaña jugada entera | 12 de 12 (Dominio al 5.º intento de 6) |
| Coherencia entera | 753 OK de 765 |

Las 12 rojas son las conocidas de la línea base, con los mismos números que antes de la fase 3: `TOT-DDA-ACERCA/BANDA/CAMBIO/CONVERGE`;
`TOT-REN-BANDERA-CANTERA` 46 B, `-BANDERA-RIO` 15 B, `-BASURA-NUEVA`, `-HORDA` 2 B, `-OLAS-BESTIARIO` 160 B, `-RTS` 37 B, `-MEDIANA` y
`-MEDIANA-VERSIONADA`. Ninguna nueva: las métricas no agregaron basura por cuadro. Las 35 pruebas nuevas de la fase 3 pasan
(`MET` 13, `TOT-PAUSA` 7, `TOT-INICIO` 7 más, `TOT-CARGA` 8); el total sube de 730 a 765.

## Probado en el navegador con el zip entregado (Chromium sin GPU, 31/12)

Zip: `claude/video-final` cdae4eca, `Builds/web/sp_web.zip`, 189.272.262 bytes, sha256
`cdd5ab2026302cf5d598ec106f4eaa0eaa517eaec18001a60c16dc89d1a547b8` (código a06276ba). Capturas en `coordinador_fase3_capturas/`.

| Qué | Resultado |
|---|---|
| Pantalla inicial | Tres botones (JUGAR, CONFIGURACIONES, CRÉDITOS) y el aviso de estadísticas. Entra en 1280×720, 960×540, 1920×1080, 844×390 y 390×844 |
| JUGAR | Pregunta SÍ / NO / ATRÁS; la respuesta queda recordada (ESC cuenta como ATRÁS) y la vez siguiente va directo a los modos |
| Modos | 15 tarjetas con reacción al cursor; la marca NUEVO se va al abrir el modo |
| Mapas | Cada mapa con su récord ("SIN RÉCORD TODAVÍA"); entran directo zombis, olas, campaña, RTS, bandera, vehículos, catástrofes y MOBA (héroe y dificultad como filas de opción) |
| Carga | Boxeador con clic = puño y tecla = patada (táctil: izquierda y derecha), barra con el avance, 2,5 a 3,2 s y entra sola; golpes contados en la métrica |
| Pausa | Abre con ESC, al perder la captura del mouse y con el botón táctil; un clic fuera de los botones no recaptura el mouse; CONTINUAR cierra y recaptura; ESC vuelve un paso (controles → pausa → partida) |
| CRÉDITOS y CONFIGURACIONES | Cierran con ESC; el interruptor ESTADÍSTICAS ANÓNIMAS está en CONFIGURACIONES |
| Métricas | El juego manda a Unity (config 200, eventos 200, colecta 204 del entorno `production`). Con el interruptor apagado hay un último vaciado y después ningún envío en 90 s |
| Memoria | 382 MB en el menú; 650 a 750 MB jugando (zombis, olas, campaña, bandera); 0 caídas por memoria en unas 20 partidas abiertas |
| Excepciones | 0 en todas las corridas |

## Lo que no está bien o no se sabe

- **Nadie jugó con la mano**: ni un celular real, ni un dedo, ni un mando. El "celular" es Chromium emulado con toques simulados.
  Tampoco nadie oyó los sonidos del boxeador ni los de las transiciones.
- **Mis pruebas ensuciaron el panel de métricas**: unas 35 sesiones automáticas de hoy quedaron en `production` (se reconocen
  por `grafica` con "SwiftShader" y `memoria_mb` 314). Desde las 08:45 de Buenos Aires el guion de pruebas corta esa salida.
- No vi los eventos en el panel de Unity, solo que el servidor los acepta.
- El piloto de Dominio gana cada vez menos seguido dentro de la campaña (5.º intento de 6 en la corrida final; en un ensayo previo
  perdió los 6; jugado solo gana al 1.º o 2.º). No sé si el modo quedó más difícil para una persona.
- CONFIGURACIONES se lee chico en celular (rótulos de 8 a 9 px): no se rehízo con desplazamiento.
- Las misiones de historia pasan por su escena "Antes de la misión" (se saltea con ESC); COOPERATIVO y LEER LA LIBRETA conservan su
  pantalla propia. El pedido decía "entra directo, sin más pantallas".
- Los fundidos de victoria y derrota de cada modo compilan y tienen prueba de que avisan y terminan, pero no se vieron en pantalla.
- Con el arreglo de memoria las variantes de sombreador se expanden al usarse: puede haber un tirón la primera vez que aparece un
  material. No medido.
- Las fórmulas de puntaje por modo las eligió sub43 (el pedido no las definía); el tutorial del menú manda `partida_fin` con
  disparos y aciertos en 0; en Sal Negra clásico la caída del grupo cuenta como `jugador_muerte` y no como fin de partida.
- La pausa por pérdida de foco en el ejecutable de escritorio con una persona delante no se probó.
- Cooperativo dice "El juego por internet todavía no está disponible": el build con Photon lo arma la sesión principal aparte.
- Quedan sin corregir las 12 rojas conocidas de la línea base (adaptativa ×4 y basura por cuadro / mediana ×8).
