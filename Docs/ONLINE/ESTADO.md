# Estado del modo online

**En curso.** Todavía no hay nada probado contra Photon.

| Parte | Estado |
|---|---|
| Photon Fusion 2.0.12 en Unity 6000.6 | compila; falta probar la conexión |
| Co-op de campaña (`Scripts/Red/Campana`) | compila; falta correrlo con dos procesos |
| Sal Negra y olas en red | probados antes en red simulada; falta probarlos sobre Photon |

Cómo se va a probar: `Tools/Online/probar_campana.sh` (procesos de verdad) y `Tools/Online/comparar_campana.py` (compara lo que vio cada uno).
