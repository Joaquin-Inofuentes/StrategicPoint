<!-- Informe de una tanda de solo lectura (subagente). Citas principales verificadas por sub09; ver A16.md. -->

## Auditoría sub30 "Caído 10 s y muerte definitiva" (HEAD afd81699, solo lectura; nada ejecutado en Unity)

### 1. Modo → rige

Camino real: `WorldSimulationDriver.Update` → `Step` (S/Ai/WorldSimulationDriver.cs:37) → `SP.Tropa.CaidasDeCampana.Tick(dt)` (:150), antes de `EstadoDePartida.Tick`. Ningún director la crea. `Rige => DominioDirector.Activo == null && RtsDirector.Activo == null` (S/Tropa/CaidasDeCampana.cs:17). El tiempo es una constante, `SegundosCaido = 10f` (S/Tropa/CaidasDeTropa.cs:11). No encontré preferencia ni dificultad que la apague.

| Modo | Rige | Evidencia y excepciones |
|---|---|---|
| La Libreta | sí | Paso común. Los heridos del objetivo AUXILIAR quedan sin reloj hasta levantarlos una vez (`s.Estabilizado = true`, S/Campana/DirectorDeMision.cs:247). Si muere más de la mitad, derrota. |
| Niveles 1, 3, 4, 5 | sí | Paso común. Con toda la escuadra muerta, derrota a los 2 s (S/Mision/EstadoDePartida.cs:69). |
| Nivel 2 / Operación | sí | Paso común. La extracción ya no espera al muerto (OperacionDirector.Extraer.cs, `&& !s.Health.MuerteDefinitiva`). |
| Tutorial | parcial | Código por el paso común; el herido del paso de reanimar no tiene reloj (S/Tutorial/TutorialManager.cs:805). No hay prueba en Play. |
| Sal Negra (7) | parcial, declarado | 10 s por el reloj común (`Desangre = Cuerpo.RestoDeCaida`, SupervivienteZombi.Soldado.cs:96). La muerte no es definitiva: `Rescatar()` (S/Zombis/NivelZombi.cs:598-601) y `VolverAlPuntoDeControl` (:719) llaman `Reponer` → `PermitirAuxilio()`. |
| Olas clásicas | parcial, declarado | Reloj propio de 10 s (`SegundosDeDesangre = ReglasDeCaida.SegundosCaido`, S/Zombis/SupervivienteZombi.cs:20; cuenta en :149-150). El muerto vuelve al terminar la ola (S/Zombis/Olas/ArenaDeOlas.cs:367). |
| Dominio, Bandera, Horda | sí, sin cambios | `Caidas.Tick(dt)` en DominioDirector.cs:438; `HordaDirector` y `BanderaDirector` heredan de `DominioDirector`. |
| RTS | sí, sin cambios | RtsDirector.cs:83 y :193. |
| MOBA | no | Simulación propia con reaparición: `v.Reaparece = 7f + v.NivelDeHeroe * 2f…` (S/Moba/SimMoba.cs:477). No usa `Soldier`. sub30, ESTADO.md y el plan no lo nombran. |
| Co-op | parcial | El anfitrión cuenta (`Sesion.TengoAutoridad`); el invitado replica (CoopDeCampana.Invitado.cs:466). En campaña no entra refuerzo por el muerto (Anfitrion.cs:233). |

**Jugador manejado:** muere igual y pasa al aliado más cercano (`TryPossess(sigue)`, bloque nuevo de PlayerInputDriver.cs). Sin aliados, derrota.

**Excepciones que sobreviven:**
- Calma: con toda la escuadra caída y ningún enemigo a 25 m, se levantan los que aún eran auxiliables a los 4 s (EstadoDePartida.cs:84). Declarado.
- `[F10]` revive a toda la escuadra, muertos definitivos incluidos: `ComandosDeDepuracion.Revivir` (S/Core/ComandosDeDepuracion.cs:36) llama `Health.Initialize`, que pone `MuerteDefinitiva = false` (Health.cs:105). Se atiende en PlayerInputDriver.cs:782 sin guarda de compilación a la vista, en niveles y La Libreta. No declarado.
- `[F4]` modo dios (PlayerInputDriver.cs:779). No declarado.
- Ventanas de guion invulnerables, ya existentes: Nivel5_LaAntena.cs:316, OperacionDirector.Final.cs:141, Mansion.cs:490, Extraer.cs:309.

### 2. Pruebas

| Prueba | Veredicto | Diff |
|---|---|---|
| UNI-CAIDA-01..04 (ChecksCoherencia.Unificacion.cs) | igual | El archivo no figura en `git diff 2d25c99b HEAD`. |
| SAL-CAIDA-01 | más fuerte en tiempos, más artificial | Antes `s.Paso(1f)` y "a la tercera caída". Ahora 3 caídas con 9,5 s vivo y 10,5 s `MuerteDefinitiva`. Pero el reloj lo avanza la propia prueba (`CaidasDeCampana.Tick(0.05f); x.Paso(0.05f)`, ChecksCoherencia.SalNegra.cs:120): no demuestra que el capítulo real lo avance. |
| COH-ZOM-12 | más fuerte | `for (caida = 0; <2)` + "la tercera caida no mato" pasa a caídas 2..4 con 9,5 s / 10,2 s y `if (a.Reanimar(99f)) return "muerto y lo reanimaron"`. |
| UNI-RESERVA | más fuerte | Suma `Estabilizado`. |
| RedTotal, RedVuelta3, PruebaEnDosProcesos | cambio de piloto, no de aserción | `.Comando(DtTotal, false)` → `.Comando(DtTotal, n.Lider() == s)`. Los topes (`Tiempo >= 1500f`, `Derrotas >= 6`) no cambian. |
| PilotoDeNiveles | igual por defecto | Sigue invulnerable salvo el `-sinproteccion` nuevo; aun así los vehículos quedan protegidos (declarado). |
| JugarTutoriales | ajeno a la regla | 3 subpasos de 1/30 s en vehículo. No da vida ni invulnerabilidad. |
| JugarCampana | sin cambios | — |

Pruebas nuevas:
- **UNI-CAIDA-PLAY-\* (11):** cargan la escena real en Play y pueden fallar. Límites: hacen invulnerable a todo el resto del bando (CaidaEnPlay.cs:188) y teletransportan a los caídos 300 m (:177), así que no miden médico, IA ni dificultad. Fuera de `CorrerTodos` en batch devuelven el texto `SinPlay` (:30); no comprobé cómo lo cuenta el corredor. No hay PLAY de tutorial, olas clásicas, MOBA ni co-op.
- **UNI-CAIDA-06:** usa `WorldSimulationDriver.Step` real en escena vacía; buena.
- **UNI-CAIDA-07..10:** escenario propio, con `CaidasDeCampana.Tick` directo.
- **UNI-CAIDA-05:** estática; solo mira escenas que dependen de `PlayerInputDriver`.
- **UNI-CAIDA-RED-01:** la mesa es de Dominio (`Modo = DomEscenario()`, ChecksCoherencia.RedCampana.cs:60) y el reloj es `m.Modo.Caidas.Tick` (CaidaComun.cs:218). No prueba el camino del anfitrión de campaña.

### 3. Documentos

- sub30 declara bien lo pendiente: suite y coherencia completa no repetidas sobre el código final, dificultad humana sin medir, niveles 1 y 4 sin medición posterior, 5 capítulos de Sal Negra sin jugar enteros, co-op sin dos máquinas, efecto sin gráficos.
- ESTADO.md, ZOMBI.md y el plan §19 están al día y no se contradicen. ESTADO.md omite las olas clásicas; el plan las incluye.
- El plan dice "**todos** los modos" sin exceptuar MOBA. El título dice "definitiva" mientras Sal Negra y olas devuelven al muerto (eso sí está en el cuerpo de sub30 y en ZOMBI.md).

### 4. Colaterales

- **Derrota y reintento:** existen (EstadoDePartida.cs:69-73 → `MisionDirector.Perder`; Sal Negra → `VolverAlPuntoDeControl`).
- **Oficios:** `RolRequerido.Vacante` evita el bloqueo, con UNI-CAIDA-09.
- **Registro de campaña obsoleto:** recalculé `RecorridoDeHistoria.Huella()` con git. `e5c7a317` da `3bc5720b…`, que es la del archivo; HEAD da `743cad81…`. El registro es anterior a la regla y, según el código, `TOT-HIS-CAMPANA` debería dar "la partida registrada es de otra version del codigo" (ChecksCoherencia.Historia.cs:415).
- **Cómo ganan los pilotos:** n1, n3, n4 y n5 con "escuadra invulnerable", n2 con "modo dios" (NO_GANADO). Aunque se rehaga, ese registro no ejercita la regla.

### Hallazgos propuestos

1. **Alto.** `Docs/FASE_TOTAL/historia_campana.tsv` no se rehízo con la regla (huella de `e5c7a317`), y los pilotos ganan invulnerables: no hay evidencia de que la campaña se gane con la regla. Falta JugarCampana sobre HEAD y un recorrido `-sinproteccion`.
2. **Medio.** `[F10]` resucita muertos definitivos en niveles y La Libreta (ComandosDeDepuracion.cs:36, PlayerInputDriver.cs:782); `[F4]` también la esquiva. Sin prueba y sin declarar.
3. **Medio.** UNI-CAIDA-RED-01 corre sobre Dominio. Falta una prueba de red con `CaidasDeCampana` en el anfitrión, incluida la rama "sin refuerzo, mira" (Anfitrion.cs:233). El `CaidasDeCampana.Tick(5f)` del invitado (CaidaComun.cs:244) probablemente no hace nada si `DominioDirector.Activo` está puesto; no lo confirmé.
4. **Medio.** MOBA queda fuera y ningún documento lo exceptúa. Falta declararlo o decidirlo.
5. **Medio.** "Definitiva" no vale en Sal Negra (rescate, punto de control) ni en olas (fin de ola). Declarado, pero que cumpla el pedido es decisión del usuario.
6. **Bajo.** SAL-CAIDA-01 avanza el reloj a mano; el camino real solo lo cubre UNI-CAIDA-PLAY-SALNEGRA, que exige batch en Play.
7. **Bajo.** Tutorial y olas clásicas sin prueba en Play; UNI-CAIDA-05 no ve escenas sin `PlayerInputDriver`.
8. **Bajo.** La regla de calma (4 s) revive gratis a toda la escuadra caída antes de los 10 s. Declarado.

### No comprobado

- Resultados reales de cualquier prueba, incluidos los "defectos plantados".
- Si `WorldSimulationDriver` está presente en cada escena (binarias) y si corre durante las cinemáticas.
- Otros bloqueos de misión por recuento de soldados (Operación Mansión, TomaFinal, `ZonaDeObjetivo`) y el fin de un tutorial con escuadra muerta.
- Si `EstadoDePartida.Perder` muestra derrota en Operación.
- Guardas de compilación de F4/F9/F10 fuera de las líneas leídas.
- La reaparición del MOBA más allá de SimMoba.cs:477.
