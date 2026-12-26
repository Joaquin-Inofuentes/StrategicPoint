# Auditoría 4 de 10 (ronda 1): coherencia visual, efectos, enemigos y legibilidad

Revisado sobre el commit `43e90628`. No se lanzó Unity, ni se cambió código, ni se hizo commit.

Prefijos: `S/` = `Assets/_Project/Scripts/`, `V/` = `Assets/E_VFX/Final/`.

## Qué se miró y qué valor tiene cada prueba

| Fuente | Fecha | Qué prueba |
|---|---|---|
| `luz/final`, `suave/despues`, `suave/planta`, `bruma/` | 20:36 a 21:12 | Estado actual de luz y relieve, pero **en el editor**: sin efectos, sin HUD, sin enemigos nuevos animados |
| `suave/antes`, `luz/final` en N3, N4, N5 y Dominio | hasta 20:49 | Relieve viejo: no representan el estado actual |
| `pdfchk/`, `pdfpg_*` | 20:43 | UI actual, con capturas dentro del juego |
| Videos `n1`, `n3`, `n4`, `n5`, `dominio` y hojas `dom.png`, `n3b.png` | 17:20 a 18:35 | Efectos y combate en juego, pero **anteriores** a los arreglos de luz, relieve y UI. `n1` está cortado y `n5` tiene un error al final |

- "Visto" = está en una imagen. "Por código" = deducido, falta verlo en pantalla.
- **Límite importante:** en los cuadros extraídos (uno cada 4 a 6 s, más algunos sueltos) no se pudo reconocer con seguridad a ninguno de los 6 enemigos nuevos. Todo lo que se dice de su aspecto y animación sale del código.
- Los fallos que se ven solo en los videos viejos hay que confirmarlos en una grabación nueva. Donde el código sigue igual, se indica.

## Prioridad ALTA

### A1. Cuadrado oscuro en el centro de la pantalla al acertar (visto, N1)
- **Qué se ve:** un recuadro de 184 x 184 px sobre 540 de alto, centrado en la mira, sin la niebla del resto. Aparece en `n1` a los 48, 63 y 78 s. Es el defecto más feo de todos.
- **Origen (visto y por código):** es el plano del marcador de impacto LG-01. Su `ScreenFraction` es 0,34 y 0,34 x 540 = 184: coincide exacto.
- **Causa probable:** `V/Data/Game/Bridge/Materials/VFXF_LG-01_MarcadorImpacto_SP.mat:19` tiene cola **2000** (opaco); el original `V/Materials/VFXF_LG-01_MarcadorImpacto.mat:32` tiene **3900**. Como opaco entraría en la pasada previa de profundidad y la atmósfera PP-02 lo trataría como algo a 0,5 m: ahí no pone niebla.
- **Arreglo:** poner 3900 en la copia y, en `V/Integration/SP/Editor/Niveles/SpGameCopies.cs:86`, agregar `copy.renderQueue = source.renderQueue` después de `apply` (no se investigó por qué la copia quedó en 2000). Sumar una comprobación: ningún material `_SP` transparente con cola menor a 2500.
- **De paso:** `VFXF_SH-EL-04_DistorsionCalor_SP.mat:32` tiene cola 1999 y su shader es transparente. Revisar si es a propósito.

### A2. El aura de racha tapa la pantalla (visto, N1)
- **Qué se ve:** fuego amarillo, naranja o rojo en todo el borde, en la mayoría de los cuadros de combate de N1. Tapa enemigos laterales, el objetivo y el minimapa. Parece que el jugador se quema, aunque tiene la vida completa.
- **Origen:** por forma y color es LG-04 (`V/Editor/GraphBuilders/F2/Lg04_RachaBajasGraphs.cs`): suma color desde el radio 0,6 y su máscara nunca baja de 0,3. Es una recompensa con el aspecto de un daño.
- **Arreglo:** ancho máximo 0,12; intensidad máxima 0,35; fundido a 0 a los 1,5 s de la última baja; en furia, solo un filete fino. Reservar el borde lleno para el daño (PP-03). Nunca dibujar sobre objetivo ni minimapa.

### A3. Los 6 enemigos nuevos pierden el rombo sobre la cabeza (por código, confianza alta)
- `S/Presentation/UnitLocatorCylinder.cs:224` crea el rombo en `OnEnable`, como hijo del soldado.
- Dos cuadros después, `KitDeEnemigo.OcultarCuerpoHumano` apaga **todos** los `Renderer` hijos, incluido el rombo.
- El rombo solo se prende y apaga con `SetActive`; nadie vuelve a poner `enabled = true`. El comentario "los marcadores pueden volver" no se cumple.
- Efecto: en vista táctica, el enemigo más peligroso es el menos señalado. `PerroEnemigo.cs:145` repite el patrón.
- **Arreglo:** en `OcultarCuerpoHumano`, saltear lo que cuelgue de `LocatorRombo` (y de los anillos de selección). Comprobar que, tras `Montar`, el rombo tiene los renderers activos.

### A4. Aunque el rombo vuelva, los seis tendrían el mismo ícono (por código)
- `S/Presentation/UnitLocatorCylinder.cs:278` elige el ícono por el arma. Los seis tienen `Loadout` vacío (`S/Actors/SoldierClasses.cs:46`) y caen todos en el de rifle.
- **Arreglo:** un ícono por tipo en `RoleIconFactory`: hélice, llama, tubo con arco, oruga, mina y antena. Usar los mismos en rombo, minimapa y tienda.

### A5. Colores de enemigos que contradicen el código de colores (por código)
La regla del juego (`S/Efectos/PaletaDeCampo.cs`) es rojo = enemigo, ámbar = objetivo, cian = aliado.

| Enemigo | Acento | Tono | Choca con |
|---|---|---|---|
| Mula | cian | 195 | **Aliado (187) y trazadora aliada (192)**: un blindado enemigo con luces de amigo |
| Mortero | ámbar | 40 | **Objetivo (38)**: parece algo para recoger o activar |
| Zapador | amarillo | 53 | Rombo de objetivo (51) |
| Oficial | violeta | 272 | Pesado, también violeta (274) |
| Fogonero | naranja | 25 | Fuego (27): correcto, es su tema |
| Dron | rojo | 3 | Ninguno |

- **Arreglo:** todas las luces de **aviso de ataque** en rojo enemigo. El acento propio queda como detalle chico. Mula: blanco frío o rojo. Mortero: rojo anaranjado. Zapador: franjas negras y amarillas pintadas, sin brillo. Oficial: magenta, o cambiar al Pesado.

### A6. Bruma no carga los efectos principales (por código, confianza alta)
- `SC_DominioBruma` no está en la lista de `V/Integration/SP/Bootstrap/SpSceneTable.cs:17-21`, que compara el nombre exacto. Ahí el puente no se arma.
- Efecto: el nivel nuevo queda sin contornos, impactos, explosiones ni humo de VFX Final. Los 36 efectos CB sí funcionan. Se vería distinto a los demás niveles.
- **Arreglo:** agregarlo a `MainScenes` y a `SegmentMapper.CampaignScenes`. Con eso solo tomaría el tema `Road`, que es nocturno: crear un perfil de día (sin PP-02 oscura, contornos más finos) antes de activarlo.

### A7. Tramado y pixelado de pantalla completa durante el combate (visto; el código sigue igual)
- **Pixelado** (N3 a los 24 s, N4 a los 50 s, N5 a los 30 s): 1,1 s a máxima intensidad en cada objetivo cumplido o golpe fuerte. Impide apuntar justo entonces.
- **Tramado** (Dominio a los 33 s): 1,3 s por **cada** daño, así que bajo fuego sostenido no se apaga. En ese cuadro, el 74 % de la zona central es casi negra.
- Origen: `CursadaPostDirector` y `CursadaPassSettings` (`DamagePulseSeconds` 1,3; `PulsePixelAmount` 1; `PixelPulseSeconds` 1,1).
- **Arreglo:** pixelado de 0,25 s a 0,35 y solo en derrota e interferencia del Oficial. Tramado de 0,3 s a 0,2, con 2 s de espera entre pulsos. Ninguno en vista táctica.

### A8. Polvo de vehículos hecho de cuadrados (visto, Dominio; el código sigue igual)
- **Qué se ve:** una cinta de cuadrados beige duros detrás de los vehículos, muy notoria desde arriba (`dominio` a los 111 s, `dom.png`).
- **Causa:** los emisores de CB-03 (polvo), CB-10 (escape) y CB-11 (polvo y humo de boca) no indican `Textura`; la partícula sale lisa.
- **Arreglo:** poner por defecto `EmisorDeVehiculo.Disco` en `EmisorCompartido`. Dejar cuadrados solo terrones y astillas. Bajar el alfa del polvo cerca de 30 % en vista táctica y usar el color del suelo.

## Prioridad MEDIA

### M1. Dos carteles para la misma baja (visto)
"MULTIBAJA x10" (LG-05, letra fina común, a la izquierda) y "PENTA KILL" (`RachaDeBajas`, letra militar, abajo) salen juntos, con dos idiomas, dos fuentes y a veces dos cuentas.
**Arreglo:** apagar el cartel de LG-05, dejar solo su estela, y unificar en español: DOBLE, TRIPLE, CUÁDRUPLE y QUÍNTUPLE BAJA.

### M2. Enemigos oscuros y parecidos entre sí de noche (por código)
- Luminancia de los trajes: Zapador 0,040 y 0,015; Oficial 0,018; acero 0,024; Fogonero 0,079. Son casi negros.
- Los tres de a pie comparten altura y paso. A más de 25 m se distinguen casi solo por el acento.
- El contorno es igual para todos: `V/Integration/SP/Probes/SpOutlineProbe.cs` nunca asigna `EnemyElite`, aunque la categoría existe.
- **Arreglo:** aclarar los trajes a 0,08 o 0,12; usar `EnemyElite` para los seis; exagerar la silueta: Fogonero con tanques un 25 % más anchos, Oficial con antena más alta, Zapador con pala y mochila más grandes.

### M3. Avisos sonoros repetidos (por código)
- `MinaArmada` suena en el Mortero al cargar, en el Zapador al plantar y en la mina al quedar puesta.
- `MinaPitido` suena en la Mula al apuntar, en el Zapador al lanzar y en la mina por estallar. Las reacciones correctas son opuestas.
- El Fogonero avisa con el mismo sonido del chorro.
- **Arreglo:** tres sonidos propios: carga metálica (Mortero), servo de torreta (Mula) y chispa con siseo (Fogonero).

### M4. Modelos que pueden quedar negros en N1 (por código, ocasional)
`SombrasDeLuces.SacarSondasALosNuevos` procesa cada actor una sola vez. Si corre en los dos cuadros previos a `Montar`, las piezas nuevas siguen usando las sondas nocturnas.
**Arreglo:** en `KitDeEnemigo.Pieza`, si `LuzLegible.SinSondas`, poner `lightProbeUsage = Off`.

### M5. Lluvia y gotas de lente demasiado grandes (visto, N3 y N5)
Hay barras blancas que cruzan media pantalla y óvalos grises que flotan junto a la mira. Además, llueve con cielo estrellado y luna llena.
**Arreglo:** no emitir lluvia a menos de 2 m de la cámara, limitar su ancho en pantalla y dejar las gotas al 15 % exterior. Con lluvia, bajar las estrellas y sumar nubes. Confirmar que no se dibujan dos lluvias a la vez (EX-06 y CB-30).

### M6. Señales rojas y amarillas que compiten (visto)
En un mismo cuadro conviven aro rojo en la mira, círculo rojo bajo el jugador, rombos rojos, línea roja de ataque, columna amarilla, escuadras amarillas y celestes, y flechas celestes.
**Arreglo:** el círculo del jugador, blanco o celeste. Escuadras celestes al 40 % salvo que se pida cobertura. La columna amarilla, solo para el objetivo activo y sin tapar al soldado a menos de 5 m.

### M7. Vista táctica de Dominio (visto; UI anterior)
- Rombos de vehículo enemigo muy grandes que tapan la bandera.
- Textos "REANIMAR" y cruces dibujados **encima** de la tienda.
- "BANDERA X CAPTURADA" pisado por íconos.
- **Arreglo:** limitar el rombo a 28 px, ocultar los textos del mundo con la tienda abierta y dar fondo propio al aviso. Verificar contra la UI nueva: el PDF no muestra esta combinación.

### M8. La luz mejoró, pero falta probarla en partida
Brillo medio de la zona central (0 a 255): capturas actuales 67 a 87 de noche y 137 en Bruma, con 0 % casi negro. En los videos viejos: 25 a 39, con hasta 50 % casi negro. El cambio es grande, pero compara editor con juego.
Siguen flojos: vistas aéreas de N3, N4 y N5, y las paredes de las terrazas de N5.
**Arreglo:** regrabar los 6 niveles y exigir en juego brillo medio de 60 o más y menos de 5 % casi negro.

### M9. Humo que tapa la mira (visto, N1)
Una nube blanca opaca cubre el centro cerca de los 84 s.
**Arreglo:** desvanecer las partículas a menos de 3 m de la cámara y limitar el humo de impacto al 25 % de la pantalla.

## Prioridad BAJA

- **B1. Bruma es otro estilo:** de día, saturada y con pueblo de colores; el resto es noche de guerra. El nombre promete niebla y no la hay (empieza a 180 m). Bajar la saturación cerca de 20 %, traer la niebla a 90 m y sumar daños, humo lejano y sacos.
- **B2. Dos aguas distintas:** azul intenso en N3 y verde azulado en Bruma, las dos planas. Unificar material, con orilla húmeda y brillo suave.
- **B3. Suelo repetido** en Bruma desde arriba: se nota la cuadrícula. Mezclar dos escalas de textura.
- **B4. Suavizado incompleto:** terrazas de N5 rectangulares, rampas como tablas lisas, muros rectos en N4. Tutorial, N1 y N2 no se tocaron.
- **B5. Orillas de N3:** el río termina contra una pared de roca. Cerrar con cascada, junco o niebla.
- **B6. Dron poco visible:** mide menos de 1 m y vuela a 6 m, difícil de ver contra el cielo nocturno. Sumar una luz inferior constante y una sombra o aro en el piso durante la picada.
- **B7. Texto del Oficial:** "SEÑAL INTERFERIDA" usa la letra por defecto de Unity (`InterferenciaDeSenal.cs`). Pasarlo a la fuente del HUD.

## Ficha de los enemigos nuevos (por código)

| Enemigo | Silueta | Animación | Se distingue |
|---|---|---|---|
| Dron Avispa | Única | Muy buena: flota, se encabrita, pica y cae en espiral | Sí, si se lo ve contra el cielo |
| Fogonero | Buena: tanques y lanza | Buena: retroceso, barrido, manos en la lanza | Sí de cerca; mejor en el fuego |
| Mortero Yunque | Única: tubo y operador agachado | Buena: carga, dispara y huye | Sí; el color confunde |
| Mula | Única: oruga con mástil | Muy buena: eslabones, torreta, se desarma | Forma sí; **el color dice aliado** |
| Zapador | Media: mochila y pala | Buena: cava y lanza por lo bajo | Dudoso a distancia |
| Oficial | Media: capote, gorra y antena | Buena: radio, pistola | Dudoso; violeta igual al Pesado |

La geometría es propia, ninguno es un soldado repintado, y todos avisan al menos 0,8 s. El problema no es el modelado sino el color, el contraste y los marcadores.

## No son fallos del juego
- **Barras rojas sobre los soldados y parches azules o magenta en el piso** de `luz/final` y `suave/`: no aparecen en los videos. Parecen la barra de vida y el cono del minimapa, que la cámara de captura dibuja y la del juego no. Conviene excluir esas capas para no confundir.
- **Casas y río negros** en la vista cenital de Bruma: el resto de las tomas los muestra bien.

## Orden sugerido
1. A1, A3, A4 y A8: cambios chicos con mucho efecto.
2. A2, A7 y M1: limpiar la pantalla.
3. A5, M2 y M3: identidad de los enemigos.
4. A6 con perfil de día, y después B1.
5. Regrabar los 6 niveles y hacer una toma de cada enemigo a 10, 25 y 50 m, de noche y en vista táctica. Sin eso no se puede dar por cerrada su legibilidad.
