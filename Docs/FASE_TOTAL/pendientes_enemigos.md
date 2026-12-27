# Bestiario (agente enemigos): estado al cerrar

Hecho: 112 tipos en 14 familias (`Assets/_Project/Resources/Bestiario/enemigos.txt`), codigo en `Assets/_Project/Scripts/Bestiario/`,
pantalla BESTIARIO en el menu de zombis, escena `SC_Zombi_Desfile`, supervivencia con el bestiario (opcion aparte; la normal no cambia).
Mecanicas base: 12 movimientos, 12 ataques, 11 defensas, 12 habilidades y 11 muertes (58, contando "Nada", "Ninguna" y "Cae"; 55 con efecto
propio). Los 112 tipos son combinaciones, no 112 mecanicas unicas.

Pendiente
- COH-BES-12 (bots superan 6 olas con el bestiario) FALLO en la unica corrida completa: cayeron en la ola 4. Despues se ajusto (los de sitio
  fijo brotan adentro de la arena, pegan 0.6, la horda comun se reduce) y NO se volvio a correr.
- COH-BES-01..11 y 13 pasaron antes de esos ajustes; volver a correr todo con `-coh COH-BES` (cambio la orientacion del blanco de prueba).
- Coherencia completa y suite sin correr con estos cambios.
- Desfile: se cambio camara, niebla y nombres por fila; compila, sin captura nueva.
- Sin probar en juego a mano: menu navegado, desfile en Play, sonidos (voces sintetizadas sin escuchar), equilibrio.
- El bestiario no se replica en el cooperativo en red ni aparece en campania, RTS, MOBA ni los otros modos.
- Capturas con `-executeMethod SP.EditorTools.BuilderBestiario.Todo -salida <dir>` (con XVFB=1).
