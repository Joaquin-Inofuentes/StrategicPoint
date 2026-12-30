# PLAN — FASE ZOMBIS

Plan de la fase pedida en `Docs/PEDIDO_FASE_ZOMBIS.md`. Rama: `claude/eloquent-lamport-jxgv5x` (HEAD `aa83ad73` al escribirlo).
Estado: solo investigación. No se modificó código, no se lanzó Unity y no se instaló Photon.

Índice: 1 Pedido y trazabilidad · 2 Punto de partida · 3 Referencias · 4 Photon · 5 Arquitectura · 6 Historia · 7 Niveles y puzles · 8 Infectados y Director · 9 Cinemáticas y animaciones · 10 Supervivencia · 11 Decoración · 12 Etapas y criterios · 13 Riesgos · 14 Qué se necesita del usuario

---

## 1. Pedido y trazabilidad

Texto literal:

> Y al terminar quiero que hagas estos modos de juego nuevos. Modo multiplayer, supervivencia de olas de enemigos, Co op , misiones más complejas con puzzles, más decoración y almenos7 niveles nuevos de campaña donde se desarrolle una historia completa en modo zombie internet con photon y modo historia fíjate en l4d2 y b4b como lo hacen
>
> Y con cinemáticas y animaciones

| # | Frase | Dónde | Etapa |
|---|---|---|---|
| Z1 | "Modo multiplayer" / "internet con photon" | §4, §5 | E1 (co-op por internet), E6 (salas y reconexión) |
| Z2 | "Co op" | §5 | E1 |
| Z3 | "supervivencia de olas de enemigos" | §10 | E3 |
| Z4 | "misiones más complejas con puzzles" | §7 | E2 (piezas), E2/E4/E5 (niveles) |
| Z5 | "más decoración" | §11 | en cada nivel; pasada final en E7 |
| Z6 | "al menos 7 niveles nuevos de campaña" | §7 (7 niveles) | E1, E2, E4, E5 |
| Z7 | "historia completa en modo zombie" | §6 | E1 a E5 |
| Z8 | "fíjate en l4d2 y b4b como lo hacen" | §3, §8 | E1 (Director), E6 (cartas) |
| Z9 | "cinemáticas y animaciones" | §9 | E1 en adelante |

**Supuesto a confirmar:** "Modo multiplayer" se interpreta como jugar por internet (co-op de 1 a 4). No se planifica PvP. Si se quiere competitivo, es una etapa aparte.

## 2. Punto de partida (verificado en el repo)

| Hecho | Consecuencia |
|---|---|
| Unity 6000.6.2f1, URP, Input System. Todo `SP.*` compila en Assembly-CSharp, sin asmdef propio | el código de red no puede ir en un asmdef que referencie al juego |
| Hay un solo jugador local por diseño: `PlayerInputDriver.Activo` (128 líneas lo usan fuera de `Editor/`), `CameraRig.Instance` (38), `PlayerBrain.Activo` (10); `TeamId { Player, Enemy }` aparece en 272 líneas | no conviene convertir la campaña actual a varios jugadores |
| `PlayerBrain.Possess` da un cuerpo a "la conciencia" y marca `AiBrain.IsPossessedByPlayer` (un booleano, sin saber qué jugador) | co-op necesita dueño por soldado |
| Entrada: `Keyboard/Mouse/Gamepad.current` leídos en unos 25 archivos; `PlayerInputDriver` son varios parciales con RTS, radial, órdenes, vehículos y posesión | el modo zombi usa un driver nuevo y chico, solo primera persona |
| Simulación: `WorldSimulationDriver.Step(dt)` avanza IA, armas y vehículos con listas estáticas (`ActorRegistry`, `WorldSystemsRegistry`, `SpatialGrid`, `TeamCombatState`, `EventBus.Instance`, `ProjectilePool`) | sirve tal cual si **una sola máquina** simula |
| `Soldier.Id` sale de un contador estático local | los Id no coinciden entre máquinas: hace falta id de red |
| Unas 50 escrituras de `Time.timeScale` fuera de `Editor/` (pausa, cámara lenta, cuchillada, cinemáticas) | en red deben anularse |
| Unos 270 usos de `UnityEngine.Random` | el azar de juego solo se decide en el host |
| Directores de nivel: `DirectorDeNivelBase` (fases con `cumplida`, `alForzar`, `alRestaurar`) y `Oleadas` (lanzador sin reloj propio, con tope de vivos) | base directa para capítulos y supervivencia |
| `OperacionDirector` son más de 20 parciales específicos de la Operación Cuartel | no reutilizar |
| Guardado: `PartidaGuardada` está atado a `OperacionDirector`; `ProgresoDeNiveles` usa PlayerPrefs | guardado zombi aparte; se reutiliza el patrón de escritura atómica |
| Reinicio de estáticos centralizado en `ReinicioDeEstaticos` y atributos `SubsystemRegistration` | todo estático nuevo se registra ahí, y también al cerrar una sesión de red |
| `IInteractable` existe (terminal, carga explosiva) y recibe `PlayerInputDriver` | los puzles necesitan una interfaz que reciba "qué jugador", no el driver local |
| Cinemáticas hechas por código (`CinematicaDeIntro`, `CinematicaDeOperacion`, `CinematicaDeRapel`, `VozDeCinematica`); apagan HUD, driver y cámara | reutilizable el enfoque; hay que hacerlo sincronizado |
| Enemigos especiales = `Soldier` con cuerpo armado por código y animación procedural (`Enemigos/CuerpoBipedo`, `AnimacionProcedural`) | camino para los infectados sin modelos nuevos |
| `Core/FlowField` y `Core/NavMeshViva` existen | candidatos para mover hordas; hay que medirlo |
| Las escenas `.unity` son binarias y se generan con builders de Editor | cada nivel nuevo se hace con un builder |
| Hay Editor en `/opt/unity` y cola `Tools/Linux/unity_cola.sh` | las pruebas sin red pueden correr en el contenedor |

## 3. Cómo lo hacen las referencias (solo mecánicas)

### Left 4 Dead 2
- El AI Director estima la "intensidad" de cada superviviente (sube con daño, caídas y muertes cercanas; baja con el tiempo si no lo están atacando) y alterna cuatro estados: subida, pico sostenido 3-5 s, descenso y relajación de 30-45 s (o hasta avanzar lo suficiente). Los jefes no dependen de ese ritmo. [Booth, "The AI Systems of Left 4 Dead"](https://cdn.fastly.steamstatic.com/apps/valve/2009/ai_systems_of_l4d_mike_booth.pdf)
- La "distancia de flujo" desde el refugio inicial ordena el mapa: dónde aparecen hordas (75 % por detrás), jefes, armas y objetos. Misma fuente; objetivos de diseño en [la charla GDC 2009](https://cdn.fastly.steamstatic.com/apps/valve/2009/GDC2009_ReplayableCooperativeGameDesign_Left4Dead.pdf).
- Cada capítulo termina en un refugio que se cierra con todos dentro; el final de campaña es un asedio hasta el rescate, una carrera hasta el vehículo o juntar combustible. Infectados especiales que inmovilizan o separan y obligan a ayudarse. El Director 2.0 además cambia recorridos, luz y clima. [Wikipedia](https://en.wikipedia.org/wiki/Left_4_Dead_2)
- Eventos "crescendo": una alarma o ruido provoca una horda. [Wiki de la saga](https://left4dead.fandom.com/wiki/Crescendo_Event)

### Back 4 Blood
- El jugador arma un mazo y elige cartas antes de la misión y en cada refugio; el Director juega cartas de **corrupción** (niebla, hordas, mutaciones, objetivos secundarios) que el equipo ve antes de elegir. [PC Gamer](https://www.pcgamer.com/best-back-4-blood-cards-deck), [Game Developer](https://gamedeveloper.com/design/behind-back-4-bloods-ingenious-card-system), [SVG](https://www.svg.com/366020/back-4-blood-corruption-cards-explained/)
- Moneda de partida ("copper") que se gasta en el refugio y se puede compartir. [PC Gamer](https://www.pcgamer.com/back-4-blood-tips-guide/), [Shacknews](https://shacknews.com/article/127115/how-to-give-copper-ammo-items-to-friends-back-4-blood)

### Qué se toma
Director por intensidad, especiales que fuerzan cooperación, caída y reanimación, refugios como puntos de control, finales de asedio, y una versión corta de cartas. Nombres, personajes, infectados, historia, arte y música son propios.

## 4. Photon Fusion 2

### Datos (consultados el 2026-12-27)
- Versión estable 2.1.4 (build 2500). Se instala importando un `.unitypackage`, sin Asset Store: [página de descarga](https://doc.photonengine.com/fusion/current/getting-started/sdk-download), [paquete 2.1.4](https://downloads.photonengine.com/download/fusion/photon-fusion-2.1.4-stable-2500.unitypackage). Pide serialización en texto (el proyecto ya la tiene) y un App ID de Fusion 2.
- **Unity soportados según esa página: 2021.3.45, 2022.3.45, 6.0.x y 6.3.x. El proyecto usa 6000.6.2f1, que no figura.** Las [notas de la 2.1](https://doc.photonengine.com/fusion/v2/getting-started/release-notes/release-notes-2-1) traen arreglos para 6000.4 y 6000.5; no se encontró mención a 6000.6.
- Límites gratuitos ([precios](https://ai.photonengine.com/pricing.md)): desarrollo 20 CCU y 60 GB/mes, sin uso comercial; "Free 100 CCU" con 300 GB/mes, solo Fusion/Quantum, una app por cuenta. El juego sin conexión no consume CCU.
- Modos ([topologías](https://doc.photonengine.com/fusion/v2/manual/network-topologies), [cuál elegir](https://doc.photonengine.com/fusion/v2/fusion-choose)):

| | Host (cliente anfitrión) | Shared |
|---|---|---|
| Autoridad | un jugador simula todo | repartida entre clientes |
| Compensación de latencia | sí | [no](https://doc.photonengine.com/fusion/v2/manual/advanced/lag-compensation) |
| Si se va el anfitrión | migración no automática, hay que programarla | la sala sigue viva |
| Trampas | el anfitrión puede hacerlas | cualquiera puede |

### Decisión: modo Host
La IA, las armas y los directores actuales suponen que una sola máquina manda (§2). En Host se conservan; en Shared habría que repartir la autoridad de todo. Photon señala Client Host como adecuado para sesiones de 2-4. La migración de anfitrión queda fuera hasta E6; antes, si el anfitrión se va, la partida termina en el último refugio.

### Alcance desde este contenedor
Prueba con `curl` a través del proxy, sin datos personales:

| Destino | Resultado |
|---|---|
| `www.photonengine.com` | 200 |
| `doc.photonengine.com` | 302 (la documentación se pudo leer) |
| `dashboard.photonengine.com` | 403 |
| `ns.photonengine.io`, `ns.exitgames.com` (servidores de nombres) | 403 |
| `public-api.photonengine.com` | falla el túnel (502) |
| TCP directo a los servidores de nombres | 443 conecta; 19093 y 5058 no |

No se determinó quién devuelve los 403 (una segunda comprobación fue bloqueada por el modo automático y no se hizo). UDP y `downloads.photonengine.com` no se probaron. **Conclusión: no contar con jugar contra Photon desde el contenedor**; las pruebas de red reales se hacen en las PC del usuario.

## 5. Arquitectura

### 5.1 Regla principal
La campaña actual (Operación, niveles 3-5, Dominio, tutorial) **no se convierte a red**. El modo zombi vive en escenas y carpetas nuevas (`Scripts/Zombis/`, `Scripts/Red/`, `Scenes/Zombis/`) y reutiliza piezas de bajo nivel: `Health`, `SoldierMotor`, `WeaponHolder`, `Projectile`, `CameraRig`, audio y HUD básico.

Cambios permitidos en código compartido, cada uno con la suite antes y después:
1. Dueño del soldado (`IdDeJugador`, por defecto el local) junto a `IsPossessedByPlayer`.
2. `RelojDeJuego.PedirEscala()` como único punto para `Time.timeScale`; en sesión de red no hace nada.
3. Golpe y daño pasan por un punto con autoridad: si no soy el host, solo se muestran efectos.
4. Caída y reanimación consultables sin `PlayerInputDriver`.

### 5.2 Capas
```
Entrada local  -> ComandoDeJugador {mover, mirar, disparar, recargar, usar, habilidad}
ISesion        -> SesionLocal (solo/bots)  |  SesionFusion (#if SP_FUSION)
Simulacion     -> solo el host: jugadores, infectados, Director, puzles, fases
Presentacion   -> todas las maquinas: animacion, sonido, HUD, cinematicas
```
- El juego compila y se juega **sin el SDK**: todo lo de Fusion queda tras el símbolo `SP_FUSION` y detrás de `ISesion`.
- Hasta 4 supervivientes. El puesto libre lo ocupa un bot (`AiBrain` adaptado: seguir, disparar, reanimar). Al entrar alguien toma el bot; al irse, vuelve el bot.
- Sin vista RTS ni posesión en zombis en la primera versión. Órdenes simples a bots: seguir / quedarse.
- El host publica en `EventBus` como hoy; un puente reenvía a los clientes solo lo visible (disparo, impacto, muerte, aviso, fase).
- Cliente: predicción solo de su propio movimiento y cámara; el daño lo confirma el host con compensación de latencia.

### 5.3 Infectados y ancho de banda
Componente propio y liviano (sin cobertura ni táctica), movido por NavMesh o `FlowField`; reutiliza `Health`. Tope inicial 40 vivos, con reserva reciclada. Red: estado compacto (posición cuantizada, rumbo, animación), menor frecuencia para los lejanos; muertes y ragdoll solo locales. La cifra real de KB/s se mide en E1 antes de subir el tope.

### 5.4 Guardado
Archivo nuevo `partida_zombi.json` en el anfitrión: capítulo, refugio, inventario por puesto, cartas, semilla. Cada jugador guarda en sus PlayerPrefs los capítulos completados (`sp_zombi_cap{n}`) y desbloqueos. No se toca `PartidaGuardada`.

## 6. Historia original: **SAL NEGRA**

### Premisa
En el valle de Ombú, la compañía Salinera Meridiana extrae mineral de un salar. Una veta profunda, la "sal negra", libera un organismo que cristaliza sobre los nervios: los afectados quedan casi ciegos, se guían por el oído y atacan. El viento del salar la lleva hacia los pueblos, y una tormenta grande llega en cuatro días.

### Personajes
| Nombre | Quién es | Arco | Aporta |
|---|---|---|---|
| **Inés Quiroga** | paramédica del pueblo | busca a su hermano Nico, turnista en la mina | curación |
| **Bruno "Tano" Ferreyra** | camionero y mecánico | quiere huir solo; termina quedándose | reparar, abrir |
| **Malena Sosa** | agrimensora | hizo los planos de la veta y nadie la escuchó | mapas, puntería |
| **Elías Rivas** | ex guardia de Meridiana | sabía del primer brote y calló | asalto, claves |
| **Vera** (radio) | operadora de la represa | guía al grupo; está aislada | voz narradora |
| **Octavio Lanz** | director de la mina | quiere vender la sal antes de que se sepa | antagonista |

### Arco
El grupo se junta en el pueblo (cap. 1), descubre que la evacuación nunca fue pedida (2), recupera los planos (3), Elías confiesa (4), bajan a la mina y hallan a Nico vivo pero infectado, que les deja el registro de que el agua dulce disuelve la costra (5), llegan a la represa de Vera (6) y abren las compuertas para inundar el salar antes de la tormenta mientras Lanz intenta escapar con las muestras (7). Final: la veta queda bajo el agua; Lanz queda en la mina; Vera transmite las pruebas. El epílogo cambia según cuántos sobrevivan.

## 7. Campaña: 7 niveles

Cada capítulo: refugio inicial, recorrido, un puzle, un evento de horda, refugio final.

| # | Nivel | Escenario | Puzle (cooperativo) | Evento y final |
|---|---|---|---|---|
| 1 | **Turno de noche** | pueblo y estación de servicio | restaurar luz: buscar 3 fusibles y colocarlos según el esquema de la pared | alarma del surtidor; refugio en la comisaría |
| 2 | **Cordón** | control militar abandonado en la ruta | dos llaves giradas a la vez en garitas separadas + clave en los partes del puesto | portón lento: defender mientras sube |
| 3 | **El archivo** | oficinas inundadas de Meridiana | orientar 3 válvulas para vaciar el sótano sin electrificarlo; combinación repartida en planos (uno los lee, otro opera) | sirena del archivo; salida por techos |
| 4 | **Vía muerta** | playa ferroviaria de carga | armar el tren: cambios de vía desde la cabina guiados por un compañero en tierra | locomotora ruidosa: horda hasta partir |
| 5 | **Galería 9** | mina de sal, oscura | circuito de ventilación y montacargas por turnos; con linternas apagadas cerca de los Faroleros | derrumbe y carrera de salida |
| 6 | **La cuenca** | salar en plena tormenta de viento | alinear antenas/espejos para recuperar la señal de Vera; llevar una batería entre dos | jefe El Mojón en la estación de bombeo |
| 7 | **Compuertas** | represa | secuencia final de 3 estaciones separadas (presión, traba manual, mando) con relevo | asedio final, apertura, escape en el camión de Tano |

Reglas de puzles: resolubles solo con bots (con más tiempo), sin depender del chat de voz (marcadores y símbolos en pantalla), estado decidido por el host, pista automática a los 3 minutos, y `alForzar` para saltarlos en pruebas. Piezas reutilizables: palanca, recoger y colocar, código, dos a la vez, cargar entre dos, válvulas, cambio de vía, zona a defender.

## 8. Infectados propios y Director

| Tipo | Comportamiento | Cómo se contrarresta |
|---|---|---|
| **Salado** (común) | corre hacia el ruido, en masa | fuego y espacio |
| **Campanero** | su grito llama una horda | matarlo antes; delata su zumbido |
| **Anzuelo** | lanza un cable de cristal y arrastra a uno | un compañero corta o dispara |
| **Zancudo** | salta desde altura e inmoviliza | empujón o fuego de equipo |
| **Odre** | revienta en salmuera que ciega y atrae | matarlo lejos |
| **Costra** | blindado al frente, embiste y separa | flanquear, punto débil en la espalda |
| **Farolero** | pasivo en la oscuridad; la luz lo enfurece | apagar linternas, rodear |
| **El Mojón** (jefe) | enorme, arranca columnas y las tira | mover al equipo, explosivos |

**Director** (`DirectorZombi`, solo host): intensidad por jugador y ciclo subida → pico → descenso → relajación (§3), apariciones por distancia de flujo y fuera de la vista, presupuesto de especiales, botiquines y munición según estado del equipo, semilla registrada para reproducir partidas.

**Raciones y Mareas** (cartas, E6): el equipo elige 1 ración de 3 en cada refugio; el Director revela 1-3 mareas (niebla, más Campaneros, menos munición, apagón, objetivo extra). Primer lote: 16 raciones y 8 mareas, datos en `ScriptableObject`.

**Supervivencia del equipo:** caído → reanimable; segunda caída seguida más grave; muerto reaparece en el siguiente refugio o en un punto de rescate. Fuego amigo reducido según dificultad.

## 9. Cinemáticas y animaciones

- Apertura y cierre por capítulo, prólogo y epílogo: 16 piezas cortas (20-60 s), saltables por voto de la mayoría.
- Guiones en datos (tomas de cámara, subtítulo, línea de voz, acción de actor), reproducidos localmente a partir de una marca de tiempo del host. Sobre el enfoque de `CinematicaDeOperacion`; `com.unity.timeline` está en el proyecto si conviene para alguna toma.
- Sin `timeScale`; el juego se congela por estado, no por reloj.
- Voz: clips en `Resources/Audio/Zombis/<id>`; sin clip, solo subtítulo (como `VozDeCinematica`).
- Animaciones: **base procedural** (arrastrar pies, embestida, trepar, agarrar, caer, reanimar, convulsión), extendiendo `AnimacionProcedural`/`CuerpoBipedo`. Personas: reutilizar `AC_Soldado` y sus clips, más capas para cargar objetos y accionar palancas. Si el usuario aporta clips de zombi con licencia clara, se integran sin cambiar la lógica.
- Cada personaje necesita silueta, color y gorro/mochila distintos para reconocerse a distancia.

## 10. Supervivencia por olas

- 3 arenas sacadas de la campaña (estación de servicio, playa ferroviaria, represa). 1-4 jugadores.
- Ciclo: preparación (30 s, comprar munición, barricadas y torreta con chapas ganadas) → ola → descanso. Cada 5 olas, jefe y marea nueva.
- Reutiliza `Oleadas` (retraso, cantidad, intervalo, zona, tope de vivos) con una fórmula que escala cantidad, salud y mezcla según jugadores.
- Termina cuando cae todo el equipo; récord local de ola y tiempo por arena.

## 11. Decoración

- Kit modular de pueblo, ruta, industria, mina y represa: propio por código o a partir de `Assets/ARTS/SP_Arte`; cualquier recurso externo solo con licencia anotada.
- Relato ambiental por nivel: autos abandonados, carteles de evacuación, grafitis de refugio, costras de sal, grabadoras con notas.
- Ambiente: niebla, viento con sal, luces que fallan, charcos (reutilizar `Efectos/`).
- Presupuesto por escena: fijar draw calls y fps objetivo en E1, comprobar con `-spmetrics`. La decoración no puede tapar rutas del NavMesh.

## 12. Etapas y criterios de aceptación

Orden estricto E0 → E1; luego E2 en adelante. Cada etapa cierra con la suite actual en `OK`, sin errores de consola, build y capturas revisadas.

### E0 — Preparación (no necesita App ID)
Probar Fusion en una copia del proyecto si el SDK ya está; puntos compartidos de §5.1; `ISesion`, `ComandoDeJugador`, `SesionLocal`; prototipo de 40 infectados.
**Aceptación:** la campaña actual se comporta igual (suite `OK`); 40 infectados dentro del presupuesto de fps acordado.

### E1 — Primera jugable: **co-op en el nivel 1** (necesita App ID y SDK)
Nivel 1 completo en blockout vestido, driver zombi, bots, Salado + Campanero + Anzuelo, Director básico, puzle de fusibles, caída/reanimación, refugios, sala por código, intro y final del capítulo.
**Aceptación:**
- Se termina de principio a fin solo con 3 bots y sin internet.
- Dos PC en redes distintas entran con un código y terminan el nivel 3 veces seguidas sin desincronizaciones (puertas, fusibles, muertes, fase).
- 4 instancias sin superar el tope de ancho de banda que se fije tras medir (orientativo: 100 KB/s de subida del host).
- Entrar a mitad de partida toma un bot; salir lo devuelve; si sale el anfitrión hay aviso y vuelta al menú sin errores.
- Jugar la campaña antigua después de una sesión online funciona igual (estáticos limpios).

### E2 — Piezas de puzle y niveles 2-3
Kit de puzles, Zancudo y Odre, guardado por refugio.
**Aceptación:** cada puzle se resuelve con 1 humano y con 4; continuar carga el refugio correcto.

### E3 — Supervivencia por olas
**Aceptación:** 10 olas seguidas estables en las 3 arenas (2 de ellas provisorias si su nivel aún no existe), solo y en co-op.

### E4 — Niveles 4-5
Carga entre dos, cambios de vía, oscuridad, Costra y Farolero.
**Aceptación:** terminables con bots; sin atascos en 20 corridas automáticas.

### E5 — Niveles 6-7 y cierre de la historia
El Mojón, asedio final, epílogo, 16 cinemáticas.
**Aceptación:** la campaña se completa de 1 a 7 con la historia entendible sin leer este documento.

### E6 — Cartas y robustez online
Raciones y Mareas, dificultades, lista de salas, reconexión; migración de anfitrión solo si Fusion la permite con costo razonable.
**Aceptación:** reconexión al mismo puesto; cada carta tiene una comprobación.

### E7 — Decoración final, sonido, equilibrio y video
**Aceptación:** capturas de los 7 niveles sin piezas de blockout visibles; presupuesto de fps cumplido; prueba con el usuario y 1-3 amigos.

### Pruebas
En el contenedor: suite, checks nuevos con `SesionLocal`, bots que recorren cada nivel, simulación de latencia en una capa propia. Red real: build en las PC del usuario con registro de partida para devolver.

## 13. Riesgos

| Riesgo | Impacto | Mitigación |
|---|---|---|
| Fusion no declara soporte para Unity 6000.6 | puede no compilar o fallar el weaver | probarlo primero en una copia; alternativas en orden: parche de Photon, mover el proyecto a 6000.3 LTS (costoso, requiere aprobación), otra librería de red |
| El contenedor no llega a Photon | no se puede verificar la red aquí | diseño sin SDK + pruebas del usuario; instrucciones y registros claros |
| Acoplamiento a un jugador y estáticos | errores en la campaña | escenas y código aparte, suite antes y después |
| Hordas: CPU y ancho de banda | tirones | tope de vivos, reciclado, medir en E1 |
| Sin migración de anfitrión | se pierde la partida | punto de control por refugio |
| 7 niveles es mucho contenido | niveles repetidos o vacíos | kit modular, builders, un nivel patrón aprobado en E1 |
| Sin modelos ni clips de zombi | aspecto pobre | procedural con siluetas claras; aportes opcionales del usuario |
| Escenas binarias con varios agentes | conflictos | un dueño por escena; generar por builder |
| App ID o SDK en un repo público | consumo de CCU ajeno, redistribución | App ID fuera de git; revisar la licencia del SDK antes de versionarlo (`*.dll` va por LFS) |
| Parecido con L4D2/B4B | problema de propiedad | nombres, diseños, voces y música propios |

## 14. Qué se necesita del usuario

1. **App ID de Photon Fusion 2:** crear cuenta gratuita en [photonengine.com](https://www.photonengine.com/), "Create a new app", tipo **Fusion**, versión **2**. Se pega en `PhotonAppSettings` dentro de Unity (Tools → Fusion → Fusion Hub). No hace falta enviar contraseña a nadie.
2. **SDK:** descargar el [paquete 2.1.4](https://downloads.photonengine.com/download/fusion/photon-fusion-2.1.4-stable-2500.unitypackage) e importarlo (Assets → Import Package), o dejar el archivo disponible para el contenedor, que no se comprobó que pueda bajarlo.
3. Para probar E1: dos PC (o dos personas) y devolver los registros.
4. Confirmar: co-op sin PvP; hasta 4 jugadores; nombre e historia de "Sal Negra"; si habrá actores de voz o solo subtítulos.
5. Opcional: clips de animación o modelos de zombi con licencia que permita usarlos.

Sin los puntos 1 y 2 se puede hacer E0 y la parte sin red de E1.
