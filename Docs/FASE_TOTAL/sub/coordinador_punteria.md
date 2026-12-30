# Puntería errática: dónde estaba y qué se cambió (coordinador, 29/12)

Pedido del usuario: en el video "se mueve erráticamente, como que intenta apuntarle a dos al mismo tiempo y falla".

## Cómo se midió

`Tools/Linux/vaiven_video.py clip.mp4` cuenta los cuadros en que la imagen vuelve a la de dos cuadros atrás sin parecerse a la
anterior (A‑B‑A‑B): es la firma de una cámara que salta entre dos blancos. En el video v8: 1158 cuadros de 57.954. Los peores tramos:
Nivel 1 (140), Operación (188), Nivel 3 (85 + 39), Nivel 5 (57 + 66), Horda (41), Sal Negra (27 a 61 por capítulo), olas (27 a 64).

## Causas, una por una

| Dónde | Causa | Corrección | Prueba que falla con el defecto |
|---|---|---|---|
| Piloto de niveles (`Assets/ZzGrabador/Grabador.cs`) | Cada cuadro elegía el enemigo más cercano: con dos a distancia pareja alternaba cuadro por medio. Además entraba y salía de "pelea" en una raya fija de 22 m y disparaba girando. | `PunteriaDelPiloto`: sostiene el blanco; lo cambia solo por uno visible a menos del 60 % de la distancia; lo suelta tras 0,75 s sin línea de tiro; pelea con histéresis 22/28 m; dispara recién con la mira encima. | `GRAB-PUNTERIA-01` y `-02` (con la regla vieja: 239 cambios y 239 vaivenes en 240 cuadros). |
| Bots de Sal Negra y de olas (`BotZombi`, `BotDeOlas`): compañeros en el juego y líder automático en lo grabado | Misma regla: el mejor puntaje de cada mirada (4 por segundo), sin memoria. | `PunteriaDeBot`: el blanco que ya se tiene sigue salvo que otro puntúe menos del 70 %. | `ZOM-PUNTERIA-01` (regla vieja: ≥30 cambios en 40 miradas; nueva: 0). |
| Piloto de vehículos en el tutorial jugado (`JugarTutoriales.Vehiculo`) | Decidía una vez cada 0,1 s y su mira gira lo de 1/30 s por decisión: apuntaba a un tercio de su velocidad y saltaba de blanco en blanco sin terminar ninguno. | Decide en cada paso de 1/30 s, como en el juego y en las demás pruebas. | `TOT-TUT-VEHICULO-RITMO`. |

Es del juego y no solo del grabador: los bots son los compañeros que el jugador ve girar, y el líder automático de Sal Negra.

## Medido después

- Nivel 5 regrabado con el ejecutable de 533ea720: 60 → 2 cuadros de vaivén (28,6 → 1,1 por mil), mismo ritmo de avance.
- Sal Negra capítulo 3 con los bots nuevos: 67 → 32 cuadros (21,3 → 10,0 por mil).

## Medido en el video v9 (30/12, ejecutable de 53d781bb)

Video entero: 447 cuadros con vaivén de 61.158 (7,3 por mil); el v8 tenía 1158 de 57.954 (20,0 por mil).

| Tramo | v8 | v9 |
|---|---|---|
| Nivel 1 | 140 | 18 |
| Operación | 188 | 113 |
| Nivel 3 (con y sin modo dios) | 85 y 39 | 5 y 3 |
| Nivel 5 (con y sin modo dios) | 57 y 66 | 1 y 1 |
| Sal Negra, por capítulo | 27 a 61 | 3 a 8 |
| Horda | 41 | 0 |
| Olas clásicas | 27 a 64 | 53 |

Sigue, mirado cuadro por cuadro (no corregido: el alcance estaba cerrado a bloqueantes):

- **Operación**: giro de 180° cuadro por medio dentro del centro de datos, 1 a 2 s por vez (v9 en 00:06:22, 00:06:40, 00:07:59
  y 00:08:50). Causa sin buscar.
- **Olas clásicas**: en la preparación, sin enemigos, la cámara alterna entre dos rumbos cerca de 1 s (v9 en 00:48:52, 00:48:58 y
  00:49:42). Hipótesis **sin probar**: `BotDeOlas.Hacia` pasa al punto siguiente del camino cuando está a menos de 0,4 m del
  actual, sin memoria; en una esquina cerrada, ir al siguiente lo aleja del actual y vuelve a elegirlo, cuadro por medio. Sin
  blanco, el rumbo de la cámara es el del paso.
- Los tramos viejos no regrabados (Polígono, catálogos en juego, La Plaga) conservan el vaivén del v8: 20 a 64 cuadros cada uno.

## Lo que queda (no corregido acá)

- Sal Negra, capítulo 3: giro de 180° cuadro por medio mientras el líder automático usa un dial (~82 s) y giro brusco al perder y
  recuperar la línea de tiro tras un pilar (~110 s). Es del motor unificado de Sal Negra; pedido a la sesión de la unificación.
- El temblor de ±error de puntería por cuadro sigue: se probó sostener el error 0,3 s y se volvió atrás (ver abajo).

## Error mío y corrección

El commit 18240cd1 sumaba, además del blanco firme, un error de puntería sostenido 0,3 s. Lo subí con verificación parcial. La
verificación completa mostró dos rojas nuevas (`COH-BES-16`, `TOT-DDA-ESTABLE`); probando por separado, las causaba el error sostenido
y no el blanco firme. Se quitó en 23e00762.

## Tres rojas que aparecieron al verificar 23e00762 y qué eran

1. **`TOT-TUT-02B` (tutorial del artillero)**. El tutorial jugado sortea la semilla; con la 876495681 el piloto perdía el convoy 23 veces
   seguidas en el mismo tramo. Se repite siempre con esa semilla (argumento nuevo `-secsemilla N` para repetir una partida). Dos causas:
   - la del cuadro de arriba (el piloto del tutorial apuntaba a un tercio de su velocidad): a su ritmo pasa esa semilla sin caer;
   - a ritmo normal, el piloto **medio** caía 8 veces seguidas entre los metros 2046 y 2232 y no terminaba: un jugador promedio podía
     quedar volviendo al mismo punto de control sin fin. Corrección en `Secuencia`: racha de caídas en un mismo tramo; las dos
     primeras no cambian nada, desde la tercera los tiros enemigos pegan 15 % menos por caída (piso: la mitad) y al pasar el punto
     de control vuelve a lo normal. Con eso el piloto medio termina esa semilla con 4 caídas. Las semillas de las pruebas de
     siempre no cambian (nadie cae tres veces seguidas). Prueba: `TOT-SEC-RACHA`.
     Límites del alivio, tras la auditoría A16-04: es una ayuda que está siempre (no tiene interruptor); se avisa en el cartel de
     la caída ("El enemigo llega con menos fuerza a este tramo"); cuenta caídas por cualquier causa y solo afloja los tiros
     enemigos (no los choques ni la embestida del tren); cuando rige la dificultad adaptativa no actúa, para no sumar dos
     ayudas. Quien se deja caer a propósito abarata los tiros de ese tramo hasta la mitad: se acepta, porque le cuesta tres
     vueltas al punto de control.
2. **`TOT-RED-SIMULADA-ENTRADA` (capítulo 2)**. Con la puntería nueva la pelea sale distinta y muere el líder. El mando pasa a la
   persona remota, que en las pruebas la maneja un bot fijo en "no soy líder": nadie iba al punto de rescate y la partida quedaba
   parada 1350 s. No era la puntería: era la prueba, que nunca había pasado por esa situación. Ahora el bot que hace de persona
   recibe si es el líder (`n.Lider() == s`) en las tres pruebas de red. Qué medía antes: que una persona que solo sigue termina el
   capítulo. Qué mide ahora: lo mismo, y además que si el líder cae la persona toma su lugar. En un punto sí es más floja, y
   se declara (A16-07): antes un líder muerto dejaba la prueba roja siempre; ahora solo si la persona tampoco lo resuelve.
   Guardas: `TOT-RED-LIDER` (que ninguna prueba vuelva al mando fijo) y `TOT-RED-LIDER-JUGADO` (se mata al líder a los 15 s:
   con la persona al mando vuelve o el capítulo termina; con el mando fijo en "no", a los 400 s sigue muerto).
3. **`TOT-DDA-CAMBIO` (dificultad adaptativa, opcional y apagada de fábrica)**. Pide que, al cambiar un jugador fuerte por uno flojo
   en la ola 6, el nivel baje de 0,4 a −0,2. Pasaba con la única semilla que usa (100). Con 20 semillas (100 a 119) pasa en 8 de 20
   con los bots viejos y en 8 de 20 con los nuevos; nivel final medio 0,00 y −0,02; olas superadas 7,8 y 7,8. La puntería nueva no
   cambia el resultado: la adaptativa sigue el cambio en 4 de cada 10 partidas y la prueba estaba verde por la semilla. Queda roja en
   la línea base junto a las otras tres de la adaptativa. No se tocó la prueba. La tabla está en
   `Docs/FASE_TOTAL/dda_cambio_semillas.tsv` y la columna de los bots actuales se repite con
   `-executeMethod SP.EditorTools.ChecksCoherencia.MedirCambioDeJugador` (A16-02). Ojo (A16-03): `dda_campana.tsv` y `dda.md`
   son de los bots viejos; el blanco firme cambia todas las partidas automáticas y esos datos no se rehicieron.

## Hallazgo abierto: capítulo 2 en red, corrida repetida distinta

En afd81699 `TOT-RED-SIMULADA-N2` dio "no es determinista": misma semilla, dos corridas en el mismo proceso, huellas
8b4fda74bf95b2ca (994 s) y 2132edf7683eed3d (1210 s), las dos con 2 derrotas. Apareció al darle el mando a la persona simulada.
Con la unión de la unificación (dcd9cbbb) la prueba pasa porque esa partida no tiene derrotas. En la máquina de la auditoría la
misma prueba sobre afd81699 pasó: tampoco es estable entre máquinas. La causa NO está demostrada. La auditoría (A16 §10) descartó
el archivo de guardado, la navegación y la lista de infectados, y dejó dos candidatos que se corrigieron porque eran defectos
de todos modos:
- `Vision.Libre` y el disparo guardaban como mucho 24 golpes del rayo; con más cuerpos en la línea el motor devuelve 24
  cualesquiera, y cuáles depende de la historia del proceso. Ahora, si el arreglo se llena, se piden todos. Prueba: `ZOM-VISION-LLENA`.
- El reloj de La Plaga (`PlagaEnJuego`) seguía contando de una partida a la siguiente; ahora arranca en cero.
Queda sin hacer: repetir la partida con derrotas que divergía y comprobar que ya no diverge. Y un defecto aparte que no se tocó:
los estados de víctima (veneno, infectado, marcado) sobreviven a la derrota y al rescate (`EstadosDeVictima`, A16 §10 punto 4).

## Corregido tras la auditoría A16

- A16-01: la línea base no listaba `TOT-DDA-CAMBIO` ni tenía la cuenta al día: corregida.
- A16-08: `TOT-TUT-VEHICULO-RITMO` toleraba una caída y la nota decía "sin caer": ahora exige cero.
