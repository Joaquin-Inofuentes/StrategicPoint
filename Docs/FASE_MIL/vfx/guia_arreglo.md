# Guía de arreglo visual

Mirás tus atlas (`Docs/FASE_MIL/vfx/atlas_NNNN.jpg`; celda = id, cuadro en t = 40 % de la duración) y arreglás los efectos flojos:
casi invisibles o diminutos, mancha informe, no se lee como lo que dice su familia (`familias.md`), polígonos sólidos que parecen error.
Editás solo `Familia_*.cs` y `fichas/*.txt` de **las familias cuyo `-01` aparece en tus atlas** (la familia entera, aunque siga en otro atlas).

Causas típicas y arreglo:
- Fogonazo/llama que muere antes del 40 % porque el humo alarga la duración: alargar la vida de la llama o acortar el humo/sello, para que en t=40 % se vea lo principal.
- Partículas diminutas o pocas: más tamaño y cantidad (tope 400). Rayos/cintas finos: subir `Tamano`.
- Malla grande lisa (domo, cilindro, pirámide) que domina: achicarla, quitarla o reemplazarla por partículas.
- Las mallas y sellos se miden: si cambiás cosas, volvé a medir.

Reglas: las de `guia_autor.md`. Al terminar, `python3 Docs/FASE_MIL/vfx/herramientas/medir.py <tus familias tocadas>` debe dar 0 FALLA, 0 VARIANTE, 0 SOLO-DENSIDAD.
No lances Unity, no hagas git, no lances subagentes, no toques otros archivos (si el problema es de la base común, anotalo en tu respuesta).
Respondé en ≤6 líneas: cuántos efectos arreglaste y qué quedó.
