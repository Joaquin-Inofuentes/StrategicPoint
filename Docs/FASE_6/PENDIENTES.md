# Fase 6: pendientes

## Interfaz (parte U)

Otros tamaños (2400x1080, 1024x768, 844x390), medidos antes de unir la parte táctil; sin arreglar por decisión de alcance:
- Cartel de inicio encima del objetivo (Dominio, Bandera, Olas) en los tres.
- Cabecera encima del título en la tarjeta del tutorial.
- No se volvió a pasar la prueba en estos tamaños con el último código.

En 1280x720, 1920x1080 y 1600x720 la prueba de pantallas da 12 fallas:
- 9: cartel de inicio encima del objetivo (Dominio, Dominio Bruma, las dos Bandera, Olas), en 1280 y 1920.
- 2: cabecera y título del tutorial a 1600x720.
- 1: el nombre «HELICÓPTERO: PUERTA ABIERTA» sale de la zona segura en los mapas de vehículos a 1600x720.

Sin comprobar: HUD manejando (vehículos) y de tanque, y el celular real.
La prueba completa en una sola pasada cayó una vez con segfault del Editor; se corre en dos (`-pantallas menu,carga,n1,niveles,tutorial,dom` y `-pantallas extra`).
