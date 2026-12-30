# Mapa de entrada

## Acciones reasignables (`Player/KeyBindings.cs`)

> Cada constante es una accion con tecla configurable, guardada en `PlayerPrefs`.
> Una accion que NO esta en esta tabla pero si se lee con `Keyboard.current.xKey` **no se puede
> reasignar**: eso es un bug (ver `Docs/RONDA_10_BUGS.md`, bug 76).

| Constante | Clave de PlayerPrefs |
|---|---|
| `Disparar` | `disparar` |
| `Recargar` | `recargar` |
| `Interactuar` | `interactuar` |
| `SubirBajarVehiculo` | `vehiculo_entrar_salir` |
| `Poseer` | `poseer` |
| `CiclarPosesion` | `ciclar_posesion` |
| `CiclarPosesionAtras` | `ciclar_posesion_atras` |
| `PoseerMasCercano` | `poseer_cercano` |
| `AlternarVista` | `alternar_vista` |
| `Controles` | `controles` |
| `Frenar` | `frenar` |
| `VerTactico` | `ver_tactico` |
| `AtaqueCuchillo` | `ataque_cuchillo` |
| `Granada` | `granada` |
| `Recentrar` | `recentrar` |
| `CancelarOrden` | `cancelar_orden` |
| `Reagrupar` | `reagrupar` |
| `Retirada` | `retirada` |
| `CiclarFormacion` | `ciclar_formacion` |
| `SeleccionarHeridos` | `seleccionar_heridos` |
| `SeleccionarMismoTipo` | `seleccionar_mismo_tipo` |
| `MinimapAgrandar` | `minimap_agrandar` |
| `MinimapCiclarTamano` | `minimap_ciclar_tamano` |
| `FocalizarRts` | `focalizar_rts` |
| `RotarCamaraRts` | `rotar_camara_rts` |
| `Saltar` | `saltar` |
| `MarcarBug` | `marcar_bug` |
| `PlegarPasos` | `plegar_pasos` |
| `CambiarAliado` | `cambiar_aliado` |
| `VerRuta` | `ver_ruta` |

## Teclas leidas directamente, por archivo

> Si un archivo que no es `KeyBindings.cs` ni `ControlsTable.cs` aparece aca con teclas de juego,
> conviene mirar si deberia pasar por `KeyBindings`.

| Archivo | Teclas que nombra |
|---|---|
| `Geometry2D.cs` | `CompareTo` |
| `Geometry3D.cs` | `CompareTo` |
| `VfxEvaluacion.cs` | `Codigo`, `Minimo`, `Numero` |
| `ChecksBugs065.VfxGuion.cs` | `G`, `None` |
| `InputSystemInputSource.cs` | `A`, `C`, `D`, `Digit1`, `Digit2`, `Digit3`, `Digit4`, `Digit5`, `Digit6`, `Digit7`, `Digit8`, `Digit9`, `E`, `F`, `H`, `LeftArrow`, `LeftShift`, `None` |
| `ShowcaseInputSelfTest.cs` | `A`, `C`, `D`, `Digit1`, `Digit3`, `Digit8`, `Digit9`, `H`, `LeftArrow`, `LeftShift`, `Numpad1`, `Numpad3`, `Numpad8`, `Numpad9`, `RightArrow`, `Space`, `Tab`, `W` |
| `ArchitectureTests.cs` | `CompareTo` |
| `ForjasPurasTests.cs` | `Split` |
| `Grabador.cs` | `Digit1`, `E`, `Enter`, `F`, `LeftShift`, `R`, `W`, `Y` |
| `GrabadorHistoria.cs` | `Enter`, `W` |
| `GrabadorVidaZombis.cs` | `Ataques`, `Estado`, `Ficha`, `Metros`, `Salud`, `transform` |
| `CapturasDeBuild.Lista.cs` | `E` |
| `SesionLog.cs` | `StartsWith`, `Substring` |
| `EntradaDeTienda.cs` | `Semicolon` |
| `MandoDeDominio.cs` | `F11`, `F5`, `F6`, `F7`, `F8`, `Home`, `Insert`, `Numpad1`, `Numpad2`, `Numpad3`, `Numpad4` |
| `ChecksBugs065.AyudasC3.cs` | `J` |
| `ChecksBugs065.Hoy.cs` | `Q` |
| `ChecksBugs065.Nov08b.cs` | `Replace` |
| `ChecksBugs065.Nov13.cs` | `Health`, `transform` |
| `ChecksBugs065.R13_T8.cs` | `name` |
| `ChecksBugs065.Wp5a.cs` | `W` |
| `ChecksBugs065.Wp9a.cs` | `D`, `Digit2`, `E`, `F`, `LeftShift`, `Q`, `R`, `Tab`, `W` |
| `ChecksBugs104.Resistir.cs` | `C` |
| `ChecksBugs104.Rts.cs` | `D` |
| `ChecksCoherencia.cs` | `Id` |
| `ChecksTotal.cs` | `Id` |
| `HeadlessTestRunner.Fase18.cs` | `F` |
| `HeadlessTestRunner.Fase19.cs` | `Replace` |
| `HeadlessTestRunner.Fase21.cs` | `name`, `text`, `transform` |
| `HeadlessTestRunner.FaseG1.cs` | `F`, `None` |
| `HeadlessTestRunner.FasePM2.cs` | `B`, `E`, `J`, `R`, `V`, `X`, `Z` |
| `HeadlessTestRunner.Fases13a17.cs` | `C`, `F`, `G`, `I`, `None`, `T` |
| `HeadlessTestRunner.cs` | `U` |
| `LimpiezaDePlazaD2.cs` | `Contains` |
| `KitDeTerreno.cs` | `x`, `y` |
| `OperacionBuilder.Fusion.cs` | `capa`, `cx`, `cz`, `mat`, `sombra` |
| `OperacionBuilder.Retoque.cs` | `bounds` |
| `PerfFrames.cs` | `CompareTo`, `Contains` |
| `CronometroDeCoherencia.cs` | `Id` |
| `ValidacionBugs.cs` | `Space`, `U`, `W` |
| `ValidadorJugabilidad.cs` | `LeftShift` |
| `RecorridoDeGalerias.cs` | `Digit1`, `DownArrow`, `Escape`, `RightArrow` |
| `VisorDeGaleria.cs` | `Digit1` |
| `RecorridoDeHistoria.cs` | `Escape` |
| `VistaPiezaMil.cs` | `Cantidad`, `Eje`, `Movimiento`, `Nombre` |
| `NucleoMil.cs` | `GetParticles`, `SetParticles`, `particleCount` |
| `EstadisticasDeMision.cs` | `Replace` |
| `EntradaSimuladaMoba.cs` | `A`, `B`, `Digit1`, `Digit2`, `Escape`, `F1`, `LeftCtrl`, `P`, `S`, `Tab` |
| `SimMoba.cs` | `Asistencias`, `Bando` |
| `VistaMoba.cs` | `Muerta`, `Muerto`, `Resta`, `Serie`, `Sigue` |
| `Nivel4_RefineriaEnLlamas.cs` | `CompareTo` |
| `MenuDeTrampas.cs` | `Digit1`, `Digit2`, `Digit3`, `Digit4`, `Digit5`, `Digit6`, `Digit7`, `Digit8` |
| `KeyBindings.cs` | `B`, `Backquote`, `Backslash`, `C`, `Comma`, `DownArrow`, `E`, `Enter`, `Equals`, `Escape`, `F`, `G`, `H`, `I`, `J`, `K`, `L`, `LeftAlt` |
| `PlayerInputDriver.cs` | `None` |
| `PruebaDeCampanaEnRed.Mandos.cs` | `S`, `W` |
| `RtsAutoEntrada.cs` | `A`, `Digit3`, `E`, `Escape`, `F1`, `F2`, `H`, `LeftCtrl`, `P`, `Q`, `RightArrow`, `S`, `Space`, `T`, `UpArrow`, `X` |
| `RtsControles.cs` | `A`, `C`, `D`, `Digit1`, `E`, `F`, `G`, `H`, `P`, `Q`, `R`, `S`, `Tab`, `V`, `W`, `X` |
| `PiezasDeSecuencia.cs` | `Item1` |
| `RecorridoSecuencia.cs` | `D`, `Escape`, `Space`, `W` |
| `ChecksCoherencia.Tipos.cs` | `Trim` |
| `CartelDeModo.cs` | `Backspace` |
| `JugarTutoriales.cs` | `A`, `D`, `Q` |
| `TutorialAutoPlayer.Entrada.cs` | `A`, `D`, `Digit2`, `F`, `G`, `LeftCtrl`, `LeftShift`, `R`, `S`, `T`, `W` |
| `TutorialAutoPlayer.Radial.cs` | `Digit2`, `Digit3`, `E`, `LeftCtrl`, `LeftShift` |
| `AliadosSinEstorbo.cs` | `shadowCastingMode` |
| `RecorridoDeModos.cs` | `Enter`, `Escape` |
| `PanelDeReasignacion.cs` | `None` |
| `TeclasEnPantalla.cs` | `text` |
| `CuerpoAnimal.cs` | `gameObject`, `name` |
| `Ataques_Sabotaje.cs` | `DevolverMunicion`, `transform` |
| `PartidaDeSalNegra.cs` | `E`, `Space` |

## Los tres modos de entrada

| Modo | Quien lo atiende | Que manda |
|---|---|---|
| **FPS a pie** | `PlayerInputDriver.UpdateFps` | WASD, mouse, `[Q]` radial, `[Tab]` cambia de modo |
| **RTS** | `PlayerInputDriver.UpdateRts` | Arrastre de seleccion, clic derecho = orden, rueda = zoom |
| **En vehiculo** | `PlayerInputDriver.UpdateInVehicle` | Asientos `1/2/3`, mira del canon, `[E]` bajar |

Los tres son **ramas mutuamente excluyentes** del mismo `Update()`: una tecla puede significar cosas
distintas en cada uno sin colisionar.
