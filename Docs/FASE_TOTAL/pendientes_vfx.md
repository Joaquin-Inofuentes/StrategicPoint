# Pendientes de efectos visuales (SP.Vfx)

API: `Assets/_Project/Scripts/Vfx/Vfx.cs` (ejemplos en la cabecera) y `VfxUi.cs`.
Galería: `Assets/_Project/Scenes/Vfx/SC_GaleriaVfx.unity`; fotos con
`XVFB=1 Tools/Linux/unity_cola.sh vfx_galeria -executeMethod SP.EditorTools.VfxGaleria.ArmarYCapturar -salida <carpeta>`.
Probado: COH-VFX-01 a 05 en verde y galería mirada en capturas.

## Sin hacer
- Nubes de polvo y fuego cortadas en línea recta contra el piso: subir la emisión (`VfxRecetas.Restos`, `Corona` y el centro de `Bola`).
- Borde rojo de daño todavía fuerte: bajar `VfxUi.AlfaMaximoDeBorde` de 0.45 a 0.35.
- Los otros modos (MOBA, RTS, clima, vehículos, enemigos) todavía no llaman a la API.
- `VfxAuto` no cubre curaciones ni muertes.
- La galería no está en EditorBuildSettings.

## Sin probar
- Coherencia completa y suite de pruebas después de integrar.
- Los efectos en una partida real (modo Play / player) ni su costo de rendimiento.
