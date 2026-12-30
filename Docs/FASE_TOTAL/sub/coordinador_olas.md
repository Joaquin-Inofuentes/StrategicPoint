# Olas clásicas, La Plaga en olas y polígono con tu escuadra (coordinador, 30/12)

Pedido del usuario: "La plaga en las olas creo q falta actualizarle los soldados y en la de disparos fijos".

## Qué había

Las tres arenas de olas (Estación, Playa, Represa) corrían sobre el motor viejo: primera persona, supervivientes armados por código
y disparo de rayo. Sobre ese mismo motor corrían cuatro cosas del video: **olas clásicas**, **La Plaga en las olas**, el **polígono**
del bestiario ("disparos fijos": se enfrenta a un bicho desde el puesto) y los **catálogos en olas**. Era una sola conversión.

Las misiones en vehículo (moto, lancha, artillero) ya usaban el soldado único (`HornoDeSoldados`): no se tocaron.

## Qué se hizo

`OlasDirector` (`Assets/_Project/Scripts/Zombis/Olas/Escuadra/`) se monta sobre la arena igual que `SalNegraDirector` sobre los capítulos:

- **De la campaña**: los cuatro soldados de la fábrica (médico, fusilero, explorador y asalto, los modelos de siempre), cámara, armas,
  órdenes, cambio de cuerpo, caídos de 10 s, HUD, minimapa, pausa y pantalla de resultado.
- **De la arena (sin cambios)**: chapas, tienda, barricadas, torreta, mareas, jefe cada 5 olas, bestiario, plaga y polígono.
- El driver viejo (`JuegoDeOlas`) queda para el cooperativo en red y para `-olasauto`. Sigue siendo la puerta de los grabadores y
  pruebas que lo buscaban: su HUD, su `Yo` y su `Avanzar` pasan al director.

Cambios de reglas al pasar a soldados, todos medidos en partidas grabadas:

| Tema | Antes | Ahora | Por qué |
|---|---|---|---|
| Botiquín | Se guardaba uno y se usaba con [Q] | Se abre en el lugar y cura a los que están a 8 m; se puede en plena ola | Es el botiquín de la campaña (igual que en Sal Negra) |
| Balas | 30 + 240, se compran | 24 + 192 (reserva doble), se compran | El fusil de la campaña lleva 24 + 96: con eso el piloto se quedaba sin balas en la primera ola |
| Compañeros | Bots de rayo que veían a 30 m | IA de la campaña, que en la arena ve a 26 m y tira a 20 (en la campaña: 10 y 6) | Un infectado frenado en la barricada a 25 m quedaba vivo más de 2 minutos y la ola no cerraba |
| Compañeros y puesto | Volvían siempre a su puesto | Vuelven al alejarse 9 m (14 si pelean), salvo que les des una orden | Las órdenes de la campaña mandan |
| Polígono | Los bots no tiraban | Los compañeros no pelean salvo que el bicho tenga agarrado a alguien; balas sin límite; la ficha baja para no tapar el minimapa | Es una práctica |

También se corrigió el **vaivén de cámara de las olas** que quedaba en el video v9 (`BotDeOlas.Hacia`): al doblar una esquina cerrada
el bot elegía "la primera esquina a más de 0,4 m", ir a la siguiente lo alejaba de la anterior y volvía a elegirla, cuadro por medio.
Ahora la esquina alcanzada no se vuelve a buscar. Prueba: `OLA-ESC-ESQUINA` (con la regla vieja ve el defecto; con la nueva, cero).

## Pruebas

| Prueba | Qué mide |
|---|---|
| `OLA-ESC-SOLDADOS` | En las tres arenas los cuatro son soldados de la fábrica con su modelo, y los infectados son rivales para sus armas |
| `OLA-ESC-COMPRAS` | Botiquín (no cobra sin heridos, cura al de al lado y no al lejano, también en la ola) y munición (reserva doble, la caja se ofrece con media carga) |
| `OLA-ESC-CAIDA` | Caído 10 s y muerte por el reloj común, vuelta al puesto al terminar la ola, fin de partida con los cuatro caídos |
| `OLA-ESC-COMPANEROS` | Al caído va uno solo, el de al lado lo levanta, vuelven al puesto, respetan tu orden, no pelean en el polígono |
| `OLA-ESC-ESQUINA` | El rumbo del bot al doblar una esquina cerrada |
| `UNI-CAIDA-PLAY-OLAS` | En Play, en las tres arenas: caído 10 s, muerte definitiva y cambio de cuerpo, con el director montado |
| Tutoriales jugados | Polígono y bestiario se juegan en Play sobre el director |

### Verificación completa sobre la unión con la rama de Opus (código caad5309, punta c1ac8e64)

| Etapa | Resultado |
|---|---|
| Compilación | 0 errores |
| Suite | exit 0 |
| Tutoriales jugados con pantalla (incluye rts, bandera, polígono, bestiario) | 64 de 64 pasos |
| Tipos jugados | 200 de 200 |
| Coherencia | 677 en verde de 691; las cinco `OLA-ESC-*`, `UNI-CAIDA-PLAY-OLAS` y todas las de Play, en verde |
| Rojas | 14, las mismas 14 de `linea_base.tsv`; ninguna nueva. Dos de ellas (`TOT-REN-MEDIANA*`) dicen "no verificada": no se corrió la medición de rendimiento |

Las partidas grabadas de abajo son de un ejecutable anterior a la unión (c026136a); no se volvieron a grabar.

## Medido en la partida grabada (Estación, piloto automático, 170 s)

| | Motor viejo (video v9) | Con la escuadra |
|---|---|---|
| Olas superadas | 5 | 2 (la tercera en curso) |
| Bajas | 135 | 58 |
| Cuadros con vaivén de cámara (clip entero) | 93 | 27 |
| Peor tramo de vaivén | 10 cuadros seguidos | 4 |
| Excepciones | 0 | 0 |

Polígono grabado: 4 cuadros con vaivén (el clip del v8 tenía 27), 0 excepciones.

## Por qué rendía menos de la mitad, y cómo quedó (30/12, noche)

El piloto hacía 2 olas y 58 bajas en 170 s contra 5 y 135 del motor viejo. La primera explicación (el fusil de la campaña es más
débil) era cierta pero no era la causa. Medido con el piloto, tiro por tiro:

1. **El blanco de cada infectado se soltaba de su cuerpo.** Con la escuadra, cada infectado lleva adentro un soldado que solo
   hace de blanco (balas, mira de los compañeros, conteos). Los sistemas de la campaña que mueven soldados (el empuje de una
   explosión, la caída de los cuerpos) lo movían a él y no al infectado, y al reusar al infectado de la reserva el corrimiento
   quedaba. Medido: el cuerpo en (-4,6; -2,6) y el blanco en (5,6; -2,5), a 10 m. Se veía a un infectado a 2 m, a la vista, y
   250 balas seguidas iban al piso de atrás; la ola quedaba un minuto o más con uno o tres infectados que nadie podía matar.
   Ahora el blanco se ancla al cuerpo en cada paso y al aparecer (`Infectado.Anclar`); un empujón de este cuadro (hasta 3 m)
   se lo lleva el infectado. **Vale también para Sal Negra**, que usa los mismos infectados.
2. **La bala podía pasar entre dos muestras.** La bala revisa su tramo cada 1 m y toca a 12 cm; el infectado mide 0,6 m de
   ancho y le quedaba un hueco de 16 cm. Ahora también se prueba el tramo entre muestras contra el cuerpo (`Projectile.CruzaElCuerpo`).
3. **El último de la ola que no se ve** (un especial que ronda por afuera del muro): el bot lo esperaba en el puesto. Ahora, en
   la cola de la ola, va hacia él hasta tenerlo a la vista.
4. **El arma de la arena** rinde como el fusil de las olas de siempre: 34 de daño cada 0,12 s y el cono a un tercio
   (`OlasDirector.AjustarArma`). Va por soldado: en el resto de los modos el arma no cambia.

| Estación, piloto automático, 170 s | Motor viejo (v9) | Escuadra, antes | Escuadra, ahora |
|---|---|---|---|
| Sin la plaga: olas superadas / bajas | 5 / 135 | 1 a 2 / 37 a 65 (cinco partidas) | 4 / 108 |
| Con la plaga: olas superadas / bajas | — | 2 / 58 a 63 | 4 / 107 |
| Balas que pegan en un infectado (impactos / disparos de la escuadra) | — | 11 a 34 % | 54 % sin la plaga, 64 % con la plaga |
| Excepciones | 0 | 0 | 0 |

Es una partida de cada una con el arreglo completo; entre partidas iguales el resultado se mueve (antes del arreglo, de 37 a
65 bajas). Pruebas nuevas: `OLA-ESC-BLANCO`, `OLA-ESC-BALA-CERCA`, `OLA-ESC-FUSIL`.

## Lo que no está bien o no se sabe

- **El ritmo queda en cuatro quintos** del motor viejo con el piloto automático (4 olas y 108 bajas contra 5 y 135). No se sabe cómo
  le va a una persona: **no se probó con personas**.
- **Los precios y la cantidad por ola son los de antes**; lo que se igualó es el arma. Los soldados aguantan más que los
  supervivientes viejos (la vida de la escuadra de campaña), así que es probable que ahora sea más fácil morir menos.
- **El arreglo del blanco suelto cambia Sal Negra**: ahí también había balas que no pegaban. Jugados los siete capítulos con el
  piloto sobre la unión con la rama de sub33 (una partida cada uno): siete victorias, 0 excepciones, en 115, 127, 128, 127, 87,
  228 y 148 s, con una sola caída en total (capítulo 6). Antes del arreglo sub33 midió 154 a 262 s en el capítulo 1 (con una
  derrota en tres) y 108 s en el 5. **Sal Negra quedó más fácil y no se reequilibró.**
- El arreglo del civil del Nivel 1 (`TOT-MIS-CIVIL-A-LA-VISTA`): el piloto ganó el nivel en 218 s, pero en esa partida el civil
  no se trabó, así que el remedio no llegó a actuar en juego.
- **Los estados de la plaga que tocan el mando** (lento, congelado, mira sacudida) no le llegan a quien maneja la persona: se aplican
  sobre el comando del superviviente viejo. El daño en el tiempo sí. Pasa igual en Sal Negra.
- **El minimapa** muestra posiciones pero no dibuja la arena (igual que en Sal Negra).
- **En red** las arenas siguen con el motor viejo en primera persona.
- **Rendimiento** de las arenas con el director: sin medir.
- Solo se grabó la arena Estación. Playa y Represa pasan las pruebas, pero no se miró una partida entera en ellas.
- El soldado que vuelve al terminar la ola vuelve con 85 de vida y no con 70: la campaña le amortigua el primer golpe al recién
  levantado. La prueba pide "herido y en pie", no el número.

Capturas: `Docs/FASE_TOTAL/sub/coordinador_olas_capturas/`.
