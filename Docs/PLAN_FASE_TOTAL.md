# PLAN — FASE TOTAL

Plan de la fase pedida en `Docs/PEDIDO_FASE_TOTAL.md`. Rama: `claude/eloquent-lamport-jxgv5x` (HEAD `70047be2` al escribirlo).
Estado al escribirlo: se leyó el código y los planes anteriores; no se lanzó Unity ni se tocó código.

**Contexto de ejecución.** El usuario pidió paralelizar todo. Ya hay diez agentes trabajando, cada uno en su rama y worktree (`/home/user/wt/<nombre>`, ramas `coh/<nombre>`): `goap`, `dda`, `enemigos`, `clima`, `vehiculos`, `moba`, `historia`, `vfx`, `rts`, `red`. La auditoría 1 se escribe en `Docs/AUDITORIAS_TOTAL/A01.md`. Al escribir este plan esas ramas no tenían commits todavía (solo `coh/moba` tenía archivos sin versionar en `Scripts/Moba/`). Por eso este documento **no describe lo que hicieron**: fija el contrato que cada módulo debe cumplir, cómo se integran, qué falta después y las auditorías 2 a 10. Donde la implementación elija otro diseño, vale la implementación si cumple el criterio de aceptación; la auditoría mide contra el criterio.

Índice: 1 Pedido y trazabilidad · 2 Punto de partida · 3 Reglas · 4 Módulos y propiedad de archivos · 5 Enemigos (100+) · 6 GOAP · 7 Dificultad adaptativa · 8 MOBA · 9 Ambiente · 10 Secuencias sobre vehículos · 11 Historia · 12 Efectos · 13 Rendimiento y disco · 14 Integración · 15 Etapas · 16 Auditoría Fable · 17 Riesgos · 18 Pendiente del usuario

Abreviaturas: `S/` = `Assets/_Project/Scripts/` · `T/` = `Docs/FASE_TOTAL/` · INT = integrador (único que lanza Unity, fusiona y toca archivos compartidos).

---

## 1. Pedido y trazabilidad

Cada frase del pedido contra lo que hay hoy en el código (verificado con búsquedas y lectura; "no hay" significa cero coincidencias en `S/`).

| # | Pedido | Qué existe hoy | Qué falta | Sección | Etapa |
|---|---|---|---|---|---|
| T1 | Modo RTS | Vista táctica y órdenes en la campaña (`Operacion/MandoTactico.cs`, `ChecksBugs104.Rts.cs`); Dominio tiene economía, tienda y comandante rival (`Dominio/Economia.cs`, `TiendaDeUnidades.cs`, `ComandanteIA.cs`, `MandoDeDominio.cs`) | No hay un modo que se llame y se juegue como RTS desde el menú: es una vista dentro de otros modos. Rama `coh/rts` | §4 | E2 |
| T2 | Captura la bandera | **No hay bandera que se lleve.** `Dominio/Bandera.cs` mide presencia en un radio (`Contiene`, `Progreso01`); no existe portador | Variante con bandera transportable. Rama `coh/rts` | §4 | E2 |
| T3 | Captura de puestos | Existe: Dominio, 5 banderas A–E por presencia (`ReglasDeDominio.CantidadDeBanderas = 5`), escenas `SC_Dominio` y `SC_DominioBruma` | Solo mejoras (enemigos nuevos, clima) | §14 | E3 |
| T4 | Campaña | Existe: Tutorial, Operación (N1–N2) y niveles 3–5 (`Niveles/Nivel3_PuenteCortado.cs`, `Nivel4_RefineriaEnLlamas.cs`, `Nivel5_LaAntena.cs`) | Capítulos nuevos con ambiente y vehículos | §11 | E4 |
| T5 | Zombis | Existe: "Sal Negra", 7 escenas `SC_Zombi_N1..N7`, 3 arenas de olas, 8 infectados más `JefeDeOlas` | Mejoras: tipos nuevos, director adaptativo, clima | §14 | E3 |
| T6 | Multijugador | Solo la capa local: `Red/ISesion.cs`, `SesionLocal.cs`, `ComandoDeJugador.cs`. No hay `SesionFusion`; `SP_FUSION` aparece solo en un comentario; Photon no está en `Packages/manifest.json` | Todo lo de red. **No se puede probar aquí** (§18). Rama `coh/red` | §14.4 | E5 (sin verificar) |
| T7 | Historia con varios actores y capítulos | Existe en zombis: 6 personajes, 7 capítulos, tomas con subtítulo y voz opcional (`Zombis/HistoriaSalNegra.cs`, `Campana/HistoriaDeCampana.cs`, `Final/PersonajeDeHistoria.cs`). La campaña militar tiene guion de un solo narrador (`Docs/GuionDelComandante.md`) | Historia de la campaña militar con elenco. Rama `coh/historia` | §11 | E4 |
| T8 | Modo MOBA | No hay (las coincidencias de "carril" son calles de la ciudad) | Todo. Rama `coh/moba` | §8 | E2 |
| T9 | Más de 100 tipos de enemigos con mecánicas y estética distintas | 23 contados: Común, Francotirador, Pesado, Escudero, Perro, Tanque jefe, Helicóptero enemigo, Torreta; Dron, Fogonero, Mortero, Mula, Oficial, Zapador (`EnemigoDeCampo`); Salado, Campanero, Anzuelo, Zancudo, Odre, Costra, Farolero, Mojón, Jefe de olas (`Infectado`) | 77 o más, y un criterio que diga qué cuenta como "distinto". Rama `coh/enemigos` | §5 | E1–E3 |
| T10 | Dificultad adaptativa | Existe una parcial: `Core/DificultadAdaptativa.cs` mueve solo el daño enemigo (x0,7 a x1,6) según vida media y caídos; no corre en el tutorial ni en la suite. `Zombis/DirectorZombi.cs` regula hordas por intensidad | Más palancas, todos los modos, y una medida de que funciona. Rama `coh/dda` | §7 | E1–E3 |
| T11 | GOAP | No hay. `Ai/AiBrain*.cs` es una máquina de 8 estados (`AiState`) repartida en 13 parciales, unas 4.000 líneas | Planificador y su convivencia con `AiBrain`. Rama `coh/goap` (`S/Ai/Goap/`) | §6 | E1 |
| T12 | Muchos efectos visuales | 36 efectos de campo (`Efectos/CB01..CB36`) con presupuesto (`PresupuestoDeEfectos.cs`) y el módulo `Assets/E_VFX` | Efectos de lo nuevo. Rama `coh/vfx` | §12 | E1–E4 |
| T13 | Tornados y huracanes | No hay. Lo más cercano es visual: `Zombis/Final/TormentaDeSal.cs` (granos que cruzan la cámara), `CB28_Viento`, `CB30_Tormenta` | Todo lo que afecta al juego. Rama `coh/clima` | §9 | E1–E3 |
| T14 | Trenes que hacen daño | Hay un tren de decorado y puzle en `Zombis/Campana/NivelViaMuerta.cs`; no se encontró código que dañe. `Vehicles/Atropello.cs` ya resuelve atropellos de vehículos | Tren con horario que atropella | §9 | E1–E3 |
| T15 | Helicópteros | `Mision/Helicoptero.cs` (extracción, con dos artilleros de IA en `PivoteMetralleta`), `Operacion/HelicopteroEnemigo.cs` (jefe), `HeliDeDescarga.cs` | Como peligro de ambiente y como puesto del jugador | §9, §10 | E1–E3 |
| T16 | Manejar motos en bosques | No hay moto. Hay vegetación (`Core/Vegetacion.cs`) | Todo. Rama `coh/vehiculos` | §10 | E1–E4 |
| T17 | Disparar desde lanchas o helicópteros | No hay lancha. En el helicóptero disparan artilleros de IA, no el jugador | Todo | §10 | E1–E4 |
| T18 | Docenas de repos con skills y plugins | Hecho como investigación: `Docs/INVESTIGACION_REPOS.md`, 52 repositorios con licencia y recomendación. Nada instalado ni clonado | Decidir qué se usa (§3 R9) | §3 | E0 |
| T19 | Fable audita todo, video completo con logs, mínimo 10 iteraciones | Herramientas: `Tools/Linux/piloto.sh` (player bajo Xvfb, video + audio + log), `montar_video.sh`, `Core/GrabadorDePartida.cs` (Editor, `eventos.jsonl`), `Core/MetricasDeBuild.cs` (`-spmetrics`). Auditoría 1 en curso | Auditorías 2 a 10 | §16 | todas |
| T20 | "Campañas y zombies todo todo mejóralo" | — | Lo nuevo entra en los modos que ya existen | §14.3 | E3 |

**Supuestos a confirmar con el usuario** (§18): que "captura la bandera" es la variante clásica de llevar la bandera (hoy no existe) y "captura de puestos" es el Dominio actual.

## 2. Punto de partida (verificado)

| Hecho | Consecuencia |
|---|---|
| Todo `SP.*` compila en Assembly-CSharp, sin asmdef propio | Los módulos nuevos no pueden aislarse por ensamblado; se aíslan por carpeta y espacio de nombres |
| `Ai/WorldSimulationDriver.Step(dt)` es el único camino de simulación que comparten el juego y la suite (`HeadlessTestRunner`) | Todo sistema nuevo se engancha ahí con **una** llamada (§14.1); un `Update` propio queda sin cobertura |
| Los enemigos especiales son un `Soldier` anfitrión con cerebro anulado (`KitDeEnemigo.AnularCerebro`) y cuerpo por código (`CuerpoBipedo`, `MallaProcedural`, `AnimacionProcedural`); los infectados son `Infectado`, liviano, sin `Soldier` | Hay dos anfitriones. El catálogo de enemigos debe servir a los dos |
| `KitDeEnemigo.AvisoMinimo = 0.8f`: todo ataque se anuncia | Se conserva como regla del catálogo |
| `HordaZombi.Tope = 40`; `WorldSimulationDriver.DistanciaLod = 120` | Topes de partida del presupuesto (§13) |
| Estáticos reiniciados con `[RuntimeInitializeOnLoadMethod(SubsystemRegistration)]` y `Core/ReinicioDeEstaticos.cs` | Regla para todo estático nuevo |
| Las escenas `.unity` se generan con builders de Editor; los `.meta` los crea Unity | Escenas y `.meta` nuevos: solo INT |
| Cola de Unity `Tools/Linux/unity_cola.sh` (un Editor a la vez, candado `/tmp/sp_unity.lock`); compilación sin Unity `Tools/Linux/compilar_sombra.sh`; verificador `Tools/Ci/verificar_estatico.py` | Los agentes validan sin lanzar Unity |
| Pruebas por atributo: `ChecksCoherencia` (parcial, `[Coherencia("COH-...")]`) | Las pruebas nuevas siguen ese patrón en archivos propios |
| Máquina: 4 núcleos, 15 GB de RAM, sin GPU (el player dibuja por software bajo Xvfb). Disco libre: 12 GB al escribir esto | §13 |
| Última medición registrada (`Docs/FASE_COHERENCIA/auditoria/R1_A5_rendimiento_audio.md`): mediana de cuadro 6,4 ms en CPU; los 36 efectos, 0,2 ms | Punto de comparación hasta que E0 fije la línea base nueva |

## 3. Reglas (valen para todos los módulos)

- **R1 Propiedad.** Cada agente escribe solo en su carpeta (§4). Los archivos compartidos los toca INT, a pedido escrito en `T/PEDIDOS_A_INT.md`.
- **R2 Simulación por `Tick(dt)`**, sin `Time.time` en la lógica, azar con semilla (`System.Random`), para probar sin gráficos y repetir partidas.
- **R3 Sin búsquedas de escena** en runtime (`Find*`, `Camera.main`, `Resources.Load` sin caché). Usar `ActorRegistry`, `WorldSystemsRegistry`, `CamaraPrincipal.Actual`, `RecursosCache`.
- **R4 Estáticos** mutables: se reinician en `SubsystemRegistration`.
- **R5 Sin basura por cuadro**: pools, materiales compartidos con `MaterialPropertyBlock`, nada de `Instantiate`/`Destroy` en combate.
- **R6 Presupuesto declarado**: cada enemigo, peligro y efecto declara su tope simultáneo y su costo; ver §13.
- **R7 Listo para red, sin red**: lo que el jugador hace entra como `SP.Red.ComandoDeJugador`; daño, apariciones y azar los decide quien tiene `ISesion.TengoAutoridad`; nada escribe `Time.timeScale` (usar `Core/RelojDeJuego`).
- **R8 Contenido original.** Nombres, personajes, diseños, textos y sonidos propios. De otros juegos solo se toman ideas generales de género. Ningún nombre, mapa, héroe, habilidad ni enemigo reconocible.
- **R9 Código ajeno.** Por defecto, los 52 repositorios de `INVESTIGACION_REPOS.md` son lectura. Para incorporar código hacen falta las cuatro cosas: licencia MIT, Apache-2.0, BSD o CC0 leída en el archivo `LICENSE` (no en la portada); commit fijado; lectura completa del código que entra; sin binarios, sin código de red y sin scripts de Editor que se ejecuten solos. Se anota en `T/TERCEROS.md`. Skills, plugins y servidores MCP cambian la configuración del agente: solo con aprobación explícita del usuario.
- **R10 Avisos**: todo ataque o peligro se anuncia con sonido y luz al menos 0,8 s antes (peligros de ambiente: 3 s).
- **R11 Texto en pantalla** en castellano, HUD en mayúsculas sin tilde (estilo actual).
- **R12 Entrega de cada módulo**: código, pruebas `TOT-*` en su archivo de pruebas, y una nota de 10 líneas en `T/<modulo>.md` (qué hace, cómo se prueba, límites).
- **R13 No reclamar de más.** Cada número del pedido (100 enemigos, 10 auditorías) se informa con el valor medido, aunque quede por debajo.

## 4. Módulos y propiedad de archivos

Carpetas esperadas. Si un agente ya eligió otro nombre, vale el suyo y se corrige esta tabla en la integración.

| Rama | Módulo | Carpeta propia | Pruebas | Lee de (sin editar) |
|---|---|---|---|---|
| `coh/goap` | Planificador GOAP | `S/Ai/Goap/` | `TOT-GOAP-*` | `AiBrain`, `SoldierMotor`, `Coberturas`, `NavService` |
| `coh/dda` | Dificultad adaptativa | `S/Adaptativa/` | `TOT-DDA-*` | `DificultadAdaptativa`, `DirectorZombi`, `EventBus` |
| `coh/enemigos` | Catálogo de enemigos | `S/Bestiario/` | `TOT-BES-*` | `KitDeEnemigo`, `Infectado`, `CuerpoBipedo`, `MallaProcedural` |
| `coh/clima` | Ambiente | `S/Ambiente/` | `TOT-AMB-*` | `Atropello`, `Helicoptero`, `CB28`, `CB30` |
| `coh/vehiculos` | Secuencias sobre vehículos | `S/Secuencias/` | `TOT-SEC-*` | `PivoteMetralleta`, `Vehicle`, `Vegetacion` |
| `coh/moba` | MOBA | `S/Moba/` | `TOT-MOBA-*` | `Oleadas`, `TorretaFija`, `Economia`, `Cuartel` |
| `coh/historia` | Historia y campaña | `S/Historia/` | `TOT-HIS-*` | `Toma`, `VozDeCinematica`, `DirectorDeNivelBase` |
| `coh/vfx` | Efectos | `S/Efectos/Total/` | `TOT-VFX-*` | `EfectoDeCampo`, `PresupuestoDeEfectos`, `PoolDeCampo` |
| `coh/rts` | Modo RTS y bandera transportable | `S/Rts/`, `S/Estandarte/` | `TOT-RTS-*`, `TOT-CTF-*` | `Dominio/*`, `MandoTactico` |
| `coh/red` | Capa de red | `S/Red/` (archivos nuevos) | `TOT-RED-*` | `ISesion`, `SesionLocal` |

**Compartidos (solo INT):** `Ai/WorldSimulationDriver.cs`, `Ai/AiBrain*.cs`, `Actors/Soldier*.cs`, `Combat/*`, `Enemigos/KitDeEnemigo.cs`, `Zombis/Infectado.cs`, `Zombis/NivelZombi.cs`, `Zombis/DirectorZombi.cs`, `Niveles/ComposicionDeEnemigos.cs`, `Core/DificultadAdaptativa.cs`, `Core/ProgresoDeNiveles.cs`, `Presentation/MainMenuController.cs`, `Presentation/GenericSfx.cs`, `Editor/CliBuilder.cs`, `Editor/HeadlessTestRunner*.cs`, `ProjectSettings/*`, todas las escenas y todos los `.meta`.

**Pruebas nuevas:** clase parcial `SP.EditorTools.ChecksTotal`, un archivo por módulo dentro de su carpeta (`<carpeta>/Editor/ChecksTotal.<Modulo>.cs`), métodos con atributo `[Total("TOT-...")]` que devuelven la lista de fallas, y un `CorrerTodos` que escribe `Logs/total_checks.tsv` (id, resultado, milisegundos, falla). El esqueleto de la clase y del atributo lo crea INT.

## 5. Enemigos: más de 100 tipos realmente distintos

### 5.1 Arquitectura por datos

Un tipo es una fila de datos, no una clase. La fila combina piezas reutilizables:

```
DefinicionDeEnemigo { id, nombre, familia, anfitrion (Soldado | Infectado),
  chasis, movimiento, ataque, rasgo, alMorir,          // la firma mecánica (5 casillas)
  respuesta,                                            // cómo se lo vence
  silueta (piezas), paleta, acento, sonidoDeAviso,      // la estética
  vida, velocidad, dano, topeSimultaneo, costoDeDirector }
```

| Casilla | Opciones previstas |
|---|---|
| Chasis (10) | bípedo, bípedo pesado, cuadrúpedo, reptante, volador, rodante u oruga, fijo, embarcación, moto, gigante |
| Movimiento (10) | directo, flanqueo, mantener distancia, emboscada, salto, órbita aérea, carga en línea, enterrarse y reaparecer, patrulla de ruta, montado |
| Ataque (12) | golpe, ráfaga, tiro preciso con aviso, área lanzada, cono, embestida, agarre o arrastre, explosión propia, trampa o mina, invocar, marcar para otros, ninguno (apoyo) |
| Rasgo (30 o más) | escudo frontal, blindaje por zonas, punto débil, cura, aura que potencia, llama refuerzos, interfiere la radio, ciega, se camufla quieto, reacciona a la luz, reacciona al ruido, roba munición, repara máquinas, levanta cobertura, se enfurece al quedar solo, revive una vez, apaga luces, derriba árboles para cortar el paso, se ancla contra el viento, vuela con viento a favor, salta entre vehículos, arrastra al agua, contagia charcos, y otros |
| Al morir (6) | nada, explota, deja charco, suelta botín, da la alarma, se divide |

- **Dos anfitriones, una definición.** `EnemigoModular : EnemigoDeCampo` (lo ven balas, aliados, minimapa y conteos) e `InfectadoModular : Infectado` (liviano, para hordas). Las piezas trabajan contra una interfaz chica (`ICuerpoDeEnemigo`: posición, moverse, salud, objetivos, anunciar) y no saben en cuál viven.
- **Tablas en C#**, un archivo parcial por familia (`CatalogoDeEnemigos.<Familia>.cs`): no necesita `.meta` de assets ni Unity para editarse, y varias personas pueden cargar familias sin pisarse.
- **Cuerpo por piezas**: la silueta se arma con `MallaProcedural` y `KitDeEnemigo.Pieza`; chasis nuevos (cuadrúpedo, reptante, volador) agregan su esqueleto junto a `CuerpoBipedo`.
- Los 23 tipos existentes se **registran** en el catálogo con su firma, sin reescribirlos.
- Solo los tipos "con cabeza" (oficiales, cazadores, élites, jefes, héroes del MOBA) usan GOAP (§6). El resto decide con sus piezas, sin planificador.

### 5.2 Qué cuenta como "distinto" (criterio verificable)

Un tipo cuenta para los 100 solo si pasa las cuatro pruebas. Lo que no pasa se llama **variante** y se informa aparte.

| # | Criterio | Prueba automática |
|---|---|---|
| D1 Mecánica | Su firma difiere en **2 o más de las 5 casillas** de la de cualquier otro tipo. Diferencias solo de números (vida, daño, velocidad) o de color no cuentan | `TOT-BES-FIRMA`: compara todos los pares |
| D2 Efecto real | Su rasgo cambia el resultado de un combate: en una arena simulada con semilla fija, la partida con el rasgo y sin él difieren en una medida observable declarada por el rasgo (daño recibido, tiempo, bajas, posición) | `TOT-BES-RASGO-<id>`, una por rasgo |
| D3 Respuesta | Un bot que aplica la `respuesta` declarada recibe al menos 25 % menos daño que un bot que solo dispara de frente. Como máximo 15 % del catálogo puede declarar "fuego directo" | `TOT-BES-RESPUESTA` |
| D4 Estética | Silueta distinguible: se dibuja en CPU la máscara de frente y de perfil (64×64, en metros reales, a partir de las mallas) y la superposición con cualquier otro tipo es de 0,80 o menos, o el tamaño difiere 1,3 veces o más. Además: nombre único y sonido de aviso propio dentro de su familia | `TOT-BES-SILUETA` y hoja de siluetas `T/bestiario_siluetas.png` |

Reglas de honestidad:
- El número oficial es el que escribe `TOT-BES-CONTEO` en `T/ESTADO.md` (tipos que pasan D1–D4, variantes, existentes). Ese número es el que se muestra en el menú del bestiario.
- Se apunta a **112** definiciones (23 existentes + 89 nuevas) para tener margen. Si pasan menos de 100, se dice cuántos y qué faltó.
- D4 mide forma, no belleza: que se vean bien lo juzga la auditoría sobre capturas (§16).

### 5.3 Familias (propuesta de reparto de las 89 nuevas)

| Familia | Nuevos | Anfitrión | Ejemplos de mecánica (nombres provisorios y propios) |
|---|---|---|---|
| Infantería de la milicia | 16 | Soldado | Señalero (marca para morteros), Camillero (levanta caídos), Rompefilas (carga con ariete), Humero (cortina que ciega), Sogueador (tira del arma), Paracaidista (cae detrás), Centinela (inmóvil, tiro preciso), Remachador (levanta cobertura) |
| Máquinas y drones | 14 | Soldado | Enjambre (muchos y frágiles), Zumbador (interfiere radio), Oruga minadora, Foco (ciega con luz), Reparador, Torreta plegable, Globo vigía (da la alarma) |
| Animales adiestrados | 4 | Soldado | Rastreador (sigue por rastro), Jauría (se enfurece al quedar uno), Halcón (señala al jugador) |
| Vehículos ligeros y tripulados | 12 | Soldado | Motorista lancero, Sidecar con ametralladora, Lancha rápida, Lancha minadora, Camioneta artillada, Helicóptero ligero, Vagón blindado |
| Infectados de la sal | 24 | Infectado | Escarbador (sale del suelo), Vidriero (se parte en dos), Ancla (aguanta el viento y ata), Eco (repite el ruido y desvía hordas), Sifón (roba munición), Velero (planea con el viento) |
| Infectados del agua y la tormenta | 10 | Infectado | Buzo (arrastra al agua), Pararrayos (peligroso con tormenta), Flotador (deja charcos) |
| Élites y jefes | 9 | ambos | uno por capítulo nuevo y por modo; todos con fases y punto débil |

Los nombres finales los fija el módulo; ninguno puede coincidir con el de un enemigo de otro juego (R8, lo revisa la auditoría 3).

### 5.4 Aceptación del módulo
`TOT-BES-FIRMA`, `-RASGO-*`, `-RESPUESTA`, `-SILUETA`, `-CONTEO` en verde; `TOT-BES-AVISO` (todo ataque avisa 0,8 s o más); `TOT-BES-TOPE` (ningún tipo supera su tope simultáneo); **Polígono** jugable: una escena donde se elige cualquier tipo del catálogo y se lo enfrenta, con ficha en pantalla (nombre, rasgo, respuesta).

## 6. GOAP propio y liviano

### 6.1 Contrato
- **Estado del mundo**: hasta 64 hechos booleanos en un `ulong` por agente (tengo blanco, blanco visible, a cubierto, con munición, herido, aliado caído cerca, viento fuerte, etc.). Los hechos se actualizan con sensores baratos, no cada cuadro.
- **Acción**: máscaras de precondición y de efecto, costo (puede depender del contexto) y un ejecutor con `Empezar / Tick(dt) / Terminar` que usa lo que ya existe (`SoldierMotor`, `WeaponHolder`, `Coberturas`, `NavService`). Las acciones no reimplementan moverse ni disparar.
- **Meta**: máscara deseada y prioridad calculada (sobrevivir, eliminar blanco, proteger aliado, tomar posición, cumplir orden).
- **Planificador**: A* hacia adelante sobre máscaras, profundidad máxima 6, tope de 256 nodos por plan, memoria reservada de antemano (cero basura).
- **Reparto en el tiempo**: cola global con tope de planes por cuadro; se replanifica cuando cambia un hecho relevante, falla una acción o pasan 2–3 s, nunca cada cuadro.
- **Depuración**: cada agente guarda su último plan (meta, acciones, costo) y lo escribe en el log con prefijo `GOAP` al cambiar.

### 6.2 Convivencia con la IA actual
- `AiBrain` **no se reemplaza**: sigue manejando a la escuadra aliada y a los soldados comunes. Tiene años de arreglos y la suite la cubre.
- GOAP maneja solo a quien lo pide: enemigos "con cabeza" del catálogo, héroes del MOBA y acompañantes de historia. En un `Soldier`, el cerebro viejo se anula con `KitDeEnemigo.AnularCerebro` (el mismo mecanismo de los enemigos de campo) y el agente GOAP toma el cuerpo.
- Un solo cerebro por cuerpo: `TOT-GOAP-UNICO` falla si un soldado tiene `AiBrain` activo y agente GOAP a la vez.
- Las hordas no planifican.

### 6.3 Aceptación
| Prueba | Criterio |
|---|---|
| `TOT-GOAP-PLAN` | Para 12 situaciones de tabla, el plan hallado es el esperado y es el de menor costo |
| `TOT-GOAP-SINPLAN` | Sin plan posible devuelve "sin plan" dentro del tope de nodos y el agente cae a una conducta segura |
| `TOT-GOAP-COSTO` | 12 agentes replanificando: 0,5 ms por cuadro o menos de media en esta máquina; ningún plan supera 0,3 ms |
| `TOT-GOAP-BASURA` | 0 bytes asignados por cuadro tras el calentamiento |
| `TOT-GOAP-DETERMINISMO` | Misma semilla, mismos planes en dos corridas |
| `TOT-GOAP-JUEGO` | En el Polígono, un oficial GOAP que queda sin munición se cubre y recarga; herido, se retira; con un aliado caído cerca y sin amenaza, lo levanta. Tres conductas vistas en el log con sus planes |

## 7. Dificultad adaptativa medible

### 7.1 Contrato
- **Una estimación de desempeño** por partida (0 a 1), calculada cada pocos segundos con señales ya publicadas en `EventBus`: daño recibido por minuto, caídos, puntería, tiempo por objetivo contra un tiempo de referencia, botiquines usados.
- **Palancas** (cada modo declara cuáles usa): daño enemigo (la actual), tamaño y ritmo de las tandas, presupuesto de especiales, error de puntería enemiga, duración de los avisos, reposición de munición y botiquines.
- **Límites**: cada palanca con mínimo, máximo y paso máximo por evaluación. Lo que cambia cuántos enemigos aparecen se aplica solo entre encuentros, no en medio de una pelea.
- La dificultad elegida (`Dificultad`) fija el centro; la adaptativa se mueve alrededor. Se puede apagar en opciones. En tutorial y en la suite queda fija, como hoy.
- `Core/DificultadAdaptativa.cs` pasa a ser una palanca del sistema nuevo (cambio de INT).
- **Registro**: una línea `ADAPT` por evaluación (tiempo, modo, desempeño, valor de cada palanca) en el log de sesión y en `Logs/adapt_<modo>.csv`.

### 7.2 Cómo se mide que funciona
Tres bots de habilidad fija (novato, medio, experto: difieren en puntería, tiempo de reacción y uso de cobertura) juegan el mismo encuentro con la misma semilla, con la adaptativa apagada y prendida, 10 partidas cada combinación, sin dibujar.

| Prueba | Criterio |
|---|---|
| `TOT-DDA-ACERCA` | La distancia entre novato y experto en "vida de la escuadra al terminar el encuentro" se reduce 40 % o más con la adaptativa prendida |
| `TOT-DDA-BANDA` | Con la adaptativa prendida, los tres bots terminan los encuentros con vida media de escuadra entre 35 % y 75 % en 8 de cada 10 partidas |
| `TOT-DDA-ESTABLE` | Ninguna palanca cambia de sentido más de 2 veces por minuto ni sale de sus límites |
| `TOT-DDA-JUSTA` | El experto no gana menos partidas con la adaptativa que sin ella por más de 10 puntos (no castiga jugar bien) |
| `TOT-DDA-APAGADA` | Apagada, el juego es idéntico al de hoy (misma semilla, mismo resultado) |
| `TOT-DDA-MODOS` | Hay registro `ADAPT` en campaña, zombis, olas, Dominio y MOBA |

Los umbrales 40 %, 35–75 % y 10 puntos son objetivos de partida; si la primera medición muestra que no son alcanzables, se cambian **por escrito** en `T/ESTADO.md` con la medición al lado, no en silencio.

## 8. Modo MOBA original: **BRECHA**

Diseño propio; del género solo se toma la estructura general (dos bases, carriles, tropas que salen solas, héroes que suben de nivel).

> **Lo construido (28/12, hallazgo A02-40 cerrado; el usuario delegó la decisión: "hacé lo que veas mejor").** El modo se llama en el juego *Cruce de Vías* y cumple
> este diseño en mapa (2 carriles y vía de tren), equipos (3 contra 3 con GOAP), relevo entre héroes, tropas, torres, Núcleo,
> campamentos neutrales, Convoy y tren (`TOT-MOBA-*` en `S/Moba/Editor/ChecksCoherencia.Moba.cs`). Se aparta en tres puntos, que
> se **aceptan tal como están**: hay **8 héroes** (no 6), cada uno con **4 habilidades** (no 2 más una definitiva) y el
> nivel llega a **15** (no a 10). La **vista táctica** para ordenar "empujar carril" o "defender" **no se hizo y queda descartada
> por ahora**. Sigue pendiente `TOT-MOBA-ORIGINAL` (revisión de nombres de héroes, habilidades y mapa contra R8).

- **Mapa**: dos carriles y, entre ambos, una vía de tren en uso. El tren cruza con horario (§9) y parte el mapa en dos durante unos segundos: es la pieza que lo distingue.
- **Equipos**: 3 contra 3. Un humano y dos compañeros con GOAP contra tres rivales con GOAP.
- **Relevo**: el jugador puede pasar de un héroe de su equipo a otro (la posesión que ya es la identidad del juego) con enfriamiento; el héroe que deja sigue con GOAP. También puede abrir la vista táctica para ordenar "empujar carril" o "defender".
- **Héroes**: 6 al inicio, hechos sobre las clases que ya existen; cada uno con 2 habilidades y una definitiva, nivel 1 a 10 dentro de la partida.
- **Tropas**: tandas cada 30 s por carril (sobre `Niveles/Oleadas.cs`), 2 torres por carril y lado (`Vehicles/TorretaFija.cs`), y el **Núcleo** de cada base. Gana quien destruye el Núcleo rival.
- **Zona neutral**: campamentos con enemigos del catálogo (§5) que dan ventajas temporales; el objetivo mayor es el **Convoy**: quien lo escolta al cruce consigue que el próximo tren descargue refuerzos en su carril.
- **Economía**: chapas por bajas y objetivos; tienda de 8 mejoras en la base (sobre `Dominio/Economia.cs` y el patrón de `TiendaDeUnidades`).
- **Duración objetivo**: 15 a 20 minutos. La adaptativa (§7) regula a los rivales.

| Prueba | Criterio |
|---|---|
| `TOT-MOBA-PARTIDA` | Seis bots terminan una partida con un ganador entre 8 y 30 minutos, en 10 semillas, sin excepciones ni atascos |
| `TOT-MOBA-PAREJO` | Con bots iguales en ambos lados, ningún lado gana más de 7 de 10 |
| `TOT-MOBA-HEROES` | Cada habilidad de cada héroe tiene una prueba de efecto; ningún héroe gana más de 65 % ni menos de 35 % en duelos espejo |
| `TOT-MOBA-RELEVO` | Pasar de héroe conserva vida, nivel y enfriamientos; el héroe dejado tiene plan GOAP en menos de 1 s |
| `TOT-MOBA-TOPE` | Nunca más de 30 tropas, 6 héroes, 12 neutrales y 9 estructuras por lado vivas |
| `TOT-MOBA-ORIGINAL` | Lista de nombres de héroes, habilidades y mapa revisada en la auditoría 3 contra R8 |

## 9. Mecánicas de ambiente

Base común: `PeligroDeAmbiente` (tiene `Tick(dt)`, zona, aviso, presupuesto, semilla; afecta a **todos** los bandos) y `CampoDeViento` (vector de viento consultable en cualquier punto, que leen granadas, humo, partículas, vehículos y los enemigos con rasgo de viento).

| Peligro | Qué hace en el juego | Cómo se lo juega | Reutiliza |
|---|---|---|---|
| **Tornado** | Embudo que recorre un trayecto con semilla; atrae en un radio, levanta escombros (pool), daña en el centro, rompe coberturas marcadas como destructibles | Se ve y se oye venir; refugios marcados; arrastra también a los enemigos, así que se lo puede usar | `DestructibilidadDelNivel`, `CB28_Viento` |
| **Huracán** | Estado de todo el nivel en fases: ráfagas, ojo en calma, pared de vuelta. Baja la visibilidad y el alcance del oído, empuja a quien está al descubierto, lanza escombros, y en niveles con agua la hace subir | Avanzar de resguardo en resguardo; el ojo es la ventana para el objetivo | `CB30_Tormenta`, `IluminacionTactica` |
| **Tren** | Pasa por una vía con horario; bocina, luces y barreras 3 s antes; atropella a cualquiera | Cruzar a tiempo, o atraer enemigos a la vía | `Vehicles/Atropello.cs` |
| **Helicóptero** | Pasada de ametrallamiento sobre una franja marcada, o apoyo aliado pedido por radio; el rotor empuja humo y polvo | Salir de la franja; derribarlo con armas pesadas | `HelicopteroEnemigo`, `CB16_LavadoDeRotor` |

| Prueba | Criterio |
|---|---|
| `TOT-AMB-AVISO` | Todo peligro avisa 3 s o más antes de poder dañar |
| `TOT-AMB-PAREJO` | Cada peligro daña a jugador, aliados y enemigos con la misma regla |
| `TOT-AMB-REFUGIO` | Un actor dentro de un resguardo no recibe daño ni empuje del huracán ni del tornado |
| `TOT-AMB-TREN` | El tren cumple el horario con error menor de 0,5 s en 10 pasadas, mata a quien está en la vía y no a quien está a 2 m del borde |
| `TOT-AMB-VIENTO` | Una granada lanzada con viento cruzado cae desviada en el sentido y la magnitud esperados (±10 %) |
| `TOT-AMB-NAV` | Ningún actor queda fuera del NavMesh ni bajo el piso tras ser empujado o levantado, en 20 corridas |
| `TOT-AMB-FASES` | El huracán recorre sus fases en orden y la visibilidad y el empuje de cada fase son los declarados |
| `TOT-AMB-COSTO` | Cada peligro activo: 0,3 ms por cuadro o menos; escombros y partículas dentro de su tope |

## 10. Secuencias sobre vehículos

Base común: `Recorrido` (curva con velocidades y eventos por distancia), `PuestoDeArtillero` (el jugador apunta dentro de un arco; el arma se recalienta), `DirectorDePersecucion` (aparece perseguidores según la distancia recorrida, con semilla), puntos de control por distancia, y entrada por `ComandoDeJugador` con un driver chico propio (no se tocan los parciales de `PlayerInputDriver`).

| Secuencia | El jugador | Lo que pasa |
|---|---|---|
| **Moto en el bosque** | Maneja: acelera, frena, gira e inclina; dispara una pistola hacia adelante | Sendero angosto entre árboles con troncos caídos, rampas y vados; motoristas y drones que persiguen; un tornado cruza el sendero. Moto cinemática propia (sin `WheelCollider`) para que sea estable y repetible |
| **Lancha** | Dispara desde la ametralladora de proa; la maneja un compañero | Río crecido: lanchas enemigas, tiradores en la orilla, minas flotantes, troncos; el oleaje mueve la mira; con huracán, el agua sube y cambia el recorrido |
| **Helicóptero con artillero** | Dispara desde la puerta; lo pilotea un personaje | Persecución de un tren: estaciones de vuelo estacionario, azoteas, un helicóptero rival. Reutiliza `PivoteMetralleta` con el jugador en lugar de la IA y `TripulacionDelHeli` |

Opción de comodidad: horizonte estabilizado y menos balanceo de cámara.

| Prueba | Criterio |
|---|---|
| `TOT-SEC-COMPLETA` | Un bot termina cada secuencia en 10 semillas; un bot que no hace nada pierde |
| `TOT-SEC-CONTROL` | Morir devuelve al último punto de control con el estado correcto |
| `TOT-SEC-MOTO` | La moto no atraviesa árboles ni sale del corredor; chocar a más de cierta velocidad daña y a menos solo frena |
| `TOT-SEC-ARCO` | El arma del artillero nunca apunta fuera de su arco ni a través del propio vehículo |
| `TOT-SEC-DURACION` | Cada secuencia dura entre 4 y 8 minutos con el bot medio |
| `TOT-SEC-REPETIBLE` | Misma semilla y mismos comandos, mismo resultado |

## 11. Historia con varios personajes y capítulos

Dos historias: **Sal Negra** (ya existe, 7 capítulos, se mejora) y una nueva para la campaña militar, que es donde entran el ambiente y los vehículos.

### FRENTE DE TORMENTA (propuesta; nombres y trama originales, a confirmar)
En plena temporada de huracanes, una milicia privada, la Columna Ceniza, toma la red ferroviaria de una región evacuada para sacar un cargamento de armas robado aprovechando que nadie vuela ni patrulla con ese tiempo.

| Personaje | Quién es | Arco |
|---|---|---|
| **Capitana Renata Ibarra** | Jefa de la escuadra | Debe elegir entre la misión y la gente que quedó sin evacuar |
| **Sargento "Mono" Acuña** | Conductor y motociclista | Conoce el monte; perdió a su hermano en la milicia |
| **Lía Bermúdez** | Piloto de helicóptero | Vuela cuando nadie más vuela |
| **Cabo Jo Salvatierra** | Artillera | Novata; termina al mando del arma en el final |
| **Dr. Tomás Vidal** | Meteorólogo civil | Lee la tormenta por radio; nadie le cree hasta el capítulo 5 |
| **Coronel Hagen Roldán** | Jefe de la Columna Ceniza | Antiguo instructor de Ibarra |

| Cap. | Título | Escenario | Mecánica central |
|---|---|---|---|
| 1 | Viento norte | Pueblo en la llanura | Tornado |
| 2 | Monte adentro | Bosque | Moto |
| 3 | Paso a nivel | Playa de maniobras | Trenes que atropellan |
| 4 | Río crecido | Río y esclusas | Lancha con artillero |
| 5 | El ojo | Puerto | Huracán por fases |
| 6 | Techo de nubes | Sobre la vía | Helicóptero con artillero |
| 7 | Última estación | Terminal | Asalto al tren detenido y jefe |

- Cada capítulo: apertura y cierre con tomas (el sistema `Toma` de Sal Negra), charla por radio durante el juego disparada por eventos, y al menos un momento donde un personaje que no es el jugador decide algo.
- El final cambia según dos cosas medibles: civiles evacuados y personajes que llegan vivos.
- Los niveles 3–5 existentes quedan como operaciones sueltas; no se fuerzan dentro de esta trama.
- **Sal Negra**: tipos nuevos de infectados del catálogo, director con la adaptativa, tormenta con efecto real en "La cuenca" (hoy es solo visual).

| Prueba | Criterio |
|---|---|
| `TOT-HIS-CAMPANA` | Un bot juega los 7 capítulos en orden, de punta a punta, sin excepciones |
| `TOT-HIS-GUION` | Todo capítulo tiene apertura y cierre; ninguna línea queda sin hablante ni supera el ancho del subtítulo; cada personaje habla en 3 capítulos o más |
| `TOT-HIS-FINALES` | Cada combinación de las dos variables lleva a un final definido y distinto |
| `TOT-HIS-GUARDADO` | Salir y continuar retoma el capítulo y el punto de control correctos |
| `TOT-HIS-SALTAR` | Toda cinemática se puede saltar y deja el juego en el mismo estado que si se la mira entera |

## 12. Efectos visuales

Siguen el patrón de `Efectos/` (clase por efecto, pool, tope declarado en `PresupuestoDeEfectos`, respeta `-vfxoff`).
- Ambiente: embudo del tornado y escombros, cortinas de lluvia y bandas del huracán, espuma y estela de lancha, salpicaduras, hojas y barro de la moto, chispas y humo del tren, polvo y trazadoras del helicóptero.
- Enemigos: un aviso reconocible por tipo de ataque (no por enemigo: 12 avisos para todo el catálogo) y un efecto por rasgo.
- MOBA: habilidades, subida de nivel, estado de torres y Núcleo.
- Historia: transiciones de capítulo y clima en las tomas.

Aceptación: `TOT-VFX-TOPE` (ningún efecto supera su tope de partículas e instancias), `TOT-VFX-APAGADO` (con `-vfxoff` el juego corre y da los mismos resultados de simulación), `TOT-VFX-COSTO` (el conjunto nuevo suma 0,5 ms por cuadro o menos en la escena más cargada), y revisión de capturas en la auditoría.

## 13. Presupuesto de rendimiento y de disco

**Límite de lo que se puede medir aquí:** no hay GPU. En el contenedor se mide CPU (con `-nographics` o dibujando por software) y se cuentan llamadas de dibujo y triángulos como indicadores. Los milisegundos de GPU y los cuadros por segundo reales **no se pueden afirmar** hasta medir en una PC del usuario (§18).

| Concepto | Tope | Cómo se mide |
|---|---|---|
| Simulación completa por cuadro (CPU) | Mediana no más de 15 % peor que la línea base de E0 por escena; p95 no más de 16 ms | Corrida sin dibujar, 600 cuadros, estilo `MedidorZombi` |
| Planificador GOAP | 0,5 ms por cuadro; 12 agentes a la vez | `TOT-GOAP-COSTO` |
| Enemigos modulares | 40 livianos (tope actual de la horda) más 16 con anfitrión `Soldier` | `TOT-BES-TOPE` |
| Peligros de ambiente | 0,3 ms cada uno; 2 activos a la vez | `TOT-AMB-COSTO` |
| Efectos nuevos | 0,5 ms en total | `TOT-VFX-COSTO` |
| Basura | 0 bytes por cuadro en sistemas nuevos tras el calentamiento | `ProfilerRecorder` en las pruebas |
| Llamadas de dibujo y triángulos por escena nueva | No más de 20 % sobre la escena comparable más cargada de hoy | `-spmetrics` |
| Carga de escena | No más de 20 % sobre la más lenta de hoy | log del player |

Los topes absolutos (16 ms, 0,5 ms, 0,3 ms) son objetivos para esta máquina de 4 núcleos; E0 mide la línea base y, si alguno resulta imposible o demasiado holgado, se corrige por escrito con la medición.

**Disco (12 GB libres):**
- Worktrees dispersos y sin LFS; ninguna copia nueva de `Library`.
- Un solo build a la vez en `/opt/spbuild2`; el anterior se borra antes de generar otro.
- Grabaciones: 960×540 a 12 cuadros por segundo (como `montar_video.sh`); los crudos se borran al montar; tope de 2 GB para video.
- Capturas de auditoría: JPG, tope de 500 MB; se conservan las de la última iteración y las citadas en hallazgos.
- No se descarga ningún recurso externo de más de 50 MB sin aprobación.
- Antes de cada build y de cada grabación: `df`; con menos de 4 GB libres se limpia antes de seguir.

## 14. Integración

### 14.1 Enganches (los hace INT, uno por módulo)
| Módulo | Enganche |
|---|---|
| Todos los que simulan | Una llamada `SimulacionTotal.Tick(dt)` al final de `WorldSimulationDriver.Step`; adentro, en orden fijo: ambiente, GOAP, enemigos modulares, secuencias, MOBA, adaptativa. Así la suite ejercita lo mismo que el juego |
| Enemigos | Registro en `Niveles/ComposicionDeEnemigos.cs` (campaña) y en `NivelZombi.CrearEspecialAlAzar` y las olas (infectados) |
| Adaptativa | `Core/DificultadAdaptativa.MultiplicadorEnemigo` lee del sistema nuevo; `DirectorZombi.Tamano` y el presupuesto de especiales también |
| Menú | Botones nuevos en `MainMenuController`: BRECHA, RTS, BANDERA, FRENTE DE TORMENTA, POLIGONO |
| Escenas | Builders por módulo (propios); INT los ejecuta, versiona las escenas y las agrega a `EditorBuildSettings` |
| Piloto | `-bot <modo>` nuevo por cada modo para grabar y probar en el player |

### 14.2 Orden de fusión
Primero los que nadie necesita esperar y de los que otros dependen: `goap` → `enemigos` → `dda` → `clima` → `vfx` → `vehiculos` → `rts` → `moba` → `historia` → `red`. Tras cada fusión: compilar (`unity_cola.sh` con `-nographics -quit`), `ChecksTotal`, `ChecksCoherencia` y la suite. Una rama que rompe la compilación o la suite se devuelve; no se arregla dentro de la fusión.

### 14.3 Cruces entre módulos (lo que nadie hace solo)
| Cruce | Qué hay que resolver | Prueba |
|---|---|---|
| Enemigos × GOAP | Los tipos "con cabeza" declaran sus acciones y metas | `TOT-INT-CABEZA` |
| Enemigos × ambiente | Rasgos de viento leen `CampoDeViento`; los peligros dañan a los modulares | `TOT-INT-VIENTO` |
| Enemigos × modos viejos | Entran en Operación, niveles 3–5, Dominio, Sal Negra y olas respetando topes y equilibrio | `TOT-INT-MODOS` (un bot termina cada modo viejo con los tipos nuevos) |
| Adaptativa × todo | Cada modo declara sus palancas | `TOT-DDA-MODOS` |
| MOBA × tren × GOAP | Los héroes evitan la vía cuando viene el tren | `TOT-INT-VIA` |
| Vehículos × historia | Las secuencias son capítulos 2, 4 y 6, con sus tomas | `TOT-HIS-CAMPANA` |
| Efectos × todo | Cada peligro, rasgo y habilidad tiene su efecto y su sonido | `TOT-INT-AVISOS` |
| Lo viejo sigue igual | Con todo lo nuevo apagado, suite y `ChecksCoherencia` sin fallas nuevas | portón de cada etapa |

### 14.4 Red
Todo lo nuevo cumple R7, así que queda preparado. `coh/red` puede dejar: la sesión simulada con dos jugadores locales y latencia artificial, y `SesionFusion` tras `#if SP_FUSION`. Lo que se puede probar aquí: que con dos jugadores simulados no hay desacuerdo de estado (`TOT-RED-SIMULADA`). Lo que no: conexión real, ancho de banda, Photon en Unity 6000.6 (la página de Photon no lo listaba al escribir el plan de zombis). En `T/ESTADO.md` y en el informe final la red figura como **"sin verificar"** hasta que el usuario pruebe.

## 15. Etapas

Cada etapa deja el juego jugable y cierra con el mismo portón: compila; `ChecksTotal` de lo fusionado en verde; suite y `ChecksCoherencia` sin fallas nuevas; build Linux; el piloto termina los modos tocados sin excepciones en `player.log`; presupuesto de §13; auditoría de la etapa sin bloqueantes; commit; `T/ESTADO.md` al día.

| Etapa | Qué entra | Paquetes en paralelo | Jugable al cerrar | Auditoría |
|---|---|---|---|---|
| **E0 Base** | Línea base de rendimiento por escena; esqueleto de `ChecksTotal`; `SimulacionTotal`; decisión sobre repos (R9); `T/ESTADO.md` | solo INT | El juego de hoy, medido | — |
| **E1 Módulos sueltos** (en curso) | Las diez ramas, cada una con sus pruebas, sin engancharse a los modos viejos | 10 agentes, carpetas de §4 | Cada módulo en su escena de prueba: Polígono, arena de clima, tres secuencias, BRECHA con bots | A01 (en curso), A02 |
| **E2 Integración 1: modos nuevos** | Fusión en el orden de §14.2; menú; BRECHA, RTS y bandera transportable jugables desde el menú | INT + 4: menú y flujo · equilibrio de BRECHA · mapa RTS y bandera · piloto de modos nuevos | Tres modos nuevos desde el menú | A03, A04 |
| **E3 Integración 2: lo nuevo en lo viejo** | Cruces de §14.3; enemigos y clima en campaña, Dominio, Sal Negra y olas; adaptativa en todos los modos; catálogo completo y conteo oficial | INT + 6: campaña · Dominio · Sal Negra y olas · adaptativa por modo · familias que falten · efectos y sonido | Todos los modos viejos, mejorados | A05, A06 |
| **E4 Campaña Frente de Tormenta** | 7 capítulos con escenas, tomas, radio, finales y guardado | INT + 7: un agente por capítulo (builder y director propios en `S/Historia/Cap<N>/`) | Campaña nueva de punta a punta | A07 |
| **E5 Rendimiento, pulido y red simulada** | Presupuesto de §13 cumplido escena por escena; sesión simulada de dos jugadores; opciones de comodidad; textos | INT + 4: rendimiento · sonido y mezcla · red simulada · textos y ayuda | Versión candidata | A08 |
| **E6 Video completo y cierre** | Grabación de todos los modos con logs; correcciones de A09; cierre | INT + correctores | Versión auditada | A09, A10 |

Propiedad en E2–E5: cada paquete tiene carpeta propia nueva (`S/<Modulo>/Integracion/` o `S/Historia/Cap<N>/`); lo compartido sigue siendo de INT.

## 16. Auditoría Fable: 10 iteraciones

### 16.1 Reglas
- Auditor: un agente Fable que **no escribió** lo que audita, en modo lectura. No corrige; los arreglos los hace otro agente y el auditor los vuelve a mirar.
- Informe: `Docs/AUDITORIAS_TOTAL/A<NN>.md` con una tabla de hallazgos: id, gravedad (bloqueante, alta, media, baja), evidencia (archivo y línea, captura, tiempo del video o línea de log), qué se esperaba y qué hay.
- Sin evidencia no hay hallazgo, y sin evidencia tampoco hay "está bien": cada punto revisado dice qué se miró.
- Cada iteración empieza comprobando los hallazgos de la anterior uno por uno (arreglado, sigue, no se pudo comprobar).
- Registro acumulado en `Docs/AUDITORIAS_TOTAL/HALLAZGOS.tsv`.

### 16.2 Cómo se audita el video completo
Un modelo no "mira" un MP4 de corrido; el método, declarado tal cual:
1. El video sale de `piloto.sh` y `montar_video.sh`: un tramo por modo, con su `.log` de eventos y su `player.log` sincronizados.
2. Se extrae un cuadro cada 2 s de **toda** la duración (sin saltos) y se arman hojas de 20 cuadros con el tiempo impreso; además, un cuadro en cada evento del log (fase, muerte, aviso, peligro, cinemática).
3. El auditor lee todas las hojas y, para cada tramo, cruza lo que se ve con lo que dice el log en ese segundo.
4. Sonido: sonoridad por tramo (`ffmpeg ebur128`), picos, silencios de más de 5 s y espectrogramas.
5. Límites que el informe debe repetir: es una muestra cada 2 s, no percepción continua; el dibujo es por software, así que fallas propias de una placa de video pueden no aparecer.

### 16.3 Las diez iteraciones

| # | Cuándo | Qué mira | Material | Criterio de cierre |
|---|---|---|---|---|
| **A01** | E1 (en curso) | Primera pasada sobre lo que ya exista | lo que defina su encargo | Informe entregado |
| **A02** | Fin de E1 | **Código de los diez módulos** contra sus contratos (§5–§12) y las reglas R1–R13: propiedad de archivos, `Tick`, estáticos, basura, avisos, R7; que las pruebas `TOT-*` prueben lo que dicen (no pruebas vacías) | diff de cada rama, `Logs/total_checks.tsv` | 0 bloqueantes; cada módulo con sus pruebas en verde o con la falla anotada |
| **A03** | E2, tras fusionar | **Originalidad y catálogo**: nombres, héroes, habilidades, enemigos y trama contra R8; firma y conteo del catálogo (que D1–D4 no estén hechos a medida para pasar); licencias de R9 | tablas del catálogo, `T/bestiario_siluetas.png`, `T/TERCEROS.md` | 0 nombres o diseños tomados de otro juego; conteo oficial reproducido por el auditor |
| **A04** | Fin de E2 | **Modos nuevos jugando**: BRECHA, RTS, bandera. Se entiende qué hacer, los bots juegan con sentido, los planes GOAP del log coinciden con lo que se ve | capturas del piloto (40 por modo), logs `GOAP` y de partida, `player.log` | 0 bloqueantes; sin excepciones en los logs |
| **A05** | E3, a mitad | **Ambiente y enemigos dentro de los modos viejos**: avisos visibles, peligros parejos para todos, nada atravesado ni flotando, equilibrio no roto | capturas por nivel, logs de 10 partidas automáticas por modo | 0 bloqueantes; ningún modo viejo empeoró su tasa de finalización del bot |
| **A06** | Fin de E3 | **Dificultad adaptativa con datos**: recalcular los criterios de §7.2 desde los CSV, buscar oscilaciones y casos donde castiga al buen jugador; revisar que el conteo de enemigos siga siendo cierto con todo integrado | `Logs/adapt_*.csv`, resultados de los tres bots | Criterios de §7.2 cumplidos o diferencias escritas con su medición |
| **A07** | Fin de E4 | **Historia**: se entiende sin leer este plan, los personajes se distinguen, cada capítulo usa su mecánica, las secuencias de moto, lancha y helicóptero se leen bien, finales y guardado | tomas de las cinemáticas, video de los 7 capítulos por hojas, guion completo | 0 bloqueantes; ningún capítulo sin su mecánica central |
| **A08** | Fin de E5 | **Rendimiento y auditoría total de código**: presupuesto de §13 escena por escena, basura, cargas; segunda lectura completa del código nuevo ya integrado buscando duplicación, estáticos sin reinicio y código muerto | `spmetrics`, mediciones sin dibujar, diff total contra `70047be2` | Presupuesto cumplido o excepción escrita; 0 bloqueantes |
| **A09** | E6 | **Video completo con logs, primera pasada** (método de §16.2) sobre todos los modos: tutorial, Operación, niveles 3–5, Dominio, Sal Negra, olas, BRECHA, RTS, bandera, Frente de Tormenta y Polígono | video montado, hojas de toda la duración, logs sincronizados, análisis de sonido | Lista de hallazgos con tiempo de video; todo lo bloqueante y alto pasa a corrección |
| **A10** | Cierre | **Video completo regrabado y cierre**: se regraban los tramos corregidos y el auditor repasa el video entero otra vez, comprueba uno por uno todos los hallazgos de A01–A09 y revisa la trazabilidad de §1 punto por punto contra el juego | video final, `HALLAZGOS.tsv`, `T/ESTADO.md` | 0 bloqueantes y 0 altos abiertos; cada fila T1–T20 con estado: hecho, parcial (con qué falta) o sin verificar |

Si A10 deja bloqueantes o altos abiertos, hay A11 y las que hagan falta: diez es el mínimo, no el tope.

## 17. Riesgos

| Riesgo | Impacto | Mitigación |
|---|---|---|
| Diez ramas en paralelo sin contratos previos | Dos módulos resuelven lo mismo de formas incompatibles (viento, enemigos, entrada) | §14.3 nombra cada cruce y su prueba; A02 lo busca antes de fusionar |
| 100 enemigos que resultan ser variaciones | El pedido queda cumplido solo en el número | Criterio D1–D4 y conteo oficial; se informa el valor real (R13) |
| GOAP caro o errático | Tirones, enemigos indecisos | Topes de nodos y de planes por cuadro; pocos agentes; `AiBrain` intacto para el resto |
| La adaptativa oscila o castiga al buen jugador | Se siente injusta | Límites, pasos chicos, `TOT-DDA-ESTABLE` y `-JUSTA`, se puede apagar |
| Sin GPU | No se puede afirmar rendimiento gráfico ni ver ciertos defectos | Se declara; medición en la PC del usuario (§18) |
| Red sin probar | Que no funcione al conectarla | R7 y sesión simulada; figura como "sin verificar" |
| Disco | Build o grabación que fallan a mitad | Política de §13 y `df` antes de cada trabajo pesado |
| Un solo Unity para once agentes | Cola larga | Compilación sombra y verificador estático por agente; INT agrupa fusiones |
| Parecido con juegos existentes | Problema de propiedad | R8 y auditoría A03 |
| Mareo en moto, lancha y helicóptero | Secuencias incómodas | Opción de horizonte estable; auditoría A07 |
| Mucho contenido nuevo en poco tiempo | Capítulos vacíos | Un capítulo patrón aprobado antes de hacer los otros seis |

## 18. Pendiente del usuario

1. **Photon**: App ID de Fusion 2 y el SDK. Sin eso, la red queda escrita pero sin verificar.
2. **Medición con placa de video**: correr el build con `-spmetrics` en su PC y devolver `spmetrics.txt`, para poder afirmar cuadros por segundo.
3. Confirmar: que "captura la bandera" es llevar la bandera a la base; el nombre BRECHA y su regla de relevo; la historia y los nombres de Frente de Tormenta.
4. Aprobar o no la instalación de skills, plugins o servidores MCP de `INVESTIGACION_REPOS.md` (cambian la configuración del agente).
5. Si habrá voces grabadas o solo subtítulos.

## 19. Decisiones tomadas por delegación del usuario (28/12)

El usuario respondió a las preguntas abiertas con "seguí, no me preguntes". Estas decisiones las tomaron la sesión principal y el coordinador
en su nombre; **no son palabra del usuario y son reversibles** si él indica otra cosa.

| Tema | Decisión | Hallazgo |
|---|---|---|
| Cuál es "la campaña" | **La Libreta** (cinco actos, 45 misiones) es la campaña. Los cinco niveles originales quedan como están, con su historia de diario y radio (§11), como niveles sueltos. | A02-65 cerrado por decisión |
| Bestiario fuera de los modos zombi | El bestiario **queda en los modos zombi** (olas, Sal Negra opcional, polígono, desfile). No se exige anfitrión soldado ni aparición en campaña, Dominio o MOBA. | A02-10 cerrado por decisión |
| MOBA | Se acepta lo construido (§8). | A02-40 cerrado por decisión |
| Sal Negra | Pasa al soldado común, igual que la Horda (etapa Z4 de `Docs/UNIFICACION/ZOMBI.md`). **Pendiente de hacer.** | — |
| Caído 10 s y muerte definitiva | Rige en **todos** los modos: La Libreta, niveles 1 a 5, Operación, Sal Negra y olas clásicas se suman a Dominio, bandera, RTS y Horda (el usuario ya lo había pedido). **HECHO** en `claude/sub30-caido-todos` (código `a8864898`), una sola cuenta (`CaidasDeTropa`) y una prueba en Play por modo. Lo medido con pilotos se sigue ganando, pero la dificultad para una persona no está medida. Detalle y límites: `Docs/FASE_TOTAL/sub/sub30.md`. | A15-01: hecho en la rama, falta la verificación sobre la unión **Reservas de la auditoría A16-06 (29/12):** "todos los modos" no incluye el MOBA, donde el héroe reaparece por diseño (`SimMoba.cs:477`); en Sal Negra y en las olas clásicas el muerto vuelve por el punto de rescate, el punto de control o el fin de ola, así que ahí "definitiva" vale hasta ese momento; y las teclas de depuración [F10] (revive) y [F4] esquivan la regla. La campaña jugada por pilotos gana con la escuadra invulnerable: no prueba la regla (A16-05). |
| Soldados del catálogo Vida (50 tipos) | **Entran como clases y equipo sobre los modelos originales**, sin cuerpos ni esqueletos propios (la sesión principal transmitió el 28/12 que es decisión del usuario; el coordinador no vio esa frase). 50 tipos con ficha, arma, equipo y conducta en la tienda de Dominio y Horda y en el reclutamiento del RTS. En los rivales de Dominio y RTS son una opción **apagada de fábrica**: su dificultad no se midió. Las 10 clases de antes dan los mismos números. **No hay animaciones nuevas** (usan las del soldado original y cuatro gestos que ya existían); en red va la ficha pero no la conducta; no entran en Bandera, campaña ni Sal Negra. Cómo se verificó y con qué ajustes del recorrido: `Docs/FASE_TOTAL/sub/sub31.md`. | A15-02: hecho en `claude/sub31-soldados-50`, falta integrar |

