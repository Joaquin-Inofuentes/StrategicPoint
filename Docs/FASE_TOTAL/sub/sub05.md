# sub05 · audio

Rama `claude/sub05-audio`. Detalle en `Docs/FASE_TOTAL/audio.md`. Carpeta propia: `S/Sonido/Total/`.

## Archivos de otros módulos tocados (para fusionar)

| Archivo (`S/`) | Qué | Por qué |
|---|---|---|
| `Moba/JuegoMoba.cs` | 6 líneas: compra, inicio, fin, eventos, habilidad; se quita el `Logro` de subida de nivel | enganche |
| `Rts/RtsControles.cs` | 3 líneas: enganchar avisos, selección, orden | enganche |
| `Rts/RtsOrdenes.cs` | 2 líneas: unidad lista, torreta | enganche |
| `Rts/RtsDirector.cs` | 1 línea en `Terminar` | enganche |
| `Estandarte/BanderaDirector.cs` | `Avisar` pierde el parámetro `SfxKind`; cada evento llama a `SonidosDeBandera` | reemplaza sonidos genéricos |
| `Secuencias/Secuencia.cs` | 5 líneas: aviso de enemigo, recalentado, control, caída, final | enganche, R10 |
| `Ambiente/Peligros/Huracan.cs`, `HelicopteroDeAtaque.cs` | cambia el `SonarEn("alerta")` del aviso | avisos distinguibles |
| `Ambiente/Peligros/Tornado.cs` | 1 línea al final de `Avanzar` | aviso |
| `Ambiente/Peligros/KitDeAmbiente.cs` | `Sonido()` escala en vez de recortar | rotor saturaba |
| `Ambiente/Demo/NivelAmbiente.cs` | interacción, ganado, perdido | enganche |
| `Historia/RadioDeCampo.cs`, `EscenaDeHistoria.cs` | baja del resto al hablar; fondo de la escena | ducking, sin silencios |

No se tocó ningún compartido de la lista de INT (`GenericSfx`, `AudioDirector`, etc.), ni escenas, ni metas ajenos.

## Resultados (Unity 6000.6.2f1, batch sin gráficos), con `claude/coord-total` 63296f23 ya mezclada

- Suite (`HeadlessTestRunner.RunAll`): pasa (exit 0).
- Coherencia completa: 294 OK, 0 fallas (exit 0).
- `ChecksTotal -tot TOT-AUD`: 5 de 5 OK.
- Conflictos al mezclar, resueltos conservando ambos lados: `EscenaDeHistoria.cs` (queda `RecursosCache`), `JuegoMoba.cs` y
  `RtsControles.cs` (sonido + `VfxModos`).

## Falta

Escucha y grabación en juego; aviso del huracán a 1,8 s (R10 pide 3 s, es de Ambiente); limitador sin control de pico real.
