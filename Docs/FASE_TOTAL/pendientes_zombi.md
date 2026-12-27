# Sal Negra: pendientes vistos al grabar el video (2026-12-27)

Video armado con `Docs/FASE_COHERENCIA/video/cortes_zombi.tsv`. Los 7 capitulos terminan con el lider automatico; 7 olas en la estacion.

- El video se grabo antes del arreglo b2d52b86 (carteles de una cara y linterna de cerca): se ven "BOVEDA DE PLANOS" y
  "PELIGRO: CABLES EN EL AGUA" en espejo (tambien el cartel de la estacion en la supervivencia) y discos blancos cuando la linterna pega de cerca. El arreglo paso compilacion, pero
  no se reviso en el player: falta recompilar y regrabar capitulos 3, 4 y 5.
- La salmuera del Odre (y la ceguera en olas) tapa unos 6 s casi toda la pantalla de blanco (`HudZombi.Ceguera`, alfa 0,82);
  el texto del HUD casi no se lee. Es mecanica, pero en video parece pantalla quemada (capitulos 4 y 7).
- Capitulo 6: el objetivo del Mojon ocupa dos lineas y queda pegado al borde de arriba.
- Carteles grandes de cerca salen cortados ("ANT" en el capitulo 6, "MANUAL" en el 7, "RADIO" en la estacion).
- `COH-ZOM-01` falla por `Scripts/Rts/RtsAuto.cs` y `RtsControles.cs` (escriben el reloj). No es del modo zombi.
- En la misma corrida tambien fallan COH-AMB-06, COH-AMB-07, COH-BES-12, COH-CTF-04 y COH-MOBA-02 (otros modos; habia cambios
  sin commitear de otras sesiones en el arbol).
