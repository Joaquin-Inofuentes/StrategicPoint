# Fase 6: móvil, táctil y UI (pedido del usuario, 1/1 02:1x BA)

Empieza cuando termine de aplicarse la fase 5.

## Pedido textual
"cuando termines de aplicar todas las fase5 Quiero que pruebes el tutorial básico desde móvil ya q en móvil no hay teclas wasd corrijelo y quiero un vídeo siendo q desde móvil debe funcionar y un vídeo de jugando los primeros 5 segundos normal en cada modo y inclusive el modo vehículos y revisa la UI Q se debería auto escalar con las pantallas ejemplo en mí celu es el tcl 30se revisa su resolución pero debería ser con cualquier resolución q ande bien y optimizado. Y faltó botón para táctil para cambiar a rts y dos y para seleccionar y dar órdenes en rts en táctil quiero que sea manteniendo un botón de la esquina inferior izquierda y luego con el otro dedo arrastrar para hacer el cuadro de selección. Y revisa que todas las UI se vean bien y legibles. Y recuerda aplicar bien mvc y sólid y bus event"

## Criterios de aceptación
1. Tutorial básico completable solo con el dedo: ningún paso pide WASD, ratón ni teclas; los textos y voces dicen el control táctil cuando el dispositivo es táctil.
2. Botón táctil para pasar de FPS a RTS y volver ("y dos" se interpreta así; confirmar si quería otra cosa).
3. RTS táctil: mantener un botón en la esquina inferior izquierda y, con otro dedo, arrastrar para dibujar el cuadro de selección; dar órdenes tocando.
4. UI que escala sola en cualquier resolución y proporción, respetando bordes seguros; texto legible. Referencia: TCL 30 SE, 720x1600 (20:9), en horizontal 1600x720. Probar además 1280x720, 1920x1080, 2400x1080, tableta 4:3 y vertical.
5. Video del tutorial jugado como en móvil, y video de los primeros 5 s de cada modo, incluidos los de vehículos.
6. MVC, SOLID y bus de eventos: la entrada táctil publica las mismas órdenes que teclado y ratón.
7. Rendimiento cuidado en móvil.

Nota: aquí solo se puede emular el móvil en Chromium (táctil y tamaño de pantalla); la fluidez en el celular real la prueba el usuario.

## Orden decidido por el usuario (1/1)
1. Cimientos de la fase 5 y música. 2. Fase 6 (móvil) y publicar. 3. Apenas esté publicado, lo pesado de la fase 5 (bus, gigantes, resto del plan) sin esperar al 4/1.
Esto reemplaza la espera al 4/1 de Docs/PLAN_FASE_5_FABLE.md. El resto del plan sigue igual (tandas cortas, cada una unida y publicable).
