# Activar Photon Fusion 2

El juego compila sin Photon (usa una red simulada). Con el SDK instalado, la misma sala pasa a ser **por internet**. El SDK y el App ID **no están en el repositorio** (es público): cada máquina los instala una vez.

## Instalar en una máquina
1. Conseguí el SDK de una de estas formas:
   - Clon de `DV_C5_Juego` (rama `webgl-tablet`), con `git lfs pull -I "Assets/Photon/**"`. Es Fusion **2.0.12**, la versión con la que se compiló acá (Unity 6000.6).
   - https://doc.photonengine.com/fusion/current/getting-started/sdk-download (pide cuenta), importado en un proyecto vacío.
2. Con el proyecto cerrado, en la raíz:
   ```bash
   SP_PHOTON_APPID=<App ID> Tools/Online/instalar_photon.sh <carpeta que contiene Assets/Photon>
   ```
   En Windows se corre desde Git Bash. Región por defecto `sa`; se cambia con `SP_PHOTON_REGION`.
3. Abrí Unity y esperá la compilación.

Qué escribe (todo ignorado por git): `Assets/Photon/`, el App ID en `PhotonAppSettings.asset` y `Assets/csc.rsp` con el define `SP_FUSION`.

**Ojo:** al compilar, el editor de Fusion agrega `mono-cecil` a `Packages/manifest.json` y defines `FUSION_*` a `ProjectSettings.asset`. No hace falta subirlos. Para que git no los muestre:
```bash
git update-index --skip-worktree Packages/manifest.json ProjectSettings/ProjectSettings.asset
```

## Desinstalar
Borrá `Assets/Photon`, `Assets/Photon.meta` y `Assets/csc.rsp`.

## Redes que bloquean UDP
Photon usa UDP. Si la red lo bloquea (contenedores, algunas oficinas), instalá con `--wss443` y abrí el juego con `-redwss`: todo va por WebSocket seguro en el puerto 443, con más retardo.

## Cómo está armado
- `SesionEnRed` (`Scripts/Red/`): sala, puestos, comandos, fotos, eventos y pedidos. No sabe nada del juego.
- `ITransporte` / `IServicioDeSalas`: lo único que cambia entre red simulada, loopback y Photon (`Fusion/TransporteFusion.cs`).
- `JuegoEnRed` (`Scripts/Zombis/Red/`): Sal Negra y olas.
- `CoopDeCampana` (`Scripts/Red/Campana/`): campaña. Agregar una misión es agregar una línea en `CampanaEnRed`.

Qué quedó probado y qué falta: `Docs/ONLINE/ESTADO.md`.
