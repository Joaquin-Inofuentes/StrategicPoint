# Guía del autor de familias VFX

Sos autor de un lote (`Docs/FASE_MIL/vfx/lotes/lote_NN.txt`, una familia por línea: nombre | grupo | rasgo). Escribís **solo**, por familia:
`Assets/_Project/Scripts/Mil/Vfx/Vista/Familias/Familia_<Nombre>.cs` y `Assets/_Project/Resources/Mil/Vfx/fichas/<nombre>.txt`
(los `.meta` los pone el integrador). No toques nada más, no lances Unity, no hagas git.

## Leé primero
- `Vista/FamiliaFx.cs` (base, patrones, caminos, qué hace cada tipo de paso), `Vista/CatalogoDeVista.cs` (capas, texturas, mallas), `Vista/PaletaFx.cs` (claves de color), `Modelo/FxModelo.cs` (PasoFx, ParamsFx).
- Ejemplos: `Vista/Familias/Familia_ImpactoMetal.cs`, `Familia_Hongo.cs`, `Familia_RunaDeArea.cs` y sus fichas.
(rutas bajo `Assets/_Project/Scripts/Mil/Vfx/`)

## Reglas
- Clase `[FamiliaMil("nombre","Grupo")] public sealed class Familia_<Nombre> : FamiliaFx` en `namespace SP.Mil.Fx.Vista`.
- 10 fichas por familia (nunca más de 15). Fila: `nombre-NN|semilla|E:k=v;…|D:k=v;…|C:k=v;…|etiqueta,etiqueta`. Decimales con punto.
- `E` = estructural (conteos, patrón, lados, módulos presentes, camino, malla). `D` = medidas continuas. `C` = color. Cada ficha difiere en ≥1 valor `E` de las demás de su familia.
- Cada ficha tiene que ser distinta **a la vista, en forma o movimiento**, no solo en color, escala o densidad. El medidor borra color y escala. Variá patrón, disposición, camino, tiempos (retardos, pulsos), alturas, qué módulos aparecen. Que cada una tenga sentido como efecto (nombrable: "rebote rasante", "triple venteo"), no ruido.
- Calidad artística: capas coherentes con el material (humo con Humo/Niebla, chispas con Chispa/Raya...), un núcleo + secundarios, tiempos creíbles (impacto < 1.5 s). Cada familia debe verse propia frente a las otras ~140: usá mallas, sellos, cintas, rayos y, si hace falta, redefiní `Repartir()` o `Camino()` para una coreografía única (se valora).
- Topes: ≤400 partículas por efecto, ≤1 `Luz`, brillo (`Brillo`) ≤3 de tamaño, duración ≤12 s.
- Solo código administrado: prohibido `Quaternion`, `Mathf.PerlinNoise`, `UnityEngine.Random`, `Physics`, objetos de escena, estado estático mutable, `SP.Combat/Vehicles/Player/Ai`. Determinista: usá `AzarFx` recibido.

## Medir (obligatorio antes de entregar)
`python3 Docs/FASE_MIL/vfx/herramientas/medir.py fam1 fam2 …` (segundos; compara contra todo el catálogo).
Objetivo: cada familia con **0 FALLA, 0 VARIANTE y 0 SOLO-DENSIDAD**, 10 distintos. Iterá hasta lograrlo (si una fila no sale, cambiala por otra idea). Si el error de compilación es de un archivo ajeno, se excluye solo; reintentá.

## Entrega
Respondé en ≤6 líneas: familias hechas, distintos por familia según medir.py, y cualquier problema.
