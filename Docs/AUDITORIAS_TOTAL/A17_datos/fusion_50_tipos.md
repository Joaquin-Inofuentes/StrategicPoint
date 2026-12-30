<!-- Informe de una tanda de solo lectura (subagente). Citas principales verificadas por sub09; ver A17.md. -->

## Auditoría sub31 (merge f904c597), rango `be3c3a3f..53d781bb`: solo bloqueantes

**No encontré bloqueantes.** Todo por lectura de diffs y código; no ejecuté nada. Hay tres altos de documentación y pruebas que conviene corregir antes de citar sub31.md como evidencia.

### 1. Regresiones en modos que funcionaban: ninguna hallada
Leí cada diff fuera de `S/Tropa/Tipos`:
- **Projectile / WeaponHolder**: `vidaExtra` vale 0 salvo que se llame a `Durar` y se reinicia en `OnSpawn`. `dispersionTiro *= ObrasDeTropa.FactorDeDispersion(owner)` devuelve 1 con el diccionario vacío (ObrasDeTropa.cs:117). No tocan daño, instakill ni fuego amigo.
- **WorldSimulationDriver**: una sola línea añadida tras `SimulacionTotal.Tick`, sin reordenar nada. `ObrasDeTropa.Tick` sale de inmediato sin tipos ni obras (ObrasDeTropa.cs:95).
- **ActivadorGoap, AiBrain.Vehiculos, RtsOrdenes.Pelear**: las tres ramas nuevas exigen `SoldadoDeTipo.De(s) != null` o `Conducta is ConductaDeTipo`. Una clase común no entra.
- **SoldierClasses**: la tabla pasa de 32 a 61 entradas (largo del enum); sin índice fuera de rango.
- **Catálogos**: los enums `ClaseDeTropa`, `TipoDeCompra` y `TipoDeUnidad` crecen solo al final y caben en un byte (red). `CatalogoDeUnidades.items` conserva el orden del enum.
- **RTS**: al seleccionar un edificio se muestra la página Línea (`PaginaDe` devuelve Línea si el edificio cambió). Ahí quedan las unidades de siempre con las mismas teclas: Cuartel 6, Centro 4, Fábrica 4, y hay 8 teclas. Tab pasa de página; `AlternarVista` (también Tab) vive en `PlayerInputDriver`, que el RTS no usa.
- **Tienda de Dominio**: `ElegirSeccion` vuelve a Línea; la página Línea trae lo de antes más 4 escuadras nuevas.
- **Rival, opción 3c9d03e4**: el valor de fábrica es apagado, `PlayerPrefs.GetInt("sp_rival_especialistas", 0)` (CatalogoDeTropa.cs:17).
  - Dominio apagado: `ConEspecialistas` devuelve el pedido en el primer término del `if`, sin tocar contadores (ComandanteIA.cs:189). Los 50 tipos y las escuadras nuevas llevan `elijeLaIA: false`, y el único recorrido de `Todos` filtra por eso (ComandanteIA.cs:222).
  - RTS apagado: `Infanteria[producidas % Infanteria.Length]`, idéntico a antes (RtsIA.cs:194).
  - Bandera y Horda no cambian con la opción apagada.
- **Red**: `SoldadoDeTipo.Empezar` corta con `Sesion.EnRed` (línea 51), en anfitrión e invitado por igual. Sin conducta, `De()` devuelve null y las ramas nuevas no corren, así que no hay desincronización por conducta. El tipo es comprable en red como ficha sin conducta, y está declarado.
- **Guardado**: Dominio y RTS no guardan partida. La campaña (`PartidaGuardada`) no usa tipos. No aplica.

### 2. Pruebas
- **`UNI-OFERTA-01` y `-04`** (las 33 líneas de Unificacion.cs): no quedan más débiles. La 04 cambia "botones ≥ opciones" por "cada unidad exactamente una vez entre páginas, ≤15 botones, ≥4 por página".
- **Pruebas ajenas tocadas en el rango**: solo `PilotoDeNiveles.cs` (+63) y la nueva `CivilTrabado`, ambas de la coordinación. `coherencia_lentas.txt` suma `UNI-TIPO-CRUZ 600` y `UNI-TIPO-OBSERVABLE 400`.
- **`UNI-TIPO-OBSERVABLE` (a363265b)**: sí mide desde fuera (camino, distancias, daño, tiros, vida y balas ajenas, dispersión, miradas). La comparación con y sin conducta usa las mismas semillas y anula solo `Brain.Conducta`. Sus límites van abajo como alto.

### 3. Registros
- **Huella**: recalculé `JugarTipos.Huella` sobre el árbol (26 .cs de `Tropa` no-Editor, MD5 del texto concatenado) y da `5aeead3a381a62c2b155876e1fe444b1`, igual a la línea 1 del tsv. Ningún commit toca `Tropa` no-Editor después de 186e20ac, anterior al registro.
- **"200 de 200 desde cero"**: coherente con el archivo. Tiene 200 OK, 0 FALLA, `# arranques 1` (una reanudación escribiría 2) y `# excepciones 0`. Respecto de b4dfa1d2 cambian 38 filas de Dominio, 38 de Horda y 8 de RTS. Las 50 de arena son idénticas, lo esperable con semilla y dt fijos, pero por eso el archivo no distingue arena rejugada de arena copiada.
- **Reanudación** (JugarTipos.cs:107-120): solo retoma si la huella coincide y no se pasa `-desdecero`. Una FALLA no se reintenta. Sí puede mezclar filas: ver alto abajo.
- **"Quinta de cinco corridas"** (b4dfa1d2 y 1b5cc59a): en el repo está solo la última. De las otras cuatro no hay datos.

### Altos
- **sub31.md está desactualizado y el plan lo cita como fuente.** Su último commit es adc5c568, anterior a todos los ajustes del arnés.
  - `PLAN_FASE_TOTAL.md:469` dice "con qué ajustes del recorrido: sub31.md", y sub31.md no menciona ninguno. Los ajustes están en JugarTipos.cs:266-400: comandante rival apagado, escuadra propia invulnerable y pasiva, teletransporte al frente, `CapasDeCabeza = 999`, recompra y regalo de unidades, tanda en calma, −65 % de vida al Piloto y otro −30 % si se cura, minas y vehículos puestos a mano.
  - Dice "Rival de Dominio: los 50, uno de cada 3" sin mencionar que viene apagado.
  - Su portón es sobre `4c9c21c8`; no lista `UNI-TIPO-OBSERVABLE`, `-VEHICULO` ni `-CAIDA`.
  - No afirma animaciones ni video falsos: "Animaciones: no hay 50" y "Video: PENDIENTE".
- **`UNI-TIPO-RIVALES` no ejercita `RtsIA`**, ni prendida ni apagada, aunque su comentario y sub31.md dicen "y la IA del RTS". Además, su control de valor de fábrica es tautológico: compara `Activos` con la misma expresión que lo define (ChecksCoherencia.Tipos.cs:303).
- **`UNI-TIPO-OBSERVABLE` cuenta medidas correlacionadas como diferencias separadas.** Pide 3 de 100 (5 situaciones × 20 medidas); camino, distancia final y distancia mínima cuentan por separado, así que una sola diferencia real puede sumar 3. El control de azar cubre 6 de 52 clases.

### Medios
- La huella excluye `/Editor/` y todo lo de fuera de `Tropa` (RtsOrdenes, AiBrain.Vehiculos, ComandanteIA, Tienda): un registro reanudado puede mezclar filas jugadas con arnés o código de modo distintos, y `UNI-TIPO-JUGADO` no lo nota.
- El tsv no lleva commit ni fecha, solo la huella.
- `UNI-TIPO-CLASES-DE-SIEMPRE` compara números de ficha y disparo aislado, no conducta. `clases_base.tsv` entró en el mismo commit que los tipos (12334b9e), así que su origen "de e5c7a317" no es verificable en git.
- `UNI-TIPO-RTS-PELEA` prueba 3 de los 50 tipos.
- Con la tienda de Dominio abierta, `,` y `.` también disparan `TickArsenal` (PlayerInputDriver.cs:1534, sin guarda de tienda): sale el aviso "ACERCATE A UNA CAJA…" o cambia el arma si hay una caja cerca.
- `ObrasDeTropa.Marcar` no marca si el objetivo ya tiene `FiltroDeDano`, y nunca lo retira.
- La fila del plan dice "falta integrar" y ya está fusionado.

### 4. Plan §19 (línea 469)
Afirma que los 50 entran "como clases y equipo sobre los modelos originales, sin cuerpos ni esqueletos propios" y que **"No hay animaciones nuevas"**. No dice haber cumplido "con sus animaciones". Sobre la decisión: "la sesión principal transmitió el 28/12 que es decisión del usuario; **el coordinador no vio esa frase**". Lo declara como no verificado de primera mano. Dice que el rival viene "apagado de fábrica: su dificultad no se midió", y eso coincide con el código.

### No comprobado
- Nada ejecutado: ni compilación, ni suite, ni las "664 de 678", ni que las pruebas lentas corrieran sobre 53d781bb.
- Las 50 conductas de `Tropa/Tipos/Conductas` (nulos, divisiones) no las leí.
- Los defectos plantados que lista sub31.md.
- Orden de inicialización estática entre los dos archivos parciales de `CatalogoDeTropa`.
- El menú de Dominio reacomodado, visto en pantalla.
- Que la arena de 53d781bb se haya rejugado de verdad.
