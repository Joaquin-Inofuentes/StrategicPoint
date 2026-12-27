# Soldados: fuentes y revisión de originalidad

## Origen de lo usado

- Diseño: `familias.md`, escrito para este proyecto. Los roles parten de oficios militares y civiles reales y genéricos.
- Equipo, animales y vehículos: mallas armadas por código con formas simples (`Vista/Equipo.cs` y `Vista/Familias/*.cs`), con una paleta de colores también generada por código.
- Animaciones propias y conductas: código (`Vista/Familias` y `Controlador/Familias`).
- Cuerpo y rig: el humanoide base que el juego ya tenía; este trabajo cambia sus proporciones por código. No se audita aquí el origen de ese cuerpo ni de sus animaciones base.
- Assets externos nuevos: ninguno. Los binarios que suman los commits de soldados son la escena del banco, el atlas JPG y el video del propio banco.
- Skills externas: ninguna, según el encargo. Esta revisión tampoco usó ninguna.

## Criterio de la revisión

Se marca un tipo cuando el nombre, el indicativo o la combinación de mecánica y aspecto reproduce un personaje, unidad o enemigo **concreto** de un juego o película. No cuentan como calco:

- los roles reales (médico, francotirador, ametrallador, escudero, zapador);
- las armas y equipos que existen o existieron;
- los tópicos que aparecen en muchas obras;
- una palabra común usada como indicativo, aunque alguna obra la use de nombre.

Alcance: 42 tipos programados (SOL-01 a SOL-42, fichas y código de siete familias) y 18 solo diseñados (SOL-43 a SOL-60). La comparación se hizo de memoria, sin búsqueda en internet ni revisión visual de los modelos; no es un dictamen legal.

## Resultado

No se encontró ningún calco claro: ningún nombre ni indicativo toma un personaje, y ningún tipo reproduce a la vez el aspecto y la mecánica de un diseño concreto. Hay tres parecidos parciales. Solo SOL-37 conviene cambiarlo; SOL-23 y SOL-58 quedan a criterio.

## Parecidos y rediseño propuesto

### SOL-37 PAVES (Escudero): cambio recomendado — APLICADO

Aplicado: pavés ancho y curvo de una pieza con puntal, sin alas (`Familia_Especiales.cs`).

- Se parece a: Montagne, de Rainbow Six Siege, cuyo escudo se despliega en paneles hasta cubrir el cuerpo entero para proteger a quienes avanzan detrás.
- Coincide: escudo de cuerpo entero, hojas que se abren como gesto propio, escuadra cubierta detrás, vulnerable por los flancos.
- Difiere: maza en vez de pistola, nombre e imagen de pavés medieval, sin equipo policial.
- Cambiar (el papel de escudero se conserva):
  1. Quitar el despliegue. Un solo pavés ancho y curvo, sin hojas laterales, con un puntal trasero abatible (el pavés histórico).
  2. En `plantar_paves`, en lugar de abrir las alas: clava la punta inferior, patea el puntal y da los dos golpes de maza. El pavés queda en pie solo y él puede apartarse un paso.
  3. En la ficha, el rasgo pasa a "Clava el paves con su puntal y la escuadra tira desde detras".
  4. Archivos: `EquiparPaves` y `ClipPaves` en `Vista/Familias/Familia_Especiales.cs`, la ficha `especiales.txt` y `familias.md`.

### SOL-23 TUERCA (Mecánico): opcional

- Se parece a: el Engineer de Team Fortress 2 (llave inglesa y caja de herramientas).
- Difiere: no construye torretas, no usa casco de obra ni antiparras, lleva careta de soldar y una llave desmesurada. Son los útiles normales de un mecánico.
- Si se quiere más distancia: cambiar la caja de la mano izquierda por un gato mecánico o un rollo de herramientas de lona a la cintura.

### SOL-58 TONEL (Saboteador): opcional

- Se parece a: el escondite de Snake en bidón o caja de la saga Metal Gear.
- Difiere: el disfraz de barril es un gag muy anterior y extendido; aquí es un tonel de madera con tapa de sombrero, y el objetivo es trabar armas.
- Si se quiere más distancia: cambiar el tonel por un disfraz no asociado a la saga, por ejemplo una parva de heno o un carrito de basura que empuja agachado.

## Tabla de los 60

| Código | Indicativo | Tipo | Estado | Veredicto | Observación |
|---|---|---|---|---|---|
| SOL-01 | YUNQUE | Ametrallador pesado con tripode | programado | Sin calco | Equipo de ametralladora pesada, arma real. |
| SOL-02 | PARABOLA | Morterista | programado | Sin calco | Morterista genérico. |
| SOL-03 | PUAS | Antitanque | programado | Sin calco | Cazacarros genérico con lanzacohetes. |
| SOL-04 | REPIQUE | Granadero rotativo | programado | Sin calco | Lanzagranadas de tambor, arma real. |
| SOL-05 | CENIT | Antiaereo de hombro | programado | Sin calco | Antiaéreo de hombro, rol real. |
| SOL-06 | TRUENO | Observador de artilleria | programado | Sin calco | Observador adelantado, rol real. |
| SOL-07 | BAYONETA | Fusilero | programado | Sin calco | Fusilero genérico. El indicativo es la palabra "bayoneta"; no toma nada del personaje Bayonetta. |
| SOL-08 | CASCOTE | Granadero | programado | Sin calco | Granadero; cocinar granadas es técnica y recurso común de muchos juegos. |
| SOL-09 | ARIETE | Brechero con escopeta | programado | Sin calco | Brechero con ariete y escopeta. No usa el martillo ni el aspecto de un operador concreto. |
| SOL-10 | HORQUILLA | Tirador designado | programado | Sin calco | Tirador designado con horquilla. |
| SOL-11 | CADENA | Ametrallador ligero | programado | Sin calco | Ametrallador ligero en marcha. Sin minigun ni el diseño del Heavy de Team Fortress 2. |
| SOL-12 | GRANIZO | Lanzacohetes | programado | Sin calco | El cajón de cuatro bocas recuerda al M202, que es un arma real, no una invención de ficción. |
| SOL-13 | RASTRO | Explorador | programado | Sin calco | Explorador con sombrero y cayado. |
| SOL-14 | SIGILO | Francotirador | programado | Sin calco | Francotirador con ghillie, arquetipo real. |
| SOL-15 | PARALAJE | Observador con telemetro | programado | Sin calco | Telémetro de coincidencia, instrumento histórico. |
| SOL-16 | LECHUZA | Comando nocturno | programado | Sin calco | Visor de cuatro tubos (equipo real) y ballesta. El visor de Splinter Cell es de tres lentes y aquí no hay el resto del traje. |
| SOL-17 | CAIDA | Paracaidista | programado | Sin calco | Paracaidista genérico. |
| SOL-18 | MEDUSA | Buzo tactico | programado | Sin calco | Buzo con arpón, genérico. |
| SOL-19 | SIEMBRA | Minador | programado | Sin calco | Zapador genérico. |
| SOL-20 | ESCOBA | Desminador | programado | Sin calco | Desminador real (detector y delantal). |
| SOL-21 | MECHA | Demoliciones | programado | Sin calco | Carrete y émbolo, imagen clásica del dinamitero. |
| SOL-22 | MURALLA | Constructor de coberturas | programado | Sin calco | Zapador con sacos. No construye torretas ni máquinas. |
| SOL-23 | TUERCA | Mecanico | programado | Parecido parcial, no obliga | Ver detalle: Engineer (Team Fortress 2). |
| SOL-24 | BRASA | Lanzallamas | programado | Sin calco | Lanzallamas de tres tanques esféricos y capucha. No lleva la máscara, traje ni hacha del Pyro, ni los lanzallamas de brazo del Firebat. |
| SOL-25 | PLASMA | Medico | programado | Sin calco | Médico genérico con suero. Sin rayo curativo ni uniforme reconocible. |
| SOL-26 | TRINEO | Camillero | programado | Sin calco | Camillero real. |
| SOL-27 | CARTUCHO | Municionero | programado | Sin calco | Aguador/municionero con balancín. |
| SOL-28 | ESTATICA | Radiooperador | programado | Sin calco | Radiooperador con antena de cuadro, equipo real. |
| SOL-29 | CANTIMPLORA | Abastecedor | programado | Sin calco | Porteador con torre de bultos. La silueta es la de un porteador real; no hay traje ni mecánicas de Death Stranding. |
| SOL-30 | VOLANTE | Conductor | programado | Sin calco | Carretilla motorizada, vehículo real. |
| SOL-31 | SABLE | Oficial | programado | Sin calco | Oficial con sable y gorra. Comparte el arquetipo del comisario (p. ej. Warhammer 40,000), pero sin gabán negro y rojo ni insignias; la hemicapa en un hombro lo separa. |
| SOL-32 | MEGAFONO | Sargento | programado | Sin calco | Sargento instructor, arquetipo general. |
| SOL-33 | ESTANDARTE | Abanderado | programado | Sin calco | Abanderado, rol histórico. |
| SOL-34 | SILBATO | Policia militar | programado | Sin calco | Policía militar de tránsito, rol real. |
| SOL-35 | PALOMA | Mensajero | programado | Sin calco | Mensajero ciclista, rol histórico. |
| SOL-36 | ZANGANO | Operador de dron | programado | Sin calco | Operador de dron, rol actual. |
| SOL-37 | PAVES | Escudero | programado | Parecido parcial, cambio recomendado | Ver detalle: Montagne (Rainbow Six Siege). |
| SOL-38 | SABUESO | Guia de perro | programado | Sin calco | Guía canino real (manga de mordida). |
| SOL-39 | FILTRO | NBQ con mascara | programado | Sin calco | Especialista NBQ genérico. |
| SOL-40 | GARROCHA | Cazador de tanques | programado | Sin calco | La pértiga con carga hueca es el arma histórica japonesa de estocada antitanque. |
| SOL-41 | GRANADERA | Guardia de elite | programado | Sin calco | Gorro alto y fusil de gala: tropa ceremonial real, no un diseño de juego o película. |
| SOL-42 | FAROL | Interrogador | programado | Sin calco | Interrogador con foco, tópico del cine policial sin personaje concreto. |
| SOL-43 | VENTISCA | Esquiador | solo diseño | Sin calco | Infantería de esquí, rol histórico. |
| SOL-44 | CORNISA | Escalador | solo diseño | Sin calco | Escalador con gancho y cuerda. |
| SOL-45 | LIANA | Machetero de selva | solo diseño | Sin calco | Machetero. La vincha evoca a Rambo por sí sola, pero sin arco, cuchillo ni aspecto del personaje. |
| SOL-46 | DUNA | Desierto con camello | solo diseño | Sin calco | Camellería real. El indicativo DUNA es palabra común; no hay elementos de Dune. |
| SOL-47 | NUTRIA | Anfibio | solo diseño | Sin calco | Anfibio con flotador. |
| SOL-48 | HERRADURA | Jinete | solo diseño | Sin calco | Jinete con sable. |
| SOL-49 | ORUGA | Tanquista | solo diseño | Sin calco | Tanquista a pie. |
| SOL-50 | BENGALA | Piloto | solo diseño | Sin calco | Piloto derribado. |
| SOL-51 | AFUSTE | Artillero de puerta | solo diseño | Sin calco | Artillero de puerta. |
| SOL-52 | ESCAPE | Motociclista | solo diseño | Sin calco | Motociclista con subfusil. |
| SOL-53 | REMO | Botero | solo diseño | Sin calco | Porteo de bote, práctica real. |
| SOL-54 | BULTO | Paracaidista de carga | solo diseño | Sin calco | Lanzador de suministros. |
| SOL-55 | HORCA | Miliciano | solo diseño | Sin calco | Miliciano improvisado; la placa vial como peto es un tópico postapocalíptico, no de una obra en particular. |
| SOL-56 | PONCHO | Guerrillero | solo diseño | Sin calco | Guerrillero con poncho. Sin sombrero ni cigarro del pistolero de la trilogía del dólar. El indicativo nombra la prenda. |
| SOL-57 | BOTIN | Mercenario | solo diseño | Sin calco | Mercenario con dos fusiles y maletín. |
| SOL-58 | TONEL | Saboteador | solo diseño | Parecido de idea, no obliga | Ver detalle: escondite en bidón/caja de Metal Gear. |
| SOL-59 | VIGIA | Centinela | solo diseño | Sin calco | Centinela con farol y campana. |
| SOL-60 | NOVATO | Recluta | solo diseño | Sin calco | Recluta con casco grande, gag universal. |
