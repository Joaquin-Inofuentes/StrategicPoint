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

## Cierre (2/1)
- Nueve gigantes: de 26.789 a 16.354 líneas en la clase principal. Terminados: tutorial, vehículos, sonido (2), proyectiles,
  cámara. A medias: OperacionDirector (8.126), AiBrain (3.225), PlayerInputDriver (3.001). Siguen con la misma receta.
- Canales: audio y analytics en 0 directas; vfx en 8, a propósito. Fuera del canal: 25 `GenericSfx.Get` y 35 `GainFor`.
- Control final (rama claude/f5-control): campaña 12/12, táctil 10/10, Dominio táctil 0 fallas, 200 tipos, TOT-VFX-COSTO 4/4.
- Dos errores de la versión web que ya estaban publicados, arreglados acá:
  1. `AudioClip.GetData` de Unity: un mono recién cargado puede figurar como estéreo y escribir el doble de lo pedido (borra
     memoria ajena: RankException, IndexOutOfRange o "null function"). Siempre leer por `LecturaDeMuestras`.
  2. La tecla U usaba `HttpClient`, que cuelga la página. En web todo pedido de red va por `UnityWebRequest` (`EnvioDeReporte`).
- Publicado 2/1 00:23 (BA): itch #3036975, código 90c965ee8. Coherencia con los audios importados para WebGL da 3 rojas falsas
  (F4-H-PESO, SON-NIVELES, TOT-AUD-AVISOS): correr esas en plataforma Linux.
- El PDF no afirma: MVC/SOLID logrado en todo, menor acoplamiento, mejor rendimiento, menos líneas ni tokens exactos. Dice "mismos
  resultados en pruebas y recorridos", no "comportamiento idéntico".

## Hecho: piloto de la Etapa 2 (TutorialManager, rama claude/f5-tutorial)
- Antes: 1 tipo, 2.291 líneas (2 partial). Después: fachada 304 y 16 tipos de 29 a 296, sin partial,
  profundidad máxima 2.
- Método: `Tools/Fase5/mover.py` + `Docs/FASE_5/pilotos/tutorial.tsv` (98 rangos, 1.880 líneas; `--verificar` los compara).
  Orden: escribir los esqueletos con marcas `//@mover nombre`, correr el script, retocar la fachada a mano, compilar.
- Para los demás gigantes (receta, profundidad 2):
  1. Estado compartido en una clase `...Estado`. Una base `...Contexto` abstracta recibe la fachada y `//@accesos e`
     genera los accesos con el mismo nombre. En la base solo va lo que usan casi todas las partes (estado, fachada,
     ayudas mínimas); nada de partes.
  2. Cada parte es `sealed`, hereda solo de `Contexto` y recibe por constructor las partes que usa. En su esqueleto van
     el campo, el constructor y una marca `//@accesos campo Parte.cs` por parte usada: mover.py genera un reenvío
     privado con el mismo nombre y firma por cada método que de verdad usa (lo movido no cambia). Si el método es
     estático reenvía a la clase y no hace falta inyectar nada.
  3. Los métodos que otra parte llama tienen que ser `internal` en el plan (sustitución `@internal`); mover.py solo ve
     métodos `internal` con la firma en una línea. No reenvía propiedades, campos ni genéricos: si hacen falta,
     escribirlos a mano.
  4. Una clase `...Partes` (solo la usa la fachada) arma todo, de las que no dependen de nadie a las demás. Nunca pasarla
     a una parte. Ciclos: el tutorial no tuvo; si aparece uno, una interfaz chica o un delegado puesto después de
     construir, y anotarlo.
  5. `mover.py PLAN.tsv` (mueve y genera), `--verificar`, `--acoplamiento SALIDA.tsv`; `--reenvios A.cs ...` expande
     marcas en archivos ya divididos. El filtro de uso es por texto: si un nombre coincide con otra cosa, revisar.
  6. Medida de acoplamiento: el TSV de reenvíos. Tutorial: 70 en 13 partes
     (`Docs/FASE_5/pilotos/tutorial_acoplamiento.tsv`). No cuenta el estado compartido.
  Un bloque largo de datos se parte en un método por elemento y no suma "métodos largos".
- N1 contra un commit anterior a la división marca "firmas" por cada `declara X : Base` que cambia: revisar que sean
  solo esas.
- N2 de la profundidad 2: suite exit 0, táctil 10/10 con 0 fallas y coherencia `-rapida` (793 OK, 16 rojas, 38 lentas
  salteadas). Fuera de la lista conocida: MIL-PRE-COSTO, VIDA-ZOM-COSTO y TOT-AMB-COSTO-OLEADA (tiempos de la máquina)
  y TOT-HIS-CAMPANA (pide JugarCampana). El autoplay completo no se repitió.
- Visto y no tocado: `TutorialManagerPractica.UltimoErrorDeMiraGrados` es una copia muerta (la que se escribe es la de
  `TutorialManager`).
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

## Hecho: audio (AudioDirector y GenericSfx, rama claude/f5-audio)
- AudioDirector: fachada de 396 líneas de archivo, 4 clases estáticas (ganancia, nivel, curvas, reloj) y estado,
  Contexto, Partes y 3 partes sealed (piscina, oyente, voces). GenericSfx: fachada con las cachés (251), catálogo,
  síntesis y horneado. Plan `pilotos/audio.tsv` (20 rangos, 1.021 líneas, idénticas); 18 reenvíos (`audio_acoplamiento.tsv`).
- Firmas: `GrupoDeVoz` pasa de privado a `internal`; `Suena.Tono2D(SfxKind...)` y `Suena.Aviso2D` son nuevos.
- Bug065 (SfxKind.Revive): el switch quedó en `GenericSfxCatalogo.cs`; el filtro lo exceptúa igual que a `GenericSfx.cs`.
- Fuera del canal quedan 25 `GenericSfx.Get` y 35 `AudioDirector.GainFor`: fuentes propias en lazo o con volumen por
  cuadro (ambiente, vehículos, helicóptero, música, lazos), caché de clips de cada modo (zombis, olas, Moba, Secuencia),
  `PlayFlat` con tono (rachas, bajas) y galería de sonidos. Sacarlos pide que el canal entregue clips y ganancias o
  administre esas fuentes.
- `SON-CANAL-SINMEMORIA`: 300 pedidos de disparo, paso e impacto, 0 B. Mide en Edit mode, hasta antes de `Play()`.
  Visto y no tocado (por lectura, sin medir): en Play, `Registrar` y `Subtitulos.Anunciar` leen `clip.name`.
- Verificación: `porton.sh f5-audio --rapido`: suite OK, 810 de coherencia, 13 rojas: las 12 conocidas y
  TOT-HIS-CAMPANA (pide JugarCampana). 38 lentas salteadas. Sin escucha manual ni build.

## Hecho: Vehicle (rama claude/f5-vehiculo)
- Antes 1.134 líneas en un tipo. Después: fachada 336, `VehicleContexto`, `VehiclePartes` y 7 partes sealed de 53 a 249.
  Plan `pilotos/vehiculo.tsv` (24 rangos, 821 líneas, idénticas); 8 reenvíos (`vehiculo_acoplamiento.tsv`).
- Aquí NO hay clase de estado: `ReservaDeVehiculos` restaura por reflexión los campos del `MonoBehaviour`, así que el
  estado sigue en la fachada (campos `internal`, `private set` pasó a `internal set`). Un primer intento con
  `VehicleEstado` dejó `UNI-RESERVA-02` en rojo. Antes de sacar estado de un tipo, ver si lo fotografía `FotoDeSoldado`.
- `mover.py //@accesos e` genera líneas falsas con campos inicializados con `new Dictionary<A, B>()`, y solo expande
  la marca en archivos que son destino del plan.
- N1 contra 9705eb721: la guardia marca `VehicleEstado.cs.meta` (nació y se borró dentro de la rama); el resto OK.
- Verificación: `porton.sh f5-vehiculo --rapido`: suite OK, 810 de coherencia, 13 rojas (las 12 conocidas y
  TOT-HIS-CAMPANA). Táctil 10/10, 0 fallas.

## Hecho: Projectile y CameraRig (rama claude/f5-proyectil)
- Projectile: 1.339 líneas -> fachada 318, `ProjectileContexto`, `ProjectilePartes`, Trazadora, Vuelo, Mundo y Soldados
  (sealed, de 101 a 249), Explosion y EfectosExplosion (estáticas). Plan `pilotos/proyectil.tsv` (30 rangos, 1.026
  líneas, idénticas); 12 reenvíos (`proyectil_acoplamiento.tsv`).
- CameraRig: 1.117 -> fachada 394, `CameraRigContexto`, `CameraRigPartes` y 5 partes sealed de 123 a 252 (Vista, Paneo,
  Cuadro, Seguimiento, Transicion). Plan `pilotos/camara.tsv` (47 rangos, 736 líneas, idénticas); 9 reenvíos.
- Estado en la fachada en los dos; las partes se arman una vez por instancia (al despertar o en el primer uso). Los
  campos serializados privados se leen por propiedades `internal` (hacerlos `internal` cambia la firma en cambios.py).
- Pruebas nuevas (`Editor/ChecksDelProyectil.cs`, `ChecksDeLaCamara.cs`), 0 B antes y después:
  `PROY-SINMEMORIA` 64 disparos x 200 cuadros, mediana 26,7 ms -> 27,2 ms (+2 %, corridas sueltas hasta +6 %);
  `CAM-SINMEMORIA` 2.000 cuadros, a pie 7,4 -> 7,5 ms y táctica 1,91 -> 1,97 ms (muy ruidoso).
- N1 de Projectile marca 11 "firmas": el struct privado `EfectoPendiente` cambió de dueño. CameraRig: firmas iguales.
- Verificación: `porton.sh f5-proyectil --rapido`: suite OK, 812 de coherencia, 14 rojas: las 12 conocidas,
  TOT-HIS-CAMPANA (pide JugarCampana) y VIDA-ZOM-COSTO (tiempo de esta máquina). Táctil: 10/10, 0 fallas. Sin build.
- Visto y no tocado: `Projectile.ChocoContraElMundo` y `SpawnSangre` no los llama nadie (quedaron en Mundo y Soldados).

## Hecho: canal de efectos (Etapa 4, rama claude/f5-efectos)
- Catálogo y fachada `Dibuja.*` en `Mensajeria/EventosDeEfectos.cs`; un suscriptor: `Efectos/Canal/SuscriptorDeEfectos.cs`.
  No se llama `Efecto` porque `AtaqueZombi.Efecto` e `InteractuableMil.Efecto` la taparían.
- Directas vfx: 205 → 25; con las pendientes de abajo ya pasadas, 8. Script: `Tools/Fase5/efectos_al_bus.py` (en tipos de más de 300 líneas escribe `SP.Mensajeria.Dibuja`).
- Directas a propósito (8): `SelectionRingFx.Spawn` (7) y `OrderMarkerFx.SpawnPlan` (1), devuelven un objeto que se sigue usando.
- Pasadas después (17, otra sesión las tenía abiertas): `Projectile.cs` 5, `PlayerInputDriver.cs` 1, `OperacionDirector.*` 11.
  Pasar el script con esos archivos como argumentos.
- Código nuevo: pedir efectos por `Dibuja.*`.
- `VFX-CANAL-SINMEMORIA`: 7 clases de pedido, 0 B (Edit mode, sin dibujar: mide el canal, no el efecto).
- Como en audio, una excepción dentro del efecto ahora la atrapa y registra el bus; no sube al que pidió.
- Verificación: `porton.sh f5-efectos --rapido`: suite OK, 811 de coherencia, 14 rojas: las 12 conocidas, TOT-HIS-CAMPANA y
  UNI-TIPO-JUGADO; esta quedó verde al rejugar los tipos (`tipos_jugados.tsv`, 200 OK). Sin prueba visual manual ni build.

## En parte: AiBrain, rebanadas 1 y 2 (rama claude/f5-ia)
- Salen cobertura, repliegue, vista, blancos y terreno: `AiContexto`, `AiPartes` y 7 partes sealed (de 77 a 229 líneas).
  Planes `pilotos/ia.tsv` (base 36573fea) e `ia_2.tsv` (base b4ca50b7): 916 líneas movidas; 5 reenvíos (`ia_acoplamiento.tsv`).
- El estado sigue en la fachada (`ReservaDeSoldados` lo restaura); el campo `partes` lleva `[SeConserva]`.
  Los serializados privados se leen por propiedades `internal`.
- `IA-COSTO` (`Editor/ChecksDeLaIA.cs`, 16 soldados x 300 cuadros): 0 B y unos 40 ms antes y después. Mide, no falla.
- Trinquete en rojo: `capas_violaciones` 187, tope 184. En `Ai/`, de 31 referencias en 10 archivos a 34 en 14 (las partes
  repiten el `using` heredado). Lo anota el coordinador; no se reescribieron referencias para bajarlo.
- Quedan en AiBrain: órdenes y seguimiento, navegación, granadas, disparo, vehículos, revivir y `Tick` (más de 500 líneas).
- Visto y no tocado: `IssueMoveOrder` repite `target = null`.

## Pruebas re-apuntadas
- H2 (máscara de `OverlapSphereNonAlloc`) y "Las muertes por explosion llaman al ragdoll": de `Combat/Projectile.cs` a
  `Combat/ProjectileExplosion.cs`.
- F6-T-TEXTOS: lee todos los `Tutorial/TutorialManager*.cs` (antes dos archivos).
- Permiso de `Estabilizado = true`: `TutorialManager.cs` pasa a `TutorialManagerPasosRadial.cs`.
- `cambios.py`: fusionar un partial ya no cuenta como diferencia de firma.
- TOT-CARGA-POR-LA-CARGA: carga_tiempo y sus datos se buscan ahora en `Metricas/SuscriptorDeAnalytics.cs` (antes en
  `LoadingScreenController.cs`, donde se exige la llamada `Estadisticas.CargaTiempo`).
- I1/#84 (caja de suministros): busca `Dibuja.Brillo.Spawn` (antes `SparkleBurstFx.Spawn`).

## Lista difícil
- Vacía.
