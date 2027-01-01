# Música

**Resumen:** música sinfónica nueva con intro, loop y final; nadie la escuchó todavía dentro del juego.

## Qué suena y cómo cambiarlo

Carpeta: `Assets/_Project/Resources/Audio/Usuario/`. Cada tema son tres archivos (`-intro`, `-loop`, `-final`).

| Lugar | Tema | Cómo cambiarlo |
|---|---|---|
| Menú principal | Menu 1, Horizonte Sereno | Pisar `menu1-*.ogg` |
| Selector de modo, mapa o nivel | El mismo del menú (no tiene propio) | Agregar `selector1-*.ogg` |
| Historia antes de la misión y cinemáticas de apertura | Accion 2, Paso Sigiloso (elegido por pizzicato y fagot) | Pisar `introduccion1-*.ogg` |
| Misión sin combate (alternan) | Calma 1, Polvo de Estrellas · Calma 2, Jardín Dormido | Pisar `calma1-*` o `calma2-*` |
| Combate y secuencias (alternan) | Accion 1, El Guardián · Accion 4, Llanura al Galope · Accion 5, Pulso Urbano | Pisar `accion1-*`, `accion2-*` o `accion3-*` |

Un archivo suelto con el nombre del lugar (`calma.mp3`) reemplaza a todos los temas de ese lugar. Victoria y tensión final no cambiaron.

**Quedaron afuera por peso:** Menu 2 (Umbral de Nieve, 201 s), Calma 3 (Río Lento, 209 s) y Accion 3 (Marcha de Ceniza, 129 s).

## Combate (bug #144)

Estaba apagada porque bastaba con que un enemigo te viera o persiguiera. Ahora la acción entra con **3 tiros que pegan en 5 s**, entre bandos, a menos de 15 m de la cámara. Dura 15 s como mínimo y se va tras 10 s sin golpes. La emboscada y la extracción la fuerzan como antes.

## Peso (estimado, falta armar el build)

| | Bytes |
|---|---|
| Build publicado | 195.464.732 |
| Sale la música vieja (682,6 s a 12.000) | −8.190.600 |
| Loops nuevos (704,1 s a 12.000) | +8.448.840 |
| Intros y finales (154,3 s a 12.000) | +1.852.080 |
| **Estimado** | **197.575.052** (saldo 2.424.948) |

Los intros y finales van a 96 kbps por el cambio de `ffmpeg_web` que hizo la coordinación en `claude/fase6` (no está en esta rama).

## Medido sobre los archivos

- Nivel: loops entre −22,9 y −22,7 LUFS; intros entre −28,2 y −25,8; finales entre −24,1 y −21,4. Pico máximo −6,4 dB.
- Volumen en el juego: 0,5 por el control Música.
- Unión loop con loop: sin salto (la diferencia entre muestras es menor que la normal de la onda).
- Unión intro con loop: las intros terminan en cero y los loops no arrancan ahí (escalón de 1,3 a 4,8 veces lo normal, el mayor en `introduccion1`). El reproductor lo tapa con una rampa de 25 ms solo en esa unión; en la web no está probado.

En Play en el Editor (sin parlantes) se vio la secuencia intro, loop, cruce a combate, final y silencio, y el loop de Calma 2 dio dos vueltas a tiempo.

## Cómo funciona

`ControladorDeMusica` (C# puro) decide y publica `MusicaPedidaEvent` en el `EventBus`; `VistaDeMusica` reproduce. El loop alterna dos fuentes programadas a la muestra. Los temas se decodifican al usarse y se liberan al salir; en el navegador ocupan hasta unos 100 MB mientras se cruzan dos. Prueba: `F4-H-MUSICA`.

## Falta

- Escucharlo, sobre todo en el navegador (empalme y demora al cargar un tema).
- Que digas si te gusta el estilo.
