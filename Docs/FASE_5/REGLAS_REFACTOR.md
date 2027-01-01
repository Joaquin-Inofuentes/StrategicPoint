# Reglas de refactor (fase 5)

Manda Docs/PLAN_FASE_5_FABLE.md. Esto es lo que cada tanda cumple.

## Alcance
- "Juego" = Assets/_Project/Scripts sin Editor ni pruebas. Ahí se miden los umbrales.
- No se promete MVC/SOLID en todo: reglas que impiden empeorar, puntos calientes y 4 canales (analytics, sonido, efectos, red).
- Los archivos de 300 a 600 líneas quedan fuera.
- Fuera de alcance (solo no pueden subir): red directa 567, singletons 85, capas 221, métodos largos 623.

## Prohibido
- asmdef, contenedor o framework de DI (pasar dependencias por constructor es lo pedido), quitar singletons en masa,
  formateo masivo.
- Crear `partial` nuevos.
- Renombrar o mover MonoBehaviour/ScriptableObject, campos serializados o namespaces serializados.
- En tandas de refactor, tocar escenas, prefabs, .asset o .meta existentes. Nunca código de terceros.
- Mezclar arreglos o cambios de comportamiento con refactor; arreglar las 12 rojas en una tanda.
- Borrar o aflojar pruebas. Contar `partial` como SOLID. Compactar código para bajar líneas.
- Commitear Photon, App ID, Assets/csc.rsp o claves.
- Editar Sonido/Usuario/ y Resources/Audio/ mientras esté abierta claude/musica.

## Estructura
- Se mide por TIPO (suma de sus partials): nuevo, 300 líneas como mucho; uno que ya pasa de 300 no crece.
  Editor y pruebas se miden por archivo.
- Gigante "hecho": el MonoBehaviour queda como fachada de 400 líneas o menos con mismo nombre, archivo, GUID,
  campos serializados y miembros públicos; la lógica va en clases C# planas de 300 o menos, armadas por constructor.
- Herencia para repartir un gigante: profundidad máxima 2 (`Contexto` abstracta → parte `sealed`). Las llamadas entre partes van
  por campos inyectados en el constructor, con reenvíos del mismo nombre que genera mover.py. Una cadena es un partial disfrazado.
- Cero singletons y búsquedas en escena nuevos. Única excepción: el bus, que se limpia al arrancar.
- Core, Combat, Actors, Ai, Vehicles y Dominio no suman referencias a Presentation, UI, Efectos, Vfx, Sonido ni CameraRig.
- Bus: canal = consumidor (audio, analytics, efectos), no evento. Eventos struct sin asignaciones, un archivo de catálogo
  por canal (lo edita solo el integrador), un suscriptor por canal; en caminos calientes, agrupar o limitar.
- Mover, no reescribir: el modelo da el plan (método → archivo) y un script mueve los rangos.

## Tandas
- El tope de diff cuenta solo lo escrito a mano; lo movido que N1 verifica idéntico no cuenta.
- Haiku: 8 a 12 archivos, diff de 500 líneas como mucho. Sonnet en >600: 2 a 4 archivos del mismo subsistema.
  Gigante: un archivo por tanda.
- Rama corta, unida en verde. Dos arreglos fallidos: se descarta y va a "lista difícil" en ESTADO_REFACTOR.md.
- Sesión nueva por tanda, con los archivos exactos; contexto de 120k como mucho; nadie explora.
- Máximo 2 Sonnet + 1 Haiku + 1 integrador; archivos disjuntos.

## Verificación
- N1 (cada commit): `python3 Tools/Fase5/verificar.py --base <commit de arranque de la tanda>`: compila, trinquete,
  guardia de diff, GUID del .meta, campos serializados y miembros públicos de cada tipo tocado, líneas movidas y pruebas.
  Toda diferencia de firma falla.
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

## Orden
- AudioDirector y GenericSfx junto con el bus de audio; PlayerInputDriver (Radial, Vehiculo, Rts, núcleo); Vehicle;
  Secuencia. Piloto: TutorialManager.

## Fase de celular (va antes que la Etapa 1)
- Código nuevo en archivos nuevos de 300 líneas o menos.
- PlayerInputDriver, TutorialManager y HUD: solo delegación, saldo neto cero o negativo por tipo, ningún campo
  serializado o público nuevo.
- Una sola fuente de entrada que entrega intenciones; nada de "si es táctil" repartido.
- Tutorial por datos. HUD de celular como vista aparte. Sonidos y analytics nuevos por un único adaptador.
- Escenas y prefabs: solo cambios aditivos y en commit aparte (`verificar.py --escenas`).

## Cortes
- Fin de etapa o de tanda unida. Al primer aviso fuerte del límite no se abren tandas; la que está en vuelo se une si pasa
  N2 o se descarta. Reservar 25 % para verificación, PDF y arreglos.
