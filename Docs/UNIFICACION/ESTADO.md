# Estado de la unificación

Qué quedó hecho, dónde está y cómo se probó. La auditoría de partida es [`AUDITORIA.md`](AUDITORIA.md).

## Cómo sumar cosas

| Quiero sumar | Se toca | Lo cuida |
|---|---|---|
| Una clase de soldado | una fila en `S/Tropa/CatalogoDeTropa.cs` (con una malla original) | `UNI-CLASE-*`, `UNI-FABRICA-01` |
| Una unidad que se compra | una fila en `CatalogoDeUnidades` o `RtsCatalogo` | `UNI-OFERTA-*`, `COH-RTS-*` |
| Una misión | una entrada en `S/Campana/Libreta.Acto<n>.cs` | `UNI-CAMPANA-01` a `06` |
| Un clima o un paisaje | `AmbienteDeMision` (luz y bruma) y `PoblacionDePaisaje` (gente, fauna, aire) | `UNI-CAMPANA-07`, `08` |
| Un infectado de las olas | una fila en `S/Horda/CatalogoDeInfectados.cs` | `HOR-MAPAS-01`, `HOR-REGLAS-01` |
| Un modo que se juegue con la campaña en una escena ajena | `SistemasDeCampana.Poner(escena)` y un director que herede de `DirectorDeNivelBase` | `SAL-SISTEMAS-01` |
| Una ventaja solo para tu bando en la campaña | preguntar `Bandos.ComoPropio(equipo)`, nunca `Team == Player` | `UNI-BANDO-01` |

(`S/` es `Assets/_Project/Scripts/`.)

## Un soldado para todos los modos

- **Nacer y retirarse**: `FabricaDeSoldados.Crear` y `Retirar`. Lo usan Dominio, Bandera, RTS, los niveles que heredan de `DirectorDeNivelBase` y La Libreta.
  Operación, su helicóptero, el Nivel 1 y el tutorial copian un soldado ya armado de la escena con `FabricaDeSoldados.Clonar` (A13-02).
- **Cuerpo**: el esqueleto y las cinco mallas del comienzo. Quienes se animan por código (oficial, zapador, fogonero, mortero,
  supervivientes, personajes) lo visten con `PielDeSoldado`; donde hay muchos y chicos (MOBA, tripulantes) va horneado (`HornoDeSoldados`).
- **Caer**: 10 s en el piso, con la cuenta a la vista. Si alguien lo levanta, vuelve; si no, muere de verdad y no se puede revivir (`CaidasDeTropa`).
  Rige en **todos** los modos. Dominio (con Bandera y Horda) y RTS la crean y retiran el cuerpo; en La Libreta, los niveles, Operación y Sal Negra la avanza
  `CaidasDeCampana` desde el paso de simulación común, así que un modo nuevo la tiene sin hacer nada. Lo cuidan `UNI-CAIDA-01` a `10`, `UNI-CAIDA-RED-01` y
  `UNI-CAIDA-PLAY-*`, que lo juegan en cada modo. Detalle y decisiones: `Docs/FASE_TOTAL/sub/sub30.md`.
- **Bandos iguales**: en RTS y Bandera los dos corren, sostienen el punto, tiran granadas y usan el monte con las mismas reglas (`Bandos`).

## Reclutar

Cuatro secciones (tropa, escuadras, vehículos, apoyo). Lo que se ofrece y lo recomendado cambian según lo seleccionado.

## LA LIBRETA

Cinco actos, quince campañas, 45 misiones. Ficción inspirada en conflictos reales, contada por quienes atienden heridos: sin personas ni unidades
reales, sin gentilicios como enemigo, sin chicos en el combate (`UNI-CAMPANA-02`). Usa cuatro mapas que ya existían; cambian la luz, el clima,
la gente, la fauna y los objetivos. Para abrir una directo: `-mision a1c1m1`.

**Monstruos** (pedido del usuario): una manada corta de infectados de las olas por misión, a mitad de camino. Un cartel avisa y salen de a uno, lejos del equipo.
Nunca salen con vecinos o heridos por cuidar, no atacan a los civiles y no cuentan para el objetivo. **Se prenden y se apagan por campaña** en
`Assets/_Project/Resources/Campana/Monstruos.txt` (columna `encendido`: 1 o 0), sin tocar código. Vienen prendidos en 12 de las 15 campañas: las tres del acto inspirado en Malvinas van apagadas, y la prueba lo cuida. Lo cuida `UNI-MONSTRUOS-01`.

Al ganar se pasa a la siguiente con un botón (o Enter), y aparece la frase que quedó anotada en la libreta.

## Qué se probó y cómo

**Jugado en Play por un piloto automático** (escuadra invulnerable: prueba que se puede terminar, no que la dificultad esté bien):

- Las 45 misiones, una atrás de otra: todas terminan. En la primera pasada dos se trabaron (`a2c2m3` y `a3c3m3`, un rival rezagado); corregidas y repetidas sin ayuda.
- Con gráficos, ocho misiones de los cinco actos y los cuatro mapas: se miraron las capturas de luz, clima, cartel y pantalla final.
- Dominio completo en NORMAL: gana el jugador 4000 a 3273 en 8:49. Es una sola partida.
- La tienda en Play: tropa, vehículos y apoyo; y un caído con la cuenta regresiva a los 10, 7 y 4 segundos.

- Resistir y la extracción de Operación (victoria en 6:57) y el Nivel 1 (victoria en 3:57), después de pasar sus enemigos a la fábrica; con el piloto protegido.
- Olas con tu escuadra, en los cuatro mapas, y los siete capítulos de Sal Negra: resultados en [`ZOMBI.md`](ZOMBI.md).

**En co-op sobre Photon, con bots** (lo hizo la sesión del online): los cuatro mapas de La Libreta. Detalle en `Docs/ONLINE/ESTADO.md`.

**RTS, espejo NORMAL**: después de emparejar los bandos, azul 17 y rojo 8 en 25 partidas (11 más 14; antes, 32 a 8 en 40). Mejoró, pero sigue inclinado
al azul: con bandos parejos, un reparto así o más inclinado al azul saldría una vez cada 19. Pendiente.

**Rendimiento** (`MedirEscenas`, solo CPU, sin GPU; 600 cuadros por escena; en esta máquina Dominio da 5,0 ms de mediana y 8,0 de p95):

| Escena | Mediana (ms) | p95 (ms) |
|---|---|---|
| La Libreta, la misión que arranca con más rivales en cada mapa | 3,3 a 3,6 | 4,7 a 7,4 |
| Sal Negra, capítulos 1, 3 y 6 | 2,4 a 4,0 | 3,1 a 6,8 |

El límite es 16 ms. No hay comparación con el commit base en la misma máquina: Sal Negra cuesta más que con el motor viejo, porque ahora sus soldados e infectados son los de la campaña.

**Vaivén de cámara en los videos de Sal Negra** (capítulo 3, `vaiven_video.py`: de 32 cuadros, con tramos de hasta 7 seguidos, a 6 sueltos). Era el bot que lleva la
cámara, no le pasa a una persona. Pasaba de largo las esquinas del camino y volvía, cuadro por medio; entre toque y toque de una perilla miraba al infectado; al
cambiar de destino seguía por el camino viejo; y se daba vuelta apenas un pilar tapaba al blanco. Además se quedaba clavado tirándole a uno que no podía alcanzar.
Lo cuida `SAL-RUMBO-01`. Para medir sin grabar: `PartidaDeSalNegra -paso 0.0833 -rastro x.csv` y `Tools/Linux/vaiven_rastro.py x.csv`.

**Minimapa de Sal Negra, verificado en el ejecutable** (`470dffd8`; el título de ese commit dice que falta verlo, y ya se vio). Se dibuja sin niebla en todos los modos.
Capturas de los capítulos 2 a 7 con el arreglo: mapa con sus colores. Portón rápido en verde. Si sale un gris liso, revisar que las imágenes de
`Resources/Minimapas` no sean punteros de Git LFS (unos 130 bytes): `git lfs pull` y armar de nuevo.

**Caída del Editor al medir varias escenas seguidas** (SIGSEGV, intermitente: 2 de 5 corridas de Sal Negra). Es del Editor de Unity y no del juego: el volcado muestra
que se cae en `PosixBacktrace::Backtrace`, al guardar la traza de `ConstructPlayableGraphWithLabel` cuando nace un `Animator`. Se evita con un proceso por escena.

**Memoria por cuadro en olas con bestiario y Dominio**: el promedio salta entre corridas (Dominio, 33 y 303 B) porque lo infla un solo cuadro. Al nacer una bestia se
arma su malla de golpe (292 KB). En olas con bestiario la mediana de todo el cuadro es 178 B. Precalentar esas mallas queda pendiente.

**Bandera, partidas trabadas** (`COH-CTF-04B`, sale de la línea base). En la cantera, con los lados invertidos, 4 de 10 partidas pasaban hasta 427 s sin que
nadie tocara una bandera. Eran tres causas juntas: un vehículo estacionado encima la volvía intocable; la tropa se quedaba clavada tirándole en vano a ese
vehículo (con orden de avanzar, ahora lo deja a los 4 s si no le baja la vida: vale para todos los modos); y el atacante a 5 m de la bandera se paraba a pelear.
Después: 20 partidas con los lados invertidos, la peor espera 41 s, 9 a 11 en victorias y 24 a 24 en capturas.
Sin las trabas sobraba la ayuda de vida del rival (×1,2) y se sacó: con los dos bandos iguales, 40 partidas dan 23 a 17 y 55 a 45 capturas.

**Soldados fuera del mapa al cargar** (todos los modos). Cerca de 1 de cada 4 arranques de una misión dejaba a dos soldados del otro lado del muro. Un ícono del
minimapa se armaba con un cilindro de 156 m cuyo colisionador vivía hasta el fin del cuadro, y el motor sacaba de adentro a quien diera un paso. Ahora todo lo que
es solo dibujo pasa por `Decorado.SinColision`, y el motor no mueve a nadie más de 3 m para despegarlo. Después: 19 arranques, 19 bien (`UNI-SIN-SALTOS-01`).

**Unión con el online y con `coord-total`**: hecha. El co-op de las olas, que estaba escrito dos veces, quedó en uno solo.

**Solo en pruebas automáticas**: caída y muerte definitiva en RTS y Bandera, cuerpos de oficial, zapador, fogonero y mortero, tripulantes y tropa del MOBA.

## Qué falta

- `UNI-CAMPANA-03` avanza con teletransporte y daño forzado: quien juega de verdad las misiones es el piloto en Play, que no está en el portón.
- Que lo juegue una persona: dificultad, ritmo y si se entiende la tienda.
- La reserva de soldados precalentados: hay un solo lugar donde engancharla, pero no está escrita (`TOT-REN-RTS` y `TOT-REN-BANDERA-*` siguen rojas).
- El suelo del desierto conserva manchas de pasto: es del mapa.
- Las tres arenas clásicas de olas siguen en el motor viejo: [`ZOMBI.md`](ZOMBI.md).
