# sub27: reserva de soldados precalentados

## En 10 palabras
Reserva funcionando; basura bajó mucho; las tres siguen rojas.

## Qué quedó
- `Tropa/ReservaDeSoldados.cs`, enganchada en `FabricaDeSoldados.Crear` y `Retirar`. Activa solo jugando y sin red, en Dominio, Bandera y RTS.
- Se precalientan en la carga (20 por bando en Dominio y Bandera, 32 en RTS). El retirado se guarda 2 s como mínimo antes de volver.
- "Limpio" sale de una foto al nacer (campos de sus componentes `SP.*`, jerarquía y encendidos), no de una lista a mano. Los especiales (`EnemigoDeCampo`) se destruyen como antes.
- `UNI-RESERVA-01` compara campo por campo un reusado contra uno recién hecho. Sin la restauración falla (probado).

## Medición (bytes por cuadro de sistemas nuevos)
| Escena | Versionada | Antes, hoy (2 corridas) | Después (2 corridas) |
|---|---|---|---|
| rts | 907 | 326 y 823 | 186 y 298 |
| bandera_rio | 1186 | 1321 y 1153 | 427 y 297 |
| bandera_cantera | 1983 | 1078 y 962 | 475 y 291 |

La partida varía bastante entre corridas. `TOT-REN-*` leen `rendimiento_medicion.tsv`, que no toqué: seguirán mostrando los números viejos, y con los nuevos tampoco llegan a 0.

## De dónde sale lo que queda
Las líneas son las del profiler y señalan el método, no la instrucción exacta.
- **Efectos (RTS, lo más grande, ~140 B):** `Efectos`/`Vfx`: `NucleoMil.cs:65`, `CatalogoDeVista.cs:149`, `KitDeAmbiente.cs`, `ParticleMaterialFactory.cs:77`, `LienzoNucleo.cs:20`, `FamiliaFx.cs:273`, `Familia_ExplosionMortero.cs:61`.
- **Volver a encender un soldado (~30 a 60 B):** las suscripciones piden memoria en `Core/EventBus.cs:127`, llamadas desde `SoldierAnimatorDriver.cs:239`, `HealthBarView.cs:95`, `UnitLocatorCylinder.cs:260` y otras vistas.
- **Bandera:** `GameLog` en `Dominio/DominioDirector.cs` (`AlMorirDeVerdad`), y la torreta comprada en `EmplazamientoDeTorreta.cs:38` (material nuevo).
- **RTS:** el panel de comandos se rehace al cambiar la selección (`RtsControles.cs:271`, ~32 B) y los textos del HUD.
- En algunas corridas, la compra de vehículos (`Vehicle.cs:426`): los vehículos no tienen reserva.

## Cambios fuera de Tropa, Rts y Estandarte
- `Actors/Soldier.cs`: marca `EnReserva`.
- `Core/ActorRegistry.cs`: `Rebarrer` saltea los guardados. Sin esto daba de alta a los apagados y había 8 soldados vivos menos en juego.
- `Dominio/DominioDirector.cs`: activa la reserva.
- `Dominio/TiendaDeUnidades.cs`: `Olvidar` (un reusado contaba dos veces contra el cupo) y no duplicar las vistas.

## Cómo se probó
- Portón `--rapido`: compila; las rojas de coherencia son las de la línea base. La única nueva (dos `Transform.Find` de la reserva, en la suite) se corrigió y la suite volvió a dar 0 fallas. No repetí el portón entero después de ese arreglo.
- Después del arreglo: `UNI-*` 24 en verde y `COH-CTF-*` en verde, con 04 y 04B. `COH-RTS-*` en verde en el portón.
- El "antes" de las pruebas de partida es la línea base, no una corrida propia.
- Dominio en juego: sin excepciones; 25 y 26 vivos con reserva, 23 sin ella (una corrida).
- No lo jugó una persona, y no se probó en red (la reserva se apaga).
