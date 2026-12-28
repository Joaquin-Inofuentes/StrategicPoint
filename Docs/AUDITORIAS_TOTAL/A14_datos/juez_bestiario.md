<!-- Informe de la tanda de solo lectura (subagente) sobre el juez del bestiario. Citas principales verificadas por sub09; ver A14.md §4. -->


# Auditoría del proceso "110 de 112" del bestiario (solo lectura, HEAD `ae249050`)

**Veredicto: A13-01 queda PARCIAL, muy cerca de arreglado.** El defecto estructural de A13-01 no se repite de forma demostrable. La independencia, sin embargo, descansa en algo que git no puede probar, y la declaración tiene tres inexactitudes.

No corrí Unity ni reproduje ningún número; todo sale de git y de leer código y datos.

## 1. Cronología (28-12-2026, UTC; todos los autores figuran como "Claude", distingo por `Claude-Session`)

| Commit | Hora | Sesión | Qué |
|---|---|---|---|
| `e2c0abeb` | 08:56:25 | coord | Base (conteo 101) |
| `29d7fddc` | 09:33:43 | coord | Integra A13; base común de sub14 y sub26 |
| `6565c378` | 09:35:08 | sub14 (`…JmbVYPt57oRAKep7n`) | Búsqueda con margen, arenas de selección |
| `9cea6858` | 10:45:43 | sub14 | `Sala` libera la malla de navegación |
| **`2d6496ae`** | **11:30:41** | **sub26 (`…JqJkAtSqHHLeTJugL`)** | **Crea `ChecksCoherencia.BestiarioJuez.cs`: arena fijada** |
| `69182177` | 11:30:41 | sub26 | `sub26.md` con el hash |
| `ef9e1b20` | 11:34:13 | sub26 | `juez_antes.txt`: 87 sobre `29d7fddc`, con la lista de los 25 que fallan |
| `646c78f8` | 11:38:11 | sub14 | Cambia 58 fichas ("sin correr ni leer validacion") |
| `d985b67d` | 11:51:33 | sub14 | niebla, luciernaga |
| `50ccf62a` | 12:16:24 | sub14 | 12 juegos de selección (8 sorteados); pregonero |
| **`be3a8816`** | **12:56:45** | sub14 | **30 fichas más; último cambio de fichas** |
| `88cfcfb6` / `4cceae47` | 14:01:31 / 14:01:32 | sub26 | Fusiona coord-total `45aa3475` y `be3a8816` |
| **`6bae1f30`** | **14:05:47** | sub26 | **`juez.txt`: 110 sobre `4cceae47`** |
| `c9c512fd` | 14:10:26 | sub26 | Conteo oficial pasa a la arena del juez; `conteo.txt` = 110; `TOT-BES-JUEZ` compara con `conteo.txt` |
| `c7c5f2b4` | 14:25:44 | coord (`…MfWDb1aKDgvDPzm5F`) | Integra sub14 y sub26 |

- **Arena del juez** (`ChecksCoherencia.BestiarioJuez.cs:23`): distancias 6,5 / 8,5 / 17,5 m, lado -1, semilla 5613, pilar (2,5; 2,5), barrera (-0,5; 7).
- **¿Anterior al último cambio de fichas?** Sí: 11:30:41 contra 12:56:45.
- **¿Cambió después de fijada?** No. `git diff 2d6496ae HEAD` sobre ese archivo toca solo comentarios y agrega la comparación con `conteo.txt`; la línea de parámetros es idéntica.
- **¿Cambios después de la medición final?** Ninguno que entre en ella.
  - `enemigos.txt` es idéntico entre `be3a8816`, `4cceae47` y HEAD.
  - `4cceae47..HEAD` en `Scripts` y `Resources` toca solo `conteo.txt`, `BestiarioJuez.cs`, dos líneas de `BestiarioTotal.cs` (cambio de arena) y dos archivos de `Historia`.
  - El 110 corresponde a HEAD.
- **Código entre la primera y la última medición:**
  - `ChecksCoherencia.Bestiario.cs` cambia 8 líneas (liberar malla, `UnloadUnusedAssetsImmediate` cada 500 salas).
  - `Zombis/Infectado.cs` cambia por la fusión de coord-total: es una extracción de `ArmarCuerpo`, solo modelo.
  - `BestiarioTotal.cs`, `Modulos.cs` e `InfectadoDeBestiario.cs` no cambian.
- **Cuántas veces se corrió la arena del juez:** al menos tres.
  - 87 (antes), 110 (final) y la corrida con `-escribirConteo` de `c9c512fd`.
  - Desde `c9c512fd`, `TOT-BES-CONTEO` la corre en cada portón.
  - `sub26.md` declara además dos corridas de referencia con la arena vieja: 101 antes y 112 después.
  - "Una sola vez" es cierto solo para "una vez después del rehecho".
  - La guarda de `MedirJuez` (`BestiarioJuez.cs:39`) se saltea borrando el archivo, así que no prueba que no hubo más corridas.

## 2. Fuga hacia sub14

**A favor de que no hubo fuga:**
- `2d6496ae` y `ef9e1b20` no son ancestros de ningún commit de sub14 (`merge-base --is-ancestor` falla para `6565c378`, `646c78f8` y `be3a8816`). La base común es `29d7fddc`.
- Son sesiones distintas. La arena, `TOT-BES-JUEZ` y el cambio del conteo oficial los escribió sub26; sub14 solo tocó `enemigos.txt`, `BestiarioBusqueda.cs` y `Bestiario.cs`.
- Las distancias del juez no coinciden con ninguno de los 12 juegos de sub14.
- Los 8 juegos sorteados salen de `new System.Random(20261228)` (`BestiarioBusqueda.cs:109`), una semilla que es la fecha y no parece elegida a medida.
- `646c78f8` se commiteó 4 minutos después de la lista del juez. Una búsqueda de 58 tipos no cabe en ese tiempo, así que esos cambios son casi seguro anteriores a la lista.

**Lo que no se puede descartar:**
- La arena y la lista de los 25 que fallaban quedaron en una rama declarada como pusheada (`sub26.md:4`) desde las 11:34. sub14 siguió ajustando hasta las 12:56.
- La única barrera es una frase en `sub26.md:7` ("sub14 no debe leer ese archivo"). Git no prueba qué leyó una sesión.
- **Los 25 tipos que fallaban en la arena del juez fueron todos cambiados**: 22 en `646c78f8` y los 3 restantes (`compas`, `babosa`, `pulpo`) en `be3a8816`.
- De los 30 de `be3a8816`, 12 están en la lista del juez; por azar se esperarían unos 6,7 (hipergeométrica, p ≈ 0,008).
- Hay una explicación inocente: son los tipos frágiles, y `sub14.md:19-20` ya listaba `pulpo`, `compas` y `babosa` como fallas. Pero es el mismo patrón que denunció A13-01 y no se distingue con git.
- El "87 antes" fue una medición innecesaria que creó el riesgo. Con ella, el 110 es la segunda medición de la misma arena.

**Parecido de arenas:**
- La barrera del juez (-0,5; 7) con lado -1 es idéntica a la de `Seleccion3` (`BestiarioTotal.cs:31`).
- Según mi reconstrucción del generador, también coincide con el juego sorteado n.º 6 (4,5 / 10,5 / 17; lado -1; semilla 99; pilar 2,5/3; barrera -0,5/7). Reimplementé `System.Random` en Python y no lo verifiqué contra Mono.
- Los rangos de distancia son los mismos (3–8, 8–13, 13–18). El juez sorteó de la misma familia que la selección; es válido como validación, pero no es una arena lejana.
- El procedimiento del sorteo del juez no está registrado (ni semilla ni método), así que "sorteo único" no es comprobable.

## 3. Pruebas

**`TOT-BES-JUEZ`** (`BestiarioJuez.cs:86-108`):
- No mide: lee `Docs/FASE_TOTAL/sub/sub26_datos/juez.txt`.
- Puede fallar si:
  - falta el archivo o faltan `distintos=` / `total=`;
  - `medido` o `fijado` no son 40 hexadecimales;
  - `arena=` no coincide con la constante;
  - `total` difiere del catálogo, o las variantes no cierran con `distintos` y `total`;
  - `conteo.txt` no tiene `distintos=N` y la misma lista de variantes;
  - `distintos` es menor que 101.
- No verifica que `medido` exista ni que el catálogo sea el de ese commit. Si se cambia una ficha y el conteo sigue dando 110 con las mismas dos variantes, sigue en verde aunque el dato "independiente" ya no sea de ese catálogo.
- Un `juez.txt` editado a mano solo lo frena, indirectamente, `TOT-BES-CONTEO`.

**`TOT-BES-CONTEO`** (`BestiarioTotal.cs:350-380`):
- Sí mide en la corrida y compara texto exacto con `conteo.txt`.
- Desde `c9c512fd` mide D2 y D3 en la arena del juez (`:285`, `:295`).

**Criterios entre `e2c0abeb` y HEAD:** sin cambios.
- El diff de `BestiarioTotal.cs` son 4 líneas: comentario, `Responder(f, Validacion)` → `Responder(f, Juez)` y `RasgoEn(f, Validacion)` → `RasgoEn(f, Juez)`.
- Siguen igual: 25 % (`razon <= 0.75f`, `:269`), 15 % de fuego directo (`:338`), tolerancias de D2 (`:45-50`), 75 s de arena y D1 a menos de 2 casillas.
- `Modulos.cs` y `Siluetas.cs` no cambiaron (D4 intacto).
- Ninguna quedó más floja.
- `TOT-BES-RESPUESTA` salió de las rojas conocidas (`linea_base.tsv`, se quita `coh_falla TOT-BES-RESPUESTA sub14`). Es coherente con D3=0.

## 4. ¿"110 realmente distintos" mirando fichas?

Lector: `Catalogo.cs:109-126`, 11 campos `id|nombre|silueta|adorno|paleta|locomocion|ataque|defensa|habilidad|muerte|lema`. La familia es la silueta: 14 familias de 8. La descripción y el consejo se generan de las casillas (`Catalogo.cs:47-75`); solo nombre, adorno y lema son texto fijo.

**(a) Combinaciones**
- 0 firmas repetidas y 0 pares a una casilla: D1 se cumple.
- Pares a exactamente 2 casillas: 83 (antes 82).
- **Dentro de la misma familia se duplicaron, de 6 a 12:**
  - `garza`–`segador`, `tendido`–`vigia`, `lapa`–`babosa`, `lombriz`–`larva`
  - `rodado`–`nodulo`, `rodado`–`barril`, `niebla`–`medusa`, `brote`–`chimenea`
  - `incensario`–`antena`, `antena`–`campanario`, `cargador`–`volador`, `chillon`–`llanto`
- Homogeneización:
  - Muerte `Onda` pasa de 7 a 19 tipos.
  - En Raigon, 5 de 8 son `Fijo`, 4 de 8 atacan con `Rocia` (antes 2) y 4 de 8 mueren con `Onda`.
  - En Cabezon, 4 de 8 mueren con `Onda`.
  - Tipos cuya respuesta incluye "alejate 9 m o más": de 55 a 65.
  - Respuestas netas distintas: de 108 a 105. `enfermera`, `fosforo`, `babosa` y `sanguijuela` comparten la misma.

**(b) Muestra de 24** (2 por familia en 12 familias; 15 son de las 30 de `be3a8816`). Juicio sobre casillas y lema; no vi el juego.
- **Claramente distintos de sus hermanas (15):** pregonero, velador, relicario, cisterna, viuda, grua, anguila, larva, carbon, nube, corona, tabano, bombardero, globo_ojo, chillon.
- **Mismo cuerpo, movimiento y ataque que una hermana, con dos casillas secundarias de diferencia (9):**
  - garza (igual a segador salvo defensa y habilidad)
  - tendido (igual a vigia)
  - babosa y lapa
  - rodado (nodulo, barril)
  - incensario y antena (Raigon fijo que rocía)
  - volador y cargador
- En 5 de esos 9 el parecido lo creó el rehecho (garza, tendido, larva–lombriz, incensario, volador quedaron a 2 casillas; antes estaban a 3 o más).

**(c) Las 2 que no pasan** (iguales en `juez.txt` y `conteo.txt`)
- `tumor` (Levadura): D2, la defensa `Caparazon` no cambia el tiempo de combate.
- `cazador` (Montero): D2, la muerte `Onda` no mueve al jugador.
- Los dos ya fallaban en el 87 y fueron cambiados en otra casilla sin arreglarlo.

**(d) ¿Casillas raras para pasar?** En buena parte, sí.
- `BuscarVariantes -aplicar` (`BestiarioBusqueda.cs:46-68`) prueba todos los cambios de 1 o 2 casillas y aplica el más barato que pasa en los 12 juegos.
- `Guardar` reescribe solo las cinco casillas (`:75-88`); nombre, adorno y lema no se tocan.
- El costo (`:141-151`) protege algo la identidad, pero no lee el lema.

Ejemplos (lema fijo; casillas antes → después):

| Ficha | Lema | Antes → después | Coherencia |
|---|---|---|---|
| `nube` Nube Acida | "Llueve solo donde estas vos" | `Anida+Lluvia` → `Embiste+Rafaga` | Ya no llueve: embiste y muerde |
| `viuda` Viuda Roja | "La marca roja es lo unico que se ve" | `Acecha…Sigilo` → `Corre…Caparazon` | Dejó de ser invisible |
| `volador` Dinamitero | "Perdio la cuenta de las mechas" | `Anida…Mina` → `Cava…Escuda` | Sin minas ni explosión |
| `sauce` | "Sus raices te acercan al tronco" | `Cable` → `Rocia` | Ya no arrastra con el ataque; le queda `Iman` |
| `colgajo` Ahorcado | "Aparece colgando donde no habia nada" | `Cable+Sigilo` → `Rafaga+Caparazon` | Perdió cable y sigilo |
| `bombardero` | "Suelta sacos desde arriba" | muerte `Explota` → `Sana` | Un bombardero que al morir cura |
| `babosa` Baboso | "Deja el piso pegajoso" | `Telarana` → `Acelera` | Lo pegajoso queda solo al morir |
| `desertor` | "Huyo con el escudo antidisturbios" | `Evade` → `Escuda` | Coherente (contraejemplo) |

Otros coherentes: `relicario`, `velador`, `corona`. No es un vaciamiento general, pero el lema no entró en el criterio de elección.

## 5. Notas

- **`sub14.md` está vieja.** Su último commit es `592eeb44` (04:50). Dice "105 de 112" y "99", y `TOT-BES-RESPUESTA` en rojo. No menciona el 101, los 12 juegos, los cambios de hoy ni el 110. No declara reservas sobre el rehecho.
- **`sub26.md` coincide con código y datos:** arena, 87, 110, `tumor` y `cazador`, y el cambio de dos líneas. Reservas que sí declara:
  - el número depende mucho de la arena (87 contra 101 con el mismo catálogo);
  - la arena ya es conocida y el próximo ajuste necesita otro juez.
- **Inexactitudes en `sub26.md` y en la declaración:**
  - "Una sola corrida" omite que es la segunda de esa arena.
  - Entre el 87 y el 110 no hay 30 fichas cambiadas sino **70 de 112**. El 87 se midió sobre `29d7fddc`, antes de todos los cambios; "30" es solo el último commit.
  - "12 arenas propias": 4 son las ya vistas y 8 se sortearon después de fijado el juez.

## 6. Conclusión y hallazgos

**Número defendible hoy:** 110 de 112 pasan el criterio formal D1–D4 en una arena no usada para elegir, y "más de 100" se sostiene con margen de 9.

Reservas:
1. Es una sola arena y una sola semilla. El mismo catálogo dio 87 y 101 según la arena, así que 110 es un punto, no un intervalo.
2. Es la segunda medición de esa arena, y el no-contacto de sub14 con la primera no es verificable.
3. Es "distintos según un bot". D2 acepta cualquier diferencia medible (1 punto de daño o 0,25 s); no mide que el jugador los distinga.
4. La arena ya está quemada: es la del conteo oficial.

| Id | Grav. | Evidencia | Se esperaba | Hay |
|---|---|---|---|---|
| J-01 | M | `ef9e1b20` (11:34, lista de 25) en rama pusheada mientras sub14 ajustaba hasta `be3a8816` (12:56); 25 de 25 cambiados; 12 de los 30 finales en la lista (p ≈ 0,008); `sub26.md:7` | Juez que no publica resultados por tipo antes de que termine el ajuste, o que mide una sola vez al final | Primera medición publicada con detalle; la independencia depende de una instrucción escrita. Sin ancestro ni prueba de lectura |
| J-02 | M | `git diff e2c0abeb HEAD -- enemigos.txt`: 70 fichas (58 + 2 + 1 + 30 con solapes); `sub26.md:9,16` | Declarar qué cambió entre 87 y 110 | Se declara "30 rehechos"; son 70 de 112 |
| J-03 | M | `BestiarioBusqueda.cs:46-88,141-151`; fichas `nube`, `viuda`, `volador`, `colgajo`, `bombardero`, `sauce`, `babosa` | Rediseño coherente con nombre y lema | Búsqueda automática de casillas; el lema no se reescribe y en al menos 7 contradice la mecánica |
| J-04 | M | Pares intrafamilia a 2 casillas: 6 → 12; `Onda` 7 → 19; Raigon con 4 `Fijo+Rocia` | Más distinción tras el rehecho | Las familias se parecen más por dentro; D1 sigue pasando por el mínimo |
| J-05 | b | `Docs/FASE_TOTAL/sub/sub14.md` (último commit `592eeb44`, 04:50) | Nota de la dueña al día (A13 ya lo pidió) | Dice 105 y 99; nada del 101, de los 70 cambios ni del 110 |
| J-06 | b | `BestiarioJuez.cs:86-108` | Prueba que ate el dato al catálogo medido | Lee un archivo; no verifica `medido` contra el catálogo |
| J-07 | b | `sub26.md:5`; `BestiarioJuez.cs:23` contra `BestiarioTotal.cs:31` | Sorteo reproducible y arena fuera de la familia vista | Sin semilla ni método; barrera y lado iguales a `Seleccion3` |
| J-08 | b | `sub26.md` ("una sola corrida"); `BestiarioJuez.cs:39` | "Una sola medición" comprobable | Al menos 3 corridas de esa arena; la guarda se saltea borrando el archivo |

**Revisado sin hallazgo:**
- La arena no cambió desde `2d6496ae`.
- No hay cambio de fichas ni de código de medición después de `4cceae47`.
- Criterios y umbrales D1–D4 son idénticos a `e2c0abeb`.
- `conteo.txt` coincide con `juez.txt`.
- D1: 0 firmas repetidas y 0 pares a una casilla.
- sub26 y sub14 son sesiones y ramas separadas, sin ancestría cruzada.
- La línea base quitó la roja de `TOT-BES-RESPUESTA` en coherencia con D3=0.
- El cambio de `Infectado.cs` entre mediciones es solo de modelo.

**No comprobado:**
- No corrí el portón: ni el 110 ni el verde de `TOT-BES-JUEZ` y `TOT-BES-CONTEO` en HEAD están reproducidos.
- Horas reales de push y qué leyó cada sesión.
- La reconstrucción de los 8 juegos sorteados.
- Siluetas (D4) y comportamiento real de los módulos en `InfectadoDeBestiario.cs`.
- Cuánto daría el juez sobre `50ccf62a` (antes de los 30).

