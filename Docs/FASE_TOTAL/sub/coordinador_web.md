# Build para navegador (WebGL) — coordinador, 30/12

El juego abre y se juega en un navegador. Se probó en Chromium sin placa de video, con mouse y teclado simulados; **no lo
probó una persona en un navegador real**.

## Cómo se hace

```
Tools/Linux/unity_cola.sh build_web -nographics -buildTarget WebGL \
  -executeMethod SP.EditorTools.BuildWeb.Construir -salida <carpeta> [-simbolos]
```

Hace falta el módulo WebGL del Editor 6000.6.2f1. El guion (`Assets/_Project/Scripts/Editor/BuildWeb.cs`) cambia estos
ajustes solo durante el build y los deja como estaban:

| Ajuste | Valor | Por qué |
|---|---|---|
| Compresión | gzip + descompresor de respaldo | Anda en cualquier servidor sin configurar cabeceras |
| Recorte de código | mínimo | Con el recorte alto del proyecto no llegaban las clases que el juego busca por reflexión |
| Excepciones | las lanzadas a mano | Hay código que cuenta con sus `try/catch` |
| Lienzo | 1280 × 720 | La misma proporción del resto de las pruebas |

`-simbolos` deja los nombres de las funciones dentro del wasm; sirve para ver en el depurador del navegador dónde se traba algo.

## Qué salió (código 55f3532c)

| | |
|---|---|
| Tamaño | 172 MB en 17 archivos |
| Archivo más grande | 163,6 MB (los datos, comprimidos; 202 MB al abrirse en memoria) |
| `index.html` | en la raíz |
| Primer build | 1 h 50 min, casi todo en compilar sombreadores |
| Builds siguientes | 5 a 7 min (los sombreadores quedan en caché) |

Entra en los límites de una página de juegos HTML: menos de 1000 archivos, menos de 500 MB, ningún archivo de más de 200 MB.

## Dos defectos que solo aparecían en el navegador

1. **El menú abría con una excepción** (`no hay ninguna IFuenteDeFichas`). El proyecto recorta el código al máximo para web y
   las clases que se buscan por reflexión no llegaban. Se arregló en el guion de build, sin tocar el juego.
2. **Ninguna partida arrancaba**: cargaba la escena y quedaba trabada antes del primer cuadro. La mirilla se pinta con
   `Parallel.For` y en el navegador no hay hilos, así que esperaba tareas que nunca corren. Se vio con el build de símbolos
   y el depurador de Chromium. En el build de navegador la mirilla ahora se pinta fila por fila (`MirillaView.cs`); en el
   resto de las plataformas sigue igual.

## Qué se jugó en Chromium

| Recorrido | Resultado |
|---|---|
| Menú principal, MODOS, menú de zombis, menú de supervivencia | Abren; el menú aparece a los 9 s |
| Arena Estación de Servicio (olas con la escuadra) | Carga en 15 s, se camina y se dispara, la ola 1 se supera, guarda el récord, empieza la 2. Sin excepciones |
| JUGAR → elegir nivel → Tutorial | Prólogo y escena del tutorial en 3D, con lluvia, minimapa e interfaz |

Capturas: `coordinador_web_capturas/`.

## Lo que no está bien o no se sabe

- **Los efectos hechos con VFX Graph no se ven** en el navegador: el motor los saltea porque WebGL 2 no tiene sombreadores
  de cómputo (46 avisos «Invalid VFX Particle System» al entrar al tutorial). Las partículas comunes sí se ven.
- **El mouse, corregido**: al capturar el puntero, el navegador entregaba en un cuadro un movimiento igual a toda la posición
  del cursor (medido: -926, +302 px) y la partida arrancaba mirando al cielo (45° arriba) y girada. Ahora los primeros cuadros
  tras capturar no giran y, solo en el navegador, un cuadro más rápido que una mano se descarta (`MiraDelMouse`, prueba
  `WEB-MOUSE-SALTO`). Medido con el mismo recorrido: el salto llega y se filtra, la cámara queda en 0°. Sigue sin probarse con
  un mouse de verdad.
- **Rendimiento sin medir**: Chromium corría sin placa de video, así que los cuadros por segundo de la prueba no dicen nada.
- **Cooperativo en red**: no se probó en el navegador.
- **SALIR** del menú no hace nada en un navegador (no hay ventana que cerrar).
- Solo se jugaron la arena Estación y el comienzo del tutorial. El resto de los modos abre el mismo código pero no se
  recorrió en el navegador.
- El build avisa un error al empaquetar: no pudo leer `Terrains/TerrainData_Fondo.asset`. Pasa igual en el build de Linux.
- Dentro del build viaja el piloto de grabación (`Assets/ZzGrabador`), dormido: solo se activa con argumentos de línea de
  órdenes, que en la página no se pasan.
