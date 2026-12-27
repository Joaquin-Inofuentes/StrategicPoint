# Pendientes del MOBA (Tres Sendas)

## Hecho
- Codigo en `Assets/_Project/Scripts/Moba/` (simulacion sin Unity scene, bots, HUD, vista, boton del menu, COH-MOBA-01..06).
- Escena `Assets/_Project/Scenes/Moba/SC_Moba.unity` en la build (`BuilderMoba.Construir`).
- Compila en sombra.

## Sin hacer o sin probar
- **La partida automatica en Play nunca llego a correr** (`XVFB=1 Tools/Linux/unity_cola.sh moba_auto -executeMethod SP.EditorTools.BuilderMoba.Jugar -mobaauto <carpeta>`).
  No hay capturas: la vista, el HUD, la tienda, el minimapa, la pantalla de fin y el boton del menu no se vieron nunca.
- Coherencia COH-MOBA: unica corrida con 01, 03, 04, 05 y 06 en OK y 02 en FALLA (muro sobre el carril central y torres no espejadas).
  Se corrigio despues y **no se volvio a correr** (ni 03/04 tras los ultimos cambios de orden de la simulacion).
- Coherencia global y suite completa: no se corrieron con el MOBA.
- Equilibrio por bando (arnes fuera de Unity, 30 partidas normal contra normal): con equipos identicos 15/15; con equipos distintos
  Aurora gano solo 5 de 30. No esta explicado (puede ser composicion/puesto o un sesgo restante).
- Dificil contra facil gana 8/8 de cada lado (medido antes de los ultimos cambios); dificil contra normal no quedo claramente superior (2/8).
- Sin niebla de guerra; las habilidades suben de rango solas (no las elige el jugador); sin voces ni musica propias; mando sin probar.
