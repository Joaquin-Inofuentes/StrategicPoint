# Mapa del proyecto — indice para IA

> Generado por `Tools/Indice/indexar_ia.py` el 2026-12-30 15:37 UTC.
> No editar a mano: se regenera. Si algo esta mal, esta mal el generador.

**2090 scripts · 381,912 lineas · 18 escenas · 1049 prefabs**

## Como leer este indice

| Archivo | Para contestar |
|---|---|
| [`01_archivos.md`](01_archivos.md) | "¿donde vive X?" — cada script con su subsistema y que hace |
| [`02_simbolos.md`](02_simbolos.md) | "¿que puedo llamar?" — clases, metodos publicos y propiedades |
| [`03_dependencias.md`](03_dependencias.md) | "¿si toco esto, que se rompe?" — grafo entre subsistemas |
| [`04_eventos.md`](04_eventos.md) | "¿quien se entera de esto?" — publicadores y oyentes del bus |
| [`05_entrada.md`](05_entrada.md) | "¿que hace esta tecla?" — mapa completo de input |
| [`06_escenas.md`](06_escenas.md) | "¿que hay en el mundo?" — escenas, prefabs, materiales, shaders |
| [`07_pruebas.md`](07_pruebas.md) | "¿esto esta cubierto?" — fases de la suite y sus checks |
| [`08_estaticos.md`](08_estaticos.md) | "¿esto sobrevive a la partida?" — estado estatico mutable |
| [`indice.json`](indice.json) | lo mismo, para consultar con codigo |

## La arquitectura en un parrafo

El juego es una simulacion con **un solo camino**: `SP.Ai.WorldSimulationDriver.Step(dt)`. Ese metodo
—y nada mas— avanza la IA, las armas, la vida, los vehiculos y las torretas. El juego real lo llama
desde `Update()`; la suite headless lo llama a mano con un reloj simulado. Todo lo que quiera correr en
los dos lados tiene que entrar por ahi: un `Update()` propio queda fuera de las pruebas.

Alrededor hay tres capas que no deciden nada:
- **Registros** (`Core`): `ActorRegistry`, `WorldSystemsRegistry`, `SpatialGrid`, `NavService`.
  Contestan "que existe y donde esta" sin barrer la escena.
- **Bus de eventos** (`Core/EventBus`): los emisores no conocen a los oyentes. Ver `04_eventos.md`.
- **Presentacion** (`Presentation`, `UI`): sin logica de juego, solo escucha el bus y dibuja.

La entrada del jugador (`Player/PlayerInputDriver`) **traduce**, no decide: llama a los mismos metodos
que la IA y que las pruebas.

## Subsistemas

| Subsistema | Scripts | Lineas | Que hace |
|---|---|---|---|
| **Otros** | 1147 | 159015 |  |
| **Editor** | 458 | 112289 | Herramientas de Editor: suite headless, constructores de escena, pipelines de arte. |
| **Presentation** | 143 | 28787 | Todo lo que se ve y se oye en el mundo: VFX, audio, marcadores, pools visuales. |
| **Operacion** | 77 | 20427 |  |
| **UI** | 70 | 14023 | HUD y pantallas: mira, roster, minimapa, radial, menus, ajustes. |
| **Core** | 61 | 11077 | Servicios sin escena: bus de eventos, registros, grilla espacial, navegacion, pools, idioma, dificultad. |
| **Player** | 28 | 10815 | Traduccion de intencion a ordenes: input, posesion, seleccion, ordenes. |
| **Ai** | 17 | 4404 | Cerebro de una unidad no poseida y el driver que avanza la simulacion. |
| **Combat** | 15 | 3683 | Vida, dano, armas, proyectiles y catalogo. |
| **Tutorial** | 15 | 5172 | Modulo de ensenanza y su reproductor automatico. |
| **Mision** | 13 | 3505 | La partida: objetivos, oleadas, rehen, helicoptero, cinematica final. |
| **View** | 12 | 1503 |  |
| **Vehicles** | 11 | 3098 | Tanque, asientos, torretas y ametralladoras fijas. |
| **Model** | 5 | 395 |  |
| **Actors** | 4 | 1120 | El soldado: identidad, piezas, motor de movimiento y aspecto. |
| **Catalog** | 3 | 182 |  |
| **Controller** | 3 | 258 |  |
| **Interaction** | 3 | 145 | Contrato de lo interactuable. |
| **Camera** | 2 | 1163 | Rig de camara: hombro, RTS, transiciones, sacudidas, zoom. |
| **Composition** | 1 | 59 |  |
| **Demo** | 1 | 671 | Corredor de demo automatica. |
| **Simulacion** | 1 | 121 |  |

## Los 12 archivos mas grandes

| Archivo | Lineas | Subsistema | Que hace |
|---|---|---|---|
| `Assets/_Project/Scripts/Editor/HeadlessTestRunner.cs` | 4390 | Editor | Construye el entorno de prueba (suelo, obstáculos, prefabs, 3 soldados, cámara, UI, pool d… |
| `Assets/_Project/Scripts/Player/PlayerInputDriver.cs` | 3286 | Player | Traduce teclado/ratón reales a los mismos métodos que usa el test automático. No decide na… |
| `Assets/E_VFX/Final/Tests/EditMode/Architecture/ArchitectureTests.cs` | 2389 | Otros | VFXFinal · WP-11 · contrato v1 · Fase 2 SP (assemblies del juego, Integration/SP, catálogo… |
| `Assets/_Project/Scripts/Tutorial/TutorialManager.cs` | 1975 | Tutorial | Modulo de tutorial. Recorre 35 pasos en orden; cada paso tiene sub-pasos y cada sub-paso u… |
| `Assets/_Project/Scripts/Editor/HeadlessTestRunner.Fases8a12.cs` | 1616 | Editor | HeadlessTestRunner (parte): fases 8 a 12 de la suite. |
| `Assets/_Project/Scripts/Operacion/OperacionDirector.Mando.cs` | 1495 | Operacion | Fase 5 (RESISTIR), WP10 (#101): "DIRIGIR LA DEFENSA DESDE LA RADIO". El objetivo solo se g… |
| `Assets/E_VFX/Final/Tests/EditMode/Architecture/ArchitectureTests.Integracion.cs` | 1375 | Otros | VFXFinal · WP-10 · contrato v2-SP |
| `Assets/E_VFX/Final/Tests/PlayMode/Effects/ShEl01_OutlineAcceptanceTests.cs` | 1372 | Otros | VFXFinal · WP-P2 · contrato v2-SP · origen INT-4 (contrato v1) |
| `Assets/_Project/Scripts/Ai/AiBrain.cs` | 1369 | Ai | Postura de combate de una unidad. Libre es el comportamiento historico y por defecto: las … |
| `Assets/_Project/Scripts/Editor/BlockoutArtDresser.cs` | 1320 | Editor | "Implementa arte en todo": viste el BLOCKOUT (cubos grises) con los prefabs de arte de Ass… |
| `Assets/_Project/Scripts/Editor/ChecksBugs065.Hoy.cs` | 1314 | Editor | Tanda del 2026-11-06 (bugs #345-#353 + "distinguir asalto y francotirador"). Cada check de… |
| `Assets/E_VFX/Final/Tests/EditMode/Shared/ForjasPurasTests.cs` | 1280 | Otros | VFXFinal · WP-16c · contrato v1 Tests de la matemática pura de las forjas (geometría 2D y … |

## Documentos de contexto que NO genera este indice

| Documento | Que tiene |
|---|---|
| `Docs/RONDA_10_BUGS.md` | Los 100 bugs abiertos, con archivo y linea |
| `Docs/RONDA_10_PLAN_CORRECCION.md` | Como se arregla cada uno y como se verifica |
| `Docs/RONDA_10_TUTORIAL_22_PASOS_NUEVOS.md` | Los 22 pasos nuevos del tutorial |
| `Docs/AUDITORIA_100_ITEMS.md` | Estado de los 100 puntos de la auditoria original |
| `Docs/TUTORIAL.md` | Como esta armado el tutorial, paso por paso |
| `Tools/Qa/qa_total.bat` | Corrida de QA: capturas, metricas y logs de todo tipo |
