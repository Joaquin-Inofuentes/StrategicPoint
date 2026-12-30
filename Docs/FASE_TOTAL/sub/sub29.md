# sub29 — basura por cuadro de los sistemas nuevos

## Resumen en 10 palabras
Basura casi a cero; queda Vfx, Rts, Enemigos y log.

## Cómo se perfiló
`MedirEscenas -pilas si`. La herramienta anota solo 3 marcos por pila y escondía al que llama desde las carpetas nuevas; para perfilar la amplié en local a 14 marcos y la revertí (no está en ningún commit). Líneas de la tabla: las de antes de arreglar.

## Escena → sistema → archivo:línea → bytes por cuadro (antes)

| Escena | Sistema / causa | Archivo:línea | B |
|---|---|---|---|
| zombi_n1–n7 | La Plaga: lambda armada en cada paso | `Vida/Zombis/Controlador/PlagaEnJuego.cs` Capitulo y Arrancar | 152 + 24 |
| zombi_n1–n7 | Bestiario en campaña: lambda | `Bestiario/BestiarioEnCampana.cs` Paso | 24 |
| olas_* | La Plaga en olas: igual | `PlagaEnJuego.cs` Arena y Arrancar | 152 + 24 |
| olas_bestiario | Voz sintetizada en plena ola | `Bestiario/Voces.cs:21` | 133 |
| galeria_vfx, moba, secuencias | `Enum.TryParse` por partícula | `Mil/Vfx/Vista/LienzoNucleo.cs:20` | 9–671 |
| galeria_vfx | Silueta nueva por partícula | `Familia_Invocacion.cs:30` | 432 + 96 |
| galeria_vfx, moba | Arreglo de puntos por cinta | `FamiliaFx.cs:273` | 1–97 |
| galeria_vfx | Recortes de texto, forma de cruz por partícula | `Familia_ImpactoVidrio.cs:58`, `Familia_CuracionArea.cs:54`, `ExplosionMortero.cs:61`, `ExplosionGranada.cs:66`, `Teletransporte.cs:82`, `ExplosionCadena.cs:21` | 8–67 |
| secuencia_moto, derrumbe_nivel5 | Mallas, texturas y materiales creados al primer uso | `Mil/Vfx/Vista/NucleoMil.cs:51, 65, 237` | 30–61 |
| nivel3, derrumbe_nivel3 | Sonido del tornado sintetizado en partida | `Ambiente/Peligros/Tornado.cs:87` | 382 |
| nivel5, derrumbe_nivel5 | Sonido del helicóptero sintetizado en partida | `Ambiente/Peligros/HelicopteroDeAtaque.cs:148` | 162 |
| operacion, derrumbes | Sonidos de efectos sintetizados al primer uso | `Ambiente/Peligros/KitDeAmbiente.cs` Sintetizar | 16–40 |
| gameplay | Orden de civiles con lambda | `Vida/Civiles/Controlador/GenteDeNivel.cs` Update | 31–33 |
| gameplay, zombi_n5, n6 | Nombres de hueso concatenados | `Familia_Saltadores.cs:140`, `Familia_Aracnidos.cs:198` | 3–46 |
| gameplay | Claves de animación (`params`) | `Familia_Deporte.cs:144` | 5–17 |
| galerias | Textos sin tilde en cada repetición | `Galerias/Exhibidor.cs:86`, `ExhibidoresMil.cs:45` | 2 |

## Qué se hizo
- Todo lo de texto, enum y forma fija se resuelve una vez y se guarda.
- Lambdas que capturan: fuera del método que corre por cuadro.
- Sonidos, voces, mallas, materiales de sello, pools y estallidos: al armar el nivel.
- Sin cambios de balance ni de conducta. `LienzoCpu` (medición de efectos) ahora copia los puntos de cada cinta.

## Antes → después (`gc_nuevos`, B por cuadro)
| Escena | antes | después |
|---|---|---|
| gameplay | 41 | 1 |
| operacion | 37 | 5 |
| nivel3 | 419 | 18 |
| nivel4 | 2 | 2 |
| nivel5 | 263 | 38 |
| zombi_n1 | 200 | 0 |
| zombi_n2 | 200 | 0 |
| zombi_n3 | 200 | 0 |
| zombi_n4 | 200 | 11 |
| zombi_n5 | 246 | 0 |
| zombi_n6 | 215 | 0 |
| zombi_n7 | 200 | 0 |
| olas_estacion | 226 | 35 |
| olas_playa | 176 | 0 |
| olas_represa | 176 | 0 |
| moba | 85 | 2 |
| rts | 414 | 361 |
| secuencia_moto | 61 | 4 |
| secuencia_lancha | 62 | 6 |
| secuencia_artillero | 45 | 0 |
| ambiente_temporal | 29 | 29 |
| olas_bestiario | 506 | 222 |
| derrumbe_nivel3 | 427 | 49 |
| derrumbe_nivel5 | 243 | 28 |
| prueba | 13 | 1 |
| galeria_vfx | 1542 | 20 |
| galerias | 4 | 0 |

`horda` (179 antes) no se re-midió: es de otra sesión. La tabla versionada (`rendimiento_medicion.tsv`) no se tocó, así que las `TOT-REN-*` siguen leyendo las cifras viejas hasta que sub06 vuelva a medir.

## Lo que queda (no es de mis carpetas, salvo lo marcado)
| Dónde | Escenas | B | Qué es |
|---|---|---|---|
| `Vfx/VfxModos.cs:82` → `Vfx.cs:45` (desde `Huracan.cs:151`) | ambiente_temporal, olas | 29 | impacto del huracán |
| `Vfx/Vfx.cs:108`, `:99`, `:91` | nivel5, derrumbes, operacion, rts | 3–16 | |
| `Vfx/VfxGaleriaDemo.cs:26, 29, 33` | galeria_vfx | 20 | la demo de la galería |
| `Vfx/VfxMallas.cs:13, 71`, `VfxNucleo.cs:198` | rts | 37 + 32 | mallas de figura al primer uso |
| `Vfx/Vfx.cs:45` desde `VfxModos.cs:154` | secuencia_moto, lancha | 3–5 | |
| `Rts/RtsControles.cs:82`, `RtsOrdenes.cs`, `RtsIA.cs` | rts | ~60 | |
| `Core/EventBus.cs:127` desde `Presentation/*` y `Tropa/ReservaDeSoldados.cs` | rts | ~70 | suscripciones al sacar de la reserva (sub27) |
| **mío, resto:** `Vida/Zombis/Controlador/DibujoDeZona.cs:14`, `Ataques_Humo.cs:52` | zombi_n4 | ~11 | se arma una zona cuando aparece el ataque, no en cada cuadro |
| `Enemigos/MallaProcedural.cs:120`, `KitDeEnemigo.cs:141` | olas_bestiario | ~80 | armar una bestia al aparecer (desde `Bestiario/Siluetas.cs`) |
| **mío, sin arreglar:** `Ambiente/Modos/ClimaEnModos.cs` informe cada 20 s | nivel3, nivel5, derrumbes, olas_estacion | 13–17 | línea de log; quitarla o espaciarla cambia el registro |

Con tope 0, las escenas con estos restos siguen en rojo aunque la cifra sea mucho menor.

## Pruebas
- `porton.sh s29 --rapido`: **PORTON OK**, 0 errores CS, suite OK, 576 comprobaciones; las 17 rojas son todas de la línea base.
- Las lentas que la rápida saltea, para lo tocado: `TOT-BES` 9/9, `TOT-MOBA` 11/11, `TOT-SEC` 20/20, `COH-MOBA` 9/9, `COH-BES` 21/21, `COH-SEC` 8/8, `COH-ZOM-40` OK.
- `TOT-BES-CONTEO` en verde con `distintos=106`.
- «Antes» de las pruebas: la línea base (las rojas son las mismas); no corrí una pasada aparte previa.
- Último commit de código (`9359e897`: orden de civiles y arreglo de cintas) entró antes del portón.

## Segunda tanda (encargos del coordinador, sobre coord-total)
- **Informe de clima** (`ClimaEnModos`): ahora sale una vez, al irse el nivel, no cada 20 s. `nivel3` 18 → 0 B. El resto de `olas_estacion` (60 B en esa corrida) es `Vfx` (29 B) y armado de especiales en `Enemigos`.
- **`Familia_Aracnidos.cs:198`** (31 B en bandera Río): ya lo arreglaba `c88e900d`; en la medición de `bandera_rio` no aparece.
- **`Mil/Vfx`**: pasa a sub18.
- **`MallaProcedural` / `KitDeEnemigo`** (olas_bestiario): no es código del bestiario, son los ayudantes compartidos de `Scripts/Enemigos`; `Bestiario/Siluetas.cs` los llama al armar una bestia nueva y crean malla o material una sola vez por medida. No se tocó.
- **`VIDA-ZOM-COSTO`: sin arreglar.** Mediana en frío 2,8–3,4 ms según la corrida (tope 3); en caliente 0,7–1,2 ms. En una corrida desglosada (288 ms las 60 fichas): 94 en pedir mallas (1308 nuevas), 53 en crear piezas, 19 en materiales, 16 en `Cerrar`; el resto no se midió aparte (se presume compilación JIT de cada armador, porque en caliente desaparece). Se probó redondear medidas a 5 y 10 mm (cambia geometría) y crear las piezas con sus componentes de una vez: ninguna diferencia mayor que el ruido entre corridas. No se dejó nada. Opción, que decide quien sea dueño de la prueba: una vuelta de calentamiento antes de cronometrar.
