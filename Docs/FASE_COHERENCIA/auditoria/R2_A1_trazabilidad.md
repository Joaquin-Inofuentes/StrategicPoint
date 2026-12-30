# Auditoría 1 (ronda 2): trazabilidad de pedidos

Revisado sobre el commit `b2973c96`, leyendo código, diferencias desde `43e90628` (ronda 1), registros de `Logs/cola` y archivos de video existentes. No se ejecutó Unity, no se jugó ni se miraron los videos: todo lo que depende de cómo se ve en pantalla queda sin confirmar.

Prefijos: `S/` = `Assets/_Project/Scripts/`, `V/` = `Assets/E_VFX/`.

**Resultado:** ningún pedido quedó sin empezar. De las 12 correcciones de la ronda 1: 4 aplicadas, 6 a medias y 2 sin aplicar.

## Pedido por pedido

| Pedido | Estado | Evidencia | Qué falta |
|---|---|---|---|
| Sin nieve, coherencia | Hecho | Barro, polvo y ceniza en `V/Cursada/Scripts/View/CursadaWorld.cs`; "nieve" queda solo en rutas y nombres internos | Ceniza de N1 con el mismo color que en la ronda 1 (`:473`) |
| Huellas del tanque | Hecho | Dos bandas cada 0,35 m, 90 s + 30 s (`S/Efectos/CintaDeSuelo.cs:15-24`); rastro enemigo de 20 s en minimapa (función `AnotarEnMinimapa`); MULA (`S/Enemigos/EnemigoMula.cs:144`) | Tope compartido: 4800 tramos de oruga (`CB01_HuellasDeOruga.cs:8`), menos en calidad baja |
| 36 efectos nuevos | Hecho | `S/Efectos/CatalogoDeCampo.cs:39` en adelante; 36 archivos | CB-22 (humo) solo sale con la compra en Dominio o el Oficial: no hay granada de humo en la campaña |
| Variantes | Parcial | `V/Final/Integration/SP/Variantes/` sin cambios desde la ronda 1 | `VARIANTES.md` declara que no varían calibre, arma, bando, fase ni distancia. Trazadoras: solo velocidad (`VariantesImpacto.cs`). LG-09 sin variante; ocho CU no pasan por el variador |
| Influencia | Parcial, mejoró | Ver abajo | Cráter, vegetación alta, vidrio, moral |
| 5 enemigos o más | Hecho (6) | N1 y N2 `S/Niveles/ComposicionDeEnemigos.cs:42-65`; N3 `Nivel3_PuenteCortado.cs:143-275`; N4 `Nivel4_RefineriaEnLlamas.cs:327-383`; N5 `Nivel5_LaAntena.cs:90-250` | El jugador no los compra: así lo pide el plan |
| Niveles existentes | Parcial | Escenas suavizadas (`S/Editor/Niveles/SuavizadoDeClasicos.cs:20`) y limpieza al cargar (`S/Presentation/AjustesDeNivelCoherencia.cs`) | Limpieza sin medir |
| 3 niveles nuevos | Hecho | `Nivel3`, `Nivel4`, `Nivel5`; el candado dice qué nivel falta ganar (`S/Presentation/MainMenuController.cs:364`) | Siguen encadenados: hay que ganar N2 |
| Captura la bandera | Hecho | Tope de tropa y vehículos por banderas (`S/Dominio/CatalogoDeUnidades.cs`, `TopeDeSoldadosCon`) | Teclas y modelo del ligero |
| UI | Hecho | Tienda con cupo (`S/Dominio/DominioHud.cs:362`), récord por mapa (`DominioDirector.cs:51`), minimapas horneados | Nada relevante en código |
| Video | Parcial | Archivos sueltos por nivel en `/opt/spbuild*/out` | Ver hallazgo 1 |

## Correcciones de la ronda 1

| # | Corrección | Estado | Evidencia |
|---|---|---|---|
| 1 | Texto de granada y disparo | A medias | Avisos automáticos cortados en `S/Ai/AiBrain.Granadas.cs:179`. Queda "X: GRANADA!" al ordenar una granada (`S/Player/PlayerInputDriver.Radial.cs:371`). No se agregó la comprobación pedida |
| 2 | Dificultad de Dominio | Aplicada | Preferencia propia, MEDIO de fábrica (`S/Dominio/AjustesDePartida.cs:31-36`). Ver mediciones |
| 3 | Tutorial, N1 y N2 cuadrados | Aplicada | `SuavizadoDeClasicos.cs`, también N4. Las terrazas de N5 ya tenían faldón de roca (`SuavizadoDeNivel.cs:532`); su planta sigue rectangular (`Plano_Nivel5.cs`, función `Colina`) |
| 4 | Luz | A medias | `S/Presentation/LuzLegible.cs` sin cambios. En N5 se agregaron sendero y carteles. No encontré un cambio específico para el suelo de N4 ni la vista táctica |
| 5 | Influencias sueltas | A medias | Hecho: polvareda (`S/Ai/AiBrain.Vehiculos.cs:83`), lluvia baja el oído y ceniza la visión (`S/Efectos/InfluenciaDeCampo.cs:53-54`). Falta: cráter y vegetación |
| 6 | Más banderas, más tropa | Aplicada | 8 + 2 por bandera; vehículos de 1 a 4 |
| 7 | Medir limpieza y rendimiento | Sin aplicar | No existen `Docs/FASE_COHERENCIA/LIMPIEZA_NIVELES.md` ni `Docs/RENDIMIENTO.md` |
| 8 | Variantes de forma y color | Sin aplicar | Sin diferencias en `Variantes/` |
| 9 | Bruma de día | A medias | Se quitó la gradación nocturna (`V/Final/Integration/SP/Bootstrap/SpDayTuning.cs`). Linternas, láser y faros (`CB32_LucesTacticas.cs`, `Buscar`) y frente lejano (`CB29_FrenteLejano.cs`, `AlIniciar`) no distinguen día. Siembra aún a ±40 m (`VestidoDeContexto.cs:81`) y altura menor a 0,6 m (`ContextoDeNivel.cs:88`) |
| 10 | N3 a N5 bloqueados | Aplicada | El cartel ya existe: "BLOQUEADO: GANA EL ..." |
| 11 | Detalles de Dominio | A medias | Récord por mapa y texto de dificultad, hechos. Siguen F5 a F8, F11, Insert e Inicio (`MandoDeDominio.cs:21-23`) y el ligero es el blindado sin cañón (`TiendaDeUnidades.cs`, `EntregarVehiculo`) |
| 12 | Ceniza de N1 | A medias | Color sin cambios; sí bajó el tapado cerca de la cámara (`Ex06_ClimaView.cs`) |

## Mediciones de Dominio

Partidas jugadas por el piloto automático, no por una persona.

| Dificultad | Cruce | Bruma |
|---|---|---|
| MEDIO, ajuste vigente (tanda t10) | jugador 3, rival 1 | jugador 3, rival 1 |
| FÁCIL (t6, ajuste anterior) | jugador 1, rival 0 | jugador 1, rival 0 |
| DIFÍCIL (t7, ajuste anterior) | jugador 0, rival 1 | jugador 0, rival 1 |

La ronda 1 pedía 5 partidas por mapa y dificultad: hay 4 en MEDIO y 1 en las otras dos. Las seis victorias del jugador en MEDIO fueron holgadas: el rival no pasó de 1638 puntos contra 4000.

## Pruebas

- `f1_coh3.log` (00:39 UTC): 130 comprobaciones de coherencia en OK, ninguna en falla.
- `f1_suite3.log` (00:40 UTC): terminó con código 0.
- `j5.xml`, con 2 fallas de 2319, sigue siendo el único resultado de esa batería en la carpeta y es anterior a todas las correcciones. No sé si esas fallas persisten.

## Pendientes por prioridad

1. **Alta. Video final.** No existe el montaje único del plan ni `Tools/Linux/montar_video.sh`. Los de Tutorial y N2 son de antes de las correcciones; el de N1 se estaba regrabando.
2. **Alta. Variantes.** Es un pedido literal ("mucho más variantes") y no avanzó. Empezar por color por bando y grosor en trazadoras, y tipo por origen en explosiones.
3. **Media. Texto de granada** al dar la orden, más la comprobación que evite que vuelva.
4. **Media. Influencias faltantes:** cráter, vegetación, vidrio y moral.
5. **Media. Limpieza y rendimiento** sin medir.
6. **Media. Bruma** con efectos nocturnos de día.
7. **Media. Dominio MEDIO:** más partidas, y al menos una jugada por una persona.
8. **Baja.** Teclas de Dominio, modelo del ligero, ceniza de N1, terrazas de N5, humo en campaña.
