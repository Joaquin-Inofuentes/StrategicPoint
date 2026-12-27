# Activar Photon Fusion 2

El cooperativo del capítulo 1 ya funciona sobre una red **simulada dentro de una sola máquina**. Para jugarlo entre PC distintas hay que hacer estos pasos. El adaptador (`Assets/_Project/Scripts/Red/Fusion/TransporteFusion.cs`) **nunca se compiló ni se probó**, porque no había SDK.

## Antes
Fusion 2.1.4 declara soporte para Unity 2021.3, 2022.3, 6.0 y 6.3; el proyecto usa **6000.6**. Probá primero en una **copia** del proyecto (`Docs/PLAN_FASE_ZOMBIS.md` §4 y §13).

## Pasos
1. Entrá a https://www.photonengine.com/ y creá una cuenta gratuita.
2. En el panel (Dashboard) → **Create a new app** → Photon SDK **Fusion**, versión **2** → Create. Copiá el **App ID**.
3. Descargá el SDK: https://downloads.photonengine.com/download/fusion/photon-fusion-2.1.4-stable-2500.unitypackage
4. Abrí el proyecto en Unity → **Assets → Import Package → Custom Package...** → elegí el archivo → **Import** (todo). Esperá a que compile sin errores.
5. **Tools → Fusion → Fusion Hub** → pegá el App ID en "Fusion App Id". Queda en `Assets/Photon/Fusion/Resources/PhotonAppSettings.asset`.
6. **Edit → Project Settings → Player → Other Settings → Scripting Define Symbols** → agregá `SP_FUSION` → **Apply** (repetilo para cada plataforma que vayas a compilar).
7. Esperá la compilación. Si `TransporteFusion.cs` da errores, mandá el texto completo de la consola: es cambiar nombres de la API en ese único archivo.
8. **File → Build Profiles → Build** y copiá la carpeta del build a la segunda PC.
9. En las dos: **SAL NEGRA ZOMBIS → COOPERATIVO (SALA)**. Una hace **CREAR SALA** y pasa el código; la otra lo escribe y hace **ENTRAR CON CÓDIGO**. El anfitrión toca **EMPEZAR**.

## No subir al repositorio
El `.gitignore` ya excluye `PhotonAppSettings.asset` (ahí está el App ID), `Assets/Photon/` (SDK) y `*.unitypackage`. No subas tampoco `ProjectSettings` con `SP_FUSION` puesto: en una máquina sin el SDK no compilaría.

## Qué devolver después de probar
- Si el menú de sala dice "Por internet con Photon".
- `Player.log` de las dos PC (Windows: `%USERPROFILE%\AppData\LocalLow\<compañía>\<producto>\Player.log`). Antes de compartirlo, revisá que no tenga datos que no quieras pasar.
- Qué se vio distinto entre una pantalla y la otra (puertas, fusibles, infectados, caídas).

## Cómo está armado
- `SesionEnRed` (`Scripts/Red/`): anfitrión que simula; clientes que mandan comandos a 30 Hz y reciben fotos a 20 Hz y eventos.
- `ITransporte` / `IServicioDeSalas`: lo único que cambia entre la red simulada (`RedSimulada`) y Photon (`TransporteFusion`).
- `EstadoDeRed`, `NivelZombi.Red.cs`, `JuegoEnRed` (`Scripts/Zombis/Red/`): qué se replica.
- Comprobaciones: `COH-RED-01` a `08`.

## Límites actuales
- Solo el capítulo 1; hasta 4 jugadores; los puestos libres los cubren bots; si se va el anfitrión termina la partida.
- Sobre Photon todo viaja por el canal fiable: con pérdida puede haber tirones. La mejora es pasar comandos y fotos a `INetworkInput` / `[Networked]`.
- El cliente no predice su propio movimiento (lo ve con el retardo de ida y vuelta) y las demás figuras se mueven a 20 pasos por segundo, sin interpolar.
- El plan gratuito de Photon tiene límite de jugadores simultáneos y ancho de banda; revisá sus condiciones antes de publicar el juego.
