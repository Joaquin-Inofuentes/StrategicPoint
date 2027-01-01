# Estado de la fase 5

## Hecho: Etapa 0 (cimientos)
- Base: etiqueta `refactor-base` = 8ccd70045 (código publicado, itch 3015685). La etiqueta quedó solo local: el push de
  etiquetas da 403 en las sesiones en la nube. Para recrearla: `git tag refactor-base 8ccd70045`.
- Build publicado: 204,66 MiB, 18 archivos, datos 195.464.732 bytes (en itch.io; no hay copia aparte en el repo).
- Antes: `Docs/FASE_5/antes/` (metricas.json y rojas_conocidas.txt). No medido: fps, memoria, basura por cuadro,
  carga, build, compilación, tokens.
- Scripts en `Tools/Fase5/`: metricas.py, trinquete.py (+umbrales.json), verificar.py, mapa_pruebas.py, ranking.py.
- `porton.sh` corre el trinquete. N1 tarda ~1 min (compilación por Roslyn, ya probada acá: 0 errores).
- Abrir Unity reescribe UniversalRenderPipelineGlobalSettings.asset: devolverlo con `git checkout` (la guardia lo marca).
- `Docs/FASE_5/mapa_pruebas.tsv` y `ranking.tsv`. Reglas: `REGLAS_REFACTOR.md`.

## Sigue
- Auditoría Fable 1 (reglas y ranking). No empezar la Etapa 1 sin respuesta.
- Etapa 1: bus de analytics y luego de sonido.

## Pruebas re-apuntadas
- Ninguna.

## Lista difícil
- Vacía.
