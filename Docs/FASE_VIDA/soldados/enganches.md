# Enganches fuera de la carpeta propia (una línea cada uno)

| archivo | qué hace |
|---|---|
| `Scripts/Actors/SoldierClasses.cs` (`Para`) | despacha a la definición de la tropa por el prefijo `SOL-` |
| `Scripts/Ai/WorldSimulationDriver.cs` (`Step`) | avanza soldados y obras de la tropa |
| `Scripts/Combat/WeaponHolder.cs` (`TryFire`) | factor de dispersión (supresión, abanderado) |
| `Scripts/Combat/Projectile.cs` | `Durar(s)` para tiros en arco y `Redirigir(dir)` para misiles guiados |
| `Assets/ZzGrabador/Grabador.cs` (`Jugar`) | modo `-bot vidasol` (el resto en `GrabadorVidaSoldados.cs`) |
