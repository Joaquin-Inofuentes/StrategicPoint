<!-- Informe de una tanda de solo lectura (subagente). Citas principales verificadas por sub09; ver A16.md. -->

Auditoría de solo lectura sobre HEAD afd81699 y sub31 = 1fa6f140. No corrí Unity ni el portón; todo sale de diff, lectura y dos huellas recalculadas fuera del repo.

## PARTE A: pendientes de A15 (base 2d25c99b)

**Altos**

| Id | Estado | Evidencia |
|---|---|---|
| A01-03 | SIGUE | `Docs/FASE_TOTAL/historia_campana.tsv:5`: `n2 NO_GANADO ... trabado en Resistir` |
| A01-05 | SIGUE | `historia_campana.tsv:13`: `dominio NO_GANADO`; `dda_campana.tsv` sin diff |
| A01-11 | SIGUE | `Docs/ONLINE/` sin diff |
| A02-01 | SIGUE | `TOT-INT-CABEZA/-VIENTO/-MODOS/-AVISOS`: 0 apariciones en `Assets` |
| A02-02 | SIGUE | `S/Simulacion/SimulacionTotal.cs` sin diff |
| A02-12 | SIGUE | `S/Bestiario/Catalogo.cs` sin diff |
| A02-16 | SIGUE | `rendimiento_medicion.tsv` sin diff; `linea_base.tsv:31-32` reconoce horda 87 B, olas 617 B y Dominio 303 B, que subieron |
| A02-51 | SIGUE | único lector de juego sigue siendo `S/Ambiente/Demo/Hostil.cs:76` |
| A02-66 | AVANZÓ y volvió a caducar | registro rehecho en e5c7a317 (10 de 12), pero su huella ya no es la de HEAD (ver abajo); sin punto de control |
| A02-70 | SIGUE | sin serie versionada; `ESTADO.md` solo en prosa |
| A02-71 | SIGUE | `S/Rts/Editor/ChecksCoherencia.Rts.cs` sin diff |
| A04-02 | SIGUE | `S/Rts/RtsIA.cs` sin diff en HEAD (sub31 sí lo toca) |
| A05-06 | SIGUE | sin cambios en niveles 3 a 5 ni Dominio |
| A05-08 | SIGUE | `ChecksCoherencia.TutorialesJugados.cs:14`: `{ "rts", "bandera" }` |
| A05-09 | SIGUE | `vfx_costo.tsv` sin diff |
| A06-02 | SIGUE | `S/Adaptativa/Adaptacion.cs` sin diff; apagada |
| A06-04 | SIGUE | las tres `TOT-DDA-*` siguen en `linea_base.tsv:9,11,13`; el calibrador solo ganó `-levantan` |
| A09-03 | SIGUE | `Grabador.cs` cambió por puntería; ningún clip ni registro nuevo |
| A12-01 | AVANZÓ | `Docs/FASE_TOTAL/rendimiento.md` y `sub/sub06.md:53`: 36 de 36 medidas sobre 2d25c99b, p95 bajo 16 ms; `TOT-REN-MEDIANA` roja en 16 escenas (zombi_n1 a n7 entre +78 % y +152 %). `rendimiento_medicion.tsv` sigue siendo de otro commit |

**Hallazgos nuevos de A15**

| Id | Estado | Evidencia |
|---|---|---|
| A15-01 | CERRÓ en código | sub30 integrada (4a17da6a); `S/Tropa/CaidasDeCampana.cs`, `UNI-CAIDA-*`, `PLAN_FASE_TOTAL.md:468` "HECHO". No corrí las pruebas |
| A15-02 | SIGUE | parte B; `PLAN_FASE_TOTAL.md:469` dice "A15-02 abierto" |
| A15-03 | SIGUE, ahora documentado | `linea_base.tsv:14` admite que JUSTA salió por el calibrador; la prueba sigue saturada, `dda_campana.tsv` sin diff |
| A15-04 | SIGUE | `S/Vida/Civiles/` sin diff |
| A15-05 | AVANZÓ | comentario de `TOT-HIS-CAMPANA` corregido (`:17-20`), explicaciones agregadas a BANDA y basura, "diez" eliminado, la cabecera ya no afirma una cuenta (hay 14 `coh_falla`). Falla nueva: `:36-38` rotula MEDIANA y MEDIANA-VERSIONADA como "NO MEDIDAS", y sub06 ya las midió rojas por umbral |
| A15-06 | SIGUE | `rendimiento_medicion.tsv` y las pruebas `Rendimiento*.cs` sin diff |
| A15-07 | no comprobado | `INDICE_v7.md` no está versionado en el repo |
| A15-08 | AVANZÓ | `ChecksCoherencia.SalNegra.cs` ahora mide 9,5 s y 10,5 s en tres caídas; minimapa "verificado en el ejecutable" solo en prosa (`ESTADO.md:73`); `porton.sh` y `Docs/ONLINE` sin diff |
| A15-09 | SIGUE | `ESTADO.md:101` "no está escrita"; `sub14.md:4,30` (105 y 99); `sub26.md` sin diff; `PLAN:467` Sal Negra "Pendiente de hacer"; §11 (`:279`) sin tocar |

**Registro `historia_campana.tsv`:** se rehízo en e5c7a317 (29/12 06:32), con 10 VICTORIA y 2 NO_GANADO (n2 y dominio). Las victorias son: n1, n3, n4 y n5 con "escuadra invulnerable"; moto, lancha y artillero con piloto de vehículo; vías y temporal con bot de clima; y el tutorial.

No es del código actual. Recalculé la huella con el algoritmo de `S/Historia/RecorridoDeHistoria.cs:147`: en e5c7a317 da `3bc5720b…`, igual al archivo; en HEAD da `743cad81…`. Sub30 y afd81699 tocaron Operacion, Mision, Secuencias y Tutorial después. Según `ChecksCoherencia.Historia.cs:415`, `TOT-HIS-CAMPANA` hoy no cuenta ningún capítulo. Además, ese registro es anterior a "caído 10 s en todos los modos", así que nadie jugó la campaña con la regla nueva.

## PARTE B: sub31

**Veredicto: FRENA HASTA** rejugar el registro de tipos, correr el portón completo sobre la punta fusionada con HEAD y corregir el rótulo "50 distintos". No encontré nada que rompa lo ya auditado.

**Tamaño y alcance.** 14 commits; lo propio son unas 9.000 líneas, casi todo en `S/Tropa/Tipos/`. Fuera de su carpeta toca: `S/Rts/` (RtsIA, RtsCatalogo, RtsControles, RtsOrdenes, RtsDirector), `S/Dominio/` (ComandanteIA, CatalogoDeUnidades, OfertaDeReclutamiento, DominioHud), `Combat/Projectile.cs`, `Combat/WeaponHolder.cs`, `Ai/WorldSimulationDriver.cs`, `ActivadorGoap.cs`, `SoldierClasses.cs`, `FabricaDeSoldados.cs` y `ZzGrabador`. No toca `porton.sh` ni `linea_base.tsv`. Agrega `UNI-TIPO-CRUZ 600` a `coherencia_lentas.txt`. De pruebas ajenas solo cambia `UNI-OFERTA-01` y `-04` (leí el diff: no quedan más débiles) y tres líneas de `CaidaEnPlay` para respaldar una fuente. No tiene la punta de HEAD (afd81699, 23e00762, sub06).

**Hallazgos propuestos**

1. **ALTO: el registro jugado no es del código de la rama.** `Docs/FASE_TOTAL/tipos_jugados.tsv` lleva la huella `2446c2f9…`, que es la de 4c9c21c8 (recalculada). La punta da `4bb2815c…`: 12 commits posteriores tocaron `S/Tropa`. Con `JugarTipos.Huella()` y `ChecksCoherencia.Tipos.cs:512`, `UNI-TIPO-JUGADO` tiene que estar roja en la punta y no está en la línea base. Al fusionar con HEAD la huella cambia de nuevo.
2. **ALTO: el "PORTON OK" es de 4c9c21c8.** Después hubo 8 commits propios y dos fusiones (sub30 y puntería), con dos pruebas nuevas (`UNI-TIPO-VEHICULO`, `UNI-TIPO-CAIDA`) que `sub31.md` no informa. El "647 pruebas, 13 rojas" es viejo.
3. **ALTO: el "200 de 200" de Dominio se logró ajustando el arnés.** Tras el registro, `JugarTipos.cs` cambió en 8 commits: situación fija para Desminador y Piloto, un infectado puesto enfrente en la Horda, hasta cuatro tandas y una "en calma" donde la línea común no tira (`:281,:327`). En `:349` le quita 30 % de vida al Piloto para que tire la bengala. El criterio es `HizoLoSuyo`, que mira si pasó por un estado propio, no un resultado medido. Es el patrón del bestiario en la prueba jugada.
4. **MEDIO: `UNI-TIPO-CRUZ` discrimina en gran parte por construcción.** Mide en la corrida (2450 llamadas a `BancoDeTipos.Correr`) y puede fallar. Pero 38 de 50 arenas exigen una obra con nombre propio o leen la conducta del sujeto, y esa obra solo la crea el código de ese tipo (`Hechos_Sanidad.cs`: `a.Obras("transfusion") > 0`; `Conducta_Sanidad.cs:135`). Otro tipo no puede cumplirla aunque produzca el mismo efecto. Solo 11 arenas miden únicamente efecto.
5. **MEDIO: "más exigente" es cierto en la letra, no en lo que prueba.** El historial muestra un solo retoque de arenas (a615b0b6). Al Observador se le agregó `anunciados == 3` vía `Obras("salva_artilleria")`, un sello propio. Al Vecino armado se le bajó de 6 s a 4 s y se blindó la cabeza del blanco. El mensaje del commit no dice qué tipo ajeno la cumplía. El resto de las arenas nació en un único commit de 2.800 líneas, así que no se puede saber si se ajustaron antes.
6. **MEDIO: no cumple el pedido literal.** `sub31.md` lo admite: "Animaciones: no hay 50", cinco mallas originales, el arma en mano es la común. "Distinto" significa ficha, equipo colgado y regla de decisión. `UNI-TIPO-DISTINTOS` compara fichas y la forma del texto de `Decidir`. A15-02 pasaría a parcial, no a cerrado. `PLAN:469` en la rama lo apoya en una "decisión del usuario transmitida" que el coordinador dijo no haber visto.
7. **MEDIO: cambia de fábrica a los rivales.** Uno de cada 3 reclutas del comandante de Dominio y uno de cada 4 de `RtsIA` son especialistas. Eso deja sin valor `dda_campana.tsv` (Dominio), los espejos del RTS (A02-70, A04-02) y el registro de campaña (Dominio entra en su huella). Rendimiento medido con tres pares en otra máquina, sin agregarlo a la tabla.
8. **BAJO:** conflicto textual seguro en `PLAN_FASE_TOTAL.md:469` (las dos ramas reescriben la fila). En red la conducta queda apagada. No entran en Bandera, campaña ni Sal Negra. Video "PENDIENTE".

**Dónde aparecen:** de fábrica en la tienda de Dominio y Horda, el reclutamiento del RTS y los rivales de Dominio y RTS. No es solo galería.

**Regla de caída y fábrica:** `FabricaDeSoldados` solo suma `AlcancesDelTipo` y `SoldadoDeTipo.Poner/Quitar`. `UNI-TIPO-CLASES-DE-SIEMPRE` fija las 10 clases contra `clases_base.tsv`. No vi cambios en `CaidasDeTropa` propios de sub31.

## No comprobado
- Ninguna prueba corrida: los estados rojo o verde salen de leer el código y recalcular huellas.
- Si `UNI-TIPO-CRUZ` pasa hoy y cuánto tarda.
- La fusión real: no la simulé; solo vi el conflicto de `PLAN`.
- Las 11 arenas "de efecto" una por una, y el cuerpo de las conductas.
- `coh_total 634` contra las pruebas realmente agregadas.
- `INDICE_v7.md` (A15-07).
