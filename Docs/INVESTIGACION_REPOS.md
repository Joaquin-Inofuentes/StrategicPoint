# Investigación de repositorios, skills y plugins

Fecha de consulta: 2026-12-27. Proyecto: Unity 6000.6.2f1, URP 17.6.0. Total revisado: 52 repositorios.

## Método y límites

- Cada ficha se leyó con WebFetch (resumen automático de la página de GitHub) y la fecha del último commit sale de `commits.atom`. No se clonó, instaló ni ejecutó nada.
- "Licencia" es la que declara la página; no se abrió el texto completo de cada LICENSE. Antes de incorporar código, leer el archivo.
- "Compatibilidad" es solo lo que consta en la página. "Sí" no significa probado en 6000.6 por nosotros.
- No se verificó: compilación, rendimiento, issues abiertos en detalle ni dependencias transitivas.
- Las recomendaciones son criterio propio a partir de esas fichas.


## Skills de Claude, plugins y MCP

| # | Repositorio | Qué aporta | Licencia (según la página) | Último commit | Unity 6 | Recomendación |
|---|---|---|---|---|---|---|
| 1 | [Unity-Technologies/unity-agent-plugin](https://github.com/Unity-Technologies/unity-agent-plugin) | Plugin oficial de Unity (skills, unity-cli) para agentes | Unity Companion License | 2026-12-18 | Sí: Unity 6+ | USAR |
| 2 | [CoplayDev/unity-mcp](https://github.com/CoplayDev/unity-mcp) | Puente MCP entre agentes y el Editor | MIT | 2026-12-27 (v10.4.0) | Sí: 2021.3 a 6.x | USAR (si no hay ya otro puente) |
| 3 | [IvanMurzak/Unity-MCP](https://github.com/IvanMurzak/Unity-MCP) | Skills, herramientas MCP y CLI; también en builds | Apache-2.0; dependencias RQL y Code-Exec en PolyForm Shield 1.0.0 | 2026-12-27 | Sí: CI incluye 6000.6 | Referencia (alternativa; revisar PolyForm) |
| 4 | [CoderGamester/mcp-unity](https://github.com/CoderGamester/mcp-unity) | Servidor MCP para el Editor | MIT | 2026-10-11 | Sí: Unity 6+ | Referencia (no tener dos MCP) |
| 5 | [Nice-Wolf-Studio/unity-claude-skills](https://github.com/Nice-Wolf-Studio/unity-claude-skills) | Skills de documentación Unity (la ficha dice 20 y el README 35) | MIT | 2026-09-15 | Sí: 6000.3 LTS | Referencia |
| 6 | [Citronetic/unity-claude-skill](https://github.com/Citronetic/unity-claude-skill) | Skill con 16 temas de Unity | MIT | 2026-08-27 | Sí: 6000.x | DESCARTAR: seguridad (ver nota 1) |
| 7 | [Besty0728/Unity-Skills](https://github.com/Besty0728/Unity-Skills) | Automatización del Editor por REST mediante skills | MIT (fuente CJK incluida: OFL 1.1) | 2026-12-26 | Sí: 2022.3+/Unity 6 | Referencia |
| 8 | [Ghost---Shadow/claude-unity-gamedev-workflow](https://github.com/Ghost---Shadow/claude-unity-gamedev-workflow) | Flujo con agentes: cola de tests y capturas, playtest | MIT | 2026-12-25 | No consta; el README avisa que el C# de editor no se compiló en proyecto limpio; 0 estrellas | Referencia (ideas para auditoría) |
| 9 | [Jeffallan/claude-skills](https://github.com/Jeffallan/claude-skills) | 71 skills generales; en la portada no se ve ninguna de juegos | MIT | 2026-12-20 | No aplica | DESCARTAR |

## GOAP, IA de utilidad, comportamiento y navegación

| # | Repositorio | Qué aporta | Licencia (según la página) | Último commit | Unity 6 | Recomendación |
|---|---|---|---|---|---|---|
| 10 | [crashkonijn/GOAP](https://github.com/crashkonijn/GOAP) | GOAP multihilo para Unity | Apache-2.0 | 2026-10-21 | No consta (2022.2; confirmado 2021.3) | USAR tras prueba en 6000.6 |
| 11 | [luxkun/ReGoap](https://github.com/luxkun/ReGoap) | GOAP genérico en C# con ejemplos Unity | Apache-2.0 | 2026-04-21 | No consta | Referencia |
| 12 | [igiagkiozis/CrystalAI](https://github.com/igiagkiozis/CrystalAI) | IA de utilidad en C# | MIT | 2021-07-15 | No consta | Referencia (base para utilidad/director) |
| 13 | [active-logic/activelogic-cs](https://github.com/active-logic/activelogic-cs) | Árboles de comportamiento en C# | AGPL-3.0 | 2026-03-13 | No consta | DESCARTAR (copyleft) |
| 14 | [thekiwicoder0/UnityBehaviourTreeEditor](https://github.com/thekiwicoder0/UnityBehaviourTreeEditor) | Editor visual de árboles de comportamiento (UIToolkit) | MIT | 2026-05-14 | No consta (mínimo 2023.2) | Referencia |
| 15 | [ikpil/DotRecast](https://github.com/ikpil/DotRecast) | Recast/Detour en C# (navmesh, multitudes) | Zlib | 2026-10-03 | No consta | Referencia (usar solo si AI Navigation no alcanza) |
| 16 | [Unity-Technologies/ml-agents](https://github.com/Unity-Technologies/ml-agents) | Aprendizaje por refuerzo e imitación | Apache-2.0 | 2026-10-29 | No consta en la portada | Referencia (no para enemigos base) |

## RTS, MOBA y multijugador

| # | Repositorio | Qué aporta | Licencia (según la página) | Último commit | Unity 6 | Recomendación |
|---|---|---|---|---|---|---|
| 17 | [Chilly5/OpenEmpires](https://github.com/Chilly5/OpenEmpires) | RTS tipo Age of Empires, lockstep determinista, relay en Rust | MIT | 2026-08-24 | Sí: 6000.3.9f1, URP | Referencia (su red no es Fusion) |
| 18 | [nefrob/unity-rts](https://github.com/nefrob/unity-rts) | RTS simple de curso | No declarada en la página | 2021-03-18 | No (2020.1.3f1) | DESCARTAR |
| 19 | [yasgamesdev/MOBA_CSharp_Unity](https://github.com/yasgamesdev/MOBA_CSharp_Unity) | Framework MOBA cliente-servidor | MIT | 2019-03-06 | No (2018.3.4f1) | Referencia (diseño de torres, minions) |
| 20 | [OpenRA/OpenRA](https://github.com/OpenRA/OpenRA) | Motor RTS en C#: órdenes, pathfinding, IA de escaramuza | GPL-3.0 o posterior | 2026-12-20 | No es Unity | Referencia sin copiar código (GPL) |
| 21 | [pippinmole/Headless-Fusion-Example](https://github.com/pippinmole/Headless-Fusion-Example) | Build headless con Photon Fusion | MIT | 2022-01-20 | No consta (tampoco versión de Fusion) | DESCARTAR (antiguo) |
| 22 | [edgegap/netcode-sample-photon-fusion-2](https://github.com/edgegap/netcode-sample-photon-fusion-2) | Servidor headless Fusion 2 (ejemplo Asteroids) | No declarada en la página | 2026-12-17 | Sí: 6000.0+ | Referencia |

## Clima, VFX y shaders

| # | Repositorio | Qué aporta | Licencia (según la página) | Último commit | Unity 6 | Recomendación |
|---|---|---|---|---|---|---|
| 23 | [Habrador/Unity-Tornado-Simulator](https://github.com/Habrador/Unity-Tornado-Simulator) | Tornado que interactúa con entorno y nubes | MIT | 2021-11-29 | No (el autor indica 2020 LTS) | Referencia (portar física de fuerzas) |
| 24 | [daniel-ilett/rain-urp](https://github.com/daniel-ilett/rain-urp) | Charcos de lluvia en Shader Graph | MIT | 2020-05-18 | No (2019.3, URP 7.1.8) | Referencia |
| 25 | [oculus-samples/Unity-NorthStar](https://github.com/oculus-samples/Unity-NorthStar) | Barco, océano y efectos de clima (demo VR) | MIT en la mayoría; terceros con licencia propia | 2026-12-22 | Sí: 6000.3.13f1+ | Referencia |
| 26 | [keijiro/Smrvfx](https://github.com/keijiro/Smrvfx) | Muestreo de mallas animadas en VFX Graph | Unlicense | 2022-10-12 | No consta (2021.2, URP 12) | Referencia |
| 27 | [keijiro/VfxGraphAssets](https://github.com/keijiro/VfxGraphAssets) | Subgrafos y utilidades para VFX Graph (URP y HDRP) | Unlicense | 2025-12-04 | Sí: Unity 6 | USAR |
| 28 | [mob-sakai/ParticleEffectForUGUI](https://github.com/mob-sakai/ParticleEffectForUGUI) | Partículas dentro de la UI (uGUI) | MIT | 2026-12-02 (4.15.1) | No consta (2018.3+) | USAR si la UI es uGUI |
| 29 | [Cyanilux/URP_ShaderCodeTemplates](https://github.com/Cyanilux/URP_ShaderCodeTemplates) | Plantillas HLSL para URP | CC0 1.0 | 2023-09-24 | No (URP 10, 2020.3) | Referencia |
| 30 | [ColinLeung-NiloCat/UnityURPToonLitShaderExample](https://github.com/ColinLeung-NiloCat/UnityURPToonLitShaderExample) | Ejemplo de shader toon lit URP | MIT | 2026-07-02 | No consta | Referencia |

## Trenes, splines y vehículos

| # | Repositorio | Qué aporta | Licencia (según la página) | Último commit | Unity 6 | Recomendación |
|---|---|---|---|---|---|---|
| 31 | [SebLague/Path-Creator](https://github.com/SebLague/Path-Creator) | Creación de caminos Bezier | MIT | 2024-01-12 | No consta | Referencia (preferir com.unity.splines) |
| 32 | [SGTADMAN/RailGrind](https://github.com/SGTADMAN/RailGrind) | Demo de deslizarse por rieles con Unity Splines | No declarada en la página | 2023-12-01 | No consta | DESCARTAR (sin licencia) |
| 33 | [wave-harmonic/crest](https://github.com/wave-harmonic/crest) | Agua y flotabilidad | MIT | 2026-12-10 | 2022.3.62f3+; este repo es para Built-in, URP se vende aparte | DESCARTAR para este proyecto URP |
| 34 | [Unity-Technologies/BoatAttack](https://github.com/Unity-Technologies/BoatAttack) | Demo URP de carreras de lanchas (flotabilidad, agua) | No verificada (remite a LICENSE.md) | 2025-10-23 | No (README: 2019.3) | Referencia |
| 35 | [ehsanwwe/unity-helicopter-controller-kit](https://github.com/ehsanwwe/unity-helicopter-controller-kit) | Física aerodinámica de helicóptero | Apache-2.0 | 2024-02-01 | No consta | Referencia |
| 36 | [suncube/Base-Helicopter-Controller](https://github.com/suncube/Base-Helicopter-Controller) | Controlador básico de helicóptero | MIT | 2020-05-06 | No consta | Referencia |
| 37 | [adrenak/Tork](https://github.com/adrenak/Tork) | Física arcade de vehículos (no específica de moto) | MIT | 2020-09-30 | No consta | Referencia |
| 38 | [mbaske/ml-motorcycles](https://github.com/mbaske/ml-motorcycles) | Carreras de motos con ML-Agents | MIT | 2021-03-14 | No consta | Referencia (control de inclinación) |

## Animación procedural, generación procedural y narrativa

| # | Repositorio | Qué aporta | Licencia (según la página) | Último commit | Unity 6 | Recomendación |
|---|---|---|---|---|---|---|
| 39 | [Sopiro/Unity-Procedural-Animation](https://github.com/Sopiro/Unity-Procedural-Animation) | Animación procedural con IK | MIT | 2022-12-08 | No consta | Referencia |
| 40 | [PhilS94/Unity-Procedural-IK-Wall-Walking-Spider](https://github.com/PhilS94/Unity-Procedural-IK-Wall-Walking-Spider) | Araña trepadora con IK (enemigo nuevo) | Sin licencia abierta; prohíbe sublicenciar o vender copias; remite a Asset Store | 2024-03-16 | No consta | Referencia sin copiar código |
| 41 | [marian42/wavefunctioncollapse](https://github.com/marian42/wavefunctioncollapse) | Ciudad infinita con WFC 3D | MIT | 2021-03-28 | No consta | Referencia |
| 42 | [BorisTheBrave/DeBroglie](https://github.com/BorisTheBrave/DeBroglie) | Librería WFC en C# (2D, hex, voxels 3D) con restricciones | MIT | 2025-12-21 | No consta (no menciona Unity) | USAR para niveles, tras prueba |
| 43 | [OndrejNepozitek/Edgar-Unity](https://github.com/OndrejNepozitek/Edgar-Unity) | Mazmorras por grafos, solo 2D | MIT en la ficha, pero sus términos prohíben redistribuir o revender | 2026-07-30 | No consta (2018.4+) | DESCARTAR (2D) |
| 44 | [Syomus/ProceduralToolkit](https://github.com/Syomus/ProceduralToolkit) | Mallas y utilidades procedurales | MIT | 2026-11-23 | Sí: requiere 6.6+ | USAR (variantes de enemigos y props) |
| 45 | [YarnSpinnerTool/YarnSpinner-Unity](https://github.com/YarnSpinnerTool/YarnSpinner-Unity) | Diálogos ramificados para historia | MIT | 2026-12-17 | No consta en la portada | USAR |
| 46 | [inkle/ink-unity-integration](https://github.com/inkle/ink-unity-integration) | Narrativa con el lenguaje ink | MIT | 2026-07-08 | No consta (2.0: 2022.3+) | Referencia (elegir uno: Yarn o ink) |
| 47 | [Unity-Technologies/com.unity.cinemachine](https://github.com/Unity-Technologies/com.unity.cinemachine) | Cámaras para cinemáticas (instalar desde Package Manager, con Timeline) | No verificada en la página | 2026-12-17 | No consta en la página | USAR (verificar licencia del paquete) |

## Pruebas, rendimiento y auditoría

| # | Repositorio | Qué aporta | Licencia (según la página) | Último commit | Unity 6 | Recomendación |
|---|---|---|---|---|---|---|
| 48 | [game-ci/unity-test-runner](https://github.com/game-ci/unity-test-runner) | GitHub Action para tests de Unity | MIT | 2026-12-25 | No consta | USAR si se monta CI (requiere licencia Unity en CI) |
| 49 | [nowsprinting/test-helper](https://github.com/nowsprinting/test-helper) | Atributos y comparadores para Unity Test Framework, capturas | MIT | 2026-12-13 | No consta (2019 LTS+) | USAR |
| 50 | [microsoft/Microsoft.Unity.Analyzers](https://github.com/microsoft/Microsoft.Unity.Analyzers) | Analizadores Roslyn específicos de Unity | MIT | 2026-12-17 | No consta | USAR |
| 51 | [AirtestProject/Poco](https://github.com/AirtestProject/Poco) | Automatización por inspección de UI | Apache-2.0 | 2024-01-08 | No consta | DESCARTAR (poco actual) |
| 52 | [Tayx94/graphy](https://github.com/Tayx94/graphy) | Monitor de FPS y memoria en juego | MIT | 2026-08-28 | No consta (2022.3+) | USAR (datos para logs de auditoría) |

## Notas

1. **Seguridad, Citronetic/unity-claude-skill:** el [último commit](https://github.com/Citronetic/unity-claude-skill/commit/main) dice retirar un "injected eval/atob loader payload" (código ofuscado) de `scripts/browser-test.mjs`. No instalar; una copia o fork anterior a ese commit podría conservarlo.
2. **Skills y MCP en general:** ejecutan instrucciones o código con acceso al proyecto. Revisar el contenido y fijar un commit antes de instalar cualquiera.
3. **Huecos:** no se encontró librería abierta mantenida de director de dificultad adaptativa (conviene hacerlo propio sobre IA de utilidad), ni controlador de moto mantenido para Unity 6, ni sistema de tren con vagones (hacerlo con `com.unity.splines`, paquete no evaluado aquí).
4. **Photon Fusion 2:** los ejemplos oficiales se distribuyen desde la documentación, no como repositorios de la tabla. [BR200](https://doc.photonengine.com/fusion/current/game-samples/br200/overview) (battle royale, hasta 200 jugadores) sirve de referencia; su licencia y versión de Unity no constan en esa página.

## Top 8

1. **Unity-Technologies/unity-agent-plugin**: oficial, Unity 6+, activo.
2. **crashkonijn/GOAP**: base para el GOAP; probar primero en 6000.6.
3. **CoplayDev/unity-mcp**: control del Editor para pruebas y auditoría (solo si aporta sobre lo ya usado).
4. **microsoft/Microsoft.Unity.Analyzers**: auditoría estática con poco costo.
5. **nowsprinting/test-helper**: pruebas automáticas y capturas.
6. **Syomus/ProceduralToolkit**: declara requerir 6.6+, encaja con el proyecto.
7. **keijiro/VfxGraphAssets**: VFX para URP y Unity 6.
8. **YarnSpinnerTool/YarnSpinner-Unity**: historia con actores y capítulos.
