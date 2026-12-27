# Encargo de grabación (para las dueñas de cada modo)

El video final ("todos los modos, con sonido, sincronizado, y sus logs de consola con tiempos") se arma con un clip por modo.
Cada dueña graba **su** modo en el juego compilado, lo mira, arregla lo que falle y sube el clip. El coordinador monta todo.
Nadie había visto su modo en el ejecutable: esta es también la prueba de que funciona fuera del Editor.

## 1. Preparar

1. Traé la base que te indique el coordinador: `git fetch origin claude/coord-total && git merge --no-edit FETCH_HEAD` (Unity cerrado, sin stash).
2. Sonido: `apt-get install -y -qq pulseaudio pulseaudio-utils` (lo usa `Tools/Linux/piloto.sh` con un sink nulo).
3. Build de UNA sola API gráfica (el de dos APIs no termina en 2 horas):
   `XVFB=1 Tools/Linux/unity_cola.sh buildgl -quit -executeMethod SP.EditorTools.BuildGrabador.Linux -salida /opt/spbuild2/StrategicPoint.x86_64`
   Tarda unos 35 minutos la primera vez y pocos minutos las siguientes. **No corras otro Unity a la vez**: dos Editores agotan la
   memoria (15 GB) y el sistema mata procesos. Al terminar: `git status` y `git checkout -- <archivo>` de lo que el build haya tocado
   (`Assets/Settings/*`, `ProjectSettings/*`).

## 2. Grabar

`Tools/Linux/piloto.sh <modo> <tope> /opt/spbuild2 /opt/spbuild2/out`

- `<tope>` son segundos **de juego**. Con dibujo por software el reloj real va unas 4 a 5 veces más lento: 120 s de juego son ~9 minutos.
- Deja en `/opt/spbuild2/out/`: `<modo>.mp4` (video + audio), `<modo>.log` (eventos con tiempo de video y de juego) y `<modo>.player.log`.
- El piloto de cada modo está en `Assets/ZzGrabador/Grabador.cs` y `GrabadorModos.cs` (los escribió la sesión principal). Si tu modo no
  arranca, queda en negro, el bot no juega o cae en otra escena: arreglalo. En `GrabadorModos.cs` tocá **solo el bloque de tu modo**
  (lo editan varias sesiones). Un modo desconocido debe dar error, no caer en Operación.
- Opciones útiles: `-goaplog` (líneas `[GOAP]` durante la partida), `-conhistoria` (escenas de historia), `-ambclima no` (sin clima).

## 3. Mirar antes de subir

Sacá una hoja de cuadros (uno cada 2 s) y **mirala vos**:
`ffmpeg -loglevel error -i <modo>.mp4 -vf "fps=1/2,scale=320:-1,tile=6x5" -frames:v 9 hoja_%02d.jpg`

Tiene que verse: el modo correcto, el bot jugando (no parado), HUD legible, nada en negro ni congelado, y sonido (no silencio:
`ffmpeg -i <modo>.mp4 -af volumedetect -f null - 2>&1 | grep mean_volume`). En `<modo>.player.log` no puede haber excepciones.
Si algo está mal, arreglalo en tu módulo, recompilá (incremental) y regrabá.

## 4. Subir el clip

Los clips van por Git LFS a la rama `claude/video-final`, carpeta `Video/`, **no** a tu rama de código:

```
GIT_LFS_SKIP_SMUDGE=1 git fetch origin claude/video-final
GIT_LFS_SKIP_SMUDGE=1 git worktree add /opt/video_wt FETCH_HEAD -B video-final-local
cd /opt/video_wt && cp /opt/spbuild2/out/<modo>.mp4 /opt/spbuild2/out/<modo>.log /opt/spbuild2/out/<modo>.player.log Video/
printf '<modo>\t<inicio_s>\t<fin_s>\t<commit del build>\t<resultado del bot>\t<qué se ve>\n' >> Video/<modo>.tsv
git add Video && git commit -m "Video: <modo>"
git fetch origin claude/video-final && git merge --no-edit FETCH_HEAD   # otras sesiones suben a la vez; los archivos no se pisan
git push origin HEAD:claude/video-final                                 # si lo rechaza, repetí fetch + merge + push
```

- `<inicio_s>` y `<fin_s>`: el tramo de **60 a 90 segundos** que mejor muestra tu modo (va al montaje); el clip completo queda en la rama.
- Los arreglos de código van a tu rama de siempre, con portón en verde, y avisás al coordinador.
- Un mensaje corto al coordinador por modo: `grabado <modo>: <duración>, bot <ganó/perdió/llegó hasta…>, visto en hoja de cuadros: <ok o qué falla>`.

## 5. Reparto

| Sesión | Modos (`-bot`) y tope en segundos de juego |
|---|---|
| sub10 | `tutorial` 180 · `n1` 300 · `n3` 300 · `n4` 300 · `n5` 300 |
| sub20 | `n2` 360 (con la fase Resistir) · `dominio` 300 · `bruma` 240 |
| sub19 | `z1` `z2` `z3` `z4` 150 cada uno |
| sub03 | `z5` `z6` `z7` 150 cada uno · `zolas` 240 |
| sub11 | `moba` 360 |
| sub15 | `rts` 360 |
| sub13 | `bandera` (río) 240 · bandera en cantera 240 |
| sub16 | `moto` 330 · `lancha` 330 · `artillero` 330 |
| sub12 | `vias` 150 · `temporal` 180 |
| sub14 | `desfile` 150 · polígono 120 (si no tiene `-bot`, agregalo en tu bloque) |
| sub17 | `historia` 240 (con `-conhistoria`) |
| sub04 | recorrido del menú MODOS y CONFIGURACIONES > CONTENIDO 90 (agregá `-bot menu` en tu bloque) |

Límites del material, que el informe final va a repetir: dibujo por software (sin placa de video), 960×540 a 12 cuadros por segundo,
y el que juega es un piloto automático.

## Correcciones del 27/12 19:30 UTC (leer antes de subir)

1. **El log va como `<modo>.log.txt`**, no `.log`: el `.gitignore` del repositorio descarta `*.log` y el archivo no se sube aunque `git add Video` no avise. Copialo con ese nombre (`cp out/<modo>.log Video/<modo>.log.txt`) y comprobá con `git ls-files Video`.
2. **Pantalla virtual de 960x540**: si `Xvfb :55` ya estaba levantado a 1280x720, el player puede volver a ese tamaño y el video sale recortado (faltan la parte de arriba y la derecha del HUD). Cerrá ese Xvfb y dejá que `piloto.sh` (ya corregido en `claude/coord-total`) lo levante a 960x540, o levantalo a mano: `Xvfb :55 -screen 0 960x540x24`. Revisá en la hoja de cuadros que se vean el minimapa (arriba a la derecha) y el objetivo (arriba a la izquierda).
3. **Si tu sesión no puede empujar a `claude/video-final`**, dejá `Video/<modo>.mp4`, `Video/<modo>.log.txt` y `Video/<modo>.tsv` en tu propia rama; el coordinador los toma de ahí.
4. El sonido se graba aunque no haya pulseaudio (medido por sub19: -17 a -19 dB). Medilo igual con `ffmpeg -i <modo>.mp4 -af volumedetect -vn -f null -`.
