# Pendientes del modo RTS

Estado: modo en `Assets/_Project/Scripts/Rts/`, escena `SC_RTS`, entrada en el menu. Partidas automaticas IA contra IA con ganador en los dos mapas (VALLE PARTIDO, 337 s; CANTERA ROJA, 446 s; gana AZUL), antes de los ultimos ajustes.

## Sin verificar
- La partida automatica salio con codigo 1: en el mapa 0 fallaron "recuadro selecciona los 4 obreros (3)" y "la unidad avanza"; en el mapa 1, "los obreros entregan recursos (0)" y "la unidad avanza". Se ajusto la prueba (espera de la entrega, llegar a la meta cuenta como avanzar) y no se volvio a correr.
- Mirar capturas nuevas tras los ajustes: rombo y anillos de vehiculos, casco y mochila de obreros, posicion de los botones de ordenes, fondo del panel del menu.
- COH-ZOM-01 fallaba por `RtsAuto` y `RtsControles`; corregido con `RelojDeJuego`, sin re-correr. COH-RTS-01..05 en verde.
- Suite de pruebas: no se llego a correr.

## Fallas de coherencia vistas que no son del RTS
COH-AMB-06, COH-AMB-07, COH-BES-12, COH-CTF-04 (corrida `rts_coh`).

## Como correr
`XVFB=1 Tools/Linux/unity_cola.sh rts_auto -executeMethod SP.EditorTools.BuilderRts.Jugar -rtsauto <carpeta> -rtsmapa 0 -rtsmenu` (sin `-quit`).

## Ideas sin hacer
- Balance entre dificultades: solo se probo DIFICIL contra NORMAL y NORMAL contra NORMAL; FACIL sin probar.
- Controles con raton y teclado reales sin probar a mano (la prueba usa la misma API).
