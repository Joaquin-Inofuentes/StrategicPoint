# sub38 — Controles táctiles y partida responsiva

Rama `claude/sub38-tactil`. **No se probó con un dedo en un celular real ni en un navegador**: todo lo de abajo es con toques
simulados (pantalla táctil virtual del Input System) en el Editor de Linux.

## Qué había
- La entrada del jugador pasa por `PlayerInputDriver` (teclado y mouse) con el mando sumado como segunda fuente en `MandoFps`
  (mover, mirar, disparar, agacharse, correr, recargar, arma siguiente/anterior, pausa). Las teclas reasignables se leen por
  acción en `KeyBindings`.
- Nada para pantalla táctil. En un teléfono no había forma de moverse ni de disparar.
- El HUD escala por el ancho contra un lienzo de 960: en vertical (360x640) las fichas y el objetivo quedaban con letras de 5 a 7 px
  (`sub38_capturas/salnegra_antes_360x640.jpg`).

## Qué cambié
- `Player/MandoTactil.cs` (nuevo): lógica pura. Multitoque por dedo (cada dedo queda con su rol hasta levantarse): stick flotante
  a la izquierda, arrastre para girar en el resto, 11 botones. Zona muerta = la del mando (`MandoFps.Zona`, 18 %); el stick en el borde
  y hacia adelante corre; giro 3,2° por mm de arrastre (con la sensibilidad y el freno de zoom de siempre). Arrastrar desde FUEGO o
  GRANADA también gira. `DisposicionTactil` calcula dónde va cada control: área segura, 9 mm mínimos, dos grillas (ancha/angosta),
  y esquiva las cuatro esquinas del HUD (fichas, arma, minimapa, objetivo) y la mira.
- `Player/MandoTactilVista.cs` (nuevo): lee `Touchscreen`, dibuja los controles (iconos hechos por código, sin archivos) y decide
  cuándo aparece: solo con pantalla táctil (en celular siempre; en una computadora táctil al primer toque, y se va al volver al
  teclado o mouse) y solo manejando un soldado a pie o un vehículo. No tiene raycaster: no intercepta la interfaz; un toque que
  empieza sobre un botón de la interfaz no gira ni mueve.
- **Mismo camino que el mando**: `MandoFps` suma la capa como segunda fuente (mover, disparar, apuntar, agacharse, correr, arma
  siguiente, pausa) y `KeyBindings` acepta pulsaciones virtuales por acción (recargar, granada, cuchillo, cambiar de soldado, usar,
  saltar): tocar/mantener/soltar se resuelven con el mismo código que la tecla. `PlayerInputDriver` solo ganó: giro por arrastre,
  apuntar por `MandoFps.Apuntar`, granada leída por acción, salto por mando y stick en el vehículo.
- De paso el mando físico ganó LT = apuntar, A = saltar (estaba leído y nadie lo usaba) y stick para manejar vehículos.
- HUD: en pantallas verticales el HUD principal (`PauseController.HudScaler`) y el cartel de objetivo (`NivelHud`) escalan contra
  640 de ancho (+50 % y x2). Con la capa en pantalla los carteles dicen el botón y no la tecla (`[E]` → `[USAR]`, `[G]` → `[GRANADA]`…).
- `InteractHintView`: `DontDestroyOnLoad` solo en Play (permite correr el `Update` del jugador en pruebas de modo edición).

Botones: FUEGO, MIRA (alterna), RECARGA, ARMA, GRANADA (mantener y soltar), CUCHILLO, SOLDADO (toque = el más cercano; mantener = elegir),
USAR (toque / mantener, como [E]), SALTO, AGACHAR (alterna), PAUSA. El agarre zombi (sub36) no se tocó: ver "lugar reservado" abajo.

## Qué medí
- Coherencia (IDs nuevos, 4): `TOT-TACTIL-01` disposición en 18 pantallas (360x640 a 2560x1440, apaisado/vertical, con y sin muesca,
  con y sin densidad): nada fuera del área segura, nada encimado (por rectángulos), nada sobre las esquinas del HUD ni la mira, todo ≥ 9 mm.
  `TOT-TACTIL-02` multitoque. `TOT-TACTIL-03` cada botón por su camino (flancos, mantener, alternar, rótulos). `TOT-TACTIL-04` camino
  entero con pantalla táctil virtual y el `Update` real del jugador. **4 OK, 0 fallas** (29 s).
- Suite (`HeadlessTestRunner.RunAll`): **exit 0**.
- Jugado en Play con toques (`ValidarTactil`, Sal Negra 1, `sub38_capturas/validacion_salnegra.txt`): **0 fallas**. Stick 1 s = 3,46 m;
  arrastre de 10 mm = 32,0° (esperado 32,0); tres dedos a la vez: 24 → 19 balas caminando; recarga 19 → 24; arma Rifle → Pistol; zoom,
  agacharse, salto, cuchillo (enfriamiento 0 → 0,38 s), granada (mantener, apuntar arrastrando 9,6°, soltar: 3 → 2), USAR abre la puerta
  del refugio, SOLDADO pasa de Inés a Tano, PAUSA abre la pausa y CONTINUAR se toca con el dedo sin girar la cámara.
- Contra el HUD real, en 7 tamaños (360x640, 640x360, 768x1024, 1024x768, 1920x1080, 1080x1920, 2560x1440): 0 encimes y 0 textos
  cortados, en Sal Negra (50 elementos mirados) y en la campaña (`-operacion`, 43 elementos; `validacion_operacion.txt`).
- Capturas: `sub38_capturas/` (antes/después en 360x640, 640x360, 768x1024 y 1920x1080; campaña; pausa).

Cómo repetirlo:
`XVFB=1 Tools/Linux/unity_cola.sh tactil -executeMethod SP.EditorTools.ValidarTactil.Correr -salida Logs/tactil [-operacion]`
(sin `-quit`; reescribe `Registros/Partidas/*` y un material de minimapa: `git checkout --` después).

## Lo que no está bien o no se sabe
- **Sin dedo real ni navegador.** No sé si en WebGL móvil `Touchscreen.current` existe desde el arranque, si `Application.isMobilePlatform`
  da true, qué devuelve `Screen.dpi`, ni si el navegador inventa clics de mouse tras cada toque (hay una guarda de 0,6 s, sin probar).
  Si `Screen.dpi` miente, el botón igual no baja de 9/62 del lado corto.
- En un teléfono sin teclado la vista agrega un `Keyboard` vacío para que el `Update` del jugador no se corte: probado solo en el Editor.
- **No cubierto por la capa**: vista táctica (TAB/RTS), radial de órdenes ([Q]), torretas de vehículo (cañón/metralleta: se puede manejar y
  bajarse, no apuntar ni disparar), [Espacio] de la cámara de muerte y de cortar la curación, teclas 1/2/3, y los motores viejos de zombis
  que leen teclado directo (`JuegoZombi`, `JuegoDeOlas`, «MANTENÉ [V] PARA LIMPIARTE»). Los rótulos táctiles solo reemplazan las teclas
  que tienen botón.
- **Agarre zombi (sub36)**: no reservé un rectángulo fijo. Lugar libre sugerido: centro abajo, entre las fichas y ARMA
  (`DisposicionTactil.Fichas.xMax` … `Centro[CambiarArma].x - radio`). Si su botón es de interfaz (con `IPointerClickHandler`), la capa
  ya no le roba el toque.
- Las esquinas del HUD están como constantes en unidades de diseño (`DisposicionTactil.Hud*`), medidas en Sal Negra y Operación objetivo 1.
  Un modo con otro HUD (minimapa agrandado con [M], Dominio, tienda) no está medido.
- En tabletas sin densidad informada los botones quedan grandes (hasta 16 mm supuestos).
- En vertical solo se agrandaron el HUD principal y el cartel de objetivo; los demás carteles (avisos, subtítulos) siguen a su escala.
- `TOT-TACTIL-04` corre en modo edición con el reloj en cero: ahí comprueba que el mando lo toma como caminar/correr; los metros los mide
  `ValidarTactil`, que no forma parte de la coherencia.
- No corrí la coherencia entera (80 min), ni piloto con ejecutable, ni build WebGL.
