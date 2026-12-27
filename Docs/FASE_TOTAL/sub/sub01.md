# sub01 · GOAP en los modos

Carpeta: `Assets/_Project/Scripts/Ai/Goap/Modos/`. GOAP encendido por defecto; se apaga con `-goapoff` o con el interruptor "IA tactica de oficiales" de Configuraciones.

## Dónde quedó activo

| Modo | Quién planifica | Enganche |
|---|---|---|
| Nivel 1 (SC_Gameplay) | enemigos: escuderos + 1 oficial por cada 6 comunes | `MisionDirector.Update` |
| Operación | ídem | `OperacionDirector.Update` |
| Niveles 3–5, Dominio, captura la bandera | ídem | `DirectorDeNivelBase.Tick` (uno solo para los tres) |
| RTS | ídem, solo el rival; `RtsIA` sigue mandando | `RtsDirector.Avanzar` |
| MOBA | los 4 compañeros del jugador, con un adaptador: solo "socorrer a un aliado atacado por un héroe"; el resto lo decide `BotMoba` | `JuegoMoba.Empezar` |

Tope: 12 agentes. Cada elegido tiene el `AiBrain` anulado (`KitDeEnemigo.AnularCerebro`) y el agente GOAP lo usa como cuerpo (moverse, tirar, sentidos): para "avanzar y disparar" sigue corriendo la máquina de estados de siempre, pero solo a través del agente.

## Sin GOAP (decidido)

- Hordas y soldados comunes (plan §6.2).
- Enemigos con máquina propia, para no tener dos cerebros: los del kit (`EnemigoDeCampo`, incluye `EnemigoOficial`), Pesado, Francotirador, perro. Tanque jefe y helicóptero no son soldados.
- Escuadra aliada: la sigue manejando `AiBrain` (plan §6.2). No se activaron acompañantes de historia.
- MOBA: los héroes rivales y el héroe del jugador no cambian. El MOBA no tiene hoy "relevo" de héroe en el código, así que no hay héroe dejado que conectar.

## Mediciones (modo Editor, `-nographics`, esta máquina)

- `TOT-GOAP-COSTO`, 12 agentes en SC_Dominio, 1200 cuadros: media 0,034–0,050 ms/cuadro (percibir + planificar + ejecutar); peor cuadro 0,20–0,80 ms (el criterio es la media y el plan suelto) según la corrida; peor plan suelto 0,002 ms; 11,6–11,7 agentes con plan de media. La prueba usa 1 oficial por soldado para llegar a 12; en partida son 1 de cada 6.
- `TOT-GOAP-BASURA`: 0 asignaciones en 300 cuadros con 12 agentes, sin contar el registro de planes (una línea de log cuando un plan cambia, revisado 1 vez por segundo).
- `TOT-GOAP-MODOS`: plan y línea `[GOAP]` en los 9 casos (nivel1, operacion, nivel3, nivel4, nivel5, dominio, bandera, rts, moba). En los de soldados la prueba acerca un aliado a un oficial para forzar el contacto; en nivel5, que no tiene enemigos al empezar, los crea con `CrearEnemigo`.
- Sobre `coord-total` fusionada: coherencia 279 OK y 2 fallas (`COH-AMB-06`, `COH-BES-12`, las de la línea base; salen con el mismo mensaje con `-goapoff`), suite `HeadlessTestRunner.RunAll` en verde (exit 0), `ChecksTotal.CorrerTodos` en verde (exit 0).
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
| A02-40 (MOBA distinto del plan) | sigue, es del módulo de sub11; de ahí sub01 solo cubre los compañeros con GOAP | `TOT-GOAP-MODOS` |

## Archivos compartidos tocados (enganches)

- `Simulacion/SimulacionTotal.cs` (nuevo) y una línea en `Ai/WorldSimulationDriver.Step`: punto único para enganchar sistemas nuevos.
- `Editor/Goap/GoapDemo.cs`: `RelojDeJuego` en lugar de `Time.timeScale`. Además `S/Ai/Goap/` (dominio, planificador, servicio, agente).
- `Ai/AiBrain.cs`: campo `CuerpoDeGoap` y la guarda de `Tick` pasa a `(Anulado && !CuerpoDeGoap)`.
- `Dominio/PuertosDeDominio.cs`: el comandante sigue dando órdenes a un cuerpo de GOAP.
- `Moba/BotMoba.cs`: interfaz `IConductaDeBot`, campo `Conducta` y una línea en `Pensar`.
- `Moba/JuegoMoba.cs`, `Mision/MisionDirector.cs`, `Operacion/OperacionDirector.cs`, `Niveles/DirectorDeNivelBase.cs`, `Rts/RtsDirector.cs`: una línea cada uno.
- `Presentation/PauseController.cs` (una línea, el interruptor) y `UI/LayoutDeAjustes.cs` (nombre `IaTactica` en `Interruptores`).

## Límites

- Se jugó en Play en el Editor bajo Xvfb (ver "Segunda vuelta"), no en el player compilado, y ninguna persona jugó. El interruptor de Configuraciones no se miró en pantalla.
- `TOT-GOAP-APAGADO` comprueba que no se toca ningún soldado y que el MOBA con semilla da el mismo resultado. No compara trayectorias de soldados: `AiBrain` no las repite en modo Editor ni entre dos corridas sin este módulo.
- Las capturas de `Core/CapturasDeBuild*` no congelan a los elegidos (ya los ven como anulados); usar `-goapoff` para capturar.
