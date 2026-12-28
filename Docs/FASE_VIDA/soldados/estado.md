# Estado — Vida: soldados

## Hecho y verificado
- Familia **apoyo** (SOL-01..06): 6/6 en Play (`play.tsv`), en edición todas las `VIDA-SOL-*` en verde, `conteo.txt` = 6.
- Video: `video/tanda0_apoyo.mp4`.

## Límites de lo verificado (dicho de frente)
- El patinaje (≤10 %) se mide en la **caminata a velocidad pareja**; las transiciones caminar/correr y la carrera no se miden, y ahí puede haber un resbalón breve.
- El patinaje y los pies se leen al final de `LateUpdate` (la pose dibujada). No cuentan los cuadros en que el cuerpo gira más de 2°: al medir así
  apoyo-01 daba 14 % y el 82 % de ese valor salía de 2 cuadros con el cuerpo girando 11°; sin ellos, 2,5 % (traza `p-desl3`).
- El giro máximo (≤20°/cuadro) se cumple porque un limitador frena las articulaciones; en cambios bruscos la pose llega con 1–3 cuadros de retraso.
- Las arenas de prueba son escenarios chicos con maniquíes que no responden.
- Todavía **sin hacer**: atlas, revisión ciega, rendimiento con 100, integración en campaña/Dominio, escena cuartel.

## Cómo retomar
1. `bash Tools/Linux/instalar_unity.sh` y `git lfs pull`; primera importación: `Tools/Linux/unity_cola.sh import -nographics -quit`.
2. Edición: `Tools/Linux/unity_cola.sh x -nographics -executeMethod SP.EditorTools.ChecksCoherencia.CorrerTodos -coh VIDA-SOL -escribirConteo`.
3. Play: `Tools/Linux/vida_soldados_play.sh etiqueta <familia>` (video en `/opt/spvida/out/`).
4. Diseño en `familias.md`; guía para autores en `guia_autor.md`; enganches en `enganches.md`.

## Cierre por unificación (27/12, noche UTC-3)
La sesión principal (`session_017qTinK6u6tXSCAgyHRizLr`) informó que el usuario pidió unificar y usar los soldados del comienzo. Se cierra la regresión en
curso y no se abre trabajo nuevo (ni atlas, revisión ciega, rendimiento con 100, prueba de integración o portón). No se borró nada.
La unificación la coordina `session_017qTinJPYCNwHM1SZSHo6Gm`.

### Reutilizable
- **Conducta:** 60 clases `Soldado_*` (`SoldadoVida : IConductaDeIA`) que se enganchan en `AiBrain.Conducta`, con `ArmaDeTropa`, `ObrasDeTropa` y sus
  hechos de arena (`Controlador/`).
- **Equipo colgado de huesos:** `Vista/Equipo.cs` + `Vista/Familias/`, sobre las mallas originales (`Resources/Soldados/Mesh_*`, la que dice cada ficha).
- **Animación y medición:** capa en `LateUpdate` (`Vista/Esqueletos/`, `CuerpoDeTropa`, `SoldadoVivo`), banco de Play `-bot vidasol` y pruebas `VIDA-SOL-*`.

### Para no cambiar proporciones
- El único sitio que escala huesos es `RigHumano.Proporcionar` (llamado desde el constructor de `CuerpoDeTropa`). Sin esa llamada queda el cuerpo original.
  **Ese cambio no está hecho ni probado.**
- Al quitarlo hay que revisar la posición del equipo, la marcha (pies) y `VIDA-SOL-DISTINTOS`/`CATALOGO`, que hoy exigen proporciones distintas.

### Sin verificar
- `RepartoEnNivel` (integración, apagada de fábrica) nunca se probó en una partida.

### Regresión de edición (60 tipos, `reg-edicion`)
- En verde: ARENA 60/60, DISTINTOS 60/60, ANIM, CATALOGO, CLASES, CONTROL, MVC, POOL, CONTEO.
- **Fallan:** ARENA-CRUZ, 1 de 3540 (el hecho de `apoyo-06` también lo cumple `mando-06`); COSTO, 64 materiales compartidos (tope 32).
- **Regresión de Play (60 tipos, mismo código):** 59 OK en `play.tsv`; falla SOL-02 (un pie −9,3 cm). `conteo.txt`: distintos=60, verificados=59.
  El video de esa corrida no se revisó a ojo. La meta del plan no está cerrada: faltan integración probada, rendimiento, atlas/video finales y portón.
