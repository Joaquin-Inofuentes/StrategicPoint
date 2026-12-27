# sub10 · Pulido de los niveles viejos (A01 puntos 8, 9 y 12)

Rama `claude/sub10-pulido-niveles`.

## Qué cambió
| Nivel | Cambio |
|---|---|
| Tutorial | El enemigo del cuchillo se le viene encima a los 2 s; el panel se vuelve translúcido con el enemigo a menos de 7 m. |
| N1 | El civil queda custodiado por un oficial, su guardia y un relevo que llega al caer el oficial. El rombo señala al que quede. |
| N2 | Mecha del portón norte 20 → 10 s; sin el cartel repetido con la mecha encendida. |
| N3 | Fases nuevas `puesto` (flanco oeste, cable del detonador) y `morteros` (batería en los flancos de la otra orilla). En la columna, cada baja descuenta 2 s. |
| N4 | Fases nuevas `planos` (sala de bombas) y `generador` (apaga los reflectores). |
| N5 | Transmisión 150 → **90 s**, dos cortes del generador que hay que arrancar, oleadas sin esperas vacías. |
| Menores | Victoria de N3–N5 con la escena detrás, placa bajo la tabla translúcida, medalla de logro en la esquina, cartel de cohetes cada 30 s (el segundo a los 10 s), "¿Primera vez?". |

## Medición (piloto `Niveles/Editor/PilotoDeNiveles.cs`, sin gráficos)
"Antes" = principal en `4a18fe5c`. Escuadra invulnerable, puntería perfecta y sin leer carteles: sirve para comparar,
**no** es la duración de una partida humana. "Muerto" = segundo quieto, sin disparar, sin enemigos a la vista a 30 m y sin usar [E].

| Nivel | Duración antes → después | Segundos muertos | Peor racha |
|---|---|---|---|
| N1 | 270 y 184 s → 187 s | 52 y 6 → 9 | 15 y 3 → 5 |
| N3 | 103 y 103 s → 110 s | 20 y 32 → 32 | 8 y 12 → 11 |
| N4 | 54 y 54 s → 78 s | 3 y 2 → 3 | 2 → 2 |
| N5 | 199 s → 155 s | 130 → 64 | 32 → 12 |

Una primera corrida "antes" de N5 (189 s) no vale: el piloto forzó la fase Resistir a los 150 s.

**Resultado flojo:** con este piloto N1 no se alarga de forma medible (la diferencia entre corridas "antes" es mayor que el
efecto) y N3 solo suma 7 s, aunque los dos tienen más enemigos y más objetivos. Con una persona deberían pesar más, pero no
está medido.

## Pruebas
- `ChecksCoherencia -coh COH-NIV`: 17/17. `-coh COH-HIS`: 5/5.
- Coherencia completa (antes del último cambio de N1): 262 OK, 2 FALLA ajenas (`COH-AMB-06`, `COH-BES-12`).
- Suite (antes del último cambio de N1): 4 checks fallan, por `Resources.Load`/búsquedas en `Historia` y `Ambiente`; mis
  cambios no agregan ninguna búsqueda ni `Resources.Load`.
- `verificar_estatico.py`: 4 problemas ajenos (2 `.meta` huérfanos, `KitDeAmbiente.cs`, `EscenaDeHistoria.cs`).
- `SondaDelCuchillo`: enemigo derribado a los 2,9 s sin mover al jugador.
- Se actualizaron las listas/índices de fases esperadas en `ChecksCoherencia.Nivel3`, `.NivelN4` y `.AuditoriaR2`
  (`COH-NIV-PC-02`): son las fases nuevas, no se aflojó ninguna exigencia.

## Sin verificar
- Nada se miró en pantalla: pantalla de victoria, placa, medalla, panel translúcido y generador de N4 (cubo amarillo provisorio).
- La mecha del portón de N2 no se midió en partida.

## Archivos fuera de mis carpetas (para fusionar)
| Archivo | Qué |
|---|---|
| `Core/Loc.cs`, `Editor/MenuSceneBuilder.cs`, `Scenes/SC_MainMenu.unity` | 1 línea: "¿Primera vez?" |
| `Presentation/GameOutcomeController.cs` | `Awake`: baja la bandera de la medalla |
| `Presentation/PantallaDeResultado.cs` | placa bajo la tabla y bandera de la medalla |
| `E_VFX/Final/View/Game/Lg09_MedallaLogro/Lg09_MedallaLogroView.cs` | posición en la esquina con pantalla de resultado |
| `Tutorial/TutorialManager.cs`, `Tutorial/TutorialUI.cs` | paso del cuchillo y panel translúcido |
| `Historia/GuionDeCampana.cs` | índices de fase de 3 avisos de radio (N3 y N4) |
| `Editor/ChecksCoherencia.{Nivel3,NivelN4,AuditoriaR2}.cs` | fases esperadas |

## Segunda tanda (pedida por el coordinador, sobre `coord-total`)

### Alarma y sigilo del Nivel 4
- Causa reproducida con `SondaA01` sin tocar nada: alarma a los 3,43 y 3,50 s (`Enemigo_Centinela_1 detecto a Soldado_1_Vega a 29 m`).
  La escuadra abría fuego sola y el centinela oía el tiro (oído: 48 m).
- Ahora: la escuadra está en alto el fuego hasta la alarma; la dan tus tiros a 48 m o menos de un centinela, un centinela herido,
  un reflector, o un centinela que te ve durante 2 s (margen para callarlo con [F]). Una baja a cuchillo es silenciosa.
  Custodios y guardias nuevos cuentan como centinelas.
- Después: 60 s sin tocar nada, sin alarma. El piloto sí la dispara, porque tira desde lejos (no juega en sigilo).
- Prueba nueva `COH-NIV-G-N4c`. El recorrido completo en sigilo a cuchillo **no** se jugó.

### `COH-NIV-PC-02`
La reanudación no estaba rota: la huida dejó de ser la fase 4 (hoy es la 6, por `planos` y `generador`). La prueba toma ahora el
número con `d.IndiceDeFase(Nivel4_RefineriaEnLlamas.FaseDeHuida)` y sigue exigiendo `Huyendo`, `Alarma`, sin `Sigilo` y sin nota de sigilo.
Está en verde.

### Medición de N4
82 s (antes 54 s), 5 s muertos, peor racha 2 s.

## Para el coordinador (no hecho, no es mío)
- El rótulo ZAPADOR tras la placa de efectos es de la grabadora (`Assets/ZzGrabador/`).
- La grabadora usa `GuiaDeNivel.Clave`: verá las fases nuevas `N3/puesto`, `N3/morteros`, `N4/planos`, `N4/generador` (no probado).
- En `S/Operacion` (hoy de sub20) toqué `TanqueJefe.cs` (cartel cada 30 s) y `OperacionDirector.Infiltrar.cs` (mecha 10 s).

## Portón final (con `coord-total` ya fusionada)
`Tools/Linux/porton.sh`: compila sin errores, suite OK, coherencia 338/338, ChecksTotal 60/60. El script termina en FALLA solo
porque la corrida reescribe `Docs/FASE_TOTAL/bestiario_siluetas.png` (de otro módulo); no se versionó.
Las cifras de la sección "Pruebas" de arriba son de la primera tanda y quedan reemplazadas por estas.
