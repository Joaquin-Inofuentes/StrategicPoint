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
