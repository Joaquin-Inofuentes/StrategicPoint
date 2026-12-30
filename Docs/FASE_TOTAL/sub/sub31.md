# sub31 — 50 tipos de soldado sobre los modelos originales (A15-02)

## Resumen en 10 palabras
Cincuenta tipos jugables, distintos y verificados; animaciones propias, no; red, parcial.

## Lo primero: qué no es
- **No hay 50 animaciones.** El pedido decía "con sus animaciones y códigos". Los códigos están; las animaciones no. Los 50 usan las del soldado original (moverse, disparar, morir) y cuatro gestos que ya existían: ninguno, apuntar, arrodillarse y tajar. No se hizo ningún clip nuevo.
- **El arma en la mano** es la primera de su arsenal original. La ballesta, el lanzallamas, el dron o el mortero se ven como equipo o como objeto en el suelo.
- **Los rivales no los traen de fábrica.** Es una opción apagada en los menús de Dominio y del RTS ("RIVAL CON ESPECIALISTAS"). La dificultad de esos modos está calibrada sin ellos y no la volví a medir con la opción prendida.
- **En red** el tipo lleva su ficha, arma y equipo, pero no su conducta.
- **Nadie los jugó contra una persona**: precios y equilibrio están sin revisar.

## Número real
- **50 tipos jugables**, cada uno con ficha, arma, equipo colgado y conducta propia, sobre los cinco modelos originales.
- **50 distintos a la vista** (`UNI-TIPO-OBSERVABLE`): puestos en las mismas cinco situaciones y mirados solo desde afuera (distancias, daño, tiros, vida y balas de los suyos, cuánto duele un golpe), los dos más parecidos difieren en 5 medidas y la mediana es 25. Contra sí mismos con otras semillas, 0. Con y sin su conducta, el que menos cambia es el Desminador, con 4 (el límite de la prueba es 3): sin una mina cerca pelea casi como cualquiera. Después, Mecánico y Mercenario con 9.
- **50 jugados en Play** en arena, Dominio, Horda y RTS (`Docs/FASE_TOTAL/tipos_jugados.tsv`).

## Los 50
Qué exige cada "sí":
- **Arena:** un resultado medido (daño, curación, distancia, tiempo) en una situación armada para ese tipo.
- **Dominio:** se compró en la tienda, llegó y **pasó por su estado propio** (`JugarTipos.LoSuyo`). Es un estado, no un resultado: que "tire la bengala" no prueba que le haya servido a alguien.
- **Horda y RTS:** se compró o entrenó, apareció con el modelo original y su conducta mandó al menos un cuadro. Es lo mínimo.

| # | Tipo | Familia | En qué se diferencia | Vida · paso | Edificio en RTS | Arena | Dominio | Horda | RTS |
|---|---|---|---|---|---|---|---|---|---|
| 1 | Ametralladora pesada | Apoyo | Planta el tripode y desordena la punteria enemiga con rafagas largas. | ×1.571 · ×0.82 | Cuartel | sí | sí | sí | sí |
| 2 | Morterista | Apoyo | Bombardea en arco por encima de los muros; no tira a menos de 8 m. | ×0.929 · ×0.88 | Cuartel | sí | sí | sí | sí |
| 3 | Antitanque | Apoyo | Un cohete al mas blindado, vehiculos primero, y cambia de sitio. | ×1 · ×0.92 | Cuartel | sí | sí | sí | sí |
| 4 | Granadero rotativo | Apoyo | Tres granadas en arco por descarga: limpia lo que hay tras un muro. | ×1.071 · ×0.95 | Cuartel | sí | sí | sí | sí |
| 5 | Observador | Apoyo | No dispara: pide una salva que cae tres segundos despues. | ×0.714 · ×1 | Cuartel | sí | sí | sí | sí |
| 6 | Fusilero de salto | Asalto | Avanza por turnos: uno corre y el otro lo cubre. | ×0.786 · ×1.02 | Cuartel | sí | sí | sí | sí |
| 7 | Granadero de mano | Asalto | Cocina la granada: estalla apenas cae detras del parapeto. | ×0.857 · ×1 | Cuartel | sí | sí | sí | sí |
| 8 | Brechero | Asalto | Rompe la cobertura a golpes y entra con la escopeta. | ×1.214 · ×0.95 | Cuartel | sí | sí | sí | sí |
| 9 | Tirador designado | Asalto | Remata de lejos a los que la escuadra deja heridos. | ×0.714 · ×0.98 | Cuartel | sí | sí | sí | sí |
| 10 | Ametrallador ligero | Asalto | No se detiene: avanza barriendo; recarga en 7 s. | ×1.143 · ×0.9 | Cuartel | sí | sí | sí | sí |
| 11 | Lanzacohetes multiple | Asalto | Cuatro cohetes seguidos sobre una zona y 9 s de recarga. | ×0.929 · ×0.88 | Cuartel | sí | sí | sí | sí |
| 12 | Rastreador | Reconocimiento | Marca enemigos: reciben 30% mas de dano. No dispara. | ×0.643 · ×1.15 | Centro | sí | sí | sí | sí |
| 13 | Tirador de nido | Reconocimiento | Un tiro a 65 m y cambia de nido; quieto, casi no le aciertan. | ×0.571 · ×0.92 | Centro | sí | sí | sí | sí |
| 14 | Telemetrista | Reconocimiento | Mide la distancia: sus companeros aciertan mas a ese blanco. | ×0.714 · ×1 | Centro | sí | sí | sí | sí |
| 15 | Comando nocturno | Reconocimiento | Rodea y mata por la espalda con la ballesta, sin ruido. | ×0.643 · ×1.12 | Centro | sí | sí | sí | sí |
| 16 | Paracaidista | Reconocimiento | Cae detras de la linea enemiga y vacia un solo cargador. | ×0.857 · ×1.05 | Centro | sí | sí | sí | sí |
| 17 | Machetero | Reconocimiento | Sin arma de fuego propia: llega y pega 70 por tajo. | ×1 · ×1.1 | Centro | sí | sí | sí | sí |
| 18 | Minador | Ingenieros | Siembra hasta seis minas en la ruta del enemigo. | ×0.929 · ×0.95 | Fábrica | sí | sí | sí | sí |
| 19 | Desminador | Ingenieros | Encuentra y desactiva minas, cargas y cables del rival. | ×1.071 · ×0.95 | Fábrica | sí | sí | sí | sí |
| 20 | Demoledor | Ingenieros | Pega una carga, tiende el cable y la vuela con dos o mas cerca. | ×0.786 · ×1 | Fábrica | sí | sí | sí | sí |
| 21 | Fortificador | Ingenieros | Levanta parapetos entre el tirador y el companero expuesto. | ×1.286 · ×0.85 | Fábrica | sí | sí | sí | sí |
| 22 | Mecanico | Ingenieros | Repara vehiculos, parapetos y armas trabadas. | ×0.857 · ×1 | Fábrica | sí | sí | sí | sí |
| 23 | Lanzallamas | Ingenieros | Deja el suelo ardiendo 8 s y nadie cruza; al morir estalla. | ×1.143 · ×0.88 | Fábrica | sí | sí | sí | sí |
| 24 | Paramedico | Sanidad | Atiende primero al mas grave: 25 de vida por segundo, pegado a el. | ×0.786 · ×1.05 | Centro | sí | sí | sí | sí |
| 25 | Camillero | Sanidad | Arrastra al malherido fuera de la linea de tiro. | ×1.143 · ×1.1 | Centro | sí | sí | sí | sí |
| 26 | Municionero | Sanidad | Recorre la linea y le llena el cargador a quien se queda corto. | ×1.071 · ×0.92 | Centro | sí | sí | sí | sí |
| 27 | Radiooperador | Sanidad | Lo que ve uno lo encaran todos: gira a los que no vieron. | ×0.643 · ×1 | Centro | sí | sí | sí | sí |
| 28 | Abastecedor | Sanidad | Deja una caja que cura a los que pasan, aunque el se vaya. | ×1.286 · ×0.88 | Centro | sí | sí | sí | sí |
| 29 | Teniente | Mando | Senala al que mas dano hace y todos le tiran a ese. | ×0.857 · ×1 | Cuartel | sí | sí | sí | sí |
| 30 | Sargento | Mando | Forma la linea a gritos y se pone delante. | ×1.143 · ×1 | Cuartel | sí | sí | sí | sí |
| 31 | Abanderado | Mando | A 10 m de la bandera la escuadra dispersa 30% menos. | ×1 · ×1.05 | Cuartel | sí | sí | sí | sí |
| 32 | Policia militar | Mando | Frena en seco al que corre hacia los suyos y lo muele a porrazos. | ×1.071 · ×1.05 | Cuartel | sí | sí | sí | sí |
| 33 | Mensajero | Mando | Corre hasta el aislado con el parte y le senala un blanco. | ×0.571 · ×1.25 | Cuartel | sí | sí | sí | sí |
| 34 | Operador de dron | Mando | Marca y bombardea con un dron desde atras de un muro. | ×0.571 · ×0.98 | Cuartel | sí | sí | sí | sí |
| 35 | Escudero de paves | Especiales | Planta un escudo de cuerpo entero delante del mas expuesto. | ×1.857 · ×0.8 | Cuartel | sí | sí | sí | sí |
| 36 | Guia de perro | Especiales | Suelta un perro que sujeta y muerde al mas aislado. | ×0.786 · ×1.08 | Cuartel | sí | sí | sí | sí |
| 37 | Descontaminador | Especiales | Apaga fuegos, disipa humo rival y ciega al que se acerca. | ×1.214 · ×0.88 | Cuartel | sí | sí | sí | sí |
| 38 | Cazador de tanques | Especiales | Espera agazapado y le clava una carga hueca al vehiculo que pasa. | ×0.714 · ×1.1 | Cuartel | sí | sí | sí | sí |
| 39 | Guardia de elite | Especiales | No se despega de su protegido y le ataja la mitad del dano. | ×1.429 · ×0.95 | Cuartel | sí | sí | sí | sí |
| 40 | Interrogador | Especiales | Encandila y retiene a uno: confiesa donde estan los demas. | ×0.857 · ×1 | Cuartel | sí | sí | sí | sí |
| 41 | Tanquista | Tripulaciones | Le cuelga blindaje al mas golpeado: 40% menos de dano. | ×1.429 · ×0.88 | Fábrica | sí | sí | sí | sí |
| 42 | Piloto derribado | Tripulaciones | Herido, tira una bengala: acuden los suyos y marca al rival. | ×0.571 · ×1.12 | Fábrica | sí | sí | sí | sí |
| 43 | Artillero de afuste | Tripulaciones | Clava su afuste: quien cruza su sector marcha a la mitad. | ×1.286 · ×0.82 | Fábrica | sí | sí | sí | sí |
| 44 | Lanzador de carga | Tripulaciones | Manda por el aire balas, vida y un parapeto al que esta lejos. | ×1.214 · ×0.88 | Fábrica | sí | sí | sí | sí |
| 45 | Vecino armado | Irregulares | Entre vecinos pega 50% mas; solo, sale corriendo. | ×0.714 · ×1 | Centro | sí | sí | sí | sí |
| 46 | Guerrillero | Irregulares | Tiende un cable, provoca y se escabulle: el que persigue cae. | ×0.643 · ×1.12 | Centro | sí | sí | sí | sí |
| 47 | Mercenario | Irregulares | Dos fusiles a dos blancos; cada baja lo acelera, herido se va. | ×1.071 · ×1.02 | Centro | sí | sí | sí | sí |
| 48 | Saboteador | Irregulares | Se acerca disfrazado de barril y traba el arma 10 s. | ×0.643 · ×1 | Centro | sí | sí | sí | sí |
| 49 | Centinela | Irregulares | Toca la campana antes de tirar: todos encaran al intruso. | ×0.929 · ×0.95 | Centro | sí | sí | sí | sí |
| 50 | Recluta | Irregulares | Copia al veterano: a los 5 s apunta mejor y pega mas. | ×0.571 · ×1 | Centro | sí | sí | sí | sí |

## Dónde entra cada familia
| Lugar | Qué entra | Cómo |
|---|---|---|
| Tienda de Dominio y de Horda | Las 9 familias, 50 tipos | Una página por familia: teclas `,` y `.` o botones `<` `>`. Horda usa la misma tienda. |
| Escuadras de la tienda | ZAPADORES, EVACUACIÓN, COMANDO, PLANA MAYOR | Cuatro escuadras nuevas armadas con tipos. |
| RTS | Centro: Irregulares, Sanidad, Reconocimiento. Fábrica: Ingenieros, Tripulaciones. Cuartel: Apoyo, Asalto, Mando, Especiales | Tab pasa la página de familia del edificio. |
| Rival de Dominio | Los 50, uno de cada 3 reclutas de línea, **solo con la opción prendida** | `ComandanteIA`. Apagada, compra igual que antes. |
| Rival del RTS | Los del Cuartel (23), uno de cada 4 reclutas, **solo con la opción prendida** | `RtsIA`, igual para los dos bandos si los maneja la máquina. |

**Dónde no entran:** Bandera (su IA compra con `EstrategiaDeDominio.Lista`, que no toqué), la campaña y Sal Negra (enemigos puestos a mano por misión). **En red**, el tipo conserva vida, paso, arma y equipo, pero su conducta queda apagada: las decisiones viajan por el arma común y no hay mensaje para las obras (minas, parapetos, humo).

## Qué se tomó de `claude/vida-soldados` (1e06d6d8)
- **Tomado y adaptado:** los números de 50 de sus 60 fichas, las reglas de decisión de cada uno y la idea de sus bancos de prueba. Ahora se enganchan a `AiBrain.Conducta` del soldado común: mandan las órdenes, la posesión, los vehículos y las posturas.
- **Dejado:** `Vista/Esqueletos`, las proporciones, las poses propias, los modelos de arma en mano y todo lo que dependía de ellos.
- **Diez tipos que no entraron:** antiaéreo (casi nada vuela), buzo, carretilla sanitaria, esquiador, escalador, camello, anfibio, jinete, moto y botero. Piden agua, paredes o montura.

## Defectos del juego encontrados jugándolos, y corregidos
- **RTS, orden de ataque:** al ver un rival, toda unidad recibía orden de ataque, y con ella la conducta propia no decide. El especialista ahora pelea sin esa orden. La de quien juega sigue mandando (`UNI-TIPO-RTS-PELEA`).
- **Vehículos:** con un vehículo rival cerca y ningún soldado a la vista, el cerebro le tiraba sin consultar la conducta. El Cazador de tanques decidía 0 de 80 cuadros (`UNI-TIPO-VEHICULO`). El cambio en `AiBrain.Vehiculos.cs` solo vale para soldados con conducta de tipo.
- **Obras sin dueño:** un afuste, un perro o un salto seguían vivos al volver el cuerpo a la reserva (12 120 excepciones en una corrida). Se cierran al soltar la conducta y se limpian al cambiar de mapa (`UNI-TIPO-HUERFANAS`).
- **Cuatro nulos** cuando desaparecía un compañero o un rival en mitad de la acción (`UNI-TIPO-BATALLA`).

## Cambios de juego en los tipos
| Tipo | Antes | Ahora | Por qué |
|---|---|---|---|
| Piloto derribado | Tiraba la bengala con el rival a más de 14 m | Malherido le alcanzan 8 m | En una pelea siempre hay alguien a menos de 14 m: huía y no la tiraba nunca |
| Mecánico | Cualquier rival a la vista lo hacía dejar la reparación | Solo lo interrumpe quien está a menos de 6 m | En una pelea no reparaba |
| Cazador de tanques | Esperaba para siempre al vehículo quieto | A los 5 s va él | Se quedaba emboscado sin hacer nada |
| Mensajero | Sin parte que llevar peleaba como un fusilero | Esquiva a quien lo ve y busca a los suyos; solo tira acorralado | Sin un encargo no se distinguía de cualquiera |
| Granadero rotativo | Todo a un mismo blanco | Reparte las descargas con el de al lado | "Limpia lo que hay tras un muro" |

## Cómo llegué al verde (el arnés se ajustó)
La auditoría A16 lo señaló y es cierto: **ajusté el recorrido de Play después de ver quién fallaba.** Primer "200 de 200": una sola corrida, sin repetir. El coordinador la repitió y salió 1 de 3. Series completas de cinco que corrí después, todas:

| Serie | Verdes | Qué falló | Qué cambié |
|---|---|---|---|
| 0 | 1 de 1, cortada | Ninguna; la corté al saber que la partida podía terminar y colgar el recorrido | Arnés: la partida de prueba no termina; tope de tiempo que anota FALLA; registro reanudable |
| 1 | 0 de 1, cortada | Desminador sin cupo | Se retiran los tripulantes que quedaban de la tanda anterior |
| 2 | 1 de 5 | RTS (6), Desminador, Lanzador en Horda | **Juego:** la orden de ataque del RTS. Arnés: base propia para el Desminador, heridos en Horda, se vuelve a entrenar al que muere al salir |
| 3 | 3 de 5 | Escudero y Desminador en Horda | Arnés: se le acerca un infectado al que no hizo nada |
| 4 | 5 de 5 | Ninguna, pero el Demoledor lo logró en la última tanda posible | Investigué igual: **juego**, el caso de los vehículos |
| 5 | 4 de 5 | Cazador en Horda | **Juego:** Mecánico. Arnés: vehículo cerca del Mecánico y del Cazador, Coloso para el Cazador |
| 6 | 5 de 5 | Ninguna | Nada: me fusioné con `be3c3a3f` y volví a empezar sobre la punta nueva |
| 7 | 4 de 5 | Mensajero en el RTS | **Juego:** el Mensajero sin parte que llevar. Arnés: en la tanda tranquila los nuestros tiran y les faltan balas; Telemetrista y Tirador de nido, atrás |
| 8 (final) | **5 de 5** | Ninguna | Nada: es la que queda, sobre `186e20ac`. 1000 de 1000, sin excepciones. En Dominio 235 de 250 en la primera tanda, 13 en la segunda, 2 en la tercera y ninguno en la cuarta |

Lo que el arnés le da hoy a cada uno en Dominio, y que una partida real no garantiza:
- La partida no termina por puntos, las banderas se reparten parejo y la escuadra de quien juega está cerca, invulnerable y sin pelear.
- Los tipos no mueren de un tiro en la cabeza (reciben doble daño).
- Once tipos arrancan detrás de la línea. El Desminador tiene minas del Zapador cerca, en su base. El Piloto llega con el 35 % de la vida y no se cura hasta tirar la bengala.
- Hasta cuatro tandas. En la tercera la línea común no tira y está herida.

Por eso el resultado dice "**puede** hacerlo en ese modo", no "lo hace en cualquier partida".

## Pruebas nuevas
Defectos plantados y revertidos; la columna dice lo que respondió cada prueba.

**`UNI-TIPO-CRUZ` es en buena parte una prueba de cableado:** 38 de sus 50 arenas piden un objeto con nombre propio que solo crea ese tipo, así que otro no puede cumplirlas por construcción. Además, dos de esas arenas (Observador y Vecino armado) las endurecí porque otro tipo las cumplía. La que mide conducta es `UNI-TIPO-OBSERVABLE`. Su primera versión tampoco alcanzaba: con la conducta de dos tipos apagada seguía en verde, porque los distinguía la ficha. Por eso compara también cada tipo con y sin su conducta.

| Prueba | Qué mide | Defecto plantado | Respuesta |
|---|---|---|---|
| `UNI-TIPO-FICHAS` | Que sean 50, con ficha, conducta y equipo | Un tipo sin precio | falla: RECLUTA: ficha incompleta |
| `UNI-TIPO-DISTINTOS` | Que no haya dos con la misma ficha efectiva ni que decidan igual | Paramédico y Camillero con la misma decisión | falla: deciden igual |
| `UNI-TIPO-CONDUCTA` | Que cada uno haga lo suyo en su arena, medido | Morterista sin daño; Paramédico y Camillero que no deciden | falla: los tres no cumplen |
| `UNI-TIPO-NO-ES-COMUN` | Que un Fusilero o un Médico no cumplan esas arenas | Arena del Recluta que se cumple sola | falla: lo hacen el Fusilero y el Médico |
| `UNI-TIPO-OBSERVABLE (lenta)` | Que en las mismas 5 situaciones cada par difiera en 3 o más medidas visibles, y cada tipo también contra sí mismo sin conducta | Telemetrista y Teniente sin conducta | falla: 0 diferencias con y sin conducta |
| `UNI-TIPO-CRUZ (lenta)` | Que ningún otro tipo cumpla la arena ajena (2450; en parte cableado) | La misma arena floja | falla: la cumplen otros tipos |
| `UNI-TIPO-CLASES-DE-SIEMPRE` | Que las 10 clases y los números de Dominio y RTS sean los de `e5c7a317` (`clases_base.tsv`) | Explorador a ×1,25 de paso | falla: antes 1.2, ahora 1.25 |
| `UNI-TIPO-TIENDA` | Que cada tipo se ofrezca, se pague, llegue y piense, en los dos bandos | Antitanque fuera de la oferta | falla: no se ofrece |
| `UNI-TIPO-RTS` | Que cada tipo tenga botón, se entrene y salga | El Centinela sale como Recluta | falla: la unidad es otra |
| `UNI-TIPO-RTS-PELEA` | Que en el RTS pelee a su modo y obedezca la orden de atacar | Se quita el arreglo de `RtsOrdenes` | falla: decidió 0 de 160 cuadros |
| `UNI-TIPO-RIVALES` | Que de fábrica el rival no traiga especialistas y, con la opción, el comandante use los 50 | (1) no compra ninguno; (2) opción prendida de fábrica | falla: (1) usa 0 de 50; (2) el rival los trae de fábrica |
| `UNI-TIPO-RESERVA` | Que el cuerpo se reuse y no arrastre nada del tipo anterior | No se suelta el tipo al retirar | falla: retirado y sigue pensando |
| `UNI-TIPO-HUERFANAS` | Que ninguna obra llame a una conducta ya devuelta | No se cierran las obras | falla: Paracaidista, Guía de perro y Artillero |
| `UNI-TIPO-VEHICULO` | Que con un vehículo rival cerca la conducta decida | Sin el arreglo de `AiBrain.Vehiculos.cs` | falla: decidió 0 de 80 cuadros |
| `UNI-TIPO-CAIDA` | Que los 50 caigan 10 s, se levanten con su conducta y mueran como cualquiera | Se pierde la conducta al caer | falla: levantado sin su conducta |
| `UNI-TIPO-BATALLA` | 50 tipos cayendo, retirándose y cambiando sin errores | Se quita un control de nulo del Fortificador | falla: 7 excepciones |
| `UNI-TIPO-JUGADO` | Que el registro de Play tenga 50 × 4 lugares, sin excepciones, de este código | Cualquier cambio en `Tropa` | falla: la partida es de otra versión |
| `UNI-TIPO-JUGADO-JUEZ` | Que el juez del registro note faltas, fallas, excepciones y cortes | El juez no mira excepciones | falla: no nota las excepciones |
| `UNI-TIPO-POSE` | Que la pose para colgar equipo sea la de los prefabs | Un número cambiado | falla: Cabeza gira distinto |
| `UNI-OFERTA-01` (tocada) | Oferta de la tienda por página | Antitanque fuera de la oferta | falla: no está en ninguna sección |
| `UNI-OFERTA-04` (tocada) | Oferta del RTS por página | El panel no cambia de familia | falla: unidades dos veces |

`UNI-TIPO-BATALLA` corrió además con 250 semillas (45 s de pelea cada una), sin errores.

## Pruebas existentes tocadas
| Prueba | Medía antes | Mide ahora | Por qué no es más débil |
|---|---|---|---|
| `UNI-OFERTA-01` (tienda) | Que todo lo comprable estuviera en alguna sección | Lo mismo, recorriendo cada página de familia: además exige mínimo y máximo de filas por página y que no haya dos iguales | Sin páginas, los 50 no entraban en la lista de una sección. Todo lo anterior se sigue exigiendo, más lo nuevo. |
| `UNI-OFERTA-04` (panel del RTS) | Al menos 4 opciones, botones ≥ opciones, teclas sin repetir, ofertas distintas | Lo mismo por página, y que entre todas se ofrezca cada unidad **exactamente una vez** y que entren en los 15 botones | "Botones ≥ opciones" contaba también los de volver o cancelar; ahora se comparan los nombres. |

Ninguna prueba se salteó ni se aflojó. `UNI-TIPO-CRUZ` quedó en `coherencia_lentas.txt` (unos 10 min): corre siempre en el portón completo.

## Rendimiento
Medido en esta máquina (4 núcleos, 15 GB, sin GPU) con `MedirEscenas`, en pares alternados entre `be3c3a3f` (antes) y esta rama (después). Las filas crudas están en `sub31_rendimiento.tsv`. **No se agregó a `rendimiento_medicion.tsv`** porque esa tabla es de otra máquina.

Serie c, 5 pares de 600 cuadros, medianas:

| Escena | p50 ms | p95 ms | Basura mediana B/cuadro | Basura de sistemas nuevos B/cuadro |
|---|---|---|---|---|
| Dominio | 4,41 → 5,10 | 6,60 → 7,65 | 1076 → 1128 | 26 → 11 |
| Horda | 3,17 → 2,61 | 4,18 → 3,50 | 1002 → 878 | 167 → 158 |
| RTS | 6,69 → 5,93 | 11,49 → 9,83 | 370 → 340 | 43 → 27 |

Dominio subió, así que lo medí más, con 1800 cuadros por corrida:

| Serie | Pares | p50 ms | Diferencia media p50 | p95 ms | Diferencia media p95 |
|---|---|---|---|---|---|
| d: antes → después | 12 | 4,33 → 4,63 | +0,27 (peor en 10; p 0,11) | 6,43 → 6,70 | +0,36 (peor en 6; p 0,17) |
| e: control, mismo código en las dos carpetas | 12 | 4,64 → 4,49 | -0,01 (peor en 6; p 0,97) | 6,74 → 6,61 | +0,09 (peor en 6; p 0,75) |
| f: antes → después | 3 de 12 | 4,26 → 3,96 | -0,35 (peor en 0) | 5,53 → 5,34 | -0,38 (peor en 1) |
| d + f | 15 | 4,26 → 4,57 | +0,15 (peor en 10; p 0,33) | 6,37 → 6,61 | +0,22 (peor en 7; p 0,35) |

- **Veredicto: abierto.** Hay una posible suba de Dominio de 0,1 a 0,3 ms, no confirmada ni descartada. No hay corrección porque no encontré la causa: ningún sistema de esta rama aparece en el desglose y la suba se reparte entre los de siempre.
- La serie f iba a tener 12 pares. Se cortó en el tercero porque la coordinadora cerró la fase, no por lo que daba.
- En el control no aparece diferencia entre carpetas, así que no la explican. También muestra el ruido: con el mismo código hay pares que difieren 1,2 ms.
- La serie f corrió con los cambios del grabador (`Assets/ZzGrabador`), que no actúan en la medición.
- Las partidas no son iguales, las decide la IA. Que Horda y RTS den mejor no es una mejora buscada.

## Resultados
Portón completo sobre `b4dfa1d2` (código de `186e20ac`, con `be3c3a3f` adentro; `Tools/Linux/porton.sh p2`, 6379 s): **PORTON FALLA por una sola roja que no está en la línea base, `MIL-PRE-COSTO`.**

- Después del portón solo cambiaron el grabador (`GrabadorTipos.cs`), el clip y estos documentos: compiló en el build del player, pero no repetí el portón.
- Compilación: 0 errores. Suite: 0 fallas. Tutoriales jugados: 51 pasos.
- Coherencia: 677 pruebas, 15 rojas: 14 de la línea base y `MIL-PRE-COSTO`.
- ChecksTotal: 215 pruebas, 14 rojas, todas de la línea base.
- **`MIL-PRE-COSTO`** exige armar una pieza militar en 2 ms y dio 2,0023. Esta rama no toca nada de `Scripts/Mil`. La repetí sola, alternando `be3c3a3f` sin mi código y esta rama, cinco veces cada una: **falla las diez**, 2,11 a 2,40 ms sin mi código (mediana 2,19) y 2,22 a 2,41 con él (mediana 2,28). Es un tope de tiempo que esta máquina no alcanza. No lo aflojé ni lo anoté en la línea base: hay que correrla en la máquina de referencia.
- Portón anterior, sobre `4c9c21c8` y antes de fusionar: OK, con esa prueba en 1,92 ms, igual de justa.
- `VIDA-ZOM-COSTO` figura en la línea base y acá pasa. No la saqué: también depende de la máquina.
- Las `TOT-REN-*` leen la tabla de otra máquina: no juzgan esta rama. Para eso está la medición de arriba.

## Video
`Video/tipos.mp4` (3:55, `-bot tipos` sobre `585a1672`, player Linux con OpenGL): por cada familia, la página de la tienda, la escuadra desde arriba y un plano cercano de cada tipo con su nombre y lo que hace. Revisé un cuadro de cada uno de los 50: en 48 se ve al soldado de su bando con su equipo; en ese cuadro el Paramédico queda tapado por un contenedor y el Cazador de tanques, por humo.

- **Está armado para mostrarlos:** se los cura durante la toma, el que cae se repone, se agregan fusileros rivales y un blindado para el Cazador de tanques.
- En esta partida decidieron 49 de 50: el Mecánico no llegó a reparar nada. En la toma anterior lo hicieron los 50. La prueba jugada (`tipos_jugados.tsv`) los cubre a todos.
- Con el recorrido `-bot menu`, en un build anterior con el mismo código de juego, miré los paneles de Dominio y RTS: «RIVAL CON ESPECIALISTAS» se lee y no se encima con nada.
- El tramo del video final de la fase lo grabó la coordinadora aparte.

## Hallazgo fuera de esta parte: builds de horas
`SilhouetteOutlineFeature.cs` compila, pero Unity no lo asocia a su script (`MonoScript.GetClass()` da null, también tras reimportar). La entrada «SH-EL-01 Outline» de `VFXFinal_Renderer.asset` queda nula, URP cae con `NullReferenceException` en `RenderingLayerUtils.RequireRenderingLayers` y se pierde el recorte de sombreadores: 6.144 variantes por material en lugar de 128 o 256. Con todo, el build no terminaba en 2 h; sin esa entrada tardó unos 35 min, y 3 min los siguientes (solo OpenGL, con sombreadores ya compilados). **No está arreglado**: para el clip saqué la entrada de forma temporal, sin subirla. Es probable que el contorno de siluetas no se dibuje en el juego; no lo comprobé en pantalla.

## Qué no se hizo
- Animaciones ni modelos de arma nuevos por tipo.
- La conducta de los tipos en partidas en red.
- Los tipos en Bandera (rival), en la campaña y en Sal Negra.
- Medir la dificultad de Dominio y RTS con la opción "rival con especialistas".
- Medir en Dominio, Horda y RTS el resultado de cada tipo, no solo su estado.
- Revisar el equilibrio jugando: precios y números salen del catálogo original y de las arenas. Nadie jugó 50 tipos contra una persona.
- La prueba jugada (`UNI-TIPO-JUGADO`) lleva huella de `Scripts/Tropa`: **si otra rama toca esa carpeta, hay que rejugar** con
  `XVFB=1 Tools/Linux/unity_cola.sh jugar -executeMethod SP.EditorTools.JugarTipos.Jugar -tiposjugar` (unos 5 min).
