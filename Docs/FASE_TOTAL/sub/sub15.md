# sub15 · RTS

Qué es: modo `SC_RTS` (`S/Rts/`). Cómo se prueba (sin `-quit`, con `XVFB=1` si hay capturas):
`-executeMethod SP.EditorTools.BuilderRts.Jugar -rtsauto <carpeta> -rtsmapa 0|1` más `-rtsmenu`, `-rtsentrada`,
`-rtsbalance -rtsazul n -rtsrojo n -rtssemilla n` o `-rtsduelo tipo [-rtsinvertir]`. Coherencia: `-coh COH-RTS`.

Hecho: COH-ZOM-01 en verde; partida automática con código 0 en los dos mapas; ratón y teclado virtuales 33/33 en cada mapa;
sin rombos ni iconos de minimapa en la cámara, sin barra de vida duplicada en vehículos, base visible al empezar;
ventajas del bando del jugador apagadas en el RTS (duelos 8v8: azul ganaba casi siempre; ahora el ganador se invierte al
cambiar de posición, salvo Asalto en Valle Partido, donde queda ventaja roja).

Verificado: coherencia 263 OK y 2 fallas de la línea base (COH-AMB-06, COH-BES-12); suite con las 4 fallas de higiene de la línea
base; balance de 28 partidas: la dificultad más alta gana 23 de 24 cruces desiguales (detalle en `../pendientes_rts.md`).

Límites: el balance es IA contra IA (no hay partidas de una persona). Capturas en `sub15_capturas/`.

## Archivos ajenos o compartidos tocados (enganches mínimos)

| Archivo | Qué | Por qué |
|---|---|---|
| `Combat/Projectile.cs` | bandera `BandosIguales`; sin caja de cabeza y mismo radio de búsqueda | cabeza solo para balas azules |
| `Combat/WeaponHolder.cs` | cohete sin multiplicador anti vehículo si `BandosIguales` | solo lo tenía el azul |
| `Core/AjustesDeDano.cs` | con `BandosIguales`, sliders relativos a su valor de fábrica | de fábrica el daño enemigo es x0,5 |
| `Ai/AiBrain.Herido.cs` | sin repliegue del herido si `BandosIguales` | solo lo hacía el azul |
| `Ai/AiBrain.cs` | mismo radio de oído | enemigo 48 m, aliado menos |
| `Ai/AiBrain.Navegacion.cs` | con `BandosIguales`, el descarte de blancos inalcanzables vale para los dos | quitarlo trababa las partidas |
| `Core/SesionLog.cs` | saltear soldados destruidos entre cuadros | excepción en una partida RTS |

Sin `BandosIguales` (todos los demás modos) esos archivos se comportan como antes; `SesionLog` es el único cambio general.

## Visto y no tocado
- Menú: el botón CATÁSTROFES tapa a TRES SENDAS MOBA (sub04).
- MOBA y bandera probablemente heredan el mismo sesgo de combate (sin verificar).

## Para la unificación (sesión `claude/unificacion-opus`)

Pedido del coordinador: no seguir tocando código del RTS. Lo de abajo queda abierto.

### Bandos desiguales
- El combate compartido trae ventajas para el bando del jugador; el RTS las apaga con `Projectile.BandosIguales` (tabla de arriba).
  Al unificar soldados conviene que la paridad sea una propiedad del modo y no una bandera global.
- GOAP actuaba solo en el bando rojo y pisaba las órdenes de `RtsIA`: 20 espejos NORMAL daban azul 14-6 (16-4 con las bases
  invertidas, el rojo casi no atacaba) y con `-goapoff` 10-10. sub01 lo corrigió (e4f94f0b: los dos bandos, sin decidir con orden en curso).
- El gancho del modo es `ActivadorGoap.Ocupado`, puesto y quitado por `RtsDirector`. Si la creación de unidades cambia, mantenerlo.

### Espejo NORMAL contra NORMAL: A04-02 NO cierra (80 partidas, coord-total c60403a0 con GOAP de sub01)
| Tanda | Azul / Rojo | Azul % (IC95 Wilson) | Al tope de 1800 s | Partidas en que rojo no atacó |
|---|---|---|---|---|
| GOAP, bases normales | 15 / 5 | 75 (53-89) | 9 | 0 |
| GOAP, bases invertidas | 17 / 3 | 85 (64-95) | 2 | 15 |
| `-goapoff`, normales | 14 / 6 | 70 (48-85) | 8 | 0 |
| `-goapoff`, invertidas | 14 / 6 | 70 (48-85) | 0 | 13 |
| **Total con GOAP (40)** | 32 / 8 | **80 (65-90)** | 11 | 15 |
| Total sin GOAP (40) | 28 / 12 | 70 (55-82) | 8 | 13 |

Queda una ventaja del azul que **no identifiqué** y que no depende de GOAP ni de la posición. Antes dije que GOAP era la causa:
era solo parte. El 10-10 sin GOAP salió de 20 partidas sobre una base anterior y no se sostiene con 40.
Pista sin investigar: con las bases invertidas el rojo pierde casi siempre antes de su primer ataque.

### Basura por cuadro (`TOT-REN-RTS`, roja: 907 B en la última medición de sub06; 446 B en la mía anterior, con otra base)
- No investigué la subida a 907 B. Dato de sub06: con el primer ataque NORMAL a 240 s hay más combate dentro del tramo medido
  (mediana del RTS +30 %).
- Orígenes medidos: lambdas de `RtsControles.Comandos` al rehacerse, órdenes, alta y baja de soldados (suscripciones de los
  componentes compartidos; hace falta reusar unidades) y síntesis de sonido.

### Otros
- Partidas que llegan al tope de 1800 s y se deciden por puntos (frecuentes en espejos).
- `COH-RTS-05` no juega una partida real (A02-71); `RtsOrdenes` usa `UnityEngine.Random` (A02-72); sin pool de unidades.
