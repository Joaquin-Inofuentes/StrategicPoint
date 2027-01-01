# Fase 4: informe de cierre

**Resumen:** fase 4 terminada, validada y preparada para la web.

**Por qué:** pedido del 31/12 ([`../PEDIDO_FASE_4.md`](../PEDIDO_FASE_4.md)). **Cómo:** siete áreas en paralelo, cada una con su rama y sus archivos, unidas en `claude/fase4`. **Cuándo:** del 31/12/2026 a las 16:45 al 1/1/2027, hora de Buenos Aires.

| Área | Qué quedó | Detalle |
|---|---|---|
| A Estabilidad | Diálogos sin pantalla negra, helicóptero fluido, 37 mapas con sus finales, carga 2 s sobre el nivel activo, sin atajos con Ctrl | [A_ESTABILIDAD](A_ESTABILIDAD.md) |
| B Pausa | Una sola pausa en todos los modos, con botón de pantalla completa | [B_PAUSA](B_PAUSA.md) |
| C Disparo | Zoom con clic derecho, cursor común y desgaste por tramos | [DISPARO](DISPARO.md) |
| D y E Vehículos | Lancha y helicóptero con enemigos y peligros nuevos | [VEHICULOS](VEHICULOS.md) |
| F RTS | Captura de puestos sin panel, tropa autónoma y [Q] para seguir; RTS con milicia | [F_RTS](F_RTS.md) |
| G Modelos | Cuarto soldado, animales a escala, tanques del juego rehechos | [G](G.md) |
| H Audio | Voz en todo diálogo (2513 clips), MVC con bus de eventos, zombis con sonidos CC0 | [AUDIO](AUDIO.md) |
| I Online | Lobby único con presencia e invitaciones sobre Photon | [ONLINE](ONLINE.md) |

## Comprobado sobre la unión (10fed5a5c)
- Portón completo: 0 errores de compilación, 65 pasos de tutorial, 843 comprobaciones de coherencia y 254 de ChecksTotal. Las rojas son las conocidas (TOT-DDA y TOT-REN). Una nueva de la suite esperaba el nombre interno de un soldado: se actualizó y la suite pasa.
- Campaña entera con pilotos: 12 de 12 capítulos, 0 textos sin voz.
- 37 mapas: 34 victorias y 32 derrotas alcanzadas (25 mapas con el final forzado por su propio camino), 0 textos sin voz.
- Lobby: cuatro procesos sobre Photon real.
- Navegador (Chromium sin placa de video): menú, modos, lancha, campaña 1, zombis 1, RTS, puestos, pausa y pantalla completa.

Después de esa validación solo cambió cómo se arma el build web: imágenes de relieve a 1024, sin sombreadores de cómputo y audio más comprimido (`Tools/Web/ffmpeg_web`). El archivo de datos tiene que quedar por debajo de 200 MB.

## Build para publicar
Código `8ccd70045`, armado el 1/1 a la 01:15: 215 MB en total, archivo de datos de 195.464.732 bytes. Repasado en Chromium (menú, historia con voces, lancha y pausa). **Al escribir esto no está publicado:** falta la autorización del usuario para subirlo a itch.io, donde sigue el build 3003490.

## Sin probar
- Lobby en un navegador: desde los contenedores Photon no conecta (WebSocket 502).
- Nadie escuchó las voces ni los sonidos: se midió que suenan, su duración y su nivel. Las voces son de España y México.
- Fluidez en una placa de video real, celular de verdad, mando.
- La campaña y los finales los jugaron pilotos automáticos con ayudas: no miden la dificultad para una persona.
- De La Libreta se jugaron 4 de 45 misiones (una por mapa).

## Para decidir
- Bandera conserva el panel «conmigo / defender»: ¿lleva el mismo manejo que Captura de puestos?
- La cinemática del helicóptero se saltea manteniendo ESPACIO, sin cartel (pedido #256).
- Cada persona en el menú con invitaciones encendidas ocupa un usuario simultáneo de Photon; el creador de una sala, dos.

## Prueba del lobby con dos personas (5 minutos)
1. Los dos abren el juego en la web y llegan al menú.
2. Una entra a COOPERATIVO y toca CREAR SALA. La otra se queda en el menú: tiene que figurar en DISPONIBLES.
3. INVITAR, y la otra RECHAZA. El botón vuelve a los 30 s. Se la invita de nuevo y ACEPTA.
4. La otra recarga con F5: figura una sola vez.
5. EMPEZAR: los dos entran a la misma partida.
6. Quien creó la sala cierra la pestaña: la otra vuelve con un aviso.
Si algo falla, sirve el código de la sala, la hora y qué decía la pantalla.

## Armar el build web en Linux
Photon instalado (`Docs/ACTIVAR_PHOTON.md`) y `git lfs pull` después de unir ramas: con punteros de LFS el build sale mudo y no avisa.
```bash
PATH="$PWD/Tools/Web/ffmpeg_web:$PATH" XVFB=1 Tools/Linux/unity_cola.sh web -buildTarget WebGL -executeMethod SP.EditorTools.BuildWeb.Construir -salida <carpeta>
python3 -I Tools/Web/ajustar_web.py <carpeta>
```

## Ramas para limpiar
`claude/f4-estabilidad`, `claude/f4-online`, `claude/f4-pausa-rts`, `claude/f4-disparo`, `claude/f4-vehiculos`, `claude/f4-modelos`, `claude/f4-audio` y `claude/estilo-menu`: todo lo suyo está en `claude/fase4`.
