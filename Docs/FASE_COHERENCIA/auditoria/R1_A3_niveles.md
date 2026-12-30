# Auditoría R1 · A3 · Diseño de niveles (N1 a N5, Dominio y Bruma)

Solo lectura: código, logs y capturas. No se ejecutó Unity, no se jugó ninguna partida y no se cambió código.
Rutas de código relativas a `Assets/_Project/Scripts/`.

**Etiquetas:** [C] confirmado en código o log. [E] estimado con cuentas o capturas. [H] hipótesis, hay que probarla.

## Qué valor tiene la evidencia

- Las grabaciones de N1 a N5 van en **modo dios**. El piloto cruza a unos 12-17 m/s y un soldado a pie va a 5 m/s: no miden dificultad ni ritmo humano.
- Las de N3, N4, N5 y Dominio son **anteriores** a la regeneración con relieve (commit `43e90628`). Lo dicho sobre terreno se debe revisar en las escenas nuevas.
- En N2 el piloto **no completó** Infiltrar, Puestos ni Resistir: el log dice "SALTADO" tras 150, 150 y 240 s. Son topes del piloto, no duraciones del nivel. N2 no está validado de punta a punta.
- El log de N1 en `/opt/spbuild2/out` se corta por un error de escritura en plena fase Escapar.
- Las distancias son en línea recta; los tiempos a pie salen de dividir por 5 m/s.

## Veredicto por nivel

| Nivel | Objetivo claro | Ritmo | Coberturas | Ganable por una persona |
|---|---|---|---|---|
| N1 | Bien, con un dato falso (60 s) | Intro larga; resistencia muy apretada | Bien, los tanques las rompen pronto | Sin medir |
| N2 | El mejor guiado | Sin validar | Bien | Sin medir; el piloto saltó 3 fases |
| N3 | Flojo | 38 s vacíos al final | Puente pobre | Riesgo: derrota sin aviso |
| N4 | Flojo | Huida sin tensión | Bien | Sí, pero el sigilo casi no existe |
| N5 | Flojo | 40 s vacíos al final | Sin validar | Riesgo: perder la cima obliga a repetir todo |
| Cruce | Regular | Puede cerrarse de golpe | Muy abierto | FÁCIL sí; NORMAL adverso |
| Bruma | Flojo | Caminatas de 40-60 s | Puentes sin cobertura | FÁCIL sí; NORMAL adverso |

---

## P0 · Arreglar primero

### 1. N3, N4, N5 y Dominio se quedan sin guía a los 4 segundos [C]
- **Evidencia:** `DirectorDeNivelBase.EntrarEnFase` muestra el objetivo 4 s; solo queda fijo si la fase tiene límite de tiempo. `GuiaDeObjetivo` (rombo y metros) lee solo `OperacionDirector`; `RutaAlObjetivo` [I] y `MisionHud`, solo `MisionDirector`. Queda un poste ámbar de 1,8 m.
- **Arreglo:** usar `SenaleticaDeNivel.Objetivo(out p)` como fuente única de rombo con metros, ruta [I] y marca del minimapa. Agregar cartel fijo `OBJETIVO n/N · texto` con `TextoObjetivo`, `FaseCruda` y `CantidadDeFases`.
- **Listo cuando:** en cualquier segundo de N3-N5 y Dominio se ve texto, dirección y distancia.

### 2. Dominio NORMAL: el rival gana más dinero en casi cualquier situación [C en reglas, E en totales]
Créditos por ciclo de 5 s según `Economia` y `DesafioDeDominio`:

| Situación | Jugador | Rival |
|---|---|---|
| NORMAL, 2-2 sin centro | 26 | 32 |
| NORMAL, jugador 3-2 con centro | 38 | 39, más contraofensiva gratis: unos 62 |
| NORMAL, jugador 2-3 | 31 | 44 |
| DIFÍCIL, jugador 3-2 | 38 | unos 83 |
| FÁCIL, jugador 3-2 | 38 | unos 29 |

Se suman: vida x1,2, 150 créditos iniciales, guarniciones, y en Cruce el rival empieza con E mientras el jugador no tiene A. Ir ganando 3-2 no da ventaja.

- **Arreglo para NORMAL** en `DesafioDeDominio.De`:

| Campo | Hoy | Propuesto |
|---|---|---|
| `ApoyoPorCiclo` | 6 | 2 |
| `BonoPorBanderaDeVentaja` | 7 | 4 |
| `AyudaPorBanderaDeDesventaja` | 5 | 8 |
| `VidaDelRival` | 1,2 | 1,1 |
| `DefensoresEnCentro` | 1 | 0 |
| `SegundosEntreContraofensivas` | 35 | 50 |
| `TamanoDeContraofensiva` | 4 | 3 |

- Contraofensiva solo si el jugador tiene 4 o más banderas o el rival 3 o menos soldados. Dar A al jugador desde el inicio en Cruce, como en Bruma.
- No toca DIFÍCIL. Como se pidió un Dominio "más difícil", conviene que la dureza extra quede ahí y que NORMAL sea exigente pero ganable.
- **Son valores de partida, no probados.** Validar con 10 partidas del piloto por mapa y dificultad. Meta: FÁCIL ~80 % de victorias, NORMAL 50-65 %, DIFÍCIL 25-35 %.

**Sobre las derrotas del piloto:** hubo derrotas en Cruce (3211-3912) y Bruma (3:07 y 7:07), y también victorias. No prueban que sea imposible: el piloto no pelea bien, reparte por índice `n % 2` y cada baja reasigna a todos. La economía sí es adversa aunque se juegue mejor.

### 3. Dominio apaga las ayudas de dificultad al jugador [C]
- **Evidencia:** `DominioDirector.cs:97` pone `Dificultad.Activa = false`. Se pierden el menor daño recibido y la protección de poca vida, y se apaga `DificultadVigilante`. La escuadra inicial ya venía ajustada; los reclutas nacen con 150 de vida frente a 180 del rival en NORMAL.
- **Arreglo:** separar un indicador `ProtegeAlJugador`, activo en Dominio solo para el soldado manejado. Dar a los reclutas la misma escala de vida que a la escuadra inicial.

### 4. No avisa cuando te quitan una bandera [C]
- **Evidencia:** `BanderaObjetivo` descarta las propias salvo disputa. Si el rival toma una sin defensores, no la señala; el HUD avisa recién al perderla. `ActualizarGuia` escribe "TOMA LA BANDERA X" y ese texto nunca se muestra.
- **Arreglo:** prioridad máxima a la propia con `Tomando == Rival`; aviso `BANDERA B BAJO ATAQUE`, parpadeo de su ficha y sonido; recalcular cada 10 s.

### 5. El mismo [E] cumple el objetivo y cancela una demolición [C]
- **Evidencia:** N4, 28,08 s "carga 1/3 colocada"; 28,17 s "CARGA CANCELADA: SOLTASTE [E]". Se repite en N3 y N5; en N2 salen muchos "ACERCATE AL MURO". Los tanques de N4 son obstáculos demolibles y compiten con la carga del objetivo.
- **Arreglo:** `Demolicion` y su aviso se callan si hay un objetivo [E] en radio. Marcar `UiDeInteraccion` también en N3. Excluir de demolición los tanques de N4 y la barricada de N3.

### 6. N3 se pierde sin aviso [C]
- **Evidencia:** perder el blindado es derrota y ningún texto lo dice. Hay 4 minas en el centro del camino (z -70 a -50) que se manda recorrer.
- **Arreglo:** objetivo `ESCOLTÁ EL BLINDADO: SI LO PERDÉS, PERDÉS LA MISIÓN`; aviso `MINAS ADELANTE` en z -80; dejar un carril lateral limpio y visible.

### 7. N3-N5 sin puntos de control [C]
- **Evidencia:** la base no guarda nada. Perder la cima de N5 en el minuto 3 obliga a rehacer la subida.
- **Arreglo:** guardar la última fase cumplida y ofrecer `REINTENTAR DESDE AQUÍ` con `ForzarSiguiente`/`alForzar`, con escuadra viva y munición completa.

### 8. N5: posible bloqueo en la subida [H]
- **Evidencia:** en la escena vieja el piloto se teletransportó 6 veces entre 40 y 128 s, con 33 "destino bloqueado". Un destino caía dentro de la terraza (0, 3.08, 41.5). El log no muestra que llegara a la antena.
- **Arreglo:** en la escena nueva, comprobar ruta completa de base a cima por cada rampa y que no haya malla caminable dentro de las terrazas. Si falla, usar `KitDePlano.Macizo` en cada terraza.

---

## P1 · Importante

### Carteles y textos

| # | Problema | Arreglo |
|---|---|---|
| 9 | Carteles de N1 en otros niveles: "BLOQUE 2 · CAMPO DE TIRO" en N3 (33 s), N4 (parpadea de 49 a 60 s), N5 y Dominio. En Bruma puede anunciar un tanque inexistente [C; Bruma H] | Crear `AnuncioDeZonas` solo si hay `MisionDirector`. En N1: margen de 4 m y cada bloque una sola vez |
| 10 | La rama por defecto de `GameplaySceneBootstrap` dice "Elimina a todos los enemigos". El constructor de niveles anula ese cartel (`KitDePlano.PrepararServicios`), así que hoy no debería verse en N3-N5 ni Dominio; queda como trampa para escenas nuevas [C en código, sin ver en pantalla] | Prioridad baja: si hay `DirectorDeNivelBase`, no mostrarlo |
| 11 | N1 dice "Resiste 60 s" y dura 30 [C] | Armar el texto con `SegundosDeResistencia` |
| 12 | Mezcla "MANTEN/VUELVE" con "MANTENÉ/TENÉS" [C] | Elegir un solo trato; propongo voseo, ya mayoritario en N1 y N2 |
| 13 | `Perder()` informa siempre "tiempo agotado" [C] | Pasar la causa real |
| 14 | "OPERADOR O SABOTAJE [E]" no se entiende (N5) [C] | `MATÁ AL OPERADOR O SABOTEÁ LA ANTENA CON [E]` |

### Ritmo

| # | Problema | Arreglo |
|---|---|---|
| 15 | N3 y N5: "¡A CUBIERTO!" a 0,1 s del inicio, con el briefing de 9 s en pantalla [C] | Despertar enemigos al cerrar el briefing o al pasar z -85 (N3) y z -75 (N5) |
| 16 | N3 Asegurar: 75 s y la última oleada sale a ~37 s [C] | Tercera oleada a los 50 s, o bajar a 55-60 s |
| 17 | N3 Asegurar: el reloj se detiene al salir de la zona sin decirlo [C] | `VOLVÉ A LA ZONA: RELOJ DETENIDO` y círculo visible |
| 18 | N5 Resistir: 180 s, último refuerzo a ~140 s [C] | Bajar a 150 s, o ataque final a los 155 s |
| 19 | N4 Huida: 120 s para 45-55 m, 10-12 s a pie [E] | Bajar a 45 s y sumar un bloqueo o persecución |
| 20 | N1: 25 s de intro hasta tener control [C] | Saltarla con cualquier tecla |
| 21 | N1 Resistir: 3 oleadas en 1, 11 y 21 s; se enciman y no hay respiro [C] | 45 s con oleadas a 2, 17 y 31 s. Los 30 s fueron un pedido expreso: consultarlo antes |
| 22 | N1: regreso de unos 290 m, casi 60 s a pie [E] | Marcar en el mapa el carril cerrado y los dos abiertos al rescatar al civil |

### Distribución y coberturas

| # | Problema | Arreglo |
|---|---|---|
| 23 | N3, puente de 32 m: 2 coberturas, 3 acciones de 3 s y un tanque de frente que ningún objetivo menciona [C] | Sumar 3 coberturas alternadas, una por punto de acción; texto `TANQUE AL NORTE: USÁ EL BLINDADO` |
| 24 | N4: los reflectores barren justo el portón sur y la alarma saltó a 0,75 s de que el piloto se moviera [C] | Reflectores en fases opuestas con ventana oscura de 4 s, detección gradual de 1,5 s, escuadra en espera |
| 25 | N4: la brecha oeste existe y no se dice; además obliga a volver a la zona iluminada [C] | Anunciar `BRECHA AL OESTE` y dar la entrada por cumplida por cualquiera de las dos vías |
| 26 | N4: el sigilo no da premio [C] | Sin alarma: segunda oleada anulada y mención en el resultado |
| 27 | N5: rampas en zigzag sin flechas; las torretas de la cima no se mencionan [C] | Flecha al inicio de cada rampa y aviso al ver la primera torreta |
| 28 | Cruce: muy abierto; antes del relieve, 75-86 % de líneas de más de 30 m [E] | Medir de nuevo; si supera 60 %, 2 pantallas de 2,2 m por diagonal |
| 29 | Cruce: Colina y Ruinas dominan B y D a 16 m [E] | Un parapeto de 1,2 m del lado de la colina en cada bandera |
| 30 | Bruma: isla de radio 19 con solo dos puentes de ~25 x 10 m en el eje de los cuarteles [C] | Cobertura a mitad y en cada cabecera; un vado lateral para poder rodear |
| 31 | Bruma: centro a 199 m (40 s) y lejanas a 300 m (60 s) [E] | Vehículo ligero inicial gratis junto al cuartel. El puesto avanzado ya existe: anunciarlo |

### Dominio: reglas y controles

| # | Problema | Arreglo |
|---|---|---|
| 32 | Dominio total cerró una partida pareja (3211-3912) a los 8:24 [C] | En Cruce NORMAL, 75 s en vez de 60; o sumar 500 puntos en lugar de cerrar |
| 33 | El vehículo ligero atropella a 14-27 m/s con 435-810 de daño y encadena 5 bajas en 3 s [C, log viejo] | Tope de 14 m/s, atropello limitado a 120 de daño y 1 s entre impactos al mismo soldado |
| 34 | Tienda [Ñ], F5-F8, F11, Insert, Home y teclado numérico: casi ninguna tecla a la vista [C] | Tecla en cada ficha y botón, alternativas sin teclado numérico y ayuda los primeros 20 s |
| 35 | Bruma: la IA usa vecinas pensadas para Cruce; en Bruma, D está cerca del jugador y B del rival [C] | Tabla de vecinas por escena o calculada por distancia |
| 36 | Bruma: desde el cuartel no se reconoce ninguna bandera [C, captura] | Columna de luz del color del dueño y letra grande a distancia |
| 37 | El briefing no dice la meta ni cómo comprar [C] | `LLEGÁ A LA META DE PUNTOS · [Ñ] COMPRA REFUERZOS` |

## P2 · Pulido

38. **Imagen nocturna:** N3 y N5 muy oscuros; cuesta separar piso caminable de fondo. Repetir en N5 y Dominio los senderos claros de N4. [C, capturas]
39. **Nombres de Bruma** (MOLINO, GRANJA, PLAZA, ATALAYA, CAPILLA) solo en letreros: mostrarlos junto a la letra en el HUD.
40. **Letreros flotantes** ilegibles de lejos: duplicar tamaño o reemplazarlos por el rombo.
41. **N3:** paso lateral en x -31 sin señal; `Zona_Camino` se cumple a pie, sin el blindado.
42. **N1:** los tanques rompen coberturas hacia los 36 s, antes de que llegue el jugador. Retrasar su patrulla hasta que se acerque a 60 m.
43. **N2:** el texto dice "trayecto de 95 s" y duró 68; "30 s" de hackeo y duró 24. Mostrar tiempo real o quitar el número.
44. **N2:** un enemigo quedó 15 s trabado y se lo movió junto al jugador. Moverlo solo fuera de cámara.
45. **Piloto de Dominio:** asignar por identificador de soldado, dejar un defensor por bandera y reasignar solo la vacante.

## Orden sugerido

1. **Claridad:** 1, 4, 5, 6, 9, 11, 14. Rinde en todos los niveles y toca poco balance.
2. **Dominio ganable:** 45 primero, para medir bien; luego 2, 3 y 32.
3. **Ritmo y reintento:** 7, 15 a 19, 24, 25.
4. **Geometría:** 8, 23, 28 a 31, 36, en una sola regeneración de escenas.

## Cómo comprobarlo

- Grabar N1-N5 en las escenas nuevas, **sin modo dios** y a velocidad normal. Conseguir que el piloto termine N2 sin saltar fases.
- Buscar en los logs: 0 "BLOQUE" fuera de N1, 0 "CARGA CANCELADA" en el segundo posterior a cumplir un objetivo, 0 "TELEPORT".
- Dominio: 10 partidas por mapa y dificultad, con puntaje, duración y motivo del cierre.
- Una partida humana por nivel: es la única prueba real de dificultad y claridad.

## Sin cubrir

`OperacionDirector` (N2) se revisó por logs, no leyendo todo el código. No se midió la altura del relieve nuevo ni sus líneas de visión.
