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

- Cuatro finales (A02-66) según dos cosas medidas: bajas propias de la escuadra en los capítulos 1 a 5 (ninguna / alguna) y derrotas en
  los capítulos 1 a 6 (hasta 2 / más de 2). Se agregan como epílogo al cierre del cruce y el diario muestra cuál salió.
- Guardado de la historia (A02-66): capítulo en curso y avisos de radio ya dichos; reintentar y CONTINUAR los retoman, entrar desde el
  menú empieza de cero. El punto de control de la misión sigue siendo el del juego. El diario abre en el capítulo en curso.

## Auditoría A02
| id | estado | prueba o motivo |
|---|---|---|
| A02-65 | sigue | La historia son escenas sobre las misiones que ya existían; no hay campaña nueva con mecánicas propias (§11) |
| A02-66 | arreglado en parte | Finales: TOT-HIS-FINALES. Guardado: TOT-HIS-GUARDADO. Sin hacer: TOT-HIS-CAMPANA (ningún bot juega los 7). "Civiles evacuados" no existe en estas misiones: se usan las derrotas |
| A02-67 | en parte | La búsqueda por cuadro la quitó sub08 (suite en verde). La radio sigue saliendo casi toda por tiempo |
| A02-82 | arreglado (sub08) | Suite exit 0 con `coord-total` integrada |
| A02-76 | no aplica | Efectos de transición: los da el módulo de efectos (sub18); TOT-VFX-HISTORIA pasa |

## Medido (2026-12-27, con `claude/coord-total` integrada)
- Coherencia completa: 353 OK, 0 fallas. ChecksTotal -tot TOT-HIS: 2 de 2.
- Suite: exit 0.
- Play en el Editor (antes de integrar y antes de finales y guardado; batch con gráficos, sonda temporal no versionada que simula Esc,
  Espacio y clic): escena de entrada en los 7 capítulos, cierre tras la victoria en prólogo y Nivel 1, Esc sin abrir la pausa, radio
  visible en las 7 misiones, botón SALTAR, diario. Capturas en `sub17_capturas/`.

## Sin verificar
- En un build del jugador (el build Linux no terminó en 2 h compilando shaders).
- El sonido no se escuchó: solo se vio que había fuentes sonando.
- El director no existe en batch, así que la sonda lo creó por reflexión; su arranque normal (`Crear`) lo cubren COH-HIST-03 y 09.
- Finales, guardado y el paso a segundos reales no se jugaron en Play: solo pruebas.
- El conteo de bajas y derrotas dentro del director (en una partida real) no tiene prueba propia; las pruebas cubren el registro.
- Cierres de los capítulos 2 a 6 en Play (usan el mismo camino que el del 1).

## Archivos ajenos o compartidos
- `S/Presentation/PauseController.cs`: una línea en `Update`, para que el [Esc] que salta la escena no abra además la pausa.

## Visto de paso (no es de la historia)
- `Core/SesionLog.LineaSoldado`: `MissingReferenceException` al cambiar de escena.
