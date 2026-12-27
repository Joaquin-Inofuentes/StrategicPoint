# sub21 · grabación del video final

Cómo usarlo: `Docs/FASE_TOTAL/video/COMO_GRABAR.md`. Un comando: `Tools/Linux/grabar_todo.sh`.

## Probado (contenedor sin GPU, 4 núcleos, sobre `claude/coord-total` en d9491e84 + mis cambios)

- Video de prueba: **69 min 39 s, 268 MB**, 31 tramos con sonido, con `indice.tsv` y `logs_total.zip`. No está en git.
- La prueba se armó en varias pasadas con topes a 0,5–0,6 (se regrabaron modos sueltos y se volvió a montar). No hubo una
  corrida completa de una sola vez con los topes enteros: el video final saldrá más largo (estimo 2 a 2 h 30).
- Un cuadro por modo: `sub21_capturas/un_cuadro_por_modo.jpg`. Índice de la prueba: `../video/indice_prueba.tsv`.
- El audio se midió con `volumedetect` por modo: suenan todos menos `desfile` (-91 dB, la escena no tiene sonido).
- Tiempos: el primer build de un contenedor nuevo, 1,5 h solo con OpenGL (con Vulkan y OpenGL juntos lo corté tras 2 h sin
  terminar); los siguientes 3–4 min. Niveles 1 y 2 graban a ~10 s de reloj por segundo de video; el resto, ~2 s.
  Con los topes enteros, contar unas 8 a 10 horas de reloj para grabar todo (estimación, no medida).

## Qué salió por modo (resultado del bot en la prueba)

| Resultado | Modos |
|---|---|
| Termina bien | tutorial (8 pasos, 1 con reintento), n1, n2, n3, n4, n5, bandera_cantera, temporal, rts, zombi5 |
| Termina en derrota del bando del jugador (partida completa) | dominio, bruma |
| Jugando cuando se cumple el tope (`TOPE`) | n1.sindios, historia, bandera_rio, moto, lancha, artillero, vias, moba, zombi1–4, zombi6, zombi7, olas ×3, desfile, menu |

`moto` llega a la escena final justo al tope; con el tope entero se ve el cierre.

## Lo que el piloto fuerza (queda como `FORZADO` en el log y contado en el resultado)

- n2: 6 fases forzadas y 2 teletransportes (huida en tanque y Resistir: el piloto no conduce).
- n1: 1 teletransporte. n3 y n5: 1 fase forzada cada uno. n4: nada forzado.

## Pruebas corridas

- Suite: 4 `TEST FALLIDO` (las 4 de la línea base).
- Coherencia: 262 OK, 2 FALLA (`COH-AMB-06`, `COH-BES-12`), las dos en la línea base. Las otras 8 de la línea base salieron
  bien en esta corrida; no toqué esos módulos.

## Archivos compartidos o ajenos

Ninguno modificado en `Assets/_Project`. Nuevo: `Assets/ZzGrabador/` (runtime inerte sin `-bot` y `-video`, más
`Editor/BuildGrabador.cs`). Cambiados: `Tools/Linux/piloto.sh`, `Tools/Linux/instalar_unity.sh` (suma pulseaudio),
nuevo `Tools/Linux/grabar_todo.sh`. No hizo falta ningún enganche en los módulos.

## Para pasar a las dueñas (visto al grabar)

- **sub12 (clima), `vias`:** el bot no avanza: 100 s en el mismo lugar, objetivo "Cortá las balizas (0/2)" sin cambios, con
  trenes avisando una y otra vez. La coherencia lo confirma fuera del grabador: `COH-AMB-06` falla en el mismo punto (ya estaba en la línea base).
- **sub20 (Dominio):** el piloto pierde en los dos mapas y no mueve al soldado del jugador (alterno vista táctica para que se
  vea la batalla).
- **sub13 (bandera):** el piloto tampoco mueve al soldado del jugador; en Río casi todo el encuadre en primera persona es un
  plano celeste saturado.
- **Niveles 2 (sub20) y 3 (sub10):** el piloto se traba en muros al seguir el objetivo; en n2 no conduce el tanque.
- **sub14 / sub05:** el desfile del bestiario no tiene sonido.
- **sub19:** en las olas el cartel `RADIO` del mundo se ve enorme de cerca.
- **Dueña de `Core/SesionLog`:** `NullReferenceException` en `SesionLog.LineaSoldado` al ganar el nivel 1 (un soldado ya
  destruido; visto una vez, en `n1.player.log`).
- **sub06 / coordinador:** `Precalentado de combate` de SC_Gameplay midió 53–56 s en este equipo sin GPU.

## Límites

- 960×540 a 12 fps, dibujado por software: los colores y efectos pueden diferir de una PC con GPU.
- `historia` se muestra abriendo sus escenas una tras otra (con `-bot` el juego no las dispara solo); la radio en partida no
  se ve en el video.
- El build de grabación usa OpenGL, no Vulkan.

## Cierre (pedido del coordinador)

El video final lo armó el coordinador con los clips de cada dueña (v2, 38 min, 27 modos, en `claude/video-final`). Esta rama no se
integra: mis pilotos quedan como referencia y mis clips no se subieron.

Hallazgos, medidos sobre la base d9491e84:

- **NRE al ganar n1:** `SesionLog.LineaSoldado` <- `ConstruirBloque` <- `BloqueGradual`, `Component.get_transform()` sobre un
  soldado destruido. En `coord-total` ya hay guardas (`SesionLog.cs` líneas 419 y 425): no requiere nada.
- **n2 (mi `Piloto.Campana.cs`), fase forzada a los 110 s:** `Infiltrar/0` (la carga del portón la coloca solo el ASALTO y mi
  piloto no lo envía; antes, a los 30 s sin avanzar en (16.5, -268.8)), `Puestos/0`, `CentroDeDatos/1` (en pantalla pide enviar
  un aliado a la computadora), `Huir/1` (no conduce el tanque; trabado en (-12.9, 10.0)), `Resistir/1` y `Extraer/1` (causa no
  investigada). Son límites de mi piloto; no probé que el nivel esté mal.
- **n1:** un teletransporte en `Escapar`, trabado en (-31.2, 262.5); causa no investigada.
- **Desfile mudo:** el del bestiario (`SC_Zombi_Desfile`, `DesfileDeBestiario.cs`), -91 dB; no es la exhibición de Dominio.
