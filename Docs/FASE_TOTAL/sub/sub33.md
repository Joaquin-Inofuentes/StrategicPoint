# sub33 — Sal Negra, capítulo 5: que se pueda ganar o perder

Rama `claude/sub33-salnegra5`, sale de `claude/coord-total` (`658ab210`).

## Qué pasaba de verdad

El capítulo 5 no estaba colgado. En el registro del clip del video v9 (`Video/u_z5.log.txt` de `claude/video-final`) se ve esto:

| Segundo de juego | Qué dice el registro |
|---|---|
| 124 y 251 | mueren Tano y Elías |
| 270,8 | `Sin aliados libres`: cayó el último en pie |
| 274,5 | `Soldado_3_Malena fue reanimado`: el grupo entero volvió al punto de control |
| 290,4 | `[BOT] ERROR: no aparecio el juego zombi` y el clip se cierra |

Eran dos cosas distintas:

1. **El juego no tenía derrota en Sal Negra.** Con los cuatro caídos, `NivelZombi` esperaba 4 s y devolvía al grupo al último punto de control, todas las
   veces que hiciera falta. Nunca se llegaba a la pantalla de derrota: quien no superaba un tramo (una persona o el piloto) daba vueltas sin final.
2. **El piloto no conocía a `SalNegraDirector`.** `Grabador.Zombi` esperaba al motor viejo (`JuegoZombi`), que con la escuadra queda apagado. Esperaba 400 s
   de reloj real y cortaba ahí: por eso el "tope" caía cerca de los 290 s de juego, sin mirar `-tope` ni si el capítulo había terminado. Los otros seis
   capítulos "terminaban" porque ganaban antes de ese corte. Sin `-salnegra`, además, no jugaba nadie (lo medí: 273 s en el refugio sin moverse).

## Qué cambié

- **Derrota de verdad** (`NivelZombi.DerrotaFinal`, `SalNegraDirector`): con la escuadra, si no queda nadie en pie (los cuatro caídos o muertos) el capítulo se
  pierde a los 2 s, el mismo plazo que en los demás niveles. Sale la pantalla de derrota con el motivo "TODA LA ESCUADRA CAYO" y el registro dice quién quedó
  caído y quién muerto.
- **REINTENTAR retoma en el último punto de control** (`NivelZombi.RetomarEn`, `PuntoAlcanzado`): el botón dice "REINTENTAR DESDE AQUÍ", el capítulo se carga
  de nuevo, se dan por resueltos los puzles anteriores y el grupo aparece en pie en el punto de control. Usa el mismo camino que los niveles 3 a 5
  (`PuntoDeControlDeNivel`, `AlReanudar`). Si se perdió antes del primer punto de control, empieza el capítulo.
- **En red no cambia nada**: sigue la vuelta sola a los 4 s (`Reglas` deja `DerrotaFinal` apagado con `Sesion.EnRed`). El cooperativo clásico tampoco cambia.
- **Piloto** (`Assets/ZzGrabador/Grabador.cs`): en `z1`..`z7` prende el bot de la escuadra sin pedir `-salnegra`, anota fases y el estado de cada uno
  (en pie, agarrado, caído, muerto), respeta `-tope` y corta en victoria o derrota con una línea `Capitulo N resultado=...`. Dos argumentos nuevos solo
  para probar: `-tumbar <s>` (a los s segundos caen los cuatro) y `-reintentar <n>` (aprieta REINTENTAR n veces).
- No toqué dificultad, vida, daño ni cantidad de infectados. El piloto no usa modo dios en Sal Negra.

Esto cambia una decisión escrita en `sub30.md` ("Sal Negra, vuelve al último punto de control"): ahora vuelve al punto de control, pero pasando por la
pantalla de derrota y por REINTENTAR.

## Prueba nueva: `SAL-DERROTA-01`

`Assets/_Project/Scripts/Zombis/Escuadra/Editor/ChecksCoherencia.SalNegraDerrota.cs`. Sube el total de coherencia en 1. No toqué `linea_base.tsv`.

En los capítulos 1 y 5, sin Play: (1) caídos los cuatro, la fase Derrota queda fija 30 s (pasa por caídos y por muertos de verdad) y la regla del director da
el capítulo por perdido desde los 2 s y no antes; (2) con uno en pie no se pierde; (3) `RetomarEn` deja al grupo en pie en el mismo punto de control.

Con el defecto plantado (la vuelta sola de antes) falla así: `capitulo 1: a los 4.0 s de caer todos el grupo volvio solo a jugar (Alarma): la partida no se
pierde nunca; capitulo 5: ...` (lo mismo). Sin el defecto, pasa.

## Mediciones

Ejecutable de `066a68a7` (el arreglo), piloto con semilla 7. El commit siguiente solo quita un dato vacío de una línea de registro; las pruebas del
Editor corrieron con el código final.

| Corrida | Resultado |
|---|---|
| `piloto.sh z5 600` | **Victoria** a los 108 s de capítulo, 117 bajas, 0 caídas |
| `PILOTO_EXTRA="-tumbar 60 -reintentar 1" piloto.sh z5 600` | Derrota a los 2 s de caer los cuatro (etapa 2, montacargas), pantalla de perder, REINTENTAR, retoma en la etapa 2 con los cuatro en pie y **victoria** 31 s después. 0 excepciones |
| `piloto.sh z1 600`, tres corridas | **Derrota** a los 262 s (ver abajo); **victoria** a los 162 s; **victoria** a los 154 s |
| `piloto.sh z2 600` | **Victoria** a los 136 s, 187 bajas, 0 caídas |
| `piloto.sh z3 600` | **Victoria** a los 131 s, 161 bajas, 0 caídas |
| `piloto.sh z4 600` | **Victoria** a los 136 s, 174 bajas, 0 caídas |
| `piloto.sh z6 600` | **Victoria** a los 87 s, 88 bajas, 0 caídas |
| `piloto.sh z7 600` | **Victoria** a los 207 s, 198 bajas, 1 caída (Inés muere y el resto gana) |

Los tiempos son segundos de capítulo. Ningún clip tuvo excepciones y todos cortaron solos en el resultado, sin llegar al tope de 600 s.

Ejecutable de la base (`658ab210`), para comparar:

| Corrida | Resultado |
|---|---|
| `piloto.sh z5 420` | Nadie juega; corta a los 273 s con "no aparecio el juego zombi" |
| `PILOTO_EXTRA=-salnegra piloto.sh z5 600` | Victoria a los 68 s; el clip sigue 195 s más en la pantalla de ganar hasta el corte de 400 s reales |
| `PILOTO_EXTRA=-salnegra piloto.sh z1 600` | Victoria a los 179 s, sin muertes |

Editor (en el clon de build, con el código de esta rama):

| Qué | Resultado |
|---|---|
| Compilación (`compilar_sombra`) | 26 ensamblados, OK |
| Suite `HeadlessTestRunner.RunAll` | exit 0, "TODAS LAS FASES COMPLETADAS CON EXITO" |
| Coherencia `-coh SAL-` | 11 de 11 OK (incluye `SAL-DERROTA-01`) |
| Coherencia `-coh UNI-CAIDA-PLAY-SALNEGRA` (en Play) | OK en los 7 capítulos |
| Coherencia `-coh UNI-CAIDA-0` | 9 de 9 OK |
| Coherencia `-coh COH-ZOM` | 36 de 36 OK |

## Después de fusionar `claude/coord-total` (`ed21c9a2`, con el arreglo del blanco suelto `b14b09ce`)

Fusión `0b5b8a36`, sin conflictos. Una corrida de cada una, ejecutable de esa fusión:

| Qué | Resultado |
|---|---|
| `piloto.sh z5 600` | **Victoria** a los 72 s, 75 bajas, 0 caídas |
| `piloto.sh z1 600` | **Victoria** a los 123 s, 183 bajas, 0 caídas |
| Coherencia `-coh SAL-` | 11 de 11 OK |
| Coherencia `-coh UNI-CAIDA-PLAY-SALNEGRA` | OK |
| Suite `RunAll` | **exit 1**, por un check que no es de esta rama: `MisionDirector.cs` línea 703 usa `Camera.main` (entra con `ed21c9a2`). No lo toqué |

## Lo que no está bien o no se sabe

- **Capítulo 1: el piloto perdió una de tres corridas.** En esa corrida mueren Malena (138 s), Inés (168 s) y Elías (181 s) en la alarma y el refugio final. Tano queda solo y se queda quieto
  unos 90 s en (34.7, 0.8, 75.8), a 7,7 m del punto de rescate, sin matar a nadie más (las bajas quedan en 209), hasta que lo tumban a los 270 s. Con el
  arreglo eso termina en derrota y queda dicho; antes habría vuelto al punto de control. No lo arreglé (es el bot del capítulo 1, fuera del encargo) y no
  sé la causa: por el código, sospecho que `BotZombi` no camina hacia el rescate mientras tiene un blanco a menos de 5 m que no ve, pero no lo comprobé.
  Las otras dos corridas, y la de la base, se ganan: es variación entre corridas (la semilla del capítulo es fija, pero no todo lo demás). Mi cambio no
  toca nada de lo que pasa antes de que caiga el último.
- **No reproduje la derrota del capítulo 5 del v9.** En esta base el piloto lo gana (68 s y 108 s) y en el v9 perdía a los 270 s. Son commits distintos
  (`53d781bb` contra `658ab210`) y no busqué qué cambió entre los dos. La derrota del capítulo 5 la vi solo forzándola con `-tumbar`.
- **Pocas corridas.** Una por capítulo (tres en el 1, dos en el 5 contando la forzada). No medí cuántas veces de diez gana o pierde cada uno, y el capítulo 1
  muestra que el resultado cambia de una corrida a otra.
- **REINTENTAR desde el punto de control** lo vi funcionar en el capítulo 5 (etapa 2) con el piloto y, sin Play, en los capítulos 1 y 5 con la prueba. En
  los otros cinco no lo probé. Los puzles anteriores se "fuerzan" como en las pruebas: puede quedar algún detalle de escenario distinto al de haberlos jugado.
- **En red** la escuadra caída sigue volviendo sola: ahí la partida sigue sin poder perderse.
- **Otros usos del bot de la escuadra** (`PartidaDeSalNegra`, los escenarios de rendimiento, `RecorridoDeModos`): si la escuadra cae, ahora terminan en
  derrota con el tiempo detenido en vez de seguir. No los corrí.
- **Índice para IA** (`Tools/Indice/indexar_ia.py --check`): queda viejo con mis archivos. Ya venía viejo en la base (`07_pruebas.md`, `08_estaticos.md`), así
  que no lo regeneré para no chocar con las otras ramas.
- La coherencia entera no la corrí (la corre el coordinador).
