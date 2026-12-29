# sub27: reserva de soldados precalentados

## En 10 palabras
Reserva funcionando; basura bajó mucho; las tres siguen rojas.

## Qué quedó
- `Tropa/ReservaDeSoldados.cs`, enganchada en `FabricaDeSoldados.Crear` y `Retirar`. Activa solo jugando y sin red, en Dominio, Bandera y RTS.
- Se precalientan en la carga (20 por bando en Dominio y Bandera, 32 en RTS). El retirado se guarda 2 s como mínimo antes de volver.
- "Limpio" sale de una foto al nacer (campos de sus componentes `SP.*`, jerarquía y encendidos), no de una lista a mano. Los especiales (`EnemigoDeCampo`) se destruyen como antes.
- `UNI-RESERVA-01` compara campo por campo un reusado contra uno recién hecho. Sin la restauración falla (probado).

## Medición (bytes por cuadro de sistemas nuevos)
| Escena | Versionada | Antes, hoy (2 corridas) | Después (2 corridas) |
|---|---|---|---|
| rts | 907 | 326 y 823 | 186 y 298 |
| bandera_rio | 1186 | 1321 y 1153 | 427 y 297 |
| bandera_cantera | 1983 | 1078 y 962 | 475 y 291 |

La partida varía bastante entre corridas. `TOT-REN-*` leen `rendimiento_medicion.tsv`, que no toqué: seguirán mostrando los números viejos, y con los nuevos tampoco llegan a 0.

## De dónde sale lo que queda
Las líneas son las del profiler y señalan el método, no la instrucción exacta.
- **Efectos (RTS, lo más grande, ~140 B):** `Efectos`/`Vfx`: `NucleoMil.cs:65`, `CatalogoDeVista.cs:149`, `KitDeAmbiente.cs`, `ParticleMaterialFactory.cs:77`, `LienzoNucleo.cs:20`, `FamiliaFx.cs:273`, `Familia_ExplosionMortero.cs:61`.
- **Volver a encender un soldado (~30 a 60 B):** las suscripciones piden memoria en `Core/EventBus.cs:127`, llamadas desde `SoldierAnimatorDriver.cs:239`, `HealthBarView.cs:95`, `UnitLocatorCylinder.cs:260` y otras vistas.
- **Bandera:** `GameLog` en `Dominio/DominioDirector.cs` (`AlMorirDeVerdad`), y la torreta comprada en `EmplazamientoDeTorreta.cs:38` (material nuevo).
- **RTS:** el panel de comandos se rehace al cambiar la selección (`RtsControles.cs:271`, ~32 B) y los textos del HUD.
- En algunas corridas, la compra de vehículos (`Vehicle.cs:426`): los vehículos no tienen reserva.

## Cambios fuera de Tropa, Rts y Estandarte
- `Actors/Soldier.cs`: marca `EnReserva`.
- `Core/ActorRegistry.cs`: `Rebarrer` saltea los guardados. Sin esto daba de alta a los apagados y había 8 soldados vivos menos en juego.
- `Dominio/DominioDirector.cs`: activa la reserva.
- `Dominio/TiendaDeUnidades.cs`: `Olvidar` (un reusado contaba dos veces contra el cupo) y no duplicar las vistas.

## Cómo se probó
- Portón `--rapido`: compila; las rojas de coherencia son las de la línea base. La única nueva (dos `Transform.Find` de la reserva, en la suite) se corrigió y la suite volvió a dar 0 fallas. No repetí el portón entero después de ese arreglo.
- Después del arreglo: `UNI-*` 24 en verde y `COH-CTF-*` en verde, con 04 y 04B. `COH-RTS-*` en verde en el portón.
- El "antes" de las pruebas de partida es la línea base, no una corrida propia.
- Dominio en juego: sin excepciones; 25 y 26 vivos con reserva, 23 sin ella (una corrida).
- No lo jugó una persona, y no se probó en red (la reserva se apaga).

## Segunda vuelta (pedida por el coordinador, sobre 7537cea6)

### En 10 palabras
Basura casi por el piso; 0 B todavía no se alcanza.

### Bytes por cuadro de sistemas nuevos
| Escena | Tabla versionada | Tras la primera vuelta | Ahora (2 corridas) |
|---|---|---|---|
| rts | 907 | 186 y 298 | 328 y 336 (80 en una corrida sin construir vehículo) |
| bandera_rio | 1186 | 427 y 297 | 156 y 139 |
| bandera_cantera | 1983 | 475 y 291 | 133 y 105 |

### Qué se cambió
- Las vistas del soldado (`Presentation`) conservan su suscripción mientras el cuerpo está en la reserva.
- `GameLog` agrega al archivo en vez de reescribirlo entero cada segundo. Al pasar 400 000 caracteres el archivo empieza de nuevo (antes conservaba la última mitad).
- Lambdas que capturaban parámetros pedían memoria al entrar al método: `RtsControles`, `RtsOrdenes`, `RtsDirector.Avisar`.
- En la carga: avisos sonoros de la bandera y mallas de anillos y de obrero.

### Lo que queda
| Origen | Bytes aprox. |
|---|---|
| `Vehicles/Vehicle.cs:426` (materiales nuevos por vehículo), solo RTS y si se construye uno | 155 |
| Efectos/Vfx (ver abajo) | RTS 43, río 21, cantera 12 |
| `Operacion/EmplazamientoDeTorreta.cs:38` (material por torreta), bandera | 44 |
| Rombo de la torreta comprada (`DiamondGizmo.cs:130`, `RaicesDeEscena.cs:15`), bandera | ~20 |
| Textos del HUD (`RtsHud`), registro de GOAP, `ActorRegistry.cs:111`, `CoopDeCampana.Ordenes` | menos de 15 cada uno |
| `ReservaDeSoldados` al sacar un cuerpo | 3 a 6 |

### Efectos/Vfx, sin tocar (promedio de 4 corridas)
| archivo:método | rts | río | cantera |
|---|---|---|---|
| `LienzoNucleo.cs:20` | 11 | 11 | 8 |
| `Familia_ExplosionMortero.cs:61` | 10 | 0 | 3 |
| `FamiliaFx.cs:273` | 12 | 0 | 0 |
| `Vfx.cs:108` | 2 | 4 | 1 |
| `Vfx.cs:45` | 1 | 4 | 1 |
| `Vfx.cs:55` | 2 | 1 | 0 |
| `NucleoMil.cs:155` | 3 | 0 | 0 |

### Cómo se probó
- Portón `--rapido` sobre 0b50e63e: compila y suite en 0. Coherencia: las rojas de la línea base más `MIL-PRE-COSTO` (tiempo), que también falla sobre 7537cea6 en esta máquina (2,18 y 2,30 ms).
- `UNI-*` y `COH-RTS-*` en verde dentro de coherencia; `COH-CTF-*` en verde, con 04 y 04B. Las tres `TOT-REN` siguen rojas (leen la tabla versionada).
- Que las vistas sigan funcionando en un soldado reusado no tiene prueba propia: `UNI-RESERVA-01` corre fuera de Play.

### Con el criterio nuevo de sub06 (merge de 911e1210)
La medición ahora cuenta más carpetas, incluida `Tropa`. Dos corridas sobre el merge, sin re-correr el portón:

| Escena | Tabla de sub06 (22b9fd67) | Con la segunda vuelta |
|---|---|---|
| rts | 569 | 252 y 376 |
| bandera_rio | 465 | 340 y 173 |
| bandera_cantera | 361 | 141 y 99 |

## Tercera vuelta (permiso del coordinador para Vehicle, torreta y rombo)

### En 10 palabras
Bajó más; las tres `TOT-REN` no pueden quedar en 0.

### Bytes por cuadro, criterio nuevo (código b585f066)
| Escena | Tabla de `coord-total` | Segunda vuelta (2 corridas) | Ahora (3 corridas) |
|---|---|---|---|
| rts | 569 | 252 y 376 | 242, 404 y 396 |
| bandera_rio | 465 | 340 y 173 | 202, 81 y 173 |
| bandera_cantera | 361 | 141 y 99 | 117, 98 y 90 |

La partida cambia de una corrida a otra (cuántas explosiones, si se construye un vehículo).

### Qué se cambió
- `Vehicle`: una copia de material por material de origen y por vehículo, no una por pieza.
- Torreta: sacos y rombo con materiales compartidos; el rombo ya no busca la raíz leyendo nombres en cada alta.
- `CaidasDeTropa` reusa sus fichas; `BanderaDirector.Comprar` reusa la pregunta; la reserva ya no pasa `false` suelto por reflexión.

### Por qué no llega a 0
La prueba pide menos de ~300 B en **toda** la ventana de 600 cuadros. Cada muerte, compra, explosión o texto nuevo pide memoria. Las líneas son las que da el profiler: señalan el método, no la instrucción.

| Método | B/cuadro | Por qué queda |
|---|---|---|
| `LienzoNucleo.cs:20` (vía `FxMil.cs:102/131`) | hasta ~200 en río | Vfx/Mil, fuera de mi alcance |
| `Familia_ExplosionMortero.cs:61`, `NucleoMil.cs:65`, `CatalogoDeVista.cs:149`, `KitDeAmbiente`, `ParticleMaterialFactory.cs:77` | 10 a 40 cada uno | Vfx/Mil |
| `Familia_Aracnidos.cs:198` | 31 en río | animales (`Vida`), sin permiso |
| `Vehicle.cs:429` y `:231`, más suscripciones al montar la tripulación (`Vehicle.cs:651`) | ~90 en RTS si se construye | construir un vehículo crea objetos; haría falta una reserva de vehículos |
| `ActorRegistry.cs:111` desde `UnitLabelView.cs:227` y `RevivePromptView.cs:130` | 10 a 25 en bandera | barren toda la escena en cada compra (`Core`/`UI`); convendría registrar solo al nuevo |
| `ReservaDeSoldados.cs:113`, `:200`, `:296` | 5 a 18 | al volver a encender un cuerpo; sin código del juego debajo, causa no aislada |
| `RtsHud.cs:342`, `TextoSinBasura.cs:15` | ~13 en RTS | cadena nueva cuando cambia el texto |
| `SoldierClasses.cs:81`, `WeaponHolder.cs:410` | 3 a 14 | equipar al soldado (`Actors`, `Combat`) |
| Registro de `DominioDirector` y GOAP, órdenes de `CoopDeCampana`, `RetiroDeEnemigosCaidos`, `EmplazamientoDeTorreta.cs:38` | menos de 10 cada uno | textos y objetos propios de cada evento |

### Cómo se probó
Portón `--rapido` sobre b585f066: compila, suite en 0, `UNI-*` y `COH-RTS-*` en verde (30), y `COH-CTF-*` aparte en verde con 04 y 04B. Única roja fuera de la línea base: `MIL-PRE-COSTO` (tiempo; ya fallaba sin mis cambios en esta máquina).

## Cuarta vuelta (permisos del coordinador: vehículos, Core/UI, reserva, HUD, equipar)

### En 10 palabras
De cientos de bytes a decenas; en cero todavía no.

### Bytes por cuadro, criterio nuevo (código ac595ef0)
| Escena | Tabla de `coord-total` | Tercera vuelta (3 corridas) | Ahora (3 corridas) | Partida larga (24 000 cuadros) |
|---|---|---|---|---|
| rts | 569 | 242, 404, 396 | 35, 45, 78 | 25 |
| bandera_rio | 465 | 202, 81, 173 | 59, 43, 42 | 16 |
| bandera_cantera | 361 | 117, 98, 90 | 44, 47, 57 | sin medir |

### Qué se cambió
- `Tropa/ReservaDeVehiculos.cs`: vehículos armados en la carga; los restos vuelven y salen limpios (el cañón que voló vuelve a su lugar). `UNI-RESERVA-02` falla si no se restaura (probado). La tripulación caída en RTS vuelve a la reserva de soldados.
- Carteles: se arman en la carga y por soldado, sin barrer la escena en cada compra.
- Vistas: también conservan la suscripción arriba de un vehículo.
- `WeaponHolder` no rehace el modelo si ya es el mismo; `SoldierClasses` no lee el nombre del objeto del recluta; `RtsHud` reusa las esquinas del minimapa.
- Reserva de soldados: los campos opcionales y colas vacías ya no se reescriben por reflexión.

### Qué queda (método, B/cuadro de una corrida)
| Método | B | Por qué |
|---|---|---|
| `VfxMallas.cs:13` y `:71` (RTS) | ~68, no sale en todas | Vfx, de sub18 |
| `Vfx.cs:108` | 3 a 6 | Vfx, de sub18 |
| `ReservaDeSoldados.cs:114` al sacar un cuerpo | ~7 en bandera | quedan escrituras por reflexión; en la corrida anterior eran opcionales, ya quitadas en parte |
| `CoopDeCampana.Ordenes` desde `AiBrain.cs:658` y `:743` | 5 a 9 | una lambda pide memoria al entrar aunque no haya red: mismo arreglo que en `RtsOrdenes`, en `Red` (sin permiso) |
| Registro de `DominioDirector` al morir | ~9 en bandera | arma el texto con el nombre |
| `Projectile.cs` vía `ProjectilePool.cs:105` | ~9 en RTS | `Combat` |
| `RetiroDeEnemigosCaidos.cs:249` y `:209` | 3 a 6 | `Presentation` |
| `TextoSinBasura.cs:15` | ~6 en RTS | una cadena nueva cuando cambia el HUD |
| `EmplazamientoDeTorreta.cs:38`, GOAP, `SoldierLook`, `TiendaDeUnidades` | menos de 6 cada uno | objetos o textos de cada evento |

La prueba pide menos de ~300 B en 600 cuadros (0,5 B por cuadro): con textos de registro y de HUD que cambian, no se llega sin dejar de escribirlos.

### Cómo se probó
- `porton.sh --rapido` sobre ac595ef0: **PORTON OK** (igual o mejor que la línea base).
- `UNI-RESERVA-01` y `-02` en verde; `COH-CTF-*` en verde, con 04 y 04B.
- Partida larga de RTS y bandera: vehículos reusados 4 veces, sin referencias nulas.
- No lo jugó una persona; en red las reservas quedan apagadas.

## Quinta vuelta (dominio y bruma, sobre b3fdc0e2)

### En 10 palabras
Dominio y bruma bajan; el resto es Vfx y Unity.

### Bytes por cuadro, criterio nuevo (código 32892a95)
| Escena | Tabla de `coord-total` | Ahora (2 corridas) |
|---|---|---|
| dominio | 90 | 53 y 72 |
| bruma | 56 | 52 y 28 |
| rts | 54 | 44 y 58 |
| bandera_rio | 77 | 42 y 68 |
| bandera_cantera | 88 | 48 y 39 |

Las diferencias con la tabla son chicas frente a lo que cambia la partida de una corrida a otra.

### Qué se cambió
- 3 vehículos precalentados por modelo y cuartel en Dominio y Bandera (antes 1): `bruma` armaba vehículos en plena partida.
- `Vehicle.OnEnable` lee los nombres de las piezas una sola vez; `SoldierLook` arma la ruta de cada malla una sola vez.

### Lo que impide el 0
- **`go.SetActive(true)` en `ReservaDeSoldados.Tomar`:** al volver a encender un cuerpo, `Image.OnEnable` y `Text.OnEnable` de Unity piden memoria (~19 B en `bruma`, medido). Sacarlo pide no apagar el cuerpo entero.
- **Vfx** (`Vfx.cs:45`, `:99`, `:108`): ~17 B en `dominio`, de sub18.
- Registro al morir en `DominioDirector`, `SoldierLook.cs:118` (insignias), `RetiroDeEnemigosCaidos.cs:249`: 1 a 4 B cada uno.

### Cómo se probó
Portón `--rapido` sobre 32892a95: compila y suite en 0; `UNI-RESERVA-01` y `-02` y `COH-CTF-*` (con 04 y 04B) en verde. Dos rojas fuera de la línea base: `MIL-PRE-COSTO` (tiempo de esta máquina, ya conocida) y `VIDA-CIV-EMPEORA`, que compara las tablas versionadas y esta rama no las cambia.

## Sexta vuelta (permisos: Red, proyectil, cadáveres, textos)

### En 10 palabras
Quedan decenas de bytes; cero pide cambiar qué se hace.

### Bytes por cuadro, criterio nuevo (código 3fc099a1)
| Escena | Tabla de `coord-total` | Ahora (3 corridas) |
|---|---|---|
| rts | 54 | 26, 18, 103 |
| bandera_rio | 77 | 23, 35, 31 |
| bandera_cantera | 88 | 38, 31, 50 |
| dominio | 90 | 11, 37, 66 |
| bruma | 56 | 47, 21, 17 |

La primera corrida es anterior a dos cambios chicos (cuerpos y conjuntos preparados en la carga). El 103 de RTS no se perfiló.

### Qué se cambió
- `Projectile`: sus dos preguntas de blanco se arman una vez por proyectil, no en cada disparo.
- `CoopDeCampana.Ordenes`: los pedidos de red van en métodos aparte.
- `RetiroDeEnemigosCaidos.Disolver` reusa ficha y arreglos.
- `TextoSinBasura`: cada contenido crea su cadena una sola vez (tope 4096).
- En la carga, cada cuerpo de reserva se viste una vez (insignias y modelo del arma).

El texto del registro no se movió fuera del cuadro medido: eso escondería la memoria en vez de ahorrarla.

### Lo que queda y por qué
| Línea | B/cuadro | ¿Se puede sin cambiar conducta? |
|---|---|---|
| `go.SetActive(true)` en `ReservaDeSoldados.Tomar` | 1 a 31 (bruma) | No así: `Image.OnEnable` y `Text.OnEnable` de Unity piden memoria (medido por muestra). Haría falta no apagar el cuerpo, que cambia cómo se ocultan |
| `DominioDirector.AlMorirDeVerdad` y `ActivadorGoap.cs:161` (registro) | 2 a 5 | No: `Debug.Log` necesita una cadena nueva por cada nombre |
| `RtsDirector.cs:365` (nombre de la unidad) y HUD (`TextoSinBasura.cs:30`) | 2 a 5 | No: el nombre y el texto son nuevos |
| `EmplazamientoDeTorreta.cs:38` | ~6 en bandera | Sí, con reserva de torretas; no hecha |
| `AiBrain.cs:525`, `WeaponHolder.cs:412`, `SoldierLook.cs:33`, `TiendaDeUnidades.cs:491`, `RtsOrdenes.cs:334`, `MuerteDefinitivaFx.cs:19` | 1 a 3 cada uno | Probablemente sí; no aisladas |
| `Vfx.cs:104` | ~5 en dominio | de sub18 |

### Cómo se probó
Portón `--rapido` sobre 3fc099a1: compila y suite en 0; única roja fuera de la línea base `MIL-PRE-COSTO` (tiempo de esta máquina, ya conocida). `UNI-RESERVA-01` y `-02` y `COH-CTF-*` (con 04 y 04B) en verde. No se jugó en red.

## Último intento y lista final

### En 10 palabras
Apartar los Canvas no sirvió; revertido. Cero no alcanzable.

### El intento
Los Canvas del soldado guardado pasaban a un contenedor activo, sin dibujarse, y volvían al sacarlo. `Image.OnEnable` dejó de aparecer, pero moverlos dispara `Image.OnCanvasHierarchyChanged` (25 B) y `MaskableGraphic.OnTransformParentChanged` (19 B) en `bruma`. La corrida dio bruma 61 B (antes 47, 21, 17), río 27, cantera 26, rts 21, dominio 467 (ese número es de armar cuerpos en plena partida y no lo comparé). Una sola corrida. Se revirtió; no quedó código.

La reserva de torretas no se hizo: no es directa (modelo, sacos, rombo, ocupante y liberación al perder el puesto).

### Lista final (líneas del código 3fc099a1; B por cuadro)
| Línea | B | Por qué sigue |
|---|---|---|
| `go.SetActive(true)` en `ReservaDeSoldados.Tomar` | 1 a 31 | La interfaz de Unity pide memoria al reencenderse. Probadas dos formas: apagar el cuerpo (lo de hoy) y apartar los Canvas (más cara). Dejarlo encendido cambiaría cómo se oculta y quién lo ve |
| `DominioDirector.AlMorirDeVerdad` | 2 a 5 | `Debug.Log` con el nombre: cadena nueva en cada muerte |
| `ActivadorGoap.cs:161` | ~2 | igual, registro con nombre |
| `RtsDirector.cs:365` | ~2 | el nombre de cada unidad nueva es único |
| `TextoSinBasura.cs:30` (HUD de RTS) | ~5 | un texto que no se había mostrado antes es una cadena nueva |

### Se podría, pero no está hecho
| Línea | B | Qué haría falta |
|---|---|---|
| `EmplazamientoDeTorreta.cs:38` | ~6 (bandera) | reserva de torretas |
| `AiBrain.cs:525`, `WeaponHolder.cs:412`, `SoldierLook.cs:33`, `TiendaDeUnidades.cs:491`, `RtsOrdenes.cs:334`, `MuerteDefinitivaFx.cs:19` | 1 a 3 cada una | no aislé la causa: no afirmo que sea imposible |
| `Vfx.cs:104` | ~5 (dominio) | es de sub18 |

Las `TOT-REN` piden menos de 0,5 B por cuadro: con solo las líneas de registro y HUD ya no se llega.

**No probado en red** (las reservas se apagan en red, pero `CoopDeCampana.Ordenes`, `Projectile` y `GameLog` sí corren). **No lo jugó una persona.**
