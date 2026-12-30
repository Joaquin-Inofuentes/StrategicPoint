# sub31 — 50 tipos de soldado sobre los modelos originales (A15-02)

## Resumen en 10 palabras
Cincuenta tipos jugables, distintos y verificados; animaciones propias, no; red, parcial.

## Número real
- **50 tipos jugables**, cada uno con ficha, arma, equipo colgado y conducta propia, sobre los modelos originales (`Mesh_Fusilero`, `Mesh_Asalto`, `Mesh_Francotirador`, `Mesh_Flanqueador`, `Mesh_Medico`).
- **50 distintos medidos**: cada uno tiene una arena donde se mide lo que dice hacer. No la cumple un soldado común, ni ninguno de los otros 49 (2450 cruces).
- **50 jugados en Play** en la arena, Dominio, Horda y RTS: 200 de 200, 0 excepciones (`Docs/FASE_TOTAL/tipos_jugados.tsv`).
- **Animaciones: no hay 50.** Todos usan las del soldado original (locomoción, disparo, muerte) más cuatro gestos que ya existían: ninguno, apuntar, arrodillarse y tajar. Lo que cambia es cuándo y para qué los usan. No se hicieron clips nuevos.
- **El arma en la mano** es la primera de su arsenal original. La ballesta, el lanzallamas, el dron o el mortero se ven como equipo o como obra en el suelo, no como arma nueva en la mano.

## Los 50
"Dominio sí" = se compró en la tienda, llegó y **hizo lo suyo** (el estado propio de `JugarTipos.LoSuyo`). "Horda / RTS sí" = se compró o entrenó, apareció con el modelo original y mandó su conducta; ahí no se exige lo suyo. En Dominio 45 lo hicieron en la primera tanda y 5 necesitaron una segunda (la prueba admite hasta cuatro).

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
| Rival de Dominio | Los 50, uno de cada 3 reclutas de línea | `ComandanteIA`, recorre el catálogo salteando de familia. |
| Rival del RTS | Los del Cuartel (23), uno de cada 4 reclutas | `RtsIA`, igual para los dos bandos si los maneja la máquina. |

**Dónde no entran:** Bandera (su IA compra con `EstrategiaDeDominio.Lista`, que no toqué), la campaña y Sal Negra (enemigos puestos a mano por misión). **En red**, el tipo conserva vida, paso, arma y equipo, pero su conducta queda apagada: las decisiones viajan por el arma común y no hay mensaje para las obras (minas, parapetos, humo).

## Qué se tomó de `claude/vida-soldados` (1e06d6d8)
- **Tomado y adaptado:** los números de 50 de sus 60 fichas, las reglas de decisión de cada uno y la idea de sus bancos de prueba. Ahora se enganchan a `AiBrain.Conducta` del soldado común: mandan las órdenes, la posesión, los vehículos y las posturas.
- **Dejado:** `Vista/Esqueletos`, las proporciones, las poses propias, los modelos de arma en mano y todo lo que dependía de ellos.
- **Diez tipos que no entraron:** antiaéreo (casi nada vuela), buzo, carretilla sanitaria, esquiador, escalador, camello, anfibio, jinete, moto y botero. Piden agua, paredes o montura.

## Lo que la prueba encontró y se corrigió
- **RTS:** todo soldado que veía un rival recibía orden de ataque, y con ella la conducta propia no decidía: ahí un tipo peleaba como un fusilero con otro nombre. En la primera corrida solo 13 de 50 llegaron a decidir (parte de los 37 restantes fue porque la partida terminaba antes; no separé cuántos). Ahora `RtsOrdenes.Pelear` los suelta a su modo; si en 2,5 s no hacen nada, pelean como todos. La orden de quien juega sigue mandando.
- **Obras sin dueño:** un afuste, un perro o un salto seguían vivos cuando el cuerpo volvía a la reserva, y movían la conducta de otro soldado (12 120 excepciones en una corrida). Ahora se cierran al soltar la conducta. También se limpian al cambiar de mapa.
- **Cuatro nulos** cuando desaparecía un compañero o un rival en mitad de la acción: Artillero, Fortificador, Mensajero y Lanzacohetes. Uno salió jugando y tres los encontró `UNI-TIPO-BATALLA`.
- **Cazador de tanques:** esperaba para siempre si el vehículo estaba quieto. A los 5 s va él.
- **Granadero rotativo:** ahora reparte sus descargas entre el blanco y el que tiene al lado.
- **Costo:** los rayos de visión se tiran una vez y valen 0,15 s; la búsqueda de filas del Lanzacohetes, cada 0,5 s.

## Pruebas nuevas
Defectos plantados en `HEAD` y revertidos; la columna dice lo que respondió cada prueba.

| Prueba | Qué mide | Defecto plantado | Respuesta |
|---|---|---|---|
| `UNI-TIPO-FICHAS` | Que sean 50, con ficha, conducta y equipo | Un tipo sin precio | falla: RECLUTA: ficha incompleta |
| `UNI-TIPO-DISTINTOS` | Que no haya dos con la misma ficha efectiva ni que decidan igual | Paramédico y Camillero con la misma decisión | falla: deciden igual |
| `UNI-TIPO-CONDUCTA` | Que cada uno haga lo suyo en su arena, medido | Morterista sin daño; Paramédico y Camillero que no deciden | falla: los tres no cumplen |
| `UNI-TIPO-NO-ES-COMUN` | Que un Fusilero o un Médico no cumplan esas arenas | Arena del Recluta que se cumple sola | falla: lo hacen el Fusilero y el Médico |
| `UNI-TIPO-CRUZ (lenta)` | Que ningún otro tipo cumpla la arena ajena (2450) | La misma arena floja | falla: la cumplen otros tipos |
| `UNI-TIPO-CLASES-DE-SIEMPRE` | Que las 10 clases y los números de Dominio y RTS sean los de `e5c7a317` (`clases_base.tsv`) | Explorador a ×1,25 de paso | falla: antes 1.2, ahora 1.25 |
| `UNI-TIPO-TIENDA` | Que cada tipo se ofrezca, se pague, llegue y piense, en los dos bandos | Antitanque fuera de la oferta | falla: no se ofrece |
| `UNI-TIPO-RTS` | Que cada tipo tenga botón, se entrene y salga | El Centinela sale como Recluta | falla: la unidad es otra |
| `UNI-TIPO-RTS-PELEA` | Que en el RTS pelee a su modo y obedezca la orden de atacar | Se quita el arreglo de `RtsOrdenes` | falla: decidió 0 de 160 cuadros |
| `UNI-TIPO-RIVALES` | Que el comandante de Dominio y la IA del RTS los usen | El comandante no compra especialistas | falla: usa 0 de 50 |
| `UNI-TIPO-RESERVA` | Que el cuerpo se reuse y no arrastre nada del tipo anterior | No se suelta el tipo al retirar | falla: retirado y sigue pensando |
| `UNI-TIPO-HUERFANAS` | Que ninguna obra llame a una conducta ya devuelta | No se cierran las obras | falla: Paracaidista, Guía de perro y Artillero |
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
Medido en esta máquina (4 núcleos, 15 GB, sin GPU), `MedirEscenas`, 600 cuadros, tres pares alternados entre `e5c7a317` (antes) y esta rama (después). Entre paréntesis, las tres pasadas. **No se agregó a `rendimiento_medicion.tsv`** porque esa tabla es de otra máquina.

| Escena | p50 ms antes → después | p95 ms antes → después | Basura mediana B/cuadro | Basura de sistemas nuevos B/cuadro |
|---|---|---|---|---|
| Dominio | 4,31 → 4,24 | 6,61 (6,61 / 5,80 / 6,72) → 7,13 (7,15 / 5,53 / 7,13) | 1148 → 1184 | 175 → 27 |
| Horda | 2,23 → 2,28 | 3,01 (2,35 / 3,74 / 3,01) → 2,65 (2,65 / 3,07 / 2,65) | 878 → 878 | 87 → 88 |
| RTS | 5,08 → 4,85 | 10,93 (10,93 / 13,27 / 10,37) → 8,92 (10,20 / 8,01 / 8,92) | 435 → 304 | 35 → 24 |

- El p95 de Dominio sube 0,5 ms en la mediana, pero las pasadas se pisan: la mejor de las seis es de esta rama. Con tres pares no puedo afirmar ni descartar una suba chica.
- Las partidas no son iguales (las decide la IA), así que RTS "mejor" tampoco es una mejora que haya buscado.

## Resultados
Portón completo sobre `4c9c21c8` (`Tools/Linux/porton.sh p1`, 4516 s): **PORTON OK**.

- Compilación: 0 errores.
- Suite: 0 fallas.
- Coherencia: 647 pruebas (631 + 16 nuevas), 13 rojas, **todas de la línea base**; ninguna nueva.
- ChecksTotal: 211 pruebas, las mismas 13 rojas.
- Antes de empezar, en `e5c7a317` en esta máquina: suite 0 fallas, 596 pruebas en modo rápido, las mismas 13 rojas.
- `VIDA-ZOM-COSTO` ya no falla acá, pero no la toqué: es un umbral de tiempo y depende de la máquina. No la saqué de la línea base.
- Las `TOT-REN-*` leen la tabla de otra máquina: no juzgan esta rama. Para eso está la medición de arriba.

## Video
PENDIENTE

## Qué no se hizo
- Animaciones ni modelos de arma nuevos por tipo.
- La conducta de los tipos en partidas en red.
- Los tipos en Bandera (rival), en la campaña y en Sal Negra.
- Revisar el equilibrio jugando: precios y números salen del catálogo original y de las arenas. Nadie jugó 50 tipos contra una persona.
- La prueba jugada (`UNI-TIPO-JUGADO`) lleva huella de `Scripts/Tropa`: **si otra rama toca esa carpeta, hay que rejugar** con
  `XVFB=1 Tools/Linux/unity_cola.sh jugar -executeMethod SP.EditorTools.JugarTipos.Jugar -tiposjugar` (unos 5 min).
