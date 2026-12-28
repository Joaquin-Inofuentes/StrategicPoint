# sub18 · efectos visuales

## Hecho
- Modos conectados por un puente (`S/Vfx/VfxModos.cs`): MOBA, RTS, tornado, huracán, tren, moto, lancha, misiones, bestiario.
- `VfxAuto` cubre muertes y curaciones de soldados. `-vfxoff` apaga toda la fachada.
- Nubes despegadas del piso; borde de daño con tope 0,35; galería agregada a EditorBuildSettings.

## Auditoría A02 (módulo efectos)
| Id | Estado | Prueba o motivo |
|---|---|---|
| A02-05 (galería en la build) | arreglado | escena en EditorBuildSettings; coherencia completa sin fallas |
| A02-76 (nadie llama la API) | arreglado | MOBA (torres y Núcleo), RTS, clima, vehículos, artillero, rotor, huracán, 12 avisos (`TOT-VFX-AVISOS`), historia (`TOT-VFX-HISTORIA`). **Sigue en parte:** solo 4 rasgos del bestiario tienen efecto propio (furia, aceleración, escudo, regeneración) |
| A02-77 (presupuesto y `-vfxoff`) | arreglado | las llamadas directas respetan `-vfxoff` (`TOT-VFX-APAGADO`); `-TOPE` (por capa de partículas y global, no por receta), `-COSTO` |
| A02-78 (basura por impacto) | arreglado sin medir | superficie cacheada por collider y nombre de escena por cambio de escena; no medí con `ProfilerRecorder` |

## Costo de dibujo (sin GPU)
MOBA, 1280×720 en Xvfb (dibujo por software), 600 cuadros desde el segundo 116 con `ProfilerRecorder` en el Editor (`-spmetrics` solo corre en una build):
| | triángulos (promedio) | SetPass (promedio) | cuadros sobre 400 000 triángulos |
|---|---|---|---|
| `-vfxoff` | 278 410 | 14,5 | 0 |
| con efectos | 278 748 | 17,2 | 0 |

Las llamadas de dibujo no se pudieron medir (el contador devuelve 0). No dice nada de milisegundos de GPU. Hallazgo: cada luz puntual de explosión llevaba el cuadro a más de 400 000 triángulos (43 de 47 picos coincidían con una luz; sin luces, 0 picos). Ahora solo se encienden a menos de 22 m de la cámara; en primera persona el pico sigue existiendo de cerca, durante 0,3 s.

## Cómo se sacaron las capturas
Dentro de las escenas reales, con un guion temporal (no versionado) que provoca el evento: enemigos del bestiario creados en la arena y avanzados hasta el aviso, orden y obra del RTS por sus propios métodos, salto de la moto, muerte y curación en SC_Gameplay, las 7 escenas de historia.

## Costo en partida y apagado
- `TOT-VFX-APAGADO`: misma semilla con y sin efectos en MOBA, RTS, Nivel3 y arena Estación.
- `TOT-VFX-COSTO` (A05-09, A13): `MedirVfxPares` alterna efectos sí/no dentro de la misma partida; lee `Docs/FASE_TOTAL/vfx_costo.tsv`. Deben pasar dos criterios: intervalo de 95 % de la diferencia pareada en 0,5 ms o menos, y p95 del cuadro que no suba más de 0,5 ms. Además `S/Vfx` tiene que ser igual al del commit medido: si cambia, hay que volver a medir.

Medido sobre `3ce895e9`:
| Escena | Diferencia mediana (intervalo 95 %) | p95 con − sin | Cuadros con partículas |
|---|---|---|---|
| Operación | −0,01 ms (−0,17 a 0,22) | −0,35 ms | 7 % |
| Operación + catálogo Mil | −0,14 ms (−0,47 a 0,04) | −0,34 ms | 8 % |
| Dominio | 0,03 ms (−0,02 a 0,07) | 0,03 ms | 21 % |
| MOBA tardío | 0,03 ms (0,02 a 0,04) | 0,07 ms | 100 % |

- Límites: CPU sin dibujo. En Operación los efectos son escasos aun con enemigos invulnerables (costo sostenido, no de ráfaga), y la actividad varía entre corridas (3 a 21 %): la prueba exige 5 % como mínimo.

## Basura por cuadro (pedido de sub27 y TOT-REN-GALERIA-VFX)
Medido con `MedirEscenas -pilas si`, B por cuadro, antes → después:
- Las líneas listadas (`LienzoNucleo`, `Familia_ExplosionMortero`, `FamiliaFx` cintas, `NucleoMil`, `Vfx.cs` 45/55/108) → no aparecen o 1 B (nombre de un colisionador nuevo).
- Galería de efectos: 1544 → 729 B. Lo que queda es de familias de `Mil/Vfx` no listadas (Invocación 528, ImpactoVidrio 67, CuraciónArea 58, Teletransporte 29, ExplosiónGranada 20, ExplosiónCadena y `FxModelo` 26). Nada de `S/Vfx`.
- Quedan creaciones de una sola vez (mallas de figura, texturas y materiales de `Mil`), unos 150 B promediados en la ventana de RTS.

- Regenerar: `Tools/Linux/unity_cola.sh x -nographics -executeMethod SP.EditorTools.MedirVfxPares.Correr -escena operacion` (y `-mil`, `moba_tarde`; `dominio` con `XVFB=1` y sin `-nographics`), copiar `Logs/vfx_pares.tsv` bajo el encabezado.
- Basura de la galería: 0 B por cuadro (antes 70).

## Medido
- `TOT-VFX-TOPE`: pico 2946 partículas, 88 objetos.
- `TOT-VFX-APAGADO`: 1402 pedidos en una partida MOBA; mismo estado final con los efectos apagados.
- `TOT-VFX-CARGA`: mediana cerca de 0,19 ms (CPU del hilo principal, carga sintética máxima; el dibujo NO se midió, no hay GPU).
- Con `claude/coord-total` 63296f23 fusionada: (último: 86e72506) suite en verde y coherencia 291 OK, 0 fallas.

## Archivos ajenos tocados (una llamada por evento, solo efecto)
| Archivo | Evento |
|---|---|
| `Moba/JuegoMoba.cs` | cada evento de la simulación; estado de torres y Núcleo (2 líneas) |
| `Rts/RtsControles.cs` | orden del jugador |
| `Rts/RtsOrdenes.cs` | obra lista, derrumbe |
| `Ambiente/Peligros/Tornado.cs`, `Huracan.cs`, `TrenPeligroso.cs` | armado, lluvia, tren en paso |
| `Secuencias/Secuencia.cs`, `MisionMoto.cs`, `MisionLancha.cs`, `MisionArtillero.cs` | explosión, tiro, estela, aterrizaje, rotor |
| `Bestiario/InfectadoDeBestiario.cs` | inicio del aviso de ataque, muerte |
| `ProjectSettings/EditorBuildSettings.asset` | escena de la galería |

## Capturas (`sub18_capturas/`) y lo NO verificado a la vista
- Vistos en partida y corregidos: 12 avisos, historia, RTS (orden, obra lista, derrumbe), barro, muerte, curación, MOBA (habilidades, nivel), vehículos, clima.
- Sin ver a la vista: humo de torres del MOBA, rasgos del bestiario, humo y chispas del tren después de los cambios, lavado de rotor del artillero (el piso queda bajo el marco del helicóptero).
- El polvo de la estela de la moto se ve como manchas planas.
- Un aviso sigue en el piso aunque el enemigo muera durante la preparación (como mucho 1,4 s).

## Para otras dueñas
- Lo avisado en la primera vuelta (vías y bestiario) ya no falla en la coherencia.
