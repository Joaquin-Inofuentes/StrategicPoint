# PLAN — FASE COHERENCIA

Plan ejecutable por varios agentes en paralelo. Rama de trabajo: `claude/eloquent-lamport-jxgv5x` (HEAD `0c897948`, ya incluye "VFX Fase 2").
Estado al escribirlo: solo investigación; no se implementó nada ni se lanzó Unity.

Índice: 1 Pedido y trazabilidad · 2 Diagnóstico · 3 Decisiones · 4 Reglas transversales · 5 Paralelismo y cola de Unity · 6 Olas y paquetes · 7 Catálogos de diseño (A nieve, B huellas, C 36 efectos, D variantes de los 49, E enemigos, F niveles existentes, G niveles nuevos, H Dominio, I audio, J video) · 8 Auditoría Opus · 9 Riesgos · 10 Comandos.

---

## 1. Pedido del usuario y trazabilidad

Texto literal (es la especificación):

> Me encantó pero quita el de nieve y hacelo más acorde q todo tenga más coherencia y en el caso del tanque quiero las marcas en el piso de dónde anduvo y revisa q otros efectos podemos agregar. Y revisa quiero que agregues más de 30 efectos más pero q sean más acorde a esto y q los existentes sean mucho más variantes y más influencia tengan todos y todo esté más acorde al contexto. Hace todo eso y q todo sea más acorde luego un vídeo con sonido y visuales mejoradas y quiero q opus lo audite todo y quiero almenos 5 nuevos enemigos con animaciones nuevas y geometria nueva y estética nueva y mejora el nivel en todo aspecto q este más limpio y tenga más sentido y queeiro 3 niveles nuevos y un nivel extra de modo captura la bandera dónde puedes comprar unidades y liderarlas y gana quien tenga más puntos por permanecer en banderas mientras las tomas y también a máss banderas más puntos ganas y puedes reclutar más soldados o vehículos. Q el plan lo haga fable 5.2 Max y tu ejecútalo todo con muchos agentes en simultaneo

| # | Frase del pedido | Dónde se resuelve |
|---|---|---|
| U1 | "quita el de nieve" | Ola 2, paquetes P2.1 y P2.2 (catálogo 7.A) |
| U2 | "más acorde, todo con más coherencia / acorde al contexto" | Decisión D2 (biblia de contexto), P2.1–P2.4, P3.9, catálogo 7.F |
| U3 | "tanque: marcas en el piso de dónde anduvo" | P2.5 (CB-01), catálogo 7.B |
| U4 | "revisa qué otros efectos podemos agregar / más de 30 efectos más" | 36 efectos CB-01..CB-36 (catálogo 7.C), Olas 2 a 5 |
| U5 | "los existentes mucho más variantes" | P2.11–P2.13 (catálogo 7.D) |
| U6 | "más influencia tengan todos" | P2.10 (`InfluenciaDeCampo`) + columna "influencia" de 7.C y 7.D |
| U7 | "un vídeo con sonido y visuales mejoradas" | Ola 6 (borrador) y Ola 7 (final), catálogos 7.I y 7.J |
| U8 | "quiero que Opus lo audite todo" | Revisión Opus por ola (5.6) + auditoría total (sección 8, Ola 7) |
| U9 | "al menos 5 enemigos nuevos con animaciones, geometría y estética nuevas" | 6 enemigos, Ola 3 (catálogo 7.E) |
| U10 | "mejora el nivel en todo aspecto, más limpio y con más sentido" | P3.9–P3.11 (catálogo 7.F) |
| U11 | "3 niveles nuevos" | Ola 4 (catálogo 7.G) |
| U12 | "nivel extra captura la bandera: comprar unidades, liderarlas, puntos por permanecer, más banderas = más puntos, reclutar soldados o vehículos" | Ola 5 (catálogo 7.H) |
| U13 | "el plan lo hace Fable 5.2; ejecutalo con muchos agentes en simultáneo" | Este documento; sección 5 (paralelismo) |

---

## 2. Diagnóstico (hechos verificados leyendo el repo y la máquina)

### 2.1 Proyecto y máquina

| Hecho | Evidencia |
|---|---|
| Unity 6000.6.2f1, URP 17.6, Input System, AI Navigation 2.0.14, VFX Graph 17.6.0 | `Packages/manifest.json` |
| Todo el juego (`SP.*`) está en Assembly-CSharp, sin asmdef; el módulo VFX tiene 24 asmdefs y su integración con el juego (`Assets/E_VFX/Final/Integration/SP/`) no tiene asmdef | recorrido de `Assets/` |
| Las escenas `.unity` son binarias (`*.unity -text merge=binary`): no se pueden fusionar; se generan con builders de Editor | `.gitattributes`, `README.md` |
| 9 escenas en el build: SC_MainMenu, SC_Gameplay (Nivel 1), SC_TestLevel, SC_Tutorial, SC_Loading, SC_Operacion (Nivel 2) y sus 3 sectores | `ProjectSettings/EditorBuildSettings.asset` |
| Existen 5 escenas de blockout fuera del build con kit reutilizable (cubos, rampas, torretas, tanque enemigo, rehén, objetivo) y NavMesh horneado | `Assets/_Project/Scripts/Editor/BlockoutScenesBuilder.cs`, `Operacion/BlockoutObjetivo.cs` |
| El NavMesh ya se rehace en partida desde colliders (0,1 s) | `Core/NavMeshViva.cs` |
| El selector de niveles es una grilla 2x2 con arreglos fijos de 4 (`NombresDeNivel`, `TitulosDeNivel`, `IdDeProgreso`, `NivelDisponible`, `ElegirNivel`) | `Presentation/MainMenuController.cs` (líneas 150–399) |
| Progreso por nivel en PlayerPrefs (`IdTutorial = 0`, `IdOperacion = 1`) | `Core/ProgresoDeNiveles.cs` |
| Enemigos especiales = `Soldier` anfitrión con cuerpo humano oculto, modelo armado por código, máquina de estados propia y animación procedural; se aplican con `X.Aplicar(soldier)` desde los directores | `Operacion/PerroEnemigo.cs` (529 líneas), `EnemigoPesado.cs`, `EnemigoEscudero.cs`; llamadas en `OperacionDirector.Resistir.cs:130-133`, `.Mansion.cs:158-160`, `.Extraer.cs:56-58`, `.Centro.cs:174`; despacho por prefijo de nombre en `Actors/SoldierClasses.cs:51-57` |
| Órdenes y mando ya existen: mover, cubrirse, formación, atacar soldado o vehículo, seguir, montar, reagrupar, retirada; vista RTS; posesión | `Player/OrderService.cs`, `PlayerInputDriver.Rts.cs`, `SelectionController.cs`, `PossessionService.cs`, `Operacion/OperacionDirector.Mando.cs` |
| Refuerzos en helicóptero que descarga soldados por cuerda | `Operacion/OperacionDirector.Despliegue.cs`, `HelicopteroEnemigo.cs`, `HeliDeDescarga.cs` |
| Torreta fija instalable por código | `Vehicles/TorretaFija.cs:221` (`Instalar(GameObject)`) |
| Un solo prefab de vehículo (`P_Vehicle_Blindado.prefab`); `Vehicle.Todos`, `Vehicle.EsTanque`, `VehicleMotor.CurrentSpeed` | `Vehicles/Vehicle.cs:204,485`, `VehicleMotor.cs:25` |
| `SfxKind` tiene 75 valores; un valor nuevo solo se agrega al final y siempre suena (grabación real en `Resources/Audio/Sfx/<Kind>/` o tono generado) | `Presentation/GenericSfx.cs:25` |
| Verificador sin Unity: prohíbe `Camera.main` y `Resources.Load<` en runtime (usar `SP.Core.CamaraPrincipal.Actual` y `RecursosCache`), exige `.meta` emparejados y escenas del build versionadas | `Tools/Ci/verificar_estatico.py` |
| Suite del juego: `SP.EditorTools.HeadlessTestRunner.RunAll` (resultado en `Temp/suite_result.txt`); pruebas VFX: 2338 EditMode | `README.md`, `Assets/E_VFX/Final/Docs/PIPELINE.md` |
| Backend de scripts del player de escritorio: Mono (solo Android figura con IL2CPP) | `ProjectSettings/ProjectSettings.asset:846` |
| Máquina: 4 CPU, 15 GiB RAM + 3 GiB swap, 29 GB libres, sin GPU. Player: `llvmpipe`, OpenGL 4.5 Core, con `GL_ARB_compute_shader` | `/opt/spbuild/out/n1.player.log` |
| `/opt/sp` es una copia ANTERIOR al merge: tiene `Library` (3,9 GB) y `Assets/ZzGrabador`, pero NO tiene `Assets/E_VFX` ni `com.unity.visualeffectgraph`. No es un repo git | comparación de `Packages/manifest.json`; `ls /opt/sp` |
| Consecuencia: el contenido de VFX Fase 2 (5148 archivos) nunca se importó, compiló ni construyó en esta máquina | ídem |
| VFX Graph es paquete incluido en el Editor (se resuelve sin red) | `/opt/unity/Editor/Data/Resources/PackageManager/BuiltInPackages/com.unity.visualeffectgraph` |
| Primer build Linux: 113 min; incrementales: 80–100 s | `/opt/spbuild/build*.log` |
| Herramientas: `dotnet` 8.0.318 y Roslyn dentro de Unity (`/opt/unity/Editor/Data/DotNetSdk/`), `xvfb-run`, `ffmpeg`, `pulseaudio`, `python3`, `git-lfs`, Vulkan por software en `/opt/lavapipe` y `/opt/swiftshader-llvm-fast`. No hay `rsync`, `glxinfo`, `dotnet`/`mono` en el PATH | inspección |
| Rutas de Windows fijas en el módulo VFX (`D:\Temp\vfx\...`) en reportes, capturas, perf y varios tests | `Editor/Pipeline/BuildReport.cs:167`, `BatchEntry.cs:16-17`, `Editor/Build/ShowcaseSmokeBuild.cs:40`, `Integration/SP/Editor/Checks/VfxChecksLauncher.cs:29`, `Integration/SP/Editor/Rendimiento/VfxRendimientoArchivos.cs:27,36` |

### 2.2 Dónde está "el de nieve"

Es el **"puesto nevado de cursada"**: dos estaciones armadas por código en SC_Operacion (inicio del bosque de Cuarteles y antes de la plaza de la Ciudad).

| Pieza | Archivo |
|---|---|
| Sonda que crea los dos puestos cuando existen jugador, cámara y `OperacionDirector` (`SceneName = "SC_Operacion"`, radio de activación 90 m; se apaga con `-vfxsincursada` o `CursadaOutpostSettings.Enabled`) | `Assets/E_VFX/Final/Integration/SP/Cursada/SpCursadaShowcase.cs` |
| Construcción: placa de nieve de 8 m, nevada (Shuriken, 900 partículas), "patrullero nevado" de cubos con parabrisas y barra de luces, blanco de outline, niebla, cúpula, agua | `Assets/E_VFX/Cursada/Scripts/View/CursadaWorld.cs` (`BuildSnowField`, `BuildPatrolCar`) |
| Catálogo de los 10 efectos de cursada: CU-01 Nieve compacta, CU-02 Nieve sobre vehículos, CU-03 Parabrisas, CU-04 Luces del patrullero, CU-05 Outline al apuntar, CU-06 Huellas en la nieve, CU-07 Pixelado, CU-08 Dither, CU-09 Nevada, CU-10 Niebla de partículas (+ extras CX-01..07) | `Assets/E_VFX/Cursada/Scripts/Catalog/CursadaCatalog.cs` |
| Interruptores del panel (10, congelados por pruebas) | `Assets/E_VFX/Final/Settings/CursadaSwitches.cs` |
| Ajustes del puesto (posiciones, radio, ids apagados) | `Assets/E_VFX/Cursada/Scripts/Model/CursadaOutpostSettings.cs` |
| Los shaders de nieve exponen color y niveles como propiedades (`_Color`, `_Color_1`, `_Snow_level`, `_Mask`; `_snow_level`, `_Snow_angle`; `_Texture2D`, `_coloemissive`): se pueden **retematizar con variantes de material, sin regenerar grafos** | `Shaders/Opacos/Nieve/Nieve compacta.shadergraph`, `Shaders/Opacos/Nieve vehiculos/S_positionSnow.shadergraph`, `Shaders/particulas/Nieve.shadergraph` |
| EX-06 Clima NO tiene nieve (lluvia en Bosque, ceniza en Ciudad) | `Bridge/Levels/LevelEffectTable.cs` |

### 2.3 Dónde están las huellas hoy

- **Huellas que existen**: solo CU-06 "Huellas en la nieve", dentro del puesto nevado. Técnica: cámara ortográfica cenital que renderiza un `VisualEffect` (`camino.vfx`) a un RenderTexture 512x512, acumulado con `Graphics.Blit` y leído por el shader de nieve como `_Mask`. Sigue al soldado poseído (no al tanque), solo sobre la placa de 8 m y depende de VFX Graph (compute). Archivo: `Assets/E_VFX/Cursada/Scripts/View/CursadaTracksRig.cs`.
- **Marcas de oruga del tanque: no existen** en ningún lado (ni en el juego nativo ni en VFX). Lo más cercano: `Presentation/DecalPool.cs` (cráter, agujero de bala, sangre), `Presentation/VehicleFxReactor.cs` (destello, chispas y humo progresivo bajo 60 % de vida), `Operacion/PolvoDelDesierto.cs`, sonido `SfxKind.Orugas`.
- El renderer de VFX (`Assets/E_VFX/Final/Data/Rendering/VFXFinal_Renderer.asset`) ya trae la feature **Decal** de URP y lo activa `SpCameraBinder` en las escenas principales; el renderer base (`Assets/Settings/PC_Renderer.asset`) solo trae SSAO.

### 2.4 Estado de los efectos

- 39 efectos "Final" (SH-OP, SH-TR, SH-EL, PP, PS, EC, EX, LG) + 10 de cursada = 49. La cifra 39 está congelada en ~20 pruebas (`EffectRosterTests`, `LevelEffectTableTests`, `SettingsDataTests`, `OptionsPanelViewTests:518-519`, `SettingsServiceOptionsTests:61,84`, `SeedTests:347`, `ArchitectureTests.CatalogoV2:69`) y el contrato v2-SP es solo aditivo.
- Agregar un efecto "Final" = rebanada de 10 archivos + assets generados en Unity (serializado, con GPU). Solo 8 efectos usan VFX Graph.
- El puente activa efectos solo en `SC_Operacion`, `SC_Gameplay`, `SC_Tutorial` y los 3 sectores (`Integration/SP/Bootstrap/SpSceneTable.cs`); tema por escena en `Bridge/Phases/SegmentMapper.cs`; fase de misión en `Integration/SP/Ports/SpMissionState.cs` (`MissionTrack`: Operation, Village, Tutorial).
- Los efectos "Final" no modifican el juego por diseño (solo presentación): la **influencia** en la jugabilidad tiene que vivir en código del juego.

### 2.5 Grabador (fuera del repo)

`/opt/sp/Assets/ZzGrabador/Grabador.cs` + `/opt/spbuild/grabar.sh`: `-bot tutorial|n1|n2 -video salida.mp4 [-tope s]`, 960x540 a 12 fps con `Time.captureFramerate`, cuadros crudos a ffmpeg, audio con `AudioRenderer` a `.f32`, registro sincronizado `<salida>.log`. El piloto usa modo dios, `EntradaVirtual` y NavMesh, y conoce solo a `MisionDirector` y `OperacionDirector` (objetivo actual, terminado, forzar siguiente). Para niveles nuevos necesita una interfaz genérica de objetivo.

---

## 3. Decisiones tomadas

| # | Decisión | Motivo |
|---|---|---|
| D1 | **La nieve se va del juego; las 10 técnicas de cursada se conservan retematizadas** (barro, polvo, ceniza, lluvia, alarmas) y aplicadas sobre objetos reales del nivel, no en un puesto de exhibición. Códigos CU-01..10 y cantidad (10) no cambian; cambian nombres, materiales y dónde se aplican | El usuario dijo "me encantó, pero quitá el de nieve y hacelo más acorde"; conservar la técnica evita perder trabajo y pruebas. Si se prefiere eliminarlas del todo, basta `CursadaOutpostSettings.Disabled` |
| D2 | **Biblia de contexto**: guerra táctica nocturna low-poly. Bosque = lluvia, barro, charcos, niebla baja. Ruta = polvo, aceite, restos. Ciudad = ceniza, papeles, incendios lejanos. Industrial = vapor, fuego de gas. Lenguaje de luz: rojo = enemigo/alarma, ámbar = objetivo, cian = aliado. Nada de nieve, frío, ciencia ficción ni fantasía | Da el criterio único de "acorde" para efectos, enemigos y niveles |
| D3 | **Los 36 efectos nuevos son un módulo nuevo del juego** (`SP.Efectos`, carpeta `Assets/_Project/Scripts/Efectos/`, códigos CB-01..CB-36), no rebanadas "Final" | No rompe las pruebas que congelan 39; un archivo por efecto permite paralelismo real; pueden influir en la jugabilidad; no necesitan generar assets con Unity |
| D4 | **Técnica por defecto sin compute**: `ParticleSystem` armado por código, mallas procedurales, shaders ShaderLab escritos a mano y quads en pool. VFX Graph solo donde ya existe | Sin GPU; llvmpipe sin verificar para VFX Graph; así el video no depende del resultado del portón G0 |
| D5 | **Huellas del tanque = cinta de malla en pool** apoyada en el suelo por raycast (dos cintas por vehículo), no decals de URP ni RenderTexture | Funciona sobre Terrain y mallas, en cualquier renderer, sin compute, con costo acotado. La deformación por máscara (técnica CU-06) queda como capa extra solo sobre barro |
| D6 | **Influencia** centralizada en `SP.Efectos.InfluenciaDeCampo` (zonas de humo, fuego, barro, charco, luz, ruido, supresión) consultada por IA y movimiento | Un solo punto de enganche con la IA; activable/desactivable; comprobable sin gráficos |
| D7 | Panel "EFECTOS VFX": bloque nuevo "CAMPO DE BATALLA" con 6 interruptores de grupo + 1 deslizador de intensidad (no 36 filas). Por efecto se apaga con `-campooff CB-07,CB-12` | Cambio aditivo chico; una sola actualización de las pruebas que congelan conteos |
| D8 | **6 enemigos nuevos** (uno de margen sobre los 5 pedidos) con el patrón de `PerroEnemigo`, sin tocar `RoleType` ni `WeaponKind` | Patrón ya probado; cada enemigo es un archivo propio |
| D9 | **Niveles nuevos = builder de Editor por nivel + director en runtime**, sobre el kit de `BlockoutScenesBuilder`, con escena horneada (NavMesh, arte, luz) que genera y guarda solo el Integrador | Es el precedente del repo y reutiliza los vestidores de arte e iluminación, que son código de Editor |
| D10 | **No se regeneran SC_Gameplay ni SC_Operacion** desde sus builders. La limpieza se aplica con un parche de runtime nuevo (`AjustesDeNivelCoherencia`) y, solo si hace falta, pasadas de Editor acotadas | Regenerar ~20 builders parciales de escenas binarias es el mayor riesgo de regresión del plan |
| D11 | **Esqueletos primero** (Ola 1): un solo paquete crea todos los archivos compartidos, enums, entradas de menú, escenas vacías y clases vacías. Después cada paquete edita solo archivos propios | Elimina conflictos entre agentes y deja el juego compilando en todo momento |
| D12 | **El proyecto de Unity pasa a ser el checkout del repo** (`/home/user/StrategicPoint`), reutilizando la `Library` de `/opt/sp`. El grabador sigue fuera del repo (carpeta sin versionar, excluida con `.git/info/exclude`) | Los assets que genera Unity quedan donde se versionan; se evita sincronizar dos copias |
| D13 | **Un solo dueño de Unity** (el Integrador, INT) con cola y candado; los agentes validan con compilación sombra (Roslyn de Unity) y el verificador estático | Solo un Editor puede abrir el proyecto y cada instancia pesa varios GB |
| D14 | Modo "captura la bandera" = **Dominio** con 5 banderas, puntos por tener, por permanecer y por tomar, multiplicador por cantidad de banderas, economía de créditos, tienda de soldados y vehículos, mando con las órdenes que ya existen y comandante enemigo con la misma economía | Es exactamente lo que describe el pedido (U12) |
| D15 | Opus audita dos veces: revisión rápida del diff al cierre de cada ola y auditoría total antes del video final | Los problemas se corrigen mientras son baratos y el video muestra el juego ya auditado |
| D16 | Pruebas nuevas en una clase aparte `SP.EditorTools.ChecksCoherencia` (parcial, un archivo por paquete, descubrimiento por atributo) | Evita editar la suite existente (archivos compartidos) |

---

## 4. Reglas transversales (valen para todos los paquetes)

- **R1 Propiedad de archivos.** Cada paquete edita solo los archivos de su columna "Propios". Los archivos compartidos (lista en 5.3) los toca solo INT. Si un paquete necesita un cambio fuera de lo suyo, lo pide a INT por escrito.
- **R2 Sin búsquedas globales en runtime nuevo**: nada de `GameObject.Find`, `Find*ObjectByType`, `Camera.main`, `Resources.Load<`. Usar `ActorRegistry`, `Vehicle.Todos`, `SP.Core.CamaraPrincipal.Actual`, `RecursosCache`, `RaicesDeEscena`.
- **R3 Estáticos**: todo estático mutable se reinicia en `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]`.
- **R4 Lógica con `Tick(dt)`**, no con `Time.time`, para poder probarla sin gráficos y de forma determinista. Aleatoriedad con semilla.
- **R5 Materiales compartidos** (caché estática por clave) + `MaterialPropertyBlock`; ningún `new Material` por instancia. Todo en pool; nada de `Instantiate`/`Destroy` por evento en combate.
- **R6 Presupuesto**: cada efecto declara tope de partículas, de instancias y distancia de corte en `PresupuestoDeEfectos`; cada enemigo declara su tope simultáneo. Presupuesto global en 7.C.
- **R7 Enums solo al final** (`SfxKind`, y si hiciera falta `RoleType`/`WeaponKind`); valores del contrato VFX nunca se renumeran; contrato v2-SP solo aditivo.
- **R8 Sin artista**: geometría, animación, texturas y sonidos se generan por código o reutilizan lo que ya está en el repo (incluido lo CC0 de `Assets/ARTS` y `Assets/E_VFX/Final/Audio`). No se descarga nada.
- **R9 Los `.meta` los genera Unity** durante la integración; ningún agente los inventa ni los copia. Las escenas `.unity` y assets generados los crea y versiona solo INT.
- **R10 Shaders nuevos** escritos a mano van en `Assets/_Project/Resources/Shaders/` (entran al build sin tocar "Always Included") y deben compilar en OpenGL Core sin compute.
- **R11 Coherencia (D2)**: paleta y motivos de la biblia de contexto. Prohibido: nieve, vaho, colores neón fuera del lenguaje de luz, criaturas, ciencia ficción.
- **R12 Cada paquete entrega**: código, sus comprobaciones `COH-*` en su archivo parcial de `ChecksCoherencia`, y una nota de 10 líneas en `Docs/FASE_COHERENCIA/<paquete>.md` (qué hace, cómo se prueba, límites conocidos).
- **R13 Texto en pantalla** en castellano, mayúsculas sin tilde en HUD (estilo actual del juego).
- **R14 Compatibilidad**: nada nuevo se activa en `SC_MainMenu`, `SC_Loading` ni en la suite sin gráficos salvo que el paquete lo pida; todo efecto nuevo respeta `-vfxoff` y el interruptor del panel.

---

## 5. Paralelismo y cola de Unity

### 5.1 Roles

| Rol | Cantidad | Qué hace |
|---|---|---|
| **INT — Integrador y dueño de Unity** | 1 (el coordinador o un agente dedicado) | Único que lanza Unity y builds; único que edita archivos compartidos, escenas y assets generados; fusiona ramas de agentes; corre los portones y hace el commit de cada ola |
| **Agentes de código** | 4 a 15 por ola | Un paquete cada uno, en archivos propios; validan con compilación sombra y verificador estático; nunca lanzan Unity |
| **Auditores Opus** | 1 por ola + 6 en la Ola 7 | Solo lectura y reportes; no corrigen (corrigen agentes Fable) |

### 5.2 Espacios de trabajo

- Checkout principal `/home/user/StrategicPoint` = proyecto de Unity e integración. Solo INT escribe ahí.
- Cada agente trabaja en un **worktree disperso** (solo código, sin bajar LFS) para no gastar disco (29 GB libres):
  `GIT_LFS_SKIP_SMUDGE=1 git worktree add --no-checkout /home/user/wt/<paquete> -b coh/<paquete>` y luego `git sparse-checkout set Assets/_Project/Scripts Assets/E_VFX Docs Tools ProjectSettings Packages` + `git checkout`.
- El agente hace commits en su rama `coh/<paquete>`; INT la fusiona. Con archivos disjuntos no hay conflictos; si aparece uno, es una violación de R1 y se devuelve.

### 5.3 Archivos compartidos (solo INT)

`Actors/SoldierClasses.cs` · `Presentation/GenericSfx.cs` (enum `SfxKind`) · `Presentation/MainMenuController.cs` · `Core/ProgresoDeNiveles.cs` · `Editor/CliBuilder.cs` · `ProjectSettings/EditorBuildSettings.asset` · `Assets/E_VFX/Final/Integration/SP/Bootstrap/SpSceneTable.cs` y `SpGameInstallers.cs` · `Assets/E_VFX/Final/Bridge/Phases/SegmentMapper.cs` · `Assets/E_VFX/Final/Core/Primitives/Enums.cs` · `Assets/E_VFX/Final/Integration/SP/Ports/SpMissionState.cs` · `Assets/E_VFX/Final/Settings/*` y `Game/UI/Model/OptionsCatalog.cs` · pruebas VFX que congelan conteos · todas las escenas `.unity`, prefabs y `.meta`.

Excepciones con dueño único declarado en su paquete: `Ai/AiBrain*.cs` (P2.10), `Presentation/VehicleFxReactor.cs` (P2.8), `Operacion/OperacionDirector.*.cs` y `Mision/MisionDirector.cs` (P3.10), módulo Cursada (P2.1/P2.2).

### 5.4 Validación sin Unity (la hace cada agente)

1. `Tools/Linux/compilar_sombra.sh [--worktree DIR]` (lo crea INT en la Ola 0): compila Assembly-CSharp y Assembly-CSharp-Editor con el Roslyn de Unity (`/opt/unity/Editor/Data/DotNetSdk/dotnet` + `sdk/8.0.318/Roslyn/bincore/csc.dll`), tomando referencias y defines del `.rsp` más nuevo de `Library/Bee/artifacts/*.dag/` del checkout principal y la lista de fuentes del worktree del agente. Sale con 0 si no hay errores.
2. `python3 Tools/Ci/verificar_estatico.py` (ignorando "falta-meta" de sus archivos nuevos hasta la integración).
3. Sus comprobaciones `COH-*` se escriben pero las ejecuta INT.

Si la compilación sombra no llegara a funcionar (portón G1), el reemplazo es compilación real por lotes: INT fusiona y corre el trabajo J1 cada vez que se juntan 3 ramas.

### 5.5 Cola de Unity (solo INT, de a un trabajo)

Envoltorio `Tools/Linux/unity_cola.sh <etiqueta> <args>`: toma el candado `flock /tmp/sp_unity.lock`, corre `/opt/unity/Editor/Unity -batchmode -projectPath /home/user/StrategicPoint -logFile Logs/cola/<etiqueta>.log <args>` (bajo `xvfb-run -a` cuando el trabajo necesita dispositivo gráfico) y guarda duración y código de salida en `Logs/cola/historial.tsv`.

| Trabajo | Qué | Cuándo | Costo esperado |
|---|---|---|---|
| J1 | Importar + compilar (`-nographics -quit`) | Tras cada tanda de fusiones | 1–3 min con caché |
| J2 | Generar escenas (`-executeMethod SP.EditorTools.NivelesNuevosBuilder.GenerarDesdeCli -nivel N`) | Olas 1, 4, 5 y cuando cambie un plano | 1–3 min por escena |
| J3 | Suite del juego (`HeadlessTestRunner.RunAll`) | Cierre de cada ola | a medir en Ola 0 |
| J4 | Comprobaciones nuevas (`ChecksCoherencia.CorrerTodos`) | Tras cada tanda de fusiones | < 3 min |
| J5 | Pruebas VFX EditMode (`-runTests -testPlatform EditMode -assemblyNames DaVinci.VFXFinal.Tests.EditMode`) | Cierre de olas que tocan `Assets/E_VFX` | a medir en Ola 0 |
| J6 | Generación de assets VFX (`BatchEntry.GenerateOnly`, sin `-nographics`) | Solo si cambia un grafo (se evita por D4) | minutos por efecto |
| J7 | Build Linux (`CliBuilder.BuildLinux64`) | Cierre de cada ola; nunca en paralelo con una grabación | primero: horas (shaders VFX); luego 2–15 min |
| J8 | Piloto en el player bajo Xvfb (`-bot <nivel> -tope <s>`) | Humo de cada ola y grabaciones | tiempo real del nivel x ~3 |

Orden fijo al cierre de una ola: fusiones → J1 → J2 (si aplica) → J4 → J3 → J5 (si aplica) → verificador estático completo → J7 → J8 de humo → revisión Opus de la ola → commit.
El player (J8) no usa el candado, pero con 4 CPU no se corre durante un J7.

### 5.6 Portón de cierre de cada ola (lo verifica INT)

1. Compila sin errores (J1) y el verificador estático da OK.
2. `ChecksCoherencia`: 0 fallas. Suite del juego y pruebas VFX: ninguna falla nueva respecto de `Docs/FASE_COHERENCIA/LINEA_BASE_LINUX.md`.
3. Build Linux exitoso; el piloto completa Tutorial, Nivel 1 y Nivel 2 (y los niveles nuevos ya entregados) sin excepciones en `player.log`.
4. Rendimiento: el tiempo medio de cuadro del piloto en Nivel 2 no empeora más de 15 % contra la línea base de la Ola 0.
5. Revisión Opus de la ola (sobre el diff y 20 capturas del piloto): sin hallazgos bloqueantes.
6. Commit único `Fase Coherencia · Ola N: <título>` con los trailers de atribución de la sesión; `Docs/FASE_COHERENCIA/ESTADO.md` actualizado.

---

## 6. Olas y paquetes

Abreviaturas de ruta: `S/` = `Assets/_Project/Scripts/` · `V/` = `Assets/E_VFX/Final/` · `C/` = `Assets/E_VFX/Cursada/` · `D/` = `Docs/FASE_COHERENCIA/`.
Cada ola termina con el portón 5.6 y un commit. Las olas 4 y 5 se pueden desarrollar a la vez (archivos disjuntos) pero se integran en orden.

| Ola | Título | Agentes | Deja el juego |
|---|---|---|---|
| 0 | Base Linux, líneas base y portones | INT | Igual que hoy, construido en Linux con VFX Fase 2 |
| 1 | Esqueletos y contratos | INT + 4 | Igual que hoy; todo lo nuevo existe vacío y bloqueado |
| 2 | Coherencia visual: sin nieve, huellas del tanque, suelo, vehículos, variantes, influencia | INT + 14 | N1, N2 y Tutorial sin nieve, con 16 efectos nuevos y los 49 variados |
| 3 | Enemigos, combate, ambiente y limpieza de niveles | INT + 15 | Niveles existentes limpios, con 6 enemigos nuevos y 14 efectos más |
| 4 | Tres niveles nuevos | INT + 10 | Campaña de 5 niveles jugable de punta a punta |
| 5 | Dominio (captura la bandera) | INT + 9 | Modo extra jugable contra la IA |
| 6 | Pulido, rendimiento, sonido y video borrador | INT + 5 | Versión candidata + video borrador |
| 7 | Auditoría Opus, correcciones y video final | 6 Opus + 4 Fable + INT | Versión auditada + video final |

### Ola 0 — Base Linux, líneas base y portones (solo INT)

| ID | Tarea | Aceptación verificable |
|---|---|---|
| P0.1 | Preparar el proyecto en el checkout: `cp -a /opt/sp/Library /home/user/StrategicPoint/Library`; copiar `/opt/sp/Assets/ZzGrabador` al checkout; agregar `Assets/ZzGrabador/`, `Assets/ZzGrabador.meta` y `Grabaciones/` a `.git/info/exclude`. No tocar `/opt/sp` ni `/opt/spbuild` (quedan como respaldo) | `git status` limpio; `du -sh Library` ≈ 3,9 GB |
| P0.2 | Primera importación y compilación con VFX Fase 2 (J1). Si la `Library` copiada diera problemas, borrarla y reimportar de cero | Código de salida 0; sin `error CS` en el log; existen `Library/ScriptAssemblies/Assembly-CSharp.dll` y los `DaVinci.VFXFinal.*.dll`; duración anotada |
| P0.3 | Herramientas en `Tools/Linux/`: `unity_cola.sh`, `compilar_sombra.sh`, `construir_linux.sh`, `piloto.sh` (player bajo Xvfb con pulseaudio, como `/opt/spbuild/grabar.sh`). Método `SP.EditorTools.CliBuilder.BuildLinux64` (salida por argumento `-salida`, escenas del build) | **Portón G1**: `compilar_sombra.sh` da 0 errores en HEAD limpio, detecta con archivo y línea un error inyectado en un worktree de prueba, y tarda < 2 min |
| P0.4 | Líneas base: suite del juego (J3) y pruebas VFX EditMode (J5). Para las rutas `D:\Temp\vfx` usar `-vfxOut`/`-vfxReports`; lo que aun así falle por la plataforma se anota, no se arregla | `D/LINEA_BASE_LINUX.md` con totales, duración y lista de fallas preexistentes con su causa |
| P0.5 | Build base con VFX (J7) a `/opt/spbuild2/`. Es el build largo (compila shaders de 63 Shader Graph y 11 VFX Graph): lanzarlo apenas pase P0.2; mientras corre, los agentes de la Ola 1 ya trabajan con compilación sombra | **Portón G2**: build exitoso; tiempo y tamaño anotados. Si supera 4 h o se queda sin memoria: reducir variantes (stripping de URP, quitar del build escenas y shaders de la vitrina VFX que el juego no usa) y repetir |
| P0.6 | **Portón G0 — VFX Graph en llvmpipe**: correr `piloto.sh n2 240` con un diagnóstico temporal (en `Assets/ZzGrabador`, fuera del repo) que registre `SystemInfo.supportsComputeShaders`, `graphicsDeviceType` y `aliveParticleCount` de cada `VisualEffect`, y guardar cuadros de una explosión PS-01 y de impactos EX-03 | G0 PASA si hay partículas vivas y se ven en los cuadros. Si FALLA: se activa P2.16 (respaldo sin compute) y se anota en `D/ESTADO.md`. En ambos casos queda medido el tiempo medio de cuadro (línea base de 5.6-4) |
| P0.7 | Grabaciones base de humo: tutorial, n1, n2 con el build nuevo | 3 `.mp4` con audio; `player.log` sin excepciones; capturas del puesto nevado guardadas en `D/antes/` para comparar |
| P0.8 | `D/ESTADO.md` (tablero de paquetes con dueño, rama y estado) y commit "Ola 0" (solo herramientas y documentos) | Commit hecho; nada de juego cambió |

### Ola 1 — Esqueletos y contratos

Objetivo: que después de esta ola ningún paquete necesite tocar un archivo compartido. El jugador no nota cambios.

| ID | Paquete (dueño) | Propios | Contenido | Aceptación |
|---|---|---|---|---|
| P1.1 | Compartidos (INT) | lista 5.3 | (a) `SfxKind`: agregar al final los valores de 7.I; `GenericSfx.Generate` delega los nuevos en `SfxSinteticoDeCampo.Generar`. (b) `SoldierClasses`: 6 definiciones y despacho por prefijo `Dron`, `Fogonero`, `Mortero`, `Mula`, `Zapador`, `Oficial`. (c) `ProgresoDeNiveles`: `IdNivel3 = 2`, `IdNivel4 = 3`, `IdNivel5 = 4`, `IdDominio = 5`. (d) `MainMenuController`: selector de 8 tarjetas en 2 páginas de 2x2 (Tutorial, N1, N2, N3 / N4, N5, Dominio, reservada) con datos en una tabla única; las nuevas quedan bloqueadas por bandera hasta su ola; con `-nivelesdev` se desbloquean. (e) Build settings: `SC_Nivel3`, `SC_Nivel4`, `SC_Nivel5`, `SC_Dominio`. (f) Puente VFX: `SpSceneTable.MainScenes` += 4; `SegmentMapper` (N3 Forest, N4 City, N5 Forest, Dominio Road); `MissionTrack.Campaign = 3`; `SpMissionState.RawPhase` lee `GuiaDeNivel.Actual`; ampliar `SegmentMapperTests`. (g) Panel: bloque "CAMPO DE BATALLA" (D7) en `SettingsData` (`campoOffMask`, `campoIntensity`), validador, migrador, `OptionsCatalog`; actualizar los conteos congelados (`OptionsPanelViewTests:518-519`, `SettingsServiceOptionsTests:61,84` y las pruebas de `SettingsData`/migración). (h) `SpGameInstallers.AddDefaults` llama a `CampoInstallers.AddTo` y `VariantesInstallers.AddTo`. (i) `S/Editor/ChecksCoherencia.cs`: atributo `[Coherencia("COH-XXX-nn")]`, corredor por reflexión, entrada CLI `CorrerTodos`, resultado en `Temp/coherencia_result.txt` | J1 sin errores; J5 sin fallas nuevas; con el juego sin argumentos las tarjetas 1–3 se comportan igual que antes (`TextoDeTarjeta`, `TarjetaJugable`) |
| P1.2 | Kit de efectos | `S/Efectos/*` (kit + 36 archivos `CBnn_*.cs` vacíos), `V/Integration/SP/Campo/CampoInstallers.cs` | `EfectoDeCampo` (base: `Iniciar`, `Tick(dt)`, `Apagar`), `CatalogoDeCampo` (36 entradas: código, nombre, grupo, biomas), `DirectorDeEfectos` (uno por escena de juego, se suscribe a `EventBus`, reparte `Tick`), `PresupuestoDeEfectos`, `AjustesDeCampo` (panel y `-campooff`), `FabricaDeParticulas` (ParticleSystem por código con materiales compartidos), `SelloDeSuelo` (pool de quads apoyados), `ContextoDeNivel`, `InfluenciaDeCampo` (API de zonas, sin enganches todavía). Las API públicas que otros paquetes consumen quedan fijadas aquí (ver 7.C "API") | COH-KIT-01: 36 códigos únicos con grupo. COH-KIT-02: el director no existe en menú/carga ni con `-vfxoff`. COH-KIT-03: 10 000 ciclos pedir/devolver en cada pool sin superar topes ni crecer la memoria administrada |
| P1.3 | Kit de enemigos | `S/Enemigos/KitDeEnemigo.cs`, `MallaProcedural.cs`, `AnimacionProcedural.cs`, 6 archivos `Enemigo*.cs` vacíos | Ayudas comunes extraídas del patrón de `PerroEnemigo` (ocultar cuerpo humano, anular cerebro, caché de materiales, piezas, pata de 2 huesos, osciladores, muerte), sin modificar `PerroEnemigo.cs`. Cada vacío expone `static X Aplicar(Soldier)` que por ahora no hace nada | COH-ENE-00: `Aplicar` sobre un enemigo común lo deja intacto y vivo |
| P1.4 | Kit de niveles | `S/Niveles/GuiaDeNivel.cs`, `DirectorDeNivelBase.cs`, `Oleadas.cs`, `ZonaDeObjetivo.cs`, 3 directores vacíos; `S/Editor/Niveles/KitDePlano.cs`, `NivelesNuevosBuilder.cs`, 4 `Plano_*.cs` mínimos | `IGuiaDeNivel` { `Clave`, `FaseCruda`, `TextoObjetivo`, `PuntoObjetivo()`, `Terminado`, `Victoria`, `ForzarSiguiente()` } + registro `GuiaDeNivel.Actual`. `DirectorDeNivelBase`: máquina de fases con `Tick(dt)`, cartel de objetivo, victoria/derrota vía `GameOutcomeController`, progreso vía `ProgresoDeNiveles`, alta de enemigos. `KitDePlano`: copia pública del kit de `BlockoutScenesBuilder` (base de demo, cubo, muro, rampa, plataforma, zona, enemigo, torreta, tanque enemigo, cerrar con NavMesh) sin tocar el original. Planos mínimos: piso 60x60, escuadra, 1 enemigo, zona de victoria. INT genera las 4 escenas (J2) | COH-NIV-00: cada escena carga con escuadra, cámara, NavMesh y `GuiaDeNivel.Actual`; en el player con `-nivelesdev` el piloto llega a la zona y gana |
| P1.5 | Núcleo de Dominio | `S/Dominio/Marcador.cs`, `Economia.cs`, `CatalogoDeUnidades.cs` (completos, lógica pura) + vacíos de `DominioDirector`, `Bandera`, `Cuartel`, `TiendaDeUnidades`, `MandoDeDominio`, `ComandanteIA`, `DominioHud` | Reglas de 7.H implementadas como clases puras con `Tick(dt)` | COH-DOM-01..06 (7.H) pasan |
| P1.6 | Piloto genérico (INT) | `Assets/ZzGrabador/Grabador.cs` (fuera del repo) | `Objetivo`, `Terminado`, `Clave` y `Forzar` usan `GuiaDeNivel.Actual` cuando existe; modos `-bot` con `n3`, `n4`, `n5` o `dominio` | El piloto gana las 4 escenas mínimas |

Cola de Unity: J1 → J2 (4 escenas) → J4 → J3 → J5 → J7 → J8 (tutorial, n1, n2, n3 mínimo).

### Ola 2 — Coherencia visual

| ID | Paquete | Propios | Depende | Aceptación (además de compilar) |
|---|---|---|---|---|
| P2.1 | Quitar el puesto nevado y llevar la cursada al contexto (7.A) | `C/Scripts/**`, `V/Integration/SP/Cursada/**`, pruebas `C/Tests/**` | P1.1 | COH-NIE-01: en SC_Operacion no existen `VFXF_Cursada_PlacaNieve`, la nevada ni el patrullero. COH-NIE-02: los 10 interruptores siguen existiendo y cada uno enciende/apaga al menos un objeto en contexto. COH-NIE-03: ningún texto visible (panel, HUD, catálogo) contiene "nieve", "nevad" ni "snow". COH-NIE-04: ningún material de objetos `VFXF_Cursada_*` tiene albedo casi blanco (V > 0,85 y S < 0,1) |
| P2.2 | Rótulos de cursada (INT) | `V/Settings/CursadaSwitches.cs` y pruebas que comparan nombres | P2.1 | J5 sin fallas nuevas; `CursadaSwitches.Count` sigue en 10 |
| P2.3 | Contexto por bioma y paleta | `S/Efectos/ContextoDeNivel.cs`, `PaletaDeCampo.cs`, `SuperficieDeCampo.cs` | P1.2 | COH-CTX-01: 12 coordenadas conocidas de N1 y N2 devuelven el bioma y la superficie esperados. COH-CTX-02: toda la paleta cumple D2 (sin blancos puros ni saturación > 0,8 salvo luces) |
| P2.4 | (mismo agente que P2.3) Vestido de contexto: parches de barro, sitios de charco y bolsas de niebla por reglas de bioma (determinista por semilla), incluidos los dos lugares donde estaba el puesto nevado | `S/Efectos/VestidoDeContexto.cs` | P2.3 | COH-VES-01: misma semilla = mismas posiciones; nada sobre rutas de vehículo marcadas ni a < 2 m de una puerta u objetivo; ≤ 40 sitios activos por tramo |
| P2.5 | CB-01 Huellas de oruga y CB-02 Rodadas (7.B) | `S/Efectos/CintaDeSuelo.cs`, `CB01_*.cs`, `CB02_*.cs`, `Assets/_Project/Resources/Shaders/SP_CintaDeSuelo.shader` | P1.2, P2.3 | COH-EFX-01a..e (7.B) |
| P2.6 | CB-03 Barro y polvo de rodadura, CB-04 Vegetación aplastada | `CB03_*.cs`, `CB04_*.cs` | P2.5 | Criterios de 7.C |
| P2.7 | CB-05 Pisadas, CB-06 Casquillos, CB-09 Rastro de sangre | `CB05_*.cs`, `CB06_*.cs`, `CB09_*.cs` | P1.2, P2.3 | 7.C |
| P2.8 | CB-13 Daño progresivo, CB-14 Munición en cadena, CB-15 Carcasa al rojo | `CB13_*.cs`, `CB14_*.cs`, `CB15_*.cs`, `S/Presentation/VehicleFxReactor.cs` | P1.2 | 7.C; la suite existente de vehículos no cambia de resultado |
| P2.9 | CB-10 Escape diésel, CB-11 Onda de boca del cañón, CB-12 Chispas de roce | `CB10_*.cs`, `CB11_*.cs`, `CB12_*.cs` | P1.2 | 7.C |
| P2.10 | Influencia en la jugabilidad (D6): enganches de visión, oído, velocidad y daño | `S/Efectos/InfluenciaDeCampo.cs`, puntos de enganche en `S/Ai/AiBrain*.cs` y en el motor de movimiento del soldado | P1.2 | COH-INF-01: un enemigo no adquiere objetivo a través de una zona de humo de 6 m. COH-INF-02: fuego daña 8/s a cualquiera dentro y la IA lo rodea. COH-INF-03: barro reduce 25 % la velocidad a pie y 15 % la del blindado. COH-INF-04: con `Influencia.Activa = false` la suite existente da exactamente lo mismo que la línea base |
| P2.11 | Variantes A — impactos, escombros, sangre, trazadoras, vidrio (7.D) | `V/Integration/SP/Variantes/VariantesImpacto.cs` + configuraciones propias | P1.1 | COH-VAR-A: 200 eventos con semillas distintas producen ≥ 4 variantes distinguibles por efecto y la misma semilla repite la misma |
| P2.12 | Variantes B — fuego, explosión, humo, clima, calor (7.D) | `V/Integration/SP/Variantes/VariantesFuego.cs` | P1.1 | COH-VAR-B, igual criterio |
| P2.13 | Variantes C — destrucción, muerte, vegetación, terreno, outline, pantalla y logros (7.D) | `V/Integration/SP/Variantes/VariantesMundo.cs`, `VariantesInstallers.cs` | P1.1 | COH-VAR-C, igual criterio |
| P2.14 | CB-07 Aceite y combustible, CB-08 Charcos reactivos | `CB07_*.cs`, `CB08_*.cs`, `Assets/_Project/Resources/Shaders/SP_Charco.shader` | P2.4 | 7.C |
| P2.15 | CB-16 Lavado de rotor | `CB16_*.cs` | P1.2 | 7.C |
| P2.16 | Respaldo sin compute para los 8 efectos con VFX Graph y `camino.vfx` (**solo si G0 falló**) | `V/Integration/SP/Respaldo/*` | G0 | Con `-vfxsincompute` cada uno de los 9 muestra partículas Shuriken equivalentes; sin el argumento y con compute, nada cambia |
| P2.17 | Audio lote A (7.I): orugas sobre barro/asfalto, chapoteo, casquillos, escape, cañón con cola, crujido de carcasa, estallidos de munición, rotor cercano | `S/Presentation/SfxSinteticoDeCampo.cs` (sección A) | P1.1 | COH-AUD-A: cada `SfxKind` nuevo del lote devuelve un clip > 0,1 s, pico ≤ 0,95 y sin DC |

Cola de Unity: J1 → J4 → J3 → J5 → J7 → J8 (tutorial, n1, n2). Humo visual obligatorio: 12 capturas del tramo del tanque en N2 (fase Huida) y de los tanques de N1 con las dos bandas de huella visibles; 6 capturas de los dos sitios del antiguo puesto nevado sin blanco.

### Ola 3 — Enemigos, combate, ambiente y limpieza de niveles

| ID | Paquete | Propios | Depende | Aceptación |
|---|---|---|---|---|
| P3.1 | Enemigo DRON "AVISPA" | `S/Enemigos/EnemigoDron.cs` | P1.3 | 7.E + COH-ENE-01 |
| P3.2 | Enemigo FOGONERO (lanzallamas) | `EnemigoFogonero.cs` | P1.3, API de CB-23 | 7.E + COH-ENE-02 |
| P3.3 | Enemigo MORTERO "YUNQUE" | `EnemigoMortero.cs` | P1.3, API de CB-24 | 7.E + COH-ENE-03 |
| P3.4 | Enemigo MULA (robot oruga) | `EnemigoMula.cs` | P1.3, API de CB-01 | 7.E + COH-ENE-04 |
| P3.5 | Enemigo ZAPADOR (minas y cargas) | `EnemigoZapador.cs`, `MinaDeZapador.cs` | P1.3 | 7.E + COH-ENE-05 |
| P3.6 | Enemigo OFICIAL INHIBIDOR | `EnemigoOficial.cs` | P1.3, CU-07 retematizado | 7.E + COH-ENE-06 |
| P3.7 | CB-17 Estela de cohete, CB-18 Rebotes trazadores, CB-19 Supresión | `CB17_*.cs`, `CB18_*.cs`, `CB19_*.cs` | P2.10 | 7.C |
| P3.8 | CB-20 Astillado y fuga de sacos, CB-21 Metralla de granada, CB-22 Humo táctico | `CB20_*.cs`, `CB21_*.cs`, `CB22_*.cs` | P2.10 | 7.C |
| P3.9 | Limpieza automática de N1, N2 y Tutorial (7.F-1): correr los auditores existentes en Linux y corregir por datos | `S/Presentation/AjustesDeNivelCoherencia.cs`, `S/Editor/Niveles/LimpiezaCoherencia.cs`, `D/LIMPIEZA_NIVELES.md` | Ola 2 | COH-LIM-01..05 (7.F) |
| P3.10 | Composición de enemigos y ritmo en los niveles existentes (7.F-2). Dueño único de `S/Operacion/OperacionDirector.*.cs` y `S/Mision/MisionDirector.cs` durante la ola | esos archivos + `S/Niveles/ComposicionDeEnemigos.cs` | P3.1–P3.6 | COH-LIM-06: cada enemigo nuevo aparece al menos una vez en N1 o N2 con la dificultad media; el piloto completa N1 y N2; los topes simultáneos de 7.E se respetan |
| P3.11 | Señalética, luz y narrativa (7.F-3): lenguaje de luz, nombres de zona, briefing por nivel | `S/Presentation/SenaleticaDeNivel.cs`, `S/UI/BriefingDeNivel.cs` | P3.9 | COH-LIM-07: cada objetivo de N1 y N2 tiene luz ámbar o baliza a < 15 m; cada nivel muestra un briefing de ≤ 3 líneas |
| P3.12 | CB-23 Lanzallamas, CB-24 Mortero, CB-25 Bengala de iluminación | `CB23_*.cs`, `CB24_*.cs`, `CB25_*.cs` | P2.10 | 7.C |
| P3.13 | CB-26 Reflectores volumétricos, CB-27 Insectos y luciérnagas, CB-28 Viento con hojas, papeles y arena | `CB26_*.cs`, `CB27_*.cs`, `CB28_*.cs` | P2.3 | 7.C |
| P3.14 | CB-29 Frente lejano, CB-30 Tormenta | `CB29_*.cs`, `CB30_*.cs` | P2.3 | 7.C |
| P3.15 | Audio lote B (7.I): los 6 enemigos, mortero, lanzallamas, rebotes, trueno, sirena | `SfxSinteticoDeCampo.cs` (sección B) | P1.1 | COH-AUD-B |

Orden interno: P3.1–P3.8 y P3.12–P3.15 en paralelo desde el inicio; P3.9 en paralelo; P3.10 y P3.11 arrancan cuando están fusionados los enemigos.
Cola de Unity: J1 → J4 → J3 → J7 → J8 (tutorial, n1, n2) + "desfile de enemigos" (escena mínima N3 con `-desfile`: aparece cada enemigo nuevo, se graba 20 s de cada uno para la revisión Opus).

### Ola 4 — Tres niveles nuevos

Cada nivel lo hacen dos agentes: uno el **plano** (Editor: geometría, vestido, marcadores, enemigos fijos) y otro el **director** (runtime: fases, oleadas, condiciones). El contrato entre ambos es la lista de marcadores de 7.G: el plano los crea con ese nombre bajo la raíz `Marcadores` y asigna las referencias al director al cerrar la escena (como hace `BlockoutScenesBuilder.Objetivo`).

| ID | Paquete | Propios | Depende | Aceptación |
|---|---|---|---|---|
| P4.1 | Nivel 3 PUENTE CORTADO — plano | `S/Editor/Niveles/Plano_Nivel3.cs` | P1.4, P4.7 | 7.G-N3 + COH-NIV-G (comunes) |
| P4.2 | Nivel 3 — director | `S/Niveles/Nivel3_PuenteCortado.cs` | P1.4, Ola 3 | 7.G-N3 |
| P4.3 | Nivel 4 REFINERIA EN LLAMAS — plano | `S/Editor/Niveles/Plano_Nivel4.cs` | P1.4, P4.7 | 7.G-N4 |
| P4.4 | Nivel 4 — director | `S/Niveles/Nivel4_RefineriaEnLlamas.cs` | P1.4, Ola 3 | 7.G-N4 |
| P4.5 | Nivel 5 LA ANTENA — plano | `S/Editor/Niveles/Plano_Nivel5.cs` | P1.4, P4.7 | 7.G-N5 |
| P4.6 | Nivel 5 — director | `S/Niveles/Nivel5_LaAntena.cs` | P1.4, Ola 3 | 7.G-N5 |
| P4.7 | Vestidor común: reemplazo de cubos por piezas del kit de arte existente, materiales por bioma, luz nocturna (reutiliza `NightLightingBuilder` y `BlockoutArtDresser` sin modificarlos), íconos de minimapa | `S/Editor/Niveles/VestidorDeNivel.cs` | P1.4 | COH-NIV-V: tras vestir, 0 materiales `M_Blockout_*` visibles en zonas jugables; ≥ 1 luz por cada 400 m² jugables; ninguna pieza vestida cambia el NavMesh más de 2 % |
| P4.8 | CB-31 Vapor, fugas y antorcha de gas; CB-32 Luces tácticas; CB-36 Lente sucia | `CB31_*.cs`, `CB32_*.cs`, `CB36_*.cs` | P2.10 | 7.C |
| P4.9 | Menú, progreso y briefing de campaña (INT): N3 se abre al ganar N2, N4 al ganar N3, N5 al ganar N4; `-nivelesdev` abre todo | compartidos | P4.1–P4.6 | El selector muestra 2 páginas; ganar un nivel con el piloto desbloquea el siguiente y guarda mejor tiempo |
| P4.10 | Comprobaciones de nivel | `S/Editor/ChecksCoherencia.Niveles.cs` | P4.1–P4.6 | COH-NIV-G: (1) camino de NavMesh del inicio a cada objetivo; (2) ningún enemigo aparece a < 25 m y en línea de visión del jugador; (3) 0 solapes y 0 colliders huérfanos según los auditores existentes; (4) cobertura cada ≤ 12 m en los corredores de avance; (5) derrota y victoria alcanzables por código (`ForzarSiguiente` recorre todas las fases) |
| P4.11 | Audio lote C (7.I): camas de ambiente por bioma, alarma, industria, voladura del puente | `SfxSinteticoDeCampo.cs` (sección C), `S/Presentation/AmbienteDeBioma.cs` | P2.3 | COH-AUD-C |

Cola de Unity: J1 → J2 por nivel (prever 4 iteraciones por plano) → J4 → J3 → J7 → J8 (n3, n4, n5). Aceptación de la ola: el piloto termina cada nivel nuevo dentro del tope de 7.G sin teletransportes forzados por atasco en más de 2 ocasiones por nivel.

### Ola 5 — Dominio (captura la bandera)

| ID | Paquete | Propios | Depende | Aceptación |
|---|---|---|---|---|
| P5.1 | Mapa CRUCE DE CAMINOS — plano y vestido | `S/Editor/Niveles/Plano_Dominio.cs` | P1.4, P4.7 | 7.H-mapa; COH-NIV-G |
| P5.2 | Banderas, captura y director de partida | `S/Dominio/Bandera.cs`, `DominioDirector.cs` | P1.5 | COH-DOM-07..10 |
| P5.3 | Tienda y entrega de unidades (soldados y vehículos) | `S/Dominio/TiendaDeUnidades.cs`, `Cuartel.cs` | P1.5 | COH-DOM-11..13 |
| P5.4 | Mando: órdenes rápidas a banderas, grupos, vista táctica | `S/Dominio/MandoDeDominio.cs` | P5.2 | COH-DOM-14..15 |
| P5.5 | Comandante enemigo | `S/Dominio/ComandanteIA.cs` | P5.2, P5.3 | COH-DOM-16..17 |
| P5.6 | HUD y minimapa de Dominio | `S/Dominio/DominioHud.cs` | P5.2 | COH-DOM-18 |
| P5.7 | CB-33 Marcadores de mando, CB-34 Bandera y estandarte, CB-35 Despliegue de refuerzos | `CB33_*.cs`, `CB34_*.cs`, `CB35_*.cs` | P1.2 | 7.C |
| P5.8 | Simulación IA contra IA, balance y piloto | `S/Editor/ChecksCoherencia.Dominio.cs`, `S/Dominio/PilotoDeDominio.cs` | P5.2–P5.5 | COH-DOM-19..20 |
| P5.9 | Menú (INT): tarjeta DOMINIO siempre disponible; ajustes de partida (duración, meta de puntos, dificultad) | compartidos + `S/Dominio/AjustesDePartida.cs` | P5.2 | Se entra desde el menú, se juega y se vuelve al menú con el resultado guardado |
| P5.10 | Audio lote D (7.I): captura, pérdida, compra, ingreso, aviso de victoria | `SfxSinteticoDeCampo.cs` (sección D) | P1.1 | COH-AUD-D |

Cola de Unity: J1 → J2 (SC_Dominio) → J4 (incluye la partida simulada) → J3 → J7 → J8 (`-bot dominio`, partida completa).

### Ola 6 — Pulido, rendimiento, sonido y video borrador

| ID | Paquete | Propios en esta ola | Aceptación |
|---|---|---|---|
| P6.1 | Rendimiento: medir con el piloto los 6 recorridos, ajustar presupuestos, calidades y cortes por distancia | `S/Efectos/PresupuestoDeEfectos.cs`, `D/RENDIMIENTO.md` | Tiempo medio de cuadro de N2 ≤ línea base + 15 %; ningún pico > 3x la mediana atribuible a un efecto nuevo; asignación administrada por cuadro de `SP.Efectos` = 0 en régimen |
| P6.2 | Balance de campaña y dificultad (solo constantes) | `S/Niveles/*`, `S/Dominio/*`, `S/Enemigos/*` | El piloto sin modo dios y con dificultad media termina N3–N5 con ≥ 1 soldado vivo en 2 de 3 corridas con semillas distintas; Dominio IA contra IA queda entre 40 % y 60 % de victorias por bando en 10 partidas |
| P6.3 | Mezcla de audio y música (7.I) | `S/Presentation/MezclaDeCampo.cs`, `SfxSinteticoDeCampo.cs` | Sin recorte: pico de la mezcla ≤ -1 dBFS en las 7 grabaciones; sonoridad integrada entre -18 y -14 LUFS |
| P6.4 | Grabador ampliado y tomas de lucimiento (7.J) (INT) | `Assets/ZzGrabador/*` (fuera del repo), `S/Niveles/TomasDeLucimiento.cs` | Cada modo `-bot` nuevo produce video con audio y registro sincronizado |
| P6.5 | Video borrador (7.J) | `D/video/` (guion y lista de cortes; los `.mp4` no se versionan) | Un `.mp4` único con todos los capítulos, audio continuo y carteles |
| P6.6 | Documentación | `README.md`, `D/CATALOGO_EFECTOS.md`, `D/ENEMIGOS.md`, `D/NIVELES.md`, `D/DOMINIO.md`, índice `Docs/INDICE_IA` regenerado con `Tools/Indice/indexar_ia.py` | Cada efecto, enemigo y nivel figura con su código, archivo y cómo verlo |

### Ola 7 — Auditoría Opus, correcciones y video final

Detalle en la sección 8. Secuencia: congelar rama → 6 auditores Opus en paralelo (solo lectura) → hallazgos priorizados → agentes Fable corrigen en paquetes disjuntos → portón 5.6 → Opus verifica correcciones → video final → Opus revisa el video → commit "Ola 7" y cierre.

---

## 7. Catálogos de diseño

### 7.A Nieve fuera: retematización de la cursada (P2.1, P2.2)

Se eliminan del juego: la placa de nieve, la nevada, el patrullero nevado y el propio concepto de "puesto". `SpCursadaShowcase` se reemplaza por `SpCursadaEnContexto` (misma mecánica de sonda `ISpProbe`), que aplica cada técnica sobre objetos reales de la escena según bioma. Los códigos, la cantidad y los interruptores se mantienen.

| Código | Antes | Después (nombre visible) | Dónde se aplica | Cambio técnico |
|---|---|---|---|---|
| CU-01 | Nieve compacta | BARRO BLANDO | Parches de barro del bosque (sitios de P2.4) | Misma técnica de desplazamiento por `_Mask`; variante de material con `_Color`/`_Color_1` pardos y brillo húmedo |
| CU-02 | Nieve sobre vehículos | POLVO Y CENIZA ACUMULADOS | Restos, vehículos estacionados y techos bajos: polvo en Ruta, ceniza en Ciudad, barro salpicado en Bosque | Variante de `S_positionSnow` con `_Color` gris pardo y `_Snow_angle` más cerrado; nunca sobre soldados |
| CU-03 | Parabrisas con limpiaparabrisas | PARABRISAS CON LLUVIA Y POLVO | Parabrisas de vehículos estacionados y del blindado | Mismo shader; gotas y barrido; tinte de polvo en vez de escarcha |
| CU-04 | Luces del patrullero | BALIZAS DE ALARMA | Torres y portones del cuartel; se encienden cuando la base entra en alerta | Mismo shader de bloom; rojo/ámbar giratorio |
| CU-05 | Outline al apuntar | CONTORNO AL APUNTAR | Interactuables, barriles y recogibles | Sin cambios |
| CU-06 | Huellas en la nieve | HUELLAS EN EL BARRO | Parches de barro: pisadas y orugas hunden la superficie | Misma máscara acumulada; el sello pasa a ser un quad/Shuriken si G0 falló; foco = soldados y vehículos cercanos |
| CU-07 | Pixelado | INTERFERENCIA DE SEÑAL | Caída del jugador, misión perdida y zona de un Oficial Inhibidor | Sin cambios de técnica |
| CU-08 | Dither | ATURDIMIENTO | Pulso al recibir daño o explosión cercana | Sin cambios de técnica |
| CU-09 | Nevada | CENIZA Y PAVESAS | Ciudad: ceniza gris con algunas brasas; Bosque: llovizna fina | Mismo sistema Shuriken; textura de copo reemplazada por ceniza/gota generada por código; `_Color` gris, `_coloemissive` brasa |
| CU-10 | Niebla de partículas | NIEBLA BAJA | Hondonadas del bosque y humo bajo en la ciudad | Sin cambios |
| CX-01/02 | Cúpula / Agua | CUPULA DE HUMO / CHARCOS | Granada de humo; charcos de P2.14 | Reutilización |

### 7.B Marcas del tanque en el piso (P2.5)

- **Qué se ve**: dos bandas paralelas con dibujo de eslabones que quedan en el suelo por donde pasó cada vehículo de orugas; más oscuras y anchas al girar sobre el lugar o frenar; color según la superficie (barro: surco oscuro y húmedo; tierra/arena: marca clara; asfalto/hormigón: marca tenue de polvo y goma); se desvanecen con el tiempo.
- **Cómo**: `CintaDeSuelo` (pool de mallas en tramos de 64 segmentos). Por vehículo, dos emisores en el eje trasero a ± media trocha (del `BoxCollider`). Cada 0,35 m recorridos (por distancia, no por tiempo): raycast hacia abajo (ignora triggers, vehículos y soldados), se agrega un quad de 0,55 m de ancho alineado a la normal y levantado 0,02 m, UV continua. Textura de eslabones generada por código (64x128). Shader `SP_CintaDeSuelo` (transparente, `Offset -1,-1`, con niebla). Vida: 90 s plena + 30 s de desvanecido; tope global 6000 segmentos (se recicla el más viejo).
- **Vehículos**: todo `Vehicle` de `Vehicle.Todos` con orugas (`EsTanque`, `EsTanqueEnemigo`, `TanqueJefe`, blindado aliado, MULA). Con ruedas → CB-02 (dos líneas finas y derrapes).
- **Influencia**: las huellas frescas (< 20 s) de vehículos enemigos se dibujan en el minimapa como rastro; cruzar un charco deja 10 m de huella mojada; CB-03 y CB-04 se disparan desde la misma cinta.
- **Aceptación**: COH-EFX-01a: conducir 30 m en línea recta genera ≥ 150 segmentos en 2 cintas separadas por la trocha ± 10 %. 01b: cada vértice queda a ≤ 5 cm del suelo (raycast) también en rampa de 20°. 01c: tras `Tick` de 125 s no queda ningún segmento. 01d: con 6 vehículos durante 5 min el total nunca supera 6000 y no hay asignaciones por cuadro. 01e: vehículo detenido no emite. Visual: captura cenital del piloto con las dos bandas visibles en N1 y N2.

### 7.C Los 36 efectos nuevos (CB-01..CB-36)

Todos: sin compute (D4), en pool (R5), con presupuesto (R6), coherentes con D2. Grupos del panel (D7): SUELO Y RASTRO (CB-01..09), VEHICULOS (CB-10..16), COMBATE (CB-17..21), FUEGO Y HUMO (CB-22..25), AMBIENTE (CB-26..31), TACTICO Y PANTALLA (CB-32..36). Presupuesto global de `SP.Efectos`: ≤ 6000 partículas vivas, ≤ 250 emisores activos, ≤ 2,0 ms de CPU por cuadro en la máquina de referencia; tres calidades (baja/media/alta) que escalan topes.
Aceptación común (COH-EFX-nn por efecto): (1) el disparador documentado produce el efecto en una escena de prueba sin gráficos (contadores del efecto > 0); (2) respeta tope y vuelve a 0 instancias activas al terminar su vida; (3) apagado por panel o `-campooff` no crea nada; (4) si declara influencia, su comprobación de influencia pasa; (5) captura del piloto donde se ve.

| # | Código | Efecto | Disparador | Técnica | Influencia en el juego | Ola |
|---|---|---|---|---|---|---|
| 1 | CB-01 | Huellas de oruga | Vehículo de orugas en movimiento | Cinta de malla (7.B) | Rastro en minimapa; huella mojada | 2 |
| 2 | CB-02 | Rodadas y derrapes | Vehículo de ruedas; frenada o giro brusco | Cinta fina doble | Igual que CB-01 | 2 |
| 3 | CB-03 | Barro y polvo de rodadura | Orugas/ruedas según superficie y velocidad | Shuriken por superficie (terrones, polvo, salpicadura) | El polvo alto delata al vehículo (visión de IA +20 % hacia él) | 2 |
| 4 | CB-04 | Vegetación aplastada | Paso de vehículo sobre pasto/maleza | Sellos de suelo + ráfaga de hojas | Ninguna | 2 |
| 5 | CB-05 | Pisadas de bota | Soldados sobre barro, polvo, sangre o tras un charco | Sellos alternados izquierda/derecha | Pisadas frescas enemigas visibles 15 s (rastreo) | 2 |
| 6 | CB-06 | Casquillos | Cada disparo de arma automática | Mallas en pool con balística simple y rebote; montón bajo ametralladoras | Ninguna (lectura de dónde se disparó) | 2 |
| 7 | CB-07 | Aceite y combustible | Vehículo bajo 50 % de vida gotea; charco al destruirse | Sellos oscuros con brillo | Inflamable: fuego o explosión lo enciende (zona de fuego) | 2 |
| 8 | CB-08 | Charcos reactivos | Sitios de P2.4 en Bosque y Ruta | Quad con shader de ondas (anillos por parámetros), salpicadura al cruzar, reflejo de fogonazos | Cruzar hace ruido (oído de IA) y deja huella mojada | 2 |
| 9 | CB-09 | Rastro de sangre | Unidad bajo 30 % de vida en movimiento | Gotas como sellos | Permite seguir a un enemigo que huye | 2 |
| 10 | CB-10 | Escape diésel | Acelerar, arrancar, ralentí | Shuriken en el escape; bocanada negra al acelerar | Ninguna | 2 |
| 11 | CB-11 | Onda de boca del cañón | Disparo de cañón de tanque | Anillo de polvo en el suelo, humo que queda en la boca, sacudida del casco | Aturde 1 s a infantería a < 4 m de la boca | 2 |
| 12 | CB-12 | Chispas de roce | Vehículo raspa muro, aplasta obstáculo o gira en asfalto | Shuriken de chispas con rebote | Ruido (oído de IA) | 2 |
| 13 | CB-13 | Daño progresivo de vehículo | Umbrales 75/50/25 % de vida | Placas colgando, arcos eléctricos, llamas en el motor, luces que parpadean | Bajo 25 % arde: daña a quien esté a < 2 m | 2 |
| 14 | CB-14 | Munición en cadena | Tras destruirse un vehículo | Estallidos secundarios aleatorios 6 s, trazadoras sueltas hacia arriba | Zona de peligro 6 s: la IA se aleja; daño leve | 2 |
| 15 | CB-15 | Carcasa al rojo | Restos de vehículo | Brillo de calor que se apaga en 60 s, brasas, columna fina de humo | Columna visible de lejos (referencia); humo tapa visión parcial | 2 |
| 16 | CB-16 | Lavado de rotor | Helicóptero a < 15 m del suelo | Anillo de polvo/hojas/ondas según superficie; empuja humo | Reduce 30 % la precisión de quien esté debajo | 2 |
| 17 | CB-17 | Estela de cohete | Lanzamiento de cohete | Cono de rebufo, estela en espiral, brillo del motor | El rebufo delata la posición del tirador (marca 3 s) | 3 |
| 18 | CB-18 | Rebotes trazadores | Impacto rasante en metal o piedra | Trazo desviado + chispa + zumbido | Suma supresión | 3 |
| 19 | CB-19 | Supresión | Balas que pasan o pegan a < 1,5 m de una unidad cubierta | Polvo y astillas en el borde del cubierto; polvo en bordes de pantalla si es el jugador | Medidor de supresión: -30 % de precisión y de cadencia mientras dure (ambos bandos) | 3 |
| 20 | CB-20 | Astillado y fuga de sacos | Impactos en madera, sacos de arena, hormigón, chapa | Astillas pasantes, chorro de arena persistente, esquirlas, agujero incandescente | Saco con 3 fugas pierde 1 nivel de cobertura | 3 |
| 21 | CB-21 | Metralla de granada | Explosión de granada de fragmentación | Trazos radiales, anillo de polvo, terrones que caen | Los trazos muestran el radio letal real | 3 |
| 22 | CB-22 | Humo táctico | Granada de humo o compra de apoyo | Volumen que crece, deriva con el viento y se disipa en 25 s | Bloquea visión (zona de humo) | 3 |
| 23 | CB-23 | Lanzallamas | Enemigo Fogonero; barriles de combustible | Chorro de llama con gravedad, parches de fuego en el suelo 8 s | Zona de fuego; enciende CB-07 | 3 |
| 24 | CB-24 | Mortero | Enemigo Mortero; apoyo de artillería | Silbido, anillo de aviso tenue, columna alta de tierra, escombros que caen | Aviso de 1,8 s antes del impacto (esquivable) | 3 |
| 25 | CB-25 | Bengala de iluminación | Alarma de base; compra de apoyo; guion de nivel | Luz que cae lenta con paracaídas, sombras largas, estela | Zona de luz: +40 % de detección para todos dentro | 3 |
| 26 | CB-26 | Reflectores volumétricos | `ReflectorVigia`, torres | Cono aditivo con motas de polvo; destello si apunta a cámara | Refuerza la lectura del haz de detección | 3 |
| 27 | CB-27 | Insectos y luciérnagas | Lámparas (polillas); bosque tranquilo (luciérnagas) | Shuriken pequeño | Las luciérnagas se apagan con disparos cercanos: indicio de combate | 3 |
| 28 | CB-28 | Viento con hojas, papeles y arena | Ráfagas por bioma; explosiones y rotor los empujan | Shuriken con fuerza de viento compartida | El viento desplaza humo táctico | 3 |
| 29 | CB-29 | Frente lejano | Siempre, en el horizonte | Resplandor de incendios, columnas de humo, ráfagas antiaéreas, destellos con trueno retardado | Ninguna (contexto de guerra) | 3 |
| 30 | CB-30 | Tormenta | Bosque y valle | Relámpagos que iluminan la escena, lluvia racheada, salpicaduras, goteo de aleros | El relámpago revela unidades 0,4 s; el trueno tapa ruido 2 s | 3 |
| 31 | CB-31 | Vapor, fugas y antorcha de gas | Nivel industrial; tubería impactada | Chorros de vapor, antorcha en la chimenea, cables con chispas, lámparas que parpadean | El vapor tapa visión; la fuga de gas es inflamable | 4 |
| 32 | CB-32 | Luces tácticas | Patrullas de noche, francotiradores, vehículos | Cono de linterna, línea de láser con brillo de polvo, faros | El cono muestra hacia dónde mira el enemigo; el láser avisa del francotirador | 4 |
| 33 | CB-33 | Marcadores de mando | Órdenes de mover/atacar/defender; captura | Anillos y flechas en el suelo, línea de ruta, anillo de progreso | Lectura de órdenes y de captura | 5 |
| 34 | CB-34 | Bandera y estandarte de zona | Banderas de Dominio | Tela ondeante por código, cambio de color al capturar, columna de luz y anillo del dueño | Estado de la bandera visible de lejos | 5 |
| 35 | CB-35 | Despliegue de refuerzos | Compra de unidades | Humo de señal de color, caja o vehículo en paracaídas, polvo al tocar suelo | Avisa a ambos bandos dónde llegan refuerzos | 5 |
| 36 | CB-36 | Lente sucia | Explosión cercana, conducir por barro, lluvia | Superposición en pantalla (gotas, barro, polvo) que se limpia sola | Reduce visibilidad del jugador 1–2 s | 4 |

**API fijada en la Ola 1** (para que otros paquetes dependan de firmas y no de implementación): `CintaDeSuelo.Registrar(Vehicle)`; `CB22_HumoTactico.Lanzar(Vector3, float radio, float segundos)`; `CB23_Lanzallamas.Emitir(Vector3 origen, Vector3 dir, float dt)`; `CB24_Mortero.Anunciar(Vector3 punto, float segundos)` e `Impactar(Vector3)`; `CB25_Bengala.Lanzar(Vector3)`; `CB33_Marcadores.Orden(tipo, Vector3)`; `CB34_Bandera.Crear(Transform, int id)` y `Estado(id, dueño, progreso)`; `CB35_Refuerzos.Entregar(Vector3, tipo)`; `InfluenciaDeCampo.Agregar(tipo, centro, radio, segundos)` y `Consultar(tipo, Vector3)`.

### 7.D Variantes e influencia de los 49 efectos existentes (P2.11–P2.13)

Mecanismo: decorador de afinación del puente (`ISpBridgeExtension.DecorateTuning(inner, mode, sceneName)` en `V/Integration/SP/Effects/ISpBridgeExtension.cs`, junto a `Effects/Tuning/SpLevelEffectTuning.cs` y `Effects/Profiles/LevelEffectProfile.cs`) registrado desde `VariantesInstallers.AddTo`. Cada evento calcula una **semilla de variante** (hash de posición cuantizada + tipo de evento) y elige preset y parámetros de forma determinista. Entradas de variación: superficie, calibre u origen, bioma, clima, viento compartido, fase de misión y distancia. Sin assets nuevos: se varía con parámetros ya expuestos y `MaterialPropertyBlock`; si un efecto no expone el parámetro, se anota en `D/VARIANTES.md` y se compensa con su complemento CB. La influencia se implementa en el juego (P2.10), no en las vistas VFX.

| Efectos existentes | Variantes nuevas | Influencia añadida |
|---|---|---|
| EX-03 Impactos, PS-02 Escombros, SH-TR-02 Vidrio | 5 presets por superficie x 3 tamaños por calibre (pistola, fusil, pesado/cañón); dirección según normal y ángulo de entrada; color del polvo por bioma | Polvo de escombro tapa la visión 2 s; pisar vidrio roto hace ruido |
| PS-04 Salpicadura, SH-OP-04 Sangre escurrida, SH-TR-04 Charco | 4 formas; cantidad según daño y arma; dirección del disparo; el charco crece con la pendiente; se diluye con lluvia y se cubre de ceniza en ciudad | Charcos y rastros generan pisadas (CB-05) |
| EX-04 Trazadoras | Color por bando; 1 de cada N según arma; grosor por calibre; estela más larga con lluvia o niebla | Marca la dirección de la amenaza al jugador |
| PS-01 Explosión, EC-01 Bombardeo, EX-05 Cráteres | 4 tipos por origen (granada, cohete, cañón, bomba) x superficie (tierra: columna parda; asfalto: destello y esquirlas; barro/agua: surtidor); cráter en 3 tamaños; con lluvia se llena de agua | Cráter grande = cobertura baja para infantería y frena 20 % a vehículos; la onda empuja el humo y apaga fuegos chicos |
| PS-03 Fuego y chispas, SH-TR-03 Llamas, EC-02 Incendiaria, EX-02 Propagación, SH-OP-03 Carbonización, SH-EL-02 Brasas, SH-EL-04 Calor | Color y altura por combustible (madera, combustible, vehículo); el viento inclina llama y humo; brasas y calor según la edad del fuego; carbonización en 3 etapas | Zona de fuego: daña, la IA lo rodea, ilumina (detección); se propaga a CB-07 y a vegetación seca; la lluvia reduce la propagación 50 % |
| EX-01 Humo de bengala, PP-02 Atmósfera | Color por uso (verde extracción, rojo objetivo, gris cobertura); densidad según viento y lluvia; atmósfera por bioma y más densa tras combate prolongado | El humo de cobertura bloquea visión; la atmósfera densa reduce 15 % el alcance de visión de ambos bandos |
| EX-06 Clima | 3 intensidades que cambian con la fase (llovizna, lluvia, tormenta); dirección del viento compartido; ceniza más densa cerca de incendios | Lluvia: -20 % oído de la IA, apaga fuego, llena charcos y cráteres. Ceniza: -10 % visión a más de 40 m |
| PP-01 Shock, PP-03 Viñeta, CU-07, CU-08 | Intensidad por distancia y calibre; viñeta más fuerte del lado del impacto; 3 perfiles (explosión, bala, fuego) | Shock fuerte = 1 s de aturdimiento (mira inestable) |
| SH-OP-01 Degradación, EC-03 Destrucción por etapas | Patrón según arma (bala: picado; explosión: grietas radiales; fuego: hollín); 3–4 etapas visibles; restos por material | Cada etapa reduce la cobertura; en la última las balas atraviesan |
| EC-04 Muerte, SH-EL-03 Disolución | Por causa (bala, explosión, fuego, atropello): dirección de caída, tiempo y color de disolución (ceniza si fue fuego) | Un cuerpo a la vista pone en alerta a la patrulla que lo ve |
| SH-OP-02 Terreno, SH-TR-01 Vegetación | Terreno más oscuro y brillante con lluvia; ráfagas del viento compartido; la vegetación se inclina con explosiones, rotor y vehículos | Vegetación alta: -30 % de detección para quien esté agachado y quieto |
| SH-EL-01 Outline, CU-05 | Color por tipo (enemigo rojo, especial naranja, vehículo ámbar, recogible cian); grosor por distancia; parpadeo si está suprimido o herido | Lectura táctica del estado del blanco |
| LG-01..LG-10 Logros | 3 intensidades según racha y dificultad; color por tipo de baja; origen en el lugar del hecho | Racha y multibaja dan moral: +10 % de recarga 5 s a la escuadra cercana; en Dominio suman créditos |
| CU-01..CU-10 | Según 7.A, con 2–3 variantes por bioma | Barro frena, niebla oculta, balizas = base en alerta |

Aceptación: COH-VAR-A/B/C (tabla de la Ola 2) + `D/VARIANTES.md` con una fila por cada uno de los 49 efectos (variantes, parámetros tocados, influencia, comprobación).

### 7.E Seis enemigos nuevos (P3.1–P3.6)

Patrón común (como `PerroEnemigo`): `Soldier` anfitrión creado por el director; `X.Aplicar(soldier)` anula el cerebro, oculta el cuerpo humano, ajusta el collider, arma el modelo con `MallaProcedural`/primitivas y materiales compartidos, y corre su máquina de estados con `Tick(dt)`. Estética común: acero oscuro y verde oliva con **un acento emisivo propio** por enemigo y silueta inconfundible a 40 m. Todos anuncian su ataque (sonido + luz) al menos 0,8 s antes.

| Enemigo | Geometría nueva | Animación nueva (procedural) | IA y contrajuego | Datos |
|---|---|---|---|---|
| **DRON "AVISPA"** (kamikaze volador) | Cápsula central, 4 brazos, 4 discos de rotor, ojo rojo, carga explosiva colgante | Rotores girando, alabeo hacia donde avanza, flotación, bamboleo al recibir impacto, caída en espiral humeante | Patrulla a 6 m de altura; al detectar acelera los pitidos y se lanza en picada; explota a 4 m. Vuela sin NavMesh (dirección + raycasts). Contrajuego: derribarlo en el aire; explota donde cae | Vida 40; acento rojo; tope 6 |
| **FOGONERO** (lanzallamas) | Cuerpo bípedo armado por código: traje ignífugo abultado, máscara con dos lentes redondos, dos tanques a la espalda, manguera y lanza con llama piloto | Marcha pesada con balanceo de tanques, barrido de la lanza, retroceso al disparar, muerte: tanques que estallan | Avanza a 8 m y barre con CB-23 dejando fuego en el suelo. Punto débil: los tanques (por la espalda o con explosivos) → explosión que daña a sus aliados | Vida 260; acento naranja; tope 2 |
| **MORTERO "YUNQUE"** (emplazamiento) | Tubo con bípode y placa base, operador agachado armado por código, caja de munición | Operador que carga la granada, retroceso del tubo, anillo de humo, operador que huye | Fijo; fuego indirecto a la última posición conocida de la escuadra (15–70 m) con CB-24 (aviso de 1,8 s). Si la escuadra llega a 12 m el operador huye. Contrajuego: flanquear o francotirador | Vida 90 (operador); acento ámbar; tope 2 |
| **MULA** (robot terrestre de orugas) | Chasis bajo con dos orugas, torreta con ametralladora, mástil de sensores con luz, antena | Orugas que desplazan su textura, torreta que gira con inercia, antena que oscila, sacudida al disparar; deja CB-01 pequeñas | Lento, blindado de frente (-70 % de daño), panel trasero débil; fuego de supresión (CB-19). Contrajuego: flanquearlo o explosivos | Vida 420; acento cian frío; tope 2 |
| **ZAPADOR** (minas y cargas) | Traje antiexplosivos: cuello alto, casco con visor, mochila de cargas, pala | Trote encorvado, agacharse a plantar, lanzar la carga por lo bajo, muerte rodando | Planta minas con luz parpadeante en la ruta de la escuadra y lanza cargas a coberturas y vehículos (amenaza real para el tanque). Las minas se desactivan a tiros o con explosivos | Vida 150; acento amarillo; tope 3; minas activas ≤ 8 |
| **OFICIAL INHIBIDOR** (mando y guerra electrónica) | Gorra y capote, mochila de radio con antena larga y plato, pistola | Hablar por el microteléfono, señalar, cubrirse, caída con la antena doblándose | Se queda atrás; cada 20 s llama una tanda de refuerzos (bengala CB-25) y mejora la puntería de los enemigos a 15 m; a 25 m interfiere la vista táctica y el minimapa (CU-07). Blanco prioritario | Vida 120; acento violeta; tope 1 |

Aceptación por enemigo (COH-ENE-01..06): (1) `Aplicar` crea un modelo con ≥ 8 piezas, 0 renderers humanos visibles y un collider acorde al tamaño; (2) simulación sin gráficos de 60 s contra un aliado inmóvil: recorre sus fases en orden, aplica daño al menos una vez y anuncia cada ataque ≥ 0,8 s antes; (3) muere con cualquier arma del jugador, deja de simular y libera sus recursos; (4) su contrajuego funciona (cada uno tiene una comprobación específica: dron derribado no daña a más de 4 m; tanque del Fogonero impactado por detrás lo mata; Mortero no dispara a menos de 15 m; MULA recibe ≥ 3x de daño por detrás; mina desactivada a tiros; Oficial muerto corta refuerzos e interferencia); (5) respeta su tope simultáneo; (6) 20 s de video en el "desfile de enemigos".
Dónde aparecen: niveles existentes según 7.F-2, niveles nuevos según 7.G y como unidades del comandante enemigo en Dominio (7.H).

### 7.F Niveles existentes: más limpios y con más sentido (P3.9–P3.11)

**F-1 Limpieza (P3.9).** Primero medir, después corregir por datos:
1. Correr en Linux los auditores que ya existen (`DetectorDeSolapes`, `DetectorCarasSolapadas`, `AuditoriaDeColliders`, `ValidadorJugabilidad`, `LimpiezaDeNivel`) sobre SC_Gameplay, SC_Operacion y sectores, y SC_Tutorial; guardar el informe en `D/LIMPIEZA_NIVELES.md`.
2. Corregir con `AjustesDeNivelCoherencia` (parche de runtime, mismo patrón que `AjustesDeNivelOpus`): apagar props flotantes, solapados o sobre rutas de vehículo; quitar decals duplicados; retirar restos del puesto nevado; unificar materiales que rompen la paleta.
3. Solo si el parche no alcanza (por ejemplo, NavMesh horneado): pasada de Editor `LimpiezaCoherencia` que abre la escena, corrige y guarda; la ejecuta INT.

Aceptación: COH-LIM-01: 0 solapes nuevos y ≥ 80 % menos de los detectados en la línea base. COH-LIM-02: 0 props sobre las rutas de vehículo (barrido con caja del tamaño del tanque, como en `AjustesDeNivelOpus`). COH-LIM-03: 0 objetos flotando a más de 0,15 m sin apoyo. COH-LIM-04: 0 materiales fuera de paleta (D2) en zonas jugables. COH-LIM-05: el piloto completa N1 y N2 sin atascos nuevos.

**F-2 Composición de enemigos y ritmo (P3.10).** Tabla `ComposicionDeEnemigos` (qué especial entra cada cuántos refuerzos, por zona y dificultad) consultada desde los puntos donde hoy se decide Pesado/Escudero/Perro (`OperacionDirector.Resistir.cs:130`, `.Mansion.cs:158`, `.Extraer.cs:56`, `.Centro.cs:174`) y desde las oleadas de `MisionDirector`:

| Lugar | Enemigos nuevos | Sentido |
|---|---|---|
| N2 bosque y puestos | Drones sobre los puestos; Zapador con minas en el acceso | Vigilancia del perímetro |
| N2 patio del cuartel | Mortero en el patio, balizas CU-04 al dar la alarma | Defensa de la base |
| N2 centro de datos | MULA custodiando el pasillo | Guardia automatizada |
| N2 ruta del tanque | Minas de Zapador (se limpian con el tanque), drones | Emboscada a un blindado |
| N2 ciudad y mansión | Oficial en las oleadas; Fogonero en la galería de la mansión | Contraataque organizado |
| N1 plaza y escape | Dron en la resistencia; Mortero lejano durante el escape | Presión creciente |

**F-3 Sentido (P3.11).** Lenguaje de luz único (rojo/ámbar/cian); luz o baliza ámbar junto a cada objetivo; carteles de zona coherentes con `AnuncioDeZonas`; un briefing de ≤ 3 líneas por nivel que hila la campaña: Entrenamiento → N1 rescate en la aldea → N2 asalto al cuartel y robo de datos → N3 tomar el puente antes de que lo vuelen → N4 sabotear la refinería que abastece a los blindados → N5 tomar la antena y resistir → Dominio (batalla abierta por el cruce).

### 7.G Tres niveles nuevos (Ola 4)

Comunes: escena horneada por `NivelesNuevosBuilder` sobre `KitDePlano`; escuadra de 3 + blindado según nivel; director sobre `DirectorDeNivelBase`; registra `GuiaDeNivel`; briefing; guarda progreso; fases recorribles con `ForzarSiguiente`. Marcadores obligatorios en todos: `M_Inicio`, `M_Extraccion`, `M_Obj_<n>`, `M_Aparicion_<zona>_<n>`, `M_Ruta_Vehiculo_<n>`.

**N3 — PUENTE CORTADO** (bioma Bosque con lluvia; 90 x 220 m; protagonista: el blindado y el barro).
- Historia: con los datos del cuartel, la columna debe cruzar el valle embarrado y tomar el puente antes de que lo vuelen.
- Fases: (1) AVANZAR por el camino embarrado con el blindado (charcos, huellas, minas de Zapador, drones). (2) ROMPER la barricada (muro débil que cede al blindado; paso lateral para infantería). (3) TOMAR EL PUENTE: 3 cargas en los pilares que hay que desactivar en 150 s mientras un Mortero bate la entrada; duelo con un tanque enemigo del otro lado. (4) ASEGURAR: resistir un contraataque de 2 oleadas con Oficial hasta que llegue la columna.
- Derrota: se acaba el tiempo de las cargas (el puente vuela), pierde el blindado o cae la escuadra.
- Marcadores extra: `M_Barricada`, `M_Carga_1..3`, `M_Tanque_Enemigo`, `M_Mortero_1..2`.
- Luce: CB-01, 03, 05, 08, 11, 14, 24, 30; CU-01 y CU-06 (barro). Tope del piloto: 9 min.

**N4 — REFINERIA EN LLAMAS** (bioma Industrial, perfil VFX City; 140 x 140 m; protagonistas: fuego, vapor y alarma).
- Historia: sabotear el depósito de combustible que abastece a los blindados enemigos.
- Fases: (1) INFILTRAR en silencio por el perímetro (reflectores CB-26, patrullas con linterna CB-32; si te ven, alarma y balizas CU-04). (2) SABOTEAR: colocar cargas en 3 tanques de combustible custodiados por MULA y Fogonero. (3) DETONAR Y HUIR: 120 s hasta la extracción mientras el fuego se propaga por CB-07 y fugas CB-31, con explosiones en cadena que cierran caminos. (4) EXTRAER en el punto de salida.
- Derrota: cae la escuadra o se acaba el tiempo de huida.
- Marcadores extra: `M_Tanque_1..3`, `M_Reflector_1..4`, `M_Fuga_1..6`, `M_Cierre_1..3`.
- Luce: CB-07, 13, 15, 22, 23, 25, 26, 31, 32, 36; EX-02, SH-EL-04. Tope del piloto: 10 min.

**N5 — LA ANTENA** (bioma Bosque/valle con tormenta; 110 x 200 m con colina de 3 terrazas; protagonistas: altura, francotiradores y asedio).
- Historia: tomar la antena de la colina y sostenerla mientras se transmiten los datos.
- Fases: (1) CRUZAR EL VALLE bajo francotiradores con láser (CB-32) y dos nidos con rampa trasera. (2) SILENCIAR dos posiciones de Mortero. (3) SUBIR Y TOMAR la antena (cima con dos torretas fijas utilizables). (4) RESISTIR 180 s de transmisión contra 3 frentes: enjambre de drones, Oficial que interfiere (si vive, la transmisión avanza a mitad de velocidad), MULA por la rampa norte. (5) Final: bengalas de victoria.
- Derrota: cae la escuadra o los enemigos ocupan la cima 20 s seguidos.
- Marcadores extra: `M_Nido_1..2`, `M_Mortero_1..2`, `M_Antena`, `M_Torreta_1..2`, `M_Frente_N/E/O`.
- Luce: CB-17, 18, 19, 21, 24, 25, 27, 29, 30; EX-06 en tormenta. Tope del piloto: 11 min.

Aceptación por nivel: COH-NIV-G (tabla de la Ola 4) + el piloto lo gana dentro del tope + derrota verificable por código + aparecen ≥ 3 tipos de enemigo nuevo + captura de cada fase.

### 7.H Dominio — captura la bandera (Ola 5)

**Mapa CRUCE DE CAMINOS** (bioma Ruta; 160 x 160 m; simétrico por rotación de 180°). Cuartel aliado al sur y enemigo al norte. Cinco banderas: A (a 30 m del cuartel aliado), E (a 30 m del enemigo), B (oeste, loma con rampa y campo de barro), D (este, ruinas), C (centro, el cruce; vale doble). Dos caminos anchos para vehículos y coberturas espejadas. Marcadores: `M_Cuartel_Aliado`, `M_Cuartel_Enemigo`, `M_Bandera_A..E`, `M_Entrega_<bando>_<n>`. Aceptación del mapa: simetría (cada pieza tiene su espejo a ≤ 0,5 m), camino de NavMesh entre todas las banderas y corredor del ancho del blindado entre cada cuartel y C.

**Captura.** Radio 7 m. Presencia: soldado = 1, vehículo = 2. Ventaja = presencia propia − presencia enemiga. Si la ventaja es > 0 el progreso avanza a 12,5 %/s x min(3, ventaja); con ambos presentes y ventaja 0 queda **disputada** (congelada). Una bandera enemiga primero se neutraliza (100 → 0) y después se toma (0 → 100). Sin nadie adentro, el progreso parcial vuelve 5 %/s hacia el estado del dueño.

**Puntaje** (lo que pide el usuario: puntos por permanecer mientras se toma, y más banderas = más puntos). Cada segundo, por bando:

`puntos/s = M(n) x Σ sobre banderas propias [ v x (1 + p) ] + 2 x c`

- `v` = valor de la bandera (1; la central C vale 2).
- `p` = 1 si hay al menos una unidad propia dentro del radio (**permanecer** duplica lo que da esa bandera); si no, 0.
- `c` = banderas que el bando está **tomando** en ese momento con presencia (puntos por permanecer mientras se toma).
- `M(n) = 1 + 0,25 x (n − 1)` con `n` = banderas propias (**más banderas, más puntos**: 2 → x1,25; 3 → x1,5; 4 → x1,75; 5 → x2).

Fin de partida: llegar a la meta (2500 por defecto), o tener más puntos al terminar el tiempo (12 min por defecto; empate → muerte súbita: gana la próxima captura), o dominio total (las 5 banderas durante 30 s). Partida corta para el video: meta 1200 / 6 min.

**Economía.** Créditos iniciales 200. Ingreso cada 5 s: 10 + 8 por bandera (+4 extra por C). Bajas: +5 infantería, +15 enemigo especial, +40 vehículo. Capturar +50, neutralizar +20. La dificultad cambia el ingreso del comandante enemigo ± 20 %; no hace trampa de otra forma.

**Tienda y reclutamiento** (tecla de tienda; no pausa la partida). Tope por bando: 14 soldados y 3 vehículos.

| Unidad | Costo | Entrega |
|---|---|---|
| Fusilero | 40 | A pie desde el cuartel, 4 s |
| Asalto | 60 | Ídem |
| Médico | 80 | Ídem |
| Francotirador | 100 | Ídem |
| Torreta fija (máx. 2) | 150 | Se instala en una bandera propia (`TorretaFija.Instalar`) |
| Vehículo ligero artillado | 220 | Mismo prefab del blindado con parámetros (más rápido, menos vida, sin cañón); llega con 2 tripulantes |
| Blindado | 400 | En paracaídas (CB-35) cerca del cuartel; llega con 2 tripulantes |
| Apoyos: bengala 40, humo 60, mortero 120 | — | Sobre un punto del mapa (CB-25, CB-22, CB-24) |
| Solo comandante enemigo: Dron 70, Zapador 110, Mortero 160, Fogonero 180, Oficial 200 (máx. 1), MULA 260 | — | Desde su cuartel |

Si el jugador se queda sin unidades vivas recibe un Fusilero gratis a los 8 s (la partida nunca queda trabada).

**Mando (liderar).** Se reutiliza lo que existe: posesión de cualquier soldado, órdenes de escuadra, vista táctica RTS con selección y `OrderService` (mover, formación, atacar, montar). Se agrega: "TODOS CONMIGO", "TODOS A LA BANDERA A–E" (teclas o clic en el ícono de la bandera en el HUD), "DEFENDER AQUI", grupos 1–4, y "comprar y enviar a" una bandera. Los reclutas nuevos entran al grupo 4 (reserva) y siguen al jugador hasta recibir orden.

**Comandante enemigo.** Misma economía y catálogo (más los 6 enemigos nuevos). Cada 3 s evalúa banderas (dueño, distancia, amenaza), arma escuadras de 3–4, defiende lo disputado, ataca la bandera adyacente más débil y compra según un orden de construcción que depende de la dificultad.

**HUD.** Barra superior con las 5 banderas (dueño y progreso), puntajes, reloj, créditos e ingreso; tienda; banderas en el minimapa.

Comprobaciones:
- Lógica pura (P1.5): COH-DOM-01 una bandera sola da 1/s y 2/s con presencia. 02 multiplicador por 2..5 banderas y valor doble de C. 03 captura: tiempos solo/con ventaja 3, disputa congelada, neutralizar antes de tomar, retroceso sin presencia. 04 ingresos y premios. 05 compra rechazada sin créditos o sobre el tope. 06 las tres formas de terminar y la muerte súbita.
- Partida (P5.2): 07 flujo neutral → propia → neutral → enemiga con soldados reales. 08 disputa. 09 el puntaje real coincide con `Marcador` en un escenario guionado de 60 s. 10 pantalla de resultado y mejor puntaje guardado.
- Tienda (P5.3): 11 cada ítem comprable crea la unidad del bando y clase correctos, seleccionable y ordenable. 12 los vehículos llegan tripulados y se pueden conducir y poseer. 13 topes y Fusilero de rescate.
- Mando (P5.4): 14 "todos a B" hace llegar a todas las unidades libres al radio de B. 15 los grupos sobreviven a bajas y compras.
- IA (P5.5): 16 gasta ≥ 80 % de su ingreso al minuto 3 y nunca supera topes. 17 ninguna unidad suya queda sin orden más de 10 s.
- HUD (P5.6): 18 todo el HUD entra en 960x540 y refleja el estado en ≤ 0,5 s.
- Conjunto (P5.8): 19 diez partidas IA contra IA aceleradas terminan con ganador en ≤ 15 min simulados, sin excepciones. 20 `-bot dominio` juega una partida completa: toma ≥ 2 banderas, compra ≥ 4 unidades (≥ 1 vehículo) y da ≥ 6 órdenes.

### 7.I Sonido

- **Valores nuevos de `SfxKind`** (se agregan al final, en este orden, en P1.1). Lote A: `OrugaBarro`, `OrugaAsfalto`, `Chapoteo`, `CasquilloSuelo`, `EscapeDiesel`, `CanonCola`, `CrujidoDeCarcasa`, `MunicionEstalla`, `RotorCercano`, `ChispasDeRoce`. Lote B: `DronZumbido`, `DronPitido`, `LanzallamasChorro`, `MorteroSalida`, `MorteroSilbido`, `MulaMotor`, `MinaArmada`, `MinaPitido`, `RadioOficial`, `ReboteDeBala`, `Trueno`, `SirenaDeBase`, `BengalaSilbido`. Lote C: `AmbienteBosqueLluvia`, `AmbienteIndustria`, `AmbienteValleViento`, `VaporFuga`, `VoladuraPuente`, `AlarmaIndustrial`. Lote D: `BanderaCapturada`, `BanderaPerdida`, `CompraHecha`, `CompraRechazada`, `IngresoDeCreditos`, `RefuerzoLlegando`, `VictoriaDominio`.
- Cada uno tiene generador sintético determinista en `S/Presentation/SfxSinteticoDeCampo.cs` (ruido filtrado, barridos, envolventes). Si ya hay una grabación CC0 adecuada en el banco de `Assets/E_VFX/Final/Audio` (ver su `LICENCIAS.md`) o en `Resources/Audio/Sfx`, INT la enlaza copiándola a `Resources/Audio/Sfx/<Kind>/` (R9).
- **Mezcla (P6.3)**: el pool es de 24 voces; prioridades para que los ambientes no dejen sin voz al combate (≤ 4 voces de ambiente, ≤ 6 de efectos CB); atenuación breve de ambiente y música en explosiones; camas de ambiente por bioma (`AmbienteDeBioma`); música con los estados que ya tiene `MusicDirector` en los niveles nuevos y en Dominio.
- Aceptación COH-AUD-A..D: cada valor nuevo devuelve un clip válido (duración > 0,1 s, pico ≤ 0,95, sin componente continua); ningún efecto o enemigo nuevo queda mudo; límites de mezcla de P6.3.

### 7.J Video con sonido y visuales mejoradas

- **Grabador** (fuera del repo, lo mantiene INT; respaldo en `/opt/sp/Assets/ZzGrabador`): modos `-bot n3|n4|n5|dominio|desfile|tomas`, argumentos `-fps` y `-res`. Como la captura es fuera de línea (`Time.captureFramerate`), subir calidad solo cuesta tiempo de grabación. Regla de decisión en P6.4: medir 60 s de N2; si grabar todo cabe en 10 h, el final va a 1280x720 y 24 fps; si no, 960x540 a 24 fps; último recurso, 12 fps. Audio 48 kHz estéreo con `AudioRenderer` (como hoy).
- **Tomas de lucimiento** (`TomasDeLucimiento`, solo con `-bot tomas`): cámara en órbita o travelling sobre (a) el blindado dejando huellas en el barro, (b) el desfile de los 6 enemigos, (c) galería de efectos por grupo, (d) captura de una bandera y llegada de refuerzos.
- **Carteles** de capítulo dibujados dentro del juego (TMP), para no depender de filtros de texto de ffmpeg.
- **Guion** (8–12 min): título → antes y después del puesto nevado (capturas de `D/antes/` contra el mismo lugar hoy) → huellas del tanque → galería de los 36 efectos → desfile de enemigos → N1 y N2 limpios → N3 → N4 → N5 → partida de Dominio (capturas, tienda, órdenes, marcador) → cierre.
- **Montaje**: `Tools/Linux/montar_video.sh` lee `D/video/cortes.tsv` (archivo, inicio, fin, capítulo), corta usando las marcas del registro sincronizado, concatena y normaliza la sonoridad. Las grabaciones completas de cada nivel se conservan aparte. Los `.mp4` no se versionan.
- **Aceptación**: el archivo se reproduce; dura 8–12 min; todos los capítulos de `cortes.tsv` están; sin silencios de más de 3 s (`silencedetect`); resolución y fps según la regla; revisión de Opus (A6) sin bloqueantes.

---

## 8. Auditoría con Opus

**Por ola (rápida).** Un agente Opus revisa el diff de la ola, los resultados de las comprobaciones y 20 capturas del piloto. Entrega `D/auditoria/ola_N.md` con hallazgos por severidad (bloqueante, mayor, menor). Los bloqueantes se corrigen antes del commit de la ola.

**Total (Ola 7).** Seis auditores Opus en paralelo, solo lectura; si necesitan una corrida o captura extra se la piden a INT (regla de un solo Unity).

| Auditor | Alcance | Entrega |
|---|---|---|
| A1 Trazabilidad | Cada frase U1–U13 del pedido contra evidencia (archivo, comprobación, captura o minuto del video). Veredicto CUMPLE / PARCIAL / NO | `D/auditoria/A1_pedido.md` |
| A2 Código y arquitectura | Reglas R1–R14, propiedad de archivos, búsquedas globales, estáticos, asignaciones por cuadro, contrato VFX aditivo, pruebas que congelan conteos, que no quede ningún archivo vacío de la Ola 1, excepciones en registros | `A2_codigo.md` |
| A3 Efectos y coherencia | Los 36 CB y los 49 existentes uno por uno: se ve, es coherente con D2, tiene variantes, su influencia está comprobada; nieve ausente (búsqueda de texto y cuadros) | `A3_efectos.md` |
| A4 Enemigos | Los 6: novedad real de geometría, animación y estética; legibilidad; contrajuego; aviso previo; rendimiento | `A4_enemigos.md` |
| A5 Niveles y Dominio | N1 y N2 más limpios y con sentido; N3–N5 claros, con ritmo y terminables; Dominio contra el texto literal de U12 (comprar, liderar, puntos por permanecer mientras se toma, más banderas más puntos, reclutar soldados o vehículos); balance | `A5_niveles_dominio.md` |
| A6 Rendimiento, estabilidad, audio y video | Tiempos de cuadro, memoria, registros del player, niveles de audio; revisión del video (1 cuadro cada 5 s + pista de audio) | `A6_rendimiento_video.md` |

Consolidado en `D/auditoria/HALLAZGOS.md` (id, severidad, evidencia, archivo, corrección propuesta, paquete dueño).
Ciclo de corrección: agentes Fable toman hallazgos en paquetes disjuntos por carpeta → portón 5.6 → Opus verifica cada hallazgo (CERRADO / REABIERTO).
Criterio de salida: 0 bloqueantes, 0 mayores abiertos (o aceptados explícitamente por el usuario) y U1–U13 en CUMPLE. Recién entonces se graba el video final, A6 lo revisa y se hace el commit de la Ola 7.

---

## 9. Riesgos y mitigaciones

| # | Riesgo | Mitigación |
|---|---|---|
| 1 | VFX Fase 2 nunca se importó ni construyó en Linux: el primer build puede tardar horas o fallar | Es lo primero de la Ola 0 (P0.2, P0.5, portón G2); reducir variantes de shader; `/opt/sp` y `/opt/spbuild` quedan como respaldo |
| 2 | VFX Graph no renderiza en llvmpipe | Portón G0; respaldo P2.16; los 36 efectos nuevos no usan compute (D4) |
| 3 | La compilación sombra no resulta fiable | Portón G1; reemplazo: compilación real por lotes en la cola |
| 4 | La `Library` copiada desde `/opt/sp` no sirve en otra ruta | Reimportar de cero (solo cuesta tiempo) |
| 5 | Pruebas VFX con rutas `D:\Temp\vfx` fallan en Linux | Línea base de fallas conocidas; `-vfxOut`/`-vfxReports`; el criterio es "ninguna falla nueva" |
| 6 | Unity es cuello de botella (un solo Editor) | Esqueletos primero; validación sin Unity; trabajos por lotes; el player corre fuera del candado |
| 7 | Disco (29 GB) y memoria (15 GiB) | Worktrees dispersos sin LFS; borrar builds viejos; nunca build y grabación a la vez; vigilar `df` y `free` al inicio de cada ola |
| 8 | Las pruebas que congelan 39 efectos y 10 interruptores se rompen | D3 y D7: un único cambio controlado en P1.1; J5 al cierre de cada ola que toque `Assets/E_VFX` |
| 9 | Los enganches de influencia alteran la IA de N1 y N2 | Bandera `Influencia.Activa`; COH-INF-04 exige igualdad con la línea base cuando está apagada; suite completa por ola |
| 10 | Regresiones por regenerar escenas binarias | D10: no se regeneran SC_Gameplay ni SC_Operacion; solo INT guarda escenas |
| 11 | El usuario quería borrar del todo los efectos de nieve, no retematizarlos | D1 es reversible con `CursadaOutpostSettings.Disabled`; el video muestra el antes y el después |
| 12 | Las comprobaciones existentes del menú asumen 4 tarjetas | P1.1 conserva el comportamiento de las tarjetas 1–3 y actualiza en el mismo commit las que miren la cuarta |
| 13 | El piloto no logra terminar los niveles nuevos | `IGuiaDeNivel`, `ForzarSiguiente`, topes de tiempo y marcadores de ruta; el nivel se ajusta al piloto antes de grabar |
| 14 | El kit de planos depende por reflexión de métodos privados de `HeadlessTestRunner` (`SpawnSoldier`, `BuildDemoScene`) | COH-NIV-00 lo detecta en la Ola 1; si cambia, se copia la lógica al kit |
| 15 | Rendimiento con 36 efectos más en CPU | Presupuesto global (7.C), calidades, P6.1; la grabación es fuera de línea, así que afecta al tiempo de grabación y no a la fluidez del video |
| 16 | Alcance grande | Cada ola es entregable por sí sola. Orden de recorte si faltara tiempo: se mantiene siempre Ola 0–2 y la auditoría; después enemigos, limpieza, niveles, Dominio en ese orden; nunca se recorta la auditoría |

Preguntas abiertas (no bloquean; hay un valor por defecto): (1) ¿retematizar (D1) o borrar los efectos de nieve? Por defecto: retematizar. (2) ¿Nombre del modo? Por defecto: DOMINIO. (3) ¿Duración por defecto de la partida? 12 min / 2500 puntos. (4) ¿Versionar el grabador dentro del repo? Por defecto: no, como hoy.

---

## 10. Comandos de referencia

```
# Cola de Unity (solo INT). Proyecto: /home/user/StrategicPoint
U=/opt/unity/Editor/Unity ; P=/home/user/StrategicPoint
J1  $U -batchmode -nographics -quit -projectPath $P -logFile Logs/cola/j1.log
J2  $U -batchmode -nographics -quit -projectPath $P -executeMethod SP.EditorTools.NivelesNuevosBuilder.GenerarDesdeCli -nivel 3 -logFile Logs/cola/j2_n3.log
J3  $U -batchmode -nographics -projectPath $P -executeMethod SP.EditorTools.HeadlessTestRunner.RunAll -logFile Logs/cola/j3.log     # Temp/suite_result.txt
J4  $U -batchmode -nographics -projectPath $P -executeMethod SP.EditorTools.ChecksCoherencia.CorrerTodos -logFile Logs/cola/j4.log  # Temp/coherencia_result.txt
J5  xvfb-run -a $U -batchmode -projectPath $P -runTests -testPlatform EditMode -assemblyNames DaVinci.VFXFinal.Tests.EditMode -testResults Logs/cola/j5.xml -logFile Logs/cola/j5.log
J7  xvfb-run -a $U -batchmode -quit -projectPath $P -executeMethod SP.EditorTools.CliBuilder.BuildLinux64 -salida /opt/spbuild2/StrategicPoint.x86_64 -logFile Logs/cola/j7.log
J8  Tools/Linux/piloto.sh n2 600        # player bajo Xvfb: -bot n2 -tope 600 (+ -video para grabar)

# Agentes (sin Unity)
GIT_LFS_SKIP_SMUDGE=1 git worktree add --no-checkout /home/user/wt/<paquete> -b coh/<paquete>
git -C /home/user/wt/<paquete> sparse-checkout set Assets/_Project/Scripts Assets/E_VFX Docs Tools ProjectSettings Packages
git -C /home/user/wt/<paquete> checkout
Tools/Linux/compilar_sombra.sh --worktree /home/user/wt/<paquete>
python3 Tools/Ci/verificar_estatico.py
```

Roslyn de Unity para la compilación sombra: `/opt/unity/Editor/Data/DotNetSdk/dotnet /opt/unity/Editor/Data/DotNetSdk/sdk/8.0.318/Roslyn/bincore/csc.dll @<rsp adaptado>`; el `.rsp` base sale de `Library/Bee/artifacts/*.dag/Assembly-CSharp.rsp` tras el primer J1.
