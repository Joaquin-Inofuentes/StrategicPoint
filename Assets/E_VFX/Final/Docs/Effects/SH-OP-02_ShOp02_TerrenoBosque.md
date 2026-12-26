# SH-OP-02 · Terreno de bosque (N° 2)

> "Barro, hojas y pasto mezclados por altura y pendiente."

Shader Graph **URP Lit opaco**, todo procedural (sin texturas): `Shaders/SH-OP-02_TerrenoBosque.shadergraph`. Un suelo
de bosque donde barro, hojas y pasto se reparten solos según la altura y la pendiente, con roca en lo empinado; con la
lluvia se oscurece y se llena de charcos que reflejan el cielo y tiemblan con las gotas, y con la ceniza de ciudad se
cubre de gris en lo plano.

## Cómo funciona el grafo (por grupos)

| Grupo | Qué hace | Por qué |
|---|---|---|
| 1 · UV de mundo | `SGS_UVMundoXZ(Escala Textura)`; sobre esa UV `SGS_RuidoFBM` (escala 1,2) y Simple Noise fino (40) | El patrón no se estira con las lomas y cambia entre parches. |
| 2 · Máscaras | pendiente = `Saturate((1 - Dot(NormalMundo, arriba)) x 2,5)` (0 plano, 1 a 53°) → roca = Smoothstep alrededor de Pendiente Roca; altura = `Remap(Posición.y, (Altura Barro, Altura Pasto), (0, 1))` + ruido → hojas y pasto por Smoothstep con Dureza Mezcla | Las capas se reparten solas por la forma del terreno; el FBM rompe los bordes. |
| 3 · Capas | barro → hojas (celdas de Voronoi con tinte al azar de ocre a pardo) → pasto (con grano) → roca, tres Lerp encadenados | Cuatro materiales del bosque sin una sola textura; hojarasca, no naranja. |
| 4 · Humedad | albedo x (1 - 0,7 x Saturate(Humedad x 2)): x 0,3 desde Humedad 0,5; suavidad 0,12 → 0,45. Charcos = lo bajo (altura con ruido bajo 0,10-0,22 m) x lo casi plano (dot 0,90-0,97) x las manchas del FBM bajo un nivel `Smoothstep(0,2; 0,7; Humedad) x 0,5`; agua oscura (x 0,3) y lisa (0,95) | La tierra mojada se oscurece enseguida; los charcos aparecen con el suelo empapado, sólo donde el agua se junta, y crecen con la humedad. |
| 5 · Gotas y reflejo | celdas de la UV x 2,6 (~26 cm): `Floor` (celda) y `Fraction` (posición); cada celda tiene una gota con fase al azar y centro corrido, vida = `Fraction(Tiempo x 1,6 + fase)`, radio = vida x 0,42; `Sine((Distance - radio) x 26)` x envolvente (`Absolute`) x (1 - vida) x Intensidad Lluvia x charco. Reflejo = Color Reflejo x Reflejo Cielo x (`Fresnel Effect` potencia 2 + 0,15) x (1 + anillos) x charco, a Emission | Anillos que se abren y se apagan donde cae cada gota; sin lluvia no se mueve nada. La escena casi no refleja el cielo (ver "Ola 5"): el grafo lo aproxima para que el charco brille. |
| 6 · Ceniza | `Cobertura Ceniza x Smoothstep(0,87; 0,96; dot + ruido x 0,2)` → Lerp a gris medio con grano (0,135 lineal), suavidad 0,1; apaga el reflejo de los charcos | La ceniza se asienta en lo casi plano (hasta ~16°) con borde irregular; las laderas y la roca quedan a la vista. |
| 7 · Relieve | Normal From Height de ruido, grano y roca (fuera de charcos y ceniza) + anillos de las gotas | Tierra y roca ásperas, agua lisa con anillos. |

Nodos fuera de cursada (con nota en su grupo): Voronoi (3), Fraction, Distance, Sine, Absolute y Fresnel Effect (5),
Maximum (7).

### Propiedades

| Nombre visible | Referencia | Tipo | Valor | Categoría |
|---|---|---|---|---|
| Color Barro | `_ColorBarro` | Color | (0,28; 0,22; 0,17) | Superficie |
| Color Hojas | `_ColorHojas` | Color | (0,52; 0,38; 0,15) ocre | Superficie |
| Color Pasto | `_ColorPasto` | Color | (0,24; 0,44; 0,13) | Superficie |
| Color Roca | `_ColorRoca` | Color | (0,46; 0,45; 0,43) | Superficie |
| Escala Textura | `_EscalaTextura` | Range 0,2..8 | 1,5 | Superficie |
| Altura Barro | `_AlturaBarro` | Float (m) | 0,15 | Superficie |
| Altura Pasto | `_AlturaPasto` | Float (m) | 0,55 | Superficie |
| Pendiente Roca | `_PendienteRoca` | Range 0..1 | 0,55 (~39°) | Superficie |
| Dureza Mezcla | `_DurezaMezcla` | Range 0,01..1 | 0,2 | Superficie |
| Color Reflejo | `_ColorReflejo` | Color | (0,62; 0,72; 0,85) | Agua |
| Reflejo Cielo | `_ReflejoCielo` | Range 0..1 | 0,55 | Agua |
| Humedad (D) | `_Humedad` | Range 0..1 | 0 | Dinámico (código) |
| Intensidad Lluvia (D) | `_IntensidadLluvia` | Range 0..1 | 0 | Dinámico (código) |
| Cobertura Ceniza (D) | `_CoberturaCeniza` | Range 0..1 | 0 | Dinámico (código) |

Colores en rango a propósito (el showcase no tiene bloom ni tonemapping) y separables por color: el barro es poco
saturado y oscuro, las hojas ocre y saturadas, el pasto verde y la roca gris. El reflejo llega como mucho a ~0,56 de
emisión (lineal), dentro del rango útil sin bloom.

## MVC

- **Modelo** (compartido): `WeatherModel` (mezcla de climas, humedad que integra la lluvia).
- **Controller** `ShOp02_TerrenoBosqueController`: `WeatherChanged` → `SurfaceWetnessCue(humedad, ceniza, lluvia)`;
  ceniza = intensidad sólo con tema City y precipitación Ash; lluvia = intensidad sólo con Rain. No repite un cue
  idéntico.
- **Vista** `ShOp02_TerrenoBosqueView` (`ITargetedView`, sin entidad: el clima es del ámbito): objetivos con renderers
  de terreno; lleva `_Humedad`, `_IntensidadLluvia` y `_CoberturaCeniza` al valor del cue en `BlendSeconds` con
  `MaterialDriver`, escribiendo sólo mientras algo cambia. `ResetCue` limpia todo (seco).
- **Config** `ShOp02_TerrenoBosqueViewConfig`: `BlendSeconds` 0,5 en la config generada (ola 5; antes 1).

## Escenario y estación (10 s, tarima)

Parche `M_Terreno_Parche` (6 x 6 m, lomas de hasta 1,2 m) cubriendo la tarima, con `Materials/SH-OP-02_TerrenoBosque.mat`.
Cámara de la estación (ola 5): (0; 3,1; -7) mirando a (0; 0,45; -0,4), unos 22° hacia abajo, para ver desde arriba la
franja baja del frente donde se juntan los charcos. Sigue en z = -7 como la estándar: la ficha (a 4,5 m de la cámara en
horizontal) queda donde siempre, delante de la tarima.

| t (s) | Comando | Qué se ve |
|---|---|---|
| 0 | (el modelo arranca seco) | barro en lo bajo, hojarasca ocre en las faldas, pasto arriba, roca en lo empinado |
| 1,5 | `WeatherChangeRequested(Forest, Rain, 1, mezcla 2 s)` | el suelo se oscurece (a x 0,3 con humedad 0,5, ~4,6 s) |
| ~4,7-5,3 | (la humedad sigue subiendo) | aparecen los charcos en la franja baja y crecen; las gotas abren anillos |
| 6,0 | `WeatherChangeRequested(City, Ash, 0,8, mezcla 2 s)` | la lluvia se corta (7 s) y la ceniza cubre lo plano (hasta 8 s) |
| 10 | reinicio | seco |

## Cómo verlo

`Scenes/VFX_Showcase.unity`, fila 0, columna 1 (SH-OP-02). Captura del catálogo a **5,5 s** (ola 5; antes 4,5 s, con la
humedad mostrada en ~0,35): lluvia a pleno y humedad mostrada ~0,8. Tiene que verse el suelo claramente más oscuro que
en el neutro (marrones y verdes apagados) y, en la franja baja del frente, manchas de agua gris azulada que brillan más
que el suelo mojado de alrededor, con anillos chicos (gotas). En el final (9,8 s) la ceniza gris media cubre lo plano
(el frente, el valle y las cimas chatas) y en las laderas se ve el suelo todavía mojado.

## Cumplimiento de la consigna

| Check | Dónde |
|---|---|
| Desplazamiento de vértices | No (no se declara) |
| Dinámico por código | `_Humedad`, `_IntensidadLluvia`, `_CoberturaCeniza` (MaterialPropertyBlock desde la vista) |
| Método de cursada | Shader Graph URP Lit |
| Trigonometría | Sine en el grupo 5 (anillos de las gotas) |
| Operaciones vectoriales | Dot Product en el grupo 2 (pendiente), Distance y Fresnel Effect en el grupo 5 |
| Subgraphs | `SGS_UVMundoXZ`, `SGS_RuidoFBM` |
| Sticky notes | una por grupo (80+ caracteres) |
| Propiedades prolijas | sección 11.3 |
| Assets propios | malla de la forja, sin texturas |

Tests: `Tests/EditMode/Effects/ShOp02_TerrenoBosqueTests.cs` (controller, escenario con el WeatherModel real y el héroe
a 5,5 s, cámara y ficha de la estación; `Graph_UsesDotProductForSlope`, los checks del grafo y
`Graph_PuddlesReflectTheSky` en Unity) y `Tests/PlayMode/Effects/ShOp02_TerrenoBosquePlayTests.cs` (6 casos +
aceptación (a), (c), (d) y (e) de la ficha, charcos que reflejan el cielo y ceniza gris media).

## Ola 5 (W5_H2): por qué cambió

La revisión (REV-A §2) vio el héroe casi igual al neutro (luminancia -4,7 %, sin charcos ni ondas), la ceniza blanca
como nieve y las hojas naranjas. Causas: la humedad oscurecía poco (x 1 - 0,45 x Humedad) y la vista, con 1 s de mezcla,
iba ~0,3 por detrás del modelo (0,35 mostrada a 4,5 s); los charcos sólo existían bajo 3-10 cm de altura (el borde del
parche) y la escena casi no refleja el cielo (medido en las capturas: el reflejo de entorno aporta entre 0 y 0,3 de lo
que daría el cielo; el charco de SH-TR-04, con suavidad 0,92, también se ve mate), así que la suavidad 0,92 no daba
brillo; la ceniza era 0,46 lineal (~0,7 en pantalla) y cubría hasta 56° de pendiente.

Ahora: oscurecimiento x 0,3 desde Humedad 0,5, charcos en manchas de la franja baja y plana con un reflejo aproximado
del cielo (Fresnel a Emission, Reflejo Cielo 0,55) que las gotas modulan, ceniza gris media (~0,38 en pantalla) sólo en
lo casi plano, hojas ocre, mezcla de la vista 0,5 s, héroe a 5,5 s y cámara más alta. Si algún día la escena hornea la
sonda de reflexión, bajar Reflejo Cielo (si no, el charco sumaría los dos reflejos).
