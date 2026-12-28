# Prueba con dos personas

Es lo único del online que un bot no puede contestar: si se entiende, si se ve bien y si se siente bien. Hace falta una PC con Windows (o dos) y Photon instalado (`Docs/ACTIVAR_PHOTON.md`). Lleva unos 40 minutos.

## Antes
1. Dos juegos abiertos: el editor duplicado (`Docs/ONLINE/ESTADO.md`), el juego armado abierto dos veces, o dos PC.
2. En una PC común Photon va por UDP. No agregues `-redwss`: así queda probado lo que este contenedor no puede.

## Qué hacer y qué mirar
| Paso | Está bien si | Anotar |
|---|---|---|
| Crear sala y entrar con el código | la segunda ventana aparece en la lista en menos de 10 s | segundos, mensaje si falla |
| Strategic Point, 5 minutos | el otro camina sin saltos y sus tiros se oyen y se ven | tirones, soldados que se teletransportan |
| Que se caiga el invitado y lo levanten | la cámara y el cartel son claros en las dos pantallas | qué no se entendió |
| Invitado: seleccionar aliados y mandarlos (tecla y menú radial) | van a donde se apuntó | órdenes que no se cumplen |
| Invitado: subir al tanque, manejar, pasar al cañón, bajar | la cámara cambia bien y el tanque no vibra | demora entre tocar la tecla y subir |
| Operación Cuartel hasta la fuga en tanque | maneja la IA y los dos ven lo mismo | en qué asiento queda el invitado |
| Puestos: comprar con Ñ desde el invitado | baja el crédito en las dos pantallas y llega el soldado | |
| RTS duelo, 5 minutos | cada uno ve solo su niebla | unidades del otro visibles donde no corresponde |
| MOBA, 5 minutos | el héroe responde rápido y nunca sale PARTIDA DESINCRONIZADA | |
| Cerrar el juego del anfitrión de golpe | el invitado vuelve al menú con el motivo | segundos que tarda |

Repetir Strategic Point con las dos PC en casas distintas: el retardo de verdad solo se ve ahí.

## Qué mandar
El resultado de la tabla y el `Player.log` de cada juego (`%USERPROFILE%\AppData\LocalLow\...\Player.log`). Revisar que no tenga datos personales antes de subirlo: el repositorio es público.
