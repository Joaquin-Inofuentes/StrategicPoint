# Auditoría 2 de 10 (ronda 2): errores de código

Revisado `9561efcd..b2973c96`, **solo leyendo código**: no se ejecutó Unity ni ninguna prueba. "Confirmado" = la secuencia se siguió completa en el código. Rutas relativas a `Assets/_Project/Scripts/` salvo indicación.

**Resultado:** las 13 correcciones de la ronda 1 están aplicadas; 12 cierran su caso y M4 (mortero rival) queda a medias en Bruma. Los cambios nuevos traen 7 errores: 1 alto, 4 medios y 2 bajos. Cuatro de ellos son de los puntos de control de N3-N5. No se encontró ningún bloqueo de campaña.

## Alta

### A1. N5: al reintentar, los dos operadores de mortero resucitan
- **Dónde:** `Niveles/DirectorDeNivelBase.cs:107` (`Reanudar`), `Niveles/Nivel5_LaAntena.cs:65,69` (`valle.alRestaurar` y `baterias.alForzar`), `Enemigos/KitDeEnemigo.cs:319` (`Montar`).
- **Escenario:** morir en "tomar" o "resistir" y elegir REINTENTAR DESDE AQUÍ. `PoblarValle` crea los morteros y `Silenciar` los mata en el mismo cuadro. En partida, `Montar` corre dos cuadros después y llama a `Health.Initialize`, que les devuelve los 90 de vida.
- **Efecto:** dos morteros activos en una fase que ya los da por silenciados, sin objetivo que los señale. Además vuelven los francotiradores, los soldados y el dron del valle ya eliminados.
- **Por qué no lo ven las comprobaciones:** fuera de partida `Montar` corre en el acto, antes de la muerte.
- **Arreglo:** al reanudar después de "morteros", no poblar el valle. Como defensa, que `Montar` salga si el soldado ya está muerto.

## Media

### M1. N4: perder en la huida regala el "SIGILO PERFECTO"
- **Dónde:** `Niveles/Nivel4_RefineriaEnLlamas.cs:371`, `EmpezarHuida` (`Sigilo = !Alarma`).
- **Escenario:** jugar con alarma, morir en la huida y reintentar. La escena nueva arranca con `Alarma` en falso y el punto de control no guarda ese dato. Desaparecen las 3 avispas y los 3 perseguidores, y el resultado felicita por el sigilo.
- **Arreglo:** guardar `Alarma` en `CompletarPunto` y reponerla en `AlReanudar`.

### M2. El punto de control sobrevive a la partida
- **Dónde:** `Niveles/PuntoDeControlDeNivel.cs`; `Olvidar` solo se llama al ganar (`DirectorDeNivelBase.Ganar`) y `GuardarPunto` no escribe en la fase 0.
- **Escenario:** llegar a la última fase de N3, salir al menú, empezar N3 de nuevo y morir en la primera fase. El botón ofrece REINTENTAR DESDE AQUÍ y salta a la última fase de la partida anterior.
- **Arreglo:** en `Iniciar`, si no se está reanudando, llamar a `Olvidar`.

### M3. El mejor tiempo se falsea al reintentar
- **Dónde:** `Niveles/DirectorDeNivelBase.cs:209` guarda `Reloj`, que vuelve a 0 en cada carga; `Core/ProgresoDeNiveles.cs:33` conserva el menor.
- **Escenario:** morir en la última fase de N3, N4 o N5, reintentar y ganar. Queda como récord solo el tiempo de esa fase, y una partida completa ya no puede mejorarlo.
- **Arreglo:** guardar `Reloj` en el punto y reponerlo al reanudar.

### M4. Bruma: el Mortero rival nace donde no alcanza su objetivo
- **Dónde:** `Dominio/TiendaDeUnidades.cs:329`, `SitioDeMortero`: exige más de 20 m, pero no comprueba el alcance máximo de 70 m (`Enemigos/EnemigoMortero.cs`, `AlcanceMaximo`).
- **Escenario:** en Ciudadela Bruma las banderas están a 99 m o más entre sí (`Editor/Niveles/Plano_Bruma.cs:36`). El comandante compra un mortero para una bandera y se monta en otra, siempre fuera de alcance. Solo sirve si el jugador se acerca a ese puesto. Gasta 160 créditos y un lugar de tropa. En Cruce de Caminos las distancias sí alcanzan.
- **Arreglo:** si no hay bandera a menos de 70 m, montarlo a 25-60 m del objetivo, del lado propio y sin rivales cerca; si tampoco se puede, no comprarlo. Cambia el equilibrio de Bruma: volver a medir.

## Baja

- **B1. La nota de sigilo aparece en otros niveles.** `Presentation/GameOutcomeController.cs:166` es estática y solo N4 la borra. Ganar N4 en sigilo y seguir con N5: el resultado de N5, incluso la derrota, dice "SIGILO PERFECTO: SIN REFUERZOS". *Arreglo:* borrarla en `Iniciar` de la base y al cargar cualquier escena.
- **B2. La ceniza llega tarde a la visión de la IA.** `Assets/E_VFX/Final/View/Effects/Ex06_Clima/Ex06_ClimaView.cs:171` (`OnPrecipitation`) calcula `AnyAsh` antes de actualizar `_ashTarget`, así que usa el valor del aviso anterior. Al entrar en la ciudad la reducción del 20 % no rige hasta el siguiente cambio de clima o viento, y al salir queda puesta de más. *Arreglo:* intercambiar las dos líneas.

## Para comprobar jugando

1. **Lazos de sonido:** `Presentation/LazoDeSonido.cs` permite 3 por tipo y no prioriza al más cercano. En el enjambre de 4 drones de N5, el que ataca puede ser el mudo. Conserva el pitido de aviso.
2. **N4, derrumbes:** `Cerrar` sigue activando el bloque sin mirar si hay alguien debajo (pendiente de la ronda 1).

## Correcciones de la ronda 1

| Hallazgo | Estado |
|---|---|
| A1 dificultad en Dominio | Bien: `SinEscala` se fija en `OnEnable`, antes de cualquier `Start`, y se suelta al salir |
| A2 caza en Dominio | Bien |
| M1 N3 en 00:00, M2 Fogonero, M3 torretas, M5 récords | Bien |
| M4 Dron y Mortero | Dron bien; Mortero a medias (ver M4) |
| B1 a B6 | Bien |

## Revisado sin encontrar errores

Topes de tropa por bandera, retiro de torretas y restos, alarma de bandera, limitador de mezcla, topes de voces, música, `SombrasDeLuces` entre escenas, fondo del minimapa, choque de [E] con la demolición y perfil de día de Bruma.

## No cubierto

Escenas y prefabs regenerados, los constructores del Editor (planos, suavizado, minimapa horneado), aspecto en pantalla, rendimiento medido y equilibrio de Dominio.

## Orden sugerido

A1, M1, M2 y M3 van juntos: son el mismo sistema de puntos de control. B1 y B2 son cambios de una línea. M4 va aparte por el equilibrio.
