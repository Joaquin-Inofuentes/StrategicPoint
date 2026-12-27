# Estado mil-geo (para retomar)
- Fase: F3 y F5 integración hechas; en curso revisión visual (11 revisores, revision.md).
- Último conteo medido en Unity: 1337 distintos / 1342 candidatos, 132 familias, calidad en verde; MIL-GEO-INTEGRACION en verde.
- Próximo paso: cuando terminen los revisores → meta.py, banco, `unity_cola.sh ... -coh MIL-GEO -escribirConteo`, escenas, atlas (borrar atlas_orden.txt si cambió mucho), porton.sh, commit, push, reenviar atlas cambiados.
- Familias en cuarentena: ninguna.
- Desvío del plan: las mallas se generan como datos puros (no se llama a `MallaProcedural`) para poder verificarlas sin Editor; se reutilizan `KitDeAmbiente.Solido` y la regla de materiales compartidos.
