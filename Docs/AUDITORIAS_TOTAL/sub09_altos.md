# Los 28 altos: cuáles nota un jugador, y re-auditoría de los que otra sesión cerró

Fecha: 2026-12-30. Base leída: `claude/coord-total` `658ab210`. Autor: sesión sub09 (auditor).

**Esta sesión no corrigió código.** El coordinador pidió arreglar los altos que nota un jugador. El encargo de esta sesión, dado por el usuario, dice "no corregís código, solo escribís en `Docs/AUDITORIAS_TOTAL/`", y un mensaje entre sesiones no lo cambia. Queda hecho lo que entra en el encargo: la tabla y la re-auditoría. Por lo mismo este archivo está en `Docs/AUDITORIAS_TOTAL/` y no en `Docs/FASE_TOTAL/sub/`.

**Resumen:**

- De los 28 altos, **11 los nota un jugador**. De esos, 5 ya tienen arreglo en el código (re-auditados aquí, con reservas), 3 caen en áreas que hoy trabajan otras sesiones, 2 son contenido o decisión del usuario, y **1 es un arreglo de código acotado y libre: el salto visible del civil** (fila 1 de §1).
- Re-auditoría de los 8 que otra sesión movió: **1 confirmado, 6 arreglados con reservas, 1 sigue parcial** (§3).
- Todo es por lectura sobre `658ab210`. No corrí Unity ni jugué nada en esta pasada.

Abreviaturas: `S/` = `Assets/_Project/Scripts/`.

## 1. Los que nota un jugador, ordenados por daño

| # | Id | Qué nota el jugador | Estado hoy | Quién | Qué habría que hacer |
|---|---|---|---|---|---|
| 1 | A17-2 | En el escape del Nivel 1, el civil trabado **salta 3 m a la vista** | Sin arreglar. Código libre | **Nadie asignado** | En `S/Mision/MisionDirector.cs:683-702`: no correrlo si el jugador lo tiene en pantalla (o moverlo caminando); exigir camino de malla en vez de caer a la recta (`:689-694`); no correr a un civil caído o aturdido. Prueba que ejecute `DestrabarCivil` de verdad: hoy `TOT-MIS-CIVIL-TRABADO` solo lee el texto del fuente (`S/Mision/Editor/ChecksCoherencia.CivilTrabado.cs:56-61`) |
| 2 | A01-03 / A17-4 | Operación (Nivel 2) puede no terminarse: el piloto se traba en Resistir | Sigue. Registro vigente: `n2 NO_GANADO` | **sub32** | Es su encargo. Ojo: el registro también gana los niveles 1, 3, 4 y 5 con escuadra invulnerable |
| 3 | A02-16 / A12-01 | Tirones por basura por cuadro (olas con bestiario 617 B, Horda 87 B, RTS 53 B) | Rojas conocidas | **sub34** | Es su encargo |
| 4 | A06-02 / A06-04 | La dificultad adaptativa viene apagada y no sigue al jugador | Cuatro rojas | **sub34** | Es su encargo |
| 5 | A02-66 | Si perdés, no hay punto de control dentro de la misión (niveles) | Sin arreglar | Nadie asignado; toca `MisionDirector`, vecino de sub32 | Función nueva, no un retoque: decidir si entra |
| 6 | A01-05 | Dominio no se podía ganar | **Arreglado con reservas** (§3) | unificación | Falta: prueba que juegue; el piloto necesita hasta 6 intentos en NORMAL |
| 7 | A04-02 | La IA NORMAL del RTS no atacaba | **Arreglado con reservas** (§3) | unificación | Falta una partida de persona o piloto contra NORMAL |
| 8 | A02-70 | RTS desparejo (solo el azul mataba de un tiro) | **Arreglado con reservas** (§3) | unificación | La serie muestra que gana el lado del mapa, no el color |
| 9 | A02-51 | Los enemigos no perdían oído en el huracán | **Confirmado arreglado** (§3) | unificación | Nada |
| 10 | A15-02 / A17-6 | Los 50 tipos de soldado se mueven todos igual: no hay animaciones nuevas | Parcial | **Decisión del usuario** | Hacer animaciones es contenido, no un arreglo. El plan apoya la rebaja en una decisión que el coordinador declara no haber visto |
| 11 | A05-06 | Niveles 3 a 5 y Dominio sin contenido nuevo; bestiario apagado en Sal Negra | Parcial | **Decisión del usuario** | Contenido |
| 12 | A01-11 | Cooperativo en línea nunca jugado por personas ni por UDP | Sigue | coordinador, online | No se arregla con código aquí: hace falta red real y dos personas |

Son 12 filas porque A01-11 solo se nota si se juega en línea; lo dejo al final.

## 2. Los que no nota un jugador (declarados)

| Id | Una línea | Motivo |
|---|---|---|
| A02-01 | Faltan las pruebas `TOT-INT-CABEZA`, `-VIENTO`, `-MODOS`, `-AVISOS` | Son pruebas |
| A02-02 | MOBA, RTS, peligros y medidor no avanzan desde el paso común | Arquitectura de la suite |
| A02-12 | Ficha del bestiario sin vida, velocidad, daño ni costo | Arreglado con reservas (§3); eran datos internos |
| A02-71 | Sin prueba que juegue una partida de RTS | Arreglado con reservas (§3); es una prueba |
| A05-08 | RTS y bandera fuera del tutorial jugado | Arreglado con reservas (§3); es una prueba |
| A05-09 | Costo de efectos sin medir dibujo ni atar `S/Mil` | Medición; sin GPU no se puede cerrar |
| A09-03 | Video con modo dios en Nivel 1 y Operación | Es del video, no del juego |
| A16-01 | Línea base sin `TOT-DDA-CAMBIO` | Arreglado (A17) |
| A17-1 | `sub31.md` viejo; no declara los ajustes del arnés | Documento |
| A17-3 | `UNI-TIPO-RIVALES` no ejercita la IA del RTS | Prueba |
| A17-5 | "Suite OK" y "51 de 51" solo en un mensaje de commit | Registro |
| A17-7 | `COH-CTF-04` inestable (falla 1 de 4 corridas) | Prueba; puede frenar el portón por azar |

Con las filas dobles de §1 (A01-03/A17-4, A02-16/A12-01, A06-02/A06-04, A15-02/A17-6) suman los 28.

## 3. Re-auditoría de los 8 que otra sesión movió

`HALLAZGOS.tsv` los traía como "arreglado (Unificación, 29/12; falta re-auditar)". Detalle en `A18_datos/reauditoria_8_altos.md`.

| Id | Veredicto | Evidencia | Qué falta |
|---|---|---|---|
| A02-51 | **Confirmado arreglado** | `S/Ai/AiBrain.cs:645` pasa por `Oido.Llega`, que aplica el factor del huracán; `TOT-AMB-OIDO` mide en la corrida | Nada |
| A01-05 | Arreglado con reservas | `Docs/FASE_TOTAL/dominio_partidas.tsv`: FÁCIL 16 de 16, NORMAL 13 de 32. Registro: "dominio VICTORIA… (NORMAL, intento 2 de 6)" | `TOT-DOM-GANABLE` lee el archivo y la tabla no tiene huella de código; el piloto reintenta hasta 6 veces; DIFÍCIL sin medir |
| A02-70 | Arreglado con reservas | `S/Rts/RtsDirector.cs:91` iguala los bandos; NORMAL cobra 1,0. `Docs/FASE_TOTAL/rts_espejos.tsv`: 64 partidas, azul 31 y rojo 33 | Gana el lado del mapa (9 a 7 de un lado y del otro al invertir); 16 por celda no alcanza. La huella no cubre el código de combate |
| A04-02 | Arreglado con reservas | `S/Rts/RtsIA.cs:29`: primer ataque a 240 s y ola de 10; en las 64 partidas el rojo ataca | Son IA contra IA; sigue sin haber una persona o piloto contra NORMAL |
| A02-71 | Arreglado con reservas | `TOT-RTS-PARTIDA` juega con los controles hasta ganar | **El "jugador" cobra 1,35**: `JugarTutoriales.cs:189` crea una IA DIFÍCIL de ayudante y su constructor le sube el ingreso (`RtsIA.cs:53`), contra un rival FÁCIL (0,7). El comentario dice "sin regalos". Lee un archivo local no versionado |
| A05-08 | Arreglado con reservas | `TOT-TUT-02B` ahora es de 10 modos; RTS y bandera incluidos | Sin dato versionado ("64 de 64 pasos" es prosa); en bandera roba y anota el piloto del módulo |
| A02-12 | Arreglado con reservas | `S/Bestiario/Catalogo.cs:27-34` y `Resources/Bestiario/numeros.txt` (112 filas); `TOT-BES-FICHA` mide | Muchos tipos repiten los números de su familia; `numeros.txt` queda fuera de la huella del juez (se puede cambiar sin invalidar el 106) |
| A01-03 | **Sigue parcial** | Registro vigente: `n2 NO_GANADO… trabado en Resistir/0/SegundoPiso`, con modo dios | "Gana dos de tres" no está en datos: hay una victoria y una derrota versionadas. Lo toma sub32 |

Cuatro de las pruebas nuevas juzgan un archivo versionado y no miden en la corrida (`TOT-DOM-GANABLE`, `TOT-RTS-PARIDAD`, `TOT-RTS-RIVAL`, `TOT-HIS-CAMPANA`); la de Dominio además no ata el dato al código.

## 4. Qué no se verificó

- No corrí Unity: ni coherencia, ni suite, ni partidas.
- Las tablas de Dominio y del RTS no las regeneré.
- "Lo nota el jugador" es mi juicio leyendo el código y los hallazgos; no jugué para confirmarlo.
- Las áreas de sub32, sub33 y sub34 no las miré: están en trabajo.

## 5. Actualización del 01/01/2027: el salto del civil ya está arreglado

El usuario autorizó a esta sesión a arreglar la fila 1 de §1 (A17-2). Al traer la punta (`18a916a1f`) **el arreglo ya estaba hecho** por el coordinador (`ed21c9a2f` y `fcd2b5ade`, 30/12), así que **no cambié código**: hacerlo de nuevo habría sido duplicar.

Lo que hay ahora en `S/Mision/MisionDirector.cs:684-720` y `S/Mision/VigiaDeRezago.cs:37-59`:

- **A la vista del jugador no se lo corre:** si la cámara ve al civil o el lugar donde aparecería, solo se le repite la orden de seguir.
- **Sin camino por la malla no se lo corre:** se quitó la recta de respaldo.
- **Quieto con motivo (caído o subido a un vehículo): nada.**
- Solo se lo corre 3 m cuando está fuera de la vista y hay camino.

Comprobación mía sobre `18a916a1f`: compila (0 errores) y `TOT-MIS-CIVIL-A-LA-VISTA` y `TOT-MIS-CIVIL-TRABADO` dan OK (corrida con `-coh TOT-MIS-CIVIL`, 321 s).

**Reservas que quedan:**

- La prueba nueva ejecuta la regla y la mirada de la cámara con una cámara y una pared de verdad. La llamada desde el director se sigue comprobando leyendo el texto del fuente; `DestrabarCivil` dentro de una misión no lo ejecuta ninguna prueba.
- Si el jugador se queda mirando a un civil trabado contra un objeto, ahora solo se le repite la orden: puede seguir trabado hasta que el jugador mire a otro lado.
- No lo vi en una partida.
