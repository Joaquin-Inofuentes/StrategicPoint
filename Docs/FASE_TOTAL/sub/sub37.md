# sub37 · sonido

Rama `claude/sub37-sonido`. **Ninguna persona escuchó nada de esto**: el contenedor no tiene parlantes. Todo lo que dice "elegida",
"mejor" o "se distingue" sale de medidas, no de oído.

## Qué había

- Casi todo sintetizado por código (`GenericSfx`, `SfxSintetico*`, `SfxSinteticoDeCampo`, `SintesisTotal`, `SonidosZombi`), más 91
  grabaciones de terceros en `Resources/Audio/Sfx/<Kind>/` (disparos, explosión, cañón, pasos, voces, impactos) que tenían prioridad.
- Distancia: filtro pasa-bajos por voz y oclusión por rayo en `AudioDirector` (ya estaban). Reverberación: ninguna.
- Un solo clip por sonido (o varias grabaciones al azar); ninguna forma de comparar alternativas.

## Qué hay ahora

1. **Banco propio**: 212 sonidos × 10 variantes = 2.120 archivos en `Assets/_Project/Resources/Audio/Propio/<Clave>/vNN/<Clave>.wav`
   (mono, 16 bits, por LFS). Los genera `Tools/Sonido/generar_sonidos.py` (solo numpy; `dsp.py` son las piezas y `recetas.py` una
   receta por sonido). Nada grabado, nada descargado, ningún binario de terceros en el repo. Es determinista: mismo código, mismos archivos.
   - La variante 1 es la receta tal cual; las otras nueve mueven tono (±0,1 octava), caídas, balance de capas, inclinación espectral
     (±2,5 dB/octava), saturación y cantidad de reflexiones tempranas, cada una con su azar fijo.
   - Cubre los 114 `SfxKind`, disparo/recarga/desenfunde/gatillo en seco de las 8 armas, 51 de los 53 `SonidoTotal` y los 15 sonidos
     del modo zombi. Inventario completo, con quién dispara cada uno y su estado: `sub37_inventario.tsv`.
2. **Elección por dato**: `Resources/Audio/Propio/indice.txt` dice qué variante suena (columna "elegidas"); el jugador la cambia en
   **GALERIAS > SONIDOS** (se guarda en `PlayerPrefs`, sin recompilar). `0` = el sonido anterior (la grabación o la síntesis vieja, que
   no se borraron). Pasos, impactos, voces y gemidos rotan entre las 3 o 4 mejores para no repetirse.
3. **Galería de sonidos**: botón `SONIDOS (212 x 10)` en GALERIAS. Lista paginada con filtro por familia; por sonido, las 10 variantes
   con sus medidas (sonoridad, centroide, duración), la elegida marcada, "0 · EL SONIDO ANTERIOR", `ELEGIR LA QUE SUENA` y
   `VOLVER A LA ELEGIDA POR MEDICIÓN`. El panel dice en pantalla que nadie escuchó las variantes.
4. **Entorno** (`Sonido/Propio/EntornoSonoro.cs`), un solo sistema para todos los modos:
   - *Lugar*: un rayo hacia arriba y cuatro a los lados. Techo + 3 paredes = interior; techo solo = bajo techo (túnel, galpón);
     sin techo visible pero con pared en los cuatro lados = recinto, suena como bajo techo; lo demás = exterior. Se consulta por
     celda de 4 m y se recuerda 2,5 s (200 consultas en una celda = 1 medición; ni consultar ni medir reservan memoria).
   - *Cola*: por cada (sonido, lugar) se hornea UNA vez una cola solo mojada con una red de retardos propia (4 peines con pérdida
     de agudos + pasa-todo; afuera, cuatro rebotes sueltos cada vez más apagados), a media frecuencia de muestreo. Suena por una voz
     aparte (8 fijas) que se atenúa más despacio que el sonido seco: de lejos llega más eco que golpe. Medido con un golpe de
     prueba: la cola cae 30 dB en 0,63 s adentro, 1,42 s bajo techo y 0,82 s afuera (ahí el primer rebote llega a los 170 ms).
   - *Afuera solo lleva eco lo que se oye lejos* (alcance de 100 m o más: disparos, explosiones, avisos). Salió de la primera
     grabación: con todo acompañado sonaban ~19 colas por segundo porque hasta los pasos rebotaban en la ladera.
   - *Navegador*: no usa `AudioMixer`, `AudioReverbZone` ni filtros. Donde `AudioLowPassFilter` no existe (WebGL), lo lejano o tapado
     por una pared suena con un clip ya apagado (dos polos a 1,4 kHz) en vez del filtro.
   - Sin asignaciones por cuadro; hornear reserva memoria solo la primera vez que un sonido suena en un lugar.
   - **Para sub35**: consulta `SP.Sonido.EntornoSonoro.BajoTecho(Vector3)` (estricta: ¿hay techo arriba?) y
     `EntornoSonoro.De(Vector3)` (`Exterior`, `BajoTecho` o `Interior`). Y un **enchufe**: `EntornoSonoro.TechoExterno`
     (`Func<Vector3,bool>`). Hace falta: muchos niveles dibujan el techo como decorado "Techo…" sin colisionador y un rayo no lo ve.
   - Enganchado en `AudioDirector.PlayClip` (todo `SfxKind` con posición), `AudioTotal` (modos nuevos con posición), `Voces`
     (bestiario) y los `Sonar` del modo zombi (sin posición: usan el lugar del oyente).

## Identidad: radio, pólvora y garganta

Tres voces que no se pisan, cada una en su registro, y una regla común de intervalos.

- **Radio (lo que suena a estrategia)**. Toda la interfaz y los avisos tonales salen del mismo instrumento: dos osciladores casi
  cuadrados desafinados 7 cents, pasados por la banda de un equipo de campaña (320–3.600 Hz) y con un chasquido de portadora al
  empezar. Siempre en re dórico (re, fa, sol, la, do). Subir una quinta (re→la) es "hecho"; bajar es "cancelado o perdido"; la
  segunda menor (re–mi bemol) es peligro y solo la usan las alarmas y los rechazos. Las fanfarrias usan una corneta en la misma escala.
- **Pólvora (lo que suena a disparo en primera persona)**. Todo golpe de combate tiene tres capas: chasquido (menos de 2 ms, 2,5–11 kHz),
  estampido (ruido en la banda del arma, 45–60 ms) y cuerpo (un grave que cae de 2,4 a 0,7 veces la nota del arma). Cada arma se
  reconoce por esa nota (subfusil 165 Hz, pistola 185, fusil 130, ametralladora 88, escopeta 72, francotirador 68) y por el largo de su
  cola. Todos llevan las mismas reflexiones tempranas "de la casa" (rebotes a 7, 13, 24 y 37 ms: chapa y hormigón cerca), entre 5 y 30 %.
- **Garganta (lo que suena a zombi)**. Voz por formantes cerrados (380, 940 y 2.250 Hz) rota por un subarmónico a la mitad del tono
  y una fritura de ~31 Hz, con aire. Grave y húmeda: su centroide queda siempre por debajo del de la interfaz.
- **Reparto**: bajo 250 Hz es de explosiones y vehículos; 300–3.400 Hz es de la radio y las voces; la interfaz es corta; los fondos
  quedan abajo. Y **el lugar habla**: el mismo disparo deja una cola corta y brillante adentro, larga con aleteo bajo techo y
  rebotes lejanos y apagados afuera.

La prueba `SON-PALETA` mide lo medible de esto (registro por familia, interfaz sobre el grave del combate, zombi bajo la interfaz).

## Criterio de elección (medido)

Por sonido se miden las 10 variantes (`sub37_medidas.tsv`): sonoridad momentánea máxima (ventana de 400 ms, ponderación K
aproximada en frecuencia), sonoridad integrada sin puerta, pico, centroide espectral, duración efectiva (sobre −40 dB del pico),
factor de cresta y fracción de energía por banda (<120, 120–500, 1.000–4.000, >6.000 Hz). Gana la **más equilibrada del lote**:
menor distancia a la mediana de las diez en sonoridad, centroide y duración; se castiga pasarse del tope de energía en 1–4 kHz de
su familia (ahí viven la voz y la radio) y, en golpes, se premia el factor de cresta. Las condiciones que ya exigían pruebas del
juego son filtro duro (el ladrido corto entre 280 y 900 Hz; `Revive` con su golpe de 55 Hz y su acorde). Después todas las
variantes se llevan a la sonoridad de su familia con el pico entre 0,56 y 0,89 (motores y fondos desde 0,3; lechos 0,10–0,14).

Es un criterio de **coherencia**, no de belleza: evita la variante rara, no encuentra la más linda. Para eso está la galería.

## Qué se midió

**Pruebas** (Unity 6000.6.2f1, sin gráficos, sobre `d7ce8ade` o posterior):

| Qué | Resultado |
|---|---|
| Suite (`HeadlessTestRunner.RunAll`) | exit 0, 24 fases (búsquedas globales 39/39) |
| `SON-*` (nuevas, 8) | 8 OK |
| `TOT-AUD-*` (5) | 5 OK (los avisos recreados siguen distinguiéndose entre sí y de la bocina del tren) |
| `COH-AUD-*` (4) | 4 OK |
| `TOT-GAL-*` (12) | 12 OK (el botón SONIDOS no altera las galerías) |

IDs nuevos: `SON-BANCO`, `SON-NIVELES`, `SON-ELECCION`, `SON-GALERIA`, `SON-ENTORNO-COLAS`, `SON-ENTORNO-LUGAR`,
`SON-ENTORNO-RESPALDO`, `SON-PALETA`. No se corrió la coherencia entera (80 min) ni las pruebas de modo Play (`ChecksBugs065`,
`ChecksBugs104`).

- `SON-NIVELES`: 2.120 variantes leídas ya importadas; pico entre 0,275 y 0,894 (lechos aparte, 0,10–0,14); lo que suena en
  juego (con distorsión o graves horneados) no pasa de 0,96.
- **El códec importa**: en Vorbis los disparos saturados pasaban de pico 0,89 a 1,00 y en ADPCM de 0,85 a 0,97. Por eso los golpes
  se importan en ADPCM con tope 0,78 y lo tonal en Vorbis 0,7 con tope 0,85 (`ImportadorDeSonidosPropios`).
- La sonoridad propia coincide con `ffmpeg ebur128` a ±0,5 dB en sonidos estables (viento −25,9 contra −26,0; sirena −13,5 contra −13,9).

**Jugado con el piloto** (ejecutable de Linux, 960×540, 100 s de juego por tramo). "Antes" es el MISMO ejecutable con
`SP_SONIDO_ANTERIOR=1`, que apaga el banco y las colas (queda el camino viejo: grabaciones y síntesis anteriores). Medido con
`ffmpeg ebur128` y `astats` sobre el PCM crudo de 48 kHz que escribe el juego (`Tools/Sonido/medir_mezcla.sh` hace lo mismo sobre el mp4):

| Tramo | Sonoridad integrada (LUFS) | Rango (LU) | Pico de muestra (dBFS) | Pico real (dBTP) | Silencios > 5 s | Colas (exterior / bajo techo / interior) |
|---|---|---|---|---|---|---|
| Campaña n1, antes | −14,8 | 11,3 | sin crudo (mp4: +0,7) | sin crudo | 0 | 0 |
| Campaña n1, después | −15,2 | 12,6 | −1,00 | −0,5 | 0 | 920 (757 / 163 / 0) |
| Zombis z1 (Sal Negra), antes | −13,4 | 12,1 | −1,00 | −0,9 | 0 | 0 |
| Zombis z1 (Sal Negra), después | −13,0 | 12,7 | −1,00 | −0,5 | 0 | 480 (461 / 19 / 0) |

- La mezcla queda donde estaba (±0,4 LU) con algo más de rango dinámico; las partidas del piloto no son idénticas entre sí, así
  que diferencias de este tamaño no dicen más que "no cambió el nivel". Otra toma de "antes" en zombis dio −13,6.
- De campaña "antes" solo quedó el mp4 (el crudo se borra al armar el video y esa toma no lo conservó): su sonoridad y rango valen,
  su pico no.
- Sin excepciones en los cuatro registros del juego.

- El limitador sigue cortando en −1,00 dBFS. En el mp4 (AAC 96 k) el pico aparece hasta 2 dB más arriba: es el códec del video,
  no el juego (comprobado contra el crudo).
- Dos ajustes salieron de estas tomas y no de la teoría: el eco exterior solo para sonidos de largo alcance, y el nivel de la
  alarma del modo zombi (con pico 0,56 la mezcla quedaba +1,1 LU sobre la de antes; con 0,30, −2,1 LU; quedó en 0,45).
- Capturas y espectrogramas de antes y después: `sub37_capturas/`. Pista con las 212 elegidas para escuchar fuera del juego:
  `sub37_audicion.wav` (4 min 19 s) con su índice de tiempos en `sub37_audicion.txt`.


## Lo que no está bien o no se sabe

- **Nadie lo escuchó.** La elección es por coherencia medida. Lo más dudoso son las voces humanas y de animales por formantes
  (`Death`, `Wounded`, `OrderBark`, ladridos): reemplazan grabaciones y es probable que suenen más artificiales. Si es así, en la
  galería se vuelve a "0 · el sonido anterior" sonido por sonido.
- **Interiores a medias.** En Sal Negra el jugador entra a salas y el sistema contó 0 interiores y 19 "bajo techo" de 480 colas:
  esos techos son decorado sin colisionador y las salas tienen vanos (no hay pared en los cuatro lados). Un índice por nombre lo
  resolvía (44 interiores en una toma) pero necesitaba una búsqueda global de escena y la suite las tiene contadas (39 de 39);
  lo saqué en vez de esquivar la prueba. Queda el enchufe `TechoExterno` para que lo complete el sistema de interiores de sub35.
- La cola usa el lugar de la FUENTE; no se modela pared de por medio entre salas más allá de la oclusión que ya había.
- **Navegador sin probar.** El respaldo sin filtros está probado por `SON-ENTORNO-RESPALDO` forzando el modo, no en un build de
  WebGL. `LimitadorDeMezcla` usa `OnAudioFilterRead`, que WebGL no ejecuta: ahí la mezcla no tiene limitador (ya era así). Tampoco
  se comprobó que `GetData` lea los clips en WebGL; si falla, el juego suena igual pero sin colas ni clip apagado.
- **Sin recrear por tiempo**: música (`MusicaMoba`, `MusicaCine`, los seis archivos de `MusicDirector`), motores de secuencias,
  ambiente de peligros (bocina, tren, tornado…), radio de historia, rehén, rotor de helicóptero y chirrido de orugas. Las voces del
  bestiario son paramétricas por enemigo y quedaron igual (ahora con cola). Detalle en `sub37_inventario.tsv`.
- 5 claves del banco no tienen quién las llame hoy (`Reload`, `WeaponSwitch`, `Crouch`, `TankFire`, `Jump`): están porque son `SfxKind`.
- Las grabaciones de terceros de `Resources/Audio/Sfx` no se borraron (son el "anterior" y varias pruebas las leen): siguen en el
  build. No revisé sus licencias; ya no suenan salvo que se elija 0.
- Peso: el banco suma ~150 MB de WAV en LFS; en el build van comprimidos (no medí cuánto crece el de WebGL).
- Memoria: cada cola horneada es un clip más (a media frecuencia); tope de 260 sonidos con cola. No medí el pico de memoria en partida.
- No hay captura de la galería de sonidos en pantalla: el piloto no entra a ese panel. La cubre `SON-GALERIA` (arma el panel, recorre
  las páginas, toca las 11 opciones, elige y restaura).
- Las pruebas de modo Play que miran clips (`ChecksBugs065` de graves de explosión, ladrido, `Revive`) no se corrieron; sus
  condiciones están replicadas en el generador como filtro (`ladrido_ok`, `revive_ok`) y los nombres de clip se conservan.
