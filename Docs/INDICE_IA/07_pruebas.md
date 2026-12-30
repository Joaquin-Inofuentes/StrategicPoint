# Mapa de pruebas

## La suite headless

Corre en **Edit mode** con un reloj simulado (`SimulateSeconds` / `SimulateUntil`), llamando al mismo
`WorldSimulationDriver.Step(dt)` que el juego real. Entrada:
`Strategic Point > Run All Tests Headless` o
`-executeMethod SP.EditorTools.HeadlessTestRunner.RunAll`.

**866 aserciones (`Check`) en 20 archivos.**

| Archivo | Lineas | Fases | Checks | Algunas fases |
|---|---|---|---|---|
| `HeadlessTestRunner.BusquedasGlobales.cs` | 204 | 0 | 5 | — |
| `HeadlessTestRunner.Camaras.cs` | 51 | 0 | 1 | — |
| `HeadlessTestRunner.Fase18.cs` | 132 | 1 | 35 | RunPhase18 |
| `HeadlessTestRunner.Fase19.cs` | 435 | 1 | 92 | RunPhase19 |
| `HeadlessTestRunner.Fase20.cs` | 240 | 2 | 33 | RunPhase20, RunPhase20Ronda12 |
| `HeadlessTestRunner.Fase21.cs` | 587 | 11 | 78 | Fase21_Acciones, Fase21_Agachado, Fase21_Ajustes, Fase21_ApuntarPreciso, Fase21_BarraDeVidaDelTanque, Fase21_MedicoEnCalma |
| `HeadlessTestRunner.Fase22.cs` | 51 | 1 | 10 | RunPhase22 |
| `HeadlessTestRunner.Fase23.cs` | 799 | 21 | 56 | Fase23_AgachadoContagio, Fase23_AnilloAtacante, Fase23_BordeRojoImpacto, Fase23_CartelSeleccionAbajoCentro, Fase23_CinematicaSaltoRapido, Fase23_CivilVisible |
| `HeadlessTestRunner.Fase25.cs` | 77 | 5 | 19 | RunPhase25, RunPhase25_1_ProgresoDeNiveles, RunPhase25_2_TutorialSimple, RunPhase25_3_RetiroDeCaidos, RunPhase25_4_UmbralDelBlindado |
| `HeadlessTestRunner.FaseC2.cs` | 184 | 1 | 34 | RunPhaseC2 |
| `HeadlessTestRunner.FaseG1.cs` | 83 | 0 | 11 | — |
| `HeadlessTestRunner.FaseH1.cs` | 49 | 0 | 12 | — |
| `HeadlessTestRunner.FaseH2.cs` | 32 | 0 | 8 | — |
| `HeadlessTestRunner.FaseI1.cs` | 45 | 0 | 12 | — |
| `HeadlessTestRunner.FasePM2.cs` | 321 | 1 | 46 | RunPhasePM2 |
| `HeadlessTestRunner.Fases13a17.cs` | 744 | 5 | 141 | RunPhase13, RunPhase14, RunPhase15, RunPhase16, RunPhase17 |
| `HeadlessTestRunner.Fases8a12.cs` | 1617 | 2 | 150 | RunPhase8, RunPhase9 |
| `HeadlessTestRunner.Guarda.cs` | 36 | 0 | 0 | — |
| `HeadlessTestRunner.MenuAjustes.cs` | 22 | 0 | 0 | — |
| `HeadlessTestRunner.cs` | 4392 | 7 | 123 | RunPhase1, RunPhase2, RunPhase3, RunPhase4, RunPhase5, RunPhase6 |

## Otras entradas de prueba

| Menu | Que hace |
|---|---|
| `Run All Tests Headless` | La suite entera. Sale con 0 si todo paso, 1 si algo fallo. |
| `Correr 100 iteraciones (flakiness y fugas de estado)` | Repite la suite 100 veces. Detecta estado estatico que sobrevive entre corridas. |
| `Benchmark de rendimiento` | Mide el costo por bloque de `Step` con carga creciente. |
| `Verificar equivalencia SpatialGrid` | Compara la grilla contra el barrido lineal original. |
| `Estres con carga realista (50+)` | Escenarios con 50 o mas unidades. |
| `Tutorial > Reproducir Tutorial Automatico` | El tutorial entero con gestos reales y capturas. |

## Fuera de la suite

| Herramienta | Que cubre |
|---|---|
| `Tools/Ci/verificar_estatico.py` | `.meta` faltantes, reglas de codigo, conteos de auditoria, escenas del build. Corre en cada push, sin licencia de Unity. |
| `Tools/Qa/qa_total.bat` | Corrida completa: suite + build + metricas + capturas en 7 resoluciones + tutorial automatico + todos los logs. |
| `Tools/Autoplay/autoplay.sh` | Solo el tutorial automatico, desde git-bash. |

## Archivos de logica sin una sola asercion (171)

> Un archivo de `Ai`, `Combat`, `Player`, `Vehicles`, `Core`, `Actors` o `Mision` sin ningun `Check`
> puede estar cubierto desde otro archivo — pero vale mirarlo.

- `Assets/_Project/Scripts/Actors/Soldier.cs`
- `Assets/_Project/Scripts/Actors/SoldierClasses.cs`
- `Assets/_Project/Scripts/Actors/SoldierLook.cs`
- `Assets/_Project/Scripts/Actors/SoldierMotor.cs`
- `Assets/_Project/Scripts/Ai/AiBrain.Cargas.cs`
- `Assets/_Project/Scripts/Ai/AiBrain.Disparo.cs`
- `Assets/_Project/Scripts/Ai/AiBrain.Goap.cs`
- `Assets/_Project/Scripts/Ai/AiBrain.Granadas.cs`
- `Assets/_Project/Scripts/Ai/AiBrain.Herido.cs`
- `Assets/_Project/Scripts/Ai/AiBrain.ImpactosContraParedes.cs`
- `Assets/_Project/Scripts/Ai/AiBrain.Influencia.cs`
- `Assets/_Project/Scripts/Ai/AiBrain.Navegacion.cs`
- `Assets/_Project/Scripts/Ai/AiBrain.Revivir.cs`
- `Assets/_Project/Scripts/Ai/AiBrain.Sentidos.cs`
- `Assets/_Project/Scripts/Ai/AiBrain.Separacion.cs`
- `Assets/_Project/Scripts/Ai/AiBrain.Tactica.cs`
- `Assets/_Project/Scripts/Ai/AiBrain.Vehiculos.cs`
- `Assets/_Project/Scripts/Ai/AiBrain.cs`
- `Assets/_Project/Scripts/Ai/AiState.cs`
- `Assets/_Project/Scripts/Ai/AjustesDeEscuadra.cs`
- `Assets/_Project/Scripts/Ai/Goap/AgenteGoap.cs`
- `Assets/_Project/Scripts/Ai/Goap/DemoGoap.cs`
- `Assets/_Project/Scripts/Ai/Goap/DominioDeSoldado.cs`
- `Assets/_Project/Scripts/Ai/Goap/GoapEnEscena.cs`
- `Assets/_Project/Scripts/Ai/Goap/Modos/ActivadorGoap.cs`
- `Assets/_Project/Scripts/Ai/Goap/Modos/Editor/ChecksCoherencia.GoapAceptacion.cs`
- `Assets/_Project/Scripts/Ai/Goap/Modos/Editor/ChecksCoherencia.GoapModos.cs`
- `Assets/_Project/Scripts/Ai/Goap/Modos/Editor/MedidaGoap.cs`
- `Assets/_Project/Scripts/Ai/Goap/Modos/InterruptorGoap.cs`
- `Assets/_Project/Scripts/Ai/Goap/Planificador.cs`
- `Assets/_Project/Scripts/Ai/Goap/ServicioGoap.cs`
- `Assets/_Project/Scripts/Ai/Goap/VisorGoap.cs`
- `Assets/_Project/Scripts/Ai/PathPreview.cs`
- `Assets/_Project/Scripts/Ai/VigilanteDeAtascos.cs`
- `Assets/_Project/Scripts/Ai/WorldSimulationDriver.cs`
- `Assets/_Project/Scripts/Combat/Bandos.cs`
- `Assets/_Project/Scripts/Combat/Granada.cs`
- `Assets/_Project/Scripts/Combat/Health.cs`
- `Assets/_Project/Scripts/Combat/HitboxCabeza.cs`
- `Assets/_Project/Scripts/Combat/IWeapon.cs`
- …y 131 mas
