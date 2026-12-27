# Estado mil-geo (para retomar)
- Fase: F3 oleada 1 en curso (22 autores, 129 familias; reparto en reparto.md). F0, F1, F2 hechas.
- Último conteo medido en Unity: 29 distintos / 30 candidatos, 3 familias (piloto). Calidad en verde.
- Próximo paso: cuando terminen los autores → `meta.py`, `banco/banco.sh` (todo), compilar con `Tools/Linux/unity_cola.sh mil_geo_tN -nographics -executeMethod SP.EditorTools.ChecksCoherencia.CorrerTodos -coh MIL-GEO -escribirConteo`,
  atlas (`XVFB=1 ... SP.EditorTools.AtlasMilGeo.Generar -quit` + `armar_atlas.py`), enviar atlas, commit y push.
- Después: oleada de reposición hasta ≥1000; integración (`SP.EditorTools.EscenasMilGeo.Construir`, prueba MIL-GEO-INTEGRACION); porton.
- Familias en cuarentena: ninguna.
- Desvío del plan: las mallas se generan como datos puros (no se llama a `MallaProcedural`) para poder verificarlas sin Editor; se reutilizan `KitDeAmbiente.Solido` y la regla de materiales compartidos.
