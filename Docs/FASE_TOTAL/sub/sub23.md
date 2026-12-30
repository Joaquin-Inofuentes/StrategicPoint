# sub23 · Catálogos Mil dentro del juego

## Qué quedó encendido y qué no

| Integración | Estado de fábrica | Cómo se apaga | Medida |
|---|---|---|---|
| Efectos (`Vfx.Sustituto`, 254 fichas distintas en juego entre 12 niveles) | ENCENDIDO | CONTENIDO > EFECTOS DEL CATÁLOGO, `-vfxmil no` | ver rendimiento |
| Decorado: geometría, mobiliario, detalle de piso y mecanismos en N1–N5, Dominio, Bruma, bandera (2) y olas (3) | ENCENDIDO | CONTENIDO > DECORADO DEL CATÁLOGO, `-decoradomil no` | ver rendimiento |
| Polígono jugable de piezas (armas, vehículos, mecanismos) en `SC_TestLevel` | a pedido | CONTENIDO > POLÍGONO DE PIEZAS, `-poligonomil` | `TOT-MILJ-POLIGONO` |
| Armas o vehículos nuevos tirados en la campaña | NO | — | no se midió balance, así que no entran |

El decorado es **solo vista**: sin colisionadores y en la capa Ignore Raycast. Para que nada **parezca cobertura sin serlo**:

| Alto de la pieza | Distancia mínima a lo caminable (NavMesh) |
|---|---|
| hasta 0,45 m (pasto, piedras, escombro) | ninguna |
| de 0,45 a 0,8 m | 1,5 m |
| más de 0,8 m | 6 m |

`TOT-MILJ-COBERTURA` mide la distancia contra todos los triángulos del NavMesh: ninguna pieza alta a menos de 6 m.
Consecuencias: **N1, bandera y olas no tienen ninguna pieza alta** (quedan el detalle de piso y, en bandera, algo bajo), y lo
alto de N2–N5, Dominio y Bruma está lejos de la pelea. Fuera del NavMesh un jugador o un vehículo atraviesa el decorado.

**Tope de dibujo por nivel** (`TOT-MILJ-TOPE`, y el vestido lo respeta): 260 objetos y 450 000 triángulos agregados. Medido:
70 a 210 objetos y 0,11 a 0,34 millones. **No verificado en GPU**: el tope limita, no demuestra que dibuje bien.

**Fuera del catálogo:** `impacto:Agua` (queda la receta del juego). La lluvia lo pide por cada gota y el catálogo dibujaba
salpicaduras de 1 a 2 m que tapaban el piso en las olas (visto en el primer clip `mil_olas`).

## Rendimiento (`sub23_datos/rendimiento_on_off.tsv`)

MedirEscenas, misma máquina, 3 pares alternados on/off de 600 cuadros, CPU **sin dibujo**.

| Escena | p50 off → on (ms) | peor p95 on (ms) | basura media off / on (B) |
|---|---|---|---|
| operación | 5,90 → 5,34 | 10,45 | 29117 / 30693 |
| nivel 3 | 2,22 → 2,30 (+4 %) | 3,66 | 2793 / 4217 |
| nivel 4 | 2,04 → 2,08 (+2 %) | 2,67 | 3544 / 3440 |
| olas Estación | 1,07 → 1,08 (+1 %) | 1,56 | 359 / 3954 |
| MOBA | 0,82 → 0,82 | 1,09 | 99 / 185 |
| RTS | 4,39 → 3,53 | 6,85 | 6283 / 4392 |
| Dominio | 3,30 → 2,77 | 3,75 | 4223 / 5817 |
| bandera (río) | 2,87 → 2,77 | 3,62 | 2923 / 3414 |

Presupuesto del plan (p95 ≤ 16 ms y mediana ≤ +15 %): se cumple en las 8. **No se midió el costo de dibujar** (GPU, lotes,
triángulos): en esta máquina solo hay dibujo por software. Esta tabla se midió antes de alejar lo alto (con más objetos).

## Balance

`TOT-MILJ-PARTIDAS`: misma semilla con los catálogos apagados y encendidos, foto final idéntica en N1, N2, N3, N4, N5, MOBA,
RTS y olas. Dominio y bandera, partidas en Play (on = de fábrica, off = `-vfxmil no -decoradomil no`):

**Bandera: en la misma banda** (20 por lado, 10 río + 10 cantera): el piloto gana 12/20 con catálogos y 11/20 sin ellos;
capturas 26-20 contra 25-23; todas terminan. Las de cantera salieron más largas con catálogos (mediana 181 s contra 129 s,
10 partidas por lado); con esa muestra no se distingue del azar y no se repitió.

**Dominio (Cruce): el balance con catálogos NO quedó demostrado con partidas.** El piloto gana:

| Serie | Catálogos | Gana el piloto |
|---|---|---|
| sub20 (commit anterior) | no existían en juego | 8/20 |
| sub23, primera | apagados | 3/20 |
| sub23, primera | encendidos | 10/20 |
| sub23, segunda (cortada por pedido del coordinador) | apagados | 3/6 |

El medidor varía demasiado entre tandas para decidir. Queda la garantía estructural: `TOT-MILJ-VESTIDO` (NavMesh idéntico, sin
colisionadores) y `TOT-MILJ-COBERTURA` (nada alto cerca de lo caminable).

## Marcas (A11-09)

Renombrado: familia `hesco` → `gaviones`, `jeeps` → `todoterrenos`, valor `fenestron` → `entubado` (fichas, prefabs, escena
de galería, atlas, documentos; también `TipoDeUnidad.Jeep` del RTS). Conteos iguales (1338 geometrías).
Revisadas y dejadas por ser términos genéricos hoy: `jersey` (barrera), `quonset` (galpón), `bailey` (puente), `concertina`,
`gatling`/rotativa, `molotov`. Los nombres visibles (`nombre=`) son genéricos o inventados. La revisión fue por lista de
palabras y lectura, no una búsqueda de marcas registradas.

`Docs/AUDITORIAS_TOTAL/A11.md`, citado por el encargo, no estaba en la rama: se trabajó con la descripción del encargo.

## Pruebas de tiempo `MIL-*-COSTO` (pedido del coordinador)

Mismo tope y misma muestra. Antes: una sola pasada. Ahora: calentamiento, recolección de basura antes de cada tanda y la
mediana de las medianas de 5 tandas (`Mil/Juego/Editor/MedicionEstable.cs`). No es más débil: cada tanda mide lo mismo que
antes; solo quita el ruido entre corridas. El armado de piezas reusa sus listas de trabajo.

| Prueba | Tope | Antes (acá) | Ahora (acá) | Tandas |
|---|---|---|---|---|
| `MIL-PRE-COSTO` | 2 ms | 1,54 | 1,49 | 1,47–1,51 |
| `MIL-GEO-COSTO` | 2 ms | 1,18 | 1,09 | 1,09–1,11 |
| `MIL-VFX-COSTO` | 0,5 ms | 0,087 | 0,085 | 0,083–0,086 |

sub13 midió 2,26–2,46 ms en `MIL-PRE-COSTO` en su máquina. La mejora de acá es chica (3 %): **en esa máquina puede seguir en
rojo** y no se pudo probar.

## Portón

`porton.sh sub23b` sobre `444230d3` (con `claude/coord-total` 9ee19bcf integrado): **PORTON OK**. 0 errores CS, suite OK,
coherencia 531 con 12 rojas, todas de la línea base y ninguna de esta sesión; `COH-CTF-04B` ya no falla. No se corrió
`--rendimiento` completo (pedido del coordinador): `TOT-REN-MEDIANA` queda "no verificada". El renombre
`TipoDeUnidad.Todoterreno` se deja: las pruebas del RTS pasan (la única roja del RTS, `TOT-REN-RTS`, es de la línea base).

## Clips

`Video/mil_n3`, `mil_olas`, `mil_dominio` (`.mp4`, `.log.txt`, `.player.log.txt`, `.tsv`), grabados sobre `444230d3`, sin
excepciones. El decorado se arma de a 4 ms por cuadro: a 12 cuadros por segundo del grabador queda completo entre el segundo 12
y el 34; a 60 serían unos 6 s, durante los que van apareciendo objetos.

## Archivos ajenos o compartidos tocados

| Archivo | Qué | Por qué |
|---|---|---|
| `S/UI/Modos/AjustesDeContenido.cs` (sub04) | 2 interruptores y 1 botón | opciones de CONTENIDO |
| `Assets/ZzGrabador/Grabador.cs` | 1 línea (`ModoMil`) | clips `mil_*` |
| `S/Rts/RtsCatalogo.cs`, `RtsDirector.cs`, `RtsIA.cs` (sub15) | `Jeep` → `Todoterreno` | marca |
| `S/Vehicles/Vehicle.cs` | un comentario | marca |
| `S/Mil/Vfx/Controlador/EnganchesMil.cs`, `FxMil.cs` | encendido por `ContenidoMil`, variante por escena, soltar el efecto si el soldado vuelve al pool | A11-07 |

## Pruebas

`-coh TOT-MILJ` (OPCION, VARIANTE, VESTIDO, COBERTURA, TOPE, PARTIDAS, POLIGONO): 7 de 7 en verde.

**La partida automática de N1 no es repetible**, tampoco sin catálogos (6 corridas seguidas dieron 3 fotos distintas, una igual
a la de "con catálogos"; es un soldado a 0,3 m). `TOT-MILJ-PARTIDAS` repetía una sola vez y acusaba a los catálogos; ahora falla
si la foto con catálogos no sale en ninguna de 13 corridas sin ellos. La causa de la variación en N1 no está investigada.

## Capturas

`sub23_capturas/` (antes/después por nivel y `clips_finales.jpg`). Desde el suelo el decorado se ve discreto en los niveles rodeados de muros o rocas altas (bandera, Dominio),
porque queda detrás; donde más se nota es en N3, N4 y N5. En las olas solo se ve el detalle de piso.

## Tirón del primer efecto del catálogo (encargo del coordinador tras la medición de sub06)

**Causa:** el catálogo de efectos se leía en el primer disparo (138 familias buscadas por reflexión y 1374 fichas: 261 ms en
`prueba`), más unos 35 ms de crear las partículas. **Arreglo:** `Mil/Juego/PrecargaMil.cs` lo hace al arrancar el juego (en el
editor, 325 a 516 ms en total, antes del primer cuadro) y prepara los sistemas de partículas en cada carga de nivel; con el
decorado encendido también lee ahí sus catálogos.

Peor cuadro con `MedirEscenas` (ms), esta máquina, 300 cuadros, una pasada:

| Escena | sub06, antes | con catálogo, ahora | con `-vfxmil no` |
|---|---|---|---|
| prueba | 283 | 70 | 48 |
| nivel5 | 254 | 59 | 55 |
| derrumbe nivel 3 | 262 | 42 | 43 |
| derrumbe nivel 5 | 250 | 58 | 69 |
| secuencia artillero | 246 | 34 | 9 |

`TOT-MILJ-PICO`: el primer efecto de cada clave enganchada no puede costar 80 ms más que sin catálogo (medido 27 contra 13; sin
la precarga, 352 contra 15, y la prueba falla). `TOT-REN-PICO-*` leen la medición versionada de sub06: cambian cuando sub06
vuelva a medir. No se tocó `Scripts/Vfx`.
