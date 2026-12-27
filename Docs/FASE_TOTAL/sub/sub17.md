# sub17 · historia de la campaña militar

## Hecho
- `-conhistoria`: la historia sale aunque maneje `-bot` (para el video; lo tiene que agregar sub21 a su comando). Borra las marcas de "visto" al arrancar.
- Una escena queda vista recién al terminarla (mirada o saltada). Si el juego se cierra a la mitad, vuelve a salir.
- Durante la escena se apaga `PlayerInputDriver` y se libera el cursor.
- Fichas del diario más grandes (16 de referencia) y sin achique automático.
- Pruebas nuevas: COH-HIST-06 (nada se sale de subtítulo, radio ni diario, con control negativo), 07 (cada personaje en 3 capítulos o más),
  08 (saltar deja el mismo estado), 09 (guardado y `-conhistoria`).

## Archivos ajenos o compartidos
- `S/Presentation/PauseController.cs`: una línea en `Update`, para que el [Esc] que salta la escena no abra además la pausa.

## Visto de paso (no es de la historia)
- Menú principal: "CATÁSTROFES" se superpone con "TRES SENDAS MOBA" (dueña: sub04).
