# sub32 · Operación: giro de 180° y traba del piloto en Resistir

Rama `claude/sub32-operacion`, base `claude/coord-total` 658ab210. Todo medido en un contenedor Linux sin GPU, Unity 6000.6.2f1, en el
Editor (`JugarCampana`, entera o con `-capitulos n2`), con el mismo piloto del video (`Grabador.Nivel`, 12 cuadros por segundo, modo
dios). **No se probó con el ejecutable** (ver el final).

**Aviso sobre las medidas.** Este contenedor arrancó con los archivos de LFS como punteros (4993 archivos, 5,4 GB: texturas, mallas,
clips). Las partidas `a` a `m` de abajo se jugaron así, sin saberlo: la suite daba 4 fallas de assets y dos pruebas de historia
(`TOT-HIS-GUION`, `COH-HIST-06`) salían rojas. Tras `git lfs pull` todo eso pasa. Las partidas con el contenido real son las que dicen
"assets reales". La traba del registro (2.º piso) solo apareció con assets reales.

## 1. El giro de 180° cuadro por medio

**Cómo se midió.** `Grabador.Nivel` acepta ahora `-rastro <archivo>`: una línea por cuadro con el rumbo de la cámara, el giro, el lugar
y rumbo del soldado, si camina o pelea, el blanco, la esquina del camino, el punto al que mira y la meta.

**Causa (es del piloto, no del juego).** Con modo dios el soldado que se maneja corre x4: 34 m/s, que a 12 cuadros por segundo son
2,8 m por cuadro. El piloto daba una esquina del camino por alcanzada solo a menos de 0,8 m. Casi siempre la pasaba de largo sin caer
en ese círculo; al cuadro siguiente la esquina quedaba atrás, giraba 180° (el giro al caminar no tiene tope), corría otros 2,8 m, la
volvía a pasar y giraba de nuevo. Ejemplo del rastro (plaza de la mansión): el soldado alterna entre z = 224,07 y z = 227,75 con la
esquina en z = 226,92, y el rumbo entre 0° y 180°, 29 cuadros seguidos. El camino se recalculaba cada 12 cuadros (número par): salía
siempre del mismo lado y la oscilación seguía igual.

**Partida de referencia, piloto sin tocar** (658ab210 + el rastro; sin LFS): 753 vaivenes de cámara en 6753 cuadros (cuenta del
propio piloto); en los 5135 cuadros con rastro, **643 medias vueltas** (giro de más de 120° con el anterior de más de 120° al revés),
todas caminando:

| Fase | cuadros | medias vueltas | racha más larga |
|---|---|---|---|
| Infiltrar | 504 | 19 | 9 |
| Puestos | 271 | 33 | 19 |
| Centro de datos | 195 | 41 | 11 |
| Huir (0 a 4) | 1552 | 74 | 7 |
| Resistir: plaza | 852 | 369 | 29 |
| Resistir: planta baja, 1.er y 2.º piso | 512 | 70 | 21 |
| Resistir: azotea | 1162 | 31 | 23 |
| Extraer | 87 | 6 | 3 |

**Corrección** (`Assets/ZzGrabador/CaminoDelPiloto.cs`, usada desde `Grabador.Nivel`):
- una esquina cuya línea ya se cruzó está pasada, aunque no se haya pisado (no cuenta si es de otro piso);
- a una esquina cerrada (más de 40°) y a la última se llega caminando el último tramo (0,4 m por cuadro) en vez de corriendo;
- al final del camino, si la meta se movió se va derecho a ella.

**Prueba:** `GRAB-CAMINO-01` simula al piloto a su velocidad real con la regla vieja y la nueva. Con la vieja: más de 100 medias vueltas
en 240 cuadros y no llega; con la nueva: 0 y llega en 48 cuadros o menos. Falla si `Grabador.Nivel` deja de usar `CaminoDelPiloto`.

**Después.** Sin LFS, tres partidas con e2cbaa82: 108, 92 y 86 vaivenes (antes 753) y 2, 2 y 0 medias vueltas (antes 643). Con assets
reales y el código final (30296d8f), en la Operación de la campaña registrada: **83 vaivenes y 0 medias vueltas en 4934 cuadros**; en
el centro de datos, 0 y 0 en 119 cuadros (antes 48 y 41 en 195). De los 83, 62 son el atasco al pie de la mansión (ver el final).

## 2. La traba en Resistir

No es un defecto del juego: la fase se puede cumplir (el piloto de Editor de sub20 la completa 10 de 10). Eran defectos del piloto,
cada uno visto en el rastro:

| Qué | Dato | Corrección |
|---|---|---|
| **La del registro ("trabado en Resistir/0/SegundoPiso").** El piloto termina su camino en `NavMesh.SamplePosition(meta, 12 m)`, y con 12 m de radio esa función devuelve a veces un punto de otro piso. Con la meta en la terminal de las celdas (2.º piso) dio un punto del 1.er piso; el piloto bajó la escalera tras él y se quedó debajo de la terminal | Partida de campaña con assets reales: 232 s en (298,2; 7,3; 272,1), abandono. Registro del piloto en otra partida: meta (341,96; 17,05; 282,66), la muestra cae en (341,96; 6,52; 282,66), 10,5 m abajo, habiendo malla a 0,8 m de la meta | Si la muestra cae en otro piso se busca malla a la altura de la meta (radio 1,5 m, acercándose al piloto); y al final del camino, si la meta está en su piso, a menos de 20 m y sin pared en el medio, camina derecho a ella |
| La oscilación de las esquinas (punto 1). Cada ida y vuelta mueve más de 2 m, así que el aviso de traba no saltaba | 369 de 852 cuadros de la plaza y 70 de 512 dentro de la mansión | `CaminoDelPiloto` |
| Medía la distancia a los enemigos desde la cámara, que va unos metros detrás del soldado y gira con él: con un enemigo a cada lado, el "más cercano" era el que quedaba a la espalda, y cambiaba de blanco cada 0,4 s sin apuntarle a ninguno. Como el blanco cambiaba, tampoco saltaba "llevo 8 s sin hacerle daño" | 23 s quieto en el 1.er piso entre los enemigos 147 y 148 (a 1,2 y 5,5 m) | La distancia se mide desde el soldado |
| El camino se recalculaba una vez por segundo. Al pie de la mansión el camino de planta baja pasa junto a la escalera exterior de servicio (es del diseño: `OperacionBuilder.Caminos`); el piloto la sube sin querer, en un segundo ya está en el 1.er piso y sigue ahí, en planta, el camino de abajo: termina en la losa de arriba de la torre A, que en la malla de navegación es una isla | Parado en (306,4; 7,1; 283,0) 104 s en una partida y 232 s (abandono) en otras dos | El camino se recalcula 4 veces por segundo |
| Sin ruta no hacía nada útil. Además de esa losa, hay otra isla: el hueco bajo el segundo tramo de cada torre de escalera. Peleando en el primer tramo de la torre B lo empujaron fuera de la franja; desde ahí la malla más cercana era la del hueco, caminó hacia él y cayó adentro | Las mismas partidas, y la `p` (assets reales): 232 s en (338,9; 7,3; 258,4), abandono | A los 2 s sin ruta vuelve caminando al último lugar desde el que había camino entero. Si a los 10 s sigue sin ruta (hay una pared en el medio), se lo lleva a ese lugar con el mismo teletransporte que el piloto ya usaba para las trabas, y queda anotado (`TELEPORT por traba (sin ruta 10 s...)`) |

Una regla que probé y saqué: salir "por la puerta del carril" cuando queda sin ruta dentro de una torre (la del piloto de Editor de
sub20). No lo sacó de la losa (partida e) ni del hueco (partida p).

**Hipótesis descartada con una medida:** que la malla rehecha en partida (`NavMeshViva`) perdiera el 2.º piso. Una sonda de Editor
(no quedó en el repo) dibujó la malla del 2.º piso antes y después de rehacerla: igual, y el camino de la torre B a la terminal sale
entero (5 esquinas). En la partida trabada tampoco hubo rehorneado entre llegar al piso y bajar.

No se cambió el juego ni ningún límite del piloto (240 s por etapa, 6 s para el teletransporte por traba), y sigue en modo dios.

| Partida | Assets | Código | Resultado | Vaivenes | Medias vueltas |
|---|---|---|---|---|---|
| a | sin LFS | piloto sin tocar | ganada | 753 | 643 |
| b | sin LFS | + `CaminoDelPiloto` | ganada | 49 | 0 |
| c | sin LFS | + distancia desde el soldado, espera quieto | ganada (104 s parado en la isla) | 30 | 0 |
| d | sin LFS | igual que c | **abandonada**: 232 s en el 1.er piso (isla) | 77 | 0 |
| e | sin LFS | + salida por la puerta de la torre | **abandonada**: igual (la puerta no lo saca de la losa) | 87 | 0 |
| h | sin LFS | + recálculo 4/s y vuelta al último lugar con ruta, con un error mío (un salto de esquina que mandaba el teletransporte por traba a la última esquina) | **abandonada**: 232 s en planta baja | 43 | 0 |
| k, l, m | sin LFS | commit e2cbaa82 | ganadas las tres | 108, 92, 86 | 2, 2, 0 |
| campaña 1 | sin LFS | e2cbaa82 | n2 ganada (la campaña quedó 11 de 12: no se ganó n4, que juega otro piloto; `Mallas_Vegetacion_SC_Nivel4.asset` no cargaba) | 93 | sin rastro |
| campaña 2 | reales | e2cbaa82 | **n2 abandonada: 232 s en el 2.º piso** (la traba del registro); n4 ganada | 81 | 0 |
| n | reales | e2cbaa82 | ganada | 25 | 0 |
| campaña 3 | reales | e1c98697 (+ muestra de la meta en su piso, derecho a la meta a la vista) | n2 ganada; campaña 12 de 12 | 86 | 0 |
| p | reales | e1c98697 | **abandonada**: 232 s en el hueco bajo la escalera de la torre B (la regla de "salir por la puerta", copiada del piloto de Editor, lo empujaba 4 s contra una pared, lo soltaba 2 y volvía: el aviso de traba, que pide 6 s seguidos, no saltaba nunca) | 80 | 0 |
| q | reales | e1c98697 | ganada (4 teletransportes por traba) | 29 | 0 |
| campaña 4 | reales | **30296d8f (final)**: sin ruta 10 s, teletransporte al último lugar con ruta; sin la regla de la puerta | **n2 ganada; campaña 12 de 12** | 83 | 0 |
| s, t, u | reales | 30296d8f | **ganadas las tres** (3, 2 y 2 teletransportes por traba) | 80, 57, 90 | 0, 0, 1 |

## 3. La campaña

`Docs/FASE_TOTAL/historia_campana.tsv` quedó en **12 de 12**, escrito por una corrida entera de `JugarCampana` (campaña 4, 1230 s)
con assets reales y el código del commit 30296d8f; huella ce41803ed90fab8e13e5f413a7ce56a2 (la misma de antes: no cambió ningún
archivo de las carpetas que la componen). Operación: "VICTORIA piloto del grabador (modo dios)", sin saltar fases (`PilotarSinGrabar`
abandona si se traba) y con un teletransporte por traba (el del pie de la mansión). Dominio se ganó al primer intento.

Corridas enteras, en orden: la 1 (sin LFS, e2cbaa82) quedó 11 de 12, sin n4; la 2 (assets reales, e2cbaa82) 11 de 12, sin n2 (2.º
piso); la 3 (e1c98697) 12 de 12; la 4 (30296d8f, la registrada) 12 de 12.

### Después de traer `claude/coord-total` 24a1ec69 (pedido del coordinador, merge d8441b5a): 11 de 12

El merge cambia `Mision/` y con eso la huella (ahora 1e8bcedfd9c5815808303150a44dbc78): el registro de arriba dejó de valer y la
campaña se jugó de nuevo entera sobre el merge (campaña 5, 1682 s). **Quedó 11 de 12: Dominio se perdió en los 6 intentos** (393,
2702, 473, 2413, 329 y 972 a 4000). Operación se ganó (85 vaivenes, 0 medias vueltas, 1 teletransporte por traba) y n1 también, con
el cambio del civil. `TOT-HIS-CAMPANA` queda **roja** sobre el merge: "el capitulo dominio no se gano jugando".

- Dominio lo juega `PilotoDeDominio`; no toqué nada de eso. En las campañas 3 y 4 (base vieja) se ganó al primer intento.
- **No sé si las 6 derrotas son azar o efecto de lo que entró con el merge** (el cambio de `Projectile.LeDioAlCuerpo` y de
  `WeaponHolder` rige en todo el juego). Con el 40 % de victorias que midió sub20, perder 6 seguidas pasa 1 vez de cada 20. No hubo
  tiempo de repetir ni de medir Dominio solo antes del límite.
- El registro 12 de 12 sobre la base vieja está en el commit 30296d8f.

## Pruebas

Con assets reales y el commit 30296d8f:
- Compila (`compilar_sombra.sh`: 26 ensamblados, OK).
- Suite (`HeadlessTestRunner.RunAll`): **exit 0**.
- `-coh TOT-HIS`: 5 de 5 OK, incluida **`TOT-HIS-CAMPANA`** (no se tocó la prueba).
- `-coh GRAB`: `GRAB-CAMINO-01`, `GRAB-PUNTERIA-01` y `-02` OK.
- `-coh COH-HIST`: 9 de 9 OK.
- La coherencia entera no se corrió (indicación del encargo).

Sobre el merge d8441b5a: compila; suite **exit 0**; `-coh GRAB` 3 de 3, `-coh COH-HIST` 9 de 9 y `-coh TOT-MIS` 2 de 2 OK;
`-coh TOT-HIS` 4 de 5: **`TOT-HIS-CAMPANA` roja por Dominio**.

## Lo que no está bien o no se sabe

- **Pocas partidas con el código final y assets reales: 4 (la Operación de la campaña 4 y s, t, u), ganadas las 4.** Antes de las
  dos últimas correcciones, con assets reales, se abandonaron 2 de 5 (campaña 2 en el 2.º piso, p en el hueco de la escalera). Con 4
  partidas no se puede dar una tasa de trabas; las partidas no se repiten (sin semilla).
- **La última regla (sin ruta 10 s → teletransporte al último lugar con ruta) no llegó a dispararse** en ninguna de esas 4 partidas:
  la situación de la partida p (caer al hueco bajo la escalera) no volvió a darse. Compila y la lógica es corta, pero **no está
  probada en el caso para el que se escribió**. La de la muestra en otro piso sí se disparó (4 a 6 veces por partida) y el piloto
  siguió bien.
- **No sé si una persona puede salir del hueco bajo el segundo tramo de una torre de escalera** si cae ahí (el piloto no pudo
  caminando). Si no puede, es un defecto del juego; no lo investigué.
- **Por qué `SamplePosition` con 12 m da un punto de otro piso no lo sé** (parece preferir la vertical de la meta). El piloto dejó de
  depender de eso; no revisé si otro código del juego usa radios así de grandes dentro de la mansión.
- **Las medidas de "antes" (partida a) son sin LFS.** La causa del giro es aritmética del piloto (2,8 m por cuadro contra 0,8 m) y no
  depende de los assets, pero los números exactos con assets reales no se midieron con el piloto viejo.
- **No se probó en el ejecutable** (`piloto.sh n2`) ni se regrabó el clip. No hice el build: el primero tarda entre 35 min y 2 h
  (notas de sub03 y del coordinador) y preferí usar el tiempo en más partidas en el Editor, que corren el mismo `Grabador.Nivel` a
  12 cuadros por segundo. Diferencia a tener en cuenta: en el ejecutable el piloto, si se traba, salta de fase (`SALTADO`); en la
  campaña abandona. Los instantes 00:06:22, 00:06:40, 00:07:59 y 00:08:50 del v9 no se compararon contra un video nuevo.
- **Los otros niveles que juega este piloto en el video (n1, n3, n4, n5, y todos con `-sindios`) no se volvieron a jugar.** El cambio
  les llega a todos (seguir esquinas, correr o caminar, recálculo 4/s, distancia desde el soldado, muestra de la meta). En la campaña
  esos niveles los juega otro piloto (`PilotoDeNiveles`), así que el 12 de 12 no los cubre.
- **Atasco que sigue, al pie de la mansión** (297,3; 241,1), en casi todas las partidas: el piloto queda en un hueco entre dos cuerpos
  sólidos que la malla de navegación da por libre, tiembla unos 15° por cuadro durante 6 s (unos 60 de los 80 a 90 vaivenes que
  quedan) y sale con el teletransporte por traba que ya existía. Estaba antes (partida a: 39 vaivenes en esa fase). No lo toqué: no es
  el giro de 180° ni impide ganar. No sé qué objeto es.
- **Teletransportes por traba:** 1 a 3 por partida con el código final (ese y, a veces, uno en Infiltrar, en la plaza o al llegar al
  1.er piso por la escalera de servicio). En la partida a, 0: la
  oscilación movía al piloto lo bastante como para que el aviso no saltara.
- **El piloto saltea la planta baja de la mansión** subiendo por la escalera de servicio (2 a 9 s en esa etapa). Ya pasaba antes. El
  juego lo permite por diseño; si no se quiere en el video, es otro encargo.
- El piloto sigue en **modo dios**: esto prueba que la Operación se puede terminar, no su dificultad.
- **Los pilotos de los otros capítulos varían entre corridas** (sub17 ya lo decía): el 12 de 12 es de una corrida.
- `OperacionTextoMundo.Update` tira `NullReferenceException` (línea 49) varias veces al cerrar la Operación; estaba antes, no lo toqué.
- **Para quien arme un contenedor nuevo:** sin `git lfs pull` la suite da 4 fallas y n4 puede no ganarse. No está en
  `Tools/Linux/instalar_unity.sh`; no lo agregué (fuera del encargo).

## Archivos tocados

- `Assets/ZzGrabador/Grabador.cs` (piloto: rastro, esquinas, recálculo, sin ruta, distancia al blanco, muestra de la meta)
- `Assets/ZzGrabador/CaminoDelPiloto.cs` (+ `.meta`), nuevo
- `Assets/ZzGrabador/Editor/ChecksCoherencia.Camino.cs` (+ `.meta`), nuevo: `GRAB-CAMINO-01`
- `Docs/FASE_TOTAL/historia_campana.tsv` (lo escribe la partida)
- `Docs/FASE_TOTAL/sub/sub32.md`

Ningún archivo del juego (`Assets/_Project`) cambió; ninguna prueba existente se tocó.
