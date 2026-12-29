<!-- Informe de una tanda de solo lectura (subagente). Citas principales verificadas por sub09; ver A15.md. -->

## Auditoría de pedidos pendientes — HEAD `2d25c99b` (solo lectura; no corrí Unity ni ninguna prueba)

Lo que sigue abierto se concentra en seis cosas: campaña y Dominio no se ganan sin ayudas, "caído 10 s" no rige en todos los modos, los 50 soldados no existen, el co-op nunca lo jugó una persona, el bestiario no sale del modo zombi, y el video no es de una sola versión.

Cambios contra A14 comprobados hoy:
- Sal Negra ya corre sobre el motor de campaña.
- El bestiario bajó de 110 a 106.
- El registro de campaña pasó a 10 de 12.
- Hay video v7, solo en la rama `claude/video-final`.

### Tabla

| Pedido | Estado hoy | Evidencia | Qué falta |
|---|---|---|---|
| T1 RTS | a medias | Solo `COH-RTS-01..06` (05 es "partida mínima"). `TOT-REN-RTS` roja. Espejo 17 a 8 en prosa (`UNIFICACION/ESTADO.md`) | Prueba que juegue una partida; balance versionado; partida terminada en video |
| T2 "captura la bandera" | a medias | 40 partidas 23 a 17, en prosa. `TOT-REN-BANDERA-RIO` y `-CANTERA` rojas. Video v7: no termina | Serie versionada, rendimiento, partida completa |
| T3 Puestos (Dominio) | a medias | `historia_campana.tsv:13` `dominio NO_GANADO`. Una victoria 4000 a 3273, en prosa | Dominio ganable con dato versionado |
| T4 Campaña | a medias | `historia_campana.tsv`: 10 de 12; n1, n3, n4 y n5 con "escuadra invulnerable"; `n2 NO_GANADO … trabado en Resistir`. `TOT-HIS-CAMPANA` roja | Operación y Dominio ganados; pasada sin invulnerabilidad |
| T5 Zombis / "como la campaña" | cumplido con reservas | `Zombis/Escuadra/SalNegraDirector.cs:23 : DirectorDeNivelBase`; `Horda/HordaDirector.cs:24`. Siete capítulos jugados por bot: tabla en prosa (`ZOMBI.md`) | Las 3 arenas clásicas siguen en el motor viejo; el v7 no muestra ningún capítulo terminado; Horda sin prueba de ola entera y `TOT-REN-HORDA` roja |
| T6 Multijugador / co-op en línea | a medias | `ONLINE/registros/`: 26 archivos, bots por WebSocket. `401_2_invitado_udp.txt`: no conecta. `Packages/manifest.json` sin Photon | UDP, una persona, dos máquinas, victorias sin forzar; SDK fuera del repo |
| T7 Historia con actores y capítulos | cumplido con reservas | La Libreta: 45 misiones terminadas por piloto invulnerable (prosa) | Voces grabadas sin decidir (§18.5) |
| T8 MOBA | cerrado por decisión delegada | §19 "Se acepta lo construido" | Partida con ganador en video |
| T9 "más de cien tipos de enemigos" | cumplido con reservas | `Bestiario/conteo.txt`: `distintos=106 total=112`, segundo juez con sorteo reproducible (`sub28.md`) | Todos son infectados; `BestiarioEnCampana.cs:17` viene en 0; "distintos según un bot", una corrida |
| T10 Dificultad adaptativa | a medias | `Adaptativa/Adaptacion.cs:21` viene en 0. `TOT-DDA-ACERCA`, `-BANDA` y `-CONVERGE` rojas | Que funcione y venga encendida |
| T11 GOAP | cumplido con reservas | Sin cambios desde A10 (no lo re-verifiqué) | Tres metas del plan (A02-26) |
| T12 Efectos / "mil efectos" | cumplido con reservas | `Mil/Vfx/conteo.txt`: 1373. `ContenidoMil.cs:11`: efectos y decorado encendidos de fábrica | Costo con dibujo sin medir; `TOT-REN-BASURA-NUEVA` roja |
| T13–T15 clima, trenes, helicópteros | cumplido con reservas | Estado de A10, sin hallazgo nuevo | El oído del huracán no llega a enemigos reales (A02-51) |
| T16–T17 moto, lancha, helicóptero | cumplido con reservas | `historia_campana.tsv`: los tres en VICTORIA, caídas=0 | `TOT-REN-SEC-MOTO` roja |
| T18 "docenas de repos con skills y plugins" | a medias | Solo investigación; no existe `TERCEROS.md`; nada instalado | Decisión del usuario (§18.4) |
| T19 Auditoría y "video completo con sus logs" | a medias | 14 auditorías; A14 cierra con 0 bloqueantes y 24 altos abiertos. Video v7 de 01:20:26 | Criterio de cierre incumplido; ver lista |
| T20 "todo mejoralo" | a medias | Civiles en N1 y Operación (`GenteDeNivel.cs:16,32`); monstruos en 12 de 15 campañas de La Libreta | Bestiario apagado en campaña |
| Mil geometrías / mil prefabs | cumplido con reservas | `conteo.txt`: 1338 y 1235 | Los prefabs solo se ven en un polígono a pedido (`PoligonoDePiezas.cs`) |
| Fase Vida: "300 animales", "100 civiles", "50 zombies" | cumplido con reservas | 354, 120 y 60 en los `conteo.txt` | Civiles solo en 2 niveles; balance de La Plaga sin banda |
| "50 tipos de soldados distintos" | no cumplido | `UNIFICACION/AUDITORIA.md:19`: rama `vida-soldados` "no integrada". `CatalogoDeTropa.cs`: 10 clases. No existe `S/Vida/Soldados` ni la rama en el remoto | Todo |
| Soldado único | a medias | `FabricaDeSoldados.Clonar` sigue en Operación, N1 y tutorial (según `ESTADO.md`) | Fábrica con ficha en todos |
| "Caído 10 s y muerte" en todos los modos | no cumplido | `new CaidasDeTropa` solo en `DominioDirector.cs:327` y `RtsDirector.cs:83`. `ESTADO.md`: "Rige **solo** en Dominio, Bandera y RTS". Sal Negra usa 45 s | Campaña, niveles, Operación, La Libreta y Sal Negra |
| Rendimiento | a medias | `rendimiento_medicion.tsv`: 45 escenas con p95 bajo 16 ms, CPU sin dibujo, medido en `258080e4`. `linea_base.tsv` lista 14 `coh_falla` y el commit dice 13 | Medición con GPU (§18.2); 8 rojas de rendimiento |

### §19: decisiones delegadas

La única base de la delegación es la frase "seguí, no me preguntes", citada en el plan; no hay otro registro de ella.

1. **"La Libreta (cinco actos, 45 misiones) es la campaña."** Era una pregunta abierta (§18.3), así que es delegable. El plan §11 sigue describiendo otra campaña.
2. **"El bestiario queda en los modos zombi… No se exige… aparición en campaña, Dominio o MOBA."** Rebaja T9 y T20: los "más de cien enemigos" no aparecen fuera de zombis.
3. **"MOBA: se acepta lo construido."** Delegable; el nombre y la regla eran pregunta abierta.
4. **"Sal Negra pasa al soldado común… Pendiente de hacer."** No rebaja nada. El texto quedó viejo: en HEAD está hecho.
5. **"Caído 10 s… rige en todos los modos… Pendiente de hacer."** No rebaja nada, pero sigue sin hacerse. `ESTADO.md` y `ZOMBI.md` declaran lo contrario como diseño, y eso rebaja de hecho el pedido "caído 10 s y muerte".

Sin decisión del usuario: adaptativa apagada de fábrica y civiles apagados en Nivel 3. Ambas fueron del coordinador y rebajan T10 y T20.

### Lista corta y franca

- **La campaña no se gana limpia.** Operación se traba en Resistir, Dominio no se gana, y los niveles ganados lo son con escuadra invulnerable.
- **"Caído 10 s y muerte" no está en todos los modos.** Falta en campaña, niveles, Operación, La Libreta y Sal Negra.
- **Los 50 tipos de soldados no existen en el juego.** Hay 10 clases y la rama no está.
- **El co-op en línea nunca lo jugó una persona.** Tampoco se probó por UDP ni entre dos máquinas, y 16 de 26 registros forzaban objetivos (cuenta de A14).
- **Los "más de 100 enemigos" son 106 infectados.** Solo aparecen en modos zombi y vienen apagados en campaña.
- **La dificultad adaptativa viene apagada** y tiene tres pruebas rojas.
- **El video v7 no es una sola versión.** Sale de cuatro ejecutables, con modo dios en N1 y Operación; RTS, bandera y Sal Negra no terminan; no muestra co-op ni monstruos; el pico de sonido es −0,7 dBFS contra una meta de −1,5. Está solo en la rama `claude/video-final`.
- **RTS y bandera no tienen prueba de partida entera** ni balance versionado, y sus pruebas de rendimiento están rojas.
- **Horda y arenas clásicas:** Horda no tiene prueba de ola entera ni medición; las tres arenas siguen en el motor viejo.
- **Rendimiento sin GPU.** No se puede afirmar cuadros por segundo, y queda basura por cuadro en lo nuevo.
- **Los prefabs Mil casi no se ven jugando**, y los repos y plugins quedaron en investigación.
- **La auditoría no cerró:** quedan 24 altos abiertos, y el §19 del plan está desactualizado.
