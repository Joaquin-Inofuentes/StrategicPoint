# Auditoría 5 (ronda 2): rendimiento y audio

Revisado el 2026-12-27 sobre `d38e7192`. Solo lectura: sin Unity, sin cambios de código y sin commit. `S/` = `Assets/_Project/Scripts/`.

## Qué se usó

- **N5 y N1:** los mp4 (audio AAC a 96 kb/s). **N2:** no existe `n2.mp4`; se midió el audio crudo `n2.video.mp4.f32` (500 s), que quedó sin unir al video.
- Los tres salen de la build de las 00:43 del 27/12, con las correcciones de `7d093626` y `38bd2098`, pero **sin** los commits posteriores (por ejemplo `ccd46af4`, que toca los errores de `_Color` vistos en N2).
- Los logs de N3, N4, Dominio y Bruma son de una build anterior: sus avisos de sombras y de "BLOQUE" **no** sirven para juzgar las correcciones.
- Escenas actuales leídas con UnityPy.
- **Sin medida de GPU ni de cuadro completo:** sigue pendiente en una PC con placa de video.

## Medidas de audio

| | N5 (mp4) | N1 (mp4) | N2 (crudo) | N1 en ronda 1 (crudo) |
|---|---|---|---|---|
| Sonoridad integrada | -20,3 LUFS | -17,2 LUFS | -17,6 LUFS | -15,7 LUFS |
| Rango (LRA) | 11,2 LU | 10,8 LU | 5,8 LU | 14,4 LU |
| Volumen medio | -23,2 dB | -20,0 dB | -20,7 dB | sin dato |
| Pico de muestra | -0,5 dB | 0,0 dB | **-1,0 dB** | al tope |
| Pico real | -0,4 dB | +0,1 dB | -0,5 dB | +0,3 dB |
| Cuadros al tope (>= 0,999) | 0 | 2 | **0** | 13.982 |
| Silencio digital, solo en la carga | 2,5 s | 1,3 s | 0,9 s | 5 a 7 s |

- El crudo de N2 nunca pasa de 0,891, el techo del limitador. Los picos mayores de N1 y N5 son compatibles con la compresión AAC; sus crudos ya no están para confirmarlo.
- No hay silencios de más de 0,5 s (umbral -50 dB) fuera de la carga.
- N2 tiene un salto: unos -24 dB RMS hasta 5:20 y unos -16 a -19 dB entre 5:30 y 7:40.
- El lazo de 6 s desapareció (correlación 0,00 a 0,05). Ahora se repite cada 24 s: 0,53 al final de N5 y 0,52 en N2 (3:00 a 5:00). Es medible; si molesta hay que decidirlo de oído.

## Estado de las correcciones de la ronda 1

| # | Estado | Prueba |
|---|---|---|
| R1 faroles | **Bien** | N3 55, N4 49, N5 60, Dominio 64 puntuales encendidas; 0 con sombra. N5 ya no avisa `URP removed` |
| R2 SombrasDeLuces | **Bien por código** | `DontDestroyOnLoad` y limpieza al cargar. Falta la prueba menú, carga y nivel |
| R3 plano lejano | **Bien** | 300 m en N3 a N5 y Dominio; Bruma 900 m |
| R5 carga | **Sin resolver** | 2.245 ms (N1, N5) y 2.390 ms (N2) en un cuadro; `Precargar` sigue tomando una variante por tipo |
| R6 calidad BAJA | **Bien por código** | Efectos, sombras, cascadas y SSAO. SSAO sigue a resolución completa en MEDIA y ALTA |
| X1 vehículos | **Bien por código** | Controles de material nulo. Falta una grabación nueva de Dominio |
| A1 limitador y topes | **Bien** | Medido en N2; ver P2 sobre los topes |
| A2 lazos | **Bien por código** | Una fuente por enemigo, tope de 3 |
| A3 avisos | **Casi** | Sin "BLOQUE" ajeno en N5; "¡A CUBIERTO!" baja a 17 en 222 s (N5) y 18 en 154 s (N1). Ver P4 |
| A4 ambiente | **Mejoró** | Lazo de 24 s y sucesos sueltos |
| A5 música | **Bien por código** | Streaming, Vorbis 0,6, `Lucha` no se crea. Falta escucharla |
| A6 silencio al cargar | **Mejoró** | 0,9 a 2,5 s |
| A7 sordera | **Sin resolver** | `AudioDucking` sigue bajando `AudioListener.volume`: también interfaz y voces |
| A8 voces y pausa | **A medias** | 48 voces reales; el vencimiento sigue corriendo en pausa |

## Problemas pendientes o nuevos, por prioridad

### P1. Aviso de URP en cada cuadro en N2 (ALTA, medido)
2.209 avisos "output Render Texture must have a depth buffer", desde 5:22 hasta el final (8:20), casi uno por cuadro. Cada uno escribe en el log.
- **Causa muy probable:** `Assets/E_VFX/Cursada/Scripts/View/CursadaWindshieldRig.cs:36` crea la textura con profundidad 0 y la usa como destino de cámara (línea 132). Es la única cámara de juego encontrada con una textura así.
- **Arreglo:** profundidad 16 en ese `RenderTexture`. Revisar también si esa cámara necesita dibujar todos los cuadros.

### P2. Las voces vencen con el reloj real (MEDIA, por código)
`AudioDirector.Now` es `Time.unscaledTime` (`S/Presentation/AudioDirector.cs:563`).
- **En la grabadora** el juego corre varias veces más lento que el reloj (N2: 500 s en cerca de una hora). Las voces se dan por libres mucho antes de terminar: los topes por tipo casi no actúan y se cortan sonidos. La mezcla grabada **no es exactamente la del juego**.
- **En la pausa** pasa lo mismo que se señaló en A8.
- **Arreglo:** reloj propio que no avance con `AudioListener.pause` y que use `Time.time` si `Time.captureFramerate > 0`. Después, regrabar y repetir estas medidas.

### P3. `Physics.ClosestPoint` sobre colliders no válidos en N2 (MEDIA, medido)
1.064 avisos en 965 cuadros, casi todos entre 1:20 y 3:00 y al final. Para una malla no convexa el cálculo de distancia no es válido, así que también puede fallar la lógica.
- El log no trae la pila, no se identificó la llamada. Candidatas sin control: `S/Player/Demolicion.cs:83, 231, 390, 471` (por cuadro), `S/Vehicles/Vehicle.cs:552`, `S/Combat/WeaponHolder.cs:737`, `S/Combat/Projectile.cs:944, 949, 972`.
- **Arreglo:** una función común que use `bounds.ClosestPoint` si la malla no es convexa, como ya hace `Projectile.cs:854`.

### P4. "¡A CUBIERTO!" puede salir doble (BAJA, comprobado en N5 a los 11,92 s)
`S/Ai/AiBrain.Tactica.cs:490`: `proximoGrito - Time.time > 6` puede dar verdadero en el mismo cuadro por redondeo. Simulado a 12 cuadros por segundo: 136 de 6.000 instantes.
**Arreglo:** comparar con `SegundosEntreGritos + 0.1f`.

### P5. Precalentado de 2,2 a 2,4 s en un cuadro (MEDIA)
Sin cambios desde R5. Repartir en cuadros durante la carga e incluir todas las variantes.

### P6. Menores (BAJA)
- `LazoDeSonido`: el tope de 3 es por orden de llegada, no por cercanía; un dron lejano puede dejar mudo a uno cercano. Tampoco aplica la oclusión del resto de los sonidos.
- N1 y N5 avisan una vez `33 visible lights exceeds 32`; N1 y N2 reducen sombras (18 mapas) en un momento puntual. No es continuo.
- N5: 15 veces "MURO DEMASIADO GRANDE" y 10 "ACERCATE AL MURO"; puede ser el piloto automático insistiendo con [E].
- `COH-REND-LIM` prueba solo el limitador. Faltan pruebas para topes por tipo, `LazoDeSonido` y `SolesGestionados > 0` tras cargar un nivel.

### Descartado
N2 repite 826 veces "DEBES SER ASALTO PARA COLOCAR LA CARGA" (cada 0,25 s de juego). El límite real es 1,5 s de reloj sin escala, así que es otro efecto de la grabadora lenta. El piloto quedó trabado ahí de 0:40 a 5:20 y saltó el paso: esa parte de N2 no representa una partida.

## Orden sugerido
1. P1, P3 y P4: cambios chicos.
2. P2, y regrabar N2, Dominio, N3 y N4 con la build actual.
3. P5 y A7.
4. Medir CPU y GPU en una PC con placa de video.
