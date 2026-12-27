# Grabar el video final (un comando)

```bash
bash Tools/Linux/instalar_unity.sh                                   # una vez por contenedor
git lfs pull -I "Assets/**,Packages/**,ProjectSettings/**" -X "Assets/Validacion~/**,My project.rar"
Tools/Linux/unity_cola.sh arranque -nographics -quit                 # importar (~6 min)
nohup Tools/Linux/grabar_todo.sh > /tmp/grabar.out 2>&1 &            # build + grabar + montar
```

Lanzarlo con `nohup` (o como tarea sin límite de tiempo): **el primer build en un contenedor nuevo compila shaders durante
1,5 a 3 horas**; los siguientes tardan unos 4 minutos. Una tarea en segundo plano con límite de 1 h lo corta.

Salida en `/opt/spbuild2/out/` (nada de esto va a git):

| Archivo | Qué es |
|---|---|
| `StrategicPoint_video_total.mp4` | todos los modos, con un cartel por modo, con sonido |
| `indice.tsv` | modo, inicio y fin dentro del video (s), resultado del bot |
| `logs_total.zip` | por modo: `<modo>.log` (eventos con tiempo de video) y `<modo>.player.log` |
| `<modo>.mp4` | el tramo suelto de cada modo |

Opciones: `--modos "n1 moba"` (regraba solo esos y vuelve a montar todo lo que haya), `--sin-build`, `--solo-montar`,
`--factor-tope 0.5` (topes a la mitad, para probar), `--salida DIR`.

## Cómo funciona

- El player graba solo si arranca con `-bot <modo> -video <archivo>` (`Assets/ZzGrabador/`). Sin esos argumentos no hace nada.
- Captura cuadro a cuadro a 12 fps y 960×540 (`Time.captureFramerate` + `AudioRenderer`): imagen, sonido y log quedan sincronizados.
- Cada modo usa su propio bot (Sal Negra, olas, MOBA, RTS, secuencias, clima, Dominio, bandera, tutorial). Los niveles 1 a 5
  usan `Piloto.Campana.cs`.
- Todo lo que el piloto fuerza (saltar una fase trabada, teletransportar) queda como `FORZADO` en el log y contado en el resultado.
- La campaña usa modo dios; `n1.sindios` es la pasada sin modo dios que pidió A01.
- El build de grabación usa solo OpenGL (`BuildGrabador.Linux`) y deja los ajustes del proyecto como estaban.

`TOPE` en el resultado significa que el modo seguía en juego cuando se cumplió su tiempo; no es un error.
