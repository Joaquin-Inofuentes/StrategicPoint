# Pendientes: misiones en vehículo (agente "vehiculos")

Hecho: tres misiones (`Assets/_Project/Scripts/Secuencias`, escenas en `Assets/_Project/Scenes/Secuencias`):
moto por el bosque, lancha en el río y artillero de helicóptero. Botón "MISIONES EN VEHÍCULO" en el menú.

Probado: COH-SEC-01 a 06 en verde y una partida automática con capturas en las que las tres se completan.
Eso fue ANTES del último retoque (balas desde la boca del arma, toma final de la moto, captura del menú).
El retoque solo pasó la compilación en sombra.

Sin probar:
- Repetir la partida automática:
  `XVFB=1 Tools/Linux/unity_cola.sh veh_play -executeMethod SP.EditorTools.BuilderSecuencias.JugarTodas -secuenciaauto <carpeta>`
  Ahora arranca en el menú y saca `0_menu.png` y `0_menu_misiones.png`. Mirar que el botón nuevo no tape los de otros modos,
  la toma `moto_8_final_0` y el grosor de las balas.
- Recorrido menú -> SC_Loading -> misión y los botones de pausa y de resultado con entrada real.
- Suite headless (`HeadlessTestRunner.RunAll`) y coherencia completa con estos cambios.
- Build de player.

Mejoras pendientes:
- Dificultad: el piloto automático termina sin recibir daño; falta ajustarla con una persona.
- Sin música ni voces en las cinemáticas (solo subtítulos); sonidos de motor sintetizados.
- No están enganchadas a la dificultad adaptativa.
