# sub07 · tutoriales de los modos nuevos

## Qué hace
"Primeros pasos" (4 a 7 pasos) para Cruce de Vías (MOBA), RTS, bandera, moto, lancha, helicóptero, playa de maniobras, temporal,
bestiario (pantalla + olas) y polígono. Cada paso avanza por estado real del juego. Cartel chico contra un borde, se salta con
RETROCESO (o clic), se guarda (`sp_tutmodo_<id>`) y se reactiva en Configuraciones > TUTORIALES DE MODOS. No sale en bots ni
autoplay. Código: `S/Tutorial/Modos/`. El polígono se engancha desde `ModoBestiario` (sin líneas nuevas en archivos ajenos).

## Segunda vuelta (reglas nuevas de cada modo)
- MOBA reescrito: moverse, habilidad, tren, convoy, rango (Ctrl+1), relevo (Tab), torre. Quitados golpe final y compra.
- Moto: vado, rampa y tornado. Helicóptero: tren blindado y rival. Lancha y disparo: minas, oleaje y recalentado en el texto.
- Temporal: resguardo y ojo del huracán. Bandera: rótulo SUYA. Polígono: tutorial nuevo de 4 pasos.

## Cómo se prueba
- `ChecksTotal.CorrerTodos -tot TOT-TUT` (5 pruebas, resultado en `Logs/total_checks.tsv`).
- Capturas: `XVFB=1 Tools/Linux/unity_cola.sh tutcap -executeMethod SP.EditorTools.CapturarTutoriales.Jugar -tutcaptura Docs/FASE_TOTAL/sub/sub07_capturas`.
  Correr el modo bandera reescribe materiales `M_Vestido_*`: devolverlos con `git checkout`.
- Límites: ninguna persona lo jugó. Las pruebas completan cada paso con un bot que se ayuda: en RTS da la obra por terminada; en
  MOBA, clima y polígono ubica al personaje, fuerza el tren o no lo deja morir. Las capturas muestran el primer paso de cada modo
  (el segundo en el polígono), no los pasos nuevos; su ancho lo mide `TOT-TUT-03`.

## Enganches en archivos de otros (para fusionar)
| Archivo (en `S/`) | Cambio |
|---|---|
| `Moba/JuegoMoba.cs` | 1 línea al final de `Empezar` |
| `Rts/RtsControles.cs` | 1 línea al final de `Iniciar` |
| `Estandarte/BanderaDirector.cs` | 1 línea en `Start`, tras `Desplegar()` |
| `Secuencias/Secuencia.cs` | método virtual `MostrarPrimerosPasos` y su llamada en `Start` |
| `Secuencias/Mision{Moto,Lancha,Artillero}.cs` | 1 línea cada uno (override) |
| `Ambiente/Demo/NivelAmbiente.cs` | método virtual y su llamada en `Start` |
| `Ambiente/Demo/Nivel{Vias,Temporal}.cs` | 1 línea cada uno (override) |
| `Bestiario/PantallaDeBestiario.cs` | 1 línea en `Abrir` |
| `Zombis/Olas/ArenaDeOlas.cs` | 1 línea al final de `Preparar` |
| `UI/PanelAjustesExtra.cs` | 2 líneas (preparar y refrescar el botón) |
| `UI/LayoutDeAjustes.cs` | `"TutorialesDeModos"` en la lista de botones de INTERFAZ |

## Verificado sobre `claude/coord-total` 51e99efd
Suite: exit 0. Coherencia: 346 OK, 0 FALLA. `ChecksTotal`: 69 OK, 0 fallas.
