# Dificultad adaptativa (S/Adaptativa)
Qué hace: estima cada 10 s cómo le va al jugador (vida, caídas, puntería, daño/min, botiquines, tiempo por ola o etapa, recursos) y mueve un nivel de -1 a +1.
Palancas: daño enemigo x0,7-1,6 · tandas x0,75-1,25 (solo entre encuentros) · ritmo y puntería x0,8-1,2 · avisos y reposición x1-1,35.
Modos: campaña, Dominio, zombis y olas; MOBA se registra solo si la escena se llama Moba o Brecha (sin enganches propios).
Interruptor: Configuraciones > DIFICULTAD ADAPTATIVA. Apagada o en batch, todo vale x1 (quedan las dificultades fijas).
Registro: línea ADAPT en el log de sesión y Logs/adapt_<modo>.csv (en el juego compilado, persistentDataPath/Logs).
Pruebas: TOT-DDA-CONVERGE/CAMBIO/APAGADA/ACERCA/BANDA/ESTABLE/JUSTA (hoy en ChecksCoherencia; pasar a ChecksTotal cuando exista).
Límites: las medidas salen de un encuentro simulado (no de los bots del juego) y las ganancias se ajustaron contra él; BANDA pasa justa (8/10).
Falta: TOT-DDA-MODOS y probar en partida real; munición de campaña sin palanca; la ola de ±12 % del daño no cuenta como cambio de sentido.
