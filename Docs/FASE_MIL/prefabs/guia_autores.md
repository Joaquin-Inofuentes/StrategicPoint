# Guía del autor de familias (Fase Mil · Prefabs)

Raíz: `/home/user/StrategicPoint`. Una **familia** = una clase C# + un archivo de fichas. Cada fila de fichas es una pieza distinta.

## Archivos que escribís (y ningún otro)
- `Assets/_Project/Scripts/Mil/Prefabs/Vista/Familias/Familia_<NombreEnPascal>.cs` → `namespace SP.Mil.Piezas.Vista`, `[FamiliaMil("<nombre_exacto_de_familias.md>", "<grupo>")] public sealed class Familia_X : IFamiliaDePieza`.
- `Assets/_Project/Resources/Mil/Prefabs/fichas/<nombre_exacto>.txt`.
No escribas `.meta`, no hagas git, **no lances Unity**, no edites archivos compartidos (si te falta una primitiva, armala con un método privado en tu clase).

## Antes de empezar, leé
1. `Vista/ConstructorDePieza.cs` (TODA la API: Caja, Cilindro, Cono, Tubo, Revolucion, Esfera, Cupula, Barra, Cable, Anillo, Perfil, Planta, Frente, Casco, Cuna, Rueda, Torreta, grupos animados) y `Vista/Plano.cs` (enum `Mat`, `Mov`, `Eje`).
2. Un ejemplo de tu clase: `Familia_Pistolas.cs` (arma), `Familia_Todoterrenos.cs` (vehículo), `Familia_Palancas.cs` (interactuable), con sus `fichas/*.txt`.
3. La sección "Guía de modelado para autores" de `Docs/FASE_MIL/prefabs/fuentes.md`.

## Reglas de código
- Solo `using UnityEngine;` y `using SP.Mil.Piezas.Modelo;` (`using System;` si hace falta). Solo podés usar `Vector2`, `Vector3`, `Quaternion.Euler/AngleAxis`, `Mathf` (el previsualizador no tiene nada más). Nada de `Random`, `Time`, `GameObject`, `Mesh`, físicas. Azar determinista: `c.Rango(a,b)`.
- Metros. **+Z = frente, +Y = arriba, +X = derecha.** La base se apoya sola en y=0. Tamaño mayor entre 0,08 y 25 m.
- Colores: enum `Mat` (todo va en un solo material; usá los que quieras). `Mat.Acento` = color de `C:paleta` de la ficha: usalo en la superficie principal para que varíe el color.
- Colisión: máximo 3 cajas (`c.Colision`); si no ponés ninguna, se calcula una.

## Fichas
Primera línea `@clase=Arma|Vehiculo|Interactuable|Destructible|Objetivo|Desplegable` (la de tu bloque en `familias.md`). Después, por fila:
`<familia>-<nn>|semilla|E:k=v;...|D:k=v;...|C:paleta=<Mat>;nombre=<Nombre propio en castellano>|etiqueta1,etiqueta2`
- **E** = estructura (módulos, conteos, variantes de forma o de comportamiento). **D** = dimensiones y números de juego. **C** = color y nombre. Números con punto decimal.
- 9 filas por familia (mínimo 8, máximo 15). Cada fila debe diferir de TODAS las demás en **al menos un parámetro E que cambie de verdad la forma**: cambiar solo color, escala o un número no cuenta. Pensá 4–7 parámetros E con varias opciones cada uno (piezas que aparecen, desaparecen o cambian de tipo), y que cada opción se note en silueta.
- Nombres evocadores y propios; nada de marcas ni modelos reales.

### Datos de juego obligatorios (en D o E)
- **Arma**: `dano, cadencia (s entre disparos), cargador, recarga, alcance, modo` (`semi|auto|rafaga|cerrojo|bomba|carga|melee|arrojar|mina`); opcionales `perdigones, dispersion (grados), radio (explosión), velocidad (multiplicador 0.05–2), gravedad`. melee: alcance 1–3.5; arrojar: velocidad 0.05–0.12, gravedad 9.8, radio; mina: radio, alcance = radio.
- **Vehiculo**: `vida, velmax, aceleracion, giro, asientos (1–4), traccion (ruedas|oruga|aire|agua)`, `armas` (`ninguna|canon|metralleta|ambas`), aéreos `vuelo` (altura m); si tiene arma: `dano, radio, cadencia` opcionales. Armado ⇒ usar `c.Torreta(...)` (cañón) o `c.Torreta(..., true)` (metralleta), dibujar dentro de `c.En(pivote, ...)` y `c.En(cano, ...)` y llamar `c.Boca(...)`. Con `ambas`, las dos torretas (ojo: los dos grupos del caño no pueden llamarse igual; para la metralleta en ese caso creá los grupos con `c.NuevoGrupo`). Ponelos asientos con `c.Asiento`. Ruedas con `c.Rueda("nombre_unico", ...)`; orugas: ruedas internas + banda (Perfil) a cada lado; rotores/hélices: `c.NuevoGrupo(n, centro, Mov.Giro, eje, vueltasPorSegundo)`.
- **Interactuable/Objetivo/Destructible/Desplegable**: `accion` (verbo), `estados` (2–6), `efecto` (`ninguno|senal|luz|vida|municion|explosion|trampa|captura|curar_zona`), en D: `texto` en C (`texto=Abrir_puerta`, sin espacios), y según el caso `usos, vida, cantidad, radio, rol` (`Medic|Assault|Sniper|Flanker`). Que el estado se VEA: usá grupos `Mov.Rota` (grados, eje, pivote en la bisagra), `Mov.Desliza` (metros, eje), `Mov.Muestra`, `Mov.Oculta`, `Mov.Dano` (restos visibles al romperse). Desplegable armado (torretas): además todos los datos de arma, grupos `TurretPivot` (usá `c.Torreta`) y `c.Boca`.

## Presupuesto de triángulos (lo verifica la prueba)
Arma 300–2500 · Vehículo 1500–8000 · Interactuable/Objetivo/Destructible/Desplegable 150–1500 · con etiqueta `estructura` en la fila: 500–6000.

## Calidad visual (lo que más importa)
Silueta clara y reconocible; proporciones creíbles algo exageradas; forma primaria + detalle secundario; usá biseles (`bisel` en Caja, `estrecho` en Perfil), revoluciones, barras y cascos, no solo cajas; nada flotando sin unión; 3–6 colores por pieza con contraste; partes móviles en su propio grupo.

## Ciclo obligatorio (por familia)
```
Assets/_Project/Scripts/Mil/Prefabs/Herramientas~/previsualizar.sh --familias <a,b> --detalle --png /tmp/claude-0/s/714069301007/scratchpad/prev_<tu_bloque>.png
```
Compila sin Unity, informa distintos/variantes/fallas y dibuja cada pieza (vista 3/4, perfil y frente). **Abrí el PNG con Read y miralo**: corregí lo que flote, quede deforme, se vea como una caja sin gracia o no se entienda qué es. Iterá hasta: 0 fallas, 0 variantes y todas las piezas reconocibles. El sistema descarta por silueta+profundidad en 3 vistas (IoU > 0,85) y comportamiento: si hay variante, cambiá la FORMA (no el número).

## Respuesta final (corta)
Por familia: nombre, cuántas filas, distintas/fallas según el previsualizador, y lo que no quedó bien (dicho con franqueza).
