# sub07 · tutoriales de los modos nuevos

## Qué hace
"Primeros pasos" (5 a 7 pasos) para BRECHA/MOBA, RTS, bandera, moto, lancha, helicóptero, playa de maniobras, temporal y bestiario
(pantalla + olas). Cada paso avanza por estado real del juego. Cartel chico contra un borde, se salta con RETROCESO (o clic en el
botón), se guarda (`sp_tutmodo_<id>`) y se reactiva en Configuraciones > TUTORIALES DE MODOS. No sale en bots ni autoplay.
Código: `S/Tutorial/Modos/`. El "polígono" del encargo no existe en el código a este commit: no tiene pasos.

## Cómo se prueba
- `ChecksCoherencia.CorrerTodos -coh TOT-TUT` (5 pruebas). El resultado queda en el log (`[Coherencia]`).
- Capturas: `XVFB=1 Tools/Linux/unity_cola.sh tutcap -executeMethod SP.EditorTools.CapturarTutoriales.Jugar -tutcaptura Docs/FASE_TOTAL/sub/sub07_capturas`.
- Límites: ninguna persona lo jugó. Las pruebas completan cada paso con un bot; en RTS dan la obra por terminada (sin física los
  obreros no llegan) y en los dos niveles de clima ubican al personaje y no lo dejan morir (ver hallazgo 1).

## Enganches en archivos de otros (para fusionar)
| Archivo (en `S/`) | Cambio |
|---|---|
| `Moba/JuegoMoba.cs` | 1 línea al final de `Empezar` |
| `Rts/RtsControles.cs` | 1 línea al final de `Iniciar` |
| `Estandarte/BanderaDirector.cs` | 1 línea en `Start`, tras `Desplegar()` |
| `Secuencias/Secuencia.cs` | método virtual `MostrarPrimerosPasos` y su llamada en `Start` |
| `Secuencias/Mision{Moto,Lancha,Artillero}.cs` | 1 línea cada uno (override) |
| `Ambiente/Demo/NivelAmbiente.cs` | método virtual y su llamada en `Start` |
| `Ambiente/Demo/Nivel{Vias,Temporal}.cs` | 1 línea cada uno (override) |
| `Bestiario/PantallaDeBestiario.cs` | 1 línea en `Abrir` |
| `Zombis/Olas/ArenaDeOlas.cs` | 1 línea al final de `Preparar` |
| `UI/PanelAjustesExtra.cs` | 2 líneas (preparar y refrescar el botón) |
| `UI/LayoutDeAjustes.cs` | `"TutorialesDeModos"` en la lista de botones de INTERFAZ |

## Verificado tras traer `claude/coord-total` (86e72506)
- Suite `HeadlessTestRunner.RunAll`: exit 0 (búsquedas globales 39 de 39).
- Coherencia completa: 294 OK, ninguna FALLA. `ChecksTotal`: sin fallas, con `TOT-TUT-01..05`.
- Las 9 capturas se rehicieron sobre esa integración.

## Para saber
- En las tres secuencias, con las cadencias y el enfriado actuales el arma se enfría entre tiros más de lo que se calienta
  (lectura del código, sin probar en juego); el texto del tutorial no menciona el recalentado.
