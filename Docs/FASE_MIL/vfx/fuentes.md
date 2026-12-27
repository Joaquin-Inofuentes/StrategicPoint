# Fuentes externas para VFX por código

Consulta: 2026-12-27. Complementa `Docs/INVESTIGACION_REPOS.md`, que solo tenía fichas resumidas.

## Método y límites

- Clones `--depth 1` de solo lectura, con hooks desactivados, cada uno en un directorio nuevo del scratchpad. No se ejecutó ni instaló nada, y no se copió código al proyecto.
- Se leyó solo lo que dice la columna "Leído". El resto de cada repo (otras skills, scripts, demos) **no se auditó**: antes de usar cualquier otra parte hay que leerla.
- "Úsalo" aquí significa tomar la técnica. Ninguna skill se recomienda instalar tal cual.
- Las cifras de las fuentes son puntos de partida de sus autores, no medidas nuestras. No se probó nada en Unity.

## Leído y útil

| Fuente (commit) | Licencia | Leído | Qué sirve como técnica |
|---|---|---|---|
| [scenario-labs/skills](https://github.com/scenario-labs/skills) `bc9ed7a`, skill `scenario-unity-vfx` | MIT | `SKILL.md`, `references/critique.md`, `references/expert-notes.md`, `scripts/AgentKit/Vfx/VfxMeshes.cs` | **La más útil.** Rúbrica de legibilidad (forma primaria = radio de juego, escalera de brillo, prueba de multitud), mallas procedurales (anillo, arco, cono con alfa en los bordes), capas con una función cada una, presupuesto de sobredibujo. Recoge charlas de Keyser, Nordeus, Sirhaian, etc. (citas no verificadas por nosotros). |
| [MengTo/Skills](https://github.com/MengTo/Skills) `e822e1e` | MIT (raíz) | `create-game-vfx`, `game-vfx` (SKILL y referencias `contact`, `render`, `spells`), `fire-smoke-skill-vfx`, `lightning-energy-skill-vfx`, `game-dev-combat-skill-polish` (solo sus `SKILL.md`) | Es Three.js, pero las técnicas se portan: rayos por desplazamiento de punto medio con jerarquía de ramas y "sostener y apagar" en lugar de temblar; frente de fuego en mechones desiguales con huecos; el humo oscurece (no aditivo); contacto, fallo y bloqueo con señales distintas; límite de destellos. |
| [Apax1c/unity-gamedev-skills](https://github.com/Apax1c/unity-gamedev-skills) `3251e5a`, `unity-vfx` | Apache-2.0 (derivado, con NOTICE) | `SKILL.md`, `references/effect-recipes.md` | Recetas por capa (ráfaga, vida, velocidad, tamaño) para impacto, fogonazo y explosión; presupuestos; anticipación, impacto y disipación; "entrecerrar los ojos" para probar la forma. |
| [gamedev-skills/awesome-gamedev-agent-skills](https://github.com/gamedev-skills/awesome-gamedev-agent-skills) `2edd54a`, `game-feel` | Apache-2.0 | `SKILL.md`, `references/feedback-recipes.md` | Tres niveles de respuesta según importancia; sacudida por "trauma" al cuadrado; un solo dueño del hit-stop; máximo 3 destellos por segundo. Es disparo de efectos, no forma: queda fuera de las familias. |
| [Unity-Technologies/unity-agent-plugin](https://github.com/Unity-Technologies/unity-agent-plugin) `c2eab5c` | Unity Companion License | solo `craft-game-floors/references/vfx.md` y `game-feel.md` | Vida corta en eventos, nada aparece ni desaparece de golpe, legible a la distancia de cámara real, un solo acento brillante. El repo trae hooks y scripts que no se auditaron. El texto completo de la licencia es externo y no se abrió: no copiar. |
| [vuthelong/unity-csharp-skills](https://github.com/vuthelong/unity-csharp-skills) `4beee0f`, `unity-particle-system` | MIT | `SKILL.md`, `references/scripting.md` | Referencia de API de Shuriken (`Emit`, escalas, culling, pooling). Poco de diseño. Nuestro núcleo ya lo cubre. |
| [ViktorKornilov/RingMesh](https://github.com/ViktorKornilov/RingMesh) `2ef8d9e` | MIT declarada solo en el README (sin archivo LICENSE) | README y `OptiRingMesh.cs` | Anillo por ángulo y grosor. Aporta poco frente a `VfxMeshes.Ring`, y como `Mesh` propio sigue valiendo `CatalogoDeVista`. |

Para lo que ya figuraba en la investigación previa:

- `keijiro/VfxGraphAssets` (`5013c19`, Unlicense): leídos `LICENSE` y el inicio del README. Es para VFX Graph; no sirve a las familias actuales, que dibujan con `ILienzoFx` y se miden en CPU.
- `Nice-Wolf-Studio/unity-claude-skills` (`a149d3e`, MIT): leídas las primeras 150 líneas de `unity-lighting-vfx/SKILL.md`. Documentación general de Unity, sin criterios de calidad en esa parte.

## Descartado

| Fuente | Motivo |
|---|---|
| Citronetic/unity-claude-skill | Prohibido (carga ofuscada, ver investigación previa). No se abrió. |
| drawcall-ai/skills | El clon pidió credenciales; no se pudo leer. |
| Fichas de directorios (skills.sh, skillsdirectory, claudskills y similares: a5c-ai, akillness, lev-os, OpusGameLabs, etc.) | Solo vistas en resultados de búsqueda; ni licencia ni contenido leídos. |
| Instalar cualquiera de las skills leídas | Varias dependen de scripts, MCP o skills hermanas no auditados (Scenario pide además su MCP), o son de otro motor. Las reglas de abajo bastan. |
| Paquetes de Asset Store, Fab o Blender de pago que aparecieron al buscar | No son fuentes abiertas. |
| z4gon Ground Slash VFX | La licencia no consta en el resultado y no se abrió. |

No se encontró GPL/AGPL entre lo leído, ni código ofuscado en los archivos leídos.

## Reglas de calidad para nuestras familias

Ajustadas a `ILienzoFx` y a `guia_autor.md`. Los números son de partida; se cambian si la galería o el medidor dicen otra cosa.

1. **Primero el mensaje.** Cada ficha se puede decir en una frase (qué pasó, cuán fuerte, desde dónde). La dirección sale de `Normal` o del camino.
2. **La forma principal marca el área de juego.** En avisos y habilidades de área, el borde visible queda entre 0,85 y 1,2 veces el radio real. Chispas y brillo pueden salirse, pero tenues.
3. **Brillo según importancia.** Estados y ambiente por debajo de disparos, estos por debajo de explosiones y habilidades. Un solo acento brillante por efecto.
4. **Tres tiempos.** Anticipación (si el jugador debe reaccionar), impacto y disipación. El pico va en los primeros 50 ms del impacto y la disipación dura de 5 a 20 veces más.
5. **Vidas cortas.** Fogonazo 0,03-0,1 s; chispas 0,15-0,35 s; fuego 0,3-0,5 s; humo 1-2 s y empezando ~0,05 s tarde. Nada sigue pareciendo peligroso cuando el daño ya terminó.
6. **Capas con una sola función** (núcleo, calor, chispas o escombro, humo o polvo, marca). Si una capa tapa el objetivo, se achica o se quita antes de agregar otra.
7. **Contraste.** Un cuerpo no aditivo u oscuro bajo lo aditivo, para que se lea sobre fondo claro y oscuro. El humo nunca es aditivo.
8. **Forma antes que conteo.** Anillos, arcos, conos y columnas con `Malla`, `Figura` o `Cinta`; las partículas son el detalle. Varias capas grandes y suaves superpuestas cuestan más que cientos de chispas.
9. **Contraste de movimiento.** Elementos rápidos y lentos a la vez (al menos 3 a 1). Las chispas van rápidas, con gravedad y se apagan; el humo lento, sube y crece; la explosión arranca veloz y frena con `arrastre`.
10. **Aleatorio con jerarquía.** Variar tamaño, velocidad, vida y ángulo con `AzarFx`; tamaños desiguales (el mayor 2-3 veces el menor) y huecos. Los frentes uniformes se leen como peine o cortina.
11. **Nada aparece ni desaparece de golpe.** Partículas, cintas, mallas y sellos ya se desvanecen en `NucleoMil`; el autor cuida que los escalonados (`retardo`, `revelado`) no corten un efecto a medias. `Rayo` y `Luz` se revisan en la galería.
12. **Rayos con jerarquía.** Tronco grueso, ramas cada vez más finas y tenues; se sostiene la forma unos cuadros y se apaga. Una descarga principal por vez, no un estroboscopio.
13. **Marcas sobre la superficie.** Dos sellos según la normal: quemadura oscura grande y un núcleo caliente más chico que se va antes. Separar las bocanadas del punto de impacto a lo largo de la normal para que el suelo no las corte en línea recta.
14. **Probar en multitud y a distancia de cámara.** Disparar 20 copias a separación real: deben seguir contándose y sin mancha blanca. Capturar en el pico con la cámara de juego, sobre fondo claro y oscuro.
15. **Accesibilidad y contacto.** No más de 3 destellos grandes por segundo; el aviso nunca depende solo del color; impacto, bloqueo y fallo se ven distintos.
