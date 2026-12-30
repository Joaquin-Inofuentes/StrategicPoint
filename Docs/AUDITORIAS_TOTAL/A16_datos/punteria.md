<!-- Informe de una tanda de solo lectura (subagente). Citas principales verificadas por sub09; ver A16.md. -->

# Auditoría "puntería errática" (533ea720, 18240cd1, 23e00762, afd81699) — solo lectura, nada ejecutado

## Hallazgo principal
**TOT-DDA-CAMBIO no está en `Docs/FASE_TOTAL/linea_base.tsv`** (solo figuran CONVERGE, ACERCA y BANDA, líneas 9-13). La nota (`coordinador_punteria.md:54-58`) dice "Queda roja en la línea base junto a las otras tres" y el commit afd81699 dice "queda roja": afd81699 no toca `linea_base.tsv` (`git show --stat`). Si de verdad sale roja, `porton.sh:141` da `roja no listada: TOT-DDA-CAMBIO` y el portón falla. O la nota es falsa o el portón de HEAD está roto.

## Tabla de cambios en pruebas

| Archivo:línea | Antes → después | Declarado | Veredicto |
|---|---|---|---|
| `S/Tutorial/Modos/Editor/JugarTutoriales.cs:266-282` | `Pilotar` 1 vez + `s.Paso(c, Dt*0.5f)` ×2 → 3 decisiones + `s.Paso(c, Dt/3)` por cuadro. Mismo tiempo simulado, mismos forzados de `i==0`/`i==1` | sí | Más fácil de pasar (piloto 3 veces más ágil). Razonable: iguala el ritmo de las demás pruebas (`DtSec = 1/30`, `ChecksCoherencia.Secuencias.cs:14`). No saltea pasos. |
| `S/Secuencias/Secuencia.cs:652-653` (juego) | daño enemigo × `Alivio` (hasta 0,5) | sí | Afloja toda prueba de secuencia donde haya 3 o más caídas seguidas, incluido TOT-TUT-02B con semilla sorteada. |
| `S/Zombis/Red/Editor/ChecksCoherencia.RedTotal.cs:177`, `RedVuelta3.cs:213`, `Red/PruebaEnDosProcesos.cs:131` | `.Comando(dt, false)` → `.Comando(dt, n.Lider() == s)` | sí | Más floja en un punto: antes un líder muerto ponía la prueba en rojo; ahora el bot-persona juega de líder ideal. "Agrega un caso" es cierto solo si el líder cae en esa semilla. |
| `S/Zombis/Red/Editor/ChecksCoherencia.RedLider.cs` (nueva) | — | sí | Débil: solo busca texto en el código fuente (`codigo.Contains(...)`); no simula un líder caído. |
| `S/Zombis/Editor/ChecksCoherencia.PunteriaDeBot.cs` (23e00762) | se quita el bloque 3 (error sostenido, incluido "el bot quedó más preciso que antes") | sí | Coherente con la vuelta atrás. La parte 1 prueba `Desplaza()` con números sintéticos y la 3 es grep de fuente: ningún bot real mirando. |
| `S/Secuencias/Editor/ChecksCoherencia.SecuenciasRacha.cs:74` (nueva) | "pasa limpio" acepta `caidas > 1` como falla, o sea tolera 1 caída | NO (la nota dice "sin caer") | Tolerancia chica sin declarar. |
| `SecuenciasRacha.cs:56-57` | exige `termina` y `caidas >= 2` | sí | Puede fallar si se quita el alivio, pero no corre la referencia sin alivio en la misma prueba (a diferencia de GRAB y ZOM, que sí plantan la regla vieja). |
| `linea_base.tsv` | `coh_total` 631 → 633 → 634; afd81699 suma 3 pruebas y no lo sube a 637 | NO | Inocuo para el portón (solo falla si baja, `porton.sh:155`), pero la base no se regeneró tras afd81699. |
| `ZombisN1.cs:94-106`, `SalNegra.cs:113-147`, `Reserva.cs`, `ChecksCoherencia.cs:86-109` (5520924c, sub30) | regla "muere a la tercera caída" → "10 s y muere" | declarado en comentarios del código; fuera del tema puntería | Distinta, no más floja (ahora mide tiempos). |
| `coherencia_lentas.txt`, `porton.sh`, `HeadlessTestRunner` | sin cambios entre 2d25c99b y HEAD | — | igual |

No encontré umbrales bajados, `return` tempranos ni casos movidos a lentas en los 4 commits.

## Alivio por racha (`Secuencia.cs:90-96, 411, 431, 652-653`)
- **Qué hace**: multiplica el daño de los tiros enemigos, al jugador y al escoltado, por `max(0,5; 0,85^(seguidas−2))`. No da vida ni saltea tramo.
- **Cuánto**: tercera caída ×0,85, cuarta ×0,72, quinta ×0,61, sexta ×0,52, séptima en adelante ×0,5. Tiene tope.
- **Reinicio**: solo al pasar un punto de control (`:411`). No usa PlayerPrefs; vive en la instancia y no persiste entre sesiones.
- **Qué no alivia**: los `Herir` directos (`MisionArtillero.cs:377` con 34 fijo, mina de la lancha `:340`, tornado y obstáculos de la moto `:236, :323`).
- **Qué cuenta para la racha**: cualquier caída, sea cual sea el motivo. Estrellarse con la moto tres veces abarata los tiros enemigos.
- **Abuso**: posible muriendo a propósito (2,5 s por caída), con ganancia limitada al 50 % y solo en ese tramo.
- **Visibilidad e interruptor**: no se avisa (el cartel de `Caer` no cambió, no hay HUD) y no tiene interruptor ni opción.
- **Adaptativa**: se multiplica con `Adaptacion.Dano` en la misma línea, y `MedibleSecuencia` ya alimenta `Caidas` al medidor. Con la adaptativa prendida hay doble ayuda por la misma señal (piso combinado sin acotar). Con la adaptativa apagada de fábrica, el alivio es de hecho una dificultad adaptativa siempre encendida en vehículos, lo que contradice "apagada de fábrica".
- **Pruebas afectadas**: los pilotos de `historia_campana.tsv` (moto, lancha, artillero `caidas=0`) y la semilla 1234 no llegan a 3 caídas, así que no cambian. Las TOT-DDA de olas no pasan por `Secuencia`.
- **Cobertura**: TOT-SEC-RACHA cubre fórmula y semilla dura. No cubre la interacción con la adaptativa, las caídas por causa no enemiga ni moto y lancha.

## PunteriaDelPiloto / PunteriaDeBot
- **`PunteriaDelPiloto`** (`Assets/ZzGrabador/`): histéresis de elección de blanco (60 % de distancia, 0,75 s sin línea, combate 22/28 m). No modela error angular ni semilla; es determinista. Solo lo usa `Grabador.cs`, el piloto de grabación. Además el piloto "ya no dispara mientras camina" y con `-sindios` no elige a más de 30 m: cambia lo grabado, no el juego.
- **`PunteriaDeBot`** (`S/Zombis/`): solo queda `Umbral`/`Desplaza` (70 %). Sin azar propio; el error por cuadro sigue saliendo de `azar` del bot.
- **Dónde se usa**: en el juego real. `BotZombi` (`NivelZombi.cs:212`, compañeros y líder automático) y `BotDeOlas` (`ArenaDeOlas`), además de las pruebas de red y los calibradores de la adaptativa (`AdaptativaBots.cs:119`).
- **Vara movida**: el blanco firme cambia todas las partidas automáticas de olas y Sal Negra (la nota lo admite: "la pelea sale distinta"). `dda_campana.tsv` (último commit cca6697b), `dda.md:78` ("0,51 → −0,28") y los números citados en `linea_base.tsv` (48 de 90; 0,050 → −0,060) son de los bots viejos. No se re-midieron y no son comparables.
- Que sostener el error 0,3 s con igual amplitud volteara COH-BES-16 y TOT-DDA-ESTABLE muestra que esas pruebas dependen de una sola trayectoria de semilla.

## TOT-DDA-CAMBIO
- **Qué mide**: una partida, semilla 100 (`AdaptativaReal.cs:41`): experto pasa a novato en la ola 6; pide `fuerte >= 0,4`, `fin <= −0,2` y sin salto brusco.
- **Umbral**: no cambió; el archivo no se toca desde 29bcbb06.
- **Las 20 semillas**: no están versionadas. No hay tabla, registro, script ni argumento para correrlas (`JugarOlas` lleva el 100 fijo). "8 de 20 con viejos y nuevos", "0,00 / −0,02", "7,8 olas" figuran solo en la nota y en el mensaje del commit; no son reproducibles desde el repo.
- **Ruido o defecto**: si el dato es cierto, es un defecto real y no ruido. Nivel final medio ≈ 0,00 contra −0,2 pedido y 40 % de aciertos quiere decir que la adaptativa no sigue el cambio. El argumento es honesto como diagnóstico (estaba verde por la semilla).
- **Proceso**: no es honesto. La prueba sigue midiendo una sola semilla, la roja no está en la línea base aunque la nota diga que sí, no tiene dueña ni comentario, y `dda.md:78` sigue diciendo "pasa".

## Hallazgos propuestos
1. **ALTO** — `linea_base.tsv` sin TOT-DDA-CAMBIO; `coordinador_punteria.md:57-58` afirma lo contrario. Lo demuestra `porton.sh:141`.
2. **ALTO** — Evidencia de las 20 semillas no versionada ni reproducible; la prueba sigue en una semilla (`AdaptativaReal.cs:41`). Falta una prueba multi-semilla o el TSV.
3. **MEDIO** — Alivio por racha: ayuda adaptativa encubierta, siempre encendida, sin aviso ni interruptor; se apila con `Adaptacion.Dano` (`Secuencia.cs:652-653`). Falta prueba con la adaptativa prendida y una decisión de diseño explícita.
4. **MEDIO** — La racha cuenta caídas de cualquier causa, pero solo alivia tiros (`Secuencia.cs:431` contra `MisionArtillero.cs:377`, `MisionMoto.cs:323`). Es abusable y es inútil si el tramo mata por obstáculos. Sin prueba.
5. **MEDIO** — Datos de la adaptativa (`dda_campana.tsv`, `dda.md`, comentarios de la línea base) obsoletos tras el blanco firme; sin re-medición.
6. **MEDIO** — TOT-RED-LIDER y la parte 3 de ZOM-PUNTERIA-01 son grep de código fuente. El relevo del líder no tiene prueba determinista: falta forzar la caída del líder en una corrida de red.
7. **BAJO** — TOT-TUT-VEHICULO-RITMO tolera 1 caída (`SecuenciasRacha.cs:74`); la nota dice "sin caer".
8. **BAJO** — El tutorial jugado de vehículos sigue sorteando la semilla, así que TOT-TUT-02B sigue siendo no determinista; el alivio ahora tapa semillas duras en vez de exponerlas.
9. **BAJO** — `coh_total` 634 desactualizado (deberían ser 637).
10. **BAJO** — La huella de `historia_campana.tsv` (`3bc5720b…`) probablemente quedó inválida por estos cambios; TOT-HIS-CAMPANA ya está en la base como roja y lo oculta.

## No comprobado
- No corrí Unity. No verifiqué si TOT-DDA-CAMBIO sale roja o verde en HEAD (los `Logs/` locales son del 27 al 29/12 a las 05:43, anteriores a estos commits, y ahí da OK).
- Tampoco verifiqué el 8 de 20, ni que el piloto medio no termine sin alivio, ni los "23" y "8" de caídas (el commit y el comentario de la prueba usan cifras distintas para la misma semilla: 23 pérdidas de convoy contra "8, 2 y 3").
- No verifiqué en qué índice juega la persona remota en las pruebas de red, ni si el líder cae con la semilla 7.
- No verifiqué si la huella de la campaña abarca `Secuencia.cs` o `BotZombi.cs`.
- No revisé el detalle de GRAB-PUNTERIA-01/02.
