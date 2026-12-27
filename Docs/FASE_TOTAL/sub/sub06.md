# sub06 · rendimiento: toques en archivos compartidos o de otro módulo

Para que el coordinador resuelva choques al fusionar. Todo lo demás está en `S/Editor/Rendimiento/` (nuevo).

| Archivo | Qué | Por qué |
|---|---|---|
| `S/Presentation/Fragmentador.cs` | `Romper`: corta sobre buffers fijos; 4 líneas devuelven la lista del lote a un montón (`libres`) | Una granada en el bosque pedía 7 MB en un cuadro |
| `S/UI/AimUI.cs` | Método `PrepararFormas` y 2 llamadas donde ya se crea `AnilloDeMira` | Textura de 1024 px creada al apuntar: 70 ms y 4,2 MB |
| `S/UI/CirculoDeProgreso.cs` | `public static void Precalentar()` (1 línea) | Lo mismo |
| `S/Moba/HudMoba.cs` (módulo de la principal) | `PintarMinimapa` reusa `pixMini`; repintado cada 0,1 s (3 líneas) | Clonaba 90 KB por cuadro y el freno ponía `proximoMini = 0` |

| `S/Core/NavMeshViva.cs` | `HilosDeHorneado = 1` en el rehorneado (4 líneas) | Con todos los hilos la física esperaba: cuadros de 200-300 ms |

Las cuatro cosas están medidas en `Docs/FASE_TOTAL/rendimiento.md`.
