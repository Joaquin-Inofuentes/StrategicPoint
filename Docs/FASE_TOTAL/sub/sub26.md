# sub26 · juez independiente del conteo del bestiario (rama `claude/sub26-validacion-bestiario`)

## Arena fijada antes de medir
- Commit que la fija: `2d6496aefa35e0994dae0add042dec6fcc0e9fad` (pusheado antes de la primera medicion).
- Archivo: `Assets/_Project/Scripts/Bestiario/Editor/ChecksCoherencia.BestiarioJuez.cs`. Sorteo unico de distancias, lado, semilla, columna y barricada
  (distancias distintas de las 15 usadas antes). Combate, bot, criterios D1-D4 y umbrales: los de `BestiarioTotal`, sin cambios.
- **sub14 no debe leer ese archivo ni los datos de `sub26_datos/` mientras ajuste.** Si la arena llega a usarse para elegir cambios, deja de ser validacion.
