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
- Coherencia completa: 259 OK, 10 fallas (`COH-AMB-05/06/07`, `COH-BES-07/12/13`, `COH-CTF-04`, `COH-MOBA-02/06`, `COH-ZOM-01`). Con `-goapoff` salen igual AMB-05/06/07, BES-07/12, CTF-04, MOBA-02/06 y ZOM-01; BES-13 (falta la escena del desfile) no se repitió apagado.
- Suite headless (`HeadlessTestRunner.RunAll`): 4 comprobaciones sin cumplir, ninguna en archivos de sub01: `Camera.main`/`Resources.Load` (Historia, Ambiente), Transform.Find por nombre (157 de 144), búsquedas globales (41 de 39) y reintentos por frame (1 de 0). No se corrió la suite sobre la rama sin estos cambios.

## Archivos compartidos tocados (enganches)

- `Ai/AiBrain.cs`: campo `CuerpoDeGoap` y la guarda de `Tick` pasa a `(Anulado && !CuerpoDeGoap)`.
- `Dominio/PuertosDeDominio.cs`: el comandante sigue dando órdenes a un cuerpo de GOAP.
- `Moba/BotMoba.cs`: interfaz `IConductaDeBot`, campo `Conducta` y una línea en `Pensar`.
- `Moba/JuegoMoba.cs`, `Mision/MisionDirector.cs`, `Operacion/OperacionDirector.cs`, `Niveles/DirectorDeNivelBase.cs`, `Rts/RtsDirector.cs`: una línea cada uno.
- `Presentation/PauseController.cs` (una línea, el interruptor) y `UI/LayoutDeAjustes.cs` (nombre `IaTactica` en `Interruptores`).

## Límites

- No se jugó ninguna partida en Play ni con gráficos: no hay observación de cómo se ven las conductas ni medición en el player. El interruptor de Configuraciones no se miró en pantalla.
- Con GOAP encendido el equilibrio cambia (los oficiales se cubren, flanquean, se retiran); no se midió cuánto.
- `TOT-GOAP-APAGADO` comprueba que no se toca ningún soldado y que el MOBA con semilla da el mismo resultado. No compara trayectorias de soldados: `AiBrain` no las repite en modo Editor ni entre dos corridas sin este módulo.
- Las capturas de `Core/CapturasDeBuild*` no congelan a los elegidos (ya los ven como anulados); usar `-goapoff` para capturar.
