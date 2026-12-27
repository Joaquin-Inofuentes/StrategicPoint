# Variantes de los 49 efectos (7.D, P2.11 a P2.13)

Mecanismo: `GatedCueBus` publica por un `ICueVariator` (`Variantes/VarianteEfectos`). Semilla determinista por posicion
(0,1 m), identificador o tramo de tiempo. Ademas, los sonidos puntuales que salen por la compuerta usan 5 tonos.
La influencia en la jugabilidad no vive aca: la implementa P2.10 (`InfluenciaDeCampo`).
No hay entrada de calibre, arma, bando, fase ni distancia en los cues: esos ejes se varian del lado del juego (abajo).

## Variantes por arma, bando, superficie y explosivo

Tablas en `Presentation/EstiloDeFuego.cs` (comprobacion COH-VAR-D). Jugador en colores frios, enemigo en calidos.

| Efecto | Que cambia |
|---|---|
| Trazadora (8 armas x 2 bandos) | forma (barra, aguja, gota, punteada, cometa, bloque), color, grosor, largo y halo. EX-04 toma el color de la bala |
| Fogonazo | forma (lengua, estrella, abanico, lanza, disco, trifido), color, duracion y chispas |
| Impacto (9 superficies; calibre) | sprite, color, duracion, subida y dispersion |
| Explosion (canon, granada, cohete, demolicion, barril) | color de fuego y humo, duraciones, columna o anillo rasante, esquirlas; la superficie cambia lo que salta y el bando tine el fuego |

Sin variar por fase ni distancia. Morteros, dron y fogonero conservan su dibujo propio. Las trazadoras de vehiculo enemigo conservan la de contraste.

| Efecto | Variantes | Parametros tocados | Comprobacion |
|---|---|---|---|
| SH-OP-01 Degradación | radio de la mancha x4, hollín x3 | SurfaceDamageCue.Radius/Burn01 | COH-VAR-C |
| SH-OP-02 Terreno | humedad x4 y ceniza x3 por tramo de 45 s | SurfaceWetnessCue | COH-VAR-C |
| SH-OP-03 Carbonización | origen del hollín, quemado x3, calor x3 | BurnVisualCue | COH-VAR-B |
| SH-OP-04 Sangre escurrida | altura de inicio x4, cantidad x4; lluvia la diluye | BloodDripCue | COH-VAR-A |
| SH-TR-01 Vegetación | alcance y fuerza de la onda; intensidad del quemado. El viento (WindCue) no pasa por compuerta | FoliageImpulseCue, FoliageBurnCue | COH-VAR-C |
| SH-TR-02 Vidrio | fisura x4, centro corrido, dirección de esquirlas | GlassCrackCue | COH-VAR-A |
| SH-TR-03 Llamas | altura x4, fuerza x3, más baja con lluvia | FlameCue | COH-VAR-B |
| SH-TR-04 Charco | radio x4, crecimiento x3, pendiente, lluvia y ceniza | BloodPoolCue | COH-VAR-A |
| SH-EL-01 Outline | realce propio x4 por blanco. Color y grosor no se tocan (son por categoría) | OutlineStateCue.Boost01 | COH-VAR-C |
| SH-EL-02 Brasas | calor x3, enfriado x3, lluvia | HeatGlowCue | COH-VAR-B |
| SH-EL-03 Disolución | tiempo x3, dirección; muerto por fuego: más lento y hacia arriba | DissolveCue | COH-VAR-C |
| SH-EL-04 Calor | radio x4, fuerza x3, lluvia | HeatHazeCue | COH-VAR-B |
| PP-01 Shock | fuerza x3, duración x3 | ScreenShockCue | COH-VAR-C |
| PP-02 Atmósfera | densidad x4 y polvo x3 por tramo, lluvia limpia polvo | AtmosphereCue | COH-VAR-B |
| PP-03 Viñeta | golpe x4, quemadura x3; lado del impacto intacto | DamageVignetteCue | COH-VAR-C |
| PS-01 Explosión | tamaño x4, eje, segunda columna en tierra/pasto/agua. Tipo y superficie son los del juego | ExplosionBurstCue | COH-VAR-B |
| PS-02 Escombros | cantidad x4, dirección y elevación, lluvia | DebrisBurstCue | COH-VAR-A |
| PS-03 Fuego y chispas | radio x4, intensidad x3, lluvia | FireFxCue | COH-VAR-B |
| PS-04 Salpicadura | cono, lateral, alto o abierto; cantidad x4 | BloodSplatterCue | COH-VAR-A |
| EC-01 Bombardeo | sacudida seca o larga. El aviso en el piso y el silbido no se tocan (son información de juego) | CameraShakeCue | COH-VAR-B |
| EC-02 Incendiaria | contorno del charco x4, sacudida. La duración no se toca | FirePoolCue, CameraShakeCue | COH-VAR-B |
| EC-03 Destrucción | dirección y elevación de los restos (la etapa es del juego) | DestructionStageCue | COH-VAR-C |
| EC-04 Muerte | dirección x4, ritmo según causa | SoldierPoseCue | COH-VAR-C |
| EX-01 Humo | 1 a 3 penachos con apertura distinta; el color sigue diciendo el uso | SignalSmokeCue | COH-VAR-B |
| EX-02 Propagación | altura del arco x4, chispa doble sin lluvia | FireSpreadCue | COH-VAR-B |
| EX-03 Impactos | limpio, rasante, doble, triple o rebote | ImpactCue | COH-VAR-A |
| EX-04 Trazadoras | velocidad (largo aparente) x4; más lentas con lluvia o ceniza. Color y grosor no expuestos: CB-18 | TracerCue.Speed | COH-VAR-A |
| EX-05 Cráteres | radio x4 | CraterCue.Radius | COH-VAR-B |
| EX-06 Clima | cuatro intensidades y viento que rola por tramo (cambia cuando el controller republica) | PrecipitationCue | COH-VAR-B |
| LG-01 Marcador | fuerza x4 | HitMarkerCue | COH-VAR-C |
| LG-02 Cabeza | dirección del estallido | HeadshotBurstCue | COH-VAR-C |
| LG-03 Baja confirmada | origen corrido (el número y el color por tipo son los del juego) | KillConfirmCue | COH-VAR-C |
| LG-04 Racha | pulso x4 | StreakAuraCue | COH-VAR-C |
| LG-05 Multibaja | altura y origen de la estela; el cartel no expone parámetros | KillTrailCue | COH-VAR-C |
| LG-06 Objetivo | intensidad x4 | EffectTuningCue | COH-VAR-C |
| LG-07 Recoger | altura de origen x4 | PickupAbsorbCue | COH-VAR-C |
| LG-08 Misión | intensidad x4 | EffectTuningCue | COH-VAR-C |
| LG-09 Medalla | sin parámetro expuesto (id y nivel son información): solo tono del sonido si sale por su compuerta | - | - |
| LG-10 Victoria | intensidad x4 | EffectTuningCue | COH-VAR-C |
| CU-01 | según 7.A (módulo Cursada, P2.1/P2.2); no pasa por este variador | - | - |
| CU-02 | según 7.A (módulo Cursada, P2.1/P2.2); no pasa por este variador | - | - |
| CU-03 | según 7.A (módulo Cursada, P2.1/P2.2); no pasa por este variador | - | - |
| CU-04 | según 7.A (módulo Cursada, P2.1/P2.2); no pasa por este variador | - | - |
| CU-05 | según 7.A (módulo Cursada, P2.1/P2.2); no pasa por este variador | - | - |
| CU-06 | según 7.A (módulo Cursada, P2.1/P2.2); no pasa por este variador | - | - |
| CU-07 | cantidad x4; el resto de la pasada según 7.A | CursadaPostCue.Amount01 | COH-VAR-C |
| CU-08 | cantidad x4; el resto de la pasada según 7.A | CursadaPostCue.Amount01 | COH-VAR-C |
| CU-09 | según 7.A (módulo Cursada, P2.1/P2.2); no pasa por este variador | - | - |
| CU-10 | según 7.A (módulo Cursada, P2.1/P2.2); no pasa por este variador | - | - |
