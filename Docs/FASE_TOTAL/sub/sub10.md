# sub10 · Pulido de los niveles viejos (A01 puntos 8, 9 y 12)

Rama `claude/sub10-pulido-niveles`.

## Qué cambió
| Nivel | Cambio |
|---|---|
| Tutorial | El enemigo del cuchillo se le viene encima a los 2 s; el panel se vuelve translúcido con el enemigo a menos de 7 m. |
| N1 | El civil queda custodiado por un oficial, su guardia y un relevo que llega al caer el oficial. El rombo señala al que quede. |
| N2 | Mecha del portón norte 20 → 10 s; sin el cartel repetido con la mecha encendida. |
| N3 | Fases nuevas `puesto` (flanco oeste, cable del detonador) y `morteros` (batería en los flancos de la otra orilla). En la columna, cada baja descuenta 2 s. |
| N4 | Fases nuevas `planos` (sala de bombas) y `generador` (apaga los reflectores). |
| N5 | Transmisión 150 → **90 s**, dos cortes del generador que hay que arrancar, oleadas sin esperas vacías. |
| Menores | Victoria de N3–N5 con la escena detrás, placa bajo la tabla translúcida, medalla de logro en la esquina, cartel de cohetes cada 30 s (el segundo a los 10 s), "¿Primera vez?". |

## Medición (piloto `Niveles/Editor/PilotoDeNiveles.cs`, sin gráficos)
"Antes" = principal en `4a18fe5c`. Escuadra invulnerable, puntería perfecta y sin leer carteles: sirve para comparar,
**no** es la duración de una partida humana. "Muerto" = segundo quieto, sin disparar, sin enemigos a la vista a 30 m y sin usar [E].

| Nivel | Duración antes → después | Segundos muertos | Peor racha |
|---|---|---|---|
| N1 | 270 y 184 s → 187 s | 52 y 6 → 9 | 15 y 3 → 5 |
| N3 | 103 y 103 s → 110 s | 20 y 32 → 32 | 8 y 12 → 11 |
| N4 | 54 y 54 s → 78 s | 3 y 2 → 3 | 2 → 2 |
| N5 | 199 s → 155 s | 130 → 64 | 32 → 12 |

Una primera corrida "antes" de N5 (189 s) no vale: el piloto forzó la fase Resistir a los 150 s.

**Resultado flojo:** con este piloto N1 no se alarga de forma medible (la diferencia entre corridas "antes" es mayor que el
efecto) y N3 solo suma 7 s, aunque los dos tienen más enemigos y más objetivos. Con una persona deberían pesar más, pero no
está medido.

## Pruebas
- `ChecksCoherencia -coh COH-NIV`: 17/17. `-coh COH-HIS`: 5/5.
- Coherencia completa (antes del último cambio de N1): 262 OK, 2 FALLA ajenas (`COH-AMB-06`, `COH-BES-12`).
- Suite (antes del último cambio de N1): 4 checks fallan, por `Resources.Load`/búsquedas en `Historia` y `Ambiente`; mis
  cambios no agregan ninguna búsqueda ni `Resources.Load`.
- `verificar_estatico.py`: 4 problemas ajenos (2 `.meta` huérfanos, `KitDeAmbiente.cs`, `EscenaDeHistoria.cs`).
- `SondaDelCuchillo`: enemigo derribado a los 2,9 s sin mover al jugador.
- Se actualizaron las listas/índices de fases esperadas en `ChecksCoherencia.Nivel3`, `.NivelN4` y `.AuditoriaR2`
  (`COH-NIV-PC-02`): son las fases nuevas, no se aflojó ninguna exigencia.

## Sin verificar
- Nada se miró en pantalla: pantalla de victoria, placa, medalla, panel translúcido y generador de N4 (cubo amarillo provisorio).
- La mecha del portón de N2 no se midió en partida.

## Archivos fuera de mis carpetas (para fusionar)
| Archivo | Qué |
|---|---|
| `Core/Loc.cs`, `Editor/MenuSceneBuilder.cs`, `Scenes/SC_MainMenu.unity` | 1 línea: "¿Primera vez?" |
| `Presentation/GameOutcomeController.cs` | `Awake`: baja la bandera de la medalla |
| `Presentation/PantallaDeResultado.cs` | placa bajo la tabla y bandera de la medalla |
| `E_VFX/Final/View/Game/Lg09_MedallaLogro/Lg09_MedallaLogroView.cs` | posición en la esquina con pantalla de resultado |
| `Tutorial/TutorialManager.cs`, `Tutorial/TutorialUI.cs` | paso del cuchillo y panel translúcido |
| `Historia/GuionDeCampana.cs` | índices de fase de 3 avisos de radio (N3 y N4) |
| `Editor/ChecksCoherencia.{Nivel3,NivelN4,AuditoriaR2}.cs` | fases esperadas |

## Segunda tanda (pedida por el coordinador, sobre `coord-total`)

### Alarma y sigilo del Nivel 4
- Causa reproducida con `SondaA01` sin tocar nada: alarma a los 3,43 y 3,50 s (`Enemigo_Centinela_1 detecto a Soldado_1_Vega a 29 m`).
  La escuadra abría fuego sola y el centinela oía el tiro (oído: 48 m).
- Ahora: la escuadra está en alto el fuego hasta la alarma; la dan tus tiros a 48 m o menos de un centinela, un centinela herido,
  un reflector, o un centinela que te ve durante 2 s (margen para callarlo con [F]). Una baja a cuchillo es silenciosa.
  Custodios y guardias nuevos cuentan como centinelas.
- Después: 60 s sin tocar nada, sin alarma. El piloto sí la dispara, porque tira desde lejos (no juega en sigilo).
- Prueba nueva `COH-NIV-G-N4c`. El recorrido completo en sigilo a cuchillo **no** se jugó.

### `COH-NIV-PC-02`
La reanudación no estaba rota: la huida dejó de ser la fase 4 (hoy es la 6, por `planos` y `generador`). La prueba toma ahora el
número con `d.IndiceDeFase(Nivel4_RefineriaEnLlamas.FaseDeHuida)` y sigue exigiendo `Huyendo`, `Alarma`, sin `Sigilo` y sin nota de sigilo.
Está en verde.

### Medición de N4
82 s (antes 54 s), 5 s muertos, peor racha 2 s.

## Para el coordinador (no hecho, no es mío)
- El rótulo ZAPADOR tras la placa de efectos es de la grabadora (`Assets/ZzGrabador/`).
- La grabadora usa `GuiaDeNivel.Clave`: verá las fases nuevas `N3/puesto`, `N3/morteros`, `N4/planos`, `N4/generador` (no probado).
- En `S/Operacion` (hoy de sub20) toqué `TanqueJefe.cs` (cartel cada 30 s) y `OperacionDirector.Infiltrar.cs` (mecha 10 s).

## Portón final (con `coord-total` ya fusionada)
`Tools/Linux/porton.sh`: compila sin errores, suite OK, coherencia 338/338, ChecksTotal 60/60. El script termina en FALLA solo
porque la corrida reescribe `Docs/FASE_TOTAL/bestiario_siluetas.png` (de otro módulo); no se versionó.
Las cifras de la sección "Pruebas" de arriba son de la primera tanda y quedan reemplazadas por estas.

## Tercera tanda (puntos 1–3 del coordinador)

### Duración con el piloto, sin gráficos
| Nivel | Antes de esta tanda | Después |
|---|---|---|
| N1 | 3:07 | 4:48 |
| N3 | 1:50 | 4:30 |
| N4 | 1:22 | 4:36 |

Ninguna fase forzada; peor racha quieta: N1 17 s, N3 21 s, N4 2 s. Con gráficos (corrida de las capturas) N3 dio 5:51 y N4 5:08–5:18:
hay variación entre corridas. El piloto es invulnerable y apunta perfecto: una persona tardará bastante más, y eso **no** está medido.
Riesgo de diseño: casi todo lo añadido es combate por oleadas (N3 y N4 terminan con 150–180 bajas); conviene que alguien lo juegue
antes de darlo por bueno.

### Qué se sumó
- `S/Niveles/Asalto.cs`: oleadas en un punto, sin relojes; cierra al limpiarlo; ningún enemigo sale sin camino a pie hasta el punto
  (en una primera versión el flanco de N3 quedó trabado 300 s por eso).
- N1: dos puestos y el refugio antes de llegar al civil. N3: granja, flanco, depósito, dos casas, trincheras y escolta del tanque.
  N4: vigías a cuchillo (sigilo) y guarnición de siete puntos tras armar las cargas.
- No se usaron el bestiario ni los peligros de ambiente.
- `SP.EditorTools.PruebaDeSigiloN4.Correr` (modo juego): 45 s sin tocar nada; sin el alto el fuego falla a los 5,6 s. No está en el portón.

### Capturas (`sub10_capturas/`), miradas
- Corregido al verlas: panel de N1 sin mencionar los puestos, placa que pisaba los botones con muchas filas, HUD visible detrás de
  GANASTE, velo demasiado oscuro (0,72 → 0,55; el fondo nocturno igual se ve oscuro).
- `n2_completado.jpg` es una victoria **forzada** a los 25 s: el panel de objetivo que asoma arriba a la izquierda no está
  comprobado en una victoria real (ahí corre antes la toma final). `OperacionHud` es de sub20.
- N1 con gráficos no llegó al final dentro del tiempo: faltan las fotos de Escapar y de su victoria.

### Para sub21
El rótulo ZAPADOR que queda tras la placa de efectos es de `Assets/ZzGrabador`.

### Archivos fuera de mis carpetas, además de los ya anotados
`Presentation/PantallaDeResultado.cs` (orden de la placa), `Historia/GuionDeCampana.cs` (índices de avisos de N3 y N4),
`Editor/ChecksCoherencia.{Nivel3,NivelN4}.cs` (listas de fases).

### Portón final de la tercera tanda (`f766c0dc`, con `coord-total` fusionada)
Compila, suite OK, coherencia 367/367, ChecksTotal 84/84. El script termina en FALLA por "repositorio sucio": la corrida modifica
`P_Soldier_Base.prefab` y `bestiario_siluetas.png`. Ninguno se versionó; no toqué el prefab en mis commits.

## Cuarta tanda (pedidos para la v2 del video)

- **Minimapa violeta en N1:** no es un material roto. Es la interferencia del Oficial (radio 25 m), que es intencional; se le agregó
  el rótulo «SEÑAL INTERFERIDA» (`Enemigos/InterferenciaDeSenal.cs`).
- **N4 en el clip:** el piloto entra en silencio (los dos vigías a cuchillo) y declara en el log `N4 entrada en silencio: SI/NO`.
- **N4, peligro nuevo:** helicóptero solo después de la alarma (`Ambiente/Modos/ClimaEnModos.cs`, archivo de sub12).
- **Bestiario en la campaña (A05-06):** no se agregó; sus tipos son criaturas infectadas, no soldados.
- **Clips:** `Video/n4.mp4` y `Video/n1.mp4` nuevos.

### Sin modo dios (`-sindios`, player, una corrida por nivel salvo N2)
Son números del piloto, no de una persona. La munición infinita es del modo dios y el piloto no busca balas.

| Nivel | Resultado | Hasta dónde |
|---|---|---|
| N1 | Derrota a los 239 s | No completa «Rescatar» (sin munición desde los 61 s); el grabador fuerza `Escapar` y ahí pierde al civil |
| N2, corrida 1 (tope 360 s) | Sin terminar | Huir/4 con 3/3 |
| N2, corrida 2 (tope 600 s) | Sin terminar | Trabado en Huir/2 con 1/3; a los ~499 s el grabador fuerza `Resistir`. La cortó el límite de 40 min reales |
| N3 | Victoria a los 334 s | Completo |
| N4 | Derrota a los 302 s | Explanada; cae toda la escuadra |
| N5 | Victoria a los 157 s | Completo |

### Portón `sub10e` (código `035c4bc9`, con `coord-total` fusionada en `e556615b`)
Repositorio limpio. **FALLA por una roja no listada: `COH-CTF-04`** («un bando gana casi siempre: 1 a 9», 10 partidas de bandera).
En `sub10d` pasaba. Entre ambas entró la fusión de `coord-total`, con cambios de Bandera/IA; mis commits posteriores a la fusión
tocan el grabador, el helicóptero de N4 y el rótulo del minimapa. No la comprobé sobre `coord-total` sola. No toqué la prueba.
El resto de las rojas está listado como conocido (`TOT-REN-MEDIANA`: sin medición fresca en esta máquina).

## Sin modo dios: segunda medición, con el piloto corregido (build de `86c864c6`)
El piloto ahora va a las cajas cuando se queda sin reserva, tira a 30 m como máximo y revive a los caídos (solo con `-sindios`).
**Todo está medido en dificultad FACIL** (la que trae el juego), con una máquina sin placa de video y pocos intentos.

| Nivel | Con el piloto corregido | Con el piloto anterior |
|---|---|---|
| N1 | 3 corridas, ninguna terminó y ninguna perdió: 3/3 vivos. A los 420 s de juego va por la oleada 3/4 del refugio | derrota (sin munición) |
| N2 | 1 corrida al tope de 600 s: llega a `Resistir/PlantaBaja` con 3/3, sin fases forzadas (una segunda se cortó al empezar) | trabado en Huir/2 |
| N3 | **no se volvió a medir** | gana 1 de 3 (video) + 1 de 1 |
| N4 | **gana 3 de 3** (376, 390 y 445 s), un revivido en cada una | derrota |
| N5 | **no se volvió a medir** | gana 2 de 2 (puntería 32 %, 325 disparos, 52 bajas) |

Las corridas de N1 n.º 1 y 2 las cortó el límite de 40 min reales (N1 corre unas 8 veces más lento que el tiempo real aquí).

### Bot o juego
- **N1:** la derrota por munición era del piloto: no iba a las cajas y gastaba todo (tiraba hasta a 45 m). Con cajas no vuelve a quedar varado.
- **N2:** era del piloto: no revivía a Kes. **N4:** la mejora coincide con que ahora revive (muestra chica).
- **Sin probar:** que una persona que acierte 30 % pueda. El piloto de N5 acertó 32 %, pero eso no se extrapola solo a N1.

### Criterio propuesto para «la campaña se puede ganar sin modo dios»
En FACIL, el piloto con `-sindios` corre cada nivel 5 veces con tope de 900 s de juego. Pasa si en **cada** nivel gana al menos 3 de 5,
con `SALTADO` = 0 en las ganadas, y se informa puntería, revividos, cajas y saltos por traba.
**Falta para cumplirlo:** terminar N1 y N2 (tope más alto, máquina más rápida), completar 5 intentos en todos y decidir qué se exige en Medio.

## Para la unificación (no se arregló nada de esto en el juego)
- **N1, munición:** 7 cajas (salida, dos junto a la plaza, cuatro en los caminos), reponen todo cada 45 s. El jugador (Asalto) lleva 96 balas
  de fusil, 48 de pistola y 4 cohetes. Al empezar el log ajusta la vida de 37 soldados; después salen 7 en las líneas, 11 en tres oleadas y 51 en los dos puestos y
  el refugio. Las cajas tienen un rombo propio; no comprobé que un jugador nuevo las descubra cuando se queda sin balas.
- **N1, ritmo:** los tres puntos de guardia se llevan la mayor parte del nivel (cerca de 6 min de juego del piloto).
- **N1, caminos:** el log repite «no puede acercarse más: el destino está bloqueado» (oficiales del refugio y algunos aliados).
- **N2, Kes:** es la única que repara el blindado (`ReparacionDeTanque`). Si cae, la fase espera hasta que la revivan; el cartel lo dice.
  En la Operación no hay cajas: la munición se repone al empezar cada objetivo.
- **N3:** en 2 de 3 intentos con el piloto anterior cae toda la escuadra (camino oeste y depósito). No se sabe cuánto es por no revivir.
- **N4, explanada:** 13 enemigos en tres oleadas (4+4+5) con Dron, Oficial, Fogonero, Mula y Zapador; hay bloques de cobertura alrededor
  de (2,-18). La entrada en silencio no evita esta pelea: la alarma suena con las cargas. N4 no tiene cajas y la munición no se limita.
- **Minimapa:** la estática violeta es la interferencia del Oficial (radio 25 m), ahora rotulada.
- **`COH-CTF-04`** (bandera, 1 a 9): pasada a sub13 por el coordinador.
