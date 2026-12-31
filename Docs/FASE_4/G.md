**Resumen:** soldado con cuerpo, animales a escala y tanques sin piezas sueltas.

| Punto | Hecho | Cómo se comprobó | Falta |
|---|---|---|---|
| 4.º soldado solo con armas | La causa era `SalNegraDirector.AlTerminarCine`: ocultaba el cuerpo del poseído «para primera persona» y después el mando pasaba a Inés. | `PartidaDeSalNegra -salnegra 1 -teclado`, paso 2: antes «sin cuerpo: Tano», después OK. `F4-G-CUERPO`. | Las arenas de olas no tienen cinemática ni esa línea; no se jugaron aparte. |
| Animales a escala | 68 fichas de cuadrúpedos ajustadas contra tallas reales (el tronco medía 1,5 veces el `lomo` de la ficha). Vaca del ordeñe rehecha (tenía 25 cm de radio). | Láminas y `VIDA-ANI-*` en verde. Las tallas reales son de conocimiento general, sin fuente citada. | Aves, peces, reptiles y bichos se miraron en lámina, sin ajustar. |
| Animales reciben daño | La fauna recibe balas, cuchillo y explosiones de los soldados desde `AnimalVida`, sin tocar `Combat/` ni encender su cápsula. | `F4-G-DANO` (cruce en las 354 especies; tiro, granada y muerte en la vaca). | Una bala puede herir a dos animales en fila. En cooperativo, el anfitrión asigna `Projectile.AlExplotar` con `=` y puede pisar la suscripción. Las bestias del bestiario (apagadas de fábrica) siguen sin recibir explosiones. |
| Tanques | Sin piezas sueltas: ametralladora del blindado, rejillas, radar, frente del casco, luces traseras de las tanquetas y ametralladora de la torreta abierta. | `F4-G-TANQUES`: 2 del juego y 36 de Mil, sin piezas sueltas ni sólidos invertidos. | Las orugas y ruedas del tanque del juego (FBX) siguen igual. |
| Láminas | `capturas/G-*.jpg` | Miradas una vez generadas. | — |

## Portón `--rapido`

- Compila. Coherencia: 12 rojas conocidas y **1 nueva, `VIDA-CIV-EMPEORA`**: no es una regresión medida; pide volver a medir el rendimiento de civiles porque cambió `Familia_Campo.cs` (la vaca). Hay que correr esa medición o revertir ese archivo.
- Suite: 2 fallas (`Resources.Load` en `UI/Inicio/Estilo.cs` y `Transform.Find` 147 de 143). Mi diff no agrega ninguna de las dos cosas.

## Archivos fuera de mi área

- `Zombis/Escuadra/SalNegraDirector.cs` y `Zombis/Editor/PartidaDeSalNegra.cs` (la prueba).
- `Scripts/Editor/WorldArtPipeline.cs` y `Prefabs/P_Vehicle_Blindado.prefab` (pie de la ametralladora, 24 triángulos).
- Nuevos: `Tools/Arte/armar_lamina.py`.
