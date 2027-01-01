# Fase 5: plan de Fable (31/12), sin haber leído código

El usuario pidió: "preguntale a fable alto... y hacé lo que diga él". Este plan manda sobre Docs/PEDIDO_FASE_5.md si difieren. Los números son estimaciones a calibrar en la Etapa 2.

## Alcance
- "MVC y SOLID en todo" no entra. Se redefine: (a) reglas automáticas que impiden empeorar todo el código, (b) reestructurar solo los puntos calientes, (c) cuatro canales por bus (analytics, sonido, efectos visuales, red). El PDF declara el % cubierto; no afirma "todo".
- Los archivos de 300 a 600 líneas quedan fuera.
- **Con lo que queda del límite de esta semana: solo Etapa 0 y, si hay margen, Etapa 1.** Los archivos gigantes arrancan con el límite renovado (4/1 10:00 BA): el lobby recién publicado puede pedir arreglos urgentes. Reservar siempre ~25 % para verificación, PDF y arreglos.

## Etapas (cada una termina unida, en verde y publicable)
0. **Cimientos** (Sonnet, 1 sesión, ~3-6 M): etiqueta `refactor-base` y guardar el build publicado; script de métricas sin IA → JSON (el PDF sale de ahí); prueba trinquete con umbrales = base que solo bajan (líneas por archivo: >300 no crece, nuevo ≤300; singletons; búsquedas en escena; audio/analytics/VFX/red directos; capas M/V/C); mapa prueba→archivo y las 12 rojas congeladas por nombre; script de verificación rápida (salida ≤20 líneas); `REGLAS_REFACTOR.md` (≤80 líneas) y `ESTADO_REFACTOR.md` (≤40); ranking de los >600 por tamaño × frecuencia de cambios × dependientes. Auditoría Fable 1: solo reglas y ranking.
1. **Bus: analytics y luego sonido.** Sonnet define el catálogo (un archivo por canal, eventos struct sin asignaciones) y migra 3 ejemplos; Haiku aplica al resto. Un suscriptor por canal; en caminos calientes, agrupa o limita.
1b. (Haiku, en paralelo) Código muerto: `using` sin uso, privados sin uso, clases sin referencias en código, por GUID ni por nombre. Cachear búsquedas solo dentro de Update y bucles.
2. **Piloto:** un gigante con pocos dependientes (probablemente TutorialManager). Medir costo por línea y recalcular. Auditoría Fable 2: estadísticas del diff y lista de clases nuevas.
3. **Gigantes, de a uno:** director de operación → AiBrain → Projectile (medir rendimiento) → PlayerInputDriver (3-4 sub-tandas) → Vehicle. "Hecho": el MonoBehaviour queda como fachada ≤400 líneas con mismo nombre, archivo, GUID, campos serializados y miembros públicos; la lógica en clases C# planas ≤300 por constructor; cero singletons ni búsquedas nuevas.
4. Efectos visuales al bus (receta de sonido, Haiku).
5. Resto de >600 por ranking, hasta donde alcance.
6. Red: solo la frontera (eventos de dominio + adaptador); no rearmar el netcode. Exige prueba manual con 2 clientes.
- Cierre: verificación completa y PDF. Auditoría Fable 3: cada afirmación del PDF sale del JSON.

## No hacer
asmdef; contenedor de inyección; quitar singletons en masa; renombrar o mover MonoBehaviour/ScriptableObject, campos serializados o namespaces serializados; tocar escenas o prefabs; mezclar arreglos o cambios de comportamiento con refactor; arreglar las 12 rojas en tandas; pasar todo por el bus (solo los 4 canales); borrar o aflojar pruebas; contar `partial` como SOLID; build web por tanda; leer el repo entero; sesiones largas; reescribir con IA lo que un script puede mover; formateo masivo (salvo un commit por herramienta con pruebas verdes); tocar código de terceros; refactorizar archivos de la fase en curso antes de publicarla.

## Tandas y sesiones
- Haiku: 8-12 archivos, diff ≤500 líneas. Sonnet >600: 2-4 archivos del mismo subsistema. Gigante: 1 archivo = 1 tanda.
- Rama corta (<3 h), unida en verde. Dos arreglos fallidos: descartar y anotar en "lista difícil".
- Sesión nueva por tanda, con los archivos exactos; contexto ≤120k; nadie explora.
- Máximo 2 Sonnet + 1 Haiku + 1 integrador liviano; archivos disjuntos; el catálogo de eventos lo edita solo el integrador.
- **Mover, no reescribir:** el modelo emite el plan de división (método → archivo) y un script mueve los rangos.

## Verificación barata
- N1 (cada commit): compilar scripts, trinquete, pruebas de inspección de lo tocado, guardia de diff (ningún .unity/.prefab/.asset modificado; ningún .meta cambiado o borrado).
- N2 (cada tanda unida, <15 min): EditMode del subsistema y pruebas de inspección.
- N3 (solo al cerrar etapa): suite completa y build web en segundo plano, leer solo el resumen; rojas ⊆ las 12 por nombre; tamaño y tiempos ±5 %; 10 min de prueba manual por modo (usuario). Publicar solo tras N3.
- Prueba que inspecciona un archivo movido: re-apuntar la ruta con la misma aserción y registrarlo para el PDF.

## Cortes seguros
Fin de etapa o de tanda unida. Al primer aviso más fuerte del límite no se abren tandas; la que está en vuelo se une si pasa N2 o se descarta.

## Métricas antes/después (por script)
Líneas, archivos, >300, >600, máximo, p90, top 20, métodos >60 líneas, partials repartidos; audio/analytics/VFX/red directos, uso del bus, tipos de evento, singletons, búsquedas (total y calientes), violaciones de capa; duplicación; pruebas (total, verdes, rojas por nombre, re-apuntadas, borradas = 0); tamaño y tiempo del build, carga, rendimiento; tokens por etapa y % de líneas reestructuradas.

## Correcciones de Fable a las estimaciones
Los 50 gigantes: 120-250 M de tokens (no 50-100) salvo moviendo por script. Los de >300: 250-500 M. Bus de sonido, analytics y efectos: 40-80 M en Haiku. Separar en MVC suma 3-8 % de líneas; la baja neta sale solo de código muerto y duplicado (meta: total ≤ base, -3 a -8 %).
