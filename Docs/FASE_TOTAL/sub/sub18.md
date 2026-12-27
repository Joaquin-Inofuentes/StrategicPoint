# sub18 · efectos visuales

## Hecho
- Modos conectados por un puente (`S/Vfx/VfxModos.cs`): MOBA, RTS, tornado, huracán, tren, moto, lancha, misiones, bestiario.
- `VfxAuto` cubre muertes y curaciones de soldados. `-vfxoff` apaga toda la fachada.
- Nubes despegadas del piso; borde de daño con tope 0,35; galería agregada a EditorBuildSettings.

## Auditoría A02 (módulo efectos)
| Id | Estado | Prueba o motivo |
|---|---|---|
| A02-05 (galería en la build) | arreglado | escena en EditorBuildSettings; COH completa sin fallas de efectos |
| A02-76 (nadie llama la API) | arreglado en parte | MOBA (con torres y Núcleo), RTS, clima, vehículos, rotor, huracán, 12 avisos (`TOT-VFX-AVISOS`), rasgos activos (furia, aceleración, escudo, regeneración). **Sigue:** transiciones y clima en las tomas de Historia (la escena es interfaz a pantalla completa de sub17) y un efecto para cada uno de los demás rasgos |
| A02-77 (presupuesto y `-vfxoff`) | arreglado | `TOT-VFX-TOPE` (tope por capa y presupuesto global), `-APAGADO`, `-COSTO`. El tope es por capa de partículas, no por cada receta |
| A02-78 (basura por impacto) | arreglado sin medir | superficie cacheada por collider y nombre de escena por cambio de escena; no medí la basura con `ProfilerRecorder` |

## Medido
- `TOT-VFX-TOPE`: pico 2946 partículas, 88 objetos.
- `TOT-VFX-APAGADO`: 1402 pedidos en una partida MOBA; mismo estado final con los efectos apagados.
- `TOT-VFX-COSTO`: mediana 0,188 ms, p95 0,348 ms (CPU del hilo principal, carga sintética máxima; el dibujo NO se midió, no hay GPU).
- Con `claude/coord-total` 63296f23 fusionada: suite en verde (exit 0); coherencia 275 OK y 2 fallas previas (COH-AMB-06, COH-BES-12).

## Archivos ajenos tocados (una llamada por evento, solo efecto)
| Archivo | Evento |
|---|---|
| `Moba/JuegoMoba.cs` | cada evento de la simulación; estado de torres y Núcleo (2 líneas) |
| `Rts/RtsControles.cs` | orden del jugador |
| `Rts/RtsOrdenes.cs` | obra lista, derrumbe |
| `Ambiente/Peligros/Tornado.cs`, `Huracan.cs`, `TrenPeligroso.cs` | armado, lluvia, tren en paso |
| `Secuencias/Secuencia.cs`, `MisionMoto.cs`, `MisionLancha.cs` | explosión, estela, aterrizaje |
| `Bestiario/InfectadoDeBestiario.cs` | inicio del aviso de ataque, muerte |
| `ProjectSettings/EditorBuildSettings.asset` | escena de la galería |

## Capturas (`sub18_capturas/`) y lo NO verificado a la vista
- Vistos en partida: polvo del rotor, rayas del huracán, MOBA (habilidades, subida de nivel, curación), explosiones en RTS, polvo de moto, estela de lancha, tornado, tren, aviso de cable del bestiario.
- Sin ver en partida: los demás tipos de aviso del bestiario (solo en galería), orden y obra lista del RTS, barro al aterrizar la moto, salpicaduras de lluvia, muertes y curaciones de `VfxAuto`, humo de torres, rasgos del bestiario, chispas del tren.
- El polvo de la moto se ve como manchas planas; se puede afinar.
- Un aviso sigue en el piso aunque el enemigo muera durante la preparación (dura como mucho 1,4 s).

## Para otras dueñas
- sub12: `-ambauto` de las vías no termina (igual con `-vfxoff`); coincide con COH-AMB-06.
- sub14: con bestiario la supervivencia no llega a las 6 olas (COH-BES-12); con el equipo invulnerable la ola 2 no terminó en 1800 s.
