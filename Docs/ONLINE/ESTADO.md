# Estado del modo online

Medido el 28/12/2026 en la rama `claude/online-coop`. **Photon Fusion 2.0.12 conecta y se juega en cooperativo**, con procesos distintos unidos a la misma sala de Photon (región `sa`).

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
| Olas de zombis, arena 101 | 2 | en verde, réplicas idénticas | 2 olas, 32 bajas |
| Sal Negra, capítulo 1 | 2 | completo, réplicas idénticas | 189 bajas |
| Sal Negra, capítulo 2 | 2 | completo, réplicas idénticas (una corrida anterior no llegó al final: los bots se trabaron en el armero) | 100 bajas |

En cada partida de campaña se revisó: crear sala, entrar con código, movimiento, daño del invitado contado por el anfitrión, objetivos, victoria, REINTENTAR con el invitado siguiendo al anfitrión, y salida del invitado (su soldado vuelve a la IA) o del anfitrión (los invitados vuelven al menú con el motivo). La caída del invitado, seguir jugando con otro soldado y reanimar a un caído pasaron en 203, 204, 301 y 307; en las demás no siempre quedaban aliados vivos para probarlo.

**Ojo:** los objetivos que los bots no terminaron se completaron *a la fuerza* para llegar a la victoria. Prueba que la red los replica, no que cada misión se pueda ganar de a dos.

## Números
- Otros soldados, civiles y animales: 0,01 a 0,11 m de diferencia mediana entre pantallas; 95 % por debajo de 0,9 m.
- Retardo de lo que se ve: unos 300 ms; ida y vuelta, unos 370 ms. Es **desde este contenedor y por WebSocket**; por UDP y desde Argentina debería ser menor, sin medir.
- Tráfico del anfitrión: 3 a 18 KB por segundo, sin contar la envoltura de Fusion.
- Cuadro: mediana 16,7 ms (tope de 60 por segundo), **sin dibujar nada**. El costo gráfico en red no está medido.

## Qué falta o no se probó
- **UDP**, que es lo normal en una PC: este contenedor lo bloquea.
- **Una persona jugando** con teclado, cámara y pantalla. Tampoco se tocaron con el mouse los botones de la sala ni CO-OP EN LÍNEA de La Libreta.
- Windows, WebGL y celulares.
- Los capítulos 3 a 7 de Sal Negra y las otras dos arenas, sobre Photon.
- Las demás misiones de La Libreta: usan los mismos cuatro mapas y el mismo director.
- El tramo en tanque de Operación Cuartel con un invitado: qué ve cuando la misión sube a su soldado.
- Paneles, cargas y granadas usados por el invitado: están programados, sin prueba propia.

## Límites conocidos
- El invitado no puede manejar vehículos ni dar órdenes a la escuadra: lo hace el anfitrión.
- Las cinemáticas de apertura se saltan.
- Si se va el anfitrión, termina la partida.
- El movimiento y los aciertos los decide la máquina de cada uno y el anfitrión solo revisa límites. Está pensado para jugar con amigos, no contra tramposos.
- Dominio, Bandera, RTS y MOBA no tienen online todavía.

## Repetir las pruebas
```bash
SP_PHOTON_APPID=<App ID> Tools/Online/instalar_photon.sh <carpeta con Assets/Photon>
Tools/Linux/unity_cola.sh red -nographics -executeMethod SP.EditorTools.ConstruirRedLocal.Construir
Tools/Online/tanda.sh "203 2 invitado 30" "301 4 anfitrion 20"     # partida, jugadores, quién se va, segundos de combate
```
Con UDP disponible: `RED_EXTRA=-redphoton Tools/Online/tanda.sh ...`. Sin Photon: `RED_EXTRA=" " Tools/Online/probar_campana.sh 203`.

**Duplicar el editor:** la sesión de Arena Duel no usó ninguna librería para eso, y acá tampoco: se prueba con varios procesos del juego. Para probar a mano, armá el juego y abrilo dos veces. Multiplayer Play Mode (Unity) y ParrelSync hacen algo parecido dentro del editor, pero no los probé en Unity 6000.6.
