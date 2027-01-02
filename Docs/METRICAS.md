# Métricas del juego

Lista completa de eventos y parámetros que el juego puede mandar. **Es la referencia para dar de alta los eventos
personalizados en el panel de Unity** (Analytics → Event Manager, entorno `production`): lo que no está dado de alta con
el mismo nombre y tipo, Unity lo descarta. El mismo catálogo vive en código
(`Assets/_Project/Scripts/Metricas/CatalogoDeMetricas.cs`) y una prueba (`MET-DOC-01`) vigila que este archivo y el código
coincidan en nombres y tipos. **No cambiar nombres sin avisar**: obliga a dar de alta de nuevo.

## Reglas que se respetaron (documentación oficial de Unity Analytics, leída el 31/12)

- Nombres de evento y de parámetro: empiezan con letra y solo llevan letras inglesas, números y guion bajo
  (`a-z A-Z 0-9 _`). Acá van todos en minúscula con guion bajo. Los nombres de parámetro distinguen mayúsculas.
  (docs.unity.com → Analytics → *Create a custom event*.)
- Hay una lista de nombres de parámetro reservados (palabras tipo SQL: `NAME`, `VALUE`, `TYPE`, `RECORD`, `TIMESTAMP`,
  `id`, `eventDate`…): ningún parámetro de acá está en esa lista (por eso el récord va como `es_record`). La prueba
  `MET-NOM-01` lo vigila con una copia de la lista. (docs.unity.com → Analytics → *Reserved parameter names*.)
- Los parámetros son únicos por entorno: un mismo nombre tiene **un solo tipo** en todos los eventos (p. ej. `modo` siempre
  STRING, `duracion_s` siempre FLOAT). Se crean una vez y se asignan a cada evento que los usa. Tope: 1.500 por entorno
  (acá hay menos de 50). Un parámetro creado se puede editar pero no borrar; un evento se puede apagar pero no borrar.
- Tipos que acepta el SDK: string, int/long, float/double, bool (y DateTime, que no se usa). En el panel: STRING,
  INTEGER, FLOAT, BOOLEAN.
- Lo que la documentación **no dice** y por eso no se afirma acá: largo máximo de nombres y de textos, máximo de
  parámetros por evento, y si hace falta marcar cada parámetro como obligatorio u opcional. Por las dudas: los textos se
  recortan a 96 caracteres, ningún evento pasa de 19 parámetros, y **conviene dar de alta todos los parámetros como
  opcionales** (el juego siempre los manda todos, pero así un evento no se invalida si alguno falta).

## Parámetros de contexto (van en TODOS los eventos)

Hay que asignarlos a cada evento de la lista.

| Parámetro | Tipo | Ejemplo | Qué es |
|---|---|---|---|
| `version_juego` | STRING | `0.1.0` | Versión del juego (Application.version). |
| `plataforma` | STRING | `webgl` | webgl, linux, windows, mac, editor u otra. |
| `t_sesion_s` | INTEGER | `184` | Segundos desde que arrancó el juego en esta visita. |

## Eventos

### sesion_inicio

**Cuándo se manda:** Una vez por visita, al arrancar el juego (antes del menú).

| Parámetro | Tipo | Ejemplo | Qué es |
|---|---|---|---|
| `dispositivo` | STRING | `escritorio` | escritorio, celular, tableta, consola u otro. |
| `sistema` | STRING | `Windows 10` | Sistema operativo según Unity (SystemInfo.operatingSystem), recortado. |
| `navegador` | STRING | `chrome` | chrome, firefox, safari, edge, opera, otro; `no_aplica` fuera del navegador. |
| `ancho_px` | INTEGER | `1280` | Ancho de la pantalla de juego en píxeles. |
| `alto_px` | INTEGER | `720` | Alto de la pantalla de juego en píxeles. |
| `entrada` | STRING | `mouse` | `tactil` o `mouse`. |
| `memoria_mb` | INTEGER | `8192` | Memoria que informa el dispositivo (MB). |
| `grafica` | STRING | `ANGLE (Intel UHD 620)` | Nombre de la placa o del intérprete gráfico. |

### sesion_fin

**Cuándo se manda:** Al cerrar el juego (en navegador solo si el cierre da tiempo; ver «Abandono»).

| Parámetro | Tipo | Ejemplo | Qué es |
|---|---|---|---|
| `duracion_s` | FLOAT | `612.4` | Segundos que duró la visita. |
| `partidas` | INTEGER | `5` | Partidas empezadas en la visita. |
| `pantalla` | STRING | `pausa` | Última pantalla vista (la de `pantalla_vista`), o la escena. |

### modo_elegido

**Cuándo se manda:** Al elegir un modo en el menú (lo publica el menú).

| Parámetro | Tipo | Ejemplo | Qué es |
|---|---|---|---|
| `modo` | STRING | `zombis` | Id del modo elegido en el menú; si la partida no vino del menú, el nombre de la escena en minúscula. |

### mapa_elegido

**Cuándo se manda:** Al elegir el mapa o nivel, justo antes de cargar (lo publica el menú).

| Parámetro | Tipo | Ejemplo | Qué es |
|---|---|---|---|
| `modo` | STRING | `zombis` | Id del modo elegido en el menú; si la partida no vino del menú, el nombre de la escena en minúscula. |
| `mapa` | STRING | `sal_negra_1` | Id del mapa o nivel elegido; vacío si no vino del menú. |

### tutorial_respuesta

**Cuándo se manda:** Al responder «¿Querés jugar el tutorial?» (lo publica el menú).

| Parámetro | Tipo | Ejemplo | Qué es |
|---|---|---|---|
| `respuesta` | STRING | `no` | `si`, `no` o `atras`. |

### tutorial_paso

**Cuándo se manda:** Cada vez que el jugador llega a un paso nuevo de un tutorial (uno por paso, nunca por cuadro).

| Parámetro | Tipo | Ejemplo | Qué es |
|---|---|---|---|
| `tutorial` | STRING | `moba` | Id del tutorial: `basico` (el del menú) o el del modo (moba, rts, bandera, moto, lancha, artillero, vias, temporal, bestiario, poligono). |
| `paso` | INTEGER | `3` | Número de paso al que llegó. En el tutorial `basico` el primero es el 0; en los de los modos el primero que se manda es el 1 (el 0 es el arranque). |
| `pasos_total` | INTEGER | `8` | Cantidad de pasos del tutorial. |
| `tiempo_s` | FLOAT | `41.5` | Segundos desde que empezó el tutorial. |

### tutorial_fin

**Cuándo se manda:** Cuando un tutorial termina o se saltea.

| Parámetro | Tipo | Ejemplo | Qué es |
|---|---|---|---|
| `tutorial` | STRING | `moba` | Id del tutorial. |
| `completado` | BOOLEAN | `true` | true si llegó al final; false si lo salteó. |
| `paso` | INTEGER | `7` | Último paso alcanzado. |
| `pasos_total` | INTEGER | `8` | Cantidad de pasos del tutorial. |
| `duracion_s` | FLOAT | `96.0` | Segundos que duró. |

### carga_tiempo

**Cuándo se manda:** Al terminar cada pantalla de carga (lo publica la carga).

| Parámetro | Tipo | Ejemplo | Qué es |
|---|---|---|---|
| `escena` | STRING | `SC_Zombi_N1` | Nombre de la escena de Unity. |
| `segundos` | FLOAT | `3.2` | Lo que tardó la carga. |
| `golpes` | INTEGER | `14` | Puñetazos más patadas dados al boxeador durante la carga. |

### pausa

**Cuándo se manda:** Al abrir y al cerrar la pausa (lo publica la pausa).

| Parámetro | Tipo | Ejemplo | Qué es |
|---|---|---|---|
| `motivo` | STRING | `tecla` | `tecla`, `puntero`, `boton` o `foco`. |
| `abierta` | BOOLEAN | `true` | true al abrir, false al cerrar. |

### pantalla_vista

**Cuándo se manda:** Cada vez que se muestra una pantalla (menú, créditos, configuraciones, pausa, resultado…). Sirve para saber dónde abandonan.

| Parámetro | Tipo | Ejemplo | Qué es |
|---|---|---|---|
| `pantalla` | STRING | `menu_modos` | Id de la pantalla. |

### partida_inicio

**Cuándo se manda:** Al empezar una partida de cualquier modo (al cargar su escena, o al reiniciar dentro de la misma escena).

| Parámetro | Tipo | Ejemplo | Qué es |
|---|---|---|---|
| `modo` | STRING | `zombis` | Id del modo elegido en el menú; si la partida no vino del menú, el nombre de la escena en minúscula. |
| `mapa` | STRING | `sal_negra_1` | Id del mapa o nivel elegido; vacío si no vino del menú. |
| `escena` | STRING | `SC_Zombi_N1` | Nombre de la escena de Unity. |
| `desde_menu` | BOOLEAN | `true` | true si el modo y el mapa vinieron del menú nuevo. |
| `intento` | INTEGER | `2` | Cuántas veces se empezó este modo y mapa en la visita (1 = primera). |

### partida_fin

**Cuándo se manda:** Al terminar una partida con resultado (victoria o derrota). Lleva los contadores sumados de toda la partida.

| Parámetro | Tipo | Ejemplo | Qué es |
|---|---|---|---|
| `modo` | STRING | `zombis` | Id del modo elegido en el menú; si la partida no vino del menú, el nombre de la escena en minúscula. |
| `mapa` | STRING | `sal_negra_1` | Id del mapa o nivel elegido; vacío si no vino del menú. |
| `escena` | STRING | `SC_Zombi_N1` | Nombre de la escena de Unity. |
| `resultado` | STRING | `victoria` | `victoria` o `derrota`. |
| `motivo` | STRING | `escuadra_caida` | Por qué terminó (texto corto que pone el modo); vacío si no hay. |
| `duracion_s` | FLOAT | `222.5` | Segundos de partida. |
| `puntaje` | INTEGER | `1250` | Puntaje del modo (ver tabla de modos); es el que se compara para el récord. |
| `bajas` | INTEGER | `37` | Enemigos abatidos. |
| `muertes` | INTEGER | `1` | Veces que cayó el jugador. |
| `disparos` | INTEGER | `410` | Disparos del jugador (0 si el modo no dispara). |
| `aciertos` | INTEGER | `205` | Disparos del jugador que dieron en un enemigo. |
| `punteria_pct` | INTEGER | `50` | aciertos × 100 / disparos; -1 si no hubo disparos. |
| `fps_medio` | FLOAT | `57.3` | Cuadros por segundo promedio de la partida. |
| `pausas` | INTEGER | `2` | Veces que se abrió la pausa. |
| `es_record` | BOOLEAN | `false` | true si superó el récord guardado de ese modo y mapa. |

### jugador_muerte

**Cuándo se manda:** Cada vez que cae el personaje que maneja el jugador.

| Parámetro | Tipo | Ejemplo | Qué es |
|---|---|---|---|
| `modo` | STRING | `zombis` | Id del modo elegido en el menú; si la partida no vino del menú, el nombre de la escena en minúscula. |
| `mapa` | STRING | `sal_negra_1` | Id del mapa o nivel elegido; vacío si no vino del menú. |
| `escena` | STRING | `SC_Zombi_N1` | Nombre de la escena de Unity. |
| `causa` | STRING | `enemigo_fusilero` | Qué lo mató: `enemigo_<tipo>`, `caida`, `explosion`, `infectado`, `vehiculo`, `ambiente`, `desconocida`… |
| `pos_x` | FLOAT | `12.5` | Posición en el mapa (metros, eje X). |
| `pos_y` | FLOAT | `0.0` | Altura (metros). |
| `pos_z` | FLOAT | `-48.0` | Posición en el mapa (metros, eje Z). |
| `tiempo_s` | FLOAT | `95.2` | Segundos de partida al morir. |
| `muerte_n` | INTEGER | `1` | Número de muerte dentro de la partida. |

### partida_abandono

**Cuándo se manda:** Cuando una partida empezada se deja sin terminar: salir al menú, reiniciar a mitad o cerrar la pestaña.

| Parámetro | Tipo | Ejemplo | Qué es |
|---|---|---|---|
| `modo` | STRING | `zombis` | Id del modo elegido en el menú; si la partida no vino del menú, el nombre de la escena en minúscula. |
| `mapa` | STRING | `sal_negra_1` | Id del mapa o nivel elegido; vacío si no vino del menú. |
| `escena` | STRING | `SC_Zombi_N1` | Nombre de la escena de Unity. |
| `como` | STRING | `al_menu` | `al_menu`, `reinicio`, `otra_escena`, `cierre` (se cerró el juego) o `cierre_anterior` (se detectó en la visita siguiente). |
| `punto` | STRING | `pausa` | Última pantalla vista durante la partida, o `en_juego`. |
| `duracion_s` | FLOAT | `64.0` | Segundos jugados hasta salir. |
| `bajas` | INTEGER | `4` | Enemigos abatidos hasta ahí. |
| `muertes` | INTEGER | `2` | Caídas del jugador hasta ahí. |
| `disparos` | INTEGER | `80` | Disparos hasta ahí. |
| `aciertos` | INTEGER | `21` | Aciertos hasta ahí. |
| `fps_medio` | FLOAT | `24.8` | Cuadros por segundo promedio hasta ahí (-1 si no se sabe). |
| `pausas` | INTEGER | `1` | Pausas abiertas hasta ahí. |
| `paso` | INTEGER | `-1` | Paso de tutorial en el que estaba; -1 si no era un tutorial. |

### reporte_jugador

**Cuándo se manda:** Al confirmar un pedido o error con la tecla U. Es la copia de la fila que va a la planilla (sin la captura); se cruzan por `reporte` = columna `Bug_id`.

| Parámetro | Tipo | Ejemplo | Qué es |
|---|---|---|---|
| `reporte` | STRING | `WEB-3fa91c07-001` | Número único del reporte, el mismo que en la planilla. |
| `build_sello` | STRING | `0.1.0+e1367ee` | Versión y commit del juego. |
| `clase` | STRING | `Pedido` | Defecto, Pedido, Balance o Pregunta (lo decide el juego por el texto). |
| `area_reporte` | STRING | `UI/Minimapa` | Parte del juego de la que habla. |
| `prioridad` | STRING | `P2` | P0 a P3. |
| `escena` | STRING | `SC_RTS` | Nombre de la escena de Unity. |
| `texto_1` | STRING | `quiero que la camara` | Lo que escribió el jugador, caracteres 1 a 96. |
| `texto_2` | STRING | `(vacío)` | Caracteres 97 a 192 (vacío si no llega). |
| `texto_3` | STRING | `(vacío)` | Caracteres 193 a 288. |
| `texto_4` | STRING | `(vacío)` | Caracteres 289 a 384; el texto entero está en la planilla. |
| `equipo` | STRING | `Chrome 142 Windows 10` | Navegador o equipo y sistema operativo. |
| `ancho_px` | INTEGER | `1280` | Ancho de la pantalla de juego en píxeles. |
| `alto_px` | INTEGER | `720` | Alto de la pantalla de juego en píxeles. |
| `fps_medio` | FLOAT | `41.5` | Cuadros por segundo de los últimos 5 segundos. |
| `memoria_uso_mb` | INTEGER | `512` | Memoria que usaba el juego (MB). |
| `errores` | INTEGER | `0` | Errores de consola en la visita. |

## Lo que NO se manda nunca desde el juego

- Nada por cuadro ni por disparo: disparos, aciertos y bajas se cuentan como enteros y viajan sumados en `partida_fin`
  (o en `partida_abandono`).
- Ningún dato personal: ni nombre, ni correo, ni teléfono, ni ubicación. El único texto escrito por el jugador que
  viaja es el que confirma a propósito con la tecla U (`reporte_jugador`). Los demás textos que
  viajan son ids fijos del juego (modo, mapa, escena, pantalla, causa) y datos técnicos del dispositivo.
- Con **ESTADÍSTICAS ANÓNIMAS** apagado no sale ningún evento, se vacía la cola pendiente y al SDK de Unity se le niega
  el consentimiento de analítica (deja de recolectar y de mandar, también sus eventos automáticos).

## Qué manda el SDK de Unity por su cuenta (no lo decide el juego)

Leído en el código del paquete `com.unity.services.analytics` 6.3.0:

- **Identificador anónimo**: `userID` = identificador de instalación de Unity Services, un GUID al azar que el SDK crea
  la primera vez y guarda en el dispositivo (PlayerPrefs; en el navegador, el almacenamiento del sitio). No está atado a
  una cuenta ni a una persona; si se borran los datos del sitio, nace otro. El juego no define un id propio ni usa
  inicio de sesión. Además un `sessionID` nuevo por visita.
- **Eventos automáticos** (ya existen en el panel, no hay que crearlos): `sdkStart`, `newPlayer`, `gameStarted`,
  `clientDevice`, `gameRunning` (cada 60 s si no hubo otro evento) y `gameEnded`.
- **Datos que agregan esos eventos**: plataforma, versión del juego, modelo de dispositivo, sistema operativo, CPU,
  placa gráfica, memoria, resolución, nivel de batería y volumen, y el **idioma/región configurado en el dispositivo**
  (`userLocale`). Unity además puede estimar el **país** del lado del servidor a partir de la conexión (`gaUserCountry`
  figura entre sus campos). No es ubicación precisa ni la manda el juego, pero se deja dicho.

## Abandono: cómo se detecta

- Salir al menú, reiniciar o pasar a otra escena con la partida sin terminar → `partida_abandono` en el momento.
- Cerrar el juego o la pestaña: se intenta mandar `partida_abandono` (`como = cierre`) y `sesion_fin` al cerrar. En el
  navegador el cierre de pestaña casi nunca da tiempo, así que al empezar cada partida queda una marca local; si en la
  visita siguiente la marca sigue ahí, se manda `partida_abandono` con `como = cierre_anterior` (con los contadores del
  último momento guardado: al perder el foco o al pausar).

## Registro local (para probar sin el panel)

El proveedor `local` escribe cada evento como una línea JSON: en escritorio en
`<datos persistentes>/metricas/metricas.jsonl`; en el navegador por consola (`[Metricas] {...}`) y guarda los últimos
eventos en memoria y en PlayerPrefs (`metricas.ultimos`). Qué proveedores se usan se elige en
`Assets/_Project/Resources/Metricas/metricas_config.json`.
