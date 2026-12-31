# sub34 — rojas conocidas: basura por cuadro, mediana y dificultad adaptativa

## Resumen en 10 palabras
Una verde; el resto baja pero sigue roja; adaptativa sin arreglo.

## Estado de cada roja

| Roja | Antes (tabla `258080e4`) | Ahora (tabla `77ca99c9`) | Veredicto |
|---|---|---|---|
| `TOT-REN-SEC-MOTO` | 6 B | 0 B (tres pasadas: 0, 0, 0) | **verde** |
| `TOT-REN-OLAS-BESTIARIO` | 617 B | 160 B (otras pasadas con el arreglo: 88 y 81; con el código de antes: 83, 1 y 777) | **sigue roja**. Ya no se arma ninguna bestia en la ola. Lo que queda es de La Plaga, que también corre en ese modo: cada ataque arma su zona (unos 25 objetos y, la primera vez de cada medida, su malla) y crea su ficha y sus cierres. Reusar esos dibujos no es directo: los ataques les cuelgan piezas propias |
| `TOT-REN-HORDA` | 87 B | 2 B | **sigue roja**. Los 87 B eran el texto de la ola rearmado en cada cuadro. Quedan 1–2 B: una cadena nueva por segundo de cuenta regresiva. Con la ventana en plena ola la escena pedía 1206 B (medido antes del arreglo); **no volví a medir una ventana en plena ola después**, así que no tengo ese número |
| `TOT-REN-RTS` | 53 B | 37 B (otras pasadas: 40, 46, 48) | **sigue roja**. Más de veinte orígenes de 1 a 5 B: texto de HUD que no se había mostrado antes, nombre de cada unidad nueva, líneas de registro, y la interfaz de Unity al reencender un cuerpo de la reserva. No los ataqué uno por uno |
| `TOT-REN-BANDERA-RIO` | 42 B | 15 B (otras: 27, 35) | **sigue roja**. Reencender un cuerpo de la reserva (7–15 B, `Image.OnEnable`/`Text.OnEnable` de Unity), registro de cada muerte (8–13 B), torreta comprada (6 B) |
| `TOT-REN-BANDERA-CANTERA` | 39 B | 46 B (otras: 50, 52) | **sigue roja**, sin mejora medible: lo mismo que Río; depende de cuántas compras caen en la ventana |
| `TOT-REN-BASURA-NUEVA` | 18 escenas con basura | 18 escenas (lista abajo) | **sigue roja**. Bajan dominio 303 → 7, zombi_n2/5/6/7 y nivel5. **Suben** `olas_playa` 0 → 130 (un ataque de La Plaga cayó en la ventana), `libreta_dominiobruma` 1 → 850 (aparecen infectados de misión en la ventana: su primer armado sigue siendo en partida) y zombi_n1/3/4 (Sal Negra crea el soldado anfitrión de cada infectado nuevo en partida: es de otra sesión, no lo toqué) |
| `TOT-REN-MEDIANA` | NO VERIFICADA | NO VERIFICADA | **sigue roja: no la corrí**. Pide `porton.sh --rendimiento`: base y HEAD medidos en la misma corrida (3 pares cortos por escena y 10 pares completos de las sospechosas: horas) y el sello vale solo para el commit exacto medido. Cualquier commit posterior, incluida la unión, la devuelve a NO VERIFICADA: desde una rama hija no se puede entregar verde |
| `TOT-REN-MEDIANA-VERSIONADA` | NO VERIFICADA | NO VERIFICADA | **sigue roja**, por lo mismo (lee el mismo sello) |
| `TOT-DDA-CAMBIO` | 0,48 → 0,45 | 0,48 → 0,45 | **sigue roja**, causa medida (abajo) |
| `TOT-DDA-CONVERGE` | 0,45 / 1,17 / 0,90; experto 0,27 | igual | **sigue roja**, sin cambio |
| `TOT-DDA-ACERCA` | dominio 0,050 → −0,060 | igual | **sigue roja**, no tocada |
| `TOT-DDA-BANDA` | 48 de 90 en banda | igual | **sigue roja**, no tocada |

## Qué estaba mal y qué cambié (por qué pedía memoria cada cosa)

Método: `MedirEscenas -pilas si`, el mismo medidor que usa la prueba. Le agregué a esa salida (solo a la de `-pilas si`, no cambia ninguna cifra) la marca `[N …]` con los marcos de la pila que son de un sistema nuevo: antes mostraba 3 marcos y escondía quién llamaba.

| Dónde | Qué pasaba | Qué hice | Medido |
|---|---|---|---|
| `Core/ActorRegistry.All` | Devolvía `IReadOnlyList`: cada `foreach` sobre la interfaz encaja el enumerador (40 B). Hay 286 recorridos así en el juego; en Horda, `KitDeEnemigo.BuscarBlanco` (uno por infectado y por cuadro) daba 139 B por cuadro | Devuelve la lista misma (`List<Soldier>`); ningún sitio de llamada cambia | La línea desaparece de todas las pilas |
| `Horda/HordaDirector.ActualizarTexto` | Armaba el texto «OLA n · QUEDAN m» en cada cuadro | Solo cuando cambia lo que dice | 87–96 B → 1 B por cuadro (queda una cadena nueva por segundo de cuenta regresiva) |
| Horda e infectados de misión (`Tropa/ReservaDeSoldados`, `FabricaDeSoldados`, `Enemigos/KitDeEnemigo`, `Horda/EnemigoInfectado`) | `ReservaDeSoldados.Devolver` rechazaba a todo enemigo especial: cada infectado se llevaba un cuerpo precalentado y al morir se destruía. Agotada la reserva, cada aparición instanciaba un soldado entero, le tomaba una foto que nunca se usaba y armaba el modelo | El infectado se fotografía ya montado y vuelve a la reserva por especie; al salir solo se le pone la vida de la ola (`Rearmar`). Sin reserva activa, todo igual que antes | En una ventana en plena ola: 1206 B por cuadro antes. Después: ver «lo que no está bien» (las primeras apariciones de cada especie siguen armando) |
| `Bestiario/ReservaDeBestias`, `BestiarioEnOlas` | La supervivencia con bestiario sortea entre 106 tipos y cada tipo se armaba (decenas de objetos, mallas y materiales de su medida) la primera vez que aparecía, en plena ola | Se arman al armarse la arena (o al prender el modo), tantos por tipo como pueden estar vivos a la vez | Era lo que daba 617 y 777 B por cuadro |
| `Bestiario/Peligros` | Cada ataque creaba una ficha y un texto de clave con formato; guardar el dibujo leía `go.name` (otra cadena) | Fichas reusadas y clave numérica. De paso: el dibujo de un peligro retirado por el tope mientras se lo procesaba se guardaba dos veces | — |
| `Vida/Zombis/Controlador/PlagaEnJuego` | Cada especial de La Plaga se armaba entero al aparecer (uno cada 24 s) y se destruía a los 45 s de retirado | Uno por tipo elegible, armado al empezar la partida; vencido el entierro vuelve a la reserva | `olas_estacion` 402–447 B → 0 |
| `Mil/Vfx` (`FxMil`, `EnganchesMil`, `LienzoNucleo`, `PrecargaMil`) | El primer efecto de cada clave creaba su instancia reciclable, elegía variante (un texto) y resolvía nombres de capa | Todo eso se prepara al cargar el nivel | Las tres secuencias: 1–6 B → 0 |
| `Ambiente/Modos/ClimaEnModos` | El peligro del nivel se creaba apagado y armaba su modelo en la primera activación: el helicóptero de Nivel 4, al sonar la alarma | Se arma al colocarlo, con el nivel | `nivel4` 413 B (medido con el código de antes) → 0 |
| `Combat/WeaponHolder` | El material compartido de cada color de arma se creaba con el primer soldado que la usaba (unos 13 KB) | Se crean al cargar la escena | `bandera_cantera`: 22 B por cuadro menos |

Dos cambios chicos los deshice: llenar los pools de `Vfx/VfxNucleo` al cargar y crear el camino del civil al montarlo. `TOT-VFX-COSTO` y `VIDA-CIV-EMPEORA` llevan la huella de esas carpetas y obligaban a rehacer sus mediciones por 1 B.

Prueba nueva: `UNI-RESERVA-03` (un infectado muere, vuelve a la reserva y sale otro de su especie: mismo cuerpo, número nuevo, vida de la ola, modelo en pie, nada del cuerpo humano a la vista, cerebro anulado; otra especie no se lleva ese cuerpo; sin reserva se destruye).

## Mediciones

Tabla versionada nueva: `Docs/FASE_TOTAL/rendimiento_medicion.tsv`, 45 escenas, una pasada, commit `77ca99c9`, 2026-12-30 21:52 UTC, máquina de 4 núcleos (arranque `c6eff3ef`). Es otra máquina que la de la tabla anterior: los milisegundos no se comparan entre las dos.

Solo las escenas donde algo cambió o queda basura (el resto está en 0 antes y ahora):

| Escena | gc_nuevos antes (B/cuadro) | ahora | p50 ms ahora | p95 ms ahora | recarga ms antes → ahora |
|---|---|---|---|---|---|
| gameplay | 1 | 1 | 3.60 | 6.08 | 1792 → 1751 |
| operacion | 1 | 2 | 8.30 | 11.40 | 10943 → 10073 |
| nivel3 | 0 | 1 | 2.50 | 5.76 | 820 → 767 |
| nivel4 | 0 | 0 | 2.25 | 2.61 | 920 → 947 |
| nivel5 | 5 | 2 | 2.37 | 5.02 | 916 → 772 |
| olas_estacion | 0 | 0 | 3.03 | 4.20 | 496 → 747 |
| olas_playa | 0 | 130 | 1.73 | 2.18 | 490 → 780 |
| rts | 53 | 37 | 6.40 | 13.00 | 761 → 743 |
| secuencia_moto | 6 | 0 | 0.59 | 0.88 | 495 → 546 |
| secuencia_lancha | 0 | 0 | 0.94 | 1.34 | 440 → 728 |
| secuencia_artillero | 0 | 0 | 0.50 | 0.73 | 389 → 466 |
| horda | 87 | 2 | 2.05 | 2.31 | 872 → 1091 |
| olas_bestiario | 617 | 160 | 2.36 | 3.12 | 477 → 1173 |
| derrumbe_nivel3 | 5 | 5 | 2.72 | 6.20 | 779 → 917 |
| derrumbe_nivel5 | 4 | 2 | 2.66 | 6.57 | 787 → 855 |
| zombi_n1 | 12 | 21 | 2.20 | 2.99 | 1066 → 822 |
| zombi_n2 | 19 | 4 | 2.27 | 3.47 | 1061 → 843 |
| zombi_n3 | 5 | 8 | 2.13 | 2.90 | 952 → 722 |
| zombi_n4 | 12 | 22 | 1.96 | 2.77 | 773 → 727 |
| zombi_n5 | 9 | 3 | 2.28 | 3.13 | 861 → 779 |
| zombi_n6 | 28 | 4 | 2.73 | 4.00 | 831 → 730 |
| zombi_n7 | 14 | 4 | 2.42 | 3.40 | 774 → 674 |
| dominio | 303 | 7 | 3.24 | 4.26 | 977 → 966 |
| bruma | 29 | 23 | 2.84 | 3.88 | 1007 → 995 |
| bandera_rio | 42 | 15 | 2.88 | 3.35 | 1146 → 950 |
| bandera_cantera | 39 | 46 | 3.07 | 4.94 | 1188 → 989 |
| libreta_bandera_rio | 1 | 0 | 2.96 | 4.31 | 757 → 681 |
| libreta_dominio | 1 | 1 | 2.77 | 3.77 | 955 → 767 |
| libreta_bandera_cantera | 1 | 0 | 3.00 | 4.19 | 813 → 752 |
| libreta_dominiobruma | 1 | 850 | 3.10 | 4.11 | 906 → 790 |

- **Una pasada no alcanza para estas cifras.** La basura depende de qué eventos caen en los 600 cuadros: `horda` dio 88 y 1206 B con el mismo código según si la ventana caía en la preparación o en la ola; `olas_bestiario` 1, 83, 617 y 777. Por eso doy las otras pasadas en la tabla de arriba.
- En 0: 22 de 45 escenas (antes 21). El tope pide menos de 0,5 B por cuadro, o sea menos de 300 B en toda la ventana.
- **`operacion`**: la pasada de la tabla completa dio p50 10,14 / p95 18,48 ms (tope 16). Medí aparte base contra rama, alternadas: base 7,75 / 11,85 y 8,46 / 12,35; rama 8,30 / 11,40 y 6,46 / 9,60. No hay regresión. La fila versionada es la mediana por p95 de las tres pasadas de la rama (8,30 / 11,40). Las cinco están en `sub/sub34_operacion.tsv`. No sé por qué la primera salió alta; fue la primera sesión del Editor después de recompilar.
- **Carga**: armar de antemano cuesta al entrar. `olas_bestiario` 477 → 1173 ms de recarga (unos 170 cuerpos de bestia), las olas comunes 490 → 750–780 ms (La Plaga). `TOT-REN-CARGA` sigue en verde (tope 12 088 ms; la escena nueva más lenta, 2884 ms).
- Todas las escenas con p95 bajo 16 ms (la más alta, `rts` con 13,00); peor cuadro de los derrumbes 58, 26 y 59 ms (tope 100).


## Dificultad adaptativa: por qué no hay arreglo

No toqué el controlador ni la simulación de las pruebas. `Huella` igual, así que `dda_campana.tsv` sigue valiendo.

- **`TOT-DDA-CAMBIO`** — causa medida con la traza `ADAPT` de la propia prueba (semilla 100): mientras juega el experto el soldado medido no recibe daño y nadie cae en 243 s («sin daño 243 s, daño/min 0,00, caídas 0+0») y el nivel sube +0,03 cada 10 s hasta 0,60. Al pasar a novato hay **una sola evaluación** antes de que la partida termine: «vida 65 %, caídas 1+1, daño/min 16,80», nivel 0,60 → 0,45. La partida se pierde antes de la evaluación siguiente (olas superadas: 6). El controlador baja como mucho 0,15 por evaluación (y la misma prueba falla si baja más de 0,30 en los dos primeros pasos): para llegar a −0,20 desde 0,48 hacen falta 5 evaluaciones, unos 20 s de pelea que la partida no dura. Con las 20 semillas ya versionadas pasa 8 de 20. El arreglo estaría en cuánto aguantan los bots o la arena, que es la simulación de la prueba.
- **`TOT-DDA-CONVERGE`** — sin cambio: 0,45 / 1,17 / 0,90 de vaivén en el último tercio y nivel final del experto 0,27. Es el mismo mecanismo de arriba (subida lenta sin daño, caída en escalones al derrumbarse la escuadra, que ocurre justo en el último tercio). No probé variantes nuevas: las once anteriores están en `dda.md`.
- **`TOT-DDA-ACERCA` y `TOT-DDA-BANDA`** — leen la tabla de 180 partidas. No cambié ganancias, no la volví a medir (más de una hora en Play) y no tengo una causa demostrada.

## Lo que no está bien o no se sabe

- **Horda, primeras apariciones.** Un infectado vuelve armado recién en su segunda vida. Hasta que la pila de cada especie alcanza los que hay vivos a la vez, cada aparición sigue armando el modelo y tomando la foto en partida. No armé infectados de antemano al cargar. Lo mismo vale para los infectados de las misiones de La Libreta (`libreta_dominiobruma` 850 B).
- **El infectado reusado no lo vi dibujado.** `UNI-RESERVA-03` comprueba por lógica que no queda nada del cuerpo humano a la vista y que el modelo vuelve a su pose; no hay captura ni lo jugó una persona.
- **Defecto mío encontrado y corregido en el camino** (`77ca99c9`): los cuerpos armados de antemano llevan adentro un soldado rival con la vida entera, y el barrido del registro (`ActorRegistry.Rebarrer`, que mira también lo apagado) lo habría dado de alta como rival vivo. Ahora quedan marcados como guardados hasta que aparecen. Lo detecté leyendo el código, no por una prueba: ninguna prueba cubre «un cuerpo guardado no cuenta como rival».
- **`UNI-TIPO-OBSERVABLE` depende del orden.** Sola pasa, en base y en mi rama. Con todo el grupo (`-coh UNI-TIPO`) falla igual en las dos: «Fusilero se distingue de sí mismo en 3 medidas (daño@1, rivales tocados@1, tiros@1)». La medí sobre `658ab210` en una copia aparte: no es de esta rama. No busqué qué prueba anterior deja el estado.
- **`VIDA-CIV-EMPEORA` está roja y no figura en la línea base, pero no es de esta rama.** Dice «los civiles cambiaron después de medir (e3cce92a): Esqueletos.meta». Ese `.meta` ya difiere entre `e3cce92a` y la base `658ab210` (`git diff --name-only e3cce92a 658ab210 -- Assets/_Project/Scripts/Vida/Civiles`); en `caad5309` no difería. Hay que volver a medir los pares de civiles o revisar ese `.meta`. Mi único cambio en esa carpeta lo deshice.**
- **Corredor de tutoriales sin salida ante una derrota.** En una de las cuatro corridas de la lista completa (tres de mi rama, una del base) la escuadra perdió la ola 1 del tutorial de bestiario y `JugarTutoriales` quedó 23 minutos esperando el paso «SOBREVIVÍ LA OLA». Fue con el código anterior al arreglo de los anfitriones; no sé si ese defecto influyó. Las otras tres completaron todo; la última, sobre `3025362a`, con 64 pasos OK.
- **Los archivos grandes (LFS) no venían descargados** en este contenedor: 4993 punteros, entre ellos los terrenos de Dominio y Bruma («Terrain has no valid TerrainData» 345 000 veces en el registro). Lo noté a los 40 minutos; todo lo medido antes lo descarté. `Tools/Linux/instalar_unity.sh` no los baja: hace falta `git lfs pull -I "Assets/**,Packages/**,ProjectSettings/**"`.
- **No probado en red.** La reserva de infectados y los cuerpos armados de antemano corren del lado de quien tiene la autoridad; no jugué con invitado.
- **`linea_base.tsv` sin tocar.** `TOT-REN-SEC-MOTO` sale de las rojas conocidas; la línea base la regenera quien une (`porton.sh --guardar`).
- **Toqué `Tutorial/Modos/ModoBestiario.cs`** (una línea: la arena avisa a la reserva de bestias al armarse). `ArenaDeOlas.cs` y `BotDeOlas.cs` no los toqué.
- El Editor se cayó una vez (SIGSEGV al encadenar escenas, en `olas_playa` después de `olas_estacion`); el guion de medición que usé reintenta lo que falta. En la pasada final no cayó.


## Pruebas corridas

Sobre `3025362a` (código de `77ca99c9` más la tabla), `Tools/Linux/porton.sh sub34f --rapido`, 1178 s:
- Compila: 0 errores CS. Suite: OK.
- Coherencia: 654 comprobaciones, 14 rojas, 38 lentas salteadas. Rojas: las 12 conocidas de este encargo que siguen (DDA ×4, REN ×8), `TOT-HIS-CAMPANA` (conocida, de sub17) y `VIDA-CIV-EMPEORA` (no listada; ver arriba). `TOT-REN-SEC-MOTO` ya no figura. Repositorio sin cambios tras la corrida.
- El portón termina en «FALLA» por esa roja no listada.

Las lentas que la rápida saltea, por prefijo (sobre `f4d340d3`/`1f9e2fae`, antes del arreglo de los anfitriones): `TOT-RED-SIMULADA` 14/14, `TOT-BES` 10/10, `TOT-SEC` 21/21, `TOT-MOBA` 11/11, `COH-MOBA` 9/9, `COH-CTF` 12/12, `TOT-VFX` 7/7, `TOT-UI-MODOS` 6/6, `TOT-GOAP` 10/10, `COH-ZOM` 36/36, `COH-SEC` 8/8, `COH-BES` 21/21, `UNI-TIPO` 18/19 (la que falla es `UNI-TIPO-OBSERVABLE`, ver arriba).

Después del arreglo de los anfitriones (`77ca99c9`): `COH-BES` 21/21, `TOT-BES` 10/10, `COH-ZOM` 36/36, `VIDA-ZOM` 13/13, `UNI-RESERVA` 3/3, `HOR-` 7/7.

Jugado en Play:
- `JugarTipos` (los 50 tipos en arena, Dominio, Horda y RTS) con la reserva nueva: 200 filas OK, 0 excepciones, 264 s. `UNI-TIPO-JUGADO` en verde con la huella nueva (`tipos_jugados.tsv` versionado).
- `JugarTutoriales` (10 modos) sobre `3025362a`: 64 pasos OK; `TOT-TUT` 7/7 y `TOT-RTS` 3/3.

No corrí: la coherencia entera, `porton.sh --rendimiento`, ni `CalibracionDeEncuentros`.


## Archivos tocados

Código: `Core/ActorRegistry.cs`, `Tropa/FabricaDeSoldados.cs`, `Tropa/ReservaDeSoldados.cs`, `Enemigos/KitDeEnemigo.cs`, `Horda/EnemigoInfectado.cs`, `Horda/HordaDirector.cs`, `Bestiario/BestiarioEnOlas.cs`, `Bestiario/ReservaDeBestias.cs`, `Bestiario/Peligros.cs`, `Tutorial/Modos/ModoBestiario.cs`, `Vida/Zombis/Controlador/PlagaEnJuego.cs`, `Mil/Juego/PrecargaMil.cs`, `Mil/Vfx/Controlador/FxMil.cs`, `Mil/Vfx/Controlador/EnganchesMil.cs`, `Mil/Vfx/Vista/LienzoNucleo.cs`, `Ambiente/Modos/ClimaEnModos.cs`, `Combat/WeaponHolder.cs`.

Herramienta y prueba: `Editor/Rendimiento/MedirEscenas.cs` (texto de `-pilas si`), `Tropa/Editor/ChecksCoherencia.ReservaEspecial.cs` (+ `.meta`).

Datos: `Docs/FASE_TOTAL/rendimiento_medicion.tsv`, `Docs/FASE_TOTAL/tipos_jugados.tsv`, `Docs/FASE_TOTAL/sub/sub34_operacion.tsv`, este informe.

