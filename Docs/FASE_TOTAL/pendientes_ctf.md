# Pendientes: Captura la bandera (`Assets/_Project/Scripts/Estandarte/`)

Hecho: reglas, roles de IA, rondas, reaparicion, tienda de Dominio, HUD, menu, 2 mapas (`Scenes/Estandarte/`), pruebas `COH-CTF-01..08` y corrida automatica (`PartidaDeBanderaAutomatica.Correr -pilotobandera -escena SC_Bandera_Rio|SC_Bandera_Cantera -fotos -banderacorta`).

Sin verificar en Unity:
- `COH-CTF-04` fallaba con los numeros viejos de la simulacion. Corregido y comprobado solo con un arnes fuera de Unity; falta volver a correr `-coh COH-CTF`.
- El arreglo que oculta las cinco banderas de Dominio (`Bandera.Mostrar` con radio 0) no tiene fotos nuevas.
- Coherencia completa y suite (`HeadlessTestRunner.RunAll`) sin correr con este modo.
- Cantera: termino una partida (3 rondas, 04:48) pero la corrida no salio por la pausa de la victoria; corregido, falta repetirla. Rio: termino (2-0 en 138 s).

Falta:
- Sin prueba a mano ni en player (teclado, tienda, ordenes, panel del menu).
- Mapas de bloques sin vestuario ni minimapa horneado.
- Los soldados en combate se plantan; revisar en partidas largas si hay estancamientos.
- La tienda y el minimapa muestran letras A-E de Dominio (A = bandera propia, E = enemiga).
- Sin `-bot bandera` en `Assets/ZzGrabador` para grabar video.
