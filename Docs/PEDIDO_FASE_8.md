# Fase 8: correcciones de juego y RTS

## Cuándo
Después de la fase 7 (peso y arranque), para que su tabla antes/después mida solo el peso.

## Pedido (textual)
"Quitar voces de quintuple baja o quinta baja etc y voces de cambio de modo etc etc esos no tienen voces a lo sumo un sonido de placer o logro

Q la U funcione q no se trabe en produccion y tambien una copia usando el SQL de unity servicios con su event bus

en RTS quita las voces de nadie lefvanto etc. Alli solamente la unica voz es cuando das una orden de moverse o atacar
y en RTS deberia poder entrar
y despeja las WASD para moverse por el mapa y no uses textos o q el texto sea lo mas pequeño posible y muchos iconos claros simples de leer

Prueba q luchen 30 vs 30 y revisa q la IA no huya tanto q sea mas inteligente y se cubra con obtsaculos para disparar dame esa simulacion quiero ver como se hacen la guerra y ocupan y usan los obtsaculos para cubrirse y no moverse tanto cubirr y disparar y granads usan menos
y si doy para patrullar quiero ver las lineas de patrullaje y si mantengo CNTRL y doy varios clicks es una secuencia de ataque y o movimiento siempre como en red alert 2

y mis soldados se mueren demasiado pronto cuando les doy orden de moverse y hay enemigos cerca revisa y corrije

Cuando obrero construye quiero animacion de construccion y shader de construyendo y tiempo en segundos faltantes
y q el cursor cambie al apuntar para atacar, cubrir, entrar o moverse o patrullar y quiero ver listado de soldados q se estan creadnos segun cuartel o lugar y cuando lo selecicone un poco mas grande pero en prinicpio chiquito y lsitado simple scrolleable

y si es flancotirador quiero ver como apunta y dispara dessde lejos y el flanctoriador tiene mayor campo visual y se destaca por su gran rifle y su fuerte disparo suena y tiene shader en el suelo y cuando apunta al anemeigo en el enemigo aparece un radial cargandose hasta q dispara y lo mata de 1 tiro

ESC me sale del fullscreen solucionalo q no me salga del fullscreen corrijelo y se vea bien"

## Lista de control
1. Sin voces en rachas de bajas ni cambios de modo; como mucho un sonido de logro.
2. RTS: la única voz es al ordenar mover o atacar.
3. La "U" no se traba en producción. Copia de datos con el SQL de los servicios de Unity, con su event bus. (A confirmar con el usuario qué es la U y qué datos copiar.)
4. RTS: poder entrar (vehículos/edificios, a confirmar); WASD libres para mover el mapa; casi sin texto, iconos claros.
5. Batalla 30 contra 30: huyen menos, usan cobertura, se mueven poco, menos granadas. Entregar video de la simulación.
6. Patrulla con líneas visibles. Ctrl + varios clics encadena órdenes (como Red Alert 2).
7. Soldados que no mueran tan rápido al moverse con enemigos cerca.
8. Obrero: animación y shader de construcción, segundos restantes.
9. Cursor distinto para atacar, cubrir, entrar, mover y patrullar.
10. Lista de producción por cuartel: chica, simple, con desplazamiento, se agranda al seleccionar.
11. Francotirador: se ve apuntar de lejos, más visión, rifle grande, disparo fuerte, marca en el suelo, radial de carga sobre el enemigo, mata de un tiro.
12. ESC no debe sacar de pantalla completa. Límite: el navegador reserva ESC; dentro del marco de itch probablemente no se pueda bloquear. Alternativa: otra tecla para pausar y, si se sale, pausa con botón para volver.

MVC, SÓLID y event bus como en las fases anteriores. No aflojar pruebas.

## Aclaración del usuario sobre la "U" (reporte de bugs y pedidos)
"La U es para reportar un bug fijate q cuando lo pido se traba todo revisa por q. Si hace una request a una appscript de google para completar un sheet [...] y revisa q funcione bien"
"todo eso todo y tambien los pedidos de U fijate q cuando apretas U sale un cartel y alli ingresas un pedido y se registra son pedidos para luego implementarlos validalo testea y revisa q luego esos pedidos puedas leerlos son como comentarios para saber q merjorar y revisa q otros parametros necesitarias"

Análisis (lectura de código, sin probar en navegador):
- `SubidaDeBug` usa `HttpClient`, que Unity no admite en WebGL, y `ConfigureAwait(false)` (sin hilos en web). Causa probable
  de que no suba; usar `UnityWebRequest` con corrutina. En `SesionLog.MarcarBugInterno` hay trabajo síncrono pesado
  (PNG a resolución completa, JSON, archivos): candidato del trabón; medir.
- La hoja de reportes se puede leer (223 filas, la última del 15/12). El enlace lo tiene el usuario; no va al repo.
- La URL y el token del Apps Script están en el código de un repo público y dentro del build. No copiarlos a documentos.
  Cambiar el token requiere al usuario; agregar límites en el script.
- Columnas propuestas: Tipo (bug/pedido), Estado, Prioridad, Versión del build, Plataforma y navegador, Resolución,
  FPS y memoria, Commit que lo resuelve.
- Copia en servicios de Unity (estadísticas, progreso y pedidos), por event bus: analytics (consultable con SQL) y Cloud
  Save; confirmar límites antes de diseñar.

## Agregado: 30 iteraciones de peso
Textual: "Ok y en la fase 8 agrega treinta iteraciones para bajar el peso de la build final"

- 30 iteraciones, cada una un cambio concreto para bajar el peso de la build (total y arranque), medido antes y después.
- Registro en Docs/FASE_8/PESO_ITERACIONES.md: número, cambio, MB totales, MB de arranque, segundos al menú,
  resultado (queda o se descarta) y por qué.
- Se descarta lo que rompa pruebas o cambie visiblemente el juego (comparar fotos de todos los modos). No quitar
  contenido ni modos sin preguntar al usuario.
- Partida: los números finales de la fase 7. Entregar tabla antes/después al terminar.
