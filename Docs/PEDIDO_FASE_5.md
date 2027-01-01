# Fase 5: mejora integral y limpieza (pedido del 31/12)

**Orden obligatorio.** No empieza hasta que la fase 4 esté terminada, con voz en todos los diálogos, probada y publicada.

## Pedido del usuario (textual)
"Cuando termines todo agrega las voces q faltan y factoriza y optimiza y ordena todo. Y aplica mvc y sólid en todo y bus event para redes, analytics, efectos visuales y sonoros y q todo sea legible y ordenado y optimizado y reduce líneas y cantidad de código q todo sea ultra optimizado y estandarizado. Pero primero termina lo que se está haciendo y después hace un plan para mejora integral y limpieza y luego pásale el plan a fable alto y aplícalo. Limpiar código aplicar principios y reducir ruido de código y ordenar y estandarizar. Encuentra patrones y optimiza con todos los principios de código. Y luego dame un informe PDF de antes vs después."

## Pasos
1. Medir el ANTES sobre el commit publicado de la fase 4 y guardarlo en Docs/FASE_5/antes: líneas y archivos, archivos de más de 300 y 600 líneas, uso del bus, interfaces, singletons, búsquedas de objetos, asmdef, llamadas directas a audio, duplicación, pruebas, memoria y peso del web, fps y basura por cuadro, tiempo de compilación.
   Referencia aproximada de claude/fase4 antes de unir las voces: 1.586 archivos de juego, 309.508 líneas, 236 de más de 300 y 50 de más de 600; sin asmdef.
2. Escribir el plan (patrones repetidos, orden por riesgo, qué se borra, qué se unifica, ensamblados, estándar de código, cómo se verifica cada paso).
3. Revisión y mejora del plan por una sesión con modelo fable y esfuerzo high (pedido explícito del usuario).
4. Aplicar el plan mejorado en claude/fase5, por tandas chicas, con pruebas después de cada tanda.
5. Publicar solo si todo pasa. Informe PDF antes vs después (con los mismos comandos de medición), diciendo también qué no se logró.

## Objetivos
MVC y SOLID; bus de eventos para redes, analytics, efectos visuales y sonoros; menos líneas y menos duplicación sin perder funciones; legible y estandarizado.

## Reglas
Las mismas de Docs/PEDIDO_FASE_4.md. No debilitar ni borrar pruebas para que pase. No compactar código ilegible solo para bajar líneas. No perder funciones. Commits y push seguidos.
