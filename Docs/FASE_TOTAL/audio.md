# Audio de los modos nuevos (sub05)

Código: `Assets/_Project/Scripts/Sonido/Total/` (`CatalogoTotal`, `SintesisTotal`, `AudioTotal`, `Enganches`). Todo el sonido nuevo se
sintetiza por código; no se descargó ningún audio.

## Evento → sonido

| Módulo | Evento | Antes | Ahora (`SonidoTotal`) |
|---|---|---|---|
| Ambiente | Tornado cerca (entre 1 y 2 radios) | solo el lazo del tornado y texto | `AvisoTornado` |
| Ambiente | Aviso de ráfaga del huracán | `alerta` (compartido) | `AvisoHuracan` |
| Ambiente | Helicóptero enemigo que marca | `alerta` (compartido) | `AvisoHelicoptero` |
| Ambiente | Aviso del tren | bocina y campana propias | sin cambio |
| Ambiente | Interacción hecha (nivel demo) | `alerta` | `Interaccion` |
| Ambiente | Nivel ganado / perdido | nada | `Victoria` / `Derrota` |
| Secuencias | Enemigo por disparar | solo luz (incumplía R10) | `AvisoEnemigo` |
| Secuencias | Cohete en camino | solo luz | `AvisoCohete` |
| Secuencias | Punto de control, arma recalentada, caída, final | nada | `PuntoDeControl`, `Recalentado`, `Caida`, `Victoria` |
| Secuencias | Motores de moto, lancha y helicóptero | propios (`Piezas.Motor`) | sin cambio |
| MOBA | Habilidad del jugador (9 formas + definitiva) | `CameraSwoosh` | `Hab*`, `HabDefinitiva` |
| MOBA | Rayo, salto, curación (de cualquiera, cerca) | nada | `MobaRayo`, `MobaSalto`, `MobaCuracion` |
| MOBA | Subida de nivel propia, compra | `Logro`, `AmmoPickup` | `MobaSubeNivel`, `MobaCompra` |
| MOBA | Anuncio (torre, Coloso, bajas), caída propia | nada | `MobaAnuncio`, `MobaCaida` |
| MOBA | Final | `ObjetivoCumplido` también al perder | `Victoria` / `Derrota` |
| MOBA | Golpes, disparos, áreas, muertes grandes | genéricos, funcionan | sin cambio |
| MOBA | Fondo | nada (excluido de `AmbienteDeBioma`) | `LechoCampo` |
| RTS | Selección, orden, unidad entrenada | nada | `RtsSeleccion`, `RtsOrden`, `RtsUnidadLista` |
| RTS | Obra lista, mejora lista, base atacada, edificio perdido, rechazo, otros avisos | solo texto | `RtsObraLista`, `RtsMejoraLista`, `RtsBaseAtacada`, `RtsEdificioPerdido`, `RtsRechazo`, `RtsAviso` |
| RTS | Disparo de torreta, final | nada | `RtsTorreta`, `Victoria` / `Derrota` |
| Bandera | Tomada / robada / caída / devuelta / capturada / captura enemiga | `SfxKind` de compras y Dominio | `Bandera*` (seis distintos) |
| Bandera | Ronda ganada o perdida / empieza | genéricos | `Victoria` / `Derrota` / `PuntoDeControl` |
| Historia | Radio y voz | chasquido y letras propios | sin cambio; ahora **bajan el resto** |
| Historia | Escena de historia | silencios entre líneas | `LechoSala` |
| Bestiario | Voces por tipo (llamado, ataque, muerte) | propias (`Voces`) | sin cambio |
| Vfx | No emite eventos propios (lo usan otros módulos; los avisos visuales solo los llama la galería) | — | sin cambio |

RTS, bandera, secuencias y ambiente ya tienen fondo por `AmbienteDeBioma`; no se duplicó.

## Mezcla

- Limitador: `AudioTotal` pone `LimitadorDeMezcla` en la cámara principal. Antes solo se instalaba si sonaba algo por `AudioDirector`,
  así que MOBA, RTS y secuencias podían quedar sin él.
- Voces: 16 como máximo, tope e intervalo por sonido; un aviso le roba la voz a un sonido menor.
- Radio/voz: `AudioListener.volume` baja a 0,45 mientras habla y sube en 0,6 s; la voz queda fuera de la baja.
- Corregido: `KitDeAmbiente.Sonido` recortaba (rotor a 0 dBFS, tornado a −0,66 dBFS); ahora escala a −1,4 dBFS como máximo.

## Medición

**Es una mezcla fuera de línea, no una grabación del juego.** `TOT-AUD-MEZCLA` suma el fondo de cada modo, un sonido del modo cada
1,5 s y, a los 28 s, 16 voces a la vez, todo por el `Nucleo` del limitador real (30 s, mono, 22 050 Hz, `Logs/audio_total/`).
No incluye disparos, motores, música ni la atenuación por distancia. Medido con `ffmpeg ebur128` y `silencedetect`:

| Modo | Sonoridad integrada (LUFS) | Pico de muestra (dBFS) | Pico real (dBTP) | Silencios > 5 s a −50 dB |
|---|---|---|---|---|
| MOBA | −19,3 | −1,0 | −0,8 | 0 |
| RTS | −17,7 | −1,0 | −0,8 | 0 |
| Bandera | −19,3 | −1,0 | −0,5 | 0 |
| Secuencias | −15,4 | −1,0 | +0,3 | 0 |
| Ambiente | −10,4 | −1,0 | +0,5 | 0 |
| Historia | −18,0 | −1,0 | −1,0 | 0 |

- El pico de muestra cumple −1 dBFS. El **pico real** (entre muestras) llega a +0,5 dBTP en la ráfaga de 16 voces de ambiente y
  secuencias: el limitador mide muestras, no sobremuestrea. No se cambió (es un archivo compartido).
- Ambiente sale más fuerte porque la línea de tiempo encadena avisos de 1 a 3 s sin pausa; en juego son mucho más esporádicos.

## Pruebas

`TOT-AUD-CLIPS`, `TOT-AUD-AVISOS`, `TOT-AUD-VOCES`, `TOT-AUD-EVENTOS`, `TOT-AUD-MEZCLA` (5 de 5 OK).
Distinción de avisos: coseno de espectros en 32 bandas ≤ 0,80 **o** razón de centroides ≥ 1,35, incluida la bocina del tren.
El detalle par por par queda en `Logs/audio_total/avisos.txt`.

`TOT-AUD-EVENTOS` prueba la traducción evento → sonido; **no** prueba que cada línea de enganche se ejecute en una partida.

## Sin verificar / pendiente

- No se escuchó ni se grabó en juego (contenedor sin dispositivo de audio): falta una pasada de oído y el video.
- El aviso del huracán dura `SegundosDeAviso = 1,8 s` en `Huracan.cs`, menos que los 3 s de R10 para ambiente. Es regla de juego de
  otro módulo; no se tocó.
- El tornado no tiene fase de aviso: se avisa por distancia (desde 2 radios). Con la cámara ya dentro del radio no suena el aviso.
