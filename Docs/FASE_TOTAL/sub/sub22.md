# sub22 · Galerías de los catálogos en el menú

Qué hace: tarjeta **GALERIAS** en MODOS → pantalla con 5 catálogos → visor (una escena, `Scenes/Galerias/SC_Galeria.unity`). ESC vuelve a GALERIAS y de ahí al menú. Código en `Assets/_Project/Scripts/Galerias/`. Cubre A11-07 y la parte de galerías de A11-10 (A11-10 también pide usar los catálogos en niveles: eso es de sub23/sub24).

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
| La Plaga | 60 | 60 | 12 |
| Animales | 354 | 354 | 51 |

Civiles y Soldados: no integrados al escribir esto. Sumarlos es un adaptador más en `ListaDeGalerias.Todas`.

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

## Límites
- El zombi de la galería muestra el cuerpo y las animaciones de la ficha; no ejecuta su ataque especial (charco, humo, agarre) contra una víctima.
- El soldado que aborda un vehículo es un muñeco: se maneja el motor y la torreta, no la cámara de juego.
- El mando no se probó con un dispositivo (solo el código).
- Los tiempos de cuadro del recorrido son del Editor con dibujo por software; no sirven como medida de rendimiento de una máquina real.

## Medido
(se completa al cerrar)
