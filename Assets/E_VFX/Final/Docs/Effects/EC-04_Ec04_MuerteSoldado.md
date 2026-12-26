# EC-04 · Muerte de soldado (N° 23, complejo)

**Qué es.** "Impacto, caída, sangre, charco y disolución del cuerpo." La muerte completa de un soldado, armada con cinco
efectos atómicos sobre el mismo ciclo de vida del dominio (`VitalsModel` + `SoldierLifecycleModel`), más una capa
propia: las **poses** del maniquí (golpe, desplome, tendido).

| Momento | Hecho del dominio | Qué se ve | Efecto |
|---|---|---|---|
| Bala que no mata | `DamageApplied`, `SoldierStateChanged(Hit)` | salpicadura, mancha que chorrea en el pecho y en la pared de atrás, el torso se sacude | PS-04, SH-OP-04, pose |
| Bala letal | `EntityDied`, `SoldierStateChanged(Falling)` | salpicadura, más sangre en el pecho, se desploma hacia donde iba la bala, el contorno rojo se apaga | PS-04, SH-OP-04, pose, SH-EL-01 |
| Tendido | `SoldierStateChanged(Dead)` | charco que crece bajo el cuerpo y se seca | SH-TR-04, pose |
| Disolución | `SoldierStateChanged(Dissolving)` | el cuerpo se deshace desde la cabeza con borde incandescente | SH-EL-03 |
| Retirado | `SoldierStateChanged(Gone)` + `EntityDespawned` | no queda cuerpo; el charco seco sigue | SH-EL-03, SH-TR-04 |

## Archivos

| Capa | Archivo |
|---|---|
| Controller | `Controller/Effects/Ec04_MuerteSoldado/Ec04_MuerteSoldadoController.cs` |
| Vista | `View/Effects/Ec04_MuerteSoldado/Ec04_MuerteSoldadoView.cs` (poses; `ITargetedView`) y `MannequinRig.cs` (articulaciones; clase serializable, no MonoBehaviour) |
| Config | `Config/View/Effects/Ec04_MuerteSoldadoViewConfig.cs` y `Ec04_SoldierPoseSet.cs` (`Ec04_JointPose`, `Ec04_SoldierPoseSet`, `Ec04_PoseMath`) |
| Instalador | `Composition/Installers/Effects/Ec04_MuerteSoldadoInstaller.cs` (Order 100) |
| Escenario | `Showcase/Scenarios/Ec04_MuerteSoldadoScenario.cs` y `...ScenarioAsset.cs` |
| Grafos | `Editor/GraphBuilders/Effects/Ec04_MuerteSoldadoGraphs.cs` (sin grafos propios: `graphs: []`) |
| Assets | `Editor/AssetBuilders/Effects/Ec04_MuerteSoldadoAssets.cs` (Order 200) |
| Tests | `Tests/EditMode/Effects/Ec04_MuerteSoldadoTests.cs` (14), `Tests/PlayMode/Effects/Ec04_MuerteSoldadoPlayTests.cs` (8) |

Assets generados: `Data/ViewConfigs/Ec04_MuerteSoldadoViewConfig.asset`, `Data/Installers/Effects/Ec04_MuerteSoldadoInstaller.asset`,
`Data/Installers/Effects/Ec04_MuerteSoldado_ShTr04.asset` (copia: el charco crece en 3 s),
`Data/Installers/Effects/Ec04_MuerteSoldado_ShEl03.asset` (copia: disolución en la dirección de la muerte),
`Data/Scenarios/Ec04_MuerteSoldadoScenario.asset`, `Prefabs/Views/Ec04_MuerteSoldadoView.prefab` y la estación.

## Composición

Por cada atómico, el builder instancia su vista reutilizable con `StationBuilder.ViewPrefab` y la dirige con
`StationBuilder.AddTargets` (que registra el override en la instancia de prefab), e instala su instalador por ruta:

| Atómico | Vista (prefab) | Objetivos | Instalador |
|---|---|---|---|
| PS-04 (A6) | `Prefabs/Views/Ps04_SalpicaduraSangreView.prefab`, apoyada en el piso | — | `Data/Installers/Effects/Ps04_SalpicaduraSangreInstaller.asset` |
| SH-OP-04 | `Prefabs/Views/ShOp04_SangreEscurridaView.prefab` | A, B, pared | `Data/Installers/Effects/ShOp04_SangreEscurridaInstaller.asset` |
| SH-TR-04 | `Prefabs/Views/ShTr04_CharcoSangreView.prefab` | — (pool de decals) | copia `Ec04_MuerteSoldado_ShTr04.asset` |
| SH-EL-03 | `Prefabs/Views/ShEl03_DisolucionView.prefab` | A, B | copia `Ec04_MuerteSoldado_ShEl03.asset` |
| SH-EL-01 (A8) | `Prefabs/Views/ShEl01_OutlineView.prefab` | A, B | `Data/Installers/Effects/ShEl01_OutlineInstaller.asset` |

PS-04 y SH-EL-01 se cargan como `GameObject` / `InstallerAsset` (sin nombrar clases de otros agentes); si faltan, el
builder avisa y arma la estación sin ellos. Modelos: `Vitals`, `SoldierLifecycle` (ajustes por defecto = la línea de
tiempo de EC-04) y `Outline`. Los maniquíes usan `Materials/SH-EL-03_Soldado.mat` (uniforme + capa de sangre +
disolución) y la pared `Materials/SH-OP-04_Pared.mat`.

**Orden.** El `ScopeBuilder` ordena por Order y después por clave: "Ec04_MuerteSoldado" (100) se suscribe antes que
"ShEl03_Disolucion", "ShOp04_SangreEscurrida" y "ShTr04_CharcoSangre", así la pose de un estado sale antes que el
charco o la disolución del mismo estado. La sangre del impacto sale con `DamageApplied`, antes que la pose del golpe
(que llega por el hecho encolado del ciclo de vida, regla B2 del bus). El test `Sequence_DeathOrder` fija la secuencia.

## Controller

`Ec04_MuerteSoldadoController`: cada `SoldierStateChanged` (con id) → `SoldierPoseCue(id, estado, dirección, segundos
del estado, causa)`. No guarda estado.

## Vista de poses

`Ec04_MuerteSoldadoView` (`CueViewBehaviour` + `ITargetedView`). Por objetivo resuelve un `MannequinRig` (la raíz en los
pies y las diez articulaciones por nombre, como las arma `ShOp04_SangreEscurridaAssets.BuildMannequin`), guarda el
reposo y aplica, con `Context.Clock`:
- **Hit**: pulso de 0,3 s (sube en el primer 25 %) de la pose de golpe + inclinación de 12° hacia donde empuja la bala;
  **Alive**: termina el pulso y vuelve al reposo.
- **Falling**: vuelco de 90° alrededor de los pies, acelerado (`t²`), hacia la dirección horizontal de la bala
  (eje `up × dirección`), mientras pasa de la pose de golpe a la de caído; la raíz sube 0,11 m (media profundidad del
  torso) para apoyar la espalda.
- **Dead / Dissolving / Gone**: tendido con la pose de caído (brazos abiertos 60°, cabeza girada 25°, piernas flojas) y
  un rebote de 4° en 0,35 s al tocar el piso.
- Causa **fuego**: sube `_Quemado` del material SH-EL-03 de 0 a 1 en `BurnSeconds` (1,5 s).
- `ResetCue`/`OnUnbind`: vuelve al reposo y limpia sus propiedades.

## Escenario y estación (arena, 12 s, interactiva)

Enemigo A (contorno rojo) de pie a 0,4 m del centro, de frente; detrás, a 2,9 m, un panel de pared. Aliado B (contorno
verde) atrás a la izquierda, algo girado (lejos de la ficha, lección L10). Cámara a 4 m, en leve picada.
- 0,5: alta de A (Enemy) y B (Ally) y registro de sus contornos.
- 1,2: bala de 30 al pecho de A, recta hacia la pared: salpicadura, sangre en el pecho y en la pared, golpe.
- 2,2: bala letal de 80 hacia abajo y atrás (toca el piso antes que la pared): se desploma 2,2-3,1 hacia la pared, se
  apaga el contorno rojo; 3,1 tendido y el charco crece hasta 6,1 y se seca; 6,5-9,5 se disuelve desde la cabeza; 9,5
  retirado.
- Interacción (E/clic): bala de 35 al próximo soldado vivo (A si sigue vivo, si no B: tres balas lo matan y repite la
  muerte completa con el aliado).

## Cómo verlo

Showcase → estación EC-04 (arena). Captura en 7,5 s: A tendido de espaldas hacia la pared, con la mancha del pecho
secándose, recortándose desde la cabeza con borde naranja (Disolución ≈ 0,21); debajo, el charco grande ya marrón con
aureola; en la pared, la mancha con chorros ya seca; manchas de salpicadura en el piso; B de pie con contorno verde.

## Cumplimiento de la consigna

- **Compuesto** de PS-04 (partículas VFX), SH-OP-04, SH-TR-04, SH-EL-03 (Shader Graph) y SH-EL-01 (render feature), con
  una capa propia (poses) y el dominio compartido; **interacción** (E/clic) del jugador; todo dinámico por código.
- Los checks de grafos (vértices, trigonometría, operaciones vectoriales, subgraphs, notas, nombres) se miden en los
  grafos de los atómicos compuestos (ver "Pedidos al INT" del LISTO por la declaración NA del seed).
- Tests: `Sequence_DeathOrder` (orden de toda la muerte), `Poses_InterpolateWithoutSnapping`, el charco bajo el cuerpo
  y la disolución en la dirección de la muerte, la interacción, y los PlayTests de la vista de poses.

## Desvíos (decididos)

- La capa de sangre del pecho está en espacio objeto: al quedar tendido, los chorros siguen el eje del cuerpo (hacia
  los pies), no la gravedad.
- La pose no tiene animación de "Hit" en la muerte (el ciclo de vida pasa directo a Falling); el desplome arranca con
  el pulso del golpe.
