# Fase 4 · F: RTS

**Resumen:** puestos sin panel de órdenes, tropa sola, [Q] para seguir.

Supuesto a confirmar con el usuario: «RTS» con panel «Conmigo / Defender» y jugador a quien seguir es **Captura de puestos** (`SC_Dominio`, `SC_DominioBruma`). El modo ESTRATEGIA RTS recibió solo lo que no necesita un personaje.

## Captura de puestos

| Punto | Hecho | Cómo se comprobó | Falta |
|---|---|---|---|
| Sin panel de órdenes a la izquierda | Sí; queda una tira arriba con la tienda | `F4-F-PANEL`, captura | |
| Se crean solas unidades baratas | 1 fusilero cada 20 s si hay lugar | En juego (`ProbarF4RtsEnJuego`) | |
| Elegir cuántas comprar cada tanto | 0 a 5 por ronda, `-` y `+` (tira o teclado numérico); arranca en 0 para no gastar sin pedido | `F4-F-PANEL`, `F4-F-SOLAS` | |
| Todas actúan solas salvo orden | Van a las banderas que no son propias | En juego | |
| Orden de ir a un punto | La cumplen y se quedan | En juego | Vehículos: al llegar vuelven a actuar solos |
| [Q] sostenida sobre una unidad: me sigue; repetir: sola | Sí | En juego (el gancho, no la tecla física) | Probar con teclado |
| Se ve quién sigue y quién actúa sola | Rótulo TE SIGUE / SOLO / AL PUNTO y contador | Captura | |

Bandera y olas usan el mismo mando y quedaron como estaban.

## Estrategia RTS (`Rts/`)
- Sin Ctrl: grupos con [G] mantenida; la orden que usaba G pasó a [Z].
- Cada 30 s sale un miliciano solo del centro de mando (solo en partidas con personas).
- La tropa sin orden acude al enemigo cercano o a la base atacada. «Mantener» no se mueve.
- Se quitó la ventana de pausa propia, que ya no se usaba. El tutorial se actualizó.

## Red
`probar_campana.sh` 401, 402, 405 y 407: OK.

## Portón (`--rapido`)
- Rojas además de las conocidas: `TOT-HIS-CAMPANA` (cambió la huella del código; hay que correr `JugarCampana`, unos 25 min) y dos de la suite que ya venían de la base (`Resources.Load` en `UI/Inicio/Estilo.cs`, `Transform.Find` 147 de 143).
- `TOT-RTS-PARIDAD` y `TOT-RTS-RIVAL`: medidas de nuevo (64 partidas, azul gana 45 %), verdes. Tutorial de RTS jugado: 8 de 8 pasos.
- Entrada simulada de RTS (`-rtsentrada`): todos los controles OK; sale con 1 por un error del shader SSAO al dibujar sin placa de video.

## Archivos de otras áreas
`Ai/AiBrain.Tactica.cs` (en puestos nadie sigue solo), `Player/PlayerInputDriver.Radial.cs` (gancho de [Q]), `Red/Campana/CoopDeCampana.Ordenes.cs` (aviso de orden cancelada), `Tutorial/Modos/ModoRts.cs`. `Dominio/` pasó a esta área por decisión del coordinador.
