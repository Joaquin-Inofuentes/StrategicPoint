# sub20 · Operación / Nivel 2 y Dominio

Rama `claude/sub20-operacion-dominio`. Todo medido en un contenedor Linux sin GPU (OpenGL por software), Unity 6000.6.2f1, con pilotos automáticos: **ninguna medida es de una persona jugando**.

## 1. Nivel 2, fase Resistir (A01 punto 3)

Causas encontradas y arregladas en el juego:

- `AiBrain` calculaba la altura del agente con `col.bounds`, viejo tras un teletransporte: el agente quedaba 7 a 14 m abajo y los aliados se trababan en bucle.
- Los soldados que bajan por cuerda se creaban en el aire (`Failed to create agent`).
- La carga explosiva no arrancaba si el aliado quedaba a 2,85 m sin avanzar porque el jugador ocupaba el punto (visto en el video `n2`).
- La barra del jefe y «DEBES VOLVER A LA GUERRA» quedaban sobre Resistir al saltar de fase.

**Prueba: 10 de 10 completas** (mansión y extracción), semillas 1000–1009, sin avisos de navegación, 327–446 s de juego; `S/Operacion/Editor/PartidaDeResistir.cs`.

Límites de esa prueba: el piloto juega en modo dios (mide que la fase se puede completar, no su dificultad); camina por la ruta del NavMesh; el juego teletransportó enemigos trabados 0 a 2 veces por partida (red de seguridad propia del juego). Antes de 10/10 hubo series de 9/10, 7/10 y 6/8; tras cada una se cambió el **piloto** (escaleras, enemigos que ve y no puede dañar), no el juego.

**Sin corregir.** `AiBrain.AdvanceTo` da una orden por cumplida midiendo solo en el plano: un destino un piso arriba, casi encima, «llega» sin subir.

## 2. Dominio (A01 punto 5)

**Trabas.** Vehículos y torretas no recortaban el NavMesh y la infantería empujaba contra ellos. Ahora lo recortan quietos; el operador de torreta (`Quieto`) ya no avisa «destino bloqueado».

**Equilibrio (MEDIO, preferencias de fábrica, semillas 1000–1019, GOAP encendido, adaptativa apagada, cámaras apagadas).**

| Mapa | Antes (base vieja) | Con coord-total integrada | Cambios de equilibrio |
|---|---|---|---|
| Cruce de Caminos | 3/10 | **8/20 (40 %)**, IC95 aprox. 22–61 % | ninguno |
| Ciudadela Bruma | sin medir | **11/20 (55 %)**, IC95 aprox. 34–74 % | ninguno |

No se midió qué cambio de la base movió el resultado. FÁCIL y DIFÍCIL sin medir. Las partidas no se repiten con la misma semilla. sub01 midió 34–43 % en NORMAL (240 partidas).

## 3. Luces

El aviso de «más de 32» solo existe con OpenGL o móvil (con Direct3D el tope es 256). `S/Operacion/PresupuestoDeLuces.cs` apaga las sobrantes solo mientras dibuja cada cámara. 0 avisos en los 8 niveles, **medido antes de cambiar cómo se anotan las luces; la pasada no se repitió después**.

## 4. Portón

Sobre coord-total integrada (los commits posteriores solo tocan el piloto de Editor y esta nota): 0 errores, suite OK, coherencia 511 con 13 fallas y ChecksTotal 164 con 13, todas «rojas conocidas» de otras sesiones. Marca «repositorio sucio» porque las pruebas reescriben materiales `M_Vestido_*` (no versionados).

## Hallazgos de auditoría de Operación y Dominio

| Id | Estado |
|---|---|
| A01-03 (piloto salta Resistir) | 10/10 con el piloto de Editor. El piloto `-bot n2` del player puede seguir saltando el jefe blindado |
| A01-05, A06-08 (Dominio se pierde) | En banda en MEDIO con `PilotoDeDominio` (40 % y 55 %). El piloto del video no se remidió |
| A01 punto 10 (bloqueos, 33 luces) | Arreglado (secciones 2 y 3) |
| A06-03 (sin `ADAPT` en Dominio) | A10 lo da por arreglado; no lo verifiqué |
| A07-12 (`.meta` de `LucesPorNivel`) | Arreglado |
| A09-07 (73 s sin avanzar en la carga) | Arreglado (carga explosiva) y visto en el player |
| A09-08 (partida de Dominio sin ganador, escuadra caída) | No investigado |
| A05-06 (sin enemigos ni clima nuevos en Operación y Dominio) | No abordado |

## Archivos compartidos o ajenos tocados

| Archivo | Qué | Por qué |
|---|---|---|
| `S/Ai/AiBrain.cs` | `AlturaDelPivote` | agente mal colocado tras teletransporte |
| `S/Ai/AiBrain.Navegacion.cs` | condición `!Quieto` en un aviso | aviso falso |
| `S/Presentation/SombrasDeLuces.cs`, `MuzzleLightPool.cs` | una línea cada uno para anotar luces | tope de 32 |
| `S/UI/CartelVolverView.cs` | `Soltar()` | cartel que quedaba tras cambiar de fase |
| `Video/n2.*` | clip grabado | encargo de grabación |

## Pendiente

- Regrabar `n2` sin salto del jefe (opcional, v3).
- Carga de la Operación y grilla 398×398 que se rehace entera (dato de sub06): sin abordar.
- Repetir la pasada de luces.

## 5. Encargo A12 (base 507375ac)

**A01-03, `-bot n2` en el ejecutable (tope 900 s, modo dios): NO termina Resistir.** Log: `sub20_n2_a12.log.txt`.

- Esta corrida pasó el jefe blindado sin salto y llegó a Resistir a los 258 s de juego.
- No salió de la primera etapa (plaza, 16 enemigos): quedaban 12 a los 275 s, 9 a los 340 y 405 s, 3 a los 470 s y 2 a los 495 s.
- A los 498,6 s venció su límite de 240 s por etapa: `SALTADO: no pude completar Resistir/0; paso a Extraer`, con 2 enemigos vivos. Después, victoria a los 512 s.
- Faltaban además planta baja, dos pisos y azotea. Es el piloto (mata despacio: ~65 s sin ninguna baja entre 340 y 405 s); el piloto de Editor completa la fase 10 de 10. Ni el límite ni el juego se cambiaron.

**A05-06 / A12-04, fauna en la Operación (medido en Play, `SondaDeFauna`, a los 30 s).** `SC_Operacion` 14, `_Ruta` 16, `_Ciudad` 10, `_Cuarteles` 10: **50 animales, todos activos**, sobre el tope de 40 que cita A12-04. No se cambió (`S/Vida/` es de sub24/sub25). No se midió el costo por cuadro. Operación sigue sin enemigos ni clima nuevos.
