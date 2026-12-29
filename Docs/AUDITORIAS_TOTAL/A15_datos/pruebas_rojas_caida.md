<!-- Informe de una tanda de solo lectura (subagente). Citas principales verificadas por sub09; ver A15.md. -->

# Auditoría de solo lectura — HEAD 2d25c99b contra ae249050

No se corrió Unity ni se tocó el repo. Todo sale de lectura de código, `git diff/show` y recálculo en Python de las tablas versionadas.

## (A) Rojas de `Docs/FASE_TOTAL/linea_base.tsv`

**Son 14 líneas `coh_falla`, no 13** (el commit 2d25c99b dice "13 rojas"). Todas tienen dueña.

| Id | Dueña | Qué mide la prueba | ¿Coincide la explicación? |
|---|---|---|---|
| TOT-DDA-CONVERGE | sub02 | Olas reales en vivo: vaivén del último tercio ≤ 0,3 y experto ≥ 0,5 (`AdaptativaReal.cs:30-34`) | Parcial. Solo nombra el vaivén; `dda.md:80` agrega "nivel final del experto 0,37" |
| TOT-DDA-ACERCA | sub02 | Lee `dda_campana.tsv`; exige reducir 40 % la distancia novato-experto | Sí. Recalculado: dominio 0,050 → −0,060; nivel3 y operación pasan |
| TOT-DDA-BANDA | sub02 | 8 de 10 partidas con vida entre 0,35 y 0,75 | **Sin comentario.** Recalculado: fallan 8 de 9 combinaciones (solo pasa operación/medio) |
| TOT-HIS-CAMPANA | sub17 | Lee `historia_campana.tsv` y exige huella igual al código (`Historia.cs:415`) | **Falsa o vieja.** Ver H1 |
| TOT-REN-BANDERA-CANTERA / -RIO, TOT-REN-RTS | sub13, sub15 | `RevisarEscena(…, true)`: p95 ≤ 16 y `gc_nuevos` = 0 | **Sin comentario.** En la tabla (258080e4) fallan por basura: 39, 42 y 53 B; el p95 está bien (6,6 / 5,0 / 12,0) |
| TOT-REN-MEDIANA | sub06 | Base contra HEAD en la misma máquina; sin `Logs/rendimiento` da "NO VERIFICADA" (`RendimientoBase.cs:40-43`) | **Sin comentario.** No dice si es roja por regresión o por no medida |
| TOT-REN-BASURA-NUEVA | sub29 | Escenas viejas con `gc_nuevos` > 0 | Sí. En la tabla: dominio 303, bruma 29, zombi_n1 a n7, nivel5, etc. |
| TOT-REN-HORDA | unificacion-opus | Ídem para horda | Sí (87 B) |
| TOT-REN-MEDIANA-VERSIONADA | sub06 | p50 fresco contra tabla; sin medición fresca da "NO VERIFICADA" (`RendimientoEmpeora.cs:48-49`) | **Falsa.** El comentario la agrupa como "basura que ya estaba"; no mide basura |
| TOT-REN-OLAS-BESTIARIO, TOT-REN-SEC-MOTO | sub29 | `gc_nuevos` = 0 | Sí (617 y 6 B) |
| VIDA-ZOM-COSTO | sub29 | Cronómetro en vivo, mediana de armado ≤ 3 ms (`VidaZombisPlan.cs:56-75`) | Sí, declarada inestable |

Otro desajuste: el comentario dice "Las **diez** que siguen" y siguen 5. Eran diez en 911e1210; salieron AMB-TEMPORAL, GALERIA-VFX, MOBA, SEC-ARTILLERO y SEC-LANCHA.

**Las que salieron de la lista**

- **TOT-DDA-JUSTA: salió porque cambió el calibrador, no la conducta.** La prueba no cambió. El comentario de la línea base lo admite ("era su calibrador").
  - Diff en `CalibracionDeEncuentros.cs`: `bool caidos = jefe == null && piloto == null;`, un `Relevar()` nuevo (el bot pasa a otro soldado vivo), `TopeDeDominio` de 600 s y victoria por `m.Ganador`.
  - Antes, en Dominio: experto 2/10 apagada y 0/10 prendida, casi todo "escuadra caida" a los 20-80 s.
  - Ahora: **los tres bots ganan 10/10 con y sin adaptativa, 4000 a ~700.** La prueba quedó saturada en Dominio y no puede fallar ahí.
- **COH-CTF-04B: salió por conducta.** La prueba conserva `CtfSequiaMaxima = 90f`; el diff de `BanderaEnPlay.cs` solo agrega un volcado de diagnóstico.
  - Cambió el juego: `PartidaDeBandera.cs` (`Tapado`, `RadioTapada = 5.5f`), `BanderaDirector.cs` (+94 líneas), `AiBrain.Vehiculos.cs` (deja el vehículo a los 4 s), más la prueba nueva COH-CTF-11.
  - Evidencia declarada en `ESTADO.md`: 20 partidas, peor espera 41 s.
  - Reserva: está en `coherencia_lentas.txt:37`, así que el portón rápido no la corre. El historial la muestra oscilando (2683efc1 sale, ef4d5f1a vuelve, 064d6ec4 sale).

## (B) ¿Pruebas más flojas?

No hay ids borrados: 596 → 621 ids literales, más los dos de CTF por constante. `porton.sh`, `HeadlessTestRunner.cs`, `ChecksCoherencia.cs`, TOT-MILJ-PICO, TOT-TUT-02B, UNI-CAMPANA-03/05 y las HOR-* previas no tienen diff.

| Prueba | Cambio | Veredicto |
|---|---|---|
| **VIDA-CIV-EMPEORA** | Ver detalle abajo | **Más floja en dos puntos** |
| TOT-DDA-CONVERGE / CAMBIO / CALMA | Las de modelo pasan a `TOT-DDA-MODELO-*`; los ids originales ahora miden olas reales | Más fuerte |
| TOT-DDA-JUSTA / ACERCA / BANDA | Código igual; cambiaron el calibrador y la tabla | JUSTA saturada en Dominio (H2) |
| TOT-BES-JUEZ / CONTEO | Lee `juez2.txt` (106 de 112; antes 110); mínimo 101 igual; agrega huella de la mecánica | Igual o más fuerte; sigue leyendo archivo |
| TOT-VFX-COSTO | Tope 0,5 ms igual; la guarda sube de 5 % a 90 % de cuadros con partículas. `MedirVfxPares` agrega carga fija y hace invulnerables a los enemigos de Operación | Más exigente; mide carga sintética, no la partida pelada |
| TOT-HIS-CAMPANA | Prueba igual; cambió el piloto (`PilotoDeNiveles.cs`: rodeo, altura en N5) | Tutorial y N5 pasaron a VICTORIA en parte por el piloto, con escuadra invulnerable |
| TOT-REN-* | `Nuevos` suma Vida, Mil, Galerias, Campana, Tropa y Horda | Más fuerte |
| COH-CTF-04 / 04B | Sin cambio de umbral | Igual |
| BusquedasGlobales | Tres excepciones pasan a una | Más fuerte |

**VIDA-CIV-EMPEORA, exacto** (`VidaCivilesRendimiento.cs`). Los umbrales `EmpeoraMaximo = 1.15` y `P95DeCiviles = 16.0` no cambiaron.

- Antes: ≥ 3 filas con y sin; mediana con ≤ 1,15 × sin; **máximo** de p95 con ≤ 16; y la cláusula "no empeoró", que fallaba si el `ms_p50` de la tabla versionada superaba 1,15 × la mediana anotada.
- Ahora: ≥ 6 pares por `pasada`; misma razón de 1,15; p95 como **mediana** de las pasadas (antes máximo; `sub25.md:60` lo admite: "más floja en un punto"); p95 de la fila de la tabla ≤ 16; y `CivParesAlDia`, que falla si `Vida/Civiles` cambió desde el commit medido.
- **La cláusula "no empeoró" ya no existe y no puede fallar.** El título perdió "y no empeoran". El comentario la delega en TOT-REN-MEDIANA-VERSIONADA, que está en la línea base como roja conocida y da "NO VERIFICADA" sin medición fresca. Hoy nada verde cuida esa deriva.
- Contexto: en 696fb51b estaba roja por +15,3 %. Después se bajó Operación de 24 a 12 civiles (339a36c4) y se cambió la prueba (b62b699b).
- Con los pares vigentes pasa: gameplay 3,15 contra 3,22; operación 7,55 contra 8,38 (p95 mediana 11,45, máximo 12,88).

**Nuevas (25):** COH-CTF-11, COH-DES-VIGILANTE, COH-REN-VERSIONADA, HOR-AGARRE-01, HOR-RED-01, SAL-A-PIE-01, SAL-AYUDANTE-01, SAL-CAIDA-01, SAL-COMPANEROS-01, SAL-ESCUADRA-01, SAL-MANDO-01, SAL-MINIMAPA-01, SAL-RED-01, SAL-SISTEMAS-01, TOT-DDA-MODELO-CALMA / -CAMBIO / -CONVERGE, TOT-REN-BASURA-NUEVA, TOT-REN-HORDA, TOT-REN-MEDIANA-VERSIONADA, TOT-VFX-PRECALENTADO, UNI-MONSTRUOS-01, UNI-RESERVA-01, UNI-RESERVA-02, UNI-SIN-SALTOS-01.

| Nueva | ¿Mide conducta y puede fallar? |
|---|---|
| SAL-SISTEMAS-01 / SAL-ESCUADRA-01 | Sí (prefab, registro, daño). Pero arma su propio `Reparto` en la prueba (`SalNegra.cs:33-45`), no el de `SalNegraDirector` |
| SAL-CAIDA-01 | Sí: caer, desangre, auxilio, muerte a la tercera. Confirma regla propia, no la de 10 s |
| HOR-AGARRE-01 / HOR-RED-01 | Sí, con `HordaDirector` real y `Tick` |
| UNI-RESERVA-01 / -02 | Sí, fuertes: ensucian, reciclan y comparan campo por campo contra un testigo |
| UNI-MONSTRUOS-01 | Sí: monta la misión, cuenta los salidos encendido y apagado, y la distancia |
| COH-DES-VIGILANTE | Sí, pero en modo edición |
| Supervivientes entre escenas | `PruebaDeSupervivientes` es herramienta de Play, sin `[Coherencia]`; `porton.sh` no la llama. Igual `PartidaDeSalNegra` |
| SAL-MINIMAPA-01 | Solo existencia de recursos |

## (C) "Caído 10 s y muerte" en todos los modos

`PLAN_FASE_TOTAL.md:468` (§19), literal: «Caído 10 s y muerte definitiva | Rige en **todos** los modos, no solo en Dominio, bandera y RTS (el usuario ya lo había pedido). **Pendiente de hacer** en campaña, niveles, Operación y La Libreta.»

`new CaidasDeTropa` aparece solo en `DominioDirector.cs:327` y `RtsDirector.cs:83`. `SegundosCaido = 10f` está en `CaidasDeTropa.cs:11`. No hay interruptor.

| Modo | ¿Rige? | Evidencia |
|---|---|---|
| Dominio | Sí | `DominioDirector.cs:592` `Caidas.Caer(s)`, `:438` `Tick` |
| Bandera | Sí | Hereda; `BanderaDirector.cs:215` |
| Horda | Sí | `HordaDirector : DominioDirector`, `:166` `TickPartida`. Ninguna HOR-* lo prueba |
| RTS | Sí | `RtsDirector.cs:83,193`; `RtsOrdenes.cs:237` |
| La Libreta | **No** | `DirectorDeMision : DirectorDeNivelBase`, sin `CaidasDeTropa` |
| Niveles viejos | **No** | `MisionDirector : MonoBehaviour`, sin referencia |
| Operación | **No** | Sin referencia |
| Sal Negra nueva | **No**, regla propia | `SupervivienteZombi.Soldado.cs:92-99`; `ZOMBI.md:30`: "45 s… no los 10 s" |

Los documentos coinciden con el código. `ESTADO.md:26`: «Rige **solo** en Dominio, Bandera y RTS… En La Libreta, los niveles y Operación el caído espera sin límite». Omite Horda, donde sí rige. Lo que no coincide es el mensaje de aa926f88: "caido en todos los modos". Las UNI-CAIDA-01 a 04 cubren solo Dominio, Bandera y RTS.

**`FabricaDeSoldados.Clonar` no aplica ficha** (`FabricaDeSoldados.cs:77-87`): hace `Instantiate`, nombre, `SetActive` y `Creados++`. No pone clase, arsenal ni vida de catálogo. Lo usan Operación (10 sitios), `HelicopteroEnemigo.cs:235`, `TutorialManager.cs:1370,1594` y `MisionDirector.cs:288`.

Soldados fuera de la fábrica:
- `OperacionDirector.Plaza.cs:78`, `.Mando.cs:349` y `.Mansion.cs:482` (`Instantiate(prefabsDeMiliciano…)`).
- `OperacionDirector.Resistir.cs:103` (la plantilla).
- `Ai/Goap/DemoGoap.cs:84` y `Simulacion/SimulacionBatallaBootstrap.cs:68`.
- `Galerias/ExhibidoresMil.cs:205` (`AddComponent<Soldier>`).

## Hallazgos propuestos

| Id | Grav. | Evidencia | Se esperaba | Hay | Dueña |
|---|---|---|---|---|---|
| H1 | A | `linea_base.tsv:11-12`; `historia_campana.tsv` | Comentario igual al registro versionado | Dice "9 de 12 (sin ganar: tutorial, n5 y dominio)". El registro tiene 10 VICTORIA; sin ganar **n2** y dominio. Además su huella `bf64f02d…` no coincide con la que recalculé (`3bc5720b…`), así que la prueba fallaría por "otra version del codigo" con los 12 sin ganar | sub17 / coordinador |
| H2 | A | `CalibracionDeEncuentros.cs` (diff); `dda_campana.tsv` | JUSTA sale por conducta, o la prueba discrimina | Salió por cambio de calibrador; en Dominio 60/60 victorias, no puede fallar | sub02 |
| H3 | A | `VidaCivilesRendimiento.cs:8-15,50` | "No empeoró" verificable | Cláusula quitada; su reemplazo es roja conocida y "NO VERIFICADA"; p95 de máximo a mediana | sub25 / sub06 |
| H4 | A | `PLAN:468`; `DominioDirector.cs:327`; `RtsDirector.cs:83`; aa926f88 | Caído 10 s en todos los modos | Solo Dominio, Bandera, Horda y RTS; el mensaje de commit dice lo contrario | unificacion-opus |
| H5 | M | `linea_base.tsv:17-24` | Explicación cierta por roja | MEDIANA-VERSIONADA rotulada como basura; "diez" son 5; 14 rojas y no 13; BANDA, BANDERA-*, RTS y MEDIANA sin motivo | coordinador |
| H6 | M | `FabricaDeSoldados.cs:77-87` y sitios listados | Un soldado para todos los modos | `Clonar` no aplica ficha; 7 sitios instancian fuera | unificacion-opus |
| H7 | M | `RendimientoBase.cs:40`; `RendimientoEmpeora.cs:48` | Rojas por umbral no alcanzado | Dos rojas pueden ser solo "NO VERIFICADA": la línea base no distingue no medido de regresión | sub06 |
| H8 | b | `SalNegra.cs:33-45`; `porton.sh` | Sal Negra y supervivientes cuidados en el portón | Las SAL-* usan un reparto propio; las partidas en Play y `PruebaDeSupervivientes` quedan fuera | unificacion-opus / sub10 |
| H9 | b | `coherencia_lentas.txt:36-37` | La salida de CTF-04B sostenida por el portón | Solo corre en la corrida completa | coordinador |

## No comprobado

- No corrí ninguna prueba. El rojo o verde real en HEAD queda inferido de código y datos.
- La huella de H1 la recalculé en Python imitando `RecorridoDeHistoria.Huella()`, no en Unity.
- CONVERGE y VIDA-ZOM-COSTO se miden en vivo: no tengo sus valores actuales.
- Si existe `Logs/rendimiento` fresco en la máquina del coordinador (decide H7).
- Las 20 partidas de CTF-04B y los números de `ESTADO.md` y `ZOMBI.md`.
- No abrí `PartidaDeSalNegra.cs`, `Escenarios.Nuevos.cs`, `KitDePlano.cs` ni `MinimapaHorneado.cs`, ni el diff completo de `BanderaDirector.cs`.
- Si los `Instantiate` de `HelicopteroEnemigo.cs:86,108` crean tropa o helicóptero.

Script auxiliar mío, fuera del repo: /tmp/claude-0/s/093582578074/scratchpad/dda.py
