# Fase 7: peso y tiempo de arranque web

## Pedido (textual)
"ok si hace eso como siguiente fase se publique o no y dame el antes y despues peso antes y despues hace todo y te autorizo a todo"
Objetivo previo: "que pese lo menos posible el arranque y que el arranque inicie lo mas rapido posible".

## Cuándo
Después de cerrar la fase 5, esté publicada o no. No mezclar con el refactor.

## Plan (consulta a Opus, 2/1; solo lectura, ahorros sin confirmar con build)
Medido en un build web del 31/12 (antes de voces), MB gzip: shaders 105 (Lit 46, terreno 18), audio 27,
texturas 18, mallas 13,5, wasm 18 + metadatos 5. Publicado hoy: datos ~195 MB + wasm ~18 MB.
`Logs/cola/mkt_build.log` es de Linux: no usarlo como referencia web.
1. Solo web: sacar el pipeline PC del build, apagar GPU Resident Drawer, filtrar variantes (IPreprocessShaders).
2. Brotli en BuildWeb.cs. Mantener el descompresor de respaldo si itch no sirve Brotli nativo; comparar en celular.
3. Voces, música y sonidos en AssetBundles (StreamingAssets), bajados al usarse.
4. Niveles, mallas, texturas y shaders de efectos en AssetBundles por modo; shaders comunes en un bundle compartido.
5. Recorte de código con link.xml (delicado: ya rompió clases buscadas por reflexión).
Se hacen los cinco pasos, midiendo después de cada uno. Meta de arranque: 30-45 MB.

## Entregable: tabla antes/después (medida, no estimada)
Arranque (MB hasta el menú), descarga total, wasm, datos, peso por categoría comprimida, segundos hasta el menú
(red simulada de 20 Mbps), memoria en menú y tutorial. "Antes" = build publicado, medido antes de tocar nada.

## Cuidados
- Recorrer todos los modos y comparar capturas (materiales rosas o sin efecto).
- No borrar shaders del examen ni quitar los bloques de shaders de 4 MB (bajaron la memoria del menú).
- itch (sin confirmar): 200 MB por archivo, 500 MB extraídos, ~1.000 archivos. No subir miles de audios sueltos.
- Probar texturas ASTC/ETC2 para móvil (riesgo de memoria con DXT).
- Sin Cloudflare. No aflojar pruebas.

## Agregado del usuario (textual)
"Para la fase 7 quiero q agregues un tutorial muy simple para el rts y revisa que el catástrofes falta que sea con los mismos modelos"

- Tutorial de RTS muy corto: seleccionar, mover, atacar. Poco texto, iconos claros; con teclado/ratón y táctil; con voz solo
  donde ya haya orden de mover o atacar. MVC, SÓLID y event bus.
- Modo Catástrofes: soldados y personajes con los mismos modelos que el resto del juego. Entregar captura antes/después.
- Hacerlo después de la tabla antes/después de peso, y volver a medir al final, para no mezclar las dos cosas.
- Video explicando y haciendo el tutorial de RTS en modo móvil y en modo PC (textual: "agrega que quiero un vídeo
  explicando y haciendo el tutorial en modo móvil y modo pc"). Con rótulos o voz que expliquen cada paso, y con sonido.
