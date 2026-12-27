# Auditoría del material de marketing

Fecha: 27 de diciembre de 2026. Alcance: todo lo que hay en `Docs/Marketing_Final/` y el generador de `Tools/Marketing/`.

Método: se miró cada pieza (las 100 propuestas en hojas de contacto, las páginas del PDF, el arte de tienda a tamaño real y el tráiler segundo a segundo), se revisó de dónde sale cada captura y se contrastó el texto con el código del juego. No hubo prueba con jugadores: las decisiones son criterio de diseño.

## Qué pide la consigna y cómo queda

| Pedido | Dónde está |
|---|---|
| Logo final | Propuesta 20, `kit_recomendado/logo_final.jpg` y `kit_recomendado/steam/logo.png` (fondo transparente) |
| Tráiler (no teaser) | `trailer/Strategic_Point_trailer.mp4`, 64,6 s, 1080p, con los siete modos |
| Arte vertical | Propuesta 60, `kit_recomendado/arte_vertical.jpg`, `steam/library.png` y `steam/vertical.png` |
| Arte horizontal | Propuesta 80, `kit_recomendado/arte_horizontal.jpg`, `steam/main.png`, `header.png` y `small.png` |
| Arte del ejecutable | Propuesta 40, `kit_recomendado/icono.ico` e `icono.png` |
| Descripción con imágenes y GIF | Propuesta 100, `kit_recomendado/descripcion.jpg` y `pagina_tienda.html` |
| Presentación prolija, tipo página de Steam | `pagina_tienda.html` (abrir con el navegador) y el PDF de 100 propuestas |

## Hallazgos, de más grave a menos grave

### 1. Grave: las 20 descripciones usaban capturas viejas

Las propuestas 81 a 100, incluida la recomendada, tomaban sus imágenes de `Informes/BUGS_231_255` y `Informes/PULIDO_UI`. Son del 31 de octubre y del 7 de noviembre, muestran arte anterior, y cinco venían de la carpeta `antes/`: eran capturas de errores antes de corregirlos.

Corregido: ahora salen todas de `Assets/Validacion~`, de las tandas del 14 y 15 de diciembre, las mismas que usa el tráiler. Como el nivel es nocturno se aclaran (brillo y saturación) y se dice en el PDF. La página de Sal Negra perdió su captura porque no hay ninguna de ese modo en diciembre.

### 2. Grave: al héroe del arte principal no se le veía la cara

En la cápsula principal, la cabecera, las verticales, el ícono y el fondo de biblioteca, el soldado azul estaba de frente con la cabeza gacha: se veía un casco verde sin cara y las piernas inclinadas hacia atrás. Era la imagen que más se repite (propuestas 40, 60, 80 y 100, la tapa del PDF y las placas del tráiler).

Corregido: dispara de tres cuartos, con la cara a la vista y el fogonazo del fusil. En las piezas horizontales además ocupa más cuadro. El médico se alejó del título.

### 3. Grave: el tráiler no avisaba qué era recreación

Las tomas de Zombis, RTS, Dominio, Bandera y MOBA son animaciones hechas con los modelos del juego, no partida grabada. Solo lo decía una línea chica en la placa final.

Corregido: cada toma lleva arriba a la derecha «recreación animada» o «captura del juego». Si se agrega un clip real en `grabaciones/`, dice «partida grabada».

### 4. Medio: el tráiler transcurría sobre pisos vacíos

Las tomas de campaña, zombis y cierre eran soldados sobre un plano de color.

Corregido: campaña, zombis y cierre ocurren dentro del nivel del juego (`SM_Nivel_Completo`: calle, edificios, puesto de control), y la batalla de RTS dentro de `SM_Nivel_RTS2`. Dominio y Bandera sumaron árboles, barricadas, cajas y un tanque.

### 5. Medio: ritmo y gancho del tráiler

Los cortes no seguían la música, la placa final duraba 6 s y nada decía cuántos modos hay.

Corregido:
- La música va a 155 pulsos por minuto. Cada toma dura un número entero de pulsos y los cortes caen sobre el pulso.
- La sección de modos entra a los 29,8 s, justo cuando la música sube.
- Antes de esa sección hay una placa «7 MODOS · UNA ESCUADRA», y cada rótulo de modo dice «MODO n DE 7».
- Las explosiones sacuden la cámara y los soldados que apuntaban quietos ahora se mueven o disparan.
- La placa final dura 4,6 s y lleva la frase «Comandá la escuadra. Peleá en ella.» y los siete modos.
- Duración total: de 74,5 s a 64,6 s.

### 6. Medio: capturas nocturnas apagadas

Corregido en el tráiler y en las descripciones con más brillo, saturación y nitidez. Siguen siendo imágenes fijas con un acercamiento lento.

### 7. Medio: no había una presentación tipo página de tienda

Corregido: `pagina_tienda.html` junta tráiler, capturas, descripción, GIF, modos, roles y controles. Es una maqueta: no imita a ninguna tienda real ni pone precio.

### 8. Menor: afirmaciones sin respaldo en los textos

- «Descargá la demo»: no hay demo publicada. Cambiado por «Reuní la escuadra. Tomá el punto.»
- «Mando: compatible»: en el código solo aparece lectura de mando en algunos modos. Se sacó la fila.
- «Primera persona: apuntás, te cubrís, disparás» estaba sobre una captura que no es en primera persona. Cambiado el epígrafe.

### 9. Menor: los personajes pisaban el título en las verticales nuevas

Al cambiar la pose, las piernas del héroe quedaban detrás del título en las dos piezas verticales. Se subió el encuadre. `Tools/Marketing/titulo_libre.js` compara la máscara de los personajes con los píxeles del título en las cinco piezas con texto: da cero píxeles pisados en todas.

### 10. Menor: el logo final iba sobre un degradé marrón liso

Ahora la propuesta 20 lo muestra sobre el arte de campaña desenfocado, igual que la placa del tráiler.

## Qué se verificó y cómo

- Arte de tienda: mirado a tamaño real y con `titulo_libre.js` (0 píxeles de personaje sobre el título en main, header, small, vertical y library).
- Tráiler: los 1.325 cuadros animados se renderizaron en un solo proceso. `flick.py` marcó ocho cuadros; se miraron y son el temblor de cámara y el inicio de explosiones, con texturas completas. Se revisaron hojas de contacto del video final y cuadros a tamaño real.
- PDF: 112 páginas, revisadas la tapa, la guía de lectura, las cinco recomendadas y las páginas de kit.
- `pagina_tienda.html`: abierta a 1280 y a 390 px de ancho, sin imágenes rotas ni desborde horizontal.
- Procedencia de capturas: fecha de cada archivo según el historial del repositorio.

## Qué sigue flojo

1. **No hay partida grabada.** Es lo que más le falta al tráiler. Acá no hay editor de Unity, así que cinco de los siete modos se muestran con recreaciones. Grabando clips de 1920×1080 y dejándolos en `Tools/Marketing/grabaciones/<toma>.mp4`, `assemble.js` los usa en lugar de la recreación (nombres en el README del generador).
2. **Las capturas reales son pocas, fijas y nocturnas.** Solo hay 41 de diciembre y muchas son menús. La de vista de mando trae abajo una línea de depuración («MODO DIOS», «reportar BUG»): se recorta, pero conviene sacar capturas limpias.
3. **Dominio, Bandera y MOBA** siguen sobre terrenos sencillos; los escenarios de esos modos los arma el juego por código y no se portaron enteros.
4. **Las escenas de zombis quedaron claras** para que se lean; perdieron algo de clima de terror.
5. **Las 100 propuestas:** de las primeras de cada bloque varias son ejercicios simples a propósito (el orden va de menos a más), y el bloque de logos es casi todo tipografía. No se rehicieron: se arreglaron las cinco recomendadas y las veinte descripciones.
6. **El logo final no tiene isotipo.** El ícono es el soldado, no una marca derivada del logo.
7. **Licencias de audio:** el tráiler solo usa `Action.mp3` («Volatile Reaction», Kevin MacLeod, CC BY 3.0, con crédito en la placa final y en la página) y efectos listados en `Assets/_Project/Resources/Audio/CREDITS.txt`. La música `SA_*` del juego no tiene licencia declarada y no se usó.
8. **Sin prueba con personas.** Ni el orden de las propuestas ni el puntaje de las iteraciones miden preferencia real.

## Preguntas que pueden hacer en la defensa

- **¿El tráiler es partida real?** En parte. Las tomas rotuladas «captura del juego» salen del juego; las rotuladas «recreación animada» están hechas con los modelos, texturas y animaciones del juego fuera de Unity.
- **¿Por qué el arte no lleva frases?** Las cápsulas de tienda admiten solo arte y nombre del juego, y el fondo de biblioteca va sin texto.
- **¿Por qué ese soldado?** Uniforme azul sobre fondo naranja: colores complementarios, se separa del fondo en miniatura. Los anillos verdes de selección cuentan la parte de estrategia sin texto.
- **¿Qué roles se juegan en campaña?** Asalto, Francotirador y Médico.
- **¿Tiene multijugador en línea?** No. Los modos son para un jugador, contra IA.
- **¿De dónde sale la música?** «Volatile Reaction», de Kevin MacLeod, licencia Creative Commons BY 3.0, con el crédito puesto.

## Cambio posterior

El tráiler se rehízo: cinemática inicial y todas las escenas animadas, sin capturas.
Lo que este informe dice sobre capturas y duración del tráiler describe la versión anterior.
