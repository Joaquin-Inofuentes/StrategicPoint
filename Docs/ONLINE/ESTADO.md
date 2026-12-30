# Estado del modo online

Medido el 28/12/2026 en la rama `claude/online-coop`. **Photon Fusion 2.0.12 conecta y se juega en cooperativo**, con procesos distintos unidos a la misma sala de Photon (región `sa`).

**Registros:** la última tanda completa, hecha con un solo código, está en [`registros/`](registros/) (un archivo por partida con lo que anotó cada máquina). Las 20 partidas quedaron en verde; 203, 301 y 316 en una segunda corrida, después de corregir la prueba: con cuatro personas esperaba que un aliado libre levantara al caído, y no había ninguno. En 316 el daño del invitado no se midió porque ya no quedaban enemigos. Se rehacen con `Tools/Online/guardar_registros.sh`.

## Qué quedó probado sobre Photon
Cada prueba son 2 a 4 procesos del juego (Linux, sin gráficos), con un bot manejando a cada soldado propio.

| Partida | Jugadores | Resultado | Qué había |
|---|---|---|---|
| 201 Strategic Point | 2 | en verde | 41 enemigos, 4 vehículos |
| 202 Operación Cuartel | 2 | en verde | 86 enemigos, 3 vehículos |
| 203 Puente Cortado, poblada | 2 | en verde | 9 enemigos, 23 civiles, 40 animales, tornado |
| 204 Refinería en Llamas | 2 | en verde | 8 enemigos |
| 205 La Antena | 2 | en verde | 11 enemigos |
| 301 La Libreta (mapa Río) | 4 | en verde (hubo que sumar un soldado de refuerzo: la escuadra es de 3) | 3 enemigos, 10 civiles, 8 animales |
| 304 La Libreta (mapa Cruce) | 2 | en verde | 5 enemigos, 10 civiles, 8 animales |
| 307 La Libreta (mapa Cantera) | 2 | en verde | 3 enemigos, 10 civiles, 8 animales |
| 316 La Libreta (mapa Bruma) | 4 | sincroniza bien; en una corrida el invitado hizo daño y en la otra no | 10 animales |
| Olas de zombis, arenas 101, 102 y 103 | 2 | en verde, réplicas idénticas | 2 olas, 32 a 34 bajas |
| Sal Negra, capítulos 1 a 7 | 2 | los siete completos de principio a fin, réplicas idénticas (el 2, en una de tres corridas, no llegó: los bots se trabaron en el armero) | 39 a 189 bajas |

### Modos (segunda tanda, misma fecha)
Cada modo usa la misma capa de red: solo agrega cómo se escribe su estado (`IModoEnRed`).

| Partida | Jugadores | Resultado |
|---|---|---|
| 401 Puestos, Cruce de Caminos | 2 | en verde: marcador, banderas, créditos y compra del invitado |
| 402 Puestos, Bruma | 3 | en verde (con tres personas no queda aliado libre para probar las órdenes) |
| 403 Bandera, Paso del Río | 2 | en verde |
| 404 Bandera, La Cantera | 2 | en verde (dos corridas anteriores fallaron porque el tanque o el aliado de la prueba murieron en combate; ahora se los protege) |
| 405 RTS en equipo (los dos mandan el azul contra la máquina) | 2 | en verde: mover, entrenar, construir, final y revancha |
| 407 RTS duelo (uno contra otro) | 2 | en verde |
| 409 MOBA | 2 y 4 | en verde; una partida entera hasta el final (754 s de juego) quedó idéntica en las dos máquinas: 376 sumas de control iguales, 0 distintas |
| 410 a 413 Supervivencia con la escuadra (los cuatro mapas) | 2; 3 en 413 | en verde: el invitado llama la ola, ve los mismos infectados y la cuenta, y pelea hasta la ola 2. En 410, una primera corrida falló porque un aliado no llegó a donde lo mandó el invitado; la repetición pasó. No se probó perder la partida ni las especies de las olas 3 en adelante |

En el MOBA, un tercer jugador que entró 24 s tarde recibió la historia, tomó un héroe que llevaba la máquina y quedó sincronizado.

Los otros dos mapas (406 en equipo y 408 duelo, Cantera Roja) también quedaron en verde.

### Mandos del invitado
Probado en 201, 202, 401 y 403: el invitado manda a un aliado a un punto y va; sube a un vehículo, lo maneja, pasa al cañón, tira y se baja. El vehículo avanzó lo mismo en las dos máquinas (20 a 79 m). En 304, el anfitrión tocó SIGUIENTE MISIÓN y el invitado lo siguió a la misión 4.

En cada partida de campaña se revisó: crear sala, entrar con código, movimiento, daño del invitado contado por el anfitrión, objetivos, victoria, REINTENTAR con el invitado siguiendo al anfitrión, y salida del invitado (su soldado vuelve a la IA) o del anfitrión (los invitados vuelven al menú con el motivo). La caída del invitado, seguir jugando con otro soldado y reanimar a un caído pasaron en 203, 204, 301 y 307; en las demás no siempre quedaban aliados vivos para probarlo.

**Ojo:** los objetivos que los bots no terminaron se completaron *a la fuerza* para llegar a la victoria. Prueba que la red los replica, no que cada misión se pueda ganar de a dos.

## Números
- Otros soldados, civiles y animales: 0,01 a 0,11 m de diferencia mediana entre pantallas; 95 % por debajo de 1,4 m (sin contar los primeros 10 s, mientras termina de cargar).
- Retardo de lo que se ve: unos 300 ms; ida y vuelta, unos 370 ms. Es **desde este contenedor y por WebSocket**; por UDP y desde Argentina debería ser menor, sin medir.
- Tráfico del anfitrión, sin contar la envoltura de Fusion: 3 a 18 KB por segundo en campaña, Puestos y Bandera; unos 3 en RTS y menos de 1 en MOBA.
- Cuadro: mediana 16,7 ms (tope de 60 por segundo), **sin dibujar nada**. El costo gráfico en red no está medido.

## Qué falta o no se probó
- **UDP**, que es lo normal en una PC: este contenedor lo bloquea. El intento está en `registros/401_2_invitado_udp.txt`: Photon ni conecta.
- **Una persona jugando** (guion listo en [`PRUEBA_CON_PERSONAS.md`](PRUEBA_CON_PERSONAS.md)) con teclado, cámara y pantalla. Tampoco se tocaron con el mouse los botones de la sala ni CO-OP EN LÍNEA de La Libreta.
- Windows, WebGL y celulares.
- Las demás misiones de La Libreta: usan los mismos cuatro mapas y el mismo director.
- La fuga en tanque de Operación Cuartel con un invitado. Se cambió para que maneje la IA y no la persona, pero ese tramo no se jugó en red.
- MOBA entre sistemas distintos (por ejemplo, Windows contra WebGL). Cada máquina simula por su cuenta: si los decimales dieran distinto, el juego lo detecta y avisa, pero no lo corrige.
- Los paneles de Puestos, Bandera, RTS y MOBA en la pantalla de un invitado: corren sin errores, nadie los miró.
- Paneles, cargas y granadas usados por el invitado: están programados, sin prueba propia.

## Controles del proyecto
En el portón, sin Photon:
- `TOT-RED-CAMPANA-ANFITRION`: el cooperativo real cumple lo que pide un invitado (moverse, tirar, mandar, subir, manejar, comprar) y rechaza lo que no puede (saltos, daño sin tiros, mandar enemigos, basura).
- `TOT-RED-CAMPANA-INVITADO`: otra máquina arma los mismos cuerpos, vidas, asientos y estado del modo con lo que mandó el anfitrión.
- `TOT-RED-FUSION-COMPILA`: el transporte de Photon compila aunque el SDK no esté (con firmas propias) y, si está, también contra el SDK.
- `TOT-RED-MODOS-*`: tablero, bandera, MOBA a pasos fijos y catálogo.
- `TOT-RED-SIMULADA-SALA`: vuelve a exigir 10 escenas distintas entre capítulos y arenas. En campaña y modos exige que se ofrezcan todas las partidas, con títulos distintos: ahí varias comparten mapa a propósito.

Ninguna reemplaza a la tanda sobre Photon: no cargan escenas ni prueban cámara o pantalla.

Al escribirlas apareció un error: dentro del Editor el cooperativo de campaña no arrancaba (en el juego armado sí). Ya está corregido, pero **falta jugarlo en el Editor**.

## Límites conocidos
- La escuadra es de todos: si dos personas mandan al mismo soldado, vale la última orden.
- Pedir curación al médico y demoler siguen siendo solo del anfitrión.
- Las cinemáticas de apertura se saltan.
- Si se va el anfitrión, termina la partida.
- El movimiento y los aciertos los decide la máquina de cada uno y el anfitrión solo revisa límites. Está pensado para jugar con amigos, no contra tramposos.
- En el MOBA, el cuarto jugador va del lado rival (los equipos son de tres). Si la partida se desincroniza hay que salir y volver a entrar.

## Repetir las pruebas
```bash
SP_PHOTON_APPID=<App ID> Tools/Online/instalar_photon.sh <carpeta con Assets/Photon>
Tools/Linux/unity_cola.sh red -nographics -executeMethod SP.EditorTools.ConstruirRedLocal.Construir
Tools/Online/tanda.sh "203 2 invitado 30" "301 4 anfitrion 20"     # partida, jugadores, quién se va, segundos de combate
```
Con UDP disponible: `RED_EXTRA=-redphoton Tools/Online/tanda.sh ...`. Sin Photon: `RED_EXTRA=" " Tools/Online/probar_campana.sh 203`.

Agregá `-redmandos` a `RED_EXTRA` para probar órdenes, compra y vehículos; `-redapuro 10` corre un MOBA entero.

Números de partida: 1 a 7 Sal Negra con tu escuadra, 101 a 103 arenas clásicas, 410 a 413 olas con tu escuadra, 201 a 205 misiones clásicas, 301 en adelante La Libreta, 401 y 402 Puestos, 403 y 404 Bandera, 405 y 406 RTS en equipo, 407 y 408 RTS duelo, 409 MOBA.

## Probarlo en tu PC con el editor duplicado
Unity 6000.6 trae **Multiplayer Play Mode** (Windows y macOS) y ya quedó sumado al proyecto. No hace falta ParrelSync ni copiar la carpeta. En este contenedor (Linux) solo comprobé que el paquete se instala y el proyecto compila; el uso en Windows no está probado.

1. Instalá Photon una vez (`Docs/ACTIVAR_PHOTON.md`). Sin Photon, cada editor tiene su red simulada y no se ven entre sí.
2. Abrí `Window > Play Mode > Scenarios`, tocá **+** para crear un escenario, dejá marcado **Editor** y sumá uno en **Additional Editor Instances** con su **+** (hasta 4 editores en total). La primera vez tarda, porque arma la copia en `Library/VP`.
3. Elegí ese escenario en el desplegable que está al lado del botón Play, abrí `SC_MainMenu` y dale Play: arrancan los dos.
4. En la primera: MODOS > COOPERATIVO > elegí la partida con OTRO MODO y OTRA PARTIDA > CREAR SALA. En la segunda: escribí el código y ENTRAR CON CODIGO. Después, EMPEZAR en la primera.

Si la PC no da para dos editores: armá el juego y abrilo dos veces.
