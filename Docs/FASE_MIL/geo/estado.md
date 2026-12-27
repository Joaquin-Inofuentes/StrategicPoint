# Estado mil-geo (para retomar)
- Fase: CERRADA. F0–F5 hechas.
- Último conteo medido en Unity: 1338 distintos / 1342 candidatos, 4 variantes, 0 fallan, 132 familias. Las 13 pruebas MIL-GEO en verde.
- Portón (con LFS descargado): 0 errores CS, suite OK, coherencia 380/0, ChecksTotal 84/0. Queda marcado "repositorio sucio" porque las pruebas
  reescriben Assets/_Project/Prefabs/P_Soldier_Base.prefab (campo CuerpoDeGoap, ajeno a Mil); se restauró y no se commiteó.
- En un contenedor nuevo correr `git lfs pull` antes de cualquier prueba.
- Familias en cuarentena: ninguna.
- Desvío del plan: las mallas se generan como datos puros (no se llama a `MallaProcedural`) para poder verificarlas sin Editor; se reutilizan `KitDeAmbiente.Solido` y la regla de materiales compartidos.
