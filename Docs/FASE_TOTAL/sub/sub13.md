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

**El interruptor no equilibra el modo**: reemplaza a la vida extra, pero tu bando sigue ganando 7 de cada 10. Sospechas sin
comprobar: la escuadra inicial propia (Vega, Kes francotirador, Doc médico) contra 6 fusileros, las tácticas solo del
bando jugador en `AiBrain.Tactica`, el lanzacohetes del asalto propio y el doble daño a vehículos.

**Fragilidad de `COH-CTF-04`:** con el rival ganando 30 %, las 10 partidas dan menos de 2 victorias suyas cerca de 1 de cada
7 corridas. No se aflojó el umbral.

Archivos compartidos: `AiBrain.Disparo.cs` (1 línea); el resto de `BandosIguales` se tomó del commit `fbb98510` de sub15 sin
su parte de RTS.
