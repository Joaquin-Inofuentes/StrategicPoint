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

## Para la unificación (`claude/unificacion-opus`)
Decisión del coordinador (28-12): la reserva de soldados **no** la escribe sub06. Esto es el diseño pedido; nada de esto está hecho ni medido.

### Reserva de soldados
- **Cupo:** cada modo que crea soldados en juego (refuerzos de bandera, tienda de Dominio, RTS, olas) declara su máximo simultáneo.
- **Precalentado:** al cargar la partida se crean inactivos y ya armados (mochila, etiqueta, materiales compartidos) hasta el cupo; comprar o reforzar activa uno. Lo creado al cargar no cuenta como basura por cuadro. Medir el costo de carga en ms y MB.
- **Reciclado:** nunca un aliado ni un cuerpo visible. Si la reserva se agota, solo un rival caído hace más de 60 s y fuera de cámara. Si entra la regla de OPUS (caído 10 s auxiliable y después se retira), el punto natural es devolverlo a la reserva en `FabricaDeSoldados.Retirar`.
- **Dónde engancha:** según OPUS, todo recluta nace en `S/Tropa/FabricaDeSoldados.Crear` (no lo revisé; no está en esta rama).
- **Cuidado:** al reusar hay que reiniciar vida, cerebro, arma, registros, eventos, marcadores y las referencias que cada modo guarda al soldado.

### De dónde sale la basura que queda (B/cuadro, `-pilas si`)
Bandera río / cantera, con los materiales compartidos ya puestos (`f76349b9`):

| Origen | Río | Cantera | ¿Lo quita la reserva? |
|---|---|---|---|
| `UnitLabelView.Construir`, desde `RegistrarTodas` en cada entrega | 243 | 437 | Sí |
| `TiendaDeUnidades.CrearSoldado` y `CubeFxReactor` | 73 | 190 | Sí |
| `Coberturas.Puntuada` | 80 | 345 | No |
| `TurretAI` → `ActorRegistry` | 148 | 148 | No |
| `SesionLog` | 117 | 117 | No |
| `WeaponHolder.TryFire` | 115 | 86 | No |
| `GameLog` (GOAP, `Feedback`) | 136 | 146 | No |

Antes de `f76349b9`, además: `WeaponBackRack` 639 / 853 y materiales de `SafeMaterial` 262 / 350.

### Síntesis de sonido al cargar (RTS)
En RTS lo que más pide es sintetizar sonidos en juego (`SfxSintetico`, `SfxSinteticoDeCampo`, `GenericSfx`; las entradas mayores, de 300 a 1470 B). Sintetizarlos al cargar, como sub14 con las voces del desfile, en el servicio común de sonido. Sin dueña asignada todavía y sin hacer. Ni con esto ni con la reserva está demostrado que se llegue a 0 B.

### Mediana de RTS: queda para después de la unificación
- `rts` contra la base: p50 +30 % (2,97 → 3,85 ms, 10 pares), porque el primer ataque NORMAL (`b8576160`, 360 → 240 s) entra en la ventana medida. Unos 2/3 de la subida vienen de ese commit.
- Igual con igual (base con el ataque a 240 s): +12 %.
- No se rehízo la base: el RTS va a cambiar con la unificación. Re-medir `TOT-REN-MEDIANA` de `rts` después.

## Cierre 2026-12-28
Lo vigente está arriba de `Docs/FASE_TOTAL/rendimiento.md`. `TOT-REN-MEDIANA` figura roja en 15 escenas, no solo en `rts`.

## Cierre 2026-12-29 (unión final `2d25c99b`)
36/36 escenas contra la base, todas p95 < 16 ms. `TOT-REN-MEDIANA` roja en 16 (7 de ellas `zombi_n*`, no comparables: escena distinta en la base); `-VERSIONADA` roja en `nivel3`. El Editor cae (SIGSEGV) al encadenar capítulos de Sal Negra: sin causa conocida.
