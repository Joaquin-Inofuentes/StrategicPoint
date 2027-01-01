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

## Sigue (auditoría 2, 1/1)
1. mover.py con reenvíos entre partes y piloto corregido a profundidad 2; después AudioDirector, que cierra el bus de sonido.
2. PlayerInputDriver: solo Radial y Vehiculo, cada rebanada unida por separado.
3. Vehicle o PlayerInputDriver Rts, según el cupo. Fuera: OperacionDirector y AiBrain.
- Corte: no abrir sesión si no queda su costo más 25 %; al 60 % del tiempo sin compilar, o tras dos arreglos fallidos, se descarta.
- El PDF no afirma: MVC/SOLID logrado en todo, menor acoplamiento, mejor rendimiento, menos líneas ni tokens exactos. Dice "mismos
  resultados en pruebas y recorridos", no "comportamiento idéntico".

## Hecho: piloto de la Etapa 2 (TutorialManager, rama claude/f5-tutorial)
- Antes: 1 tipo, 2.291 líneas (2 partial). Después: fachada 306 y 15 tipos de 75 a 282, sin partial.
- Método: `Tools/Fase5/mover.py` + `Docs/FASE_5/pilotos/tutorial.tsv` (98 rangos, 1.880 líneas; `--verificar` los compara).
  Orden: escribir los esqueletos con marcas `//@mover nombre`, correr el script, retocar la fachada a mano, compilar.
- Para los demás gigantes: el estado compartido va a una clase `...Estado`; una base `...Contexto` recibe la fachada y
  `//@accesos e` genera los accesos con el mismo nombre (lo movido no cambia). Con `@protected` los métodos pasan a la
  base. Las partes se encadenan por herencia (Contexto > Consultas > Practica > Olas > Presentacion): es el precio de
  mover sin reescribir. Un bloque largo de datos se parte en un método por elemento y no suma "métodos largos".
- Antes de dividir: `grep` del nombre del archivo en las pruebas (varias leen el código fuente).
- N2: coherencia `-rapida` (38 lentas salteadas), suite headless exit 0, táctil 10/10 con 0 fallas, JugarTutoriales sin
  fallas. Además, el autoplay del tutorial completo (36 pasos): 35 bien y `fps` en timeout, igual en 69e38e25.
- Rojas fuera de la lista conocida, las tres también rojas en 69e38e25: MIL-PRE-COSTO y VIDA-ZOM-COSTO (tiempos de
  esta máquina) y TOT-HIS-CAMPANA (pide correr JugarCampana).
- Costo: sesión de unos 100 min para 1.880 líneas. Dividir y compilar, unos 30 min (incluye escribir mover.py, que ya
  no se repite); el resto es Unity (instalar 15, N2 40, comparar el tutorial completo 15). Tokens: la sesión no los
  informa; estimación gruesa, 100 a 130 mil por cada 1.000 líneas movidas, sin contar relecturas de caché.
- Extrapolado: un gigante de 2.000 a 3.000 líneas entra en una sesión de 2 a 3 h. PlayerInputDriver y OperacionDirector
  tienen más estado y llamadas cruzadas que el tutorial (que es casi todo datos): contar de más, un gigante por sesión.

## Hecho: Etapa 1 (canales de analytics y audio, rama claude/f5-bus)
- Catálogos en `Scripts/Mensajeria/` (`Suena.*` y `Estadisticas.*`); un suscriptor por canal:
  `Sonido/Canal/SuscriptorDeAudio.cs` y `Metricas/SuscriptorDeAnalytics.cs`.
- Directas: audio 242 → 5 (quedan en `Tutorial/`, lo tiene otra sesión); analytics 12 → 0.
- Código nuevo: pedir sonidos y métricas solo por esas dos fachadas.
- Pendiente: `GenericSfx.Get` y `AudioDirector.GainFor` siguen usándose fuera del canal para armar clip y volumen.

## Pruebas re-apuntadas
- F6-T-TEXTOS: lee todos los `Tutorial/TutorialManager*.cs` (antes dos archivos).
- Permiso de `Estabilizado = true`: `TutorialManager.cs` pasa a `TutorialManagerPasosRadial.cs`.
- `cambios.py`: fusionar un partial ya no cuenta como diferencia de firma.
- TOT-CARGA-POR-LA-CARGA: carga_tiempo y sus datos se buscan ahora en `Metricas/SuscriptorDeAnalytics.cs` (antes en
  `LoadingScreenController.cs`, donde se exige la llamada `Estadisticas.CargaTiempo`).

## Lista difícil
- Vacía.
