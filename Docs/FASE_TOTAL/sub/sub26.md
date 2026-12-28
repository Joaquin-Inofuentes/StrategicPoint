# sub26 · juez independiente del conteo del bestiario (rama `claude/sub26-validacion-bestiario`)

## Arena fijada antes de medir
- Commit que la fija: `2d6496aefa35e0994dae0add042dec6fcc0e9fad` (pusheado antes de la primera medicion).
- Archivo: `Assets/_Project/Scripts/Bestiario/Editor/ChecksCoherencia.BestiarioJuez.cs`. Sorteo unico de distancias, lado, semilla, columna y barricada
  (distancias distintas de las 15 usadas antes). Combate, bot, criterios D1-D4 y umbrales: los de `BestiarioTotal`, sin cambios.
- **sub14 no debe leer ese archivo ni los datos de `sub26_datos/` mientras ajuste.** Si la arena llega a usarse para elegir cambios, deja de ser validacion.

## Primera medicion (antes de los cambios de sub14): **87 de 112**
- Sobre `claude/coord-total` `29d7fddc`, una sola corrida. Dato: `sub26_datos/juez_antes.txt`. Fallan D1=0, D2=23, D3=2 (`relicario`, `pulpo`), D4=0.
- Comprobacion del juez: cargandole en memoria la arena de validacion vieja (archivo temporal sin commit, borrado) da 101 con las mismas 11 variantes que
  `conteo.txt`. La diferencia con 101 es la arena, no el codigo.
- Lectura: el numero depende mucho de la arena. Las distancias sorteadas empiezan en 6,5 m (las arenas anteriores, entre 3 y 6 m); buena parte de D2 son
  rasgos de muerte y habilidad que no llegan a notarse. No se toca la arena: cambiarla despues de ver el resultado la invalidaria.

## Medicion final (con los cambios de sub14, `be3a8816`): **110 de 112**
- Sobre `4cceae47` (fusion de `coord-total` `45aa3475` y `be3a8816`), arena de `2d6496ae` sin tocar, una sola corrida. Dato: `sub26_datos/juez.txt`.
- Fallan 2, los dos por D2: `tumor` (la defensa no se nota, Tiempo) y `cazador` (la muerte no se nota, Arrastre). D1, D3 y D4: ninguno.
- De referencia, sobre el mismo codigo la arena de validacion anterior da 112 de 112; el numero que se informa es el del juez, 110.
- sub14 cambio las fichas (`enemigos.txt`) y su busqueda. El codigo de medicion no cambio (en `Sala` solo se libera la malla de navegacion).

## Que quedo cambiado despues de medir
- El conteo oficial (D2 y D3 de `Medicion()`) usa la arena del juez: dos lineas en `BestiarioTotal`. Mismos criterios y umbrales. `conteo.txt` = 110.
- `TOT-BES-JUEZ`: lee `juez.txt`, exige mas de 100 y que `conteo.txt` diga lo mismo.
- **Desde ahora esa arena ya es conocida.** Si se vuelven a ajustar fichas, el numero nuevo necesita otro juez con otra arena.
