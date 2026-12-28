# sub17 · historia de la campaña militar

## La campaña (12 capítulos, mismos 6 personajes)
0 Prólogo · 1 Nivel 1 · 2 **Moto** · 3 Nivel 2 · 4 **Playa de maniobras** · 5 Nivel 3 · 6 **Lancha** · 7 Nivel 4 · 8 **Ojo del temporal** ·
9 **Helicóptero** · 10 Nivel 5 · 11 El cruce. Cada uno con escena de entrada y de cierre, 2 avisos de radio (el prólogo 1) y página de diario.
- El diario tiene "JUGAR ESTE CAPITULO" (mismo `SceneLoader.Cargar` que usan los menús) y "VER EL FINAL".
- Cuatro finales, cada uno con escena propia (fondo, texto y voces distintas) tras el cierre del cruce. Dependen de las bajas de la
  escuadra (niveles 1 a 5) y de las derrotas o caídas en toda la campaña (hasta 2 / más de 2).
- Guardado: capítulo en curso y radio ya dicha; reintentar y CONTINUAR los retoman.
- Una escena queda vista al terminarla. Todo corre con segundos reales.

## Para sub16: unificar nombres en los textos de `S/Secuencias` (el guion ya usa este elenco)
| Hoy en la misión | Pasa a ser |
|---|---|
| CENTRAL (moto) | Cmte. Aldana |
| VERA (moto) | Sgto. Vega ("¡Es Vega!" en la línea del guardia) |
| GUARDIA (moto) | Tadeo Ríos |
| OCHOA (lancha) | Cmte. Aldana |
| PIÑEIRO (lancha) | Cabo Kes (maneja la lancha) |
| CAPITÁN LUNA (helicóptero) | Cmte. Aldana |
| SOSA (helicóptero) | Cabo Kes (vuela) |

Además, para que el relato coincida: la lancha persigue los **códigos de las repetidoras** (hoy "códigos del radar") y los tres camiones
llevan **el equipo de Tadeo para la antena** (hoy "turbinas de repuesto").

## Para sub21: la historia en el video (A07-13)
`-conhistoria` solo funciona en el ejecutable **con ventana, sin `-batchmode`** (en batch la historia no existe):
`StrategicPoint.x86_64 -screen-width 960 -screen-height 540 -screen-fullscreen 0 -bot <mision> -conhistoria`
(o junto con `-secuenciaauto <dir>` / `-ambauto <dir>`). Borra las marcas de "visto" al arrancar. Las escenas avanzan solas
(unos 9 s por línea); respetan `Time.captureDeltaTime`. El Nivel 1 espera además una tecla al final de su intro propia.

## Auditoría A07 (según el resumen del coordinador; el informe no estaba en la rama)
| id | estado | prueba o motivo |
|---|---|---|
| A07-01 | arreglado, salvo los nombres dentro de las misiones | Recorrido: 12/12 en orden; TOT-HIS-CAMPANA. Falta que sub16 cambie los nombres (tabla de arriba) |
| A07-03 | arreglado | TOT-HIS-CAMPANA, GUION y SALTAR; la historia en partida: `JugarCampana` |
| A07-04 | arreglado | Los avisos van por nombre de fase ("cargas", "asegurar", "huir", "tomar", "resistir"); TOT-HIS-GUION comprueba que existan |
| A07-05 | arreglado | TOT-HIS-FINALES |
| A07-13 | instrucciones dadas | Ver arriba; no probado con un ejecutable |

## Auditoría A02
| id | estado | prueba o motivo |
|---|---|---|
| A02-65 | en parte | Campaña de 12 capítulos que reúne vehículos y clima; usa las misiones existentes, no las 7 nuevas del plan §11 |
| A02-66 | arreglado | TOT-HIS-FINALES, GUARDADO y CAMPANA. "Civiles evacuados" no existe en las misiones: se usan derrotas |
| A02-67 | en parte | Sin búsqueda por cuadro; la radio sale por tiempo salvo 5 avisos por fase |
| A02-82 | arreglado | Suite exit 0 |
| A02-76 | no aplica | Efectos: sub18 |

## Cómo se prueba
- `ChecksTotal.CorrerTodos -tot TOT-HIS`, `ChecksCoherencia.CorrerTodos -coh COH-HIST`.
- En Play, la campaña entera (unos 7 min): `XVFB=1 Tools/Linux/unity_cola.sh campana -executeMethod SP.EditorTools.JugarCampana.Correr -historiaauto <carpeta>`.
  Las misiones en vehículo y las de clima las juegan sus pilotos; en las de escuadra la victoria se fuerza. Capturas: `sub17_capturas/`.

## Medido (2026-12-27)
- Con `claude/coord-total` integrada (merge 3638729c): suite exit 0. Recorrido en Play: 12/12 capítulos, 0 fallas.
- Coherencia completa: 404 OK y 4 fallas fuera de historia: TOT-BES-RESPUESTA (bestiario) y TOT-DDA-ACERCA, -BANDA y -JUSTA
  (la tabla de calibración es de otras ganancias). No se corrieron sobre `coord-total` sola. Todas las COH-HIST y TOT-HIS pasan.

## Sin verificar
- En un build del jugador (el build Linux no terminó en 2 h compilando shaders).
- El sonido no se escuchó.
- Las misiones de escuadra no se ganaron jugando. Los finales distintos de "Nadie atrás" no se vieron en Play.
- La radio no tapa el HUD: medido en 640x480; las capturas de las misiones en vehículo y clima no muestran su HUD.
- El recorrido con fotos tomadas desde la cámara de la misión cerró el Editor tres veces (fallo nativo); se quitó esa foto y no volvió a pasar.

## Archivos ajenos o compartidos
- `S/Presentation/PauseController.cs`: una línea en `Update`, para que el [Esc] que salta la escena no abra además la pausa.
- `S/Ambiente/Demo/NivelAmbiente.cs` (sub12): en `Update`, no atender teclas con una escena de historia delante ([Esc], [Enter] y [R] salían del nivel).

## Visto de paso (no es de la historia)
- `Core/SesionLog.LineaSoldado`: `MissingReferenceException` al cambiar de escena.

## A10-01 · largo de vías y temporal (decidido, implementa sub12)
- Temporal: 5 bidones y aguantar 75 s (189 s con bot, medido por sub12).
- Vías: 4 balizas, helicóptero con 1100 y segunda fase "desviar el tren de munición" (2 palancas de agujas cruzando las vías, sostener la
  cabina unos 40 s, salir por el norte). Objetivo 2-3 min; sin hacer ni medir todavía.
- Aplicado por sub12 en 306a5dcd (rama claude/sub12-clima): temporal 189 s y vías 174 s con bot (medido por sub12).
- Historia: entrada, radio y cierre de vías cuentan las palancas y la cabina. No probado junto con 306a5dcd en esta rama.
- El clip de historia entregado es anterior: si se regraba, vías dura unos 2 min más y el clip pasa de 240 s.


## A13 (A02-66): la campaña se juega, no se marca (2026-12-28, base coord-total 29d7fddc)

**Antes:** `TOT-HIS-CAMPANA` llamaba a `RegistroDeCampana.Victoria` en cada capítulo sin jugarlo, y salía verde.
`COH-HIST-04` probaba saltar en 1 escena.

**Ahora:** `JugarCampana` juega los 12 capítulos en Play, cada uno con un piloto, sin llamar a `ShowVictory` ni forzar fases, y escribe
`Docs/FASE_TOTAL/historia_campana.tsv` con una huella (MD5) del código de runtime de Historia, Niveles, Operacion, Mision, Tutorial,
Secuencias, Ambiente y Dominio. `TOT-HIS-CAMPANA` exige VICTORIA en los 12 y que la huella coincida; después comprueba el recorrido de
escenas y diario como antes. `COH-HIST-04` salta las 24 escenas de capítulo.

**Por qué no es más débil:** mantiene todo lo que comprobaba y agrega una condición que antes no existía.

**Resultado: ROJA, 10 de 12.**
| capítulo | resultado |
|---|---|
| tutorial, n1, moto, vías, n3, lancha, n4, temporal, artillero, Dominio | ganado jugando |
| n2 (Operación) | sin piloto: el único que la juega está en el grabador de video, y `S/Operacion` no la toqué |
| n5 | `PilotoDeNiveles` llega a "sostené la antena" y no la completa en el tope de 900 s |

**Límites:**
- En n1 a n5 el piloto lleva la escuadra invulnerable (igual que para medir duraciones): prueba que se puede terminar, no la dificultad.
- Los pilotos varían entre corridas: hoy el tutorial saltó un paso en una corrida de cuatro, y Dominio se perdió una vez (2847 a 4000)
  y se ganó otra.
- En la última corrida la radio de Dominio no llegó a verse en el recorrido (en las anteriores de la A07 sí).
- Cualquier cambio en esas carpetas deja la huella vieja y la prueba roja hasta volver a correr:
  `Tools/Linux/unity_cola.sh campana -nographics -executeMethod SP.EditorTools.JugarCampana.Correr -historiaauto <carpeta>` (15-20 min).
- Punto de control: lo guarda el juego (`PuntoDeControlDeNivel`, `PartidaGuardada`); la historia guarda capítulo y radio
  (`TOT-HIS-GUARDADO`). No agregué un guardado de punto de control propio.

**Archivo ajeno:** `S/Niveles/Editor/PilotoDeNiveles.cs` (sub10): dos métodos nuevos (`PasoExterno`, `SoltarPasoExterno`); no cambia el
piloto existente.

## Segunda vuelta del registro (2026-12-28, coord-total 45aa3475: tropa creada por la fábrica)
**9 de 12 ganados jugando** (`Docs/FASE_TOTAL/historia_campana.tsv`): n1, moto, n2, vías, n3, lancha, n4, temporal, artillero.
- **n2 ya se juega:** con el piloto del grabador (`Grabador.PilotarSinGrabar`), modo dios, sin saltar fases (si se traba, abandona y lo anota).
  Pasó todas las fases. Cambios en `Assets/ZzGrabador`: `Grabador.cs` (2 líneas: no grabar y no forzar) y `GrabadorHistoria.cs`.
- **tutorial (rojo):** 9 de 10 pasos con gesto real; el paso 10 'victoria' no tiene gesto automatizado y `TutorialAutoPlayer` lo marca con
  `SaltarPaso`. No lo doy por jugado. Se cierra cuando su dueña le dé un gesto a ese paso (`S/Tutorial` no la toqué).
- **n5 (rojo):** esta vez no llega a "sostené la antena": queda en la fase `tomar` de t=60 a t=840 s con transmisión 0/90, a 2,1 m en
  horizontal de `M_Antena` pero 5,6 m por DEBAJO, con 3 vivos. `PilotoDeNiveles` da por llegado al medir solo en el plano
  (`plano.magnitude <= 2.2f`), deja de caminar y nunca sube. Es del piloto, no prueba que el nivel no se pueda terminar.
- **Dominio (rojo):** la partida se jugó entera y el piloto perdió (Gana Enemy por Meta: 1367 a 4000). La radio tampoco se vio con el piloto puesto.

