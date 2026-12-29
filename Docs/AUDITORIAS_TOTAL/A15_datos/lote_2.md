<!-- Informe de una tanda de solo lectura (subagente). Citas principales verificadas por sub09; ver A15.md. -->

## Lote 2: re-estado de 12 altos (HEAD 2d25c99b, base ae249050)

Solo lectura, sin correr Unity. Los "verdes" de pruebas vienen del mensaje del commit `2d25c99b` ("coherencia completa 618 OK y 13 fallas", "tutoriales jugados 51 de 51"), que es prosa del coordinador: no hay registro versionado de esa corrida.

| id | Estado propuesto | Evidencia | Qué falta | Dueña |
|---|---|---|---|---|
| A02-71 | PARCIAL (avanzó) | Bandera: `COH-CTF-04B` (20 partidas reales en Play) salió de `linea_base.tsv` en `064d6ec4`, con tres causas arregladas (`0a39feaf`, `2307e9c8`) y `COH-CTF-11` nueva. RTS: `ChecksCoherencia.Rts.cs:122,137` sigue con `b.Chatarra = 2000` y `TakeDamage(999999, -1)`; sin commits en `Rts/Editor` | Prueba que juegue una partida de RTS. `COH-CTF-06` no cambió. Las "20 y 40 partidas" de bandera solo están en prosa (`UNIFICACION/ESTADO.md:77-81`) | unificación (sub15, sub13) |
| A04-02 | PARCIAL (sin cambio) | `RtsIA.cs` sin commits. `sub15.md:46`: "A04-02 NO cierra". `ESTADO.md:59`: "azul 17 y rojo 8 en 25 partidas… sigue inclinado" | Causa, prueba y datos crudos (las 25 partidas son prosa); partida de persona contra NORMAL | unificación (sub15) |
| A05-06 | PARCIAL (avanzó) | `GenteDeNivel.cs:16` `DeFabrica = { "SC_Operacion", "SC_Gameplay" }`; `:32` `CuantosEn… ? 12 : Cuantos`. Pares `sub25_datos/rendimiento_pares.tsv` (`# commit b62b699b`, 6+6 por nivel; Civiles sin cambios desde entonces). `Resources/Campana/Monstruos.txt`: infectados por datos en La Libreta, acto 2 apagado, con `UNI-MONSTRUOS-01` | Nivel 1 tiene 24 civiles, no 12 (solo Operación baja). Nivel 3 sigue fuera ("mediana +29 %"). Bestiario en Sal Negra "Apagado de fabrica" (`BestiarioEnCampana.cs:6`). Nada nuevo en `S/Niveles`, `S/Operacion`, `S/Dominio`. Tornado, tren y helicóptero siguen en sus demos | sub20, sub25 |
| A05-08 | PARCIAL (sin cambio) | `ChecksCoherencia.TutorialesJugados.cs:14` `TutDeLaUnificacion = { "rts", "bandera" }`; `:32` "(8 modos; rts y bandera: unificacion)". El 51 de 51 son esos 8 modos | Sumar RTS y bandera. `sub07_jugado.tsv` (63 filas, las incluye) es de `1cdfc600`, 27-12 | unificación; sub07 |
| A05-09 | PARCIAL (avanzó) | `vfx_costo.tsv`: 4 filas de `669d748d`, 300 pares en partida real, con `operacion con_mil`. `ChecksCoherencia.Vfx.cs:505-512` exige commit con `S/Vfx` idéntico, p95 ≤ +0,5, IC95 ≤ 0,5 y 90 % de cuadros con partículas. Comprobé que `S/Vfx` y `S/Mil` no cambiaron desde `669d748d` | `VfxIgualA` solo ata `S/Vfx`, no `S/Mil`. Sin dibujo ("CPU sin dibujo, no dice nada de GPU") y sin decisión escrita que lo cierre | sub18 |
| A06-02 | PARCIAL (avanzó) | `dda_campana.tsv` remedido: 180 partidas sobre `75ece57f` (`cca6697b`). Novato en Nivel 3: 0/10 → 7/10; Operación 8/10 → 10/10. Sigue apagada (`Adaptacion.cs:21` `GetInt(Clave, 0)`) | `TOT-DDA-ACERCA` volvió a roja por Dominio (`dda.md:62`, 0,05 → −0,06). El caso original (novato en zombi z1) no se remidió. `dda.md` admite ruido: "el resultado puede ser optimista" | sub02 |
| A06-04 | PARCIAL (avanzó) | JUSTA salió de la línea base. CONVERGE, CAMBIO y CALMA ahora sobre olas reales (`ChecksCoherencia.AdaptativaReal.cs`). `linea_base.tsv`: rojas `TOT-DDA-CONVERGE`, `-ACERCA`, `-BANDA` | Tres rojas. BANDA: 8 de 9 celdas no llegan a 8/10. CONVERGE: oscilación 0,45 / 1,05 / 0,45 | sub02 |
| A07-02 | ARREGLADO CON RESERVAS | `conteo.txt`: `distintos=106 total=112`, D3=0. Ninguna `TOT-BES-*` en `linea_base.tsv` | `sub14.md:4,30` sigue diciendo "105 de 112" y "99"; la nota vigente es `sub28.md`. Hereda las reservas de A13-01 | sub14 |
| A09-02 | ARREGLADO CON RESERVAS | `Grabador.cs:118-119` `case "n2": case "operacion": case "vidaani"…; default: return null;`; `:142-147` `Log("ERROR: modo desconocido…")` y `Debug.LogError`, cierra sin cargar nivel (`b3d87699`) | Sin prueba. `Cerrar()` graba igual 8 s y sale con `Application.Quit()` sin código de error. No se regrabó un clip que lo muestre | sub21 |
| A09-03 | PARCIAL (sin cambio) | `git diff --stat ae249050 HEAD -- Video`: vacío. `historia_campana.tsv`: n1, n3, n4 y n5 "VICTORIA piloto de niveles (escuadra invulnerable)"; n2 "NO_GANADO piloto del grabador (modo dios), trabado en Resistir/0/PrimerPiso" (antes VICTORIA) | Datos de Nivel 4 sin modo dios; Nivel 1 y Operación sin modo dios. En el registro, Operación retrocede | sub10, sub21 |
| A12-01 | PARCIAL (avanzó) | `rendimiento_medicion.tsv:1` `# commit 258080e4 · 2026-12-29 02:18 UTC`, 45 filas. Un commit para toda la tabla, sin commit por fila. `258080e4` tiene los mismos `Assets` que `57d5ef12` | HEAD difiere de lo medido en 13 archivos de `Assets` (110 líneas). Las `TOT-REN-<escena>` leen la tabla sin validar commit (`RendimientoTotal.cs:39-48`); solo `-MEDIANA` y `-MEDIANA-VERSIONADA` lo exigen, y están rojas. Tabla armada "en tres corridas" por caídas. Rojas: `TOT-REN-RTS`, `-BANDERA-*`, `-HORDA`, `-OLAS-BESTIARIO`, `-SEC-MOTO`, `-BASURA-NUEVA` | sub06, sub27, sub29 |
| A13-01 | ARREGLADO CON RESERVAS | Ver sección siguiente | Ver reservas | sub14, sub28 |

**Reserva de soldados (sub27):** existe y está enganchada (`RtsDirector.cs`, `ReservaDeSoldados.Precalentar(…, 32, …)`). `sub27.md`: "las tres siguen rojas"; la tabla da `rts` 53 B, banderas 42 y 39 B. `UNIFICACION/ESTADO.md:95` todavía dice que la reserva "no está escrita": quedó viejo.

## Segundo juez del bestiario

Cronología (28-12, UTC):

| Hash | Hora | Sesión | Qué |
|---|---|---|---|
| `be3a8816` | 12:56:45 | …JmbVYPt57oRAKep7n (dueña) | Último cambio de mecánica en `enemigos.txt` |
| `c9c512fd` | 14:10:26 | …JqJkAtSqHHLeTJugL | Conteo 110 (primer juez); no toca fichas |
| `b3d87699` | 15:48:06 | coordinación | Commit de catálogo medido |
| `8086ac6e` | 15:54:26 | …LWt2DbQraEf83Md7f (sub28) | Fija la arena (`Juez2`) |
| `1a548a48` | 16:05:16 | sub28 | Solo el `.meta` |
| `9059ccc8` | 16:07:08 | sub28 | `juez2.txt` (106) y detalle de las 6 |
| `4f4c0081` | 16:28:18 | …MfWDb1aKDgvDPzm5F (coord.) | Integra |
| `c2e887cf` | 16:33:28 | sub28 | Conteo oficial 106, 9 lemas, `TOT-BES-JUEZ` nueva |
| `092f54d6` | 17:21:17 | coord. | Integra |

- **Arena fijada después del último cambio de catálogo: sí.** El sha256 de `enemigos.txt` es `76457fc0…` en ae249050, b3d87699, 8086ac6e y 9059ccc8, igual a `catalogo_sha256` de `juez2.txt`. El árbol medido es b3d87699 más solo el archivo del juez.
- **El catálogo cambió después solo en el lema.** `c2e887cf` toca 9 filas. Recalculé la huella sin la última columna en b3d87699 y en HEAD: `d808fd28…` en ambos, igual a `MecanicaMedida` (`BestiarioJuez2.cs:31`).
- **Sorteo reproducible: sí.** Corrí el script de `sub28.md` y da 7 / 13 / 16,5, lado −1, semilla 4918, pilar 2,5/5, barrera −1/7,5.
- **Una sola medición: no demostrable.** Hay un único dato versionado y el código se niega si el archivo existe (`:88` "se mide una sola vez"), pero git no ve corridas sin commit. Pasaron 13 minutos entre fijar y publicar; el "humo" declarado usa la arena de selección (`:76`).
- **Detalle publicado antes de terminar un ajuste: no.** Se publicó con el catálogo congelado desde 3 horas antes y no hubo cambio de mecánica posterior.
- **`TOT-BES-JUEZ` lee archivo, no mide** (`:44-66`). Puede fallar: por arena, huella de mecánica, totales, coincidencia con `conteo.txt` o menos de 101. Ata el dato a las casillas, no al código.
- **El código de combate sí cambió después de medir:** `InfectadoDeBestiario.cs:359` (`Solido(!si)`) y `Zombis/*` entraron con `aa926f88` (29-12 00:34). Eso solo lo cubre `TOT-BES-CONTEO`, que mide en vivo en la arena `Juez2` y compara con `conteo.txt` (`BestiarioTotal.cs:350-380`). Es lenta y no figura roja en la línea base.
- **Criterios D1–D4 sin cambios desde ae249050:** el diff de `BestiarioTotal.cs` son dos líneas `Juez` → `Juez2` y un comentario; el mínimo sigue en 101.
- **Reservas de fondo:** una arena y una semilla (el número fue 87, 101, 110 y 106 según la arena); es "distinto según un bot"; la arena ya está gastada; mismos rangos de 3 a 18 m que las de selección.

**A14-01: ARREGLADO CON RESERVAS.** Midió al final y publicó después; la unicidad de la corrida no es verificable.

**A14-02: SIGUE.** `sub26.md` no cambió: sigue declarando 30 rehechos y una corrida. Ya no afecta al número oficial.

**A14-03: PARCIAL (avanzó).** Lemas corregidos:
- `nube`: "Se te tira encima arrastrando hilos de sal".
- `viuda`: "Carga la marca roja en un caparazon lleno de seda".
- `bombardero`: "Duerme sobre sus sacos hasta que alguien lo despierta".
- `volador`: "Excava bajo tus pies y te tira el techo encima".
- `babosa`: "Al reventar deja el piso hecho un charco".
- Además `enfermera`, `medusa`, `carbon` y `mimo`.
- `colgajo` y `sauce` quedan sin cambio, con justificación escrita (`Parpadea`; `Iman`).

Falta: el nombre "Dinamitero"; la búsqueda automática sigue sin tocar el lema; la distinción entre familias (pares a 2 casillas, `Onda`) no se tocó.

**A14-04: ARREGLADO CON RESERVAS.** Hay huella de mecánica y sorteo con semilla. No ata el código, y la arena es de la misma familia de rangos.
