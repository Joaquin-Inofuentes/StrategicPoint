# sub13 · Captura la bandera

## Hecho
- `COH-CTF-04`: ya pasaba con los números de `638d7d32` (20 semillas sin partidas vacías). La falla de la línea base coincide con la versión anterior a ese commit.
- Partidas reales: el rival no anotaba (6-0 en los dos mapas; bajas 3 a 1) porque tu bando tiene IA que el otro no (repliegue, reanimación, menos dispersión). Compensado solo en este modo: `BanderaDirector.AguanteDelRival = 1.75`.
- Empate trabado (las dos banderas llevadas, hasta ~220 s sin nada): sin defensores y todos salvo 2 escoltas van por el ladrón.
- Tienda, órdenes y minimapa: TUYA / OESTE / CENTRO / ESTE / SUYA en lugar de A-E.
- Mapas vestidos con `VestidorDeNivel` (bosque el río, ruta la cantera), río como agua y minimapa horneado.
- `-bot bandera` fuera de batch: suelta el soldado y `CamaraDeBandera` sigue al portador. El enganche ya está en sub21 (`Piloto.Modos.cs`, `Bandera()`).
- Pruebas nuevas `COH-CTF-09` y `10`; `03` ampliada con el empate trabado.

## Medido (corridas automáticas, IA en los dos bandos; no son deterministas)
| Aguante rival | Partidas | Rondas (tú-rival) | Capturas (tú-rival) |
|---|---|---|---|
| 1,0 | 2 | 2-0, 2-0 | 6-0, 6-0 |
| 1,5 | 4 | 2-0 las cuatro | 23-4 |
| 2,0 | 2 | 2-1, 1-2 | 13-11 |
| 1,75 (antes del arreglo del empate) | 4 | 2-0, 2-1, 2-0, 2-1 | 24-8 |

Con el arreglo del empate: mayor rato sin novedades 29-34 s (antes hasta 170 s); soldados quietos en ventanas de 5 s (sin contar defensores) 4-12 %.

## Archivos fuera de mi carpeta
- `Dominio/DominioHud.cs` y `Dominio/MandoDeDominio.cs` (sub20): enganche `RotulosDePuntos` y `DuenoEnMinimapa`; en Dominio los textos quedan iguales.
- `Editor/Niveles/MinimapaHorneado.cs`: las dos escenas en la lista y la carpeta `Scenes/Estandarte/`.
- Nuevos: `Materials/Estandarte/`, `Materials/Vestido/M_Vestido_Suelo_Bandera_*` y `M_Vestido_Bosque_Metal`, `Textures/Vestido/T_Suelo_Bandera_*`, `Resources/Minimapas/SC_Bandera_*`.

## Sin verificar / pendiente
- Sin prueba a mano (teclado, compra, órdenes) ni en player; la cámara de `-bot bandera` en video no se vio corriendo.
- El aguante 1,75 está calibrado con IA contra IA, no con una persona jugando.
- Al entrar en Play desde el editor el fondo del minimapa no se pone (`FondoDeMinimapa` solo atiende `LoadSceneMode.Single`); la corrida automática lo pone a mano.
- El vestidor reescribe materiales compartidos `M_Vestido_*` al correr: devolverlos con `git checkout`.

## Pruebas al cierre
- `-coh COH-CTF`: 10 de 10 (COH-CTF-04: 25 capturas en 20 semillas, umbral 20; antes del arreglo del empate, 37).
- Coherencia completa: 264 OK, 2 fallas ajenas (`COH-AMB-06`, `COH-BES-12`).
- Suite: 4 fallas, las de higiene de la línea base (sub08).
