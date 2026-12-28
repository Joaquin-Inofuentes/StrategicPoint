# sub22 · Galerías de los catálogos en el menú

Qué hace: tarjeta **GALERIAS** en MODOS → pantalla con 6 catálogos → visor (una escena, `Scenes/Galerias/SC_Galeria.unity`). ESC vuelve a GALERIAS y de ahí al menú. Código en `Assets/_Project/Scripts/Galerias/`. Cubre A11-07 y la parte de galerías de A11-10 (A11-10 también pide usar los catálogos en niveles: eso es de sub23/sub24).

Cómo se prueba: `Tools/Linux/unity_cola.sh coh -nographics -executeMethod SP.EditorTools.ChecksCoherencia.CorrerTodos -coh TOT-GAL` y, en Play real, `XVFB=1 Tools/Linux/unity_cola.sh galrec -executeMethod SP.EditorTools.RecorridoDeGalerias.Correr` (capturas y `recorrido.txt` en `Logs/galerias/`).

## Inventario previo
| Escena / galería | En Build Settings antes | Qué le faltaba a una persona |
|---|---|---|
| `SC_GaleriaMilFx` | no | entrada desde el menú, volver, ver cuántos hay |
| `Mil/Geo/SC_GaleriaMilGeo` | no | ídem; todo a la vez, solo cámara libre |
| `SC_GaleriaMilPiezas`, `SC_TestLevel_MilPiezas` | no | herramientas de Editor, no se abren desde el juego |
| `Vida/SC_Vida_Zoologico`, `SC_Vida_Plaga` | no | desfile sin elegir, sin volver, sin reacciones |
| `Vida/SC_Vida_Animales_Banco` | no | banco de prueba automático |

Se dejaron como estaban (son de Mil y Vida). El visor nuevo usa sus catálogos y fábricas.

## Conteos (leídos del catálogo en el momento)
| Galería | Elementos | Distintos | Familias |
|---|---|---|---|
| Efectos | 1374 | 1373 | 138 |
| Geometría | 1342 | 1338 | 132 |
| Piezas y prefabs | 1235 | 1235 | 134 |
| La Plaga | 56 (60 menos 4 en rediseño) | 56 | 12 |
| Animales | 354 | 354 | 51 |
| Civiles | 120 | 120 | 15 |

Soldados: no integrados. Sumarlos es un adaptador más en `ListaDeGalerias.Todas`.

**Zombis ocultos:** ZOM-01, ZOM-31, ZOM-45 y ZOM-47 están en `ExhibidorDePlaga.Ocultos`. Cuando sub24 termine el rediseño, vaciar esa lista (lo cubre `TOT-GAL-OCULTOS`).

**Civiles menores:** a los 19 de edad niño o adolescente no se les ofrece HERIRLO ni MATARLO (`TOT-GAL-MENORES`). Queda rutina, caminar, correr y la reacción a un tiro.

## Manejo
Flechas: elemento y familia · Re/Av Pág: 10 familias · arrastrar o Q/E: girar · rueda o Z/X: acercar · R: centrar · ESPACIO o 1-9: probar · WASD: manejar (vehículo abordado) · ESC: volver. Mando: cruceta, stick derecho, gatillos, A/X, Y, B. Todo tiene botón en pantalla.

## Archivos de otros que toqué
| Archivo | Cambio | Por qué |
|---|---|---|
| `UI/Modos/CatalogoDeModos.cs` | +1 línea | tarjeta GALERIAS (12ª) |
| `UI/Modos/PantallaDeModos.cs` | +3 líneas | abrir la pantalla; marca APAGADO |
| `UI/Modos/AjustesDeContenido.cs` | +4 líneas | interruptor GALERIAS DE CATALOGOS (`sp_gal_activas`, encendido de fábrica) |
| `Efectos/DirectorDeEfectos.cs` | +1 condición | sin lluvia en las galerías (A11-11) |
| `Presentation/AmbienteDeBioma.cs` | +1 línea | sin sonido de bosque con lluvia |
| `Presentation/LuzLegible.cs` | +1 condición | la galería pone su propia luz |
| `ProjectSettings/EditorBuildSettings.asset` | +1 escena | `SC_Galeria` |
| `Assets/ZzGrabador/Grabador.cs` | +1 línea | `-bot galerias` (`GrabadorGalerias.cs`) |
| `UI/Modos/Editor/ChecksCoherencia.Modos.cs` | +1 entrada | camino de vuelta al menú de `galerias` |
| `Editor/Rendimiento/Escenarios.cs` | +1 entrada | escenario `galerias` (`SC_Galeria`) |
| `Docs/FASE_TOTAL/rendimiento_medicion.tsv` | +1 fila (y su comentario) | `TOT-REN-COMPLETA`; medida aparte, en otra máquina que el resto |

## Límites
- En algún ángulo de cámara el blanco de prueba tapa una pieza muy chica (se ve con la mina antipersona).
- El zombi de la galería muestra el cuerpo y las animaciones de la ficha; no ejecuta su ataque especial (charco, humo, agarre) contra una víctima.
- El soldado que aborda un vehículo es un muñeco: se maneja el motor y la torreta, no la cámara de juego.
- El mando no se probó con un dispositivo (solo el código).
- Los tiempos de cuadro del recorrido son del Editor con dibujo por software; no sirven como medida de rendimiento de una máquina real.

## Medido
- Escena de la galería quieta (Editor en Play, sin dibujar, `MedirEscenas -escenarios galerias`): p50 0,34 ms, p95 0,61 ms, máx 6,02 ms, basura media 77 B.
- `TOT-GAL-*` en edición, 20 elementos por catálogo: p95 de un paso entre 0,00 y 0,05 ms; peor `Mostrar` 39 ms.
- No medido: cuadros por segundo en un player con GPU, ni el costo de dibujar; los efectos no avanzan en la medición de edición.
- Video: `Video/galerias.mp4` (290 s, seis galerías, build de `ab23eddb`, 0 errores y 0 excepciones en el log).

## Portón completo (sobre `29112646`)
Compila sin errores, suite OK, coherencia 536 con 16 rojas, ChecksTotal 178 con 13 rojas, sin cambios nuevos en el repositorio. 12 rojas están en `linea_base.tsv`. No están:

| Roja | En el portón | Repetida aislada |
|---|---|---|
| `MIL-GEO-COSTO` | 2,11 ms (tope 2) | falla, 2,23 ms |
| `MIL-PRE-COSTO` | 2,67 ms (tope 2) | falla, 3,05 ms |
| `TOT-AMB-COSTO-OLEADA` | mediana de p95 0,352 ms (tope 0,3) | falla, 0,337 ms (antes pasó una vez) |
| `COH-CTF-04B` | una partida no termina | pasa |

Mi rama no cambia `Scripts/Mil`, `Scripts/Ambiente` ni `Scripts/Estandarte` respecto de la coordinadora. No las corrí sobre la base en esta máquina, así que no está probado que allá fallen igual.
