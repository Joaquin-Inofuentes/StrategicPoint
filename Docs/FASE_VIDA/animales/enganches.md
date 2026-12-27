# Enganches fuera de la carpeta propia (Animales)

- `Assets/ZzGrabador/GrabadorVidaAni.cs` (archivo nuevo) y una linea en `Assets/ZzGrabador/Grabador.cs`: `if (modo == "vidaani") { ... }`.
- `FaunaDeNivel` se engancha solo (SceneManager.sceneLoaded), apagado de fabrica (`-fauna` o `FaunaDeNivel.Activo`).
- Niveles de zombis: una linea en `Zombis/JuegoZombi.cs` y otra en `Zombis/Olas/JuegoDeOlas.cs` suman `FaunaDeNivel.TiroDeZombis` a `SupervivienteZombi.AlDisparar`: los animales oyen el tiro y la bala que termina en su capsula les pega.
