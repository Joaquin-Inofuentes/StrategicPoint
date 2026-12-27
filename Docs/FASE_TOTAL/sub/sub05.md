# sub05 · audio

Rama `claude/sub05-audio`. Detalle en `Docs/FASE_TOTAL/audio.md`. Carpeta propia: `S/Sonido/Total/`.

## Enganches sobre coord-total 51e99efd

`Sonido/Total/PuenteDeSonido.cs` escucha sin tocar módulos: MOBA (inicio, música, habilidades, final) y RTS (avisos, selección, orden).

Líneas que quedan en archivos ajenos:

| Archivo (`S/`) | Qué |
|---|---|
| `Moba/JuegoMoba.cs` | 1 línea: `SonidosDeMoba.Evento` junto a la de `VfxModos`; se quita el `Logro` genérico de subida de nivel |
| `Rts/RtsOrdenes.cs`, `RtsDirector.cs` | unidad lista, torreta, final |
| `Estandarte/BanderaDirector.cs` | eventos de bandera (reemplaza el `SfxKind` de `Avisar`) |
| `Secuencias/Secuencia.cs` | aviso de enemigo, recalentado, control, caída, final, música de cinemática |
| `Ambiente/Peligros/Huracan.cs`, `HelicopteroDeAtaque.cs`, `Tornado.cs` | avisos propios |
| `Ambiente/Peligros/KitDeAmbiente.cs` | `Sonido()` escala en vez de recortar |
| `Ambiente/Demo/NivelAmbiente.cs` | interacción, ganado, perdido |
| `Historia/RadioDeCampo.cs`, `EscenaDeHistoria.cs` | ducking y fondo |

`RtsControles.cs` queda igual al de su dueña. Grabador de audio por modo: `Assets/ZzGrabador/GrabadorModos.cs` (`-audiomodo`).

## Resultados (Unity 6000.6.2f1, batch sin gráficos) sobre coord-total 51e99efd

Suite exit 0; coherencia 351 OK, 0 fallas; `ChecksTotal` 74/74.

## Falta

Grabación real por modo en un player (en Editor batch sale muda; el build no terminó en más de una hora compilando shaders y se cortó);
escucha; limitador sin control de pico real.
