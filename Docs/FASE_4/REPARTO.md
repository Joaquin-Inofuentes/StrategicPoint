# Fase 4: reparto de trabajo

Pedido y criterios: [`../PEDIDO_FASE_4.md`](../PEDIDO_FASE_4.md). Base de todas las ramas: `claude/fase4`.

| Área | Rama | Dueña de estos archivos (`Assets/_Project/Scripts/`) |
|---|---|---|
| A Estabilidad y carga | `claude/f4-estabilidad` | `Historia/`, `Mision/`, `Operacion/`, `Niveles/`, `Core/`, `Presentation/LoadingScreenController.cs`, `Moba/`, `Estandarte/`, `Player/` (atajos con Ctrl), `Tools/Web/ajustar_web.py` |
| B Pausa | `claude/f4-pausa-rts` | `Presentation/PauseController.cs`, `Presentation/Pausa/`, paneles de ajustes de `UI/` (`PanelAjustesExtra*`, `AjustesDeJuego*`, `LayoutDeAjustes`, `EstiloDeAjustes`, `PanelDeReasignacion`, `TablaDeControles`, `ControlsTable`) |
| F RTS | `claude/f4-pausa-rts` | `Dominio/` (el panel de órdenes del pedido está en Captura de puestos), `Rts/` |
| C Disparo | `claude/f4-disparo` | `UI/AimUI.cs`, miras y marcas de `UI/`, `Combat/`, `Vehicles/`, `Camera/`, `Secuencias/Secuencia.cs`, `Secuencias/SecuenciaHud.cs`, `Secuencias/MisionMoto.cs`, `Zombis/JuegoZombi.cs`, `Zombis/HudZombi.cs`, `Zombis/HudPulido.cs`, `Zombis/Olas/JuegoDeOlas.cs` |
| D y E Lancha y helicóptero | `claude/f4-vehiculos` | `Secuencias/MisionLancha.cs`, `Secuencias/MisionArtillero.cs`, `Secuencias/PiezasDeSecuencia.cs`, `Secuencias/RecorridoSecuencia.cs`, `Secuencias/Catalogo.cs` y archivos nuevos de esas misiones |
| G Modelos y animales | `claude/f4-modelos` | `Mil/`, `Vida/`, `Bestiario/`, `Zombis/Escuadra/`, `Zombis/CuerpoDeSuperviviente.cs`, `Actors/`, `Tropa/`, mallas y arte |
| H Audio | `claude/f4-audio` | `Sonido/`, audio de `Presentation/` (`AudioDirector`, `GenericSfx`, `Sfx*`), `Zombis/SonidosZombi.cs`, `Historia/SonidoDeRadio.cs`, `Resources/Audio/` |
| I Online | `claude/f4-online` | `Red/`, `Zombis/Red/`, `UI/Modos/`, `UI/Inicio/`, `UI/Carga/` |

## Reglas
- Cambio en un archivo de otra área: lo mínimo (un enganche de pocas líneas), anotado en tu informe. Si es grande, pedíselo al coordinador.
- Código nuevo en archivos nuevos siempre que se pueda. Escenas, `ProjectSettings` y `Packages`: no tocarlos sin avisar.
- `Secuencias/`: C agrega zoom, cursor y desgaste en `Secuencia.cs` y `SecuenciaHud.cs`; D/E no los toca y usa archivos propios.
- Pruebas propias con prefijo `F4-<área>-` en `ChecksCoherencia.F4<Área>.cs`, dentro del `Editor/` del área.
- Antes de entregar: `Tools/Linux/porton.sh <etiqueta> --rapido`. Referencia: `Docs/FASE_TOTAL/linea_base.tsv`. No se saltean ni aflojan pruebas; las comprobaciones que el pedido nuevo contradice se actualizan explicando por qué. El portón completo lo corre el coordinador.
- Commit y push a tu rama en cada avance que compile (como máximo cada hora). No publicar, no abrir PR, no tocar `main` ni otras ramas.
- Correr el juego ensucia archivos (materiales, `Registros/`, `ProjectSettings`): revisar `git status` y agregar solo lo propio.
- Nunca commitear Photon, el App ID, `Assets/csc.rsp` ni claves. Nada de Cloudflare. En pruebas, bloquear `*.unity3d.com`.
- Informe final: `Docs/FASE_4/<ÁREA>.md` corto, con la tabla «punto / hecho / cómo se comprobó / falta», y capturas en `Docs/FASE_4/capturas/` (JPG, menos de 300 KB, 10 como mucho por área).
