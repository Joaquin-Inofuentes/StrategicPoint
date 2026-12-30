<!-- Informe de una tanda de solo lectura (subagente). Citas principales verificadas por sub09; ver A17.md. -->

## Auditoría de bloqueantes, rango `be3c3a3f..53d781bb`

**No encontré bloqueantes.** Lo más cercano es el destrabe del civil: es código de juego nuevo que nunca actuó en una partida y cuya prueba no ejecuta el teletransporte. Lo clasifico alto porque el propio registro lo declara "no está visto jugando".

### A. Destrabe del civil
Es código de **juego**, no del piloto: `S/Mision/MisionDirector.cs:683-702`, llamado en `TickEscapar` (línea 922), solo en la fase Escapar de n1.

- **Qué hace:** si el civil no se movió más de 0,75 m en planta durante 6 s seguidos y está a más de 8 m del cuerpo que maneja el jugador, lo teletransporta 3 m (`Civil.transform.position = ...`) y le repite la orden de seguir.
- **Hacia dónde:** al punto a 3 m sobre el camino de la malla hacia el jugador, ajustado a la malla con radio 2 m. Si no hay malla ahí, no hace nada.
- **Cada cuánto:** una vez cada 6 s mientras siga quieto y lejos. Anota `CivilDestrabado++` y una línea en el registro del juego.
- **Pausa:** con `timeScale` 0 no acumula tiempo.
- **Otros modos:** n3–n5 (`DirectorDeNivelBase`), Operación y tutorial no pasan por aquí. En co-op el invitado tiene `MisionDirector` apagado (`CoopDeCampana.Invitado.cs:89`); lo corre el anfitrión, con el mismo líder que ya usaba `SeguirAlJugador`. No guarda estado.
- **Abuso:** no hay atajo. El civil se mueve hacia el jugador, nunca hacia el helipuerto, a 0,5 m/s efectivos. La regla "PERDISTE AL CIVIL" (más de 40 m durante 25 s) sigue intacta (líneas 930-938).
- **Rompe algo:** no vi nada. El diff de `MisionDirector.cs` es puramente aditivo (+27).

**La prueba** (`S/Mision/Editor/ChecksCoherencia.CivilTrabado.cs`):
- Mide de verdad el detector `VigiaDeRezago.Tick` y `PuntoEnLaRuta`, con casos que pueden fallar: tiempos del aviso, vibración, caminata lenta, cerca del jugador, reinicio tras avanzar, esquina.
- No instancia el director, ni un civil, ni una malla. Que `DestrabarCivil` existe y se llama lo comprueba leyendo el texto del fuente (líneas 56-61).
- No planta el defecto (civil contra un barril). El título dice "se corre por el camino" y el corrimiento real no se ejecuta.

### B. Piloto de niveles
No hay ayudas nuevas para ganar en `S/Niveles/Editor/PilotoDeNiveles.cs`:
- **11189cd8:** tras 8 s frenado ante un enemigo al que no le baja vida, deja de frenarse por él 12 s. Es solo movimiento.
- **7522b484:** el rodeo abre el radio de 4 a 10 m y gira 45° por vuelta. Es solo movimiento.
- **998eb9db y 4fa6584c:** solo registro de diagnóstico.
- No mata por código, no fuerza fases ni objetivos.
- **Sigue con escuadra invulnerable** (`Proteger()`, líneas 321-328, sin cambios). El salto de 3 m del propio piloto al trabarse 6 s ya existía antes del rango; solo se le agregó registro.
- **`-sinproteccion`** (líneas 30 y 108) es anterior al rango y no se usó: el registro dice "escuadra invulnerable" en n1, n3, n4 y n5.

### C. Registros
- **`historia_campana.tsv`:** 11 VICTORIA y n2 NO_GANADO (piloto del grabador en modo dios, trabado en Resistir/SegundoPiso).
  - tutorial: piloto del tutorial.
  - n1, n3, n4, n5: piloto de niveles con escuadra invulnerable.
  - moto, lancha, artillero: piloto de vehículo, caídas=0.
  - vías, temporal: bot de clima.
  - dominio: piloto de Dominio.
- **Huella recalculada:** con `git archive 53d781bb` y el mismo algoritmo (8 carpetas, `*.cs` sin `/Editor/`, orden ordinal, sin `\r`, MD5) da `478c2d691aa7421113a84bd7890390a2`, igual a la primera línea. Entre f904c597, donde se jugó, y 53d781bb solo cambian tres `.tsv`.
- **`linea_base.tsv`:**
  - `coh_total` 658→678 es plausible: los ids literales pasan de 638 a 658, +20 (TOT-MIS-CIVIL-TRABADO y 19 UNI-TIPO), el mismo delta.
  - TOT-DDA-CAMBIO está listada (sub02, 18240cd1) con comentario que remite a `dda_cambio_semillas.tsv`.
  - Ninguna prueba salió de la lista en el rango: el diff solo cambia `coh_total` y agrega 5 líneas de comentario.
  - TOT-HIS-CAMPANA sigue roja, correcto con 11 de 12.
  - Hay 15 líneas `coh_falla` contra "14 rojas" del commit. Cierra aritméticamente (678 − 664 = 14) solo si una listada pasó en esa corrida, presumiblemente VIDA-ZOM-COSTO, marcada inestable. No hay dato versionado que lo confirme.
- **Solo prosa, sin dato versionado en el rango:**
  - "suite OK", "tutoriales jugados 51 de 51" y "coherencia 664 OK de 678" (mensaje de 53d781bb).
  - "10 de 12 sobre be3c3a3f", "n1 jugado solo 11 de 16" y "8 de 8 con n1 ganado" (comentarios de `linea_base.tsv`).
  - "PORTON OK, 4516 s, suite 0 fallas" sobre 4c9c21c8 (`sub31.md:140-146`).
  - Sí tienen dato: campaña 11 de 12 (tsv con huella) y `tipos_jugados.tsv`, cuyo contenido no audité.

### D. Pruebas tocadas fuera de `S/Tropa`
- `ChecksCoherencia.CivilTrabado.cs`: nueva (ver A).
- `PilotoDeNiveles.cs`: ver B; no es prueba ni quedó más floja.
- `coherencia_lentas.txt`: +2 líneas (`UNI-TIPO-CRUZ 600`, `UNI-TIPO-OBSERVABLE 400`). Son pruebas nuevas de Tropa que nacen como lentas; ninguna existente pasó a lentas.
- `Tools/Linux`: sin cambios.
- Ninguna prueba existente perdió umbral, casos ni ganó un return temprano.

### Altos
- El destrabe del civil nunca actuó en una partida y su prueba no ejecuta `DestrabarCivil`; hoy solo se sabe que compila y que n1 se sigue ganando sin que se dispare.
- "Suite OK", "tutoriales 51 de 51" y "664 de 678" son solo mensaje de commit, sin registro versionado.

### Medios
- El teletransporte no mira si el jugador lo ve: a más de 8 m con línea de vista se nota el salto de 3 m.
- Si no hay camino de malla, cae a 3 m en línea recta más ajuste de 2 m (`MisionDirector.cs:689-694`): podría cruzar una pared fina o cambiar de piso.
- No comprueba que el destino esté libre de enemigos u obstáculos.
- Falso positivo posible: un civil quieto por causa legítima a más de 8 m (aturdido, o caído si esa regla lo alcanza con vida mayor que 0) se corre igual; solo se filtra `activeInHierarchy`.
- 15 líneas `coh_falla` contra "14 rojas conocidas" sin explicar cuál pasó.
- El registro de campaña sigue sin probar la regla de caídos (invulnerable, A16-05 abierto, declarado).

### No comprobado
- No corrí Unity: ni la prueba, ni si el agente de navegación acepta el cambio de posición sin volver atrás (el comentario de `AiBrain.cs:302-308` sugiere que sí).
- Si el civil puede quedar "caído" con vida mayor que 0.
- Si hay alguna cinemática con `IAPausada` durante Escapar de n1 (no hallé ninguna en `MisionDirector`).
- El contenido de `tipos_jugados.tsv` y su huella de Tropa.
- Las cifras en prosa listadas arriba.
