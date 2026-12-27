# Fuentes B: skills, plugins y guías para modelado de entorno

Relevado el 2026-12-27. Clones `--depth 1` en `/tmp/claude-0/s/209134053932/scratchpad/repos_b/` (carpeta temporal).
No se ejecutó ni instaló nada. Solo se leyó texto (md, json, LICENSE, listados de archivos).
No se hizo una auditoría completa de cada repo: lo no listado en "Leído" no está revisado.
No se usó `Citronetic/unity-claude-skill`.

## 1. Resumen (10 líneas)

1. Las mejores fuentes son MengTo/skills (edificios, silueta, distancia), scottstts (capas de lejanía, roca, vegetación) y arjun988 (kits, grillas, composición).
2. Para fortificaciones, illuminus5/fantasy-castle-kit (MIT, assets CC0) da un catálogo de piezas con sockets; es castillo de fantasía, no militar.
3. Regla base: identificar la función del edificio por la silueta, con los carteles ocultos.
4. Construir base, pisos y coronamiento como masas separadas; un rasgo de silueta por uso.
5. De lejos conservar perfil de techo, bandas de piso y patrón de ventanas; el nivel lejano es el mismo objeto con menos estructura.
6. Elegir LOD por tamaño proyectado en píxeles, no por metros fijos.
7. Orden de trabajo: bloqueo a escala real, kit mínimo, piezas héroe, vestido.
8. Kit: una sola grilla, pivotes consistentes, prueba de cuarto cerrado, L y T sin huecos.
9. Huecos: no encontré catálogo serio de búnkeres/fortificación militar, puerto, industria pesada ni ruinas.
10. Las cifras (polígonos, medidas, distancias) son heurísticas de cada autor, sin verificar; validarlas en nuestro motor y cámara.

## 2. Fuentes aprovechadas

| Repo / URL | Commit | Licencia | Leído | Qué se aprovecha |
|---|---|---|---|---|
| https://github.com/MengTo/skills | e822e1e038c94172ed35ecf986c81249795bb7a8 | MIT | `3d-modular-buildings`, `3d-harbour-water` (inicio), `build-japanese-driving-towns` (inicio), `build-ultra-realistic-game-interiors` (inicio) | Silueta por función, vanos, distancia, pueblo portuario, interiores |
| https://github.com/scottstts/Artistic-3D-Environment-Three.js-Agent-Skills | 700a8b696616775f59b72464cde611eff8143a0b | MIT | `env-world-completion` (+ distance-layers), rock, species-archetypes, plant-structure, vegetation-lod; inicio de ornament y geometry-construction | Capas de distancia, tipos de roca y planta, LOD, defectos de construcción |
| https://github.com/arjun988/blender-skills | a681018a9acf664e9e0d3a23f4581aa7e774fae0 | MIT | `environment-artist` (+ composition, modular-kits); referencias cortas de set-dressing, vegetation, prop, shooter, stealth, mundos | Grillas, roles de pieza, medidas, composición, grupos narrativos |
| https://github.com/illuminus5/fantasy-castle-kit | 8fdd54706c452af1dcdad51a47b381a87935d432 | MIT (código); CC0 (`export/`, `docs/`) | README (inicio), ids de `export/catalog.json` | Catálogo de fortificación y sistema de sockets; GLB reutilizables (no revisados) |
| https://github.com/SaifMHAlrefay/environments-worldbuilding | 22514c05a0c3764b74b0a28e5b6355a2850c6841 | MIT | `SKILL.md` (parte), modular-kits, foliage-scattering, procedural-cities | Lista de kit, jerarquía urbana, reglas de dispersión |
| https://github.com/ericrisco/rsc-harness | 2a1b254929d998ca7168b47c260bec3db804c0ec | MIT | `level-design/references/guidance-and-readability`, `blockout-to-art` | Guiado visual, hitos, proceso de greybox |
| https://github.com/omer-metin/skills-for-antigravity | e8dcf4e8737921a10088bd5c9eb65e81f74c051f | Apache-2.0 | `environment-art/SKILL.md`, parte de `patterns.md` y `sharp_edges.md` | Jerarquía de assets, prueba de entrecerrar los ojos, exceso de detalle |
| https://github.com/EL4CTEO/blender-skills | d26a1324ab74b5e1b952b1f7d5e776231d3aae8e | MIT | `blender-environment-kits/SKILL.md` | Criterios de control de kit y dispersión (solo la idea; scripts no ejecutados) |
| https://github.com/bytecauldron/awesome-level-design | 40262f7e78fc68c7a6bfd0fc5673d2cbb6da5ff6 | CC0-1.0 | Líneas del README sobre nivel, entorno y urbano | Índice de lecturas externas (no leídas) |

## 3. Criterios de diseño

### Silueta y lectura a distancia
- Cada edificio tiene un trabajo y un recorrido hasta la puerta (MengTo). Ejemplos: terminal de ferry (desembarco, fila techada, techo visible desde el agua), depósito de carga (gálibo de camión, cara de carga), estación repetidora (acceso de servicio, antena reconocible).
- Un rasgo de silueta por uso: techo de cerchas, penthouse mecánico escalonado, mástil de señales (MengTo).
- Geometría para lo que se lee por perfil o sombra (escaleras, líneas de techo, vanos, riostras, alféizares salientes); textura para el grano fino (MengTo).
- Cuatro capas orientativas: cerca hasta ~100 m, media 1-2 km, lejana 10-30 km, horizonte. Edificio medio: misma masa con ornamento en normales. Lejano: masa con vanos y techos. Horizonte: silueta con caras iluminada y en sombra (scottstts). Las escalas son de mundo abierto; ajustar a nuestro mapa.
- Las transiciones de LOD deben igualar color, cobertura y sombreado (scottstts).
- Un hito grande y distinto por zona, visible desde los puntos de decisión (ericrisco).
- El ojo va a movimiento, luz, contraste, saturación, lo distinto y lo enmarcado; reservar un color de acento para lo interactivo (ericrisco).
- Prueba de entrecerrar los ojos o desenfocar: si no aparece un foco, quitar detalle (omer-metin).

### Kits modulares
- Una grilla por kit, sin mezclar. Arjun988 propone interiores 2 o 4 m (sub-grilla 0.5), fachadas 4 m (1), calles 4 m de carril, props 0.5.
- Pivote en esquina o borde sobre la grilla, orientación frontal consistente, probar rotaciones de 90 grados (SaifMH, arjun988). La convención de ejes depende del motor.
- Lista de kit: muro liso, ventana, puerta, esquina interior y exterior, piso/techo, escalera, baranda, columna, borde de techo, molduras, piezas de transición, decals (SaifMH).
- Kit mínimo antes de héroes: 2 muros, 2 esquinas, marco de puerta, 1-2 ventanas, piso, techo (arjun988).
- Validación: cuarto cerrado, pasillo en L, cruce en T, sin huecos (arjun988). Aplicar transformaciones y revisar densidad de texel (EL4CTEO).
- Variación sin geometría única: color de vértice, parámetros de material, decals, rotación; romper la línea del cielo con piezas únicas.
- Vano paramétrico: cantidad = redondeo((ancho - 2*margen) / vano objetivo), mínimo 1; puertas y servicios ocupan vanos enteros (MengTo).
- Jerarquía de assets (omer-metin): héroe 5%, único 15%, modular 50%, vestido 30%.

### Composición y vestido
- Grande, medio, chico; dejar zonas de descanso (SaifMH).
- Primer plano enmarca, plano medio es el juego, fondo es silueta de bajo detalle (arjun988).
- Densidad: héroe intencional, camino despejado, media distancia en grupos de apoyo, fondo con siluetas escasas (arjun988).
- Grupo narrativo: un hecho, 3 a 7 props, 1-2 marcas de desgaste, y parar (arjun988).
- Escala: puerta ~2.1 m, persona ~1.75 m, auto ~4.5 m, piso residencial 3.0-3.3 m, oficina 3.6-4.2 m (SaifMH).

### Defectos a rechazar (scottstts)
Cajas y cilindros en lugar de formas diseñadas; piezas flotantes o que no llegan a su apoyo; caras faltantes; interpenetraciones visibles; facetado en superficies lisas; detalle agregado solo por densidad.

## 4. Catálogo de tipos de objetos (solo lo que dicen las fuentes)

| Categoría | Tipos | Fuente |
|---|---|---|
| Fortificación | Muro: recto, unión (esquina/T/cruz/extremo), remate en torreta, ventana, portón, roto. Torre: base, piso, almenas, techo cónico, rota. Torreón (keep) y su techo, escalera, puente; escombro, estandarte, pozo | illuminus5 |
| Urbano | Red vial, manzanas, parcelas; torre, podio, villa, casco antiguo; luminarias, carteles, árboles, autos; frente comercial, línea de tranvía, cine, templo | SaifMH, MengTo |
| Industrial | Naves, tanques, cañerías, cercos, grúas | SaifMH |
| Puerto | Terminal de ferry, muelle, pilotes, carteles sobre el muelle, botes, grúas, portón numerado, rejas de desagüe, huellas de rodado | MengTo |
| Interiores | Techo 2.4-3.5 m, puerta 2.1 x 0.9, antepecho 0.9, pasillo jugable 1.5 mín.; luz práctica visible; objeto apoyado en el piso; segundo ambiente visible por la puerta | arjun988, MengTo |
| Vegetación | Latifoliada redonda o columnar, florida, conífera, pino, ciprés, palmera, arbusto, topiario, enredadera, mata de pasto, cultivo | scottstts |
| Rocas | Caliza (bloques), granito (redondeada), arenisca (estratos), basalto (columnas), pizarra (láminas). Acantilado: masa, repisas, detalle, talud (~35 grados), material a 3 escalas | scottstts |
| Ruinas / guerra | Muro roto, torre rota, escombro; barricadas, daño, pintura descascarada; refugios de lona, óxido, vehículos emparchados | illuminus5, arjun988 |
| Props de equipamiento | Manija, soporte, bulón, panel, caño, rejilla, interruptor, etiqueta, pata, bisagra | arjun988 |

Vegetación (dispersión): agrupar grande, mediana y chica; distancia mínima tipo Poisson; escala +-10-30% y rotación; densidad por pendiente, altura y distancia a agua o camino; escombro al pie de pendientes (SaifMH).

## 5. Huecos (no cubiertos por lo leído)

- Fortificación militar moderna o histórica (búnker, casamata, baluarte, trinchera, alambrada, torre de guardia).
- Puerto funcional (tipos de grúa, contenedores, bolardos, defensas, diques) e industria pesada.
- Tipología de ruinas por modo de colapso.
- Lectura a distancia con cámara cenital o de estrategia: `genre-strategy-sim` de arjun988 solo la menciona.

## 6. Descartados

| Repo | Licencia | Motivo |
|---|---|---|
| https://github.com/op7418/guizang-game-skill | AGPL-3.0 (API) | AGPL; no clonado |
| https://github.com/LumosLab-Innovation/3D-lab-skills | GPL-3.0 (API) | GPL; no clonado |
| ComposioHQ/, travisvn/, BehiSecc/awesome-claude-skills | sin licencia detectada (API) | Sin licencia; no clonados |
| hesreallyhim/awesome-claude-code | NOASSERTION (API) | Licencia no estándar; no clonado |
| lorenzopapa2/game-development-orchestrator, brockmartin/roblox-game-skill | sin licencia detectada (API) | Sin licencia; no clonados |
| https://github.com/scenario-labs/skills (bc9ed7a71311681cbcf59a9ee1cef03bdf9adbc2) | MIT | Orientado a su plataforma; solo búsqueda por palabras en `blender-blockout/levels.md` |
| https://github.com/Donchitos/Claude-Code-Game-Studios (abc0de79d6ceb0b5d7aa693945849b3937afbe6a) | MIT | Organización de estudio; solo búsqueda por palabras, sin catálogo visible |
| https://github.com/gamedev-skills/awesome-gamedev-agent-skills (2edd54a2af7234030770e862b155057df79988be) | Apache-2.0 | Métricas de recorrido; solo búsqueda por palabras |
| https://github.com/fcsouza/agent-skills (05eb43e2db1db6294bd735144eb3592e77d8c1b3) | MIT | Diseño de misión y espacio, poco modelado; solo búsqueda por palabras |
| https://github.com/edhahn/agent-skills (ffc6fc4bf1408bc3cac522916bb58e603f39ab45) | MIT | Específico de UE5; solo búsqueda por palabras |
| https://github.com/vitorjogos972-ctrl/unreal-game-development-skills (bcbe1e124fd0e54208dea628784b4de49d8099e3) | MIT | Unreal y personajes; solo búsqueda por palabras |
| https://github.com/anthropics/claude-plugins-community (d384e89be45cda3353221d11b877b9b2c869d7b6) | Apache-2.0 | Marketplace; solo filtro de nombres, sin plugin de entorno evidente (`worldjen` no revisado) |
| https://github.com/wshobson/agents (6bd882757248cbe78282d8625b61fec169bf3045) | MIT | Solo listado de plugins; `game-development` no revisado |
| radiatoryang/level-design-book | desconocida | El clon falló; el libro web (book.leveldesignbook.com) no se leyó y su licencia no se verificó |
