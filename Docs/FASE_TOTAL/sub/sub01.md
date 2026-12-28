# sub01 · GOAP en los modos

Carpeta: `Assets/_Project/Scripts/Ai/Goap/Modos/`. GOAP encendido por defecto; se apaga con `-goapoff` o con el interruptor "IA tactica de oficiales" de Configuraciones.

## Dónde quedó activo

| Modo | Quién planifica | Enganche |
|---|---|---|
| Nivel 1 (SC_Gameplay) | enemigos: escuderos + 1 oficial por cada 6 comunes | `MisionDirector.Update` |
| Operación | ídem | `OperacionDirector.Update` |
| Niveles 3–5, Dominio, captura la bandera | ídem | `DirectorDeNivelBase.Tick` (uno solo para los tres) |
| RTS | ídem, solo el rival; `RtsIA` sigue mandando | `RtsDirector.Avanzar` |
| MOBA | es de sub11: sus bots ya planifican con `Planificador`; sub01 no engancha nada ahí | — |

Tope: 12 agentes. Cada elegido tiene el `AiBrain` anulado (`KitDeEnemigo.AnularCerebro`) y el agente GOAP lo usa como cuerpo (moverse, tirar, sentidos): para "avanzar y disparar" sigue corriendo la máquina de estados de siempre, pero solo a través del agente.

## Sin GOAP (decidido)

- Hordas y soldados comunes (plan §6.2).
- Enemigos con máquina propia, para no tener dos cerebros: los del kit (`EnemigoDeCampo`, incluye `EnemigoOficial`), Pesado, Francotirador, perro. Tanque jefe y helicóptero no son soldados.
- Escuadra aliada: la sigue manejando `AiBrain` (plan §6.2). No se activaron acompañantes de historia.
- MOBA: el adaptador de sub01 (`CompaneroGoapMoba`) se quitó al rehacer sub11 el modo. Sus bots no escriben línea `[GOAP]` ni obedecen `-goapoff`: queda para sub11.

## Mediciones (modo Editor, `-nographics`, esta máquina)

- `TOT-GOAP-COSTO`, 12 agentes en SC_Dominio, 1200 cuadros: media 0,034–0,050 ms/cuadro (percibir + planificar + ejecutar); peor cuadro 0,20–0,80 ms (el criterio es la media y el plan suelto) según la corrida; peor plan suelto 0,002 ms; 11,6–11,7 agentes con plan de media. La prueba usa 1 oficial por soldado para llegar a 12; en partida son 1 de cada 6.
- `TOT-GOAP-BASURA`: 0 asignaciones en 300 cuadros con 12 agentes, sin contar el registro de planes (una línea de log cuando un plan cambia, revisado 1 vez por segundo).
- `TOT-GOAP-MODOS`: plan y línea `[GOAP]` en los 8 modos de soldados (nivel1, operacion, nivel3, nivel4, nivel5, dominio, bandera, rts) y, en el MOBA de sub11, solo que los bots planifican (879 planes en 60 s; sin línea de log). En los de soldados la prueba acerca un aliado a un oficial para forzar el contacto; en nivel5, que no tiene enemigos al empezar, los crea con `CrearEnemigo`.
- Sobre `coord-total` 51e99efd fusionada: suite en verde, coherencia 354 OK y 0 fallas, `ChecksTotal` 77 en verde. Las tablas de equilibrio de la segunda vuelta se midieron antes, sobre una base anterior.
- `TOT-GOAP-JUEGO` (Dominio, modo Editor): sin munición planifica `TomarCobertura>RecargarCubierto` y recupera munición; herido planifica `Retirarse` y se aleja; con un compañero caído planifica `IrAlCaido>Reanimar` y lo levanta. El plan pedía el Polígono; se corrió en SC_Dominio.

## Segunda vuelta: en Play y efecto en el equilibrio

Herramienta: `Ai/Goap/Modos/Editor/MedidaGoap.cs` (siempre con `XVFB=1`; con `-nographics` el Editor se cae al dibujar en Play). Capturas y tablas en `sub01_medidas/`: 4 de SC_Dominio y 3 de SC_Nivel3, con el plan escrito sobre el oficial (rótulo puesto por la herramienta, no es del HUD). En los logs de esas corridas hay líneas `[GOAP] modo X: nombre Meta = plan (costo)`.

10 partidas con GOAP y 10 sin, mismo bot, semillas 1000–1009 (las partidas no se repiten exactamente: la semilla no fija todo).

| SC_Dominio (`PilotoDeDominio`) | con GOAP | sin GOAP |
|---|---|---|
| Gana el jugador | 3 de 10 | 6 de 10 |
| Duración media (s de juego) | 285 ± 112 | 418 ± 107 |
| Bajas propias / enemigas | 29,5 / 38,4 | 37,9 / 63,5 |
| Daño recibido / infligido | 6186 / 11730 | 9092 / 18593 |

| SC_Nivel3 (bot propio de la herramienta) | con GOAP | sin GOAP |
|---|---|---|
| Victorias | 10 de 10 | 10 de 10 |
| Duración media (s) | 206 | 195 |
| Daño recibido por la escuadra | 1441 ± 280 | 1742 ± 243 |
| Enemigos caídos | 35,1 | 30,9 |
| Fases saltadas (de 4) | 3,3 | 3,1 |

Qué se puede decir y qué no:
- Dominio: con GOAP el bot del jugador pierde más y las derrotas llegan antes. Con 10 partidas por brazo, 3 contra 6 no alcanza para afirmar una diferencia. Los totales de bajas y daño bajan en parte porque las partidas duran menos.
- Una causa probable, sin aislar: los oficiales ahora levantan caídos (`reanima`), que antes ningún enemigo hacía.
- Nivel3 no mide dificultad de victoria: el bot no usa [E] ni conduce y salta las fases que no puede (casi todas). Solo sirve para comparar el combate, con pocos agentes (2–3).
- No se cambió ningún número de equilibrio. Palancas si se quiere suavizar: `ActivadorGoap.UnOficialCada` y el `reanima` de los oficiales.

## Dominio 30 + 30 (la medición que vale)

Base `coord-total` d78a8d1a, dificultad NORMAL, `PilotoDeDominio`, semillas 1000–1029, mismas con y sin GOAP. Tabla completa en `sub01_medidas/SC_Dominio_30.tsv`.

| | con GOAP | sin GOAP |
|---|---|---|
| Gana el piloto | 15 de 30 (50 %; intervalo del 95 %: 33–67 %) | 15 de 30 (50 %; 33–67 %) |
| Duración media (s de juego) | 371 | 418 |
| Bajas propias / enemigas | 36,3 / 65,3 | 40,1 / 64,3 |
| Daño recibido / infligido | 8217 / 18121 | 9228 / 18324 |

- Con GOAP el piloto queda dentro de la banda pedida (35–65 %): GOAP queda prendido y no se cambió ningún comportamiento ni número.
- El 3 contra 6 de las 10 primeras partidas no se repitió; reemplaza a la tabla de Dominio de arriba.
- Las partidas con GOAP duran algo menos (371 contra 418 s); no se probó si esa diferencia es significativa.

Para sub10: en SC_Nivel3 el bot de `MedidaGoap` salta 3 de 4 fases (no usa [E] ni conduce). Es un límite del piloto, no de GOAP.

## El oficial levanta solo sin amenaza (plan §6.3) y 30 + 30 repetidas

Cambio (`bb478843`): la meta de reanimar exige que el oficial no tenga blanco a la vista ni enemigos cerca. `TOT-GOAP-JUEGO` suma el caso "caído con amenaza" y la comprobación de que reanimar pide que no haya enemigos. No es un ajuste de equilibrio.

Mismas semillas 1000–1029, mismo piloto y dificultad. Base `coord-total` 1258985c más este cambio; la tabla de arriba se midió sobre d78a8d1a. Datos en `sub01_medidas/SC_Dominio_30_sin_amenaza.tsv`.

| | antes: con / sin GOAP | después: con / sin GOAP |
|---|---|---|
| Gana el piloto | 15 / 15 de 30 | 8 / 12 de 30 |
| Derrotas bruscas (menos de 500 puntos propios) | 7 de 15 / 2 de 15 | 3 de 22 / 3 de 18 |
| Partidas perdidas antes de 300 s | 6 / 2 | 4 / 3 |
| Duración media (s) | 371 / 418 | 408 / 409 |
| Bajas propias (media) | 36,3 / 40,1 | 45,2 / 43,6 |
| Daño recibido (media) | 8217 / 9228 | 9547 / 9272 |

- Las derrotas bruscas con GOAP bajan de 7 a 3 en 30 partidas y quedan igual que sin GOAP. Es compatible con que las causara reanimar bajo fuego, pero **no lo demuestra**: 7 contra 3 no es significativo (Fisher, p ≈ 0,3), la base cambió entre las dos tandas y las partidas no se repiten exactamente.
- El piloto gana menos en los dos brazos (con GOAP 27 %, sin GOAP 40 %). Sin GOAP bajó de 15 a 12, así que parte no es de este módulo. Con GOAP queda bajo la banda de 35–65 % (8 de 30; intervalo del 95 %: 14–44 %). La diferencia 8 contra 12 tampoco es significativa.
- No pude comparar cuántas veces se planificó reanimar antes y después: el log de la tanda anterior se sobrescribió. En la nueva hay 219 líneas con `Reanimar`.
- No se cambió ningún número.

Portón en `bb478843`: compila y la suite pasa; una falla en coherencia y en `ChecksTotal`, `TOT-BES-RESPUESTA` (de sub14; en `fb35be4d` salió igual con `-goapoff`); y marca el repositorio sucio por `Operacion/Editor/LucesPorNivel.cs.meta`, que falta en la base. `TOT-GOAP` 8 de 8 y `COH-GOAP` 01–04 pasan.

## Las cuatro tandas de Dominio 30 + 30 (conclusión)

Semillas 1000–1029, `PilotoDeDominio`, NORMAL. Victorias del piloto de 30 partidas, con intervalo del 95 % (binomial, Wilson). Esta sección reemplaza las conclusiones de las dos anteriores.

| Tanda | Código | Con GOAP | Sin GOAP |
|---|---|---|---|
| 1 | d78a8d1a + sub01 (`b84dce3c`) | 15 (33–67 %) | 15 (33–67 %) |
| 2 | 1258985c + `bb478843` | 8 (14–44 %) | 12 (25–58 %) |
| 3 | igual que la 1 (`b84dce3c`), repetida | 10 (19–51 %) | 11 (22–54 %) |
| 4 | `c9f51f30` | 8 (14–44 %) | 13 (27–61 %) |

- **Ninguna diferencia es significativa** (Fisher): 15 contra 8 entre tandas, p = 0,11; 8 contra 13 dentro de la tanda 4, p = 0,28.
- La 1 y la 3 son el mismo código con las mismas semillas y dan 15 y 10: la caída no se puede atribuir a un commit, y no se bisecó (acordado con el coordinador).
- Sumando las cuatro: con GOAP 41 de 120 (26–43 %), sin GOAP 51 de 120 (34–51 %); p = 0,23. El rival gana más de lo que pierde también sin GOAP.
- Las derrotas bruscas (menos de 500 puntos), de la 1 a la 4: con GOAP 7, 3, 5, 0; sin GOAP 2, 3, 2, 1. No se sostiene que reanimar bajo fuego fuera la causa.
- Datos: `sub01_medidas/SC_Dominio_30.tsv`, `_30_sin_amenaza.tsv`, `_30_repetida_b84dce3c.tsv`, `_30_c9f51f30.tsv`.

## Pendiente (dueña: sub01): Dominio no se repite con la misma semilla

Arreglado lo de GOAP y del medidor:
- El desfase de percepción salía de `Id % 7`, y el `Id` sigue creciendo de una partida a otra. Ahora sale del orden de activación (`TOT-GOAP-DETERMINISMO` lo comprueba). El planificador ya era determinista.
- El medidor sembraba después de que la escena despertara; ahora siembra y fija el paso antes de cargarla.
- El medidor borra las preferencias que cambian el juego (dificultad global y de Dominio, meta, minutos, adaptativa, GOAP, bestiario, clima, daños), las imprime al empezar y las restaura al salir. Si el proceso se mata a mitad, quedan en su valor de fábrica.

**Sigue sin repetirse.** Con esos cambios, semillas 1000 y 1001 jugadas dos veces (`SC_Dominio_repetibilidad.tsv`): ninguna partida coincide, tampoco sin GOAP (la 1001 sin GOAP la gana el rival una vez y el jugador la otra). Las fuentes que quedan están fuera de GOAP. Candidatas vistas en el código, **sin aislar ni probar**:
- `UnityEngine.Random` compartido entre la IA (`AiBrain` disparo, táctica, granadas), la dispersión de las armas y los efectos (`Projectile`): cualquier cambio en el orden de consumo corre toda la secuencia.
- `Time.time` absoluto en relojes de la IA y `Time.unscaledTime` en avisos de `AiBrain`.
- Recorte del NavMesh (`carving`) asíncrono, y la física.
- Presupuestos por `Time.frameCount` en `Projectile` (efectos).

## Medidor y preferencias

Las tandas 1 a 4 se jugaron con las preferencias guardadas de esta máquina (adaptativa 0, dificultad global 0, Dominio NORMAL, GOAP forzado por partida). Ninguna se jugó con el medidor nuevo, salvo las de repetibilidad.

## GOAP igual para los dos bandos en RTS y captura la bandera

Hallazgo de sub15: en 20 espejos de RTS con GOAP ganaba azul 14–6 y sin GOAP 10–10. Causa en el código, de sub01:

- **Por qué un solo bando:** el activador nació para "enemigos con cabeza" (campaña y Dominio, donde la escuadra la lleva `AiBrain`, plan §6.2) y filtraba `Team == Enemy` en todos los modos.
- **Cómo pisaba las órdenes:** la orden sigue pendiente mientras el soldado pelea de camino; en ese rato el agente podía cubrirse o retirarse.

Arreglo (`Ai/Goap/Modos/ActivadorGoap.cs`), parte de `47f30eb7` de sub15 (`Ocupado`):

- En RTS y bandera planifican los dos bandos, 6 agentes cada uno.
- Con una orden en curso, o siendo el portador del estandarte, el agente no decide nada (se mira en cada tick, no una vez por segundo).
- Campaña, Nivel 1, Operación, Niveles 3–5 y Dominio: sin cambios.
- En RTS los soldados del jugador sin orden ahora también se cubren y se retiran solos.
- MOBA: el activador no interviene (sus bots son de sub11).
- `TOT-GOAP-SIMETRIA`: en bandera y RTS, mismos elegidos por bando, ninguna orden pisada y sin orden sí planifica. `TOT-GOAP` 9 de 9.

Falta, sin medir: el espejo de RTS con este arreglo (sub15) y si el `AguanteDelRival = 1.2` de la bandera compensaba este error (sub13). La diferencia de sub15 (14–6 contra 10–10) con 20 partidas tampoco es significativa por sí sola (Fisher, p ≈ 0,3).

Portón en `e4f94f0b`: 0 errores, suite OK, coherencia 512 con 13 fallas y `ChecksTotal` 165 con 13 fallas, ninguna nueva (todas en la lista de rojas conocidas, de otras sesiones). Marca el repositorio sucio por 7 materiales de `Materials/Vestido` que la corrida reescribe; `TOT-GOAP` sola no los toca.

## Hallazgos A02 de GOAP

| Id | Estado | Prueba o motivo |
|---|---|---|
| A02-23 (GOAP no maneja a nadie) | arreglado | `TOT-GOAP-MODOS` |
| A02-24 (cerebro único) | arreglado | `TOT-GOAP-UNICO` |
| A02-25 (planes sin log) | arreglado: `[GOAP] modo X: nombre Meta = plan (costo)` cuando cambia | `TOT-GOAP-JUEGO`, `-MODOS` |
| A02-26 (sin munición ni recarga) | arreglado en la recarga; siguen sin existir las metas de proteger, tomar posición y cumplir orden (las órdenes las sigue ejecutando `AiBrain`, que manda sobre GOAP) | `TOT-GOAP-JUEGO`, `-PLAN` |
| A02-27 (profundidad y replanificación) | arreglado: 6 acciones; replanifica al cambiar un hecho o la meta, o cada 2,5 s | `TOT-GOAP-PLAN`; el ritmo de replanificación no tiene prueba propia |
| A02-28 (reparto por cuadro) | arreglado: bombea `SimulacionTotal.Tick` una vez por paso | `TOT-GOAP-JUEGO` |
| A02-29 (filtro de entradas viejas) | arreglado | `TOT-GOAP-PLAN` (costo igual al de fuerza bruta en 14 casos) |
| A02-30 (faltan pruebas) | arreglado: COSTO, DETERMINISMO, JUEGO, UNICO y PLAN. DETERMINISMO cubre la decisión y el planificador, no el movimiento de `AiBrain` | `TOT-GOAP-*` |
| A02-31 (menores) | parcial: se reinician los estáticos y la demo ya no escribe `Time.timeScale`; sigue el `Shader.Find` del visor de depuración | — |
| A02-40 (MOBA distinto del plan) | de sub11, que rehizo el modo; sub01 ya no toca el MOBA | — |

## Archivos compartidos tocados (enganches)

- `Simulacion/SimulacionTotal.cs` (nuevo) y una línea en `Ai/WorldSimulationDriver.Step`: punto único para enganchar sistemas nuevos.
- `Editor/Goap/GoapDemo.cs`: `RelojDeJuego` en lugar de `Time.timeScale`. Además `S/Ai/Goap/` (dominio, planificador, servicio, agente).
- `Ai/AiBrain.cs`: campo `CuerpoDeGoap` y la guarda de `Tick` pasa a `(Anulado && !CuerpoDeGoap)`.
- `Dominio/PuertosDeDominio.cs`: el comandante sigue dando órdenes a un cuerpo de GOAP.
- `Mision/MisionDirector.cs`, `Operacion/OperacionDirector.cs`, `Niveles/DirectorDeNivelBase.cs`, `Rts/RtsDirector.cs`: una línea cada uno.
- `Presentation/PauseController.cs` (una línea, el interruptor) y `UI/LayoutDeAjustes.cs` (nombre `IaTactica` en `Interruptores`).

## Límites

- Se jugó en Play en el Editor bajo Xvfb (ver "Segunda vuelta"), no en el player compilado, y ninguna persona jugó. El interruptor de Configuraciones no se miró en pantalla.
- `TOT-GOAP-APAGADO` comprueba que no se toca ningún soldado. No compara trayectorias de soldados: `AiBrain` no las repite en modo Editor ni entre dos corridas sin este módulo.
- Las capturas de `Core/CapturasDeBuild*` no congelan a los elegidos (ya los ven como anulados); usar `-goapoff` para capturar.
