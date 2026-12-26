# Auditoría 1 de 10 (ronda 1): trazabilidad de pedidos

Revisado sobre el commit `43e90628`, leyendo código, escenas, registros ya existentes en `Logs/cola` y capturas. No se ejecutó Unity ni se jugó una partida: lo marcado "por código" no fue visto en pantalla.

Prefijos: `S/` = `Assets/_Project/Scripts/`, `V/` = `Assets/E_VFX/`.

**Resultado:** de 15 filas, 7 hechas y 8 parciales, ninguna sin empezar. "Hecho" admite detalles menores, que se anotan.

## Tabla de pedidos

| # | Pedido | Estado | Evidencia | Qué falta |
|---|---|---|---|---|
| 1 | Quitar nieve, dar coherencia | Hecho | Barro en lugar de nieve `V/Cursada/Scripts/View/CursadaWorld.cs:232`; polvo y ceniza `:283`; llovizna o ceniza según el lugar `:462`; bioma por nivel `S/Efectos/ContextoDeNivel.cs:214` | La ceniza clara de N1 en una grabación previa todavía se puede confundir con nieve; en la captura nueva es más parda. Quedan nombres internos "Snow/Nieve", no visibles |
| 2 | Marcas de orugas del tanque | Hecho | `S/Efectos/CintaDeSuelo.cs:15-27` (duración y tope) y `:131` (registra todos los vehículos); `CB01_HuellasDeOruga.cs:5-10`; color por superficie `PaletaDeCampo.cs:23` | Tope global de 6000 tramos: con varios vehículos se borran antes |
| 3a | Más de 30 efectos nuevos | Hecho (36) | `S/Efectos/CatalogoDeCampo.cs:37-75`; 36 archivos `CB*.cs` | Nada relevante |
| 3b | Variantes | Parcial | `V/Final/Integration/SP/Variantes/`; `Docs/FASE_COHERENCIA/VARIANTES.md` | La mayoría cambia solo tamaño, intensidad o dirección (ej. `VariantesMundo.cs`) |
| 3c | Influencia en el juego | Parcial | Conectado: humo `S/Ai/AiBrain.Sentidos.cs:53`, barro `SoldierMotor.cs:71` y `VehicleMotor.cs:112`, luz `AiBrain.Tactica.cs:759`, ruido `AiBrain.cs:631`, supresión `WeaponHolder.cs:831` | `Delata` (`CB03_BarroDeRodadura.cs:26`) solo lo llama una comprobación; `FactorDeVision` (`InfluenciaDeCampo.cs:44`) nadie lo cambia en partida; el oído solo baja con el trueno (`CB30_Tormenta.cs:157`). Sin código: cráter, vegetación alta, vidrio, moral por racha |
| 4 | 5 o más enemigos nuevos | Hecho (6) | `S/Enemigos/Enemigo{Dron,Fogonero,Mortero,Mula,Oficial,Zapador}.cs`; aparición en N1 y N2 `S/Niveles/ComposicionDeEnemigos.cs:42-65` | En Dominio solo los usa el rival (`TiendaDeUnidades.cs:272`); el jugador no los puede comprar |
| 5 | Niveles más limpios y con sentido | Parcial | Limpieza al cargar en Tutorial, N1 y N2: `S/Presentation/AjustesDeNivelCoherencia.cs`; `BriefingDeNivel.cs` | No existen `LIMPIEZA_NIVELES.md` ni `Docs/RENDIMIENTO.md`: la meta del plan nunca se midió. Las escenas SC_Tutorial, SC_Gameplay y SC_Operacion no cambiaron |
| 6 | 3 niveles nuevos | Hecho | `S/Niveles/Nivel3_PuenteCortado.cs`, `Nivel4_RefineriaEnLlamas.cs`, `Nivel5_LaAntena.cs`; menú `S/Presentation/MainMenuController.cs:255-259` | Bloqueados en cadena (`:270`): sin completar N2 no se ve ninguno. Campos algo vacíos |
| 7 | Captura la bandera: comprar, liderar, puntos por banderas | Parcial | `S/Dominio/Marcador.cs`, `Economia.cs`, `TiendaDeUnidades.cs`, `MandoDeDominio.cs`; dos mapas abiertos en el menú `:261,:263` | Más banderas dan más créditos, pero el tope queda fijo en 14 soldados y 3 vehículos (`CatalogoDeUnidades.cs:58`). Teclas F5 a F11, Insert, Inicio y teclado numérico (`MandoDeDominio.cs:21-23`). Vehículo ligero sin modelo propio |
| 8 | Quitar texto DISPARO/GRANADA | **Parcial** | Subtítulos apagados de fábrica `S/Presentation/Subtitulos.cs:12,25`; carteles de acción quitados `Feedback.cs:28` | **Siguen saliendo** "GRANADA! ALEJENSE!", "X: GRANADA!", "X: NOS DISPARAN! A CUBIERTO!" y "¡CARGA! ALEJENSE": `S/Ai/AiBrain.Granadas.cs:110,155,164` y `AiBrain.Cargas.cs:40`, que pasan por `:181` y se dibujan en `PlayerInputDriver.cs:770`. El primero se ve en una grabación de N3 anterior; el código sigue igual |
| 9 | Menos oscuro | Parcial | `S/Presentation/LuzLegible.cs:14-23`, aplicado al cargar cada nivel `:31` | Mejora clara cerca del jugador. El suelo de N4 y las vistas aéreas de N3, N4, N5 y Dominio siguen oscuros en las capturas |
| 10 | Dominio más difícil | **Parcial** | `S/Dominio/DesafioDeDominio.cs:19-26` | La dificultad de fábrica es FÁCIL (`S/Core/Dificultad.cs:48`): rival sin vida extra, 0 créditos extra y más ayuda al jugador que en las otras. Además `DominioDirector.cs:97` apaga el perfil general de dificultad. Solo hay una partida automática por mapa: Cruce la ganó el rival 3912 a 3211; Bruma, el jugador 4000 a 2636 |
| 11 | Nivel desde Mapas_RTS, Terrain, curvo, con cercos | Hecho | `S/Editor/Niveles/Plano_Bruma.cs:19-30` (mapa 08), curvas `:41-66`, cercos `:329,:393`; `SC_DominioBruma` con TerrainCollider | Textura del suelo con repetición visible. Es de día, pero no hay noción de día o noche en `S/Efectos`: por código, linternas y resplandor de incendio corren igual |
| 12 | Niveles menos cuadrados | Parcial | `S/Editor/Niveles/SuavizadoDeNivel.cs` en N3, N4, N5 y Dominio; terrenos en `Assets/_Project/Art/Relieve` | Tutorial, N1 y N2 sin tocar. N4 conserva muros rectos; N5, terrazas rectangulares (`Plano_Nivel5.cs:50-52`). La zona jugable sigue plana |
| 13 | UI mejorada (tienda y disponibles) | Hecho | `S/Dominio/DominioHud.cs:203,207,359` (disponible, cuánto falta, qué falta); capturas en 6 resoluciones; `Docs/UI_ITERACIONES.md` | Récord único para los dos mapas (`DominioDirector.cs:21`). Las 30 iteraciones se verificaron por tandas |

## Faltantes por prioridad

### Alta: contradicen un pedido explícito
1. **Texto de granada y disparo.** En `AvisoDeRadio` (`AiBrain.Granadas.cs:177-181`) no llamar a `AlertQueue.Push` salvo con los subtítulos activados; dejar la voz. Agregar una comprobación que falle si ese texto llega a la cola con los ajustes de fábrica.
2. **Dominio arranca en FÁCIL.** Darle preferencia propia con MEDIO de fábrica, y activar puntería y reacción del rival. Medir al menos 5 partidas por mapa y dificultad.
3. **Tutorial, N1 y N2 siguen cuadrados.** Extender `SuavizadoDeNivel` a sus bordes y fondos sin mover rutas ni objetivos. Después, muros de N4 y terrazas de N5.

### Media
4. **Luz.** Subir el suelo de N4 y la vista táctica nocturna; comparar en el juego, no solo en capturas del editor.
5. **Influencias sin conectar.** Usar `Delata` en la visión de la IA; bajar oído con lluvia y visión con ceniza; luego cráter y vegetación.
6. **Más banderas, más tropa.** Subir el tope según banderas (por ejemplo 10 + 2 por bandera), cuidando el rendimiento.
7. **Limpieza sin medir.** Correr `LimpiezaCoherencia.MedirDesdeCli` y guardar el resultado; medir también rendimiento.
8. **Variantes.** Sumar diferencias de forma, color o fase en los efectos que más se ven: impactos, explosiones y trazadoras.

### Baja
9. **Bruma.** Apagar los efectos nocturnos de día. Los charcos y el barro se siembran solo a ±40 m del centro (`VestidoDeContexto.cs:81`) y se ignoran con altura mayor a 0,6 m (`ContextoDeNivel.cs:88`).
10. **N3 a N5 bloqueados.** Mostrar bien qué falta para abrirlos, o dejarlos abiertos.
11. **Dominio.** Teclas más cómodas, modelo propio del vehículo ligero, récord por mapa y texto de dificultad del menú (`MainMenuController.cs:537`), que solo menciona cuánto gana el enemigo.
12. **Ceniza de N1.** Oscurecerla un poco más para que no parezca nieve.

## Estado de las pruebas

- `Logs/cola/suave_coh.log`: 119 comprobaciones de coherencia en OK, ninguna en falla. No detectan los puntos 1 y 2.
- `Logs/cola/j5.xml` (16:21 UTC, anterior a los últimos cambios): 2314 de 2319 pruebas pasan, 2 fallan y 3 quedan sin resultado. Fallan `ReemplazosPropiosTests.Disco_ElContenidoEsElQueGeneraElCodigo` y `SettingsRepositoryTests.Disk_LockedFile_...`. No se investigó la causa.
- La grabación de la versión final seguía en curso: falta revisar esos videos.
