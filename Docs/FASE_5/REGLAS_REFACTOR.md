# Reglas de refactor (fase 5)

Manda Docs/PLAN_FASE_5_FABLE.md. Esto es lo que cada tanda cumple.

## Alcance
- "Juego" = Assets/_Project/Scripts sin Editor ni pruebas. Ahí se miden los umbrales.
- No se promete MVC/SOLID en todo: reglas que impiden empeorar, puntos calientes y 4 canales (analytics, sonido, efectos, red).
- Los archivos de 300 a 600 líneas quedan fuera.

## Prohibido
- asmdef, contenedor de inyección, quitar singletons en masa, formateo masivo.
- Renombrar o mover MonoBehaviour/ScriptableObject, campos serializados o namespaces serializados.
- Tocar escenas, prefabs, .asset o .meta existentes; tocar código de terceros.
- Mezclar arreglos o cambios de comportamiento con refactor; arreglar las 12 rojas en una tanda.
- Borrar o aflojar pruebas. Contar `partial` como SOLID. Compactar código para bajar líneas.
- Commitear Photon, App ID, Assets/csc.rsp o claves.
- Editar Sonido/Usuario/ y Resources/Audio/ mientras esté abierta claude/musica.

## Estructura
- Archivo nuevo: 300 líneas como mucho. Uno que ya pasa de 300 no crece.
- Gigante "hecho": el MonoBehaviour queda como fachada de 400 líneas o menos con mismo nombre, archivo, GUID,
  campos serializados y miembros públicos; la lógica va en clases C# planas de 300 o menos, armadas por constructor.
- Cero singletons y búsquedas en escena nuevos.
- Core, Combat, Actors, Ai, Vehicles y Dominio no suman referencias a Presentation, UI, Efectos, Vfx, Sonido ni CameraRig.
- Bus: eventos struct sin asignaciones, un archivo de catálogo por canal (lo edita solo el integrador), un suscriptor por
  canal; en caminos calientes, agrupar o limitar.
- Mover, no reescribir: el modelo da el plan (método → archivo) y un script mueve los rangos.

## Tandas
- Haiku: 8 a 12 archivos, diff de 500 líneas como mucho. Sonnet en >600: 2 a 4 archivos del mismo subsistema.
  Gigante: un archivo por tanda.
- Rama corta, unida en verde. Dos arreglos fallidos: se descarta y va a "lista difícil" en ESTADO_REFACTOR.md.
- Sesión nueva por tanda, con los archivos exactos; contexto de 120k como mucho; nadie explora.
- Máximo 2 Sonnet + 1 Haiku + 1 integrador; archivos disjuntos.

## Verificación
- N1 (cada commit): `python3 Tools/Fase5/verificar.py` (compila, trinquete, guardia de diff, pruebas de lo tocado).
- N2 (cada tanda unida, menos de 15 min): EditMode del subsistema y las comprobaciones que lista N1
  (`verificar.py --pruebas`).
- N3 (solo al cerrar etapa): `Tools/Linux/porton.sh <etiqueta>` y build web; rojas dentro de las 12 por nombre
  (Docs/FASE_5/antes/rojas_conocidas.txt); tamaño ±5 %; 10 min de prueba manual por modo (usuario). Publicar solo tras N3.
- Red: prueba manual con 2 clientes.
- Prueba que inspecciona un archivo movido: re-apuntar la ruta con la misma aserción y anotarlo en ESTADO_REFACTOR.md.

## Trinquete
- `python3 Tools/Fase5/trinquete.py`; `--bajar` después de cada tanda unida. Los umbrales nunca se editan a mano ni suben.
- Subir uno exige permiso explícito del usuario y queda anotado.
- Excepción temporal: Sonido/Usuario/ sin tope hasta unir claude/musica.

## Cortes
- Fin de etapa o de tanda unida. Al primer aviso fuerte del límite no se abren tandas; la que está en vuelo se une si pasa
  N2 o se descarta. Reservar 25 % para verificación, PDF y arreglos.
