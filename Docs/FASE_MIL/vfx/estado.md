# Estado MIL-VFX: CERRADO (27/12, 15:56 ART)
- 1373 distintos (1371 con la regla estricta por forma), 1374 candidatos, 1 variante, 0 fallan, 138 familias, 0 en cuarentena.
- `MIL-VFX-*` en verde. Portón `milvfx3`: suite OK, 377 de coherencia y 84 totales sin fallas. Antes de correrlo: `git lfs pull`. La corrida modifica `P_Soldier_Base.prefab` (campo `CuerpoDeGoap`): revertir.
- Usar: `FxMil.Lanzar(id, punto, normal)`; galería `Assets/_Project/Scenes/Mil/SC_GaleriaMilFx.unity`; 36 eventos con `-vfxmil` o PlayerPrefs `vfx.mil=1` (apagado por defecto).
- Sin verificar: galería y eventos en modo juego; rendimiento en una partida real; revisión visual exhaustiva de los atlas finales.
