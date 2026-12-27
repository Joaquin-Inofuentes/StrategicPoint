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
- `Dominio/DominioHud.cs` y `Dominio/MandoDeDominio.cs` (sub20): enganche `RotulosDePuntos` y `DuenoEnMinimapa`; en Dominio los textos quedan iguales.
- `Editor/Niveles/MinimapaHorneado.cs`: las dos escenas en la lista y la carpeta `Scenes/Estandarte/`.
- Nuevos: `Materials/Estandarte/`, `Materials/Vestido/M_Vestido_Suelo_Bandera_*` y `M_Vestido_Bosque_Metal`, `Textures/Vestido/T_Suelo_Bandera_*`, `Resources/Minimapas/SC_Bandera_*`.

## Sin verificar / pendiente
- Sin prueba a mano (teclado, compra, órdenes) ni en player; la cámara de `-bot bandera` en video no se vio corriendo.
- El aguante 1,75 está calibrado con IA contra IA, no con una persona jugando.
- Al entrar en Play desde el editor el fondo del minimapa no se pone (`FondoDeMinimapa` solo atiende `LoadSceneMode.Single`); la corrida automática lo pone a mano.
- El vestidor reescribe materiales compartidos `M_Vestido_*` al correr: devolverlos con `git checkout`.

## Segunda vuelta (auditorías A02 y A03, con `coord-total` fusionada)

| Id | Estado | Con qué |
|---|---|---|
| A02-69 `COH-CTF-04` | **Sigue en rojo, a la vista** | Ya no usa números propios; con los reales, la simulación queda vacía (abajo) |
| A03-12 constantes del doble | Arreglado | `PerfilDeCombate` lee vida, velocidad, alcance, radio y dispersión de unidades reales, y daño, cadencia y recarga del fusil y la IA. Avance con blanco: 0,50 medido |
| A02-71 (parte bandera) `COH-CTF-06` | Arreglado en parte | 06 exige que los dos bandos roben y 2 capturas (sigue moviendo a los soldados a mano). La partida real es `PartidaDeBanderaAutomatica -exigir`: 6 de 6 bien, pero no entra en `-coh` |
| A02-74 desempate | Arreglado | `VentajaEnEmpate` se sortea; `COH-CTF-02` |
| A02-75 (parte bandera) panel | Arreglado | Un solo panel; `COH-CTF-08` |
| A02-68 `IAPausada` | No es mío (RTS, sub15) | No lo comprobé |

### `COH-CTF-04`: capturas y devoluciones en 20 semillas
| Simulación | Capturas | Devoluciones | Partidas vacías |
|---|---|---|---|
| Antes de `638d7d32` (línea base inicial) | 2 | 12 | 9 |
| Con constantes retocadas (lo que objeta A03) | 37 | 224 | 0 |
| Números reales, tropa propia en ambos lados | 0 | 5 | 15 |
| Números reales, tropa rival en ambos lados | 0 | 0 | 20 |

Corre sobre los dos mapas reales (línea de tiro y NavMesh). Aun así no representa el juego: no tiene cobertura buscada,
repliegue ni reanimación, y todos tiran sin pausa al más cercano. No encontré una regla del juego que corregir: la partida
real con esos números sí se juega. No aflojé umbrales ni retoqué constantes. **Decisión pendiente del coordinador**:
dejarla en rojo, o retirarla y poner `-exigir` en el portón (unos 20 minutos las 6 partidas).

### Partidas reales con `-exigir` (rondas y capturas tú-rival)
| Mapa · semilla | Rondas | Capturas |
|---|---|---|
| Río 1234 / 7 / 21 | 2-0 / 2-0 / 2-0 | 6-0 / 4-2 / 6-1 |
| Cantera 1234 / 7 / 21 | 2-0 / 2-1 / 2-1 | 4-2 / 8-5 / 7-4 |

Exige: los dos bandos roban, 2 capturas o más y nunca más de 90 s sin novedades. Las devoluciones reales no se miden.
Las corridas no son deterministas. Alcance efectivo medido jugando: recluta propio 16,2 m, rival 35,1 m.

## Pruebas al cierre
- `-coh COH-CTF`: 9 de 10 (falla 04, explicada arriba).
- Coherencia completa: 305 OK y 1 falla (`COH-CTF-04`), corrida antes de pasar el avance de 0,44 a 0,50.
- Suite: pasa (exit 0), con la misma salvedad.
