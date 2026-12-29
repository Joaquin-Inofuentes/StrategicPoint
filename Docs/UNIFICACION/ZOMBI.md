# Modo zombi contra la campaña

Pedido: que el modo zombi tenga y funcione como la campaña, con los mismos soldados y el mismo MVC.

| Modo | Motor | Soldados |
|---|---|---|
| **Sal Negra** (7 capítulos), de a uno y en co-op | el de la campaña (`SalNegraDirector`) | los de la fábrica común |
| **Olas con tu escuadra** (4 mapas), de a uno y en co-op | el de la campaña (`HordaDirector`) | los de la fábrica común |
| Arenas clásicas de olas (3) | el viejo (`JuegoDeOlas`) | `SupervivienteZombi`, vestido con los modelos originales |
| La Plaga y el bestiario | piezas que usan los dos | no traen soldados |

## Sal Negra con tu escuadra

Menú → ZOMBIS → cualquier capítulo. Los puzles, los refugios, el guardado, las hordas y las cinemáticas son los de siempre (`NivelZombi` y sus capítulos);
cambia todo lo que está alrededor.

| Pieza | Qué hace |
|---|---|
| `SistemasDeCampana` | un prefab con las cámaras, el HUD, el mando, la pausa, el resultado y la simulación del Nivel 1. Se pone al cargar el capítulo. Se rehace con *SP → Campaña → Hornear sistemas* |
| `SalNegraDirector` | hereda de `DirectorDeNivelBase`, como los niveles 3 a 5: arma la escuadra, muestra el objetivo del puzle, pasa las cinemáticas y cierra con la pantalla de resultado |
| `SupervivienteZombi.Soldado` | el superviviente **es** un soldado: camina, tira, recarga y se levanta con el código de la campaña. Queda lo del capítulo: el rescate, lo que lleva en las manos y quién lo agarra |
| `Infectado.Soldado` | cada infectado lleva adentro un soldado rival que solo presta el blanco. Balas, granadas, cuchillo, compañeros y minimapa lo tratan como a cualquier enemigo |
| `MandoDeCompaneros` | tus tres compañeros pelean con la IA de la campaña y, cuando el puzle lo pide, ocupan el otro puesto, levantan caídos y entran al refugio con las órdenes de siempre |
| `CineZombi` | las cinemáticas, compartidas con el co-op viejo |

**Qué cambia para quien juega.** Cámara al hombro, táctica y primera persona; correr, saltar, agacharse; arsenal por clase, granadas y cuchillo; órdenes con [Q];
cambio de cuerpo; minimapa de cada capítulo. Inés es médica, Tano fusilero, Malena exploradora y Elías asalto.
La linterna pasa a [N] (en la campaña [F] es el cuchillo), [V] empuja o suelta lo que cargás, y el botiquín se abre donde está y cura a los que tenés al lado.

**Los caídos** siguen la regla de todos los modos (pedido del usuario): 10 s para levantarlos, con la cuenta a la vista, y después mueren de verdad. Cada caída
cuenta entera, sea la primera o la quinta, y el reloj espera mientras alguien los levanta. El que murió vuelve en el rescate del refugio o en el punto de control.
Si no queda nadie en pie, se vuelve al último punto de control. Antes el capítulo tenía su propia regla (45 s, la segunda vez la mitad, a la tercera muerte en el acto).
Las arenas clásicas de olas usan el mismo tiempo; ahí el que murió vuelve al terminar la ola, como siempre.

**Jugado en Play.** Un bot maneja a quien manejaría la persona y los otros tres van solos, sin protección:

| Capítulo | Tiempo | Infectados abatidos | Caídas | Derrotas |
|---|---|---|---|---|
| 1. Turno de noche | 151 s | 207 | 0 | 0 |
| 2. Cordón | 116 s | 159 | 0 | 0 |
| 3. El archivo | 142 s | 174 | 0 | 0 |
| 4. Vía muerta | 134 s | 182 | 0 | 0 |
| 5. Galería 9 | 76 s | 91 | 0 | 0 |
| 6. La cuenca | 181 s | 121 | 1 | 0 |
| 7. Compuertas | 162 s | 203 | 0 | 0 |

Es la última corrida de cada uno; en las anteriores hubo derrotas y trabas, que son las que llevaron a corregirlo. El bot ya no se teletransporta cuando se traba:
así se encontró que las rampas de los capítulos 3 y 7 no se podían subir a pie (`SAL-A-PIE-01`).

El bot apunta mejor que una persona y conoce los puzles: prueba que se termina, no que la dificultad esté bien. Además, con teclado simulado: saltar la
cinemática, abrir con [E], cambiar de cuerpo, caer y que un compañero te levante. Se repite con `PartidaDeSalNegra` (`-salnegra 1,2,3`, `-teclado`).

**En co-op** (partidas 1 a 7 de la sala) corre sobre la misma réplica que La Libreta: los soldados, los tiros y el auxilio los lleva `CoopDeCampana`; los puzles y los
infectados, la foto del capítulo que ya existía. En red no hay cinemáticas y la munición no se agota. Con dos procesos reales en esta máquina (no Photon), los siete capítulos se
jugaron **de punta a punta** sin forzar ningún objetivo. En los puzles de a dos el otro puesto lo cubre primero la IA (`SAL-AYUDANTE-01`): antes le tocaba siempre a
tu amigo y, si estaba en otra cosa, el capítulo no avanzaba. Falta probarlo entre dos computadoras.

Lo cuidan `SAL-SISTEMAS-01`, `SAL-ESCUADRA-01`, `SAL-CAIDA-01`, `SAL-MANDO-01`, `SAL-COMPANEROS-01`, `SAL-A-PIE-01`, `SAL-RED-01` y `SAL-MINIMAPA-01`.

## Olas con tu escuadra

Menú → ZOMBIS → SUPERVIVENCIA POR OLAS, columna izquierda. Corre en los cuatro mapas de la campaña. Para abrirlo directo: `-horda SC_Dominio`.

| Pieza | Qué hace |
|---|---|
| `CatalogoDeInfectados` | una fila por infectado: Salado, Corredor, Odre (revienta), Campanero (llama a más), Coloso (cada cinco olas), Anzuelo (arrastra con un cable) y Zancudo (salta encima) |
| `EnemigoInfectado` | un soldado enemigo con otro cuerpo, como el Fogonero: balas, granadas, cuchillo, aliados y minimapa lo tratan igual que a un rival |
| `PartidaDeHorda` | las reglas, sin escena ni reloj de Unity |
| `HordaDirector` | hereda de Dominio, como Captura la bandera: tienda, caídos de 10 s, órdenes, cambio de soldado, cámara y HUD |

No hizo falta la interfaz del paso Z1: como el infectado **es** un soldado, no hay que enseñarle a nadie a apuntarle.

Entre olas se recluta con créditos, y cada cuatro olas se suma un puesto con más cupo. No se gana: se pierde cuando no queda nadie en pie.

**Jugado en Play por el piloto, sin protección y reclutando:** cayó en la ola 15 a los 17 minutos en El Río (865 infectados). En otra versión del equilibrio,
más fácil, pasó 14 olas en 15 minutos en La Cantera y en El Cruce, y 25 en 40 minutos en El Valle, sin perder. Es un bot con puntería perfecta: no dice cómo le va a una persona.

Desde la ola 6 entra una **marea** que cambia cada cinco olas: niebla, más campaneros, bajas que pagan la mitad o infectados más duros.
Al que agarran no camina ni tira: lo suelta un compañero pegándole al infectado, o se cansa a los 5 segundos.

**En co-op:** partidas 410 a 413 de la sala, sobre la misma réplica que La Libreta y Puestos. Las cuatro arenas se jugaron con dos procesos en esta máquina: el invitado ve
lo mismo que el anfitrión (distancia mediana 0,01 m, como mucho faltó un cuerpo por un instante). La prueba juega unos minutos por arena, no una partida larga.

**Falta:** las barricadas de las arenas clásicas (acá hay torretas en la tienda). `JuegoZombi` queda solo para las pruebas viejas de red: se puede retirar con ellas.
