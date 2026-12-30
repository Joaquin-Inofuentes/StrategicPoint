# sub04 · Menús y UI unificados

Qué hace: botón **MODOS** en el menú principal → pantalla única con 11 tarjetas (mouse, flechas + ENTER, mando, VOLVER), marca NUEVO / COMPLETADO, y estilo común para las pantallas de fin y pausa de los modos nuevos. Código en `Assets/_Project/Scripts/UI/Modos/`.
Cómo se prueba: `Tools/Linux/unity_cola.sh coh -nographics -executeMethod SP.EditorTools.ChecksCoherencia.CorrerTodos -coh TOT-UI-MODOS` y, en Play real, `XVFB=1 Tools/Linux/unity_cola.sh modos -executeMethod SP.EditorTools.RecorridoDeModos.Correr -salida Logs/modos` (`-finales` para victorias, `-antes` para el aspecto anterior).

## Relevamiento (entradas, pausas y finales)

| Modo | Entrada antes | Ventana previa | Pausa | Fin de partida | Vuelta al menú |
|---|---|---|---|---|---|
| Campaña / tutorial | JUGAR, TUTORIAL | selector de niveles | `PauseController` (común) | `GameOutcomeController` (común) | pausa y final |
| Zombis | botón SAL NEGRA ZOMBIS | `MenuZombi` | `HudZombi` · vestida | `HudZombi` · vestida | pausa y final |
| Supervivencia por olas | dentro de Zombis | `MenuDeOlas` | `HudDeOlas` · vestida | `HudDeOlas` · vestida | pausa y final |
| Cooperativo | dentro de Zombis | `MenuSalaZombi` | la de zombis | la de zombis | VOLVER de la sala |
| Captura la bandera | tarjeta del selector | `PanelDeBandera` | común | `HudDeBandera` y después `GameOutcomeController` (común) | pausa y final |
| Captura de puestos | tarjetas del selector | ajustes de Dominio | común | `DominioHud` y después `GameOutcomeController` (común) | pausa y final |
| MOBA | botón TRES SENDAS | elección de héroe | `HudMoba` · vestida | `HudMoba` · vestida | pausa y final |
| RTS | botón ESTRATEGIA RTS | `MenuRts` | `RtsHud` · vestida | `RtsHud` · vestida | pausa y final |
| Vehículos | botón MISIONES EN VEHÍCULO | `MenuDeSecuencias` | `SecuenciaHud` · vestida | `SecuenciaHud` · vestida | pausa y final |
| Catástrofes | botón CATÁSTROFES | `MenuDeTemporal` | no tiene | texto, ENTER / ESC | solo ESC |
| Diario de historia | botón arriba a la derecha | es la pantalla | — | — | VOLVER / ESC |
| Bestiario | dentro de Zombis | `PantallaDeBestiario` | — | desfile | ESC |

## Archivos de otros que toqué (para fusionar)

| Archivo | Cambio | Por qué |
|---|---|---|
| `Presentation/MainMenuController.cs` | +1 línea en `Awake`, tras `MenuRts.Agregar` | instala MODOS |
| `Moba/HudMoba.cs` | +3 líneas (`Pausa`, `Final`) | estilo y marca de victoria |
| `Rts/RtsHud.cs` | +2 líneas | estilo y marca de victoria |
| `Secuencias/SecuenciaHud.cs` | +1 línea en `Ventana` | estilo |
| `Zombis/HudZombi.cs` | +1 línea en `Ventana` | estilo |
| `Zombis/Olas/HudDeOlas.cs` | +1 línea en `Ventana` | estilo |
| `Ambiente/Demo/NivelAmbiente.cs` | +1 línea en `Ganar` | marca de victoria |
| `Zombis/Campana/MenuZombi.cs` | 2 números (`y` inicial 90→100, paso 62→56) | con partida guardada, BESTIARIO y VOLVER quedaban cortados a 960×540 |

Los botones sueltos (zombis, MOBA, RTS, catástrofes, vehículos, diario) **siguen existiendo, invisibles y no navegables**: los módulos, sus pilotos automáticos y las pruebas de texto `PrepararModoZombi` / `MenuRts.Agregar` los siguen usando. Esas dos pruebas pasarían aunque el botón no se vea; lo visible lo comprueba `TOT-UI-MODOS-BOTONES`.

De paso se corrige: en el menú anterior TRES SENDAS y CATÁSTROFES estaban uno encima del otro (`sub04_capturas/antes_menu_principal_*`).

## Límites
- ESC se prueba con teclado simulado: sin foco de ventana el teclado queda deshabilitado, así que el recorrido agrega uno propio y encola la tecla en `onBeforeUpdate`. Zombis no deja pausar durante su intro.
- Corrección: antes anoté que Bandera y Puestos terminaban sin botones. Estaba mal: su cartel propio no los tiene, pero la partida termina en la pantalla común (REINTENTAR / SALIR). No agregué nada.
- Victoria fotografiada en MOBA, RTS, zombis y vehículos, forzada desde el recorrido. Derrotas y el fin de olas: mismo código de estilo, sin captura.
- MOBA, RTS y catástrofes no guardaban progreso: COMPLETADO sale de la marca nueva `sp_modo_ganado_*`.
- El desfile del bestiario se captura en negro en el recorrido (no investigado; es de otro módulo).
- Probado a 960×540 y 1920×1080; no en 4:3 ni ultra ancho.

## Medido (27/12)
- `TOT-UI-MODOS-*`: 5 de 5 pasan.
- Recorrido en Play: sin fallas en las 11 tarjetas y en la vuelta desde las 4 pantallas de victoria.
- Coherencia completa: 267 pasan, 2 fallan: `COH-AMB-06` y `COH-BES-12`, ya anotadas como fallidas en `pendientes_clima.md` y `pendientes_enemigos.md`.
- `verificar_estatico.py`: 4 avisos, ninguno en archivos de `UI/Modos`.
- No corrí `HeadlessTestRunner.RunAll`.
- En la pausa de zombis abierta durante la intro, el título de la intro se sigue viendo muy tenue detrás de PAUSA.

## Actualización tras integrar coord-total (86e72506)
- Sin búsquedas por nombre en `UI/Modos`: `RecogedorDeBotones` guarda la referencia de cada botón.
- Compartidos extra: `MainMenuController` (se guardan los 3 botones y se pasan a `Instalar`), `MenuDeTemporal.Colocar` ahora devuelve el botón, y `BotonDelMenu` (1 línea) en `MenuDeSecuencias` y `DiarioDeHistoria`.
- Medido: suite exit 0; coherencia 294 OK y 0 fallas; ChecksTotal sin fallas; recorrido en Play sin fallas. Reemplaza los números de coherencia de arriba.

## Última corrida (tras integrar coord-total 95d7e7fb)
Suite exit 0 · coherencia 337 OK y 0 fallas · ChecksTotal 60 OK y 0 fallas · recorrido en Play de las 11 tarjetas, 41 comprobaciones sin fallas.

## Segunda vuelta (sobre coord-total 51e99efd)
- Capturas `despues_*` rehechas sobre esta base, a 960×540 y 1920×1080.
- Tarjeta del MOBA: CRUCE DE VIAS.
- A04-13: el menú principal muestra «¿Primera vez?» con signo de apertura y ya no tiene «CATÁSTROFES» con tilde. Siguen con tilde en mayúsculas, en ventanas de otros módulos: zombis (CAPÍTULO, CORDÓN, VÍA MUERTA, GALERÍA), vehículos (VEHÍCULO, RÍO, HELICÓPTERO, MENÚ, MISIÓN) e historia (LÍNEA, PRÓLOGO, CAPÍTULO).
- Victoria de Bandera y Puestos: su HUD quedaba encimado detrás del velo; `EstiloDeModo.ApartarHud` lo apaga (+2 líneas en `HudDeBandera` y en `DominioHud`, más el campo).
- A04-06 (rótulos REANIMAR): no es de `UI/Modos`, es `Presentation/IndicadorDeCaidos.cs` (HUD base). Causa leída en el código: el texto se limita al caído más cercano solo si hay soldado poseído (`cercano == null || s == cercano`); sin poseído salen todos.
- Medido: suite exit 0 · coherencia 346 OK y 0 fallas · ChecksTotal 69/69 · recorrido en Play sin fallas (42 + finales).

## Tercera vuelta (A05-06): CONFIGURACIONES > CONTENIDO
Vista dentro del mismo panel (`UI/Modos/AjustesDeContenido.cs`); cada botón usa el ajuste del módulo:
| Botón | Ajuste | ¿Se guarda? |
|---|---|---|
| Clima en niveles | `sp_amb_<escena>` de `ClimaEnModos.Tabla` (los 4 juntos) | sí |
| Tormenta en la cuenca | `TormentaDeCuenca.Clave` | sí |
| Bestiario en Sal Negra | `BestiarioEnCampana.Activo` | **no** (pedir a sub14) |
| Bestiario en Dominio | `NeutralesDeBestiario.Activo` | **no** (pedir a sub14) |
| IA táctica de oficiales | `InterruptorGoap.Opcion` | sí |
| Dificultad adaptativa | `Adaptacion.Activada` | sí |
| Tutoriales de modos | `GuardadoDeModos.Reactivar` | sí |

Los argumentos de línea de comandos (`-ambclima`, `-ambtormenta`, `-goapoff`) siguen mandando sobre lo guardado y el botón no lo refleja.
Compartidos: `PanelAjustesExtra.cs` (+2 líneas), `LayoutDeAjustes.cs` (2 listas), `PauseController.cs` (quitada la llamada a `InterruptorGoap.ConectarOpcion`).
Prueba: `TOT-UI-CONTENIDO`.

Medido: suite exit 0 · coherencia 368 OK y 0 fallas · ChecksTotal 85/85 · recorrido 44 OK y 0 fallas.

## Grabación y panel de Configuraciones
- Clip en `Video/menu.*` (bot `menu`, `Assets/ZzGrabador/GrabadorMenu.cs`).
- Configuraciones: en áreas 1,5:1 o más anchas se reparte en tres columnas (`LayoutDeAjustes`); con dos, a 540 de alto la letra quedaba en ~9 px.
- Marco dorado: ya no se copia a los botones clonados (`ButtonSfx`).
- Medido sobre coord-total 29ab99ee: suite exit 0; coherencia 440 OK y 15 fallas, de `TOT-BES-RESPUESTA`, `TOT-DDA-*` (3) y `TOT-REN-*` (11; las REN leen una medición guardada y `rendimiento.md` las asigna a otras dueñas).
