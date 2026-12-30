# Pendientes del modo RTS

Estado: modo en `Assets/_Project/Scripts/Rts/`, escena `SC_RTS`, entrada en el menu. Partidas automaticas IA contra IA con ganador en los dos mapas (VALLE PARTIDO, 337 s; CANTERA ROJA, 446 s; gana AZUL), antes de los ultimos ajustes.

## Verificado por sub15 (codigo final de `claude/sub15-rts`)
- Partida automatica en los dos mapas con codigo 0; raton y teclado virtuales 33/33 en cada mapa (`-rtsentrada`).
- Coherencia completa 263 OK, 2 fallas de la linea base (COH-AMB-06, COH-BES-12). COH-ZOM-01 y COH-RTS-01..06 en verde.
- Suite: las mismas 4 fallas de higiene de la linea base.
- Balance IA contra IA, 28 partidas (2 mapas x 2 semillas): NORMAL gana a FACIL 8/8, DIFICIL a NORMAL 7/8, DIFICIL a FACIL 8/8;
  espejo NORMAL: rojo 3, azul 1. Duran de 323 s a 1800 s (tope; se decide por puntos).

## Sin verificar o pendiente
- Ninguna persona lo jugo: no hay medicion de dificultad contra un jugador.
- Espejos: no son 50/50 en una semilla dada (FACIL contra FACIL dio azul 4/4 antes del ultimo cambio de IA); con Asalto en Valle
  Partido queda una ventaja roja en el duelo aislado.
- Algunas partidas llegan al tope de 30 minutos (DIFICIL contra DIFICIL, o por puntos con NORMAL o FACIL).

## Como correr
`XVFB=1 Tools/Linux/unity_cola.sh rts_auto -executeMethod SP.EditorTools.BuilderRts.Jugar -rtsauto <carpeta> -rtsmapa 0 -rtsmenu` (sin `-quit`).

## A04-02 abierto
Con la base c60403a0 el azul gana 32 de 40 espejos NORMAL con GOAP (IC95 65-90 %). Las cifras de balance de arriba son anteriores. Detalle en `sub/sub15.md`.
