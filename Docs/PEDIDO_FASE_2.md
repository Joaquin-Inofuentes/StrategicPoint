# Pedido del usuario, fase 2 (30/12, hora de Buenos Aires)

Empieza cuando termine la lista cerrada de 6 puntos. Texto del usuario, resumido por puntos.

## Ya hecho
- Cartel "SecurityError: Pointer lock cannot be acquired immediately..." en itch: arreglado en
  `Tools/Web/ajustar_web.py` (rama claude/eloquent-lamport-jxgv5x) y subido.

## Por hacer
1. **Techos**: si el jugador está dentro de una casa o lugar, ocultar el techo (y lo que tape la cámara)
   y que se vea bien. Revisar TODOS los interiores de todos los mapas. La captura del usuario muestra
   la cámara mirando desde arriba el techo de "Casa de los Arce" (nivel de zombis, "Turno de noche").
2. **Móvil**: si es celular o tableta, mostrar sticks de movimiento y cámara y botones de cambiar
   arma, granada, cuchillo, apuntar y cambiar de soldado. Validar que funcione (con eventos táctiles,
   en varios tamaños, apaisado y vertical).
3. **Pantalla inicial** con todo: acceso a todos los modos y opciones.
4. **Jugar**: al elegir Jugar, preguntar "¿Quieres jugar el tutorial? Sí / No". Con "No", mostrar los modos
   con una miniatura simple y clara de cada uno.
5. **Pantalla de carga** por modo: explica cómo se juega con imágenes claras y simples y el mínimo texto.
6. **Agarre zombi**: cuando un zombi atrapa al jugador, pulsar F repetidamente llena una barra que se
   vacía si no se pulsa lo bastante rápido; icono de la tecla F parpadeando frenéticamente.
   En móvil, un botón equivalente. Todos los soldados y modos con zombis, con el mismo MVC.
7. **Todo responsivo** y experiencia mejorada en general.
8. **Sonido**: revisar TODOS los sonidos y recrearlos, con buen render del entorno (reverberación,
   distancia, interior/exterior) y una identidad global fantástica que denote RTS, FPS y zombis.
   Trabajarlos con herramientas de edición de audio equivalentes a un "Photoshop" del sonido.
   Hacer al menos 10 variaciones y elegir la mejor (dejar las 10 para que el usuario pueda escuchar).
   Sin material de terceros sin licencia; no instalar código de terceros sin revisarlo.

## Criterios
- Validar que todo se vea y funcione bien, en escritorio y en la versión web.
- Textos de cara al jugador coherentes (hoy se mezcla "Buscá" con "juega"; elegir una forma).
- No debilitar ni saltear pruebas. Lo que no se pueda probar, declararlo.
- Informar avance en hora de Buenos Aires.
