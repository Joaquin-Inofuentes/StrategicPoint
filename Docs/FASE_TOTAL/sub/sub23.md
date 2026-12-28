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
RTS y olas. Dominio y bandera, partidas en Play (on = de fábrica, off = `-vfxmil no -decoradomil no`), primera serie de 20 por lado:

| Modo | piloto gana on / off | otros |
|---|---|---|
| bandera (10 río + 10 cantera) | 12/20 / 11/20 | capturas 26-20 / 25-23; todas terminan |
| Dominio (Cruce) | 10/20 / 3/20 | por meta 20 / 15; **no concluyente** |

sub20 había medido 8/20 en Dominio sin los catálogos. **Segunda serie en curso**; hasta cerrarla, el balance de Dominio queda sin
confirmar.

## Marcas (A11-09)

Renombrado: familia `hesco` → `gaviones`, `jeeps` → `todoterrenos`, valor `fenestron` → `entubado` (fichas, prefabs, escena
de galería, atlas, documentos; también `TipoDeUnidad.Jeep` del RTS). Conteos iguales (1338 geometrías).
Revisadas y dejadas por ser términos genéricos hoy: `jersey` (barrera), `quonset` (galpón), `bailey` (puente), `concertina`,
`gatling`/rotativa, `molotov`. Los nombres visibles (`nombre=`) son genéricos o inventados. La revisión fue por lista de
palabras y lectura, no una búsqueda de marcas registradas.

`Docs/AUDITORIAS_TOTAL/A11.md`, citado por el encargo, no estaba en la rama: se trabajó con la descripción del encargo.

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

`sub23_capturas/`. Desde el suelo el decorado se ve discreto en los niveles rodeados de muros o rocas altas (bandera, Dominio),
porque queda detrás; donde más se nota es en N3, N4, N5 y las arenas de olas.
