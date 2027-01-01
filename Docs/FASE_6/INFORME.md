# Fase 6: celular

Publicada el 1/1 11:24 (Buenos Aires), itch.io build 3022341, código 7d78b531e. Datos: 198.736.523 bytes.

- Tutorial básico solo con el dedo: 10/10. Tutorial completo: 30/36 (ver PENDIENTES_TACTIL.md).
- Botón VISTA (primera persona / RTS), SELECCIONAR + otro dedo para el cuadro, toque para ordenar, dos dedos para el zoom.
- Interfaz con una sola escala (EscalaDeUi). Quedan 12 fallas visuales menores en 1600x720, 1280x720 y 1920x1080 (PENDIENTES.md).
- Pantalla completa: la maneja la página, no Unity (Unity a veces quedaba dibujando sobre una textura borrada). 10/10 cargas bien.
- Portón completo: solo las rojas conocidas TOT-DDA y TOT-REN, más dos de fase 6 corregidas y vueltas a correr solas.
  TOT-VFX-COSTO en Dominio queda al límite: +0,64 ms y +0,49 ms (tope 0,5).
- Campaña en la punta: 11/12; Operación se trabó por el piloto automático y se ganó al repetirla.
- Memoria en el tutorial: unos 940 MB (la versión anterior, 894).
- Todo se midió en un celular simulado (1600x720). Falta un celular real.
- Videos: Tools/Linux/montar_tactil.sh con GrabadorDeJuego (sin sonido: el Editor sin ventana no lo mezcla).
