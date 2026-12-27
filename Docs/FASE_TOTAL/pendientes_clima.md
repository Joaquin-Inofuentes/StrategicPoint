# Pendientes: mecanicas de ambiente (agente clima)

Hecho (Assets/_Project/Scripts/Ambiente): Tornado, Huracan, TrenPeligroso y HelicopteroDeAtaque (componentes colocables), desvio de SP.Combat.Projectile,
niveles Amb_Vias y Amb_Temporal, boton CATASTROFES en el menu.

## Pruebas (ultima corrida)
- COH-AMB-01 a 05: pasan.
- COH-AMB-06 (ganar Amb_Vias): FALLA. COH-AMB-07 (ganar Amb_Temporal): FALLA.
- Causa vista: en la prueba las balas del jugador atravesaban a los saqueadores (642 tiros, 0 aciertos; Physics.Raycast no daba con su CharacterController,
  motivo sin confirmar). Se agrego una prueba de caja a mano (NivelAmbiente.EnemigoEnElTramo): compila, NO se volvio a correr.
- El bot ademas soltaba la E al empujarlo el viento (arreglado; el temporal llego a la defensa, a 8 s del final).
- En las vias el bot espera quieto al descubierto antes de la primera via y lo matan helicoptero y saqueadores: probablemente haya que moverlo o ajustar dano.

## Sin hacer / sin probar
- Sin capturas ni revision visual (shaders del embudo y del haz, VFX, HUD, tren, helicoptero).
  Correr: Tools/Linux/unity_cola.sh amb -executeMethod SP.EditorTools.BuilderAmbiente.JugarVias -ambauto <carpeta> (y JugarTemporal), con XVFB=1 y sin -quit.
- Sin correr la suite completa ni la coherencia completa; sin probar el boton del menu (posicion) ni jugar con teclado/mando.
- El viento no desvia los disparos instantaneos del modo zombi (solo Projectile y las balas de la demo).
