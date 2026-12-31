# sub42 — Pausa de verdad en todos los modos y CONFIGURACIONES (fase 3, secciones 4, 6 y opción de la 7)

Rama `claude/sub42-pausa`. Horas en Buenos Aires (UTC−3).

## Qué había

- `Presentation/PauseController.cs`: pausa con Esc solo en las escenas con el HUD de campaña (campaña, niveles, Dominio, Bandera,
  Operación, tutorial, Sal Negra y oleadas con escuadra). Congelaba tiempo y sonido y tenía CONFIGURACIONES, CONTROLES y salida.
  Exigía un teclado conectado para leer cualquier cosa: en un celular el botón táctil de PAUSA no llegaba nunca.
- Cinco modos leían Esc por su cuenta y armaban **su propia ventana** de pausa (sin CONFIGURACIONES ni CONTROLES), y uno no pausaba.
- Nada pausaba al perderse la captura del mouse ni el foco. En el navegador Esc suelta el puntero y la página no recibe la tecla.
- CONFIGURACIONES era el mismo panel en el menú y en la pausa, pero solo donde existía `PauseController`.

## Qué cambié

**Un solo sistema.** `PauseController` es la pausa de todo el juego:
- modelo: `IsPaused` + `Pausa.UltimoMotivo`;
- vista: su árbol de paneles (PAUSA, CONFIGURACIONES, CONTROLES, reasignar, confirmar salida). Las escenas de campaña y el menú lo
  traen guardado; los demás modos instancian `Resources/Pausa/PausaComun.prefab`, generado **con el mismo código** que arma las
  escenas (`HeadlessTestRunner.GenerarPrefabDePausa` → `BuildPauseUI`). La prueba TOT-PAUSA-UNICA compara el prefab con lo que
  arma el código: si alguien cambia `BuildPauseUI` y no regenera, falla;
- control: tecla Esc, Start del mando, B del mando como "atrás" con algo abierto, botón táctil, puntero perdido y foco perdido.

Cada modo solo se registra como `IAnfitrionDePausa` (`Presentation/Pausa/Pausa.cs`): dice cuándo se puede pausar, si juega con el
puntero capturado, si está en red, qué hace Esc "un paso atrás" antes de pausar, qué botones propios suma y cómo se sale.

### Inventario: qué hacía Esc antes y qué hace ahora

| Modo / escenas | Antes | Ahora |
|---|---|---|
| Campaña, niveles 3-5, tutorial, Dominio (2), Bandera (2), Operación, polígono (SC_TestLevel), Sal Negra N1-N7 y oleadas (3) con escuadra | Pausa de `PauseController` (ya congelaba tiempo y sonido) | La misma, ahora con transiciones, métricas, puntero/foco y botón táctil. Sin anfitrión: el jugador de campaña ya la conocía |
| Zombis cooperativo en red (`JuegoZombi`) | Leía Esc/Start; ventana propia: CONTINUAR, REINICIAR CAPITULO, MENU PRINCIPAL | Pausa común + botón propio REINICIAR CAPÍTULO (no en red). En red no frena el reloj ni calla el sonido de los demás, como antes |
| Oleadas en red (`JuegoDeOlas`) | Leía Esc/Start; ventana propia | Pausa común + REINICIAR (no en red) |
| MOBA (`JuegoMoba`) | Esc cerraba la tienda o abría ventana propia: SEGUIR, REINICIAR, MENU | Esc cierra primero la tienda; después pausa común + REINICIAR |
| RTS (`RtsControles` / `RtsHud`) | Esc cancelaba la orden, cerraba el árbol o abría ventana propia (no pausaba el sonido) | Igual orden de "un paso atrás", después pausa común + REINICIAR. Ahora también se pausa el sonido |
| Vehículos: moto, lancha, artillero (`Secuencia`) | Leía Esc/Start; ventana propia: CONTINUAR, HORIZONTE ESTABLE, REINICIAR, MENU PRINCIPAL o ABANDONAR MISION | Pausa común + HORIZONTE ESTABLE (interruptor, no cierra la pausa) y REINICIAR; la salida dice ABANDONAR MISIÓN si vino de la historia |
| Catástrofes: vías y temporal (`NivelAmbiente`) | **Esc sacaba al menú de un golpe, sin pausa ni pregunta** | Pausa común + REINICIAR. Con la pausa abierta el modo ya no lee el mouse (antes la cámara habría seguido girando) |
| Menú principal | Esc cerraba CONFIGURACIONES / paneles del menú | Igual. No hay panel de pausa: Esc no pausa nada |
| Bestiario (desfile), galerías, galería de efectos | Esc vuelve al menú o un paso atrás | **Sin cambios**: son visores, no partidas. No hay nada que pausar |
| Historia (escena de historia, diario), reporte de bug, menú de trampas, reasignar teclas | Esc salta / cierra lo suyo | **Sin cambios**; la pausa ya los respetaba y los sigue respetando |

Los modos ya no escriben `Time.timeScale` ni `AudioListener.pause` para pausar: lo hace solo la pausa común (por `RelojDeJuego`).
`Pausar(bool)` y `Pausado` de cada modo siguen existiendo (los usan otros sistemas) y pasan por la pausa común.

**Sin tecla (navegador).** `Presentation/Pausa/VigiaDePausa.cs` + `Plugins/WebGL/PunteroDelNavegador.jslib` (propio, 15 líneas: lee
`document.pointerLockElement`, `pointerlockchange`, `visibilityState` y `hasFocus`; no guarda ni manda nada). Regla, al final de
cada cuadro: el puntero estaba capturado, ya no lo está y **el juego todavía lo quiere** → pausa con motivo `puntero`. Si el juego lo
soltó a propósito (pausa, fin de partida, muerte, vista táctica, tienda, RTS/MOBA de cursor libre) su propio estado ya dice que no
lo quiere y no se pausa. En campaña ese estado es el mismo cálculo que ya usaba `PlayerInputDriver` para capturar (`QuiereElPuntero`).
Foco: pausa al perderlo solo si antes lo hubo.

**Recorridos automáticos.** Todo lo anterior exige `VigiaDePausa.JugadorReal`: navegador → sí; ejecutable → solo si se abrió **sin
argumentos** (los pilotos pasan `-bot`, `-video`, etc.); Editor y modo por lotes → nunca. Se puede apagar desde afuera con
`VigiaDePausa.Apagado = true` (por si las capturas automáticas del build web lo necesitan).

**Al CONTINUAR** la pausa vuelve a pedir la captura si el modo juega con ella; `MiraDelMouse` ya descarta los primeros cuadros tras
capturar, así que la cámara no salta.

**Táctil.** `BotonDePausaTactil`: botón redondo arriba al centro, en el lienzo de la pausa, visible mientras hay una partida que se
puede pausar y no está ya el botón de la capa táctil del soldado. Respeta el recorte de pantalla.

**CONFIGURACIONES.** Sección PRIVACIDAD con el interruptor `ConsentimientoDeMetricas.Rotulo` atado a `.Activo` y el `Aviso` debajo
(`UI/PanelAjustesExtra.Estadisticas.cs`, acomodado por `LayoutDeAjustes`). Es el mismo panel en la pantalla inicial y en la pausa
de todos los modos.

**Todo entra.** En celular vertical el lienzo de la pausa pasa de 960x540 a 540x960 de referencia y los diálogos de tamaño fijo se
achican hasta entrar; la columna de la pausa se reparte en el alto disponible. Mientras se ve CONTROLES la columna de la pausa
se esconde (antes asomaba por detrás; lo vi en la captura vertical).

**Transiciones y métricas.** Todos los paneles entran y salen con `Transiciones.Aparecer/Desaparecer`. Se publica
`MetricasBus.Publicar(EventosDeMetricas.Pausa, ("motivo", tecla|puntero|boton|foco), ("abierta", true|false))` al abrir y al cerrar.

**Entrada del menú inicial (para sub40):** sigue siendo `MainMenuController.OnConfiguracionesClicked()` →
`PauseController.Activo.OnSettingsClicked()`; cerrar: `OnSettingsBackClicked()`. No cambié firmas. Nuevo y público:
`Pausa.Abierta`, `Pausa.Abrir(motivo)`, `Pausa.Cerrar()`, `PauseController.Abrir(motivo)`, `PuedeAbrirse`.

## Qué medí

- **Compila** (`compilar_sombra.sh`: 26 ensamblados OK). **Suite**: exit 0, "TODAS LAS FASES COMPLETADAS CON EXITO";
  búsquedas por nombre 143/143 y globales 39/39 (no subí ningún tope: mis búsquedas usan `BuscarHijo`).
- **Jugado en Play con Esc real** (`ProbarPausaEnEscenas`, teclado del sistema de entrada, Xvfb): las 36 escenas del build en 94 s, salida 0.
  En las **28 escenas de juego**: Esc abre, el tiempo se detiene (`timeScale` 0 y `Time.time` quieto 8 cuadros), el sonido se pausa,
  Esc otra vez cierra y la escala vuelve (1 → 1); puntero perdido: pausa en las 17 que en ese momento lo querían capturado y **no**
  pausa en las 11 de cursor libre; el botón táctil la abre en las 28. En menú, bestiario y las dos galerías Esc no pausa. Pantalla
  de carga y las 3 piezas aditivas de la Operación no son partidas (anotadas como "no corresponde").
- **Cinco tamaños** (TOT-PAUSA-TODO-ENTRA, rectángulos): pausa con 7 botones, configuraciones, controles y confirmar salida
  entran en 1280x720, 960x540, 1920x1080, 844x390 y 390x844, sin encimados. 55 capturas en `sub42_capturas/`, miradas.

| Tamaño | px por unidad | escala de CONFIGURACIONES | letra más chica de CONFIGURACIONES | letra más chica de la pausa |
|---|---|---|---|---|
| 1280x720 | 1,33 | 0,66 | 11,4 px | 13,3 px |
| 960x540 | 1,00 | 0,66 | 8,6 px | 10,0 px |
| 1920x1080 | 2,00 | 0,66 | 17,1 px | 20,0 px |
| celular apaisado 844x390 | 0,72 | 0,66 | 6,2 px | 7,2 px |
| celular vertical 390x844 | 0,72 | 0,57 | 5,3 px | 7,2 px |

(Letra más chica = el piso del ajuste automático, el peor caso; los rótulos normales son ~40 % más grandes. El botón táctil mide
64 unidades: 46 px en los dos celulares.)

### Pruebas nuevas (coherencia, prefijo TOT-PAUSA)

| ID | Qué comprueba | Resultado |
|---|---|---|
| TOT-PAUSA-ABRE | abrir frena tiempo y sonido, publica el evento, un paso atrás por vez (configuraciones/controles/confirmar → pausa → partida), cerrar deja la escala como estaba (también 2x) | OK |
| TOT-PAUSA-ANFITRION | el modo decide cuándo se puede pausar, suma sus botones, el interruptor no cierra la pausa, REINICIAR sí, la salida es la del modo tras confirmar, en red no calla el sonido, irse con la pausa abierta no deja el reloj clavado | OK |
| TOT-PAUSA-PUNTERO | perder la captura abre la pausa con motivo `puntero`; soltarla a propósito no; sin persona (corrida automática) no; al continuar se vuelve a pedir la captura y no se re-pausa sola; reglas de foco | OK |
| TOT-PAUSA-TACTIL | el botón táctil se ve en partida, no se duplica, abre con motivo `boton`, entra y mide ≥ 40 px en los cinco tamaños | OK |
| TOT-PAUSA-ESTADISTICAS | el interruptor existe con su rótulo y su aviso, escribe `ConsentimientoDeMetricas.Activo` (PlayerPrefs), avisa `Cambio` y refleja cambios hechos desde otra pantalla | OK |
| TOT-PAUSA-TODO-ENTRA | rectángulos de pausa, configuraciones, controles y confirmar salida en los cinco tamaños | OK |
| TOT-PAUSA-UNICA | ningún modo lee Esc ni frena el reloj por su cuenta; todos se registran y se quitan; el prefab común es igual a lo que arma el código | OK |

Coherencia del área, por prefijo (todas con salida 0): TOT-PAUSA 7/7, TOT-UI 7/7, TOT-TACTIL 4/4, TOT-INICIO 5/5, TOT-SEC 21/21,
COH-SEC 8/8, TOT-MOBA 11/11, COH-MOBA 9/9, TOT-AMB 15/15, COH-AMB 10/10, COH-ZOM 36/36, TOT-RED-MODOS 3/3. La coherencia entera no la corrí.

Recorridos que no se pueden romper: tutoriales `-tutjugar` (moba, rts, bandera, moto, lancha, artillero, vías, temporal,
bestiario, polígono): **64 pasos OK, salida 0, 209 s**. Campaña `-historiaauto`: **12 capítulos, fallas=0, salida 0, 944 s**.
Piloto del ejecutable `piloto.sh z1 60` (build Linux en un clon aparte): jugó 81 s de partida hasta el FIN del bot, **0 líneas de pausa** en el
registro (captura `piloto_z1_segundo45_sin_pausa.jpg`). Con argumentos, el vigía no considera que haya una persona.

Entrada simulada por modo, en Play: RTS `-rtsentrada` **33/33** (incluye "Esc cierra el árbol sin pausar", "Esc pausa", "Esc reanuda");
MOBA `-mobamanual` **26 comprobaciones OK, fallas=0** (Esc pausa, el tiempo no corre, y un clic real del mouse sobre CONTINUAR reanuda).

Pruebas corregidas (qué medían, qué miden y por qué no son más débiles está escrito en cada una):
Tabla por escena del recorrido con Esc real: `sub42_pausa_escenas.tsv`; por tamaño: `sub42_pausa_tamanos.tsv`.

`TOT-SEC-CAMPANA` (abandonar misión: antes por los botones de la ventana propia, ahora por la interfaz que usa la pausa común),
`RecorridoSecuencia` y `EntradaSimuladaMoba` (hacen clic en los botones de la pausa común en vez de los de la ventana propia).

### Después del ensayo de la unión (coordinador, Chromium)

- El coordinador probó en Chromium la pausa por puntero: **anda** (`exitPointerLock` → pausa con motivo `puntero`).
- Encontró un defecto: con ese menú abierto, un clic fuera de los botones volvía a capturar el mouse (sin cursor para apretar
  nada). Corregido: al abrir, la pausa escribe siempre "puntero libre" (aunque el motor ya lo diga) y lo sostiene libre al final
  de cada cuadro mientras esté abierta. TOT-PAUSA-PUNTERO lo cubre (recaptura simulada → la pausa lo suelta y no se cierra) y el
  recorrido de escenas mira 12 cuadros de `Cursor.lockState` tras pausar por puntero en cada modo: 28 escenas bien.
  **No se sabe** si en Chromium alcanza: lo probé con la captura simulada, no en el navegador.
- REINICIAR de catástrofes carga por `SceneLoader` (prueba de la sesión de la carga).

### Correcciones tras mirar las capturas (sesión principal, 07:15 de Buenos Aires)

1. **Nada del juego mezclado con el menú**: el velo de la pausa pasa de 0,72 a 0,93 de opacidad (`PauseController.OpacidadDelVelo`).
   El cartel "SAL NEGRA / CAPÍTULO 1" vive en un lienzo por debajo del de la pausa: no lo oculto, queda tapado. Captura:
   `salnegra_pausa_*.jpg` (los carteles de atrás apenas se adivinan). En esa captura el título grande ya se había ido; no lo vi
   justo debajo de "PAUSA" con el velo nuevo.
2. **Botón EFECTOS VFX fuera de la pausa del jugador.** Era del paquete de efectos (`E_VFX/.../SpPauseMenuHook`): abría un panel
   de opciones de efectos visuales con vista previa. El panel sigue existiendo y se abre con **F6**; el botón en la pausa solo
   aparece si el juego arranca con el argumento `-efectosvfx`.
3. **Tildes**: `UI/TildesDeInterfaz.cs` muestra bien escritos VOLVER AL MENÚ, Música, Efectos de cámara, RESOLUCIÓN, ILUMINACIÓN,
   GRÁFICOS, SUBTÍTULOS, TAMAÑO SUBTÍTULOS. Los textos guardados en escenas y prefab siguen sin tilde (son las claves de la tabla
   de idioma, que compara sin tildes): no rehice escenas. Ninguna prueba comparaba esos textos; no hubo que tocar esperados.
   **No revisé** los textos de la tabla de CONTROLES ni los rótulos en inglés.
4. **CONFIGURACIONES en celular: no lo hice.** Sigue declarado abajo (desplazamiento o pestañas).

Comprobado en TOT-PAUSA-TODO-ENTRA (tilde de la salida, opacidad del velo, sin botón de efectos). Sobre el último commit: compila,
suite exit 0, TOT-PAUSA 7/7, TOT-UI 7/7, recorrido de escenas 28 bien.

## Lo que no está bien o no se sabe

- **No probé nada en un navegador.** No hice el build web (así lo pedía el encargo). Todo lo de "sin tecla" está probado con la
  regla y con el puntero simulado en Play, no con Chromium. En particular **no se sabe**:
  - si `PunteroDelNavegador.jslib` y las tres líneas de C# que solo existen en WebGL compilan en ese build (la compilación rápida
    y el Editor no las ven). Son 15 líneas simples, pero no pasaron por ningún compilador;
  - si al CONTINUAR el navegador concede la captura con ese mismo clic o pide un clic más. Unity pide la captura desde su
    propio cuadro, no desde el manejador del clic; puede hacer falta un segundo clic dentro del juego. La cámara no debería
    saltar (lo cubre `MiraDelMouse`), pero no lo vi;
  - si las capturas automáticas del build web (Chromium sin persona) pierden foco o puntero y se pausan solas. Si pasa:
    agregar `?pausaauto=0` a la dirección, o `VigiaDePausa.Apagado = true`.
- **Celulares: entra, pero CONFIGURACIONES se lee chico.** En 844x390 y 390x844 el panel entra entero sin encimados, pero con
  rótulos de ~8-9 px y un piso de 5-6 px (tabla de arriba). El panel tiene demasiadas filas para una pantalla de 390 px de alto:
  agrandarlo pide pestañas o desplazamiento, que no hice. La pausa en sí (7 px de piso, botones de 40 px) se lee bien.
- **Botón táctil: lugar no validado modo por modo.** Va arriba al centro. Lo vi en vehículos y en campaña; en MOBA, RTS,
  oleadas y catástrofes no miré si tapa algún cartel del HUD de ese modo. No se probó con un dedo en un celular real.
- **Escritorio (ejecutable) con una persona**: la pausa por foco perdido existe pero no la probé con una ventana real
  (acá no hay ventana con foco). En el Editor la pausa automática está apagada a propósito.
- **Quedó código muerto**: las ventanas de pausa viejas de cada modo (`HudZombi.Pausa`, `HudDeOlas.Pausa`, `HudMoba.Pausa` y el
  panel `Pausa` de `RtsHud`) ya no se llaman ni se muestran; no las borré para no tocar más de lo necesario.
- **Recorridos de entrada simulada por modo** (`-secuenciarecorrido`, `-mobamanual`, `-rtsentrada`): les actualicé los nombres de
  los botones a la pausa común, y corrí el de RTS y el de MOBA (bien, ver arriba). El de vehículos
  (`-secuenciarecorrido`) **no lo corrí**: entra por el menú inicial, que está cambiando sub40.
- **Girar el celular con la pausa abierta en campaña**: la columna vuelve a su acomodo original (probado), pero el botón
  EFECTOS VFX que agrega el paquete de efectos queda donde lo dejó el reparto vertical hasta reabrir la pausa.
- **El primer commit de la rama (cbd31350) lleva el nombre del modelo en la línea Co-Authored-By.** Fue un error mío contra la
  regla "sin identificador de modelo"; no lo reescribí porque está prohibido forzar el empuje. Los commits siguientes no lo llevan.
- La coherencia entera (80 min) no la corrí, como indicaba el encargo.

