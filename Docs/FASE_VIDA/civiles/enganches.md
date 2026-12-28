# Enganches fuera de la carpeta propia

Un solo archivo existente editado: `Operacion/CivilesDeAmbiente.cs`, que ahora se registra en `CivilesDeAmbiente.Actual` (para compartir el tope de activos sin búsquedas globales de escena).

| Qué | Cómo se conecta |
|---|---|
| Disparos | `SentidosCiviles` se suscribe a `ShotFiredEvent` al cargar (RuntimeInitializeOnLoadMethod) |
| Granadas | se suscribe a `GrenadeExplodedEvent`: daño a 5 m y alarma |
| Balas | se suscribe a `Projectile.ImpactoEnEscenario`: la cápsula del civil frena la bala y recibe 34 de daño |
| Niveles | `GenteDeNivel` escucha `sceneLoaded` en SC_Operacion, SC_Gameplay y SC_Nivel3 (interruptor `GenteDeNivel.Activa`) |
| Pruebas | `partial class ChecksCoherencia` en la carpeta propia (`VIDA-CIV-*`) |
| Play | `HerramientasCiviles.Play` / `PlayNivel` (no se tocó `Assets/ZzGrabador`) |

Consecuencias a saber: la cápsula de un civil cuenta como obstáculo para `NavService.BlocksMovement` (los soldados lo rodean y no disparan a través).

sub25: encendidos de fábrica en Operación y Nivel 1, con opción en Contenido. Ver `Docs/FASE_TOTAL/sub/sub25.md`.
