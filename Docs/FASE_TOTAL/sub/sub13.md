# sub13 · Captura la bandera

## Hecho
- `COH-CTF-04`: ver la segunda vuelta, al final.
- Partidas reales: el rival no anotaba (6-0 en los dos mapas; bajas 3 a 1) porque tu bando tiene IA que el otro no (repliegue, reanimación, menos dispersión). Compensado solo en este modo: `BanderaDirector.AguanteDelRival = 1.75`.
- Empate trabado (las dos banderas llevadas, hasta ~220 s sin nada): sin defensores y todos salvo 2 escoltas van por el ladrón.
- Tienda, órdenes y minimapa: TUYA / OESTE / CENTRO / ESTE / SUYA en lugar de A-E.
- Mapas vestidos con `VestidorDeNivel` (bosque el río, ruta la cantera), río como agua y minimapa horneado.
- `-bot bandera` fuera de batch: suelta el soldado y `CamaraDeBandera` sigue al portador. El enganche ya está en sub21 (`Piloto.Modos.cs`, `Bandera()`).
- Pruebas nuevas `COH-CTF-09` y `10`; `03` ampliada con el empate trabado.

## Medido (corridas automáticas, IA en los dos bandos; no son deterministas)
| Aguante rival | Partidas | Rondas (tú-rival) | Capturas (tú-rival) |
|---|---|---|---|
| 1,0 | 2 | 2-0, 2-0 | 6-0, 6-0 |
| 1,5 | 4 | 2-0 las cuatro | 23-4 |
| 2,0 | 2 | 2-1, 1-2 | 13-11 |
| 1,75 (antes del arreglo del empate) | 4 | 2-0, 2-1, 2-0, 2-1 | 24-8 |

Con el arreglo del empate: mayor rato sin novedades 29-34 s (antes hasta 170 s); soldados quietos en ventanas de 5 s (sin contar defensores) 4-12 %.

## Archivos fuera de mi carpeta
- `Editor/ChecksCoherencia.cs` (sub08): 5 líneas en `CorrerTodos` para dejar `COH-CTF-04` al final, en Play.
- `Dominio/DominioHud.cs` y `Dominio/MandoDeDominio.cs` (sub20): enganche `RotulosDePuntos` y `DuenoEnMinimapa`; en Dominio los textos quedan iguales.
- `Editor/Niveles/MinimapaHorneado.cs`: las dos escenas en la lista y la carpeta `Scenes/Estandarte/`.
- Nuevos: `Materials/Estandarte/`, `Materials/Vestido/M_Vestido_Suelo_Bandera_*` y `M_Vestido_Bosque_Metal`, `Textures/Vestido/T_Suelo_Bandera_*`, `Resources/Minimapas/SC_Bandera_*`.

## Sin verificar / pendiente
- Sin prueba a mano (teclado, compra, órdenes) ni en player; la cámara de `-bot bandera` en video no se vio corriendo.
- El aguante 1,75 está calibrado con IA contra IA, no con una persona jugando.
- Al entrar en Play desde el editor el fondo del minimapa no se pone (`FondoDeMinimapa` solo atiende `LoadSceneMode.Single`); la corrida automática lo pone a mano.
- El vestidor reescribe materiales compartidos `M_Vestido_*` al correr: devolverlos con `git checkout`.

## Segunda vuelta (auditorías A02 y A03)

| Id | Estado | Con qué |
|---|---|---|
| A02-69 / A03-12 `COH-CTF-04` | Arreglado | Juega el juego real (abajo). La simulación abstracta y sus constantes se borraron |
| A02-71 (parte bandera) | Arreglado | 04 son partidas reales; 06 además exige que los dos bandos roben y 2 capturas |
| A02-74 desempate | Arreglado | `VentajaEnEmpate` se sortea; `COH-CTF-02` |
| A02-75 (parte bandera) panel | Arreglado | Un solo panel; `COH-CTF-08` |
| A02-68 `IAPausada` | No es mío (RTS, sub15) | No lo comprobé |

## COH-CTF-04

**Por qué se reemplazó (decisión del coordinador).** La abstracta, con los números reales, daba partidas vacías: 15 de 20 con la
tropa propia y 20 de 20 con la rival (18 y 20 sobre los mapas reales con línea de tiro y NavMesh). Las partidas del juego con
esos números no están vacías. Antes solo pasaba con constantes propias retocadas (A03-12).

**Qué hace ahora.** 10 partidas enteras en Play, sin gráficos, IA en los dos bandos: 5 en Paso del Río y 5 en La Cantera,
semillas 1 a 10, una ronda a 3 capturas, 6 minutos. Unos 8 minutos de reloj. Archivo: `Editor/ChecksCoherencia.BanderaEnPlay.cs`.

| Exige | La vieja (20 simulaciones) | La nueva (10 partidas reales) |
|---|---|---|
| Termina | sí | sí |
| No vacía | robos > 0 y bajas > 0 | robos > 0 y bajas > 0 |
| Reparto de victorias | cada bando 20-80 % | cada bando 20-80 % |
| Capturas | ≥ 1 de media | ≥ 1 de media |
| Devoluciones | > 0 | > 0 |
| Cada bando anota | no se pedía | en ≥ 20 % de las partidas |
| Sin novedades | no se pedía | nunca más de 90 s |

Medición (semillas 1-10, 10 partidas): ganan 7 a 3, el propio anota en 10 y el rival en 6, 38 capturas, 105 devoluciones,
mayor rato sin novedades 46 s. Las semillas de la abstracta no producen las mismas partidas en el juego real (otro motor),
así que no hay comparación partida a partida. La corrida no es determinista y el margen de victorias del rival es el punto
más frágil: con 2 de 10 pasa justo. Antes del arreglo de la reaparición doble salió 8-2 (aguante 1,75) y 9-1 (2,0).

**Sin gráficos en Play.** La cámara del minimapa tira el Editor abajo al dibujar líneas sin tarjeta gráfica: en esa corrida
ninguna cámara dibuja. En modo editor no se puede jugar: los `NavMeshAgent` no caminan.

**Error del juego encontrado.** Un caído se podía reanimar y además recibía reemplazo (dos por uno, sobre todo en tu bando).
Ahora vuelve una sola vez (`COH-CTF-05`).

**Portón.** Con 04 dentro de la coherencia no hace falta sumar `-exigir` al portón.

## Pruebas al cierre (sobre la fusión con `coord-total`, `27949db9`)
- Coherencia completa: 352 OK, 0 fallas (unos 19 minutos). `COH-CTF-04` en esa corrida: 6 a 4, anota el propio en 8 y el rival en 7, 34 capturas, 119 devoluciones.
- Suite: pasa (exit 0).
- `COH-CTF-04` con el código final, dos corridas: 7-3 y 6-4.
- La coherencia modifica `Docs/FASE_TOTAL/bestiario_siluetas.png` (no es de este módulo); el portón lo marcaría como repo sucio.

## A04-01: bandos iguales (`Projectile.BandosIguales`, de sub15)
El modo lo pone al armarse y lo apaga al salir (`COH-CTF-09`). Se quitó la vida extra del rival (1,75 → 1,0), se igualaron
los alcances (antes: recluta propio 16 m, rival 35 m) y la dispersión mínima del rival ahora también respeta el interruptor.

| 20 partidas reales (10 por mapa) | Victorias propio-rival | Capturas propio-rival | Anota el propio / el rival |
|---|---|---|---|
| Antes (rival con 75 % más de vida) | 14-6 | 43-25 | 18 / 12 |
| Interruptor, sin vida extra, mismos alcances | 14-6 | 41-23 | 19 / 13 |
| Además, misma dispersión (lo que queda) | 14-6 | 36-22 | 17 / 16 |

**El interruptor solo no equilibra el modo** (reemplaza a la vida extra). Con los bandos iguales la vida sí es una palanca
clara, y se fijó la que empareja:

| Aguante del rival, con bandos iguales (20 partidas) | Victorias propio-rival | Capturas propio-rival |
|---|---|---|
| 1,0 | 14-6 | 36-22 |
| **1,2 (queda)** | **9-11** | **29-23** |
| 1,5 | 2-18 | 13-49 |

Con 1,0, dos corridas de 10 partidas de `COH-CTF-04` dieron además 10-0 y 9-1. Calibrado con IA contra IA; sin probar con
una persona. No sé qué es exactamente lo que le queda de ventaja a tu tropa (no probado: la escuadra inicial con médico y
francotirador, tácticas solo del jugador).

Las comprobaciones de bandera ahora devuelven la numeración de soldados al terminar: `TOT-VFX-APAGADO` se quedaba en 0 pedidos
según el orden.

Archivos compartidos: `AiBrain.Disparo.cs` (1 línea); el resto de `BandosIguales` se tomó del commit `fbb98510` de sub15 sin
su parte de RTS.

## Cierre con bandos iguales
- `porton.sh sub13` completo: **PORTON OK** (igual o mejor que la línea base; sin rojas nuevas y sin ensuciar el repositorio).
- `COH-CTF-04` en esa corrida: 10 partidas: ganan 7 a 3, anota el propio en 7 y el rival en 7, 28 capturas (16 propias, 12 rivales), 130 devoluciones.
- `COH-CTF-04` va en `coherencia_lentas.txt`: el portón rápido la saltea.
- Quedan rojas a mi nombre en la línea base, anteriores a esta vuelta y **sin atender**: `TOT-REN-BANDERA-RIO` y `-CANTERA`
  (memoria pedida por cuadro; la medición es la versionada de sub06).

## COH-CTF-04, tercera versión (rápida; reemplaza la tabla de la sección anterior)
6 partidas reales en Play (3 por mapa), cada una en una sesión de Play nueva, semillas 1-6, paso de 0,1 s, una ronda a 2
capturas. Unos 3 minutos sobre el arranque del Editor (antes unos 9).

| Exige | Versión de 10 partidas | Ahora |
|---|---|---|
| Termina, no vacía, nunca 90 s sin novedades | sí | sí |
| Capturas ≥ 1 de media, devoluciones > 0 | sí | sí |
| Cada bando anota en ≥ 20 % de las partidas | sí | sí |
| Reparto 20-80 % | sobre partidas ganadas | sobre capturas |

El cambio de unidad es la parte más débil: un bando podría perder todas las partidas anotando 1 de cada 3 capturas. Motivo:
las partidas no se repiten igual y con 6 partidas parejas "cada bando gana 2" falla solo cerca de 1 de cada 5 veces.
Para medir victorias: `-ctfpormapa 10`.

Medido: 3-3 y 4-2 y 1-5 en victorias; capturas 9-7, 9-6 y 5-10. Las tres corridas pasan.

### No es determinista (pedido del coordinador, no cumplido)
Con la misma semilla dos corridas divergen. Encontré y probé por separado:
1. Unity no garantiza el orden en que despierta la escuadra de la escena: cambia `Soldier.Id` y el turno de la IA.
2. `UnityEngine.Random` lo comparten la IA y efectos que a veces siguen el reloj real.
3. `NavMeshViva` rehornea en segundo plano y termina en un cuadro distinto.
4. El tren de la cantera (`ClimaEnModos`, sub12) se mueve en su `Update` con orden no fijado.
Corrigiendo 1-3 la partida de Río con semilla 1 salió idéntica entera; las demás siguieron divergiendo entre los 20 y los
120 s también sin tren. No encontré el resto. No dejé esos parches: tocaban `Soldier`, `WorldSimulationDriver` y
`NavMeshViva` y no alcanzaban.

## Video (27/12)
- `Video/bandera.*` y `Video/cantera.*` en esta rama: 256 s cada uno, 960x540, sonido (-20 a -22 dB), 0 excepciones, vistos en hoja de cuadros.
- En el player la cámara de `-bot bandera` quedaba clavada (`PlayerInputDriver.Activo` vacío con el control apagado). Corregido; `COH-CTF-10`.
- Grabador: `Assets/ZzGrabador/GrabadorBandera.cs` (`-bot bandera` = río, `-bot cantera`). Marca visto el cartel de primeros pasos (sub07): con la IA al mando quedaba en el paso 1.
- El clip del río se grabó antes de ese último cambio (ahí el cartel no salió).
- `COH-CTF-04` repone los materiales compartidos al cerrar (quitarles la marca no alcanzaba).
- Sigue sin atender: `TOT-REN-BANDERA-RIO/CANTERA` (pista de sub06: pool de refuerzos y materiales compartidos; toca código común).

## COH-CTF-04 + 04B (decisión del coordinador)
| | Antes (simulación, luego 10 reales) | Ahora |
|---|---|---|
| `04` (rápida, ~3 min) | reparto 20-80 % en victorias | 6 partidas: reparto 20-80 % en capturas |
| `04B` (solo portón completo, ~12 min) | no existía | 20 partidas: ningún bando gana más del 80 %; capturas de los dos en cada mapa |

Las dos piden además terminar, no vacías y nunca 90 s sin novedades. No es más débil: el reparto de victorias se sigue
exigiendo, con el doble de muestra (20 en vez de 10). Con las dos pedidas se juegan 20 y la 04 juzga las 3 primeras de cada mapa.
Ojo: `-coh COH-CTF-04` corre las dos (el filtro es por prefijo). Medido: 04 4-2; 04B 11-9, capturas 26-24.

## GOAP y el aguante del rival (20 partidas reales cada fila, dt 0,1, a 2 capturas)
| GOAP | Aguante rival | Victorias propio-rival | Capturas propio-rival |
|---|---|---|---|
| apagado (`-goapoff`) | 1,0 | 20-0 | 40-8 |
| dos bandos (sub01 `e4f94f0b`, fusionado) | 1,0 | 16-4 | 33-13 |
| dos bandos | **1,2 (queda)** | 9-11 | 23-26 |

El 1,2 no compensaba el error de GOAP solo rojo (ese GOAP ayudaba al rival). La ventaja que queda de tu tropa no está identificada.

## Pendiente: partidas repetibles (dueña sub13, con sub12 para el 4)
1. Orden de despertar de la escuadra de la escena → `Soldier.Id` y turnos de IA.
2. `UnityEngine.Random` compartido entre IA y efectos que siguen el reloj real.
3. `NavMeshViva` rehornea en segundo plano.
4. `ClimaEnModos` (tren, sub12) se mueve en su `Update` sin orden fijado.
**Sin cerrar:** con 1-3 corregidas (parches no guardados) y sin tren, las partidas seguían divergiendo entre los 20 y 120 s;
la causa restante no la encontré (candidatas: agentes de navegación y proyectiles en sus propios `Update`).

## TOT-REN-BANDERA-RIO / CANTERA (sigue en rojo: medido y sin arreglar)
`MedirEscenas -escenarios bandera_rio,bandera_cantera -pilas si` (28/12): sistemas nuevos 1799 B (río) y 1433 B (cantera)
por cuadro; tope 0. De eso, ~100-155 B son pedidos cuya pila corta ya muestra archivos del modo (suscripciones de los
componentes de cada refuerzo y líneas de `GameLog`); el resto sale de crear soldados (refuerzos y compras):
`TiendaDeUnidades.CrearSoldado` (Instantiate + componentes + suscripciones).
Fuera de la cuenta de «nuevos» pero en el cuadro entero: `WeaponBackRack` (855-1068 B), `UnitLabelView` (388-485 B),
`SafeMaterial` en `WeaponHolder` y `EnemyAlertIndicatorView` (175-219 B cada uno).
Para llegar a 0 hace falta un depósito de soldados reutilizables en la tienda (Dominio, sub20) y materiales compartidos
(combate, con sub06). No se hizo: es código común y no alcanza con cambiar `Estandarte/`.
Ojo: `MedirEscenas` deja modificados materiales `M_Vestido_*` y registros en `Registros/`.

## Para la unificación (28/12; desde acá el código de bandera pasa a OPUS)

**Asimetría.** Sin GOAP (`-goapoff`) y sin factor, con preferencias sin limpiar, 20 partidas reales cada fila:

| Lados | Victorias propio-rival | Capturas propio-rival |
|---|---|---|
| normales, base `820213d5` | 20-0 | 40-8 |
| normales, base `208e5eec` | 12-8 | 30-20 |
| invertidos (`-ladosinvertidos`), base `208e5eec` | 13-7 | 31-20 |

Con los lados invertidos sigue ganando el propio: apunta al bando y no al mapa (25 de 40; la muestra es chica). No sé por qué
el 20-0 no se repite: entre esas dos bases no cambió código de bandera. El editor tenía preferencias guardadas; la única que
sé que dejé yo es el tren de Cantera apagado (`sp_amb_SC_Bandera_Cantera=0`), ya borrada. `COH-CTF-04/04B` ahora juegan con
las preferencias de fábrica y después las reponen.

**Qué sigue dependiendo de `TeamId` con `BandosIguales` encendido** (leído en el código, sin medir cuánto pesa cada uno):

| Dónde | Ventaja o diferencia |
|---|---|
| `AiBrain.Herido` (`PuedeReplegarse`) | solo tu bando se repliega herido (línea 56: el otro camino sí mira `BandosIguales`) |
| `AiBrain.Tactica` `:543` | solo tu bando vuelve con el líder de escuadra |
| `AiBrain.Tactica` `:647` | solo tu bando copia el agacharse del jugador |
| `AiBrain.Tactica` `:176` | solo el rival avisa la detección |
| `AiBrain.Cargas` `:24` | solo tu bando se aparta de las cargas |
| `AiBrain.Granadas` `:122` | cantidad y cadencia ajustadas por dificultad solo al rival |
| `AiBrain.Disparo` `:65` | agresividad adaptativa solo al rival (de fábrica apagada) |
| `AiBrain.Sentidos` `:94`, `:120` | la vegetación solo la usa el rival |
| `Projectile` `:414` | el tiro a la cabeza mata al instante solo de tu bando al rival |
| `Dominio/DominioDirector` `:152` | `ProteccionDelJugador` para el soldado manejado (en las pruebas se suelta) |

La vida y el daño por dificultad no aplican (`Dificultad.SinEscala`), y los deslizadores de daño quedan parejos.
Para las reglas de los dos bandos, el primer candidato a mirar es el tiro a la cabeza, después el repliegue.

**`AguanteDelRival` = 1,2** (`-aguanterival`): vida extra solo para el rival. Existe porque sin él tu tropa gana de más. Fue 1,75,
luego 2,0 y 1,2 al volverse iguales los bandos y sumarse GOAP a los dos. Es un parche: la unificación debería sacarlo.

**No determinismo**: las 4 fuentes están en «Pendiente: partidas repetibles», más arriba.

**Basura por cuadro**: ver «TOT-REN-BANDERA», más arriba. Sale sobre todo de crear soldados (`TiendaDeUnidades.CrearSoldado`,
refuerzos y compras); además `WeaponBackRack`, `UnitLabelView` y `SafeMaterial`. Pide un depósito de soldados reutilizables.

**Última medición (28/12, `96547c0d`, GOAP en los dos bandos, preferencias de fábrica, 20 partidas cada fila):**

| Lados | Aguante rival | Victorias propio-rival | Capturas propio-rival | `COH-CTF-04B` |
|---|---|---|---|---|
| normales | 1,0 | 14-6 | 31-17 | OK |
| invertidos | 1,0 | 13-7 | 27-14 | **falla** |
| normales | 1,2 | 12-8 | 24-20 | OK |

Sin factor, el propio gana 27 de 40 (68 %, IC95 aprox. 52-80 %): no llega a la meta de 35-65 %, así que el factor no se sacó.
La falla: con los lados invertidos, en la cantera, 4 partidas (16 a 19) pasan más de 90 s sin novedades (125, 227, 270 y
433 s). No la investigué. `-ladosinvertidos` es solo para medir; con los lados normales no apareció en 40 partidas.
