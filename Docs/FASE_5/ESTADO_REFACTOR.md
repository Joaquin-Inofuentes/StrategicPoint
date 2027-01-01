# Estado de la fase 5

## Hecho: Etapa 0 (cimientos)
- Base: commit 8ccd70045 (código publicado, itch 3015685). No depender de la etiqueta `refactor-base`: no se puede subir
  desde la nube. En un clon nuevo, antes de ranking.py o verificar.py: `git tag refactor-base 8ccd70045`.
- Pruebas en la base (portón final de la fase 4): 843 de coherencia y 254 de ChecksTotal. linea_base.tsv dice 765 y 150:
  quedó vieja y solo sirve de piso.
- Build publicado: 204,66 MiB, 18 archivos, datos 195.464.732 bytes (en itch.io; no hay copia aparte en el repo).
- Antes: `Docs/FASE_5/antes/` (metricas.json y rojas_conocidas.txt). No medido: fps, memoria, basura por cuadro,
  carga, build, compilación, tokens.
- Scripts en `Tools/Fase5/`: metricas.py, tipos.py, cambios.py, trinquete.py
  (+umbrales.json, recalibrados por tipo), verificar.py, mapa_pruebas.py, ranking.py.
- `porton.sh` corre el trinquete. N1 tarda ~1 min (compilación por Roslyn, ya probada acá: 0 errores).
- Abrir Unity reescribe UniversalRenderPipelineGlobalSettings.asset: devolverlo con `git checkout` (la guardia lo marca).
- `Docs/FASE_5/mapa_pruebas.tsv` y `ranking.tsv`. Reglas: `REGLAS_REFACTOR.md`.

## Hecho: Etapa 1 (canales de analytics y audio, rama claude/f5-bus)
- Catálogos en `Scripts/Mensajeria/` (`Suena.*` y `Estadisticas.*`); un suscriptor por canal:
  `Sonido/Canal/SuscriptorDeAudio.cs` y `Metricas/SuscriptorDeAnalytics.cs`.
- Directas: audio 242 → 5 (quedan en `Tutorial/`, lo tiene otra sesión); analytics 12 → 0.
- Código nuevo: pedir sonidos y métricas solo por esas dos fachadas.
- Pendiente: `GenericSfx.Get` y `AudioDirector.GainFor` siguen usándose fuera del canal para armar clip y volumen.

## Sigue
- El usuario decidió que primero va la fase de celular. La Etapa 1 la retoma otra sesión con estas reglas: bus de analytics y luego de sonido.

## Pruebas re-apuntadas
- TOT-CARGA-POR-LA-CARGA: carga_tiempo y sus datos se buscan ahora en `Metricas/SuscriptorDeAnalytics.cs` (antes en
  `LoadingScreenController.cs`, donde se exige la llamada `Estadisticas.CargaTiempo`).

## Lista difícil
- Vacía.
