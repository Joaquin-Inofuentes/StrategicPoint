# MDA de StrategicPoint (mecánicas, dinámicas, experiencia)

Fecha: 2026-12-26. Alcance: fluidez, velocidad de respuesta y rendimiento. Distribución y tiempos de las banderas, reglas y
mapas de Dominio, UI y luz los llevan otros responsables y no se tocan acá.

## 1. Experiencia buscada

"Comando una escuadra pequeña y también peleo en ella: lo que pido pasa ya."

- **Respuesta inmediata:** cada tecla o clic tiene efecto visible o sonoro en el mismo cuadro.
- **Ritmo sin tiempos muertos:** morir, reintentar, cambiar de soldado o subir a un vehículo no debe sacar al jugador de la acción.
- **Peso legible:** el combate se siente por el sonido, las marcas de impacto y los efectos, no por frenar al jugador.
- **Climax breves:** la cámara lenta es un premio corto, no una pausa.

Estéticas (en el sentido MDA): desafío táctico, fantasía de escuadra y sensación (impacto).

## 2. Dinámicas

- Alternar entre pelear en primera persona y ordenar desde la vista táctica (RTS).
- Poseer a otro soldado según la clase que haga falta, o al morir.
- Avanzar de cobertura en cobertura; revivir caídos bajo presión.
- Tomar y sostener posiciones (Dominio: banderas, economía y compra de unidades).

## 3. Mecánicas actuales (las que marcan el ritmo)

| Mecánica | Valor |
|---|---|
| Movimiento | 5 m/s, sin rampa de aceleración; correr x1,7; agachado x0,5 |
| Salto | 4,5 m/s, gravedad 22 (unos 0,4 s en el aire), con memoria de 0,12 s |
| Giro | El mouse gira directo, sin suavizado; la IA gira a 220 grados/s |
| Disparo | Automático al mantener; cadencia por arma |
| Respuesta al disparo | Marca de impacto y de baja (`MarcaDeImpacto`), números de daño, kill feed, racha |
| Captura (Dominio) | Radio 7 m, 12,5 %/s por punto de ventaja (`Marcador`) |

## 4. Qué frenaba la fluidez y qué se cambió

| Freno (evidencia) | Antes | Después |
|---|---|---|
| Espera fija antes de empezar a cargar (`LoadingScreenController.EsperaInicial`) | 0,5 s | 0,1 s |
| Barra de carga con duración mínima artificial (`DuracionMinimaCarga`) | 2,6 s | 0,9 s |
| Cambio de soldado: la cámara tardaba en llegar (`PossessBlendSeconds`) | 2 s | 0,6 s |
| Subir o bajar de un vehículo (`VehicleBlendSeconds`) | 1 s | 0,5 s |
| Muerte: retroceso de cámara | 0,9 s | 0,45 s |
| Muerte: mirando al que te mató (`TiempoMirandoAlAsesino`) | 3 s | 1,8 s |
| Revivir con [E] (y la IA, `RescateAutomatico`) | 5 s | 3,5 s |
| Reanimación del médico | 2,5 s | 2 s |
| Apuntar: el aumento llegaba después que la cámara (`ZoomLerpDuration` / `VelocidadDeApuntado`) | 0,5 s / 5 | 0,22 s / 6,5 |
| Clic corto durante la cadencia o al final de la recarga se perdía | sin memoria | 0,18 s de memoria (`MemoriaDeDisparo`) |
| Trepar un obstáculo (`SegundosDeTrepa`) | 0,5 s | 0,35 s |
| Recarga pistola / fusil / metralleta | 1,0 / 1,5 / 1,6 s | 0,85 / 1,3 / 1,35 s |
| Recarga escopeta / francotirador / lanzacohetes / ametralladora | 2,4 / 2,4 / 2,8 / 2,2 s | 2,0 / 2,0 / 2,4 / 1,9 s |
| Cámara lenta de la última baja (`SlowMotionSeconds`) | 0,9 s | 0,55 s |
| Cámara lenta de la cuchillada (escala / duración) | 15 % / 1 s | 25 % / 0,55 s |
| Pantalla de resultado hasta poder tocar "Reintentar" (con 10 filas, aprox.) | 3,6 s | 1,8 s |

La recarga es la misma para aliados y enemigos (mismo catálogo).

Sin tocar: la minigun (recarga pesada a propósito), la recarga de las ametralladoras fijas, el velocidad de movimiento, el giro
de la IA (cambiaría la dificultad) y la cinemática de victoria.

Varios de los valores "antes" habían sido pedidos explícitos (carga lenta, lerp de 2 s al cambiar de soldado, zoom de 0,5 s,
cuchillada de 1 s). Se cambiaron por el pedido más nuevo de "fluido y rápido"; cada uno es una constante y se vuelve atrás en
una línea.

## 5. Rendimiento

Medido con `SP.EditorTools.PerfilDeNivel.Correr` (Nivel 1, `SC_Gameplay`, 44 soldados combatiendo, Editor por lotes en Linux con
render por software). En ese modo no hay vista de juego: **la cámara principal no se dibuja**, así que los ms son de la lógica
más la cámara del minimapa. Hay otros procesos en la máquina, así que conviene leer órdenes de magnitud.

    Tools/Linux/unity_cola.sh perfil -executeMethod SP.EditorTools.PerfilDeNivel.Correr -escena SC_Gameplay -salida /tmp/perfil.txt
    (con XVFB=1; agregar -vfxoff para comparar sin los efectos de campo)

| Medida por cuadro | Antes | Después |
|---|---|---|
| PlayerLoop, mediana | 28,9 ms | 6,4 ms |
| PlayerLoop, p95 (cuadros que redibujan el minimapa) | 35,0 ms | 12,7 a 16,5 ms |
| `WorldUiDirector.LateUpdate` | 1,53 ms | 0,48 ms |
| GC de `WorldUiDirector` | 989 B | 200 B |

Qué costaba de verdad:

1. **La cámara del minimapa** era una segunda cámara completa: SSAO, sombras y postproceso, en cada cuadro. Ahora usa el
   renderer sin efectos, sin sombras ni post, y redibuja 20 veces por segundo. Es coste real en cualquier máquina.
2. **La UI de mundo** recorría en cada cuadro unas 2.200 etiquetas de unidad que solo se ven en la vista táctica. Fuera de ella
   se apagan una vez y no se recorren. Los iconos quietos del minimapa van en 8 tandas en vez de todos juntos.
3. `Vehicle.Occupants` armaba una lista nueva en cada consulta.

**Los efectos de campo no eran el problema de CPU:** `DirectorDeEfectos` cuesta unos 0,2 ms (presupuesto: 2 ms) y ningún efecto
pasa de 0,04 ms. Con `-vfxoff` el cuadro bajaba unos 3,5 ms, casi todo de dibujo (en esta medida, sobre el minimapa). Ya tienen
topes de partículas y de instancias, pool y distancia; no se quitó ninguno.

Pendiente de medir, porque este modo no dibuja la cámara principal: el coste en placa de video de la vista de juego (unas 107
luces, 1.544 renderers con sombra, 96 sistemas de partículas emitiendo). No está probado que el minimapa explique toda la
lentitud de la grabación por software.

## 6. Sin probar jugando

- La sensación de los tiempos nuevos (cámara al poseer y al subir, muerte, revivir, apuntar, recarga).
- El minimapa a 20 dibujos por segundo en movimiento (una foto fija se ve igual).
- El balance con recargas más cortas y revivir más rápido, sobre todo en dificultad alta.
- El renderer sin efectos en una build de PC.
