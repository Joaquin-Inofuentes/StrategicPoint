# Auditoría 5 de 10 (ronda 1): rendimiento y audio

Revisado el 2026-12-26 sobre `43e90628` y su árbol de trabajo. No se lanzó Unity, no se cambió código y no se hizo commit.
Rutas cortas: `S/` = `Assets/_Project/Scripts/`.

## Qué se usó y qué valor tiene

| Fuente | Qué prueba |
|---|---|
| Escenas actuales y `level*` de la build de las 18:01, leídos con UnityPy | Luces, sombras y renderers reales. La build es anterior al relieve (21:09) |
| Audio de `n3`, `n4`, `dominio` (mp4) y el audio crudo de `n1` (`.f32`) en `/opt/spbuild2/out`, con ffmpeg y numpy | Niveles, recorte y lazos. `n5` no tiene audio. Bruma no tiene grabación |
| Logs de esas grabaciones | Avisos de URP, errores, repeticiones |
| `perfil_antes_gfx.txt` y `perfil_despues4.txt` (los de `Docs/MDA.md`) | CPU de SC_Gameplay, **sin** dibujar la cámara principal |

**No hay ninguna medida de GPU ni de cuadro completo.** El coste de luces, terreno, sombras y árboles sale de contar objetos:
sirve para ordenar el trabajo, no para prometer milisegundos.

## Resumen por prioridad

| # | Prioridad | Problema | Esfuerzo |
|---|---|---|---|
| R1 | Alta | Cada farol trae una segunda luz con sombra: 46 a 64 puntuales con sombra por nivel | 2 líneas y regenerar |
| R2 | Alta | `SombrasDeLuces` se destruye al salir del menú: en la build nadie limita sombras ni aplica Iluminación y Brillo | Chico |
| A1 | Alta | La mezcla recorta (N1: 13.982 cuadros de muestra al tope) y no hay limitador | Medio |
| A2 | Alta | Un lanzallamas ocupa unas 8 de las 24 voces | Chico |
| X1 | Alta | Excepción al entregar y dañar vehículos en Dominio (18 en 166 s) | 1 línea |
| A3 | Media | Avisos repetidos: "BLOQUE" de otro nivel (19 veces en N4) y "¡A CUBIERTO!" (37 en N3) | Chico |
| A4 | Media | El ambiente es un lazo de 6 s que se nota | Medio |
| A5 | Media | La música de juego casi no se oye y ocupa unos 57 MB de RAM | Chico |
| R3 | Media | Cámara a 1000 m con niebla cerrada a 235 m | 1 línea |
| R4 | Media | Bruma: 100.596 triángulos de paisaje sin LOD y con sombra | Medio |
| R5 | Media | Carga: 1,7 a 2,5 s de precalentado en un cuadro, y aun así quedan sonidos sin preparar | Medio |
| R6 | Media | Calidad BAJA no baja efectos, sombras ni oclusión ambiental | Chico |
| P1 | Media | 4,4 GB de LFS; un solo `.rar` pesa 2,1 GB | Decisión del usuario |
| R7, A6 a A9, P2 | Baja | Ver abajo | Chico |

## Rendimiento

### R1. Faroles con dos luces, una de ellas con sombra (ALTA, comprobado)
`VestidorDeNivel.Pieza` (`S/Editor/Niveles/VestidorDeNivel.cs:292-293`) quita colliders y MonoBehaviours de cada pieza, pero no el
`Light`. `P_Env_Farol` trae una luz puntual (alcance 11, intensidad 2,2, sombra dura). `Luces()` agrega después otra (alcance 14, sin sombra).

| Escena | Puntuales sin sombra (`Luces`) | Puntuales **con sombra** (del farol) | Mapas de sombra pedidos (6 por luz) |
|---|---|---|---|
| Dominio | 64 | 64 | hasta 384 |
| Nivel 3 | 55 | 50 | hasta 300 |
| Nivel 4 | 49 | 49 | hasta 294 |
| Nivel 5 | 60 | 46 | hasta 276 |
| Bruma | 0 | 0 | 0 |

- En el atlas entraron 32. Los logs de N3, N4, N5 y Dominio avisan `URP removed 58 shadow maps`: 90 pedidos, 15 luces a la vista.
- Efectos esperables: geometría dibujada muchas veces de más, sombras que aparecen y desaparecen al girar, y zonas dobles de luz por farol.
- Es el mejor sospechoso del coste de GPU en estos cuatro niveles. En SC_Gameplay no pasa (sus tres faroles están sin sombra).

**Arreglo:** en `Pieza`, antes de borrar los MonoBehaviour:
`foreach (var l in inst.GetComponentsInChildren<Light>(true)) l.enabled = false;` y `l.shadows = LightShadows.None;`
(desactivar evita el problema de dependencia con `UniversalAdditionalLightData`). Regenerar los cuatro niveles.
Al quedar una sola luz por farol baja la claridad: subir la de `Luces()` de 1,9 a unos 2,4 y comparar fotos.
**Control:** que `Validar` falle si una escena de nivel tiene más de 2 puntuales con sombra. Hoy solo cuenta un mínimo de luces.

### R2. `SombrasDeLuces` no sobrevive al cambio de escena (ALTA, por código)
- `S/Presentation/SombrasDeLuces.cs:29-35` crea el objeto una sola vez, en `AfterSceneLoad`, sin `DontDestroyOnLoad`. Su `sceneLoaded` es de la propia instancia.
- En la build nace en `SC_MainMenu` y se destruye con el `LoadScene` normal de `SceneLoader`. En el Editor, abriendo el nivel directo, funciona: por eso los checks pasan.
- Consecuencias en la build: no rige el tope de 2 puntuales con sombra, no se atenúan las luces (x0,65) y **los ajustes ILUMINACIÓN y BRILLO no hacen nada dentro de un nivel**.
- Coherente con el log de N5: a los 26,8 s, al sumarse la bengala, URP avisa que las sombras quedaron en su resolución mínima. Con 2 puntuales no debería pasar.

**Arreglo:** `DontDestroyOnLoad(go)` en `Crear`. En `AlCargar`, si la carga es `Single`, limpiar `puntuales`, `atenuadas`, `sol` y `sinSondas`, y poner `proximo = proximaBusqueda = 0` (si no, puede tardar 4 s en ver las luces nuevas).
**Cuidado:** la escena se verá distinta en la build (luces al 65 %). Hacer R1 y R2 juntos y recalibrar la luz una vez. Avisar al responsable de luz.
**Control:** prueba que cargue menú, carga y nivel, y compruebe `SolesGestionados > 0`.

### R3. Se dibuja más allá de lo que se ve (MEDIA)
- Niveles 3, 4, 5 y Dominio: niebla lineal de 45 a 235 m, cámara principal a **1000 m**. Todo lo que está entre 235 y 1000 m se dibuja del color de la niebla.
- `SuavizadoDeNivel.cs` solo sube el valor (`Max(far, 400)`), nunca lo baja.
- **Arreglo:** `farClipPlane = 260` en esas escenas, con foto desde la vista táctica alta. `CB29_FrenteLejano` usa `farClipPlane * 0,85` como radio: revisar que el horizonte siga bien. Si el cielo se corta, usar `layerCullDistances` en vez de bajar el plano lejano.

### R4. Terreno, rocas y árboles (MEDIA)
Lo que está bien: terreno de 513 x 513 con `drawInstanced`, error de píxel 8, sin sombra propia y 4 capas (una pasada). Los árboles son mallas combinadas por cuadro, no árboles de Terrain.

| Escena | Triángulos de vegetación o paisaje | Mallas | Rocas |
|---|---|---|---|
| Dominio | 35.659 | 16 | 139 mallas, 8.340 triángulos |
| Nivel 3 | 33.896 | 8 | 172, 9.864 |
| Nivel 4 | 28.680 | 16 | 158, 8.760 |
| Nivel 5 | 36.514 (y 14.320 de taludes) | 16 | 174, 9.660 |
| Bruma | **100.596** | 37 | incluidas |

1. **Bruma no tiene LOD ni objetos estáticos** y su paisaje proyecta sombra. Su niebla llega a 900 m, así que R3 no la ayuda. Arreglo: separar copas (con sombra) de detalle chico (sin sombra), y `LODGroup` por cuadro que oculte el detalle a 120 m.
2. **Mallas siempre legibles:** las 738 mallas generadas tienen `m_IsReadable` en 1, o sea copia en RAM además de la GPU. Arreglo: `m.UploadMeshData(true)` al guardar las que no usan collider ni combinado estático en ejecución. No tocar las que use `NavMeshSurface` o un `MeshCollider`.
3. **Sin oclusión:** ninguna escena tiene datos de occlusion culling. En niveles con muros conviene hornearla solo si, tras R1, la GPU sigue siendo el límite.
4. **Rocas:** 139 a 174 mallas únicas en combinado estático. Está bien para el SRP Batcher; si las sombras pesan, apagarlas en las del borde del mapa.

### R5. Carga (MEDIA)
- `PrecalentadoDeCombate` tarda 1.695 a 2.523 ms **en un solo cuadro** (4 núcleos, máquina compartida). La lista de adornos son 2 a 6 ms: el resto es audio, sprites y pools; no está medido cada uno.
- Aun así quedan huecos. `GenericSfx.Precargar` llama a `Get(k)`, que elige **una** variante al azar: las demás explosiones, cañonazos y disparos se hornean (tanh muestra por muestra) la primera vez que suenan, en pleno combate.
- `AudioDirector.RecorteDe` también se calcula en la primera reproducción: copia el clip entero a un `float[]`.

**Arreglo:** en `Precargar`, recorrer todas las variantes, hornearlas y llamar a `RecorteDe` para cada una. Repartirlo en cuadros durante la pantalla de carga (tope de 8 ms por cuadro). Mejor aún: guardar horneados `_dist` y `+Sub` como WAV desde el Editor.

### R6. La calidad BAJA deja lo caro encendido (MEDIA)
- `AjustesDeJuego.AplicarCalidad` cambia escala de render, MSAA, texturas y LOD. No toca `PresupuestoDeEfectos.Calidad`: su único asignador es `Reiniciar`, que la pone en Alta. Los factores 0,4 y 0,7 no se usan nunca.
- Tampoco toca distancia de sombras (75 m, 4 cascadas), atlas de 4096, ni el SSAO, que corre a resolución completa (`Downsample: 0`).
- **Arreglo:** BAJA = efectos Baja, 2 cascadas, 35 m, sin sombra puntual, SSAO apagado. MEDIA = efectos Media, 55 m. Para todas, probar SSAO a media resolución.

### R7. Trabajo por cuadro en C# (BAJA)
El estado es bueno: la mediana medida es 6,4 ms y los 36 efectos cuestan 0,2 ms. No hay `Camera.main` ni barridos de escena cada cuadro. Los 36 efectos usan pools, topes y consultas `NonAlloc`. Quedan **4.166 B de basura por cuadro** (la medición "antes" daba 2.781 B). Candidatos vistos en el código, sin medir uno por uno:

| Dónde | Qué hace | Arreglo |
|---|---|---|
| `S/Presentation/ObjectiveArrowIndicator.cs:53` | `RaycastAll` y `Array.Sort` con lambda en cada llamada | `RaycastNonAlloc` y mínimo a mano; 10 veces por segundo |
| `S/Player/PlayerInputDriver.Interaccion.cs:45` | `OverlapSphere` nuevo por consulta | Buffer fijo de 32 y `NonAlloc` |
| `S/UI/SelectedSoldierUI.cs:128-154` | Arma textos por fila en cada `LateUpdate` | Rehacer solo si cambia vida, arma, estado o metro entero |
| `S/UI/FlechaDeObjetivo.cs:98`, `OffscreenAllyMarkerView.cs:160`, `IndicadorDeCaidos.cs:191` | Texto de distancia por cuadro | Guardar el metro mostrado |
| `S/Presentation/SonidosDeOperacion.cs:128-137` | Hasta 3 `GetComponent` por vehículo y cuadro | Guardarlos en `Barrer` |
| `S/Presentation/SombrasDeLuces.cs:95` | LINQ y `ToList` cada 4 s | Lista reutilizable |
| `S/Efectos/CB34_Bandera.cs:148-172` | Reescribe la tela de cada bandera a menos de 300 m | Bajar a 80 m o moverla en el shader |
| `S/Dominio/DominioHud.cs:366-388` | Hasta 19 proyecciones por bandera y cuadro para el borde del minimapa | Calcular el borde directo; 20 Hz, como el minimapa |

El NavMesh se rehace 4 a 6 veces por nivel. Es asíncrono, pero 1 de cada 12 rehorneos junta todas las fuentes (50 a 90 ms según el propio comentario de `NavMeshViva.cs`). Medir en Dominio antes de tocar.

## Audio

### Medidas

| Grabación | Sonoridad | Rango | Pico real | Cuadros de muestra al tope |
|---|---|---|---|---|
| Nivel 1 (crudo) | **-15,7 LUFS** | 14,4 LU | +0,3 dB | **13.982**, en 36 segundos distintos; racha de hasta 7,3 ms |
| Nivel 3 | -17,6 LUFS | 10,5 LU | +0,1 dB | 3 (AAC suaviza el recorte) |
| Nivel 4 | -19,0 LUFS | 13,8 LU | +0,7 dB | 7 (ídem) |
| Dominio | -20,9 LUFS | 10,3 LU | -4,6 dB | 0 |

Entre N1 y Dominio hay 5 dB. El reparto por bandas no es alarmante: en N3 y N4 pesa mucho lo que está bajo 60 Hz.

### A1. Recorte en combate (ALTA, medido)
- Peor tramo de N1: 1:51 a 1:52 (5.100 cuadros al tope en 2 s); también 1:31, 1:33 y 0:45.
- `RecorteDe` nivela **cada clip** a -15 dB RMS, pero nadie cuida la **suma** de 24 voces, y no hay limitador.
- `Explosion+Sub` y `CannonBody+Sub` salen con pico 0,95, y las explosiones se piden a volumen 1: dos juntas ya recortan.

**Arreglo:**
1. Limitador en el objeto del `AudioListener` con `OnAudioFilterRead`: ataque inmediato con 2 a 5 ms de anticipación, 80 ms de recuperación, techo -1 dB. Sin asignar memoria.
2. Margen fijo de -3 dB en el canal Sfx de `GainFor`.
3. Tope por tipo en `AudioDirector`: 3 explosiones, 2 cañones, 6 disparos y 4 impactos a la vez. Más allá, reemplazar el menos audible **de ese tipo**.

**Meta:** 0 muestras al tope en N1, y todos los niveles entre -20 y -17 LUFS.

### A2. Lazos mal usados en los enemigos nuevos (ALTA, por código)
`LanzallamasChorro` dura 2 s y es un lazo, pero se relanza entero:
- `S/Enemigos/EnemigoFogonero.cs:248` cada 0,5 s (unas 4 voces).
- `S/Efectos/CB23_Lanzallamas.cs:94` cada 0,45 s, en el mismo chorro (unas 4,4 voces).

Un fogonero se queda con **unas 8 de 24 voces** a prioridad 1 y 0,8. Además `PlayAt` varía el tono en cada copia, así que las copias baten entre sí. `DronZumbido` tiene lo mismo en menor medida: 2 s cada 0,9 s, unas 2 voces por dron. `MulaMotor` se solapa 0,2 s.

**Arreglo:** quitar el sonido de `EnemigoFogonero.Quemar` y dejar el de CB23. Usar un `AudioSource` propio en lazo por enemigo, con fundido de 0,1 s y tope de 3 a la vez. Mínimo provisorio: relanzar cada `clip.length` con tono fijo 1, como hace `SonidoDeCampo.Lazo`.

### A3. Avisos que se repiten (MEDIA, medido en logs)
- **Anuncios de otro nivel:** en N4 sonaron 19 carteles de "BLOQUE 1 · BASE" y "BLOQUE 2 · CAMPO DE TIRO", que son zonas de SC_Gameplay, a veces dos por segundo. En N1 también oscila en los límites. Arreglo en `S/Presentation/AnuncioDeZonas.cs`: activarlo solo en SC_Gameplay, 4 m de margen para cambiar y no repetir una zona en 20 s.
- **"¡A CUBIERTO!":** 37 veces en 127 s en N3, 18 en 69 s en N4 (`S/Ai/AiBrain.Tactica.cs:489`), con `EnemySpotted`, el mismo sonido de "enemigo a la vista". Arreglo: un reloj compartido de 6 s para toda la escuadra y sonido propio.

### A4. El ambiente es un lazo de 6 s (MEDIA, medido)
En los tramos calmos la señal se repite exactamente cada 6,000 s: correlación 0,68 en N4, 0,55 en N3 y 0,50 en Dominio. El motivo es que las camas incluyen sucesos reconocibles (truenos a 1,1, 1,45 y 4,2 s en `ValleConViento`; golpes cada 0,75 s en `Industria`).
**Arreglo:** dejar en la cama solo ruido parejo, llevarla a 20 a 30 s y soltar truenos, golpes y soplidos como sonidos sueltos cada 8 a 25 s al azar. En N5 y Dominio, no duplicar con los truenos de CB-29 y CB-30.

### A5. Música (MEDIA)
- `SA_Calma` mide -30,7 LUFS y suena a 0,35 (-9 dB): queda cerca de **-40 LUFS** contra un combate de -16 a -21. `Calm`, la del menú, mide -20,5: 10 dB más. Al entrar a un nivel la música parece apagarse.
- La de acción está desactivada (`MusicaDeAccionActiva = false`, pedido #144), pero `Lucha` se carga y corre igual a volumen 0.
- Las pistas se descomprimen enteras al cargar (`loadType: 0`): 27,8 MB más 28,9 MB en RAM. `Calm` suma 34,6 MB mientras siga en `RecursosCache`.

**Arreglo:** importar las pistas de `Resources/Audio/Music` como Streaming, Vorbis 0,6 y carga en segundo plano. No crear `Lucha` si está desactivada. Normalizar `SA_Calma` a -20 LUFS y ajustar `VolumenBase` de oído.

### A6. Silencio total al cargar (BAJA, medido)
De 5 a 7 s de silencio digital entre el menú y el nivel en las cuatro grabaciones con audio. Contradice "sin tiempos muertos" del MDA. **Arreglo:** llevar la música del menú a la carga con `DontDestroyOnLoad` y fundirla en 1,5 s cuando arranca el nivel.

### A7. La sordera baja todo (BAJA)
`AudioDucking` baja `AudioListener.volume`: con la explosión también caen interfaz, voces de orden y música, justo cuando el jugador necesita oír un aviso. Cada disparo de cañón propio lo activa (`TurretWeapon.cs:489`). **Arreglo:** pasarlo a un factor dentro de `GainFor` para Sfx, Ambient y Music, y aplicarlo a las voces que ya suenan.

### A8. Voces y pausa (BAJA)
- Con `AudioListener.pause` las voces 3D se detienen, pero `ExpiresAt` usa `unscaledTime` y vence igual: al volver de la pausa un sonido nuevo puede cortar uno a medias. **Arreglo:** acumular el tiempo pausado y restarlo en `Now`.
- `m_RealVoiceCount` es 32. El director usa hasta 30; se suman 2 de música, 2 de ambiente, 2 por vehículo y helicópteros, y esos lazos casi siempre llevan la prioridad 128 por defecto. **Arreglo:** subir a 48 y dar prioridad explícita (música 0, vehículo propio 40, otros vehículos 160).

### A9. Sonidos faltantes o ambiguos (BAJA)
- Los 40 tipos nuevos que se revisaron (lotes A a D y vehículos) tienen generador y al menos un uso. No se encontró ninguno mudo. Son sintéticos; falta escucharlos.
- `BanderaPerdida` se usa para tres cosas: bandera neutralizada, bandera tomada por el enemigo y **derrota**. Falta un sonido de derrota.
- No hay sonido mientras una captura avanza ni cuando queda disputada, que es la acción central de Dominio. Propuesta: tic suave que sube con el progreso, solo dentro del radio, y uno distinto al disputarse.
- Todos los sonidos nuevos van a buses por código: el volumen por canal funciona.

## Peso del repositorio

### P1. LFS: 4,4 GB en la versión actual, 4.406 archivos (MEDIA, decisión del usuario)

| Qué | Peso |
|---|---|
| `My project.rar` (raíz) | **2.100 MB** |
| `Assets/Validacion~` (capturas) | 546 MB |
| `Docs/RONDA_13` (incluye un `.rar` de 89 MB) | 279 MB |
| `Assets/ARTS` (incluye `SP_Arte.rar`, 94 MB) | 238 MB |
| `Registros/Validacion` | 147 MB |
| `Assets/_Project`, todo lo que usa el juego por LFS | 124 MB |

El juego usa menos del 5 % de lo que se baja. **Propuesta, solo con permiso del usuario:** confirmar que hay copia de `My project.rar` y sacarlo de la rama. Eso ya evita bajarlo en cada clon nuevo, pero **no libera** el espacio de LFS en GitHub: para eso hay que reescribir la historia, y es destructivo. El README dice que los fuentes de arte están a propósito: no tocarlos.
Mientras tanto, para clonar liviano: `git lfs pull --include="Assets/_Project,Assets/ARTS" --exclude="*.rar"`.

### P2. Archivos generados (BAJA)
- Relieve y Bruma ya van por LFS: 15 objetos, 71 MB. Van a crecer unos 45 a 70 MB por cada regeneración completa confirmada. Regla: confirmar mallas una vez por ronda, no por prueba.
- `T_Base_*`, `T_Camino_*`, `T_Manchas_*` y `T_Roca_*` (16 de 525 KB) y las `T_*` de Bruma quedaron **fuera** de LFS. Agregar `Assets/_Project/Art/Relieve/T_*.asset lfs` y el equivalente de Bruma.
- En git normal hay cinco `.spp` de 13 a 40 MB: agregar `*.spp lfs` para los próximos.
- Las escenas de los niveles nuevos se guardaron en binario pese a `ForceText`: dos personas no pueden mezclar cambios. Coordinar quién regenera.

## X1. Encontrado de paso: excepción en los vehículos de Dominio (ALTA)
18 `NullReferenceException` en 166 s en `Vehicle.RefreshOccupancyColor`: 12 vienen de `TiendaDeUnidades.EntregarVehiculo` (al subir la tripulación) y 6 de `Vehicle.TakeDamage`.
- `CacheColorIfNeeded` saltea los renderers sin material, pero `RefreshOccupancyColor` usa `sharedMaterial.color` sin mirar si es nulo. Lo más probable es que el material se haya perdido **después** de guardarlo.
- La excepción corta el método: el vehículo comprado puede quedar con la tripulación o las órdenes a medias, y el daño sin procesar del todo.

**Arreglo:** `var m = chassisRenderers[i].sharedMaterial; if (m == null) continue;` en ese bucle y en los de las líneas 303 y 318. Después, buscar quién destruye el material (cada `new Material` del vehículo se comparte con otros sistemas).

## Orden sugerido
1. X1, A2 y A3: arreglos chicos que se notan enseguida.
2. R1 y R2 juntos, regenerar los cuatro niveles y recalibrar la luz una vez.
3. **Medir** en una PC con placa de video: Dominio y Bruma, 1080p, vista en primera persona y táctica, con ms de CPU y GPU. Sin ese dato no conviene seguir con R4.
4. A1 con grabación nueva de N1; después A4, A5 y A6.
5. R3, R5, R6 y R7.
6. P1, solo si el usuario lo aprueba.
