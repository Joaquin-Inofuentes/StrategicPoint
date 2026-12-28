# sub20 · Operación / Nivel 2 y Dominio

Rama `claude/sub20-operacion-dominio`. Las medidas son de un contenedor Linux sin GPU (OpenGL por software), Unity 6000.6.2f1.

## 1. Nivel 2, fase Resistir (A01 punto 3)

El piloto `-bot n2` del video no está versionado. Se armó uno propio (`S/Operacion/Editor/PartidaDeResistir.cs`): da órdenes de movimiento, "aprieta E" en la terminal y el helicóptero, usa modo dios (mide flujo, no equilibrio).

**Causa real encontrada.** `AiBrain` calculaba la altura del `NavMeshAgent` sobre los pies con `col.bounds`, que la física actualiza recién en su paso siguiente. Tras un rescate (teletransporte entre pisos) quedaba `baseOffset` de 7,3 a 13,8 m (31 casos en una partida): la ruta partía del piso de abajo, el aliado se trababa y se lo volvía a teletransportar (28 reapariciones en una partida; 1 después del arreglo).

**Segunda causa.** Los soldados que bajan por cuerda se creaban en el aire: `Failed to create agent` (9 a 13 por partida; 0 después).

**Estado de "se completa sin salto".** El piloto terminó la fase hasta `VICTORIA` en varias corridas, pero **no de forma fiable**: en otras se atasca en las escaleras (tramo sin ruta) o disparando contra un escudero. Esos atascos son en parte del piloto; no se probó con un jugador humano. No hay una serie con tasa medida tras el último cambio del piloto.

**Sin corregir (hallazgo).** `AiBrain.AdvanceTo` da una orden por cumplida midiendo solo la distancia en el plano: un destino en el piso de arriba, casi encima del soldado, "llega" sin subir. No se cambió porque muchos llamadores pasan destinos con `y = 0` sobre terreno elevado.

## 2. Dominio (A01 punto 5)

Herramienta: `S/Dominio/Editor/SerieDeDominio.cs` (N partidas seguidas, IA real, piloto `PilotoDeDominio`).

**Trabas.** La ruta era completa, pero había un vehículo o torreta en el medio (el NavMesh no los conocía) y la infantería empujaba hasta rendirse. Ahora recortan la malla mientras están quietos. Además, el operador de torreta está en `Quieto` a propósito y avisaba "destino bloqueado": ya no avisa.

**Equilibrio (Cruce de Caminos, MEDIO).** Con el arreglo de navegación y el desafío original (`VidaDelRival` 1,4) el piloto ganó **3 de 10** (antes del arreglo: 0 de 2). Se probó bajar a 1,3 y se **deshizo** (queda 1,4): la muestra era chica y la medición de sub01 con otro piloto da 50 %. Falta comparar los dos pilotos con 30 partidas. Ciudadela Bruma sin medir.

**Medida sobre coord-total integrada (MEDIO, preferencias de fábrica, semillas 1000–1019, sin cámaras, GOAP encendido, adaptativa apagada).**

| Mapa | Piloto gana | Cambios de equilibrio |
|---|---|---|
| Cruce de Caminos | **8/20 (40 %)**, IC95 aprox. 22–61 % | ninguno: ya está en la banda 35–65 % |
| Ciudadela Bruma | **11/20 (55 %)**, IC95 aprox. 34–74 % | ninguno |

No se midieron FÁCIL ni DIFÍCIL. Las partidas no se repiten con la misma semilla, así que una tanda de 20 solo distingue diferencias grandes.

## 3. Luces

El aviso solo existe con tope de 32 (OpenGL y móvil; con Direct3D el tope es 256). `S/Operacion/PresupuestoDeLuces.cs` apaga las sobrantes solo mientras dibuja cada cámara y las devuelve al terminar. Con gráficos: 0 avisos en los 8 niveles (antes avisaban el Nivel 1, la Operación y el Nivel 4). No se compararon capturas antes/después.

## Archivos compartidos o ajenos tocados

| Archivo | Qué | Por qué |
|---|---|---|
| `S/Ai/AiBrain.cs` | `AlturaDelPivote` (desde el transform) | causa de las trabas en la mansión |
| `S/Ai/AiBrain.Navegacion.cs` | una condición `!Quieto` en el aviso | aviso falso de "destino bloqueado" |

## Pendiente

- Serie de Resistir con tasa de éxito.
- Recorte del NavMesh: medir el costo en cuadros.
