# Auditoría 2 de 10 (ronda 1): bugs en el código de juego

Revisado sobre el commit `43e90628`, **solo leyendo código y escenas**. No se ejecutó Unity, no se compiló ni se corrió ninguna prueba. "Confirmado" significa que la secuencia completa se siguió en el código, no que se haya visto en pantalla. Tampoco se probó ningún arreglo.

Rutas relativas a `Assets/_Project/Scripts/`.

**Resultado:** ningún bloqueo seguro de campaña ni `NullReference` demostrable en lo revisado. Hay 13 errores confirmados: 2 altos, 5 medios y 6 bajos. Uno puede dejar N3 sin terminar mientras no se mate a nadie (M1).

## Alta

### A1. Dominio apaga toda la capa de combate, no solo la dificultad
- **Dónde:** `Dominio/DominioDirector.cs:97` (`Dificultad.Activa = false`).
- **Qué pasa:** la intención escrita ahí es que la dificultad solo cambie el ingreso del rival. Pero otros sistemas usan esa misma variable para saber si es una partida real:
  - los enemigos **nunca tiran granadas**: `Ai/AiBrain.Granadas.cs:125`;
  - la IA pierde reacción, ráfagas y dispersión, y los soldados heridos dejan de reaccionar: `Ai/AiBrain.Disparo.cs:47,59,63,72,99`;
  - los alcances de visión y ataque quedan sin ampliar: `Ai/AiBrain.cs:410,429`;
  - la vegetación deja de ocultar: `Core/Vegetacion.cs:36`.
- **Además, la escuadra inicial queda con vida de más.** `Presentation/GameplaySceneBootstrap.cs:74-77` corre antes, activa la dificultad y multiplica la vida de Vega, Kes y Doc por 5,4 (Fácil), 4,6 (Medio) o 4 (Difícil) según `Core/Dificultad.cs:62,68,77-81`. Después Dominio apaga la dificultad y nadie lo revierte. Los reclutas quedan en 150 (`TiendaDeUnidades.cs:48`).
- **Escenario:** entrar a cualquiera de los dos mapas de Dominio (ambas escenas tienen `GameplaySceneBootstrap` y los tres soldados). Los tres iniciales aguantan entre 4 y 5 veces su vida base y el rival no tira ni una granada en toda la partida.
- **Arreglo:** separar en dos variables: "partida real" (granadas, puntería, alcances, vegetación) y "escalar vida y daño". En Dominio dejar la primera encendida y la segunda apagada, sin escalar a la escuadra inicial. **Cambia el equilibrio:** los ajustes de Dominio se midieron con esto apagado, así que hay que volver a medir.

### A2. En Dominio la caza de enemigos pelea con el comandante rival
- **Dónde:** `Niveles/DirectorDeNivelBase.cs:110` llama a `CazaDeEnemigos.Tick` en todos los niveles, incluido Dominio. Reglas en `Operacion/CazaDeEnemigos.cs:69-115`.
- **Escenario:** un defensor del rival llega a su bandera y queda sin orden. Un aliado pasa a menos de 38 m y el defensor queda marcado como cazador **para siempre**. Cada 2 s que esté libre recibe como patrulla la posición del aliado más cercano, y abandona la bandera. `ComandanteIA.cs:211-217` lo devuelve cuando está a más de 4 m, y vuelve a irse. Lo mismo con los atacantes que ya llegaron: se van en mitad de la captura.
- **Efecto:** banderas mal defendidas y capturas cortadas. Va contra el pedido de un Dominio más difícil.
- **Arreglo:** hacer la llamada opcional (por ejemplo `protected virtual bool UsaCaza => true`) y ponerla en `false` en `DominioDirector`.

## Media

### M1. N3: la última fase queda clavada en 00:00
- **Dónde:** `Niveles/Nivel3_PuenteCortado.cs:209` (tope de 10 vivos, oleadas de 5 y 6) y `:228` (exige `TodasLanzadas`); freno en `Niveles/Oleadas.cs:63`.
- **Escenario:** el jugador aguanta los 75 s en la zona sin que muera ningún enemigo del contraataque. El número 11 nunca aparece y `TodasLanzadas` no se cumple. El cartel dice "LA COLUMNA LLEGA EN 00:00" y el nivel no termina hasta matar a uno. Nada lo explica.
- **Arreglo:** subir el tope a 11 o quitar `TodasLanzadas` de la condición.

### M2. El Fogonero se congela por una granada de sus compañeros
- **Dónde:** `Enemigos/EnemigoFogonero.cs:169-174` y `:198`; `Combat/Health.cs:155-162`.
- **Escenario:** N3, N4 o el cuartel de N2. Un enemigo tira una granada y el Fogonero queda dentro del radio al estallar (la comprobación de "no hay compañeros cerca" se hace al lanzar, no al explotar). Se marcan los tanques como perforados con el enemigo como autor. Desde ahí `Pensar` intenta ejecutarlo en cada cuadro, `Ejecutar` lo rechaza por fuego amigo y sale. El Fogonero no se mueve ni ataca más, aunque se lo puede matar.
- **Mismo efecto** por `Filtrar` (`:154-167`) con daño de 75 o más de un vehículo enemigo (autor -2 o -3), porque el filtro corre antes de la comprobación de fuego amigo (`Health.cs:190` y `:194`).
- **Arreglo:** en los dos métodos, ignorar a los autores del bando enemigo, incluidos -2 y -3.

### M3. Dominio: solo dos torretas por bando en toda la partida
- **Dónde:** `Dominio/TiendaDeUnidades.cs:27` (`Viva => Torreta != null`). `Vehicles/TorretaFija.cs` no tiene vida y nada la retira.
- **Escenario:** comprar dos torretas y perder esas banderas. La tienda dice "YA TENES 2 DE 2" hasta el final, aunque las torretas hayan quedado en terreno enemigo. Al rival le pasa igual.
- **Arreglo:** retirar la torreta cuando su bandera cambia de dueño, o darle vida.

### M4. Dominio: el Dron y el Mortero rivales aparecen de golpe en la bandera disputada
- **Dónde:** `Dominio/TiendaDeUnidades.cs:265-266`, con destino elegido por `ComandanteIA.PuntoDeCompra` (`ComandanteIA.cs:177`).
- **Escenario:** el jugador está tomando una bandera del rival. El comandante la ve amenazada, compra, y la unidad nace a unos 5,7 m del centro, junto al jugador. El Mortero además nace inútil: no dispara a menos de 15 m y huye a menos de 12 m (`Enemigos/EnemigoMortero.cs:24`).
- **Arreglo:** el Dron sale del cuartel y vuela; el Mortero nace en la bandera propia tranquila más cercana, a más de 15 m de cualquier rival.

### M5. El récord de Dominio se mezcla entre los dos mapas
- **Dónde:** `Dominio/DominioDirector.cs:21,47,444` (una sola clave, `sp_dominio_mejor`); se muestra solo en Cruce de Caminos, `Presentation/MainMenuController.cs:435`.
- **Escenario:** hacer 4000 puntos en Ciudadela Bruma. El menú muestra "MEJOR 4000 PTS" en Cruce de Caminos y nada en Bruma.
- **Arreglo:** una clave por `idDeProgreso` y mostrarla en las dos tarjetas. Conservar la clave actual para Cruce.

## Baja

- **B1. N5: se puede perder después de ganar.** `Niveles/DirectorDeNivelBase.cs:106` revisa la derrota antes que la fase, también en "bengalas" (`Nivel5_LaAntena.cs:71`). Con la transmisión al 100 %, si cae el último soldado durante las bengalas puede salir derrota. *Arreglo:* no revisar la derrota en esa fase, o frenar a los enemigos al entrar.
- **B2. El suicidio del Dron paga créditos al jugador.** `Enemigos/EnemigoDron.cs:202-218` lo mata al estallar y `DominioDirector.cs:412-417` premia toda muerte, sin mirar quién la causó. *Arreglo:* no premiar si no hubo atacante del otro bando.
- **B3. Tubo de mortero abandonado que nunca se borra.** Al huir, `EnemigoMortero.cs:262` lo suelta en la raíz de la escena. Si el operador muere así, `AlLiberar` (`:385`) solo limpia granadas. En Dominio el cuerpo se borra a los 30 s y el tubo queda hasta cambiar de escena, uno por mortero. *Arreglo:* destruirlo cuando el operador se destruye.
- **B4. Vehículos destruidos que se acumulan en Dominio.** No se encontró código que los retire (`DominioDirector.cs:422-425` solo paga la baja; `Vehicles/Vehicle.cs` no se destruye). Cada uno conserva los materiales clonados en `Vehicle.cs:420`. Además `LugarLibre` (`TiendaDeUnidades.cs:420-435`) los cuenta como ocupación: con restos en las entregas, tras 6 intentos el vehículo nuevo aparece encima. *Arreglo:* retirar restos a los 30-60 s, destruir sus materiales e ignorarlos en `LugarLibre`.
- **B5. Minas de N3 inconsistentes.** `Nivel3_PuenteCortado.cs:108` les pone autor -1, -2, -3 y -4. La primera daña a todos; la segunda y la tercera no dañan enemigos por ser códigos de vehículo enemigo (`Health.cs:159`). *Arreglo:* usar -1 en todas.
- **B6. Causa de derrota equivocada.** `DirectorDeNivelBase.cs:157-162` registra siempre `TiempoAgotado`, también al perder el blindado en N3 o al ganar el rival por puntos en Dominio. *Arreglo:* recibir la causa como parámetro.

## Para comprobar jugando

No están demostrados con la lectura:

1. **N4, derrumbes:** `Nivel4_RefineriaEnLlamas.cs:350` (`Cerrar`) activa un bloque sólido sin mirar si hay alguien en ese punto. Un soldado parado en el paso (12, 42) a los 9 s de la huida podría quedar adentro. Con los tres cierres puestos, la salida norte sigue accesible en el plano.
2. **`-vfxoff`:** las zonas de barro de `DominioDirector.cs:100` no tendrían quién las limpie al cambiar de escena. Solo afecta a ese modo de línea de comandos.
3. **F9 y F10 en Dominio:** las teclas de prueba (`Player/PlayerInputDriver.cs:781-782`) matan al soldado propio o reviven a todos los caídos, por encima del tope de tropa. F11 es la quinta bandera, así que un error de tecla es fácil. Conviene desactivarlas en la versión final.

## Revisado sin encontrar errores

- Los tres niveles nuevos y los dos mapas de Dominio están en el build; ninguno trae `BattleManager` ni `MisionDirector`, así que no hay dos árbitros de victoria.
- La caída de toda la escuadra en Dominio no termina la partida: llega un fusilero de relevo.
- N3 usa 4 minas de un máximo de 8, así que el Zapador puede plantar.
- Eventos: `DominioHud`, `DominioDirector` y `EnemigoFogonero` sueltan sus suscripciones.
- `KitDeEnemigo.DanarEnRadio` no se llama a sí mismo: las muertes se procesan en el cuadro siguiente.
- Estado estático: `MapaDeDominio` y `EnemigoOficial.Refuerzos` se restauran al salir; `InfluenciaDeCampo` se limpia por escena.
- F5 a F8, F11, Insert, Inicio y teclado numérico no chocan con otras teclas en Dominio.
- Cambios de MDA (memoria de disparo, minimapa a 20 dibujos por segundo, etiquetas): sin errores en la lectura del diff.

## No cubierto

`PauseController`, `PantallaDeResultado` y la mayor parte de `MainMenuController`; la mayoría de los efectos `CB` y sus reservas de objetos; `AiBrain` salvo órdenes, granadas y disparo; los motores de soldado y vehículo sobre terreno; los planos de N3, N5 y Bruma; `Assets/E_VFX`. Que no aparezcan arriba no significa que estén bien.

## Orden sugerido

M1, M2, B5 y B1 son cambios chicos y aislados. A2, M3 y M4 van juntos y después se vuelve a medir Dominio. A1 va aparte: es el que más mueve el equilibrio.
