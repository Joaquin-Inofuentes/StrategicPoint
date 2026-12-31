# Fase 4, áreas D y E: lancha y helicóptero

**Resumen:** lancha a mitad de largo; río y valle con enemigos nuevos.

| Punto | Hecho | Cómo se comprobó | Falta |
|---|---|---|---|
| D. Tramos a la mitad | Puntos de control cada 450 m (antes 900); misión de 3150 m | `F4-VEH-TRAMOS`, `TOT-SEC-DURACION` | — |
| D. Bombas | Bombardera naranja: titila 0,9 s y suelta barriles. La Urraca también los suelta | `F4-VEH-BOMBAS` | — |
| D. Bombas contra ellos | Un tiro, un tiburón o el casco las revienta; la onda (5,5 m la mina, 8 m la bomba) daña a sus lanchas y encadena otras bombas | `F4-VEH-BOMBAS` (las tres causas, y que no alcance a la lejana) | — |
| D. Tiburones | La aleta ronda, luz roja 1,1 s, embiste por la línea en la que ibas | `F4-VEH-TIBURON` | — |
| D. Tormentas | Tres (antes una), siempre arrancan en calma y avisan cada ráfaga | `F4-VEH-TORMENTAS`, `TOT-SEC-HURACAN` | — |
| D. Olas | De frente (frena) y cruzada (empuja de costado). Siempre queda un paso | `F4-VEH-OLAS` | — |
| D. Curvas | Cerradas, con flechas en la orilla; la corriente tira hacia afuera | `F4-VEH-CURVAS` | — |
| D. Rocas y escombros | Rocas fijas con boya; troncos y restos que se esquivan o rompen | `F4-VEH-ROCAS` | — |
| E. Tren de carga | Sale tres veces (250, 880 y 2300 m) con seis enemigos. Sin nadie arriba frena, queda atrás y vuelve el mismo tren cargado | `F4-VEH-TREN` | — |
| E. Motos | Grupos de 3 o 4 desde atrás, en zigzag | `F4-VEH-MOTOS` | — |
| E. Drones de todos lados | Seis entradas; el cartel dice cuál. No tiran hasta plantarse a la vista | `F4-VEH-DRONES` | — |
| E. Más variedad | Drones suicidas y camión bomba (daña a los suyos si revienta antes) | `F4-VEH-SUICIDA`, `F4-VEH-CAMION-BOMBA` | — |
| E. Tren blindado | Sus vagones ya no desaparecen al pararlo: pierden velocidad y quedan atrás | `TOT-SEC-HELI-TREN` | — |
| Tutoriales | Lancha: paso «LEÉ EL RIO». Helicóptero: «EL TREN DE CARGA» en lugar del paso del control (el tope son siete) | Jugados en Play: 14 de 14 pasos | — |

`F4-VEH-VARIEDAD` juega cinco semillas por misión: aparece todo lo nuevo en cada una y no se crea ningún objeto de la misión después de cargar.

## Dificultad con el bot medio (semillas 100 a 109, promedio)

| | Gana | Duración | Vida final | Daño recibido | Caídas (total) | Convoy final |
|---|---|---|---|---|---|---|
| Lancha antes | 10/10 | 333 s | 36 | 211 | 4 | — |
| Lancha ahora | 10/10 | 168 s | 21 | 208 | 2 | — |
| Helicóptero antes | 10/10 | 307 s | 49 | 232 | 7 | 53 |
| Helicóptero ahora | 10/10 | 295 s | 38 | 238 | 5 | 33 |

La lancha recibe el mismo daño en la mitad del tiempo: es más intensa, pero los controles, el doble de seguidos, reparan más.

## Comprobaciones viejas que cambiaron
- `COH-SEC-02`, `TOT-SEC-DURACION` y `TOT-SEC-DURACION-A-FONDO`: la lancha debe durar de 2 a 4 minutos (antes de 4 a 8), porque el pedido parte los tramos a la mitad. Las otras dos misiones, igual.
- `TOT-SEC-RACHA` y `TOT-TUT-VEHICULO-RITMO`: la semilla dura pasó de 876495681 a 566150928. Al cambiar los encuentros, la vieja dejó de hacer caer al bot medio. La nueva se eligió entre 60 al azar con el mismo criterio; la vieja se sigue probando en el tutorial.

## Archivos
Nuevos en `Secuencias/`: `MisionLancha.{Bombas,Tiburones,Rio}.cs`, `MisionArtillero.{TrenDeCarga,Motos,Drones}.cs`, `PiezasReusadas.cs` (mallas de `Mil/` y `Vida/`).
Ajeno: `Tutorial/Modos/ModoSecuencias.cs` (textos y pasos). `Secuencia.cs` y `SecuenciaHud.cs` no se tocaron.

Capturas: `capturas/veh_*.jpg`.

## Portón (`porton.sh veh --rapido`)
Compila; 740 comprobaciones, 15 rojas: 12 conocidas y 3 fuera de la lista. La suite suma otras 2.
- También fallan en `claude/fase4` sin estos cambios, en esta máquina: `MIL-PRE-COSTO` y `TOT-AMB-COSTO-OLEADA` (tiempos), y en la suite `Resources.Load` en `UI/Inicio/Estilo.cs` y `Transform.Find` (147 de 143).
- `TOT-HIS-CAMPANA` sí la provoca este cambio: guarda una huella del código de los capítulos, y la lancha y el helicóptero lo son. Hay que correr `JugarCampana` (unos 25 min) con todas las ramas unidas; hacerlo antes no sirve, porque cualquier otra rama vuelve a cambiar la huella.

Después del portón solo cambió el tamaño del tiburón; se repitieron `F4-VEH-*` y `TOT-SEC-*`, todas en verde.

## Sin probar
- Build WebGL (rendimiento y carga en el navegador).

## Unión con disparo (`892c2664`)
- El zoom, el cursor y el desgaste funcionan en las dos misiones. El último camión del convoy también se desgasta, y la onda de una bomba marca impacto en el cursor.
- Las piezas del desgaste se arman al cargar (`PiezasReusadas.ConDesgaste`), no con el primer daño. La gente, los tiburones y los escombros no largan humo.
- Después de unir: `F4-VEH-*`, `TOT-SEC-*` y `COH-SEC-*` en verde. `F4-DIS-01` queda roja por el zoom por velocidad de la moto; está corregida en `a9422894` de `claude/f4-disparo`, que esta rama no trae. El portón no se repitió.

## Verificación final con `claude/fase4` y `claude/f4-disparo` unidas
- `F4-VEH-*` (16), `TOT-SEC-*` (21) y `F4-DIS-*` (6) en verde. Nuevas: `F4-VEH-ZOOM` (tiburón y tren), `F4-VEH-MARCAS` (impacto y destrucción de cada enemigo nuevo, a tiros y con bomba) y `F4-VEH-DESGASTE` (lanchas, convoy, tren blindado y vagones de carga).
- Los vagones del tren de carga se ven más golpeados cuanta menos gente les queda.
- `-secuenciarecorrido`: 0 fallas y 0 errores, desde el menú hasta la vuelta a la historia.
- `RecorridoSecuencia.cs`: buscaba el botón viejo de abandonar, cortaba a los 420 s y se caía al sacar la foto de la pantalla de mapas.
- Ajeno, `UI/Inicio/Estilo.cs`: `FondoCubriente` asignaba `uvRect` mientras se dibujaba y dejaba un error de Unity en cada cambio de tamaño del menú. Ahora escribe los vértices directamente; se ve igual.
