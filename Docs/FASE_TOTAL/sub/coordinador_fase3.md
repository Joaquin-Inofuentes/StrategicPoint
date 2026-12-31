# Fase 3 — coordinación (31/12)

Pedido: `Docs/PEDIDO_FASE_3.md`. Encargos: `Docs/FASE_TOTAL/sub/encargos/sub40.md` a `sub43.md`.

## Memoria del build de navegador (hallazgo y arreglo, 31/12 08:20 UTC)

**Qué pasaba.** En el navegador, antes de llegar al menú, la memoria del juego crecía en un segundo de 256 MB a 2.013 MB, con
el tope del build en 2.048 MB. Medido igual en los tres zips entregados (lista de 6, fase 2 y el ensayo de la fase 3). Viviendo
pegado al tope, cualquier carga pesada podía tirar `abort("OOM")`: en una corrida de hoy Sal Negra 1 cayó al cargar y en otra
idéntica no. En un celular real lo esperable es que ni arranque (no se probó en ninguno).

**Por qué.** Con un build con símbolos y un gancho en el crecimiento de memoria se ve la pila: `Resources.Load` de un material →
`Shader::VirtualRedirectTransfer` → `ShaderBinaryData::SetData` y `ShaderLab::SubProgram`. El sombreador Lit de URP lleva 62 MB
comprimidos de variantes (los sombreadores son 157 MB de los 448 MB de contenido) y, sin límite de bloques, Unity las expande
todas en memoria al cargar el primer material.

**Arreglo.** `BuildWeb.cs` pone para WebGL bloques de variantes de 4 MB y un máximo de 4 bloques expandidos a la vez
(`-bloquemb` y `-bloques` para probar otros valores); las variantes se expanden a medida que se usan. Solo cambia el build de
navegador; escritorio queda igual.

| Momento | Antes | Ahora |
|---|---|---|
| Menú inicial | 2.013 MB | 382 MB |
| Sal Negra 1 cargada y jugando | 2.047 MB (tope) | 749 MB |

Sin diferencias a la vista en menú, modos y Sal Negra 1. No medido: el costo en tiempo de expandir variantes en caliente
(tirones al ver un material por primera vez) ni el resto de los modos.
