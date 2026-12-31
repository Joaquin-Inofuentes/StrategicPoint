# Fase 4 · H Audio

**Resumen:** enganches, voces y zombis hechos; nada se escuchó, solo medido.

| Punto | Hecho | Cómo se comprobó | Falta |
|---|---|---|---|
| Enganches para los 5 audios | `Resources/Audio/Usuario/{introduccion,accion,calma,menu,selector}`, con fundidos y reemplazo. Hoja: `Usuario/LEEME.md` | `F4-H-ENGANCHES` | Probarlos con los archivos reales y en el navegador |
| Voces | 467 clips: historia, radio, tomas de zombis, secuencias, comandante, avisos fijos y órdenes (`Voces/lista.tsv`) | `F4-H-VOCES`: cada línea de escena termina antes del avance automático | Ver abajo |
| Zombis | Grabaciones CC0 con variantes (gemido, grito, muerte, salto, impacto); gemido desde donde está el infectado; muerte e impacto propios | `F4-H-ZOMBIS`, `SON-*`, `TOT-AUD-*` | Escucharlo en partida |
| Invitación (área I) | `Audio/UI/invitacion` | `F4-H-ZOMBIS` | Que I lo dispare |
| Peso | 8,0 MB en origen, 6,4 MB importado en el editor (límite 15) | `F4-H-PESO` | No se armó el build WebGL (recomprime en AAC) |

## Voces: lo que no quedó
- **No son rioplatenses de origen** (son de España y México); se fuerza el «sh» en ll/y. La única voz argentina de Piper (`daniela`) se descartó: su modelo base sale de un corpus con licencia solo para investigación.
- Sin voz: textos armados en el momento (con nombres o números), tutorial, diario y fichas, pistas.
- 6 frases duran hasta 0,7 s más que su toma.
- Si cambia un texto, correr `Tools/Sonido/generar_voces.py`.
- Las líneas del comandante habían quedado mudas a propósito en una ronda anterior; con «voces para todo» volvieron.

## Otras cosas a saber
- Con `accion.*` en la carpeta se vuelve a activar la música de combate por cercanía (apagada desde el bug #144).
- MOBA, RTS y zombis siguen con sus fondos; no usan `calma` ni `accion`.
- El operador no puede oír: nivel y duración medidos (voces −18 dBFS RMS, pico ≤ −1,5; zombis −17 a −24 RMS).

## Archivos de otras áreas tocados (enganches de una o pocas líneas)
`Historia/RadioDeCampo.cs`, `Operacion/OperacionHud.cs`, `Operacion/VozDeCinematica.cs`, `Secuencias/Secuencia.cs`,
`UI/AlertQueue.cs`, `UI/AvisoUnico.cs`, `Zombis/NivelZombi.cs`, `Zombis/Olas/ArenaDeOlas.cs`, `Zombis/JuegoZombi.cs`,
`Zombis/Olas/JuegoDeOlas.cs`, `Zombis/Escuadra/SalNegraDirector.cs`, `Zombis/Olas/Escuadra/OlasDirector.cs`,
`Presentation/CubeFxReactor.cs`.
