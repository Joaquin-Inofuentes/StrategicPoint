# Fase 4 · H Audio

**Resumen:** enganches, voces y zombis hechos; nada se escuchó, solo medido.

| Punto | Hecho | Cómo se comprobó | Falta |
|---|---|---|---|
| Enganches para los 5 audios | `Resources/Audio/Usuario/{introduccion,accion,calma,menu,selector}`, con fundidos y reemplazo. Hoja: `Usuario/LEEME.md` | `F4-H-ENGANCHES` | Probarlos con los archivos reales y en el navegador |
| Voces | 738 clips: historia, radio, tomas, secuencias, comandante, avisos, órdenes, tutorial, diario, fichas, pistas y textos armados en su versión genérica (`Voces/lista.tsv`) | `F4-H-VOCES`, `F4-H-TANDA2`; ninguna toma se pasa de su tiempo | Ver abajo |
| Zombis | Grabaciones CC0 con variantes (gemido, grito, muerte, salto, impacto); gemido desde donde está el infectado; muerte e impacto propios | `F4-H-ZOMBIS`, `SON-*`, `TOT-AUD-*` | Escucharlo en partida |
| Invitación (área I) | `Audio/UI/invitacion` | `F4-H-ZOMBIS` | Que I lo dispare |
| Peso | 13,9 MB en origen, 11,3 MB importado en el editor (límite 15); no hubo que dejar nada afuera | `F4-H-PESO` | No se armó el build WebGL (recomprime en AAC) |

## Voces: lo que no quedó
- **No son rioplatenses de origen** (son de España y México); se fuerza el «sh» en ll/y. La única voz argentina de Piper (`daniela`) se descartó: su modelo base sale de un corpus con licencia solo para investigación.
- Los textos con nombres o números dicen una frase genérica (`Voces/genericas.txt`). Un texto armado nuevo sin patrón queda mudo.
- En el tutorial se oyen la instrucción y la ayuda; las casillas y algunos mensajes armados no.
- Una sola voz a la vez: aviso < tutorial < diálogo (escena, cinemática, radio, diario).
- Si cambia un texto, correr `Tools/Sonido/generar_voces.py`.
- Las líneas del comandante habían quedado mudas a propósito en una ronda anterior; con «voces para todo» volvieron.

## Portón rápido (31/12, sobre `c2bfe74f`)
731 comprobaciones, 13 rojas: las 12 conocidas y `TOT-HIS-CAMPANA` (cambió el código de los capítulos: hay que volver a correr `JugarCampana`, unos 25 min).
Suite: la roja de búsquedas globales era de este cambio y quedó corregida; `Resources.Load` en `UI/Inicio/Estilo.cs` y `Transform.Find` (147 de 143) no salen de este diff.
Después de la segunda tanda se corrieron `F4-H`, `SON-`, `TOT-AUD` y la suite, no el portón entero.

## Otras cosas a saber
- Con `accion.*` en la carpeta se vuelve a activar la música de combate por cercanía (apagada desde el bug #144).
- MOBA, RTS y zombis siguen con sus fondos; no usan `calma` ni `accion`.
- El operador no puede oír: nivel y duración medidos (voces −18 dBFS RMS, pico ≤ −1,5; zombis −17 a −24 RMS).

## Archivos de otras áreas tocados (enganches de una o pocas líneas)
`Historia/RadioDeCampo.cs`, `Operacion/OperacionHud.cs`, `Operacion/VozDeCinematica.cs`, `Secuencias/Secuencia.cs`,
`UI/AlertQueue.cs`, `UI/AvisoUnico.cs`, `Zombis/NivelZombi.cs`, `Zombis/Olas/ArenaDeOlas.cs`, `Zombis/JuegoZombi.cs`,
`Zombis/Olas/JuegoDeOlas.cs`, `Zombis/Escuadra/SalNegraDirector.cs`, `Zombis/Olas/Escuadra/OlasDirector.cs`,
`Presentation/CubeFxReactor.cs`, `Historia/DiarioDeHistoria.cs`, `Tutorial/TutorialUI.cs`, `Zombis/CineZombi.cs`.
