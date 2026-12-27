# sub17 · historia de la campaña militar

## Hecho
- `-conhistoria`: la historia sale aunque maneje `-bot` (para el video; lo tiene que agregar sub21 a su comando). Borra las marcas de "visto" al arrancar.
- Una escena queda vista recién al terminarla (mirada o saltada). Si el juego se cierra a la mitad, vuelve a salir.
- Durante la escena se apaga `PlayerInputDriver` y se libera el cursor.
- Escenas, radio y espera tras la victoria usan segundos reales (y el paso del video si `captureFramerate > 0`): a 2x la radio pisaba el cartel de inicio de nivel.
- Fuentes del juego desde el arranque; el cuerpo del texto va en la de lectura (antes el gestor de fuentes le ponía la de títulos a los 0,25 s).
- Fichas del diario más grandes (16 de referencia) y sin achique.
- Pruebas nuevas: COH-HIST-06 (nada se sale de subtítulo, radio ni diario, con control negativo), 07 (cada personaje en 3 capítulos o más),
  08 (saltar deja el mismo estado), 09 (guardado y `-conhistoria`).

## Medido (2026-12-27)
- Coherencia completa: 266 OK, 2 fallas de la línea base (COH-AMB-06, COH-BES-12). COH-HIST 01 a 09 en verde.
- Suite: 4 fallas, las mismas de higiene de la línea base.
- Play en el Editor (batch con gráficos, sonda temporal no versionada que simula Esc, Espacio y clic): escena de entrada en los 7 capítulos,
  cierre tras la victoria en prólogo y Nivel 1, Esc sin abrir la pausa, radio visible en las 7 misiones, botón SALTAR, diario.
  Capturas en `sub17_capturas/`.

## Sin verificar
- En un build del jugador (el build Linux no terminó en 2 h compilando shaders).
- El sonido no se escuchó: solo se vio que había fuentes sonando.
- El director no existe en batch, así que la sonda lo creó por reflexión; su arranque normal (`Crear`) lo cubren COH-HIST-03 y 09.
- El cambio a segundos reales no se volvió a capturar en Play (pasaron las pruebas).
- Cierres de los capítulos 2 a 6 en Play (usan el mismo camino que el del 1).

## Archivos ajenos o compartidos
- `S/Presentation/PauseController.cs`: una línea en `Update`, para que el [Esc] que salta la escena no abra además la pausa.

## Visto de paso (no es de la historia)
- Menú principal: "CATÁSTROFES" se superpone con "TRES SENDAS MOBA" (sub04).
- `Core/SesionLog.LineaSoldado`: `MissingReferenceException` al cambiar de escena.
